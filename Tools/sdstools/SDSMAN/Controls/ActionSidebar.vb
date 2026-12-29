Imports System.ComponentModel

Namespace Controls

    ''' <summary>
    ''' The actions of a page as a sidebar: a tool strip that stacks its buttons, all as wide as
    ''' the sidebar. A label starts a group and shows only while the group has a visible action;
    ''' separators at the edge of what is visible are hidden too. Dock it to the right edge of the page, and add
    ''' its items in the designer as for any tool strip.
    ''' </summary>
    <Description("Actions of a page, stacked in groups.")>
    Public Class ActionSidebar
        Inherits ToolStrip

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("ActionSidebar")

        Private Const ItemHeight As Integer = 26

        Private Const GlyphSize As Integer = 16

        Private ReadOnly m_glyphs As New Dictionary(Of ToolStripItem, String)()
        Private ReadOnly m_shortcuts As New List(Of Shortcut)()
        Private m_arranging As Boolean

        ''' <summary>The keys of an action, which may only work while a list has the focus.</summary>
        Private NotInheritable Class Shortcut
            Public Item As ToolStripItem
            Public Keys As Keys
            Public List As Control
        End Class

        Public Sub New()
            MyBase.New()
            AutoSize = False
            GripStyle = ToolStripGripStyle.Hidden
            LayoutStyle = ToolStripLayoutStyle.VerticalStackWithOverflow
            TabStop = True
            AccessibleName = Loc("Actions.Label")
            ImageScalingSize = WindowHelper.ScaleSizeLogical(GlyphSize, GlyphSize)
        End Sub

        Protected Overrides ReadOnly Property DefaultDock As DockStyle
            Get
                Return DockStyle.Right
            End Get
        End Property

        Protected Overrides Sub OnItemAdded(e As ToolStripItemEventArgs)
            MyBase.OnItemAdded(e)
            AddHandler e.Item.AvailableChanged, AddressOf Item_AvailableChanged
            Dim button As ToolStripButton = TryCast(e.Item, ToolStripButton)
            If button IsNot Nothing Then button.TextAlign = ContentAlignment.MiddleLeft
            If TypeOf e.Item Is ToolStripLabel Then e.Item.TextAlign = ContentAlignment.BottomLeft
        End Sub

        Protected Overrides Sub OnItemRemoved(e As ToolStripItemEventArgs)
            RemoveHandler e.Item.AvailableChanged, AddressOf Item_AvailableChanged
            MyBase.OnItemRemoved(e)
        End Sub

        ''' <summary>
        ''' Shows a glyph before the text of an action. <paramref name="resourceName"/> is the 16 pixel
        ''' resource; the one that ends in _32 is used on scaled displays. The theme picks the variant.
        ''' </summary>
        Public Sub SetGlyph(item As ToolStripItem, resourceName As String)
            Dim current As String = Nothing
            If m_glyphs.TryGetValue(item, current) AndAlso current = resourceName Then Exit Sub
            m_glyphs(item) = resourceName
            item.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText
            item.ImageAlign = ContentAlignment.MiddleLeft
            LoadGlyph(item, resourceName)
        End Sub

        ''' <summary>Gives an action a keyboard shortcut, which its tooltip shows.</summary>
        ''' <param name="list">The shortcut only works while this list has the focus: Delete also has a use in a text box.</param>
        Public Sub SetShortcut(item As ToolStripItem, keys As Keys, Optional list As Control = Nothing)
            m_shortcuts.Add(New Shortcut With {.Item = item, .Keys = keys, .List = list})
            item.AutoToolTip = False
            AddHandler item.TextChanged, AddressOf ShortcutItem_TextChanged
            ShortcutItem_TextChanged(item, EventArgs.Empty)
        End Sub

        Private Sub ShortcutItem_TextChanged(sender As Object, e As EventArgs)
            Dim item As ToolStripItem = DirectCast(sender, ToolStripItem)
            Dim keys As Keys = m_shortcuts.First(Function(s As Shortcut) s.Item Is item).Keys
            item.ToolTipText = String.Format("{0} ({1})", item.Text, TypeDescriptor.GetConverter(GetType(Keys)).ConvertToString(keys))
        End Sub

        ''' <summary>The action that some keys run now, or Nothing. It can be disabled.</summary>
        Public Function FindShortcut(keys As Keys) As ToolStripItem
            Dim found As Shortcut = m_shortcuts.FirstOrDefault(Function(s As Shortcut) s.Keys = keys AndAlso s.Item.Available AndAlso (s.List Is Nothing OrElse s.List.ContainsFocus))
            Return If(found Is Nothing, Nothing, found.Item)
        End Function

        ''' <summary>Loads the glyphs again for the current theme (ThemeHelper calls it when the theme changes).</summary>
        Public Sub ApplyGlyphs()
            For Each glyph As KeyValuePair(Of ToolStripItem, String) In m_glyphs
                LoadGlyph(glyph.Key, glyph.Value)
            Next
        End Sub

        Private Sub LoadGlyph(item As ToolStripItem, resourceName As String)
            Dim old As Image = item.Image
            item.Image = ThemeHelper.GetGlyphResource(If(ImageScalingSize.Width > GlyphSize, resourceName & "_32", resourceName))
            If old IsNot Nothing Then old.Dispose()
        End Sub

        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing Then
                For Each item As ToolStripItem In m_glyphs.Keys
                    If item.Image IsNot Nothing Then item.Image.Dispose()
                Next
                m_glyphs.Clear()
            End If
            MyBase.Dispose(disposing)
        End Sub

        Private Sub Item_AvailableChanged(sender As Object, e As EventArgs)
            If Not m_arranging Then ArrangeGroups()
        End Sub

        ''' <summary>
        ''' Hides labels and separators that have no visible action to introduce or divide, and the
        ''' whole sidebar when no action is left (a Reader on a page of write actions).
        ''' </summary>
        Private Sub ArrangeGroups()
            m_arranging = True
            Try
                Dim label As ToolStripItem = Nothing
                Dim separator As ToolStripItem = Nothing
                Dim groupHasActions As Boolean = False
                Dim anyAction As Boolean = False
                For Each item As ToolStripItem In Items
                    If TypeOf item Is ToolStripLabel Then
                        label = item
                        separator = Nothing
                        groupHasActions = False
                        item.Available = False
                    ElseIf TypeOf item Is ToolStripSeparator Then
                        If groupHasActions Then separator = item
                        item.Available = False
                    ElseIf item.Available Then
                        If label IsNot Nothing Then label.Available = True
                        If separator IsNot Nothing Then separator.Available = True
                        separator = Nothing
                        groupHasActions = True
                        anyAction = True
                    End If
                Next
                Visible = anyAction
            Finally
                m_arranging = False
            End Try
        End Sub

        Protected Overrides Sub OnLayout(e As LayoutEventArgs)
            ' The stack layout keeps each item at its own width: stretch them first.
            For Each item As ToolStripItem In Items
                If TypeOf item Is ToolStripSeparator Then Continue For
                Dim width As Integer = DisplayRectangle.Width - item.Margin.Horizontal
                Dim height As Integer = WindowHelper.ScaleLogical(ItemHeight)
                item.AutoSize = False
                If width > 0 AndAlso (item.Width <> width OrElse item.Height <> height) Then item.Size = New Size(width, height)
            Next
            MyBase.OnLayout(e)
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            Using line As New Pen(Ui.Hairline)
                e.Graphics.DrawLine(line, 0, 0, 0, Height)
            End Using
        End Sub

    End Class

End Namespace
