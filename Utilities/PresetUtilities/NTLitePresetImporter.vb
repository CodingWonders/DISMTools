Imports System.IO
Imports System.Text.RegularExpressions
Imports System.Xml.Linq
Imports NTLite.Interop
Imports DISMTools.Elements
Imports DISMTools.Elements.Contemporaneus.ImageOperations
Imports DISMTools.Utilities.ReportingUtilities

Namespace Utilities.PresetUtilities

    ''' <summary>
    ''' What an entry of an imported NTLite preset asks for. The values are in the order the entries are shown
    ''' </summary>
    Public Enum NTLiteImportKind As Integer
        EnableFeature = 0
        DisableFeature
        AddCapability
        RemoveCapability
        AddPackage
        AddAppx
        RemoveAppx
        AddDriver
        SetService
    End Enum

    ''' <summary>
    ''' Why an entry of an imported NTLite preset cannot be applied. Each value has a text in the ImportNTLitePreset section of the language files (Reason.Name)
    ''' </summary>
    Public Enum NTLiteImportReason As Integer
        ''' <summary>
        ''' The entry can be applied
        ''' </summary>
        None = 0
        ''' <summary>
        ''' The entry seems to be an AppX package, and is matched with the applications of the image before it is applied
        ''' </summary>
        AppxPending
        ''' <summary>
        ''' The component is not an AppX package provisioned in the image: NTLite's own components have no DISM equivalent
        ''' </summary>
        NotAppxPackage
        ''' <summary>
        ''' The package is in NTLite's folder of downloaded updates ([UPDATECACHE])
        ''' </summary>
        UpdateCache
        ''' <summary>
        ''' The driver was imported by NTLite from the computer it ran on (host_imported)
        ''' </summary>
        HostImported
        ''' <summary>
        ''' The file does not exist on this computer
        ''' </summary>
        FileMissing
        ''' <summary>
        ''' The start type of the service is not one Windows uses
        ''' </summary>
        UnknownStartType
        ''' <summary>
        ''' The preset does not say whether to enable or disable the feature
        ''' </summary>
        UnknownState
        ''' <summary>
        ''' Encrypted AppX packages can only be added to the active installation
        ''' </summary>
        EncryptedPackage
    End Enum

    ''' <summary>
    ''' One change asked for by an NTLite preset
    ''' </summary>
    Public Class NTLiteImportEntry

        ''' <summary>
        ''' What the entry asks for
        ''' </summary>
        Public Property Kind As NTLiteImportKind

        ''' <summary>
        ''' The name of the feature, capability, service or component, or the path of the file
        ''' </summary>
        Public Property Name As String = ""

        ''' <summary>
        ''' The display name NTLite gives the component, for components to remove. Empty if the preset has none
        ''' </summary>
        Public Property DisplayName As String = ""

        ''' <summary>
        ''' Why the entry cannot be applied, or None
        ''' </summary>
        Public Property Reason As NTLiteImportReason

        ''' <summary>
        ''' The full names of the provisioned AppX packages a component to remove was matched to
        ''' </summary>
        Public Property FullNames As New List(Of String)

        ''' <summary>
        ''' The start type to give a service
        ''' </summary>
        Public Property StartType As WindowsService.ServiceStartType = WindowsService.ServiceStartType.Unknown

        ''' <summary>
        ''' Whether the service is a device driver (ExtraServices in the preset)
        ''' </summary>
        Public Property IsDriver As Boolean

        ''' <summary>
        ''' Whether an AppX package to add is a framework package, which is added as a dependency of the applications
        ''' </summary>
        Public Property IsFramework As Boolean

        ''' <summary>
        ''' The identity of an AppX package to add, from its manifest or, when it cannot be read, from its file name. Nothing for other entries
        ''' </summary>
        Public Property AppxIdentity As AppxPackage

        ''' <summary>
        ''' Whether the entry can be applied as it is
        ''' </summary>
        Public ReadOnly Property CanApply As Boolean
            Get
                Return Reason = NTLiteImportReason.None
            End Get
        End Property

        ''' <summary>
        ''' Whether the entry can be chosen to be applied: it can be applied, or it is an AppX package that has not been matched yet
        ''' </summary>
        Public ReadOnly Property CanBeChosen As Boolean
            Get
                Return Reason = NTLiteImportReason.None OrElse Reason = NTLiteImportReason.AppxPending
            End Get
        End Property

        Public Overrides Function ToString() As String
            Return Kind.ToString() & ": " & Name & If(Reason = NTLiteImportReason.None, "", " (" & Reason.ToString() & ")")
        End Function

    End Class

    ''' <summary>
    ''' An NTLite preset read to be applied, with its entries and what it has that cannot be applied
    ''' </summary>
    Public Class NTLitePresetImport

        Private ReadOnly _preset As NTLitePreset
        Private ReadOnly _presetFile As String
        Private ReadOnly _entries As New List(Of NTLiteImportEntry)

        Friend Sub New(Preset As NTLitePreset, PresetFile As String)
            _preset = Preset
            _presetFile = PresetFile
        End Sub

        ''' <summary>
        ''' The preset as NTLite.Interop read it
        ''' </summary>
        Public ReadOnly Property Preset As NTLitePreset
            Get
                Return _preset
            End Get
        End Property

        Public ReadOnly Property PresetFile As String
            Get
                Return _presetFile
            End Get
        End Property

        ''' <summary>
        ''' The entries, grouped by kind in the order of NTLiteImportKind, and in the order of the preset within a kind
        ''' </summary>
        Public ReadOnly Property Entries As List(Of NTLiteImportEntry)
            Get
                Return _entries
            End Get
        End Property

        ''' <summary>
        ''' The number of settings in Tweaks/Settings, which only NTLite knows how to apply
        ''' </summary>
        Public Property TweakCount As Integer

        ''' <summary>
        ''' The number of scheduled tasks to remove
        ''' </summary>
        Public Property ScheduledTaskCount As Integer

        ''' <summary>
        ''' The number of registry files and power schemes
        ''' </summary>
        Public Property RegistryItemCount As Integer

        ''' <summary>
        ''' The number of installers (.exe files) in the packages
        ''' </summary>
        Public Property InstallerCount As Integer

        ''' <summary>
        ''' The number of unattended setup components
        ''' </summary>
        Public ReadOnly Property UnattendedComponentCount As Integer
            Get
                If _preset.Unattended Is Nothing Then Return 0
                Return _preset.Unattended.Passes.Sum(Function(pass) pass.Components.Count)
            End Get
        End Property

        ''' <summary>
        ''' The number of post-setup items
        ''' </summary>
        Public ReadOnly Property PostSetupItemCount As Integer
            Get
                Return _preset.PostSetupItems.Count
            End Get
        End Property

        ''' <summary>
        ''' Whether the preset says how to save the image (format, rebuild, split, ISO file)
        ''' </summary>
        Public ReadOnly Property HasOutputOptions As Boolean
            Get
                Dim output As PresetOutput = _preset.Output
                If output Is Nothing Then Return False
                Return output.Format.HasValue OrElse output.RebuildImage OrElse output.SplitSize.HasValue OrElse output.CreateIso OrElse Not String.IsNullOrEmpty(output.IsoPath)
            End Get
        End Property

        ''' <summary>
        ''' Whether the preset asks for a cleanup of the component store
        ''' </summary>
        Public ReadOnly Property HasComponentCleanup As Boolean
            Get
                Dim cleanup As String = If(_preset.ComponentCleanup, "").Trim()
                Return cleanup <> "" AndAlso cleanup <> "0" AndAlso Not String.Equals(cleanup, "false", StringComparison.OrdinalIgnoreCase)
            End Get
        End Property

        ''' <summary>
        ''' Whether any entry is a component that may be an AppX package and has not been matched with the applications of the image
        ''' </summary>
        Public ReadOnly Property HasPendingAppxRemovals As Boolean
            Get
                Return _entries.Any(Function(entry) entry.Reason = NTLiteImportReason.AppxPending)
            End Get
        End Property

        ''' <summary>
        ''' Matches the components to remove with the AppX packages provisioned in the image, by the name part of their full names
        ''' </summary>
        ''' <param name="ProvisionedFullNames">The full names of the provisioned AppX packages, or Nothing when they are not known yet</param>
        ''' <remarks>Without the full names, the components that look like AppX package names wait to be matched (AppxPending)</remarks>
        Public Sub MatchAppxRemovals(ProvisionedFullNames As IEnumerable(Of String))
            Dim fullNames As List(Of String) = Nothing
            If ProvisionedFullNames IsNot Nothing Then fullNames = ProvisionedFullNames.Where(Function(fullName) Not String.IsNullOrEmpty(fullName)).
                                                                                        Distinct(StringComparer.OrdinalIgnoreCase).ToList()
            For Each entry As NTLiteImportEntry In _entries.Where(Function(importEntry) importEntry.Kind = NTLiteImportKind.RemoveAppx)
                entry.FullNames.Clear()
                If fullNames Is Nothing Then
                    entry.Reason = If(NTLitePresetImporter.IsLikelyAppxName(entry.Name), NTLiteImportReason.AppxPending, NTLiteImportReason.NotAppxPackage)
                    Continue For
                End If
                Dim id As String = entry.Name
                entry.FullNames.AddRange(fullNames.Where(Function(fullName) String.Equals(AppxRevertMatcher.GetNamePart(fullName, 0), id, StringComparison.OrdinalIgnoreCase)))
                entry.Reason = If(entry.FullNames.Count > 0, NTLiteImportReason.None, NTLiteImportReason.NotAppxPackage)
            Next
        End Sub

    End Class

    ''' <summary>
    ''' Reads NTLite presets with the NTLite.Interop library and turns their entries into image operation steps
    ''' </summary>
    ''' <remarks>
    ''' This is NTLitePresetExporter the other way around:
    ''' - Features are enabled (30) or disabled (31), and capabilities (names with a tilde) are added (64) or removed (68).
    ''' - Packages (.cab and .msu) are added in selective mode (26), in the order of the preset.
    ''' - AppX packages are added (37). Framework packages are attached as dependencies of the applications.
    ''' - Components to remove that are provisioned AppX packages of the image are removed (38) by full name. The others are NTLite's own.
    ''' - Drivers (.inf files) are added (75).
    ''' - Services and device drivers get their start type (980).
    ''' Steps run in this order: removals first, then packages and updates, then features, capabilities and applications, then drivers and services.
    ''' Unattended settings, post-setup items, tweaks, scheduled tasks, registry files and how to save the image are only counted.
    ''' </remarks>
    Public NotInheritable Class NTLitePresetImporter

        Private Const PresetNamespace As String = "urn:schemas-nliteos-com:pn.v1"
        Private Const UpdateCachePrefix As String = "[UPDATECACHE]"
        Private Const HostImportedPrefix As String = "host_imported"

        ''' <summary>
        ''' The order the kinds of entries are applied in
        ''' </summary>
        Private Shared ReadOnly StepOrder As NTLiteImportKind() = {NTLiteImportKind.RemoveAppx, NTLiteImportKind.RemoveCapability, NTLiteImportKind.DisableFeature,
                                                                   NTLiteImportKind.AddPackage, NTLiteImportKind.EnableFeature, NTLiteImportKind.AddCapability,
                                                                   NTLiteImportKind.AddAppx, NTLiteImportKind.AddDriver, NTLiteImportKind.SetService}

        ''' <summary>
        ''' Names of framework packages, used when the manifest of a package cannot be read
        ''' </summary>
        Private Shared ReadOnly FrameworkNamePrefixes As String() = {"Microsoft.VCLibs.", "Microsoft.NET.Native.Framework.", "Microsoft.NET.Native.Runtime.",
                                                                     "Microsoft.UI.Xaml.", "Microsoft.WindowsAppRuntime.", "Microsoft.Services.Store.Engagement",
                                                                     "Microsoft.Advertising.Xaml", "Microsoft.DirectXRuntime"}

        Private Shared ReadOnly AppxNamePattern As New Regex("^[A-Za-z0-9][A-Za-z0-9\-]*(\.[A-Za-z0-9\-]+)+$")

        Private Sub New()
        End Sub

        ''' <summary>
        ''' Reads an NTLite preset and works out which of its entries can be applied
        ''' </summary>
        ''' <param name="PresetFile">The preset (.xml)</param>
        ''' <param name="ProvisionedAppxFullNames">The full names of the AppX packages provisioned in the image, or Nothing when they are not known yet</param>
        ''' <param name="WorkDirectory">A folder to extract AppX manifests to. It is deleted afterwards. Nothing to use a temporary folder</param>
        ''' <exception cref="InvalidDataException">The file is not an NTLite preset</exception>
        Public Shared Function Load(PresetFile As String, ProvisionedAppxFullNames As IEnumerable(Of String), Optional WorkDirectory As String = Nothing) As NTLitePresetImport
            DynaLog.LogMessage("Reading NTLite preset " & Quote(PresetFile) & "...")
            Dim preset As NTLitePreset = NTLitePreset.Load(PresetFile)
            Dim import As New NTLitePresetImport(preset, PresetFile)
            If String.IsNullOrEmpty(WorkDirectory) Then WorkDirectory = Path.Combine(Path.GetTempPath(), "DISMTools_NTLiteImport_" & Process.GetCurrentProcess().Id)

            For Each feature As PresetFeature In preset.Features
                AddFeatureEntry(import, feature, NTLiteImportKind.EnableFeature, NTLiteImportKind.DisableFeature)
            Next
            For Each capability As PresetFeature In preset.Capabilities
                AddFeatureEntry(import, capability, NTLiteImportKind.AddCapability, NTLiteImportKind.RemoveCapability)
            Next
            For Each packageFile As String In preset.Packages
                import.Entries.Add(New NTLiteImportEntry() With {.Kind = NTLiteImportKind.AddPackage, .Name = packageFile, .Reason = CheckFile(packageFile)})
            Next
            Try
                For Each packageFile As String In preset.AppxPackages
                    import.Entries.Add(CreateAppxEntry(packageFile, WorkDirectory))
                Next
            Finally
                Try
                    If Directory.Exists(WorkDirectory) Then Directory.Delete(WorkDirectory, True)
                Catch ex As Exception
                    DynaLog.LogMessage("Could not delete the folder of AppX manifests. Error message: " & ex.Message)
                End Try
            End Try
            For Each component As PresetComponent In preset.RemovedComponents
                If String.IsNullOrEmpty(component.Id) Then Continue For
                import.Entries.Add(New NTLiteImportEntry() With {.Kind = NTLiteImportKind.RemoveAppx, .Name = component.Id, .DisplayName = If(component.DisplayName, "")})
            Next
            import.MatchAppxRemovals(ProvisionedAppxFullNames)
            For Each driverFile As String In preset.Drivers
                import.Entries.Add(New NTLiteImportEntry() With {.Kind = NTLiteImportKind.AddDriver, .Name = driverFile, .Reason = CheckFile(driverFile)})
            Next
            For Each service As PresetService In preset.Services
                If String.IsNullOrEmpty(service.Name) Then Continue For
                Dim entry As New NTLiteImportEntry() With {.Kind = NTLiteImportKind.SetService, .Name = service.Name, .IsDriver = service.IsDriver}
                If service.StartType = NTLite.Interop.ServiceStartType.Unknown OrElse Not [Enum].IsDefined(GetType(NTLite.Interop.ServiceStartType), service.StartType) Then
                    entry.Reason = NTLiteImportReason.UnknownStartType
                Else
                    ' Both libraries use the values of the Start value of services
                    entry.StartType = CType(CInt(service.StartType), WindowsService.ServiceStartType)
                End If
                import.Entries.Add(entry)
            Next

            ' Sort by kind, keeping the order of the preset within each kind
            Dim sorted As List(Of NTLiteImportEntry) = import.Entries.Select(Function(entry, index) New With {.Entry = entry, .Index = index}).
                                                                     OrderBy(Function(item) CInt(item.Entry.Kind)).ThenBy(Function(item) item.Index).
                                                                     Select(Function(item) item.Entry).ToList()
            import.Entries.Clear()
            import.Entries.AddRange(sorted)

            CountUnloadedItems(import, PresetFile)
            DynaLog.LogMessage("The preset has " & import.Entries.Count & " entries, of which " & import.Entries.Where(Function(entry) entry.CanApply).Count() & " can be applied.")
            Return import
        End Function

        Private Shared Sub AddFeatureEntry(Import As NTLitePresetImport, Feature As PresetFeature, EnableKind As NTLiteImportKind, DisableKind As NTLiteImportKind)
            If String.IsNullOrEmpty(Feature.Name) Then Exit Sub
            Dim entry As New NTLiteImportEntry() With {.Name = Feature.Name}
            If Feature.Enabled.HasValue Then
                entry.Kind = If(Feature.Enabled.Value, EnableKind, DisableKind)
            Else
                entry.Kind = EnableKind
                entry.Reason = NTLiteImportReason.UnknownState
            End If
            Import.Entries.Add(entry)
        End Sub

        ''' <summary>
        ''' Checks whether a file of the preset can be used on this computer
        ''' </summary>
        Private Shared Function CheckFile(FilePath As String) As NTLiteImportReason
            If FilePath.StartsWith(UpdateCachePrefix, StringComparison.OrdinalIgnoreCase) Then Return NTLiteImportReason.UpdateCache
            If FilePath.StartsWith(HostImportedPrefix, StringComparison.OrdinalIgnoreCase) Then Return NTLiteImportReason.HostImported
            ' Relative paths are relative to NTLite, not to DISMTools
            If Not Path.IsPathRooted(FilePath) OrElse Not File.Exists(FilePath) Then Return NTLiteImportReason.FileMissing
            Return NTLiteImportReason.None
        End Function

        Private Shared Function CreateAppxEntry(PackageFile As String, WorkDirectory As String) As NTLiteImportEntry
            Dim entry As New NTLiteImportEntry() With {.Kind = NTLiteImportKind.AddAppx, .Name = PackageFile, .Reason = CheckFile(PackageFile)}
            If entry.Reason <> NTLiteImportReason.None Then Return entry
            If AppxManifestScanner.IsEncryptedPackage(PackageFile) Then
                entry.Reason = NTLiteImportReason.EncryptedPackage
                Return entry
            End If

            ' The manifest says what the package is. When it cannot be read (7-Zip missing, damaged package), the file name is used
            Dim info As AppxManifestInfo = AppxManifestScanner.Scan(PackageFile, WorkDirectory, False)
            If info IsNot Nothing AndAlso info.HasIdentity Then
                entry.AppxIdentity = info.ToAppxPackage()
                If Not info.IsBundle Then
                    Dim manifest As String = If(info.IsFolder, AppxManifestScanner.FindFolderManifest(PackageFile), Path.Combine(WorkDirectory, AppxManifestScanner.ManifestFileName))
                    entry.IsFramework = IsFrameworkManifest(manifest)
                End If
            Else
                entry.AppxIdentity = GetIdentityFromFileName(PackageFile)
                entry.IsFramework = IsFrameworkName(entry.AppxIdentity.PackageName)
            End If
            entry.AppxIdentity.PackageFile = PackageFile
            DynaLog.LogMessage("AppX package " & Quote(PackageFile) & ": " & entry.AppxIdentity.PackageName & If(entry.IsFramework, " (framework)", ""))
            Return entry
        End Function

        ''' <summary>
        ''' Determines whether the manifest of a package says it is a framework package (Properties/Framework)
        ''' </summary>
        Friend Shared Function IsFrameworkManifest(ManifestFile As String) As Boolean
            Try
                If String.IsNullOrEmpty(ManifestFile) OrElse Not File.Exists(ManifestFile) Then Return False
                Dim document As XDocument = XDocument.Load(ManifestFile)
                Return document.Descendants().Any(Function(element) element.Name.LocalName = "Framework" AndAlso
                                                                    element.Parent IsNot Nothing AndAlso element.Parent.Name.LocalName = "Properties" AndAlso
                                                                    String.Equals(element.Value.Trim(), "true", StringComparison.OrdinalIgnoreCase))
            Catch ex As Exception
                DynaLog.LogMessage("Could not read the manifest " & Quote(ManifestFile) & ". Error message: " & ex.Message)
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Determines whether a package name is the name of a known framework package
        ''' </summary>
        Friend Shared Function IsFrameworkName(PackageName As String) As Boolean
            If String.IsNullOrEmpty(PackageName) Then Return False
            Return FrameworkNamePrefixes.Any(Function(prefix) PackageName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
        End Function

        ''' <summary>
        ''' Gets what the file name of a package says about it. Downloaded packages are often named after their full name (Name_Version_Architecture_...)
        ''' </summary>
        Friend Shared Function GetIdentityFromFileName(PackageFile As String) As AppxPackage
            Dim fileName As String = Path.GetFileNameWithoutExtension(PackageFile)
            Dim package As New AppxPackage()
            package.PackageFile = PackageFile
            package.PackageName = AppxRevertMatcher.GetNamePart(fileName, 0)
            package.PackageVersion = AppxRevertMatcher.GetNamePart(fileName, 1)
            Dim architecture As String = AppxRevertMatcher.GetNamePart(fileName, 2)
            Dim knownArchitectures As String() = {"x86", "x64", "arm", "arm64", "neutral"}
            package.PackageArchitecture = If(knownArchitectures.Contains(architecture, StringComparer.OrdinalIgnoreCase), architecture, "")
            package.PackagePublisher = ""
            package.StubPackageOption = StubPreference.NoPreference
            Return package
        End Function

        ''' <summary>
        ''' Determines whether a component ID of a preset looks like the name of an AppX package (Microsoft.BingWeather), and not like one of NTLite's own IDs (zipfolder, kl-0000040a)
        ''' </summary>
        Public Shared Function IsLikelyAppxName(Id As String) As Boolean
            If String.IsNullOrEmpty(Id) Then Return False
            Return AppxNamePattern.IsMatch(Id)
        End Function

        ''' <summary>
        ''' Counts what the preset has that NTLite.Interop does not read: tweaks, scheduled tasks, registry files and power schemes, and installers
        ''' </summary>
        ''' <remarks>Older snapshots (sections with a date attribute) are skipped, like the library does</remarks>
        Private Shared Sub CountUnloadedItems(Import As NTLitePresetImport, PresetFile As String)
            Try
                Dim document As XDocument = XDocument.Load(PresetFile)
                Dim ns As XNamespace = PresetNamespace
                Dim root As XElement = document.Root
                Dim tweaks As XElement = root.Elements(ns + "Tweaks").FirstOrDefault()
                If tweaks IsNot Nothing Then
                    Import.TweakCount = CurrentSections(tweaks, ns + "Settings").SelectMany(Function(section) section.Descendants(ns + "Tweak")).Count()
                    Import.ScheduledTaskCount = CurrentSections(tweaks, ns + "ScheduledTasks").SelectMany(Function(section) section.Descendants(ns + "Tweak")).Count()
                End If
                Import.RegistryItemCount = CurrentSections(root, ns + "Registry").SelectMany(Function(section) section.Elements().Where(Function(element) element.Name = ns + "File" OrElse
                                                                                                                                                             element.Name = ns + "Item" OrElse
                                                                                                                                                             element.Name = ns + "PowerScheme")).Count()
                Dim packageFiles As IEnumerable(Of XElement) = CurrentSections(root, ns + "Packages").SelectMany(Function(section) section.Elements(ns + "File")).
                                                               Concat(root.Elements(ns + "AddPackages").SelectMany(Function(section) section.Elements(ns + "Package")))
                Import.InstallerCount = packageFiles.Where(Function(element) element.Value.Trim().EndsWith(".exe", StringComparison.OrdinalIgnoreCase)).Count()
            Catch ex As Exception
                DynaLog.LogMessage("Could not count the items of the preset that cannot be imported. Error message: " & ex.Message)
            End Try
        End Sub

        Private Shared Function CurrentSections(Parent As XElement, Name As XName) As IEnumerable(Of XElement)
            Return Parent.Elements(Name).Where(Function(section) section.Attribute("date") Is Nothing)
        End Function

        ''' <summary>
        ''' Creates the step that mounts an image with write permissions, to apply a preset to it afterwards
        ''' </summary>
        ''' <param name="ImageFile">The image file</param>
        ''' <param name="ImageIndex">The index to mount</param>
        ''' <remarks>The mount directory is the one of the progress panel</remarks>
        Public Shared Function BuildMountStep(ImageFile As String, ImageIndex As Integer) As ImageOperationStep
            Return New ImageOperationStep(15, New Dictionary(Of String, Object) From {
                                              {MountImageIO.OptionSourceImg, ImageFile},
                                              {MountImageIO.OptionImgIndex, ImageIndex},
                                              {MountImageIO.OptionIsReadOnly, False},
                                              {MountImageIO.OptionIsOptimized, False},
                                              {MountImageIO.OptionIsIntegrityTested, False}
                                          }, False)
        End Function

        ''' <summary>
        ''' Creates the steps that apply entries of a preset to the image being serviced
        ''' </summary>
        ''' <param name="Entries">The entries to apply. Entries that cannot be applied (including AppX packages that were not matched) are left out</param>
        ''' <returns>One step per kind of entry, in the order they should run. Every option of each operation is given, as the progress panel puts them on top of its own fields</returns>
        Public Shared Function BuildSteps(Entries As IEnumerable(Of NTLiteImportEntry)) As List(Of ImageOperationStep)
            Dim chosen As List(Of NTLiteImportEntry) = Entries.Where(Function(entry) entry IsNot Nothing AndAlso entry.CanApply).ToList()
            Dim steps As New List(Of ImageOperationStep)
            For Each kind As NTLiteImportKind In StepOrder
                Dim currentKind As NTLiteImportKind = kind
                Dim kindEntries As List(Of NTLiteImportEntry) = chosen.Where(Function(entry) entry.Kind = currentKind).ToList()
                If kindEntries.Count = 0 Then Continue For
                Dim names As List(Of String) = kindEntries.Select(Function(entry) entry.Name).Distinct(StringComparer.OrdinalIgnoreCase).ToList()
                Dim operationStep As ImageOperationStep = Nothing
                Select Case kind
                    Case NTLiteImportKind.EnableFeature
                        ' Parents are enabled too, as NTLite does
                        operationStep = New ImageOperationStep(30, New Dictionary(Of String, Object) From {
                                                                   {EnableFeaturesIO.OptionFeatureNames, names},
                                                                   {EnableFeaturesIO.OptionUseParentPackage, False},
                                                                   {EnableFeaturesIO.OptionParentPackageName, ""},
                                                                   {EnableFeaturesIO.OptionUseSource, False},
                                                                   {EnableFeaturesIO.OptionSource, ""},
                                                                   {EnableFeaturesIO.OptionOnlyUseSourceWhenNeeded, False},
                                                                   {EnableFeaturesIO.OptionFeaturesRequiringSource, New List(Of String)},
                                                                   {EnableFeaturesIO.OptionEnableAllParents, True},
                                                                   {EnableFeaturesIO.OptionContactWindowsUpdate, False},
                                                                   {EnableFeaturesIO.OptionCommit, False}
                                                               })
                    Case NTLiteImportKind.DisableFeature
                        ' The payload is kept, so the features can be enabled again without a source
                        operationStep = New ImageOperationStep(31, New Dictionary(Of String, Object) From {
                                                                   {DisableFeaturesIO.OptionFeatureNames, names},
                                                                   {DisableFeaturesIO.OptionUseParentPackage, False},
                                                                   {DisableFeaturesIO.OptionParentPackageName, ""},
                                                                   {DisableFeaturesIO.OptionRemovePayload, False}
                                                               })
                    Case NTLiteImportKind.AddCapability
                        operationStep = New ImageOperationStep(64, New Dictionary(Of String, Object) From {
                                                                   {AddCapabilitiesIO.OptionCapabilityIds, names},
                                                                   {AddCapabilitiesIO.OptionUseSource, False},
                                                                   {AddCapabilitiesIO.OptionSource, ""},
                                                                   {AddCapabilitiesIO.OptionLimitWindowsUpdateAccess, False},
                                                                   {AddCapabilitiesIO.OptionCommit, False}
                                                               })
                    Case NTLiteImportKind.RemoveCapability
                        operationStep = New ImageOperationStep(68, New Dictionary(Of String, Object) From {
                                                                   {RemoveCapabilitiesIO.OptionCapabilityIds, names}
                                                               })
                    Case NTLiteImportKind.AddPackage
                        ' The order of the preset is kept, as updates can depend on others (servicing stack updates go first)
                        operationStep = New ImageOperationStep(26, New Dictionary(Of String, Object) From {
                                                                   {AddPackagesIO.OptionSource, Path.GetDirectoryName(names(0))},
                                                                   {AddPackagesIO.OptionAdditionMode, AddPackagesIO.AdditionModeSelective},
                                                                   {AddPackagesIO.OptionPackages, names},
                                                                   {AddPackagesIO.OptionIgnoreApplicabilityChecks, False},
                                                                   {AddPackagesIO.OptionPreventIfPendingOnline, False},
                                                                   {AddPackagesIO.OptionCommit, False}
                                                               })
                    Case NTLiteImportKind.AddAppx
                        operationStep = New ImageOperationStep(37, New Dictionary(Of String, Object) From {
                                                                   {AddProvisionedAppxPackagesIO.OptionPackages, BuildAppxPackages(kindEntries)},
                                                                   {AddProvisionedAppxPackagesIO.OptionUseLicenseFile, False},
                                                                   {AddProvisionedAppxPackagesIO.OptionLicenseFile, ""},
                                                                   {AddProvisionedAppxPackagesIO.OptionUseCustomDataFile, False},
                                                                   {AddProvisionedAppxPackagesIO.OptionCustomDataFile, ""},
                                                                   {AddProvisionedAppxPackagesIO.OptionUseAllRegions, True},
                                                                   {AddProvisionedAppxPackagesIO.OptionRegions, ""},
                                                                   {AddProvisionedAppxPackagesIO.OptionCommit, False}
                                                               })
                    Case NTLiteImportKind.RemoveAppx
                        ' DISM removes provisioned packages by full name
                        Dim fullNames As New List(Of String)
                        Dim displayNames As New List(Of String)
                        For Each entry As NTLiteImportEntry In kindEntries
                            For Each fullName As String In entry.FullNames
                                If fullNames.Contains(fullName, StringComparer.OrdinalIgnoreCase) Then Continue For
                                fullNames.Add(fullName)
                                displayNames.Add(If(String.IsNullOrEmpty(entry.DisplayName), entry.Name, entry.DisplayName))
                            Next
                        Next
                        If fullNames.Count = 0 Then Continue For
                        operationStep = New ImageOperationStep(38, New Dictionary(Of String, Object) From {
                                                                   {RemoveProvisionedAppxPackagesIO.OptionPackageNames, fullNames},
                                                                   {RemoveProvisionedAppxPackagesIO.OptionDisplayNames, displayNames}
                                                               })
                    Case NTLiteImportKind.AddDriver
                        operationStep = New ImageOperationStep(75, New Dictionary(Of String, Object) From {
                                                                   {AddDriversIO.OptionDriverPackages, names},
                                                                   {AddDriversIO.OptionRecursiveFolders, New List(Of String)},
                                                                   {AddDriversIO.OptionDriverPackSources, New List(Of Elements.DriverPacks.DriverPackSource)},
                                                                   {AddDriversIO.OptionForceUnsigned, False},
                                                                   {AddDriversIO.OptionCommit, False}
                                                               })
                    Case NTLiteImportKind.SetService
                        ' When a service is listed more than once, the last start type wins
                        Dim settings As New Dictionary(Of String, ServiceSettingChange)(StringComparer.OrdinalIgnoreCase)
                        For Each entry As NTLiteImportEntry In kindEntries
                            settings.Remove(entry.Name)
                            settings(entry.Name) = New ServiceSettingChange() With {.Name = entry.Name, .StartType = entry.StartType}
                        Next
                        operationStep = New ImageOperationStep(980, New Dictionary(Of String, Object) From {
                                                                   {SetServiceSettingsIO.OptionServices, settings.Values.ToList()}
                                                               })
                End Select
                If operationStep IsNot Nothing Then steps.Add(operationStep)
            Next
            DynaLog.LogMessage("Created " & steps.Count & " step(s) to apply " & chosen.Count & " entries of the preset.")
            Return steps
        End Function

        ''' <summary>
        ''' Creates the AppX packages to add. Framework packages become dependencies of the applications with a matching architecture;
        ''' those that no application needs are added on their own, before the applications
        ''' </summary>
        Private Shared Function BuildAppxPackages(Entries As List(Of NTLiteImportEntry)) As List(Of AppxPackage)
            Dim frameworks As List(Of NTLiteImportEntry) = Entries.Where(Function(entry) entry.IsFramework).ToList()
            Dim applications As List(Of NTLiteImportEntry) = Entries.Where(Function(entry) Not entry.IsFramework).ToList()
            Dim usedFrameworks As New HashSet(Of NTLiteImportEntry)
            Dim applicationPackages As New List(Of AppxPackage)
            For Each application As NTLiteImportEntry In applications
                Dim package As AppxPackage = CopyIdentity(application)
                For Each framework As NTLiteImportEntry In frameworks
                    If Not IsArchitectureCompatible(GetArchitecture(application), GetArchitecture(framework)) Then Continue For
                    package.PackageSpecifiedDependencies.Add(New AppxDependency() With {
                                                                 .DependencyFile = framework.Name,
                                                                 .DependencyName = If(framework.AppxIdentity IsNot Nothing, framework.AppxIdentity.PackageName, ""),
                                                                 .DependencyVersion = If(framework.AppxIdentity IsNot Nothing, framework.AppxIdentity.PackageVersion, "")
                                                             })
                    usedFrameworks.Add(framework)
                Next
                applicationPackages.Add(package)
            Next
            Dim packages As New List(Of AppxPackage)
            packages.AddRange(frameworks.Where(Function(framework) Not usedFrameworks.Contains(framework)).Select(Function(framework) CopyIdentity(framework)))
            packages.AddRange(applicationPackages)
            Return packages
        End Function

        Private Shared Function CopyIdentity(Entry As NTLiteImportEntry) As AppxPackage
            Dim identity As AppxPackage = If(Entry.AppxIdentity, GetIdentityFromFileName(Entry.Name))
            Dim package As New AppxPackage()
            package.PackageFile = Entry.Name
            package.PackageName = If(identity.PackageName, "")
            package.PackagePublisher = If(identity.PackagePublisher, "")
            package.PackageVersion = If(identity.PackageVersion, "")
            package.PackageArchitecture = If(identity.PackageArchitecture, "")
            package.PackageLicenseFile = ""
            package.PackageCustomDataFile = ""
            package.PackageRegions = ""
            package.SupportsStub = identity.SupportsStub
            package.StubPackageOption = StubPreference.NoPreference
            Return package
        End Function

        Private Shared Function GetArchitecture(Entry As NTLiteImportEntry) As String
            If Entry.AppxIdentity Is Nothing Then Return ""
            Return If(Entry.AppxIdentity.PackageArchitecture, "")
        End Function

        ''' <summary>
        ''' Determines whether a framework package can be a dependency of an application: either is neutral, or both have the same architecture.
        ''' Bundles, which have packages for several architectures, take every framework
        ''' </summary>
        Friend Shared Function IsArchitectureCompatible(ApplicationArchitecture As String, FrameworkArchitecture As String) As Boolean
            If ApplicationArchitecture = "" OrElse String.Equals(ApplicationArchitecture, "neutral", StringComparison.OrdinalIgnoreCase) Then Return True
            If FrameworkArchitecture = "" OrElse String.Equals(FrameworkArchitecture, "neutral", StringComparison.OrdinalIgnoreCase) Then Return True
            Return String.Equals(ApplicationArchitecture, FrameworkArchitecture, StringComparison.OrdinalIgnoreCase)
        End Function

        Private Shared Function Quote(Text As String) As String
            Return ControlChars.Quote & Text & ControlChars.Quote
        End Function

    End Class

End Namespace
