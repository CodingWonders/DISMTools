Imports Microsoft.Win32
Imports System.ComponentModel

''' <summary>
''' Theme helper taken from DISMTools (Utilities\ThemeUtilities\ThemeHelper.vb). SdsManager does not ship theme files, so
''' only the built-in DISMTools color schemes are loaded (DISMTools' fallback themes)
''' </summary>
Public Module ThemeHelper

    ''' <summary>
    ''' The list of loaded themes
    ''' </summary>
    Private ReadOnly _themes As New List(Of Theme)

    ''' <summary>
    ''' The currently specified theme
    ''' </summary>
    Public CurrentTheme As Theme

    ''' <summary>Index of the dark theme in the list of loaded themes</summary>
    Public Const DarkThemeIndex As Integer = 0

    ''' <summary>Index of the light theme in the list of loaded themes</summary>
    Public Const LightThemeIndex As Integer = 1

    ''' <summary>Color modes, as in DISMTools: follow the system, always light, or always dark</summary>
    Public Enum ColorMode As Integer
        System = 0
        Light = 1
        Dark = 2
    End Enum

    ''' <summary>The accent color of Windows the themes were loaded with; Nothing when they use their own</summary>
    Private _systemAccent As SystemAccent

    ''' <summary>
    ''' Loads the built-in themes. On Windows 10 and later they use the accent color of Windows instead of their own
    ''' </summary>
    Sub LoadThemes()
        _themes.Clear()
        _themes.Add(New Theme("",
                              "DISMTools 0.7 Color Scheme (Dark)",
                              True,
                              ColorTranslator.FromHtml("#1F1F1F"),
                              ColorTranslator.FromHtml("#121212"),
                              Color.White,
                              New Color() {
                                  ColorTranslator.FromHtml("#143A10"),
                                  ColorTranslator.FromHtml("#246B1C"),
                                  ColorTranslator.FromHtml("#057F1A"),
                                  ColorTranslator.FromHtml("#085522")
                              }))
        _themes.Add(New Theme("",
                              "DISMTools 0.7 Color Scheme (Light)",
                              False,
                              ColorTranslator.FromHtml("#EEEEF2"),
                              ColorTranslator.FromHtml("#FCFBFF"),
                              Color.Black,
                              New Color() {
                                  ColorTranslator.FromHtml("#C4E5C0"),
                                  ColorTranslator.FromHtml("#6FCF97"),
                                  ColorTranslator.FromHtml("#81E6A8"),
                                  ColorTranslator.FromHtml("#A3F7C5")
                              }))
        SetDisabledForegroundColors()
        _systemAccent = SystemAccent.Read()
        SetAccentColors()
    End Sub

    ''' <summary>The lowest contrast with the background for accent fills and borders, and for accent text and glyphs (WCAG)</summary>
    Private Const MinFillContrast As Double = 3.0
    Private Const MinForegroundContrast As Double = 4.5

    ''' <summary>
    ''' Gives the themes the accent color of Windows, if there is one, and sets their accent color for text and glyphs
    ''' </summary>
    Private Sub SetAccentColors()
        For Each loadedTheme As Theme In _themes
            If _systemAccent IsNot Nothing Then
                ' Dark themes move to lighter shades when the accent does not stand out, and light themes to darker ones
                Dim direction As Integer = If(loadedTheme.IsDark, 1, -1)
                loadedTheme.AccentColors = New Color() {
                    _systemAccent.Shade(-2 * direction),
                    GetReadableAccent(loadedTheme, MinFillContrast),
                    _systemAccent.Shade(0),
                    _systemAccent.Shade(-direction)
                }
            End If
            loadedTheme.AccentForegroundColor = GetReadableAccent(loadedTheme, MinForegroundContrast)
        Next
    End Sub

    ''' <summary>
    ''' Gets the main accent color of a theme or, when it has too little contrast with the backgrounds, the closest shade
    ''' that has enough
    ''' </summary>
    Private Function GetReadableAccent(loadedTheme As Theme, minContrast As Double) As Color
        Dim accent As Color = loadedTheme.AccentColors(1)
        If _systemAccent IsNot Nothing Then
            For offset As Integer = 0 To 3
                accent = _systemAccent.Shade(If(loadedTheme.IsDark, offset, -offset))
                If IsReadable(accent, loadedTheme, minContrast) Then Return accent
            Next
        End If
        For amount As Integer = 0 To 9
            Dim blended As Color = ThemedControlHelper.BlendColors(accent, loadedTheme.ForegroundColor, amount / 10.0)
            If IsReadable(blended, loadedTheme, minContrast) Then Return blended
        Next
        Return loadedTheme.ForegroundColor
    End Function

    Private Function IsReadable(fore As Color, loadedTheme As Theme, minContrast As Double) As Boolean
        Return GetContrast(fore, loadedTheme.BackgroundColor) >= minContrast AndAlso
               GetContrast(fore, loadedTheme.SectionBackgroundColor) >= minContrast
    End Function

    ''' <summary>Gets the WCAG contrast ratio of two colors, from 1 to 21</summary>
    Private Function GetContrast(a As Color, b As Color) As Double
        Dim luminanceA As Double = GetLuminance(a)
        Dim luminanceB As Double = GetLuminance(b)
        Return (Math.Max(luminanceA, luminanceB) + 0.05) / (Math.Min(luminanceA, luminanceB) + 0.05)
    End Function

    Private Function GetLuminance(value As Color) As Double
        Return 0.2126 * GetLinearChannel(value.R) + 0.7152 * GetLinearChannel(value.G) + 0.0722 * GetLinearChannel(value.B)
    End Function

    Private Function GetLinearChannel(channel As Byte) As Double
        Dim value As Double = channel / 255.0
        Return If(value <= 0.03928, value / 12.92, Math.Pow((value + 0.055) / 1.055, 2.4))
    End Function

    ''' <summary>Determines whether the accent color of Windows is no longer the one the themes were loaded with</summary>
    Function HasSystemAccentChanged() As Boolean
        Return Not SystemAccent.AreSame(_systemAccent, SystemAccent.Read())
    End Function

    ''' <summary>
    ''' Sets the foreground color for inactive items
    ''' </summary>
    Private Sub SetDisabledForegroundColors()
        For Each loadedTheme As Theme In _themes
            Dim multiplicationFactor As Decimal = If(IsLightColor(loadedTheme.ForegroundColor), 0.7D, 1.3D)
            Dim colorValue As Integer
            If multiplicationFactor = 1.3D Then
                colorValue = Math.Min(loadedTheme.ForegroundColor.R + 133, 255)
            Else
                colorValue = CInt(loadedTheme.ForegroundColor.R * multiplicationFactor)
            End If
            loadedTheme.DisabledForegroundColor = Color.FromArgb(loadedTheme.ForegroundColor.A, colorValue, colorValue, colorValue)
        Next
    End Sub

    Private Function IsLightColor(color As Color) As Boolean
        Dim brightness As Double = (0.299 * color.R) + (0.587 * color.G) + (0.114 * color.B)
        Return brightness >= 128
    End Function

    ''' <summary>
    ''' Changes the current theme to one of the currently loaded ones
    ''' </summary>
    ''' <param name="themeIndex">The index of the theme to load</param>
    Sub ChangeCurrentTheme(themeIndex As Integer)
        If _themes.Count = 0 Then LoadThemes()
        If themeIndex < 0 OrElse themeIndex >= _themes.Count Then themeIndex = LightThemeIndex
        CurrentTheme = _themes(themeIndex)
    End Sub

    ''' <summary>
    ''' Sets the current theme from a color mode, with the current accent color of Windows. The system mode reads the
    ''' app color mode of Windows, as DISMTools does
    ''' </summary>
    Sub ApplyColorMode(mode As ColorMode)
        Dim dark As Boolean
        Select Case mode
            Case ColorMode.Dark
                dark = True
            Case ColorMode.Light
                dark = False
            Case Else
                dark = IsSystemDark()
        End Select
        LoadThemes()
        ChangeCurrentTheme(If(dark, DarkThemeIndex, LightThemeIndex))
    End Sub

    ''' <summary>
    ''' Determines whether Windows is set to show apps in dark mode
    ''' </summary>
    Function IsSystemDark() As Boolean
        Try
            Using colorModeRk As RegistryKey = Registry.CurrentUser.OpenSubKey("Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", False)
                If colorModeRk Is Nothing Then Return False
                Dim value As Object = colorModeRk.GetValue("AppsUseLightTheme")
                Return value IsNot Nothing AndAlso Convert.ToInt32(value) = 0
            End Using
        Catch ex As Exception
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Gets a resource for a glyph based on a name
    ''' </summary>
    ''' <param name="resourceName">The name of the resource</param>
    ''' <param name="checkForDarkVariant">Determines whether to check for dark variants of a glyph</param>
    ''' <returns>A glyph bitmap, new on every call</returns>
    ''' <remarks>Setting checkForDarkVariant to false can be useful for glyphs that don't adapt to color schemes</remarks>
    Function GetGlyphResource(resourceName As String, Optional checkForDarkVariant As Boolean = True) As Bitmap
        If CurrentTheme IsNot Nothing AndAlso CurrentTheme.IsDark AndAlso checkForDarkVariant Then resourceName &= "_dark"
        Dim obj As Object = My.Resources.ResourceManager.GetObject(resourceName)
        ' Try with _light
        If obj Is Nothing Then obj = My.Resources.ResourceManager.GetObject(resourceName & "_light")
        Return CType(obj, Bitmap)
    End Function

    ''' <summary>
    ''' Gets a professional renderer for toolstrips and menustrips based on the properties of the current theme
    ''' </summary>
    Function GetProfessionalRenderer() As ToolStripProfessionalRenderer
        If CurrentTheme.IsDark Then
            Return New DarkModeRenderer()
        Else
            Return New LightModeRenderer()
        End If
    End Function

    ''' <summary>
    ''' Gets the list of loaded themes
    ''' </summary>
    Function GetThemes() As List(Of Theme)
        Return _themes
    End Function

#Region "Applying colors to forms"

    ''' <summary>
    ''' The colors a control had in the designer (its light colors), and the ones last given to it
    ''' </summary>
    Private NotInheritable Class ControlColors
        ''' <summary>Color.Empty when the control inherits its background from its parent</summary>
        Public OriginalBack As Color
        ''' <summary>Color.Empty when the control inherits its text color from its parent</summary>
        Public OriginalFore As Color
        Public AssignedBack As Color
        Public AssignedFore As Color
        Public Hooked As Boolean
    End Class

    Private ReadOnly _controlColors As New Runtime.CompilerServices.ConditionalWeakTable(Of Control, ControlColors)

    ''' <summary>
    ''' Colors a form, page or control and everything in it with the current theme: the dark title bar, backgrounds and
    ''' text, menus and tool strips (with the DISMTools renderers), grids and link labels. Controls added later are
    ''' colored as they are added, and calling it again after the theme changed recolors them
    ''' </summary>
    ''' <param name="root">The form or control to color</param>
    ''' <remarks>
    ''' Designer files are drawn with the light colors of Controls.Ui; those are mapped to the current theme. A color
    ''' that code changed after the last call is left alone
    ''' </remarks>
    Public Sub ApplyColors(root As Control)
        If CurrentTheme Is Nothing Then ApplyColorMode(ColorMode.System)
        ApplyColorsTo(root)
    End Sub

    Private Function GetControlColors(ctrl As Control) As ControlColors
        Return _controlColors.GetValue(ctrl, AddressOf RecordControlColors)
    End Function

    Private Function RecordControlColors(ctrl As Control) As ControlColors
        Dim state As New ControlColors()
        Dim props As PropertyDescriptorCollection = TypeDescriptor.GetProperties(ctrl)
        Dim backSet As Boolean = props("BackColor") IsNot Nothing AndAlso props("BackColor").ShouldSerializeValue(ctrl)
        Dim foreSet As Boolean = props("ForeColor") IsNot Nothing AndAlso props("ForeColor").ShouldSerializeValue(ctrl)
        ' Forms and input controls do not inherit their colors, so their defaults are themed too
        Dim ownsColors As Boolean = TypeOf ctrl Is Form OrElse IsInputControl(ctrl)
        state.OriginalBack = If(backSet OrElse ownsColors, ctrl.BackColor, Color.Empty)
        state.OriginalFore = If(foreSet OrElse ownsColors, ctrl.ForeColor, Color.Empty)
        Return state
    End Function

    Private Function IsInputControl(ctrl As Control) As Boolean
        Return TypeOf ctrl Is TextBoxBase OrElse TypeOf ctrl Is ListControl OrElse TypeOf ctrl Is ListView OrElse
               TypeOf ctrl Is TreeView OrElse TypeOf ctrl Is UpDownBase OrElse TypeOf ctrl Is DateTimePicker
    End Function

    Private Sub ApplyColorsTo(ctrl As Control)
        Dim state As ControlColors = GetControlColors(ctrl)

        If state.OriginalBack <> Color.Empty AndAlso (state.AssignedBack = Color.Empty OrElse ctrl.BackColor = state.AssignedBack) Then
            Dim back As Color = MapBackColor(state.OriginalBack)
            ctrl.BackColor = back
            state.AssignedBack = back
        End If
        If state.OriginalFore <> Color.Empty AndAlso (state.AssignedFore = Color.Empty OrElse ctrl.ForeColor = state.AssignedFore) Then
            Dim fore As Color = MapForeColor(state.OriginalFore)
            ctrl.ForeColor = fore
            state.AssignedFore = fore
        End If

        If TypeOf ctrl Is ToolStrip Then ApplyToolStripColors(DirectCast(ctrl, ToolStrip))
        If ctrl.ContextMenuStrip IsNot Nothing Then ApplyToolStripColors(ctrl.ContextMenuStrip)
        If TypeOf ctrl Is Controls.ItemGrid Then
            DirectCast(ctrl, Controls.ItemGrid).ApplyTheme()
        ElseIf TypeOf ctrl Is DataGridView Then
            ApplyGridColors(DirectCast(ctrl, DataGridView))
        End If
        If TypeOf ctrl Is Controls.BreadcrumbBar Then DirectCast(ctrl, Controls.BreadcrumbBar).ParentForeColor = Controls.Ui.Muted
        If TypeOf ctrl Is Controls.ActionSidebar Then DirectCast(ctrl, Controls.ActionSidebar).ApplyGlyphs()
        If TypeOf ctrl Is Controls.CountTile Then ctrl.BackColor = Controls.Ui.Surface
        If TypeOf ctrl Is LinkLabel Then
            Dim linkLbl As LinkLabel = DirectCast(ctrl, LinkLabel)
            linkLbl.LinkColor = Controls.Ui.Accent
            linkLbl.ActiveLinkColor = Controls.Ui.Accent
        End If
        If TypeOf ctrl Is ScrollBar Then ThemedNativeHelper.ApplyControlTheme(ctrl, ThemedNativeHelper.DarkExplorerTheme)

        If Not state.Hooked Then
            state.Hooked = True
            AddHandler ctrl.ControlAdded, AddressOf Control_ControlAdded
            If TypeOf ctrl Is Form OrElse TypeOf ctrl Is ScrollBar Then AddHandler ctrl.HandleCreated, AddressOf Control_HandleCreated
        End If
        If TypeOf ctrl Is Form AndAlso ctrl.IsHandleCreated Then WindowHelper.ToggleDarkTitleBar(ctrl.Handle, CurrentTheme.IsDark)

        For Each child As Control In ctrl.Controls
            ApplyColorsTo(child)
        Next
        ctrl.Invalidate()
    End Sub

    Private Sub Control_ControlAdded(sender As Object, e As ControlEventArgs)
        If CurrentTheme IsNot Nothing Then ApplyColorsTo(e.Control)
    End Sub

    Private Sub Control_HandleCreated(sender As Object, e As EventArgs)
        If CurrentTheme Is Nothing Then Exit Sub
        Dim ctrl As Control = DirectCast(sender, Control)
        If TypeOf ctrl Is Form Then
            WindowHelper.ToggleDarkTitleBar(ctrl.Handle, CurrentTheme.IsDark)
        Else
            ThemedNativeHelper.ApplyControlTheme(ctrl, ThemedNativeHelper.DarkExplorerTheme)
        End If
    End Sub

    ''' <summary>
    ''' Colors a tool strip, menu or context menu and its drop-downs, as DISMTools does (ChangeMenuItemColors)
    ''' </summary>
    Public Sub ApplyToolStripColors(strip As ToolStrip)
        Dim renderer As ToolStripProfessionalRenderer = GetProfessionalRenderer()
        ' The rounded edges of the professional renderer leave a light line at the end of a dark tool strip
        renderer.RoundedEdges = False
        strip.Renderer = renderer
        strip.BackColor = If(TypeOf strip Is ToolStripDropDown, CurrentTheme.BackgroundColor, Controls.Ui.FormBack)
        strip.ForeColor = Controls.Ui.Foreground
        For Each item As ToolStripItem In strip.Items
            ApplyToolStripItemColors(item)
            Dim dropDownItem As ToolStripDropDownItem = TryCast(item, ToolStripDropDownItem)
            If dropDownItem IsNot Nothing AndAlso dropDownItem.HasDropDownItems Then ApplyToolStripColors(dropDownItem.DropDown)
        Next
    End Sub

    Private ReadOnly _itemColors As New Runtime.CompilerServices.ConditionalWeakTable(Of ToolStripItem, ControlColors)

    Private Function RecordItemColors(item As ToolStripItem) As ControlColors
        Dim state As New ControlColors()
        Dim prop As PropertyDescriptor = TypeDescriptor.GetProperties(item)("ForeColor")
        state.OriginalFore = If(prop IsNot Nothing AndAlso prop.ShouldSerializeValue(item), item.ForeColor, Color.Empty)
        Return state
    End Function

    ''' <summary>Maps the text color a tool strip item has in the designer (an accent, for example) to the current theme</summary>
    Private Sub ApplyToolStripItemColors(item As ToolStripItem)
        Dim state As ControlColors = _itemColors.GetValue(item, AddressOf RecordItemColors)
        If state.OriginalFore = Color.Empty Then Exit Sub
        If state.AssignedFore <> Color.Empty AndAlso item.ForeColor <> state.AssignedFore Then Exit Sub
        Dim fore As Color = MapForeColor(state.OriginalFore)
        item.ForeColor = fore
        state.AssignedFore = fore
    End Sub

    ''' <summary>What a data grid view had in the designer, for the light theme</summary>
    Private NotInheritable Class GridDefaults
        Public EnableHeadersVisualStyles As Boolean
        Public GridColor As Color
        Public BackgroundColor As Color
    End Class

    Private ReadOnly _gridDefaults As New Runtime.CompilerServices.ConditionalWeakTable(Of DataGridView, GridDefaults)

    Private Function RecordGridDefaults(grid As DataGridView) As GridDefaults
        AddHandler grid.EditingControlShowing, AddressOf Grid_EditingControlShowing
        AddHandler grid.CellPainting, AddressOf Grid_CellPainting
        Return New GridDefaults() With {.EnableHeadersVisualStyles = grid.EnableHeadersVisualStyles, .GridColor = grid.GridColor,
                                        .BackgroundColor = grid.BackgroundColor}
    End Function

    ''' <summary>
    ''' Colors the cells, headers and selection of a data grid view (Controls.ItemGrid colors itself). In dark themes the
    ''' header visual styles are turned off, because they ignore the header colors
    ''' </summary>
    Public Sub ApplyGridColors(grid As DataGridView)
        Dim defaults As GridDefaults = _gridDefaults.GetValue(grid, AddressOf RecordGridDefaults)
        Dim dark As Boolean = CurrentTheme.IsDark
        grid.EnableHeadersVisualStyles = If(dark, False, defaults.EnableHeadersVisualStyles)
        grid.GridColor = If(dark, Controls.Ui.Hairline, defaults.GridColor)
        grid.BackgroundColor = MapBackColor(defaults.BackgroundColor)

        grid.DefaultCellStyle.BackColor = Controls.Ui.Window
        grid.DefaultCellStyle.ForeColor = Controls.Ui.Foreground
        grid.DefaultCellStyle.SelectionBackColor = Controls.Ui.Selection
        grid.DefaultCellStyle.SelectionForeColor = Controls.Ui.Foreground

        For Each headerStyle As DataGridViewCellStyle In {grid.ColumnHeadersDefaultCellStyle, grid.RowHeadersDefaultCellStyle}
            headerStyle.BackColor = If(dark, Controls.Ui.Surface, SystemColors.Control)
            headerStyle.ForeColor = If(dark, Controls.Ui.Foreground, SystemColors.WindowText)
            headerStyle.SelectionBackColor = Controls.Ui.Selection
            headerStyle.SelectionForeColor = Controls.Ui.Foreground
        Next
        grid.Invalidate()
    End Sub

    ''' <summary>
    ''' The editor of a combo box cell is a plain combo box: give its drop-down list the dark scroll bars too (its colors
    ''' come from the cell style)
    ''' </summary>
    Private Sub Grid_EditingControlShowing(sender As Object, e As DataGridViewEditingControlShowingEventArgs)
        If CurrentTheme Is Nothing Then Exit Sub
        Dim combo As ComboBox = TryCast(e.Control, ComboBox)
        If combo Is Nothing OrElse Not combo.IsHandleCreated Then Exit Sub
        ' A flat combo box draws a light drop-down button. The grid sets the column's style again on every edit, so this
        ' only lasts for the current one: in dark themes the editor uses the dark visual style of Windows instead
        If CurrentTheme.IsDark Then
            combo.FlatStyle = FlatStyle.Standard
            ThemedNativeHelper.ApplyWindowTheme(combo.Handle, ThemedNativeHelper.DarkCfdTheme)
        Else
            ThemedNativeHelper.ApplyWindowTheme(combo.Handle, Nothing)
        End If
        Dim info As ThemedNativeHelper.COMBOBOXINFO = ThemedNativeHelper.GetComboInfo(combo.Handle)
        If info.cbSize <> 0 AndAlso info.hwndList <> IntPtr.Zero Then
            ThemedNativeHelper.ApplyWindowTheme(info.hwndList, If(CurrentTheme.IsDark, ThemedNativeHelper.DarkExplorerTheme, Nothing))
        End If
    End Sub

    ''' <summary>
    ''' In dark themes, paints combo box cells with a dark drop-down button (the grid draws a light one)
    ''' </summary>
    Private Sub Grid_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs)
        If CurrentTheme Is Nothing OrElse Not CurrentTheme.IsDark OrElse e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Exit Sub
        Dim grid As DataGridView = DirectCast(sender, DataGridView)
        Dim column As DataGridViewComboBoxColumn = TryCast(grid.Columns(e.ColumnIndex), DataGridViewComboBoxColumn)
        If column Is Nothing OrElse column.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing Then Exit Sub
        If column.DisplayStyleForCurrentCellOnly AndAlso Not (grid.CurrentCell IsNot Nothing AndAlso grid.CurrentCell.RowIndex = e.RowIndex AndAlso grid.CurrentCell.ColumnIndex = e.ColumnIndex) Then Exit Sub

        Dim selected As Boolean = (e.State And DataGridViewElementStates.Selected) <> 0
        e.PaintBackground(e.ClipBounds, selected)

        Dim cell As Rectangle = e.CellBounds
        Dim buttonWidth As Integer = Math.Min(SystemInformation.VerticalScrollBarWidth, cell.Width \ 2)
        Dim inset As Integer = WindowHelper.ScaleLogical(2)
        Dim button As New Rectangle(cell.Right - buttonWidth - inset, cell.Top + inset, buttonWidth, cell.Height - inset * 2 - 1)
        Dim textRect As New Rectangle(cell.Left + inset, cell.Top, Math.Max(0, button.Left - cell.Left - inset * 2), cell.Height - 1)
        Dim textColor As Color = If(selected, e.CellStyle.SelectionForeColor, e.CellStyle.ForeColor)
        TextRenderer.DrawText(e.Graphics, Convert.ToString(e.FormattedValue), e.CellStyle.Font, textRect, textColor,
                              TextFormatFlags.VerticalCenter Or TextFormatFlags.Left Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)

        Using face As New SolidBrush(ThemedControlHelper.ControlFace())
            e.Graphics.FillRectangle(face, button)
        End Using
        Using border As New Pen(ThemedControlHelper.ControlBorder())
            e.Graphics.DrawRectangle(border, button)
        End Using
        Dim cx As Integer = button.Left + button.Width \ 2
        Dim cy As Integer = button.Top + button.Height \ 2
        Using arrow As New SolidBrush(ThemedControlHelper.ThemeForeColor())
            Dim a3 As Integer = WindowHelper.ScaleLogical(3)
            Dim a4 As Integer = WindowHelper.ScaleLogical(4)
            Dim a1 As Integer = WindowHelper.ScaleLogical(1)
            e.Graphics.FillPolygon(arrow, New Point() {New Point(cx - a3, cy - a1), New Point(cx + a4, cy - a1), New Point(cx, cy + a3)})
        End Using
        e.Handled = True
    End Sub

    Private Function SameColor(a As Color, b As Color) As Boolean
        Return a.ToArgb() = b.ToArgb()
    End Function

    ''' <summary>Maps a light background color of the designer to the current theme</summary>
    Private Function MapBackColor(original As Color) As Color
        If original.A < 255 Then Return original
        If SameColor(original, Controls.Ui.LightWindow) OrElse SameColor(original, SystemColors.Window) Then Return Controls.Ui.Window
        If SameColor(original, Controls.Ui.LightSurface) Then Return Controls.Ui.Surface
        If SameColor(original, SystemColors.Control) Then Return Controls.Ui.FormBack
        Return original
    End Function

    ''' <summary>Maps a light text color of the designer to the current theme</summary>
    Private Function MapForeColor(original As Color) As Color
        If SameColor(original, SystemColors.ControlText) OrElse SameColor(original, SystemColors.WindowText) Then Return Controls.Ui.Foreground
        If SameColor(original, Controls.Ui.LightMuted) OrElse SameColor(original, SystemColors.GrayText) Then Return Controls.Ui.Muted
        If SameColor(original, Controls.Ui.LightBad) OrElse SameColor(original, Color.Firebrick) Then Return Controls.Ui.Bad
        If SameColor(original, Controls.Ui.LightAccent) Then Return Controls.Ui.Accent
        Return original
    End Function

#End Region

    Public Sub UpdateLinkLabelColors(parentControl As Control, linkColor As Color, activeLinkColor As Color)
        For Each ctrl As Control In parentControl.Controls
            If TypeOf ctrl Is LinkLabel Then
                Dim linkLbl As LinkLabel = DirectCast(ctrl, LinkLabel)
                linkLbl.LinkColor = linkColor
                linkLbl.ActiveLinkColor = activeLinkColor
            End If

            If ctrl.HasChildren Then
                UpdateLinkLabelColors(ctrl, linkColor, activeLinkColor)
            End If
        Next
    End Sub

End Module
