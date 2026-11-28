Imports System.ComponentModel
Imports System.Drawing.Drawing2D

''' <summary>
''' A progress bar that uses the current theme: a rounded track with an accent fill (or a moving accent segment for the
''' marquee style)
''' </summary>
''' <remarks>
''' Like the standard Windows progress bar, the fill grows smoothly when the value increases, and a soft highlight sweeps
''' across it every few seconds. In the designer it behaves exactly like a standard progress bar
''' </remarks>
<ToolboxItem(True)>
Public Class ThemedProgressBar
    Inherits ProgressBar

    Private ReadOnly _designMode As Boolean
    Private _ownerPaintFailed As Boolean
    Private ReadOnly _marqueeStart As Integer = Environment.TickCount

    ''' <summary>The time, in milliseconds, the marquee segment takes to cross the bar</summary>
    Private Const MarqueePeriod As Integer = 1600

    ''' <summary>The time, in milliseconds, between the starts of two highlight sweeps across the fill</summary>
    Private Const GlowPeriod As Integer = 3000

    ''' <summary>The time, in milliseconds, a highlight sweep takes to cross the bar</summary>
    Private Const GlowDuration As Integer = 1800

    Private _marqueeTimer As Timer

    ''' <summary>
    ''' The fraction of the bar currently shown as filled. Like the standard Windows progress bar, it moves smoothly
    ''' towards the actual value when the value increases, and jumps when it decreases. -1 when not set yet
    ''' </summary>
    Private _shownFraction As Double = -1

    Public Sub New()
        MyBase.New()
        _designMode = (LicenseManager.UsageMode = LicenseUsageMode.Designtime)
    End Sub

    Private Function TargetFraction() As Double
        If Maximum <= Minimum Then Return 0
        Return Math.Max(0, Math.Min(1, (Value - Minimum) / CDbl(Maximum - Minimum)))
    End Function

    ''' <summary>
    ''' Drives the animations: the marquee segment, the smooth fill and the highlight sweep. The native animations stop
    ''' sending paint messages once the bar is painted here
    ''' </summary>
    Private Sub MarqueeTimer_Tick(sender As Object, e As EventArgs)
        If Not Visible OrElse Not ShouldPaint() Then Exit Sub
        If Style = ProgressBarStyle.Marquee Then
            Invalidate()
            Exit Sub
        End If
        Dim target As Double = TargetFraction()
        Dim previous As Double = _shownFraction
        If _shownFraction < 0 OrElse target < _shownFraction Then
            _shownFraction = target
        ElseIf target > _shownFraction Then
            ' Eases towards the target, with a minimum speed so it always gets there
            _shownFraction = Math.Min(target, _shownFraction + Math.Max(0.004, (target - _shownFraction) * 0.18))
        End If
        ' Repaints only while the fill moves or a highlight sweep is crossing the bar (plus one frame to clear it)
        Dim glowActive As Boolean = ((Environment.TickCount - _marqueeStart) Mod GlowPeriod) <= GlowDuration + 2 * _marqueeTimer.Interval
        If _shownFraction <> previous OrElse (_shownFraction > 0 AndAlso Enabled AndAlso glowActive) Then Invalidate()
    End Sub

    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        If _designMode Then Exit Sub
        If _marqueeTimer Is Nothing Then
            _marqueeTimer = New Timer()
            _marqueeTimer.Interval = 33
            AddHandler _marqueeTimer.Tick, AddressOf MarqueeTimer_Tick
        End If
        _marqueeTimer.Start()
    End Sub

    Protected Overrides Sub OnHandleDestroyed(e As EventArgs)
        If _marqueeTimer IsNot Nothing Then _marqueeTimer.Stop()
        MyBase.OnHandleDestroyed(e)
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso _marqueeTimer IsNot Nothing Then
            _marqueeTimer.Stop()
            _marqueeTimer.Dispose()
            _marqueeTimer = Nothing
        End If
        MyBase.Dispose(disposing)
    End Sub

    ''' <summary>
    ''' Paints the soft highlight that sweeps across the filled part every few seconds, like the standard Windows
    ''' progress bar
    ''' </summary>
    Private Sub PaintGlow(g As Graphics, track As Rectangle, fill As Rectangle)
        Dim elapsed As Integer = (Environment.TickCount - _marqueeStart) Mod GlowPeriod
        If elapsed < 0 OrElse elapsed > GlowDuration Then Exit Sub
        Dim band As Integer = Math.Max(ThemedControlHelper.ScaleForDpi(40, g), track.Width \ 4)
        ' The highlight travels across the whole bar, and is only visible over the fill
        Dim x As Integer = track.X - band + CInt((track.Width + band) * (elapsed / CDbl(GlowDuration)))
        Dim glowRect As Rectangle = Rectangle.Intersect(New Rectangle(x, track.Y, band, track.Height), fill)
        If glowRect.Width <= 0 OrElse glowRect.Height <= 0 Then Exit Sub
        Dim bandRect As New Rectangle(x, track.Y, band, track.Height)
        Using brush As New LinearGradientBrush(bandRect, Color.Transparent, Color.Transparent, LinearGradientMode.Horizontal)
            Dim blend As New ColorBlend(3)
            blend.Colors = New Color() {Color.FromArgb(0, Color.White), Color.FromArgb(70, Color.White), Color.FromArgb(0, Color.White)}
            blend.Positions = New Single() {0.0F, 0.5F, 1.0F}
            brush.InterpolationColors = blend
            g.FillRectangle(brush, glowRect)
        End Using
    End Sub

    Private Function ShouldPaint() As Boolean
        If _designMode OrElse _ownerPaintFailed Then Return False
        Return ThemedControlHelper.HasTheme(Me)
    End Function

    Protected Overrides Sub WndProc(ByRef m As Message)
        If ShouldPaint() Then
            If m.Msg = ThemedNativeHelper.WM_ERASEBKGND Then
                m.Result = New IntPtr(1)
                Exit Sub
            End If
            If m.Msg = ThemedNativeHelper.WM_PAINT Then
                If Not ThemedNativeHelper.OwnerPaint(m, Me, AddressOf PaintBar) Then
                    _ownerPaintFailed = True
                    Invalidate()
                End If
                Exit Sub
            End If
        End If
        MyBase.WndProc(m)
    End Sub

    ''' <remarks>
    ''' The native marquee animation keeps sending paint messages, so the marquee position is computed from the time
    ''' </remarks>
    Private Sub PaintBar(g As Graphics)
        Dim rect As Rectangle = ClientRectangle
        Using brush As New SolidBrush(ThemedButtonPainter.EffectiveBackColor(Parent))
            g.FillRectangle(brush, rect)
        End Using
        Dim radius As Integer = Math.Min(ThemedControlHelper.ScaleForDpi(3, g), rect.Height \ 2)
        Dim track As New Rectangle(rect.X, rect.Y, rect.Width - 1, rect.Height - 1)
        Dim accent As Color = ThemedControlHelper.AccentColor()
        If Not Enabled Then accent = ThemedControlHelper.BlendColors(accent, ThemedControlHelper.ControlFace(), 0.6)

        Dim oldMode As SmoothingMode = g.SmoothingMode
        g.SmoothingMode = SmoothingMode.AntiAlias
        Try
            Using path As GraphicsPath = ThemedControlHelper.RoundedRect(track, radius)
                Using brush As New SolidBrush(ThemedControlHelper.ControlFace())
                    g.FillPath(brush, path)
                End Using

                Dim fill As Rectangle = Rectangle.Empty
                If Style = ProgressBarStyle.Marquee Then
                    Dim segment As Integer = Math.Max(ThemedControlHelper.ScaleForDpi(24, g), track.Width \ 4)
                    Dim progress As Double = ((Environment.TickCount - _marqueeStart) Mod MarqueePeriod) / CDbl(MarqueePeriod)
                    Dim x As Integer = track.X - segment + CInt((track.Width + segment) * progress)
                    fill = New Rectangle(x, track.Y, segment, track.Height)
                ElseIf Maximum > Minimum Then
                    Dim fraction As Double = TargetFraction()
                    If _shownFraction >= 0 AndAlso _shownFraction < fraction Then fraction = _shownFraction
                    Dim width As Integer = CInt(Math.Round(track.Width * fraction))
                    If RightToLeftLayout AndAlso RightToLeft = RightToLeft.Yes Then
                        fill = New Rectangle(track.Right - width, track.Y, width, track.Height)
                    Else
                        fill = New Rectangle(track.X, track.Y, width, track.Height)
                    End If
                End If
                If fill.Width > 0 Then
                    Dim oldClip As Region = g.Clip
                    g.SetClip(path, CombineMode.Intersect)
                    Using brush As New SolidBrush(accent)
                        g.FillRectangle(brush, fill)
                    End Using
                    If Style <> ProgressBarStyle.Marquee AndAlso Enabled Then PaintGlow(g, track, fill)
                    g.Clip = oldClip
                End If

                Using pen As New Pen(ThemedControlHelper.ControlBorder())
                    g.DrawPath(pen, path)
                End Using
            End Using
        Finally
            g.SmoothingMode = oldMode
        End Try
    End Sub

End Class
