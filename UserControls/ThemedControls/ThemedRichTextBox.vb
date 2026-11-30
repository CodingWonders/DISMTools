Imports System.ComponentModel

''' <summary>
''' A rich text box that uses the current theme: a themed border (and dark scroll bars in dark themes), and the theme's disabled
''' foreground color when disabled
''' </summary>
''' <remarks>
''' In the designer it behaves exactly like a standard rich text box. When disabled, the text is shown as plain text
''' </remarks>
<ToolboxItem(True)>
Public Class ThemedRichTextBox
    Inherits RichTextBox

    Private ReadOnly _designMode As Boolean
    Private _ownerPaintFailed As Boolean

    Public Sub New()
        MyBase.New()
        _designMode = (LicenseManager.UsageMode = LicenseUsageMode.Designtime)
    End Sub

    Private Sub ApplyNativeTheme()
        If _designMode OrElse ThemedControlHelper.IsDesignMode(Me) Then Exit Sub
        ThemedNativeHelper.ApplyControlTheme(Me, ThemedNativeHelper.DarkExplorerTheme)
    End Sub

    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        ApplyNativeTheme()
    End Sub

    Protected Overrides Sub OnBackColorChanged(e As EventArgs)
        MyBase.OnBackColorChanged(e)
        ApplyNativeTheme()
    End Sub

    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        MyBase.OnEnabledChanged(e)
        Invalidate()
        If Not _designMode Then ThemedNativeHelper.RedrawBorder(Me)
    End Sub

    Private Function ShouldPaintDisabled() As Boolean
        If _designMode OrElse _ownerPaintFailed OrElse Enabled Then Return False
        Return ThemedControlHelper.HasTheme(Me)
    End Function

    Private Sub PaintDisabled(g As Graphics)
        ThemedNativeHelper.PaintDisabledEdit(Me, g, Text, HorizontalAlignment.Left, WordWrap OrElse Not Multiline)
    End Sub

    Protected Overrides Sub OnGotFocus(e As EventArgs)
        MyBase.OnGotFocus(e)
        If Not _designMode Then ThemedNativeHelper.RedrawBorder(Me)
    End Sub

    Protected Overrides Sub OnLostFocus(e As EventArgs)
        MyBase.OnLostFocus(e)
        If Not _designMode Then ThemedNativeHelper.RedrawBorder(Me)
    End Sub

    Protected Overrides Sub WndProc(ByRef m As Message)
        If Not _designMode AndAlso ThemedNativeHelper.HandleBorderPaint(m, Me, BorderStyle, AddressOf MyBase.WndProc, True) Then Exit Sub
        If m.Msg = ThemedNativeHelper.WM_PAINT AndAlso ShouldPaintDisabled() Then
            If Not ThemedNativeHelper.OwnerPaint(m, Me, AddressOf PaintDisabled) Then
                _ownerPaintFailed = True
                Invalidate()
            End If
            Exit Sub
        End If
        MyBase.WndProc(m)
    End Sub

End Class
