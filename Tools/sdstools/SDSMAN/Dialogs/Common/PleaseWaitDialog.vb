Namespace Dialogs

    ''' <summary>
    ''' A small "Please wait..." window shown over the main window while a page talks to the
    ''' server. It is modeless and does not take the focus; the page shows and closes it.
    ''' </summary>
    Public Class PleaseWaitDialog

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("PleaseWaitDialog")

        ''' <summary>For the designer.</summary>
        Public Sub New()
            InitializeComponent()
            LocalizeControls()
            ThemeHelper.ApplyColors(Me)
            ' Without a control box the designer's size loses a strip at the bottom
            ClientSize = New Size(ClientSize.Width, barProgress.Bottom + pnlBody.Padding.Bottom)
        End Sub

        ''' <summary>Does not steal the focus from the main window (auto-refresh, typing in a filter).</summary>
        Protected Overrides ReadOnly Property ShowWithoutActivation As Boolean
            Get
                Return True
            End Get
        End Property

        ''' <summary>Shows the window centred over <paramref name="owner"/>.</summary>
        Public Sub ShowOver(owner As Form)
            Dim bounds As Rectangle = owner.Bounds
            Location = New Point(bounds.Left + (bounds.Width - Width) \ 2, bounds.Top + (bounds.Height - Height) \ 2)
            Show(owner)
        End Sub

        ''' <summary>Only the page closes it: Alt+F4 would leave the page thinking it is shown.</summary>
        Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
            If e.CloseReason = CloseReason.UserClosing Then e.Cancel = True
            MyBase.OnFormClosing(e)
        End Sub

        ''' <summary>Shows the texts of the designer in the language of the program (see the [PleaseWaitDialog] section of the language files).</summary>
        Private Sub LocalizeControls()
            Text = Loc("Form.Text")
            lblMessage.Text = Loc("lblMessage.Text")
        End Sub

    End Class

End Namespace
