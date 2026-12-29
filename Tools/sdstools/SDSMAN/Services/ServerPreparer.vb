Imports System.IO
Imports System.IO.Compression
Imports System.Net
Imports System.Net.NetworkInformation
Imports System.Net.Sockets
Imports System.Security.Cryptography.X509Certificates
Imports System.ServiceProcess
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Threading
Imports Microsoft.Dism
Imports Microsoft.Win32
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq
Imports SdsManager.Api

Namespace Services

    ''' <summary>How SharpPXE answers PXE clients.</summary>
    Public Enum PxeAnswerMode
        ''' <summary>proxyDHCP: boot information next to an existing DHCP server (mode=proxy).</summary>
        ProxyDhcp
        ''' <summary>No DHCP answers at all, only TFTP and HTTP (mode=off). For a machine running the DHCP Server role.</summary>
        TftpHttpOnly
    End Enum

    ''' <summary>How the SDS server and Web Console get their HTTPS certificate.</summary>
    Public Enum HttpsMode
        ''' <summary>HTTP only: the automatic HTTPS endpoint is turned off.</summary>
        None
        ''' <summary>A new self-signed certificate (CN=SDS Server HTTPS), made by the wizard.</summary>
        CreateSelfSigned
        ''' <summary>A certificate already in LocalMachine\My or CurrentUser\My.</summary>
        Existing
    End Enum

    ''' <summary>Everything the server preparation wizard collected.</summary>
    Public NotInheritable Class ServerPrepOptions
        ''' <summary>Folder with SdsServer-*.zip (and optionally SdsWeb-*.zip).</summary>
        Public Property PackageFolder As String
        ''' <summary>Program folder; the server goes to SERVER and the web console to WEBCLIENT under it.</summary>
        Public Property InstallFolder As String
        ''' <summary>Full path of the deployment root (SDSREMINST).</summary>
        Public Property RemoteInstallFolder As String
        ''' <summary>Database, logs and staging. Empty keeps the server default (%ProgramData%\SDS).</summary>
        Public Property DataFolder As String
        Public Property InstallWebConsole As Boolean
        Public Property Https As HttpsMode = HttpsMode.None
        ''' <summary>With <see cref="HttpsMode.Existing"/>: the chosen certificate.</summary>
        Public Property CertificateThumbprint As String
        ''' <summary>Store of the chosen certificate, or where a self-signed one is created.</summary>
        Public Property CertificateLocation As StoreLocation = StoreLocation.LocalMachine
        ''' <summary>With <see cref="HttpsMode.CreateSelfSigned"/>: remove the self-signed certificates made before.</summary>
        Public Property RemovePreviousCertificates As Boolean = True
        Public Property SdsAsService As Boolean = True
        Public Property PxeAsService As Boolean = True
        Public Property PxeMode As PxeAnswerMode = PxeAnswerMode.ProxyDhcp
        ''' <summary>With <see cref="PxeAnswerMode.TftpHttpOnly"/>: set up the DHCP Server role of this computer for network boot.</summary>
        Public Property ConfigureDhcp As Boolean
        ''' <summary>Local IPv4 address SharpPXE serves on; empty serves on every adapter.</summary>
        Public Property BindAddress As String
        ''' <summary>Address written into boot.ipxe, which clients use to download WinPE.</summary>
        Public Property BootServerAddress As String
        ''' <summary>Optional boot.wim to serve; empty leaves the boot image alone.</summary>
        Public Property BootImage As String
        ''' <summary>The PE Helper to create a DTPE boot image with, in place of <see cref="BootImage"/>. Nothing creates none.</summary>
        Public Property CreateBootImageWith As String
        ''' <summary>With <see cref="CreateBootImageWith"/>: include the storage and network drivers of this computer.</summary>
        Public Property BootImageDrivers As Boolean
        ''' <summary>RespondToNone, KnownOnly or All (server enum names).</summary>
        Public Property ResponsePolicy As String = "KnownOnly"
        Public Property RequireApproval As Boolean = True
        Public Property PendingMessage As String
    End Class

    ''' <summary>Where the server preparation stands, for the progress bar.</summary>
    Public NotInheritable Class ServerPrepProgress
        ''' <summary>Overall progress of all steps, 0 to 100.</summary>
        Public Property Percent As Integer
        ''' <summary>What the current step is doing, such as "Mounting boot.wim (45%)"; Nothing between steps.</summary>
        Public Property Detail As String
    End Class

    ''' <summary>A local IPv4 address PXE clients may reach.</summary>
    Public NotInheritable Class BootAddress

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("BootAddress")
        Public Property Address As String
        Public Property AdapterName As String
        Public Property IsVirtual As Boolean
        Public Property HasGateway As Boolean

        Public Overrides Function ToString() As String
            Return String.Format("{0}  ({1}{2})", Address, AdapterName, If(IsVirtual, Loc("Virtual.Label"), ""))
        End Function
    End Class

    ''' <summary>
    ''' Prepares this computer as an SDS server: unpacks the SDS server and SharpPXE, lays out
    ''' SDSREMINST, writes appsettings.json and SharpPXE.ini, registers both as Windows services and
    ''' applies the initial client policy through the REST API. Run it again to update an existing server.
    ''' </summary>
    Public NotInheritable Class ServerPreparer

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("ServerPreparer")

        Public Const SdsServiceName As String = "SDS"
        Public Const PxeServiceName As String = "SharpPXE"
        Private Const SdsServiceDisplayName As String = "DISMTools System Deployment Services"
        Private Const PxeServiceDisplayName As String = "DISMTools System Deployment Services PXE Responder"
        Public Const RemoteInstallFolderName As String = "SDSREMINST"
        Public Const ServerPackagePattern As String = "SdsServer-*.zip"
        Public Const WebPackagePattern As String = "SdsWeb-*.zip"
        ''' <summary>Placeholder of the server address in the DISMTools boot.ipxe.</summary>
        Private Const AddressPlaceholder As String = "#DT_SDS_IPADDR#"
        Private Const ApiPort As Integer = 8350

        Private ReadOnly m_options As ServerPrepOptions
        Private ReadOnly m_log As Action(Of String)
        Private ReadOnly m_progress As IProgress(Of ServerPrepProgress)
        ''' <summary>Index of the running step and number of steps, for the overall percentage.</summary>
        Private m_step As Integer
        Private m_stepCount As Integer = 1
        ''' <summary>Last progress sent, so a chatty callback (DISM) does not flood the window.</summary>
        Private m_lastPercent As Integer = -1
        Private m_lastDetail As String
        ''' <summary>The token of the running RunAsync, checked inside long steps such as DISM operations.</summary>
        Private m_cancellationToken As CancellationToken

        Public Sub New(options As ServerPrepOptions, log As Action(Of String), progress As IProgress(Of ServerPrepProgress))
            m_options = options
            m_log = log
            m_progress = progress
        End Sub

#Region "Detection"

        ''' <summary>Folders where the SDS packages are usually found: next to SDS Manager, in a sdsserver sub folder, or in the DISMTools that has SDS Manager in Tools\SDSMAN.</summary>
        Public Shared Function FindPackageFolder() As String
            Dim start As String = Application.StartupPath
            Dim candidates As String() = {
                start,
                Path.Combine(start, "sdsserver"),
                Path.Combine(start, "sds", "sdsserver"),
                Path.Combine(start, "bin", "extps1", "PE_Helper", "pxehelpers", "sds", "sdsserver"),
                Path.GetFullPath(Path.Combine(start, "..", "sdsserver")),
                Path.GetFullPath(Path.Combine(start, "..", "..", "bin", "extps1", "PE_Helper", "pxehelpers", "sds", "sdsserver"))}
            For Each candidate As String In candidates
                If FindPackage(candidate, ServerPackagePattern) IsNot Nothing Then Return candidate
            Next
            Return ""
        End Function

        ''' <summary>The newest package matching pattern in folder, or Nothing.</summary>
        Public Shared Function FindPackage(folder As String, pattern As String) As String
            If String.IsNullOrWhiteSpace(folder) OrElse Not Directory.Exists(folder) Then Return Nothing
            Try
                Return Directory.GetFiles(folder, pattern).OrderByDescending(Function(f) f, StringComparer.OrdinalIgnoreCase).FirstOrDefault()
            Catch ex As Exception
                Return Nothing
            End Try
        End Function

        ''' <summary>True when a Windows service with that name is installed.</summary>
        Public Shared Function ServiceExists(name As String) As Boolean
            Return ServiceController.GetServices().Any(Function(s) String.Equals(s.ServiceName, name, StringComparison.OrdinalIgnoreCase))
        End Function

        ''' <summary>True when a Windows service with that name is installed and running.</summary>
        Public Shared Function ServiceRunning(name As String) As Boolean
            Try
                Using controller As New ServiceController(name)
                    Return controller.Status = ServiceControllerStatus.Running
                End Using
            Catch ex As InvalidOperationException
                Return False
            End Try
        End Function

        ''' <summary>The IPv4 addresses of the adapters that are up, best boot candidate first.</summary>
        ''' <remarks>
        ''' Physical adapters before virtual ones (VPN, Hyper-V,
        ''' tunnels), adapters with a gateway before the others. APIPA addresses are left out.
        ''' </remarks>
        Public Shared Function GetBootAddresses() As List(Of BootAddress)
            Dim result As New List(Of BootAddress)()
            For Each adapter As NetworkInterface In NetworkInterface.GetAllNetworkInterfaces()
                If adapter.OperationalStatus <> OperationalStatus.Up Then Continue For
                If adapter.NetworkInterfaceType = NetworkInterfaceType.Loopback OrElse adapter.NetworkInterfaceType = NetworkInterfaceType.Tunnel Then Continue For
                Dim properties As IPInterfaceProperties = adapter.GetIPProperties()
                Dim hasGateway As Boolean = properties.GatewayAddresses.Any(Function(g) g.Address.AddressFamily = AddressFamily.InterNetwork AndAlso Not g.Address.Equals(IPAddress.Any))
                Dim description As String = adapter.Description.ToLowerInvariant()
                Dim isVirtual As Boolean = description.Contains("virtual") OrElse description.Contains("hyper-v") OrElse description.Contains("vpn") OrElse
                                           description.Contains("tap-") OrElse description.Contains("wintun") OrElse description.Contains("vmware") OrElse
                                           description.Contains("virtualbox")
                For Each unicast As UnicastIPAddressInformation In properties.UnicastAddresses
                    If unicast.Address.AddressFamily <> AddressFamily.InterNetwork Then Continue For
                    Dim text As String = unicast.Address.ToString()
                    If text.StartsWith("169.254.", StringComparison.Ordinal) Then Continue For
                    result.Add(New BootAddress With {.Address = text, .AdapterName = adapter.Name, .IsVirtual = isVirtual, .HasGateway = hasGateway})
                Next
            Next
            Return result.OrderBy(Function(a) If(a.IsVirtual, 1, 0)).ThenBy(Function(a) If(a.HasGateway, 0, 1)).ToList()
        End Function

        ''' <summary>The deployment root SDS uses: &lt;volume&gt;\SDSREMINST unless the server was told otherwise.</summary>
        Public Shared Function DefaultRemoteInstallFolder() As String
            Return Path.Combine(SystemDrive() & "\", RemoteInstallFolderName)
        End Function

        Public Shared Function DefaultInstallFolder() As String
            Return Path.Combine(SystemDrive() & "\", "SDSSERVER")
        End Function

        Public Shared Function DefaultDataFolder() As String
            Return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "SDS")
        End Function

        ''' <summary>
        ''' The HTTPS certificate thumbprint an earlier setup stored for the server in installFolder,
        ''' "" when it was set to HTTP only, Nothing when there is no earlier setup or no choice yet.
        ''' </summary>
        Public Shared Function ReadConfiguredThumbprint(installFolder As String) As String
            Try
                Dim file As String = Path.Combine(installFolder, "SERVER", "appsettings.json")
                If Not IO.File.Exists(file) Then Return Nothing
                Dim sds As JObject = TryCast(JObject.Parse(IO.File.ReadAllText(file))("Sds"), JObject)
                If sds Is Nothing Then Return Nothing
                Dim port As JToken = sds("HttpsPort")
                If port IsNot Nothing AndAlso port.Type = JTokenType.Integer AndAlso CInt(port) = 0 Then Return ""
                Return SdsCertificates.NormalizeThumbprint(CStr(sds("HttpsCertificateThumbprint")))
            Catch ex As Exception
                Return Nothing
            End Try
        End Function

        Public Shared Function SystemDrive() As String
            Dim drive As String = Environment.GetEnvironmentVariable("SYSTEMDRIVE")
            Return If(String.IsNullOrEmpty(drive), "C:", drive)
        End Function

#End Region

#Region "Run"

        Private ReadOnly Property ServerFolder As String
            Get
                Return Path.Combine(m_options.InstallFolder, "SERVER")
            End Get
        End Property

        Private ReadOnly Property WebFolder As String
            Get
                Return Path.Combine(m_options.InstallFolder, "WEBCLIENT")
            End Get
        End Property

        Private ReadOnly Property PxeCoreFolder As String
            Get
                Return Path.Combine(m_options.RemoteInstallFolder, "PXECORE")
            End Get
        End Property

        ''' <summary>Runs every step in order. Throws on the first step that fails; earlier steps stay done.</summary>
        Public Async Function RunAsync(cancellationToken As CancellationToken) As Task
            Dim steps As New List(Of KeyValuePair(Of String, Action))()
            steps.Add(New KeyValuePair(Of String, Action)(Loc("StoppingSDSSharpPXEIfThey.Message"), AddressOf StopRunningServers))
            steps.Add(New KeyValuePair(Of String, Action)(Loc("CreatingFolders.Label"), AddressOf CreateFolders))
            steps.Add(New KeyValuePair(Of String, Action)(Loc("UnpackingSDSServer.Label"), AddressOf UnpackServer))
            If m_options.InstallWebConsole Then steps.Add(New KeyValuePair(Of String, Action)(Loc("UnpackingWebConsole.Label"), AddressOf UnpackWebConsole))
            steps.Add(New KeyValuePair(Of String, Action)(Loc("SettingUpSharpPXEPXECORE.Label"), AddressOf SetUpPxeCore))
            steps.Add(New KeyValuePair(Of String, Action)(Loc("WritingServerConfiguration.Label"), AddressOf WriteServerSettings))
            steps.Add(New KeyValuePair(Of String, Action)(Loc("WritingSharpPXEConfiguration.Label"), AddressOf WritePxeSettings))
            steps.Add(New KeyValuePair(Of String, Action)(Loc("PreparingBootIpxe.Label"), AddressOf PrepareBootScript))
            If m_options.ConfigureDhcp AndAlso m_options.PxeMode = PxeAnswerMode.TftpHttpOnly Then steps.Add(New KeyValuePair(Of String, Action)(Loc("SettingUpDhcp.Label"), AddressOf ConfigureDhcp))
            If m_options.CreateBootImageWith IsNot Nothing Then steps.Add(New KeyValuePair(Of String, Action)(Loc("CreatingBootImage.Label"), AddressOf CreateBootImage))
            If m_options.CreateBootImageWith Is Nothing AndAlso Not String.IsNullOrWhiteSpace(m_options.BootImage) Then steps.Add(New KeyValuePair(Of String, Action)(Loc("CopyingBootImage.Label"), AddressOf CopyBootImage))
            steps.Add(New KeyValuePair(Of String, Action)(Loc("SettingUpHTTPS.Label"), AddressOf ConfigureHttps))
            steps.Add(New KeyValuePair(Of String, Action)(Loc("RegisteringServices.Label"), AddressOf RegisterServices))
            steps.Add(New KeyValuePair(Of String, Action)(Loc("StartingSDSSharpPXE.Label"), AddressOf StartServers))
            steps.Add(New KeyValuePair(Of String, Action)(Loc("MarkingFolderAsSDSRoot.Message"), AddressOf WriteMarker))

            ' The policy step talks to the server and is the only asynchronous one.
            m_cancellationToken = cancellationToken
            m_stepCount = steps.Count + 1
            For i As Integer = 0 To steps.Count - 1
                cancellationToken.ThrowIfCancellationRequested()
                m_step = i
                ReportStepProgress(0, Nothing)
                Log("")
                Log("== " & steps(i).Key)
                Await Task.Run(steps(i).Value, cancellationToken)
            Next

            m_step = steps.Count
            ReportStepProgress(0, Nothing)
            Log("")
            Log(Loc("ApplyingClientPolicy.Label"))
            Await ApplyPolicyAsync(cancellationToken)
            m_step = m_stepCount
            ReportStepProgress(0, Nothing)
        End Function

        ''' <summary>
        ''' Reports progress inside the running step: fraction (0 to 1) of the step, and what it is
        ''' doing. The overall percentage gives every step the same share.
        ''' </summary>
        Private Sub ReportStepProgress(fraction As Double, detail As String)
            fraction = Math.Max(0.0, Math.Min(1.0, fraction))
            Dim percent As Integer = Math.Min(100, CInt(Math.Floor((m_step + fraction) * 100.0 / m_stepCount)))
            If percent = m_lastPercent AndAlso String.Equals(detail, m_lastDetail, StringComparison.Ordinal) Then Exit Sub
            m_lastPercent = percent
            m_lastDetail = detail
            m_progress.Report(New ServerPrepProgress With {.Percent = percent, .Detail = detail})
        End Sub

        ''' <summary>Progress of a sub task that covers the part [start, start + share] of the step.</summary>
        Private Sub ReportPart(start As Double, share As Double, current As Long, total As Long, action As String)
            Dim part As Double = If(total > 0, Math.Min(1.0, current / CDbl(total)), 0.0)
            ReportStepProgress(start + share * part, String.Format("{0} ({1}%)", action, CInt(Math.Floor(part * 100))))
        End Sub

        Private Sub Log(line As String)
            m_log(line)
        End Sub

        Private Sub StopRunningServers()
            For Each name As String In {PxeServiceName, SdsServiceName}
                Try
                    Using controller As New ServiceController(name)
                        If controller.Status <> ServiceControllerStatus.Stopped Then
                            Log(Loc.Format("StoppingService.Message", name))
                            controller.Stop()
                            controller.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(60))
                        End If
                    End Using
                Catch ex As InvalidOperationException
                    ' Not installed.
                End Try
            Next
            ' Console instances started by DISMTools (or by an earlier run without services).
            For Each processName As String In {"SharpPXE", "SdsServer", "SdsWeb"}
                For Each p As Process In Process.GetProcessesByName(processName)
                    Try
                        Log(Loc.Format("EndingProcess.Message", processName, p.Id))
                        p.Kill()
                        p.WaitForExit(15000)
                    Catch ex As Exception
                        Log(Loc.Format("CouldNotEnd.Label", ex.Message))
                    Finally
                        p.Dispose()
                    End Try
                Next
            Next
        End Sub

        Private Sub CreateFolders()
            For Each folder As String In {m_options.InstallFolder, ServerFolder, m_options.RemoteInstallFolder, PxeCoreFolder}
                Directory.CreateDirectory(folder)
                Log("  " & folder)
            Next
            If Not String.IsNullOrWhiteSpace(m_options.DataFolder) Then
                Directory.CreateDirectory(m_options.DataFolder)
                Log("  " & m_options.DataFolder)
            End If
        End Sub

        Private Sub UnpackServer()
            Dim package As String = FindPackage(m_options.PackageFolder, ServerPackagePattern)
            If package Is Nothing Then Throw New FileNotFoundException(Loc.Format("NoSdsServerPackageWasFound.Message", m_options.PackageFolder))
            ' Keep a configuration from an earlier run: the new package must not reset it.
            Dim settingsFile As String = Path.Combine(ServerFolder, "appsettings.json")
            Dim previous As String = If(File.Exists(settingsFile), File.ReadAllText(settingsFile), Nothing)
            Extract(package, ServerFolder)
            If previous IsNot Nothing Then
                Dim merged As JObject = JObject.Parse(File.ReadAllText(settingsFile))
                merged.Merge(JObject.Parse(previous), New JsonMergeSettings With {.MergeArrayHandling = MergeArrayHandling.Replace})
                File.WriteAllText(settingsFile, merged.ToString(Formatting.Indented))
                Log(Loc("KeptSettingsPreviousInstallation.Message"))
            End If
            If Not File.Exists(Path.Combine(ServerFolder, "coreclr.dll")) AndAlso DotNetRuntimes.GetMissing().Count > 0 Then
                Log(Loc("WARNINGPackageNotSelfContained.Message"))
            End If
        End Sub

        Private Sub UnpackWebConsole()
            Dim package As String = FindPackage(m_options.PackageFolder, WebPackagePattern)
            If package Is Nothing Then
                Log(Loc("NoSdsWebPackageWasFound.Message"))
                Exit Sub
            End If
            Directory.CreateDirectory(WebFolder)
            Extract(package, WebFolder)
            Log(Loc.Format("WebConsoleHasNoService.Message", Path.Combine(WebFolder, "SdsWeb.exe")))
        End Sub

        Private Sub Extract(package As String, target As String)
            Log(String.Format("  {0} -> {1}", Path.GetFileName(package), target))
            Using archive As ZipArchive = ZipFile.OpenRead(package)
                Dim root As String = Path.GetFullPath(target).TrimEnd("\"c) & "\"
                Dim action As String = "Extracting " & Path.GetFileName(package)
                Dim done As Integer = 0
                For Each entry As ZipArchiveEntry In archive.Entries
                    m_cancellationToken.ThrowIfCancellationRequested()
                    ReportPart(0, 1, done, archive.Entries.Count, action)
                    done += 1
                    Dim destination As String = Path.GetFullPath(Path.Combine(target, entry.FullName))
                    If Not destination.StartsWith(root, StringComparison.OrdinalIgnoreCase) Then Throw New InvalidDataException(Loc.Format("PackageHasEntryOutsideFolder.Message", entry.FullName))
                    If entry.FullName.EndsWith("/") OrElse entry.FullName.EndsWith("\") Then
                        Directory.CreateDirectory(destination)
                    Else
                        Directory.CreateDirectory(Path.GetDirectoryName(destination))
                        entry.ExtractToFile(destination, True)
                    End If
                Next
            End Using
        End Sub

        ''' <summary>True when a server package carries its own .NET runtime, as those of older DISMTools versions do.</summary>
        Public Shared Function IsSelfContained(package As String) As Boolean
            Using archive As ZipArchive = ZipFile.OpenRead(package)
                Return archive.Entries.Any(Function(entry As ZipArchiveEntry) String.Equals(entry.FullName, "coreclr.dll", StringComparison.OrdinalIgnoreCase))
            End Using
        End Function

        Private Sub SetUpPxeCore()
            ' The server package carries SharpPXE in a sub folder; it belongs in PXECORE.
            Dim bundled As String = Path.Combine(ServerFolder, "SharpPXE")
            Dim loose As String = Path.Combine(m_options.PackageFolder, "SharpPXE")
            Dim source As String = Nothing
            If File.Exists(Path.Combine(bundled, "SharpPXE.exe")) Then
                source = bundled
            ElseIf File.Exists(Path.Combine(loose, "SharpPXE.exe")) Then
                source = loose
            End If
            If source IsNot Nothing Then
                Dim sample As String = Path.Combine(source, "SharpPXE.ini")
                m_pxeFillsInHttp = File.Exists(sample) AndAlso Regex.IsMatch(File.ReadAllText(sample), "^ipxe=\{http\}/", RegexOptions.Multiline Or RegexOptions.IgnoreCase)
                ' An existing SharpPXE.ini holds the administrator's settings: never overwrite it.
                CopyTree(source, PxeCoreFolder, File.Exists(Path.Combine(PxeCoreFolder, "SharpPXE.ini")))
                If String.Equals(source, bundled, StringComparison.OrdinalIgnoreCase) Then Directory.Delete(bundled, True)
            ElseIf Not File.Exists(Path.Combine(PxeCoreFolder, "SharpPXE.exe")) Then
                Throw New FileNotFoundException(Loc.Format("SharpPXEWasFoundNeitherSdsServer.Message", loose))
            Else
                Log(Loc("KeepingSharpPXEAlreadyPXECORE.Message"))
            End If

            ' DISMTools ships the iPXE scripts and its SharpPXE.ini next to the server packages.
            Dim ipxe As String = FindSibling(m_options.PackageFolder, "ipxe")
            If ipxe IsNot Nothing Then
                Log(Loc.Format("IPXEFiles.Label", ipxe))
                CopyTree(ipxe, Path.Combine(PxeCoreFolder, "files"), False)
            End If
            Dim pxeConfig As String = FindSibling(m_options.PackageFolder, "pxeconfig")
            Dim targetIni As String = Path.Combine(PxeCoreFolder, "SharpPXE.ini")
            If pxeConfig IsNot Nothing AndAlso File.Exists(Path.Combine(pxeConfig, "SharpPXE.ini")) AndAlso Not File.Exists(targetIni & ".sds") Then
                ' The DISMTools configuration replaces the generic sample once; .sds remembers that it did.
                File.Copy(Path.Combine(pxeConfig, "SharpPXE.ini"), targetIni, True)
                File.WriteAllText(targetIni & ".sds", "SharpPXE.ini comes from the SDS package. Delete this file to have it replaced again.")
                Log(Loc.Format("SharpPXEIni.Label", pxeConfig))
            End If
        End Sub

        ''' <summary>A folder named name in the package folder or next to it (the DISMTools layout).</summary>
        Friend Shared Function FindSibling(packageFolder As String, name As String) As String
            For Each candidate As String In {Path.Combine(packageFolder, name), Path.Combine(packageFolder, "..", name)}
                If Directory.Exists(candidate) Then Return Path.GetFullPath(candidate)
            Next
            Return Nothing
        End Function

        Private Sub CopyTree(source As String, target As String, keepIni As Boolean)
            Directory.CreateDirectory(target)
            For Each file As String In Directory.GetFiles(source, "*", SearchOption.AllDirectories)
                Dim relative As String = file.Substring(source.TrimEnd("\"c).Length + 1)
                Dim destination As String = Path.Combine(target, relative)
                If keepIni AndAlso String.Equals(relative, "SharpPXE.ini", StringComparison.OrdinalIgnoreCase) Then Continue For
                Directory.CreateDirectory(Path.GetDirectoryName(destination))
                IO.File.Copy(file, destination, True)
            Next
        End Sub

        Private Sub WriteServerSettings()
            Dim file As String = Path.Combine(ServerFolder, "appsettings.json")
            Dim settings As JObject = If(IO.File.Exists(file), JObject.Parse(IO.File.ReadAllText(file)), New JObject())
            Dim sds As JObject = TryCast(settings("Sds"), JObject)
            If sds Is Nothing Then
                sds = New JObject()
                settings("Sds") = sds
            End If

            ' SDS builds its root as <Volume>\SDSREMINST; anything else needs RootOverride.
            Dim root As String = Path.GetFullPath(m_options.RemoteInstallFolder).TrimEnd("\"c)
            Dim volume As String = Path.GetPathRoot(root).TrimEnd("\"c)
            sds("Volume") = volume
            If String.Equals(root, volume & "\" & RemoteInstallFolderName, StringComparison.OrdinalIgnoreCase) Then
                sds.Remove("RootOverride")
            Else
                sds("RootOverride") = root
            End If
            Log(Loc.Format("DeploymentRoot.Label", root))

            If String.IsNullOrWhiteSpace(m_options.DataFolder) OrElse String.Equals(Path.GetFullPath(m_options.DataFolder).TrimEnd("\"c), DefaultDataFolder(), StringComparison.OrdinalIgnoreCase) Then
                sds.Remove("DataDirectory")
            Else
                sds("DataDirectory") = Path.GetFullPath(m_options.DataFolder)
                Log(Loc.Format("DataFolder.Label", sds("DataDirectory").ToString()))
            End If
            IO.File.WriteAllText(file, settings.ToString(Formatting.Indented))
        End Sub

#Region "SharpPXE HTTP port"

        ''' <summary>SharpPXE's HTTP port when SharpPXE.ini does not set http_port.</summary>
        Public Const DefaultPxeHttpPort As Integer = 80

        ''' <summary>Ports of the SDS server (HTTP, web console, HTTPS): never given to SharpPXE.</summary>
        Private Shared ReadOnly ReservedPorts As Integer() = {8350, 8351, 8352}

        ''' <summary>Ports tried, in order, when the configured one is taken.</summary>
        Private Shared ReadOnly FallbackPxeHttpPorts As Integer() = {8080, 8088, 8888, 8000, 8008, 8081, 8082, 8083, 8084, 8085, 8086, 8087, 8089, 8090}

        ''' <summary>HTTP port SharpPXE was given by <see cref="WritePxeSettings"/>, used for boot.ipxe.</summary>
        Private m_pxeHttpPort As Integer = DefaultPxeHttpPort

        ''' <summary>The SharpPXE of the package fills in {http} in SharpPXE.ini too. Older ones only do it in scripts.</summary>
        Private m_pxeFillsInHttp As Boolean

        ''' <summary>
        ''' Keeps <paramref name="configuredPort"/> when it is free, or returns the first free port
        ''' of a fixed list. <paramref name="reason"/> tells why the configured port was not kept
        ''' (Nothing when it was).
        ''' </summary>
        ''' <exception cref="InvalidOperationException">No port of the list is free.</exception>
        Public Shared Function ChoosePxeHttpPort(configuredPort As Integer, ByRef reason As String) As Integer
            reason = Nothing
            Dim why As String = Nothing
            If Array.IndexOf(ReservedPorts, configuredPort) >= 0 Then
                reason = Loc.Format("PortBelongsSDSServer.Message", configuredPort)
            ElseIf Not IsTcpPortTaken(configuredPort, why) Then
                Return configuredPort
            Else
                reason = Loc.Format("PortUse.Label", configuredPort, why)
            End If

            For Each candidate As Integer In FallbackPxeHttpPorts
                If candidate = configuredPort OrElse Array.IndexOf(ReservedPorts, candidate) >= 0 Then Continue For
                If Not IsTcpPortTaken(candidate, why) Then Return candidate
            Next
            Throw New InvalidOperationException(Loc.Format("SharpPXECannotServeHTTPNone.Message", reason, String.Join(", ", FallbackPxeHttpPorts)))
        End Function

        ''' <summary>
        ''' True when a program listens on the TCP port (IIS, through HTTP.sys, shows up here while it
        ''' runs) or when IIS has a site bound to it and starts with Windows, so it would take the port
        ''' back at the next restart even though it is stopped now.
        ''' </summary>
        Private Shared Function IsTcpPortTaken(port As Integer, ByRef reason As String) As Boolean
            reason = Nothing
            For Each listener As IPEndPoint In IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners()
                If listener.Port = port Then
                    reason = Loc.Format("ProgramListens.Label", listener)
                    Return True
                End If
            Next

            Dim site As String = FindIisSiteOnPort(port)
            If site IsNot Nothing Then
                reason = Loc.Format("IISSiteBoundIISStarts.Message", site)
                Return True
            End If
            Return False
        End Function

        ''' <summary>
        ''' Name of an IIS site with an http binding on <paramref name="port"/>, when the World Wide Web
        ''' Publishing Service (W3SVC) is installed and not disabled; otherwise Nothing.
        ''' </summary>
        Private Shared Function FindIisSiteOnPort(port As Integer) As String
            Try
                Using w3svc As New ServiceController("W3SVC")
                    If w3svc.StartType = ServiceStartMode.Disabled Then Return Nothing
                End Using
            Catch ex As InvalidOperationException
                Return Nothing ' IIS is not installed.
            End Try

            ' A 32-bit process sees SysWOW64 under System32, which has no IIS configuration.
            Dim systemFolder As String = If(Environment.Is64BitOperatingSystem AndAlso Not Environment.Is64BitProcess,
                                      Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Sysnative"),
                                      Environment.SystemDirectory)
            Dim config As String = Path.Combine(systemFolder, "inetsrv", "config", "applicationHost.config")
            If Not File.Exists(config) Then Return Nothing

            Try
                Dim document As XDocument = XDocument.Load(config)
                For Each siteElement As XElement In document.Descendants("site")
                    For Each binding As XElement In siteElement.Descendants("binding")
                        If Not String.Equals(CStr(binding.Attribute("protocol")), "http", StringComparison.OrdinalIgnoreCase) Then Continue For
                        ' bindingInformation is "address:port:host header".
                        Dim parts As String() = If(CStr(binding.Attribute("bindingInformation")), "").Split(":"c)
                        Dim bound As Integer
                        If parts.Length >= 2 AndAlso Integer.TryParse(parts(parts.Length - 2), bound) AndAlso bound = port Then
                            Return If(CStr(siteElement.Attribute("name")), Loc("Unnamed.Label"))
                        End If
                    Next
                Next
            Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException OrElse TypeOf ex Is Xml.XmlException
                Trace.TraceWarning("Could not read {0}: {1}", config, ex.Message)
            End Try
            Return Nothing
        End Function

        ''' <summary>
        ''' Makes the addresses of this server in [boot] and [mac] (iPXE script, UEFI HTTP Boot files, per-machine
        ''' scripts) {http}, which SharpPXE fills in with its port. An older SharpPXE gets the port itself; port 80
        ''' leaves the address without one.
        ''' Comments are left alone.
        ''' </summary>
        Private Shared Function SetPortInBootUrls(lines As List(Of String), port As Integer, fillsInHttp As Boolean) As Integer
            Dim origin As String = If(fillsInHttp, "{http}", "http://{server}" & If(port = DefaultPxeHttpPort, "", ":" & port.ToString()))
            Dim pattern As New Regex("(http://\{server\}(:\d+)?|\{http\})(?=/|$|\s)", RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant)
            Dim changed As Integer = 0
            Dim current As String = ""
            For i As Integer = 0 To lines.Count - 1
                Dim line As String = lines(i).Trim()
                If line.StartsWith("[") AndAlso line.EndsWith("]") Then
                    current = line.Substring(1, line.Length - 2).Trim()
                    Continue For
                End If
                If line.StartsWith(";") OrElse line.StartsWith("#") OrElse line.IndexOf("="c) < 0 Then Continue For
                If Not String.Equals(current, "boot", StringComparison.OrdinalIgnoreCase) AndAlso Not String.Equals(current, "mac", StringComparison.OrdinalIgnoreCase) Then Continue For
                Dim updated As String = pattern.Replace(lines(i), origin)
                If updated <> lines(i) Then
                    lines(i) = updated
                    changed += 1
                End If
            Next
            Return changed
        End Function

#End Region

#Region "TFTP port"

        ''' <summary>TFTP port. PXE firmware always asks there, so unlike the HTTP port it cannot move.</summary>
        Public Const TftpPort As Integer = 69

        Private Const WdsServiceName As String = "WDSServer"

        ''' <summary>
        ''' What keeps SharpPXE from UDP port 69, or Nothing when nothing does: Windows Deployment
        ''' Services running, another program listening on the port, or WDS stopped but set to start
        ''' with Windows (it takes the port back at the next restart).
        ''' </summary>
        ''' <remarks>
        ''' A SharpPXE that runs now holds the port itself, so other listeners are only reported while
        ''' it is stopped. The wizard stops it in its first step.
        ''' </remarks>
        Public Shared Function DescribeTftpConflict() As String
            If ServiceRunning(WdsServiceName) Then Return Loc("WindowsDeploymentServicesWDSServerRunning.Message")

            If Not ServiceRunning(PxeServiceName) AndAlso Process.GetProcessesByName("SharpPXE").Length = 0 Then
                For Each listener As IPEndPoint In IPGlobalProperties.GetIPGlobalProperties().GetActiveUdpListeners()
                    If listener.Port = TftpPort Then Return Loc.Format("AnotherProgramListensUDP.Label", listener)
                Next
            End If

            Try
                Using wds As New ServiceController(WdsServiceName)
                    If wds.StartType = ServiceStartMode.Automatic Then Return Loc("WindowsDeploymentServicesWDSServerStopped.Message")
                End Using
            Catch ex As InvalidOperationException
                ' WDS is not installed.
            End Try
            Return Nothing
        End Function

#End Region

        Private Sub WritePxeSettings()
            Dim ini As String = Path.Combine(PxeCoreFolder, "SharpPXE.ini")
            Dim lines As List(Of String) = If(File.Exists(ini), File.ReadAllLines(ini).ToList(), New List(Of String) From {"[server]"})
            SetIniValue(lines, "server", "mode", If(m_options.PxeMode = PxeAnswerMode.ProxyDhcp, "proxy", "off"))
            SetIniValue(lines, "server", "bind", If(m_options.BindAddress, ""))

            ' SharpPXE was stopped in the first step, so a listener on its port is another program
            ' (typically IIS on port 80). Move to a free port and tell the boot addresses about it.
            Dim configured As Integer
            If Not Integer.TryParse(GetIniValue(lines, "server", "http_port"), configured) OrElse configured <= 0 OrElse configured > 65535 Then configured = DefaultPxeHttpPort
            Dim reason As String = Nothing
            m_pxeHttpPort = ChoosePxeHttpPort(configured, reason)
            If reason IsNot Nothing Then Log(Loc.Format("SharpPXEHTTPPortChanges.Message", configured, m_pxeHttpPort, reason))
            SetIniValue(lines, "server", "http_port", m_pxeHttpPort.ToString())
            Dim urls As Integer = SetPortInBootUrls(lines, m_pxeHttpPort, m_pxeFillsInHttp)
            Log(String.Format("  http_port={0}{1}", m_pxeHttpPort, If(urls > 0, Loc.Format("BootAddressEsBootMac.Message", urls), "")))
            Dim tftpConflict As String = DescribeTftpConflict()
            If tftpConflict IsNot Nothing Then
                Log(Loc.Format("WARNINGSharpPXENeedsPortTFTP.Message", tftpConflict))
            End If
            ' The service has no console: give it a log file SDS Manager and the SharpPXE GUI can follow.
            If m_options.PxeAsService AndAlso GetIniValue(lines, "server", "log") Is Nothing Then SetIniValue(lines, "server", "log", "SharpPXE.log")
            File.WriteAllLines(ini, lines)
            Log(Loc.Format("ModeBind.Label", If(m_options.PxeMode = PxeAnswerMode.ProxyDhcp, "proxy", "off"), If(String.IsNullOrEmpty(m_options.BindAddress), Loc("AllAdapters.Label"), m_options.BindAddress)))
        End Sub

        ''' <summary>Changes one key of an INI file in place, keeping comments and every other line.</summary>
        Private Shared Sub SetIniValue(lines As List(Of String), section As String, key As String, value As String)
            Dim current As String = ""
            Dim sectionEnd As Integer = -1
            For i As Integer = 0 To lines.Count - 1
                Dim line As String = lines(i).Trim()
                If line.StartsWith("[") AndAlso line.EndsWith("]") Then
                    If String.Equals(current, section, StringComparison.OrdinalIgnoreCase) Then Exit For
                    current = line.Substring(1, line.Length - 2).Trim()
                    If String.Equals(current, section, StringComparison.OrdinalIgnoreCase) Then sectionEnd = i + 1
                    Continue For
                End If
                If Not String.Equals(current, section, StringComparison.OrdinalIgnoreCase) Then Continue For
                If line.Length > 0 AndAlso Not line.StartsWith(";") AndAlso Not line.StartsWith("#") Then sectionEnd = i + 1
                Dim eq As Integer = line.IndexOf("="c)
                If eq > 0 AndAlso Not line.StartsWith(";") AndAlso Not line.StartsWith("#") AndAlso String.Equals(line.Substring(0, eq).Trim(), key, StringComparison.OrdinalIgnoreCase) Then
                    lines(i) = key & "=" & value
                    Exit Sub
                End If
            Next
            If sectionEnd < 0 Then
                lines.Add("")
                lines.Add("[" & section & "]")
                lines.Add(key & "=" & value)
            Else
                lines.Insert(sectionEnd, key & "=" & value)
            End If
        End Sub

        Private Shared Function GetIniValue(lines As List(Of String), section As String, key As String) As String
            Dim current As String = ""
            For Each raw As String In lines
                Dim line As String = raw.Trim()
                If line.StartsWith("[") AndAlso line.EndsWith("]") Then
                    current = line.Substring(1, line.Length - 2).Trim()
                ElseIf String.Equals(current, section, StringComparison.OrdinalIgnoreCase) AndAlso Not line.StartsWith(";") AndAlso Not line.StartsWith("#") Then
                    Dim eq As Integer = line.IndexOf("="c)
                    If eq > 0 AndAlso String.Equals(line.Substring(0, eq).Trim(), key, StringComparison.OrdinalIgnoreCase) Then Return line.Substring(eq + 1).Trim()
                End If
            Next
            Return Nothing
        End Function

        ''' <summary>
        ''' SharpPXE fills in {http}, its address and port, each time it serves boot.ipxe, so the script needs no copy for
        ''' this server. Scripts of older DISMTools versions, which SDS Manager filled in from boot.ipxe.tmpl, change to that.
        ''' </summary>
        Private Sub PrepareBootScript()
            Dim script As String = Path.Combine(PxeCoreFolder, "files", "boot.ipxe")
            Dim template As String = script & ".tmpl"
            If File.Exists(script) Then
                Dim current As String = File.ReadAllText(script)
                Dim source As String = current
                If File.Exists(template) AndAlso Not HasPlaceholder(current) Then source = File.ReadAllText(template)
                Dim text As String = UseSharpPxePlaceholders(source)
                If text <> current Then File.WriteAllText(script, text, New UTF8Encoding(False))
                If HasPlaceholder(text) Then Log(Loc("BootIpxeFilledIn.Message"))
                File.Delete(template)
            Else
                Log(Loc("NoBootIpxe.Message"))
            End If
            ' For later updates (see ServerUpdater): the boot files that are as DISMTools ships them.
            Dim ipxe As String = FindSibling(m_options.PackageFolder, "ipxe")
            If ipxe IsNot Nothing Then ServerUpdater.SaveBootBaseline(ipxe, PxeCoreFolder)
            Log(Loc.Format("WinPEDownloadedHttp.Label", BootOrigin()))
        End Sub

        Private Shared Function HasPlaceholder(script As String) As Boolean
            Return script.Contains(AddressPlaceholder) OrElse script.IndexOf("{http}", StringComparison.OrdinalIgnoreCase) >= 0 OrElse script.IndexOf("{server}", StringComparison.OrdinalIgnoreCase) >= 0
        End Function

        ''' <summary>
        ''' An iPXE script with the placeholders of SharpPXE in place of the one SDS Manager used to fill in. An address of
        ''' this server without a port becomes {http}, which has the port.
        ''' </summary>
        Friend Shared Function UseSharpPxePlaceholders(script As String) As String
            Dim text As String = script.Replace("http://" & AddressPlaceholder, "{http}").Replace(AddressPlaceholder, "{server}")
            Return Regex.Replace(text, "http://\{server\}(?=/|\s|$)", "{http}", RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant)
        End Function

        ''' <summary>The address clients download from, with the port of SharpPXE when it is not 80.</summary>
        Private Function BootOrigin() As String
            Dim host As String = m_options.BootServerAddress
            If String.IsNullOrWhiteSpace(host) Then host = "127.0.0.1"
            If host.Contains(":") Then host = "[" & host & "]"
            Return host & If(m_pxeHttpPort = DefaultPxeHttpPort, "", ":" & m_pxeHttpPort.ToString())
        End Function

        ''' <summary>
        ''' Gives the DHCP Server role of this computer the boot files of SharpPXE.ini. A failure is only logged: the rest
        ''' of the server works without it, and an administrator can set the options by hand.
        ''' </summary>
        Private Sub ConfigureDhcp()
            Dim lines As List(Of String) = File.ReadAllLines(Path.Combine(PxeCoreFolder, "SharpPXE.ini")).ToList()
            Dim scriptUrl As String = GetIniValue(lines, "boot", "ipxe")
            If String.IsNullOrEmpty(scriptUrl) Then scriptUrl = "{http}/boot.ipxe"
            scriptUrl = Regex.Replace(scriptUrl, "\{http\}", "http://" & BootOrigin(), RegexOptions.IgnoreCase)
            scriptUrl = Regex.Replace(scriptUrl, "\{server\}", m_options.BootServerAddress, RegexOptions.IgnoreCase)
            Try
                DhcpBootSetup.Apply(m_options.BootServerAddress, scriptUrl, BootFile(lines, "bios"), BootFile(lines, "uefi_x64"), BootFile(lines, "uefi_ia32"), BootFile(lines, "uefi_arm64"),
                                    If(String.IsNullOrEmpty(m_options.DataFolder), DefaultDataFolder(), m_options.DataFolder), Sub(line As String) Log("  " & line))
            Catch ex As Exception When TypeOf ex Is InvalidOperationException OrElse TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException OrElse TypeOf ex Is System.ComponentModel.Win32Exception
                Log("  " & Loc.Format("WarningDhcpNotSetUp.Message", ex.Message, m_options.BootServerAddress, scriptUrl))
            End Try
        End Sub

        ''' <summary>A boot file of SharpPXE.ini, Nothing when it is not set or is not in the files folder.</summary>
        Private Function BootFile(lines As List(Of String), key As String) As String
            Dim name As String = GetIniValue(lines, "boot", key)
            If String.IsNullOrEmpty(name) OrElse Not File.Exists(Path.Combine(PxeCoreFolder, "files", name)) Then Return Nothing
            Return name
        End Function

        ''' <summary>Creates the boot image, and the boot files that go with it, where the clients get them.</summary>
        Private Sub CreateBootImage()
            Dim target As String = ServerHost.BootImagePath(PxeCoreFolder)
            Dim texts As SectionLocalizer = LocalizationService.ForSection("BootImageCreateDialog")
            Dim last As String = Nothing
            Dim progress As New CallbackProgress(Of DtpeProgress)(
                Sub(p As DtpeProgress)
                    Dim text As String = texts("Step" & p.Step & ".Label")
                    If p.Step <> last Then Log("  " & text)
                    last = p.Step
                    ReportStepProgress(p.Percent / 100.0, text)
                End Sub)
            DtpeImageBuilder.CreateInPlace(m_options.CreateBootImageWith, target, m_options.BootImageDrivers, Path.Combine(Path.GetTempPath(), "SDSMAN_DTPE.log"), progress, m_cancellationToken)
            m_options.BootImage = target
        End Sub

        ''' <summary>Reports on the thread of the work, in order, unlike <see cref="Progress(Of T)"/>.</summary>
        Private NotInheritable Class CallbackProgress(Of T)
            Implements IProgress(Of T)

            Private ReadOnly m_callback As Action(Of T)

            Public Sub New(callback As Action(Of T))
                m_callback = callback
            End Sub

            Public Sub Report(value As T) Implements IProgress(Of T).Report
                m_callback(value)
            End Sub
        End Class

        Private Sub CopyBootImage()
            ' Same place SDS Manager replaces it later (follows root= of SharpPXE.ini).
            Dim target As String = ServerHost.BootImagePath(PxeCoreFolder)
            Dim winpe As String = Path.GetDirectoryName(target)
            Directory.CreateDirectory(winpe)
            Dim imageName As String = Path.GetFileName(target)

            ' Shares of the step: copy 0-40 %, mount 40-75 %, extract files 75-80 %, unmount 80-100 %.
            DismApi.Initialize(DismLogLevel.LogErrorsWarnings)
            Try
                ' A mount of the target left by a run that crashed would lock the file.
                ReleaseMounts(target)

                If Not String.Equals(Path.GetFullPath(m_options.BootImage), target, StringComparison.OrdinalIgnoreCase) Then
                    Log(String.Format("  {0} -> {1}", m_options.BootImage, target))
                    CopyFileWithProgress(m_options.BootImage, target, 0.0, 0.4, "Copying " & Path.GetFileName(m_options.BootImage))
                End If

                ' wimboot also needs the BCD and boot.sdi of that WinPE.
                Dim mount As String = Path.Combine(Path.GetTempPath(), "SdsPrepMount_" & Guid.NewGuid().ToString("N").Substring(0, 8))
                Directory.CreateDirectory(mount)
                Dim mounted As Boolean = False
                Dim marked As Boolean = False
                ' A file that came from a disc is read-only, and would not be mounted for changes.
                File.SetAttributes(target, File.GetAttributes(target) And Not FileAttributes.ReadOnly)
                Try
                    Log(Loc.Format("MountingIndex1.Message", imageName))
                    DismApi.MountImage(target, mount, 1, False, DismCallback(0.4, 0.35, "Mounting " & imageName))
                    mounted = True
                    ReportStepProgress(0.75, Loc.Format("TakingBootFiles.Label", imageName))
                    For Each name As String In BootImageMarker.BootFiles
                        Dim source As String = Path.Combine(mount, "Windows", "Boot", "DVD", "EFI", name)
                        If File.Exists(source) Then
                            File.Copy(source, Path.Combine(winpe, name), True)
                            Log(Loc.Format("CopiedImage.Message", name))
                        Else
                            Log(Loc.Format("WARNINGImageHasNo.Message", name))
                        End If
                    Next
                    marked = BootImageMarker.AddTo(mount)
                    If marked Then Log(Loc("SdsMarkerAdded.Message"))
                Catch ex As DismException
                    Throw New InvalidOperationException(Loc.Format("DISMCouldNotMount0x.Label", imageName, ex.Message, ex.ErrorCode), ex)
                Finally
                    ' A mount that was stopped or failed halfway can still be registered: release it too.
                    If mounted OrElse IsMountedAt(mount) Then
                        Log(Loc.Format("Unmounting.Message", imageName))
                        Try
                            ' Only the marker is worth saving. Not cancellable, so the image is never left mounted.
                            DismApi.UnmountImage(mount, marked, DismCallback(0.8, 0.2, "Unmounting " & imageName, False))
                        Catch ex As DismException
                            ' Reported, not thrown: an error from the steps above matters more.
                            Log(Loc.Format("WARNINGDISMCouldNotUnmount.Message", mount, ex.Message))
                        End Try
                    End If
                    ' Not recursive: a folder that still holds a mounted image must never be emptied.
                    Try
                        Directory.Delete(mount, False)
                    Catch ex As IOException
                        Log(Loc.Format("CouldNotRemoveMountFolder.Message", mount, ex.Message))
                    End Try
                End Try
            Finally
                DismApi.Shutdown()
            End Try
            ReportStepProgress(1.0, Nothing)
        End Sub

        ''' <summary>
        ''' A DISM progress callback that maps DISM's Current/Total onto [start, start + share] of the
        ''' step. When cancellable, a stop request cancels the DISM operation.
        ''' </summary>
        Private Function DismCallback(start As Double, share As Double, action As String, Optional cancellable As Boolean = True) As DismProgressCallback
            Return Sub(progress As DismProgress)
                       ReportPart(start, share, progress.Current, progress.Total, action)
                       If cancellable AndAlso m_cancellationToken.IsCancellationRequested Then progress.Cancel = True
                   End Sub
        End Function

        ''' <summary>True when DISM has an image mounted at folder (DismApi must be initialized).</summary>
        Private Shared Function IsMountedAt(folder As String) As Boolean
            Try
                Return DismApi.GetMountedImages().Any(Function(i As DismMountedImageInfo) String.Equals(Path.GetFullPath(i.MountPath).TrimEnd("\"c), Path.GetFullPath(folder).TrimEnd("\"c), StringComparison.OrdinalIgnoreCase))
            Catch ex As DismException
                Return False
            End Try
        End Function

        ''' <summary>Unmounts, discarding changes, every mount of image (DismApi must be initialized).</summary>
        Private Sub ReleaseMounts(image As String)
            For Each info As DismMountedImageInfo In DismApi.GetMountedImages()
                If Not String.Equals(Path.GetFullPath(info.ImageFilePath), image, StringComparison.OrdinalIgnoreCase) Then Continue For
                Log(Loc.Format("StillMountedUnmountingWithoutSaving.Message", image, info.MountPath, info.MountStatus.ToString()))
                DismApi.UnmountImage(info.MountPath, False, DismCallback(0, 0, Loc("ReleasingEarlierMount.Label"), False))
            Next
        End Sub

        ''' <summary>Copies a file in 1 MB blocks, reporting progress as [start, start + share] of the step.</summary>
        Private Sub CopyFileWithProgress(source As String, target As String, start As Double, share As Double, action As String)
            Dim temporary As String = target & ".new"
            Try
                Using input As New FileStream(source, FileMode.Open, FileAccess.Read, FileShare.Read, 1 << 20)
                    Using output As New FileStream(temporary, FileMode.Create, FileAccess.Write, FileShare.None, 1 << 20)
                        Dim buffer((1 << 20) - 1) As Byte
                        Dim copied As Long = 0
                        Do
                            m_cancellationToken.ThrowIfCancellationRequested()
                            Dim read As Integer = input.Read(buffer, 0, buffer.Length)
                            If read = 0 Then Exit Do
                            output.Write(buffer, 0, read)
                            copied += read
                            ReportPart(start, share, copied, input.Length, action)
                        Loop
                    End Using
                End Using
                ' Swap only a complete copy in: a stopped copy leaves the old boot image alone.
                If File.Exists(target) Then File.Delete(target)
                File.Move(temporary, target)
            Finally
                If File.Exists(temporary) Then File.Delete(temporary)
            End Try
        End Sub

        ''' <summary>
        ''' What New-SdsCertificate.ps1 did, natively: make or pick the certificate, export its public
        ''' part, and store its thumbprint for the server and the Web Console. Both are stopped at this
        ''' point, so they load it when they start a few steps later.
        ''' </summary>
        Private Sub ConfigureHttps()
            Dim thumbprint As String = Nothing
            Select Case m_options.Https
                Case HttpsMode.None
                    Log(Loc("HTTPOnlyPasswordSignThen.Message"))

                Case HttpsMode.CreateSelfSigned
                    Dim location As StoreLocation = m_options.CertificateLocation
                    If m_options.RemovePreviousCertificates Then
                        For Each old As String In SdsCertificates.RemovePreviousSelfSigned(location)
                            Log(Loc.Format("RemovedPreviousSelfSignedCertificate.Message", old))
                        Next
                    End If
                    Dim dnsNames As New List(Of String)()
                    Dim addresses As New List(Of String)()
                    SdsCertificates.GetDefaultNames(dnsNames, addresses)
                    Using certificate As X509Certificate2 = SdsCertificates.CreateSelfSigned(location, dnsNames, addresses)
                        thumbprint = certificate.Thumbprint
                        Log(Loc.Format("CreatedMy.Label", SdsCertificates.SelfSignedSubject, location))
                        Log(Loc.Format("Thumbprint.Label", thumbprint))
                        Log(Loc.Format("Valid.Label", certificate.NotBefore, certificate.NotAfter))
                        Log(Loc.Format("Covers.Label", String.Join(", ", dnsNames.Concat(addresses))))
                        Dim cer As String = Path.Combine(ServerFolder, "SdsServer.cer")
                        SdsCertificates.ExportPublic(certificate, cer)
                        Log(Loc.Format("PublicCertificateImportClientComputers.Message", cer))
                    End Using

                Case HttpsMode.Existing
                    Using certificate As X509Certificate2 = SdsCertificates.Open(m_options.CertificateThumbprint, m_options.CertificateLocation)
                        If certificate Is Nothing Then Throw New InvalidOperationException(Loc.Format("CertificateNoLongerMy.Message", m_options.CertificateThumbprint, m_options.CertificateLocation))
                        If Not SdsCertificates.IsUsable(certificate) Then Throw New InvalidOperationException(Loc("ChosenCertificateCannotUsedHTTPS.Message"))
                        thumbprint = certificate.Thumbprint
                        Log(Loc.Format("UsingMyExpires.Message", certificate.GetNameInfo(X509NameType.SimpleName, False), m_options.CertificateLocation, certificate.NotAfter))
                        Log(Loc.Format("Thumbprint.Label", thumbprint))
                    End Using
            End Select
            WriteHttpsSettings(thumbprint)
        End Sub

        ''' <summary>
        ''' Thumbprint, or HTTP only, in both appsettings.json files. Without a thumbprint the server
        ''' would still pick the newest CN=SDS Server HTTPS certificate, so HTTP only also turns the
        ''' HTTPS endpoint off (Sds:HttpsPort 0, and Https false for the Web Console).
        ''' </summary>
        Private Sub WriteHttpsSettings(thumbprint As String)
            Dim serverFile As String = Path.Combine(ServerFolder, "appsettings.json")
            Dim server As JObject = If(File.Exists(serverFile), JObject.Parse(File.ReadAllText(serverFile)), New JObject())
            Dim sds As JObject = TryCast(server("Sds"), JObject)
            If sds Is Nothing Then
                sds = New JObject()
                server("Sds") = sds
            End If
            If thumbprint Is Nothing Then
                sds("HttpsCertificateThumbprint") = ""
                sds("HttpsPort") = 0
            Else
                sds("HttpsCertificateThumbprint") = thumbprint
                ' An earlier "HTTP only" turned the port off: back to the default (8352).
                Dim port As JToken = sds("HttpsPort")
                If port IsNot Nothing AndAlso port.Type = JTokenType.Integer AndAlso CInt(port) = 0 Then sds.Remove("HttpsPort")
            End If
            File.WriteAllText(serverFile, server.ToString(Formatting.Indented))
            Log(Loc.Format("Stored.Label", serverFile))

            Dim webFile As String = Path.Combine(WebFolder, "appsettings.json")
            If File.Exists(webFile) Then
                Dim web As JObject = JObject.Parse(File.ReadAllText(webFile))
                web("HttpsCertificateThumbprint") = If(thumbprint, "")
                If thumbprint Is Nothing Then
                    web("Https") = False
                Else
                    web.Remove("Https")
                End If
                File.WriteAllText(webFile, web.ToString(Formatting.Indented))
                Log(Loc.Format("Stored.Label", webFile))
            End If

            If thumbprint IsNot Nothing AndAlso m_options.CertificateLocation = StoreLocation.CurrentUser AndAlso m_options.SdsAsService Then
                Log(Loc("WARNINGCertificateYourOwnStore.Message"))
            End If
        End Sub

        Private Sub RegisterServices()
            Dim sdsExe As String = Path.Combine(ServerFolder, "SdsServer.exe")
            If m_options.SdsAsService Then
                Dim binPath As String = """" & sdsExe & """"
                ' Delayed: while Windows starts, a slow computer can take longer than the 30 seconds a service gets to
                ' answer, and Windows does not try again.
                If ServiceExists(SdsServiceName) Then
                    RunTool("sc.exe", String.Format("config {0} binPath= ""{1}"" start= delayed-auto DisplayName= ""{2}""", SdsServiceName, binPath.Replace("""", "\"""), SdsServiceDisplayName))
                Else
                    RunTool("sc.exe", String.Format("create {0} binPath= ""{1}"" start= delayed-auto DisplayName= ""{2}""", SdsServiceName, binPath.Replace("""", "\"""), SdsServiceDisplayName))
                End If
                RunTool("sc.exe", String.Format("description {0} ""Deploys Windows images to network-booted computers (SDS REST API).""", SdsServiceName), Nothing, True)
                RunTool("sc.exe", String.Format("failure {0} reset= 86400 actions= restart/5000/restart/5000/restart/30000", SdsServiceName), Nothing, True)
            Else
                RemoveService(SdsServiceName)
            End If

            Dim pxeExe As String = Path.Combine(PxeCoreFolder, "SharpPXE.exe")
            If m_options.PxeAsService Then
                ' SharpPXE registers itself (service, recovery and firewall rule); re-install to pick up a new path.
                If ServiceExists(PxeServiceName) Then RunTool(pxeExe, "--uninstall", PxeCoreFolder, True)
                RunTool(pxeExe, String.Format("--install --config ""{0}""", Path.Combine(PxeCoreFolder, "SharpPXE.ini")), PxeCoreFolder)
                ' SharpPXE registers itself under a name of its own.
                RunTool("sc.exe", String.Format("config {0} DisplayName= ""{1}""", PxeServiceName, PxeServiceDisplayName))
            Else
                If ServiceExists(PxeServiceName) Then RunTool(pxeExe, "--uninstall", PxeCoreFolder, True)
                RunTool(pxeExe, "--firewall", PxeCoreFolder, True)
            End If
        End Sub

        Private Sub RemoveService(name As String)
            If Not ServiceExists(name) Then Exit Sub
            Log(Loc.Format("RemovingServiceProgramStartedAs.Message", name))
            RunTool("sc.exe", "delete " & name, Nothing, True)
        End Sub

        Private Sub StartServers()
            StartOne(SdsServiceName, m_options.SdsAsService, Path.Combine(ServerFolder, "SdsServer.exe"))
            StartOne(PxeServiceName, m_options.PxeAsService, Path.Combine(PxeCoreFolder, "SharpPXE.exe"))
        End Sub

        Private Sub StartOne(serviceName As String, asService As Boolean, exe As String)
            If asService Then
                Using controller As New ServiceController(serviceName)
                    If controller.Status <> ServiceControllerStatus.Running Then
                        Log(Loc.Format("StartingService.Message", serviceName))
                        controller.Start()
                        controller.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(60))
                    End If
                End Using
            Else
                Log(Loc.Format("StartingMinimizedConsole.Message", exe))
                Process.Start(New ProcessStartInfo(exe) With {.WorkingDirectory = Path.GetDirectoryName(exe), .WindowStyle = ProcessWindowStyle.Minimized, .UseShellExecute = True}).Dispose()
            End If
        End Sub

        Private Sub WriteMarker()
            ' Says that SDS was set up on this machine (see LocalServer.Find).
            File.WriteAllText(Path.Combine(m_options.RemoteInstallFolder, LocalServer.MarkerFileName), "SDS" & Environment.NewLine)
        End Sub

        Private Async Function ApplyPolicyAsync(cancellationToken As CancellationToken) As Task
            Dim endpoint As New SdsServerEndpoint("localhost", False, ApiPort)
            Using client As New SdsRestClient(endpoint, SdsAuthMode.Windows, Nothing, TimeSpan.FromSeconds(10))
                Dim api As New SdsApi(client)
                ' The first start creates the database, shares and groups: give it time.
                Dim settings As JObject = Nothing
                Dim lastError As String = Nothing
                Dim deadline As DateTime = DateTime.UtcNow.AddMinutes(2)
                Log(Loc.Format("WaitingSDSServerAnswerPort.Message", ApiPort))
                Do
                    cancellationToken.ThrowIfCancellationRequested()
                    Try
                        settings = Await api.GetSettingsAsync()
                    Catch ex As Exception
                        lastError = ex.Message
                    End Try
                    If settings IsNot Nothing OrElse DateTime.UtcNow > deadline Then Exit Do
                    Await Task.Delay(3000, cancellationToken)
                Loop
                If settings Is Nothing Then Throw New TimeoutException(Loc.Format("SDSServerDidNotAnswer.Message", lastError))

                settings("responsePolicy") = m_options.ResponsePolicy
                settings("requireApprovalForUnknown") = m_options.RequireApproval
                If Not String.IsNullOrWhiteSpace(m_options.PendingMessage) Then settings("pendingMessage") = m_options.PendingMessage
                Await api.SaveSettingsAsync(settings)
                Log(Loc.Format("ResponsePolicy.Label", m_options.ResponsePolicy, If(m_options.ResponsePolicy = "All" AndAlso m_options.RequireApproval, Loc("UnknownComputersNeedApproval.Label"), "")))
            End Using
        End Function

        ''' <summary>Runs a tool, logging its output. Throws when it fails, unless optional.</summary>
        Private Sub RunTool(fileName As String, arguments As String, Optional workingDirectory As String = Nothing, Optional isOptional As Boolean = False)
            Log("  > " & Path.GetFileName(fileName) & " " & arguments)
            Dim info As New ProcessStartInfo(fileName, arguments) With {
                .UseShellExecute = False,
                .CreateNoWindow = True,
                .RedirectStandardOutput = True,
                .RedirectStandardError = True,
                .WorkingDirectory = If(workingDirectory, Environment.SystemDirectory)}
            Using p As Process = Process.Start(info)
                AddHandler p.OutputDataReceived, Sub(sender As Object, e As DataReceivedEventArgs) LogToolLine(e.Data)
                AddHandler p.ErrorDataReceived, Sub(sender As Object, e As DataReceivedEventArgs) LogToolLine(e.Data)
                p.BeginOutputReadLine()
                p.BeginErrorReadLine()
                p.WaitForExit()
                If p.ExitCode <> 0 Then
                    Dim message As String = Loc.Format("EndedCode.Message", Path.GetFileName(fileName), p.ExitCode)
                    If Not isOptional Then Throw New InvalidOperationException(message)
                    Log("    " & message)
                End If
            End Using
        End Sub

        Private Sub LogToolLine(line As String)
            If Not String.IsNullOrWhiteSpace(line) Then Log("    " & line.TrimEnd())
        End Sub

#End Region

    End Class

End Namespace
