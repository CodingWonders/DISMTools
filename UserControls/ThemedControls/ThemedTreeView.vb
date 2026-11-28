Imports System.ComponentModel

''' <summary>
''' A tree view that uses the current theme: chevron expand glyphs, an accent selection, lines and a border in the
''' theme's colors (and dark scroll bars in dark themes), and the theme's disabled foreground color when disabled
''' </summary>
''' <remarks>In the designer it behaves exactly like a standard tree view</remarks>
<ToolboxItem(True)>
Public Class ThemedTreeView
    Inherits TreeView

    Private ReadOnly _designMode As Boolean
    Private _lineColorChanged As Boolean
    Private _originalLineColor As Color

    Public Sub New()
        MyBase.New()
        _designMode = (LicenseManager.UsageMode = LicenseUsageMode.Designtime)
    End Sub

    Private Sub ApplyNativeTheme()
        If _designMode OrElse ThemedControlHelper.IsDesignMode(Me) OrElse Not IsHandleCreated Then Exit Sub
        If Not ThemedControlHelper.HasTheme(Me) Then Exit Sub
        ' The Explorer styles give the same chevron expand glyphs in light and dark themes
        ThemedNativeHelper.ApplyControlTheme(Me, ThemedNativeHelper.DarkExplorerTheme, ThemedNativeHelper.LightExplorerTheme)
        ' Lines use the theme's border color, like the borders of other controls
        If Not _lineColorChanged Then
            _originalLineColor = LineColor
            _lineColorChanged = True
        End If
        LineColor = ThemedControlHelper.ControlBorder()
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
    End Sub

    Protected Overrides Sub WndProc(ByRef m As Message)
        If Not _designMode AndAlso ThemedNativeHelper.HandleBorderPaint(m, Me, BorderStyle, AddressOf MyBase.WndProc, False) Then Exit Sub
        If Not _designMode AndAlso m.Msg = ThemedNativeHelper.WM_REFLECT + ThemedNativeHelper.WM_NOTIFY Then
            MyBase.WndProc(m)
            If Not Enabled AndAlso ThemedControlHelper.HasTheme(Me) Then
                ThemedNativeHelper.OverrideItemTextColor(m, Handle, ThemedControlHelper.DisabledForeColor())
            End If
            HandleAccentSelection(m)
            Exit Sub
        End If
        MyBase.WndProc(m)
    End Sub

    ''' <summary>
    ''' Draws the selected node with the accent color (the same one checked controls use)
    ''' </summary>
    Private Sub HandleAccentSelection(ByRef m As Message)
        If DrawMode <> TreeViewDrawMode.Normal OrElse m.LParam = IntPtr.Zero OrElse Not ThemedControlHelper.HasTheme(Me) Then Exit Sub
        Dim header As ThemedNativeHelper.NMHDR = ThemedNativeHelper.ReadNotifyHeader(m.LParam)
        If header.hwndFrom <> Handle OrElse header.code <> ThemedNativeHelper.NM_CUSTOMDRAW Then Exit Sub
        Dim draw As ThemedNativeHelper.NMCUSTOMDRAW = ThemedNativeHelper.ReadCustomDraw(m.LParam)
        If draw.dwDrawStage <> ThemedNativeHelper.CDDS_ITEMPREPAINT Then Exit Sub
        If (draw.uItemState And ThemedNativeHelper.CDIS_SELECTED) = 0 Then Exit Sub
        If HideSelection AndAlso Not Focused Then Exit Sub
        Dim selectionBack, selectionFore As Color
        ThemedControlHelper.GetSelectionColors(ThemedButtonPainter.EffectiveBackColor(Me), Focused, Enabled, selectionBack, selectionFore)
        ThemedNativeHelper.OverrideSelectionColors(m, selectionBack, selectionFore)
    End Sub

    Protected Overrides Sub OnGotFocus(e As EventArgs)
        MyBase.OnGotFocus(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnLostFocus(e As EventArgs)
        MyBase.OnLostFocus(e)
        Invalidate()
    End Sub

End Class
