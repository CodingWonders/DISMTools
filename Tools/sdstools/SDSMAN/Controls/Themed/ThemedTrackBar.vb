Imports System.ComponentModel
Imports System.Drawing.Drawing2D
Imports System.Runtime.InteropServices

''' <summary>
''' A track bar that uses the current theme: a thin channel, tick marks in the border color and an accent thumb
''' </summary>
''' <remarks>In the designer it behaves exactly like a standard track bar</remarks>
<ToolboxItem(True)>
Public Class ThemedTrackBar
    Inherits TrackBar

    Private Const TBM_GETTHUMBRECT As Integer = &H419
    Private Const TBM_GETCHANNELRECT As Integer = &H41A
    Private Const TBCD_TICS As Integer = 1
    Private Const TBCD_THUMB As Integer = 2
    Private Const TBCD_CHANNEL As Integer = 3

    Private ReadOnly _designMode As Boolean

    Public Sub New()
        MyBase.New()
        _designMode = (LicenseManager.UsageMode = LicenseUsageMode.Designtime)
    End Sub

    Protected Overrides Sub WndProc(ByRef m As Message)
        If Not _designMode AndAlso m.Msg = ThemedNativeHelper.WM_REFLECT + ThemedNativeHelper.WM_NOTIFY AndAlso HandleCustomDraw(m) Then Exit Sub
        MyBase.WndProc(m)
    End Sub

    Private Function HandleCustomDraw(ByRef m As Message) As Boolean
        If m.LParam = IntPtr.Zero OrElse Not ThemedControlHelper.HasTheme(Me) Then Return False
        Dim header As ThemedNativeHelper.NMHDR = ThemedNativeHelper.ReadNotifyHeader(m.LParam)
        If header.hwndFrom <> Handle OrElse header.code <> ThemedNativeHelper.NM_CUSTOMDRAW Then Return False
        Dim draw As ThemedNativeHelper.NMCUSTOMDRAW = ThemedNativeHelper.ReadCustomDraw(m.LParam)
        Select Case draw.dwDrawStage
            Case ThemedNativeHelper.CDDS_PREPAINT
                m.Result = New IntPtr(ThemedNativeHelper.CDRF_NOTIFYITEMDRAW)
                Return True
            Case ThemedNativeHelper.CDDS_ITEMPREPAINT
                Try
                    Using g As Graphics = Graphics.FromHdc(draw.hdc)
                        Select Case draw.dwItemSpec.ToInt32()
                            Case TBCD_CHANNEL
                                PaintChannel(g, draw.rc.ToRectangle())
                            Case TBCD_THUMB
                                PaintThumb(g, draw.rc.ToRectangle(), draw.uItemState)
                            Case TBCD_TICS
                                PaintTicks(g)
                            Case Else
                                Return False
                        End Select
                    End Using
                    m.Result = New IntPtr(ThemedNativeHelper.CDRF_SKIPDEFAULT)
                    Return True
                Catch ex As Exception
                    Return False
                End Try
        End Select
        Return False
    End Function

    Private Sub PaintChannel(g As Graphics, rect As Rectangle)
        Dim thickness As Integer = Math.Max(2, ThemedControlHelper.ScaleForDpi(4, g))
        Dim line As Rectangle
        If Orientation = Orientation.Horizontal Then
            line = New Rectangle(rect.X, rect.Y + (rect.Height - thickness) \ 2, rect.Width, thickness)
        Else
            line = New Rectangle(rect.X + (rect.Width - thickness) \ 2, rect.Y, thickness, rect.Height)
        End If
        Dim color As Color = ThemedControlHelper.ControlBorder()
        If Not Enabled Then color = ThemedControlHelper.BlendColors(color, ThemedButtonPainter.EffectiveBackColor(Me), 0.5)
        FillRounded(g, line, thickness \ 2, color)
    End Sub

    Private Sub PaintThumb(g As Graphics, rect As Rectangle, state As Integer)
        Dim accent As Color = ThemedControlHelper.AccentColor()
        If Not Enabled Then
            accent = ThemedControlHelper.BlendColors(accent, ThemedButtonPainter.EffectiveBackColor(Me), 0.55)
        ElseIf (state And ThemedNativeHelper.CDIS_SELECTED) <> 0 Then
            accent = ThemedControlHelper.BlendColors(accent, Color.Black, 0.15)
        ElseIf (state And ThemedNativeHelper.CDIS_HOT) <> 0 Then
            accent = ThemedControlHelper.BlendColors(accent, Color.White, 0.15)
        End If
        Dim thumb As Rectangle = Rectangle.Inflate(rect, -1, -1)
        FillRounded(g, thumb, ThemedControlHelper.ScaleForDpi(3, g), accent)
        If Focused AndAlso ShowFocusCues Then
            Using path As GraphicsPath = ThemedControlHelper.RoundedRect(New Rectangle(thumb.X, thumb.Y, thumb.Width - 1, thumb.Height - 1), ThemedControlHelper.ScaleForDpi(3, g))
                Using pen As New Pen(ThemedControlHelper.ContrastingForeColor(accent))
                    Dim oldMode As SmoothingMode = g.SmoothingMode
                    g.SmoothingMode = SmoothingMode.AntiAlias
                    g.DrawPath(pen, path)
                    g.SmoothingMode = oldMode
                End Using
            End Using
        End If
    End Sub

    ''' <summary>
    ''' Paints the tick marks next to the path of the thumb's center, from Minimum to Maximum every TickFrequency
    ''' </summary>
    Private Sub PaintTicks(g As Graphics)
        If TickStyle = TickStyle.None OrElse Maximum <= Minimum Then Exit Sub
        Dim channelRaw As New ThemedNativeHelper.RECT()
        ThemedNativeHelper.SendMessage(Handle, TBM_GETCHANNELRECT, IntPtr.Zero, channelRaw)
        Dim thumbRaw As New ThemedNativeHelper.RECT()
        ThemedNativeHelper.SendMessage(Handle, TBM_GETTHUMBRECT, IntPtr.Zero, thumbRaw)
        Dim channel As Rectangle = channelRaw.ToRectangle()
        Dim thumb As Rectangle = thumbRaw.ToRectangle()
        Dim vertical As Boolean = (Orientation = Orientation.Vertical)
        ' For vertical track bars, the channel rectangle is returned as if the track bar were horizontal
        If vertical Then channel = New Rectangle(channel.Top, channel.Left, channel.Height, channel.Width)

        Dim thumbLength As Integer = If(vertical, thumb.Height, thumb.Width)
        Dim start As Single = If(vertical, channel.Top, channel.Left) + thumbLength / 2.0F
        Dim [end] As Single = If(vertical, channel.Bottom, channel.Right) - thumbLength / 2.0F
        Dim tickLength As Integer = ThemedControlHelper.ScaleForDpi(4, g)
        Dim gap As Integer = ThemedControlHelper.ScaleForDpi(2, g)
        Dim color As Color = If(Enabled, ThemedControlHelper.BlendColors(ThemedControlHelper.ControlBorder(), ThemedControlHelper.ThemeForeColor(), 0.35),
                                ThemedControlHelper.ControlBorder())
        Dim frequency As Integer = Math.Max(1, TickFrequency)

        Using pen As New Pen(color)
            Dim v As Integer = Minimum
            Do
                Dim pos As Single = start + ([end] - start) * (v - Minimum) / CSng(Maximum - Minimum)
                Dim p As Integer = CInt(Math.Round(pos))
                If vertical Then
                    If TickStyle = TickStyle.TopLeft OrElse TickStyle = TickStyle.Both Then g.DrawLine(pen, thumb.Left - gap - tickLength, p, thumb.Left - gap, p)
                    If TickStyle = TickStyle.BottomRight OrElse TickStyle = TickStyle.Both Then g.DrawLine(pen, thumb.Right + gap, p, thumb.Right + gap + tickLength, p)
                Else
                    If TickStyle = TickStyle.TopLeft OrElse TickStyle = TickStyle.Both Then g.DrawLine(pen, p, thumb.Top - gap - tickLength, p, thumb.Top - gap)
                    If TickStyle = TickStyle.BottomRight OrElse TickStyle = TickStyle.Both Then g.DrawLine(pen, p, thumb.Bottom + gap, p, thumb.Bottom + gap + tickLength)
                End If
                If v = Maximum Then Exit Do
                v = Math.Min(Maximum, v + frequency)
            Loop
        End Using
    End Sub

    Private Shared Sub FillRounded(g As Graphics, rect As Rectangle, radius As Integer, color As Color)
        If rect.Width <= 0 OrElse rect.Height <= 0 Then Exit Sub
        Dim oldMode As SmoothingMode = g.SmoothingMode
        g.SmoothingMode = SmoothingMode.AntiAlias
        Try
            Using path As GraphicsPath = ThemedControlHelper.RoundedRect(rect, radius)
                Using brush As New SolidBrush(color)
                    g.FillPath(brush, path)
                End Using
            End Using
        Finally
            g.SmoothingMode = oldMode
        End Try
    End Sub

    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        MyBase.OnEnabledChanged(e)
        Invalidate()
    End Sub

End Class
