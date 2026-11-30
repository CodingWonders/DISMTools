Imports System.ComponentModel
Imports System.Drawing.Drawing2D
Imports VS = System.Windows.Forms.VisualStyles

''' <summary>
''' A group box that uses the current theme: a subtle rounded border, and the theme's disabled foreground color when disabled
''' </summary>
''' <remarks>In the designer it behaves exactly like a standard group box</remarks>
<ToolboxItem(True)>
Public Class ThemedGroupBox
    Inherits GroupBox

    Private ReadOnly _designMode As Boolean

    Public Sub New()
        MyBase.New()
        _designMode = (LicenseManager.UsageMode = LicenseUsageMode.Designtime)
    End Sub

    Protected Overrides Sub CreateHandle()
        ' System-drawn group boxes never call OnPaint, so they are switched to the standard style at run time.
        ' This is done here, right before the handle is created, because designer code adds controls to their
        ' containers before setting their properties (InitLayout would run before FlatStyle is set)
        If Not _designMode AndAlso Not ThemedControlHelper.IsDesignMode(Me) AndAlso FlatStyle = FlatStyle.System Then
            FlatStyle = FlatStyle.Standard
        End If
        MyBase.CreateHandle()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        If _designMode OrElse FlatStyle = FlatStyle.System OrElse Not ThemedControlHelper.HasTheme(Me) Then
            MyBase.OnPaint(e)
            Exit Sub
        End If
        Dim dark As Boolean = True
        If Not dark AndAlso (Enabled OrElse Not Application.RenderWithVisualStyles) Then
            MyBase.OnPaint(e)
            Exit Sub
        End If
        Try
            If dark Then
                PaintDark(e.Graphics)
            Else
                Dim flags As TextFormatFlags = CaptionFlags()
                GroupBoxRenderer.DrawGroupBox(e.Graphics, ClientRectangle, Text, Font, ThemedControlHelper.DisabledForeColor(), flags, VS.GroupBoxState.Disabled)
            End If
        Catch ex As Exception
            MyBase.OnPaint(e)
            Exit Sub
        End Try
        ThemedControlHelper.RaisePaintEvent(Me, Events, e)
    End Sub

    Private Function CaptionFlags() As TextFormatFlags
        Dim flags As TextFormatFlags = TextFormatFlags.SingleLine Or TextFormatFlags.Top
        If RightToLeft = RightToLeft.Yes Then
            flags = flags Or TextFormatFlags.Right Or TextFormatFlags.RightToLeft
        Else
            flags = flags Or TextFormatFlags.Left
        End If
        If Not ShowKeyboardCues Then flags = flags Or TextFormatFlags.HidePrefix
        Return flags
    End Function

    Private Sub PaintDark(g As Graphics)
        Dim rect As Rectangle = ClientRectangle
        If rect.Width <= 0 OrElse rect.Height <= 0 Then Exit Sub

        Dim background As Color = ThemedButtonPainter.EffectiveBackColor(Me)
        Dim border As Color = ThemedControlHelper.ControlBorder()
        Dim textColor As Color = ThemedControlHelper.ThemeForeColor()
        If Not Enabled Then
            border = ThemedControlHelper.BlendColors(border, background, 0.4)
            textColor = ThemedControlHelper.DisabledForeColor()
        End If

        Dim flags As TextFormatFlags = CaptionFlags()
        Dim textSize As Size = Size.Empty
        If Not String.IsNullOrEmpty(Text) Then
            textSize = TextRenderer.MeasureText(g, Text, Font, New Size(Integer.MaxValue, Integer.MaxValue), flags)
            textSize.Width = Math.Min(textSize.Width, Math.Max(0, rect.Width - ThemedControlHelper.ScaleForDpi(16, g)))
        End If

        Dim indent As Integer = ThemedControlHelper.ScaleForDpi(8, g)
        Dim captionX As Integer = If(RightToLeft = RightToLeft.Yes, rect.Right - indent - textSize.Width, rect.X + indent)
        Dim captionRect As New Rectangle(captionX, rect.Y, textSize.Width, Math.Max(textSize.Height, Font.Height))

        Dim top As Integer = rect.Y + Font.Height \ 2
        Dim borderRect As New Rectangle(rect.X, top, rect.Width - 1, rect.Bottom - top - 1)
        Dim radius As Integer = ThemedControlHelper.ScaleForDpi(4, g)

        Dim oldMode As SmoothingMode = g.SmoothingMode
        Dim oldClip As Region = g.Clip
        g.SmoothingMode = SmoothingMode.AntiAlias
        Try
            If textSize.Width > 0 Then
                Dim gap As Integer = ThemedControlHelper.ScaleForDpi(2, g)
                g.SetClip(New Rectangle(captionRect.X - gap, captionRect.Y, captionRect.Width + gap * 2, captionRect.Height), CombineMode.Exclude)
            End If
            Using path As GraphicsPath = ThemedControlHelper.RoundedRect(borderRect, radius)
                Using pen As New Pen(border)
                    g.DrawPath(pen, path)
                End Using
            End Using
        Finally
            g.Clip = oldClip
            g.SmoothingMode = oldMode
        End Try

        If textSize.Width > 0 Then
            If UseCompatibleTextRendering Then
                Using brush As New SolidBrush(textColor)
                    Using format As New StringFormat()
                        format.FormatFlags = StringFormatFlags.NoWrap
                        format.Trimming = StringTrimming.EllipsisCharacter
                        format.HotkeyPrefix = If(ShowKeyboardCues, Drawing.Text.HotkeyPrefix.Show, Drawing.Text.HotkeyPrefix.Hide)
                        If RightToLeft = RightToLeft.Yes Then format.FormatFlags = format.FormatFlags Or StringFormatFlags.DirectionRightToLeft
                        g.DrawString(Text, Font, brush, captionRect, format)
                    End Using
                End Using
            Else
                TextRenderer.DrawText(g, Text, Font, captionRect, textColor, flags Or TextFormatFlags.EndEllipsis)
            End If
        End If
    End Sub

    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        MyBase.OnEnabledChanged(e)
        Invalidate()
    End Sub

End Class
