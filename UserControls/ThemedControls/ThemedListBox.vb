Imports System.ComponentModel

''' <summary>
''' A list box that uses the current theme: an accent selection, a themed border (and dark scroll bars in dark themes),
''' and the theme's disabled foreground color when disabled
''' </summary>
''' <remarks>
''' At run time, list boxes with DrawMode = Normal switch to OwnerDrawFixed so their items can be painted with theme colors.
''' In the designer it behaves exactly like a standard list box
''' </remarks>
<ToolboxItem(True)>
Public Class ThemedListBox
    Inherits ListBox

    Private ReadOnly _designMode As Boolean
    Private _themedDrawing As Boolean

    Public Sub New()
        MyBase.New()
        _designMode = (LicenseManager.UsageMode = LicenseUsageMode.Designtime)
    End Sub

    Protected Overrides Sub CreateHandle()
        ' Done here, right before the handle is created, because designer code adds controls to their containers
        ' before setting their properties
        If Not _designMode AndAlso Not ThemedControlHelper.IsDesignMode(Me) AndAlso DrawMode = DrawMode.Normal Then
            DrawMode = DrawMode.OwnerDrawFixed
            _themedDrawing = True
        End If
        UpdateItemHeight()
        MyBase.CreateHandle()
    End Sub

    ''' <summary>
    ''' Makes the rows tall enough for the font, plus some spacing
    ''' </summary>
    ''' <remarks>
    ''' Owner-drawn list boxes have a fixed row height (13 pixels by default) that follows neither the font nor the DPI,
    ''' which makes the rows overlap on high DPI displays
    ''' </remarks>
    Private Sub UpdateItemHeight()
        If Not _themedDrawing Then Exit Sub
        ' The graphics of the screen are used because those of the list box would create its handle
        Using g As Graphics = Graphics.FromHwnd(IntPtr.Zero)
            ' List boxes don't support rows taller than 255 pixels
            ItemHeight = Math.Min(255, Font.Height + ThemedControlHelper.ScaleForDpi(2, g))
        End Using
    End Sub

    Protected Overrides Sub OnFontChanged(e As EventArgs)
        MyBase.OnFontChanged(e)
        UpdateItemHeight()
    End Sub

    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        If Not _designMode Then ThemedNativeHelper.ApplyControlTheme(Me, ThemedNativeHelper.DarkExplorerTheme)
    End Sub

    Protected Overrides Sub OnBackColorChanged(e As EventArgs)
        MyBase.OnBackColorChanged(e)
        If Not _designMode Then ThemedNativeHelper.ApplyControlTheme(Me, ThemedNativeHelper.DarkExplorerTheme)
    End Sub

    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        MyBase.OnEnabledChanged(e)
        Invalidate()
    End Sub

    Protected Overrides Sub WndProc(ByRef m As Message)
        If Not _designMode AndAlso ThemedNativeHelper.HandleBorderPaint(m, Me, BorderStyle, AddressOf MyBase.WndProc, False) Then Exit Sub
        MyBase.WndProc(m)
    End Sub

    Protected Overrides Sub OnGotFocus(e As EventArgs)
        MyBase.OnGotFocus(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnLostFocus(e As EventArgs)
        MyBase.OnLostFocus(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnDrawItem(e As DrawItemEventArgs)
        If _themedDrawing Then
            Try
                ThemedListPainter.DrawListItem(Me, e, 0, GetItemTextAt(e.Index))
            Catch ex As Exception
                e.DrawBackground()
            End Try
        End If
        MyBase.OnDrawItem(e)
    End Sub

    Private Function GetItemTextAt(index As Integer) As String
        If index < 0 OrElse index >= Items.Count Then Return ""
        Return GetItemText(Items(index))
    End Function

End Class

''' <summary>
''' Painting routines shared by the themed list boxes
''' </summary>
Friend NotInheritable Class ThemedListPainter

    Private Sub New()
    End Sub

    ''' <summary>
    ''' Draws the background, text and focus cue of a list box item using the theme colors
    ''' </summary>
    ''' <param name="lb">The list box</param>
    ''' <param name="e">The draw item event arguments</param>
    ''' <param name="textOffset">How far to the right of the item bounds the text starts (for check glyphs)</param>
    ''' <param name="text">The text of the item</param>
    Public Shared Sub DrawListItem(lb As ListBox, e As DrawItemEventArgs, textOffset As Integer, text As String)
        Dim g As Graphics = e.Graphics
        Dim dark As Boolean = ThemedControlHelper.HasTheme(lb)
        Dim hasTheme As Boolean = ThemedControlHelper.HasTheme(lb)
        Dim enabled As Boolean = lb.Enabled
        Dim back As Color = ThemedButtonPainter.EffectiveBackColor(lb)
        Dim selected As Boolean = (e.State And DrawItemState.Selected) = DrawItemState.Selected AndAlso e.Index >= 0
        Dim itemBack As Color = back
        Dim textColor As Color = lb.ForeColor

        If selected Then
            If dark Then
                ThemedControlHelper.GetSelectionColors(back, lb.Focused, enabled, itemBack, textColor)
            ElseIf Not enabled Then
                itemBack = ThemedControlHelper.BlendColors(back, SystemColors.ControlDark, 0.35)
            Else
                itemBack = SystemColors.Highlight
                textColor = SystemColors.HighlightText
            End If
        End If
        If Not enabled Then textColor = If(hasTheme, ThemedControlHelper.DisabledForeColor(), SystemColors.GrayText)

        Using brush As New SolidBrush(itemBack)
            g.FillRectangle(brush, e.Bounds)
        End Using
        If e.Index < 0 Then Exit Sub

        Dim rtl As Boolean = (lb.RightToLeft = RightToLeft.Yes)
        Dim textRect As Rectangle
        If rtl Then
            textRect = New Rectangle(e.Bounds.X, e.Bounds.Y, Math.Max(0, e.Bounds.Width - textOffset), e.Bounds.Height)
        Else
            textRect = New Rectangle(e.Bounds.X + textOffset, e.Bounds.Y, Math.Max(0, e.Bounds.Width - textOffset), e.Bounds.Height)
        End If
        Dim flags As TextFormatFlags = TextFormatFlags.NoPrefix Or TextFormatFlags.SingleLine Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding
        If rtl Then
            flags = flags Or TextFormatFlags.Right Or TextFormatFlags.RightToLeft
        Else
            flags = flags Or TextFormatFlags.Left
        End If
        If lb.UseTabStops Then flags = flags Or TextFormatFlags.ExpandTabs
        TextRenderer.DrawText(g, text, e.Font, textRect, textColor, flags)

        If (e.State And DrawItemState.Focus) = DrawItemState.Focus AndAlso (e.State And DrawItemState.NoFocusRect) <> DrawItemState.NoFocusRect AndAlso enabled Then
            If dark Then
                Using pen As New Pen(If(selected, ThemedControlHelper.BlendColors(itemBack, textColor, 0.5), ThemedControlHelper.AccentColor()))
                    g.DrawRectangle(pen, New Rectangle(e.Bounds.X, e.Bounds.Y, e.Bounds.Width - 1, e.Bounds.Height - 1))
                End Using
            Else
                ControlPaint.DrawFocusRectangle(g, e.Bounds, textColor, itemBack)
            End If
        End If
    End Sub

End Class
