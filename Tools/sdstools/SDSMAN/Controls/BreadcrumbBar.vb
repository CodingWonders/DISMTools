Imports System.ComponentModel
Imports System.Drawing.Drawing2D

Namespace Controls

    ''' <summary>
    ''' Page title in the style of the Windows Settings app: the path of the selected tree node,
    ''' as "My Server › Drivers › Packages". Parent segments are dimmed and clickable. Clicking a
    ''' separator opens a menu with the pages under the segment before it, as in File Explorer;
    ''' while one is open, pointing at another separator switches to its menu, as in a menu bar.
    ''' Both raise NodeClicked so the form can go to that node.
    ''' </summary>
    Public Class BreadcrumbBar
        Inherits Control

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("BreadcrumbBar")

        Private Const Separator As String = "›"

        Private ReadOnly m_nodes As New List(Of TreeNode)()
        Private ReadOnly m_segments As New List(Of Segment)()
        Private m_hot As Integer = -1
        Private m_rootText As String
        ' The menu of a separator, the node whose pages it lists, and the node whose menu the
        ' mouse button that is down has just closed (so releasing it does not open it again).
        Private m_menu As ContextMenuStrip
        Private m_menuNode As TreeNode
        Private m_closedNode As TreeNode
        ' Runs only while a menu is open. Windows Forms keeps mouse moves from other controls then,
        ' so the bar has to look at where the pointer is.
        Private ReadOnly m_menuTimer As New Timer() With {.Interval = 50}

        Private Class Segment
            ''' <summary>The node to go to; for a separator, the one whose pages it lists.</summary>
            Public Node As TreeNode
            Public Text As String
            Public Bounds As Rectangle
            Public IsCurrent As Boolean
            Public IsSeparator As Boolean
        End Class

        ''' <summary>Raised when a parent segment, or a page in the menu of a separator, is clicked.</summary>
        Public Event NodeClicked As EventHandler(Of TreeViewEventArgs)

        Public Sub New()
            SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or
                     ControlStyles.ResizeRedraw Or ControlStyles.UserPaint Or
                     ControlStyles.SupportsTransparentBackColor, True)
            SetStyle(ControlStyles.Selectable, False)
            TabStop = False
            AccessibleRole = AccessibleRole.StaticText
            AddHandler m_menuTimer.Tick, AddressOf MenuTimer_Tick
        End Sub

        ''' <summary>Color of the parent segments and separators.</summary>
        <Category("Appearance")>
        Public Property ParentForeColor As Color = Color.FromArgb(110, 110, 110)

        ''' <summary>Text of the first segment; empty shows the text of the root node.</summary>
        <Category("Appearance"), DefaultValue("")>
        Public Property RootText As String
            Get
                Return If(m_rootText, String.Empty)
            End Get
            Set(value As String)
                m_rootText = value
                LayoutSegments()
                Invalidate()
            End Set
        End Property

        Private Function TextOf(node As TreeNode) As String
            Return If(node.Parent Is Nothing AndAlso RootText.Length > 0, RootText, node.Text)
        End Function

        ''' <summary>Shows the path from the root down to <paramref name="node"/>; Nothing clears it.</summary>
        Public Sub SetPath(node As TreeNode)
            m_nodes.Clear()
            Dim current As TreeNode = node
            While current IsNot Nothing
                m_nodes.Insert(0, current)
                current = current.Parent
            End While
            AccessibleName = String.Join(" > ", m_nodes.Select(Function(n As TreeNode) TextOf(n)))
            m_hot = -1
            LayoutSegments()
            Invalidate()
        End Sub

        Protected Overrides Sub OnSizeChanged(e As EventArgs)
            MyBase.OnSizeChanged(e)
            LayoutSegments()
        End Sub

        Protected Overrides Sub OnFontChanged(e As EventArgs)
            MyBase.OnFontChanged(e)
            LayoutSegments()
            Invalidate()
        End Sub

        Private Function Px(value As Integer) As Integer
            Return CInt(Math.Round(value * DeviceDpi / 96.0R))
        End Function

        Private Function Measure(text As String) As Integer
            ' Without a Graphics, MeasureText ignores NoPadding and the names come out too wide.
            Using g As Graphics = Graphics.FromHwnd(IntPtr.Zero)
                Return TextRenderer.MeasureText(g, text, Font, Size.Empty, TextFormatFlags.NoPadding Or TextFormatFlags.SingleLine).Width
            End Using
        End Function

        ''' <summary>
        ''' Lays the path out left to right. When it does not fit, the leading parents are
        ''' replaced by "…" one at a time; the current page always stays.
        ''' </summary>
        Private Sub LayoutSegments()
            m_segments.Clear()
            If m_nodes.Count = 0 Then Exit Sub

            ' A separator takes the space around it, which makes it easier to click.
            Dim sepWidth As Integer = Px(40)
            Dim ellipsisWidth As Integer = Measure("…")
            Dim last As TreeNode = m_nodes(m_nodes.Count - 1)
            Dim trailing As Integer = If(last.Nodes.Count > 0, sepWidth, 0)

            Dim skip As Integer = 0
            Do
                Dim total As Integer = trailing
                If skip > 0 Then total += ellipsisWidth + sepWidth
                For i As Integer = skip To m_nodes.Count - 1
                    total += Measure(TextOf(m_nodes(i)))
                    If i < m_nodes.Count - 1 Then total += sepWidth
                Next
                If total <= Width OrElse skip >= m_nodes.Count - 1 Then Exit Do
                skip += 1
            Loop

            Dim x As Integer = 0
            If skip > 0 Then
                x = AddSegment("…", m_nodes(skip - 1), x, ellipsisWidth, False, False)
                x = AddSegment(Separator, m_nodes(skip - 1), x, sepWidth, False, True)
            End If
            For i As Integer = skip To m_nodes.Count - 1
                Dim node As TreeNode = m_nodes(i)
                Dim isLast As Boolean = node Is last
                Dim w As Integer = Measure(TextOf(node))
                If isLast Then w = Math.Max(0, Math.Min(w, Width - x - trailing))
                x = AddSegment(TextOf(node), node, x, w, isLast, False)
                If Not isLast OrElse trailing > 0 Then x = AddSegment(Separator, node, x, sepWidth, False, True)
            Next
        End Sub

        ''' <summary>Adds a segment and returns where the next one starts.</summary>
        Private Function AddSegment(text As String, node As TreeNode, x As Integer, width As Integer, isCurrent As Boolean, isSeparator As Boolean) As Integer
            m_segments.Add(New Segment With {.Text = text, .Node = node, .IsCurrent = isCurrent, .IsSeparator = isSeparator, .Bounds = New Rectangle(x, 0, width, Height)})
            Return x + width
        End Function

        Private Function HitTest(pt As Point) As Integer
            For i As Integer = 0 To m_segments.Count - 1
                Dim s As Segment = m_segments(i)
                If Not s.IsCurrent AndAlso s.Bounds.Contains(pt) Then Return i
            Next
            Return -1
        End Function

        Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
            MyBase.OnMouseMove(e)
            Dim hot As Integer = HitTest(e.Location)
            If hot <> m_hot Then
                m_hot = hot
                Cursor = If(hot >= 0, Cursors.Hand, Cursors.Default)
                Invalidate()
            End If
        End Sub

        Protected Overrides Sub OnMouseLeave(e As EventArgs)
            MyBase.OnMouseLeave(e)
            If m_hot <> -1 Then
                m_hot = -1
                Cursor = Cursors.Default
                Invalidate()
            End If
        End Sub

        Protected Overrides Sub OnMouseClick(e As MouseEventArgs)
            MyBase.OnMouseClick(e)
            Dim closed As TreeNode = m_closedNode
            m_closedNode = Nothing
            If e.Button <> MouseButtons.Left Then Exit Sub
            Dim hit As Integer = HitTest(e.Location)
            If hit < 0 Then Exit Sub
            Dim s As Segment = m_segments(hit)
            If Not s.IsSeparator Then
                RaiseEvent NodeClicked(Me, New TreeViewEventArgs(s.Node))
            ElseIf s.Node IsNot closed Then
                ShowMenu(s)
            End If
        End Sub

        ''' <summary>Lists the pages under the node of a separator, each with an arrow, and the one on the current path in bold.</summary>
        Private Sub ShowMenu(separator As Segment)
            If m_menu IsNot Nothing Then
                If m_menu.Visible Then m_menu.Close()
                m_menu.Dispose()
            End If
            m_menu = New ContextMenuStrip() With {.ImageScalingSize = New Size(Px(16), Px(16))}
            Dim arrowName As String = If(Px(16) > 16, "arrow_right_glyph_32", "arrow_right_glyph")
            Dim selected As TreeNode = If(separator.Node.TreeView Is Nothing, Nothing, separator.Node.TreeView.SelectedNode)
            For Each child As TreeNode In separator.Node.Nodes
                ' An ampersand in the name of a group is not a shortcut key.
                Dim item As New ToolStripMenuItem(child.Text.Replace("&", "&&")) With {.Tag = child, .ToolTipText = child.ToolTipText}
                item.Image = ThemeHelper.GetGlyphResource(arrowName)
                If child Is selected OrElse m_nodes.Contains(child) Then
                    item.Font = New Font(m_menu.Font, FontStyle.Bold)
                    item.AccessibleName = Loc.Format("Current.Label", child.Text)
                End If
                AddHandler item.Click, AddressOf MenuItem_Click
                m_menu.Items.Add(item)
            Next
            If m_menu.Items.Count = 0 Then Exit Sub
            AddHandler m_menu.Closed, AddressOf Menu_Closed
            If ThemeHelper.CurrentTheme IsNot Nothing Then ThemeHelper.ApplyToolStripColors(m_menu)
            m_menuNode = separator.Node
            m_menu.Show(Me, New Point(separator.Bounds.Left, Height))
            m_menuTimer.Start()
            Invalidate()
        End Sub

        Private Sub MenuTimer_Tick(sender As Object, e As EventArgs)
            If m_menuNode Is Nothing Then
                m_menuTimer.Stop()
            ElseIf Not m_menu.Bounds.Contains(Cursor.Position) Then
                SwitchMenu(PointToClient(Cursor.Position))
            End If
        End Sub

        ''' <summary>
        ''' Moves the open menu to the separator at <paramref name="pt"/>, if there is another one.
        ''' Without an open menu nothing happens: only a click opens the first one.
        ''' </summary>
        Private Sub SwitchMenu(pt As Point)
            If m_menuNode Is Nothing Then Exit Sub
            Dim hit As Integer = HitTest(pt)
            If hit >= 0 AndAlso m_segments(hit).IsSeparator AndAlso m_segments(hit).Node IsNot m_menuNode Then ShowMenu(m_segments(hit))
        End Sub

        Private Sub MenuItem_Click(sender As Object, e As EventArgs)
            Dim node As TreeNode = DirectCast(DirectCast(sender, ToolStripMenuItem).Tag, TreeNode)
            ' A group may have been deleted while the menu was open.
            If node.TreeView IsNot Nothing Then RaiseEvent NodeClicked(Me, New TreeViewEventArgs(node))
        End Sub

        Private Sub Menu_Closed(sender As Object, e As ToolStripDropDownClosedEventArgs)
            Dim hit As Integer = HitTest(PointToClient(Cursor.Position))
            If e.CloseReason = ToolStripDropDownCloseReason.AppClicked AndAlso hit >= 0 AndAlso m_segments(hit).IsSeparator AndAlso m_segments(hit).Node Is m_menuNode Then
                m_closedNode = m_menuNode
            End If
            m_menuNode = Nothing
            m_menuTimer.Stop()
            Invalidate()
        End Sub

        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing Then
                m_menuTimer.Dispose()
                If m_menu IsNot Nothing Then m_menu.Dispose()
            End If
            MyBase.Dispose(disposing)
        End Sub

        ''' <summary>Draws a separator, as lines: the character of the font is too small to aim at.</summary>
        Private Sub DrawChevron(g As Graphics, bounds As Rectangle, color As Color)
            Dim halfWidth As Single = Px(12) / 4.0F
            Dim halfHeight As Single = Px(12) / 2.0F
            Dim cx As Single = bounds.Left + bounds.Width / 2.0F
            ' The middle of the capital letters beside it, which is not the middle of the line: the
            ' text is centered with the room for accents and descenders. Capitals are 0.7 em high.
            Dim family As FontFamily = Font.FontFamily
            Dim em As Single = Font.SizeInPoints * g.DpiY / 72.0F
            ' Whole pixels, as Windows places the text.
            Dim textTop As Integer = bounds.Top + (bounds.Height - Font.Height) \ 2
            Dim ascent As Integer = CInt(Math.Floor(em * family.GetCellAscent(Font.Style) / family.GetEmHeight(Font.Style)))
            Dim cy As Single = textTop + ascent - 0.35F * em
            Dim smoothing As SmoothingMode = g.SmoothingMode
            g.SmoothingMode = SmoothingMode.AntiAlias
            Using line As New Pen(color, Px(7) / 4.0F) With {.StartCap = LineCap.Round, .EndCap = LineCap.Round, .LineJoin = LineJoin.Round}
                g.DrawLines(line, New PointF() {New PointF(cx - halfWidth, cy - halfHeight), New PointF(cx + halfWidth, cy), New PointF(cx - halfWidth, cy + halfHeight)})
            End Using
            g.SmoothingMode = smoothing
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            Dim flags As TextFormatFlags = TextFormatFlags.VerticalCenter Or TextFormatFlags.Left Or TextFormatFlags.NoPadding Or
                        TextFormatFlags.SingleLine Or TextFormatFlags.EndEllipsis
            For i As Integer = 0 To m_segments.Count - 1
                Dim s As Segment = m_segments(i)
                Dim isOpen As Boolean = s.IsSeparator AndAlso s.Node Is m_menuNode
                If s.IsSeparator AndAlso (isOpen OrElse i = m_hot) Then
                    Dim margin As Integer = Px(3)
                    Using fill As New SolidBrush(If(isOpen, Ui.PressedFill, Ui.HoverFill))
                        e.Graphics.FillRectangle(fill, Rectangle.Inflate(s.Bounds, -margin, -margin))
                    End Using
                End If
                Dim color As Color = If(s.IsCurrent OrElse isOpen OrElse i = m_hot, ForeColor, ParentForeColor)
                If s.IsSeparator Then
                    DrawChevron(e.Graphics, s.Bounds, color)
                Else
                    TextRenderer.DrawText(e.Graphics, s.Text, Font, s.Bounds, color, flags)
                End If
            Next
        End Sub

    End Class

End Namespace
