Imports Newtonsoft.Json.Linq
Imports SdsManager.Api.Models
Imports SdsManager.Controls
Imports SdsManager.Services

Namespace Dialogs

    ''' <summary>
    ''' Replaces the content of an install image with an image of another WIM, keeping its name,
    ''' priority and settings. On OK the job is queued; <see cref="Job"/> is the job to follow.
    ''' </summary>
    Public Class ImageReplaceDialog

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("ImageReplaceDialog")

        Private ReadOnly m_api As SdsApi
        Private ReadOnly m_image As ImageDto
        Private m_job As Job

        ''' <summary>For the designer.</summary>
        Public Sub New()
            InitializeComponent()
            LocalizeControls()
            ThemeHelper.ApplyColors(Me)
            SetNumber(txtIndex, 1)
        End Sub

        Public Sub New(api As SdsApi, image As ImageDto)
            Me.New()
            m_api = api
            m_image = image
            srcSource.Api = api
            Text = Loc.Format("Replace.Label", image.Name)
        End Sub

        ''' <summary>The queued job, Nothing until OK succeeded.</summary>
        Public ReadOnly Property Job As Job
            Get
                Return m_job
            End Get
        End Property

        Private Async Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
            Await SubmitAsync(AddressOf ReplaceAsync)
        End Sub

        Private Async Function ReplaceAsync() As Task
            Dim index As Integer = If(NumberOrNull(txtIndex, lblIndex.Text), 1)
            Dim src As SourceChoice = Await srcSource.ResolveAsync()
            m_job = Await m_api.ReplaceImageAsync(m_image.Id, New JObject From {{"sourcePath", src.SourcePath}, {"index", index}}, src.UploadId)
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
            Dim content As Integer = pnlBody.Controls.Cast(Of Control)().Sum(Function(c) c.Height) + pnlBody.Padding.Vertical + If(lblError.Visible, lblError.Height, 0)
            Dim maxHeight As Integer = Screen.FromControl(Me).WorkingArea.Height - WindowHelper.ScaleLogical(80) - (Height - ClientSize.Height)
            ClientSize = New Size(ClientSize.Width, Math.Max(WindowHelper.ScaleLogical(120), Math.Min(content + pnlButtons.Height + WindowHelper.ScaleLogical(8), maxHeight)))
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

        ''' <summary>A whole number typed in <paramref name="box"/>, Nothing when empty.</summary>
        Private Shared Function NumberOrNull(box As TextBox, caption As String) As Integer?
            Dim text As String = box.Text.Trim()
            If text.Length = 0 Then Return Nothing
            Dim number As Integer
            If Not Integer.TryParse(text, Globalization.NumberStyles.Integer, Globalization.CultureInfo.CurrentCulture, number) Then
                Throw New FormatException(Loc.Format("EnterWholeNumber.Message", caption))
            End If
            Return number
        End Function

        Private Shared Sub SetNumber(box As TextBox, value As Integer?)
            box.Text = If(value.HasValue, value.Value.ToString(Globalization.CultureInfo.CurrentCulture), String.Empty)
        End Sub

#End Region

        ''' <summary>Shows the texts of the designer in the language of the program (see the [ImageReplaceDialog] section of the language files).</summary>
        Private Sub LocalizeControls()
            Text = Loc("Form.Text")
            lblLead.Text = Loc("lblLead.Text")
            lblIndex.Text = Loc("lblIndex.Text")
            srcSource.FileFilter = Loc("srcSource.FileFilter")
            srcSource.LocalCaption = Loc("srcSource.LocalCaption")
            srcSource.ServerCaption = Loc("srcSource.ServerCaption")
            btnCancel.Text = Loc("btnCancel.Text")
            btnOk.Text = Loc("btnOk.Text")
        End Sub

    End Class

End Namespace
