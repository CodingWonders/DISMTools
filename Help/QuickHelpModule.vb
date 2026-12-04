Module QuickHelpModule

    Public Sub ShowQuickHelp(QuickHelpMessage As String)
        ThemedMessageBox.Show(QuickHelpMessage, LocalizationService.ForSection("Help.QuickHelp")("QuickHelp.Message"), MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

End Module
