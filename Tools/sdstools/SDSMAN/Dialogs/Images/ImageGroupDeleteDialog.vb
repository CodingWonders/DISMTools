Imports SdsManager.Api.Models
Imports SdsManager.Controls
Imports SdsManager.Services

Namespace Dialogs

    ''' <summary>Deletes an image group and its folder, optionally with the images it contains.</summary>
    Public Class ImageGroupDeleteDialog

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("ImageGroupDeleteDialog")

        Private ReadOnly m_api As SdsApi
        Private ReadOnly m_items As New List(Of ImageGroupDto)()
        Private m_changed As Boolean

        ''' <summary>For the designer.</summary>
        Public Sub New()
            InitializeComponent()
            LocalizeControls()
            ThemeHelper.ApplyColors(Me)
        End Sub

        Public Sub New(api As SdsApi, groups As IEnumerable(Of ImageGroupDto))
            Me.New()
            m_api = api
            m_items.AddRange(groups)
            Dim images As Integer = m_items.Sum(Function(g As ImageGroupDto) g.ImageCount)
            If m_items.Count = 1 Then
                Text = Loc.Format("Delete.Label", m_items(0).Name)
                lblLead.Text = Loc.Format("DeleteImageGroupFolder.Message", m_items(0).Name)
                chkDeleteImages.Text = Loc.Format("AlsoDeleteImageSContains.Message", images)
            Else
                Text = Loc.Format("DeleteImageGroups.Label", m_items.Count)
                lblLead.Text = Loc.Format("DeleteTheseImageGroupsTheir.Message", String.Join(", ", m_items.Select(Function(g As ImageGroupDto) g.Name)))
                chkDeleteImages.Text = Loc.Format("AlsoDeleteImageSThey.Message", images)
            End If
        End Sub

        Private Async Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
            Await SubmitAsync(Function() RunAllAsync(Function(g As ImageGroupDto) m_api.DeleteImageGroupAsync(g.Name, chkDeleteImages.Checked)))
        End Sub

        ''' <summary>
        ''' Does the work for each item left. One that succeeds is taken off the list, so trying again
        ''' after a failure repeats only the failed ones.
        ''' </summary>
        Private Async Function RunAllAsync(work As Func(Of ImageGroupDto, Task)) As Task
            Dim count As Integer = m_items.Count
            Dim failures As New List(Of String)()
            For Each item As ImageGroupDto In m_items.ToList()
                Try
                    Await work(item)
                    m_items.Remove(item)
                    m_changed = True
                Catch ex As Exception
                    failures.Add(If(count = 1, "", item.Name & ": ") & Ui.DescribeError(ex))
                End Try
            Next
            If failures.Count > 0 Then Throw New InvalidOperationException(String.Join(Environment.NewLine, failures))
        End Function

        ''' <summary>True once an item was processed, even when the dialog was then cancelled.</summary>
        Public ReadOnly Property Changed As Boolean
            Get
                Return m_changed
            End Get
        End Property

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

        ''' <summary>Shows the texts of the designer in the language of the program (see the [ImageGroupDeleteDialog] section of the language files).</summary>
        Private Sub LocalizeControls()
            Text = Loc("Form.Text")
            lblLead.Text = Loc("lblLead.Text")
            chkDeleteImages.Text = Loc("chkDeleteImages.Text")
            btnCancel.Text = Loc("btnCancel.Text")
            btnOk.Text = Loc("btnOk.Text")
        End Sub

    End Class

End Namespace
