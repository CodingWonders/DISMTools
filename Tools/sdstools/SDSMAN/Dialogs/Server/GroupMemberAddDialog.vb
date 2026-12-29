Imports SdsManager.Controls
Imports SdsManager.Services

Namespace Dialogs

    ''' <summary>
    ''' Adds a user or group to one of the SDS security groups (SDS Administrators or SDS
    ''' Operators) on the server machine itself.
    ''' </summary>
    Public Class GroupMemberAddDialog

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("GroupMemberAddDialog")

        Private ReadOnly m_group As String

        ''' <summary>The full name of the account that was added (DOMAIN\name).</summary>
        Public Property MemberName As String

        ''' <summary>For the designer.</summary>
        Public Sub New()
            InitializeComponent()
            LocalizeControls()
            ThemeHelper.ApplyColors(Me)
        End Sub

        Public Sub New(group As String)
            Me.New()
            m_group = group
            Text = Loc.Format("AddMember.Label", group)
        End Sub

        Private Async Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
            Dim account As String = txtAccount.Text.Trim()
            If account.Length = 0 Then
                ShowError(Loc("TypeNameUserGroup.Message"))
                Exit Sub
            End If
            Await SubmitAsync(Async Function()
                                  MemberName = Await Task.Run(Function() ServerHost.AddGroupMember(m_group, account))
                              End Function)
        End Sub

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

#End Region

        ''' <summary>Shows the texts of the designer in the language of the program (see the [GroupMemberAddDialog] section of the language files).</summary>
        Private Sub LocalizeControls()
            Text = Loc("Form.Text")
            lblAccount.Text = Loc("lblAccount.Text")
            lblAccountHint.Text = Loc("lblAccountHint.Text")
            btnCancel.Text = Loc("btnCancel.Text")
            btnOk.Text = Loc("btnOk.Text")
        End Sub

    End Class

End Namespace
