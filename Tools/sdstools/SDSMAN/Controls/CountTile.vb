Imports System.ComponentModel

Namespace Controls

    ''' <summary>
    ''' A dashboard tile: a large number over a caption, clickable like a link (mouse, Enter or
    ''' Space). The Overview page uses one per kind of object.
    ''' </summary>
    <DefaultEvent("Click")>
    <DesignerCategory("Code")>
    Public Class CountTile
        Inherits Control

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("CountTile")

        Private m_count As Integer
        Private m_caption As String = String.Empty
        Private m_countColor As Color = Color.Black
        Private Shared ReadOnly CountFont As New Font("Segoe UI Semibold", 20.25!)

        Private Shared ReadOnly TileBackColor As Color = Color.FromArgb(249, 249, 249)

        Public Sub New()
            SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.UserPaint Or ControlStyles.Selectable, True)
            MyBase.BackColor = TileBackColor
            MyBase.Cursor = Cursors.Hand
        End Sub

#Region "Designer defaults"

        ' The tile's look is its default, so the designer stores only what a page changes.

        Protected Overrides ReadOnly Property DefaultSize As Size
            Get
                Return New Size(150, 76)
            End Get
        End Property

        Protected Overrides ReadOnly Property DefaultMargin As Padding
            Get
                Return New Padding(0, 0, 10, 10)
            End Get
        End Property

        <DefaultValue(GetType(Color), "249, 249, 249")>
        Public Overrides Property BackColor As Color
            Get
                Return MyBase.BackColor
            End Get
            Set(value As Color)
                MyBase.BackColor = value
            End Set
        End Property

        <DefaultValue(GetType(Cursor), "Hand")>
        Public Overrides Property Cursor As Cursor
            Get
                Return MyBase.Cursor
            End Get
            Set(value As Cursor)
                MyBase.Cursor = value
            End Set
        End Property

        ''' <summary>Screen readers announce the tile as a link named "caption: count".</summary>
        Protected Overrides Function CreateAccessibilityInstance() As AccessibleObject
            Return New TileAccessibleObject(Me)
        End Function

        Private NotInheritable Class TileAccessibleObject
            Inherits ControlAccessibleObject

            Private ReadOnly m_tile As CountTile

            Public Sub New(tile As CountTile)
                MyBase.New(tile)
                m_tile = tile
            End Sub

            Public Overrides Property Name As String
                Get
                    Return String.Format("{0}: {1}", m_tile.Caption, m_tile.Count)
                End Get
                Set(value As String)
                End Set
            End Property

            Public Overrides ReadOnly Property Role As AccessibleRole
                Get
                    Return AccessibleRole.Link
                End Get
            End Property

            Public Overrides ReadOnly Property DefaultAction As String
                Get
                    Return Loc("Open.Label")
                End Get
            End Property

            Public Overrides Sub DoDefaultAction()
                m_tile.OnClick(EventArgs.Empty)
            End Sub
        End Class

#End Region

        <Category("Appearance"), DefaultValue(0)>
        Public Property Count As Integer
            Get
                Return m_count
            End Get
            Set(value As Integer)
                m_count = value
                Invalidate()
            End Set
        End Property

        <Category("Appearance"), DefaultValue("")>
        Public Property Caption As String
            Get
                Return m_caption
            End Get
            Set(value As String)
                m_caption = If(value, String.Empty)
                Invalidate()
            End Set
        End Property

        ''' <summary>Color of the number (amber when something waits, for example).</summary>
        <Category("Appearance")>
        Public Property CountColor As Color
            Get
                Return m_countColor
            End Get
            Set(value As Color)
                m_countColor = value
                Invalidate()
            End Set
        End Property

        Private Function ShouldSerializeCountColor() As Boolean
            Return m_countColor <> Color.Black
        End Function

        Private Sub ResetCountColor()
            CountColor = Color.Black
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            Dim g As Graphics = e.Graphics
            Dim border As Color = If(Focused, Ui.Accent, Ui.Hairline)
            Using pen As New Pen(border)
                g.DrawRectangle(pen, 0, 0, Width - 1, Height - 1)
            End Using
            ' Black, the default, means the theme's text color
            Dim countColor As Color = If(m_countColor.ToArgb() = Color.Black.ToArgb(), Ui.Foreground, m_countColor)
            TextRenderer.DrawText(g, m_count.ToString("N0"), CountFont, WindowHelper.ScalePositionLogical(10, 6), countColor, TextFormatFlags.NoPadding)
            Dim captionRect As New Rectangle(WindowHelper.ScaleLogical(12), Height - WindowHelper.ScaleLogical(28), Width - WindowHelper.ScaleLogical(16), WindowHelper.ScaleLogical(20))
            TextRenderer.DrawText(g, m_caption, Font, captionRect, Ui.Muted, TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPadding)
        End Sub

        Protected Overrides Sub OnGotFocus(e As EventArgs)
            MyBase.OnGotFocus(e)
            Invalidate()
        End Sub

        Protected Overrides Sub OnLostFocus(e As EventArgs)
            MyBase.OnLostFocus(e)
            Invalidate()
        End Sub

        Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
            MyBase.OnMouseDown(e)
            Focus()
        End Sub

        Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
            MyBase.OnKeyDown(e)
            If e.KeyCode = Keys.Enter OrElse e.KeyCode = Keys.Space Then
                OnClick(EventArgs.Empty)
                e.Handled = True
            End If
        End Sub

    End Class

End Namespace
