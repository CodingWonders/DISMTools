Imports System.Globalization
Imports System.IO
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports Microsoft.Dism
Imports DISMTools.Elements.Contemporaneus.ImageOperations
Imports DISMTools.Utilities
Imports DISMTools.Utilities.PresetUtilities

''' <summary>
''' Applies the tasks of a DISMTools preset (.dtpreset) to the image mounted in the project, or to an image file that is mounted first
''' </summary>
''' <remarks>
''' The preset is read when it is chosen, to list its tasks. Applying it extracts it to a temporary folder, works out the steps with
''' DismToolsPresetImporter, tells the user what cannot be applied, and runs the steps in the progress panel. The folder is deleted afterwards
''' </remarks>
Public Class ImportDTPresetDialog

    ''' <summary>
    ''' The most issues listed in a message. The rest are counted
    ''' </summary>
    Private Const MaxIssueLines As Integer = 20

    ''' <summary>
    ''' The most items listed in the Items column. The rest are counted
    ''' </summary>
    Private Const MaxListedItems As Integer = 3

    ''' <summary>
    ''' The preset that is loaded, or Nothing
    ''' </summary>
    Private loadedPreset As DismToolsPreset

    ''' <summary>
    ''' The file of the preset that is loaded
    ''' </summary>
    Private loadedPresetFile As String = ""

    ''' <summary>
    ''' What applying the tasks involves, worked out without extracting the preset
    ''' </summary>
    Private previewPlan As DismToolsPresetImportPlan

    ''' <summary>
    ''' The indexes of the image file chosen to mount, in the order of the index list, and their versions
    ''' </summary>
    Private ReadOnly imageIndexes As New List(Of KeyValuePair(Of Integer, Version))

    ''' <summary>
    ''' The image file whose indexes are listed
    ''' </summary>
    Private listedImageFile As String = ""

    ''' <summary>
    ''' Whether the preset is being extracted or the image file is being read, which keeps the dialog from closing
    ''' </summary>
    Private isWorking As Boolean

    ''' <summary>
    ''' Whether the list is being filled, so tasks that cannot be applied can be listed unchecked
    ''' </summary>
    Private fillingList As Boolean

#Region "Localization and theming"

    Private Shared ReadOnly Property Localized As SectionLocalizer
        Get
            Return LocalizationService.ForSection("ImportDTPreset")
        End Get
    End Property

    Private ReadOnly Property Title As String
        Get
            Return Localized("Title")
        End Get
    End Property

    Private Sub ImportDTPresetDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Text = Localized("Title")
        ImageTaskHeader1.ItemText = Text
        ThemedLabel1.Text = Localized("Preset.Label")
        btnBrowsePreset.Text = Localized("Browse.Button")
        ThemedLabel2.Text = Localized("Tasks.Label")
        chTask.Text = Localized("Task.Column")
        chItems.Text = Localized("Items.Column")
        chStatus.Text = Localized("Status.Column")
        grpPresetInfo.Text = Localized("PresetInfo.Group")
        lblPresetInfo.Text = Localized("PresetInfo.None")
        ThemedGroupBox1.Text = Localized("Target.Group")
        ThemedLabel3.Text = Localized("Target.Label")
        rbMountedImage.Text = Localized("Target.Mounted.Option")
        rbMountImageFile.Text = Localized("Target.Mount.Option")
        lblImageFile.Text = Localized("ImageFile.Label")
        btnBrowseImage.Text = Localized("Browse.Button")
        lblImageIndex.Text = Localized("ImageIndex.Label")
        lblMountDir.Text = Localized("MountDir.Label")
        btnBrowseMountDir.Text = Localized("Browse.Button")
        OK_Button.Text = Localized("Ok.Button")
        Cancel_Button.Text = Localized("Cancel.Button")
        ofdPreset.Filter = Localized("Preset.Filter")
        ofdPreset.Title = Localized("Preset.Browse.Title")
        ofdImage.Filter = Localized("ImageFile.Filter")
        ofdImage.Title = Localized("ImageFile.Browse.Title")
        fbdMountDir.Description = Localized("MountDir.Browse.Description")
        AlignFields()

        ImageTaskHeader1.SetColors()
        BackColor = CurrentTheme.SectionBackgroundColor
        ForeColor = CurrentTheme.ForegroundColor
        ThemedListView1.BackColor = CurrentTheme.SectionBackgroundColor
        ThemedListView1.ForeColor = ForeColor
        For Each field As Control In New Control() {ThemedTextBox1, txtImageFile, txtMountDir, cbImageIndex}
            field.BackColor = CurrentTheme.SectionBackgroundColor
            field.ForeColor = ForeColor
        Next
        ThemedGroupBox1.ForeColor = ForeColor
        grpPresetInfo.ForeColor = ForeColor
        WindowHelper.ToggleDarkTitleBar(WindowHelper.GetWindowHandle(Me), CurrentTheme.IsDark)
        chTask.Width = WindowHelper.ScaleLogical(280)
        chItems.Width = WindowHelper.ScaleLogical(400)
        chStatus.Width = WindowHelper.ScaleLogical(280)
        ImageTaskHeader1.HideWindowTitle(Handle)

        UpdateTarget()
        ' A preset can be given before the dialog is shown
        If ThemedTextBox1.Text <> "" AndAlso loadedPreset Is Nothing Then LoadPreset(ThemedTextBox1.Text)
        UpdateOkButton()
    End Sub

    ''' <summary>
    ''' Places the fields after their labels, whatever the length of the labels in the language
    ''' </summary>
    Private Sub AlignFields()
        Dim presetLeft As Integer = ThemedLabel1.Right + 6
        ThemedTextBox1.Width = ThemedTextBox1.Right - presetLeft
        ThemedTextBox1.Left = presetLeft

        Dim targetLeft As Integer = Math.Max(Math.Max(lblImageFile.Right, lblImageIndex.Right), lblMountDir.Right) + 8
        For Each field As Control In New Control() {txtImageFile, cbImageIndex, txtMountDir}
            Dim right As Integer = field.Right
            field.Left = targetLeft
            field.Width = right - targetLeft
        Next
    End Sub

#End Region

#Region "Preset"

    Private Sub btnBrowsePreset_Click(sender As Object, e As EventArgs) Handles btnBrowsePreset.Click
        If ofdPreset.ShowDialog(Me) <> DialogResult.OK Then Exit Sub
        ' Choosing the same file again reloads it
        loadedPresetFile = ""
        If String.Equals(ThemedTextBox1.Text, ofdPreset.FileName, StringComparison.OrdinalIgnoreCase) Then
            LoadPreset(ofdPreset.FileName)
        Else
            ThemedTextBox1.Text = ofdPreset.FileName
        End If
    End Sub

    Private Sub ThemedTextBox1_TextChanged(sender As Object, e As EventArgs) Handles ThemedTextBox1.TextChanged
        Dim presetFile As String = ThemedTextBox1.Text.Trim().Trim(""""c)
        If String.Equals(presetFile, loadedPresetFile, StringComparison.OrdinalIgnoreCase) Then Exit Sub
        If presetFile <> "" AndAlso File.Exists(presetFile) Then
            LoadPreset(presetFile)
        ElseIf loadedPreset IsNot Nothing Then
            ClearPreset()
        End If
    End Sub

    ''' <summary>
    ''' Reads a preset and lists its tasks
    ''' </summary>
    Private Sub LoadPreset(PresetFile As String)
        DynaLog.LogMessage("Reading DISMTools preset " & PresetFile & "...")
        ClearPreset()
        Dim preset As DismToolsPreset
        Cursor = Cursors.WaitCursor
        Try
            preset = DismToolsPresetReader.Read(PresetFile)
        Catch ex As Exception
            DynaLog.LogMessage("Could not read the preset. Error message: " & ex.Message)
            Cursor = Cursors.Default
            ThemedMessageBox.Show(Me, Localized.Format("Preset.Invalid", ex.Message), Title, MessageBoxButtons.OK, MessageBoxIcon.Error)
            ' Do not try the same file again until the path changes
            loadedPresetFile = PresetFile
            Exit Sub
        End Try
        Cursor = Cursors.Default
        DynaLog.LogMessage("The preset has " & preset.Tasks.Count & " task(s) and " & preset.Resources.Count & " packed resource(s).")

        loadedPreset = preset
        loadedPresetFile = PresetFile
        previewPlan = DismToolsPresetImporter.Plan(preset, Nothing, Nothing)
        FillTaskList()
        lblPresetInfo.Text = DescribePreset(preset)
        SelectSourceIndex()
        UpdateOkButton()
    End Sub

    Private Sub ClearPreset()
        loadedPreset = Nothing
        loadedPresetFile = ""
        previewPlan = Nothing
        ThemedListView1.Items.Clear()
        lblPresetInfo.Text = Localized("PresetInfo.None")
        UpdateOkButton()
    End Sub

    Private Sub FillTaskList()
        fillingList = True
        ThemedListView1.BeginUpdate()
        Try
            ThemedListView1.Items.Clear()
            For Each taskPlan As PresetImportTaskPlan In previewPlan.Tasks
                Dim task As DismToolsPresetTask = taskPlan.Task
                Dim item As New ListViewItem(New String() {ImageOperationNames.GetDisplayName(task.Name, task.Number), DescribeItems(task), DescribeStatus(taskPlan)})
                item.Tag = taskPlan.TaskIndex
                item.Checked = taskPlan.WillRun
                If Not taskPlan.WillRun Then item.ForeColor = CurrentTheme.DisabledForegroundColor
                If taskPlan.Issues.Count > 0 Then
                    item.ToolTipText = String.Join(vbCrLf, taskPlan.Issues.Select(Function(issue) DescribeReason(issue)).ToArray())
                End If
                ThemedListView1.Items.Add(item)
            Next
        Finally
            ThemedListView1.EndUpdate()
            fillingList = False
        End Try
    End Sub

    Private Sub ThemedListView1_ItemCheck(sender As Object, e As ItemCheckEventArgs) Handles ThemedListView1.ItemCheck
        If fillingList OrElse previewPlan Is Nothing OrElse e.Index < 0 OrElse e.Index >= previewPlan.Tasks.Count Then Exit Sub
        ' Tasks that cannot be applied stay unchecked
        If e.NewValue = CheckState.Checked AndAlso Not previewPlan.Tasks(e.Index).WillRun Then e.NewValue = CheckState.Unchecked
    End Sub

    Private Sub ThemedListView1_ItemChecked(sender As Object, e As ItemCheckedEventArgs) Handles ThemedListView1.ItemChecked
        If Not fillingList Then UpdateOkButton()
    End Sub

    ''' <summary>
    ''' Gets the positions in the preset of the checked tasks
    ''' </summary>
    Private Function GetCheckedTaskIndices() As List(Of Integer)
        Return ThemedListView1.CheckedItems.Cast(Of ListViewItem)().Select(Function(item) CInt(item.Tag)).OrderBy(Function(index) index).ToList()
    End Function

    ''' <summary>
    ''' Describes the items of a task: the first few, or a summary of what it does for tasks without items
    ''' </summary>
    Private Shared Function DescribeItems(Task As DismToolsPresetTask) As String
        Dim names As List(Of String)
        If Task.Number = 75 Then
            ' Drivers from driver packs are named after the pack and the driver
            names = DismToolsPresetImporter.GetList(Task, AddDriversIO.OptionDriverPackages)
        Else
            names = If(Task.Items, New List(Of String)).Where(Function(name) Not String.IsNullOrEmpty(name)).ToList()
        End If
        If names.Count > 0 Then
            Dim shown As List(Of String) = names.Take(MaxListedItems).Select(Function(name) ShortName(name)).ToList()
            Dim listed As String = String.Join(", ", shown.ToArray())
            If names.Count > MaxListedItems Then listed = Localized.Format("Items.More", listed, names.Count - MaxListedItems)
            Return listed
        End If

        Select Case Task.Number
            Case 26
                Return Localized.Format("Summary.Folder", ShortName(DismToolsPresetImporter.GetString(Task, AddPackagesIO.OptionSource)))
            Case 32
                Dim cleanupTask As Integer = DismToolsPresetImporter.GetInteger(Task, CleanupImageIO.OptionCleanupTask, -1)
                If cleanupTask >= 0 AndAlso cleanupTask <= 6 Then Return Localized("Summary.Cleanup." & cleanupTask)
            Case 33
                Return Localized.Format("Summary.File", ShortName(DismToolsPresetImporter.GetString(Task, AddProvisioningPackageIO.OptionPackagePath)))
            Case 60
                Return Localized.Format("Summary.KeyboardDriver", DismToolsPresetImporter.GetInteger(Task, SetKeyboardLayeredDriverIO.OptionNewDriverType, 0))
            Case 71
                Return Localized.Format("Summary.Edition", DismToolsPresetImporter.GetString(Task, SetImageEditionIO.OptionNewEdition))
            Case 79
                Return Localized.Format("Summary.File", ShortName(DismToolsPresetImporter.GetString(Task, ApplyUnattendIO.OptionUnattendFile)))
        End Select
        Return Localized("Summary.None")
    End Function

    ''' <summary>
    ''' Shortens a path to its file or folder name. Other names stay as they are
    ''' </summary>
    Private Shared Function ShortName(Value As String) As String
        If String.IsNullOrEmpty(Value) Then Return ""
        If Value.IndexOf("\"c) < 0 AndAlso Value.IndexOf("/"c) < 0 Then Return Value
        Dim trimmed As String = Value.TrimEnd("\"c, "/"c)
        Dim separator As Integer = Math.Max(trimmed.LastIndexOf("\"c), trimmed.LastIndexOf("/"c))
        Return If(separator >= 0 AndAlso separator < trimmed.Length - 1, trimmed.Substring(separator + 1), trimmed)
    End Function

    Private Shared Function DescribeStatus(TaskPlan As PresetImportTaskPlan) As String
        If Not TaskPlan.WillRun Then
            If TaskPlan.Issues.Any(Function(issue) issue.Reason = PresetImportIssueReason.Unsupported) Then Return Localized("Status.Unsupported")
            If TaskPlan.SkippedItemCount > 0 Then Return Localized("Status.Missing")
            Return Localized("Status.NothingToApply")
        End If
        If TaskPlan.SkippedItemCount > 0 Then Return Localized.Format("Status.ReadyPartial", TaskPlan.SkippedItemCount)
        If TaskPlan.Issues.Count > 0 Then Return Localized("Status.ReadyWarnings")
        Return Localized("Status.Ready")
    End Function

    Private Shared Function DescribeReason(Issue As PresetImportIssue) As String
        Return Localized.Format("Reason." & Issue.Reason.ToString(), ShortName(Issue.ItemName), Issue.Detail)
    End Function

    ''' <summary>
    ''' Describes the preset: the image it was made from, when and with what it was made, and what it has
    ''' </summary>
    Private Shared Function DescribePreset(Preset As DismToolsPreset) As String
        Dim lines As New List(Of String)
        Dim image As Utilities.ReportingUtilities.ChangeImageInfo = Preset.SourceImage
        Dim imageText As String = Localized("PresetInfo.Unknown")
        If image IsNot Nothing AndAlso Not String.IsNullOrEmpty(image.Name) Then
            Dim details As List(Of String) = New String() {image.Version, image.Architecture, image.Edition}.Where(Function(detail) Not String.IsNullOrEmpty(detail)).ToList()
            imageText = If(details.Count = 0, image.Name, Localized.Format("PresetInfo.ImageDetails", image.Name, String.Join(", ", details.ToArray())))
        End If
        lines.Add(Localized.Format("PresetInfo.Source", imageText))

        Dim created As DateTimeOffset
        Dim createdText As String = If(Preset.Created, "")
        If DateTimeOffset.TryParse(createdText, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, created) Then
            createdText = created.LocalDateTime.ToString("g", CultureInfo.CurrentCulture)
        End If
        If createdText = "" Then createdText = Localized("PresetInfo.Unknown")
        Dim version As String = If(Preset.Program Is Nothing OrElse String.IsNullOrEmpty(Preset.Program.Version), Localized("PresetInfo.Unknown"), Preset.Program.Version)
        lines.Add(Localized.Format("PresetInfo.Created", createdText, version))

        Dim size As Long = Preset.Resources.Sum(Function(resource) resource.Size)
        lines.Add(Localized.Format("PresetInfo.Contents", Preset.Tasks.Count, Preset.Resources.Count, Converters.BytesToReadableSize(size)))
        If Preset.SchemaVersion > 1 Then lines.Add(Localized("PresetInfo.NewerFormat"))
        Return String.Join(vbCrLf, lines.ToArray())
    End Function

#End Region

#Region "Target image"

    ''' <summary>
    ''' Gets whether a project is loaded in which images can be mounted (not the active installation or an offline installation)
    ''' </summary>
    Private Shared ReadOnly Property HasProject As Boolean
        Get
            Return MainForm.isProjectLoaded AndAlso Not MainForm.OnlineManagement AndAlso Not MainForm.OfflineManagement
        End Get
    End Property

    ''' <summary>
    ''' Shows which images the preset can be applied to: the image mounted in the project, or an image file to mount when there is none
    ''' </summary>
    Private Sub UpdateTarget()
        Dim imageMounted As Boolean = HasProject AndAlso MainForm.IsImageMounted
        rbMountedImage.Enabled = imageMounted
        rbMountImageFile.Enabled = HasProject AndAlso Not imageMounted
        If imageMounted Then
            Dim imageName As String = If(MainForm.CurrentImage IsNot Nothing AndAlso Not String.IsNullOrEmpty(MainForm.CurrentImage.ImageName),
                                         MainForm.CurrentImage.ImageName, Path.GetFileName(If(MainForm.SourceImg, "")))
            lblMountedImage.Text = Localized.Format(If(MainForm.isReadOnly, "Target.Mounted.ReadOnly", "Target.Mounted.Description"), imageName, MainForm.ImgIndex, MainForm.MountDir)
            rbMountedImage.Checked = True
        ElseIf HasProject Then
            lblMountedImage.Text = Localized("Target.NoImage.Description")
            rbMountImageFile.Checked = True
            If txtMountDir.Text = "" AndAlso Not String.IsNullOrEmpty(MainForm.projPath) Then txtMountDir.Text = Path.Combine(MainForm.projPath, "mount")
        Else
            lblMountedImage.Text = Localized("Target.NoProject.Description")
        End If
        UpdateMountFields()
    End Sub

    Private Sub UpdateMountFields()
        Dim enabled As Boolean = rbMountImageFile.Enabled AndAlso rbMountImageFile.Checked AndAlso Not isWorking
        For Each field As Control In New Control() {lblImageFile, txtImageFile, btnBrowseImage, lblImageIndex, cbImageIndex, lblMountDir, txtMountDir, btnBrowseMountDir}
            field.Enabled = enabled
        Next
    End Sub

    Private Sub rbTarget_CheckedChanged(sender As Object, e As EventArgs) Handles rbMountedImage.CheckedChanged, rbMountImageFile.CheckedChanged
        UpdateMountFields()
    End Sub

    Private Sub btnBrowseImage_Click(sender As Object, e As EventArgs) Handles btnBrowseImage.Click
        If ofdImage.ShowDialog(Me) <> DialogResult.OK Then Exit Sub
        txtImageFile.Text = ofdImage.FileName
    End Sub

    Private Sub btnBrowseMountDir_Click(sender As Object, e As EventArgs) Handles btnBrowseMountDir.Click
        If txtMountDir.Text <> "" AndAlso Directory.Exists(txtMountDir.Text) Then fbdMountDir.SelectedPath = txtMountDir.Text
        If fbdMountDir.ShowDialog(Me) = DialogResult.OK Then txtMountDir.Text = fbdMountDir.SelectedPath
    End Sub

    Private Sub txtImageFile_TextChanged(sender As Object, e As EventArgs) Handles txtImageFile.TextChanged
        Dim imageFile As String = txtImageFile.Text.Trim().Trim(""""c)
        If String.Equals(imageFile, listedImageFile, StringComparison.OrdinalIgnoreCase) Then Exit Sub
        cbImageIndex.Items.Clear()
        imageIndexes.Clear()
        listedImageFile = ""
        If imageFile <> "" AndAlso File.Exists(imageFile) Then ListImageIndexes(imageFile)
    End Sub

    ''' <summary>
    ''' Lists the indexes of an image file, so the one to mount can be chosen
    ''' </summary>
    Private Async Sub ListImageIndexes(ImageFile As String)
        listedImageFile = ImageFile
        Dim extension As String = Path.GetExtension(ImageFile)
        If Not New String() {".wim", ".vhd", ".vhdx"}.Contains(extension, StringComparer.OrdinalIgnoreCase) Then
            DynaLog.LogMessage("The image file " & ImageFile & " cannot be mounted with write permissions.")
            ThemedMessageBox.Show(Me, Localized("ImageFile.CannotMount"), Title, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        If MainForm.MountedImageList.Any(Function(image) String.Equals(image.ImageFile, ImageFile, StringComparison.OrdinalIgnoreCase)) Then
            DynaLog.LogMessage("The image file " & ImageFile & " is already mounted.")
            ThemedMessageBox.Show(Me, Localized("ImageFile.AlreadyMounted"), Title, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        DynaLog.LogMessage("Getting the indexes of image file " & ImageFile & "...")
        isWorking = True
        UpdateOkButton()
        UseWaitCursor = True
        ' The detector uses the DISM API too
        MainForm.StopMountedImageDetector()
        Dim indexes As List(Of KeyValuePair(Of Integer, Version)) = Nothing
        Dim names As List(Of String) = Nothing
        Dim errorMessage As String = Nothing
        Try
            Dim imageInfo As List(Of DismImageInfo) = Await Task.Run(Function() GetImageInfo(ImageFile))
            indexes = imageInfo.Select(Function(info) New KeyValuePair(Of Integer, Version)(info.ImageIndex, info.ProductVersion)).ToList()
            names = imageInfo.Select(Function(info) Localized.Format("ImageIndex.Item", info.ImageIndex, info.ImageName, info.ProductVersion)).ToList()
        Catch ex As Exception
            DynaLog.LogMessage("Could not get the indexes of the image file. Error message: " & ex.Message)
            errorMessage = ex.Message
        Finally
            MainForm.StartMountedImageDetector()
            UseWaitCursor = False
            isWorking = False
        End Try
        If IsDisposed Then Exit Sub
        UpdateOkButton()
        If errorMessage IsNot Nothing Then
            ThemedMessageBox.Show(Me, Localized.Format("ImageFile.InfoFailed", errorMessage), Title, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        ' The file may have changed while it was read
        If Not String.Equals(listedImageFile, ImageFile, StringComparison.OrdinalIgnoreCase) Then Exit Sub
        imageIndexes.AddRange(indexes)
        cbImageIndex.Items.AddRange(names.ToArray())
        SelectSourceIndex()
    End Sub

    Private Shared Function GetImageInfo(ImageFile As String) As List(Of DismImageInfo)
        DismApi.Initialize(DismLogLevel.LogErrors)
        Try
            Return DismApi.GetImageInfo(ImageFile).ToList()
        Finally
            Try
                DismApi.Shutdown()
            Catch ex As Exception
            End Try
        End Try
    End Function

    ''' <summary>
    ''' Selects the index of the image file with the name of the image the preset was made from, or the first one
    ''' </summary>
    Private Sub SelectSourceIndex()
        If cbImageIndex.Items.Count = 0 Then Exit Sub
        Dim selected As Integer = 0
        If loadedPreset IsNot Nothing AndAlso loadedPreset.SourceImage IsNot Nothing AndAlso Not String.IsNullOrEmpty(loadedPreset.SourceImage.Name) Then
            For index As Integer = 0 To cbImageIndex.Items.Count - 1
                If CStr(cbImageIndex.Items(index)).IndexOf(loadedPreset.SourceImage.Name, StringComparison.OrdinalIgnoreCase) >= 0 Then
                    selected = index
                    Exit For
                End If
            Next
        End If
        cbImageIndex.SelectedIndex = selected
    End Sub

    ''' <summary>
    ''' Checks that the preset can be applied to the chosen image, and tells the user when it cannot
    ''' </summary>
    ''' <returns>Whether the preset can be applied</returns>
    Private Function ValidateTarget() As Boolean
        If Not HasProject Then
            DynaLog.LogMessage("No project is loaded.")
            ThemedMessageBox.Show(Me, Localized("Target.NoProject.Message"), Title, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If
        If ProgressPanel.Visible Then
            DynaLog.LogMessage("Another image operation is running.")
            ThemedMessageBox.Show(Me, Localized("Busy.Message"), Title, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If

        If rbMountedImage.Checked Then
            If Not MainForm.IsImageMounted Then
                DynaLog.LogMessage("No image is mounted in the project.")
                ThemedMessageBox.Show(Me, Localized("Target.NotMounted.Message"), Title, MessageBoxButtons.OK, MessageBoxIcon.Error)
                UpdateTarget()
                Return False
            End If
            If MainForm.isReadOnly Then
                DynaLog.LogMessage("The image is mounted with read-only permissions.")
                ThemedMessageBox.Show(Me, Localized("Target.ReadOnly.Message"), Title, MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            End If
            Return True
        End If

        ' An image file is mounted first. A project has one mounted image
        If MainForm.IsImageMounted Then
            DynaLog.LogMessage("The project already has a mounted image.")
            ThemedMessageBox.Show(Me, Localized("Target.AlreadyMounted.Message"), Title, MessageBoxButtons.OK, MessageBoxIcon.Error)
            UpdateTarget()
            Return False
        End If
        Dim imageFile As String = txtImageFile.Text.Trim().Trim(""""c)
        If imageFile = "" OrElse Not File.Exists(imageFile) Then
            ThemedMessageBox.Show(Me, Localized("ImageFile.NotFound.Message"), Title, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If
        If cbImageIndex.SelectedIndex < 0 OrElse cbImageIndex.SelectedIndex >= imageIndexes.Count OrElse Not String.Equals(listedImageFile, imageFile, StringComparison.OrdinalIgnoreCase) Then
            ThemedMessageBox.Show(Me, Localized("ImageIndex.None.Message"), Title, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If
        Dim mountDir As String = txtMountDir.Text.Trim().Trim(""""c)
        If mountDir = "" Then
            ThemedMessageBox.Show(Me, Localized("MountDir.Empty.Message"), Title, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If
        If Not Directory.Exists(mountDir) Then
            If ThemedMessageBox.Show(Me, Localized.Format("MountDir.Create.Message", mountDir), Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return False
            Try
                Directory.CreateDirectory(mountDir)
                DynaLog.LogMessage("Created mount directory " & mountDir & ".")
            Catch ex As Exception
                DynaLog.LogMessage("Could not create the mount directory. Error message: " & ex.Message)
                ThemedMessageBox.Show(Me, Localized.Format("MountDir.CreateFailed.Message", ex.Message), Title, MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            End Try
        ElseIf Directory.EnumerateFileSystemEntries(mountDir).Any() Then
            DynaLog.LogMessage("The mount directory " & mountDir & " is not empty.")
            ThemedMessageBox.Show(Me, Localized("MountDir.NotEmpty.Message"), Title, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If
        Return True
    End Function

#End Region

#Region "Applying the preset"

    Private Sub UpdateOkButton()
        OK_Button.Enabled = Not isWorking AndAlso loadedPreset IsNot Nothing AndAlso ThemedListView1.CheckedItems.Count > 0
    End Sub

    Private Sub SetWorking(Working As Boolean)
        isWorking = Working
        UseWaitCursor = Working
        For Each field As Control In New Control() {ThemedTextBox1, btnBrowsePreset, ThemedListView1, rbMountedImage, rbMountImageFile, Cancel_Button}
            field.Enabled = Not Working
        Next
        If Not Working Then UpdateTarget() Else UpdateMountFields()
        UpdateOkButton()
    End Sub

    Private Async Sub OK_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK_Button.Click
        If loadedPreset Is Nothing OrElse isWorking Then Exit Sub
        Dim taskIndices As List(Of Integer) = GetCheckedTaskIndices()
        If taskIndices.Count = 0 Then Exit Sub
        If Not ValidateTarget() Then Exit Sub

        Dim mountImage As Boolean = rbMountImageFile.Checked
        Dim imageFile As String = txtImageFile.Text.Trim().Trim(""""c)
        Dim mountDir As String = txtMountDir.Text.Trim().Trim(""""c)
        Dim imageIndex As KeyValuePair(Of Integer, Version) = If(mountImage, imageIndexes(cbImageIndex.SelectedIndex), Nothing)
        Dim presetFile As String = loadedPresetFile
        DynaLog.LogMessage("Applying " & taskIndices.Count & " task(s) of preset " & presetFile & If(mountImage, " to index " & imageIndex.Key & " of " & imageFile & ", mounted to " & mountDir, " to the mounted image") & "...")

        ' Extract the preset and the driver packs it uses
        SetWorking(True)
        Dim workFolder As String = Nothing
        Dim extraction As DismToolsPresetExtraction = Nothing
        Dim errorMessage As String = Nothing
        Try
            workFolder = DismToolsPresetImporter.CreateWorkFolder()
            Dim sevenZip As String = Path.Combine(Application.StartupPath, "bin", "utils", If(Environment.Is64BitOperatingSystem, "x64", "x86"), "7z.exe")
            ProgressReporter.SetMessage(Localized("Extract.Progress"))
            Dim progress As IProgress(Of Integer) = New Progress(Of Integer)(Sub(percentage) ProgressReporter.ReportProgress(Me, percentage))
            extraction = Await Task.Run(Function() DismToolsPresetImporter.Extract(presetFile, workFolder, taskIndices, Sub(percentage) progress.Report(percentage), sevenZip))
        Catch ex As Exception
            DynaLog.LogMessage("Could not extract the preset. Error message: " & ex.Message)
            errorMessage = ex.Message
        End Try
        ProgressReporter.Hide()
        ' Let the progress window close before going on
        Await Task.Yield()
        If errorMessage IsNot Nothing Then
            DismToolsPresetImporter.DeleteWorkFolder(workFolder)
            SetWorking(False)
            ThemedMessageBox.Show(Me, Localized.Format("Extract.Failed", errorMessage), Title, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Work out the steps, and tell the user what cannot be applied as recorded
        Dim importPlan As DismToolsPresetImportPlan = DismToolsPresetImporter.Plan(extraction.Preset, taskIndices, extraction)
        Dim planSteps As List(Of ImageOperationStep) = importPlan.Steps
        Dim issues As List(Of PresetImportIssue) = importPlan.Issues
        DynaLog.LogMessage(planSteps.Count & " task(s) will be applied. Issues: " & issues.Count)
        If planSteps.Count = 0 Then
            DismToolsPresetImporter.DeleteWorkFolder(workFolder)
            SetWorking(False)
            ThemedMessageBox.Show(Me, Localized.Format("Nothing.Message", DescribeIssues(issues)), Title, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        If issues.Count > 0 AndAlso
           ThemedMessageBox.Show(Me, Localized.Format("Issues.Message", DescribeIssues(issues)), Title, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then
            DynaLog.LogMessage("The user chose not to apply the preset.")
            DismToolsPresetImporter.DeleteWorkFolder(workFolder)
            SetWorking(False)
            Exit Sub
        End If

        ' Queue the steps: mount the image first when needed
        Dim steps As New List(Of ImageOperationStep)
        If mountImage Then
            If Not ProgressPanel.IsDisposed Then ProgressPanel.Dispose()
            ProgressPanel.MountDir = mountDir
            ProgressPanel.SourceImg = imageFile
            ProgressPanel.ImgIndex = imageIndex.Key
            ProgressPanel.isReadOnly = False
            ProgressPanel.isOptimized = False
            ProgressPanel.isIntegrityTested = False
            steps.Add(DismToolsPresetImporter.CreateMountStep(imageFile, imageIndex.Key))
            DismToolsPresetImporter.SetMountedImage(planSteps, mountDir, imageIndex.Value)
        End If
        steps.AddRange(planSteps)
        ProgressPanel.TaskSteps.Clear()
        ProgressPanel.TaskSteps.AddRange(steps)
        ProgressPanel.OperationNum = steps(0).OperationNumber
        DynaLog.LogMessage("Queued " & steps.Count & " step(s) to apply the preset.")

        Visible = False
        Try
            ProgressPanel.ShowDialog(MainForm)
        Finally
            DismToolsPresetImporter.DeleteWorkFolder(workFolder)
            isWorking = False
        End Try
        DialogResult = DialogResult.OK
        Close()
    End Sub

    ''' <summary>
    ''' Lists issues, one per line, with the task each is about
    ''' </summary>
    Private Shared Function DescribeIssues(Issues As List(Of PresetImportIssue)) As String
        Dim lines As List(Of String) = Issues.Select(Function(issue) Localized.Format("Issue.Line", ImageOperationNames.GetDisplayName(issue.Task.Name, issue.Task.Number), DescribeReason(issue))).ToList()
        Dim shown As List(Of String) = lines.Take(MaxIssueLines).ToList()
        If lines.Count > MaxIssueLines Then shown.Add(Localized.Format("Issues.MoreLines", lines.Count - MaxIssueLines))
        Return String.Join(vbCrLf, shown.ToArray())
    End Function

    Private Sub Cancel_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel_Button.Click
        Me.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub ImportDTPresetDialog_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        ' The preset or the image file is being read
        If isWorking AndAlso e.CloseReason = CloseReason.UserClosing Then e.Cancel = True
    End Sub

#End Region

End Class
