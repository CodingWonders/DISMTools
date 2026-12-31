Imports System.Text
Imports Newtonsoft.Json.Linq
Imports SdsManager.Api.Models
Imports SdsManager.Controls
Imports SdsManager.Pages
Imports SdsManager.Services

Namespace Dialogs

    ''' <summary>
    ''' Wizard that adds driver packages (WDS "Add Driver Package"): where the drivers are, the
    ''' driver groups that get them and their settings. It queues the import and follows it; closing
    ''' the wizard leaves the import running on the server. DialogResult is OK when the server was
    ''' changed (a group created or an import queued), however the wizard is closed.
    ''' </summary>
    Public Class DriverAddWizard

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("DriverAddWizard")

        Private Enum WizardPage
            Welcome
            Source
            Groups
            Settings
            Review
            Run
            Done
        End Enum

        Private Shared ReadOnly Property PageTitles As String()
            Get
                Return {
            "", Loc("DriverLocation.Label"), Loc("DriverGroups.Label"), Loc("DriverSettings.Label"), Loc("ReadyAddDrivers.Label"), Loc("AddingDrivers.Label"), ""}
            End Get
        End Property

        Private Shared ReadOnly Property PageSubtitles As String()
            Get
                Return {
            "",
            Loc("ChooseWhereDriversAre.Message"),
            Loc("ChooseWhichDriverGroupsGive.Message"),
            Loc("ChooseWhichDriversAddWhether.Message"),
            Loc("ReviewYourChoices.Message"),
            Loc("ServerAddingDriversDriverStore.Message"),
            ""}
            End Get
        End Property

        Private ReadOnly m_api As SdsApi
        Private ReadOnly m_uploads As New HashSet(Of String)(StringComparer.Ordinal)
        Private m_page As WizardPage
        Private m_busy As Boolean
        Private m_closed As Boolean
        Private m_groups As List(Of DriverGroupDto)
        Private m_createdGroup As String
        Private m_source As SourceChoice
        Private m_job As Job

        ''' <summary>For the designer.</summary>
        Public Sub New()
            InitializeComponent()
            LocalizeControls()
            ThemeHelper.ApplyColors(Me)
            Ui.SetPlaceholder(txtServerPath, "D:\drivers\nic")
        End Sub

        ''' <param name="localFile">The ZIP file to start with, or Nothing.</param>
        Public Sub New(api As SdsApi, Optional localFile As String = Nothing)
            Me.New()
            m_api = api
            srcSource.Api = api
            srcSource.LocalFile = localFile
            UpdateSourceFields()
            UpdateGroupFields()
            UpdateArchitectureFields()
            ShowPage(WizardPage.Welcome)
        End Sub

        ''' <summary>The import as last seen, Nothing until it is queued. It may still be running.</summary>
        Public ReadOnly Property Job As Job
            Get
                Return m_job
            End Get
        End Property

        ''' <summary>The driver group the wizard created, or Nothing.</summary>
        Public ReadOnly Property CreatedGroup As String
            Get
                Return m_createdGroup
            End Get
        End Property

#Region "Navigation"

        Private Sub ShowPage(page As WizardPage)
            m_page = page
            ShowError(Nothing)
            Dim exterior As Boolean = page = WizardPage.Welcome OrElse page = WizardPage.Done
            Dim pages As Control() = {pageWelcome, pageSource, pageGroups, pageSettings, pageReview, pageRun, pageDone}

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
                Case WizardPage.Source : FocusSource()
                Case WizardPage.Groups : FocusGroups()
                Case WizardPage.Settings : If rbAllArchitectures.Checked Then rbAllArchitectures.Select() Else rbSomeArchitectures.Select()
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
                    ShowPage(WizardPage.Source)
                Case WizardPage.Source
                    If CheckSource() AndAlso Await ReadSourceAsync() Then ShowPage(WizardPage.Groups)
                Case WizardPage.Groups
                    If CheckGroups() Then ShowPage(WizardPage.Settings)
                Case WizardPage.Settings
                    If rbSomeArchitectures.Checked AndAlso CheckedArchitectures().Count = 0 Then
                        Refuse(Loc("SelectLeastOneArchitecture.Message"), chkAmd64)
                    Else
                        txtSummary.Text = DescribeImport()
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

#Region "Driver location"

        Private Sub rbLocalSource_CheckedChanged(sender As Object, e As EventArgs) Handles rbLocalSource.CheckedChanged
            UpdateSourceFields()
        End Sub

        Private Sub UpdateSourceFields()
            srcSource.Enabled = rbLocalSource.Checked
            pnlServerSource.Enabled = Not rbLocalSource.Checked
        End Sub

        Private Sub FocusSource()
            If rbLocalSource.Checked Then srcSource.Select() Else txtServerPath.Select()
        End Sub

        ''' <summary>The path on the server, without the quotes that "Copy as path" adds.</summary>
        Private ReadOnly Property ServerPath As String
            Get
                Return txtServerPath.Text.Trim().Trim(""""c).Trim()
            End Get
        End Property

        Private Function CheckSource() As Boolean
            If Not rbLocalSource.Checked Then
                If ServerPath.Length = 0 Then Return Refuse(Loc("EnterPathDriversServer.Message"), txtServerPath)
                Return True
            End If
            If srcSource.LocalFile.Length = 0 Then Return Refuse(Loc("ChooseZIPFileContainsDrivers.Message"), srcSource)
            If Not srcSource.LocalFile.EndsWith(".zip", StringComparison.OrdinalIgnoreCase) Then
                Return Refuse(Loc("OnlyZIPFileCanSent.Message"), srcSource)
            End If
            Return True
        End Function

        ''' <summary>Uploads the file when needed, then reads the driver groups for the next page.</summary>
        Private Async Function ReadSourceAsync() As Task(Of Boolean)
            Dim failure As String = Nothing
            SetBusy(True)
            Try
                If rbLocalSource.Checked Then
                    m_source = Await srcSource.ResolveAsync()
                    m_uploads.Add(m_source.UploadId)
                Else
                    m_source = New SourceChoice With {.SourcePath = ServerPath}
                End If
                lblSourceStatus.Text = Loc("ReadingDriverGroups.Message")
                FillGroups(Await m_api.GetDriverGroupsAsync())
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

#End Region

#Region "Driver groups"

        ''' <summary>Lists the groups, keeping the ones already checked. Without groups, creating one is suggested.</summary>
        Private Sub FillGroups(groups As List(Of DriverGroupDto))
            Dim isFirst As Boolean = m_groups Is Nothing
            Dim picked As List(Of String) = CheckedGroups()
            m_groups = groups
            lstGroups.Items.Clear()
            For Each g As DriverGroupDto In groups
                lstGroups.AddEntry(g.Name, If(g.Enabled, g.Name, Loc.Format("Disabled.Label", g.Name)), picked.Contains(g.Name))
            Next
            rbExistingGroups.Enabled = groups.Count > 0
            If groups.Count = 0 AndAlso (isFirst OrElse rbExistingGroups.Checked) Then rbNewGroup.Checked = True
            UpdateGroupFields()
        End Sub

        Private Function CheckedGroups() As List(Of String)
            Return lstGroups.CheckedValues().Select(Function(v As Object) Convert.ToString(v)).ToList()
        End Function

        Private Sub GroupChoice_CheckedChanged(sender As Object, e As EventArgs) Handles rbExistingGroups.CheckedChanged, rbNewGroup.CheckedChanged, rbNoGroup.CheckedChanged
            UpdateGroupFields()
        End Sub

        Private Sub UpdateGroupFields()
            lstGroups.Enabled = rbExistingGroups.Checked
            pnlNewGroup.Enabled = rbNewGroup.Checked
        End Sub

        Private Sub FocusGroups()
            If rbExistingGroups.Checked Then
                lstGroups.Select()
            ElseIf rbNewGroup.Checked Then
                txtGroupName.Select()
            Else
                rbNoGroup.Select()
            End If
        End Sub

        Private Function CheckGroups() As Boolean
            If rbNoGroup.Checked Then Return True
            If rbExistingGroups.Checked Then
                If CheckedGroups().Count = 0 Then Return Refuse(Loc("SelectLeastOneDriverGroup.Message"), lstGroups)
                Return True
            End If
            Dim name As String = txtGroupName.Text.Trim()
            If name.Length = 0 Then Return Refuse(Loc("EnterNameGroup.Message"), txtGroupName)
            If Not IsCreatedGroup(name) AndAlso m_groups.Any(Function(g As DriverGroupDto) String.Equals(g.Name, name, StringComparison.OrdinalIgnoreCase)) Then
                Return Refuse(Loc.Format("GroupAlreadyExistsSelectList.Message", name), txtGroupName)
            End If
            Return True
        End Function

        ''' <summary>True when this wizard already created the group, in an attempt that failed afterwards.</summary>
        Private Function IsCreatedGroup(name As String) As Boolean
            Return m_createdGroup IsNot Nothing AndAlso String.Equals(m_createdGroup, name, StringComparison.OrdinalIgnoreCase)
        End Function

        ''' <summary>The names of the groups that get the drivers, empty for none.</summary>
        Private Function TargetGroups() As List(Of String)
            If rbExistingGroups.Checked Then Return CheckedGroups()
            If Not rbNewGroup.Checked Then Return New List(Of String)()
            Dim name As String = txtGroupName.Text.Trim()
            ' The server compares the names exactly.
            Return New List(Of String)({If(IsCreatedGroup(name), m_createdGroup, name)})
        End Function

#End Region

#Region "Settings"

        Private Sub rbAllArchitectures_CheckedChanged(sender As Object, e As EventArgs) Handles rbAllArchitectures.CheckedChanged
            UpdateArchitectureFields()
        End Sub

        Private Sub UpdateArchitectureFields()
            pnlArchitectures.Enabled = Not rbAllArchitectures.Checked
        End Sub

        Private Function CheckedArchitectures() As List(Of String)
            Dim names As New List(Of String)()
            If chkAmd64.Checked Then names.Add("amd64")
            If chkArm64.Checked Then names.Add("arm64")
            If chkX86.Checked Then names.Add("x86")
            Return names
        End Function

        ''' <summary>The trimmed text, Nothing when empty.</summary>
        Private Shared Function TextOrNull(input As Control) As String
            Dim text As String = input.Text.Trim()
            Return If(text.Length = 0, Nothing, text)
        End Function

#End Region

#Region "Review, add and follow"

        Private Function DescribeImport() As String
            Dim groups As List(Of String) = TargetGroups()
            Dim text As New StringBuilder()
            text.AppendLine(If(rbLocalSource.Checked, Loc.Format("FileComputer.Label", srcSource.LocalFile), Loc.Format("PathServer.Label", ServerPath)))
            text.AppendLine()
            If groups.Count = 0 Then
                text.AppendLine(Loc("DriverGroupsNoneComputersDo.Message"))
            ElseIf rbNewGroup.Checked Then
                text.Append(Loc.Format("DriverGroup.Label", groups(0), If(IsCreatedGroup(groups(0)), "", Loc("New.Label")))).AppendLine()
                If TextOrNull(txtGroupDescription) IsNot Nothing Then text.AppendLine(Loc.Format("Description.Label", TextOrNull(txtGroupDescription)))
            Else
                text.AppendLine(If(groups.Count = 1, Loc("DriverGroup2.Label"), Loc("DriverGroups2.Label")))
                For Each name As String In groups
                    text.AppendLine("    " & name)
                Next
            End If
            text.AppendLine()
            text.AppendLine(Loc.Format("Architectures.Label", If(rbAllArchitectures.Checked, Loc("AllDriversSupport.Label"), String.Join(", ", CheckedArchitectures()))))
            text.AppendLine(Loc.Format("Enabled.Label", If(chkEnabled.Checked, Loc("Yes.Label"), Loc("No.Label"))))
            Return text.ToString()
        End Function

        ''' <summary>Creates the group when asked to, then queues the import.</summary>
        Private Async Function QueueAsync() As Task(Of Boolean)
            Dim groups As List(Of String) = TargetGroups()
            Dim architectures As JToken = JValue.CreateNull()
            If Not rbAllArchitectures.Checked Then architectures = New JArray(CheckedArchitectures().ToArray())
            Dim body As New JObject From {
                {"sourcePath", m_source.SourcePath},
                {"architectures", architectures},
                {"driverGroups", New JArray(groups.ToArray())},
                {"enabled", chkEnabled.Checked}}

            Dim failure As String = Nothing
            SetBusy(True)
            Try
                If rbNewGroup.Checked AndAlso Not IsCreatedGroup(groups(0)) Then
                    ' Without filters it applies to every computer, which then gets the drivers that match its hardware.
                    Await m_api.CreateDriverGroupAsync(New DriverGroupRequest With {
                        .Name = groups(0), .Description = TextOrNull(txtGroupDescription), .Enabled = True,
                        .Applicability = "Matching", .Filters = New List(Of DriverFilterDto)()})
                    m_createdGroup = groups(0)
                End If
                m_job = Await m_api.ImportDriversAsync(body, m_source.UploadId)
                ' From here on the job owns the uploaded file, and deletes it when it ends.
                If m_source.UploadId IsNot Nothing Then m_uploads.Remove(m_source.UploadId)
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

            ShowResult()
            ShowPage(WizardPage.Done)
        End Function

        Private Sub ShowJob()
            Dim source As String = If(rbLocalSource.Checked, IO.Path.GetFileName(srcSource.LocalFile), ServerPath)
            lblStage.Text = Loc.Format("AddingDrivers2.Label", source, Environment.NewLine, If(String.IsNullOrEmpty(m_job.Stage), Ui.DescribeValue("JobStatus", m_job.Status), m_job.Stage), m_job.Progress)
            barProgress.Value = Math.Max(0, Math.Min(100, m_job.Progress))
        End Sub

        ''' <summary>Fills the last page. An import that ran to its end may still have added nothing.</summary>
        Private Sub ShowResult()
            lblDone.ForeColor = Ui.Foreground
            txtResult.Visible = False
            If m_job.Status <> "Succeeded" Then
                lblDone.ForeColor = Ui.Bad
                lblDone.Text = Loc.Format("ServerStoppedAddingDrivers.Message", If(String.IsNullOrEmpty(m_job.Error), Loc("ServerGaveNoReason.Message"), m_job.Error))
                Exit Sub
            End If

            Dim result As JObject = JobsPage.ParseResult(m_job)
            If result Is Nothing Then
                lblDone.Text = Loc("ServerFinishedAddingDrivers.Message")
                Exit Sub
            End If
            Dim imported As JArray = ResultList(result, "imported")
            Dim duplicates As JArray = ResultList(result, "duplicates")
            Dim skipped As JArray = ResultList(result, "skipped")
            txtResult.Text = DescribeResult(imported, duplicates, skipped)
            txtResult.Visible = txtResult.TextLength > 0

            If imported.Count = 0 AndAlso duplicates.Count = 0 Then
                lblDone.ForeColor = Ui.Bad
                lblDone.Text = If(skipped.Count = 0, Loc("NoDriversWereFoundLocation.Message"), Loc("NoDriversWereAddedList.Message"))
                Exit Sub
            End If
            Dim groups As List(Of String) = TargetGroups()
            Dim text As New StringBuilder()
            If imported.Count = 0 Then
                text.Append(Loc("ServerAlreadyHadTheseDriver.Message"))
            Else
                text.Append(If(imported.Count = 1, Loc("1DriverPackageWasAdded.Message"), Loc.Format("DriverPackagesWereAdded.Message", imported.Count)))
            End If
            If groups.Count > 0 Then
                text.Append(Loc.Format(If(imported.Count + duplicates.Count = 1, "ItIsIn.Message", "TheyAre.Message"), String.Join(", ", groups)))
            Else
                text.Append(Loc("GiveNewPackagesComputersAdd.Message"))
            End If
            If Not chkEnabled.Checked AndAlso imported.Count > 0 Then text.Append(Loc("NewPackagesAreDisabledEnable.Message"))
            If skipped.Count > 0 Then text.Append(Loc("SomeFilesWereSkippedList.Message"))
            lblDone.Text = text.ToString()
        End Sub

        Private Shared Function ResultList(result As JObject, name As String) As JArray
            Return If(TryCast(result(name), JArray), New JArray())
        End Function

        Private Function DescribeResult(imported As JArray, duplicates As JArray, skipped As JArray) As String
            Dim text As New StringBuilder()
            AppendPackages(text, Loc("Added.Label"), imported)
            AppendPackages(text, Loc("AlreadyServer.Label"), duplicates)
            If skipped.Count > 0 Then
                text.Append(Loc.Format("Skipped.Label", skipped.Count)).AppendLine()
                For Each s As JToken In skipped
                    Dim inf As String = Convert.ToString(s("inf"))
                    ' The path of an uploaded file is a temporary folder of the server.
                    If rbLocalSource.Checked Then inf = inf.Substring(inf.LastIndexOf("\"c) + 1)
                    text.AppendFormat("    {0}: {1}", inf, Convert.ToString(s("reason"))).AppendLine()
                Next
            End If
            Return text.ToString().TrimEnd()
        End Function

        Private Shared Sub AppendPackages(text As StringBuilder, caption As String, packages As JArray)
            If packages.Count = 0 Then Exit Sub
            text.AppendFormat("{0} ({1}):", caption, packages.Count).AppendLine()
            For Each p As JToken In packages
                text.AppendFormat("    {0} ({1}, {2})", Convert.ToString(p("displayName")), Convert.ToString(p("className")), Convert.ToString(p("architecture"))).AppendLine()
            Next
            text.AppendLine()
        End Sub

#End Region

        ''' <summary>Shows the texts of the designer in the language of the program (see the [DriverAddWizard] section of the language files).</summary>
        Private Sub LocalizeControls()
            Text = Loc("Form.Text")
            lblDoneNext.Text = Loc("lblDoneNext.Text")
            lblDoneTitle.Text = Loc("lblDoneTitle.Text")
            lblRunNote.Text = Loc("lblRunNote.Text")
            lblReview.Text = Loc("lblReview.Text")
            lblEnabledNote.Text = Loc("lblEnabledNote.Text")
            chkEnabled.Text = Loc("chkEnabled.Text")
            lblEnabled.Text = Loc("lblEnabled.Text")
            chkAmd64.Text = Loc("chkAmd64.Text")
            chkArm64.Text = Loc("chkArm64.Text")
            chkX86.Text = Loc("chkX86.Text")
            rbSomeArchitectures.Text = Loc("rbSomeArchitectures.Text")
            rbAllArchitectures.Text = Loc("rbAllArchitectures.Text")
            lblSettingsIntro.Text = Loc("lblSettingsIntro.Text")
            lblNoGroupNote.Text = Loc("lblNoGroupNote.Text")
            rbNoGroup.Text = Loc("rbNoGroup.Text")
            lblGroupName.Text = Loc("lblGroupName.Text")
            lblGroupDescription.Text = Loc("lblGroupDescription.Text")
            rbNewGroup.Text = Loc("rbNewGroup.Text")
            rbExistingGroups.Text = Loc("rbExistingGroups.Text")
            lblGroupsIntro.Text = Loc("lblGroupsIntro.Text")
            lblServerPath.Text = Loc("lblServerPath.Text")
            rbServerSource.Text = Loc("rbServerSource.Text")
            srcSource.FileFilter = Loc("srcSource.FileFilter")
            srcSource.LocalCaption = Loc("srcSource.LocalCaption")
            srcSource.ServerCaption = Loc("srcSource.ServerCaption")
            rbLocalSource.Text = Loc("rbLocalSource.Text")
            lblSourceIntro.Text = Loc("lblSourceIntro.Text")
            lblWelcomeNext.Text = Loc("lblWelcomeNext.Text")
            lblWelcome.Text = Loc("lblWelcome.Text")
            lblWelcomeTitle.Text = Loc("lblWelcomeTitle.Text")
            btnCancel.Text = Loc("btnCancel.Text")
            btnNext.Text = Loc("btnNext.Text")
            btnBack.Text = Loc("btnBack.Text")
        End Sub

    End Class

End Namespace
