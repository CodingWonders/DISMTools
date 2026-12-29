Imports System.Media
Imports System.Runtime.InteropServices
Imports System.Text

''' <summary>
''' The dialog shown by <see cref="ThemedMessageBox"/>. It follows the layout of the Windows message box, using the current theme
''' </summary>
''' <remarks>Code in this class must stay compatible with Visual Studio 2012 (VB 11). It is built in code, so it has no designer</remarks>
<System.ComponentModel.DesignerCategory("Code")>
Friend Class ThemedMessageBoxForm
    Inherits Form

    <DllImport("user32.dll", CharSet:=CharSet.Unicode)>
    Private Shared Function MB_GetString(wBtn As Integer) As IntPtr
    End Function

    Private Const SIID_HELP As Integer = 23
    Private Const SIID_WARNING As Integer = 78
    Private Const SIID_INFO As Integer = 79
    Private Const SIID_ERROR As Integer = 80
    Private Const SHGSI_ICONLOCATION As UInteger = 0

    <StructLayout(LayoutKind.Sequential, CharSet:=CharSet.Unicode)>
    Private Structure SHSTOCKICONINFO
        Public cbSize As UInteger
        Public hIcon As IntPtr
        Public iSysImageIndex As Integer
        Public iIcon As Integer
        <MarshalAs(UnmanagedType.ByValTStr, SizeConst:=260)>
        Public szPath As String
    End Structure

    <DllImport("shell32.dll", CharSet:=CharSet.Unicode)>
    Private Shared Function SHGetStockIconInfo(siid As Integer, uFlags As UInteger, ByRef psii As SHSTOCKICONINFO) As Integer
    End Function

    <DllImport("shell32.dll", CharSet:=CharSet.Unicode)>
    Private Shared Function SHDefExtractIcon(pszIconFile As String, iIndex As Integer, uFlags As UInteger, ByRef phiconLarge As IntPtr, phiconSmall As IntPtr, nIconSize As UInteger) As Integer
    End Function

    <DllImport("user32.dll")>
    Private Shared Function DestroyIcon(hIcon As IntPtr) As Boolean
    End Function

    Private Const CS_NOCLOSE As Integer = &H200

    Private ReadOnly _message As String
    Private ReadOnly _buttons As MessageBoxButtons
    Private ReadOnly _icon As MessageBoxIcon
    Private ReadOnly _canClose As Boolean
    Private ReadOnly _isDark As Boolean
    Private ReadOnly _buttonList As New List(Of ThemedButton)
    Private _defaultButton As ThemedButton
    Private _iconImage As Bitmap

    ''' <summary>
    ''' Creates a themed message box dialog
    ''' </summary>
    ''' <param name="message">The message to show</param>
    ''' <param name="caption">The title of the dialog</param>
    ''' <param name="buttons">The buttons to show</param>
    ''' <param name="icon">The icon to show</param>
    ''' <param name="defaultButton">The default button</param>
    ''' <param name="rtlReading">Whether to use a right-to-left reading order</param>
    ''' <param name="rightAlign">Whether to right-align the message</param>
    Public Sub New(message As String, caption As String, buttons As MessageBoxButtons, icon As MessageBoxIcon,
                   defaultButton As MessageBoxDefaultButton, rtlReading As Boolean, rightAlign As Boolean)
        MyBase.New()
        _message = If(message, "")
        _buttons = buttons
        _icon = icon
        _canClose = (buttons = MessageBoxButtons.OK OrElse buttons = MessageBoxButtons.OKCancel OrElse
                     buttons = MessageBoxButtons.YesNoCancel OrElse buttons = MessageBoxButtons.RetryCancel)

        Dim theme As Theme = ThemedControlHelper.GetTheme()
        Dim contentBack As Color = SystemColors.Window
        Dim footerBack As Color = SystemColors.Control
        Dim textColor As Color = SystemColors.ControlText
        If theme IsNot Nothing Then
            _isDark = theme.IsDark
            contentBack = theme.SectionBackgroundColor
            footerBack = theme.BackgroundColor
            textColor = theme.ForegroundColor
        End If

        SuspendLayout()
        ' The layout below is computed in physical pixels at the system DPI, so the form is declared as designed at that
        ' DPI: AutoScaleMode.Dpi then has nothing left to scale
        Using g As Graphics = Graphics.FromHwnd(IntPtr.Zero)
            AutoScaleDimensions = New SizeF(g.DpiX, g.DpiY)
        End Using
        AutoScaleMode = AutoScaleMode.Dpi
        Font = SystemFonts.MessageBoxFont
        Text = If(caption, "")
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        ShowIcon = False
        ShowInTaskbar = False
        KeyPreview = True
        BackColor = footerBack
        ForeColor = textColor
        If rtlReading Then RightToLeft = RightToLeft.Yes

        Using g As Graphics = Graphics.FromHwnd(IntPtr.Zero)
            BuildLayout(g, contentBack, footerBack, textColor, defaultButton, rightAlign)
        End Using
        ResumeLayout(False)
    End Sub

    Private Shared Function S(value As Integer, g As Graphics) As Integer
        Return WindowHelper.ScaleLogical(value)
    End Function

#Region "Layout"

    Private Sub BuildLayout(g As Graphics, contentBack As Color, footerBack As Color, foreColor As Color,
                            defaultButton As MessageBoxDefaultButton, rightAlign As Boolean)
        Dim margin As Integer = S(22, g)
        Dim iconGap As Integer = S(12, g)
        Dim maxTextWidth As Integer = S(440, g)
        Dim buttonHeight As Integer = S(26, g)
        Dim buttonMinWidth As Integer = S(84, g)
        Dim buttonSpacing As Integer = S(8, g)
        Dim footerPadding As Integer = S(12, g)
        Dim footerHeight As Integer = buttonHeight + footerPadding * 2
        Dim workingArea As Rectangle = Screen.FromPoint(Cursor.Position).WorkingArea

        ' Icon
        Dim iconSide As Integer = 0
        Dim systemIcon As Icon = GetSystemIcon(_icon)
        If systemIcon IsNot Nothing Then
            iconSide = S(32, g)
            _iconImage = LoadStockIcon(_icon, iconSide)
            If _iconImage Is Nothing Then
                Using sized As New Icon(systemIcon, New Size(iconSide, iconSide))
                    _iconImage = sized.ToBitmap()
                End Using
            End If
        End If

        ' Message
        ' A label says how much room it needs: it adds a margin around the text, and a text measured without
        ' that margin can wrap once more than expected and lose its last lines
        Dim textSize As Size
        Using probe As New Label() With {.Font = Font, .Text = _message, .UseMnemonic = False}
            textSize = probe.GetPreferredSize(New Size(maxTextWidth, 0))
        End Using
        textSize.Width += S(4, g)

        ' Buttons
        Dim captions As String() = GetButtonCaptions(_buttons)
        Dim results As DialogResult() = GetButtonResults(_buttons)
        Dim buttonsWidth As Integer = footerPadding * 2
        Dim buttonWidths As New List(Of Integer)
        For Each caption As String In captions
            Dim width As Integer = Math.Max(buttonMinWidth, TextRenderer.MeasureText(g, caption.Replace("&", ""), Font).Width + S(24, g))
            buttonWidths.Add(width)
            buttonsWidth += width
        Next
        buttonsWidth += buttonSpacing * Math.Max(0, captions.Length - 1)

        ' Overall size
        Dim captionWidth As Integer = TextRenderer.MeasureText(g, Text, SystemFonts.CaptionFont).Width + S(90, g)
        Dim contentWidth As Integer = margin * 2 + textSize.Width + If(iconSide > 0, iconSide + iconGap, 0)
        Dim contentHeight As Integer = margin * 2 + Math.Max(iconSide, textSize.Height)
        Dim maxContentHeight As Integer = Math.Max(S(120, g), CInt(workingArea.Height * 0.7) - footerHeight)
        Dim scrolls As Boolean = (contentHeight > maxContentHeight)
        If scrolls Then contentWidth += SystemInformation.VerticalScrollBarWidth
        Dim clientWidth As Integer = Math.Max(S(240, g), Math.Max(contentWidth, Math.Max(buttonsWidth, captionWidth)))
        clientWidth = Math.Min(clientWidth, CInt(workingArea.Width * 0.9))
        Dim visibleContentHeight As Integer = Math.Min(contentHeight, maxContentHeight)

        ' Content area
        Dim content As New Panel()
        content.BackColor = contentBack
        content.ForeColor = foreColor
        content.Location = New Point(0, 0)
        content.Size = New Size(clientWidth, visibleContentHeight)
        content.AutoScroll = scrolls
        content.TabStop = False

        Dim textTop As Integer = margin
        Dim iconTop As Integer = margin
        If iconSide > textSize.Height Then textTop = margin + (iconSide - textSize.Height) \ 2
        If textSize.Height > iconSide AndAlso Not scrolls Then iconTop = margin

        Dim textLeft As Integer = margin
        If _iconImage IsNot Nothing Then
            Dim iconBox As New PictureBox()
            iconBox.Image = _iconImage
            iconBox.SizeMode = PictureBoxSizeMode.Zoom
            iconBox.Size = New Size(iconSide, iconSide)
            iconBox.BackColor = contentBack
            iconBox.TabStop = False
            If RightToLeft = RightToLeft.Yes Then
                iconBox.Location = New Point(clientWidth - margin - iconSide, iconTop)
            Else
                iconBox.Location = New Point(margin, iconTop)
                textLeft = margin + iconSide + iconGap
            End If
            content.Controls.Add(iconBox)
        End If

        Dim messageLabel As New ThemedLabel()
        messageLabel.AutoSize = False
        messageLabel.UseMnemonic = False
        messageLabel.BackColor = contentBack
        messageLabel.ForeColor = foreColor
        messageLabel.Font = Font
        messageLabel.Text = _message
        messageLabel.TextAlign = If(rightAlign OrElse RightToLeft = RightToLeft.Yes, ContentAlignment.TopRight, ContentAlignment.TopLeft)
        Dim labelWidth As Integer = clientWidth - textLeft - margin - If(_iconImage IsNot Nothing AndAlso RightToLeft = RightToLeft.Yes, iconSide + iconGap, 0) - If(scrolls, SystemInformation.VerticalScrollBarWidth, 0)
        messageLabel.Size = New Size(Math.Max(textSize.Width, labelWidth), textSize.Height)
        If RightToLeft = RightToLeft.Yes Then
            messageLabel.Location = New Point(margin, textTop)
        Else
            messageLabel.Location = New Point(textLeft, textTop)
        End If
        content.Controls.Add(messageLabel)
        If scrolls Then
            ' Keeps a bottom margin below the text when scrolling
            Dim spacer As New Control()
            spacer.Size = New Size(1, margin)
            spacer.Location = New Point(0, textTop + textSize.Height)
            spacer.TabStop = False
            content.Controls.Add(spacer)
        End If

        ' Footer with the buttons, right-aligned (left-aligned for right-to-left reading)
        Dim footer As New Panel()
        footer.BackColor = footerBack
        footer.ForeColor = foreColor
        footer.Location = New Point(0, visibleContentHeight)
        footer.Size = New Size(clientWidth, footerHeight)

        Dim x As Integer = clientWidth - footerPadding
        For i As Integer = captions.Length - 1 To 0 Step -1
            x -= buttonWidths(i)
            Dim btn As New ThemedButton()
            btn.Text = captions(i)
            btn.DialogResult = results(i)
            btn.FlatStyle = FlatStyle.Standard
            btn.UseVisualStyleBackColor = True
            btn.Font = Font
            btn.Size = New Size(buttonWidths(i), buttonHeight)
            btn.Location = New Point(x, footerPadding)
            btn.TabIndex = i
            _buttonList.Insert(0, btn)
            x -= buttonSpacing
        Next
        If RightToLeft = RightToLeft.Yes Then
            For Each btn As ThemedButton In _buttonList
                btn.Location = New Point(clientWidth - btn.Right, btn.Top)
            Next
        End If
        For Each btn As ThemedButton In _buttonList
            footer.Controls.Add(btn)
        Next

        Controls.Add(content)
        Controls.Add(footer)
        ClientSize = New Size(clientWidth, visibleContentHeight + footerHeight)

        ' Default and cancel buttons
        Dim defaultIndex As Integer = 0
        If defaultButton = MessageBoxDefaultButton.Button2 Then defaultIndex = 1
        If defaultButton = MessageBoxDefaultButton.Button3 Then defaultIndex = 2
        If defaultIndex >= _buttonList.Count Then defaultIndex = 0
        _defaultButton = _buttonList(defaultIndex)
        AcceptButton = _defaultButton
        For Each btn As ThemedButton In _buttonList
            If btn.DialogResult = DialogResult.Cancel Then CancelButton = btn
        Next
        If _buttons = MessageBoxButtons.OK Then CancelButton = _buttonList(0)
    End Sub

    ''' <summary>
    ''' Loads the icon Windows currently uses for a message box icon type (the modern stock icons on Windows 10 and 11),
    ''' extracted at an exact pixel size so it stays sharp at any DPI
    ''' </summary>
    ''' <param name="icon">The message box icon type</param>
    ''' <param name="size">The size of the icon, in pixels</param>
    ''' <returns>The icon as a bitmap, or Nothing if it could not be loaded</returns>
    Private Shared Function LoadStockIcon(icon As MessageBoxIcon, size As Integer) As Bitmap
        Dim stockId As Integer
        Select Case icon
            Case MessageBoxIcon.Error
                stockId = SIID_ERROR
            Case MessageBoxIcon.Question
                stockId = SIID_HELP
            Case MessageBoxIcon.Warning
                stockId = SIID_WARNING
            Case MessageBoxIcon.Information
                stockId = SIID_INFO
            Case Else
                Return Nothing
        End Select
        Try
            Dim info As New SHSTOCKICONINFO()
            info.cbSize = CUInt(Marshal.SizeOf(GetType(SHSTOCKICONINFO)))
            If SHGetStockIconInfo(stockId, SHGSI_ICONLOCATION, info) <> 0 Then Return Nothing
            If String.IsNullOrEmpty(info.szPath) Then Return Nothing
            Dim hIcon As IntPtr = IntPtr.Zero
            If SHDefExtractIcon(info.szPath, info.iIcon, 0, hIcon, IntPtr.Zero, CUInt(size And &HFFFF)) <> 0 OrElse hIcon = IntPtr.Zero Then Return Nothing
            Try
                Using extracted As System.Drawing.Icon = System.Drawing.Icon.FromHandle(hIcon)
                    Return extracted.ToBitmap()
                End Using
            Finally
                DestroyIcon(hIcon)
            End Try
        Catch ex As Exception
            ' Stock icons are not available (Windows Vista or older); the caller falls back to SystemIcons
            Return Nothing
        End Try
    End Function

    Private Shared Function GetSystemIcon(icon As MessageBoxIcon) As Icon
        Select Case icon
            Case MessageBoxIcon.Error
                Return SystemIcons.Error
            Case MessageBoxIcon.Question
                Return SystemIcons.Question
            Case MessageBoxIcon.Warning
                Return SystemIcons.Warning
            Case MessageBoxIcon.Information
                Return SystemIcons.Information
        End Select
        Return Nothing
    End Function

    Private Shared Function GetButtonResults(buttons As MessageBoxButtons) As DialogResult()
        Select Case buttons
            Case MessageBoxButtons.OKCancel
                Return New DialogResult() {DialogResult.OK, DialogResult.Cancel}
            Case MessageBoxButtons.AbortRetryIgnore
                Return New DialogResult() {DialogResult.Abort, DialogResult.Retry, DialogResult.Ignore}
            Case MessageBoxButtons.YesNoCancel
                Return New DialogResult() {DialogResult.Yes, DialogResult.No, DialogResult.Cancel}
            Case MessageBoxButtons.YesNo
                Return New DialogResult() {DialogResult.Yes, DialogResult.No}
            Case MessageBoxButtons.RetryCancel
                Return New DialogResult() {DialogResult.Retry, DialogResult.Cancel}
        End Select
        Return New DialogResult() {DialogResult.OK}
    End Function

    Private Shared Function GetButtonCaptions(buttons As MessageBoxButtons) As String()
        Dim results As DialogResult() = GetButtonResults(buttons)
        Dim captions(results.Length - 1) As String
        For i As Integer = 0 To results.Length - 1
            captions(i) = GetButtonCaption(results(i))
        Next
        Return captions
    End Function

    ''' <summary>
    ''' Gets the caption of a message box button, in the language of the program
    ''' </summary>
    Private Shared Function GetButtonCaption(result As DialogResult) As String
        Dim captions As SectionLocalizer = LocalizationService.ForSection("MessageBox")
        Select Case result
            Case DialogResult.Cancel
                Return captions("Cancel.Button")
            Case DialogResult.Abort
                Return captions("Abort.Button")
            Case DialogResult.Retry
                Return captions("Retry.Button")
            Case DialogResult.Ignore
                Return captions("Ignore.Button")
            Case DialogResult.Yes
                Return captions("Yes.Button")
            Case DialogResult.No
                Return captions("No.Button")
        End Select
        Return captions("OK.Button")
    End Function

#End Region

#Region "Behavior"

    Protected Overrides ReadOnly Property CreateParams As CreateParams
        Get
            Dim cp As CreateParams = MyBase.CreateParams
            If Not _canClose Then cp.ClassStyle = cp.ClassStyle Or CS_NOCLOSE
            Return cp
        End Get
    End Property

    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        Try
            WindowHelper.ToggleDarkTitleBar(Handle, _isDark)
        Catch ex As Exception
        End Try
    End Sub

    Protected Overrides Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        If _defaultButton IsNot Nothing Then
            ActiveControl = _defaultButton
            _defaultButton.Focus()
        End If
        PlaySound()
    End Sub

    Private Sub PlaySound()
        Try
            Select Case _icon
                Case MessageBoxIcon.Error
                    SystemSounds.Hand.Play()
                Case MessageBoxIcon.Question
                    SystemSounds.Question.Play()
                Case MessageBoxIcon.Warning
                    SystemSounds.Exclamation.Play()
                Case MessageBoxIcon.Information
                    SystemSounds.Asterisk.Play()
                Case Else
                    SystemSounds.Beep.Play()
            End Select
        Catch ex As Exception
        End Try
    End Sub

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        If e.CloseReason = CloseReason.UserClosing AndAlso Not _canClose AndAlso DialogResult = DialogResult.None Then
            e.Cancel = True
        ElseIf _buttons = MessageBoxButtons.OK Then
            DialogResult = DialogResult.OK
        End If
        MyBase.OnFormClosing(e)
    End Sub

    Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
        If e.Control AndAlso (e.KeyCode = Keys.C OrElse e.KeyCode = Keys.Insert) Then
            CopyToClipboard()
            e.Handled = True
        End If
        MyBase.OnKeyDown(e)
    End Sub

    ''' <summary>
    ''' Copies the message box contents to the clipboard, in the same format as the Windows message box
    ''' </summary>
    Private Sub CopyToClipboard()
        Const separator As String = "---------------------------"
        Dim sb As New StringBuilder()
        sb.AppendLine(separator)
        sb.AppendLine(Text)
        sb.AppendLine(separator)
        sb.AppendLine(_message)
        sb.AppendLine(separator)
        For Each btn As ThemedButton In _buttonList
            sb.Append(btn.Text.Replace("&", "")).Append("   ")
        Next
        sb.AppendLine()
        sb.AppendLine(separator)
        Try
            Clipboard.SetText(sb.ToString())
        Catch ex As Exception
        End Try
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso _iconImage IsNot Nothing Then
            _iconImage.Dispose()
            _iconImage = Nothing
        End If
        MyBase.Dispose(disposing)
    End Sub

#End Region

End Class
