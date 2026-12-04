Imports System.Windows.Forms
Imports System.Text.RegularExpressions

Public Class DisplayNameFormatterDialog

    Public FormattedAccountName As String,
           SourceDisplayName As String

    Private wordParts() As String

    ' Initial Templates
    Private OneWordFormat As String = "",
            TwoWordFormat As String = "",
            ThreeWordFormat As String = "",
            FourWordFormat As String = "",
            FiveWordFormat As String = ""

    Private NameFormatter As New Regex("")

    Private Sub btnOneWord_Click(sender As Object, e As EventArgs) Handles btnOneWord.Click
        FormattedAccountName = OneWordFormat
        DialogResult = DialogResult.OK
        Close()
    End Sub

    Private Sub btnTwoWords_Click(sender As Object, e As EventArgs) Handles btnTwoWords.Click
        FormattedAccountName = TwoWordFormat
        DialogResult = DialogResult.OK
        Close()
    End Sub

    Private Sub btnThreeWords_Click(sender As Object, e As EventArgs) Handles btnThreeWords.Click
        FormattedAccountName = ThreeWordFormat
        DialogResult = DialogResult.OK
        Close()
    End Sub

    Private Sub btnFourWords_Click(sender As Object, e As EventArgs) Handles btnFourWords.Click
        FormattedAccountName = FourWordFormat
        DialogResult = DialogResult.OK
        Close()
    End Sub

    Private Sub btnFiveWords_Click(sender As Object, e As EventArgs) Handles btnFiveWords.Click
        FormattedAccountName = FiveWordFormat
        DialogResult = DialogResult.OK
        Close()
    End Sub

    Private Sub DisplayNameFormatterDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label2.Text = LocalizationService.ForSection("Unattend.DisplayNameFormatter")("CustomFormat.Label")
        btnCustomFormat.Text = LocalizationService.ForSection("Unattend.DisplayNameFormatter")("CustomFormat.Button")
        GroupBox1.Text = LocalizationService.ForSection("Unattend.DisplayNameFormatter")("FormatHelp.Group")
        Label4.Text = LocalizationService.ForSection("Unattend.DisplayNameFormatter")("DisplayName.Label")
        Label5.Text = LocalizationService.ForSection("Unattend.DisplayNameFormatter")("FormattedName.Label")
        BackColor = CurrentTheme.SectionBackgroundColor
        ForeColor = CurrentTheme.ForegroundColor
        GroupBox1.ForeColor = ForeColor
        tbCustomUserFormat.BackColor = BackColor
        tbCustomUserFormat.ForeColor = ForeColor
        Dim handle As IntPtr = WindowHelper.GetWindowHandle(Me)
        WindowHelper.ToggleDarkTitleBar(handle, CurrentTheme.IsDark)
        ThemeHelper.UpdateLinkLabelColors(Me, Color.DodgerBlue, CurrentTheme.AccentColors(0))

        ' Depending on how many words the source display name has, we have to enable and disable buttons
        wordParts = SourceDisplayName.Split(" ")

        btnTwoWords.Enabled = wordParts.Count >= 2
        btnThreeWords.Enabled = wordParts.Count >= 3
        btnFourWords.Enabled = wordParts.Count >= 4
        btnFiveWords.Enabled = wordParts.Count >= 5

        OneWordFormat = wordParts(0).ToLower().Substring(0, Math.Min(5, wordParts(0).Length))
        If wordParts.Count >= 2 Then TwoWordFormat = String.Format("{0}{1}", wordParts(0).ToLower().Substring(0, Math.Min(5, wordParts(0).Length)), wordParts(1).ToLower().Substring(0, 1))
        If wordParts.Count >= 3 Then ThreeWordFormat = String.Format("{0}{1}{2}", wordParts(0).ToLower().Substring(0, 1), wordParts(1).ToLower().Substring(0, 1), wordParts(2).ToLower().Substring(0, Math.Min(5, wordParts(2).Length)))
        If wordParts.Count >= 4 Then FourWordFormat = String.Format("{0}{1}{2}{3}", wordParts(0).ToLower().Substring(0, 1), wordParts(1).ToLower().Substring(0, 1), wordParts(2).ToLower().Substring(0, 1), wordParts(3).ToLower().Substring(0, Math.Min(5, wordParts(3).Length)))
        If wordParts.Count >= 5 Then FiveWordFormat = String.Format("{0}{1}{2}{3}{4}", wordParts(0).ToLower().Substring(0, 1), wordParts(1).ToLower().Substring(0, 1), wordParts(2).ToLower().Substring(0, 1), wordParts(3).ToLower().Substring(0, 1), wordParts(4).ToLower().Substring(0, Math.Min(5, wordParts(4).Length)))

        Dim FormatterText = LocalizationService.ForSection("Unattend.DisplayNameFormatter")
        btnOneWord.Text = FormatterText.Format("ContinueWith.Button", OneWordFormat)
        btnTwoWords.Text = If(wordParts.Count >= 2, FormatterText.Format("ContinueWith.Button", TwoWordFormat), FormatterText.Format("MinimumWords.Message", 2))
        btnThreeWords.Text = If(wordParts.Count >= 3, FormatterText.Format("ContinueWith.Button", ThreeWordFormat), FormatterText.Format("MinimumWords.Message", 3))
        btnFourWords.Text = If(wordParts.Count >= 4, FormatterText.Format("ContinueWith.Button", FourWordFormat), FormatterText.Format("MinimumWords.Message", 4))
        btnFiveWords.Text = If(wordParts.Count >= 5, FormatterText.Format("ContinueWith.Button", FiveWordFormat), FormatterText.Format("MinimumWords.Message", 5))

        lblSourceDispName.Text = SourceDisplayName

        If tbCustomUserFormat.Text <> "" Then
            FormattedAccountName = tbCustomUserFormat.Text
            ParseAccountTokens()
        End If
    End Sub

    Private Sub tbCustomUserFormat_TextChanged(sender As Object, e As EventArgs) Handles tbCustomUserFormat.TextChanged
        FormattedAccountName = tbCustomUserFormat.Text
        ParseAccountTokens()
    End Sub

    Private Sub SetPattern(Pattern As String)
        NameFormatter = New Regex(Pattern)
    End Sub

    Private Sub ParseAccountTokens()
        Dim expMatches As MatchCollection

        Try
            ' {rnd} keywords
            SetPattern("\{rnd\}")
            FormattedAccountName = NameFormatter.Replace(FormattedAccountName, New Random().Next(UShort.MaxValue).ToString().PadLeft(5, "0"))
            ' {rnd} keywords with custom padding chars
            SetPattern("\{rnd:(?<PaddingChar>.{1})\}")
            expMatches = NameFormatter.Matches(FormattedAccountName)
            If expMatches IsNot Nothing AndAlso expMatches.Cast(Of Match)().Any() Then
                Dim padCharacter As String = expMatches(0).Groups("PaddingChar").Value
                FormattedAccountName = NameFormatter.Replace(FormattedAccountName, New Random().Next(UShort.MaxValue).ToString().PadLeft(5, padCharacter))
            End If
            ' {rnd} keywords with no padding chars
            SetPattern("\{rnd:\}")
            FormattedAccountName = NameFormatter.Replace(FormattedAccountName, New Random().Next(UShort.MaxValue))
            ' standalone word indexes
            SetPattern("\{\d+\}")
            expMatches = NameFormatter.Matches(FormattedAccountName)
            If expMatches IsNot Nothing AndAlso expMatches.Cast(Of Match)().Any() Then
                For Each expMatch As Match In expMatches
                    Dim wordIndex As Integer = CInt(expMatch.Value.TrimStart("{").TrimEnd("}"))

                    If wordParts.Length >= wordIndex Then
                        FormattedAccountName = FormattedAccountName.Replace(expMatch.Value, wordParts(wordIndex - 1).ToLower())
                    End If
                Next
            End If
            ' Word indexes with first N letters
            SetPattern("\{\d+:\d+\}")
            expMatches = NameFormatter.Matches(FormattedAccountName)
            If expMatches IsNot Nothing AndAlso expMatches.Cast(Of Match)().Any() Then
                For Each expMatch As Match In expMatches
                    Dim targetWord As String = "",
                        expressionParts() As String = expMatch.Value.Trim("{", "}").Split(":"),
                        wordIndex As Integer = CInt(expressionParts(0)),
                        totalWordLength As Integer = CInt(expressionParts(1))

                    If wordParts.Length >= wordIndex Then targetWord = wordParts(wordIndex - 1)
                    If totalWordLength > 0 Then targetWord = targetWord.Substring(0, Math.Min(targetWord.Length, totalWordLength))

                    FormattedAccountName = FormattedAccountName.Replace(expMatch.Value, targetWord)
                Next
            End If
            ' Word indexes with N letters with a starting index
            SetPattern("\{\d+:\d+-\d+\}")
            expMatches = NameFormatter.Matches(FormattedAccountName)
            If expMatches IsNot Nothing AndAlso expMatches.Cast(Of Match)().Any() Then
                For Each expMatch As Match In expMatches
                    Dim targetWord As String = "",
                        expressionParts() As String = expMatch.Value.Trim("{", "}").Split(":"),
                        wordIndex As Integer = CInt(expressionParts(0)),
                        wordLengthParts() As String = expressionParts(1).Split("-"),
                        beginningIndex As Integer = CInt(wordLengthParts(0)),
                        characterLength As Integer = CInt(wordLengthParts(1))

                    If wordParts.Length >= wordIndex Then targetWord = wordParts(wordIndex - 1)
                    If beginningIndex > 0 AndAlso characterLength > 0 Then targetWord = targetWord.Substring(beginningIndex - 1, Math.Min(targetWord.Length - beginningIndex, characterLength))

                    FormattedAccountName = FormattedAccountName.Replace(expMatch.Value, targetWord)
                Next
            End If

            lblTargetFormattedName.Text = FormattedAccountName
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnCustomFormat_Click(sender As Object, e As EventArgs) Handles btnCustomFormat.Click
        If FormattedAccountName.Length > 20 Then
            Dim msg As String = "The specified account name contains more than 20 characters. If you continue with this name, it will be trimmed to the first 20 characters. Do you want to continue with this name?"
            If ThemedMessageBox.Show(Me, msg, Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then Exit Sub

            FormattedAccountName = FormattedAccountName.Substring(0, 20)
        End If

        Dim invalidChars As Char() = {"/", "\", "[", "]", ":", ";", "|", "=", ",", "+", "*", "?", "<", ">", Quote, "%"}
        FormattedAccountName = New String(FormattedAccountName.Where(Function(c) Not invalidChars.Contains(c)).ToArray()).TrimEnd(".")

        DialogResult = DialogResult.OK
        Close()
    End Sub
End Class
