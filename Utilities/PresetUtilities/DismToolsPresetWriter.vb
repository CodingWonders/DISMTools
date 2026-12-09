Imports System.IO
Imports System.Security.Cryptography
Imports System.Text
Imports System.Xml.Serialization
Imports DISMTools.Elements.Contemporaneus.ImageOperations
Imports DISMTools.Utilities.ReportingUtilities

Namespace Utilities.PresetUtilities

    ''' <summary>
    ''' A DISMTools preset that is ready to be saved: the preset, the files to pack with it, and what could not be exported as recorded
    ''' </summary>
    Public Class DismToolsPresetExport

        Private ReadOnly _preset As DismToolsPreset
        Private ReadOnly _entries As List(Of KeyValuePair(Of String, String))
        Private ReadOnly _issues As List(Of PresetExportIssue)

        Friend Sub New(Preset As DismToolsPreset, Entries As List(Of KeyValuePair(Of String, String)), Issues As List(Of PresetExportIssue))
            _preset = Preset
            _entries = Entries
            _issues = Issues
        End Sub

        Public ReadOnly Property Preset As DismToolsPreset
            Get
                Return _preset
            End Get
        End Property

        ''' <summary>
        ''' The files to pack: the name of each entry of the archive, and the file on disk
        ''' </summary>
        Public ReadOnly Property Entries As List(Of KeyValuePair(Of String, String))
            Get
                Return _entries
            End Get
        End Property

        Public ReadOnly Property Issues As List(Of PresetExportIssue)
            Get
                Return _issues
            End Get
        End Property

        ''' <summary>
        ''' The size of all the files to pack, in bytes
        ''' </summary>
        Public ReadOnly Property TotalSize As Long
            Get
                Return _preset.Resources.Sum(Function(resource) resource.Size)
            End Get
        End Property

    End Class

    ''' <summary>
    ''' Makes DISMTools presets (.dtpreset) from the tasks of recorded changes
    ''' </summary>
    ''' <remarks>
    ''' Making a preset has two steps, so the issues can be shown before anything is written: Prepare finds the files to pack and changes the
    ''' options to point to them, and Save writes the archive. What is packed:
    ''' - Packages (26): each package file. Packages added from a folder pack the CAB and MSU files of the folder, and update manifests pack
    '''   the folder of the manifest. Package removals by file (27) pack the files too.
    ''' - AppX packages (37): each package (file or folder), with its dependencies, license file and custom data file.
    ''' - Drivers (75): the folder of each INF file, each driver folder, and each driver pack (.dtdrvpak) drivers were chosen from.
    ''' - Provisioning packages (33) with their catalogs, and unattended answer files (79).
    ''' Sources of features, capabilities and image repairs are left as they are. Files that no longer exist keep their paths.
    ''' </remarks>
    Public NotInheritable Class DismToolsPresetWriter

        ''' <summary>
        ''' The extensions of the packages found in package folders
        ''' </summary>
        Private Shared ReadOnly PackageExtensions As String() = {".cab", ".msu"}

        Private ReadOnly _tasks As List(Of PresetTask)
        Private ReadOnly _preset As New DismToolsPreset()
        Private ReadOnly _entries As New List(Of KeyValuePair(Of String, String))
        Private ReadOnly _entryNames As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Private ReadOnly _issues As New List(Of PresetExportIssue)
        ''' <summary>
        ''' The preset path each packed file or folder got, by its full path, so it is packed once and every option that used it changes
        ''' </summary>
        Private ReadOnly _packedPaths As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
        Private _folderCounter As Integer

        Private Sub New(Tasks As List(Of PresetTask))
            _tasks = Tasks
        End Sub

        ''' <summary>
        ''' Prepares a preset: finds the files to pack and points the options of the tasks to them
        ''' </summary>
        ''' <param name="Tasks">The tasks (see PresetTaskCollector). They are copied, so they can be exported to other formats afterwards</param>
        ''' <param name="SourceImage">The image the changes were made to</param>
        Public Shared Function Prepare(Tasks As List(Of PresetTask), SourceImage As ChangeImageInfo) As DismToolsPresetExport
            Dim writer As New DismToolsPresetWriter(If(Tasks, New List(Of PresetTask)).Select(Function(task) task.Clone()).ToList())
            writer._preset.Program = ChangeRecordBuilder.CreateRecord("", 0, DateTimeOffset.Now, DateTimeOffset.Now, Nothing, "").Program
            writer._preset.Created = ChangeRecordBuilder.FormatTime(DateTimeOffset.Now)
            If SourceImage IsNot Nothing Then writer._preset.SourceImage = SourceImage
            For Each task As PresetTask In writer._tasks
                writer.AddTask(task)
            Next
            Return New DismToolsPresetExport(writer._preset, writer._entries, writer._issues)
        End Function

        ''' <summary>
        ''' Saves a prepared preset, replacing the file if it exists
        ''' </summary>
        ''' <param name="Export">The prepared preset</param>
        ''' <param name="PresetFile">The preset file to write</param>
        ''' <param name="ReportProgress">Called with the percentage done. Can be Nothing</param>
        Public Shared Sub Save(Export As DismToolsPresetExport, PresetFile As String, Optional ReportProgress As Action(Of Integer) = Nothing)
            If Export Is Nothing Then Throw New ArgumentNullException("Export")
            ' Hashes take a tenth of the progress, and packing the rest
            Dim fileResources As List(Of DismToolsPresetResource) = Export.Preset.Resources.Where(Function(resource) Not resource.IsFolder).ToList()
            For index As Integer = 0 To fileResources.Count - 1
                Dim resource As DismToolsPresetResource = fileResources(index)
                resource.Sha256 = ComputeSha256(resource.OriginalPath)
                If ReportProgress IsNot Nothing Then ReportProgress.Invoke(CInt(10 * (index + 1) / fileResources.Count))
            Next

            Dim manifestFile As String = Path.Combine(Path.GetTempPath(), "dtpreset_" & Guid.NewGuid().ToString("N") & ".xml")
            Try
                Using stream As New FileStream(manifestFile, FileMode.Create, FileAccess.Write)
                    Dim serializer As New XmlSerializer(GetType(DismToolsPreset))
                    Using writer As New StreamWriter(stream, New UTF8Encoding(True))
                        serializer.Serialize(writer, Export.Preset)
                    End Using
                End Using

                Dim archiveEntries As New List(Of KeyValuePair(Of String, String))
                archiveEntries.Add(New KeyValuePair(Of String, String)(DismToolsPreset.ManifestEntryName, manifestFile))
                archiveEntries.AddRange(Export.Entries)

                Dim compressor As New ZipCompressor()
                If ReportProgress IsNot Nothing Then
                    AddHandler compressor.ProgressChanged, Sub(sender As Object, e As ZipProgressEventArgs)
                                                               ReportProgress.Invoke(10 + CInt(90 * e.FilesProcessed / Math.Max(1, e.TotalFiles)))
                                                           End Sub
                End If
                compressor.CreateZip(archiveEntries, PresetFile, ZipCompressionMethod.Deflate)
            Finally
                Try
                    File.Delete(manifestFile)
                Catch ex As Exception
                End Try
            End Try
        End Sub

        Private Sub AddTask(Task As PresetTask)
            Select Case Task.OperationNumber
                Case 78
                    ' The drivers come from another image or installation, which the preset cannot carry
                    _issues.Add(New PresetExportIssue(Task, PresetExportIssueReason.Unsupported, ExcludesTask:=True))
                    Exit Sub
                Case 72
                    _issues.Add(New PresetExportIssue(Task, PresetExportIssueReason.ProductKeyNotRecorded, ExcludesTask:=True))
                    Exit Sub
                Case 71
                    If Task.GetOptionValue(SetImageEditionIO.OptionProductKey) <> "" Then
                        Task.SetOption(SetImageEditionIO.OptionProductKey, "")
                        _issues.Add(New PresetExportIssue(Task, PresetExportIssueReason.ProductKeyNotRecorded))
                    End If
                Case 26
                    PackPackageAddition(Task)
                Case 27
                    For Each packageFile As String In Task.GetOptionItems(RemovePackagesIO.OptionPackageFiles)
                        PackFile(Task, packageFile, DismToolsPresetResourceKind.Package, "packages", packageFile)
                    Next
                Case 30
                    If Task.GetOptionBoolean(EnableFeaturesIO.OptionUseSource) Then AddExternalSource(Task, Task.GetOptionValue(EnableFeaturesIO.OptionSource))
                Case 64
                    If Task.GetOptionBoolean(AddCapabilitiesIO.OptionUseSource) Then AddExternalSource(Task, Task.GetOptionValue(AddCapabilitiesIO.OptionSource))
                Case 32
                    If Task.GetOptionBoolean(CleanupImageIO.OptionUseRepairSource) Then AddExternalSource(Task, Task.GetOptionValue(CleanupImageIO.OptionRepairSource))
                Case 33
                    Dim packagePath As String = Task.GetOptionValue(AddProvisioningPackageIO.OptionPackagePath)
                    PackFile(Task, packagePath, DismToolsPresetResourceKind.ProvisioningPackage, "provisioning", packagePath)
                    Dim catalogPath As String = Task.GetOptionValue(AddProvisioningPackageIO.OptionCatalogPath)
                    If catalogPath <> "" Then PackFile(Task, catalogPath, DismToolsPresetResourceKind.ProvisioningCatalog, "provisioning", catalogPath)
                Case 37
                    PackAppxPackages(Task)
                Case 75
                    PackDrivers(Task)
                Case 79
                    Dim unattendFile As String = Task.GetOptionValue(ApplyUnattendIO.OptionUnattendFile)
                    PackFile(Task, unattendFile, DismToolsPresetResourceKind.UnattendFile, "unattend", unattendFile)
                Case 980
                    For Each item As ChangeItem In Task.Items.Where(Function(serviceItem) ServiceChangeRecorder.IsDeleted(serviceItem))
                        _issues.Add(New PresetExportIssue(Task, PresetExportIssueReason.ServiceDeleted, item.Name))
                    Next
            End Select

            ReplacePackedPaths(Task)
            Dim presetTask As New DismToolsPresetTask() With {
                .Number = Task.OperationNumber,
                .Name = Task.OperationName,
                .SourceChange = Task.SourceChange,
                .Options = Task.Options
            }
            If Task.OperationNumber = 980 Then
                ' Deleted and restored services have no settings to apply
                presetTask.Items = Task.Items.Where(Function(item) Not ServiceChangeRecorder.IsDeleted(item) AndAlso Not ServiceChangeRecorder.IsRestored(item)).Select(Function(item) item.Name).ToList()
            Else
                presetTask.Items = Task.Items.Select(Function(item) item.Name).ToList()
            End If
            _preset.Tasks.Add(presetTask)
        End Sub

        Private Sub PackPackageAddition(Task As PresetTask)
            Select Case Task.GetOptionInteger(AddPackagesIO.OptionAdditionMode, AddPackagesIO.AdditionModeRecursive)
                Case AddPackagesIO.AdditionModeRecursive
                    Dim source As String = Task.GetOptionValue(AddPackagesIO.OptionSource)
                    PackFolder(Task, source, DismToolsPresetResourceKind.PackageFolder, "packages", source,
                               Function(file) PackageExtensions.Contains(Path.GetExtension(file), StringComparer.OrdinalIgnoreCase))
                Case AddPackagesIO.AdditionModeSelective
                    For Each packageFile As String In Task.GetOptionItems(AddPackagesIO.OptionPackages)
                        PackFile(Task, packageFile, DismToolsPresetResourceKind.Package, "packages", packageFile)
                    Next
                Case Else
                    ' An update manifest lists the packages next to it
                    Dim manifests As List(Of String) = Task.GetOptionItems(AddPackagesIO.OptionPackages)
                    If manifests.Count = 0 Then Exit Sub
                    Dim manifestFolder As String = SafeGetDirectoryName(manifests(0))
                    Dim packedFolder As String = PackFolder(Task, manifestFolder, DismToolsPresetResourceKind.PackageFolder, "packages", manifests(0), Nothing)
                    If packedFolder IsNot Nothing Then _packedPaths(NormalizePath(manifests(0))) = packedFolder & "\" & Path.GetFileName(manifests(0))
            End Select
        End Sub

        ''' <summary>
        ''' Packs the AppX packages of a task, each in its own folder with its dependencies, license file and custom data file
        ''' </summary>
        Private Sub PackAppxPackages(Task As PresetTask)
            Dim packagesOption As ChangeValue = Task.GetOption(AddProvisionedAppxPackagesIO.OptionPackages)
            If packagesOption Is Nothing OrElse packagesOption.Items Is Nothing Then Exit Sub
            For Each packageItem As ChangeValueItem In packagesOption.Items
                Dim packageFile As String = PresetTaskCollector.GetProperty(packageItem, "PackageFile")
                If packageFile = "" Then Continue For
                Dim folder As String = NextFolder("appx")
                If IsDirectory(packageFile) Then
                    PackFolder(Task, packageFile, DismToolsPresetResourceKind.AppxPackage, folder, packageFile, Nothing, False)
                Else
                    PackFile(Task, packageFile, DismToolsPresetResourceKind.AppxPackage, folder, packageFile)
                End If
                Dim licenseFile As String = PresetTaskCollector.GetProperty(packageItem, "PackageLicenseFile")
                If licenseFile <> "" Then PackFile(Task, licenseFile, DismToolsPresetResourceKind.AppxLicense, folder, packageFile)
                Dim customDataFile As String = PresetTaskCollector.GetProperty(packageItem, "PackageCustomDataFile")
                If customDataFile <> "" Then PackFile(Task, customDataFile, DismToolsPresetResourceKind.AppxCustomData, folder, packageFile)

                ' Dependencies are recorded with the item, not with the options. Changes recorded before they were do not have them
                Dim item As ChangeItem = Task.Items.FirstOrDefault(Function(changeItem) String.Equals(changeItem.Name, packageFile, StringComparison.OrdinalIgnoreCase))
                Dim dependencies As ChangeValue = PresetTaskCollector.GetDetailValue(item, "DependencyFiles")
                If dependencies Is Nothing Then
                    _issues.Add(New PresetExportIssue(Task, PresetExportIssueReason.DependenciesNotRecorded, packageFile))
                    Continue For
                End If
                If packageItem.Properties Is Nothing Then packageItem.Properties = New List(Of ChangeProperty)
                For Each dependencyFile As String In If(dependencies.Items, New List(Of ChangeValueItem)).Select(Function(dependency) dependency.Value).Where(Function(value) Not String.IsNullOrEmpty(value))
                    PackFile(Task, dependencyFile, DismToolsPresetResourceKind.AppxDependency, folder & "/dependencies", packageFile)
                    packageItem.Properties.Add(New ChangeProperty() With {.Name = "DependencyFile", .Value = dependencyFile})
                Next
            Next
        End Sub

        ''' <summary>
        ''' Packs the drivers of a task. Drivers chosen from a driver pack point to the pack and the ID of the driver in it
        ''' </summary>
        Private Sub PackDrivers(Task As PresetTask)
            Dim packSources As ChangeValue = Task.GetOption(AddDriversIO.OptionDriverPackSources)
            For Each driverPackage As String In Task.GetOptionItems(AddDriversIO.OptionDriverPackages)
                Dim sourcePackFile As String = ""
                Dim driverId As String = ""
                Dim item As ChangeItem = Task.Items.FirstOrDefault(Function(changeItem) String.Equals(changeItem.Name, driverPackage, StringComparison.OrdinalIgnoreCase))
                If item IsNot Nothing Then
                    sourcePackFile = PresetTaskCollector.GetDetail(item, "DriverPackFile")
                    driverId = PresetTaskCollector.GetDetail(item, "DriverPackDriverId")
                End If
                If sourcePackFile = "" AndAlso packSources IsNot Nothing AndAlso packSources.Items IsNot Nothing Then
                    Dim source As ChangeValueItem = packSources.Items.FirstOrDefault(Function(packSource) String.Equals(PresetTaskCollector.GetProperty(packSource, "Folder"), driverPackage, StringComparison.OrdinalIgnoreCase))
                    If source IsNot Nothing Then
                        sourcePackFile = PresetTaskCollector.GetProperty(source, "PackFile")
                        driverId = PresetTaskCollector.GetProperty(source, "DriverId")
                    End If
                End If

                If sourcePackFile <> "" Then
                    Dim packedPack As String = PackFile(Task, sourcePackFile, DismToolsPresetResourceKind.DriverPack, "driverpacks", driverPackage)
                    If packedPack IsNot Nothing Then _packedPaths(NormalizePath(driverPackage)) = packedPack & DismToolsPreset.DriverIdSeparator & driverId
                ElseIf IsDirectory(driverPackage) Then
                    PackFolder(Task, driverPackage, DismToolsPresetResourceKind.DriverFolder, "drivers", driverPackage, Nothing)
                Else
                    ' A driver needs the files next to its INF file (catalog, binaries...), so the whole folder is packed
                    Dim driverFolder As String = SafeGetDirectoryName(driverPackage)
                    If Not File.Exists(driverPackage) OrElse driverFolder = "" Then
                        _issues.Add(New PresetExportIssue(Task, PresetExportIssueReason.ResourceMissing, driverPackage, driverPackage))
                        Continue For
                    End If
                    Dim packedFolder As String = PackFolder(Task, driverFolder, DismToolsPresetResourceKind.Driver, "drivers", driverPackage, Nothing)
                    If packedFolder IsNot Nothing Then _packedPaths(NormalizePath(driverPackage)) = packedFolder & "\" & Path.GetFileName(driverPackage)
                End If
            Next
        End Sub

        Private Sub AddExternalSource(Task As PresetTask, Source As String)
            If String.IsNullOrWhiteSpace(Source) Then Exit Sub
            _issues.Add(New PresetExportIssue(Task, PresetExportIssueReason.ExternalSource, "", Source))
        End Sub

        ''' <summary>
        ''' Packs a file
        ''' </summary>
        ''' <param name="Task">The task that uses the file</param>
        ''' <param name="SourceFile">The file</param>
        ''' <param name="Kind">What the file is for</param>
        ''' <param name="Folder">The folder of the archive to put it in, under resources</param>
        ''' <param name="ItemName">The item of the task the file belongs to, for issues</param>
        ''' <returns>The preset path of the file, or Nothing when it does not exist</returns>
        Private Function PackFile(Task As PresetTask, SourceFile As String, Kind As DismToolsPresetResourceKind, Folder As String, ItemName As String) As String
            If String.IsNullOrWhiteSpace(SourceFile) Then Return Nothing
            Dim key As String = NormalizePath(SourceFile)
            If _packedPaths.ContainsKey(key) Then Return _packedPaths(key)
            If Not File.Exists(SourceFile) Then
                _issues.Add(New PresetExportIssue(Task, PresetExportIssueReason.ResourceMissing, ItemName, SourceFile))
                Return Nothing
            End If

            Dim entryName As String = GetUniqueEntryName(DismToolsPreset.ResourcesFolderName & "/" & Folder & "/" & Path.GetFileName(SourceFile))
            _entries.Add(New KeyValuePair(Of String, String)(entryName, SourceFile))
            Dim presetPath As String = ToPresetPath(entryName)
            _packedPaths(key) = presetPath
            _preset.Resources.Add(New DismToolsPresetResource() With {
                .Id = _preset.Resources.Count + 1,
                .Kind = Kind,
                .Path = presetPath,
                .OriginalPath = SourceFile,
                .Size = New FileInfo(SourceFile).Length,
                .FileCount = 1
            })
            Return presetPath
        End Function

        ''' <summary>
        ''' Packs the files of a folder and its subfolders, in a folder of their own
        ''' </summary>
        ''' <param name="Filter">Which files to pack. Nothing packs all of them</param>
        ''' <param name="OwnFolder">Whether the folder gets a numbered folder of its own, so folders with the same name do not mix</param>
        ''' <returns>The preset path of the folder, or Nothing when it does not exist</returns>
        Private Function PackFolder(Task As PresetTask, SourceFolder As String, Kind As DismToolsPresetResourceKind, Folder As String, ItemName As String,
                                    Filter As Func(Of String, Boolean), Optional OwnFolder As Boolean = True) As String
            If String.IsNullOrWhiteSpace(SourceFolder) Then Return Nothing
            Dim key As String = NormalizePath(SourceFolder)
            If _packedPaths.ContainsKey(key) Then Return _packedPaths(key)
            If Not Directory.Exists(SourceFolder) Then
                _issues.Add(New PresetExportIssue(Task, PresetExportIssueReason.ResourceMissing, ItemName, SourceFolder))
                Return Nothing
            End If

            Dim folderName As String = New DirectoryInfo(SourceFolder).Name
            If folderName = "" OrElse folderName.Contains(":") Then folderName = "root"
            Dim baseEntry As String = DismToolsPreset.ResourcesFolderName & "/" & If(OwnFolder, NextFolder(Folder), Folder) & "/" & folderName
            Dim files As List(Of String) = Directory.EnumerateFiles(SourceFolder, "*", SearchOption.AllDirectories) _
                                                    .Where(Function(file) Filter Is Nothing OrElse Filter.Invoke(file)) _
                                                    .ToList()
            Dim size As Long = 0
            Dim fullFolder As String = Path.GetFullPath(SourceFolder).TrimEnd("\"c) & "\"
            For Each sourceFile As String In files
                Dim relative As String = Path.GetFullPath(sourceFile).Substring(fullFolder.Length).Replace("\"c, "/"c)
                Dim entryName As String = baseEntry & "/" & relative
                _entryNames.Add(entryName)
                _entries.Add(New KeyValuePair(Of String, String)(entryName, sourceFile))
                size += New FileInfo(sourceFile).Length
            Next

            Dim presetPath As String = ToPresetPath(baseEntry)
            _packedPaths(key) = presetPath
            _preset.Resources.Add(New DismToolsPresetResource() With {
                .Id = _preset.Resources.Count + 1,
                .Kind = Kind,
                .IsFolder = True,
                .Path = presetPath,
                .OriginalPath = SourceFolder,
                .Size = size,
                .FileCount = files.Count
            })
            Return presetPath
        End Function

        ''' <summary>
        ''' Points every value of the options of a task that is a packed file or folder to its preset path
        ''' </summary>
        Private Sub ReplacePackedPaths(Task As PresetTask)
            For Each changeOption As ChangeValue In Task.Options
                changeOption.Value = ReplacePath(changeOption.Value)
                If changeOption.Items IsNot Nothing Then
                    For Each item As ChangeValueItem In changeOption.Items
                        item.Value = ReplacePath(item.Value)
                        ReplacePropertyPaths(item.Properties)
                    Next
                End If
                ReplacePropertyPaths(changeOption.Properties)
            Next
        End Sub

        Private Sub ReplacePropertyPaths(Properties As List(Of ChangeProperty))
            If Properties Is Nothing Then Exit Sub
            For Each itemProperty As ChangeProperty In Properties
                itemProperty.Value = ReplacePath(itemProperty.Value)
            Next
        End Sub

        Private Function ReplacePath(Value As String) As String
            If String.IsNullOrWhiteSpace(Value) Then Return Value
            Dim presetPath As String = Nothing
            If _packedPaths.TryGetValue(NormalizePath(Value), presetPath) Then Return presetPath
            Return Value
        End Function

        ''' <summary>
        ''' Gets a new numbered folder under a folder of the archive, such as appx/001
        ''' </summary>
        Private Function NextFolder(Folder As String) As String
            _folderCounter += 1
            Return Folder & "/" & _folderCounter.ToString("000")
        End Function

        Private Function GetUniqueEntryName(EntryName As String) As String
            Dim candidate As String = EntryName
            Dim counter As Integer = 1
            While _entryNames.Contains(candidate)
                counter += 1
                Dim folder As String = EntryName.Substring(0, EntryName.LastIndexOf("/"c) + 1)
                Dim fileName As String = EntryName.Substring(folder.Length)
                candidate = folder & Path.GetFileNameWithoutExtension(fileName) & " (" & counter & ")" & Path.GetExtension(fileName)
            End While
            _entryNames.Add(candidate)
            Return candidate
        End Function

        Private Shared Function ToPresetPath(EntryName As String) As String
            Return DismToolsPreset.RootToken & "\" & EntryName.Replace("/"c, "\"c)
        End Function

        Private Shared Function NormalizePath(Value As String) As String
            Dim normalized As String = Value.Trim().Trim(""""c)
            Try
                normalized = Path.GetFullPath(normalized)
            Catch ex As Exception
            End Try
            Return normalized.TrimEnd("\"c, "/"c)
        End Function

        Private Shared Function IsDirectory(Value As String) As Boolean
            Try
                Return Directory.Exists(Value)
            Catch ex As Exception
                Return False
            End Try
        End Function

        Private Shared Function SafeGetDirectoryName(Value As String) As String
            Try
                Return If(Path.GetDirectoryName(Value), "")
            Catch ex As Exception
                Return ""
            End Try
        End Function

        Private Shared Function ComputeSha256(SourceFile As String) As String
            Using stream As FileStream = File.OpenRead(SourceFile)
                Using sha As SHA256 = SHA256.Create()
                    Return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", "")
                End Using
            End Using
        End Function

    End Class

End Namespace
