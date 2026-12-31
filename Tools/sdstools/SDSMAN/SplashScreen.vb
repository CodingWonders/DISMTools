''' <summary>
''' Shown while the program starts, like the splash screen of DISMTools. The application framework shows it on a thread
''' of its own and closes it once <see cref="MainForm"/> is loaded, so it must not touch the main window or the theme
''' </summary>
''' <remarks>
''' It is always dark. The background is the drawing of the sign-in screen (Resources\LoginBackdrop.svg.gz) saved as a
''' picture, twice the size of the window for high DPI, so nothing has to be read or drawn first. /preparesrv starts
''' without the splash screen: see MyApplication.OnInitialize
''' </remarks>
Public Class SplashScreen

    Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("SplashScreen")

    ''' <summary>How much of the window appears on each tick of FadeTimer</summary>
    Private Const FadeStep As Double = 0.08

    Private Sub SplashScreen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LocalizeControls()
        ' Fade in only when Windows animates windows, and not over Remote Desktop
        If SystemInformation.IsMinimizeRestoreAnimationEnabled AndAlso Not SystemInformation.TerminalServerSession Then
            FadeTimer.Start()
        Else
            Opacity = 1.0
        End If
    End Sub

    Private Sub FadeTimer_Tick(sender As Object, e As EventArgs) Handles FadeTimer.Tick
        Opacity = Math.Min(1.0, Opacity + FadeStep)
        If Opacity >= 1.0 Then FadeTimer.Stop()
    End Sub

    ''' <summary>Shows the texts of the designer in the language of the program (see the [SplashScreen] section of the language files).</summary>
    Private Sub LocalizeControls()
        Text = Loc("Form.Text")
        NameLabel.Text = Loc("NameLabel.Text")
        VersionLabel.Text = Loc("VersionLabel.Text")
    End Sub
End Class
