Imports System.ComponentModel
Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging

Namespace Controls

    ''' <summary>
    ''' Shows a picture behind a round window, as the account avatar will show it. The picture is moved by
    ''' dragging it or with the arrow keys, and zoomed with the mouse wheel or the plus and minus keys.
    ''' CropArea is the square of the picture that is in the window.
    ''' </summary>
    Public Class PictureCropper
        Inherits Control

        ''' <summary>At 1 the shorter side of the picture fills the window.</summary>
        Public Const MinZoom As Single = 1.0F
        Public Const MaxZoom As Single = 5.0F

        ''' <summary>Longest the shorter side of the painted copy gets: large photos would drag slowly.</summary>
        Private Const PreviewSide As Integer = 1000
        Private Const WheelNotch As Integer = 120

        ' A reduced copy for painting. Positions are in pixels of the original picture.
        Private m_preview As Bitmap
        Private m_pictureSize As Size
        Private m_zoom As Single = MinZoom
        Private m_center As PointF
        Private m_dragging As Boolean
        Private m_dragLast As Point

        ''' <summary>The zoom was changed, from code or by the user.</summary>
        Public Event ZoomChanged As EventHandler

        Public Sub New()
            SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or
                     ControlStyles.ResizeRedraw Or ControlStyles.UserPaint Or ControlStyles.Selectable, True)
            TabStop = True
            Cursor = Cursors.SizeAll
            AccessibleRole = AccessibleRole.Graphic
        End Sub

        ''' <summary>Shows a picture, centered and not zoomed. The control keeps its own copy.</summary>
        Public Sub SetPicture(picture As Image)
            If m_preview IsNot Nothing Then m_preview.Dispose()
            m_preview = Nothing
            m_pictureSize = Size.Empty
            If picture IsNot Nothing Then
                m_pictureSize = picture.Size
                Dim ratio As Double = Math.Min(1.0R, PreviewSide / Math.Min(picture.Width, picture.Height))
                m_preview = New Bitmap(Math.Max(1, CInt(picture.Width * ratio)), Math.Max(1, CInt(picture.Height * ratio)), PixelFormat.Format32bppPArgb)
                Using g As Graphics = Graphics.FromImage(m_preview)
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality
                    g.DrawImage(picture, New Rectangle(Point.Empty, m_preview.Size))
                End Using
            End If
            m_center = New PointF(m_pictureSize.Width / 2.0F, m_pictureSize.Height / 2.0F)
            Zoom = MinZoom
            Invalidate()
        End Sub

        ''' <summary>How much the picture is enlarged, from MinZoom to MaxZoom. Setting it keeps the middle in place.</summary>
        <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property Zoom As Single
            Get
                Return m_zoom
            End Get
            Set(value As Single)
                Dim window As RectangleF = WindowArea()
                ZoomAt(value, New PointF(window.X + window.Width / 2.0F, window.Y + window.Height / 2.0F))
            End Set
        End Property

        ''' <summary>The square that is in the window, in pixels of the original picture.</summary>
        <Browsable(False)>
        Public ReadOnly Property CropArea As RectangleF
            Get
                Dim side As Single = CropSide()
                Return New RectangleF(m_center.X - side / 2.0F, m_center.Y - side / 2.0F, side, side)
            End Get
        End Property

        Private Function CropSide() As Single
            Return Math.Min(m_pictureSize.Width, m_pictureSize.Height) / m_zoom
        End Function

        ''' <summary>The square around the round window, in the middle of the control.</summary>
        Private Function WindowArea() As RectangleF
            Dim side As Integer = Math.Max(1, Math.Min(ClientSize.Width, ClientSize.Height) - 2 * WindowHelper.ScaleLogical(12))
            Return New RectangleF((ClientSize.Width - side) / 2.0F, (ClientSize.Height - side) / 2.0F, side, side)
        End Function

        ''' <summary>Zooms while the part of the picture under a point of the control stays there.</summary>
        Private Sub ZoomAt(value As Single, location As PointF)
            Dim window As RectangleF = WindowArea()
            Dim offsetX As Single = (location.X - window.X - window.Width / 2.0F) / window.Width
            Dim offsetY As Single = (location.Y - window.Y - window.Height / 2.0F) / window.Height
            Dim oldSide As Single = CropSide()
            Dim oldZoom As Single = m_zoom
            m_zoom = Math.Max(MinZoom, Math.Min(MaxZoom, value))
            Dim change As Single = oldSide - CropSide()
            MoveTo(m_center.X + offsetX * change, m_center.Y + offsetY * change)
            If m_zoom <> oldZoom Then RaiseEvent ZoomChanged(Me, EventArgs.Empty)
        End Sub

        ''' <summary>Puts a point of the picture in the middle, as far as the picture still fills the window.</summary>
        Private Sub MoveTo(x As Single, y As Single)
            Dim half As Single = CropSide() / 2.0F
            m_center = New PointF(Math.Max(half, Math.Min(m_pictureSize.Width - half, x)),
                                  Math.Max(half, Math.Min(m_pictureSize.Height - half, y)))
            Invalidate()
        End Sub

        ''' <summary>Moves the picture by a distance on the screen.</summary>
        Private Sub MoveBy(dx As Integer, dy As Integer)
            Dim perPixel As Single = CropSide() / WindowArea().Width
            MoveTo(m_center.X - dx * perPixel, m_center.Y - dy * perPixel)
        End Sub

#Region "Input"

        Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
            MyBase.OnMouseDown(e)
            Focus()
            If e.Button <> MouseButtons.Left Then Exit Sub
            m_dragging = True
            m_dragLast = e.Location
        End Sub

        Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
            MyBase.OnMouseMove(e)
            If Not m_dragging Then Exit Sub
            MoveBy(e.X - m_dragLast.X, e.Y - m_dragLast.Y)
            m_dragLast = e.Location
        End Sub

        Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
            MyBase.OnMouseUp(e)
            If e.Button = MouseButtons.Left Then m_dragging = False
        End Sub

        Protected Overrides Sub OnMouseCaptureChanged(e As EventArgs)
            MyBase.OnMouseCaptureChanged(e)
            If Not Capture Then m_dragging = False
        End Sub

        Protected Overrides Sub OnMouseWheel(e As MouseEventArgs)
            MyBase.OnMouseWheel(e)
            Dim handled As HandledMouseEventArgs = TryCast(e, HandledMouseEventArgs)
            If handled IsNot Nothing Then handled.Handled = True
            ZoomAt(CSng(m_zoom * Math.Pow(1.1R, e.Delta / WheelNotch)), e.Location)
        End Sub

        Protected Overrides Function IsInputKey(keyData As Keys) As Boolean
            Select Case keyData
                Case Keys.Left, Keys.Right, Keys.Up, Keys.Down
                    Return True
            End Select
            Return MyBase.IsInputKey(keyData)
        End Function

        Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
            MyBase.OnKeyDown(e)
            Dim distance As Integer = WindowHelper.ScaleLogical(8)
            Select Case e.KeyCode
                Case Keys.Left
                    MoveBy(-distance, 0)
                Case Keys.Right
                    MoveBy(distance, 0)
                Case Keys.Up
                    MoveBy(0, -distance)
                Case Keys.Down
                    MoveBy(0, distance)
                Case Keys.Add, Keys.Oemplus
                    Zoom = m_zoom * 1.1F
                Case Keys.Subtract, Keys.OemMinus
                    Zoom = m_zoom / 1.1F
                Case Else
                    Exit Sub
            End Select
            e.Handled = True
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

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            Dim g As Graphics = e.Graphics
            g.Clear(Ui.Surface)
            If m_preview Is Nothing Then Exit Sub

            Dim window As RectangleF = WindowArea()
            Dim crop As RectangleF = CropArea
            Dim scale As Single = window.Width / crop.Width
            Dim target As New RectangleF(window.X - crop.X * scale, window.Y - crop.Y * scale, m_pictureSize.Width * scale, m_pictureSize.Height * scale)
            g.InterpolationMode = InterpolationMode.Bilinear
            g.PixelOffsetMode = PixelOffsetMode.Half
            g.DrawImage(m_preview, target)

            ' What is outside the window is faded, but still there to help place the picture.
            g.PixelOffsetMode = PixelOffsetMode.Default
            g.SmoothingMode = SmoothingMode.AntiAlias
            Using outside As New GraphicsPath(FillMode.Alternate)
                outside.AddRectangle(Rectangle.Inflate(ClientRectangle, 1, 1))
                outside.AddEllipse(window)
                Using brush As New SolidBrush(Color.FromArgb(170, Ui.Surface))
                    g.FillPath(brush, outside)
                End Using
            End Using
            Using pen As New Pen(Ui.Accent, WindowHelper.ScaleLogical(2))
                g.DrawEllipse(pen, window)
            End Using
            If Focused AndAlso ShowFocusCues Then ControlPaint.DrawFocusRectangle(g, ClientRectangle)
        End Sub

        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing AndAlso m_preview IsNot Nothing Then
                m_preview.Dispose()
                m_preview = Nothing
            End If
            MyBase.Dispose(disposing)
        End Sub

    End Class

End Namespace
