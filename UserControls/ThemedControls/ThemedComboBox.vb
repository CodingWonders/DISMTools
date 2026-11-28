Imports System.ComponentModel

''' <summary>
''' A combo box that uses the current theme: a rounded frame and arrow, a drop-down list with an accent selection (and
''' dark scroll bars in dark themes), and the theme's disabled foreground color when disabled
''' </summary>
''' <remarks>
''' At run time, combo boxes with DrawMode = Normal switch to OwnerDrawFixed so their list items can be painted with theme
''' colors. In the designer it behaves exactly like a standard combo box
''' </remarks>
<ToolboxItem(True)>
Public Class ThemedComboBox
    Inherits ComboBox

    Private ReadOnly _designMode As Boolean
    Private _themedDrawing As Boolean
    Private _ownerPaintFailed As Boolean
    Private _hover As Boolean
    Private _editSubclass As ThemedEditSubclass

    Public Sub New()
        MyBase.New()
        _designMode = (LicenseManager.UsageMode = LicenseUsageMode.Designtime)
    End Sub

#Region "Handle and theme"

    Protected Overrides Sub CreateHandle()
        ' Done here, right before the handle is created, because designer code adds controls to their containers
        ' before setting their properties
        If Not _designMode AndAlso Not ThemedControlHelper.IsDesignMode(Me) AndAlso DrawMode = DrawMode.Normal Then
            ' Note: ItemHeight must not be set here; for owner-drawn combo boxes it creates the handle
            DrawMode = DrawMode.OwnerDrawFixed
            _themedDrawing = True
        End If
        MyBase.CreateHandle()
    End Sub

    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        If _designMode OrElse ThemedControlHelper.IsDesignMode(Me) Then Exit Sub
        Dim info As ThemedNativeHelper.COMBOBOXINFO = ThemedNativeHelper.GetComboInfo(Handle)
        If info.cbSize <> 0 AndAlso info.hwndItem <> IntPtr.Zero AndAlso info.hwndItem <> Handle Then
            _editSubclass = New ThemedEditSubclass(Me, AddressOf PaintDisabledEdit)
            _editSubclass.AssignHandle(info.hwndItem)
        End If
        ApplyNativeTheme()
    End Sub

    Protected Overrides Sub OnHandleDestroyed(e As EventArgs)
        If _editSubclass IsNot Nothing Then
            _editSubclass.ReleaseHandle()
            _editSubclass = Nothing
        End If
        MyBase.OnHandleDestroyed(e)
    End Sub

    Private Sub ApplyNativeTheme()
        If _designMode OrElse Not IsHandleCreated Then Exit Sub
        If Not ThemedControlHelper.HasTheme(Me) Then Exit Sub
        ' The combo box itself is not given a dark visual style: its frame is painted by PaintFrame, and the dark
        ' text box style keeps the edit box's text highlighted after it loses the focus
        Dim info As ThemedNativeHelper.COMBOBOXINFO = ThemedNativeHelper.GetComboInfo(Handle)
        If info.cbSize <> 0 AndAlso info.hwndList <> IntPtr.Zero Then
            ThemedNativeHelper.ApplyWindowTheme(info.hwndList, If(ThemedControlHelper.IsDarkMode(Me), ThemedNativeHelper.DarkExplorerTheme, Nothing))
        End If
    End Sub

    Protected Overrides Sub OnBackColorChanged(e As EventArgs)
        MyBase.OnBackColorChanged(e)
        ApplyNativeTheme()
    End Sub

    Private Sub PaintDisabledEdit(g As Graphics)
        Dim info As ThemedNativeHelper.COMBOBOXINFO = ThemedNativeHelper.GetComboInfo(Handle)
        If info.cbSize = 0 Then Exit Sub
        ThemedNativeHelper.PaintDisabledSingleLineEdit(g, info.hwndItem, Text, Font, HorizontalAlignment.Left,
                                                        RightToLeft = RightToLeft.Yes, ThemedButtonPainter.EffectiveBackColor(Me))
    End Sub

#End Region

#Region "Frame painting"

    Private Function ShouldPaintFrame() As Boolean
        If _designMode OrElse _ownerPaintFailed Then Return False
        Return ThemedControlHelper.HasTheme(Me)
    End Function

    Protected Overrides Sub WndProc(ByRef m As Message)
        If m.Msg = ThemedNativeHelper.WM_PAINT AndAlso ShouldPaintFrame() Then
            If Not ThemedNativeHelper.OwnerPaint(m, Me, AddressOf PaintFrame) Then
                _ownerPaintFailed = True
                Invalidate()
            End If
            Exit Sub
        End If
        MyBase.WndProc(m)
    End Sub

    ''' <summary>
    ''' Paints the frame and drop-down arrow of the combo box (the edit box is a separate window, painted by Windows)
    ''' </summary>
    Private Sub PaintFrame(g As Graphics)
        Dim info As ThemedNativeHelper.COMBOBOXINFO = ThemedNativeHelper.GetComboInfo(Handle)
        Dim face As Color = ThemedButtonPainter.EffectiveBackColor(Me)
        Dim faceRect As Rectangle = ThemedButtonPainter.PaintInputFrame(Me, g, ClientRectangle, face, (ContainsFocus OrElse DroppedDown) AndAlso Enabled, _hover AndAlso Enabled)

        ' Arrow button
        Dim buttonRect As Rectangle
        If info.cbSize <> 0 Then
            buttonRect = info.rcButton.ToRectangle()
        Else
            Dim width As Integer = SystemInformation.VerticalScrollBarWidth
            buttonRect = New Rectangle(If(RightToLeft = RightToLeft.Yes, 1, ClientSize.Width - width - 1), 1, width, ClientSize.Height - 2)
        End If
        If Enabled AndAlso (DroppedDown OrElse _hover) Then
            Dim buttonFace As Color = If(DroppedDown, ThemedControlHelper.ControlFacePressed(), ThemedControlHelper.ControlFaceHover())
            Dim inner As Rectangle = Rectangle.Inflate(buttonRect, -1, -1)
            Using path As Drawing2D.GraphicsPath = ThemedControlHelper.RoundedRect(inner, ThemedControlHelper.ScaleForDpi(2, g))
                Dim oldMode As Drawing2D.SmoothingMode = g.SmoothingMode
                g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
                Using brush As New SolidBrush(buttonFace)
                    g.FillPath(brush, path)
                End Using
                g.SmoothingMode = oldMode
            End Using
        End If
        Dim arrowColor As Color = If(Enabled, ThemedControlHelper.ThemeForeColor(), ThemedControlHelper.DisabledForeColor())
        ThemedButtonPainter.DrawChevron(g, buttonRect, arrowColor, True)

        ' Drop-down lists have no edit box: their text is painted here
        If DropDownStyle = ComboBoxStyle.DropDownList AndAlso info.cbSize <> 0 Then
            Dim itemRect As Rectangle = info.rcItem.ToRectangle()
            Dim textColor As Color = If(Enabled, ThemedControlHelper.ThemeForeColor(), ThemedControlHelper.DisabledForeColor())
            Dim flags As TextFormatFlags = TextFormatFlags.NoPrefix Or TextFormatFlags.SingleLine Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis
            If RightToLeft = RightToLeft.Yes Then flags = flags Or TextFormatFlags.Right Or TextFormatFlags.RightToLeft
            TextRenderer.DrawText(g, Text, Font, itemRect, textColor, flags)
        End If
    End Sub

#End Region

#Region "List items"

    Protected Overrides Sub OnDrawItem(e As DrawItemEventArgs)
        If _themedDrawing Then
            Try
                DrawListItem(e)
            Catch ex As Exception
                e.DrawBackground()
            End Try
        End If
        MyBase.OnDrawItem(e)
    End Sub

    Private Sub DrawListItem(e As DrawItemEventArgs)
        Dim g As Graphics = e.Graphics
        Dim dark As Boolean = ThemedControlHelper.HasTheme(Me)
        Dim back As Color = ThemedButtonPainter.EffectiveBackColor(Me)
        Dim selected As Boolean = (e.State And DrawItemState.Selected) = DrawItemState.Selected AndAlso e.Index >= 0
        Dim isEditPortion As Boolean = (e.State And DrawItemState.ComboBoxEdit) = DrawItemState.ComboBoxEdit
        Dim itemBack As Color = back
        Dim textColor As Color = If(dark, ThemedControlHelper.ThemeForeColor(), ForeColor)
        If selected AndAlso Not (isEditPortion AndAlso dark) Then
            If dark Then
                ThemedControlHelper.GetSelectionColors(back, True, Enabled, itemBack, textColor)
            Else
                itemBack = SystemColors.Highlight
                textColor = SystemColors.HighlightText
            End If
        End If
        If Not Enabled Then textColor = If(ThemedControlHelper.HasTheme(Me), ThemedControlHelper.DisabledForeColor(), SystemColors.GrayText)

        Using brush As New SolidBrush(itemBack)
            g.FillRectangle(brush, e.Bounds)
        End Using
        If e.Index < 0 OrElse e.Index >= Items.Count Then Exit Sub
        Dim flags As TextFormatFlags = TextFormatFlags.NoPrefix Or TextFormatFlags.SingleLine Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis
        If RightToLeft = RightToLeft.Yes Then
            flags = flags Or TextFormatFlags.Right Or TextFormatFlags.RightToLeft
        Else
            flags = flags Or TextFormatFlags.Left
        End If
        TextRenderer.DrawText(g, GetItemText(Items(e.Index)), e.Font, e.Bounds, textColor, flags)
        If Not dark AndAlso (e.State And DrawItemState.Focus) = DrawItemState.Focus AndAlso (e.State And DrawItemState.NoFocusRect) <> DrawItemState.NoFocusRect Then
            ControlPaint.DrawFocusRectangle(g, e.Bounds, textColor, itemBack)
        End If
    End Sub

#End Region

#Region "State"

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        _hover = True
        MyBase.OnMouseEnter(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        ' The mouse can move from the frame to the edit box (a child window), which counts as leaving
        _hover = ClientRectangle.Contains(PointToClient(Cursor.Position))
        MyBase.OnMouseLeave(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnGotFocus(e As EventArgs)
        MyBase.OnGotFocus(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnLostFocus(e As EventArgs)
        MyBase.OnLostFocus(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnEnter(e As EventArgs)
        MyBase.OnEnter(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnLeave(e As EventArgs)
        MyBase.OnLeave(e)
        _hover = False
        Invalidate()
    End Sub

    Protected Overrides Sub OnDropDown(e As EventArgs)
        ApplyNativeTheme()
        MyBase.OnDropDown(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnDropDownClosed(e As EventArgs)
        MyBase.OnDropDownClosed(e)
        _hover = ClientRectangle.Contains(PointToClient(Cursor.Position))
        Invalidate()
    End Sub

    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        MyBase.OnEnabledChanged(e)
        Invalidate()
        Dim info As ThemedNativeHelper.COMBOBOXINFO = ThemedNativeHelper.GetComboInfo(If(IsHandleCreated, Handle, IntPtr.Zero))
        If info.cbSize <> 0 AndAlso info.hwndItem <> IntPtr.Zero Then ThemedNativeHelper.InvalidateRect(info.hwndItem, IntPtr.Zero, True)
    End Sub

#End Region

End Class
