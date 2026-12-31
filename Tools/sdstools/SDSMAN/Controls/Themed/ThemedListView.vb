Imports System.ComponentModel

''' <summary>
''' A list view that uses the current theme: themed check boxes, an accent selection and a themed border (plus a dark
''' header, items and scroll bars in dark themes), and the theme's disabled foreground color when disabled. It sorts by
''' the column that is clicked, selects everything with Ctrl+A, and Space ticks every selected item
''' </summary>
''' <remarks>In the designer it behaves exactly like a standard list view</remarks>
<ToolboxItem(True)>
Public Class ThemedListView
    Inherits ListView

    Private ReadOnly _designMode As Boolean
    Private _headerHandle As IntPtr = IntPtr.Zero
    Private _checkImages As ImageList

    Private Const WM_DESTROY As Integer = &H2
    Private Const WM_THEMECHANGED As Integer = &H31A

    Public Sub New()
        MyBase.New()
        _designMode = (LicenseManager.UsageMode = LicenseUsageMode.Designtime)
    End Sub

#Region "Sorting"

    Private _sortColumn As Integer = -1
    Private _sortDescending As Boolean

    Private Const HDM_GETITEM As Integer = &H120B
    Private Const HDM_SETITEM As Integer = &H120C
    Private Const HDI_FORMAT As Integer = &H4
    Private Const HDF_SORTDOWN As Integer = &H200
    Private Const HDF_SORTUP As Integer = &H400

    <Runtime.InteropServices.StructLayout(Runtime.InteropServices.LayoutKind.Sequential)>
    Private Structure HDITEM
        Public mask As Integer
        Public cxy As Integer
        Public pszText As IntPtr
        Public hbm As IntPtr
        Public cchTextMax As Integer
        Public fmt As Integer
        Public lParam As IntPtr
        Public iImage As Integer
        Public iOrder As Integer
        Public type As Integer
        Public pvFilter As IntPtr
        Public state As Integer
    End Structure

    <Runtime.InteropServices.DllImport("user32.dll", CharSet:=Runtime.InteropServices.CharSet.Unicode, EntryPoint:="SendMessageW")>
    Private Shared Function SendHeaderMessage(hWnd As IntPtr, msg As Integer, wParam As IntPtr, ByRef item As HDITEM) As IntPtr
    End Function

    ''' <summary>Whether clicking a column header sorts the items by that column</summary>
    <Category("Behavior"), DefaultValue(True), Description("Whether clicking a column header sorts the items.")>
    Public Property SortOnColumnClick As Boolean = True

    Protected Overrides Sub OnColumnClick(e As ColumnClickEventArgs)
        MyBase.OnColumnClick(e)
        If Not SortOnColumnClick OrElse VirtualMode Then Exit Sub
        _sortDescending = e.Column = _sortColumn AndAlso Not _sortDescending
        _sortColumn = e.Column
        ' Setting it sorts the items; those that are added later are sorted too
        ListViewItemSorter = New ColumnComparer(_sortColumn, _sortDescending)
        ShowSortArrow()
        If FocusedItem IsNot Nothing AndAlso FocusedItem.Selected Then FocusedItem.EnsureVisible()
    End Sub

    Private Sub ShowSortArrow()
        If _sortColumn < 0 OrElse Not IsHandleCreated Then Exit Sub
        Dim header As IntPtr = ThemedNativeHelper.SendMessage(Handle, ThemedNativeHelper.LVM_GETHEADER, IntPtr.Zero, IntPtr.Zero)
        If header = IntPtr.Zero Then Exit Sub
        For i As Integer = 0 To Columns.Count - 1
            Dim item As New HDITEM With {.mask = HDI_FORMAT}
            SendHeaderMessage(header, HDM_GETITEM, New IntPtr(i), item)
            item.fmt = item.fmt And Not (HDF_SORTUP Or HDF_SORTDOWN)
            If i = _sortColumn Then item.fmt = item.fmt Or If(_sortDescending, HDF_SORTDOWN, HDF_SORTUP)
            SendHeaderMessage(header, HDM_SETITEM, New IntPtr(i), item)
        Next
    End Sub

    ''' <summary>Compares the texts of a column, and those of the first column when they are the same</summary>
    Private NotInheritable Class ColumnComparer
        Implements IComparer

        Private ReadOnly _column As Integer
        Private ReadOnly _descending As Boolean

        Public Sub New(column As Integer, descending As Boolean)
            _column = column
            _descending = descending
        End Sub

        Private Shared Function TextOf(item As Object, column As Integer) As String
            Dim items As ListViewItem.ListViewSubItemCollection = DirectCast(item, ListViewItem).SubItems
            Return If(column < items.Count, items(column).Text, String.Empty)
        End Function

        Public Function Compare(x As Object, y As Object) As Integer Implements IComparer.Compare
            Dim result As Integer = SdsManager.Controls.ItemGrid.ValueComparer.Instance.Compare(TextOf(x, _column), TextOf(y, _column))
            If result <> 0 Then Return If(_descending, -result, result)
            Return SdsManager.Controls.ItemGrid.ValueComparer.Instance.Compare(TextOf(x, 0), TextOf(y, 0))
        End Function
    End Class

#End Region

#Region "Theming"

    Private Sub ApplyNativeTheme(fromHandleCreation As Boolean)
        If _designMode OrElse ThemedControlHelper.IsDesignMode(Me) OrElse Not IsHandleCreated Then Exit Sub
        If Not ThemedControlHelper.HasTheme(Me) Then Exit Sub
        Dim dark As Boolean = ThemedControlHelper.IsDarkMode(Me)
        ThemedNativeHelper.ApplyControlTheme(Me, ThemedNativeHelper.DarkExplorerTheme)
        _headerHandle = ThemedNativeHelper.SendMessage(Handle, ThemedNativeHelper.LVM_GETHEADER, IntPtr.Zero, IntPtr.Zero)
        If _headerHandle <> IntPtr.Zero Then
            ThemedNativeHelper.ApplyWindowTheme(_headerHandle, If(dark, ThemedNativeHelper.DarkItemsViewTheme, Nothing))
        End If
        UpdateCheckImages(ThemedControlHelper.HasTheme(Me), fromHandleCreation)
    End Sub

    ''' <summary>
    ''' When a theme is loaded, replaces the native check boxes of the list view with themed ones
    ''' </summary>
    Private Sub UpdateCheckImages(themed As Boolean, fromHandleCreation As Boolean)
        If Not CheckBoxes Then Exit Sub
        If themed Then
            If StateImageList IsNot Nothing AndAlso StateImageList IsNot _checkImages Then Exit Sub
            If _checkImages Is Nothing Then
                _checkImages = CreateCheckImages()
            Else
                ' The theme may have changed: the check boxes are redrawn with its colors
                RefreshCheckImages()
            End If
            If StateImageList IsNot _checkImages Then
                ' Changing the check box images may recreate the handle, so it can't happen while the handle is being created
                If fromHandleCreation Then
                    BeginInvoke(New MethodInvoker(AddressOf UseDarkCheckBoxes))
                Else
                    UseDarkCheckBoxes()
                End If
            End If
        ElseIf _checkImages IsNot Nothing AndAlso StateImageList Is _checkImages Then
            ' Going back to the standard check boxes recreates the handle, so it can't happen while the handle is being created
            If fromHandleCreation Then
                BeginInvoke(New MethodInvoker(AddressOf RestoreStandardCheckBoxes))
            Else
                RestoreStandardCheckBoxes()
            End If
        End If
    End Sub

    Private Sub UseDarkCheckBoxes()
        If IsDisposed OrElse Not CheckBoxes OrElse _checkImages Is Nothing Then Exit Sub
        If Not ThemedControlHelper.HasTheme(Me) Then Exit Sub
        If StateImageList Is Nothing Then StateImageList = _checkImages
    End Sub

    Private Sub RestoreStandardCheckBoxes()
        If StateImageList Is _checkImages Then StateImageList = Nothing
    End Sub

    Private Function CreateCheckImages() As ImageList
        Dim list As New ImageList()
        list.ColorDepth = ColorDepth.Depth32Bit
        Using g As Graphics = CreateGraphics()
            Dim side As Integer = ThemedControlHelper.ScaleForDpi(16, g)
            list.ImageSize = New Size(side, side)
            list.Images.Add(CreateCheckImage(g, CheckState.Unchecked))
            list.Images.Add(CreateCheckImage(g, CheckState.Checked))
        End Using
        Return list
    End Function

    ''' <summary>
    ''' Redraws the themed check boxes with the colors of the current theme
    ''' </summary>
    Private Sub RefreshCheckImages()
        If _checkImages Is Nothing Then Exit Sub
        Using g As Graphics = CreateGraphics()
            If _checkImages.Images.Count < 2 Then
                _checkImages.Images.Clear()
                _checkImages.Images.Add(CreateCheckImage(g, CheckState.Unchecked))
                _checkImages.Images.Add(CreateCheckImage(g, CheckState.Checked))
            Else
                _checkImages.Images(0) = CreateCheckImage(g, CheckState.Unchecked)
                _checkImages.Images(1) = CreateCheckImage(g, CheckState.Checked)
            End If
        End Using
        Invalidate()
    End Sub

    ''' <summary>
    ''' Determines whether the list view shows the themed check boxes
    ''' </summary>
    Private Function UsesThemedCheckImages() As Boolean
        Return CheckBoxes AndAlso _checkImages IsNot Nothing AndAlso StateImageList Is _checkImages AndAlso IsHandleCreated
    End Function

    Private Function CreateCheckImage(g As Graphics, state As CheckState) As Bitmap
        Dim side As Integer = ThemedControlHelper.ScaleForDpi(16, g)
        Dim glyph As Integer = ThemedControlHelper.ScaleForDpi(13, g)
        Dim bmp As New Bitmap(side, side)
        Using bg As Graphics = Graphics.FromImage(bmp)
            bg.Clear(Color.Transparent)
            Dim offset As Integer = (side - glyph) \ 2
            ThemedButtonPainter.DrawDarkGlyph(bg, New Rectangle(offset, offset, glyph, glyph), False, state, True, False, False, False, ThemedButtonPainter.EffectiveBackColor(Me))
        End Using
        Return bmp
    End Function

    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        ApplyNativeTheme(True)
        ShowSortArrow()
    End Sub

    ''' <summary>
    ''' Scales the column widths, which ListView leaves at their 96 DPI size when its form scales. They are scaled only
    ''' in the call that scales the control's width, so never twice
    ''' </summary>
    Protected Overrides Sub ScaleControl(factor As SizeF, specified As BoundsSpecified)
        MyBase.ScaleControl(factor, specified)
        If (specified And BoundsSpecified.Width) = 0 OrElse factor.Width = 1.0F Then Exit Sub
        For Each column As ColumnHeader In Columns
            ' Negative widths (-1, -2) ask Windows to size the column to its content or header
            If column.Width > 0 Then column.Width = CInt(Math.Round(column.Width * factor.Width))
        Next
    End Sub

    Protected Overrides Sub OnBackColorChanged(e As EventArgs)
        MyBase.OnBackColorChanged(e)
        ApplyNativeTheme(False)
    End Sub

    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        MyBase.OnEnabledChanged(e)
        Invalidate()
        ' Repaints the header so its text color follows the enabled state
        If _headerHandle <> IntPtr.Zero Then ThemedNativeHelper.InvalidateRect(_headerHandle, IntPtr.Zero, True)
    End Sub

#End Region

#Region "Messages"

    Protected Overrides Sub WndProc(ByRef m As Message)
        If Not _designMode Then
            If (m.Msg = WM_THEMECHANGED OrElse m.Msg = WM_DESTROY) AndAlso UsesThemedCheckImages() Then
                ' A list view with check boxes empties its state images when its visual style changes (which also
                ' happens when the themes are applied, for example each time a dialog is shown again) and when it is
                ' destroyed, even if they are not its own. The themed check boxes would then disappear and stop
                ' responding to clicks, so they are kept away from it meanwhile
                ThemedNativeHelper.SendMessage(Handle, ThemedNativeHelper.LVM_SETIMAGELIST, New IntPtr(ThemedNativeHelper.LVSIL_STATE), IntPtr.Zero)
                MyBase.WndProc(m)
                If m.Msg = WM_THEMECHANGED Then
                    If _checkImages.Images.Count < 2 Then RefreshCheckImages()
                    ThemedNativeHelper.SendMessage(Handle, ThemedNativeHelper.LVM_SETIMAGELIST, New IntPtr(ThemedNativeHelper.LVSIL_STATE), _checkImages.Handle)
                End If
                Exit Sub
            End If
            If ThemedNativeHelper.HandleBorderPaint(m, Me, BorderStyle, AddressOf MyBase.WndProc, False) Then Exit Sub
            If m.Msg = ThemedNativeHelper.WM_NOTIFY AndAlso HandleHeaderCustomDraw(m) Then Exit Sub
            If m.Msg = ThemedNativeHelper.WM_REFLECT + ThemedNativeHelper.WM_NOTIFY Then
                MyBase.WndProc(m)
                If HandleGroupHeaderDraw(m) Then Exit Sub
                If Not Enabled AndAlso ThemedControlHelper.HasTheme(Me) Then HandleDisabledBackground(m)
                HandleAccentSelection(m)
                HandleTrailingAreaPaint(m)
                Exit Sub
            End If
        End If
        MyBase.WndProc(m)
    End Sub

    ''' <summary>
    ''' Disabled list views ignore their back color and use a light system color. This paints the
    ''' background with the theme color before the items are drawn, and gives each item that back color too
    ''' </summary>
    Private Sub HandleDisabledBackground(ByRef m As Message)
        If OwnerDraw OrElse m.LParam = IntPtr.Zero Then Exit Sub
        Dim header As ThemedNativeHelper.NMHDR = ThemedNativeHelper.ReadNotifyHeader(m.LParam)
        If header.hwndFrom <> Handle OrElse header.code <> ThemedNativeHelper.NM_CUSTOMDRAW Then Exit Sub
        Dim draw As ThemedNativeHelper.NMCUSTOMDRAW = ThemedNativeHelper.ReadCustomDraw(m.LParam)
        Dim back As Color = ThemedButtonPainter.EffectiveBackColor(Me)
        If draw.dwDrawStage = ThemedNativeHelper.CDDS_PREPAINT Then
            Using g As Graphics = Graphics.FromHdc(draw.hdc)
                Using brush As New SolidBrush(back)
                    g.FillRectangle(brush, ClientRectangle)
                End Using
            End Using
            m.Result = New IntPtr(m.Result.ToInt64() Or ThemedNativeHelper.CDRF_NOTIFYITEMDRAW)
        Else
            ThemedNativeHelper.OverrideItemColors(m, Handle, ThemedControlHelper.DisabledForeColor(), back)
        End If
    End Sub

    ''' <summary>
    ''' Draws selected items with the accent color (the same one checked controls use)
    ''' </summary>
    Private Sub HandleAccentSelection(ByRef m As Message)
        If OwnerDraw OrElse m.LParam = IntPtr.Zero OrElse Not ThemedControlHelper.HasTheme(Me) Then Exit Sub
        Dim header As ThemedNativeHelper.NMHDR = ThemedNativeHelper.ReadNotifyHeader(m.LParam)
        If header.hwndFrom <> Handle OrElse header.code <> ThemedNativeHelper.NM_CUSTOMDRAW Then Exit Sub
        Dim draw As ThemedNativeHelper.NMCUSTOMDRAW = ThemedNativeHelper.ReadCustomDraw(m.LParam)
        If draw.dwDrawStage = ThemedNativeHelper.CDDS_PREPAINT Then
            ' Makes sure the list view sends the item notifications this relies on
            m.Result = New IntPtr(m.Result.ToInt64() Or ThemedNativeHelper.CDRF_NOTIFYITEMDRAW)
            Exit Sub
        End If
        If (draw.dwDrawStage And ThemedNativeHelper.CDDS_ITEMPREPAINT) <> ThemedNativeHelper.CDDS_ITEMPREPAINT Then Exit Sub
        If HideSelection AndAlso Not Focused Then Exit Sub
        Dim index As IntPtr = draw.dwItemSpec
        Dim itemState As Integer = ThemedNativeHelper.SendMessage(Handle, ThemedNativeHelper.LVM_GETITEMSTATE, index, New IntPtr(ThemedNativeHelper.LVIS_SELECTED)).ToInt32()
        If (itemState And ThemedNativeHelper.LVIS_SELECTED) = 0 Then Exit Sub
        If (draw.dwDrawStage And ThemedNativeHelper.CDDS_SUBITEM) <> 0 Then Exit Sub
        If VirtualMode OrElse index.ToInt32() < 0 OrElse index.ToInt32() >= Items.Count Then Exit Sub
        ' The themed list view always draws its own (blue, translucent) selection from the item state, so selected items
        ' are drawn here completely and the list view is told to skip them
        Try
            Using g As Graphics = Graphics.FromHdc(draw.hdc)
                DrawSelectedItem(g, index.ToInt32())
            End Using
            m.Result = New IntPtr(ThemedNativeHelper.CDRF_SKIPDEFAULT)
        Catch ex As Exception
            ' Leave the native drawing in place
        End Try
    End Sub

    Private Overloads Function GetItemRect(index As Integer, portion As Integer) As Rectangle
        Dim r As New ThemedNativeHelper.RECT()
        r.Left = portion
        ThemedNativeHelper.SendMessage(Handle, ThemedNativeHelper.LVM_GETITEMRECT, New IntPtr(index), r)
        Return r.ToRectangle()
    End Function

    Private Function GetSubItemRect(index As Integer, subItem As Integer) As Rectangle
        Dim r As New ThemedNativeHelper.RECT()
        r.Left = ThemedNativeHelper.LVIR_BOUNDS
        r.Top = subItem
        ThemedNativeHelper.SendMessage(Handle, ThemedNativeHelper.LVM_GETSUBITEMRECT, New IntPtr(index), r)
        Return r.ToRectangle()
    End Function

    ''' <summary>
    ''' Draws a selected item with the accent color: its background, check box, icon and text (every column in details view)
    ''' </summary>
    Private Sub DrawSelectedItem(g As Graphics, index As Integer)
        Dim item As ListViewItem = Items(index)
        Dim back As Color = ThemedButtonPainter.EffectiveBackColor(Me)
        Dim selectionBack, selectionFore As Color
        ThemedControlHelper.GetSelectionColors(back, Focused, Enabled, selectionBack, selectionFore)

        Dim bounds As Rectangle = GetItemRect(index, ThemedNativeHelper.LVIR_BOUNDS)
        Dim iconRect As Rectangle = GetItemRect(index, ThemedNativeHelper.LVIR_ICON)
        Dim labelRect As Rectangle = GetItemRect(index, ThemedNativeHelper.LVIR_LABEL)
        Dim details As Boolean = (View = View.Details)
        Dim large As Boolean = (View = View.LargeIcon OrElse View = View.Tile)

        ' Background. In details view, only the columns are filled (the area after the last column stays clear)
        Dim fillRect As Rectangle = bounds
        If large Then fillRect = Rectangle.Union(iconRect, labelRect)
        Using brush As New SolidBrush(selectionBack)
            g.FillRectangle(brush, fillRect)
        End Using

        ' Check box (state image)
        If CheckBoxes AndAlso Not large Then
            Dim stateImages As ImageList = StateImageList
            Dim stateSize As Size = If(stateImages IsNot Nothing, stateImages.ImageSize, New Size(ThemedControlHelper.ScaleForDpi(16, g), ThemedControlHelper.ScaleForDpi(16, g)))
            ' The list view draws state images 4 pixels (at 96 DPI) from the left edge of the item
            Dim stateRect As New Rectangle(bounds.Left + ThemedControlHelper.ScaleForDpi(4, g), bounds.Top + (bounds.Height - stateSize.Height) \ 2, stateSize.Width, stateSize.Height)
            If stateImages IsNot Nothing AndAlso stateImages.Images.Count >= 2 Then
                g.DrawImage(stateImages.Images(If(item.Checked, 1, 0)), stateRect)
            Else
                ThemedButtonPainter.DrawDarkGlyph(g, Rectangle.Inflate(stateRect, -1, -1), False, If(item.Checked, CheckState.Checked, CheckState.Unchecked), Enabled, False, False, False, selectionBack)
            End If
            If stateImages Is _checkImages Then
                ' Our dark check boxes use the accent color too, so they get an outline on the selected row
                Dim glyphSide As Integer = ThemedControlHelper.ScaleForDpi(13, g)
                Dim glyphRect As Rectangle = ThemedControlHelper.AlignRectangle(New Size(glyphSide, glyphSide), stateRect, ContentAlignment.MiddleCenter)
                ThemedButtonPainter.DrawGlyphSelectionOutline(g, glyphRect, selectionBack, selectionFore)
            End If
        End If

        ' Icon
        Dim images As ImageList = If(large, LargeImageList, SmallImageList)
        If images IsNot Nothing AndAlso iconRect.Width > 0 Then
            Dim img As Image = Nothing
            If item.ImageIndex >= 0 AndAlso item.ImageIndex < images.Images.Count Then
                img = images.Images(item.ImageIndex)
            ElseIf Not String.IsNullOrEmpty(item.ImageKey) AndAlso images.Images.ContainsKey(item.ImageKey) Then
                img = images.Images(item.ImageKey)
            End If
            If img IsNot Nothing Then
                Dim imageRect As Rectangle = ThemedControlHelper.AlignRectangle(images.ImageSize, iconRect, ContentAlignment.MiddleCenter)
                ThemedControlHelper.DrawImage(g, img, imageRect, Enabled, selectionBack)
            End If
        End If

        ' Text. The insets match where the list view draws the text of unselected items (measured at 96 DPI)
        Dim padding As Integer = ThemedControlHelper.ScaleForDpi(2, g)
        Dim subItemLeftInset As Integer = ThemedControlHelper.ScaleForDpi(6, g)
        Dim subItemRightInset As Integer = ThemedControlHelper.ScaleForDpi(8, g)
        Dim baseFlags As TextFormatFlags = TextFormatFlags.NoPrefix Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPadding
        If RightToLeft = RightToLeft.Yes Then baseFlags = baseFlags Or TextFormatFlags.RightToLeft
        Dim itemFont As Font = If(item.Font, Font)
        If large Then
            TextRenderer.DrawText(g, item.Text, itemFont, labelRect, selectionFore, baseFlags Or TextFormatFlags.HorizontalCenter Or TextFormatFlags.Top Or TextFormatFlags.WordBreak)
        ElseIf Not details Then
            TextRenderer.DrawText(g, item.Text, itemFont, Rectangle.Inflate(labelRect, -padding, 0), selectionFore, baseFlags Or TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine)
        Else
            For column As Integer = 0 To Columns.Count - 1
                Dim text As String = If(column < item.SubItems.Count, item.SubItems(column).Text, "")
                If String.IsNullOrEmpty(text) Then Continue For
                Dim cell As Rectangle
                If column = 0 Then
                    cell = labelRect
                Else
                    cell = GetSubItemRect(index, column)
                End If
                Dim leftInset As Integer = If(column = 0, padding, subItemLeftInset)
                Dim rightInset As Integer = If(column = 0, padding, subItemRightInset)
                cell = New Rectangle(cell.X + leftInset, cell.Y, Math.Max(0, cell.Width - leftInset - rightInset), cell.Height)
                Dim flags As TextFormatFlags = baseFlags Or TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine
                Select Case Columns(column).TextAlign
                    Case HorizontalAlignment.Center
                        flags = flags Or TextFormatFlags.HorizontalCenter
                    Case HorizontalAlignment.Right
                        flags = flags Or TextFormatFlags.Right
                    Case Else
                        flags = flags Or TextFormatFlags.Left
                End Select
                Dim cellFont As Font = itemFont
                If column > 0 AndAlso Not item.UseItemStyleForSubItems AndAlso item.SubItems(column).Font IsNot Nothing Then cellFont = item.SubItems(column).Font
                TextRenderer.DrawText(g, text, cellFont, cell, selectionFore, flags)
            Next
        End If
    End Sub

    Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
        ' Space acts on the focused item, which stays on the first item when items are selected in code. When the
        ' focused item is not selected, it is moved to the selection first, so Space never picks another item
        If e.KeyCode = Keys.Space AndAlso e.Modifiers = Keys.None AndAlso Not _designMode AndAlso SelectedIndices.Count > 0 Then
            Dim focusedItem As ListViewItem = Me.FocusedItem
            If focusedItem Is Nothing OrElse Not focusedItem.Selected Then
                Me.FocusedItem = Items(SelectedIndices(0))
            End If
        End If
        If e.KeyData = (Keys.Control Or Keys.A) AndAlso MultiSelect AndAlso Not _designMode Then
            e.SuppressKeyPress = True
            BeginUpdate()
            For Each item As ListViewItem In Items
                item.Selected = True
            Next
            EndUpdate()
        ElseIf e.KeyData = Keys.Space AndAlso CheckBoxes AndAlso SelectedItems.Count > 1 AndAlso Not _designMode Then
            ' Every selected item gets the new state of the focused one
            e.SuppressKeyPress = True
            Dim ticked As Boolean = Not Me.FocusedItem.Checked
            For Each item As ListViewItem In SelectedItems.Cast(Of ListViewItem)().ToList()
                item.Checked = ticked
            Next
        End If
        MyBase.OnKeyDown(e)
    End Sub

    Protected Overrides Sub OnGotFocus(e As EventArgs)
        MyBase.OnGotFocus(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnLostFocus(e As EventArgs)
        MyBase.OnLostFocus(e)
        Invalidate()
    End Sub

    ''' <summary>
    ''' In dark themes, the themed list view draws a vertical line at the edge of the last column in details view.
    ''' This asks for a post-paint notification and repaints the area to the right of the last column with the back color
    ''' </summary>
    Private Sub HandleTrailingAreaPaint(ByRef m As Message)
        If OwnerDraw OrElse View <> View.Details OrElse Columns.Count = 0 OrElse m.LParam = IntPtr.Zero Then Exit Sub
        If Not ThemedControlHelper.IsDarkMode(Me) Then Exit Sub
        Dim header As ThemedNativeHelper.NMHDR = ThemedNativeHelper.ReadNotifyHeader(m.LParam)
        If header.hwndFrom <> Handle OrElse header.code <> ThemedNativeHelper.NM_CUSTOMDRAW Then Exit Sub
        Dim draw As ThemedNativeHelper.NMCUSTOMDRAW = ThemedNativeHelper.ReadCustomDraw(m.LParam)
        Select Case draw.dwDrawStage
            Case ThemedNativeHelper.CDDS_PREPAINT
                m.Result = New IntPtr(m.Result.ToInt64() Or ThemedNativeHelper.CDRF_NOTIFYPOSTPAINT)
            Case ThemedNativeHelper.CDDS_POSTPAINT
                Dim right As Integer = 0
                For Each column As ColumnHeader In Columns
                    right += column.Width
                Next
                ' Horizontal scrolling moves the columns to the left
                right -= ThemedNativeHelper.GetScrollPos(Handle, ThemedNativeHelper.SB_HORZ)
                Dim lineWidth As Integer = Math.Max(2, CInt(Math.Ceiling(DeviceDpiOf(draw.hdc) / 96.0F * 2)))
                Dim area As Rectangle = Rectangle.FromLTRB(Math.Max(0, right - lineWidth), 0, ClientSize.Width, ClientSize.Height)
                If area.Width <= 0 Then Exit Sub
                Using g As Graphics = Graphics.FromHdc(draw.hdc)
                    Using brush As New SolidBrush(ThemedButtonPainter.EffectiveBackColor(Me))
                        g.FillRectangle(brush, area)
                    End Using
                End Using
        End Select
    End Sub

    Private Shared Function DeviceDpiOf(hdc As IntPtr) As Single
        Using g As Graphics = Graphics.FromHdc(hdc)
            Return g.DpiX
        End Using
    End Function

    ''' <summary>
    ''' Sets the text color of the header in dark themes (the dark header style keeps dark text otherwise). Where Windows
    ''' has no dark header style, the header is drawn here completely
    ''' </summary>
    Private Function HandleHeaderCustomDraw(ByRef m As Message) As Boolean
        If OwnerDraw OrElse _headerHandle = IntPtr.Zero OrElse m.LParam = IntPtr.Zero Then Return False
        If Not ThemedControlHelper.IsDarkMode(Me) Then Return False
        Dim header As ThemedNativeHelper.NMHDR = ThemedNativeHelper.ReadNotifyHeader(m.LParam)
        If header.hwndFrom <> _headerHandle OrElse header.code <> ThemedNativeHelper.NM_CUSTOMDRAW Then Return False
        Dim draw As ThemedNativeHelper.NMCUSTOMDRAW = ThemedNativeHelper.ReadCustomDraw(m.LParam)
        Select Case draw.dwDrawStage
            Case ThemedNativeHelper.CDDS_PREPAINT
                m.Result = New IntPtr(ThemedNativeHelper.CDRF_NOTIFYITEMDRAW Or If(ThemedNativeHelper.HasDarkStyles, 0, ThemedNativeHelper.CDRF_NOTIFYPOSTPAINT))
                Return True
            Case ThemedNativeHelper.CDDS_POSTPAINT
                If ThemedNativeHelper.HasDarkStyles Then Return False
                DrawHeaderTrailingArea(draw.hdc)
                Return True
            Case ThemedNativeHelper.CDDS_ITEMPREPAINT
                If Not ThemedNativeHelper.HasDarkStyles Then
                    DrawHeaderItem(draw)
                    m.Result = New IntPtr(ThemedNativeHelper.CDRF_SKIPDEFAULT)
                    Return True
                End If
                Dim textColor As Color = If(Enabled, ThemedControlHelper.ThemeForeColor(), ThemedControlHelper.DisabledForeColor())
                ThemedNativeHelper.SetTextColor(draw.hdc, ThemedNativeHelper.ToColorRef(textColor))
                m.Result = New IntPtr(ThemedNativeHelper.CDRF_DODEFAULT)
                Return True
        End Select
        Return False
    End Function

    Private Const HDM_GETITEMRECT As Integer = &H1207
    Private Const CDIS_SELECTED As Integer = &H1

    <Runtime.InteropServices.DllImport("user32.dll")>
    Private Shared Function WindowFromPoint(position As Point) As IntPtr
    End Function

    <Runtime.InteropServices.DllImport("user32.dll")>
    Private Shared Function ScreenToClient(hWnd As IntPtr, ByRef position As Point) As Boolean
    End Function

    ''' <summary>
    ''' Whether the mouse is over a column header. The header is redrawn when that changes, but its notification does not say it
    ''' </summary>
    Private Function IsMouseOverHeader(bounds As Rectangle) As Boolean
        Dim position As Point = Cursor.Position
        If WindowFromPoint(position) <> _headerHandle OrElse Not ScreenToClient(_headerHandle, position) Then Return False
        Return bounds.Contains(position)
    End Function

    ''' <summary>
    ''' Draws a column header with the theme colors: its background, sort arrow, text and separator
    ''' </summary>
    Private Sub DrawHeaderItem(draw As ThemedNativeHelper.NMCUSTOMDRAW)
        Dim bounds As Rectangle = draw.rc.ToRectangle()
        Dim index As Integer = draw.dwItemSpec.ToInt32()
        If bounds.Width <= 0 OrElse bounds.Height <= 0 OrElse index < 0 OrElse index >= Columns.Count Then Exit Sub
        Dim back As Color = ThemedButtonPainter.EffectiveBackColor(Me)
        If Enabled AndAlso HeaderStyle = ColumnHeaderStyle.Clickable Then
            If (draw.uItemState And CDIS_SELECTED) <> 0 Then
                back = ThemedControlHelper.ControlFacePressed()
            ElseIf IsMouseOverHeader(bounds) Then
                back = ThemedControlHelper.ControlFaceHover()
            End If
        End If
        Dim fore As Color = If(Enabled, ThemedControlHelper.ThemeForeColor(), ThemedControlHelper.DisabledForeColor())
        Dim align As HorizontalAlignment = Columns(index).TextAlign
        Using g As Graphics = Graphics.FromHdc(draw.hdc)
            Using brush As New SolidBrush(back)
                g.FillRectangle(brush, bounds)
            End Using
            Using pen As New Pen(ThemedControlHelper.ControlBorder())
                g.DrawLine(pen, bounds.Right - 1, bounds.Top, bounds.Right - 1, bounds.Bottom - 1)
            End Using
            Dim inset As Integer = ThemedControlHelper.ScaleForDpi(6, g)
            Dim textBounds As Rectangle = Rectangle.Inflate(bounds, -inset, 0)
            If index = _sortColumn Then
                ' The arrow is at the end of the header, or at its start when the text is at the end
                Dim half As Integer = ThemedControlHelper.ScaleForDpi(4, g)
                Dim x As Integer = If(align = HorizontalAlignment.Right, textBounds.Left, textBounds.Right - 2 * half)
                Dim tip As Integer = If(_sortDescending, 1, -1)
                Dim y As Integer = bounds.Top + bounds.Height \ 2 - tip * (half \ 2)
                Dim oldMode As Drawing2D.SmoothingMode = g.SmoothingMode
                g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
                Using brush As New SolidBrush(fore)
                    g.FillPolygon(brush, New Point() {New Point(x, y), New Point(x + 2 * half, y), New Point(x + half, y + tip * half)})
                End Using
                g.SmoothingMode = oldMode
                textBounds.Width -= 2 * half + inset
                If align = HorizontalAlignment.Right Then textBounds.X += 2 * half + inset
            End If
            If textBounds.Width <= 0 Then Exit Sub
            Dim flags As TextFormatFlags = TextFormatFlags.NoPrefix Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPadding Or
                                           TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine
            If align = HorizontalAlignment.Right Then flags = flags Or TextFormatFlags.Right
            If align = HorizontalAlignment.Center Then flags = flags Or TextFormatFlags.HorizontalCenter
            If RightToLeft = RightToLeft.Yes Then flags = flags Or TextFormatFlags.RightToLeft
            TextRenderer.DrawText(g, Columns(index).Text, Font, textBounds, fore, flags)
        End Using
    End Sub

    ''' <summary>
    ''' Fills the header after its last column with the back color
    ''' </summary>
    Private Sub DrawHeaderTrailingArea(hdc As IntPtr)
        Dim right As Integer = 0
        For i As Integer = 0 To Columns.Count - 1
            Dim r As New ThemedNativeHelper.RECT()
            ThemedNativeHelper.SendMessage(_headerHandle, HDM_GETITEMRECT, New IntPtr(i), r)
            right = Math.Max(right, r.Right)
        Next
        Using g As Graphics = Graphics.FromHdc(hdc)
            Dim visible As Rectangle = Rectangle.Ceiling(g.VisibleClipBounds)
            If visible.Right <= right Then Exit Sub
            Using brush As New SolidBrush(ThemedButtonPainter.EffectiveBackColor(Me))
                g.FillRectangle(brush, Rectangle.FromLTRB(right, visible.Top, visible.Right, visible.Bottom))
            End Using
        End Using
    End Sub

#End Region

#Region "Group headers"

    ''' <summary>
    ''' The custom draw information of a list view (NMLVCUSTOMDRAW), up to the fields group headers use
    ''' </summary>
    <Runtime.InteropServices.StructLayout(Runtime.InteropServices.LayoutKind.Sequential)>
    Private Structure NMLVCUSTOMDRAW
        Public nmcd As ThemedNativeHelper.NMCUSTOMDRAW
        Public clrText As Integer
        Public clrTextBk As Integer
        Public iSubItem As Integer
        Public dwItemType As Integer
        Public clrFace As Integer
        Public iIconEffect As Integer
        Public iIconPhase As Integer
        Public iPartId As Integer
        Public iStateId As Integer
        Public rcText As ThemedNativeHelper.RECT
        Public uAlign As Integer
    End Structure

    ''' <summary>
    ''' The custom draw notification is about a group header (dwItemType)
    ''' </summary>
    Private Const LVCDI_GROUP As Integer = 1

    ''' <summary>
    ''' The internal ID of a group, which the list view uses to identify it in notifications
    ''' </summary>
    Private Shared ReadOnly GroupIdProperty As Reflection.PropertyInfo = GetType(ListViewGroup).GetProperty("ID", Reflection.BindingFlags.NonPublic Or Reflection.BindingFlags.Instance)

    ''' <summary>
    ''' Draws group headers with the theme colors, like group boxes: the header in the theme's foreground color, followed
    ''' by a line in the border color. Windows draws them in its own blue otherwise, which ignores the theme
    ''' </summary>
    ''' <returns>Whether the notification was about a group header and was handled</returns>
    Private Function HandleGroupHeaderDraw(ByRef m As Message) As Boolean
        If OwnerDraw OrElse m.LParam = IntPtr.Zero OrElse Groups.Count = 0 OrElse Not ShowGroups Then Return False
        If Not ThemedControlHelper.HasTheme(Me) OrElse GroupIdProperty Is Nothing Then Return False
        Dim header As ThemedNativeHelper.NMHDR = ThemedNativeHelper.ReadNotifyHeader(m.LParam)
        If header.hwndFrom <> Handle OrElse header.code <> ThemedNativeHelper.NM_CUSTOMDRAW Then Return False
        Dim draw As NMLVCUSTOMDRAW = CType(Runtime.InteropServices.Marshal.PtrToStructure(m.LParam, GetType(NMLVCUSTOMDRAW)), NMLVCUSTOMDRAW)
        If draw.dwItemType <> LVCDI_GROUP OrElse draw.nmcd.dwDrawStage <> ThemedNativeHelper.CDDS_PREPAINT Then Return False

        Dim groupId As Integer = draw.nmcd.dwItemSpec.ToInt32()
        Dim group As ListViewGroup = Groups.Cast(Of ListViewGroup)().FirstOrDefault(Function(candidate) CInt(GroupIdProperty.GetValue(candidate, Nothing)) = groupId)
        If group Is Nothing Then Return False

        Try
            Dim bounds As Rectangle = draw.rcText.ToRectangle()
            If bounds.Width <= 0 OrElse bounds.Height <= 0 Then Return False
            Dim background As Color = ThemedButtonPainter.EffectiveBackColor(Me)
            Dim textColor As Color = If(Enabled, ThemedControlHelper.ThemeForeColor(), ThemedControlHelper.DisabledForeColor())
            Dim lineColor As Color = ThemedControlHelper.ControlBorder()
            If Not Enabled Then lineColor = ThemedControlHelper.BlendColors(lineColor, background, 0.4)
            Dim padding As Integer = Math.Max(4, Font.Height \ 3)
            Dim flags As TextFormatFlags = TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine Or
                                           TextFormatFlags.NoPrefix Or TextFormatFlags.EndEllipsis
            Using g As Graphics = Graphics.FromHdc(draw.nmcd.hdc)
                Using brush As New SolidBrush(background)
                    g.FillRectangle(brush, bounds)
                End Using
                Dim textBounds As New Rectangle(bounds.Left + padding, bounds.Top, Math.Max(0, bounds.Width - 2 * padding), bounds.Height)
                Dim textWidth As Integer = Math.Min(textBounds.Width, TextRenderer.MeasureText(g, group.Header, Font, textBounds.Size, flags).Width)
                TextRenderer.DrawText(g, group.Header, Font, textBounds, textColor, flags)
                Dim lineStart As Integer = textBounds.Left + textWidth + padding
                Dim lineEnd As Integer = bounds.Right - padding
                If lineEnd > lineStart Then
                    Dim lineY As Integer = bounds.Top + bounds.Height \ 2
                    Using pen As New Pen(lineColor)
                        g.DrawLine(pen, lineStart, lineY, lineEnd, lineY)
                    End Using
                End If
            End Using
            m.Result = New IntPtr(ThemedNativeHelper.CDRF_SKIPDEFAULT)
            Return True
        Catch ex As Exception
            ' Leave the native drawing in place
            Return False
        End Try
    End Function

#End Region

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso _checkImages IsNot Nothing Then
            _checkImages.Dispose()
            _checkImages = Nothing
        End If
        MyBase.Dispose(disposing)
    End Sub

End Class
