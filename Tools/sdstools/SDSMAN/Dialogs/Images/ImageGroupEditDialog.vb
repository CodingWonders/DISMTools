Imports Newtonsoft.Json.Linq
Imports SdsManager.Api.Models
Imports SdsManager.Controls
Imports SdsManager.Services

Namespace Dialogs

    ''' <summary>Creates an image group, or edits one (a new name renames its folder).</summary>
    Public Class ImageGroupEditDialog

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("ImageGroupEditDialog")

        Private ReadOnly m_api As SdsApi
        Private ReadOnly m_group As ImageGroupDto

        ''' <summary>For the designer.</summary>
        Public Sub New()
            InitializeComponent()
            LocalizeControls()
            ThemeHelper.ApplyColors(Me)
        End Sub

        ''' <param name="group">The group to edit, or Nothing to create one.</param>
        Public Sub New(api As SdsApi, group As ImageGroupDto)
            Me.New()
            m_api = api
            m_group = group
            If group IsNot Nothing Then
                Text = Loc.Format("Edit.Label", group.Name)
                lblName.Text = Loc("NameRenamesFolder.Label")
                btnOk.Text = Loc("Save.Label")
                txtName.Text = group.Name
                txtDescription.Text = group.Description
            End If
        End Sub

        Private Async Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
            Await SubmitAsync(AddressOf SaveAsync)
        End Sub

        Private Function SaveAsync() As Task
            Dim name As String = TextOrNull(txtName)
            Dim description As String = TextOrNull(txtDescription)
            If m_group Is Nothing Then
                Return m_api.CreateImageGroupAsync(New JObject From {{"name", name}, {"description", description}})
            End If
            ' Only a changed name renames; an empty description clears it.
            Return m_api.UpdateImageGroupAsync(m_group.Name, New JObject From {
                {"name", If(name = m_group.Name, Nothing, name)},
                {"description", If(description, String.Empty)}})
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

        ''' <summary>The trimmed text, Nothing when empty.</summary>
        Private Shared Function TextOrNull(input As Control) As String
            Dim text As String = input.Text.Trim()
            Return If(text.Length = 0, Nothing, text)
        End Function

#End Region

        ''' <summary>Shows the texts of the designer in the language of the program (see the [ImageGroupEditDialog] section of the language files).</summary>
        Private Sub LocalizeControls()
            Text = Loc("Form.Text")
            lblName.Text = Loc("lblName.Text")
            lblDescription.Text = Loc("lblDescription.Text")
            btnCancel.Text = Loc("btnCancel.Text")
            btnOk.Text = Loc("btnOk.Text")
        End Sub

    End Class

End Namespace
