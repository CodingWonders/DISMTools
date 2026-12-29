Imports System.Runtime.InteropServices

''' <summary>
''' Native (Win32) helpers used by the themed versions of controls that Windows draws itself
''' (text boxes, lists, combo boxes, tabs, and so on)
''' </summary>
''' <remarks>Code in this class must stay compatible with Visual Studio 2012 (VB 11)</remarks>
Friend NotInheritable Class ThemedNativeHelper

    Private Sub New()
    End Sub

#Region "Messages and constants"

    Public Const WM_PAINT As Integer = &HF
    Public Const WM_ERASEBKGND As Integer = &H14
    Public Const WM_NOTIFY As Integer = &H4E
    Public Const WM_REFLECT As Integer = &H2000
    Public Const NM_CUSTOMDRAW As Integer = -12

    Public Const EM_GETRECT As Integer = &HB2
    Public Const EM_GETFIRSTVISIBLELINE As Integer = &HCE

    Public Const CDDS_PREPAINT As Integer = &H1
    Public Const CDDS_ITEM As Integer = &H10000
    Public Const CDDS_ITEMPREPAINT As Integer = CDDS_ITEM Or CDDS_PREPAINT
    Public Const CDDS_SUBITEM As Integer = &H20000
    Public Const CDRF_DODEFAULT As Integer = &H0
    Public Const CDRF_SKIPDEFAULT As Integer = &H4
    Public Const CDRF_NOTIFYITEMDRAW As Integer = &H20
    Public Const CDRF_NOTIFYSUBITEMDRAW As Integer = &H20

    ''' <summary>The theme class for dark scroll bars, list views and tree views</summary>
    Public Const DarkExplorerTheme As String = "DarkMode_Explorer"

    ''' <summary>The theme class for light tree views (chevron expand glyphs)</summary>
    Public Const LightExplorerTheme As String = "Explorer"

    ''' <summary>The theme class for dark edit and combo box borders</summary>
    Public Const DarkCfdTheme As String = "DarkMode_CFD"

    ''' <summary>The theme class for dark list view headers</summary>
    Public Const DarkItemsViewTheme As String = "DarkMode_ItemsView"

    ''' <summary>
    ''' Whether Windows has the dark visual styles (Windows 10 1809, Windows Server 2019 and later). Older versions
    ''' ignore them, and draw list view headers in their light colors
    ''' </summary>
    Public Shared ReadOnly HasDarkStyles As Boolean = ThemedControlHelper.IsWindowsBuildOrLater(17763)

#End Region

#Region "Structures"

    <StructLayout(LayoutKind.Sequential)>
    Public Structure RECT
        Public Left As Integer
        Public Top As Integer
        Public Right As Integer
        Public Bottom As Integer

        Public Function ToRectangle() As Rectangle
            Return Rectangle.FromLTRB(Left, Top, Right, Bottom)
        End Function

        Public Shared Function FromRectangle(rect As Rectangle) As RECT
            Dim r As New RECT()
            r.Left = rect.Left
            r.Top = rect.Top
            r.Right = rect.Right
            r.Bottom = rect.Bottom
            Return r
        End Function
    End Structure

    <StructLayout(LayoutKind.Sequential)>
    Public Structure PAINTSTRUCT
        Public hdc As IntPtr
        Public fErase As Integer
        Public rcPaint As RECT
        Public fRestore As Integer
        Public fIncUpdate As Integer
        <MarshalAs(UnmanagedType.ByValArray, SizeConst:=32)>
        Public rgbReserved As Byte()
    End Structure

    <StructLayout(LayoutKind.Sequential)>
    Public Structure NMHDR
        Public hwndFrom As IntPtr
        Public idFrom As IntPtr
        Public code As Integer
    End Structure

    <StructLayout(LayoutKind.Sequential)>
    Public Structure NMCUSTOMDRAW
        Public hdr As NMHDR
        Public dwDrawStage As Integer
        Public hdc As IntPtr
        Public rc As RECT
        Public dwItemSpec As IntPtr
        Public uItemState As Integer
        Public lItemlParam As IntPtr
    End Structure

#End Region

#Region "P/Invoke"

    <DllImport("user32.dll")>
    Public Shared Function BeginPaint(hWnd As IntPtr, ByRef lpPaint As PAINTSTRUCT) As IntPtr
    End Function

    <DllImport("user32.dll")>
    Public Shared Function EndPaint(hWnd As IntPtr, ByRef lpPaint As PAINTSTRUCT) As Boolean
    End Function

    <DllImport("user32.dll", CharSet:=CharSet.Auto)>
    Public Shared Function SendMessage(hWnd As IntPtr, msg As Integer, wParam As IntPtr, lParam As IntPtr) As IntPtr
    End Function

    <DllImport("user32.dll", CharSet:=CharSet.Auto)>
    Public Shared Function SendMessage(hWnd As IntPtr, msg As Integer, wParam As IntPtr, ByRef lParam As RECT) As IntPtr
    End Function

    <DllImport("uxtheme.dll", CharSet:=CharSet.Unicode)>
    Private Shared Function SetWindowTheme(hWnd As IntPtr, pszSubAppName As String, pszSubIdList As String) As Integer
    End Function

    <DllImport("user32.dll")>
    Public Shared Function InvalidateRect(hWnd As IntPtr, lpRect As IntPtr, bErase As Boolean) As Boolean
    End Function

    <DllImport("gdi32.dll")>
    Public Shared Function SetTextColor(hdc As IntPtr, crColor As Integer) As Integer
    End Function

    <DllImport("gdi32.dll")>
    Public Shared Function SetBkColor(hdc As IntPtr, crColor As Integer) As Integer
    End Function

#End Region

#Region "Theming"

    ''' <summary>
    ''' Applies a visual style class to a window
    ''' </summary>
    ''' <param name="handle">The window handle</param>
    ''' <param name="themeClass">The class to apply. Nothing restores the default visual style</param>
    ''' <remarks>Passing empty strings for both <paramref name="themeClass"/> and <paramref name="idList"/> turns visual styles off for the window</remarks>
    Public Shared Sub ApplyWindowTheme(handle As IntPtr, themeClass As String, Optional idList As String = Nothing)
        If handle = IntPtr.Zero Then Exit Sub
        Try
            SetWindowTheme(handle, themeClass, idList)
        Catch ex As Exception
            ' Visual styles are not available (or uxtheme could not be loaded); nothing to do
        End Try
    End Sub

    ''' <summary>
    ''' Applies a dark visual style class to a control in dark themes, and restores the default one otherwise
    ''' </summary>
    ''' <param name="ctrl">The control</param>
    ''' <param name="darkThemeClass">The class to apply in dark themes</param>
    Public Shared Sub ApplyControlTheme(ctrl As Control, darkThemeClass As String)
        If Not ctrl.IsHandleCreated Then Exit Sub
        If Not ThemedControlHelper.HasTheme(ctrl) Then Exit Sub
        ApplyWindowTheme(ctrl.Handle, If(ThemedControlHelper.IsDarkMode(ctrl), darkThemeClass, Nothing))
    End Sub

    ''' <summary>
    ''' Applies a visual style class to a control: one for dark themes and another for light themes
    ''' </summary>
    Public Shared Sub ApplyControlTheme(ctrl As Control, darkThemeClass As String, lightThemeClass As String)
        If Not ctrl.IsHandleCreated Then Exit Sub
        If Not ThemedControlHelper.HasTheme(ctrl) Then Exit Sub
        ApplyWindowTheme(ctrl.Handle, If(ThemedControlHelper.IsDarkMode(ctrl), darkThemeClass, lightThemeClass))
    End Sub

    ''' <summary>
    ''' Converts a color to a Win32 COLORREF
    ''' </summary>
    Public Shared Function ToColorRef(c As Color) As Integer
        Return ColorTranslator.ToWin32(c)
    End Function

#End Region

#Region "Borders"

    Public Const WM_NCPAINT As Integer = &H85

    <DllImport("user32.dll")>
    Private Shared Function GetWindowDC(hWnd As IntPtr) As IntPtr
    End Function

    <DllImport("user32.dll")>
    Private Shared Function ReleaseDC(hWnd As IntPtr, hDC As IntPtr) As Integer
    End Function

    <DllImport("user32.dll")>
    Private Shared Function GetWindowRect(hWnd As IntPtr, ByRef lpRect As RECT) As Boolean
    End Function

    <DllImport("user32.dll")>
    Private Shared Function RedrawWindow(hWnd As IntPtr, lprcUpdate As IntPtr, hrgnUpdate As IntPtr, flags As Integer) As Boolean
    End Function

    Private Const RDW_INVALIDATE As Integer = &H1
    Private Const RDW_FRAME As Integer = &H400

    ''' <summary>
    ''' Handles WM_NCPAINT for a bordered control: Windows paints the non-client area first (borders and
    ''' scroll bars), then the border is painted again with the theme's border color
    ''' </summary>
    ''' <param name="m">The WM_NCPAINT message</param>
    ''' <param name="ctrl">The control</param>
    ''' <param name="style">The border style of the control</param>
    ''' <param name="baseWndProc">The control's base window procedure</param>
    ''' <param name="accentWhenFocused">Whether the border uses the accent color while the control has the focus</param>
    ''' <returns>True if the message was handled</returns>
    Public Shared Function HandleBorderPaint(ByRef m As Message, ctrl As Control, style As BorderStyle, baseWndProc As WndProcCallback, accentWhenFocused As Boolean) As Boolean
        If m.Msg <> WM_NCPAINT OrElse style = BorderStyle.None Then Return False
        If ThemedControlHelper.IsDesignMode(ctrl) OrElse Not ThemedControlHelper.HasTheme(ctrl) Then Return False
        PaintNonClientExceptBorder(m, ctrl, style, baseWndProc)
        Try
            PaintBorder(ctrl, style, accentWhenFocused AndAlso ctrl.Focused AndAlso ctrl.Enabled)
        Catch ex As Exception
            ' Keep the native border
        End Try
        Return True
    End Function

    Public Delegate Sub WndProcCallback(ByRef m As Message)

    Private Const RGN_AND As Integer = 1

    Private Const NULLREGION As Integer = 1

    <DllImport("gdi32.dll")>
    Private Shared Function CreateRectRgn(left As Integer, top As Integer, right As Integer, bottom As Integer) As IntPtr
    End Function

    <DllImport("gdi32.dll")>
    Private Shared Function CombineRgn(dest As IntPtr, src1 As IntPtr, src2 As IntPtr, mode As Integer) As Integer
    End Function

    <DllImport("gdi32.dll")>
    Private Shared Function DeleteObject(handle As IntPtr) As Boolean
    End Function

    ''' <summary>
    ''' Lets the control paint its non-client area (such as scroll bars), but not its border
    ''' </summary>
    ''' <remarks>
    ''' If the native border were painted first and covered afterwards, it would show for an instant on every repaint,
    ''' which looks like flicker (a white focus border, for example)
    ''' </remarks>
    Private Shared Sub PaintNonClientExceptBorder(ByRef m As Message, ctrl As Control, style As BorderStyle, baseWndProc As WndProcCallback)
        Dim windowRect As New RECT()
        If Not GetWindowRect(ctrl.Handle, windowRect) Then
            baseWndProc(m)
            Exit Sub
        End If
        Dim thickness As Integer = If(style = BorderStyle.FixedSingle, SystemInformation.BorderSize.Width, SystemInformation.Border3DSize.Width)
        Dim region As IntPtr = CreateRectRgn(windowRect.Left, windowRect.Top, windowRect.Right, windowRect.Bottom)
        Dim inside As IntPtr = CreateRectRgn(windowRect.Left + thickness, windowRect.Top + thickness, windowRect.Right - thickness, windowRect.Bottom - thickness)
        Dim originalRegion As IntPtr = m.WParam
        Try
            ' The update region (1 means the whole window), without the border
            If originalRegion.ToInt64() <> 1 AndAlso originalRegion <> IntPtr.Zero Then CombineRgn(region, region, originalRegion, RGN_AND)
            ' Nothing but the border to update
            If CombineRgn(region, region, inside, RGN_AND) = NULLREGION Then Exit Sub
            m.WParam = region
            baseWndProc(m)
        Finally
            m.WParam = originalRegion
            DeleteObject(region)
            DeleteObject(inside)
        End Try
    End Sub

    Private Shared Sub PaintBorder(ctrl As Control, style As BorderStyle, focused As Boolean)
        Dim windowRect As New RECT()
        If Not GetWindowRect(ctrl.Handle, windowRect) Then Exit Sub
        Dim bounds As New Rectangle(0, 0, windowRect.Right - windowRect.Left, windowRect.Bottom - windowRect.Top)
        If bounds.Width <= 2 OrElse bounds.Height <= 2 Then Exit Sub
        Dim thickness As Integer = If(style = BorderStyle.FixedSingle, SystemInformation.BorderSize.Width, SystemInformation.Border3DSize.Width)
        Dim hdc As IntPtr = GetWindowDC(ctrl.Handle)
        If hdc = IntPtr.Zero Then Exit Sub
        Try
            Using g As Graphics = Graphics.FromHdc(hdc)
                Dim border As Color
                If focused Then
                    border = ThemedControlHelper.AccentColor()
                ElseIf ctrl.Enabled Then
                    border = ThemedControlHelper.ControlBorder()
                Else
                    border = ThemedControlHelper.BlendColors(ThemedControlHelper.ControlBorder(), ThemedButtonPainter.EffectiveBackColor(ctrl), 0.5)
                End If
                ' Inner part of thicker (3D) borders: the control's back color
                If thickness > 1 Then
                    Using pen As New Pen(ThemedButtonPainter.EffectiveBackColor(ctrl))
                        For i As Integer = 1 To thickness - 1
                            g.DrawRectangle(pen, New Rectangle(i, i, bounds.Width - 1 - i * 2, bounds.Height - 1 - i * 2))
                        Next
                    End Using
                End If
                Using pen As New Pen(border)
                    g.DrawRectangle(pen, New Rectangle(0, 0, bounds.Width - 1, bounds.Height - 1))
                End Using
            End Using
        Finally
            ReleaseDC(ctrl.Handle, hdc)
        End Try
    End Sub

    ''' <summary>
    ''' Repaints the non-client area (border and scroll bars) of a control
    ''' </summary>
    Public Shared Sub RedrawBorder(ctrl As Control)
        If ctrl.IsHandleCreated Then RedrawWindow(ctrl.Handle, IntPtr.Zero, IntPtr.Zero, RDW_FRAME Or RDW_INVALIDATE)
    End Sub

#End Region

#Region "Combo boxes"

    <StructLayout(LayoutKind.Sequential)>
    Public Structure COMBOBOXINFO
        Public cbSize As Integer
        Public rcItem As RECT
        Public rcButton As RECT
        Public stateButton As Integer
        Public hwndCombo As IntPtr
        Public hwndItem As IntPtr
        Public hwndList As IntPtr
    End Structure

    <DllImport("user32.dll")>
    Private Shared Function GetComboBoxInfo(hwndCombo As IntPtr, ByRef pcbi As COMBOBOXINFO) As Boolean
    End Function

    ''' <summary>
    ''' Gets information about a combo box: its edit box, button and drop-down list
    ''' </summary>
    ''' <returns>The information, or Nothing (an empty structure with cbSize = 0) if it could not be obtained</returns>
    Public Shared Function GetComboInfo(handle As IntPtr) As COMBOBOXINFO
        Dim info As New COMBOBOXINFO()
        info.cbSize = Marshal.SizeOf(GetType(COMBOBOXINFO))
        If handle = IntPtr.Zero OrElse Not GetComboBoxInfo(handle, info) Then info.cbSize = 0
        Return info
    End Function

#End Region

#Region "Owner painting"

    <DllImport("user32.dll")>
    Private Shared Function GetClientRect(hWnd As IntPtr, ByRef lpRect As RECT) As Boolean
    End Function

    ''' <summary>
    ''' Gets the client rectangle of a window
    ''' </summary>
    Public Shared Function GetClientRectangle(handle As IntPtr) As Rectangle
        Dim r As New RECT()
        GetClientRect(handle, r)
        Return r.ToRectangle()
    End Function

    ''' <summary>
    ''' Handles a WM_PAINT message for any window (not only managed controls) by painting its client area with a callback
    ''' </summary>
    ''' <returns>True if painting succeeded</returns>
    Public Shared Function OwnerPaintWindow(ByRef m As Message, painter As Action(Of Graphics)) As Boolean
        Dim ps As New PAINTSTRUCT()
        Dim hdc As IntPtr = m.WParam
        Dim began As Boolean = False
        Dim succeeded As Boolean = True
        If hdc = IntPtr.Zero Then
            hdc = BeginPaint(m.HWnd, ps)
            began = True
        End If
        Try
            Dim rect As Rectangle = GetClientRectangle(m.HWnd)
            If rect.Width > 0 AndAlso rect.Height > 0 AndAlso hdc <> IntPtr.Zero Then
                Using g As Graphics = Graphics.FromHdc(hdc)
                    Using buffer As BufferedGraphics = BufferedGraphicsManager.Current.Allocate(g, rect)
                        painter(buffer.Graphics)
                        buffer.Render(g)
                    End Using
                End Using
            End If
        Catch ex As Exception
            succeeded = False
        Finally
            If began Then EndPaint(m.HWnd, ps)
        End Try
        m.Result = IntPtr.Zero
        Return succeeded
    End Function

    ''' <summary>
    ''' Paints a disabled single-line edit window (for example, the edit box of a combo box) with the theme's disabled foreground color
    ''' </summary>
    Public Shared Sub PaintDisabledSingleLineEdit(g As Graphics, handle As IntPtr, text As String, font As Font, alignment As HorizontalAlignment, rtl As Boolean, background As Color)
        Dim client As Rectangle = GetClientRectangle(handle)
        Using brush As New SolidBrush(background)
            g.FillRectangle(brush, client)
        End Using
        If String.IsNullOrEmpty(text) Then Exit Sub
        Dim formatRect As New RECT()
        SendMessage(handle, EM_GETRECT, IntPtr.Zero, formatRect)
        Dim bounds As Rectangle = formatRect.ToRectangle()
        If bounds.Width <= 0 OrElse bounds.Height <= 0 Then bounds = client
        Dim flags As TextFormatFlags = TextFormatFlags.NoPadding Or TextFormatFlags.NoPrefix Or TextFormatFlags.SingleLine Or TextFormatFlags.Top
        If rtl Then
            flags = flags Or TextFormatFlags.RightToLeft
            If alignment = HorizontalAlignment.Left Then
                alignment = HorizontalAlignment.Right
            ElseIf alignment = HorizontalAlignment.Right Then
                alignment = HorizontalAlignment.Left
            End If
        End If
        Select Case alignment
            Case HorizontalAlignment.Center
                flags = flags Or TextFormatFlags.HorizontalCenter
            Case HorizontalAlignment.Right
                flags = flags Or TextFormatFlags.Right
            Case Else
                flags = flags Or TextFormatFlags.Left
        End Select
        TextRenderer.DrawText(g, text, font, bounds, ThemedControlHelper.DisabledForeColor(), flags)
    End Sub

    ''' <summary>
    ''' Handles a WM_PAINT message by painting the whole client area with a callback, using double buffering
    ''' </summary>
    ''' <param name="m">The WM_PAINT message</param>
    ''' <param name="ctrl">The control being painted</param>
    ''' <param name="painter">The routine that paints the control</param>
    ''' <returns>True if painting succeeded. When it returns false, the caller should fall back to native painting</returns>
    Public Shared Function OwnerPaint(ByRef m As Message, ctrl As Control, painter As Action(Of Graphics)) As Boolean
        Dim ps As New PAINTSTRUCT()
        Dim hdc As IntPtr = m.WParam
        Dim began As Boolean = False
        Dim succeeded As Boolean = True
        If hdc = IntPtr.Zero Then
            hdc = BeginPaint(m.HWnd, ps)
            began = True
        End If
        Try
            Dim rect As Rectangle = ctrl.ClientRectangle
            If rect.Width > 0 AndAlso rect.Height > 0 AndAlso hdc <> IntPtr.Zero Then
                Using g As Graphics = Graphics.FromHdc(hdc)
                    Using buffer As BufferedGraphics = BufferedGraphicsManager.Current.Allocate(g, rect)
                        painter(buffer.Graphics)
                        buffer.Render(g)
                    End Using
                End Using
            End If
        Catch ex As Exception
            succeeded = False
        Finally
            If began Then EndPaint(m.HWnd, ps)
        End Try
        m.Result = IntPtr.Zero
        Return succeeded
    End Function

#End Region

#Region "Edit controls"

    ''' <summary>
    ''' Paints a disabled edit control (text box or rich text box) with the theme's disabled foreground color
    ''' </summary>
    ''' <param name="box">The text box</param>
    ''' <param name="g">The graphics surface</param>
    ''' <param name="text">The text to display (already masked for password boxes)</param>
    ''' <param name="alignment">The horizontal alignment of the text</param>
    ''' <param name="wordWrap">Whether multiline text wraps</param>
    Public Shared Sub PaintDisabledEdit(box As TextBoxBase, g As Graphics, text As String, alignment As HorizontalAlignment, wordWrap As Boolean)
        Dim client As Rectangle = box.ClientRectangle
        Using brush As New SolidBrush(ThemedButtonPainter.EffectiveBackColor(box))
            g.FillRectangle(brush, client)
        End Using
        If String.IsNullOrEmpty(text) Then Exit Sub

        Dim formatRect As New RECT()
        SendMessage(box.Handle, EM_GETRECT, IntPtr.Zero, formatRect)
        Dim bounds As Rectangle = formatRect.ToRectangle()
        If bounds.Width <= 0 OrElse bounds.Height <= 0 Then bounds = client
        Dim clipBounds As Rectangle = bounds

        Dim rtl As Boolean = (box.RightToLeft = RightToLeft.Yes)
        Dim flags As TextFormatFlags = TextFormatFlags.NoPadding Or TextFormatFlags.NoPrefix Or TextFormatFlags.Top
        If rtl Then flags = flags Or TextFormatFlags.RightToLeft
        Dim effective As HorizontalAlignment = alignment
        If rtl Then
            If alignment = HorizontalAlignment.Left Then
                effective = HorizontalAlignment.Right
            ElseIf alignment = HorizontalAlignment.Right Then
                effective = HorizontalAlignment.Left
            End If
        End If
        Select Case effective
            Case HorizontalAlignment.Center
                flags = flags Or TextFormatFlags.HorizontalCenter
            Case HorizontalAlignment.Right
                flags = flags Or TextFormatFlags.Right
            Case Else
                flags = flags Or TextFormatFlags.Left
        End Select

        If box.Multiline Then
            If wordWrap Then flags = flags Or TextFormatFlags.WordBreak Or TextFormatFlags.TextBoxControl
            Dim firstLine As Integer = SendMessage(box.Handle, EM_GETFIRSTVISIBLELINE, IntPtr.Zero, IntPtr.Zero).ToInt32()
            If firstLine > 0 Then
                Dim lineHeight As Integer = TextRenderer.MeasureText(g, "A", box.Font, New Size(Integer.MaxValue, Integer.MaxValue), TextFormatFlags.NoPadding).Height
                bounds = New Rectangle(bounds.X, bounds.Y - firstLine * lineHeight, bounds.Width, bounds.Height + firstLine * lineHeight)
            End If
            Dim oldClip As Region = g.Clip
            g.SetClip(clipBounds)
            TextRenderer.DrawText(g, text, box.Font, bounds, ThemedControlHelper.DisabledForeColor(), flags)
            g.Clip = oldClip
        Else
            flags = flags Or TextFormatFlags.SingleLine
            TextRenderer.DrawText(g, text, box.Font, bounds, ThemedControlHelper.DisabledForeColor(), flags)
        End If
    End Sub

#End Region

#Region "Custom draw"

    Public Const CDIS_SELECTED As Integer = &H1
    Public Const CDIS_HOT As Integer = &H40
    Public Const LVM_GETITEMSTATE As Integer = &H1000 + 44
    Public Const LVIS_SELECTED As Integer = &H2
    Public Const LVM_GETITEMRECT As Integer = &H1000 + 14
    Public Const LVM_SETITEMSTATE As Integer = &H1000 + 43
    Public Const LVIR_BOUNDS As Integer = 0
    Public Const LVIR_ICON As Integer = 1
    Public Const LVIR_LABEL As Integer = 2
    Public Const LVM_GETSUBITEMRECT As Integer = &H1000 + 56

    ''' <summary>
    ''' During the item pre-paint stage of a list view or tree view custom draw, replaces the native selection of the
    ''' item being drawn with custom colors
    ''' </summary>
    ''' <param name="m">The reflected WM_NOTIFY message, already processed by the control</param>
    ''' <param name="selectionBack">The background color of the selected item</param>
    ''' <param name="selectionFore">The text color of the selected item</param>
    ''' <remarks>Clearing the selected and hot states makes the control draw the item with the given colors instead of its own selection</remarks>
    Public Shared Sub OverrideSelectionColors(ByRef m As Message, selectionBack As Color, selectionFore As Color)
        Dim stateOffset As Integer = Marshal.OffsetOf(GetType(NMCUSTOMDRAW), "uItemState").ToInt32()
        Dim state As Integer = Marshal.ReadInt32(m.LParam, stateOffset)
        Marshal.WriteInt32(m.LParam, stateOffset, state And Not (CDIS_SELECTED Or CDIS_HOT))
        Dim colorOffset As Integer = Marshal.SizeOf(GetType(NMCUSTOMDRAW))
        Marshal.WriteInt32(m.LParam, colorOffset, ToColorRef(selectionFore))
        Marshal.WriteInt32(m.LParam, colorOffset + 4, ToColorRef(selectionBack))
        m.Result = New IntPtr(m.Result.ToInt64() Or CDRF_NEWFONT)
    End Sub

    Public Const CDRF_NEWFONT As Integer = &H2
    Public Const CDRF_NOTIFYPOSTPAINT As Integer = &H10
    Public Const CDDS_POSTPAINT As Integer = &H2
    Public Const SB_HORZ As Integer = 0

    <DllImport("user32.dll")>
    Public Shared Function GetScrollPos(hWnd As IntPtr, nBar As Integer) As Integer
    End Function
    Public Const LVM_GETHEADER As Integer = &H1000 + 31
    Public Const LVM_SETIMAGELIST As Integer = &H1000 + 3
    Public Const LVSIL_STATE As Integer = 2

    ''' <summary>
    ''' Reads the header of a WM_NOTIFY message
    ''' </summary>
    Public Shared Function ReadNotifyHeader(lParam As IntPtr) As NMHDR
        Return CType(Marshal.PtrToStructure(lParam, GetType(NMHDR)), NMHDR)
    End Function

    ''' <summary>
    ''' Reads the custom draw structure of an NM_CUSTOMDRAW notification
    ''' </summary>
    Public Shared Function ReadCustomDraw(lParam As IntPtr) As NMCUSTOMDRAW
        Return CType(Marshal.PtrToStructure(lParam, GetType(NMCUSTOMDRAW)), NMCUSTOMDRAW)
    End Function

    ''' <summary>
    ''' After a list view or tree view handled a reflected NM_CUSTOMDRAW notification, changes the text color of the item being drawn
    ''' </summary>
    ''' <param name="m">The reflected WM_NOTIFY message, already processed by the control</param>
    ''' <param name="ownerHandle">The handle of the list view or tree view</param>
    ''' <param name="textColor">The text color to use</param>
    ''' <remarks>NMLVCUSTOMDRAW and NMTVCUSTOMDRAW both start with NMCUSTOMDRAW followed by the text color</remarks>
    Public Shared Sub OverrideItemColors(ByRef m As Message, ownerHandle As IntPtr, textColor As Color, backColor As Color)
        If m.LParam = IntPtr.Zero Then Exit Sub
        Dim header As NMHDR = ReadNotifyHeader(m.LParam)
        If header.code <> NM_CUSTOMDRAW OrElse header.hwndFrom <> ownerHandle Then Exit Sub
        Dim draw As NMCUSTOMDRAW = ReadCustomDraw(m.LParam)
        If (draw.dwDrawStage And CDDS_ITEMPREPAINT) <> CDDS_ITEMPREPAINT Then Exit Sub
        Dim offset As Integer = Marshal.SizeOf(GetType(NMCUSTOMDRAW))
        Marshal.WriteInt32(m.LParam, offset, ToColorRef(textColor))
        Marshal.WriteInt32(m.LParam, offset + 4, ToColorRef(backColor))
        m.Result = New IntPtr(m.Result.ToInt64() Or CDRF_NEWFONT)
    End Sub

    Public Shared Sub OverrideItemTextColor(ByRef m As Message, ownerHandle As IntPtr, textColor As Color)
        If m.LParam = IntPtr.Zero Then Exit Sub
        Dim header As NMHDR = ReadNotifyHeader(m.LParam)
        If header.code <> NM_CUSTOMDRAW OrElse header.hwndFrom <> ownerHandle Then Exit Sub
        Dim draw As NMCUSTOMDRAW = ReadCustomDraw(m.LParam)
        If (draw.dwDrawStage And CDDS_ITEMPREPAINT) <> CDDS_ITEMPREPAINT Then Exit Sub
        Marshal.WriteInt32(m.LParam, Marshal.SizeOf(GetType(NMCUSTOMDRAW)), ToColorRef(textColor))
        m.Result = New IntPtr(m.Result.ToInt64() Or CDRF_NEWFONT)
    End Sub

#End Region

End Class
