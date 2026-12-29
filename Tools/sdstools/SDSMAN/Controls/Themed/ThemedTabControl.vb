Imports System.ComponentModel
Imports System.Drawing.Drawing2D

''' <summary>
''' A tab control that uses the current theme: a tab strip whose selected tab connects to the page
''' and carries an accent mark, hover feedback, and the theme's disabled foreground color when disabled
''' </summary>
''' <remarks>
''' Only top-aligned tabs with the normal appearance are painted; other layouts keep the native look.
''' In the designer it behaves exactly like a standard tab control
''' </remarks>
<ToolboxItem(True)>
Public Class ThemedTabControl
    Inherits TabControl

    Private ReadOnly _designMode As Boolean
    Private _ownerPaintFailed As Boolean
    Private _hoverIndex As Integer = -1

    Public Sub New()
        MyBase.New()
        _designMode = (LicenseManager.UsageMode = LicenseUsageMode.Designtime)
    End Sub

    Private Function ShouldPaint() As Boolean
        If _designMode OrElse _ownerPaintFailed Then Return False
        If Alignment <> TabAlignment.Top OrElse Appearance <> TabAppearance.Normal OrElse DrawMode <> TabDrawMode.Normal Then Return False
        Return ThemedControlHelper.HasTheme(Me)
    End Function

    Protected Overrides Sub WndProc(ByRef m As Message)
        If ShouldPaint() Then
            If m.Msg = ThemedNativeHelper.WM_ERASEBKGND Then
                m.Result = New IntPtr(1)
                Exit Sub
            End If
            If m.Msg = ThemedNativeHelper.WM_PAINT Then
                If Not ThemedNativeHelper.OwnerPaint(m, Me, AddressOf PaintTabs) Then
                    _ownerPaintFailed = True
                    Invalidate()
                End If
                Exit Sub
            End If
        End If
        MyBase.WndProc(m)
    End Sub

    Private Sub PaintTabs(g As Graphics)
        Dim parentBack As Color = ThemedButtonPainter.EffectiveBackColor(Parent)
        Dim border As Color = ThemedControlHelper.ControlBorder()
        Using brush As New SolidBrush(parentBack)
            g.FillRectangle(brush, ClientRectangle)
        End Using
        If TabCount = 0 Then Exit Sub

        ' Page area
        Dim stripBottom As Integer = 0
        For i As Integer = 0 To TabCount - 1
            stripBottom = Math.Max(stripBottom, GetTabRect(i).Bottom)
        Next
        Dim pageBack As Color = parentBack
        If SelectedTab IsNot Nothing Then pageBack = ThemedButtonPainter.EffectiveBackColor(SelectedTab)
        Dim body As New Rectangle(0, stripBottom, ClientSize.Width - 1, ClientSize.Height - stripBottom - 1)
        Using brush As New SolidBrush(pageBack)
            g.FillRectangle(brush, body)
        End Using
        Using pen As New Pen(border)
            g.DrawRectangle(pen, body)
        End Using

        ' Tabs (the selected one last, so it covers the body's top border)
        For i As Integer = 0 To TabCount - 1
            If i <> SelectedIndex Then PaintTab(g, i, False, parentBack, pageBack, border)
        Next
        If SelectedIndex >= 0 AndAlso SelectedIndex < TabCount Then PaintTab(g, SelectedIndex, True, parentBack, pageBack, border)
    End Sub

    Private Sub PaintTab(g As Graphics, index As Integer, selected As Boolean, parentBack As Color, pageBack As Color, border As Color)
        Dim page As TabPage = TabPages(index)
        Dim rect As Rectangle = GetTabRect(index)
        If selected Then rect = New Rectangle(rect.X - ThemedControlHelper.ScaleForDpi(2, g), rect.Y - ThemedControlHelper.ScaleForDpi(2, g), rect.Width + ThemedControlHelper.ScaleForDpi(4, g), rect.Height + ThemedControlHelper.ScaleForDpi(3, g))
        Dim hover As Boolean = (index = _hoverIndex AndAlso Enabled AndAlso Not selected)
        ' Square tabs on systems without rounded corners (before Windows 11)
        Dim radius As Integer = If(ThemedControlHelper.UseRoundedCorners(), ThemedControlHelper.ScaleForDpi(3, g), 0)

        Dim face As Color = If(selected, pageBack, If(hover, ThemedControlHelper.ControlFaceHover(), parentBack))
        Dim oldMode As SmoothingMode = g.SmoothingMode
        g.SmoothingMode = SmoothingMode.AntiAlias
        Try
            Using path As GraphicsPath = TopRoundedRect(New Rectangle(rect.X, rect.Y, rect.Width - 1, rect.Height), radius)
                Using brush As New SolidBrush(face)
                    g.FillPath(brush, path)
                End Using
                If selected OrElse hover Then
                    Using pen As New Pen(If(selected, border, ThemedControlHelper.BlendColors(border, parentBack, 0.4)))
                        g.DrawPath(pen, path)
                    End Using
                End If
            End Using
        Finally
            g.SmoothingMode = oldMode
        End Try
        If selected Then
            ' Joins the tab to the page, and marks it with the accent color
            Using brush As New SolidBrush(pageBack)
                g.FillRectangle(brush, New Rectangle(rect.X + 1, rect.Bottom - 1, rect.Width - 3, Math.Max(2, ThemedControlHelper.ScaleForDpi(2, g))))
            End Using
            Dim mark As Integer = Math.Max(2, ThemedControlHelper.ScaleForDpi(2, g))
            Using brush As New SolidBrush(If(Enabled, ThemedControlHelper.AccentColor(), ThemedControlHelper.BlendColors(ThemedControlHelper.AccentColor(), pageBack, 0.5)))
                g.FillRectangle(brush, New Rectangle(rect.X + radius, rect.Y, rect.Width - 1 - radius * 2, mark))
            End Using
        End If

        ' Image and text
        ' Windows sizes the tabs for their text, so the text gets the whole tab
        Dim content As Rectangle = rect
        Dim img As Image = Nothing
        If ImageList IsNot Nothing Then
            If page.ImageIndex >= 0 AndAlso page.ImageIndex < ImageList.Images.Count Then
                img = ImageList.Images(page.ImageIndex)
            ElseIf Not String.IsNullOrEmpty(page.ImageKey) AndAlso ImageList.Images.ContainsKey(page.ImageKey) Then
                img = ImageList.Images(page.ImageKey)
            End If
        End If
        Dim textColor As Color
        If Not Enabled Then
            textColor = ThemedControlHelper.DisabledForeColor()
        ElseIf selected OrElse hover Then
            textColor = ThemedControlHelper.ThemeForeColor()
        Else
            textColor = ThemedControlHelper.BlendColors(ThemedControlHelper.ThemeForeColor(), parentBack, 0.25)
        End If
        Dim flags As TextFormatFlags = TextFormatFlags.SingleLine Or TextFormatFlags.VerticalCenter Or TextFormatFlags.HorizontalCenter Or TextFormatFlags.NoPadding
        If Not ShowKeyboardCues Then flags = flags Or TextFormatFlags.HidePrefix
        If RightToLeft = RightToLeft.Yes Then flags = flags Or TextFormatFlags.RightToLeft
        If img IsNot Nothing Then
            Dim gap As Integer = ThemedControlHelper.ScaleForDpi(3, g)
            Dim textWidth As Integer = TextRenderer.MeasureText(g, page.Text, Font, content.Size, flags).Width
            Dim total As Integer = img.Width + gap + textWidth
            Dim x As Integer = content.X + Math.Max(0, (content.Width - total) \ 2)
            Dim imageRect As New Rectangle(x, content.Y + (content.Height - img.Height) \ 2, img.Width, img.Height)
            ThemedControlHelper.DrawImage(g, img, imageRect, Enabled, face)
            content = New Rectangle(imageRect.Right + gap, content.Y, Math.Max(0, content.Right - imageRect.Right - gap), content.Height)
            flags = (flags And Not TextFormatFlags.HorizontalCenter) Or TextFormatFlags.Left
        End If
        TextRenderer.DrawText(g, page.Text, Font, content, textColor, flags)

        If selected AndAlso Focused AndAlso ShowFocusCues Then
            Dim focusRect As Rectangle = Rectangle.Inflate(rect, -3, -3)
            Using pen As New Pen(ThemedControlHelper.BlendColors(ThemedControlHelper.AccentColor(), pageBack, 0.2))
                pen.DashStyle = DashStyle.Dot
                g.DrawRectangle(pen, focusRect.X, focusRect.Y + 1, focusRect.Width - 1, focusRect.Height - 1)
            End Using
        End If
    End Sub

    ''' <summary>
    ''' Creates a rectangle path with rounded top corners and a square bottom
    ''' </summary>
    Private Shared Function TopRoundedRect(rect As Rectangle, radius As Integer) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim d As Integer = Math.Min(radius * 2, Math.Min(rect.Width, rect.Height))
        If d <= 0 Then
            path.AddRectangle(rect)
            Return path
        End If
        path.AddLine(rect.X, rect.Bottom, rect.X, rect.Y + d \ 2)
        path.AddArc(rect.X, rect.Y, d, d, 180, 90)
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
        path.AddLine(rect.Right, rect.Y + d \ 2, rect.Right, rect.Bottom)
        Return path
    End Function

#Region "State"

    Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
        MyBase.OnMouseMove(e)
        Dim index As Integer = -1
        For i As Integer = 0 To TabCount - 1
            If GetTabRect(i).Contains(e.Location) Then
                index = i
                Exit For
            End If
        Next
        If index <> _hoverIndex Then
            _hoverIndex = index
            Invalidate()
        End If
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e)
        If _hoverIndex <> -1 Then
            _hoverIndex = -1
            Invalidate()
        End If
    End Sub

    Protected Overrides Sub OnSelectedIndexChanged(e As EventArgs)
        MyBase.OnSelectedIndexChanged(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        MyBase.OnEnabledChanged(e)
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

#End Region

End Class
