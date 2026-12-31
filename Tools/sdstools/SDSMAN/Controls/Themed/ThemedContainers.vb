Imports System.ComponentModel

''' <summary>
''' A panel whose scroll bars follow the current theme (dark in dark themes)
''' </summary>
''' <remarks>In the designer it behaves exactly like a standard panel</remarks>
<ToolboxItem(True)>
Public Class ThemedPanel
    Inherits Panel

    Private ReadOnly _designMode As Boolean = (LicenseManager.UsageMode = LicenseUsageMode.Designtime)

    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        If Not _designMode Then ThemedNativeHelper.ApplyControlTheme(Me, ThemedNativeHelper.DarkExplorerTheme)
    End Sub

    Protected Overrides Sub OnBackColorChanged(e As EventArgs)
        MyBase.OnBackColorChanged(e)
        If Not _designMode Then ThemedNativeHelper.ApplyControlTheme(Me, ThemedNativeHelper.DarkExplorerTheme)
    End Sub

End Class

''' <summary>
''' A flow layout panel whose scroll bars follow the current theme (dark in dark themes)
''' </summary>
''' <remarks>In the designer it behaves exactly like a standard flow layout panel</remarks>
<ToolboxItem(True)>
Public Class ThemedFlowLayoutPanel
    Inherits FlowLayoutPanel

    Private ReadOnly _designMode As Boolean = (LicenseManager.UsageMode = LicenseUsageMode.Designtime)

    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        If Not _designMode Then ThemedNativeHelper.ApplyControlTheme(Me, ThemedNativeHelper.DarkExplorerTheme)
    End Sub

    Protected Overrides Sub OnBackColorChanged(e As EventArgs)
        MyBase.OnBackColorChanged(e)
        If Not _designMode Then ThemedNativeHelper.ApplyControlTheme(Me, ThemedNativeHelper.DarkExplorerTheme)
    End Sub

End Class

''' <summary>
''' A table layout panel whose scroll bars follow the current theme (dark in dark themes)
''' </summary>
''' <remarks>In the designer it behaves exactly like a standard table layout panel</remarks>
<ToolboxItem(True)>
Public Class ThemedTableLayoutPanel
    Inherits TableLayoutPanel

    Private ReadOnly _designMode As Boolean = (LicenseManager.UsageMode = LicenseUsageMode.Designtime)

    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        If Not _designMode Then ThemedNativeHelper.ApplyControlTheme(Me, ThemedNativeHelper.DarkExplorerTheme)
    End Sub

    Protected Overrides Sub OnBackColorChanged(e As EventArgs)
        MyBase.OnBackColorChanged(e)
        If Not _designMode Then ThemedNativeHelper.ApplyControlTheme(Me, ThemedNativeHelper.DarkExplorerTheme)
    End Sub

End Class

''' <summary>
''' A split container whose panels' scroll bars follow the current theme (dark in dark themes)
''' </summary>
''' <remarks>In the designer it behaves exactly like a standard split container</remarks>
<ToolboxItem(True)>
Public Class ThemedSplitContainer
    Inherits SplitContainer

    Private ReadOnly _designMode As Boolean = (LicenseManager.UsageMode = LicenseUsageMode.Designtime)

    Public Sub New()
        MyBase.New()
        If _designMode Then Exit Sub
        AddHandler Panel1.HandleCreated, AddressOf Panel_ThemeChanged
        AddHandler Panel2.HandleCreated, AddressOf Panel_ThemeChanged
        AddHandler Panel1.BackColorChanged, AddressOf Panel_ThemeChanged
        AddHandler Panel2.BackColorChanged, AddressOf Panel_ThemeChanged
    End Sub

    Private Sub Panel_ThemeChanged(sender As Object, e As EventArgs)
        ThemedNativeHelper.ApplyControlTheme(DirectCast(sender, Control), ThemedNativeHelper.DarkExplorerTheme)
    End Sub

    Protected Overrides Sub OnBackColorChanged(e As EventArgs)
        MyBase.OnBackColorChanged(e)
        If _designMode Then Exit Sub
        ThemedNativeHelper.ApplyControlTheme(Panel1, ThemedNativeHelper.DarkExplorerTheme)
        ThemedNativeHelper.ApplyControlTheme(Panel2, ThemedNativeHelper.DarkExplorerTheme)
    End Sub

End Class

''' <summary>
''' A tab page whose scroll bars follow the current theme (dark in dark themes)
''' </summary>
''' <remarks>In the designer it behaves exactly like a standard tab page</remarks>
<ToolboxItem(False)>
Public Class ThemedTabPage
    Inherits TabPage

    Private ReadOnly _designMode As Boolean = (LicenseManager.UsageMode = LicenseUsageMode.Designtime)

    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        If Not _designMode Then ThemedNativeHelper.ApplyControlTheme(Me, ThemedNativeHelper.DarkExplorerTheme)
    End Sub

    Protected Overrides Sub OnBackColorChanged(e As EventArgs)
        MyBase.OnBackColorChanged(e)
        If Not _designMode Then ThemedNativeHelper.ApplyControlTheme(Me, ThemedNativeHelper.DarkExplorerTheme)
    End Sub

End Class
