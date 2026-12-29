Imports System.Text
Imports System.Xml
Imports Newtonsoft.Json.Linq
Imports SdsManager.Api.Models
Imports SdsManager.Controls
Imports SdsManager.Services

Namespace Dialogs

    ''' <summary>
    ''' Wizard that adds install images (WDS "Add Install Image"): the group, the source file, the
    ''' images in it and their settings. It queues the job and follows it; closing the wizard
    ''' leaves the job running on the server. DialogResult is OK when the server was changed
    ''' (a group created or a job queued), however the wizard is closed.
    ''' </summary>
    Public Class ImageAddWizard

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("ImageAddWizard")

        Private Enum WizardPage
            Welcome
            Group
            Source
            Images
            Settings
            Review
            Run
            Done
        End Enum

        Private Shared ReadOnly Property PageTitles As String()
            Get
                Return {
            "", Loc("ImageGroup.Label"), Loc("ImageFile.Label"), Loc("AvailableImages.Label"), Loc("ImageSettings.Label"), Loc("ReadyAddImages.Label"), Loc("AddingImages.Label"), ""}
            End Get
        End Property

        Private Shared ReadOnly Property PageSubtitles As String()
            Get
                Return {
            "",
            Loc("ChooseGroupWillHoldImages.Message"),
            Loc("ChooseFileContainsImages.Message"),
            Loc("ChooseWhichImagesFileAdd.Message"),
            Loc("ChooseHowImagesAreShown.Message"),
            Loc("ReviewYourChoices.Message"),
            Loc("ServerCopyingImagesGroup.Message"),
            ""}
            End Get
        End Property

        Private ReadOnly m_api As SdsApi
        Private ReadOnly m_initialGroup As String
        Private ReadOnly m_uploads As New HashSet(Of String)(StringComparer.Ordinal)
        Private m_page As WizardPage
        Private m_busy As Boolean
        Private m_closed As Boolean
        Private m_groups As List(Of ImageGroupDto)
        Private m_createdGroup As String
        Private m_source As SourceChoice
        Private m_describedImage As WimImageInfo
        Private m_job As Job

        ''' <summary>For the designer.</summary>
        Public Sub New()
            InitializeComponent()
            LocalizeControls()
            ThemeHelper.ApplyColors(Me)
            Ui.SetPlaceholder(txtFileName, Loc("DefaultsSourceName.Label"))
        End Sub

        ''' <param name="groupName">The group to select first, or Nothing.</param>
        ''' <param name="localFile">The image file to start with, or Nothing.</param>
        Public Sub New(api As SdsApi, groupName As String, Optional localFile As String = Nothing)
            Me.New()
            m_api = api
            m_initialGroup = groupName
            srcSource.Api = api
            srcSource.LocalFile = localFile
            Dim unattendTarget As New FileDropTarget(pageSettings, {".xml"}, Sub(file As String, location As Point) LoadUnattend(file))
            UpdateGroupFields()
            ShowPage(WizardPage.Welcome)
        End Sub

        ''' <summary>The job as last seen, Nothing until it is queued. It may still be running.</summary>
        Public ReadOnly Property Job As Job
            Get
                Return m_job
            End Get
        End Property

#Region "Navigation"

        Private Sub ShowPage(page As WizardPage)
            m_page = page
            ShowError(Nothing)
            Dim exterior As Boolean = page = WizardPage.Welcome OrElse page = WizardPage.Done
            Dim pages As Control() = {pageWelcome, pageGroup, pageSource, pageImages, pageSettings, pageReview, pageRun, pageDone}

            SuspendLayout()
            For Each panel As Control In pages
                panel.Visible = False
            Next
            wmkSide.Visible = exterior
            hdrPage.Visible = Not exterior
            sepHeader.Visible = Not exterior
            pnlPages.BackColor = If(exterior, Ui.Window, Ui.FormBack)
            hdrPage.Title = PageTitles(page)
            hdrPage.Subtitle = PageSubtitles(page)
            pages(page).Visible = True
            ResumeLayout(True)

            UpdateButtons()
            Select Case page
                Case WizardPage.Group : FocusGroup()
                Case WizardPage.Source : srcSource.Select()
                Case WizardPage.Images : lvImages.Select()
                Case WizardPage.Settings : If txtImageName.Enabled Then txtImageName.Select() Else txtFileName.Select()
                Case Else : btnNext.Select()
            End Select
        End Sub

        Private Sub UpdateButtons()
            btnBack.Enabled = Not m_busy AndAlso m_page > WizardPage.Welcome AndAlso m_page < WizardPage.Run
            btnNext.Enabled = Not m_busy AndAlso m_page <> WizardPage.Run
            btnCancel.Enabled = Not m_busy AndAlso m_page <> WizardPage.Done
            btnCancel.Text = If(m_page = WizardPage.Run, Loc("Close.Label"), Loc("btnCancel.Text"))
            Select Case m_page
                Case WizardPage.Review : btnNext.Text = Loc("Add.Label")
                Case WizardPage.Done : btnNext.Text = Loc("Finish.Label")
                Case Else : btnNext.Text = Loc("btnNext.Text")
            End Select
            AcceptButton = btnNext
        End Sub

        Private Sub SetBusy(busy As Boolean)
            m_busy = busy
            UseWaitCursor = busy
            pnlPages.Enabled = Not busy
            UpdateButtons()
        End Sub

        Private Async Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
            If m_busy Then Exit Sub
            ShowError(Nothing)
            Select Case m_page
                Case WizardPage.Welcome
                    If Await LoadGroupsAsync() Then ShowPage(WizardPage.Group)
                Case WizardPage.Group
                    If CheckGroup() Then ShowPage(WizardPage.Source)
                Case WizardPage.Source
                    If Await ReadSourceAsync() Then ShowPage(WizardPage.Images)
                Case WizardPage.Images
                    If CheckedImages().Count = 0 Then
                        ShowError(Loc("SelectLeastOneImage.Message"))
                    Else
                        PrepareSettings()
                        ShowPage(WizardPage.Settings)
                    End If
                Case WizardPage.Settings
                    If CheckSettings() Then
                        txtSummary.Text = DescribeImages()
                        ShowPage(WizardPage.Review)
                    End If
                Case WizardPage.Review
                    If Await QueueAsync() Then
                        ShowPage(WizardPage.Run)
                        Await FollowJobAsync()
                    End If
                Case WizardPage.Done
                    DialogResult = DialogResult.OK
            End Select
        End Sub

        Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
            If m_page > WizardPage.Welcome AndAlso m_page < WizardPage.Run Then ShowPage(CType(m_page - 1, WizardPage))
        End Sub

        Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
            If m_busy Then
                e.Cancel = True
            ElseIf m_job IsNot Nothing OrElse m_createdGroup IsNot Nothing Then
                DialogResult = DialogResult.OK
            End If
            MyBase.OnFormClosing(e)
        End Sub

        Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
            m_closed = True
            If m_uploads.Count > 0 Then DiscardUploads(m_api, m_uploads.ToList())
            MyBase.OnFormClosed(e)
        End Sub

        ''' <summary>Deletes files that were uploaded but not added, without making the user wait.</summary>
        Private Shared Async Sub DiscardUploads(api As SdsApi, uploadIds As List(Of String))
            For Each id As String In uploadIds
                Try
                    Await api.DeleteUploadAsync(id)
                Catch ex As Exception
                    ' Only disk space in the staging folder is at stake, and the wizard is gone.
                    Debug.WriteLine("Upload " & id & " was not deleted: " & ex.Message)
                End Try
            Next
        End Sub

        ''' <summary>Shows a message under the page; Nothing hides it.</summary>
        Private Sub ShowError(message As String)
            lblError.Text = message
            lblError.Visible = Not String.IsNullOrEmpty(message)
        End Sub

        Private Function Refuse(message As String, field As Control) As Boolean
            ShowError(message)
            field.Select()
            Return False
        End Function

#End Region

#Region "Image group"

        ''' <summary>Fills the group list. Without groups the only choice is to create one.</summary>
        Private Async Function LoadGroupsAsync() As Task(Of Boolean)
            Dim failure As String = Nothing
            Dim current As String = If(TryCast(cboGroup.SelectedItem, String), m_initialGroup)
            SetBusy(True)
            Try
                m_groups = Await m_api.GetImageGroupsAsync()
            Catch ex As Exception
                failure = Ui.DescribeError(ex)
            Finally
                SetBusy(False)
            End Try
            If failure IsNot Nothing Then
                ShowError(Loc.Format("ImageGroupsCouldNotRead.Message", failure))
                Return False
            End If

            cboGroup.Items.Clear()
            For Each g As ImageGroupDto In m_groups
                cboGroup.Items.Add(g.Name)
            Next
            If cboGroup.Items.Count > 0 Then
                Dim index As Integer = m_groups.FindIndex(Function(g As ImageGroupDto) String.Equals(g.Name, current, StringComparison.OrdinalIgnoreCase))
                cboGroup.SelectedIndex = Math.Max(0, index)
            Else
                rbNewGroup.Checked = True
            End If
            rbExistingGroup.Enabled = cboGroup.Items.Count > 0
            UpdateGroupFields()
            Return True
        End Function

        Private Sub rbExistingGroup_CheckedChanged(sender As Object, e As EventArgs) Handles rbExistingGroup.CheckedChanged
            UpdateGroupFields()
        End Sub

        Private Sub UpdateGroupFields()
            pnlExistingGroup.Enabled = rbExistingGroup.Checked
            pnlNewGroup.Enabled = Not rbExistingGroup.Checked
        End Sub

        Private Sub FocusGroup()
            If rbExistingGroup.Checked Then cboGroup.Select() Else txtGroupName.Select()
        End Sub

        Private Function CheckGroup() As Boolean
            If rbExistingGroup.Checked Then
                If cboGroup.SelectedItem Is Nothing Then Return Refuse(Loc("ChooseImageGroup.Message"), cboGroup)
                Return True
            End If
            Dim name As String = txtGroupName.Text.Trim()
            If name.Length = 0 Then Return Refuse(Loc("EnterNameGroup.Message"), txtGroupName)
            If name.IndexOfAny(IO.Path.GetInvalidFileNameChars()) >= 0 Then Return Refuse(Loc("GroupFolderServerNameCannot.Message"), txtGroupName)
            If Not IsCreatedGroup(name) AndAlso m_groups.Any(Function(g As ImageGroupDto) String.Equals(g.Name, name, StringComparison.OrdinalIgnoreCase)) Then
                Return Refuse(Loc.Format("GroupAlreadyExistsChooseAbove.Message", name), txtGroupName)
            End If
            Return True
        End Function

        ''' <summary>True when this wizard already created the group, in an attempt that failed afterwards.</summary>
        Private Function IsCreatedGroup(name As String) As Boolean
            Return m_createdGroup IsNot Nothing AndAlso String.Equals(m_createdGroup, name, StringComparison.OrdinalIgnoreCase)
        End Function

        Private ReadOnly Property TargetGroup As String
            Get
                Return If(rbExistingGroup.Checked, Convert.ToString(cboGroup.SelectedItem), txtGroupName.Text.Trim())
            End Get
        End Property

#End Region

#Region "Source and its images"

        ''' <summary>Uploads the file when needed, then lists the images. The same file keeps the selection.</summary>
        Private Async Function ReadSourceAsync() As Task(Of Boolean)
            Dim failure As String = Nothing
            SetBusy(True)
            Try
                Dim source As SourceChoice = Await srcSource.ResolveAsync()
                m_uploads.Add(source.UploadId)
                Dim same As Boolean = m_source IsNot Nothing AndAlso source.UploadId = m_source.UploadId
                If Not same Then
                    lblSourceStatus.Text = Loc("ReadingImagesFile.Message")
                    Dim images As List(Of WimImageInfo) = Await m_api.InspectAsync(Nothing, source.UploadId)
                    If images Is Nothing OrElse images.Count = 0 Then Throw New InvalidOperationException(Loc("FileContainsNoImages.Message"))
                    FillImages(images)
                    m_source = source
                End If
            Catch ex As OperationCanceledException
                failure = Loc("UploadWasCancelledServerTook.Message")
            Catch ex As Exception
                failure = Ui.DescribeError(ex)
            Finally
                lblSourceStatus.Text = String.Empty
                SetBusy(False)
            End Try
            If failure Is Nothing Then Return True
            ShowError(failure)
            Return False
        End Function

        Private Sub FillImages(images As List(Of WimImageInfo))
            ' Create the window first: check boxes set without one raise ItemChecked while the page appears.
            Dim handle As IntPtr = lvImages.Handle
            lvImages.BeginUpdate()
            lvImages.Items.Clear()
            For Each image As WimImageInfo In images
                Dim item As New ListViewItem(New String() {
                    If(String.IsNullOrEmpty(image.Name), Loc.Format("Image.Label", image.Index), image.Name),
                    image.Architecture, image.Version, Ui.JoinList(image.Languages), Ui.FormatBytes(image.TotalBytes)})
                item.Tag = image
                item.Checked = True
                lvImages.Items.Add(item)
            Next
            lvImages.EndUpdate()
            m_describedImage = Nothing
            UpdateSelection()
        End Sub

        Private Function CheckedImages() As List(Of WimImageInfo)
            Return lvImages.Items.Cast(Of ListViewItem)().Where(Function(i As ListViewItem) i.Checked).Select(Function(i As ListViewItem) DirectCast(i.Tag, WimImageInfo)).ToList()
        End Function

        Private Sub lvImages_ItemChecked(sender As Object, e As ItemCheckedEventArgs) Handles lvImages.ItemChecked
            UpdateSelection()
        End Sub

        Private Sub UpdateSelection()
            Dim picked As Integer = lvImages.Items.Cast(Of ListViewItem)().Where(Function(i As ListViewItem) i IsNot Nothing AndAlso i.Checked).Count()
            lblSelection.Text = Loc.Format("Selected.Label", picked, lvImages.Items.Count)
        End Sub

        Private Sub btnSelectAll_Click(sender As Object, e As EventArgs) Handles btnSelectAll.Click
            CheckAll(True)
        End Sub

        Private Sub btnSelectNone_Click(sender As Object, e As EventArgs) Handles btnSelectNone.Click
            CheckAll(False)
        End Sub

        Private Sub CheckAll(isChecked As Boolean)
            For Each item As ListViewItem In lvImages.Items
                item.Checked = isChecked
            Next
        End Sub

#End Region

#Region "Settings"

        ''' <summary>A single image can be renamed, starting from its own name. Several keep the names in the file.</summary>
        Private Sub PrepareSettings()
            Dim picked As List(Of WimImageInfo) = CheckedImages()
            Dim onlyImage As WimImageInfo = If(picked.Count = 1, picked(0), Nothing)
            Dim isSingle As Boolean = onlyImage IsNot Nothing
            For Each field As Control In New Control() {lblImageName, txtImageName, lblDescription, txtDescription}
                field.Enabled = isSingle
            Next
            lblImageName.Text = If(isSingle, Loc("lblImageName.Text"), Loc("ImageNameOnlySingleImage.Message"))
            lblDescription.Text = If(isSingle, Loc("lblDescription.Text"), Loc("DescriptionOnlySingleImage.Message"))
            If onlyImage IsNot m_describedImage OrElse Not isSingle Then
                txtImageName.Text = If(isSingle, onlyImage.Name, String.Empty)
                txtDescription.Text = If(isSingle, onlyImage.Description, String.Empty)
            End If
            m_describedImage = onlyImage
        End Sub

        ''' <summary>Content of the image unattend file that was selected, Nothing without one.</summary>
        Private m_unattendXml As String

        Private Sub btnSelectFile_Click(sender As Object, e As EventArgs) Handles btnSelectFile.Click
            Using picker As New OpenFileDialog With {.Title = Loc("PrepareUnattendedAnswerFileImage.Message"), .Filter = Loc("UnattendFilesXmlXmlAll.Message")}
                If picker.ShowDialog(Me) = DialogResult.OK Then LoadUnattend(picker.FileName)
            End Using
        End Sub

        Private Sub btnRemoveFile_Click(sender As Object, e As EventArgs) Handles btnRemoveFile.Click
            SetUnattend(Nothing, String.Empty)
            btnSelectFile.Select()
        End Sub

        ''' <summary>Takes the unattend from a file that was chosen or dropped. One that is not XML is refused, and the previous one stays.</summary>
        Private Sub LoadUnattend(fileName As String)
            Try
                Dim xml As String = IO.File.ReadAllText(fileName).Trim()
                Dim document As New XmlDocument() With {.XmlResolver = Nothing}
                Using reader As XmlReader = XmlReader.Create(New IO.StringReader(xml), New XmlReaderSettings() With {.DtdProcessing = DtdProcessing.Prohibit})
                    document.Load(reader)
                End Using
                SetUnattend(xml, fileName)
            Catch ex As XmlException
                ShowError(Loc.Format("UnattendNotValidXML.Message", ex.Message))
            Catch ex As Exception When TypeOf ex Is IO.IOException OrElse TypeOf ex Is UnauthorizedAccessException
                ShowError(ex.Message)
            End Try
        End Sub

        Private Sub SetUnattend(xml As String, fileName As String)
            m_unattendXml = xml
            txtUnattendFile.Text = fileName
            btnRemoveFile.Enabled = xml IsNot Nothing
            ShowError(Nothing)
        End Sub

        Private Function CheckSettings() As Boolean
            Dim fileName As String = txtFileName.Text.Trim()
            If fileName.IndexOfAny(IO.Path.GetInvalidFileNameChars()) >= 0 Then Return Refuse(Loc("FileNameCannotContain.Message"), txtFileName)
            Dim priority As Integer
            If txtPriority.Text.Trim().Length > 0 AndAlso Not Integer.TryParse(txtPriority.Text.Trim(), Globalization.NumberStyles.Integer, Globalization.CultureInfo.CurrentCulture, priority) Then
                Return Refuse(Loc("PriorityMustWholeNumber.Message"), txtPriority)
            End If
            Return True
        End Function

        ''' <summary>The trimmed text, Nothing when empty.</summary>
        Private Shared Function TextOrNull(input As Control) As String
            Dim text As String = input.Text.Trim()
            Return If(text.Length = 0, Nothing, text)
        End Function

#End Region

#Region "Review, add and follow"

        Private Function DescribeImages() As String
            Dim picked As List(Of WimImageInfo) = CheckedImages()
            Dim text As New StringBuilder()
            text.Append(Loc.Format("ImageGroup2.Label", TargetGroup, If(rbNewGroup.Checked AndAlso Not IsCreatedGroup(TargetGroup), Loc("New.Label"), ""))).AppendLine()
            text.Append(Loc.Format("Source.Label", srcSource.LocalFile)).AppendLine()
            text.AppendLine()
            text.AppendLine(If(picked.Count = 1, Loc("Image2.Label"), Loc.Format("Images.Label", picked.Count)))
            For Each image As WimImageInfo In picked
                Dim name As String = If(picked.Count = 1, If(TextOrNull(txtImageName), image.Name), image.Name)
                text.AppendFormat("    {0} ({1}, {2}, {3})", If(String.IsNullOrEmpty(name), Loc.Format("Image.Label", image.Index), name), image.Architecture, image.Version, Ui.FormatBytes(image.TotalBytes)).AppendLine()
            Next
            text.AppendLine()
            If TextOrNull(txtDescription) IsNot Nothing Then text.AppendLine(Loc.Format("Description.Label", TextOrNull(txtDescription)))
            If TextOrNull(txtFileName) IsNot Nothing Then text.AppendLine(Loc.Format("FileName.Label", TextOrNull(txtFileName)))
            If TextOrNull(txtPriority) IsNot Nothing Then text.AppendLine(Loc.Format("Priority.Label", TextOrNull(txtPriority)))
            text.AppendLine(Loc.Format("OfferedComputersRightAway.Label", If(chkEnabled.Checked, Loc("Yes.Label"), Loc("No.Label"))))
            text.AppendLine(Loc.Format("ImageUnattend.Label", If(m_unattendXml Is Nothing, Loc("None.Label"), Loc("Yes.Label"))))
            Return text.ToString()
        End Function

        ''' <summary>Creates the group when asked to, then queues the job.</summary>
        Private Async Function QueueAsync() As Task(Of Boolean)
            Dim priority As JToken = JValue.CreateNull()
            If TextOrNull(txtPriority) IsNot Nothing Then priority = New JValue(Integer.Parse(txtPriority.Text.Trim(), Globalization.NumberStyles.Integer, Globalization.CultureInfo.CurrentCulture))
            Dim body As New JObject From {
                {"fileName", TextOrNull(txtFileName)},
                {"name", TextOrNull(txtImageName)},
                {"description", TextOrNull(txtDescription)},
                {"priority", priority},
                {"enabled", chkEnabled.Checked},
                {"unattendXml", m_unattendXml},
                {"indexes", New JArray(CheckedImages().Select(Function(i As WimImageInfo) i.Index).ToArray())}}

            Dim group As String = TargetGroup
            Dim failure As String = Nothing
            SetBusy(True)
            Try
                If rbNewGroup.Checked AndAlso Not IsCreatedGroup(group) Then
                    Await m_api.CreateImageGroupAsync(New JObject From {{"name", group}, {"description", TextOrNull(txtGroupDescription)}})
                    m_createdGroup = group
                End If
                m_job = Await m_api.AddImagesAsync(group, body, m_source.UploadId)
                ' From here on the job owns the uploaded file, and deletes it when it ends.
                m_uploads.Remove(m_source.UploadId)
            Catch ex As Exception
                failure = Ui.DescribeError(ex)
            Finally
                SetBusy(False)
            End Try
            If failure Is Nothing Then Return True
            ShowError(failure)
            Return False
        End Function

        ''' <summary>Asks for the job every second until it ends or the wizard closes.</summary>
        Private Async Function FollowJobAsync() As Task
            ShowJob()
            Do While Not m_closed AndAlso Not m_job.IsFinished
                Await Task.Delay(1000)
                If m_closed Then Exit Do
                Dim failure As String = Nothing
                Try
                    Dim latest As Job = Await m_api.GetJobAsync(m_job.Id)
                    If latest IsNot Nothing Then m_job = latest
                Catch ex As Exception
                    failure = Ui.DescribeError(ex)
                End Try
                If m_closed Then Exit Do
                ShowJob()
                ShowError(failure)
            Loop
            If m_closed Then Return

            If m_job.Status = "Succeeded" Then
                lblDone.ForeColor = Ui.Foreground
                lblDone.Text = Loc.Format("ImagesWereAdded.Message", TargetGroup, If(chkEnabled.Checked, Loc("ComputersBootNetworkCanInstall.Message"), Loc("TheyAreDisabledEnableThem.Message")))
            Else
                lblDone.ForeColor = Ui.Bad
                lblDone.Text = Loc.Format("ServerStoppedAddingImages.Message", If(String.IsNullOrEmpty(m_job.Error), Loc("ServerGaveNoReason.Message"), m_job.Error))
            End If
            ShowPage(WizardPage.Done)
        End Function

        Private Sub ShowJob()
            lblStage.Text = String.Format("{0}{1}{2} ({3})", m_job.Description, Environment.NewLine, Ui.DescribeValue("JobStatus", m_job.Status), Ui.DescribeJobProgress(m_job))
            barProgress.Value = Math.Max(0, Math.Min(100, m_job.Progress))
        End Sub

#End Region

        ''' <summary>Shows the texts of the designer in the language of the program (see the [ImageAddWizard] section of the language files).</summary>
        Private Sub LocalizeControls()
            Text = Loc("Form.Text")
            lblDoneNext.Text = Loc("lblDoneNext.Text")
            lblDoneTitle.Text = Loc("lblDoneTitle.Text")
            lblRunNote.Text = Loc("lblRunNote.Text")
            lblReview.Text = Loc("lblReview.Text")
            btnSelectFile.Text = Loc("btnSelectFile.Text")
            btnRemoveFile.Text = Loc("btnRemoveFile.Text")
            lblUnattend.Text = Loc("lblUnattend.Text")
            lblImageName.Text = Loc("lblImageName.Text")
            lblDescription.Text = Loc("lblDescription.Text")
            lblFileName.Text = Loc("lblFileName.Text")
            lblPriority.Text = Loc("lblPriority.Text")
            chkEnabled.Text = Loc("chkEnabled.Text")
            colName.Text = Loc("colName.Text")
            colArchitecture.Text = Loc("colArchitecture.Text")
            colVersion.Text = Loc("colVersion.Text")
            colLanguages.Text = Loc("colLanguages.Text")
            colSize.Text = Loc("colSize.Text")
            btnSelectAll.Text = Loc("btnSelectAll.Text")
            btnSelectNone.Text = Loc("btnSelectNone.Text")
            lblImagesIntro.Text = Loc("lblImagesIntro.Text")
            srcSource.FileFilter = Loc("srcSource.FileFilter")
            srcSource.LocalCaption = Loc("srcSource.LocalCaption")
            srcSource.ServerCaption = Loc("srcSource.ServerCaption")
            lblSourceIntro.Text = Loc("lblSourceIntro.Text")
            lblGroupName.Text = Loc("lblGroupName.Text")
            lblGroupDescription.Text = Loc("lblGroupDescription.Text")
            rbNewGroup.Text = Loc("rbNewGroup.Text")
            rbExistingGroup.Text = Loc("rbExistingGroup.Text")
            lblGroupIntro.Text = Loc("lblGroupIntro.Text")
            lblWelcomeNext.Text = Loc("lblWelcomeNext.Text")
            lblWelcomeTitle.Text = Loc("lblWelcomeTitle.Text")
            btnCancel.Text = Loc("btnCancel.Text")
            btnNext.Text = Loc("btnNext.Text")
            btnBack.Text = Loc("btnBack.Text")
        End Sub

    End Class

End Namespace
