Imports System.ComponentModel
Imports System.IO
Imports System.Net
Imports System.Net.NetworkInformation
Imports System.Runtime.InteropServices
Imports System.Security.Principal
Imports System.Threading
Imports Microsoft.Win32
Imports Newtonsoft.Json.Linq
Imports System.Text

Namespace Services

    ''' <summary>How the account running SDS Manager stands with the Windows Administrators group.</summary>
    Public Enum WindowsAdminState
        ''' <summary>Not a member of the Administrators group of this machine.</summary>
        NotAdministrator
        ''' <summary>A member, but SDS Manager was not started with "Run as administrator".</summary>
        NotElevated
        ''' <summary>A member, running elevated.</summary>
        Elevated
    End Enum

    ''' <summary>The parts of the server's appsettings.json (section Sds) that server options use.</summary>
    Public NotInheritable Class ServerHostConfig
        Public Property AdministratorsGroup As String = "SDS Administrators"
        Public Property OperatorsGroup As String = "SDS Operators"
        Public Property StagingRetentionHours As Integer = 24
        ''' <summary>The appsettings.json that was read, Nothing when the defaults are used.</summary>
        Public Property SourceFile As String
        ''' <summary>The deployment root (SDSREMINST) in the settings, Nothing when they were not read.</summary>
        Public Property Root As String
        ''' <summary>The data folder in the settings, Nothing when it is the default one.</summary>
        Public Property DataDirectory As String
    End Class

    ''' <summary>A member of an SDS security group.</summary>
    Public NotInheritable Class GroupMember
        Public Property Name As String
        Public Property Sid As String
        ''' <summary>User, Group, Well known group, Computer...</summary>
        Public Property Kind As String
    End Class

    ''' <summary>What the staging cleanup did.</summary>
    Public NotInheritable Class StagingCleanupResult
        Public Property BytesFreed As Long
        Public Property ItemsDeleted As Integer
        ''' <summary>Files that could not be deleted, usually because they are in use.</summary>
        Public Property ItemsSkipped As Integer
    End Class

    ''' <summary>
    ''' Work done directly on the SDS server machine, outside the REST API: things the API does
    ''' not offer (staging cleanup on demand, the PXECORE boot image, membership of the SDS
    ''' security groups). Only valid when SDS Manager runs on the server itself as a Windows
    ''' administrator.
    ''' </summary>
    Public NotInheritable Class ServerHost

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("ServerHost")

        ''' <summary>Name of the Windows service of the SDS server.</summary>
        Public Const ServiceName As String = "SDS"

        ''' <summary>Process name of the SDS server when it runs in a console.</summary>
        Public Const ProcessName As String = "SdsServer"

        ''' <summary>SharpPXE configuration file in PXECORE.</summary>
        Public Const PxeConfigFileName As String = "SharpPXE.ini"

        ''' <summary>
        ''' Boot image path under the SharpPXE root folder. The SDS boot.ipxe loads ${base}/winpe/boot.wim,
        ''' with BCD and boot.sdi next to it, so the image sits directly in winpe (not winpe\sources).
        ''' </summary>
        Public Const BootImageRelativePath As String = "winpe\boot.wim"

        Private Sub New()
        End Sub

#Region "Checks"

        ''' <summary>Whether the account running SDS Manager is a Windows administrator of this machine, and elevated.</summary>
        Public Shared Function GetWindowsAdminState() As WindowsAdminState
            Using identity As WindowsIdentity = WindowsIdentity.GetCurrent()
                If New WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator) Then Return WindowsAdminState.Elevated
                ' With UAC an administrator gets a limited token: Administrators is in it as deny only.
                Return If(GetElevationType(identity.Token) = TokenElevationTypeLimited, WindowsAdminState.NotElevated, WindowsAdminState.NotAdministrator)
            End Using
        End Function

        ''' <summary>True when host names this machine: localhost, its name, or one of its addresses.</summary>
        Public Shared Async Function IsThisMachineAsync(host As String) As Task(Of Boolean)
            If String.IsNullOrWhiteSpace(host) Then Return False
            host = host.Trim().Trim("["c, "]"c)
            If host = "." OrElse String.Equals(host, "localhost", StringComparison.OrdinalIgnoreCase) Then Return True

            Dim properties As IPGlobalProperties = IPGlobalProperties.GetIPGlobalProperties()
            Dim names As New List(Of String) From {Environment.MachineName, Dns.GetHostName()}
            If Not String.IsNullOrEmpty(properties.DomainName) Then names.Add(properties.HostName & "." & properties.DomainName)
            If names.Any(Function(n) String.Equals(n, host, StringComparison.OrdinalIgnoreCase)) Then Return True

            Try
                Dim parsed As IPAddress = Nothing
                Dim addresses As IPAddress() = If(IPAddress.TryParse(host, parsed), {parsed}, Await Dns.GetHostAddressesAsync(host))
                Dim local As List(Of IPAddress) = NetworkInterface.GetAllNetworkInterfaces().
                    SelectMany(Function(n) n.GetIPProperties().UnicastAddresses).
                    Select(Function(u) u.Address).ToList()
                Return addresses.Any(Function(a) IPAddress.IsLoopback(a) OrElse local.Contains(a))
            Catch ex As Exception
                Return False
            End Try
        End Function

        ''' <summary>True on a domain controller, where the SDS groups are domain local groups of the domain.</summary>
        Public Shared Function IsDomainController() As Boolean
            Using key As RegistryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\CurrentControlSet\Control\ProductOptions")
                Return key IsNot Nothing AndAlso String.Equals(CStr(key.GetValue("ProductType")), "LanmanNT", StringComparison.OrdinalIgnoreCase)
            End Using
        End Function

#End Region

#Region "Server configuration"

        ''' <summary>
        ''' Reads the group names, the staging retention and the folders from the appsettings.json next
        ''' to the server executable (found through the SDS service, the running SdsServer process, or
        ''' in the default program folder).
        ''' Missing values keep the documented defaults.
        ''' </summary>
        Public Shared Function ReadConfig() As ServerHostConfig
            Dim config As New ServerHostConfig()
            Dim exe As String = FindServerExecutable()
            If exe Is Nothing Then Return config
            Dim file As String = Path.Combine(Path.GetDirectoryName(exe), "appsettings.json")
            If Not IO.File.Exists(file) Then Return config

            Try
                Dim sds As JObject = TryCast(JObject.Parse(IO.File.ReadAllText(file))("Sds"), JObject)
                config.SourceFile = file
                config.Root = ConfiguredRoot(sds)
                If sds Is Nothing Then Return config
                Dim data As String = CStr(sds("DataDirectory"))
                If Not String.IsNullOrWhiteSpace(data) Then config.DataDirectory = data
                Dim admins As String = CStr(sds("AdministratorsGroup"))
                Dim operators As String = CStr(sds("OperatorsGroup"))
                If Not String.IsNullOrWhiteSpace(admins) Then config.AdministratorsGroup = admins
                If Not String.IsNullOrWhiteSpace(operators) Then config.OperatorsGroup = operators
                If sds("StagingRetentionHours") IsNot Nothing Then config.StagingRetentionHours = CInt(sds("StagingRetentionHours"))
            Catch ex As Exception
                ' A file that cannot be read leaves the defaults.
            End Try
            Return config
        End Function

        ''' <summary>The deployment root as the server works it out: RootOverride, or &lt;Volume&gt;\SDSREMINST.</summary>
        Private Shared Function ConfiguredRoot(sds As JObject) As String
            Dim root As String = If(sds Is Nothing, Nothing, CStr(sds("RootOverride")))
            If Not String.IsNullOrWhiteSpace(root) Then Return Path.GetFullPath(root)
            Dim volume As String = If(sds Is Nothing, Nothing, CStr(sds("Volume")))
            If String.IsNullOrWhiteSpace(volume) Then volume = "C:"
            Return Path.Combine(volume.TrimEnd("\"c, "/"c, ":"c) & ":\", ServerPreparer.RemoteInstallFolderName)
        End Function

        ''' <summary>SdsServer.exe of the SDS service, of the running server, or in the default program folder. Nothing when there is none.</summary>
        Public Shared Function FindServerExecutable() As String
            Using key As RegistryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\CurrentControlSet\Services\" & ServiceName)
                If key IsNot Nothing Then
                    Dim imagePath As String = Environment.ExpandEnvironmentVariables(CStr(key.GetValue("ImagePath", "")))
                    Dim exe As String = If(imagePath.StartsWith("""", StringComparison.Ordinal),
                                           imagePath.Substring(1, Math.Max(0, imagePath.IndexOf(""""c, 1) - 1)),
                                           imagePath.Split(" "c)(0))
                    If File.Exists(exe) Then Return exe
                End If
            End Using
            For Each p As Process In Process.GetProcessesByName(ProcessName)
                Try
                    Return p.MainModule.FileName
                Catch ex As Exception
                    ' Not readable: keep looking.
                Finally
                    p.Dispose()
                End Try
            Next
            Dim usual As String = Path.Combine(ServerPreparer.DefaultInstallFolder(), "SERVER", "SdsServer.exe")
            Return If(File.Exists(usual), usual, Nothing)
        End Function

#End Region

#Region "Staging"

        ''' <summary>The staging folder in the server's data directory.</summary>
        Public Shared Function StagingFolder(dataDirectory As String) As String
            Return Path.Combine(Environment.ExpandEnvironmentVariables(dataDirectory), "Staging")
        End Function

        ''' <summary>Total size and number of items in staging (items are the entries of its sub folders).</summary>
        Public Shared Function MeasureStaging(dataDirectory As String, ByRef items As Integer) As Long
            items = 0
            Dim folder As String = StagingFolder(dataDirectory)
            If Not Directory.Exists(folder) Then Return 0
            Dim bytes As Long = 0
            For Each area As String In Directory.GetDirectories(folder)
                items += Directory.GetFileSystemEntries(area).Length
            Next
            For Each file As String In Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories)
                Try
                    bytes += New FileInfo(file).Length
                Catch ex As IOException
                End Try
            Next
            Return bytes
        End Function

        ''' <summary>
        ''' Deletes everything in the sub folders of staging (uploads, exports...), keeping the
        ''' sub folders themselves. Files in use are left and counted as skipped.
        ''' </summary>
        Public Shared Function CleanStaging(dataDirectory As String) As StagingCleanupResult
            Dim result As New StagingCleanupResult()
            Dim folder As String = StagingFolder(dataDirectory)
            If Not Directory.Exists(folder) Then Return result
            For Each area As String In Directory.GetDirectories(folder)
                For Each entry As String In Directory.GetFileSystemEntries(area)
                    DeleteEntry(entry, result)
                Next
            Next
            Return result
        End Function

        Private Shared Sub DeleteEntry(entry As String, result As StagingCleanupResult)
            If Directory.Exists(entry) Then
                For Each child As String In Directory.GetFileSystemEntries(entry)
                    DeleteEntry(child, result)
                Next
                Try
                    Directory.Delete(entry)
                    result.ItemsDeleted += 1
                Catch ex As IOException
                    ' Not empty: something inside was skipped.
                End Try
            Else
                Try
                    Dim length As Long = New FileInfo(entry).Length
                    File.SetAttributes(entry, FileAttributes.Normal)
                    File.Delete(entry)
                    result.BytesFreed += length
                    result.ItemsDeleted += 1
                Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
                    result.ItemsSkipped += 1
                End Try
            End If
        End Sub

#End Region

#Region "Boot image"

        ''' <summary>
        ''' The boot image SharpPXE serves: winpe\boot.wim under its root folder, which is the root=
        ''' setting of PXECORE\SharpPXE.ini (default files, relative to PXECORE).
        ''' </summary>
        Public Shared Function BootImagePath(pxeCore As String) As String
            Dim root As String = "files"
            Dim ini As String = Path.Combine(pxeCore, PxeConfigFileName)
            If File.Exists(ini) Then
                Dim section As String = ""
                For Each raw As String In File.ReadAllLines(ini)
                    Dim line As String = raw.Trim()
                    If line.Length = 0 OrElse line.StartsWith(";") OrElse line.StartsWith("#") Then Continue For
                    If line.StartsWith("[") AndAlso line.EndsWith("]") Then
                        section = line.Substring(1, line.Length - 2).Trim()
                    ElseIf String.Equals(section, "server", StringComparison.OrdinalIgnoreCase) Then
                        Dim eq As Integer = line.IndexOf("="c)
                        If eq > 0 AndAlso String.Equals(line.Substring(0, eq).Trim(), "root", StringComparison.OrdinalIgnoreCase) Then
                            Dim value As String = line.Substring(eq + 1).Trim()
                            If value.Length > 0 Then root = value
                        End If
                    End If
                Next
            End If
            Dim rootPath As String = If(Path.IsPathRooted(root), root, Path.Combine(pxeCore, root))
            Return Path.GetFullPath(Path.Combine(rootPath, BootImageRelativePath))
        End Function

        ''' <summary>True when the file starts with the WIM signature (MSWIM).</summary>
        Public Shared Function IsWimFile(file As String) As Boolean
            Dim signature As Byte() = Encoding.ASCII.GetBytes("MSWIM" & ChrW(0) & ChrW(0) & ChrW(0))
            Using stream As New FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)
                Dim header(signature.Length - 1) As Byte
                Return stream.Read(header, 0, header.Length) = header.Length AndAlso header.SequenceEqual(signature)
            End Using
        End Function

        ''' <summary>
        ''' Copies source next to the boot image, then swaps it in. The previous boot image is
        ''' kept as boot.wim.bak (replacing an older one). A DTPE image gets the SDS marker
        ''' first, and the BCD and boot.sdi files of the image take the place of the current ones.
        ''' </summary>
        Public Shared Async Function ReplaceBootImageAsync(source As String, target As String, progress As IProgress(Of Integer), cancellationToken As CancellationToken) As Task
            Directory.CreateDirectory(Path.GetDirectoryName(target))
            ' DISM only mounts files that end in .wim
            Dim temporary As String = Path.ChangeExtension(target, ".new.wim")
            Dim bootFiles As String = Path.ChangeExtension(target, ".new")
            Try
                Using input As New FileStream(source, FileMode.Open, FileAccess.Read, FileShare.Read, 1 << 20, True)
                    Using output As New FileStream(temporary, FileMode.Create, FileAccess.Write, FileShare.None, 1 << 20, True)
                        Dim buffer((1 << 20) - 1) As Byte
                        Dim total As Long = input.Length
                        Dim copied As Long = 0
                        Do
                            Dim read As Integer = Await input.ReadAsync(buffer, 0, buffer.Length, cancellationToken)
                            If read = 0 Then Exit Do
                            Await output.WriteAsync(buffer, 0, read, cancellationToken)
                            copied += read
                            If total > 0 Then progress.Report(CInt(copied * 60 \ total))
                        Loop
                    End Using
                End Using
                Await Task.Run(Sub() BootImageMarker.Prepare(temporary, bootFiles, New Progress(Of Integer)(Sub(p As Integer) progress.Report(60 + p * 40 \ 100))))
                If File.Exists(target) Then
                    File.Replace(temporary, target, target & ".bak", True)
                Else
                    File.Move(temporary, target)
                End If
                For Each name As String In Directory.GetFiles(bootFiles)
                    File.Copy(name, Path.Combine(Path.GetDirectoryName(target), Path.GetFileName(name)), True)
                Next
            Finally
                If File.Exists(temporary) Then File.Delete(temporary)
                If Directory.Exists(bootFiles) Then Directory.Delete(bootFiles, True)
            End Try
        End Function

#End Region

#Region "Security groups"

        ''' <summary>
        ''' The members of an SDS group. The local group functions of Windows work on the local
        ''' groups of a member server and on the domain local groups of a domain controller,
        ''' which is where SDS creates its groups in each case.
        ''' </summary>
        Public Shared Function GetGroupMembers(group As String) As List(Of GroupMember)
            Dim members As New List(Of GroupMember)()
            Dim buffer As IntPtr = IntPtr.Zero
            Dim read As Integer = 0
            Dim total As Integer = 0
            Dim resumeHandle As IntPtr = IntPtr.Zero
            Dim status As Integer = NetLocalGroupGetMembers(Nothing, GroupAccountName(group), 2, buffer, -1, read, total, resumeHandle)
            Try
                ThrowOnError(status, group)
                Dim size As Integer = Marshal.SizeOf(GetType(LOCALGROUP_MEMBERS_INFO_2))
                For i As Integer = 0 To read - 1
                    Dim info As LOCALGROUP_MEMBERS_INFO_2 = CType(Marshal.PtrToStructure(IntPtr.Add(buffer, i * size), GetType(LOCALGROUP_MEMBERS_INFO_2)), LOCALGROUP_MEMBERS_INFO_2)
                    members.Add(New GroupMember With {
                        .Name = If(info.lgrmi2_domainandname, ""),
                        .Sid = New SecurityIdentifier(info.lgrmi2_sid).Value,
                        .Kind = KindName(info.lgrmi2_sidusage)})
                Next
            Finally
                If buffer <> IntPtr.Zero Then NetApiBufferFree(buffer)
            End Try
            Return members.OrderBy(Function(m) m.Name, StringComparer.OrdinalIgnoreCase).ToList()
        End Function

        ''' <summary>Adds an account (DOMAIN\name, name@domain or a local name) to an SDS group. Returns its full name.</summary>
        Public Shared Function AddGroupMember(group As String, account As String) As String
            Dim sid As SecurityIdentifier = ResolveAccount(account)
            ChangeMembership(group, sid, True)
            Return DisplayName(sid, account)
        End Function

        ''' <summary>Removes a member, by SID, from an SDS group.</summary>
        Public Shared Sub RemoveGroupMember(group As String, sid As String)
            ChangeMembership(group, New SecurityIdentifier(sid), False)
        End Sub

        ''' <summary>The SID of an account name; a clear message when it does not exist.</summary>
        Public Shared Function ResolveAccount(account As String) As SecurityIdentifier
            account = account.Trim()
            If account.StartsWith("S-1-", StringComparison.OrdinalIgnoreCase) Then Return New SecurityIdentifier(account)
            Try
                Return CType(New NTAccount(account).Translate(GetType(SecurityIdentifier)), SecurityIdentifier)
            Catch ex As IdentityNotMappedException
                Throw New InvalidOperationException(Loc.Format("NoUserGroupNamedWas.Message", account))
            End Try
        End Function

        ''' <summary>The group name the Windows functions take: configuration may hold DOMAIN\name or a SID.</summary>
        Private Shared Function GroupAccountName(group As String) As String
            If group.StartsWith("S-1-", StringComparison.OrdinalIgnoreCase) Then
                Try
                    group = New SecurityIdentifier(group).Translate(GetType(NTAccount)).Value
                Catch ex As IdentityNotMappedException
                End Try
            End If
            Dim slash As Integer = group.LastIndexOf("\"c)
            Return If(slash >= 0, group.Substring(slash + 1), group)
        End Function

        Private Shared Function DisplayName(sid As SecurityIdentifier, fallback As String) As String
            Try
                Return sid.Translate(GetType(NTAccount)).Value
            Catch ex As IdentityNotMappedException
                Return fallback
            End Try
        End Function

        Private Shared Sub ChangeMembership(group As String, sid As SecurityIdentifier, add As Boolean)
            Dim bytes(sid.BinaryLength - 1) As Byte
            sid.GetBinaryForm(bytes, 0)
            Dim handle As GCHandle = GCHandle.Alloc(bytes, GCHandleType.Pinned)
            Try
                Dim info As New LOCALGROUP_MEMBERS_INFO_0 With {.lgrmi0_sid = handle.AddrOfPinnedObject()}
                Dim status As Integer = If(add,
                    NetLocalGroupAddMembers(Nothing, GroupAccountName(group), 0, info, 1),
                    NetLocalGroupDelMembers(Nothing, GroupAccountName(group), 0, info, 1))
                ThrowOnError(status, group)
            Finally
                handle.Free()
            End Try
        End Sub

        Private Shared Sub ThrowOnError(status As Integer, group As String)
            Select Case status
                Case 0
                    Exit Sub
                Case NERR_GroupNotFound
                    Throw New InvalidOperationException(Loc.Format("GroupDoesNotExistSDS.Message", group))
                Case ERROR_MEMBER_IN_ALIAS
                    Throw New InvalidOperationException(Loc.Format("AccountAlreadyMember.Message", group))
                Case ERROR_MEMBER_NOT_IN_ALIAS
                    Throw New InvalidOperationException(Loc.Format("AccountNotMember.Message", group))
                Case ERROR_ACCESS_DENIED
                    Throw New UnauthorizedAccessException(Loc("AccessDeniedStartSDSManager.Message"))
                Case Else
                    Throw New Win32Exception(status)
            End Select
        End Sub

        Private Shared Function KindName(usage As Integer) As String
            Select Case usage
                Case 1 : Return Loc("User.Label")
                Case 2, 4 : Return Loc("Group.Label")
                Case 5 : Return Loc("WellKnownGroup.Label")
                Case 6 : Return Loc("DeletedAccount.Label")
                Case 9 : Return Loc("Computer.Label")
                Case Else : Return Loc("Account.Label")
            End Select
        End Function

#End Region

#Region "Native"

        Private Const TokenElevationTypeLimited As Integer = 3
        Private Const TokenElevationTypeClass As Integer = 18
        Private Const NERR_GroupNotFound As Integer = 2220
        Private Const ERROR_ACCESS_DENIED As Integer = 5
        Private Const ERROR_MEMBER_NOT_IN_ALIAS As Integer = 1377
        Private Const ERROR_MEMBER_IN_ALIAS As Integer = 1378

        Private Shared Function GetElevationType(token As IntPtr) As Integer
            Dim value As Integer = 0
            Dim length As Integer = 0
            If GetTokenInformation(token, TokenElevationTypeClass, value, 4, length) Then Return value
            Return 0
        End Function

        <StructLayout(LayoutKind.Sequential)>
        Private Structure LOCALGROUP_MEMBERS_INFO_0
            Public lgrmi0_sid As IntPtr
        End Structure

        <StructLayout(LayoutKind.Sequential, CharSet:=CharSet.Unicode)>
        Private Structure LOCALGROUP_MEMBERS_INFO_2
            Public lgrmi2_sid As IntPtr
            Public lgrmi2_sidusage As Integer
            Public lgrmi2_domainandname As String
        End Structure

        <DllImport("advapi32.dll", SetLastError:=True)>
        Private Shared Function GetTokenInformation(token As IntPtr, informationClass As Integer, ByRef information As Integer, length As Integer, ByRef returnLength As Integer) As Boolean
        End Function

        <DllImport("netapi32.dll", CharSet:=CharSet.Unicode)>
        Private Shared Function NetLocalGroupGetMembers(serverName As String, groupName As String, level As Integer, ByRef buffer As IntPtr, maxLength As Integer, ByRef entriesRead As Integer, ByRef totalEntries As Integer, ByRef resumeHandle As IntPtr) As Integer
        End Function

        <DllImport("netapi32.dll", CharSet:=CharSet.Unicode)>
        Private Shared Function NetLocalGroupAddMembers(serverName As String, groupName As String, level As Integer, ByRef buffer As LOCALGROUP_MEMBERS_INFO_0, totalEntries As Integer) As Integer
        End Function

        <DllImport("netapi32.dll", CharSet:=CharSet.Unicode)>
        Private Shared Function NetLocalGroupDelMembers(serverName As String, groupName As String, level As Integer, ByRef buffer As LOCALGROUP_MEMBERS_INFO_0, totalEntries As Integer) As Integer
        End Function

        <DllImport("netapi32.dll")>
        Private Shared Function NetApiBufferFree(buffer As IntPtr) As Integer
        End Function

#End Region

    End Class

End Namespace
