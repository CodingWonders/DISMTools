Imports System.IO
Imports System.Text
Imports System.Threading
Imports Microsoft.Win32

Namespace Services

    ''' <summary>What creating a DTPE boot image needs and this computer may not have.</summary>
    Public Enum DtpeRequirement
        ''' <summary>Windows 10, Windows Server 2016 or later.</summary>
        Windows10
        ''' <summary>The Preinstallation Environment Helper of DISMTools.</summary>
        PeHelper
        ''' <summary>The Deployment Tools of the Windows ADK.</summary>
        DeploymentTools
        ''' <summary>The Windows PE add-on of the Windows ADK, for 64-bit computers.</summary>
        WindowsPE
        ''' <summary>Windows PowerShell 5, which the PE Helper is written for.</summary>
        PowerShell5
    End Enum

    ''' <summary>Where the creation of a boot image stands.</summary>
    Public NotInheritable Class DtpeProgress
        Public Property Percent As Integer
        ''' <summary>The step of the PE Helper, such as PACKAGES.</summary>
        Public Property [Step] As String
    End Class

    ''' <summary>
    ''' Creates the boot image of a server with the PE Helper of DISMTools (its StartSDSGen command) and the Windows ADK:
    ''' the DISMTools Preinstallation Environment (DTPE) with the SDS marker, without the rest of a disc image.
    ''' </summary>
    Public NotInheritable Class DtpeImageBuilder

        Private Const ScriptName As String = "PE_Helper.ps1"
        ''' <summary>boot.ipxe starts Windows PE with the 64-bit wimboot.</summary>
        Private Const Architecture As String = "amd64"

        Private Sub New()
        End Sub

        ''' <summary>
        ''' The PE Helper of the DISMTools that has SDS Manager in Tools\SDSMAN, or the one that has the server packages in
        ''' packageFolder (PE_Helper\pxehelpers\sds\sdsserver). Nothing when there is none that can make images for SDS.
        ''' </summary>
        Public Shared Function FindHelper(Optional packageFolder As String = Nothing) As String
            Dim candidates As New List(Of String)()
            candidates.Add(Path.Combine(Application.StartupPath, "..", "..", "bin", "extps1", "PE_Helper"))
            If Not String.IsNullOrWhiteSpace(packageFolder) Then candidates.Add(Path.Combine(packageFolder.Trim(), "..", "..", ".."))
            For Each candidate As String In candidates
                Try
                    Dim script As String = Path.GetFullPath(Path.Combine(candidate, ScriptName))
                    If File.Exists(script) AndAlso File.ReadAllText(script).Contains("StartSDSGen") Then Return script
                Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException OrElse TypeOf ex Is ArgumentException OrElse TypeOf ex Is NotSupportedException
                    ' Not a folder to look in
                End Try
            Next
            Return Nothing
        End Function

        ''' <summary>What is missing to create a boot image. Empty when everything is there.</summary>
        Public Shared Function FindMissing(helper As String) As List(Of DtpeRequirement)
            Dim missing As New List(Of DtpeRequirement)()
            ' Nothing else would help on an older Windows.
            If Not WindowHelper.IsWindows10OrLater() Then
                missing.Add(DtpeRequirement.Windows10)
                Return missing
            End If
            If helper Is Nothing Then missing.Add(DtpeRequirement.PeHelper)

            ' The PE Helper takes the ADK that has the Windows PE add-on, so both parts have to be in the same one.
            Dim kits As List(Of String) = FindKits()
            If Not kits.Any(Function(kit As String) HasWindowsPE(kit) AndAlso HasDeploymentTools(kit)) Then
                If Not kits.Any(AddressOf HasDeploymentTools) Then missing.Add(DtpeRequirement.DeploymentTools)
                If Not kits.Any(AddressOf HasWindowsPE) OrElse missing.Count = 0 Then missing.Add(DtpeRequirement.WindowsPE)
            End If
            If PowerShellMajorVersion() < 5 Then missing.Add(DtpeRequirement.PowerShell5)
            Return missing
        End Function

        ''' <summary>The Assessment and Deployment Kit folders of the installed Windows Kits.</summary>
        Private Shared Function FindKits() As List(Of String)
            Dim result As New List(Of String)()
            For Each view As RegistryView In {RegistryView.Registry64, RegistryView.Registry32}
                Using machine As RegistryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view)
                    Using roots As RegistryKey = machine.OpenSubKey("SOFTWARE\Microsoft\Windows Kits\Installed Roots")
                        Dim root As String = If(roots Is Nothing, Nothing, TryCast(roots.GetValue("KitsRoot10"), String))
                        If String.IsNullOrEmpty(root) Then Continue For
                        Dim kit As String = Path.Combine(root, "Assessment and Deployment Kit")
                        If Directory.Exists(kit) AndAlso Not result.Contains(kit, StringComparer.OrdinalIgnoreCase) Then result.Add(kit)
                    End Using
                End Using
            Next
            Return result
        End Function

        Private Shared Function HasDeploymentTools(kit As String) As Boolean
            Return File.Exists(Path.Combine(kit, "Deployment Tools", Architecture, "Oscdimg", "efisys.bin"))
        End Function

        ''' <summary>Windows PE itself, and the optional components that DTPE does not work without.</summary>
        Private Shared Function HasWindowsPE(kit As String) As Boolean
            Dim root As String = Path.Combine(kit, "Windows Preinstallation Environment")
            Return File.Exists(Path.Combine(root, "copype.cmd")) AndAlso
                   File.Exists(Path.Combine(root, Architecture, "en-us", "winpe.wim")) AndAlso
                   {"WinPE-NetFx", "WinPE-WMI", "WinPE-PowerShell", "WinPE-DismCmdlets", "WinPE-StorageWMI"}.All(
                       Function(name As String) File.Exists(Path.Combine(root, Architecture, "WinPE_OCs", name & ".cab")))
        End Function

        Private Shared Function PowerShellMajorVersion() As Integer
            Using key As RegistryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\Microsoft\PowerShell\3\PowerShellEngine")
                Dim found As Version = Nothing
                If key Is Nothing OrElse Not Version.TryParse(TryCast(key.GetValue("PowerShellVersion"), String), found) Then Return 0
                Return found.Major
            End Using
        End Function

        ''' <summary>
        ''' Creates the boot image of a server where its clients get it, with the BCD and boot.sdi files that go with it. The
        ''' current image stays in use until the new one is ready, and is then kept as boot.wim.bak. See
        ''' <see cref="Create"/> for what it needs and throws.
        ''' </summary>
        ''' <param name="target">The boot image of the server (ServerHost.BootImagePath).</param>
        Public Shared Sub CreateInPlace(helper As String, target As String, includeDrivers As Boolean, logFile As String, progress As IProgress(Of DtpeProgress), cancellationToken As CancellationToken)
            Dim folder As String = Path.GetDirectoryName(target)
            Directory.CreateDirectory(folder)
            Dim temporary As String = Path.ChangeExtension(target, ".new.wim")
            Try
                Create(helper, temporary, folder, includeDrivers, logFile, progress, cancellationToken)
                If Not File.Exists(target) Then
                    File.Move(temporary, target)
                    Exit Sub
                End If
                ' A computer can be loading the current image: that takes seconds, and creating another one takes minutes.
                For attempt As Integer = 1 To 20
                    Try
                        File.Replace(temporary, target, target & ".bak", True)
                        Exit For
                    Catch ex As IOException When attempt < 20
                        Thread.Sleep(3000)
                    End Try
                Next
            Finally
                If File.Exists(temporary) Then File.Delete(temporary)
            End Try
        End Sub

        ''' <summary>
        ''' Creates the boot image. Needs administrator rights, and takes several minutes. Throws with a message fit for the
        ''' user when it fails, and <see cref="OperationCanceledException"/> when it was cancelled, which takes effect after
        ''' the current step: the PE Helper then unmounts the image and removes its files.
        ''' </summary>
        ''' <param name="bootFilesFolder">Gets the BCD and boot.sdi files of the image.</param>
        ''' <param name="logFile">Gets what the PE Helper says.</param>
        Private Shared Sub Create(helper As String, target As String, bootFilesFolder As String, includeDrivers As Boolean, logFile As String, progress As IProgress(Of DtpeProgress), cancellationToken As CancellationToken)
            Dim cancelFile As String = Path.Combine(Path.GetTempPath(), "SDSMAN_cancel_" & Guid.NewGuid().ToString("N") & ".tmp")
            Dim arguments As String = String.Format("-NoProfile -NonInteractive -ExecutionPolicy Bypass -File ""{0}"" -cmd StartSDSGen -wimPath ""{1}"" -sdsArch {2} -cancelFile ""{3}"" -bootFilesPath ""{4}""{5}",
                                                    helper, target, Architecture, cancelFile, bootFilesFolder, If(includeDrivers, " -includeSysDrivers", ""))
            Dim info As New ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "WindowsPowerShell", "v1.0", "powershell.exe"), arguments) With {
                .UseShellExecute = False,
                .CreateNoWindow = True,
                .RedirectStandardInput = True,
                .RedirectStandardOutput = True,
                .WorkingDirectory = Path.GetDirectoryName(helper)}
            Dim failure As String = Nothing
            Dim cancelled As Boolean = False
            Dim exitCode As Integer
            Try
                Using log As New StreamWriter(logFile, False, New UTF8Encoding(False))
                    Using p As Process = Process.Start(info)
                        ' Nothing it starts may wait for a key.
                        p.StandardInput.Close()
                        Using registration As CancellationTokenRegistration = cancellationToken.Register(Sub() File.WriteAllText(cancelFile, String.Empty))
                            Do
                                Dim line As String = p.StandardOutput.ReadLine()
                                If line Is Nothing Then Exit Do
                                log.WriteLine(line)
                                If Not line.StartsWith("@SDS|", StringComparison.Ordinal) Then Continue Do
                                Dim parts As String() = line.Split({"|"c}, 4)
                                Dim percent As Integer
                                If parts.Length < 3 OrElse Not Integer.TryParse(parts(1), percent) Then Continue Do
                                Select Case parts(2)
                                    Case "ERROR"
                                        If parts.Length = 4 Then failure = parts(3)
                                    Case "CANCELLED"
                                        cancelled = True
                                    Case Else
                                        progress.Report(New DtpeProgress With {.Percent = percent, .Step = parts(2)})
                                End Select
                            Loop
                        End Using
                        p.WaitForExit()
                        exitCode = p.ExitCode
                    End Using
                End Using
            Finally
                If File.Exists(cancelFile) Then File.Delete(cancelFile)
            End Try
            If cancelled Then Throw New OperationCanceledException(cancellationToken)
            If exitCode <> 0 OrElse Not File.Exists(target) Then
                Dim loc As SectionLocalizer = LocalizationService.ForSection("DtpeImageBuilder")
                Throw New InvalidOperationException(loc.Format("Failed.Message", If(failure, loc.Format("Code.Label", exitCode)), logFile))
            End If
        End Sub

    End Class

End Namespace
