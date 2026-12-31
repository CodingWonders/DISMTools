Imports Newtonsoft.Json.Linq
Imports SdsManager.Api.Models
Imports SdsManager.Controls
Imports SdsManager.Services

Namespace Dialogs

    ''' <summary>
    ''' Exports an install image to a path on the server, or (no path) to the staging area to
    ''' download it. On OK the job is queued; <see cref="Job"/> is the job to follow.
    ''' </summary>
    Public Class ImageExportDialog

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("ImageExportDialog")

        Private ReadOnly m_api As SdsApi
        Private ReadOnly m_image As ImageDto
        Private m_job As Job

        ''' <summary>For the designer.</summary>
        Public Sub New()
            InitializeComponent()
            LocalizeControls()
            ThemeHelper.ApplyColors(Me)
            Ui.SetPlaceholder(txtDestinationPath, Loc("ExampleDExportsInstallWim.Message"))
            ShowMoreFields(False)
            rbDownload.Checked = True
            ShowDestination()
        End Sub

        Public Sub New(api As SdsApi, image As ImageDto)
            Me.New()
            m_api = api
            m_image = image
            Text = Loc.Format("Export.Label", image.Name)
            txtExportName.Text = image.Name
            txtExportDescription.Text = image.Description
        End Sub

        ''' <summary>The queued job, Nothing until OK succeeded.</summary>
        Public ReadOnly Property Job As Job
            Get
                Return m_job
            End Get
        End Property

        ' The fields most uses leave alone. Once shown they stay, so nothing is sent from a field that is not seen.
        Private Function MoreFields() As Control()
            Return {lblExportName, txtExportName, lblExportDescription, txtExportDescription}
        End Function

        Private Sub ShowMoreFields(show As Boolean)
            For Each field As Control In MoreFields()
                field.Visible = show
            Next
            lnkMore.Visible = Not show
        End Sub

        Private Sub lnkMore_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkMore.LinkClicked
            ShowMoreFields(True)
            FitToContent()
            MoreFields().First(Function(c As Control) c.CanSelect).Select()
        End Sub

        Private Sub rbServer_CheckedChanged(sender As Object, e As EventArgs) Handles rbServer.CheckedChanged
            ShowDestination()
            If Not IsHandleCreated Then Exit Sub
            FitToContent()
            If rbServer.Checked Then txtDestinationPath.Select()
        End Sub

        Private Sub ShowDestination()
            txtDestinationPath.Visible = rbServer.Checked
            chkAppend.Visible = rbServer.Checked
        End Sub

        Private Async Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
            Await SubmitAsync(AddressOf ExportAsync)
        End Sub

        Private Async Function ExportAsync() As Task
            Dim path As String = If(rbServer.Checked, TextOrNull(txtDestinationPath), Nothing)
            If rbServer.Checked AndAlso path Is Nothing Then Throw New InvalidOperationException(Loc("EnterWhereSaveFileServer.Message"))
            Dim body As New JObject From {
                {"destinationPath", path},
                {"append", rbServer.Checked AndAlso chkAppend.Checked},
                {"name", TextOrNull(txtExportName)},
                {"description", TextOrNull(txtExportDescription)}}
            m_job = Await m_api.ExportImageAsync(m_image.Id, body)
        End Function

#Region "Dialog plumbing"

        Protected Overrides Sub OnLoad(e As EventArgs)
            MyBase.OnLoad(e)
            FitToContent()
            ' It was centred at the size of the designer
            CenterToParent()
        End Sub

        ''' <summary>Sizes the dialog to its content, at most the height of the screen.</summary>
        Private Sub FitToContent()
            PerformLayout()
            Dim content As Integer = pnlBody.Controls.Cast(Of Control)().Where(Function(c) c.Visible).Sum(Function(c) c.Height) + pnlBody.Padding.Vertical + If(lblError.Visible, lblError.Height, 0)
            Dim maxHeight As Integer = Screen.FromControl(Me).WorkingArea.Height - WindowHelper.ScaleLogical(80) - (Height - ClientSize.Height)
            ClientSize = New Size(ClientSize.Width, Math.Max(WindowHelper.ScaleLogical(120), Math.Min(content + pnlButtons.Height + WindowHelper.ScaleLogical(8), maxHeight)))
            ' A dialog that grows near the bottom of the screen moves up instead of leaving it.
            Dim area As Rectangle = Screen.FromControl(Me).WorkingArea
            If Bottom > area.Bottom Then Top = Math.Max(area.Top, area.Bottom - Height)
        End Sub

        ''' <summary>
        ''' Runs the work of OK with the buttons disabled. When it succeeds the dialog closes with
        ''' DialogResult.OK; when it throws, the reason is shown in the dialog and it stays open.
        ''' </summary>
        Private Async Function SubmitAsync(work As Func(Of Task)) As Task
            ShowError(Nothing)
            btnOk.Enabled = False
            btnCancel.Enabled = False
            UseWaitCursor = True
            Try
                Await work()
                DialogResult = DialogResult.OK
            Catch ex As Exception
                ShowError(Ui.DescribeError(ex))
            Finally
                UseWaitCursor = False
                btnOk.Enabled = True
                btnCancel.Enabled = True
            End Try
        End Function

        ''' <summary>Shows a message in the error line; Nothing hides it.</summary>
        Private Sub ShowError(message As String)
            lblError.Text = message
            lblError.Visible = Not String.IsNullOrEmpty(message)
            If IsHandleCreated Then FitToContent()
        End Sub

        ''' <summary>The trimmed text, Nothing when empty.</summary>
        Private Shared Function TextOrNull(input As Control) As String
            Dim text As String = input.Text.Trim()
            Return If(text.Length = 0, Nothing, text)
        End Function

#End Region

        ''' <summary>Shows the texts of the designer in the language of the program (see the [ImageExportDialog] section of the language files).</summary>
        Private Sub LocalizeControls()
            Text = Loc("Form.Text")
            rbDownload.Text = Loc("rbDownload.Text")
            rbServer.Text = Loc("rbServer.Text")
            chkAppend.Text = Loc("chkAppend.Text")
            lblExportName.Text = Loc("lblExportName.Text")
            lblExportDescription.Text = Loc("lblExportDescription.Text")
            lnkMore.Text = Loc("lnkMore.Text")
            btnCancel.Text = Loc("btnCancel.Text")
            btnOk.Text = Loc("btnOk.Text")
        End Sub

    End Class

End Namespace
