Imports System.ComponentModel
Imports System.Drawing.Drawing2D
Imports System.Globalization
Imports System.IO
Imports System.IO.Compression
Imports System.Runtime.InteropServices
Imports System.Threading.Tasks
Imports System.Xml

''' <summary>
''' The panel behind the sign-in card. It draws the wireframe drawing in Resources\LoginBackdrop.svg.gz in the
''' colors of the current theme, so it follows light and dark mode
''' </summary>
''' <remarks>
''' The drawing has three groups of line paths, from faint to strong: Hidden, Dim and Main. Each group is drawn in a
''' blend of the panel's ForeColor over its BackColor, so the drawing stays quiet behind the card in any theme. The
''' drawing fills the panel, keeps its aspect ratio and is zoomed in on FocusPoint, which is placed right of the
''' sign-in card. Lines near the mouse pointer light up (white in dark mode), except in a Remote Desktop (Terminal
''' Services) session, where the redrawing would be sent over the network
''' </remarks>
<ToolboxItem(True)>
Public Class LoginBackdropPanel
    Inherits ThemedPanel

    Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("LoginBackdropPanel")

    Private Const ResourceName As String = "SdsManager.LoginBackdrop.svg.gz"

    ''' <summary>The group ids in the drawing, from faint to strong, with how much of the ForeColor each one gets</summary>
    Private Shared ReadOnly LayerIds As String() = {"Hidden", "Dim", "Main"}
    Private Shared ReadOnly LayerStrength As Single() = {0.1F, 0.18F, 0.32F}
    ''' <summary>The line width of each group, in pixels on screen</summary>
    Private Shared ReadOnly LayerWidth As Single() = {1.0F, 1.0F, 1.25F}

    ''' <summary>The point of the drawing to focus on, in drawing units: the laptop in front of the server racks</summary>
    Private Shared ReadOnly FocusPoint As New PointF(4223.0F, 1592.0F)
    ''' <summary>Where the focus point goes on the panel, as a fraction of its size: the open space right of the sign-in card</summary>
    Private Shared ReadOnly FocusAnchor As New PointF(0.72F, 0.5F)
    ''' <summary>How much to zoom in beyond filling the panel</summary>
    Private Const FocusZoom As Single = 1.8F

    ''' <summary>
    ''' How much of the ForeColor each group gets under the mouse pointer: white lines in dark mode, and the dark
    ''' text color in light mode, where white lines would not show
    ''' </summary>
    Private Shared ReadOnly HighlightStrength As Single() = {0.35F, 0.55F, 0.9F}
    ''' <summary>The radius of the light around the mouse pointer, in pixels (170 at 96 DPI)</summary>
    Private Shared ReadOnly HighlightRadius As Integer = WindowHelper.ScaleLogical(170)

    Private Shared s_drawing As Task(Of WireframeDrawing)

    Private ReadOnly _designMode As Boolean = (LicenseManager.UsageMode = LicenseUsageMode.Designtime)
    Private ReadOnly _resizeTimer As Timer
    Private _cache As Bitmap
    Private _cacheBack As Color
    Private _cacheFore As Color
    ''' <summary>The drawing in highlight colors, made the first time the mouse moves over the panel</summary>
    Private _highlight As Bitmap
    ''' <summary>The piece of the highlight drawing around the mouse pointer, faded out towards its edge</summary>
    Private _spot As Bitmap
    Private _spotMask As Byte()
    Private _spotPixels As Byte()
    Private _mouse As Point
    Private _mouseInside As Boolean

    Public Sub New()
        MyBase.New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.UserPaint Or ControlStyles.ResizeRedraw, True)
        _resizeTimer = New Timer() With {.Interval = 150}
        AddHandler _resizeTimer.Tick, AddressOf ResizeTimer_Tick
        If _designMode Then Exit Sub
        If s_drawing Is Nothing Then s_drawing = Task.Run(Function() WireframeDrawing.Load(ResourceName))
    End Sub

    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        If _designMode OrElse s_drawing Is Nothing OrElse s_drawing.IsCompleted Then Exit Sub
        ' Draw once the drawing is read
        s_drawing.ContinueWith(Sub(t As Task(Of WireframeDrawing))
                                   If IsHandleCreated AndAlso Not IsDisposed Then BeginInvoke(New Action(AddressOf Invalidate))
                               End Sub)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        e.Graphics.Clear(BackColor)
        If _designMode OrElse Width <= 0 OrElse Height <= 0 OrElse s_drawing Is Nothing OrElse Not s_drawing.IsCompleted OrElse s_drawing.IsFaulted Then
            MyBase.OnPaint(e)
            Exit Sub
        End If

        Dim colorsChanged As Boolean = _cache Is Nothing OrElse _cacheBack <> BackColor OrElse _cacheFore <> ForeColor
        Dim sizeChanged As Boolean = _cache IsNot Nothing AndAlso (_cache.Width <> Width OrElse _cache.Height <> Height)
        If colorsChanged Then
            RenderCache()
        ElseIf sizeChanged Then
            ' Stretch the old picture while the window is being resized, and draw it again once resizing stops
            _resizeTimer.Stop()
            _resizeTimer.Start()
        End If

        If _cache IsNot Nothing Then
            e.Graphics.InterpolationMode = InterpolationMode.Bilinear
            e.Graphics.DrawImage(_cache, New Rectangle(0, 0, Width, Height))
            If _mouseInside AndAlso Not sizeChanged AndAlso HighlightAllowed() Then PaintHighlight(e.Graphics)
        End If
        MyBase.OnPaint(e)
    End Sub

    Protected Overrides Sub OnVisibleChanged(e As EventArgs)
        MyBase.OnVisibleChanged(e)
        ' The sign-in screen is hidden while signed in; the picture is drawn again when it comes back
        If Not Visible Then
            DisposeBitmap(_cache)
            DisposeBitmap(_highlight)
            _mouseInside = False
        End If
    End Sub

    Private Sub ResizeTimer_Tick(sender As Object, e As EventArgs)
        _resizeTimer.Stop()
        RenderCache()
        Invalidate()
    End Sub

    Private Sub RenderCache()
        DisposeBitmap(_cache)
        DisposeBitmap(_highlight)
        _cacheBack = BackColor
        _cacheFore = ForeColor
        If Width <= 0 OrElse Height <= 0 Then Exit Sub
        _cache = RenderDrawing(ForeColor, LayerStrength)
    End Sub

    ''' <summary>Draws the whole drawing at the panel's size, each group in a blend of lineColor over the BackColor</summary>
    Private Function RenderDrawing(lineColor As Color, strengths As Single()) As Bitmap
        Dim drawing As WireframeDrawing = s_drawing.Result
        Dim picture As New Bitmap(Width, Height, Imaging.PixelFormat.Format32bppPArgb)
        Using g As Graphics = Graphics.FromImage(picture)
            g.Clear(BackColor)
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.PixelOffsetMode = PixelOffsetMode.HighQuality

            ' Fill the panel, keep the aspect ratio, zoom in and put the focus point at its place on the panel. The
            ' drawing always covers the whole panel
            Dim scale As Single = Math.Max(Width / drawing.ViewBox.Width, Height / drawing.ViewBox.Height) * Math.Max(1.0F, FocusZoom)
            Dim offsetX As Single = Width * FocusAnchor.X - (FocusPoint.X - drawing.ViewBox.X) * scale
            Dim offsetY As Single = Height * FocusAnchor.Y - (FocusPoint.Y - drawing.ViewBox.Y) * scale
            offsetX = Math.Min(0.0F, Math.Max(Width - drawing.ViewBox.Width * scale, offsetX))
            offsetY = Math.Min(0.0F, Math.Max(Height - drawing.ViewBox.Height * scale, offsetY))
            g.TranslateTransform(offsetX, offsetY)
            g.ScaleTransform(scale, scale)
            g.TranslateTransform(-drawing.ViewBox.X, -drawing.ViewBox.Y)

            For i As Integer = 0 To LayerIds.Length - 1
                Dim layer As GraphicsPath = Nothing
                If Not drawing.Layers.TryGetValue(LayerIds(i), layer) Then Continue For
                ' The pen width is in drawing units, so divide by the scale to keep it the same on screen
                Using linePen As New Pen(Blend(BackColor, lineColor, strengths(i)), LayerWidth(i) / scale)
                    linePen.LineJoin = LineJoin.Round
                    linePen.StartCap = LineCap.Round
                    linePen.EndCap = LineCap.Round
                    g.DrawPath(linePen, layer)
                End Using
            Next
        End Using
        Return picture
    End Function

#Region "Mouse highlight"

    ''' <summary>
    ''' Whether to light up the lines under the mouse pointer: not in the designer, and not in a Remote Desktop
    ''' session. Asked on every mouse move, so it follows a session that is reconnected from or to the console
    ''' </summary>
    Private Function HighlightAllowed() As Boolean
        Return Not _designMode AndAlso Not SystemInformation.TerminalServerSession
    End Function

    Private Function HighlightBounds(center As Point) As Rectangle
        Return New Rectangle(center.X - HighlightRadius, center.Y - HighlightRadius, HighlightRadius * 2, HighlightRadius * 2)
    End Function

    Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
        MyBase.OnMouseMove(e)
        If Not HighlightAllowed() Then
            HideHighlight()
            Exit Sub
        End If
        If _mouseInside AndAlso _mouse = e.Location Then Exit Sub
        If _mouseInside Then Invalidate(HighlightBounds(_mouse))
        _mouse = e.Location
        _mouseInside = True
        Invalidate(HighlightBounds(_mouse))
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e)
        HideHighlight()
    End Sub

    Private Sub HideHighlight()
        If Not _mouseInside Then Exit Sub
        _mouseInside = False
        Invalidate(HighlightBounds(_mouse))
    End Sub

    ''' <summary>Draws the highlight drawing around the mouse pointer over the normal one, fading out towards the edge</summary>
    Private Sub PaintHighlight(g As Graphics)
        If _highlight Is Nothing Then _highlight = RenderDrawing(ForeColor, HighlightStrength)
        Dim size As Integer = HighlightRadius * 2
        If _spot Is Nothing Then
            _spot = New Bitmap(size, size, Imaging.PixelFormat.Format32bppArgb)
            _spotPixels = New Byte(size * size * 4 - 1) {}
            _spotMask = BuildSpotMask(HighlightRadius)
        End If

        ' Copy the piece of the highlight drawing around the pointer; what is off the panel stays transparent
        Dim spotBounds As Rectangle = HighlightBounds(_mouse)
        Dim source As Rectangle = Rectangle.Intersect(spotBounds, New Rectangle(0, 0, _highlight.Width, _highlight.Height))
        If source.Width <= 0 OrElse source.Height <= 0 Then Exit Sub
        Using sg As Graphics = Graphics.FromImage(_spot)
            sg.CompositingMode = CompositingMode.SourceCopy
            sg.Clear(Color.Transparent)
            sg.DrawImage(_highlight, New Rectangle(source.X - spotBounds.X, source.Y - spotBounds.Y, source.Width, source.Height), source, GraphicsUnit.Pixel)
        End Using

        ' Fade it out towards the edge of the circle
        Dim data As Imaging.BitmapData = _spot.LockBits(New Rectangle(0, 0, size, size), Imaging.ImageLockMode.ReadWrite, Imaging.PixelFormat.Format32bppArgb)
        Try
            Marshal.Copy(data.Scan0, _spotPixels, 0, _spotPixels.Length)
            For i As Integer = 0 To _spotMask.Length - 1
                Dim alphaIndex As Integer = i * 4 + 3
                _spotPixels(alphaIndex) = CByte((CInt(_spotPixels(alphaIndex)) * _spotMask(i)) \ 255)
            Next
            Marshal.Copy(_spotPixels, 0, data.Scan0, _spotPixels.Length)
        Finally
            _spot.UnlockBits(data)
        End Try

        g.DrawImage(_spot, spotBounds)
    End Sub

    ''' <summary>How much of the highlight shows at each pixel of the spot: all of it in the middle, none at the edge</summary>
    Private Shared Function BuildSpotMask(radius As Integer) As Byte()
        Dim size As Integer = radius * 2
        Dim mask As Byte() = New Byte(size * size - 1) {}
        For y As Integer = 0 To size - 1
            For x As Integer = 0 To size - 1
                Dim dx As Double = x + 0.5 - radius
                Dim dy As Double = y + 0.5 - radius
                Dim t As Double = (dx * dx + dy * dy) / (radius * radius)
                If t < 1.0 Then
                    Dim falloff As Double = (1.0 - t) * (1.0 - t)
                    mask(y * size + x) = CByte(Math.Round(falloff * 255.0))
                End If
            Next
        Next
        Return mask
    End Function

#End Region

    Private Shared Sub DisposeBitmap(ByRef picture As Bitmap)
        If picture IsNot Nothing Then picture.Dispose()
        picture = Nothing
    End Sub

    Private Shared Function Blend(back As Color, fore As Color, amount As Single) As Color
        Return Color.FromArgb(CInt(back.R + (CInt(fore.R) - back.R) * amount),
                              CInt(back.G + (CInt(fore.G) - back.G) * amount),
                              CInt(back.B + (CInt(fore.B) - back.B) * amount))
    End Function

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            _resizeTimer.Dispose()
            DisposeBitmap(_cache)
            DisposeBitmap(_highlight)
            DisposeBitmap(_spot)
        End If
        MyBase.Dispose(disposing)
    End Sub

    ''' <summary>
    ''' The line paths of the backdrop drawing, one GraphicsPath per group, in the drawing's own units
    ''' </summary>
    ''' <remarks>Only reads what the drawing uses: groups with an id, and paths made of M and L commands</remarks>
    Private NotInheritable Class WireframeDrawing
        Public ViewBox As RectangleF
        Public ReadOnly Layers As New Dictionary(Of String, GraphicsPath)(StringComparer.OrdinalIgnoreCase)

        Public Shared Function Load(resourceName As String) As WireframeDrawing
            Dim drawing As New WireframeDrawing()
            Dim layerId As String = String.Empty
            Using resource As Stream = GetType(LoginBackdropPanel).Assembly.GetManifestResourceStream(resourceName)
                If resource Is Nothing Then Throw New FileNotFoundException(Loc("BackdropDrawingNotProgram.Message"), resourceName)
                Using unzipped As New GZipStream(resource, CompressionMode.Decompress)
                    Dim settings As New XmlReaderSettings() With {.DtdProcessing = DtdProcessing.Ignore, .IgnoreWhitespace = True}
                    Using reader As XmlReader = XmlReader.Create(unzipped, settings)
                        While reader.Read()
                            If reader.NodeType <> XmlNodeType.Element Then Continue While
                            Select Case reader.LocalName
                                Case "svg"
                                    drawing.ViewBox = ParseViewBox(reader.GetAttribute("viewBox"), reader.GetAttribute("width"), reader.GetAttribute("height"))
                                Case "g"
                                    layerId = If(reader.GetAttribute("id"), String.Empty)
                                Case "path"
                                    Dim layer As GraphicsPath = Nothing
                                    If Not drawing.Layers.TryGetValue(layerId, layer) Then
                                        layer = New GraphicsPath()
                                        drawing.Layers.Add(layerId, layer)
                                    End If
                                    AddPathData(layer, reader.GetAttribute("d"))
                            End Select
                        End While
                    End Using
                End Using
            End Using
            Return drawing
        End Function

        Private Shared Function ParseViewBox(viewBox As String, width As String, height As String) As RectangleF
            If Not String.IsNullOrEmpty(viewBox) Then
                Dim parts As String() = viewBox.Split(New Char() {" "c, ","c}, StringSplitOptions.RemoveEmptyEntries)
                If parts.Length = 4 Then
                    Return New RectangleF(ParseNumber(parts(0)), ParseNumber(parts(1)), ParseNumber(parts(2)), ParseNumber(parts(3)))
                End If
            End If
            Return New RectangleF(0, 0, ParseNumber(width), ParseNumber(height))
        End Function

        Private Shared Function ParseNumber(text As String) As Single
            Return Single.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture)
        End Function

        ''' <summary>Adds the figures of one path's d attribute, which may hold several M commands</summary>
        Private Shared Sub AddPathData(layer As GraphicsPath, data As String)
            If String.IsNullOrEmpty(data) Then Exit Sub
            Dim points As New List(Of PointF)()
            Dim numbers As New List(Of Single)(2)
            Dim pos As Integer = 0
            While pos < data.Length
                Dim c As Char = data(pos)
                If c = "M"c OrElse c = "m"c Then
                    AddFigure(layer, points)
                    pos += 1
                ElseIf c = "L"c OrElse c = "l"c OrElse c = " "c OrElse c = ","c OrElse Char.IsWhiteSpace(c) Then
                    pos += 1
                ElseIf c = "Z"c OrElse c = "z"c Then
                    If points.Count > 0 Then points.Add(points(0))
                    pos += 1
                Else
                    Dim start As Integer = pos
                    pos += 1
                    While pos < data.Length AndAlso (Char.IsDigit(data(pos)) OrElse data(pos) = "."c OrElse data(pos) = "e"c OrElse data(pos) = "E"c OrElse
                                                     ((data(pos) = "-"c OrElse data(pos) = "+"c) AndAlso (data(pos - 1) = "e"c OrElse data(pos - 1) = "E"c)))
                        pos += 1
                    End While
                    numbers.Add(ParseNumber(data.Substring(start, pos - start)))
                    If numbers.Count = 2 Then
                        points.Add(New PointF(numbers(0), numbers(1)))
                        numbers.Clear()
                    End If
                End If
            End While
            AddFigure(layer, points)
        End Sub

        Private Shared Sub AddFigure(layer As GraphicsPath, points As List(Of PointF))
            If points.Count >= 2 Then
                layer.StartFigure()
                layer.AddLines(points.ToArray())
            End If
            points.Clear()
        End Sub
    End Class

End Class
