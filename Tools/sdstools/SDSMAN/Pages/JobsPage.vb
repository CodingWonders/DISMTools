Imports Newtonsoft.Json.Linq
Imports SdsManager.Api.Models
Imports SdsManager.Controls

Namespace Pages

    ''' <summary>Background jobs, kept up to date while shown; details and download of staged exports.</summary>
    Public Class JobsPage

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("JobsPage")

        Public Sub New(context As PageContext)
            MyBase.New(context)
            InitializeComponent()
            LocalizeControls()

            gridJobs.SetKey(Of Job)(Function(j) j.Id)
            gridJobs.Bind(Of Job)(colCreated, Function(j) Ui.FormatDate(j.CreatedUtc), sortBy:=Function(j) j.CreatedUtc)
            gridJobs.Bind(Of Job)(colType, Function(j) Ui.DescribeValue("JobType", j.Type))
            gridJobs.Bind(Of Job)(colDescription, Function(j) If(String.IsNullOrEmpty(j.Error), j.Description, j.Description & " - " & j.Error))
            gridJobs.Bind(Of Job)(colStatus, Function(j) Ui.DescribeValue("JobStatus", j.Status), color:=AddressOf StatusColor)
            gridJobs.Bind(Of Job)(colProgress, AddressOf Ui.DescribeJobProgress, sortBy:=Function(j) j.Progress)
            gridJobs.Bind(Of Job)(colRequestedBy, Function(j) j.RequestedBy)
            gridJobs.Bind(Of Job)(colCompleted, Function(j) Ui.FormatDate(j.CompletedUtc), sortBy:=Function(j) j.CompletedUtc)

            tsActions.SetGlyph(btnRefresh, "refresh_glyph")
            tsActions.SetGlyph(btnAutoRefresh, "clock_glyph")
            tsActions.SetGlyph(btnDetails, "properties_glyph")
            tsActions.SetGlyph(btnDownload, "download_glyph")
            tsActions.SetShortcut(btnDetails, Keys.Alt Or Keys.Enter, gridJobs)
            tsActions.SetShortcut(btnDownload, Keys.Control Or Keys.S, gridJobs)

            SetSelectionLabel(lblSelectedJobActions, "Job")
            SetupActions(Nothing, {btnDetails})
        End Sub

        ''' <summary>Green for succeeded, red for failed, amber while queued or running.</summary>
        Public Shared Function StatusColor(job As Job) As Color?
            Select Case job.Status
                Case "Succeeded" : Return Ui.Good
                Case "Failed" : Return Ui.Bad
                Case Else : Return Ui.Warn
            End Select
        End Function

        ''' <summary>The JSON result of a job as an object, or Nothing.</summary>
        Public Shared Function ParseResult(job As Job) As JObject
            If job Is Nothing OrElse String.IsNullOrWhiteSpace(job.ResultJson) Then Return Nothing
            Try
                Return TryCast(JToken.Parse(job.ResultJson), JObject)
            Catch ex As Newtonsoft.Json.JsonException
                Return Nothing
            End Try
        End Function

        ''' <summary>One property of a job's result, or the default of <typeparamref name="T"/> when absent.</summary>
        Public Shared Function ResultValue(Of T)(job As Job, name As String) As T
            Dim result As JObject = ParseResult(job)
            If result Is Nothing Then Return Nothing
            Dim token As JToken = result(name)
            If token Is Nothing OrElse token.Type = JTokenType.Null Then Return Nothing
            Try
                Return token.ToObject(Of T)()
            Catch ex As Exception When TypeOf ex Is FormatException OrElse TypeOf ex Is ArgumentException OrElse TypeOf ex Is Newtonsoft.Json.JsonException
                Return Nothing
            End Try
        End Function

        ''' <summary>True for a finished export whose file waits in the staging area.</summary>
        Private Shared Function IsStagedExport(job As Job) As Boolean
            If job Is Nothing OrElse job.Status <> "Succeeded" OrElse job.Type <> "ExportImage" Then Return False
            Return ResultValue(Of Boolean)(job, "staged")
        End Function

        ''' <summary>The selected item, Nothing when none or several are selected.</summary>
        Private ReadOnly Property Selected As Job
            Get
                Return TryCast(gridJobs.SelectedItem, Job)
            End Get
        End Property

        Protected Overrides ReadOnly Property SelectionCount As Integer
            Get
                Return gridJobs.SelectedRows.Count
            End Get
        End Property

        Protected Overrides Sub OnSelectionChanged()
            btnDownload.Enabled = IsStagedExport(Selected)
        End Sub

        Public Overrides ReadOnly Property Topics As String()
            Get
                Return If(btnAutoRefresh.Checked, {"jobs"}, New String() {})
            End Get
        End Property

        Public Overrides ReadOnly Property PollSeconds As Integer
            Get
                Return 2
            End Get
        End Property

        Protected Overrides Async Function LoadAsync() As Task
            gridJobs.SetItems(Await Api.GetJobsAsync(100))
        End Function

        Private Sub btnAutoRefresh_CheckedChanged(sender As Object, e As EventArgs) Handles btnAutoRefresh.CheckedChanged
            ' Topics follows it. What changed while it was off is read now.
            If btnAutoRefresh.Checked AndAlso Parent IsNot Nothing Then RunAction(AddressOf LoadAsync)
        End Sub

        Private Sub gridJobs_SelectionChanged(sender As Object, e As EventArgs) Handles gridJobs.SelectionChanged
            UpdateActions()
        End Sub

        Private Sub gridJobs_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles gridJobs.CellDoubleClick
            If e.RowIndex >= 0 Then ShowDetails()
        End Sub

        Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
            RunAction(AddressOf LoadAsync)
        End Sub

        Private Sub btnDetails_Click(sender As Object, e As EventArgs) Handles btnDetails.Click
            ShowDetails()
        End Sub

        Private Sub btnDownload_Click(sender As Object, e As EventArgs) Handles btnDownload.Click
            Dim j As Job = Selected
            RunAction(Function() DownloadJobFileAsync(j, ResultValue(Of String)(j, "name")))
        End Sub

        Private Sub ShowDetails()
            Dim list As List(Of Job) = gridJobs.SelectedItems(Of Job)()
            If list.Count = 0 Then Exit Sub
            Using dialog As New Dialogs.JobPropertiesDialog(Api, list)
                dialog.ShowDialog(OwnerWindow)
            End Using
        End Sub

        ''' <summary>Shows the texts of the designer in the language of the program (see the [JobsPage] section of the language files).</summary>
        Private Sub LocalizeControls()
            lblJobsActions.Text = Loc("lblJobsActions.Text")
            lblSelectedJobActions.Text = Loc("lblSelectedJobActions.Text")
            btnRefresh.Text = Loc("btnRefresh.Text")
            btnAutoRefresh.Text = Loc("btnAutoRefresh.Text")
            btnDetails.Text = Loc("btnDetails.Text")
            btnDownload.Text = Loc("btnDownload.Text")
            gridJobs.EmptyText = Loc("gridJobs.EmptyText")
            colCreated.HeaderText = Loc("colCreated.HeaderText")
            colType.HeaderText = Loc("colType.HeaderText")
            colDescription.HeaderText = Loc("colDescription.HeaderText")
            colStatus.HeaderText = Loc("colStatus.HeaderText")
            colProgress.HeaderText = Loc("colProgress.HeaderText")
            colRequestedBy.HeaderText = Loc("colRequestedBy.HeaderText")
            colCompleted.HeaderText = Loc("colCompleted.HeaderText")
            Ui.FitActions(tsActions)
        End Sub

    End Class

End Namespace
