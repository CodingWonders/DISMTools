Imports System.Threading
Imports SdsManager.Controls

Namespace Dialogs

    ''' <summary>Runs a long transfer (upload, download) with a progress bar and a Cancel button.</summary>
    Public Class TransferProgressDialog

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("TransferProgressDialog")

        Private ReadOnly m_cancel As New CancellationTokenSource()

        ''' <summary>For the designer.</summary>
        Public Sub New()
            InitializeComponent()
            LocalizeControls()
            ThemeHelper.ApplyColors(Me)
        End Sub

        Private Sub New(title As String, message As String)
            Me.New()
            Text = title
            lblMessage.Text = message
        End Sub

        ''' <summary>
        ''' Runs <paramref name="work"/> while the window is shown. Returns its result; throws
        ''' <see cref="OperationCanceledException"/> when the user cancelled.
        ''' </summary>
        Public Shared Async Function RunAsync(Of T)(owner As IWin32Window, title As String, message As String, work As Func(Of IProgress(Of Integer), CancellationToken, Task(Of T))) As Task(Of T)
            Using dialog As New TransferProgressDialog(title, message)
                Dim watch As Stopwatch = Stopwatch.StartNew()
                Dim progress As New Progress(Of Integer)(
                    Sub(p As Integer)
                        dialog.barProgress.Value = Math.Max(0, Math.Min(100, p))
                        ' The first seconds say little about the speed.
                        If p < 1 OrElse p > 100 OrElse watch.Elapsed.TotalSeconds < 3 Then Exit Sub
                        Dim left As TimeSpan = TimeSpan.FromSeconds(watch.Elapsed.TotalSeconds * (100 - p) / p)
                        dialog.lblMessage.Text = message & Environment.NewLine & p & "%, " & LocalizationService.ForSection("JobProgress").Format("Left.Label", Ui.FormatDuration(left))
                        dialog.FitHeight()
                    End Sub)
                Dim running As Task(Of T) = work(progress, dialog.m_cancel.Token)
                dialog.ShowOver(owner)
                Dim ownerForm As Form = TryCast(owner, Form)
                If ownerForm IsNot Nothing Then ownerForm.Enabled = False
                Try
                    Return Await running
                Finally
                    If ownerForm IsNot Nothing Then ownerForm.Enabled = True
                    If Not dialog.IsDisposed Then dialog.Close()
                End Try
            End Using
        End Function

        ''' <summary>
        ''' Shows the window centred over <paramref name="owner"/> and inside its screen. CenterParent does
        ''' this only for ShowDialog, and this window is modeless.
        ''' </summary>
        Private Sub ShowOver(owner As IWin32Window)
            Dim ownerControl As Control = TryCast(owner, Control)
            Dim area As Rectangle = If(ownerControl Is Nothing, Screen.PrimaryScreen, Screen.FromControl(ownerControl)).WorkingArea
            Dim over As Rectangle = area
            Dim ownerForm As Form = If(ownerControl Is Nothing, Nothing, ownerControl.FindForm())
            If ownerForm IsNot Nothing AndAlso ownerForm.WindowState <> FormWindowState.Minimized Then over = ownerForm.Bounds
            Location = New Point(Math.Max(area.Left, Math.Min(over.Left + (over.Width - Width) \ 2, area.Right - Width)),
                                 Math.Max(area.Top, Math.Min(over.Top + (over.Height - Height) \ 2, area.Bottom - Height)))
            Show(owner)
        End Sub

        ''' <summary>Makes the window higher when the text needs more lines than it had.</summary>
        Private Sub FitHeight()
            pnlBody.PerformLayout()
            Dim needed As Integer = barProgress.Bottom + pnlBody.Padding.Bottom + pnlButtons.Height
            If needed > ClientSize.Height Then ClientSize = New Size(ClientSize.Width, needed)
        End Sub

        Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
            m_cancel.Cancel()
        End Sub

        Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
            If e.CloseReason = CloseReason.UserClosing Then m_cancel.Cancel()
            MyBase.OnFormClosing(e)
        End Sub

        ''' <summary>Shows the texts of the designer in the language of the program (see the [TransferProgressDialog] section of the language files).</summary>
        Private Sub LocalizeControls()
            Text = Loc("Form.Text")
            btnCancel.Text = Loc("btnCancel.Text")
        End Sub

    End Class

End Namespace
