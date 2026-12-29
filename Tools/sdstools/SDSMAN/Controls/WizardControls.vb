Imports System.ComponentModel
Imports System.Drawing.Drawing2D

Namespace Controls

    ''' <summary>The picture a wizard shows in its header and watermark.</summary>
    Public Enum WizardGlyph
        Computer
        Disc
        Server
        Migration
        Driver
    End Enum

    ''' <summary>
    ''' The header band of a Wizard 97 interior page: bold title, indented subtitle and a small
    ''' picture on the right. Dock it to the top of the wizard, above a <see cref="WizardSeparator"/>.
    ''' </summary>
    <Description("Header band of a Wizard 97 interior page.")>
    Public Class WizardHeader
        Inherits Control

        Private m_title As String = String.Empty
        Private m_subtitle As String = String.Empty
        Private m_glyph As WizardGlyph = WizardGlyph.Computer

        Public Sub New()
            SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
            SetStyle(ControlStyles.Selectable, False)
            TabStop = False
            AccessibleRole = AccessibleRole.StaticText
        End Sub

        Protected Overrides ReadOnly Property DefaultSize As Size
            Get
                Return New Size(700, 60)
            End Get
        End Property

        <Category("Appearance"), DefaultValue(""), Description("Title of the page, in bold.")>
        Public Property Title As String
            Get
                Return m_title
            End Get
            Set(value As String)
                m_title = If(value, String.Empty)
                UpdateContent()
            End Set
        End Property

        <Category("Appearance"), DefaultValue(""), Description("What the user does on the page, in one line.")>
        Public Property Subtitle As String
            Get
                Return m_subtitle
            End Get
            Set(value As String)
                m_subtitle = If(value, String.Empty)
                UpdateContent()
            End Set
        End Property

        <Category("Appearance"), DefaultValue(WizardGlyph.Computer), Description("Picture on the right.")>
        Public Property Glyph As WizardGlyph
            Get
                Return m_glyph
            End Get
            Set(value As WizardGlyph)
                m_glyph = value
                Invalidate()
            End Set
        End Property

        Private Sub UpdateContent()
            ' The text is painted, so screen readers get it from here.
            AccessibleName = (m_title & ". " & m_subtitle).Trim()
            Invalidate()
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            Dim margin As Integer = WindowHelper.ScaleLogical(8)
            Dim picture As New Rectangle(ClientSize.Width - ClientSize.Height + margin \ 2, margin, ClientSize.Height - margin * 2, ClientSize.Height - margin * 2)
            WizardArt.DrawGlyph(e.Graphics, m_glyph, picture, Ui.Accent, BackColor)

            Dim flags As TextFormatFlags = TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix Or TextFormatFlags.SingleLine Or TextFormatFlags.NoPadding
            Dim left As Integer = WindowHelper.ScaleLogical(22)
            Dim indent As Integer = WindowHelper.ScaleLogical(20)
            Dim gap As Integer = WindowHelper.ScaleLogical(3)
            Dim right As Integer = picture.Left - margin
            Using titleFont As New Font(Font, FontStyle.Bold)
                Dim top As Integer = (ClientSize.Height - titleFont.Height - gap - Font.Height) \ 2
                TextRenderer.DrawText(e.Graphics, m_title, titleFont, New Rectangle(left, top, Math.Max(0, right - left), titleFont.Height), Ui.Foreground, flags)
                TextRenderer.DrawText(e.Graphics, m_subtitle, Font, New Rectangle(left + indent, top + titleFont.Height + gap, Math.Max(0, right - left - indent), Font.Height), Ui.Foreground, flags)
            End Using
        End Sub

    End Class

    ''' <summary>
    ''' The watermark of a Wizard 97 exterior page (welcome and completion), in tints of
    ''' the accent color of the current theme. Dock it to the left.
    ''' </summary>
    <Description("Watermark of a Wizard 97 welcome or completion page.")>
    Public Class WizardWatermark
        Inherits Control

        Private m_glyph As WizardGlyph = WizardGlyph.Computer

        Public Sub New()
            SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
            SetStyle(ControlStyles.Selectable, False)
            TabStop = False
            AccessibleRole = AccessibleRole.Graphic
        End Sub

        Protected Overrides ReadOnly Property DefaultSize As Size
            Get
                Return New Size(164, 400)
            End Get
        End Property

        <Category("Appearance"), DefaultValue(WizardGlyph.Computer), Description("Picture of the watermark.")>
        Public Property Glyph As WizardGlyph
            Get
                Return m_glyph
            End Get
            Set(value As WizardGlyph)
                m_glyph = value
                Invalidate()
            End Set
        End Property

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            Dim area As Rectangle = ClientRectangle
            If area.Width <= 0 OrElse area.Height <= 0 Then Exit Sub
            Using back As New LinearGradientBrush(area, WizardArt.Blend(Ui.Window, Ui.Accent, 0.1), WizardArt.Blend(Ui.Window, Ui.Accent, 0.32), LinearGradientMode.Vertical)
                e.Graphics.FillRectangle(back, area)
            End Using

            ' A large, faint copy that runs off the edge, and the picture itself above it.
            Dim large As Integer = area.Width * 3 \ 2
            WizardArt.DrawGlyph(e.Graphics, m_glyph, New Rectangle(area.Width \ 4, area.Bottom - large * 4 \ 5, large, large), WizardArt.Blend(Ui.Window, Ui.Accent, 0.42), Color.Transparent)
            Dim small As Integer = area.Width * 9 \ 20
            WizardArt.DrawGlyph(e.Graphics, m_glyph, New Rectangle(WindowHelper.ScaleLogical(20), WindowHelper.ScaleLogical(24), small, small), Ui.Accent, Ui.Window)
        End Sub

    End Class

    ''' <summary>The thin line between the parts of a Wizard 97 window.</summary>
    <Description("Thin line of a Wizard 97 window.")>
    Public Class WizardSeparator
        Inherits Control

        Public Sub New()
            SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
            SetStyle(ControlStyles.Selectable, False)
            TabStop = False
            AccessibleRole = AccessibleRole.Separator
        End Sub

        Protected Overrides ReadOnly Property DefaultSize As Size
            Get
                Return New Size(700, 1)
            End Get
        End Property

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            Using line As New SolidBrush(Ui.Hairline)
                e.Graphics.FillRectangle(line, ClientRectangle)
            End Using
        End Sub

    End Class

    ''' <summary>Draws the wizard pictures as outlines, so they are sharp at any size and DPI.</summary>
    Friend NotInheritable Class WizardArt
        Private Sub New()
        End Sub

        ''' <summary>Mixes <paramref name="amount"/> (0 to 1) of a color into another one.</summary>
        Public Shared Function Blend(back As Color, mixed As Color, amount As Double) As Color
            Return Color.FromArgb(MixChannel(back.R, mixed.R, amount), MixChannel(back.G, mixed.G, amount), MixChannel(back.B, mixed.B, amount))
        End Function

        Private Shared Function MixChannel(back As Integer, mixed As Integer, amount As Double) As Integer
            Return CInt(back + (mixed - back) * amount)
        End Function

        ''' <summary>Draws a glyph in <paramref name="bounds"/>, on a grid of 32 by 32 units.</summary>
        Public Shared Sub DrawGlyph(g As Graphics, glyph As WizardGlyph, bounds As Rectangle, lineColor As Color, fillColor As Color)
            If bounds.Width <= 0 OrElse bounds.Height <= 0 Then Exit Sub
            Dim state As GraphicsState = g.Save()
            Try
                g.SmoothingMode = SmoothingMode.AntiAlias
                g.TranslateTransform(bounds.X, bounds.Y)
                g.ScaleTransform(bounds.Width / 32.0F, bounds.Height / 32.0F)
                Using line As New Pen(lineColor, 1.6F) With {.LineJoin = LineJoin.Round, .StartCap = LineCap.Round, .EndCap = LineCap.Round},
                      fill As New SolidBrush(fillColor)
                    Select Case glyph
                        Case WizardGlyph.Computer
                            DrawBox(g, line, fill, 3, 4, 26, 18)
                            Using stand As New GraphicsPath()
                                stand.AddLines(New PointF() {New PointF(13, 22), New PointF(12, 27), New PointF(8, 28), New PointF(24, 28), New PointF(20, 27), New PointF(19, 22)})
                                g.DrawPath(line, stand)
                            End Using
                        Case WizardGlyph.Disc
                            g.FillEllipse(fill, 3, 3, 26, 26)
                            g.DrawEllipse(line, 3, 3, 26, 26)
                            g.DrawEllipse(line, 12, 12, 8, 8)
                            g.DrawArc(line, 7, 7, 18, 18, 190, 70)
                            g.DrawArc(line, 7, 7, 18, 18, 10, 70)
                        Case WizardGlyph.Server
                            DrawServer(g, line, fill, 8, 3, 16, 26)
                        Case WizardGlyph.Migration
                            DrawServer(g, line, fill, 2, 3, 10, 17)
                            DrawServer(g, line, fill, 20, 12, 10, 17)
                            g.DrawLines(line, New PointF() {New PointF(7, 23), New PointF(7, 27), New PointF(16, 27)})
                            g.DrawLines(line, New PointF() {New PointF(13, 24), New PointF(16, 27), New PointF(13, 30)})
                        Case WizardGlyph.Driver
                            DrawChip(g, line, fill)
                    End Select
                End Using
            Finally
                g.Restore(state)
            End Try
        End Sub

        Private Shared Sub DrawBox(g As Graphics, line As Pen, fill As Brush, x As Single, y As Single, width As Single, height As Single)
            g.FillRectangle(fill, x, y, width, height)
            g.DrawRectangle(line, x, y, width, height)
        End Sub

        ''' <summary>A chip with three pins on each side.</summary>
        Private Shared Sub DrawChip(g As Graphics, line As Pen, fill As Brush)
            For Each offset As Single In New Single() {11, 16, 21}
                g.DrawLine(line, offset, 3, offset, 7)
                g.DrawLine(line, offset, 25, offset, 29)
                g.DrawLine(line, 3, offset, 7, offset)
                g.DrawLine(line, 25, offset, 29, offset)
            Next
            DrawBox(g, line, fill, 7, 7, 18, 18)
            g.DrawRectangle(line, 12, 12, 8, 8)
        End Sub

        Private Shared Sub DrawServer(g As Graphics, line As Pen, fill As Brush, x As Single, y As Single, width As Single, height As Single)
            DrawBox(g, line, fill, x, y, width, height)
            Dim inset As Single = width * 0.22F
            g.DrawLine(line, x + inset, y + height * 0.2F, x + width - inset, y + height * 0.2F)
            g.DrawLine(line, x + inset, y + height * 0.36F, x + width - inset, y + height * 0.36F)
            g.DrawEllipse(line, x + width / 2.0F - 1.0F, y + height * 0.76F, 2.0F, 2.0F)
        End Sub

    End Class

End Namespace
