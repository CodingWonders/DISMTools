Imports System.ComponentModel
Imports System.Runtime.InteropServices

''' <summary>
''' A date and time picker that uses the current theme: a rounded frame (while it is not being edited) and a calendar
''' with the theme's colors
''' </summary>
''' <remarks>
''' While the control has the focus, Windows paints it so the date fields can be edited as usual.
''' In the designer it behaves exactly like a standard date and time picker
''' </remarks>
<ToolboxItem(True)>
Public Class ThemedDateTimePicker
    Inherits DateTimePicker

    Private Const DTM_GETMONTHCAL As Integer = &H1008
    Private Const MCM_SETCOLOR As Integer = &H100A
    Private Const MCM_GETMINREQRECT As Integer = &H1009
    Private Const MCSC_BACKGROUND As Integer = 0
    Private Const MCSC_TEXT As Integer = 1
    Private Const MCSC_TITLEBK As Integer = 2
    Private Const MCSC_TITLETEXT As Integer = 3
    Private Const MCSC_MONTHBK As Integer = 4
    Private Const MCSC_TRAILINGTEXT As Integer = 5
    Private Const SWP_NOMOVE As Integer = &H2
    Private Const SWP_NOZORDER As Integer = &H4
    Private Const SWP_NOACTIVATE As Integer = &H10

    <DllImport("user32.dll")>
    Private Shared Function GetParent(hWnd As IntPtr) As IntPtr
    End Function

    <DllImport("user32.dll")>
    Private Shared Function GetWindowRect(hWnd As IntPtr, ByRef lpRect As ThemedNativeHelper.RECT) As Boolean
    End Function

    <DllImport("user32.dll")>
    Private Shared Function SetWindowPos(hWnd As IntPtr, hWndInsertAfter As IntPtr, x As Integer, y As Integer, cx As Integer, cy As Integer, uFlags As Integer) As Boolean
    End Function

    Private ReadOnly _designMode As Boolean
    Private _ownerPaintFailed As Boolean
    Private _hover As Boolean

    Public Sub New()
        MyBase.New()
        _designMode = (LicenseManager.UsageMode = LicenseUsageMode.Designtime)
    End Sub

#Region "Closed state"

    Private Function ShouldPaint() As Boolean
        If _designMode OrElse _ownerPaintFailed OrElse Focused OrElse ShowCheckBox Then Return False
        Return ThemedControlHelper.HasTheme(Me)
    End Function

    Protected Overrides Sub WndProc(ByRef m As Message)
        If m.Msg = ThemedNativeHelper.WM_PAINT AndAlso ShouldPaint() Then
            If Not ThemedNativeHelper.OwnerPaint(m, Me, AddressOf PaintClosed) Then
                _ownerPaintFailed = True
                Invalidate()
            End If
            Exit Sub
        End If
        MyBase.WndProc(m)
    End Sub

    Private Sub PaintClosed(g As Graphics)
        Dim theme As Theme = ThemedControlHelper.GetTheme()
        Dim face As Color = If(theme IsNot Nothing, theme.SectionBackgroundColor, ThemedControlHelper.ControlFace())
        Dim faceRect As Rectangle = ThemedButtonPainter.PaintInputFrame(Me, g, ClientRectangle, face, False, _hover AndAlso Enabled)
        Dim buttonWidth As Integer = SystemInformation.VerticalScrollBarWidth
        Dim rtl As Boolean = (RightToLeft = RightToLeft.Yes AndAlso RightToLeftLayout)
        Dim buttonRect As New Rectangle(If(rtl, faceRect.X + 1, faceRect.Right - buttonWidth), faceRect.Y + 1, buttonWidth - 1, faceRect.Height - 1)
        Dim textRect As New Rectangle(If(rtl, buttonRect.Right, faceRect.X + ThemedControlHelper.ScaleForDpi(4, g)), faceRect.Y,
                                      faceRect.Width - buttonWidth - ThemedControlHelper.ScaleForDpi(4, g), faceRect.Height)
        Dim textColor As Color = If(Enabled, ThemedControlHelper.ThemeForeColor(), ThemedControlHelper.DisabledForeColor())
        Dim flags As TextFormatFlags = TextFormatFlags.NoPrefix Or TextFormatFlags.SingleLine Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPadding
        flags = flags Or If(rtl, TextFormatFlags.Right Or TextFormatFlags.RightToLeft, TextFormatFlags.Left)
        TextRenderer.DrawText(g, Text, Font, textRect, textColor, flags)
        If ShowUpDown Then
            Dim half As Integer = buttonRect.Height \ 2
            ThemedButtonPainter.DrawChevron(g, New Rectangle(buttonRect.X, buttonRect.Y, buttonRect.Width, half), textColor, False, 7)
            ThemedButtonPainter.DrawChevron(g, New Rectangle(buttonRect.X, buttonRect.Y + half, buttonRect.Width, buttonRect.Height - half), textColor, True, 7)
        Else
            ThemedButtonPainter.DrawChevron(g, buttonRect, textColor, True)
        End If
    End Sub

    Protected Overrides Sub OnGotFocus(e As EventArgs)
        MyBase.OnGotFocus(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnLostFocus(e As EventArgs)
        MyBase.OnLostFocus(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        _hover = True
        MyBase.OnMouseEnter(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        _hover = False
        MyBase.OnMouseLeave(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        MyBase.OnEnabledChanged(e)
        Invalidate()
    End Sub

#End Region

#Region "Calendar"

    ''' <summary>
    ''' Gives the drop-down calendar the theme's colors. The calendar only honors its colors without visual styles,
    ''' so they are removed from it, and its window is resized to the size the calendar then needs
    ''' </summary>
    Protected Overrides Sub OnDropDown(eventargs As EventArgs)
        MyBase.OnDropDown(eventargs)
        If _designMode OrElse Not ThemedControlHelper.HasTheme(Me) Then Exit Sub
        Try
            Dim calendar As IntPtr = ThemedNativeHelper.SendMessage(Handle, DTM_GETMONTHCAL, IntPtr.Zero, IntPtr.Zero)
            If calendar = IntPtr.Zero Then Exit Sub
            Dim theme As Theme = ThemedControlHelper.GetTheme()
            Dim back As Color = theme.SectionBackgroundColor
            ThemedNativeHelper.ApplyWindowTheme(calendar, "", "")
            SetCalendarColor(calendar, MCSC_BACKGROUND, back)
            SetCalendarColor(calendar, MCSC_MONTHBK, back)
            SetCalendarColor(calendar, MCSC_TEXT, theme.ForegroundColor)
            SetCalendarColor(calendar, MCSC_TITLEBK, ThemedControlHelper.AccentColor())
            SetCalendarColor(calendar, MCSC_TITLETEXT, ThemedControlHelper.GlyphForeground())
            SetCalendarColor(calendar, MCSC_TRAILINGTEXT, ThemedControlHelper.DisabledForeColor())

            Dim required As New ThemedNativeHelper.RECT()
            ThemedNativeHelper.SendMessage(calendar, MCM_GETMINREQRECT, IntPtr.Zero, required)
            Dim width As Integer = required.Right - required.Left
            Dim height As Integer = required.Bottom - required.Top
            If width <= 0 OrElse height <= 0 Then Exit Sub
            Dim calendarRect, popupRect As ThemedNativeHelper.RECT
            GetWindowRect(calendar, calendarRect)
            Dim popup As IntPtr = GetParent(calendar)
            SetWindowPos(calendar, IntPtr.Zero, 0, 0, width, height, SWP_NOMOVE Or SWP_NOZORDER Or SWP_NOACTIVATE)
            If popup <> IntPtr.Zero AndAlso popup <> Handle Then
                GetWindowRect(popup, popupRect)
                Dim extraWidth As Integer = (popupRect.Right - popupRect.Left) - (calendarRect.Right - calendarRect.Left)
                Dim extraHeight As Integer = (popupRect.Bottom - popupRect.Top) - (calendarRect.Bottom - calendarRect.Top)
                SetWindowPos(popup, IntPtr.Zero, 0, 0, width + extraWidth, height + extraHeight, SWP_NOMOVE Or SWP_NOZORDER Or SWP_NOACTIVATE)
            End If
        Catch ex As Exception
            ' Keep the standard calendar
        End Try
    End Sub

    Private Shared Sub SetCalendarColor(calendar As IntPtr, part As Integer, color As Color)
        ThemedNativeHelper.SendMessage(calendar, MCM_SETCOLOR, New IntPtr(part), New IntPtr(ThemedNativeHelper.ToColorRef(color)))
    End Sub

#End Region

End Class
