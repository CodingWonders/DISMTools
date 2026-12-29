Imports SdsManager.Api.Models
Imports SdsManager.Controls
Imports SdsManager.Services

Namespace Dialogs

    ''' <summary>
    ''' Follows a background job (GET /api/jobs/{id} every second) with a progress bar. The user
    ''' can hide the window: the job keeps running and stays visible on the Jobs page.
    ''' </summary>
    Public Class JobProgressDialog

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("JobProgressDialog")

        Private ReadOnly m_api As SdsApi
        Private m_job As Job
        Private m_finished As Boolean
        Private m_closing As Boolean

        ''' <summary>For the designer.</summary>
        Public Sub New()
            InitializeComponent()
            LocalizeControls()
            ThemeHelper.ApplyColors(Me)
        End Sub

        Private Sub New(api As SdsApi, job As Job, title As String)
            Me.New()
            m_api = api
            m_job = job
            Text = title
            ShowJob()
        End Sub

        ''' <summary>
        ''' Shows the job until it ends. Returns the finished job, or Nothing when the user sent
        ''' it to the background (or <paramref name="job"/> is Nothing).
        ''' </summary>
        Public Shared Function Track(owner As IWin32Window, api As SdsApi, job As Job, title As String) As Job
            If job Is Nothing OrElse String.IsNullOrEmpty(job.Id) Then Return Nothing
            Using dialog As New JobProgressDialog(api, job, title)
                dialog.ShowDialog(owner)
                Return If(dialog.m_finished, dialog.m_job, Nothing)
            End Using
        End Function

        Protected Overrides Async Sub OnShown(e As EventArgs)
            MyBase.OnShown(e)
            If m_job Is Nothing Then Exit Sub
            Do While Not m_closing AndAlso Not m_job.IsFinished
                Await Task.Delay(1000)
                If m_closing Then Exit Do
                Try
                    m_job = Await m_api.GetJobAsync(m_job.Id)
                    lblError.Text = String.Empty
                    ShowJob()
                Catch ex As Exception
                    lblError.Text = Ui.DescribeError(ex)
                End Try
            Loop
            If m_closing Then Exit Sub

            m_finished = True
            ShowJob()
            If m_job.Status = "Succeeded" Then
                Close()
            Else
                btnClose.Text = Loc("Close.Label")
            End If
        End Sub

        Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
            m_closing = True
            MyBase.OnFormClosing(e)
        End Sub

        Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
            Close()
        End Sub

        Private Sub ShowJob()
            Dim lines As New List(Of String) From {m_job.Description, String.Format("{0} ({1})", Ui.DescribeValue("JobStatus", m_job.Status), Ui.DescribeJobProgress(m_job))}
            If Not String.IsNullOrEmpty(m_job.Stage) Then lines.Add(m_job.Stage)
            lblStatus.Text = String.Join(Environment.NewLine, lines)
            barProgress.Value = Math.Max(0, Math.Min(100, m_job.Progress))
            If Not String.IsNullOrEmpty(m_job.Error) Then lblError.Text = m_job.Error
            FitHeight()
        End Sub

        ''' <summary>Makes the window higher when the text needs more lines than it had.</summary>
        Private Sub FitHeight()
            pnlBody.PerformLayout()
            Dim needed As Integer = lblError.Bottom + pnlBody.Padding.Bottom + pnlButtons.Height
            If needed > ClientSize.Height Then ClientSize = New Size(ClientSize.Width, needed)
        End Sub

        ''' <summary>Shows the texts of the designer in the language of the program (see the [JobProgressDialog] section of the language files).</summary>
        Private Sub LocalizeControls()
            Text = Loc("Form.Text")
            btnClose.Text = Loc("btnClose.Text")
        End Sub

    End Class

End Namespace
