Imports System.ComponentModel
Imports System.Runtime.InteropServices

Namespace Controls

    ''' <summary>
    ''' Read-only list of API objects, one row per item. The columns are declared in the page's
    ''' designer; the page binds each column to a function of the item with Bind
    ''' (the web console's table() specs). Clicking a column header sorts by it. The selection (one or several rows)
    ''' and the order are kept across reloads, and EmptyText is painted when the list is empty.
    ''' </summary>
    <DesignerCategory("Code")>
    Public Class ItemGrid
        Inherits DataGridView

        Private ReadOnly m_values As New Dictionary(Of DataGridViewColumn, Func(Of Object, Object))
        Private ReadOnly m_colors As New Dictionary(Of DataGridViewColumn, Func(Of Object, Color?))
        Private ReadOnly m_sortValues As New Dictionary(Of DataGridViewColumn, Func(Of Object, Object))
        Private m_sortColumn As DataGridViewColumn
        Private m_sortDescending As Boolean
        Private m_key As Func(Of Object, Object)
        Private m_items As New List(Of Object)
        Private m_emptyText As String = "Nothing to show."
        ' Selection rectangle dragged from the empty area: where it started and ends (down the whole list,
        ' so it survives scrolling), and the rows that were selected before it (Ctrl adds to them).
        Private m_banding As Boolean
        Private m_bandStart As Point
        Private m_bandEnd As Point
        Private ReadOnly m_bandBase As New HashSet(Of Integer)()
        ' A press on a selected row, kept back until it is known to be a click or the start of a drag.
        Private m_dragPress As MouseEventArgs
        ' The item where a selection with Shift starts (its key), and a press with Shift that was handled here.
        Private m_anchor As Object
        Private m_rangePress As Boolean
        Private m_selecting As Boolean
        Private ReadOnly m_bandTimer As New Timer() With {.Interval = 60}

        Public Sub New()
            Me.ReadOnly = True
            AllowUserToAddRows = False
            AllowUserToDeleteRows = False
            AllowUserToResizeRows = False
            AutoGenerateColumns = False
            SelectionMode = DataGridViewSelectionMode.FullRowSelect
            MultiSelect = True
            RowHeadersVisible = False
            BackgroundColor = Color.White
            BorderStyle = System.Windows.Forms.BorderStyle.None
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            GridColor = Ui.Hairline
            EnableHeadersVisualStyles = False
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
            ColumnHeadersDefaultCellStyle.BackColor = Color.White
            ColumnHeadersDefaultCellStyle.ForeColor = Ui.LightMuted
            ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White
            ColumnHeadersDefaultCellStyle.Padding = New Padding(2, 4, 2, 4)
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
            DefaultCellStyle.SelectionBackColor = Color.FromArgb(204, 228, 247)
            DefaultCellStyle.SelectionForeColor = Color.Black
            DefaultCellStyle.Padding = New Padding(2, 3, 2, 3)
            RowTemplate.Height = 26
            StandardTab = True
            AddHandler m_bandTimer.Tick, AddressOf BandTimer_Tick
        End Sub

        ''' <summary>
        ''' Scales what DataGridView leaves at its 96 DPI size when its form scales: the widths of the fixed
        ''' columns, the row height and the cell padding.
        ''' </summary>
        Protected Overrides Sub ScaleControl(factor As SizeF, specified As BoundsSpecified)
            MyBase.ScaleControl(factor, specified)
            ScaleGridMetrics(Me, factor, specified)
        End Sub

        ''' <summary>
        ''' Scales the column widths, row height and cell padding of a grid by the factor its form scales with.
        ''' Each dimension is scaled only in the call that scales the control's own width or height, so it is never
        ''' scaled twice.
        ''' </summary>
        Friend Shared Sub ScaleGridMetrics(grid As DataGridView, factor As SizeF, specified As BoundsSpecified)
            Dim scaleX As Boolean = (specified And BoundsSpecified.Width) <> 0 AndAlso factor.Width <> 1.0F
            Dim scaleY As Boolean = (specified And BoundsSpecified.Height) <> 0 AndAlso factor.Height <> 1.0F
            If scaleX Then
                For Each column As DataGridViewColumn In grid.Columns
                    column.MinimumWidth = Math.Max(2, CInt(Math.Round(column.MinimumWidth * factor.Width)))
                    If column.InheritedAutoSizeMode = DataGridViewAutoSizeColumnMode.None Then
                        column.Width = CInt(Math.Round(column.Width * factor.Width))
                    End If
                Next
            End If
            If scaleY Then
                grid.RowTemplate.Height = CInt(Math.Round(grid.RowTemplate.Height * factor.Height))
                For Each row As DataGridViewRow In grid.Rows
                    row.Height = CInt(Math.Round(row.Height * factor.Height))
                Next
                If grid.ColumnHeadersHeightSizeMode <> DataGridViewColumnHeadersHeightSizeMode.AutoSize Then
                    grid.ColumnHeadersHeight = CInt(Math.Round(grid.ColumnHeadersHeight * factor.Height))
                End If
            End If
            If scaleX OrElse scaleY Then
                Dim fx As Single = If(scaleX, factor.Width, 1.0F)
                Dim fy As Single = If(scaleY, factor.Height, 1.0F)
                grid.DefaultCellStyle.Padding = ScalePadding(grid.DefaultCellStyle.Padding, fx, fy)
                grid.ColumnHeadersDefaultCellStyle.Padding = ScalePadding(grid.ColumnHeadersDefaultCellStyle.Padding, fx, fy)
            End If
        End Sub

        Private Shared Function ScalePadding(p As Padding, fx As Single, fy As Single) As Padding
            Return New Padding(CInt(Math.Round(p.Left * fx)), CInt(Math.Round(p.Top * fy)), CInt(Math.Round(p.Right * fx)), CInt(Math.Round(p.Bottom * fy)))
        End Function

#Region "Designer defaults"

        ' The look set in the constructor is this control's default: these declarations tell the
        ' designer so, otherwise it copies every value into each page's InitializeComponent.

        <DefaultValue(True)>
        Public Shadows Property [ReadOnly] As Boolean
            Get
                Return MyBase.ReadOnly
            End Get
            Set(value As Boolean)
                MyBase.ReadOnly = value
            End Set
        End Property

        <DefaultValue(False)>
        Public Shadows Property AllowUserToAddRows As Boolean
            Get
                Return MyBase.AllowUserToAddRows
            End Get
            Set(value As Boolean)
                MyBase.AllowUserToAddRows = value
            End Set
        End Property

        <DefaultValue(False)>
        Public Shadows Property AllowUserToDeleteRows As Boolean
            Get
                Return MyBase.AllowUserToDeleteRows
            End Get
            Set(value As Boolean)
                MyBase.AllowUserToDeleteRows = value
            End Set
        End Property

        <DefaultValue(False)>
        Public Shadows Property AllowUserToResizeRows As Boolean
            Get
                Return MyBase.AllowUserToResizeRows
            End Get
            Set(value As Boolean)
                MyBase.AllowUserToResizeRows = value
            End Set
        End Property

        <DefaultValue(DataGridViewSelectionMode.FullRowSelect)>
        Public Shadows Property SelectionMode As DataGridViewSelectionMode
            Get
                Return MyBase.SelectionMode
            End Get
            Set(value As DataGridViewSelectionMode)
                MyBase.SelectionMode = value
            End Set
        End Property

        <DefaultValue(True)>
        Public Shadows Property MultiSelect As Boolean
            Get
                Return MyBase.MultiSelect
            End Get
            Set(value As Boolean)
                MyBase.MultiSelect = value
            End Set
        End Property

        <DefaultValue(False)>
        Public Shadows Property RowHeadersVisible As Boolean
            Get
                Return MyBase.RowHeadersVisible
            End Get
            Set(value As Boolean)
                MyBase.RowHeadersVisible = value
            End Set
        End Property

        <DefaultValue(GetType(Color), "White")>
        Public Shadows Property BackgroundColor As Color
            Get
                Return MyBase.BackgroundColor
            End Get
            Set(value As Color)
                MyBase.BackgroundColor = value
            End Set
        End Property

        <DefaultValue(System.Windows.Forms.BorderStyle.None)>
        Public Shadows Property BorderStyle As System.Windows.Forms.BorderStyle
            Get
                Return MyBase.BorderStyle
            End Get
            Set(value As System.Windows.Forms.BorderStyle)
                MyBase.BorderStyle = value
            End Set
        End Property

        <DefaultValue(DataGridViewCellBorderStyle.SingleHorizontal)>
        Public Shadows Property CellBorderStyle As DataGridViewCellBorderStyle
            Get
                Return MyBase.CellBorderStyle
            End Get
            Set(value As DataGridViewCellBorderStyle)
                MyBase.CellBorderStyle = value
            End Set
        End Property

        <DefaultValue(GetType(Color), "225, 225, 225")>
        Public Shadows Property GridColor As Color
            Get
                Return MyBase.GridColor
            End Get
            Set(value As Color)
                MyBase.GridColor = value
            End Set
        End Property

        <DefaultValue(False)>
        Public Shadows Property EnableHeadersVisualStyles As Boolean
            Get
                Return MyBase.EnableHeadersVisualStyles
            End Get
            Set(value As Boolean)
                MyBase.EnableHeadersVisualStyles = value
            End Set
        End Property

        <DefaultValue(DataGridViewHeaderBorderStyle.None)>
        Public Shadows Property ColumnHeadersBorderStyle As DataGridViewHeaderBorderStyle
            Get
                Return MyBase.ColumnHeadersBorderStyle
            End Get
            Set(value As DataGridViewHeaderBorderStyle)
                MyBase.ColumnHeadersBorderStyle = value
            End Set
        End Property

        <DefaultValue(DataGridViewColumnHeadersHeightSizeMode.AutoSize)>
        Public Shadows Property ColumnHeadersHeightSizeMode As DataGridViewColumnHeadersHeightSizeMode
            Get
                Return MyBase.ColumnHeadersHeightSizeMode
            End Get
            Set(value As DataGridViewColumnHeadersHeightSizeMode)
                MyBase.ColumnHeadersHeightSizeMode = value
            End Set
        End Property

        <DefaultValue(True)>
        Public Shadows Property StandardTab As Boolean
            Get
                Return MyBase.StandardTab
            End Get
            Set(value As Boolean)
                MyBase.StandardTab = value
            End Set
        End Property

        ''' <summary>Columns are always declared in the designer.</summary>
        <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Shadows Property AutoGenerateColumns As Boolean
            Get
                Return MyBase.AutoGenerateColumns
            End Get
            Set(value As Boolean)
                MyBase.AutoGenerateColumns = value
            End Set
        End Property

        ' The cell styles and row template are part of the theme: not stored per page.
        <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Shadows Property ColumnHeadersDefaultCellStyle As DataGridViewCellStyle
            Get
                Return MyBase.ColumnHeadersDefaultCellStyle
            End Get
            Set(value As DataGridViewCellStyle)
                MyBase.ColumnHeadersDefaultCellStyle = value
            End Set
        End Property

        <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Shadows Property DefaultCellStyle As DataGridViewCellStyle
            Get
                Return MyBase.DefaultCellStyle
            End Get
            Set(value As DataGridViewCellStyle)
                MyBase.DefaultCellStyle = value
            End Set
        End Property

        <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Shadows Property RowTemplate As DataGridViewRow
            Get
                Return MyBase.RowTemplate
            End Get
            Set(value As DataGridViewRow)
                MyBase.RowTemplate = value
            End Set
        End Property

#End Region

        ''' <summary>Text painted in the middle when there are no rows.</summary>
        <Category("Appearance"), DefaultValue("Nothing to show."), Description("Text shown when the list is empty.")>
        Public Property EmptyText As String
            Get
                Return m_emptyText
            End Get
            Set(value As String)
                m_emptyText = value
                Invalidate()
            End Set
        End Property

        ''' <summary>
        ''' Says what a column shows for an item of type <typeparamref name="T"/>, optionally
        ''' in a fixed-width font or in a color that depends on the item.
        ''' </summary>
        ''' <param name="sortBy">What the column is sorted by when the text does not give the order: a date or a size.</param>
        Public Sub Bind(Of T)(column As DataGridViewColumn, value As Func(Of T, Object), Optional mono As Boolean = False, Optional color As Func(Of T, Color?) = Nothing, Optional sortBy As Func(Of T, Object) = Nothing)
            m_values(column) = Function(item) value(DirectCast(item, T))
            m_sortValues(column) = If(sortBy Is Nothing, m_values(column), Function(item As Object) sortBy(DirectCast(item, T)))
            column.SortMode = DataGridViewColumnSortMode.Programmatic
            If color IsNot Nothing Then m_colors(column) = Function(item) color(DirectCast(item, T))
            If mono Then column.DefaultCellStyle.Font = Ui.MonoFont
        End Sub

        ''' <summary>Identifies an item across reloads, to keep it selected.</summary>
        Public Sub SetKey(Of T)(key As Func(Of T, Object))
            m_key = Function(item) key(DirectCast(item, T))
        End Sub

        <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public ReadOnly Property Items As IReadOnlyList(Of Object)
            Get
                Return m_items
            End Get
        End Property

        ''' <summary>The selected item, or Nothing when none or several are selected.</summary>
        <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public ReadOnly Property SelectedItem As Object
            Get
                If SelectedRows.Count <> 1 Then Return Nothing
                Return SelectedRows(0).Tag
            End Get
        End Property

        ''' <summary>The selected items, in the order of the list.</summary>
        Public Function SelectedItems(Of T)() As List(Of T)
            Return SelectedRows.Cast(Of DataGridViewRow)().OrderBy(Function(r As DataGridViewRow) r.Index).Select(Function(r As DataGridViewRow) r.Tag).OfType(Of T)().ToList()
        End Function

        ''' <summary>
        ''' Colors the grid with the current theme (see ThemeHelper.ApplyColors) and recolors the rows already shown.
        ''' </summary>
        Public Sub ApplyTheme()
            BackgroundColor = Ui.Window
            GridColor = Ui.Hairline
            ColumnHeadersDefaultCellStyle.BackColor = Ui.Window
            ColumnHeadersDefaultCellStyle.ForeColor = Ui.Muted
            ColumnHeadersDefaultCellStyle.SelectionBackColor = Ui.Window
            ColumnHeadersDefaultCellStyle.SelectionForeColor = Ui.Muted
            DefaultCellStyle.BackColor = Ui.Window
            DefaultCellStyle.ForeColor = Ui.Foreground
            DefaultCellStyle.SelectionBackColor = Ui.Selection
            DefaultCellStyle.SelectionForeColor = Ui.Foreground
            For Each row As DataGridViewRow In Rows
                For Each pair As KeyValuePair(Of DataGridViewColumn, Func(Of Object, Color?)) In m_colors
                    Dim c As Color? = pair.Value(row.Tag)
                    If c.HasValue Then row.Cells(pair.Key.Index).Style.ForeColor = c.Value
                Next
            Next
            Invalidate()
        End Sub

        ''' <summary>What the columns show of an item.</summary>
        Private Function ValuesOf(entry As Object) As Object()
            Dim values(Columns.Count - 1) As Object
            For Each column As DataGridViewColumn In Columns
                Dim compute As Func(Of Object, Object) = Nothing
                If m_values.TryGetValue(column, compute) Then
                    Try
                        values(column.Index) = compute(entry)
                    Catch ex As NullReferenceException
                        values(column.Index) = Nothing
                    End Try
                End If
            Next
            Return values
        End Function

        ''' <summary>
        ''' When the list has the same items in the same order as before, writes only the cells that differ, so an update costs
        ''' next to nothing and nothing moves or flickers. Returns False when the rows have to be made again.
        ''' </summary>
        Private Function UpdateRows(ordered As List(Of Object)) As Boolean
            If m_key Is Nothing OrElse ordered.Count = 0 OrElse ordered.Count <> RowCount Then Return False
            For i As Integer = 0 To ordered.Count - 1
                If Rows(i).Tag Is Nothing OrElse Not Equals(m_key(Rows(i).Tag), m_key(ordered(i))) Then Return False
            Next
            For i As Integer = 0 To ordered.Count - 1
                Dim row As DataGridViewRow = Rows(i)
                Dim values As Object() = ValuesOf(ordered(i))
                For column As Integer = 0 To values.Length - 1
                    If Not Equals(row.Cells(column).Value, values(column)) Then row.Cells(column).Value = values(column)
                Next
                For Each pair As KeyValuePair(Of DataGridViewColumn, Func(Of Object, Color?)) In m_colors
                    Dim cell As DataGridViewCell = row.Cells(pair.Key.Index)
                    Dim c As Color = If(pair.Value(ordered(i)), Color.Empty)
                    If c <> If(cell.HasStyle, cell.Style.ForeColor, Color.Empty) Then cell.Style.ForeColor = c
                Next
                row.Tag = ordered(i)
            Next
            Return True
        End Function

        ''' <summary>Shows other items, keeping the selected ones (by key) and the scroll position.</summary>
        Public Sub SetItems(items As IEnumerable)
            m_items = If(items Is Nothing, New List(Of Object), items.Cast(Of Object)().ToList())
            Dim ordered As List(Of Object) = InOrder(m_items).ToList()
            If UpdateRows(ordered) Then
                OnSelectionChanged(EventArgs.Empty)
                Exit Sub
            End If
            Dim selectedKeys As New HashSet(Of Object)()
            Dim currentKey As Object = Nothing
            If m_key IsNot Nothing Then
                For Each row As DataGridViewRow In SelectedRows
                    If row.Tag IsNot Nothing Then selectedKeys.Add(m_key(row.Tag))
                Next
                If CurrentRow IsNot Nothing AndAlso CurrentRow.Tag IsNot Nothing Then currentKey = m_key(CurrentRow.Tag)
            End If
            Dim firstRow As Integer = If(RowCount > 0, FirstDisplayedScrollingRowIndex, 0)
            Dim left As Integer = HorizontalScrollingOffset

            SuspendLayout()
            Rows.Clear()
            For Each entry As Object In ordered
                Dim row As DataGridViewRow = Rows(Rows.Add(ValuesOf(entry)))
                row.Tag = entry
                For Each pair As KeyValuePair(Of DataGridViewColumn, Func(Of Object, Color?)) In m_colors
                    Dim c As Color? = pair.Value(entry)
                    If c.HasValue Then row.Cells(pair.Key.Index).Style.ForeColor = c.Value
                Next
            Next
            ClearSelection()

            Dim restored As List(Of DataGridViewRow) = Rows.Cast(Of DataGridViewRow)().Where(Function(r As DataGridViewRow) selectedKeys.Count > 0 AndAlso selectedKeys.Contains(m_key(r.Tag))).ToList()
            If restored.Count = 0 Then
                CurrentCell = Nothing
            Else
                ' Moving the current cell selects its row only, so the others are selected after it.
                CurrentCell = If(restored.FirstOrDefault(Function(r As DataGridViewRow) Equals(m_key(r.Tag), currentKey)), restored(0)).Cells(0)
                For Each row As DataGridViewRow In restored
                    row.Selected = True
                Next
            End If
            If RowCount > 0 Then
                Try
                    FirstDisplayedScrollingRowIndex = Math.Min(Math.Max(0, firstRow), RowCount - 1)
                Catch ex As InvalidOperationException
                End Try
            End If
            ResumeLayout()
            If HorizontalScrollingOffset <> left Then HorizontalScrollingOffset = left
            Invalidate()
            OnSelectionChanged(EventArgs.Empty)
        End Sub

#Region "Sorting"

        ''' <summary>Sorts by the column that was clicked; clicking it again reverses the order.</summary>
        Protected Overrides Sub OnColumnHeaderMouseClick(e As DataGridViewCellMouseEventArgs)
            MyBase.OnColumnHeaderMouseClick(e)
            If e.Button <> MouseButtons.Left OrElse Not m_sortValues.ContainsKey(Columns(e.ColumnIndex)) Then Exit Sub
            Dim column As DataGridViewColumn = Columns(e.ColumnIndex)
            m_sortDescending = column Is m_sortColumn AndAlso Not m_sortDescending
            If m_sortColumn IsNot Nothing Then m_sortColumn.HeaderCell.SortGlyphDirection = SortOrder.None
            m_sortColumn = column
            column.HeaderCell.SortGlyphDirection = If(m_sortDescending, SortOrder.Descending, SortOrder.Ascending)
            SetItems(m_items)
        End Sub

        ''' <summary>The items in the order the user chose, or in the one they came in.</summary>
        Private Function InOrder(items As List(Of Object)) As IEnumerable(Of Object)
            If m_sortColumn Is Nothing Then Return items
            Dim value As Func(Of Object, Object) = m_sortValues(m_sortColumn)
            Dim key As Func(Of Object, Object) =
                Function(item As Object) As Object
                    Try
                        Return value(item)
                    Catch ex As NullReferenceException
                        Return Nothing
                    End Try
                End Function
            Return If(m_sortDescending, items.OrderByDescending(key, ValueComparer.Instance), items.OrderBy(key, ValueComparer.Instance))
        End Function

        ''' <summary>Compares numbers and dates by value, and texts as Explorer does: 9 goes before 10, also inside a version.</summary>
        Friend NotInheritable Class ValueComparer
            Implements IComparer(Of Object)

            Public Shared ReadOnly Instance As New ValueComparer()

            <DllImport("shlwapi.dll", CharSet:=CharSet.Unicode)>
            Private Shared Function StrCmpLogicalW(x As String, y As String) As Integer
            End Function

            Public Function Compare(x As Object, y As Object) As Integer Implements IComparer(Of Object).Compare
                If x IsNot Nothing AndAlso y IsNot Nothing AndAlso Not TypeOf x Is String AndAlso TypeOf x Is IComparable AndAlso x.GetType() Is y.GetType() Then
                    Return DirectCast(x, IComparable).CompareTo(y)
                End If
                Return StrCmpLogicalW(Convert.ToString(x), Convert.ToString(y))
            End Function
        End Class

#End Region

#Region "Selecting several rows with Shift, and the keyboard"

        ' The grid forgets where a selection starts when a row is deselected with Ctrl, and drops the other rows with
        ' Ctrl and Shift. This does both as Explorer does.

        Private Function KeyOf(row As DataGridViewRow) As Object
            If row Is Nothing OrElse row.Tag Is Nothing Then Return Nothing
            Return If(m_key Is Nothing, row.Tag, m_key(row.Tag))
        End Function

        ''' <summary>Selects the rows between the start of the selection and <paramref name="target"/>.</summary>
        ''' <param name="keep">Leaves the rows that are already selected as they are.</param>
        Private Sub SelectRange(target As Integer, keep As Boolean)
            Dim start As DataGridViewRow = If(m_anchor Is Nothing, Nothing, Rows.Cast(Of DataGridViewRow)().FirstOrDefault(Function(r As DataGridViewRow) Equals(KeyOf(r), m_anchor)))
            If start Is Nothing Then
                start = Rows(target)
                m_anchor = KeyOf(start)
            End If
            Dim first As Integer = Math.Min(start.Index, target)
            Dim last As Integer = Math.Max(start.Index, target)
            m_selecting = True
            Try
                Dim before As New HashSet(Of Integer)(SelectedRows.Cast(Of DataGridViewRow)().Select(Function(r As DataGridViewRow) r.Index))
                ' Moving the current cell selects its row only, so the others are selected after it.
                CurrentCell = Rows(target).Cells(Columns.GetFirstColumn(DataGridViewElementStates.Visible).Index)
                For Each row As DataGridViewRow In Rows
                    Dim wanted As Boolean = (row.Index >= first AndAlso row.Index <= last) OrElse (keep AndAlso before.Contains(row.Index))
                    If row.Selected <> wanted Then row.Selected = wanted
                Next
            Finally
                m_selecting = False
            End Try
            OnSelectionChanged(EventArgs.Empty)
        End Sub

        Protected Overrides Sub OnSelectionChanged(e As EventArgs)
            If Not m_selecting Then MyBase.OnSelectionChanged(e)
        End Sub

        ''' <summary>Enter does the same as a double click, and Shift with the arrows extends the selection from where it starts.</summary>
        Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
            If e.KeyData = Keys.Enter Then
                e.Handled = True
                If SelectedRows.Count = 1 Then OnCellDoubleClick(New DataGridViewCellEventArgs(0, SelectedRows(0).Index))
                Exit Sub
            End If
            If e.Shift AndAlso Not e.Alt AndAlso MultiSelect AndAlso CurrentRow IsNot Nothing Then
                Dim target As Integer = RowAfterKey(e.KeyCode, CurrentRow.Index)
                If target >= 0 Then
                    e.Handled = True
                    SelectRange(target, e.Control)
                    Exit Sub
                End If
            End If
            MyBase.OnKeyDown(e)
            If Not e.Shift AndAlso RowAfterKey(e.KeyCode, 0) >= 0 Then m_anchor = KeyOf(CurrentRow)
        End Sub

        ''' <summary>The row that a key moves to, or -1 when the key does not move.</summary>
        Private Function RowAfterKey(key As Keys, current As Integer) As Integer
            Dim target As Integer
            Select Case key
                Case Keys.Up : target = current - 1
                Case Keys.Down : target = current + 1
                Case Keys.PageUp : target = current - Math.Max(1, DisplayedRowCount(False) - 1)
                Case Keys.PageDown : target = current + Math.Max(1, DisplayedRowCount(False) - 1)
                Case Keys.Home : target = 0
                Case Keys.End : target = RowCount - 1
                Case Else : Return -1
            End Select
            Return Math.Max(0, Math.Min(RowCount - 1, target))
        End Function

#End Region

#Region "Selecting with the mouse"

        ' The grid itself selects by clicking (also with Ctrl) and by dragging over rows. This adds what
        ' starts in the empty area: a drag selects the rows it touches, and a click clears the selection.
        ' With DragItems, dragging rows that are already selected takes them elsewhere, as in Explorer.

        ''' <summary>Raised when the user starts to drag the selected rows (see <see cref="DragItems"/>).</summary>
        <Category("Action"), Description("The user starts to drag the selected rows.")>
        Public Event ItemsDragged As EventHandler

        ''' <summary>True when the selected rows can be dragged to another place.</summary>
        <Category("Behavior"), DefaultValue(False), Description("Whether the selected rows can be dragged to another place.")>
        Public Property DragItems As Boolean

        Private Function StartsDrag(e As MouseEventArgs) As Boolean
            If Not DragItems OrElse e.Button <> MouseButtons.Left OrElse e.Clicks > 1 OrElse (ModifierKeys And Keys.Shift) <> Keys.None Then Return False
            Dim hit As HitTestInfo = HitTest(e.X, e.Y)
            Return hit.Type = DataGridViewHitTestType.Cell AndAlso Rows(hit.RowIndex).Selected
        End Function

        Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
            m_dragPress = If(StartsDrag(e), e, Nothing)
            If m_dragPress IsNot Nothing Then
                Focus()
                Exit Sub
            End If
            Dim hit As HitTestInfo = HitTest(e.X, e.Y)
            If e.Button = MouseButtons.Left AndAlso hit.Type = DataGridViewHitTestType.Cell Then
                If MultiSelect AndAlso (ModifierKeys And Keys.Shift) <> Keys.None Then
                    m_rangePress = True
                    Focus()
                    SelectRange(hit.RowIndex, (ModifierKeys And Keys.Control) <> Keys.None)
                    Exit Sub
                End If
                m_anchor = KeyOf(Rows(hit.RowIndex))
            End If
            MyBase.OnMouseDown(e)
            If Not MultiSelect OrElse e.Button <> MouseButtons.Left OrElse HitTest(e.X, e.Y).Type <> DataGridViewHitTestType.None Then Exit Sub
            Focus()
            m_bandBase.Clear()
            If (ModifierKeys And (Keys.Control Or Keys.Shift)) <> Keys.None Then
                For Each row As DataGridViewRow In SelectedRows
                    m_bandBase.Add(row.Index)
                Next
            Else
                ClearSelection()
            End If
            m_bandStart = ToList(e.Location)
            m_bandEnd = m_bandStart
            m_banding = True
            Capture = True
            m_bandTimer.Start()
        End Sub

        Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
            If m_dragPress IsNot Nothing AndAlso e.Button = MouseButtons.Left Then
                Dim still As Size = SystemInformation.DragSize
                If Math.Abs(e.X - m_dragPress.X) * 2 > still.Width OrElse Math.Abs(e.Y - m_dragPress.Y) * 2 > still.Height Then
                    m_dragPress = Nothing
                    RaiseEvent ItemsDragged(Me, EventArgs.Empty)
                End If
                Exit Sub
            End If
            MyBase.OnMouseMove(e)
            If m_banding Then MoveBand(e.Location)
        End Sub

        Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
            If m_rangePress AndAlso e.Button = MouseButtons.Left Then
                m_rangePress = False
                Exit Sub
            End If
            If m_dragPress IsNot Nothing AndAlso e.Button = MouseButtons.Left Then
                ' It was a click after all: the grid gets the press now.
                Dim press As MouseEventArgs = m_dragPress
                m_dragPress = Nothing
                Dim hit As HitTestInfo = HitTest(press.X, press.Y)
                If hit.RowIndex >= 0 Then m_anchor = KeyOf(Rows(hit.RowIndex))
                MyBase.OnMouseDown(press)
            End If
            MyBase.OnMouseUp(e)
            If e.Button = MouseButtons.Left Then EndBand()
        End Sub

        Protected Overrides Sub OnMouseCaptureChanged(e As EventArgs)
            MyBase.OnMouseCaptureChanged(e)
            If Not Capture Then EndBand()
        End Sub

        Private Sub EndBand()
            If Not m_banding Then Exit Sub
            m_banding = False
            m_bandTimer.Stop()
            Invalidate()
        End Sub

        ''' <summary>A point of the window as a point of the whole list, scrolled part included.</summary>
        Private Function ToList(pt As Point) As Point
            Return New Point(pt.X + HorizontalScrollingOffset, pt.Y - ColumnHeadersHeight + VerticalScrollingOffset)
        End Function

        Private Sub MoveBand(pt As Point)
            m_bandEnd = ToList(pt)
            Dim top As Integer = Math.Min(m_bandStart.Y, m_bandEnd.Y)
            Dim bottom As Integer = Math.Max(m_bandStart.Y, m_bandEnd.Y)
            Dim y As Integer = 0
            For Each row As DataGridViewRow In Rows
                Dim touched As Boolean = y <= bottom AndAlso y + row.Height > top
                Dim wanted As Boolean = touched OrElse m_bandBase.Contains(row.Index)
                If row.Selected <> wanted Then row.Selected = wanted
                y += row.Height
            Next
            Invalidate()
        End Sub

        ''' <summary>Scrolls while the rectangle is dragged past the top or the bottom of the list.</summary>
        Private Sub BandTimer_Tick(sender As Object, e As EventArgs)
            If m_banding Then ScrollBand(PointToClient(Cursor.Position))
        End Sub

        Private Sub ScrollBand(pt As Point)
            Dim first As Integer = FirstDisplayedScrollingRowIndex
            If first < 0 Then Exit Sub
            If pt.Y < ColumnHeadersHeight AndAlso first > 0 Then
                FirstDisplayedScrollingRowIndex = first - 1
            ElseIf pt.Y > ClientSize.Height AndAlso first + DisplayedRowCount(False) < RowCount Then
                FirstDisplayedScrollingRowIndex = first + 1
            Else
                Exit Sub
            End If
            MoveBand(pt)
        End Sub

        Private Sub PaintBand(g As Graphics)
            Dim offset As Point = ToList(Point.Empty)
            Dim band As Rectangle = Rectangle.FromLTRB(Math.Min(m_bandStart.X, m_bandEnd.X) - offset.X, Math.Min(m_bandStart.Y, m_bandEnd.Y) - offset.Y,
                                                       Math.Max(m_bandStart.X, m_bandEnd.X) - offset.X, Math.Max(m_bandStart.Y, m_bandEnd.Y) - offset.Y)
            Dim area As New Rectangle(0, ColumnHeadersHeight, ClientSize.Width, ClientSize.Height - ColumnHeadersHeight)
            band.Intersect(New Rectangle(area.X, area.Y, area.Width - 1, area.Height - 1))
            If band.Width < 2 OrElse band.Height < 2 Then Exit Sub
            Using fill As New SolidBrush(Color.FromArgb(48, Ui.Accent)), line As New Pen(Ui.Accent)
                g.FillRectangle(fill, band)
                g.DrawRectangle(line, band)
            End Using
        End Sub

        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing Then m_bandTimer.Dispose()
            MyBase.Dispose(disposing)
        End Sub

#End Region

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            If m_banding Then PaintBand(e.Graphics)
            If RowCount = 0 AndAlso Not String.IsNullOrEmpty(m_emptyText) Then
                Dim top As Integer = If(ColumnHeadersVisible, ColumnHeadersHeight, 0) + WindowHelper.ScaleLogical(24)
                TextRenderer.DrawText(e.Graphics, m_emptyText, Font, New Rectangle(0, top, Width, WindowHelper.ScaleLogical(40)), Ui.Muted, TextFormatFlags.HorizontalCenter Or TextFormatFlags.WordBreak)
            End If
        End Sub

        Protected Overrides Sub OnResize(e As EventArgs)
            MyBase.OnResize(e)
            If RowCount = 0 Then Invalidate()
        End Sub

    End Class


    ''' <summary>A list of check boxes (driver groups). Shift ticks every entry from the one clicked before.</summary>
    <DesignerCategory("Code")>
    Public Class CheckList
        Inherits CheckedListBox

        Private m_lastClicked As Integer = -1

        Public Sub New()
            CheckOnClick = True
            IntegralHeight = False
            Height = 140
            BorderStyle = BorderStyle.FixedSingle
            Font = Ui.BodyFont
        End Sub

        ''' <summary>Adds an entry that shows <paramref name="label"/> and carries <paramref name="value"/>.</summary>
        Public Sub AddEntry(value As Object, label As String, Optional isChecked As Boolean = False)
            Items.Add(New ListEntry(value, label), isChecked)
        End Sub

        Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
            MyBase.OnMouseUp(e)
            Dim index As Integer = IndexFromPoint(e.Location)
            If e.Button <> MouseButtons.Left OrElse index < 0 Then Exit Sub
            If (ModifierKeys And Keys.Shift) <> Keys.None AndAlso m_lastClicked >= 0 AndAlso m_lastClicked < Items.Count Then
                Dim ticked As Boolean = GetItemChecked(index)
                For i As Integer = Math.Min(index, m_lastClicked) To Math.Max(index, m_lastClicked)
                    SetItemChecked(i, ticked)
                Next
            End If
            m_lastClicked = index
        End Sub

        Public Function CheckedValues() As List(Of Object)
            Return CheckedItems.Cast(Of ListEntry)().Select(Function(e) e.Value).ToList()
        End Function

        Private NotInheritable Class ListEntry
            Public ReadOnly Value As Object
            Private ReadOnly m_label As String

            Public Sub New(value As Object, label As String)
                Me.Value = value
                m_label = label
            End Sub

            Public Overrides Function ToString() As String
                Return m_label
            End Function
        End Class

    End Class

End Namespace
