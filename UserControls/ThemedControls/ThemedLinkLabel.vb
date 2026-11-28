Imports System.ComponentModel

''' <summary>
''' A link label that paints its disabled state with the disabled foreground color of the current theme
''' </summary>
''' <remarks>When enabled, or in the designer, it behaves exactly like a standard link label</remarks>
<ToolboxItem(True)>
Public Class ThemedLinkLabel
    Inherits LinkLabel

    Private ReadOnly _designMode As Boolean

    Public Sub New()
        MyBase.New()
        _designMode = (LicenseManager.UsageMode = LicenseUsageMode.Designtime)
    End Sub

    Private Sub UpdateDisabledLinkColor()
        If _designMode OrElse Not ThemedControlHelper.HasTheme(Me) Then Exit Sub
        Dim disabledColor As Color = ThemedControlHelper.DisabledForeColor()
        If DisabledLinkColor <> disabledColor Then DisabledLinkColor = disabledColor
    End Sub

    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        UpdateDisabledLinkColor()
    End Sub

    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        UpdateDisabledLinkColor()
        MyBase.OnEnabledChanged(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        If Enabled OrElse _designMode OrElse Not ThemedControlHelper.HasTheme(Me) Then
            MyBase.OnPaint(e)
            Exit Sub
        End If
        Try
            ' Unlike Label, LinkLabel paints its background as part of OnPaint, which is skipped here
            ThemedButtonPainter.PaintBackground(Me, e.Graphics)
            ThemedLabel.PaintThemedLabel(Me, e)
        Catch ex As Exception
            MyBase.OnPaint(e)
            Exit Sub
        End Try
        ThemedControlHelper.RaisePaintEvent(Me, Events, e)
    End Sub

End Class
