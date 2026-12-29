Namespace Dialogs

    ''' <summary>Shows text (XML, JSON, a report) in a read-only, copyable window.</summary>
    Public Class TextViewerDialog

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("TextViewerDialog")

        ''' <summary>For the designer.</summary>
        Public Sub New()
            InitializeComponent()
            LocalizeControls()
            ThemeHelper.ApplyColors(Me)
        End Sub

        Public Sub New(title As String, content As String)
            Me.New()
            Text = title
            SetMultiline(txtContent, content)
        End Sub

        Private Sub btnCopy_Click(sender As Object, e As EventArgs) Handles btnCopy.Click
            If txtContent.TextLength > 0 Then Clipboard.SetText(txtContent.Text)
        End Sub

#Region "Dialog plumbing"

        ''' <summary>Puts text in a multiline box with Windows line ends.</summary>
        Private Shared Sub SetMultiline(box As TextBox, text As String)
            box.Text = If(text, String.Empty).Replace(vbCrLf, vbLf).Replace(vbLf, vbCrLf)
        End Sub

#End Region

        ''' <summary>Shows the texts of the designer in the language of the program (see the [TextViewerDialog] section of the language files).</summary>
        Private Sub LocalizeControls()
            btnClose.Text = Loc("btnClose.Text")
            btnCopy.Text = Loc("btnCopy.Text")
        End Sub

    End Class

End Namespace
