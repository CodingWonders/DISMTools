Imports System.Globalization
Imports System.IO
Imports DISMTools.Elements
Imports DISMTools.Elements.Contemporaneus.ImageOperations
Imports DISMTools.Elements.DriverPacks
Imports DISMTools.Utilities.ReportingUtilities

Namespace Utilities.PresetUtilities

    ''' <summary>
    ''' Why a task of a preset, or part of it, cannot be applied as it was recorded. Each value has a text in the ImportDTPreset section of
    ''' the language files (Reason.Name)
    ''' </summary>
    Public Enum PresetImportIssueReason As Integer
        ''' <summary>
        ''' DISMTools cannot apply this kind of task from a preset, so it is skipped
        ''' </summary>
        Unsupported
        ''' <summary>
        ''' The task has nothing to apply (no features, packages, drivers...), so it is skipped
        ''' </summary>
        NothingToApply
        ''' <summary>
        ''' A file or folder the task needs does not exist, so the item (or the task, when it needs it) is skipped
        ''' </summary>
        ResourceMissing
        ''' <summary>
        ''' An additional file (license, custom data, dependency or catalog) does not exist, so the task runs without it
        ''' </summary>
        OptionalResourceMissing
        ''' <summary>
        ''' The source of features, capabilities or image repairs does not exist, so the task runs without it
        ''' </summary>
        SourceMissing
        ''' <summary>
        ''' The driver pack a driver comes from could not be extracted, so the driver is skipped
        ''' </summary>
        DriverPackNotExtracted
        ''' <summary>
        ''' The driver pack does not have the driver, so it is skipped
        ''' </summary>
        DriverNotInPack
    End Enum

    ''' <summary>
    ''' Something about a task of a preset that cannot be applied as it was recorded
    ''' </summary>
    Public Class PresetImportIssue

        Public Sub New(TaskIndex As Integer, Task As DismToolsPresetTask, Reason As PresetImportIssueReason, Optional ItemName As String = "",
                       Optional Detail As String = "", Optional SkipsItem As Boolean = False, Optional SkipsTask As Boolean = False)
            Me.TaskIndex = TaskIndex
            Me.Task = Task
            Me.Reason = Reason
            Me.ItemName = If(ItemName, "")
            Me.Detail = If(Detail, "")
            Me.SkipsItem = SkipsItem
            Me.SkipsTask = SkipsTask
        End Sub

        ''' <summary>
        ''' The position of the task in the preset
        ''' </summary>
        Public Property TaskIndex As Integer

        Public Property Task As DismToolsPresetTask

        Public Property Reason As PresetImportIssueReason

        ''' <summary>
        ''' The item the issue is about. Empty when it is about the whole task
        ''' </summary>
        Public Property ItemName As String

        ''' <summary>
        ''' More information: the file, folder or driver pack the issue is about
        ''' </summary>
        Public Property Detail As String

        ''' <summary>
        ''' Whether the item is left out of the task
        ''' </summary>
        Public Property SkipsItem As Boolean

        ''' <summary>
        ''' Whether the whole task is skipped
        ''' </summary>
        Public Property SkipsTask As Boolean

    End Class

    ''' <summary>
    ''' What applying a task of a preset involves: the step that applies it, and what cannot be applied as recorded
    ''' </summary>
    Public Class PresetImportTaskPlan

        Private ReadOnly _taskIndex As Integer
        Private ReadOnly _task As DismToolsPresetTask
        Private ReadOnly _issues As New List(Of PresetImportIssue)

        Public Sub New(TaskIndex As Integer, Task As DismToolsPresetTask)
            _taskIndex = TaskIndex
            _task = Task
        End Sub

        ''' <summary>
        ''' The position of the task in the preset
        ''' </summary>
        Public ReadOnly Property TaskIndex As Integer
            Get
                Return _taskIndex
            End Get
        End Property

        Public ReadOnly Property Task As DismToolsPresetTask
            Get
                Return _task
            End Get
        End Property

        ''' <summary>
        ''' The step that applies the task, with every option of its operation. Nothing when the task is skipped
        ''' </summary>
        Public Property StepToRun As ImageOperationStep

        Public ReadOnly Property Issues As List(Of PresetImportIssue)
            Get
                Return _issues
            End Get
        End Property

        ''' <summary>
        ''' Whether the task will be applied
        ''' </summary>
        Public ReadOnly Property WillRun As Boolean
            Get
                Return StepToRun IsNot Nothing
            End Get
        End Property

        ''' <summary>
        ''' The number of items of the task that will be left out
        ''' </summary>
        Public ReadOnly Property SkippedItemCount As Integer
            Get
                Return _issues.Where(Function(issue) issue.SkipsItem).Select(Function(issue) issue.ItemName).Distinct(StringComparer.OrdinalIgnoreCase).Count()
            End Get
        End Property

    End Class

    ''' <summary>
    ''' What applying the tasks of a preset involves
    ''' </summary>
    Public Class DismToolsPresetImportPlan

        Private ReadOnly _tasks As New List(Of PresetImportTaskPlan)

        ''' <summary>
        ''' The tasks, in the order they run
        ''' </summary>
        Public ReadOnly Property Tasks As List(Of PresetImportTaskPlan)
            Get
                Return _tasks
            End Get
        End Property

        ''' <summary>
        ''' The steps of the tasks that will be applied, in order
        ''' </summary>
        Public ReadOnly Property Steps As List(Of ImageOperationStep)
            Get
                Return _tasks.Where(Function(task) task.WillRun).Select(Function(task) task.StepToRun).ToList()
            End Get
        End Property

        ''' <summary>
        ''' Everything that cannot be applied as recorded
        ''' </summary>
        Public ReadOnly Property Issues As List(Of PresetImportIssue)
            Get
                Return _tasks.SelectMany(Function(task) task.Issues).ToList()
            End Get
        End Property

    End Class

    ''' <summary>
    ''' A preset extracted to a folder, with the driver packs its tasks use
    ''' </summary>
    Public Class DismToolsPresetExtraction

        Private ReadOnly _workFolder As String
        Private ReadOnly _presetFolder As String
        Private ReadOnly _preset As DismToolsPreset
        Private ReadOnly _driverPackFolders As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
        Private ReadOnly _driverPackErrors As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)

        Public Sub New(WorkFolder As String, PresetFolder As String, Preset As DismToolsPreset)
            _workFolder = WorkFolder
            _presetFolder = PresetFolder
            _preset = Preset
        End Sub

        ''' <summary>
        ''' The folder with everything that was extracted. Delete it when the tasks have run (see DismToolsPresetImporter.DeleteWorkFolder)
        ''' </summary>
        Public ReadOnly Property WorkFolder As String
            Get
                Return _workFolder
            End Get
        End Property

        ''' <summary>
        ''' The folder the preset was extracted to, which {PresetRoot} paths resolve against
        ''' </summary>
        Public ReadOnly Property PresetFolder As String
            Get
                Return _presetFolder
            End Get
        End Property

        Public ReadOnly Property Preset As DismToolsPreset
            Get
                Return _preset
            End Get
        End Property

        ''' <summary>
        ''' The folder each driver pack was extracted to, by the full path of the pack
        ''' </summary>
        Public ReadOnly Property DriverPackFolders As Dictionary(Of String, String)
            Get
                Return _driverPackFolders
            End Get
        End Property

        ''' <summary>
        ''' Why each driver pack that could not be extracted failed, by the full path of the pack
        ''' </summary>
        Public ReadOnly Property DriverPackErrors As Dictionary(Of String, String)
            Get
                Return _driverPackErrors
            End Get
        End Property

    End Class

    ''' <summary>
    ''' Applies DISMTools presets (.dtpreset) to images: turns the recorded options of their tasks back into the steps of the progress panel
    ''' </summary>
    ''' <remarks>
    ''' Importing a preset has three steps:
    ''' 1. Plan without extracting (Extraction = Nothing) to show what the tasks will do. Packed files are assumed to be there.
    ''' 2. Extract the preset and the driver packs its tasks use (Extract), off the UI thread.
    ''' 3. Plan again with the extraction. The plan has the steps to run and the issues to show before running them: items whose files do
    '''    not exist are left out, and tasks with nothing left are skipped.
    ''' The progress panel merges the options of a step on top of its own fields, so every step gets every option of its operation. Saving
    ''' changes is left to the user (the Commit options are only logged).
    ''' </remarks>
    Public NotInheritable Class DismToolsPresetImporter

        ''' <summary>
        ''' The extension of driver packs
        ''' </summary>
        Private Const DriverPackExtension As String = ".dtdrvpak"

        Private Shared ReadOnly SupportedOperationNumbers As Integer() = {26, 27, 30, 31, 32, 33, 37, 38, 60, 64, 68, 71, 75, 76, 79, 980}

        Private Sub New()
        End Sub

        ''' <summary>
        ''' The operations the importer can apply
        ''' </summary>
        Public Shared ReadOnly Property SupportedOperations As Integer()
            Get
                Return CType(SupportedOperationNumbers.Clone(), Integer())
            End Get
        End Property

        Public Shared Function IsSupported(OperationNumber As Integer) As Boolean
            Return SupportedOperationNumbers.Contains(OperationNumber)
        End Function

#Region "Extraction"

        ''' <summary>
        ''' Creates a new, empty folder in the temporary folder to extract a preset to
        ''' </summary>
        Public Shared Function CreateWorkFolder() As String
            Dim folder As String = Path.Combine(Path.GetTempPath(), "dtpreset_import_" & Guid.NewGuid().ToString("N"))
            Directory.CreateDirectory(folder)
            Return folder
        End Function

        ''' <summary>
        ''' Deletes the folder a preset was extracted to. Errors are logged and ignored
        ''' </summary>
        Public Shared Sub DeleteWorkFolder(WorkFolder As String)
            If String.IsNullOrEmpty(WorkFolder) OrElse Not Directory.Exists(WorkFolder) Then Exit Sub
            Try
                ' Extracted files can be read-only, which keeps Directory.Delete from deleting them
                For Each extractedFile As String In Directory.EnumerateFiles(WorkFolder, "*", SearchOption.AllDirectories)
                    Try
                        File.SetAttributes(extractedFile, FileAttributes.Normal)
                    Catch ex As Exception
                    End Try
                Next
                Directory.Delete(WorkFolder, True)
                DynaLog.LogMessage("The extracted preset was deleted.")
            Catch ex As Exception
                DynaLog.LogMessage("Could not delete the extracted preset at " & WorkFolder & ". Error message: " & ex.Message)
            End Try
        End Sub

        ''' <summary>
        ''' Extracts a preset, and the driver packs the chosen tasks use, to a folder
        ''' </summary>
        ''' <param name="PresetFile">The preset file</param>
        ''' <param name="WorkFolder">The folder to extract everything to (see CreateWorkFolder). The preset goes to its preset folder, and driver packs to its driverpacks folder</param>
        ''' <param name="TaskIndices">The positions of the tasks to apply, so only the driver packs they use are extracted. Nothing for every task</param>
        ''' <param name="ReportProgress">Called with the percentage done. Can be Nothing</param>
        ''' <param name="SevenZipExecutable">7-Zip, used when a driver pack cannot be extracted otherwise. Can be Nothing</param>
        ''' <exception cref="InvalidDataException">The file is not a DISMTools preset</exception>
        ''' <remarks>Driver packs that cannot be extracted do not stop the extraction: their errors are in DriverPackErrors</remarks>
        Public Shared Function Extract(PresetFile As String, WorkFolder As String, TaskIndices As IEnumerable(Of Integer),
                                       Optional ReportProgress As Action(Of Integer) = Nothing, Optional SevenZipExecutable As String = Nothing) As DismToolsPresetExtraction
            Dim presetFolder As String = Path.Combine(WorkFolder, "preset")
            DynaLog.LogMessage("Extracting preset " & PresetFile & " to " & presetFolder & "...")
            If ReportProgress IsNot Nothing Then ReportProgress.Invoke(0)
            Dim preset As DismToolsPreset = DismToolsPresetReader.Extract(PresetFile, presetFolder)
            Dim extraction As New DismToolsPresetExtraction(WorkFolder, presetFolder, preset)

            ' Driver packs are extracted whole, once each, however many drivers come from them
            Dim indices As List(Of Integer) = If(TaskIndices Is Nothing, Enumerable.Range(0, preset.Tasks.Count).ToList(), TaskIndices.ToList())
            Dim packs As New List(Of String)
            For Each taskIndex As Integer In indices.Where(Function(index) index >= 0 AndAlso index < preset.Tasks.Count)
                Dim task As DismToolsPresetTask = preset.Tasks(taskIndex)
                If task.Number <> 75 Then Continue For
                For Each driverPackage As String In GetList(task, AddDriversIO.OptionDriverPackages)
                    Dim packPath As String = Nothing
                    Dim driverId As Integer
                    If Not TryParseDriverPackReference(driverPackage, packPath, driverId) Then Continue For
                    Dim fullPack As String = NormalizePath(DismToolsPreset.ResolvePath(packPath, presetFolder))
                    If Not packs.Contains(fullPack, StringComparer.OrdinalIgnoreCase) Then packs.Add(fullPack)
                Next
            Next

            ' The preset takes half the progress when there are driver packs, and the packs share the rest
            If ReportProgress IsNot Nothing Then ReportProgress.Invoke(If(packs.Count = 0, 100, 50))
            For packIndex As Integer = 0 To packs.Count - 1
                Dim packFile As String = packs(packIndex)
                Dim packFolder As String = Path.Combine(WorkFolder, "driverpacks", (packIndex + 1).ToString("000"))
                Dim progressStart As Integer = 50 + CInt(50 * packIndex / packs.Count)
                Dim progressSpan As Double = 50 / packs.Count
                Try
                    If Not File.Exists(packFile) Then Throw New FileNotFoundException("The driver pack does not exist.", packFile)
                    DynaLog.LogMessage("Extracting driver pack " & packFile & " to " & packFolder & "...")
                    Directory.CreateDirectory(packFolder)
                    Dim extractor As New ZipExtractor()
                    If Not String.IsNullOrEmpty(SevenZipExecutable) AndAlso File.Exists(SevenZipExecutable) Then extractor.SevenZipExecutablePath = SevenZipExecutable
                    If ReportProgress IsNot Nothing Then
                        AddHandler extractor.ProgressChanged, Sub(sender As Object, e As ZipProgressEventArgs)
                                                                  ReportProgress.Invoke(Math.Min(100, progressStart + CInt(progressSpan * Math.Max(0, Math.Min(100, e.Percentage)) / 100)))
                                                              End Sub
                    End If
                    extractor.ExtractAll(packFile, packFolder)
                    extraction.DriverPackFolders(packFile) = packFolder
                Catch ex As Exception
                    DynaLog.LogMessage("Could not extract driver pack " & packFile & ". Error message: " & ex.Message)
                    extraction.DriverPackErrors(packFile) = ex.Message
                End Try
            Next
            If ReportProgress IsNot Nothing Then ReportProgress.Invoke(100)
            Return extraction
        End Function

        ''' <summary>
        ''' Gets whether a value points to a driver of a driver pack ({PresetRoot}\resources\driverpacks\Name.dtdrvpak#ID), and the pack and the driver
        ''' </summary>
        Public Shared Function TryParseDriverPackReference(Value As String, ByRef PackPath As String, ByRef DriverId As Integer) As Boolean
            PackPath = Nothing
            DriverId = 0
            If String.IsNullOrEmpty(Value) Then Return False
            Dim separator As Integer = Value.LastIndexOf(DismToolsPreset.DriverIdSeparator, StringComparison.Ordinal)
            If separator <= 0 Then Return False
            Dim pack As String = Value.Substring(0, separator)
            If Not pack.EndsWith(DriverPackExtension, StringComparison.OrdinalIgnoreCase) Then Return False
            If Not Integer.TryParse(Value.Substring(separator + DismToolsPreset.DriverIdSeparator.Length), NumberStyles.Integer, CultureInfo.InvariantCulture, DriverId) Then Return False
            PackPath = pack
            Return True
        End Function

#End Region

#Region "Planning"

        ''' <summary>
        ''' Works out the steps that apply tasks of a preset, and what cannot be applied as recorded
        ''' </summary>
        ''' <param name="Preset">The preset. With an extraction, use the preset of the extraction</param>
        ''' <param name="TaskIndices">The positions of the tasks to apply, in the preset. Nothing for every task</param>
        ''' <param name="Extraction">The extracted preset, or Nothing to plan without extracting: files packed with the preset are taken to exist</param>
        Public Shared Function Plan(Preset As DismToolsPreset, TaskIndices As IEnumerable(Of Integer), Extraction As DismToolsPresetExtraction) As DismToolsPresetImportPlan
            Dim importPlan As New DismToolsPresetImportPlan()
            If Preset Is Nothing Then Return importPlan
            Dim indices As List(Of Integer) = If(TaskIndices Is Nothing, Enumerable.Range(0, Preset.Tasks.Count).ToList(), TaskIndices.Distinct().OrderBy(Function(index) index).ToList())
            For Each taskIndex As Integer In indices.Where(Function(index) index >= 0 AndAlso index < Preset.Tasks.Count)
                importPlan.Tasks.Add(New TaskBuilder(taskIndex, Preset.Tasks(taskIndex), Extraction).Build())
            Next
            Return importPlan
        End Function

        ''' <summary>
        ''' Creates the step that mounts an image with write permissions, so the preset can be applied to it. Queue it before the steps of the
        ''' preset, and give the progress panel the mount directory (its MountDir field)
        ''' </summary>
        ''' <param name="ImageFile">The image file</param>
        ''' <param name="ImageIndex">The index of the image to mount</param>
        ''' <returns>A step that stops the run when it fails</returns>
        Public Shared Function CreateMountStep(ImageFile As String, ImageIndex As Integer) As ImageOperationStep
            Return New ImageOperationStep(15, New Dictionary(Of String, Object) From {
                                              {MountImageIO.OptionSourceImg, ImageFile},
                                              {MountImageIO.OptionImgIndex, ImageIndex},
                                              {MountImageIO.OptionIsReadOnly, False},
                                              {MountImageIO.OptionIsOptimized, False},
                                              {MountImageIO.OptionIsIntegrityTested, False}
                                          }, False)
        End Function

        ''' <summary>
        ''' Points steps to an image that a step of the same run mounts. The progress panel takes the DISM API mount point and the version of
        ''' the image from the image of the project, which does not exist yet
        ''' </summary>
        ''' <param name="Steps">The steps of the preset</param>
        ''' <param name="MountDir">The directory the image is mounted to</param>
        ''' <param name="ImageVersion">The version of the image. Can be Nothing</param>
        Public Shared Sub SetMountedImage(Steps As IEnumerable(Of ImageOperationStep), MountDir As String, ImageVersion As Version)
            For Each stepToRun As ImageOperationStep In Steps
                If stepToRun.OptionOverrides Is Nothing Then stepToRun.OptionOverrides = New Dictionary(Of String, Object)
                stepToRun.OptionOverrides(CommonOptionKeys.MountString) = MountDir
                If ImageVersion IsNot Nothing Then stepToRun.OptionOverrides(CommonOptionKeys.ImageVersion) = ImageVersion
            Next
        End Sub

#End Region

#Region "Options"

        Friend Shared Function GetOption(Task As DismToolsPresetTask, Key As String) As ChangeValue
            If Task Is Nothing OrElse Task.Options Is Nothing Then Return Nothing
            Return Task.Options.FirstOrDefault(Function(changeOption) changeOption IsNot Nothing AndAlso String.Equals(changeOption.Key, Key, StringComparison.OrdinalIgnoreCase))
        End Function

        Friend Shared Function GetString(Task As DismToolsPresetTask, Key As String, Optional DefaultValue As String = "") As String
            Dim changeOption As ChangeValue = GetOption(Task, Key)
            If changeOption Is Nothing OrElse changeOption.Value Is Nothing Then Return DefaultValue
            Return changeOption.Value
        End Function

        Friend Shared Function GetBoolean(Task As DismToolsPresetTask, Key As String, Optional DefaultValue As Boolean = False) As Boolean
            Dim value As Boolean
            If Boolean.TryParse(GetString(Task, Key, ""), value) Then Return value
            Return DefaultValue
        End Function

        Friend Shared Function GetInteger(Task As DismToolsPresetTask, Key As String, Optional DefaultValue As Integer = 0) As Integer
            Dim value As Integer
            If Integer.TryParse(GetString(Task, Key, ""), NumberStyles.Integer, CultureInfo.InvariantCulture, value) Then Return value
            Return DefaultValue
        End Function

        ''' <summary>
        ''' Gets the values of a list option of simple values
        ''' </summary>
        Friend Shared Function GetList(Task As DismToolsPresetTask, Key As String) As List(Of String)
            Dim changeOption As ChangeValue = GetOption(Task, Key)
            If changeOption Is Nothing OrElse changeOption.Items Is Nothing Then Return New List(Of String)
            Return changeOption.Items.Where(Function(item) item IsNot Nothing AndAlso Not String.IsNullOrEmpty(item.Value)).Select(Function(item) item.Value).ToList()
        End Function

        ''' <summary>
        ''' Gets the items of a list option of objects
        ''' </summary>
        Friend Shared Function GetObjects(Task As DismToolsPresetTask, Key As String) As List(Of ChangeValueItem)
            Dim changeOption As ChangeValue = GetOption(Task, Key)
            If changeOption Is Nothing OrElse changeOption.Items Is Nothing Then Return New List(Of ChangeValueItem)
            Return changeOption.Items.Where(Function(item) item IsNot Nothing).ToList()
        End Function

        ''' <summary>
        ''' Gets every value of a property of an item, for properties that repeat (such as DependencyFile)
        ''' </summary>
        Friend Shared Function GetPropertyValues(Item As ChangeValueItem, PropertyName As String) As List(Of String)
            If Item Is Nothing OrElse Item.Properties Is Nothing Then Return New List(Of String)
            Return Item.Properties.Where(Function(itemProperty) String.Equals(itemProperty.Name, PropertyName, StringComparison.OrdinalIgnoreCase) AndAlso
                                                                Not String.IsNullOrEmpty(itemProperty.Value)).
                                   Select(Function(itemProperty) itemProperty.Value).ToList()
        End Function

        Friend Shared Function NormalizePath(Value As String) As String
            If String.IsNullOrEmpty(Value) Then Return ""
            Dim normalized As String = Value.Trim().Trim(""""c)
            Try
                normalized = Path.GetFullPath(normalized)
            Catch ex As Exception
            End Try
            Return normalized.TrimEnd("\"c, "/"c)
        End Function

#End Region

        ''' <summary>
        ''' Builds the step of a task
        ''' </summary>
        Private NotInheritable Class TaskBuilder

            Private ReadOnly _task As DismToolsPresetTask
            Private ReadOnly _extraction As DismToolsPresetExtraction
            Private ReadOnly _plan As PresetImportTaskPlan

            Public Sub New(TaskIndex As Integer, Task As DismToolsPresetTask, Extraction As DismToolsPresetExtraction)
                _task = Task
                _extraction = Extraction
                _plan = New PresetImportTaskPlan(TaskIndex, Task)
            End Sub

            ''' <summary>
            ''' Whether the preset was extracted. Without it, files packed with the preset are taken to exist
            ''' </summary>
            Private ReadOnly Property IsExtracted As Boolean
                Get
                    Return _extraction IsNot Nothing
                End Get
            End Property

            Public Function Build() As PresetImportTaskPlan
                Dim options As Dictionary(Of String, Object) = Nothing
                Try
                    Select Case _task.Number
                        Case 26 : options = BuildAddPackages()
                        Case 27 : options = BuildRemovePackages()
                        Case 30 : options = BuildEnableFeatures()
                        Case 31 : options = BuildDisableFeatures()
                        Case 32 : options = BuildCleanupImage()
                        Case 33 : options = BuildAddProvisioningPackage()
                        Case 37 : options = BuildAddAppxPackages()
                        Case 38 : options = BuildRemoveAppxPackages()
                        Case 60 : options = BuildSetKeyboardLayeredDriver()
                        Case 64 : options = BuildAddCapabilities()
                        Case 68 : options = BuildRemoveCapabilities()
                        Case 71 : options = BuildSetImageEdition()
                        Case 75 : options = BuildAddDrivers()
                        Case 76 : options = BuildRemoveDrivers()
                        Case 79 : options = BuildApplyUnattend()
                        Case 980 : options = BuildSetServiceSettings()
                        Case Else
                            AddIssue(PresetImportIssueReason.Unsupported, SkipsTask:=True)
                    End Select
                Catch ex As Exception
                    DynaLog.LogMessage("Could not prepare task " & _task.Name & " (" & _task.Number & ") of the preset. Error message: " & ex.Message)
                    AddIssue(PresetImportIssueReason.Unsupported, "", ex.Message, SkipsTask:=True)
                    options = Nothing
                End Try
                If options IsNot Nothing Then _plan.StepToRun = New ImageOperationStep(_task.Number, options, True)
                Return _plan
            End Function

#Region "Helpers"

            Private Sub AddIssue(Reason As PresetImportIssueReason, Optional ItemName As String = "", Optional Detail As String = "",
                                 Optional SkipsItem As Boolean = False, Optional SkipsTask As Boolean = False)
                _plan.Issues.Add(New PresetImportIssue(_plan.TaskIndex, _task, Reason, ItemName, Detail, SkipsItem, SkipsTask))
            End Sub

            ''' <summary>
            ''' Skips the whole task because it has nothing (left) to apply. Items that were left out are reported on their own
            ''' </summary>
            Private Function SkipTask() As Dictionary(Of String, Object)
                AddIssue(PresetImportIssueReason.NothingToApply, SkipsTask:=True)
                Return Nothing
            End Function

            ''' <summary>
            ''' Turns a {PresetRoot} path into a path on disk. Before extraction, paths stay as they are
            ''' </summary>
            Private Function Resolve(Value As String) As String
                If String.IsNullOrEmpty(Value) Then Return If(Value, "")
                If Not IsExtracted Then Return Value
                Return DismToolsPreset.ResolvePath(Value, _extraction.PresetFolder)
            End Function

            ''' <summary>
            ''' Gets whether a file exists. Before extraction, files packed with the preset are taken to exist
            ''' </summary>
            Private Function FileExists(Value As String) As Boolean
                If String.IsNullOrWhiteSpace(Value) Then Return False
                If Not IsExtracted AndAlso DismToolsPreset.IsPresetPath(Value) Then Return True
                Try
                    Return File.Exists(Value)
                Catch ex As Exception
                    Return False
                End Try
            End Function

            Private Function FolderExists(Value As String) As Boolean
                If String.IsNullOrWhiteSpace(Value) Then Return False
                If Not IsExtracted AndAlso DismToolsPreset.IsPresetPath(Value) Then Return True
                Try
                    Return Directory.Exists(Value)
                Catch ex As Exception
                    Return False
                End Try
            End Function

            Private Function PathExists(Value As String) As Boolean
                Return FileExists(Value) OrElse FolderExists(Value)
            End Function

            ''' <summary>
            ''' Gets whether a source of features, capabilities or repairs exists: a folder, or an image (with or without a wim: or esd: prefix and an index)
            ''' </summary>
            Private Function SourceExists(Source As String) As Boolean
                Dim value As String = Source.Trim().Trim(""""c)
                If value.StartsWith("wim:", StringComparison.OrdinalIgnoreCase) OrElse value.StartsWith("esd:", StringComparison.OrdinalIgnoreCase) Then
                    value = value.Substring(4)
                    ' The index follows the last colon, after the drive letter
                    Dim lastColon As Integer = value.LastIndexOf(":"c)
                    If lastColon > 1 Then value = value.Substring(0, lastColon)
                End If
                Return PathExists(value)
            End Function

            ''' <summary>
            ''' Checks a source. A source that does not exist is reported and not used
            ''' </summary>
            ''' <returns>The source to use, or an empty string when there is none</returns>
            Private Function CheckSource(UseSource As Boolean, Source As String) As String
                If Not UseSource OrElse String.IsNullOrWhiteSpace(Source) Then Return ""
                Dim resolved As String = Resolve(Source)
                If SourceExists(resolved) Then Return resolved
                AddIssue(PresetImportIssueReason.SourceMissing, "", resolved)
                Return ""
            End Function

            ''' <summary>
            ''' Checks an additional file that the task can run without. A file that does not exist is reported and not used
            ''' </summary>
            ''' <returns>The file to use, or an empty string when there is none</returns>
            Private Function CheckOptionalFile(Value As String, ItemName As String) As String
                If String.IsNullOrWhiteSpace(Value) Then Return ""
                Dim resolved As String = Resolve(Value)
                If FileExists(resolved) Then Return resolved
                AddIssue(PresetImportIssueReason.OptionalResourceMissing, ItemName, resolved)
                Return ""
            End Function

#End Region

#Region "Operations"

            Private Function BuildAddPackages() As Dictionary(Of String, Object)
                Dim additionMode As Integer = GetInteger(_task, AddPackagesIO.OptionAdditionMode, AddPackagesIO.AdditionModeRecursive)
                Dim source As String = Resolve(GetString(_task, AddPackagesIO.OptionSource))
                Dim packages As New List(Of String)
                Select Case additionMode
                    Case AddPackagesIO.AdditionModeRecursive
                        If Not FolderExists(source) Then
                            AddIssue(PresetImportIssueReason.ResourceMissing, source, source, SkipsItem:=True)
                            Return SkipTask()
                        End If
                    Case Else
                        ' Selected packages, or an update manifest, which lists the packages next to it
                        For Each packageFile As String In GetList(_task, AddPackagesIO.OptionPackages).Select(Function(value) Resolve(value))
                            If FileExists(packageFile) Then
                                packages.Add(packageFile)
                            Else
                                AddIssue(PresetImportIssueReason.ResourceMissing, packageFile, packageFile, SkipsItem:=True)
                            End If
                        Next
                        If packages.Count = 0 Then Return SkipTask()
                        If additionMode = AddPackagesIO.AdditionModeUpdateManifest Then
                            source = If(Path.GetDirectoryName(packages(0)), "")
                        ElseIf Not FolderExists(source) Then
                            source = If(Path.GetDirectoryName(packages(0)), "")
                        End If
                End Select
                Return New Dictionary(Of String, Object) From {
                    {AddPackagesIO.OptionSource, source},
                    {AddPackagesIO.OptionAdditionMode, additionMode},
                    {AddPackagesIO.OptionPackages, packages},
                    {AddPackagesIO.OptionIgnoreApplicabilityChecks, GetBoolean(_task, AddPackagesIO.OptionIgnoreApplicabilityChecks)},
                    {AddPackagesIO.OptionPreventIfPendingOnline, GetBoolean(_task, AddPackagesIO.OptionPreventIfPendingOnline)},
                    {AddPackagesIO.OptionCommit, False}
                }
            End Function

            Private Function BuildRemovePackages() As Dictionary(Of String, Object)
                Dim removalMode As Integer = GetInteger(_task, RemovePackagesIO.OptionRemovalMode, RemovePackagesIO.RemovalModeNames)
                Dim packageNames As List(Of String) = GetList(_task, RemovePackagesIO.OptionPackageNames)
                Dim packageFiles As New List(Of String)
                If removalMode = RemovePackagesIO.RemovalModeFiles Then
                    For Each packageFile As String In GetList(_task, RemovePackagesIO.OptionPackageFiles).Select(Function(value) Resolve(value))
                        If FileExists(packageFile) Then
                            packageFiles.Add(packageFile)
                        Else
                            AddIssue(PresetImportIssueReason.ResourceMissing, packageFile, packageFile, SkipsItem:=True)
                        End If
                    Next
                    If packageFiles.Count = 0 Then Return SkipTask()
                ElseIf packageNames.Count = 0 Then
                    Return SkipTask()
                End If
                Return New Dictionary(Of String, Object) From {
                    {RemovePackagesIO.OptionRemovalMode, removalMode},
                    {RemovePackagesIO.OptionPackageNames, packageNames},
                    {RemovePackagesIO.OptionPackageFiles, packageFiles}
                }
            End Function

            Private Function BuildEnableFeatures() As Dictionary(Of String, Object)
                Dim featureNames As List(Of String) = GetList(_task, EnableFeaturesIO.OptionFeatureNames)
                If featureNames.Count = 0 Then Return SkipTask()
                Dim source As String = CheckSource(GetBoolean(_task, EnableFeaturesIO.OptionUseSource), GetString(_task, EnableFeaturesIO.OptionSource))
                Dim featuresRequiringSource As List(Of String) = If(source = "", New List(Of String), GetList(_task, EnableFeaturesIO.OptionFeaturesRequiringSource))
                Return New Dictionary(Of String, Object) From {
                    {EnableFeaturesIO.OptionFeatureNames, featureNames},
                    {EnableFeaturesIO.OptionUseParentPackage, GetBoolean(_task, EnableFeaturesIO.OptionUseParentPackage)},
                    {EnableFeaturesIO.OptionParentPackageName, GetString(_task, EnableFeaturesIO.OptionParentPackageName)},
                    {EnableFeaturesIO.OptionUseSource, source <> ""},
                    {EnableFeaturesIO.OptionSource, source},
                    {EnableFeaturesIO.OptionOnlyUseSourceWhenNeeded, source <> "" AndAlso GetBoolean(_task, EnableFeaturesIO.OptionOnlyUseSourceWhenNeeded)},
                    {EnableFeaturesIO.OptionFeaturesRequiringSource, featuresRequiringSource},
                    {EnableFeaturesIO.OptionEnableAllParents, GetBoolean(_task, EnableFeaturesIO.OptionEnableAllParents)},
                    {EnableFeaturesIO.OptionContactWindowsUpdate, GetBoolean(_task, EnableFeaturesIO.OptionContactWindowsUpdate)},
                    {EnableFeaturesIO.OptionCommit, False}
                }
            End Function

            Private Function BuildDisableFeatures() As Dictionary(Of String, Object)
                Dim featureNames As List(Of String) = GetList(_task, DisableFeaturesIO.OptionFeatureNames)
                If featureNames.Count = 0 Then Return SkipTask()
                Return New Dictionary(Of String, Object) From {
                    {DisableFeaturesIO.OptionFeatureNames, featureNames},
                    {DisableFeaturesIO.OptionUseParentPackage, GetBoolean(_task, DisableFeaturesIO.OptionUseParentPackage)},
                    {DisableFeaturesIO.OptionParentPackageName, GetString(_task, DisableFeaturesIO.OptionParentPackageName)},
                    {DisableFeaturesIO.OptionRemovePayload, GetBoolean(_task, DisableFeaturesIO.OptionRemovePayload)}
                }
            End Function

            Private Function BuildCleanupImage() As Dictionary(Of String, Object)
                Dim repairSource As String = CheckSource(GetBoolean(_task, CleanupImageIO.OptionUseRepairSource), GetString(_task, CleanupImageIO.OptionRepairSource))
                Return New Dictionary(Of String, Object) From {
                    {CleanupImageIO.OptionCleanupTask, GetInteger(_task, CleanupImageIO.OptionCleanupTask, CleanupImageIO.TaskCheckHealth)},
                    {CleanupImageIO.OptionHideServicePacks, GetBoolean(_task, CleanupImageIO.OptionHideServicePacks)},
                    {CleanupImageIO.OptionResetBase, GetBoolean(_task, CleanupImageIO.OptionResetBase)},
                    {CleanupImageIO.OptionDeferOperations, GetBoolean(_task, CleanupImageIO.OptionDeferOperations)},
                    {CleanupImageIO.OptionUseRepairSource, repairSource <> ""},
                    {CleanupImageIO.OptionRepairSource, repairSource},
                    {CleanupImageIO.OptionLimitWindowsUpdateAccess, GetBoolean(_task, CleanupImageIO.OptionLimitWindowsUpdateAccess)}
                }
            End Function

            Private Function BuildAddProvisioningPackage() As Dictionary(Of String, Object)
                Dim packagePath As String = Resolve(GetString(_task, AddProvisioningPackageIO.OptionPackagePath))
                If Not FileExists(packagePath) Then
                    AddIssue(PresetImportIssueReason.ResourceMissing, packagePath, packagePath, SkipsItem:=True)
                    Return SkipTask()
                End If
                Return New Dictionary(Of String, Object) From {
                    {AddProvisioningPackageIO.OptionPackagePath, packagePath},
                    {AddProvisioningPackageIO.OptionCatalogPath, CheckOptionalFile(GetString(_task, AddProvisioningPackageIO.OptionCatalogPath), packagePath)},
                    {AddProvisioningPackageIO.OptionCommit, False}
                }
            End Function

            Private Function BuildAddAppxPackages() As Dictionary(Of String, Object)
                Dim packages As New List(Of AppxPackage)
                For Each item As ChangeValueItem In GetObjects(_task, AddProvisionedAppxPackagesIO.OptionPackages)
                    Dim packageFile As String = Resolve(PresetTaskCollector.GetProperty(item, "PackageFile"))
                    If packageFile = "" Then Continue For
                    If Not PathExists(packageFile) Then
                        AddIssue(PresetImportIssueReason.ResourceMissing, packageFile, packageFile, SkipsItem:=True)
                        Continue For
                    End If
                    Dim package As New AppxPackage() With {
                        .PackageFile = packageFile,
                        .PackageName = PresetTaskCollector.GetProperty(item, "PackageName"),
                        .PackagePublisher = PresetTaskCollector.GetProperty(item, "PackagePublisher"),
                        .PackageVersion = PresetTaskCollector.GetProperty(item, "PackageVersion"),
                        .PackageArchitecture = PresetTaskCollector.GetProperty(item, "PackageArchitecture"),
                        .PackageLicenseFile = CheckOptionalFile(PresetTaskCollector.GetProperty(item, "PackageLicenseFile"), packageFile),
                        .PackageCustomDataFile = CheckOptionalFile(PresetTaskCollector.GetProperty(item, "PackageCustomDataFile"), packageFile),
                        .PackageRegions = PresetTaskCollector.GetProperty(item, "PackageRegions")
                    }
                    Dim supportsStub As Boolean
                    If Boolean.TryParse(PresetTaskCollector.GetProperty(item, "SupportsStub"), supportsStub) Then package.SupportsStub = supportsStub
                    Dim stubOption As StubPreference
                    If [Enum].TryParse(PresetTaskCollector.GetProperty(item, "StubPackageOption"), True, stubOption) Then package.StubPackageOption = stubOption
                    ' The exporter adds a DependencyFile property for each dependency
                    For Each dependencyFile As String In GetPropertyValues(item, "DependencyFile")
                        Dim resolvedDependency As String = CheckOptionalFile(dependencyFile, packageFile)
                        If resolvedDependency = "" Then Continue For
                        package.PackageSpecifiedDependencies.Add(New AppxDependency() With {
                                                                     .DependencyFile = resolvedDependency,
                                                                     .DependencyName = Path.GetFileNameWithoutExtension(resolvedDependency)
                                                                 })
                    Next
                    packages.Add(package)
                Next
                If packages.Count = 0 Then Return SkipTask()

                ' The license and custom data of the task are only logged, as every package has its own. Keep them only if they exist
                Dim useLicenseFile As Boolean = GetBoolean(_task, AddProvisionedAppxPackagesIO.OptionUseLicenseFile)
                Dim licenseFile As String = If(useLicenseFile, CheckOptionalFile(GetString(_task, AddProvisionedAppxPackagesIO.OptionLicenseFile), ""), "")
                Dim useCustomDataFile As Boolean = GetBoolean(_task, AddProvisionedAppxPackagesIO.OptionUseCustomDataFile)
                Dim customDataFile As String = If(useCustomDataFile, CheckOptionalFile(GetString(_task, AddProvisionedAppxPackagesIO.OptionCustomDataFile), ""), "")
                Return New Dictionary(Of String, Object) From {
                    {AddProvisionedAppxPackagesIO.OptionPackages, packages},
                    {AddProvisionedAppxPackagesIO.OptionUseLicenseFile, licenseFile <> ""},
                    {AddProvisionedAppxPackagesIO.OptionLicenseFile, licenseFile},
                    {AddProvisionedAppxPackagesIO.OptionUseCustomDataFile, customDataFile <> ""},
                    {AddProvisionedAppxPackagesIO.OptionCustomDataFile, customDataFile},
                    {AddProvisionedAppxPackagesIO.OptionUseAllRegions, GetBoolean(_task, AddProvisionedAppxPackagesIO.OptionUseAllRegions)},
                    {AddProvisionedAppxPackagesIO.OptionRegions, GetString(_task, AddProvisionedAppxPackagesIO.OptionRegions)},
                    {AddProvisionedAppxPackagesIO.OptionCommit, False}
                }
            End Function

            Private Function BuildRemoveAppxPackages() As Dictionary(Of String, Object)
                Dim packageNames As List(Of String) = GetList(_task, RemoveProvisionedAppxPackagesIO.OptionPackageNames)
                If packageNames.Count = 0 Then Return SkipTask()
                ' Display names go with the packages, position by position
                Dim recordedDisplayNames As List(Of String) = GetList(_task, RemoveProvisionedAppxPackagesIO.OptionDisplayNames)
                Dim displayNames As New List(Of String)
                For index As Integer = 0 To packageNames.Count - 1
                    displayNames.Add(If(index < recordedDisplayNames.Count, recordedDisplayNames(index), AppxRevertMatcher.GetNamePart(packageNames(index), 0)))
                Next
                Return New Dictionary(Of String, Object) From {
                    {RemoveProvisionedAppxPackagesIO.OptionPackageNames, packageNames},
                    {RemoveProvisionedAppxPackagesIO.OptionDisplayNames, displayNames}
                }
            End Function

            Private Function BuildSetKeyboardLayeredDriver() As Dictionary(Of String, Object)
                Dim newDriverType As Integer = GetInteger(_task, SetKeyboardLayeredDriverIO.OptionNewDriverType, 0)
                If newDriverType <= 0 Then Return SkipTask()
                Return New Dictionary(Of String, Object) From {
                    {SetKeyboardLayeredDriverIO.OptionCurrentDriverType, GetInteger(_task, SetKeyboardLayeredDriverIO.OptionCurrentDriverType, 0)},
                    {SetKeyboardLayeredDriverIO.OptionNewDriverType, newDriverType}
                }
            End Function

            Private Function BuildAddCapabilities() As Dictionary(Of String, Object)
                Dim capabilityIds As List(Of String) = GetList(_task, AddCapabilitiesIO.OptionCapabilityIds)
                If capabilityIds.Count = 0 Then Return SkipTask()
                Dim source As String = CheckSource(GetBoolean(_task, AddCapabilitiesIO.OptionUseSource), GetString(_task, AddCapabilitiesIO.OptionSource))
                Return New Dictionary(Of String, Object) From {
                    {AddCapabilitiesIO.OptionCapabilityIds, capabilityIds},
                    {AddCapabilitiesIO.OptionUseSource, source <> ""},
                    {AddCapabilitiesIO.OptionSource, source},
                    {AddCapabilitiesIO.OptionLimitWindowsUpdateAccess, GetBoolean(_task, AddCapabilitiesIO.OptionLimitWindowsUpdateAccess)},
                    {AddCapabilitiesIO.OptionCommit, False}
                }
            End Function

            Private Function BuildRemoveCapabilities() As Dictionary(Of String, Object)
                Dim capabilityIds As List(Of String) = GetList(_task, RemoveCapabilitiesIO.OptionCapabilityIds)
                If capabilityIds.Count = 0 Then Return SkipTask()
                Return New Dictionary(Of String, Object) From {
                    {RemoveCapabilitiesIO.OptionCapabilityIds, capabilityIds}
                }
            End Function

            Private Function BuildSetImageEdition() As Dictionary(Of String, Object)
                Dim newEdition As String = GetString(_task, SetImageEditionIO.OptionNewEdition)
                If String.IsNullOrWhiteSpace(newEdition) Then Return SkipTask()
                ' Product keys are not recorded in full, so none is used
                Return New Dictionary(Of String, Object) From {
                    {SetImageEditionIO.OptionNewEdition, newEdition},
                    {SetImageEditionIO.OptionCopyEula, GetBoolean(_task, SetImageEditionIO.OptionCopyEula)},
                    {SetImageEditionIO.OptionEulaDestination, GetString(_task, SetImageEditionIO.OptionEulaDestination)},
                    {SetImageEditionIO.OptionAcceptEula, False},
                    {SetImageEditionIO.OptionProductKey, ""}
                }
            End Function

            Private Function BuildAddDrivers() As Dictionary(Of String, Object)
                Dim recordedRecursive As List(Of String) = GetList(_task, AddDriversIO.OptionRecursiveFolders)
                Dim packSources As List(Of ChangeValueItem) = GetObjects(_task, AddDriversIO.OptionDriverPackSources)
                Dim driverPackages As New List(Of String)
                Dim recursiveFolders As New List(Of String)
                Dim driverPackSources As New List(Of DriverPackSource)

                For Each driverPackage As String In GetList(_task, AddDriversIO.OptionDriverPackages)
                    Dim isRecursive As Boolean = recordedRecursive.Contains(driverPackage, StringComparer.OrdinalIgnoreCase)
                    Dim packPath As String = Nothing
                    Dim driverId As Integer
                    Dim driverPath As String
                    If TryParseDriverPackReference(driverPackage, packPath, driverId) Then
                        ' The driver is a folder of a driver pack, which DISM scans whole
                        isRecursive = True
                        driverPath = ResolvePackDriver(driverPackage, packPath, driverId)
                        If driverPath Is Nothing Then Continue For
                        driverPackSources.Add(New DriverPackSource(driverPath, GetOriginalPackFile(packPath, packSources, driverPackage), driverId))
                    Else
                        driverPath = Resolve(driverPackage)
                        If Not PathExists(driverPath) Then
                            AddIssue(PresetImportIssueReason.ResourceMissing, driverPath, driverPath, SkipsItem:=True)
                            Continue For
                        End If
                    End If
                    If driverPackages.Contains(driverPath, StringComparer.OrdinalIgnoreCase) Then Continue For
                    driverPackages.Add(driverPath)
                    If isRecursive Then recursiveFolders.Add(driverPath)
                Next
                If driverPackages.Count = 0 Then Return SkipTask()
                Return New Dictionary(Of String, Object) From {
                    {AddDriversIO.OptionDriverPackages, driverPackages},
                    {AddDriversIO.OptionRecursiveFolders, recursiveFolders},
                    {AddDriversIO.OptionDriverPackSources, driverPackSources},
                    {AddDriversIO.OptionForceUnsigned, GetBoolean(_task, AddDriversIO.OptionForceUnsigned)},
                    {AddDriversIO.OptionCommit, False}
                }
            End Function

            ''' <summary>
            ''' Gets the folder of a driver of a driver pack, in the extracted pack
            ''' </summary>
            ''' <returns>The folder, or Nothing when it cannot be used (it is reported)</returns>
            Private Function ResolvePackDriver(Reference As String, PackPath As String, DriverId As Integer) As String
                If Not IsExtracted Then
                    ' Packs are extracted with the preset, so the driver is taken to be there
                    If DismToolsPreset.IsPresetPath(PackPath) Then Return Reference
                    If File.Exists(PackPath) Then Return Reference
                    AddIssue(PresetImportIssueReason.ResourceMissing, Reference, PackPath, SkipsItem:=True)
                    Return Nothing
                End If
                Dim fullPack As String = NormalizePath(Resolve(PackPath))
                Dim itemName As String = Path.GetFileName(fullPack) & DismToolsPreset.DriverIdSeparator & DriverId
                Dim packFolder As String = Nothing
                If Not _extraction.DriverPackFolders.TryGetValue(fullPack, packFolder) Then
                    If Not File.Exists(fullPack) Then
                        AddIssue(PresetImportIssueReason.ResourceMissing, itemName, fullPack, SkipsItem:=True)
                    Else
                        Dim packError As String = ""
                        _extraction.DriverPackErrors.TryGetValue(fullPack, packError)
                        AddIssue(PresetImportIssueReason.DriverPackNotExtracted, itemName, If(packError, ""), SkipsItem:=True)
                    End If
                    Return Nothing
                End If
                Dim driverFolder As String = Path.Combine(packFolder, "DRIVERS", DriverPackSource.GetDriverFolderName(DriverId))
                If Not Directory.Exists(driverFolder) Then
                    AddIssue(PresetImportIssueReason.DriverNotInPack, itemName, Path.GetFileName(fullPack), SkipsItem:=True)
                    Return Nothing
                End If
                Return driverFolder
            End Function

            ''' <summary>
            ''' Gets the driver pack to record as the source of a driver: the pack it was packed from, when it still exists, so presets made from
            ''' this change can pack it again. Otherwise, the pack of this preset
            ''' </summary>
            Private Function GetOriginalPackFile(PackPath As String, PackSources As List(Of ChangeValueItem), Reference As String) As String
                Dim resource As DismToolsPresetResource = Nothing
                If IsExtracted AndAlso _extraction.Preset IsNot Nothing Then
                    resource = _extraction.Preset.Resources.FirstOrDefault(Function(presetResource) String.Equals(presetResource.Path, PackPath, StringComparison.OrdinalIgnoreCase))
                End If
                If resource IsNot Nothing AndAlso Not String.IsNullOrEmpty(resource.OriginalPath) AndAlso File.Exists(resource.OriginalPath) Then Return resource.OriginalPath
                Dim source As ChangeValueItem = PackSources.FirstOrDefault(Function(packSource) String.Equals(PresetTaskCollector.GetProperty(packSource, "Folder"), Reference, StringComparison.OrdinalIgnoreCase))
                Dim packFile As String = If(source Is Nothing, PackPath, PresetTaskCollector.GetProperty(source, "PackFile"))
                If packFile = "" Then packFile = PackPath
                Return Resolve(packFile)
            End Function

            Private Function BuildRemoveDrivers() As Dictionary(Of String, Object)
                Dim driverPackages As List(Of String) = GetList(_task, RemoveDriversIO.OptionDriverPackages)
                If driverPackages.Count = 0 Then Return SkipTask()
                Return New Dictionary(Of String, Object) From {
                    {RemoveDriversIO.OptionDriverPackages, driverPackages},
                    {RemoveDriversIO.OptionAllDrivers, GetBoolean(_task, RemoveDriversIO.OptionAllDrivers)}
                }
            End Function

            Private Function BuildApplyUnattend() As Dictionary(Of String, Object)
                Dim unattendFile As String = Resolve(GetString(_task, ApplyUnattendIO.OptionUnattendFile))
                If Not FileExists(unattendFile) Then
                    AddIssue(PresetImportIssueReason.ResourceMissing, unattendFile, unattendFile, SkipsItem:=True)
                    Return SkipTask()
                End If
                Return New Dictionary(Of String, Object) From {
                    {ApplyUnattendIO.OptionUnattendFile, unattendFile},
                    {ApplyUnattendIO.OptionCopyToSysprep, GetBoolean(_task, ApplyUnattendIO.OptionCopyToSysprep)}
                }
            End Function

            Private Function BuildSetServiceSettings() As Dictionary(Of String, Object)
                ' The services of the image are read by the operation itself
                Dim settings As New List(Of ServiceSettingChange)
                For Each item As ChangeValueItem In GetObjects(_task, SetServiceSettingsIO.OptionServices)
                    Dim name As String = PresetTaskCollector.GetProperty(item, "Name")
                    If String.IsNullOrWhiteSpace(name) Then Continue For
                    Dim setting As New ServiceSettingChange() With {.Name = name}
                    Dim startType As WindowsService.ServiceStartType
                    If [Enum].TryParse(PresetTaskCollector.GetProperty(item, "StartType"), True, startType) AndAlso startType <> WindowsService.ServiceStartType.Unknown Then
                        setting.StartType = startType
                    End If
                    Dim flag As Boolean
                    If Boolean.TryParse(PresetTaskCollector.GetProperty(item, "DelayedStart"), flag) Then setting.DelayedStart = flag
                    If Boolean.TryParse(PresetTaskCollector.GetProperty(item, "MinimalSafeBoot"), flag) Then setting.MinimalSafeBoot = flag
                    If Boolean.TryParse(PresetTaskCollector.GetProperty(item, "NetworkSafeBoot"), flag) Then setting.NetworkSafeBoot = flag
                    If setting.HasSettings Then settings.Add(setting)
                Next
                If settings.Count = 0 Then Return SkipTask()
                Return New Dictionary(Of String, Object) From {
                    {SetServiceSettingsIO.OptionServices, settings}
                }
            End Function

#End Region

        End Class

    End Class

End Namespace
