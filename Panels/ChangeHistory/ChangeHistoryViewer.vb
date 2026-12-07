Imports DISMTools.Utilities.ReportingUtilities
Imports DISMTools.Utilities.OfficeUtilities
Imports DISMTools.Utilities.PresetUtilities
Imports System.IO
Imports System.Runtime.InteropServices
Imports Excel = Microsoft.Office.Interop.Excel
Imports System.Threading.Tasks

Public Class ChangeHistoryViewer

    Private mapImages As New List(Of ImageMapEntry)

    Private changes As New List(Of ChangeHistoryEntry)

    Private Sub RefreshImageChangeMap()
        ' Get the map
        mapImages = ReportingServices.GetImageEntries()
        If mapImages IsNot Nothing Then
            cbImageFileList.Items.Clear()
            cbImageFileList.Items.AddRange(mapImages.Select(Function(image) String.Format("{0} - {1} (version {2})", Path.GetFileName(image.ImageFile), image.Name, image.Version)).ToArray())
        End If
    End Sub

    Private Sub RefreshImageChangeView()
        changes = ReportingServices.GetChangeHistory().GetChanges(New Guid(mapImages.ElementAt(cbImageFileList.SelectedIndex).Guid))
        If changes IsNot Nothing Then
            ' sort them like git
            changes = changes.OrderByDescending(Function(change) change.Ended).ToList()
            lvChanges.Items.Clear()
            lvChanges.Items.AddRange(changes.Select(Function(change) New ListViewItem(New String() {change.OperationDisplayName, ChangeReportBuilder.FormatTime(change.Ended)})).ToArray())
        End If
        btnExportChangesToPreset.Enabled = changes IsNot Nothing AndAlso changes.Count > 0
    End Sub

    Private Sub ChangeHistoryViewer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        BackColor = CurrentTheme.SectionBackgroundColor
        ForeColor = CurrentTheme.ForegroundColor
        lvChanges.BackColor = CurrentTheme.SectionBackgroundColor
        cbImageFileList.BackColor = CurrentTheme.SectionBackgroundColor
        lvChanges.ForeColor = ForeColor
        cbImageFileList.ForeColor = ForeColor
        Dim handle As IntPtr = WindowHelper.GetWindowHandle(Me)
        WindowHelper.ToggleDarkTitleBar(handle, CurrentTheme.IsDark)
        ThemeHelper.UpdateLinkLabelColors(Me, Color.DodgerBlue, CurrentTheme.AccentColors(0))
        cmsReportTargets.BackColor = BackColor
        cmsReportTargets.ForeColor = ForeColor
        cmsReportTargets.Renderer = ThemeHelper.GetProfessionalRenderer()

        ' update icons
        ExcelReportTSMI.Image = GetGlyphResource("report_target_excel")

        ' Report export
        Dim exportSection As SectionLocalizer = LocalizationService.ForSection("ChangeExport")
        HtmlReportTSMI.Text = exportSection("Export.Html")
        ExcelReportTSMI.Text = exportSection("Export.Excel")
        sfdHtmlReport.Filter = exportSection("Export.HtmlFilter")
        sfdExcelReport.Filter = exportSection("Export.ExcelFilter")
        ExcelReportTSMI.Enabled = IsExcelAvailable()

        ' Preset export
        Dim presetSection As SectionLocalizer = LocalizationService.ForSection("PresetExport")
        btnExportChangesToPreset.Text = presetSection("Export.Button")
        btnExportChangesToPreset.Enabled = False

        RefreshImageChangeMap()
    End Sub

    Private Sub btnRefreshImageFileList_Click(sender As Object, e As EventArgs) Handles btnRefreshImageFileList.Click
        RefreshImageChangeMap()
    End Sub

    Private Sub comboImageFileList_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbImageFileList.SelectedIndexChanged
        ClearChangeReport()
        RefreshImageChangeView()
        UpdateRevertButton()
    End Sub

    ''' <summary>
    ''' The temporary file the change report is shown from. The WebBrowser needs a file for in-page links (Go to top) to work
    ''' </summary>
    Private ReadOnly ReportFile As String = Path.Combine(Path.GetTempPath(), "DISMTools_ChangeReport_" & Process.GetCurrentProcess().Id & ".html")

    ''' <summary>
    ''' Incremented every time a report is requested, so a report that finishes after a newer one was requested is not shown
    ''' </summary>
    Private reportRequest As Integer

    ''' <summary>
    ''' Waits for the selection to settle (selecting a range raises an event per item) before creating the report
    ''' </summary>
    Private WithEvents ReportSelectionTimer As New System.Windows.Forms.Timer() With {.Interval = 150}

    Private Sub lvChanges_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvChanges.SelectedIndexChanged
        ReportSelectionTimer.Stop()
        ReportSelectionTimer.Start()
    End Sub

    Private Sub ReportSelectionTimer_Tick(sender As Object, e As EventArgs) Handles ReportSelectionTimer.Tick
        ReportSelectionTimer.Stop()
        ShowChangeReport()
        UpdateRevertButton()
    End Sub

    Private Function GetSelectedChanges() As List(Of ChangeHistoryEntry)
        Dim selectedChanges As New List(Of ChangeHistoryEntry)
        For Each selectedIndex As Integer In lvChanges.SelectedIndices
            If changes IsNot Nothing AndAlso selectedIndex < changes.Count Then selectedChanges.Add(changes(selectedIndex))
        Next
        Return selectedChanges
    End Function

    ''' <summary>
    ''' Shows the report of the selected changes, in the order they were made
    ''' </summary>
    Private Async Sub ShowChangeReport()
        reportRequest += 1
        Dim thisRequest As Integer = reportRequest
        Dim selectedChanges As List(Of ChangeHistoryEntry) = GetSelectedChanges()
        If selectedChanges.Count = 0 Then
            ClearChangeReport()
            Exit Sub
        End If
        selectedChanges = selectedChanges.OrderBy(Function(change) change.Ended).ToList()

        ' Markdown, HTML and the file are made in the background. The WebBrowser (an STA COM control) is only touched on the UI thread
        Dim reportWritten As Boolean = Await System.Threading.Tasks.Task.Run(Function()
                                                                                 Try
                                                                                     Dim reportHtml As String = ChangeReportBuilder.BuildHtml(selectedChanges)
                                                                                     File.WriteAllText(ReportFile, reportHtml, System.Text.Encoding.UTF8)
                                                                                     Return True
                                                                                 Catch ex As Exception
                                                                                     DynaLog.LogMessage("Could not create the change report. Error message: " & ex.Message)
                                                                                     Return False
                                                                                 End Try
                                                                             End Function)
        If thisRequest <> reportRequest OrElse IsDisposed Then Exit Sub
        If reportWritten Then
            wbChangeReport.Navigate(New Uri(ReportFile))
        Else
            ClearChangeReport()
        End If
    End Sub

    Private Sub ClearChangeReport()
        reportRequest += 1
        Try
            wbChangeReport.Navigate("about:blank")
        Catch ex As Exception
            ' The browser may already be gone
        End Try
    End Sub

    Private Sub wbChangeReport_Navigating(sender As Object, e As WebBrowserNavigatingEventArgs) Handles wbChangeReport.Navigating
        ' Open external links in the default browser instead of the report pane
        If e.Url IsNot Nothing AndAlso (e.Url.Scheme = Uri.UriSchemeHttp OrElse e.Url.Scheme = Uri.UriSchemeHttps OrElse e.Url.Scheme = Uri.UriSchemeFtp) Then
            e.Cancel = True
            DynaLog.LogMessage("An external link has been clicked. Opening it in the default browser...")
            Process.Start(e.Url.AbsoluteUri)
        End If
    End Sub

#Region "Reverting changes"

    ''' <summary>
    ''' Enables the revert button when every selected change is of a kind that can be reverted. Whether it really can be is worked out when the button is clicked
    ''' </summary>
    Private Sub UpdateRevertButton()
        Dim selectedChanges As List(Of ChangeHistoryEntry) = GetSelectedChanges()
        btnRevertOperation.Enabled = selectedChanges.Count > 0 AndAlso selectedChanges.All(Function(change) ChangeReverter.IsRevertibleKind(change))
    End Sub

    Private Async Sub btnRevertOperation_Click(sender As Object, e As EventArgs) Handles btnRevertOperation.Click
        Dim revertSection As SectionLocalizer = LocalizationService.ForSection("ChangeRevert")
        Dim title As String = revertSection("Revert.Title")
        Dim selectedChanges As List(Of ChangeHistoryEntry) = GetSelectedChanges()
        If selectedChanges.Count = 0 Then Exit Sub
        DynaLog.LogMessage("Preparing to revert " & selectedChanges.Count & " change(s)...")

        ' Changes are reverted by servicing their image, so it must be the one mounted in the project, with write permissions
        Dim imageGuid As Guid = selectedChanges(0).ImageGuid
        If Not IsImageOfChangesMounted(imageGuid) Then
            DynaLog.LogMessage("The image of the changes is not mounted in the project.")
            ThemedMessageBox.Show(Me, revertSection("Image.NotMounted"), title, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        If MainForm.isReadOnly Then
            DynaLog.LogMessage("The image of the changes is mounted with read-only permissions.")
            ThemedMessageBox.Show(Me, revertSection("Image.ReadOnly"), title, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        If ProgressPanel.Visible Then
            DynaLog.LogMessage("Another image operation is running.")
            ThemedMessageBox.Show(Me, revertSection("Busy"), title, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        ' The provisioned AppX packages come from the image information
        If selectedChanges.Any(Function(change) change.OperationNumber = 37) AndAlso Not MainForm.CompletedTasks(2) Then
            DynaLog.LogMessage("AppX package background processes haven't completed.")
            BGProcsBusyDialog.ShowDialog(Me)
            Exit Sub
        End If

        ' First, find out whether the changes can be reverted at all. AppX packages are matched afterwards, as that can take a while and ask the user
        Dim plans As List(Of ChangeRevertPlan) = ChangeReverter.Plan(selectedChanges, changes, Function(change, item) PendingAppxMatch)
        If ShowBlockedPlans(plans, revertSection, title) Then Exit Sub

        ' Changes that later changes depend on: reverting them alone is not safe
        Dim dependentChanges As List(Of ChangeHistoryEntry) = plans.SelectMany(Function(revertPlan) revertPlan.Dependents).
                                                                    GroupBy(Function(change) change.FilePath, StringComparer.OrdinalIgnoreCase).
                                                                    Select(Function(group) group.First()).
                                                                    OrderByDescending(Function(change) change.Ended).ToList()
        If dependentChanges.Count > 0 Then
            DynaLog.LogMessage(dependentChanges.Count & " later change(s) depend on the selected changes. Not reverting them.")
            Dim dependents As String = String.Join(vbCrLf, dependentChanges.Select(Function(change) "- " & DescribeChange(change)))
            ThemedMessageBox.Show(Me, revertSection.Format("Dependents.Message", dependents), title, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Work out which provisioned package every added AppX package became
        If plans.Any(Function(revertPlan) revertPlan.Change.OperationNumber = 37) Then
            Dim appxMatches As Dictionary(Of String, String) = Await MatchAppxPackagesAsync(plans.Select(Function(revertPlan) revertPlan.Change).ToList())
            If appxMatches Is Nothing OrElse IsDisposed Then Exit Sub
            plans = ChangeReverter.Plan(selectedChanges, changes,
                                        Function(change, item)
                                            Dim fullName As String = Nothing
                                            appxMatches.TryGetValue(GetAppxMatchKey(change, item), fullName)
                                            Return fullName
                                        End Function)
            If ShowBlockedPlans(plans, revertSection, title) Then Exit Sub
        End If

        ' Ask before reverting, saying what will be undone and what cannot be
        Dim summary As New System.Text.StringBuilder()
        For Each revertPlan As ChangeRevertPlan In plans
            summary.AppendLine("- " & DescribeChange(revertPlan.Change))
            If revertPlan.KeptItems.Count > 0 Then
                summary.AppendLine("    " & revertSection.Format("KeptItems.Label", String.Join(", ", revertPlan.KeptItems)))
            End If
        Next
        If ThemedMessageBox.Show(Me, revertSection.Format("Confirm.Message", summary.ToString().TrimEnd()), title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> Windows.Forms.DialogResult.Yes Then
            DynaLog.LogMessage("The user chose not to revert the changes.")
            Exit Sub
        End If

        ' Newest change first, so every change is reverted on top of the image as it was right after it. Stop at the first failure
        ProgressPanel.TaskSteps.Clear()
        For Each revertPlan As ChangeRevertPlan In plans
            ProgressPanel.TaskSteps.AddRange(revertPlan.Steps)
        Next
        ProgressPanel.OperationNum = ProgressPanel.TaskSteps(0).OperationNumber
        DynaLog.LogMessage("Queued " & ProgressPanel.TaskSteps.Count & " step(s) to revert the changes.")
        ProgressPanel.ShowDialog(MainForm)

        ' Show the changes that reverted the selected ones
        If Not IsDisposed Then
            ClearChangeReport()
            RefreshImageChangeView()
            UpdateRevertButton()
        End If
    End Sub

    ''' <summary>
    ''' Determines whether the image with the specified GUID is the image mounted in the project, and it is being serviced (not the active installation or an offline installation)
    ''' </summary>
    Private Shared Function IsImageOfChangesMounted(ImageGuid As Guid) As Boolean
        If Not MainForm.isProjectLoaded OrElse Not MainForm.IsImageMounted OrElse MainForm.OnlineManagement OrElse MainForm.OfflineManagement Then Return False
        If Not ReportingServices.IsRunning Then Return False
        Dim mountedImage As ImageMapEntry = ReportingServices.GetImageEntry(MainForm.SourceImg, MainForm.ImgIndex)
        Return mountedImage IsNot Nothing AndAlso String.Equals(mountedImage.Guid, ImageGuid.ToString(), StringComparison.OrdinalIgnoreCase)
    End Function

    ''' <summary>
    ''' Stands in for the full names of AppX packages while checking whether changes can be reverted, before the packages are matched
    ''' </summary>
    Private Const PendingAppxMatch As String = "?"

    ''' <summary>
    ''' Tells the user which changes cannot be reverted, and why
    ''' </summary>
    ''' <returns>Whether any change cannot be reverted</returns>
    Private Function ShowBlockedPlans(Plans As List(Of ChangeRevertPlan), RevertSection As SectionLocalizer, Title As String) As Boolean
        Dim blockedPlans As List(Of ChangeRevertPlan) = Plans.Where(Function(revertPlan) revertPlan.Blocker <> ChangeRevertBlocker.None).ToList()
        If blockedPlans.Count = 0 Then Return False
        DynaLog.LogMessage(blockedPlans.Count & " change(s) cannot be reverted.")
        Dim reasons As String = String.Join(vbCrLf, blockedPlans.Select(Function(revertPlan) "- " & RevertSection.Format("Change.Reason", DescribeChange(revertPlan.Change), RevertSection("Reason." & revertPlan.Blocker.ToString()))))
        ThemedMessageBox.Show(Me, RevertSection.Format("NotPossible.Message", reasons), Title, MessageBoxButtons.OK, MessageBoxIcon.Error)
        Return True
    End Function

    ''' <summary>
    ''' Matches the AppX packages the changes added with the packages provisioned in the image, asking the user when the match is inconclusive
    ''' </summary>
    ''' <returns>The full name to remove for every added package (see GetAppxMatchKey), Nothing to keep it; or Nothing when the user cancelled</returns>
    Private Async Function MatchAppxPackagesAsync(AppxChanges As List(Of ChangeHistoryEntry)) As System.Threading.Tasks.Task(Of Dictionary(Of String, String))
        Dim fullNames As List(Of String) = GetProvisionedAppxFullNames()
        Dim workDirectory As String = Path.Combine(Path.GetTempPath(), "DISMTools_AppxRevert_" & Process.GetCurrentProcess().Id)
        DynaLog.LogMessage("Matching added AppX packages with the " & fullNames.Count & " provisioned package(s)...")
        Dim candidates As List(Of AppxRevertCandidate)
        UseWaitCursor = True
        btnRevertOperation.Enabled = False
        Try
            candidates = Await System.Threading.Tasks.Task.Run(Function() AppxRevertMatcher.Prepare(AppxChanges, fullNames, workDirectory))
        Finally
            UseWaitCursor = False
            UpdateRevertButton()
        End Try

        Dim inconclusive As List(Of AppxRevertCandidate) = candidates.Where(Function(candidate) Not candidate.IsConclusive).ToList()
        If inconclusive.Count > 0 Then
            DynaLog.LogMessage(inconclusive.Count & " AppX package(s) could not be matched. Asking the user...")
            Using mappingDialog As New AppxRevertMappingDialog(inconclusive, fullNames)
                If mappingDialog.ShowDialog(Me) <> Windows.Forms.DialogResult.OK Then
                    DynaLog.LogMessage("The user cancelled the mapping of AppX packages.")
                    Return Nothing
                End If
            End Using
        End If

        Dim matches As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
        For Each candidate As AppxRevertCandidate In candidates
            DynaLog.LogMessage("- " & candidate.PackageFile & " -> " & If(String.IsNullOrEmpty(candidate.FullName), "(kept)", candidate.FullName))
            matches(GetAppxMatchKey(candidate.Change, candidate.Item)) = candidate.FullName
        Next
        Return matches
    End Function

    Private Shared Function GetAppxMatchKey(Change As ChangeHistoryEntry, Item As ChangeItem) As String
        Return Change.FilePath & "|" & Item.Name
    End Function

    ''' <summary>
    ''' Gets the full names of the AppX packages provisioned in the mounted image
    ''' </summary>
    Private Shared Function GetProvisionedAppxFullNames() As List(Of String)
        Dim fullNames As New List(Of String)
        If MainForm.CurrentImage.ImageAppxPackages IsNot Nothing Then fullNames.AddRange(MainForm.CurrentImage.ImageAppxPackages.Select(Function(appxPackage) appxPackage.PackageName))
        If MainForm.CurrentImage.ImageAppxPackages_Backup IsNot Nothing Then fullNames.AddRange(MainForm.CurrentImage.ImageAppxPackages_Backup.Select(Function(appxPackage) appxPackage.PackageFullName))
        Return fullNames.Where(Function(fullName) Not String.IsNullOrEmpty(fullName)).Distinct(StringComparer.OrdinalIgnoreCase).ToList()
    End Function

    ''' <summary>
    ''' Describes a change in a message: its name and when it finished
    ''' </summary>
    Private Shared Function DescribeChange(Change As ChangeHistoryEntry) As String
        Return String.Format("{0} ({1})", Change.OperationDisplayName, ChangeReportBuilder.FormatTime(Change.Ended))
    End Function

#End Region

#Region "Report export"

    Private Sub btnGenerateChangeReport_Click(sender As Object, e As EventArgs) Handles btnGenerateChangeReport.Click
        cmsReportTargets.Show(btnGenerateChangeReport, New Point(0, btnGenerateChangeReport.Height))
    End Sub

    ''' <summary>
    ''' Gets the changes to put in a report: the selected changes, or every change of the image when none is selected. Oldest first
    ''' </summary>
    Private Function GetReportChanges() As List(Of ChangeHistoryEntry)
        Dim reportChanges As List(Of ChangeHistoryEntry) = GetSelectedChanges()
        If reportChanges.Count = 0 AndAlso changes IsNot Nothing Then reportChanges = New List(Of ChangeHistoryEntry)(changes)
        Return reportChanges.OrderBy(Function(change) change.Ended).ToList()
    End Function

    ''' <summary>
    ''' Gets the entry of the image map of the image whose changes are shown
    ''' </summary>
    Private Function GetShownImage() As ImageMapEntry
        If mapImages Is Nothing OrElse cbImageFileList.SelectedIndex < 0 OrElse cbImageFileList.SelectedIndex >= mapImages.Count Then Return Nothing
        Return mapImages(cbImageFileList.SelectedIndex)
    End Function

    ''' <summary>
    ''' Suggests a file name for a report: the name of the image and the current date
    ''' </summary>
    Private Function GetReportFileName(Extension As String) As String
        Dim image As ImageMapEntry = GetShownImage()
        Dim imageName As String = If(image IsNot Nothing AndAlso Not String.IsNullOrEmpty(image.Name), image.Name, "Image")
        For Each invalidChar As Char In Path.GetInvalidFileNameChars()
            imageName = imageName.Replace(invalidChar, "_"c)
        Next
        Return String.Format("ChangeReport_{0}_{1}.{2}", imageName.Replace(" "c, "_"c), Date.Now.ToString("yyyyMMdd-HHmmss"), Extension)
    End Function

    ''' <summary>
    ''' Tells the user that there are no changes to put in a report
    ''' </summary>
    ''' <returns>Whether there are changes</returns>
    Private Function CheckReportChanges(ReportChanges As List(Of ChangeHistoryEntry)) As Boolean
        If ReportChanges.Count > 0 Then Return True
        ThemedMessageBox.Show(Me, LocalizationService.ForSection("ChangeExport")("Export.NoChanges"), Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
        Return False
    End Function

    Private Async Sub HtmlReportTSMI_Click(sender As Object, e As EventArgs) Handles HtmlReportTSMI.Click
        Dim exportSection As SectionLocalizer = LocalizationService.ForSection("ChangeExport")
        Dim reportChanges As List(Of ChangeHistoryEntry) = GetReportChanges()
        If Not CheckReportChanges(reportChanges) Then Exit Sub
        sfdHtmlReport.FileName = GetReportFileName("html")
        If sfdHtmlReport.ShowDialog(Me) <> Windows.Forms.DialogResult.OK Then Exit Sub
        Dim reportPath As String = sfdHtmlReport.FileName
        DynaLog.LogMessage("Saving an HTML report of " & reportChanges.Count & " change(s) to " & reportPath & "...")
        UseWaitCursor = True
        Dim errorMessage As String = Await System.Threading.Tasks.Task.Run(Function()
                                                                               Try
                                                                                   File.WriteAllText(reportPath, ChangeReportBuilder.BuildHtml(reportChanges), System.Text.Encoding.UTF8)
                                                                                   Return Nothing
                                                                               Catch ex As Exception
                                                                                   Return ex.Message
                                                                               End Try
                                                                           End Function)
        UseWaitCursor = False
        If errorMessage Is Nothing Then
            WindowHelper.DisplayNotificationBalloon(ToolTipIcon.Info, Text, exportSection.Format("Export.Saved", reportPath))
        Else
            DynaLog.LogMessage("Could not save the HTML report. Error message: " & errorMessage)
            ThemedMessageBox.Show(Me, exportSection.Format("Export.Failed", errorMessage), Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub ExcelReportTSMI_Click(sender As Object, e As EventArgs) Handles ExcelReportTSMI.Click
        Dim exportSection As SectionLocalizer = LocalizationService.ForSection("ChangeExport")
        Dim reportChanges As List(Of ChangeHistoryEntry) = GetReportChanges()
        If Not CheckReportChanges(reportChanges) Then Exit Sub
        sfdExcelReport.FileName = GetReportFileName("xlsx")
        If sfdExcelReport.ShowDialog(Me) <> Windows.Forms.DialogResult.OK Then Exit Sub
        DynaLog.LogMessage("Saving an Excel report of " & reportChanges.Count & " change(s)...")
        Dim statistics As ChangeReportStatistics = ChangeReportStatistics.Create(reportChanges, GetShownImage())

        ' Excel automation runs on this (STA) thread, like the image information report
        Cursor = Cursors.WaitCursor
        Try
            Do
                Dim reportPath As String = sfdExcelReport.FileName
                Dim reportFormat As Excel.XlFileFormat = If(sfdExcelReport.FilterIndex = 2, Excel.XlFileFormat.xlOpenDocumentSpreadsheet, Excel.XlFileFormat.xlOpenXMLWorkbook)
                Try
                    ChangeReportExcelExporter.Export(statistics, reportPath, reportFormat)
                    WindowHelper.DisplayNotificationBalloon(ToolTipIcon.Info, Text, exportSection.Format("Export.Saved", reportPath))
                    Exit Do
                Catch ex As ChangeReportSaveException
                    ' The file is in use or cannot be written: let the user pick another one
                    Cursor = Cursors.Arrow
                    ThemedMessageBox.Show(Me, exportSection("Export.InUse"), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    If sfdExcelReport.ShowDialog(Me) <> Windows.Forms.DialogResult.OK Then Exit Do
                    Cursor = Cursors.WaitCursor
                End Try
            Loop
        Catch ex As COMException
            DynaLog.LogMessage("Could not create the Excel report. Error code: " & Hex(ex.ErrorCode) & ". Error message: " & ex.Message)
            ThemedMessageBox.Show(Me, exportSection.Format("Export.Failed", ex.Message), Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Cursor = Cursors.Arrow
        End Try
    End Sub

#End Region

#Region "Preset export"

    ''' <summary>
    ''' The most lines of issues to list before the rest are only counted
    ''' </summary>
    Private Const MaxIssueLines As Integer = 15

    Private Async Sub btnExportChangesToPreset_Click(sender As Object, e As EventArgs) Handles btnExportChangesToPreset.Click
        If ChangePresetExportDestinationDialog.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            Try
                Select Case ChangePresetExportDestinationDialog.SelectedFormat
                    Case ExportFormat.DISMTools
                        Await PrepareDISMToolsPresetCreation()
                    Case ExportFormat.NTLite
                        Await PrepareNTLitePresetCreation()
                End Select
            Catch cancelled As OperationCanceledException
                Exit Sub
            Catch ex As Exception

            End Try
        End If
    End Sub

    Private Async Function PrepareDISMToolsPresetCreation() As Task
        Dim presetSection As SectionLocalizer = LocalizationService.ForSection("PresetExport")
        Dim tasks As List(Of PresetTask) = GetPresetTasks()
        If tasks Is Nothing Then Throw New OperationCanceledException()
        Dim image As ChangeImageInfo = ChangeImageInfo.FromMapEntry(GetShownImage())

        DynaLog.LogMessage("Preparing a DISMTools preset of " & tasks.Count & " task(s)...")
        UseWaitCursor = True
        Dim export As DismToolsPresetExport = Nothing
        Dim errorMessage As String = Await System.Threading.Tasks.Task.Run(Function()
                                                                               Try
                                                                                   export = DismToolsPresetWriter.Prepare(tasks, image)
                                                                                   Return Nothing
                                                                               Catch ex As Exception
                                                                                   Return ex.Message
                                                                               End Try
                                                                           End Function)
        UseWaitCursor = False
        If errorMessage IsNot Nothing Then
            DynaLog.LogMessage("Could not prepare the preset. Error message: " & errorMessage)
            ThemedMessageBox.Show(Me, presetSection.Format("Export.Failed", errorMessage), Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If
        If Not ConfirmPresetIssues(export.Issues, tasks.Count, LocalizationService.ForSection("PresetExport")("Export.DismTools")) Then Throw New OperationCanceledException()

        sfdDtPreset.FileName = GetPresetFileName("dtpreset")
        If sfdDtPreset.ShowDialog(Me) <> Windows.Forms.DialogResult.OK Then Throw New OperationCanceledException()
        Dim presetPath As String = sfdDtPreset.FileName
        DynaLog.LogMessage("Saving the DISMTools preset to " & presetPath & " (" & export.Preset.Resources.Count & " resource(s), " & export.TotalSize & " bytes)...")

        ' The progress window is modal, so the save goes on in the background while it is shown, and closes it when it ends
        ProgressReporter.SetMessage(presetSection("Export.Progress"))
        Dim progress As New Progress(Of Integer)(Sub(percentage) ProgressReporter.ReportProgress(Me, percentage))
        Dim reportProgress As IProgress(Of Integer) = progress
        errorMessage = Await System.Threading.Tasks.Task.Run(Function()
                                                                 Try
                                                                     DismToolsPresetWriter.Save(export, presetPath, Sub(percentage) reportProgress.Report(percentage))
                                                                     Return Nothing
                                                                 Catch ex As Exception
                                                                     Return ex.Message
                                                                 End Try
                                                             End Function)
        ProgressReporter.Hide()
        If errorMessage Is Nothing Then
            Dim savedTasks As Integer = export.Preset.Tasks.Count
            WindowHelper.DisplayNotificationBalloon(ToolTipIcon.Info, Text, presetSection.Format("Export.Saved", presetPath, savedTasks, export.Preset.Resources.Count))
        Else
            DynaLog.LogMessage("Could not save the preset. Error message: " & errorMessage)
            ThemedMessageBox.Show(Me, presetSection.Format("Export.Failed", errorMessage), Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Try
                If File.Exists(presetPath) Then File.Delete(presetPath)
            Catch ex As Exception
            End Try
        End If
    End Function

    Private Async Function PrepareNTLitePresetCreation() As Task
        Dim presetSection As SectionLocalizer = LocalizationService.ForSection("PresetExport")
        Dim tasks As List(Of PresetTask) = GetPresetTasks()
        If tasks Is Nothing Then Throw New OperationCanceledException()
        Dim image As ChangeImageInfo = ChangeImageInfo.FromMapEntry(GetShownImage())

        DynaLog.LogMessage("Preparing an NTLite preset of " & tasks.Count & " task(s)...")
        UseWaitCursor = True
        ' Driver and package folders are listed file by file, so this can read the disk for a while
        Dim export As NTLitePresetExport = Await System.Threading.Tasks.Task.Run(Function() NTLitePresetExporter.Prepare(tasks, image))
        UseWaitCursor = False
        If Not ConfirmPresetIssues(export.Issues, tasks.Count, LocalizationService.ForSection("PresetExport")("Export.NTLite")) Then Throw New OperationCanceledException()

        sfdNTLitePreset.FileName = GetPresetFileName("xml")
        If sfdNTLitePreset.ShowDialog(Me) <> Windows.Forms.DialogResult.OK Then Throw New OperationCanceledException()
        Dim presetPath As String = sfdNTLitePreset.FileName
        Try
            NTLitePresetExporter.Save(export, presetPath)
            DynaLog.LogMessage("Saved the NTLite preset to " & presetPath & " with " & export.EntryCount & " entries.")
            WindowHelper.DisplayNotificationBalloon(ToolTipIcon.Info, Text, presetSection.Format("Export.SavedNTLite", presetPath, export.EntryCount))
        Catch ex As Exception
            DynaLog.LogMessage("Could not save the NTLite preset. Error message: " & ex.Message)
            ThemedMessageBox.Show(Me, presetSection.Format("Export.Failed", ex.Message), Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    ''' <summary>
    ''' Gets the tasks to export: the net effect of the selected changes, or of every change of the image when none is selected
    ''' </summary>
    ''' <returns>The tasks, or Nothing when there is nothing to export (the user has been told)</returns>
    Private Function GetPresetTasks() As List(Of PresetTask)
        Dim presetChanges As List(Of ChangeHistoryEntry) = GetReportChanges()
        If Not CheckReportChanges(presetChanges) Then Return Nothing
        Dim tasks As List(Of PresetTask) = PresetTaskCollector.Collect(presetChanges, changes)
        If tasks.Count = 0 Then
            ThemedMessageBox.Show(Me, LocalizationService.ForSection("PresetExport")("Export.NoTasks"), Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return Nothing
        End If
        Return tasks
    End Function

    ''' <summary>
    ''' Suggests a file name for a preset: the name of the image and the current date
    ''' </summary>
    Private Function GetPresetFileName(Extension As String) As String
        Return GetReportFileName(Extension).Replace("ChangeReport_", "Preset_")
    End Function

    ''' <summary>
    ''' Tells the user what could not be exported as it was recorded, and asks whether to go on
    ''' </summary>
    ''' <param name="Issues">The issues</param>
    ''' <param name="TaskCount">The number of tasks</param>
    ''' <param name="FormatName">The name of the format, for the message</param>
    ''' <returns>Whether to save the preset</returns>
    Private Function ConfirmPresetIssues(Issues As List(Of PresetExportIssue), TaskCount As Integer, FormatName As String) As Boolean
        Dim presetSection As SectionLocalizer = LocalizationService.ForSection("PresetExport")
        Dim excludedTasks As Integer = Issues.Where(Function(issue) issue.ExcludesTask).Select(Function(issue) issue.Task).Distinct().Count()
        If excludedTasks >= TaskCount Then
            ThemedMessageBox.Show(Me, presetSection.Format("Issues.NothingExportable", FormatName) & vbCrLf & vbCrLf & DescribePresetIssues(Issues), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        If Issues.Count = 0 Then Return True
        Dim message As String = presetSection.Format("Issues.Message", FormatName) & vbCrLf & vbCrLf & DescribePresetIssues(Issues) & vbCrLf & vbCrLf & presetSection("Issues.Question")
        Return ThemedMessageBox.Show(Me, message, Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = Windows.Forms.DialogResult.Yes
    End Function

    ''' <summary>
    ''' Describes issues as a list: one line per task and reason, with the items it affects
    ''' </summary>
    Private Shared Function DescribePresetIssues(Issues As List(Of PresetExportIssue)) As String
        Dim presetSection As SectionLocalizer = LocalizationService.ForSection("PresetExport")
        Dim lines As New List(Of String)
        Dim groups = Issues.GroupBy(Function(issue) New With {Key .Task = issue.Task, Key .Reason = issue.Reason, Key .Detail = If(issue.Reason = PresetExportIssueReason.OptionNotSupported, issue.Detail, "")}).ToList()
        For Each issueGroup In groups
            Dim task As PresetTask = issueGroup.Key.Task
            Dim reason As String = DescribeIssueReason(issueGroup.First())
            Dim itemNames As List(Of String) = issueGroup.Where(Function(issue) issue.ItemName <> "").Select(Function(issue) GetItemDisplayName(issue.ItemName)).Distinct().ToList()
            Dim line As String = "- " & task.DisplayName & ": " & reason
            If itemNames.Count > 0 Then
                Dim shownItems As String = String.Join(", ", itemNames.Take(3).ToArray())
                If itemNames.Count > 3 Then shownItems = presetSection.Format("Issues.MoreItems", shownItems, itemNames.Count - 3)
                line &= " (" & shownItems & ")"
            End If
            lines.Add(line)
        Next
        If lines.Count > MaxIssueLines Then
            Dim hidden As Integer = lines.Count - MaxIssueLines
            lines = lines.Take(MaxIssueLines).ToList()
            lines.Add(presetSection.Format("Issues.MoreLines", hidden))
        End If
        Return String.Join(vbCrLf, lines.ToArray())
    End Function

    Private Shared Function DescribeIssueReason(Issue As PresetExportIssue) As String
        Dim presetSection As SectionLocalizer = LocalizationService.ForSection("PresetExport")
        Dim key As String = "Reason." & Issue.Reason.ToString()
        Select Case Issue.Reason
            Case PresetExportIssueReason.OptionNotSupported
                ' Service settings are item details; everything else is an option of the operation
                Dim optionName As String = If(Issue.Task.OperationNumber = 980,
                                              ChangeReportBuilder.GetDetailName(Issue.Detail),
                                              ChangeReportBuilder.GetOptionName(Issue.Task.OperationName, Issue.Detail))
                Return presetSection.Format(key, optionName)
            Case PresetExportIssueReason.ResourceMissing, PresetExportIssueReason.ExternalSource
                Return presetSection.Format(key, Issue.Detail)
            Case Else
                Return presetSection(key)
        End Select
    End Function

    ''' <summary>
    ''' Gets the name of an item to show: the file name of paths
    ''' </summary>
    Private Shared Function GetItemDisplayName(ItemName As String) As String
        Try
            If Path.IsPathRooted(ItemName) Then Return Path.GetFileName(ItemName.TrimEnd("\"c))
        Catch ex As ArgumentException
        End Try
        Return ItemName
    End Function

#End Region

    Private Sub ChangeHistoryViewer_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        ReportSelectionTimer.Stop()
        ClearChangeReport()
        Try
            If File.Exists(ReportFile) Then File.Delete(ReportFile)
        Catch ex As Exception
            ' Let something else delete it
        End Try
    End Sub
End Class