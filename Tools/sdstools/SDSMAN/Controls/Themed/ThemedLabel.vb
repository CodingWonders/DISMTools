Imports System.ComponentModel

''' <summary>
''' A label that paints its disabled state with the disabled foreground color of the current theme
''' </summary>
''' <remarks>When enabled, or in the designer, it behaves exactly like a standard label</remarks>
<ToolboxItem(True)>
Public Class ThemedLabel
    Inherits Label

    Private ReadOnly _designMode As Boolean

    Public Sub New()
        MyBase.New()
        _designMode = (LicenseManager.UsageMode = LicenseUsageMode.Designtime)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        If _designMode OrElse Not ThemedControlHelper.HasTheme(Me) OrElse (Enabled AndAlso Not NeedsGlyphAdaptation(Me)) Then
            MyBase.OnPaint(e)
            Exit Sub
        End If
        Try
            PaintThemedLabel(Me, e)
        Catch ex As Exception
            MyBase.OnPaint(e)
            Exit Sub
        End Try
        ThemedControlHelper.RaisePaintEvent(Me, Events, e)
    End Sub

    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        MyBase.OnEnabledChanged(e)
        Invalidate()
    End Sub

    ''' <summary>
    ''' Determines whether the image of a label is a glyph that has to be recolored to stay visible
    ''' </summary>
    ''' <param name="lbl">The label</param>
    Friend Shared Function NeedsGlyphAdaptation(lbl As Label) As Boolean
        Dim img As Image = ThemedControlHelper.GetEffectiveImage(lbl)
        If img Is Nothing Then Return False
        Return ThemedControlHelper.AdaptGlyph(img, lbl) IsNot img
    End Function

    ''' <summary>
    ''' Paints the image and text of a label: a recolored glyph when needed, and the theme's disabled foreground color
    ''' when disabled
    ''' </summary>
    ''' <param name="lbl">The label to paint</param>
    ''' <param name="e">The paint event arguments</param>
    ''' <remarks>The background is painted beforehand by OnPaintBackground</remarks>
    Friend Shared Sub PaintThemedLabel(lbl As Label, e As PaintEventArgs)
        Dim bounds As Rectangle = ThemedControlHelper.ContentRectangle(lbl)
        Dim rtl As Boolean = (lbl.RightToLeft = RightToLeft.Yes)

        Dim img As Image = ThemedControlHelper.GetEffectiveImage(lbl)
        If img IsNot Nothing Then
            Dim imageAlign As ContentAlignment = If(rtl, ThemedControlHelper.MirrorAlignment(lbl.ImageAlign), lbl.ImageAlign)
            Dim imageRect As Rectangle = ThemedControlHelper.AlignRectangle(img.Size, bounds, imageAlign)
            ThemedControlHelper.DrawImage(e.Graphics, ThemedControlHelper.AdaptGlyph(img, lbl), imageRect, lbl.Enabled, ThemedButtonPainter.EffectiveBackColor(lbl), False)
        End If

        If String.IsNullOrEmpty(lbl.Text) Then Exit Sub

        Dim textColor As Color = If(lbl.Enabled, lbl.ForeColor, ThemedControlHelper.DisabledForeColor())
        Dim showCues As Boolean = lbl.UseMnemonic AndAlso ShowKeyboardCuesOf(lbl)
        If lbl.UseCompatibleTextRendering Then
            Using format As StringFormat = ThemedControlHelper.CompatibleStringFormat(lbl.TextAlign, True, lbl.UseMnemonic, showCues, rtl, lbl.AutoEllipsis)
                Using brush As New SolidBrush(textColor)
                    e.Graphics.DrawString(lbl.Text, lbl.Font, brush, bounds, format)
                End Using
            End Using
        Else
            Dim flags As TextFormatFlags = ThemedControlHelper.TextFlags(lbl.TextAlign, True, lbl.UseMnemonic, showCues, rtl, lbl.AutoEllipsis)
            TextRenderer.DrawText(e.Graphics, lbl.Text, lbl.Font, bounds, textColor, flags)
        End If
    End Sub

    Private Shared Function ShowKeyboardCuesOf(ctrl As Control) As Boolean
        Dim form As Form = ctrl.FindForm()
        If form Is Nothing Then Return True
        Dim prop As Reflection.PropertyInfo = GetType(Control).GetProperty("ShowKeyboardCues", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
        If prop Is Nothing Then Return True
        Try
            Return CBool(prop.GetValue(ctrl, Nothing))
        Catch ex As Exception
            Return True
        End Try
    End Function

End Class
