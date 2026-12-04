Imports System.ComponentModel
Imports VS = System.Windows.Forms.VisualStyles

''' <summary>
''' A checked list box that uses the current theme: themed check glyphs, an accent selection, dark scroll bars in dark
''' themes, and the theme's disabled foreground color when disabled
''' </summary>
''' <remarks>In the designer it behaves exactly like a standard checked list box</remarks>
<ToolboxItem(True)>
Public Class ThemedCheckedListBox
    Inherits CheckedListBox

    Private ReadOnly _designMode As Boolean

    Public Sub New()
        MyBase.New()
        _designMode = (LicenseManager.UsageMode = LicenseUsageMode.Designtime)
    End Sub

    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        If Not _designMode Then ThemedNativeHelper.ApplyControlTheme(Me, ThemedNativeHelper.DarkExplorerTheme)
    End Sub

    Protected Overrides Sub OnBackColorChanged(e As EventArgs)
        MyBase.OnBackColorChanged(e)
        If Not _designMode Then ThemedNativeHelper.ApplyControlTheme(Me, ThemedNativeHelper.DarkExplorerTheme)
    End Sub

    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        MyBase.OnEnabledChanged(e)
        Invalidate()
    End Sub

    Protected Overrides Sub WndProc(ByRef m As Message)
        If Not _designMode AndAlso ThemedNativeHelper.HandleBorderPaint(m, Me, BorderStyle, AddressOf MyBase.WndProc, False) Then Exit Sub
        MyBase.WndProc(m)
    End Sub

    Protected Overrides Sub OnGotFocus(e As EventArgs)
        MyBase.OnGotFocus(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnLostFocus(e As EventArgs)
        MyBase.OnLostFocus(e)
        Invalidate()
    End Sub

    Private Function ShouldOwnerDraw() As Boolean
        If _designMode OrElse Not ThemedControlHelper.HasTheme(Me) Then Return False
        Return True
    End Function

    Protected Overrides Sub OnDrawItem(e As DrawItemEventArgs)
        If Not ShouldOwnerDraw() OrElse e.Index < 0 OrElse e.Index >= Items.Count Then
            MyBase.OnDrawItem(e)
            Exit Sub
        End If
        Try
            Dim g As Graphics = e.Graphics
            Dim dark As Boolean = True
            Dim state As CheckState = GetItemCheckState(e.Index)
            Dim glyphSize As Size
            If dark Then
                Dim side As Integer = ThemedControlHelper.ScaleForDpi(13, g)
                glyphSize = New Size(side, side)
            Else
                glyphSize = CheckBoxRenderer.GetGlyphSize(g, VS.CheckBoxState.UncheckedDisabled)
            End If
            Dim margin As Integer = ThemedControlHelper.ScaleForDpi(2, g)
            Dim textOffset As Integer = margin + glyphSize.Width + ThemedControlHelper.ScaleForDpi(4, g)

            ThemedListPainter.DrawListItem(Me, e, textOffset, GetItemText(Items(e.Index)))

            Dim glyphX As Integer = If(RightToLeft = RightToLeft.Yes, e.Bounds.Right - margin - glyphSize.Width, e.Bounds.X + margin)
            Dim glyphRect As New Rectangle(glyphX, e.Bounds.Y + (e.Bounds.Height - glyphSize.Height) \ 2, glyphSize.Width, glyphSize.Height)
            If dark Then
                Dim back As Color = ThemedButtonPainter.EffectiveBackColor(Me)
                ThemedButtonPainter.DrawDarkGlyph(g, glyphRect, False, state, Enabled, False, False, False, back)
                If (e.State And DrawItemState.Selected) = DrawItemState.Selected Then
                    ' The glyph uses the accent color too, so it gets an outline to stand out on a selected (accent) row
                    Dim selectionBack, selectionFore As Color
                    ThemedControlHelper.GetSelectionColors(back, Focused, Enabled, selectionBack, selectionFore)
                    ThemedButtonPainter.DrawGlyphSelectionOutline(g, glyphRect, selectionBack, selectionFore)
                End If
            Else
                Dim boxState As VS.CheckBoxState = VS.CheckBoxState.UncheckedDisabled
                If state = CheckState.Checked Then boxState = VS.CheckBoxState.CheckedDisabled
                If state = CheckState.Indeterminate Then boxState = VS.CheckBoxState.MixedDisabled
                CheckBoxRenderer.DrawCheckBox(g, glyphRect.Location, boxState)
            End If
        Catch ex As Exception
            MyBase.OnDrawItem(e)
        End Try
    End Sub

End Class
