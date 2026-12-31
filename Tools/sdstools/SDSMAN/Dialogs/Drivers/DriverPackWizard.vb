Imports System.IO
Imports System.Text
Imports System.Threading
Imports Newtonsoft.Json.Linq
Imports SdsManager.Api.Models
Imports SdsManager.Controls
Imports SdsManager.Pages
Imports SdsManager.Services

Namespace Dialogs

    ''' <summary>
    ''' Wizard that adds the drivers of a driver pack: a file of the Driver Pack Creator of DISMTools, or a download from the
    ''' catalog of a computer manufacturer. Each computer model gets a driver group that only applies to it. The drivers are
    ''' sent from this computer; from then on the server adds them by itself and the wizard can be closed. DialogResult is
    ''' OK when the server was changed, however the wizard is closed.
    ''' </summary>
    Public Class DriverPackWizard

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("DriverPackWizard")

        Private Enum WizardPage
            Welcome
            Source
            Model
            Drivers
            Review
            Run
            Done
        End Enum

        Private ReadOnly m_api As SdsApi
        Private ReadOnly m_jobs As New List(Of Job)()
        Private ReadOnly m_createdGroups As New List(Of String)()
        Private ReadOnly m_usedGroups As New List(Of String)()
        Private WithEvents tmrSearch As New System.Windows.Forms.Timer() With {.Interval = 250}
        Private m_page As WizardPage
        Private m_busy As Boolean
        Private m_closed As Boolean
        Private m_catalog As List(Of CatalogPack)
        Private m_content As DriverPackContent
        Private m_contentKey As String
        Private m_groups As List(Of DriverGroupDto)
        Private m_sending As CancellationTokenSource
        Private m_failure As String

        ''' <summary>For the designer.</summary>
        Public Sub New()
            InitializeComponent()
            LocalizeControls()
            ThemeHelper.ApplyColors(Me)
            cboMaker.Items.AddRange({ComputerMaker.Dell.ToString(), ComputerMaker.HP.ToString(), ComputerMaker.Lenovo.ToString()})
            cboMaker.SelectedIndex = 0
        End Sub

        ''' <param name="localFile">The driver pack to start with, or Nothing.</param>
        Public Sub New(api As SdsApi, Optional localFile As String = Nothing)
            Me.New()
            m_api = api
            txtFile.Text = localFile
            Ui.SetPlaceholder(txtFile, Loc("BrowseDropFileHere.Message"))
            Ui.SetPlaceholder(txtSearch, Loc("SearchModel.Message"))
            Dim target As New FileDropTarget(pageSource, {DriverPackFiles.PackExtension},
                Sub(file As String, location As Point)
                    rbFile.Checked = True
                    txtFile.Text = file
                End Sub)
            UpdateSourceFields()
            ShowPage(WizardPage.Welcome)
        End Sub

        ''' <summary>The imports as last seen, empty until one is queued. They may still be running.</summary>
        Public ReadOnly Property Jobs As List(Of Job)
            Get
                Return m_jobs
            End Get
        End Property

        ''' <summary>True when the wizard created a driver group.</summary>
        Public ReadOnly Property GroupsCreated As Boolean
            Get
                Return m_createdGroups.Count > 0
            End Get
        End Property

#Region "Navigation"

        Private Sub ShowPage(page As WizardPage)
            m_page = page
            ShowError(Nothing)
            Dim exterior As Boolean = page = WizardPage.Welcome OrElse page = WizardPage.Done
            Dim pages As Control() = {pageWelcome, pageSource, pageModel, pageDrivers, pageReview, pageRun, pageDone}
            Dim titles As String() = {"", Loc("PackSource.Label"), Loc("ComputerModel.Label"), Loc("Drivers.Label"), Loc("ReadyAddDrivers.Label"), Loc("AddingDrivers.Label"), ""}
            Dim subtitles As String() = {"", Loc("ChooseWherePackIs.Message"), Loc("ChooseModelPack.Message"), Loc("ChooseDriversAdd.Message"), Loc("ReviewYourChoices.Message"), Loc("DriversAreAdded.Message"), ""}

            SuspendLayout()
            For Each panel As Control In pages
                panel.Visible = False
            Next
            wmkSide.Visible = exterior
            hdrPage.Visible = Not exterior
            sepHeader.Visible = Not exterior
            pnlPages.BackColor = If(exterior, Ui.Window, Ui.FormBack)
            hdrPage.Title = titles(page)
            hdrPage.Subtitle = subtitles(page)
            pages(page).Visible = True
            ResumeLayout(True)

            UpdateButtons()
            Select Case page
                Case WizardPage.Source : If rbFile.Checked Then txtFile.Select() Else cboMaker.Select()
                Case WizardPage.Model : txtSearch.Select()
                Case WizardPage.Drivers : lvItems.Select()
                Case Else : btnNext.Select()
            End Select
        End Sub

        Private Sub UpdateButtons()
            Dim sending As Boolean = m_sending IsNot Nothing
            btnBack.Enabled = Not m_busy AndAlso m_page > WizardPage.Welcome AndAlso m_page < WizardPage.Run
            btnNext.Enabled = Not m_busy AndAlso m_page <> WizardPage.Run
            btnCancel.Enabled = sending OrElse (Not m_busy AndAlso m_page <> WizardPage.Done)
            btnCancel.Text = If(m_page = WizardPage.Run AndAlso Not sending, Loc("Close.Label"), Loc("btnCancel.Text"))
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
                    If rbFile.Checked Then
                        If CheckFile() AndAlso Await RunStepAsync(AddressOf OpenFileAsync) Then ShowPage(WizardPage.Drivers)
                    ElseIf Await RunStepAsync(AddressOf LoadCatalogAsync) Then
                        ShowPage(WizardPage.Model)
                    End If
                Case WizardPage.Model
                    If SelectedPack Is Nothing Then
                        ShowError(Loc("SelectModel.Message"))
                        lvModels.Select()
                    ElseIf Await RunStepAsync(AddressOf DownloadPackAsync) Then
                        ShowPage(WizardPage.Drivers)
                    End If
                Case WizardPage.Drivers
                    If CheckedItems().Count = 0 Then
                        ShowError(Loc("SelectLeastOneItem.Message"))
                        lvItems.Select()
                    ElseIf Await RunStepAsync(AddressOf ReadGroupsAsync) Then
                        txtSummary.Text = DescribeImport()
                        ShowPage(WizardPage.Review)
                    End If
                Case WizardPage.Review
                    ShowPage(WizardPage.Run)
                    Await SendAsync()
                Case WizardPage.Done
                    DialogResult = DialogResult.OK
            End Select
        End Sub

        Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
            If m_busy OrElse m_page <= WizardPage.Welcome OrElse m_page >= WizardPage.Run Then Exit Sub
            ' A file of the Driver Pack Creator has no model to choose.
            If m_page = WizardPage.Drivers AndAlso rbFile.Checked Then ShowPage(WizardPage.Source) Else ShowPage(CType(m_page - 1, WizardPage))
        End Sub

        Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
            If m_sending IsNot Nothing Then
                ' The last page tells what was added until then.
                e.Cancel = True
                m_sending.Cancel()
                btnCancel.Enabled = False
            ElseIf m_busy Then
                e.Cancel = True
            ElseIf m_jobs.Count > 0 OrElse m_createdGroups.Count > 0 Then
                DialogResult = DialogResult.OK
            End If
            MyBase.OnFormClosing(e)
        End Sub

        Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
            m_closed = True
            tmrSearch.Dispose()
            ForgetContent()
            MyBase.OnFormClosed(e)
        End Sub

        ''' <summary>Does what a page needs before the next one. False, with the reason on the page, when it fails.</summary>
        Private Async Function RunStepAsync(work As Func(Of Task)) As Task(Of Boolean)
            Dim failure As String = Nothing
            SetBusy(True)
            Try
                Await work()
            Catch ex As OperationCanceledException
                failure = Loc("Cancelled.Message")
            Catch ex As Exception
                failure = Describe(ex)
            Finally
                SetBusy(False)
            End Try
            ShowError(failure)
            Return failure Is Nothing
        End Function

        ''' <summary>The message of an error. A failed download has the reason in the exception inside.</summary>
        Private Shared Function Describe(ex As Exception) As String
            If TypeOf ex Is Net.Http.HttpRequestException Then Return Loc.Format("DownloadFailed.Message", ex.GetBaseException().Message)
            Return Ui.DescribeError(ex)
        End Function

        ''' <summary>Shows a message under the page; Nothing hides it.</summary>
        Private Sub ShowError(message As String)
            lblError.Text = message
            lblError.Visible = Not String.IsNullOrEmpty(message)
        End Sub

#End Region

#Region "Source and model"

        Private Sub rbFile_CheckedChanged(sender As Object, e As EventArgs) Handles rbFile.CheckedChanged
            UpdateSourceFields()
        End Sub

        Private Sub UpdateSourceFields()
            pnlFile.Enabled = rbFile.Checked
            pnlCatalog.Enabled = Not rbFile.Checked
        End Sub

        Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
            Using dialog As New OpenFileDialog With {.Filter = Loc("DriverPacks.Filter")}
                If dialog.ShowDialog(Me) = DialogResult.OK Then txtFile.Text = dialog.FileName
            End Using
        End Sub

        ''' <summary>The path of the pack, without the quotes that "Copy as path" adds.</summary>
        Private ReadOnly Property PackFile As String
            Get
                Return txtFile.Text.Trim().Trim(""""c).Trim()
            End Get
        End Property

        Private Function CheckFile() As Boolean
            If PackFile.Length > 0 AndAlso File.Exists(PackFile) Then Return True
            ShowError(If(PackFile.Length = 0, Loc("ChoosePackFile.Message"), Loc.Format("FileDoesNotExist.Message", PackFile)))
            txtFile.Select()
            Return False
        End Function

        Private Async Function OpenFileAsync() As Task
            Dim source As String = PackFile
            Dim info As New FileInfo(source)
            Dim key As String = info.FullName & "|" & info.LastWriteTimeUtc.Ticks & "|" & info.Length
            If key = m_contentKey Then Return
            ForgetContent()
            Dim folder As String = DriverPackFiles.CreateTemporaryFolder()
            Try
                Dim content As DriverPackContent = Await TransferProgressDialog.RunAsync(Me, Loc("Unpacking.Label"), Loc.Format("UnpackingFile.Message", info.Name),
                    Function(progress As IProgress(Of Integer), token As CancellationToken) Task.Run(
                        Function()
                            DriverPackFiles.Unpack(source, folder, Nothing, progress, token)
                            Return DriverPackContent.ReadPack(folder, info.Name)
                        End Function))
                UseContent(content, key, False)
            Finally
                If m_content Is Nothing Then DeleteInBackground(folder)
            End Try
        End Function

        Private ReadOnly Property Maker As ComputerMaker
            Get
                Return CType(cboMaker.SelectedIndex, ComputerMaker)
            End Get
        End Property

        Private Async Function LoadCatalogAsync() As Task
            Dim wanted As ComputerMaker = Maker
            Dim catalog As List(Of CatalogPack)
            If ModelCatalog.IsLoaded(wanted) Then
                catalog = Await ModelCatalog.LoadAsync(wanted, Nothing, CancellationToken.None)
            Else
                catalog = Await TransferProgressDialog.RunAsync(Me, Loc("Downloading.Label"), Loc.Format("DownloadingCatalog.Message", wanted),
                    Function(progress As IProgress(Of Integer), token As CancellationToken) ModelCatalog.LoadAsync(wanted, progress, token))
            End If
            lblModelNote.Text = If(wanted = ComputerMaker.Lenovo, Loc("LenovoNeedsRights.Message"), String.Empty)
            lblModelNote.Visible = lblModelNote.Text.Length > 0
            If catalog Is m_catalog Then Return
            m_catalog = catalog
            txtSearch.Clear()
            tmrSearch.Stop()
            FillModels()
        End Function

        Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
            ' Waits until the user stops typing: a catalog has thousands of packs.
            tmrSearch.Stop()
            tmrSearch.Start()
        End Sub

        Private Sub tmrSearch_Tick(sender As Object, e As EventArgs) Handles tmrSearch.Tick
            tmrSearch.Stop()
            FillModels()
        End Sub

        ''' <summary>Lists the packs that have all the words of the search in the model, the operating system or the ids.</summary>
        Private Sub FillModels()
            If m_catalog Is Nothing Then Exit Sub
            Dim words As String() = txtSearch.Text.Split(New Char() {" "c}, StringSplitOptions.RemoveEmptyEntries)
            Dim found As ListViewItem() = m_catalog.
                Where(Function(p As CatalogPack) words.All(Function(w As String) (p.Model & " " & p.OperatingSystem & " " & p.Ids).IndexOf(w, StringComparison.CurrentCultureIgnoreCase) >= 0)).
                Select(Function(p As CatalogPack) New ListViewItem({p.Model, p.OperatingSystem, If(p.Size > 0, Ui.FormatBytes(p.Size), String.Empty)}) With {.Tag = p}).ToArray()
            lvModels.BeginUpdate()
            lvModels.Items.Clear()
            lvModels.Items.AddRange(found)
            lvModels.EndUpdate()
        End Sub

        Private Sub lvModels_DoubleClick(sender As Object, e As EventArgs) Handles lvModels.DoubleClick
            If SelectedPack IsNot Nothing Then btnNext.PerformClick()
        End Sub

        Private ReadOnly Property SelectedPack As CatalogPack
            Get
                Return If(lvModels.SelectedItems.Count = 0, Nothing, TryCast(lvModels.SelectedItems(0).Tag, CatalogPack))
            End Get
        End Property

        Private Async Function DownloadPackAsync() As Task
            Dim pack As CatalogPack = SelectedPack
            Dim key As String = pack.Url & "|" & pack.Model
            If key = m_contentKey Then Return
            ForgetContent()
            Dim folder As String = DriverPackFiles.CreateTemporaryFolder()
            Try
                Dim archive As String = Path.Combine(folder, Path.GetFileName(New Uri(pack.Url).LocalPath))
                Dim files As String = Path.Combine(folder, "p")
                Dim size As String = If(pack.Size > 0, " (" & Ui.FormatBytes(pack.Size) & ")", String.Empty)
                Await TransferProgressDialog.RunAsync(Me, Loc("Downloading.Label"), Loc.Format("DownloadingPack.Message", pack.CreateTarget().GroupName, size),
                    Async Function(progress As IProgress(Of Integer), token As CancellationToken)
                        Await DriverPackFiles.DownloadAsync(pack.Url, archive, pack.Sha256, pack.Md5, progress, token)
                        Return True
                    End Function)
                Dim content As DriverPackContent = Await TransferProgressDialog.RunAsync(Me, Loc("Unpacking.Label"), Loc.Format("UnpackingFile.Message", Path.GetFileName(archive)),
                    Function(progress As IProgress(Of Integer), token As CancellationToken) Task.Run(
                        Function()
                            DriverPackFiles.Unpack(archive, files, pack.Maker, progress, token)
                            File.Delete(archive)
                            Return DriverPackContent.ReadFolder(files, pack)
                        End Function))
                UseContent(content, key, pack.Only32Bit)
            Finally
                If m_content Is Nothing Then DeleteInBackground(folder)
            End Try
        End Function

        ''' <summary>Lists what an unpacked driver pack has, with everything selected.</summary>
        Private Sub UseContent(content As DriverPackContent, key As String, only32Bit As Boolean)
            m_content = content
            m_contentKey = key
            chkX86.Checked = only32Bit
            Dim isPack As Boolean = rbFile.Checked
            lblDriversIntro.Text = If(isPack, Loc.Format("SelectComputers.Message", content.Name), Loc.Format("SelectCategories.Message", content.Items(0).Target.GroupName))
            colItem.Text = If(isPack, Loc("Computers.Label"), Loc("Category.Label"))
            lvItems.BeginUpdate()
            lvItems.Items.Clear()
            For Each item As DriverPackItem In content.Items
                lvItems.Items.Add(New ListViewItem({item.Name, item.InfFiles.Count.ToString()}) With {.Tag = item, .Checked = True})
            Next
            lvItems.EndUpdate()
        End Sub

        Private Sub ForgetContent()
            If m_content IsNot Nothing Then
                ' A downloaded pack is in a folder of the temporary folder, next to nothing else.
                Dim folder As String = m_content.Root
                If Path.GetFileName(folder) = "p" Then folder = Path.GetDirectoryName(folder)
                DeleteInBackground(folder)
            End If
            m_content = Nothing
            m_contentKey = Nothing
        End Sub

        ''' <summary>Deletes an unpacked driver pack, which has thousands of files, without making the user wait.</summary>
        Private Shared Sub DeleteInBackground(folder As String)
            Dim deleting As New Thread(Sub() DriverPackFiles.DeleteFolder(folder))
            ' Not a background thread, so that it ends its work when the program is closed.
            deleting.IsBackground = False
            deleting.Start()
        End Sub

#End Region

#Region "Drivers and review"

        Private Function CheckedItems() As List(Of DriverPackItem)
            Return lvItems.Items.Cast(Of ListViewItem)().Where(Function(i As ListViewItem) i.Checked).Select(Function(i As ListViewItem) DirectCast(i.Tag, DriverPackItem)).ToList()
        End Function

        Private Async Function ReadGroupsAsync() As Task
            m_groups = Await m_api.GetDriverGroupsAsync()
        End Function

        ''' <summary>The group of the server with this name, or Nothing.</summary>
        Private Function FindGroup(name As String) As String
            Return m_groups.Select(Function(g As DriverGroupDto) g.Name).FirstOrDefault(Function(n As String) n.Equals(name, StringComparison.OrdinalIgnoreCase))
        End Function

        Private Function DescribeImport() As String
            Dim items As List(Of DriverPackItem) = CheckedItems()
            Dim targets As List(Of DriverTarget) = items.Where(Function(i As DriverPackItem) i.Target IsNot Nothing).Select(Function(i As DriverPackItem) i.Target).Distinct().ToList()
            Dim text As New StringBuilder()
            text.AppendLine(If(rbFile.Checked, Loc.Format("PackFile.Label", PackFile), Loc.Format("PackOf.Label", items(0).Target.GroupName, SelectedPack.OperatingSystem)))
            text.AppendLine(Loc.Format("DriverCount.Label", DriverPackContent.CreateBatches(items).Sum(Function(b As DriverBatch) b.InfFiles.Count)))
            text.AppendLine(Loc.Format("Architectures.Label", If(chkX86.Checked, "x64, ARM64, x86", "x64, ARM64")))
            text.AppendLine(Loc.Format("Enabled.Label", If(chkEnabled.Checked, Loc("Yes.Label"), Loc("No.Label"))))
            text.AppendLine()
            If targets.Count > 0 Then
                text.AppendLine(Loc("DriverGroups.Label"))
                For Each target As DriverTarget In targets
                    text.AppendLine("    " & target.GroupName & If(FindGroup(target.GroupName) Is Nothing, Loc("New.Label"), String.Empty))
                Next
                text.AppendLine()
                ' The filters of the groups that the server has already are not changed.
                Dim created As List(Of DriverTarget) = targets.Where(Function(t As DriverTarget) FindGroup(t.GroupName) Is Nothing).ToList()
                If created.Count > 0 Then text.AppendLine(Loc("GroupsOnlyApply.Message"))
                If created.Any(Function(t As DriverTarget) Not t.HasModel) Then text.AppendLine(Loc("GroupsWithoutModel.Message"))
            End If
            If items.Any(Function(i As DriverPackItem) i.Target Is Nothing) Then text.AppendLine(Loc("DriversWithoutGroup.Message"))
            Return text.ToString()
        End Function

#End Region

#Region "Send, follow and result"

        ''' <summary>Packs and sends the drivers of each group of computers, queues their imports and follows them.</summary>
        Private Async Function SendAsync() As Task
            Dim batches As List(Of DriverBatch) = DriverPackContent.CreateBatches(CheckedItems())
            m_failure = Nothing
            m_sending = New CancellationTokenSource()
            lblRunNote.Text = Loc("KeepOpen.Message")
            m_busy = True
            UpdateButtons()
            Try
                For i As Integer = 0 To batches.Count - 1
                    Await SendBatchAsync(batches(i), i, batches.Count, m_sending.Token)
                Next
            Catch ex As OperationCanceledException
                m_failure = Loc("Cancelled.Message")
            Catch ex As Exception
                m_failure = Describe(ex)
            Finally
                m_sending.Dispose()
                m_sending = Nothing
                m_busy = False
            End Try
            lblRunNote.Text = Loc("lblRunNote.Text")
            UpdateButtons()

            Await FollowJobsAsync()
            If m_closed Then Return
            ShowResult()
            ShowPage(WizardPage.Done)
        End Function

        Private Async Function SendBatchAsync(batch As DriverBatch, index As Integer, count As Integer, token As CancellationToken) As Task
            Dim folder As String = DriverPackFiles.CreateTemporaryFolder()
            Dim uploadId As String = Nothing
            Try
                Dim zipFile As String = Path.Combine(folder, "drivers.zip")
                Dim root As String = m_content.Root
                ShowStage("Packing.Label", index, count, 0)
                Await Task.Run(Sub() DriverPackFiles.Pack(root, batch.InfFiles, zipFile, StageProgress("Packing.Label", index, count), token))
                ShowStage("Sending.Label", index, count, 0)
                uploadId = (Await m_api.UploadAsync(zipFile, StageProgress("Sending.Label", index, count), token)).UploadId

                ' The groups come last, so that a problem before this leaves no empty ones behind.
                Dim groups As New List(Of String)()
                For Each target As DriverTarget In batch.Targets
                    Dim name As String = FindGroup(target.GroupName)
                    If name Is Nothing Then
                        Dim created As DriverGroupDto = Await m_api.CreateDriverGroupAsync(target.CreateGroup(Loc.Format("GroupDescription.Message", m_content.Name)))
                        m_groups.Add(created)
                        m_createdGroups.Add(created.Name)
                        name = created.Name
                    End If
                    groups.Add(name)
                Next
                Dim body As New JObject From {
                    {"sourcePath", Nothing},
                    {"architectures", New JArray(If(chkX86.Checked, {"amd64", "arm64", "x86"}, {"amd64", "arm64"}))},
                    {"driverGroups", New JArray(groups.ToArray())},
                    {"enabled", chkEnabled.Checked}}
                m_jobs.Add(Await m_api.ImportDriversAsync(body, uploadId))
                ' From here on the job owns the uploaded file, and deletes it when it ends.
                uploadId = Nothing
                m_usedGroups.AddRange(groups.Except(m_usedGroups))
            Finally
                DeleteInBackground(folder)
                If uploadId IsNot Nothing Then DiscardUpload(m_api, uploadId)
            End Try
        End Function

        ''' <summary>Deletes a file that was uploaded but not added.</summary>
        Private Shared Async Sub DiscardUpload(api As SdsApi, uploadId As String)
            Try
                Await api.DeleteUploadAsync(uploadId)
            Catch ex As Exception
                ' The server deletes it after a day anyway.
                Debug.WriteLine("Upload " & uploadId & " was not deleted: " & ex.Message)
            End Try
        End Sub

        Private Function StageProgress(stage As String, index As Integer, count As Integer) As IProgress(Of Integer)
            Return New InvokeProgress(Me, Sub(percent As Integer) If m_sending IsNot Nothing Then ShowStage(stage, index, count, percent))
        End Function

        ''' <summary>Reports on the UI thread from any thread. Progress(Of T) only does when it is created there.</summary>
        Private NotInheritable Class InvokeProgress
            Implements IProgress(Of Integer)

            Private ReadOnly m_owner As Control
            Private ReadOnly m_show As Action(Of Integer)

            Public Sub New(owner As Control, show As Action(Of Integer))
                m_owner = owner
                m_show = show
            End Sub

            Public Sub Report(value As Integer) Implements IProgress(Of Integer).Report
                If m_owner.IsHandleCreated AndAlso Not m_owner.IsDisposed Then m_owner.BeginInvoke(m_show, value)
            End Sub
        End Class

        Private Sub ShowStage(stage As String, index As Integer, count As Integer, percent As Integer)
            lblStage.Text = Loc.Format(stage, percent) & If(count > 1, Environment.NewLine & Loc.Format("PartOf.Label", index + 1, count), String.Empty)
            barProgress.Value = Math.Max(0, Math.Min(100, percent))
        End Sub

        ''' <summary>Asks for the imports every second until they end or the wizard closes.</summary>
        Private Async Function FollowJobsAsync() As Task
            Do While Not m_closed AndAlso m_jobs.Any(Function(j As Job) Not j.IsFinished)
                Dim percent As Integer = CInt(m_jobs.Sum(Function(j As Job) If(j.IsFinished, 100, j.Progress)) \ m_jobs.Count)
                Dim current As Job = m_jobs.First(Function(j As Job) Not j.IsFinished)
                lblStage.Text = Loc.Format("ServerAdding.Label", If(String.IsNullOrEmpty(current.Stage), Ui.DescribeValue("JobStatus", current.Status), current.Stage), percent)
                barProgress.Value = Math.Max(0, Math.Min(100, percent))
                Await Task.Delay(1000)
                Dim failure As String = Nothing
                For i As Integer = 0 To m_jobs.Count - 1
                    If m_closed Then Return
                    If m_jobs(i).IsFinished Then Continue For
                    Try
                        Dim latest As Job = Await m_api.GetJobAsync(m_jobs(i).Id)
                        If latest IsNot Nothing Then m_jobs(i) = latest
                    Catch ex As Exception
                        failure = Ui.DescribeError(ex)
                    End Try
                Next
                If m_closed Then Return
                ShowError(failure)
            Loop
        End Function

        ''' <summary>Fills the last page with the results of all the imports.</summary>
        Private Sub ShowResult()
            Dim imported As New List(Of JToken)()
            Dim duplicates As New List(Of JToken)()
            Dim skipped As New List(Of JToken)()
            Dim problems As New List(Of String)()
            If m_failure IsNot Nothing Then problems.Add(m_failure)
            For Each job As Job In m_jobs
                Dim result As JObject = JobsPage.ParseResult(job)
                If job.Status <> "Succeeded" Then
                    problems.Add(Loc.Format("ServerStoppedAddingDrivers.Message", If(String.IsNullOrEmpty(job.Error), Ui.DescribeValue("JobStatus", job.Status), job.Error)))
                ElseIf result IsNot Nothing Then
                    imported.AddRange(ResultList(result, "imported"))
                    duplicates.AddRange(ResultList(result, "duplicates"))
                    skipped.AddRange(ResultList(result, "skipped"))
                End If
            Next

            Dim message As New StringBuilder()
            For Each problem As String In problems
                message.AppendLine(problem)
            Next
            If imported.Count + duplicates.Count = 0 Then
                message.Append(Loc("NoDriversWereAdded.Message"))
            Else
                message.Append(Loc.Format("DriversAdded.Message", imported.Count, duplicates.Count))
                If m_usedGroups.Count > 0 Then message.Append(" ").Append(Loc.Format("GroupsUsed.Message", If(m_usedGroups.Count > 4, m_usedGroups.Count.ToString(), String.Join(", ", m_usedGroups))))
                If Not chkEnabled.Checked AndAlso imported.Count > 0 Then message.Append(" ").Append(Loc("NewPackagesAreDisabled.Message"))
            End If
            If skipped.Count > 0 Then message.Append(" ").Append(Loc("SomeFilesWereSkipped.Message"))
            lblDone.ForeColor = If(problems.Count > 0 OrElse imported.Count + duplicates.Count = 0, Ui.Bad, Ui.Foreground)
            lblDone.Text = message.ToString()

            Dim details As New StringBuilder()
            AppendPackages(details, Loc("Added.Label"), imported)
            AppendPackages(details, Loc("AlreadyServer.Label"), duplicates)
            If skipped.Count > 0 Then
                details.AppendLine(Loc.Format("Skipped.Label", skipped.Count))
                For Each s As JToken In skipped
                    ' The path is a temporary folder of the server.
                    Dim inf As String = Convert.ToString(s("inf"))
                    details.AppendFormat("    {0}: {1}", inf.Substring(inf.LastIndexOf("\"c) + 1), Convert.ToString(s("reason"))).AppendLine()
                Next
            End If
            txtResult.Text = details.ToString().TrimEnd()
            txtResult.Visible = txtResult.TextLength > 0
        End Sub

        Private Shared Function ResultList(result As JObject, name As String) As JArray
            Return If(TryCast(result(name), JArray), New JArray())
        End Function

        Private Shared Sub AppendPackages(text As StringBuilder, caption As String, packages As List(Of JToken))
            If packages.Count = 0 Then Exit Sub
            text.AppendFormat("{0} ({1}):", caption, packages.Count).AppendLine()
            For Each p As JToken In packages
                text.AppendFormat("    {0} ({1}, {2})", Convert.ToString(p("displayName")), Convert.ToString(p("className")), Convert.ToString(p("architecture"))).AppendLine()
            Next
            text.AppendLine()
        End Sub

#End Region

        ''' <summary>Shows the texts of the designer in the language of the program (see the [DriverPackWizard] section of the language files).</summary>
        Private Sub LocalizeControls()
            Text = Loc("Form.Text")
            lblDoneNext.Text = Loc("lblDoneNext.Text")
            lblDoneTitle.Text = Loc("lblDoneTitle.Text")
            lblRunNote.Text = Loc("lblRunNote.Text")
            lblReview.Text = Loc("lblReview.Text")
            chkEnabled.Text = Loc("chkEnabled.Text")
            chkX86.Text = Loc("chkX86.Text")
            colCount.Text = Loc("Drivers.Label")
            lblModelIntro.Text = Loc("lblModelIntro.Text")
            colModel.Text = Loc("colModel.Text")
            colSystem.Text = Loc("colSystem.Text")
            colSize.Text = Loc("colSize.Text")
            lblCatalogNote.Text = Loc("lblCatalogNote.Text")
            lblMaker.Text = Loc("lblMaker.Text")
            rbCatalog.Text = Loc("rbCatalog.Text")
            lblFile.Text = Loc("lblFile.Text")
            btnBrowse.Text = Loc("btnBrowse.Text")
            rbFile.Text = Loc("rbFile.Text")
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
