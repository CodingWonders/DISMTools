Imports System.IO
Imports NTLite.Interop
Imports DISMTools.Elements.Contemporaneus.ImageOperations
Imports DISMTools.Utilities.ReportingUtilities

Namespace Utilities.PresetUtilities

    ''' <summary>
    ''' An NTLite preset that is ready to be saved, and what could not be exported as recorded
    ''' </summary>
    Public Class NTLitePresetExport

        Private ReadOnly _preset As NTLitePreset
        Private ReadOnly _issues As List(Of PresetExportIssue)

        Friend Sub New(Preset As NTLitePreset, Issues As List(Of PresetExportIssue))
            _preset = Preset
            _issues = Issues
        End Sub

        Public ReadOnly Property Preset As NTLitePreset
            Get
                Return _preset
            End Get
        End Property

        Public ReadOnly Property Issues As List(Of PresetExportIssue)
            Get
                Return _issues
            End Get
        End Property

        ''' <summary>
        ''' The number of changes in the preset: features, capabilities, packages, removed apps, drivers and services
        ''' </summary>
        Public ReadOnly Property EntryCount As Integer
            Get
                Return _preset.Features.Count + _preset.Capabilities.Count + _preset.Packages.Count + _preset.AppxPackages.Count +
                       _preset.RemovedComponents.Count + _preset.Drivers.Count + _preset.Services.Count
            End Get
        End Property

    End Class

    ''' <summary>
    ''' Makes NTLite presets from the tasks of recorded changes, with the NTLite.Interop library
    ''' </summary>
    ''' <remarks>
    ''' NTLite presets keep paths to files instead of the files, and only have the changes NTLite makes itself:
    ''' - Features (30, 31) and capabilities (64, 68), which presets store together.
    ''' - Package files (26) and AppX packages (37) with their dependencies, which presets store together.
    ''' - Provisioned AppX packages to remove (38), by package name.
    ''' - Driver INF files (75). Driver folders are turned into the INF files they have.
    ''' - Service start types (980 and service changes).
    ''' Everything else is left out with an issue, and so are the options presets do not have. When a feature, capability or service is
    ''' changed more than once, the last change is kept.
    ''' </remarks>
    Public NotInheritable Class NTLitePresetExporter

        Private Shared ReadOnly PackageExtensions As String() = {".cab", ".msu"}
        Private Shared ReadOnly AppxExtensions As String() = {".appx", ".appxbundle", ".msix", ".msixbundle"}

        Private ReadOnly _preset As New NTLitePreset()
        Private ReadOnly _issues As New List(Of PresetExportIssue)
        ' Features, capabilities and services by name, so the last change wins
        Private ReadOnly _features As New Dictionary(Of String, PresetFeature)(StringComparer.OrdinalIgnoreCase)
        Private ReadOnly _capabilities As New Dictionary(Of String, PresetFeature)(StringComparer.OrdinalIgnoreCase)
        Private ReadOnly _services As New Dictionary(Of String, PresetService)(StringComparer.OrdinalIgnoreCase)

        Private Sub New()
        End Sub

        ''' <summary>
        ''' Makes an NTLite preset from tasks
        ''' </summary>
        ''' <param name="Tasks">The tasks (see PresetTaskCollector)</param>
        ''' <param name="SourceImage">The image the changes were made to</param>
        Public Shared Function Prepare(Tasks As List(Of PresetTask), SourceImage As ChangeImageInfo) As NTLitePresetExport
            Dim exporter As New NTLitePresetExporter()
            exporter._preset.Date = DateTime.Now
            exporter._preset.SourceImage = DescribeImage(SourceImage)
            exporter._preset.SourceImageMode = "offline"
            For Each task As PresetTask In If(Tasks, New List(Of PresetTask))
                exporter.AddTask(task)
            Next
            exporter._preset.Features.AddRange(exporter._features.Values)
            exporter._preset.Capabilities.AddRange(exporter._capabilities.Values)
            exporter._preset.Services.AddRange(exporter._services.Values)
            Return New NTLitePresetExport(exporter._preset, exporter._issues)
        End Function

        ''' <summary>
        ''' Saves a prepared preset, replacing the file if it exists
        ''' </summary>
        Public Shared Sub Save(Export As NTLitePresetExport, PresetFile As String)
            If Export Is Nothing Then Throw New ArgumentNullException("Export")
            Export.Preset.Save(PresetFile)
        End Sub

        Private Sub AddTask(Task As PresetTask)
            Select Case Task.OperationNumber
                Case 30
                    SetStates(_features, Task.GetOptionItems(EnableFeaturesIO.OptionFeatureNames), True)
                    If Task.GetOptionBoolean(EnableFeaturesIO.OptionUseSource) Then AddOptionIssue(Task, EnableFeaturesIO.OptionSource)
                Case 31
                    SetStates(_features, Task.GetOptionItems(DisableFeaturesIO.OptionFeatureNames), False)
                    If Task.GetOptionBoolean(DisableFeaturesIO.OptionRemovePayload) Then AddOptionIssue(Task, DisableFeaturesIO.OptionRemovePayload)
                Case 64
                    SetStates(_capabilities, Task.GetOptionItems(AddCapabilitiesIO.OptionCapabilityIds), True)
                    If Task.GetOptionBoolean(AddCapabilitiesIO.OptionUseSource) Then AddOptionIssue(Task, AddCapabilitiesIO.OptionSource)
                Case 68
                    SetStates(_capabilities, Task.GetOptionItems(RemoveCapabilitiesIO.OptionCapabilityIds), False)
                Case 26
                    AddPackages(Task)
                Case 37
                    AddAppxPackages(Task)
                Case 38
                    RemoveAppxPackages(Task)
                Case 75
                    AddDrivers(Task)
                Case 980
                    SetServices(Task)
                Case Else
                    _issues.Add(New PresetExportIssue(Task, PresetExportIssueReason.Unsupported, ExcludesTask:=True))
            End Select
        End Sub

        Private Shared Sub SetStates(Target As Dictionary(Of String, PresetFeature), Names As IEnumerable(Of String), Enabled As Boolean)
            For Each name As String In Names.Where(Function(itemName) Not String.IsNullOrWhiteSpace(itemName))
                ' Removed from the dictionary first, so a changed entry moves to the end, where it was changed last
                Target.Remove(name)
                Target(name) = New PresetFeature() With {.Name = name, .Enabled = Enabled}
            Next
        End Sub

        Private Sub AddPackages(Task As PresetTask)
            Select Case Task.GetOptionInteger(AddPackagesIO.OptionAdditionMode, AddPackagesIO.AdditionModeRecursive)
                Case AddPackagesIO.AdditionModeRecursive
                    ' Presets list package files, so the files of the folder are listed
                    Dim source As String = Task.GetOptionValue(AddPackagesIO.OptionSource)
                    If Not Directory.Exists(source) Then
                        _issues.Add(New PresetExportIssue(Task, PresetExportIssueReason.ResourceMissing, "", source, ExcludesTask:=True))
                        Exit Sub
                    End If
                    AddFiles(Task, _preset.Packages, Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories).Where(Function(file) HasExtension(file, PackageExtensions)).OrderBy(Function(file) file, StringComparer.OrdinalIgnoreCase))
                Case AddPackagesIO.AdditionModeSelective
                    For Each packageFile As String In Task.GetOptionItems(AddPackagesIO.OptionPackages)
                        If HasExtension(packageFile, PackageExtensions) Then
                            AddFiles(Task, _preset.Packages, {packageFile})
                        Else
                            _issues.Add(New PresetExportIssue(Task, PresetExportIssueReason.Unsupported, packageFile))
                        End If
                    Next
                Case Else
                    ' Update manifests have no equivalent
                    _issues.Add(New PresetExportIssue(Task, PresetExportIssueReason.Unsupported, ExcludesTask:=True))
            End Select
        End Sub

        Private Sub AddAppxPackages(Task As PresetTask)
            Dim packagesOption As ChangeValue = Task.GetOption(AddProvisionedAppxPackagesIO.OptionPackages)
            If packagesOption Is Nothing OrElse packagesOption.Items Is Nothing Then Exit Sub
            For Each packageItem As ChangeValueItem In packagesOption.Items
                Dim packageFile As String = PresetTaskCollector.GetProperty(packageItem, "PackageFile")
                If packageFile = "" Then Continue For
                If Not HasExtension(packageFile, AppxExtensions) Then
                    ' Folders with unpacked applications, and encrypted packages, have no equivalent
                    _issues.Add(New PresetExportIssue(Task, PresetExportIssueReason.Unsupported, packageFile))
                    Continue For
                End If

                ' Dependencies go first, so they are there when the package is added
                Dim item As ChangeItem = Task.Items.FirstOrDefault(Function(changeItem) String.Equals(changeItem.Name, packageFile, StringComparison.OrdinalIgnoreCase))
                Dim dependencies As ChangeValue = PresetTaskCollector.GetDetailValue(item, "DependencyFiles")
                If dependencies Is Nothing Then
                    _issues.Add(New PresetExportIssue(Task, PresetExportIssueReason.DependenciesNotRecorded, packageFile))
                ElseIf dependencies.Items IsNot Nothing Then
                    AddFiles(Task, _preset.AppxPackages, dependencies.Items.Select(Function(dependency) dependency.Value).Where(Function(value) Not String.IsNullOrEmpty(value)))
                End If
                AddFiles(Task, _preset.AppxPackages, {packageFile})

                If PresetTaskCollector.GetProperty(packageItem, "PackageLicenseFile") <> "" Then AddOptionIssue(Task, "LicenseFile", packageFile)
                If PresetTaskCollector.GetProperty(packageItem, "PackageCustomDataFile") <> "" Then AddOptionIssue(Task, "CustomDataFile", packageFile)
                If PresetTaskCollector.GetProperty(packageItem, "PackageRegions") <> "" Then AddOptionIssue(Task, "Regions", packageFile)
                Dim stubOption As String = PresetTaskCollector.GetProperty(packageItem, "StubPackageOption")
                If stubOption <> "" AndAlso Not String.Equals(stubOption, Elements.StubPreference.NoPreference.ToString(), StringComparison.OrdinalIgnoreCase) Then
                    AddOptionIssue(Task, "StubPackageOption", packageFile)
                End If
            Next
        End Sub

        Private Sub RemoveAppxPackages(Task As PresetTask)
            Dim packageNames As List(Of String) = Task.GetOptionItems(RemoveProvisionedAppxPackagesIO.OptionPackageNames)
            Dim displayNames As List(Of String) = Task.GetOptionItems(RemoveProvisionedAppxPackagesIO.OptionDisplayNames)
            For index As Integer = 0 To packageNames.Count - 1
                ' Presets remove apps by package name (Microsoft.BingWeather), without the version and publisher of the full name
                Dim id As String = AppxRevertMatcher.GetNamePart(packageNames(index), 0)
                If id = "" OrElse _preset.RemovedComponents.Any(Function(component) String.Equals(component.Id, id, StringComparison.OrdinalIgnoreCase)) Then Continue For
                Dim displayName As String = If(index < displayNames.Count, displayNames(index), "")
                ' Display names go between single quotes, so they cannot end with one
                _preset.RemovedComponents.Add(New PresetComponent() With {.Id = id, .DisplayName = If(displayName = "", Nothing, displayName.TrimEnd("'"c))})
            Next
        End Sub

        Private Sub AddDrivers(Task As PresetTask)
            Dim recursiveFolders As New HashSet(Of String)(Task.GetOptionItems(AddDriversIO.OptionRecursiveFolders), StringComparer.OrdinalIgnoreCase)
            Dim packSources As ChangeValue = Task.GetOption(AddDriversIO.OptionDriverPackSources)
            If Task.GetOptionBoolean(AddDriversIO.OptionForceUnsigned) Then AddOptionIssue(Task, AddDriversIO.OptionForceUnsigned)
            For Each driverPackage As String In Task.GetOptionItems(AddDriversIO.OptionDriverPackages)
                Dim item As ChangeItem = Task.Items.FirstOrDefault(Function(changeItem) String.Equals(changeItem.Name, driverPackage, StringComparison.OrdinalIgnoreCase))
                Dim fromPack As Boolean = PresetTaskCollector.GetDetail(item, "DriverPackFile") <> "" OrElse
                                          (packSources IsNot Nothing AndAlso packSources.Items IsNot Nothing AndAlso
                                           packSources.Items.Any(Function(source) String.Equals(PresetTaskCollector.GetProperty(source, "Folder"), driverPackage, StringComparison.OrdinalIgnoreCase)))
                If fromPack Then
                    _issues.Add(New PresetExportIssue(Task, PresetExportIssueReason.DriverPackNotSupported, driverPackage))
                ElseIf Directory.Exists(driverPackage) Then
                    Dim searchOption As SearchOption = If(recursiveFolders.Contains(driverPackage), SearchOption.AllDirectories, SearchOption.TopDirectoryOnly)
                    AddFiles(Task, _preset.Drivers, Directory.EnumerateFiles(driverPackage, "*.inf", searchOption).OrderBy(Function(file) file, StringComparer.OrdinalIgnoreCase))
                ElseIf File.Exists(driverPackage) Then
                    AddFiles(Task, _preset.Drivers, {driverPackage})
                Else
                    ' A folder that no longer exists cannot be turned into INF files
                    _issues.Add(New PresetExportIssue(Task, PresetExportIssueReason.ResourceMissing, driverPackage, driverPackage))
                End If
            Next
        End Sub

        Private Sub SetServices(Task As PresetTask)
            For Each item As ChangeItem In Task.Items
                If ServiceChangeRecorder.IsDeleted(item) Then
                    _issues.Add(New PresetExportIssue(Task, PresetExportIssueReason.ServiceDeleted, item.Name))
                    Continue For
                End If
                Dim setting As ServiceSettingChange = ServiceChangeRecorder.ReadSettings(item, False)
                If setting Is Nothing Then Continue For
                If setting.DelayedStart.HasValue AndAlso setting.DelayedStart.Value Then AddOptionIssue(Task, "DelayedStart", item.Name)
                If setting.MinimalSafeBoot.HasValue Then AddOptionIssue(Task, "MinimalSafeBoot", item.Name)
                If setting.NetworkSafeBoot.HasValue Then AddOptionIssue(Task, "NetworkSafeBoot", item.Name)
                If Not setting.StartType.HasValue Then Continue For

                ' Boot and system start types are for device drivers, which presets keep apart from services
                Dim startType As Integer = CInt(setting.StartType.Value)
                _services.Remove(item.Name)
                _services(item.Name) = New PresetService() With {
                    .Name = item.Name,
                    .StartType = CType(startType, NTLite.Interop.ServiceStartType),
                    .IsDriver = startType <= 1
                }
            Next
        End Sub

        Private Sub AddOptionIssue(Task As PresetTask, OptionName As String, Optional ItemName As String = "")
            _issues.Add(New PresetExportIssue(Task, PresetExportIssueReason.OptionNotSupported, ItemName, OptionName))
        End Sub

        ''' <summary>
        ''' Adds files to a list of the preset, once each. Presets keep paths, so files that no longer exist are added with an issue: NTLite
        ''' will not find them unless they are put back
        ''' </summary>
        Private Sub AddFiles(Task As PresetTask, Target As List(Of String), Files As IEnumerable(Of String))
            For Each filePath As String In Files
                If Target.Contains(filePath, StringComparer.OrdinalIgnoreCase) Then Continue For
                Target.Add(filePath)
                If Not File.Exists(filePath) Then _issues.Add(New PresetExportIssue(Task, PresetExportIssueReason.ResourceMissing, filePath, filePath))
            Next
        End Sub

        Private Shared Function HasExtension(FilePath As String, Extensions As String()) As Boolean
            Return Extensions.Any(Function(extension) FilePath.EndsWith(extension, StringComparison.OrdinalIgnoreCase))
        End Function

        ''' <summary>
        ''' Describes the image for the preset, the way NTLite does: name, architecture and version
        ''' </summary>
        Private Shared Function DescribeImage(Image As ChangeImageInfo) As String
            If Image Is Nothing Then Return Nothing
            Dim parts As New List(Of String)
            If Image.Name <> "" Then parts.Add(Image.Name)
            If Image.Architecture <> "" Then parts.Add(Image.Architecture)
            Dim description As String = String.Join(" ", parts.ToArray())
            If Image.Version <> "" Then description = If(description = "", Image.Version, description & " - " & Image.Version)
            Return If(description = "", Nothing, description)
        End Function

    End Class

End Namespace
