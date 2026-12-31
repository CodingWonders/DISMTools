Imports System.IO
Imports System.IO.Compression
Imports System.Security.Cryptography
Imports System.ServiceProcess
Imports System.Text
Imports System.Text.RegularExpressions
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq
Imports SdsManager.Api
Imports System.ComponentModel

Namespace Services

    ''' <summary>The parts of an SDS installation that come with DISMTools.</summary>
    Public Enum SdsComponent
        Server
        SharpPxe
        WebConsole
        ''' <summary>The iPXE menu and the files next to it, which SharpPXE serves.</summary>
        BootFiles
    End Enum

    ''' <summary>A component of this computer that the packages have a newer version of.</summary>
    Public NotInheritable Class ComponentUpdate
        Public Property Component As SdsComponent
        Public Property InstalledVersion As String
        Public Property NewVersion As String
    End Class

    ''' <summary>
    ''' Updates the SDS components of this computer from the packages of DISMTools: programs only, every setting stays.
    ''' When something goes wrong, the previous files and the database come back.
    ''' </summary>
    Public NotInheritable Class ServerUpdater

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("ServerUpdater")

        Private Const ServerAssembly As String = "SdsServer.dll"
        Private Const WebAssembly As String = "SdsWeb.dll"
        Private Const PxeFolderInPackage As String = "SharpPXE/"
        Private Const PxeProgram As String = "SharpPXE.exe"
        Private Const PxeSettings As String = "SharpPXE.ini"
        Private Const SettingsFile As String = "appsettings.json"
        Private Const BootScript As String = "boot.ipxe"
        Private Const DatabaseFile As String = "sds.db"
        ''' <summary>Placeholder of the server address in the boot.ipxe of DISMTools.</summary>
        Private Const AddressPlaceholder As String = "#DT_SDS_IPADDR#"
        ''' <summary>In PXECORE: the SHA-256 of every boot file as DISMTools shipped it, to tell which ones were edited.</summary>
        Private Const BootBaselineFile As String = "SharpPXE.bootfiles.json"

        Private ReadOnly m_server As LocalServer
        Private ReadOnly m_packageFolder As String
        Private ReadOnly m_updates As List(Of ComponentUpdate)
        Private ReadOnly m_progress As IProgress(Of ServerPrepProgress)

        Public Sub New(server As LocalServer, packageFolder As String, updates As List(Of ComponentUpdate), progress As IProgress(Of ServerPrepProgress))
            m_server = server
            m_packageFolder = packageFolder
            m_updates = updates
            m_progress = progress
        End Sub

#Region "Detection"

        ''' <summary>
        ''' The components of server that packageFolder has a newer version of. Components that are not installed are left
        ''' out, and so are packages older than what is installed.
        ''' </summary>
        Public Shared Function FindUpdates(server As LocalServer, packageFolder As String) As List(Of ComponentUpdate)
            Dim updates As New List(Of ComponentUpdate)()
            Try
                Dim serverPackage As String = ServerPreparer.FindPackage(packageFolder, ServerPreparer.ServerPackagePattern)
                If serverPackage IsNot Nothing Then
                    Using archive As ZipArchive = ZipFile.OpenRead(serverPackage)
                        AddIfNewer(updates, SdsComponent.Server, Path.Combine(Path.GetDirectoryName(server.ServerExe), ServerAssembly), archive, ServerAssembly)
                        AddIfNewer(updates, SdsComponent.SharpPxe, server.PxeExe, archive, PxeFolderInPackage & PxeProgram)
                    End Using
                End If
                Dim webPackage As String = ServerPreparer.FindPackage(packageFolder, ServerPreparer.WebPackagePattern)
                If webPackage IsNot Nothing Then
                    Using archive As ZipArchive = ZipFile.OpenRead(webPackage)
                        AddIfNewer(updates, SdsComponent.WebConsole, Path.Combine(Path.GetDirectoryName(server.WebExe), WebAssembly), archive, WebAssembly)
                    End Using
                End If

                Dim bootSource As String = ServerPreparer.FindSibling(packageFolder, "ipxe")
                If bootSource IsNot Nothing AndAlso File.Exists(Path.Combine(bootSource, BootScript)) AndAlso File.Exists(server.PxeExe) Then
                    Dim pxeCore As String = Path.GetDirectoryName(server.PxeExe)
                    Dim changed As List(Of String) = FindBootFiles(bootSource, pxeCore)
                    If changed.Count > 0 Then
                        Dim installed As List(Of String) = changed.Select(Function(name As String) InstalledBootFile(pxeCore, name)).Where(Function(file As String) IO.File.Exists(file)).ToList()
                        updates.Add(New ComponentUpdate With {
                            .Component = SdsComponent.BootFiles,
                            .InstalledVersion = If(installed.Count = 0, "", installed.Max(Function(file As String) IO.File.GetLastWriteTime(file)).ToShortDateString()),
                            .NewVersion = changed.Max(Function(name As String) IO.File.GetLastWriteTime(Path.Combine(bootSource, name))).ToShortDateString()})
                    End If
                End If
            Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is InvalidDataException OrElse TypeOf ex Is UnauthorizedAccessException
                ' Packages that cannot be read must not keep SDS Manager from opening.
                Trace.TraceWarning("Could not look for SDS updates in {0}: {1}", packageFolder, ex.Message)
                updates.Clear()
            End Try
            Return updates
        End Function

        ''' <summary>
        ''' Adds an update when the program in the package is newer: a higher version, or the same version from a later
        ''' build (every build carries the commit it was made from, so its programs differ).
        ''' </summary>
        Private Shared Sub AddIfNewer(updates As List(Of ComponentUpdate), component As SdsComponent, installed As String, archive As ZipArchive, entryName As String)
            If Not File.Exists(installed) Then Exit Sub
            Dim entry As ZipArchiveEntry = archive.Entries.FirstOrDefault(Function(e As ZipArchiveEntry) String.Equals(NormalizedName(e), entryName, StringComparison.OrdinalIgnoreCase))
            If entry Is Nothing Then Exit Sub

            ' Version information can only be read from a file.
            Dim copy As String = Path.Combine(Path.GetTempPath(), "SDSMAN_" & Guid.NewGuid().ToString("N") & ".tmp")
            Try
                entry.ExtractToFile(copy)
                If HashOf(copy) = HashOf(installed) Then Exit Sub
                Dim order As Integer = VersionOf(copy).CompareTo(VersionOf(installed))
                If order < 0 Then Exit Sub
                ' Times in a ZIP file are exact to two seconds.
                If order = 0 AndAlso entry.LastWriteTime.DateTime <= File.GetLastWriteTime(installed).AddSeconds(2) Then Exit Sub
                updates.Add(New ComponentUpdate With {.Component = component, .InstalledVersion = DescribeVersion(installed), .NewVersion = DescribeVersion(copy)})
            Finally
                File.Delete(copy)
            End Try
        End Sub

        Private Shared Function NormalizedName(entry As ZipArchiveEntry) As String
            Return entry.FullName.Replace("\"c, "/"c)
        End Function

        Private Shared Function VersionOf(file As String) As Version
            Dim info As FileVersionInfo = FileVersionInfo.GetVersionInfo(file)
            Return New Version(info.FileMajorPart, info.FileMinorPart, info.FileBuildPart, info.FilePrivatePart)
        End Function

        ''' <summary>"1.0.0 (3b2b4c1)": the version and the start of the commit, from "1.0.0+3b2b4c1b85...".</summary>
        Private Shared Function DescribeVersion(file As String) As String
            Dim version As String = If(FileVersionInfo.GetVersionInfo(file).ProductVersion, "")
            Dim plus As Integer = version.IndexOf("+"c)
            If plus < 0 Then Return version
            Return String.Format("{0} ({1})", version.Substring(0, plus), version.Substring(plus + 1, Math.Min(7, version.Length - plus - 1)))
        End Function

        Private Shared Function HashOf(file As String) As String
            Using algorithm As New SHA256CryptoServiceProvider()
                Using content As New FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite Or FileShare.Delete)
                    Return BitConverter.ToString(algorithm.ComputeHash(content)).Replace("-", "")
                End Using
            End Using
        End Function

#End Region

#Region "Boot files"

        ''' <summary>
        ''' Where a boot file is in PXECORE. Older versions filled the server address in to boot.ipxe: next to such a script
        ''' is its template, which counts.
        ''' </summary>
        Private Shared Function InstalledBootFile(pxeCore As String, name As String) As String
            Dim file As String = Path.Combine(pxeCore, "files", name)
            Return If(IsBootScript(name) AndAlso IO.File.Exists(file & ".tmpl"), file & ".tmpl", file)
        End Function

        Private Shared Function IsBootScript(name As String) As Boolean
            Return String.Equals(name, BootScript, StringComparison.OrdinalIgnoreCase)
        End Function

        Private Shared Function ListFiles(folder As String) As List(Of String)
            Return Directory.GetFiles(folder, "*", SearchOption.AllDirectories).Select(Function(file As String) file.Substring(folder.TrimEnd("\"c).Length + 1)).ToList()
        End Function

        ''' <summary>The boot files in source that are new or newer. Files that were edited on this server are left out.</summary>
        Private Shared Function FindBootFiles(source As String, pxeCore As String) As List(Of String)
            Dim baseline As JObject = ReadBootBaseline(pxeCore)
            Dim changed As New List(Of String)()
            For Each name As String In ListFiles(source)
                Dim shipped As String = Path.Combine(source, name)
                Dim installed As String = InstalledBootFile(pxeCore, name)
                ' A boot.ipxe without a template that was never seen before was not made by SDS Manager.
                If IsBootScript(name) AndAlso Not File.Exists(Path.Combine(pxeCore, "files", name & ".tmpl")) AndAlso baseline(name) Is Nothing Then Continue For
                If Not File.Exists(installed) Then
                    changed.Add(name)
                    Continue For
                End If
                If File.GetLastWriteTimeUtc(shipped) <= File.GetLastWriteTimeUtc(installed) Then Continue For
                Dim hash As String = HashOf(installed)
                If hash = HashOf(shipped) Then Continue For
                Dim known As String = CStr(baseline(name))
                If known IsNot Nothing AndAlso known <> hash Then Continue For
                changed.Add(name)
            Next
            Return changed
        End Function

        Private Shared Function ReadBootBaseline(pxeCore As String) As JObject
            Try
                Dim file As String = Path.Combine(pxeCore, BootBaselineFile)
                If IO.File.Exists(file) Then Return JObject.Parse(IO.File.ReadAllText(file))
            Catch ex As JsonException
                ' A damaged file is made again.
            End Try
            Return New JObject()
        End Function

        ''' <summary>Remembers the boot files that are as DISMTools shipped them, after source was copied to PXECORE.</summary>
        Friend Shared Function DescribeBootBaseline(source As String, pxeCore As String) As String
            Dim baseline As JObject = ReadBootBaseline(pxeCore)
            For Each name As String In ListFiles(source)
                Dim installed As String = InstalledBootFile(pxeCore, name)
                If Not File.Exists(installed) Then Continue For
                Dim hash As String = HashOf(installed)
                If hash = HashOf(Path.Combine(source, name)) Then baseline(name) = hash
            Next
            Return baseline.ToString(Formatting.Indented)
        End Function

        ''' <summary>Called by the server preparation, which copies every boot file.</summary>
        Friend Shared Sub SaveBootBaseline(source As String, pxeCore As String)
            File.WriteAllText(Path.Combine(pxeCore, BootBaselineFile), DescribeBootBaseline(source, pxeCore))
        End Sub

        Private Sub UpdateBootFiles(changes As FileChanges)
            Dim source As String = ServerPreparer.FindSibling(m_packageFolder, "ipxe")
            Dim pxeCore As String = Path.GetDirectoryName(m_server.PxeExe)
            Dim baseline As JObject = ReadBootBaseline(pxeCore)
            Dim edited As New List(Of String)()
            For Each name As String In FindBootFiles(source, pxeCore)
                Dim installed As String = InstalledBootFile(pxeCore, name)
                If installed.EndsWith(".tmpl", StringComparison.OrdinalIgnoreCase) AndAlso IsBootScript(name) Then
                    ' SharpPXE now fills in its address and port itself, so the script is used as it is shipped.
                    Dim script As String = Path.Combine(pxeCore, "files", name)
                    If Not File.Exists(script) OrElse IsFilledInFrom(File.ReadAllText(installed), File.ReadAllText(script)) Then
                        changes.CopyFile(Path.Combine(source, name), script)
                    Else
                        ' Someone edited the menu, so it stays. Only its fixed address goes.
                        changes.WriteText(script, FreeAddress(File.ReadAllText(installed), File.ReadAllText(script)))
                        edited.Add(name)
                    End If
                    changes.Delete(installed)
                    Continue For
                ElseIf File.Exists(installed) AndAlso baseline(name) Is Nothing Then
                    ' Set up before edits could be recognized: keep a copy of what was there.
                    changes.CopyFile(installed, installed & ".previous")
                End If
                changes.CopyFile(Path.Combine(source, name), installed)
            Next
            Dim updated As JObject = JObject.Parse(DescribeBootBaseline(source, pxeCore))
            ' Another hash than the one the file has: that is how an edited file is known later.
            For Each name As String In edited
                updated(name) = HashOf(Path.Combine(source, name))
            Next
            changes.WriteText(Path.Combine(pxeCore, BootBaselineFile), updated.ToString(Formatting.Indented))
        End Sub

        ''' <summary>
        ''' An edited script in which the lines that got the address of the server from template have the placeholders of
        ''' SharpPXE instead. Lines that were changed since stay as they are.
        ''' </summary>
        Private Shared Function FreeAddress(template As String, script As String) As String
            Dim placeholder As String = Regex.Escape(AddressPlaceholder)
            For Each line As String In template.Split({ControlChars.Cr, ControlChars.Lf}, StringSplitOptions.RemoveEmptyEntries).Where(Function(l As String) l.Contains(AddressPlaceholder)).Distinct()
                Dim pattern As String = Regex.Escape(line).Replace("http://" & placeholder, "http://[^/\s]+").Replace(placeholder, "[^/\s]+")
                script = Regex.Replace(script, "^" & pattern & "(?=\r?$)", ServerPreparer.UseSharpPxePlaceholders(line).Replace("$", "$$"), RegexOptions.Multiline Or RegexOptions.CultureInvariant)
            Next
            Return script
        End Function

        ''' <summary>True when script is template with the address of a server in place of the placeholder, and nothing else changed.</summary>
        Private Shared Function IsFilledInFrom(template As String, script As String) As Boolean
            Dim placeholder As String = Regex.Escape(AddressPlaceholder)
            Dim pattern As String = Regex.Escape(template).Replace("http://" & placeholder, "http://[^/\s]+").Replace(placeholder, "[^/\s]+")
            Return Regex.IsMatch(script, "\A" & pattern & "\z", RegexOptions.CultureInvariant)
        End Function

#End Region

#Region "Update"

        ''' <summary>
        ''' Installs the updates and starts again what was running. Needs administrator rights. When a step fails, or the
        ''' server does not come back, everything is put back and the reason is thrown.
        ''' </summary>
        Public Sub Run()
            Dim updateServer As Boolean = Has(SdsComponent.Server)
            Dim updatePxe As Boolean = Has(SdsComponent.SharpPxe)
            Dim updateWeb As Boolean = Has(SdsComponent.WebConsole)

            Dim restartServer As Boolean = updateServer AndAlso m_server.IsServerRunning
            Dim restartPxe As Boolean = updatePxe AndAlso m_server.IsPxeRunning
            Dim restartWeb As Boolean = updateWeb AndAlso m_server.IsWebRunning
            ' Someone can have moved the server to another port. Only expect an answer where there was one.
            Dim answered As Boolean = restartServer AndAlso LocalServer.WaitForPortAsync(SdsServerEndpoint.DefaultHttpPort, TimeSpan.FromSeconds(3)).Result

            Dim programFolder As String = Path.GetDirectoryName(Path.GetDirectoryName(m_server.ServerExe))
            Dim changes As New FileChanges(Path.Combine(programFolder, "UpdateBackup_" & DateTime.Now.ToString("yyyyMMdd_HHmmss", Globalization.CultureInfo.InvariantCulture)))
            Dim problem As Exception = Nothing
            Try
                Report(5, Loc("Stopping.Label"))
                If restartServer Then StopProgram(ServerPreparer.SdsServiceName, m_server.ServerExe)
                If restartPxe Then StopProgram(ServerPreparer.PxeServiceName, m_server.PxeExe)
                If restartWeb Then StopProgram(Nothing, m_server.WebExe)

                If updateServer Then
                    Report(20, Loc("UpdatingServer.Label"))
                    ' A newer server changes the database when it starts, which an older one may not understand.
                    Dim database As String = Path.Combine(If(ServerHost.ReadConfig().DataDirectory, ServerPreparer.DefaultDataFolder()), DatabaseFile)
                    For Each suffix As String In {"", "-wal", "-shm"}
                        changes.ProtectInPlace(database & suffix)
                    Next
                    UpdateFolder(changes, ServerPreparer.ServerPackagePattern, Path.GetDirectoryName(m_server.ServerExe), ServerAssembly)
                End If
                If updatePxe Then
                    Report(45, Loc("UpdatingSharpPXE.Label"))
                    UpdateSharpPxe(changes)
                End If
                If updateWeb Then
                    Report(55, Loc("UpdatingWebConsole.Label"))
                    UpdateFolder(changes, ServerPreparer.WebPackagePattern, Path.GetDirectoryName(m_server.WebExe), WebAssembly)
                End If
                If Has(SdsComponent.BootFiles) Then
                    Report(65, Loc("UpdatingBootFiles.Label"))
                    UpdateBootFiles(changes)
                End If

                Report(70, Loc("Starting.Label"))
                StartAgain(restartServer, restartPxe, restartWeb)
                If answered Then
                    Report(80, Loc("WaitingForServer.Label"))
                    If Not WaitForServer() Then Throw New TimeoutException(Loc("ServerDidNotAnswer.Message"))
                End If
                changes.Accept()
                Report(100, "")
                Exit Sub
            Catch ex As Exception
                problem = ex
            End Try

            Report(90, Loc("PuttingBack.Label"))
            Try
                If restartServer Then StopProgram(ServerPreparer.SdsServiceName, m_server.ServerExe)
                If restartPxe Then StopProgram(ServerPreparer.PxeServiceName, m_server.PxeExe)
                If restartWeb Then StopProgram(Nothing, m_server.WebExe)
                changes.Undo()
                StartAgain(restartServer, restartPxe, restartWeb)
            Catch ex As Exception
                Throw New InvalidOperationException(Loc.Format("NotPutBack.Message", Describe(problem), Describe(ex), changes.BackupFolder), problem)
            End Try
            Throw New InvalidOperationException(Loc.Format("PutBack.Message", Describe(problem)), problem)
        End Sub

        Private Function Has(component As SdsComponent) As Boolean
            Return m_updates.Any(Function(update As ComponentUpdate) update.Component = component)
        End Function

        Private Sub Report(percent As Integer, detail As String)
            m_progress.Report(New ServerPrepProgress With {.Percent = percent, .Detail = detail})
        End Sub

        Private Shared Function Describe(ex As Exception) As String
            ' The reason a service gives is in the inner exception.
            Return If(ex.InnerException Is Nothing, ex.Message, ex.InnerException.Message)
        End Function

        ''' <summary>Waits up to two minutes for the server to answer, or until it has ended.</summary>
        Private Function WaitForServer() As Boolean
            Dim watch As Stopwatch = Stopwatch.StartNew()
            Dim ended As Integer = 0
            Do While watch.Elapsed < TimeSpan.FromMinutes(2)
                If LocalServer.WaitForPortAsync(SdsServerEndpoint.DefaultHttpPort, TimeSpan.FromSeconds(3)).Result Then Return True
                ended = If(m_server.IsServerRunning, 0, ended + 1)
                If ended = 2 Then Return False
            Loop
            Return False
        End Function

        Private Shared Sub StopProgram(serviceName As String, exe As String)
            If serviceName IsNot Nothing AndAlso ServerPreparer.ServiceExists(serviceName) Then
                Using controller As New ServiceController(serviceName)
                    If controller.Status <> ServiceControllerStatus.Stopped Then
                        If controller.Status <> ServiceControllerStatus.StopPending Then controller.Stop()
                        controller.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(90))
                    End If
                End Using
            End If
            ' Runs as a program, or as a service that is still ending.
            For Each p As Process In Process.GetProcessesByName(Path.GetFileNameWithoutExtension(exe))
                Try
                    Dim running As String = PathOf(p)
                    ' The same program from another folder is not part of this installation.
                    If Not String.Equals(running, exe, StringComparison.OrdinalIgnoreCase) Then Continue For
                    If Not p.WaitForExit(If(serviceName Is Nothing, 0, 3000)) Then p.Kill()
                    p.WaitForExit(15000)
                Catch ex As InvalidOperationException
                    ' It ended by itself.
                Finally
                    p.Dispose()
                End Try
            Next
        End Sub

        ''' <summary>The program file of a process, Nothing when Windows does not say.</summary>
        Private Shared Function PathOf(p As Process) As String
            Try
                Return p.MainModule.FileName
            Catch ex As Win32Exception
                Return Nothing
            End Try
        End Function

        Private Sub StartAgain(server As Boolean, pxe As Boolean, web As Boolean)
            Dim problems As New StringBuilder()
            If server Then LocalServer.StartProgram(ServerPreparer.SdsServiceName, ServerHost.ProcessName, m_server.ServerExe, problems)
            If pxe Then LocalServer.StartProgram(ServerPreparer.PxeServiceName, Path.GetFileNameWithoutExtension(m_server.PxeExe), m_server.PxeExe, problems)
            If web Then LocalServer.StartProgram(Nothing, Path.GetFileNameWithoutExtension(m_server.WebExe), m_server.WebExe, problems)
            If problems.Length > 0 Then Throw New InvalidOperationException(problems.ToString().TrimEnd())
        End Sub

        ''' <summary>
        ''' Replaces the programs in folder with those of the package. The settings are kept, and programs that the package
        ''' no longer has are removed: a .NET runtime left by an older package would be used instead of the installed one.
        ''' </summary>
        Private Sub UpdateFolder(changes As FileChanges, packagePattern As String, folder As String, lastFile As String)
            Dim shipped As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            Using archive As ZipArchive = ZipFile.OpenRead(ServerPreparer.FindPackage(m_packageFolder, packagePattern))
                ' The file whose version is compared goes last, so an update that was cut off is offered again.
                Dim entries As List(Of ZipArchiveEntry) = archive.Entries.
                    Where(Function(e As ZipArchiveEntry) Not NormalizedName(e).EndsWith("/", StringComparison.Ordinal) AndAlso Not NormalizedName(e).StartsWith(PxeFolderInPackage, StringComparison.OrdinalIgnoreCase)).
                    OrderBy(Function(e As ZipArchiveEntry) If(String.Equals(NormalizedName(e), lastFile, StringComparison.OrdinalIgnoreCase), 1, 0)).ToList()
                For Each entry As ZipArchiveEntry In entries
                    Dim target As String = TargetOf(folder, NormalizedName(entry))
                    shipped.Add(target)
                    If String.Equals(NormalizedName(entry), SettingsFile, StringComparison.OrdinalIgnoreCase) AndAlso File.Exists(target) Then
                        ' New settings come with their defaults; the ones that are there stay.
                        Dim merged As JObject
                        Using reader As New StreamReader(entry.Open())
                            merged = JObject.Parse(reader.ReadToEnd())
                        End Using
                        merged.Merge(JObject.Parse(File.ReadAllText(target)), New JsonMergeSettings With {.MergeArrayHandling = MergeArrayHandling.Replace})
                        changes.WriteText(target, merged.ToString(Formatting.Indented))
                    Else
                        changes.Extract(entry, target)
                    End If
                Next
            End Using

            Dim webFiles As String = Path.Combine(folder, "wwwroot") & "\"
            For Each file As String In Directory.GetFiles(folder, "*", SearchOption.AllDirectories)
                If shipped.Contains(file) Then Continue For
                Dim extension As String = Path.GetExtension(file).ToLowerInvariant()
                If extension = ".dll" OrElse extension = ".exe" OrElse file.StartsWith(webFiles, StringComparison.OrdinalIgnoreCase) Then changes.Delete(file)
            Next
        End Sub

        ''' <summary>SharpPXE itself. Its settings stay, and what it serves is <see cref="SdsComponent.BootFiles"/>.</summary>
        Private Sub UpdateSharpPxe(changes As FileChanges)
            Dim folder As String = Path.GetDirectoryName(m_server.PxeExe)
            Using archive As ZipArchive = ZipFile.OpenRead(ServerPreparer.FindPackage(m_packageFolder, ServerPreparer.ServerPackagePattern))
                For Each entry As ZipArchiveEntry In archive.Entries.OrderBy(Function(e As ZipArchiveEntry) If(NormalizedName(e).EndsWith("/" & PxeProgram, StringComparison.OrdinalIgnoreCase), 1, 0))
                    Dim name As String = NormalizedName(entry)
                    If Not name.StartsWith(PxeFolderInPackage, StringComparison.OrdinalIgnoreCase) OrElse name.EndsWith("/", StringComparison.Ordinal) Then Continue For
                    name = name.Substring(PxeFolderInPackage.Length)
                    If name.StartsWith("files/", StringComparison.OrdinalIgnoreCase) OrElse String.Equals(name, PxeSettings, StringComparison.OrdinalIgnoreCase) Then Continue For
                    changes.Extract(entry, TargetOf(folder, name))
                Next
            End Using
        End Sub

        Private Shared Function TargetOf(folder As String, name As String) As String
            Dim root As String = Path.GetFullPath(folder).TrimEnd("\"c) & "\"
            Dim target As String = Path.GetFullPath(Path.Combine(root, name.Replace("/"c, "\"c)))
            If Not target.StartsWith(root, StringComparison.OrdinalIgnoreCase) Then Throw New InvalidDataException(Loc.Format("EntryOutsideFolder.Message", name))
            Return target
        End Function

#End Region

        ''' <summary>File changes that can be undone: the previous version of every file is kept until they are accepted.</summary>
        Private NotInheritable Class FileChanges

            ''' <summary>Changed files with their backup, Nothing for files that were not there. In order.</summary>
            Private ReadOnly m_backups As New List(Of KeyValuePair(Of String, String))()
            Private ReadOnly m_known As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            Private ReadOnly m_folder As String

            Public Sub New(folder As String)
                m_folder = folder
            End Sub

            Public ReadOnly Property BackupFolder As String
                Get
                    Return m_folder
                End Get
            End Property

            Public Sub Extract(entry As ZipArchiveEntry, target As String)
                Protect(target)
                Directory.CreateDirectory(Path.GetDirectoryName(target))
                entry.ExtractToFile(target, True)
            End Sub

            Public Sub CopyFile(source As String, target As String)
                Protect(target)
                Directory.CreateDirectory(Path.GetDirectoryName(target))
                File.Copy(source, target, True)
            End Sub

            Public Sub WriteText(target As String, text As String)
                Protect(target)
                File.WriteAllText(target, text, New UTF8Encoding(False))
            End Sub

            Public Sub Delete(target As String)
                Protect(target)
                File.Delete(target)
            End Sub

            Private Sub Protect(target As String)
                Dim backup As String = Nothing
                If File.Exists(target) Then
                    Directory.CreateDirectory(m_folder)
                    backup = Path.Combine(m_folder, m_backups.Count.ToString(Globalization.CultureInfo.InvariantCulture) & "_" & Path.GetFileName(target))
                End If
                Protect(target, backup)
            End Sub

            ''' <summary>Keeps the copy next to the file, where the same people can read it: for the database.</summary>
            Public Sub ProtectInPlace(target As String)
                Protect(target, If(File.Exists(target), target & ".beforeupdate", Nothing))
            End Sub

            Private Sub Protect(target As String, backup As String)
                If Not m_known.Add(target) Then Exit Sub
                If backup IsNot Nothing Then File.Copy(target, backup, True)
                m_backups.Add(New KeyValuePair(Of String, String)(target, backup))
            End Sub

            ''' <summary>
            ''' Puts every file back. One that cannot be put back does not stop the others: the first problem is thrown at
            ''' the end, and the backups stay.
            ''' </summary>
            Public Sub Undo()
                Dim problem As Exception = Nothing
                For i As Integer = m_backups.Count - 1 To 0 Step -1
                    Dim target As String = m_backups(i).Key
                    Dim backup As String = m_backups(i).Value
                    Try
                        If backup Is Nothing Then
                            If File.Exists(target) Then File.Delete(target)
                        ElseIf Not File.Exists(target) OrElse HashOf(target) <> HashOf(backup) Then
                            ' The file that made the update fail is often one that is in use, and it did not change.
                            File.Copy(backup, target, True)
                        End If
                    Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
                        If problem Is Nothing Then problem = ex
                    End Try
                Next
                If problem IsNot Nothing Then Throw New IOException(problem.Message, problem)
                Accept()
            End Sub

            ''' <summary>Removes the backups. One that stays behind does no harm.</summary>
            Public Sub Accept()
                For Each item As KeyValuePair(Of String, String) In m_backups
                    Try
                        If item.Value IsNot Nothing Then File.Delete(item.Value)
                    Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
                        Trace.TraceWarning("Could not delete {0}: {1}", item.Value, ex.Message)
                    End Try
                Next
                Try
                    If Directory.Exists(m_folder) Then Directory.Delete(m_folder)
                Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
                    Trace.TraceWarning("Could not delete {0}: {1}", m_folder, ex.Message)
                End Try
            End Sub

        End Class

    End Class

End Namespace
