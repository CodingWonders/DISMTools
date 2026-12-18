Imports System.IO
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports Microsoft.Dism
Imports DISMTools.Utilities.PresetUtilities

''' <summary>
''' Applies the entries of an NTLite preset to the image of the project: the mounted image, or an image file that is mounted first
''' </summary>
''' <remarks>
''' The preset is read by NTLitePresetImporter, which also creates the steps. This dialog shows the entries, lets the user choose them
''' and the image, checks that the image can be serviced, and queues the steps in the progress panel
''' </remarks>
Public Class ImportNTLitePresetDialog

    ''' <summary>
    ''' The preset that was read, or Nothing
    ''' </summary>
    Private presetImport As NTLitePresetImport

    ''' <summary>
    ''' The file of the preset that was read
    ''' </summary>
    Private loadedPresetFile As String = ""

    ''' <summary>
    ''' The image file whose indexes are in the index list, and the index of each item of the list
    ''' </summary>
    Private indexesImageFile As String = ""
    Private ReadOnly imageIndexes As New List(Of Integer)

    ''' <summary>
    ''' Whether the list is being filled, so check states set by the program are not refused
    ''' </summary>
    Private updatingList As Boolean

    ''' <summary>
    ''' Whether the preset or the image is being read, or the dialog is waiting for the image information
    ''' </summary>
    Private isBusy As Boolean

    Private Shared Function UiText(Key As String) As String
        Return LocalizationService.ForSection("ImportNTLitePreset")(Key)
    End Function

    Private Shared Function UiFormat(Key As String, ParamArray Args As Object()) As String
        Return LocalizationService.ForSection("ImportNTLitePreset").Format(Key, Args)
    End Function

#Region "Loading and theming"

    Private Sub ImportNTLitePresetDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Text = UiText("Title")
        ImageTaskHeader1.ItemText = Text
        ThemedLabel1.Text = UiText("PresetFile.Label")
        btnBrowsePreset.Text = UiText("Browse.Button")
        ThemedLabel2.Text = UiText("Tasks.Label")
        chItem.Text = UiText("Item.Column")
        chDetails.Text = UiText("Details.Column")
        chStatus.Text = UiText("Status.Column")
        ThemedGroupBox2.Text = UiText("PresetInfo.Group")
        lblPresetInfo.Text = UiText("PresetInfo.None")
        ThemedGroupBox1.Text = UiText("TargetImage.Group")
        ThemedLabel3.Text = UiText("TargetImage.Label")
        lblImageFile.Text = UiText("ImageFile.Label")
        lblImageIndex.Text = UiText("Index.Label")
        btnBrowseImage.Text = UiText("Browse.Button")
        OK_Button.Text = UiText("Ok.Button")
        Cancel_Button.Text = UiText("Cancel.Button")
        ofdPreset.Filter = UiText("Preset.Filter")
        ofdPreset.Title = UiText("Preset.DialogTitle")
        ofdImage.Filter = UiText("Image.Filter")
        ofdImage.Title = UiText("Image.DialogTitle")

        ImageTaskHeader1.SetColors()
        BackColor = CurrentTheme.SectionBackgroundColor
        ForeColor = CurrentTheme.ForegroundColor
        ThemedListView1.BackColor = CurrentTheme.SectionBackgroundColor
        ThemedListView1.ForeColor = ForeColor
        ThemedTextBox1.BackColor = CurrentTheme.SectionBackgroundColor
        ThemedTextBox1.ForeColor = ForeColor
        txtImageFile.BackColor = CurrentTheme.SectionBackgroundColor
        txtImageFile.ForeColor = ForeColor
        cbImageIndex.BackColor = CurrentTheme.SectionBackgroundColor
        cbImageIndex.ForeColor = ForeColor
        ThemedGroupBox1.ForeColor = ForeColor
        ThemedGroupBox2.ForeColor = ForeColor
        Dim handle As IntPtr = WindowHelper.GetWindowHandle(Me)
        WindowHelper.ToggleDarkTitleBar(handle, CurrentTheme.IsDark)
        ImageTaskHeader1.HideWindowTitle(handle)

        chItem.Width = WindowHelper.ScaleLogical(300)
        chDetails.Width = WindowHelper.ScaleLogical(380)
        chStatus.Width = WindowHelper.ScaleLogical(280)
        LayoutControls()
        RefreshTargetImage()
    End Sub

    ''' <summary>
    ''' Leaves room for the labels, whatever their length in the language
    ''' </summary>
    Private Sub LayoutControls()
        ThemedTextBox1.Left = ThemedLabel1.Right + 6
        ThemedTextBox1.Width = btnBrowsePreset.Left - 6 - ThemedTextBox1.Left
        lblTargetImage.Left = ThemedLabel3.Right + 4
        lblTargetImage.Width = ThemedGroupBox1.ClientSize.Width - 12 - lblTargetImage.Left
        txtImageFile.Left = Math.Max(lblImageFile.Right, lblImageIndex.Right) + 6
        txtImageFile.Width = btnBrowseImage.Left - 6 - txtImageFile.Left
        cbImageIndex.Left = txtImageFile.Left
    End Sub

    Private Sub SetBusy(Busy As Boolean)
        isBusy = Busy
        UseWaitCursor = Busy
        OK_Button.Enabled = Not Busy
        btnBrowsePreset.Enabled = Not Busy
        btnBrowseImage.Enabled = Not Busy
        ThemedTextBox1.ReadOnly = Busy
        txtImageFile.ReadOnly = Busy
    End Sub

#End Region

#Region "Preset"

    Private Async Sub btnBrowsePreset_Click(sender As Object, e As EventArgs) Handles btnBrowsePreset.Click
        If ofdPreset.ShowDialog(Me) <> DialogResult.OK Then Exit Sub
        ThemedTextBox1.Text = ofdPreset.FileName
        Await LoadPresetAsync(ofdPreset.FileName)
    End Sub

    Private Async Sub ThemedTextBox1_KeyDown(sender As Object, e As KeyEventArgs) Handles ThemedTextBox1.KeyDown
        If e.KeyCode <> Keys.Enter Then Exit Sub
        e.SuppressKeyPress = True
        Await LoadPresetAsync(ThemedTextBox1.Text.Trim())
    End Sub

    ''' <summary>
    ''' Reads a preset and shows its entries. AppX packages are read in the background, as that can take a while
    ''' </summary>
    Private Async Function LoadPresetAsync(PresetFile As String) As Task
        If isBusy OrElse PresetFile = "" Then Exit Function
        If Not File.Exists(PresetFile) Then
            ThemedMessageBox.Show(Me, UiText("Message.PresetNotFound"), UiText("Title"), MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Function
        End If

        DynaLog.LogMessage("Reading the NTLite preset to import...")
        presetImport = Nothing
        loadedPresetFile = ""
        FillList()
        lblPresetInfo.Text = UiText("PresetInfo.Loading")
        Dim fullNames As List(Of String) = GetProvisionedAppxFullNames(True)
        Dim errorMessage As String = Nothing
        SetBusy(True)
        Try
            presetImport = Await Task.Run(Function() NTLitePresetImporter.Load(PresetFile, fullNames, Nothing))
            loadedPresetFile = PresetFile
        Catch ex As InvalidDataException
            DynaLog.LogMessage("The file is not an NTLite preset. Error message: " & ex.Message)
            errorMessage = UiFormat("Message.InvalidPreset", ex.Message)
        Catch ex As Exception
            DynaLog.LogMessage("Could not read the preset. Error message: " & ex.Message)
            errorMessage = UiFormat("Message.ReadError", ex.Message)
        End Try
        If IsDisposed Then Exit Function
        SetBusy(False)
        FillList()
        ShowPresetInformation()
        If errorMessage IsNot Nothing Then ThemedMessageBox.Show(Me, errorMessage, UiText("Title"), MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Function

    ''' <summary>
    ''' Shows the entries of the preset, grouped by kind. Entries that can be applied are checked
    ''' </summary>
    Private Sub FillList()
        updatingList = True
        ThemedListView1.BeginUpdate()
        Try
            ThemedListView1.Items.Clear()
            ThemedListView1.Groups.Clear()
            If presetImport Is Nothing Then Exit Sub
            For Each kind As NTLiteImportKind In [Enum].GetValues(GetType(NTLiteImportKind))
                Dim currentKind As NTLiteImportKind = kind
                Dim kindEntries As List(Of NTLiteImportEntry) = presetImport.Entries.Where(Function(entry) entry.Kind = currentKind).ToList()
                If kindEntries.Count = 0 Then Continue For
                Dim group As New ListViewGroup(kind.ToString(), UiFormat("Group.Count", UiText("Group." & kind.ToString()), kindEntries.Count))
                ThemedListView1.Groups.Add(group)
                For Each entry As NTLiteImportEntry In kindEntries
                    Dim item As New ListViewItem(New String() {"", "", ""}, group)
                    item.Tag = entry
                    item.Checked = entry.CanBeChosen
                    UpdateItem(item)
                    ThemedListView1.Items.Add(item)
                Next
            Next
        Finally
            ThemedListView1.EndUpdate()
            updatingList = False
        End Try
    End Sub

    ''' <summary>
    ''' Updates the texts of the items, after AppX packages are matched. Entries that can no longer be applied are unchecked
    ''' </summary>
    Private Sub RefreshList()
        updatingList = True
        Try
            For Each item As ListViewItem In ThemedListView1.Items
                UpdateItem(item)
                Dim entry As NTLiteImportEntry = CType(item.Tag, NTLiteImportEntry)
                If Not entry.CanBeChosen Then item.Checked = False
            Next
        Finally
            updatingList = False
        End Try
        ShowPresetInformation()
    End Sub

    Private Sub UpdateItem(Item As ListViewItem)
        Dim entry As NTLiteImportEntry = CType(Item.Tag, NTLiteImportEntry)
        Item.SubItems(0).Text = DescribeEntry(entry)
        Item.SubItems(1).Text = DescribeDetails(entry)
        Item.SubItems(2).Text = DescribeStatus(entry)
        Item.ToolTipText = entry.Name
        Item.ForeColor = If(entry.CanBeChosen, ThemedListView1.ForeColor, CurrentTheme.DisabledForegroundColor)
    End Sub

    Private Shared Function IsFileKind(Kind As NTLiteImportKind) As Boolean
        Return Kind = NTLiteImportKind.AddPackage OrElse Kind = NTLiteImportKind.AddAppx OrElse Kind = NTLiteImportKind.AddDriver
    End Function

    Private Shared Function DescribeEntry(Entry As NTLiteImportEntry) As String
        If IsFileKind(Entry.Kind) Then
            Try
                Return Path.GetFileName(Entry.Name)
            Catch ex As ArgumentException
                Return Entry.Name
            End Try
        End If
        If Entry.Kind = NTLiteImportKind.RemoveAppx AndAlso Entry.DisplayName <> "" Then Return Entry.DisplayName
        Return Entry.Name
    End Function

    Private Shared Function DescribeDetails(Entry As NTLiteImportEntry) As String
        Select Case Entry.Kind
            Case NTLiteImportKind.AddPackage, NTLiteImportKind.AddAppx, NTLiteImportKind.AddDriver
                Return Entry.Name
            Case NTLiteImportKind.RemoveAppx
                If Entry.FullNames.Count > 0 Then Return UiFormat("Details.Matched", String.Join(", ", Entry.FullNames))
                Return If(Entry.DisplayName <> "", Entry.Name, "")
            Case NTLiteImportKind.SetService
                Dim startType As String = UiText("StartType." & Entry.StartType.ToString())
                Return UiFormat(If(Entry.IsDriver, "Details.DriverStartType", "Details.StartType"), startType)
            Case Else
                Return ""
        End Select
    End Function

    Private Shared Function DescribeStatus(Entry As NTLiteImportEntry) As String
        If Entry.Reason <> NTLiteImportReason.None Then Return UiText("Reason." & Entry.Reason.ToString())
        If Entry.Kind = NTLiteImportKind.AddAppx AndAlso Entry.IsFramework Then Return UiText("Status.Dependency")
        Return UiText("Status.Apply")
    End Function

    Private Sub ThemedListView1_ItemCheck(sender As Object, e As ItemCheckEventArgs) Handles ThemedListView1.ItemCheck
        If updatingList Then Exit Sub
        ' Entries that cannot be applied stay unchecked
        Dim entry As NTLiteImportEntry = TryCast(ThemedListView1.Items(e.Index).Tag, NTLiteImportEntry)
        If entry IsNot Nothing AndAlso Not entry.CanBeChosen Then e.NewValue = CheckState.Unchecked
    End Sub

    ''' <summary>
    ''' Shows what NTLite version saved the preset, the image it was made with, when, the counts of entries, and what is not imported
    ''' </summary>
    Private Sub ShowPresetInformation()
        If presetImport Is Nothing Then
            lblPresetInfo.Text = UiText("PresetInfo.None")
            Exit Sub
        End If
        Dim preset As NTLite.Interop.NTLitePreset = presetImport.Preset
        Dim lines As New List(Of String)
        Dim version As String = If(preset.NTLiteVersion, "").Trim()
        Dim savedDate As String = If(preset.Date.HasValue, preset.Date.Value.ToString("G"), "")
        If version <> "" AndAlso savedDate <> "" Then
            lines.Add(UiFormat("Info.Saved", version, savedDate))
        ElseIf version <> "" Then
            lines.Add(UiFormat("Info.SavedNoDate", version))
        ElseIf savedDate <> "" Then
            lines.Add(UiFormat("Info.SavedNoVersion", savedDate))
        Else
            lines.Add(UiText("Info.SavedUnknown"))
        End If
        If Not String.IsNullOrEmpty(preset.SourceImage) Then
            lines.Add(UiFormat(If(String.Equals(preset.SourceImageMode, "online", StringComparison.OrdinalIgnoreCase), "Info.SourceOnline", "Info.SourceImage"), preset.SourceImage))
        End If
        Dim choosable As Integer = presetImport.Entries.Where(Function(entry) entry.CanBeChosen).Count()
        lines.Add(UiFormat("Info.Counts", presetImport.Entries.Count, choosable, presetImport.Entries.Count - choosable))

        Dim notImported As New List(Of String)
        If presetImport.UnattendedComponentCount > 0 Then notImported.Add(UiFormat("Info.Unattended", presetImport.UnattendedComponentCount))
        If presetImport.PostSetupItemCount > 0 Then notImported.Add(UiFormat("Info.PostSetup", presetImport.PostSetupItemCount))
        If presetImport.TweakCount > 0 Then notImported.Add(UiFormat("Info.Tweaks", presetImport.TweakCount))
        If presetImport.ScheduledTaskCount > 0 Then notImported.Add(UiFormat("Info.ScheduledTasks", presetImport.ScheduledTaskCount))
        If presetImport.RegistryItemCount > 0 Then notImported.Add(UiFormat("Info.Registry", presetImport.RegistryItemCount))
        If presetImport.InstallerCount > 0 Then notImported.Add(UiFormat("Info.Installers", presetImport.InstallerCount))
        If presetImport.HasComponentCleanup Then notImported.Add(UiText("Info.Cleanup"))
        If presetImport.HasOutputOptions Then notImported.Add(UiText("Info.Output"))
        If notImported.Count > 0 Then lines.Add(UiFormat("Info.NotImported", String.Join(UiText("Info.ListSeparator"), notImported)))
        lblPresetInfo.Text = String.Join(vbCrLf, lines)
    End Sub

    ''' <summary>
    ''' Gets the entries that are checked and can be applied, or matched first
    ''' </summary>
    Private Function GetChosenEntries() As List(Of NTLiteImportEntry)
        Return ThemedListView1.Items.Cast(Of ListViewItem)().Where(Function(item) item.Checked).
                                                            Select(Function(item) TryCast(item.Tag, NTLiteImportEntry)).
                                                            Where(Function(entry) entry IsNot Nothing AndAlso entry.CanBeChosen).ToList()
    End Function

#End Region

#Region "Target image"

    Private Shared Function IsManagingInstallation() As Boolean
        Return MainForm.OnlineManagement OrElse MainForm.OfflineManagement
    End Function

    Private Shared Function DescribeMountedImage() As String
        Return UiFormat("Target.Mounted", MainForm.SourceImg, MainForm.ImgIndex, MainForm.MountDir)
    End Function

    ''' <summary>
    ''' Shows the image the preset is applied to. When the project has no mounted image, the user chooses an image file to mount
    ''' </summary>
    Private Sub RefreshTargetImage()
        Dim choosesImage As Boolean = False
        If Not MainForm.isProjectLoaded Then
            lblTargetImage.Text = UiText("Target.NoProject")
        ElseIf IsManagingInstallation() Then
            lblTargetImage.Text = UiText("Target.UnsupportedMode")
        ElseIf MainForm.IsImageMounted Then
            lblTargetImage.Text = If(MainForm.isReadOnly, UiFormat("Target.MountedReadOnly", DescribeMountedImage()), DescribeMountedImage())
        Else
            lblTargetImage.Text = UiText("Target.NotMounted")
            choosesImage = True
        End If
        lblImageFile.Visible = choosesImage
        txtImageFile.Visible = choosesImage
        btnBrowseImage.Visible = choosesImage
        lblImageIndex.Visible = choosesImage
        cbImageIndex.Visible = choosesImage
    End Sub

    Private Async Sub btnBrowseImage_Click(sender As Object, e As EventArgs) Handles btnBrowseImage.Click
        If ofdImage.ShowDialog(Me) <> DialogResult.OK Then Exit Sub
        txtImageFile.Text = ofdImage.FileName
        Await LoadImageIndexesAsync(ofdImage.FileName)
    End Sub

    Private Async Sub txtImageFile_KeyDown(sender As Object, e As KeyEventArgs) Handles txtImageFile.KeyDown
        If e.KeyCode <> Keys.Enter Then Exit Sub
        e.SuppressKeyPress = True
        Await LoadImageIndexesAsync(txtImageFile.Text.Trim())
    End Sub

    ''' <summary>
    ''' Fills the index list with the images of an image file
    ''' </summary>
    ''' <returns>Whether the indexes could be read</returns>
    Private Async Function LoadImageIndexesAsync(ImageFile As String) As Task(Of Boolean)
        If isBusy Then Return False
        cbImageIndex.Items.Clear()
        cbImageIndex.Enabled = False
        imageIndexes.Clear()
        indexesImageFile = ""
        If ImageFile = "" OrElse Not File.Exists(ImageFile) Then Return False

        cbImageIndex.Items.Add(UiText("Index.Loading"))
        cbImageIndex.SelectedIndex = 0
        Dim indexes As List(Of KeyValuePair(Of Integer, String)) = Nothing
        Dim errorMessage As String = Nothing
        SetBusy(True)
        Try
            indexes = Await Task.Run(Function() ReadImageIndexes(ImageFile))
        Catch ex As Exception
            DynaLog.LogMessage("Could not get the images of the image file. Error message: " & ex.Message)
            errorMessage = UiFormat("Message.ImageInfoError", ex.Message)
        End Try
        If IsDisposed Then Return False
        SetBusy(False)
        cbImageIndex.Items.Clear()
        If errorMessage IsNot Nothing Then
            ThemedMessageBox.Show(Me, errorMessage, UiText("Title"), MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If
        For Each index As KeyValuePair(Of Integer, String) In indexes
            cbImageIndex.Items.Add(UiFormat("Index.Item", index.Key, index.Value))
            imageIndexes.Add(index.Key)
        Next
        If imageIndexes.Count = 0 Then Return False
        cbImageIndex.SelectedIndex = 0
        cbImageIndex.Enabled = True
        indexesImageFile = ImageFile
        Return True
    End Function

    ''' <summary>
    ''' Gets the index and name of each image of an image file with the DISM API
    ''' </summary>
    Private Shared Function ReadImageIndexes(ImageFile As String) As List(Of KeyValuePair(Of Integer, String))
        DynaLog.LogMessage("Getting the images of " & ImageFile & "...")
        Dim initializedHere As Boolean = False
        Try
            Dim infoCollection As DismImageInfoCollection
            Try
                infoCollection = DismApi.GetImageInfo(ImageFile)
            Catch ex As DismNotInitializedException
                DismApi.Initialize(DismLogLevel.LogErrors)
                initializedHere = True
                infoCollection = DismApi.GetImageInfo(ImageFile)
            End Try
            Return infoCollection.Select(Function(info) New KeyValuePair(Of Integer, String)(info.ImageIndex, info.ImageName)).ToList()
        Finally
            If initializedHere Then
                Try
                    DismApi.Shutdown()
                Catch ex As Exception
                    ' Other sessions are open. Leave the API running
                End Try
            End If
        End Try
    End Function

    ''' <summary>
    ''' Checks the image file and index the user chose to mount
    ''' </summary>
    ''' <returns>The error to show, or Nothing</returns>
    Private Function ValidateImageChoice(ImageFile As String) As String
        If ImageFile = "" Then Return UiText("Message.NoImageFile")
        If Not File.Exists(ImageFile) Then Return UiText("Message.ImageNotFound")
        Dim extension As String = Path.GetExtension(ImageFile)
        If Not {".wim", ".vhd", ".vhdx"}.Contains(extension, StringComparer.OrdinalIgnoreCase) Then Return UiText("Message.UnsupportedImage")
        If MainForm.MountedImageList IsNot Nothing AndAlso
           MainForm.MountedImageList.Any(Function(mountedImage) String.Equals(mountedImage.ImageFile, ImageFile, StringComparison.OrdinalIgnoreCase)) Then
            Return UiText("Message.AlreadyMounted")
        End If
        If cbImageIndex.SelectedIndex < 0 OrElse cbImageIndex.SelectedIndex >= imageIndexes.Count Then Return UiText("Message.NoIndex")
        Return Nothing
    End Function

    ''' <summary>
    ''' Mounts an image file with write permissions in the mount directory of the project
    ''' </summary>
    ''' <returns>Whether the image is now the mounted image of the project</returns>
    Private Function MountImage(ImageFile As String, ImageIndex As Integer) As Boolean
        Dim mountDir As String = MainForm.projPath & "\mount"
        Try
            If Not Directory.Exists(mountDir) Then Directory.CreateDirectory(mountDir)
        Catch ex As Exception
            DynaLog.LogMessage("Could not create the mount directory. Error message: " & ex.Message)
            ThemedMessageBox.Show(Me, UiFormat("Message.MountDirError", ex.Message), UiText("Title"), MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try

        DynaLog.LogMessage("Mounting index " & ImageIndex & " of " & ImageFile & " to apply the preset to it...")
        ProgressPanel.SourceImg = ImageFile
        ProgressPanel.ImgIndex = ImageIndex
        ProgressPanel.MountDir = mountDir
        ProgressPanel.isReadOnly = False
        ProgressPanel.isOptimized = False
        ProgressPanel.isIntegrityTested = False
        ProgressPanel.TaskSteps.Clear()
        ProgressPanel.TaskSteps.Add(NTLitePresetImporter.BuildMountStep(ImageFile, ImageIndex))
        ProgressPanel.OperationNum = 15
        ProgressPanel.ShowDialog(MainForm)

        Dim mounted As Boolean = MainForm.IsImageMounted AndAlso Not MainForm.isReadOnly AndAlso
                                 String.Equals(MainForm.SourceImg, ImageFile, StringComparison.OrdinalIgnoreCase) AndAlso MainForm.ImgIndex = ImageIndex
        DynaLog.LogMessage("Is the image mounted? " & If(mounted, "Yes", "No"))
        Return mounted
    End Function

    ''' <summary>
    ''' Gets the full names of the AppX packages provisioned in the mounted image (see ChangeHistoryViewer)
    ''' </summary>
    ''' <param name="OnlyWhenReady">Whether to return Nothing when the background processes have not got the packages yet</param>
    Private Shared Function GetProvisionedAppxFullNames(OnlyWhenReady As Boolean) As List(Of String)
        If Not MainForm.isProjectLoaded OrElse Not MainForm.IsImageMounted OrElse IsManagingInstallation() Then Return Nothing
        If OnlyWhenReady AndAlso Not MainForm.CompletedTasks(2) Then Return Nothing
        Dim fullNames As New List(Of String)
        If MainForm.CurrentImage.ImageAppxPackages IsNot Nothing Then fullNames.AddRange(MainForm.CurrentImage.ImageAppxPackages.Select(Function(appxPackage) appxPackage.PackageName))
        If MainForm.CurrentImage.ImageAppxPackages_Backup IsNot Nothing Then fullNames.AddRange(MainForm.CurrentImage.ImageAppxPackages_Backup.Select(Function(appxPackage) appxPackage.PackageFullName))
        Return fullNames.Where(Function(fullName) Not String.IsNullOrEmpty(fullName)).Distinct(StringComparer.OrdinalIgnoreCase).ToList()
    End Function

    ''' <summary>
    ''' Waits for the background processes that mounting an image starts to finish
    ''' </summary>
    ''' <returns>Whether they were seen running and finished. False when none started within 10 seconds</returns>
    Private Async Function WaitForBackgroundProcessesAsync() As Task(Of Boolean)
        DynaLog.LogMessage("Waiting for the background processes of the image that was just mounted to finish...")
        lblTargetImage.Text = UiText("Target.WaitingBackground")
        SetBusy(True)
        Dim sawWorker As Boolean = False
        Dim waitingSince As DateTime = DateTime.Now
        Try
            Do
                If MainForm.ImgBW.IsBusy Then
                    sawWorker = True
                ElseIf sawWorker Then
                    DynaLog.LogMessage("The background processes have finished.")
                    Return True
                ElseIf (DateTime.Now - waitingSince).TotalSeconds > 10 Then
                    DynaLog.LogMessage("The background processes did not start.")
                    Return False
                End If
                Await Task.Delay(500)
            Loop Until IsDisposed
            Return False
        Finally
            If Not IsDisposed Then
                SetBusy(False)
                RefreshTargetImage()
            End If
        End Try
    End Function

    ''' <summary>
    ''' Waits for the background processes to get the AppX packages of the image
    ''' </summary>
    ''' <param name="JustMounted">Whether the image was just mounted, so the packages of the previous image do not count</param>
    ''' <returns>Whether the packages are known</returns>
    Private Async Function WaitForAppxPackagesAsync(JustMounted As Boolean) As Task(Of Boolean)
        If Not JustMounted AndAlso MainForm.CompletedTasks(2) Then Return True
        DynaLog.LogMessage("Waiting for the background processes to get the AppX packages of the image...")
        lblTargetImage.Text = UiText("Target.WaitingAppx")
        SetBusy(True)
        Dim sawWorker As Boolean = Not JustMounted
        Dim idleSince As DateTime = DateTime.Now
        Dim ready As Boolean = False
        Try
            Do
                If MainForm.ImgBW.IsBusy Then
                    sawWorker = True
                    idleSince = DateTime.Now
                End If
                If sawWorker AndAlso MainForm.CompletedTasks(2) Then
                    ready = True
                    Exit Do
                End If
                ' The background processes are not running, and nothing is getting the packages
                If Not MainForm.ImgBW.IsBusy AndAlso (DateTime.Now - idleSince).TotalSeconds > 10 Then Exit Do
                Await Task.Delay(500)
            Loop Until IsDisposed
        Finally
            If Not IsDisposed Then
                SetBusy(False)
                RefreshTargetImage()
            End If
        End Try
        DynaLog.LogMessage("Are the AppX packages known? " & If(ready, "Yes", "No"))
        Return ready
    End Function

#End Region

#Region "Applying"

    Private Async Sub OK_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK_Button.Click
        If isBusy Then Exit Sub
        Dim title As String = UiText("Title")

        ' A preset typed in the box is read first, so the user sees its entries before applying them
        Dim typedPreset As String = ThemedTextBox1.Text.Trim()
        If typedPreset <> "" AndAlso Not String.Equals(typedPreset, loadedPresetFile, StringComparison.OrdinalIgnoreCase) Then
            Await LoadPresetAsync(typedPreset)
            Exit Sub
        End If
        If presetImport Is Nothing Then
            ThemedMessageBox.Show(Me, UiText("Message.NoPreset"), title, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        Dim chosenEntries As List(Of NTLiteImportEntry) = GetChosenEntries()
        If chosenEntries.Count = 0 Then
            ThemedMessageBox.Show(Me, UiText("Message.NothingChosen"), title, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' The preset is applied to the image of the project, which needs write permissions
        If Not MainForm.isProjectLoaded Then
            DynaLog.LogMessage("No project is loaded.")
            ThemedMessageBox.Show(Me, UiText("Message.NoProject"), title, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        If IsManagingInstallation() Then
            DynaLog.LogMessage("An installation is being managed.")
            ThemedMessageBox.Show(Me, UiText("Message.UnsupportedMode"), title, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        If ProgressPanel.Visible Then
            DynaLog.LogMessage("Another image operation is running.")
            ThemedMessageBox.Show(Me, UiText("Message.Busy"), title, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim justMounted As Boolean = False
        If MainForm.IsImageMounted Then
            If MainForm.isReadOnly Then
                DynaLog.LogMessage("The image is mounted with read-only permissions.")
                ThemedMessageBox.Show(Me, UiText("Message.ReadOnly"), title, MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            If ThemedMessageBox.Show(Me, UiFormat("Message.Confirm", chosenEntries.Count, DescribeMountedImage()), title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Exit Sub
        Else
            ' The image file the user chose is mounted first
            Dim imageFile As String = txtImageFile.Text.Trim()
            If imageFile <> "" AndAlso Not String.Equals(imageFile, indexesImageFile, StringComparison.OrdinalIgnoreCase) Then
                If Not Await LoadImageIndexesAsync(imageFile) Then Exit Sub
            End If
            Dim imageError As String = ValidateImageChoice(imageFile)
            If imageError IsNot Nothing Then
                ThemedMessageBox.Show(Me, imageError, title, MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            Dim imageIndex As Integer = imageIndexes(cbImageIndex.SelectedIndex)
            If ThemedMessageBox.Show(Me, UiFormat("Message.ConfirmMount", imageFile, imageIndex, chosenEntries.Count), title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Exit Sub
            Dim mounted As Boolean = MountImage(imageFile, imageIndex)
            RefreshTargetImage()
            If Not mounted Then
                ThemedMessageBox.Show(Me, UiText("Message.MountFailed"), title, MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            justMounted = True
        End If

        ' An image that was just mounted gets all the background processes before the preset is applied: they gather the
        ' information of the new image, and applying the preset while they run would compete with them
        Dim backgroundCompleted As Boolean = False
        If justMounted Then
            backgroundCompleted = Await WaitForBackgroundProcessesAsync()
            If IsDisposed Then Exit Sub
        End If

        ' Components to remove are matched with the AppX packages of the image now, which may have just been mounted
        If chosenEntries.Any(Function(entry) entry.Kind = NTLiteImportKind.RemoveAppx) Then
            Dim ready As Boolean = Await WaitForAppxPackagesAsync(justMounted AndAlso Not backgroundCompleted)
            If IsDisposed Then Exit Sub
            If Not ready Then
                ThemedMessageBox.Show(Me, UiText("Message.AppxNotReady"), title, MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            presetImport.MatchAppxRemovals(GetProvisionedAppxFullNames(False))
            RefreshList()
            Dim unmatched As List(Of NTLiteImportEntry) = chosenEntries.Where(Function(entry) entry.Kind = NTLiteImportKind.RemoveAppx AndAlso Not entry.CanApply).ToList()
            If unmatched.Count > 0 Then
                DynaLog.LogMessage(unmatched.Count & " component(s) to remove are not provisioned AppX packages of the image.")
                Dim names As String = String.Join(", ", unmatched.Select(Function(entry) DescribeEntry(entry)))
                If ThemedMessageBox.Show(Me, UiFormat("Message.Unmatched", names), title, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Exit Sub
            End If
            chosenEntries = GetChosenEntries()
        End If

        Dim steps As List(Of Elements.Contemporaneus.ImageOperations.ImageOperationStep) = NTLitePresetImporter.BuildSteps(chosenEntries)
        If steps.Count = 0 Then
            ThemedMessageBox.Show(Me, UiText("Message.NothingToApply"), title, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ProgressPanel.TaskSteps.Clear()
        ProgressPanel.TaskSteps.AddRange(steps)
        ProgressPanel.MountDir = MainForm.MountDir
        ProgressPanel.OperationNum = steps(0).OperationNumber
        DynaLog.LogMessage("Queued " & steps.Count & " step(s) to apply the NTLite preset.")
        Visible = False
        ProgressPanel.ShowDialog(MainForm)
        DialogResult = System.Windows.Forms.DialogResult.OK
        Close()
    End Sub

    Private Sub Cancel_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel_Button.Click
        Me.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Close()
    End Sub

#End Region

End Class
