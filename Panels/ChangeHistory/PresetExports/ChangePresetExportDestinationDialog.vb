Imports System.Windows.Forms
Imports DISMTools.Utilities.PresetUtilities
Imports DISMTools.Utilities.ReportingUtilities

Public Enum ExportFormat As Integer
    Unknown = -1
    DISMTools = 0
    NTLite = 1
End Enum

Public Class ChangePresetExportDestinationDialog

    Public SelectedFormat As ExportFormat = ExportFormat.Unknown

    Private Sub ChangePresetExportDestinationDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SelectedFormat = ExportFormat.Unknown

        BackColor = CurrentTheme.SectionBackgroundColor
        ForeColor = CurrentTheme.ForegroundColor
        Dim handle As IntPtr = WindowHelper.GetWindowHandle(Me)
        WindowHelper.ToggleDarkTitleBar(handle, CurrentTheme.IsDark)
        ThemeHelper.UpdateLinkLabelColors(Me, Color.DodgerBlue, CurrentTheme.AccentColors(0))
    End Sub

    Private Sub linkDTPreset_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles linkDTPreset.LinkClicked
        SelectedFormat = ExportFormat.DISMTools
        DialogResult = Windows.Forms.DialogResult.OK
        Close()
    End Sub

    Private Sub linkNTLitePreset_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles linkNTLitePreset.LinkClicked
        SelectedFormat = ExportFormat.NTLite
        DialogResult = Windows.Forms.DialogResult.OK
        Close()
    End Sub
End Class
