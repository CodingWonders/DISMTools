''' <summary>
''' Lays out the task groups of the home screen (the project view) so they fill the width of the window
''' </summary>
''' <remarks>
''' The task groups sit in FlowLayoutPanel1, which only places them; it never resizes them. Left alone, the groups keep their designer
''' width, so two columns fit only when the panel is a few pixels wider than two groups, and a vertical scroll bar (which appears when
''' the Quick Start group makes the content taller) is enough to drop everything to one column. Instead:
''' - As many columns fit as the width allows with groups at least 95% of their designer width, counting the vertical scroll bar
'''   whether it is shown or not, so showing it never changes the layout.
''' - The groups share the width of the columns, and their buttons stretch with them. The spacing between buttons and around them
'''   stays as it was designed.
''' - Quick Start spans every column, on a row of its own.
''' - When the panel keeps a scroll bar its content no longer needs, the scroll bars are reset. The panel lays out its groups at
'''   their old widths before they are resized (in one tall column at its designer width, or too wide for one column when it shrinks),
'''   and the scroll range of that layout can stay behind once the groups fit.
''' </remarks>
Partial Public Class MainForm

    ''' <summary>
    ''' The smallest a task group can get, as a fraction of its designer width. Below it, button texts would start to wrap or clip
    ''' </summary>
    Private Const HomeGroupMinimumScale As Double = 0.94999999999999996

    ''' <summary>
    ''' The bounds of the buttons of each task group, and of the groups, as the designer (and the DPI scaling) left them
    ''' </summary>
    Private homeGroupBounds As Dictionary(Of Control, Rectangle)

    ''' <summary>
    ''' Whether the form has loaded, so the controls have been scaled for the DPI and their bounds can be taken as the designed ones
    ''' </summary>
    Private homeLayoutReady As Boolean

    ''' <summary>
    ''' Whether a check for a scroll bar the content does not need is already queued
    ''' </summary>
    Private homeScrollCheckQueued As Boolean

    ''' <summary>
    ''' The task groups that share the columns, in the order they flow
    ''' </summary>
    Private ReadOnly Property HomeTaskGroups As Control()
        Get
            Return New Control() {GroupBox4, GroupBox5, GroupBox6, GroupBox7, GroupBox8, GroupBox9, GroupBox10}
        End Get
    End Property

    Private Sub MainForm_HomeLayout_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        homeLayoutReady = True
        ReflowHomeGroups()
    End Sub

    Private Sub FlowLayoutPanel1_Resize(sender As Object, e As EventArgs) Handles FlowLayoutPanel1.Resize
        ReflowHomeGroups()
    End Sub

    Private Sub FlowLayoutPanel1_Layout(sender As Object, e As LayoutEventArgs) Handles FlowLayoutPanel1.Layout
        ' The scroll bars are updated after the layout, so the check waits until the layout is over
        If homeScrollCheckQueued OrElse Not homeLayoutReady OrElse Not FlowLayoutPanel1.IsHandleCreated Then Exit Sub
        homeScrollCheckQueued = True
        FlowLayoutPanel1.BeginInvoke(New MethodInvoker(AddressOf ClearUnneededHomeScrollBar))
    End Sub

    ''' <summary>
    ''' Removes the scroll bars of the task groups that the content does not need. Turning automatic scrolling off and on again makes
    ''' the panel work out its scroll range from scratch, which keeps the scroll bars that are needed
    ''' </summary>
    Private Sub ClearUnneededHomeScrollBar()
        homeScrollCheckQueued = False
        If FlowLayoutPanel1.IsDisposed Then Exit Sub
        Dim visibleControls As List(Of Control) = FlowLayoutPanel1.Controls.Cast(Of Control)().Where(Function(control) control.Visible).ToList()
        If visibleControls.Count = 0 Then Exit Sub
        ' Bounds are relative to the scrolled view, so the scroll position (zero or negative) is taken out
        Dim contentWidth As Integer = visibleControls.Max(Function(control) control.Right + control.Margin.Right) -
                                      FlowLayoutPanel1.AutoScrollPosition.X + FlowLayoutPanel1.Padding.Right
        Dim contentHeight As Integer = visibleControls.Max(Function(control) control.Bottom + control.Margin.Bottom) -
                                       FlowLayoutPanel1.AutoScrollPosition.Y + FlowLayoutPanel1.Padding.Bottom
        Dim unneededVertical As Boolean = IsHomeScrollBarShown(WindowHelper.ScrollBarType.Vertical) AndAlso contentHeight <= FlowLayoutPanel1.ClientSize.Height
        Dim unneededHorizontal As Boolean = IsHomeScrollBarShown(WindowHelper.ScrollBarType.Horizontal) AndAlso contentWidth <= FlowLayoutPanel1.ClientSize.Width
        If Not unneededVertical AndAlso Not unneededHorizontal Then Exit Sub
        FlowLayoutPanel1.AutoScroll = False
        FlowLayoutPanel1.AutoScroll = True
    End Sub

    ''' <summary>
    ''' Gets whether the panel of the task groups shows a scroll bar, by what the panel knows or by the style of its window
    ''' </summary>
    Private Function IsHomeScrollBarShown(ScrollBar As WindowHelper.ScrollBarType) As Boolean
        Dim known As Boolean = If(ScrollBar = WindowHelper.ScrollBarType.Vertical, FlowLayoutPanel1.VerticalScroll.Visible, FlowLayoutPanel1.HorizontalScroll.Visible)
        Return known OrElse WindowHelper.IsScrollbarVisible(FlowLayoutPanel1.Handle, ScrollBar)
    End Function

    ''' <summary>
    ''' Sizes the task groups to fill the columns that fit, and Quick Start to span them
    ''' </summary>
    Private Sub ReflowHomeGroups()
        If Not homeLayoutReady OrElse FlowLayoutPanel1.ClientSize.Width <= 0 Then Exit Sub
        If homeGroupBounds Is Nothing Then CaptureHomeGroupBounds()

        Dim designWidth As Integer = homeGroupBounds(GroupBox4).Width
        Dim margin As Integer = GroupBox4.Margin.Horizontal
        Dim minimumWidth As Integer = CInt(Math.Ceiling(designWidth * HomeGroupMinimumScale))
        ' The scroll bar is counted when it is hidden too, so it showing up does not take the width two columns need. A pixel is left
        ' over, because groups that reach the right edge exactly make the panel show a horizontal scroll bar
        Dim available As Integer = FlowLayoutPanel1.ClientSize.Width - FlowLayoutPanel1.Padding.Horizontal - 1 -
                                   If(FlowLayoutPanel1.VerticalScroll.Visible, 0, SystemInformation.VerticalScrollBarWidth)
        Dim columns As Integer = Math.Max(1, available \ (minimumWidth + margin))
        Dim columnWidth As Integer = Math.Max(minimumWidth, available \ columns - margin)
        Dim rowWidth As Integer = columns * (columnWidth + margin) - margin

        FlowLayoutPanel1.SuspendLayout()
        Try
            For Each group As Control In HomeTaskGroups
                ResizeHomeGroup(group, columnWidth)
            Next
            ResizeHomeGroup(groupQuickStart, rowWidth)
            FlowLayoutPanel1.SetFlowBreak(groupQuickStart, True)
            ' The spacer at the end gives the last row some room above the bottom edge; it must not be wider than a row
            SpaceLabel.Width = rowWidth
        Finally
            FlowLayoutPanel1.ResumeLayout(True)
        End Try
    End Sub

    ''' <summary>
    ''' Takes the bounds of the groups and their buttons as designed. Buttons are positioned from those bounds from now on, so anchors
    ''' that stretch some of them are turned off
    ''' </summary>
    Private Sub CaptureHomeGroupBounds()
        homeGroupBounds = New Dictionary(Of Control, Rectangle)
        For Each group As Control In HomeTaskGroups.Concat({groupQuickStart})
            homeGroupBounds(group) = group.Bounds
            For Each child As Control In group.Controls
                homeGroupBounds(child) = child.Bounds
                child.Anchor = AnchorStyles.Top Or AnchorStyles.Left
            Next
        Next
    End Sub

    ''' <summary>
    ''' Resizes a group and stretches its buttons with it. The gaps between buttons and the margins around them keep their size: the
    ''' points halfway through each gap are what moves in proportion to the width
    ''' </summary>
    Private Sub ResizeHomeGroup(Group As Control, NewWidth As Integer)
        Dim designBounds As Rectangle = homeGroupBounds(Group)
        If Group.Width = NewWidth Then Exit Sub
        Group.Width = NewWidth

        Dim children As List(Of Control) = Group.Controls.Cast(Of Control)().Where(Function(child) homeGroupBounds.ContainsKey(child)).ToList()
        If children.Count = 0 Then Exit Sub
        ' The designed margin on each side of the buttons, and the gap between them
        Dim leftMargin As Integer = children.Min(Function(child) homeGroupBounds(child).Left)
        Dim rightMargin As Integer = designBounds.Width - children.Max(Function(child) homeGroupBounds(child).Right)
        Dim halfGap As Double = Math.Max(1, Math.Min(leftMargin, rightMargin)) / 2
        Dim designSpan As Double = designBounds.Width - 2 * halfGap
        Dim newSpan As Double = NewWidth - 2 * halfGap
        Dim scale As Double = newSpan / designSpan

        For Each child As Control In children
            Dim childBounds As Rectangle = homeGroupBounds(child)
            Dim newLeft As Integer = CInt(Math.Round(halfGap + (childBounds.Left - halfGap - halfGap) * scale + halfGap))
            Dim newRight As Integer = CInt(Math.Round(halfGap + (childBounds.Right + halfGap - halfGap) * scale - halfGap))
            child.SetBounds(newLeft, childBounds.Top, Math.Max(1, newRight - newLeft), childBounds.Height)
        Next
    End Sub

End Class
