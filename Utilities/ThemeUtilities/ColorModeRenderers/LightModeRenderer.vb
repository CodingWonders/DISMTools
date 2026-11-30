Public Class LightModeRenderer
    Inherits ToolStripProfessionalRenderer

    Public Sub New()
        MyBase.New(New LightModeColorTable())
    End Sub

    Protected Overrides Sub OnRenderArrow(e As ToolStripArrowRenderEventArgs)
        e.ArrowColor = CurrentTheme.ForegroundColor
        MyBase.OnRenderArrow(e)
    End Sub

    ' Keeps single-color glyphs visible: black ones in dark themes, white ones in light themes
    Protected Overrides Sub OnRenderItemImage(e As ToolStripItemImageRenderEventArgs)
        If e.Image IsNot Nothing Then
            Dim background As Color = If(TypeOf e.ToolStrip Is ToolStripDropDown, ColorTable.ToolStripDropDownBackground, e.ToolStrip.BackColor)
            Dim adapted As Image = ThemedControlHelper.AdaptGlyph(e.Image, background)
            If adapted IsNot e.Image Then
                MyBase.OnRenderItemImage(New ToolStripItemImageRenderEventArgs(e.Graphics, e.Item, adapted, e.ImageRectangle))
                Exit Sub
            End If
        End If
        MyBase.OnRenderItemImage(e)
    End Sub
End Class
