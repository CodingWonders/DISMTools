Imports System.Runtime.InteropServices
Imports System.Threading.Tasks
Imports DISMTools.Elements.Contemporaneus
Imports DISMTools.Utilities.Mcp
Imports DISMTools.Utilities.PresetUtilities
Imports DISMTools.Utilities.ReportingUtilities

''' <summary>
''' Shows the changes that an MCP client (an AI agent) proposes, and lets the user accept or reject them
''' </summary>
''' <remarks>
''' This is the only way of running a plan. The window does not take the focus when it appears, no button is the default one, and it can't
''' be accepted until a moment has passed, so nothing the user is typing or clicking elsewhere can accept it by accident
''' </remarks>
Public Class McpPlanDialog

    Private NotInheritable Class NativeMethods

        <StructLayout(LayoutKind.Sequential)>
        Public Structure FLASHWINFO
            Public cbSize As UInteger
            Public hwnd As IntPtr
            Public dwFlags As UInteger
            Public uCount As UInteger
            Public dwTimeout As UInteger
        End Structure

        ''' <summary>
        ''' Flash the taskbar button until the window comes to the foreground
        ''' </summary>
        Public Const FLASHW_TRAY_TIMERNOFG As UInteger = 2 Or 12

        <DllImport("user32.dll")>
        Public Shared Function FlashWindowEx(ByRef pwfi As FLASHWINFO) As <MarshalAs(UnmanagedType.Bool)> Boolean
        End Function

        Private Sub New()
        End Sub

    End Class

    ''' <summary>
    ''' How long the plan has to be on screen before it can be accepted, in milliseconds
    ''' </summary>
    Private Const AcceptDelayMs As Integer = 2000

    Private ReadOnly Plan As McpPlan
    Private ReadOnly ShownTime As New Stopwatch()
    Private IsChecking As Boolean
    ''' <summary>
    ''' Whether the state of the plan is already decided, so closing the window does not reject it
    ''' </summary>
    Private IsDecided As Boolean

    ''' <summary>
    ''' The user has accepted the plan, and it is ready to run. The window is closed by then
    ''' </summary>
    Public Event PlanAccepted As EventHandler

    ''' <summary>
    ''' For the designer
    ''' </summary>
    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub New(PlanToShow As McpPlan)
        InitializeComponent()
        Plan = PlanToShow
    End Sub

    Protected Overrides ReadOnly Property ShowWithoutActivation As Boolean
        Get
            Return True
        End Get
    End Property

    Private Sub McpPlanDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' StartPosition only centers the window on its owner when it is shown with ShowDialog
        If Owner IsNot Nothing AndAlso Owner.WindowState <> FormWindowState.Minimized Then
            CenterToParent()
        Else
            CenterToScreen()
        End If

        If Plan Is Nothing Then Exit Sub
        Dim texts = LocalizationService.ForSection("Mcp.Plan")
        Text = texts("Title.Label")
        lblIntro.Text = texts("Intro.Message")
        lblImage.Text = If(Plan.MountsImage, texts.Format("Project.Label", Plan.Context.ProjectPath), texts.Format("Image.Label", Plan.Context.ImageFile, Plan.Context.ImageIndex))
        chService.Text = texts("Item.Column")
        chSetting.Text = texts("Setting.Column")
        chCurrent.Text = texts("Current.Column")
        chNew.Text = texts("New.Column")
        lblReason.Text = texts("Reason.Label")
        txtReason.Text = Plan.Reason
        lblNotes.Text = GetNotes(texts)
        btnExport.Text = texts("Export.Button")
        btnExport.Visible = McpPlanPreset.CanExport(Plan)
        btnAccept.Text = texts("Accept.Button")
        btnReject.Text = texts("Reject.Button")
        FillChanges(texts)

        BackColor = CurrentTheme.SectionBackgroundColor
        ForeColor = CurrentTheme.ForegroundColor
        For Each control As Control In New Control() {lvChanges, txtWarnings, txtReason}
            control.BackColor = BackColor
            control.ForeColor = ForeColor
        Next
        WindowHelper.ToggleDarkTitleBar(WindowHelper.GetWindowHandle(Me), CurrentTheme.IsDark)

        ShownTime.Start()
        tmrState.Start()
        FlashMainWindow()
    End Sub

    Private Function GetNotes(texts As SectionLocalizer) As String
        If Plan.MountsImage Then Return texts.Format("NotesMount.Message", Plan.Context.MountDir)
        If Plan.SavesImage Then Return texts(If(Plan.ChangesServices, "NotesSaveBackup.Message", "NotesSave.Message"))
        If Plan.Requests.Any(Function(request) request.Type = McpChangeTypes.UnmountImage) Then Return ""
        Return texts(If(Plan.ChangesServices, "Notes.Message", "NotesNoBackup.Message"))
    End Function

    Private Sub FillChanges(texts As SectionLocalizer)
        Dim folders As New List(Of String)
        lvChanges.Items.Clear()
        lvChanges.ShowItemToolTips = True
        For Each change As McpPlannedChange In Plan.Changes
            For Each row As McpPlanRow In change.Rows
                Dim itemName As String = If(row.IsFile OrElse row.Setting = McpPlanRow.Image, IO.Path.GetFileName(row.Name), row.Name)
                If row.Setting = McpPlanRow.DriverExport Then itemName = texts("DriverExport.Item")
                If row.DisplayName IsNot Nothing AndAlso row.DisplayName <> itemName Then itemName &= " (" & row.DisplayName & ")"
                ' Long names do not fit in the column
                Dim listItem As New ListViewItem(New String() {itemName, texts("Setting." & row.Setting), GetValueText(row, row.Current, texts), GetValueText(row, row.Proposed, texts)})
                listItem.ToolTipText = If(row.IsFile OrElse row.Setting = McpPlanRow.Image, row.Name, itemName)
                lvChanges.Items.Add(listItem)
                If row.IsFile Then folders.Add(IO.Path.GetDirectoryName(row.Name))
            Next
            If change.Source IsNot Nothing Then folders.Add(change.Source)
        Next
        Dim warnings As List(Of String) = GetWarnings(texts)
        warnings.AddRange(folders.Distinct(StringComparer.OrdinalIgnoreCase).Select(Function(folder) texts.Format("Source.Label", folder)))
        ' The names of the settings must be seen in full, as some of them only differ at the end. The service takes the space that is left
        For Each column As ColumnHeader In New ColumnHeader() {chSetting, chCurrent, chNew}
            column.AutoResize(ColumnHeaderAutoResizeStyle.HeaderSize)
            Dim headerWidth As Integer = column.Width
            column.AutoResize(ColumnHeaderAutoResizeStyle.ColumnContent)
            If column.Width < headerWidth Then column.Width = headerWidth
        Next
        chNew.Width = Math.Max(chNew.Width, chCurrent.Width)
        chService.Width = Math.Max(WindowHelper.ScaleLogical(150), lvChanges.ClientSize.Width - chSetting.Width - chCurrent.Width - chNew.Width - SystemInformation.VerticalScrollBarWidth)
        txtWarnings.Lines = warnings.ToArray()
        If warnings.Count = 0 Then
            ' The list takes the space of the warnings
            txtWarnings.Visible = False
            lvChanges.Height = txtWarnings.Bottom - lvChanges.Top
        End If
    End Sub

    ''' <summary>
    ''' Gets the warnings of the plan, with the most serious ones first, as they may not fit
    ''' </summary>
    Private Function GetWarnings(texts As SectionLocalizer) As List(Of String)
        Dim seriousCodes As String() = {McpPlanWarning.ChangesDiscarded, McpPlanWarning.ImageSaved, McpPlanWarning.ServiceDeleted, McpPlanWarning.UnsignedDriver, McpPlanWarning.BootCritical, McpPlanWarning.LoadsAtBoot}
        Dim allWarnings As List(Of McpPlanWarning) = Plan.Changes.SelectMany(Function(change) change.Warnings).ToList()
        Dim result As New List(Of String)
        result.AddRange(allWarnings.Where(Function(warning) seriousCodes.Contains(warning.Code)).Select(Function(warning) GetWarningText(warning, texts)))
        result.AddRange(allWarnings.Where(Function(warning) Not seriousCodes.Contains(warning.Code) AndAlso warning.Code <> McpPlanWarning.FilesToUndo).Select(Function(warning) GetWarningText(warning, texts)))
        Dim itemsToUndo As String() = allWarnings.Where(Function(warning) warning.Code = McpPlanWarning.FilesToUndo).SelectMany(Function(warning) warning.Details).ToArray()
        If itemsToUndo.Length > 0 Then result.Add(texts.Format("Warning." & McpPlanWarning.FilesToUndo, "", String.Join(", ", itemsToUndo)))
        Return result
    End Function

    ''' <summary>
    ''' Gets the text of a warning. Each code has its own in the Mcp.Plan section of the language files (Warning.code)
    ''' </summary>
    Private Shared Function GetWarningText(warning As McpPlanWarning, texts As SectionLocalizer) As String
        If warning.Code = McpPlanWarning.Reverts Then
            Return texts.Format("Warning.reverts", ImageOperations.ImageOperationNames.GetDisplayName(warning.OperationName, warning.OperationNumber), ChangeReportBuilder.FormatTime(warning.Time))
        End If
        Return texts.Format("Warning." & warning.Code, warning.Name, String.Join(", ", warning.Details))
    End Function

    Private Shared Function GetValueText(row As McpPlanRow, value As String, texts As SectionLocalizer) As String
        Select Case row.Setting
            Case McpPlanRow.StartType
                Return GetStartTypeText(value)
            Case McpPlanRow.DelayedStart, McpPlanRow.MinimalSafeBoot, McpPlanRow.NetworkSafeBoot
                Return texts(If(value = "true", "Yes.Item", "No.Item"))
            Case McpPlanRow.Service
                Return texts(If(value = McpPlanRow.Deleted, "Value.deleted", "Value.present"))
            Case McpPlanRow.KeyboardDriver
                Return value
            Case McpPlanRow.Image
                Return texts("Value." & value)
            Case McpPlanRow.DriverExport
                Return If(value = McpPlanRow.Exported, texts("Value.exported"), value)
            Case McpPlanRow.Package
                If value = McpPlanRow.NotChecked Then Return texts("Value.not_checked")
            Case McpPlanRow.Appx, McpPlanRow.Driver
                ' These can also be a version
                If value <> "installed" AndAlso value <> "not_present" Then Return value
        End Select
        ' Features, capabilities and packages. Features are enabled and disabled, while the others are installed or not
        Dim isFeature As Boolean = (row.Setting = McpPlanRow.Feature)
        Select Case value
            Case "installed", "install_pending" : Return texts(If(isFeature, "Value.enabled", "Value.installed"))
            Case "removed" : Return texts(If(isFeature, "Value.files_removed", "Value.not_installed"))
        End Select
        Return texts(If(isFeature, "Value.disabled", "Value.not_installed"))
    End Function

    Private Shared Function GetStartTypeText(startType As String) As String
        Dim startTypeTexts = LocalizationService.ForSection("ServiceManagement.StartTypes")
        Select Case startType
            Case "boot" : Return startTypeTexts("BootLoader.Label")
            Case "system" : Return startTypeTexts("Iosystem.Label")
            Case "automatic" : Return startTypeTexts("Automatic.Label")
            Case "manual" : Return startTypeTexts("Manual.Label")
            Case "disabled" : Return startTypeTexts("Disabled.Label")
        End Select
        Return "?"
    End Function

    Private Sub FlashMainWindow()
        If Owner Is Nothing Then Exit Sub
        Dim info As New NativeMethods.FLASHWINFO()
        info.cbSize = CUInt(Marshal.SizeOf(info))
        info.hwnd = Owner.Handle
        info.dwFlags = NativeMethods.FLASHW_TRAY_TIMERNOFG
        info.uCount = UInteger.MaxValue
        NativeMethods.FlashWindowEx(info)
    End Sub

    Private Sub tmrState_Tick(sender As Object, e As EventArgs) Handles tmrState.Tick
        ' The plan can expire, or be withdrawn by the agent. It is also cancelled when the server stops
        If Not IsDecided AndAlso Not McpPlanStore.IsWaiting(Plan) Then
            CloseDecided()
            Exit Sub
        End If
        If Not IsChecking AndAlso Not IsSameImage() Then
            McpPlanStore.Decide(Plan, McpPlanStates.Outdated, "The user closed or changed the image.")
            CloseDecided()
            Exit Sub
        End If
        btnAccept.Enabled = Not IsChecking AndAlso ShownTime.ElapsedMilliseconds >= AcceptDelayMs
    End Sub

    Private Function IsSameImage() As Boolean
        Dim uiForm As MainForm = TryCast(Owner, MainForm)
        Return uiForm IsNot Nothing AndAlso McpSnapshotProvider.IsStillOpen(uiForm, Plan.Context)
    End Function

    Private Sub CloseDecided()
        IsDecided = True
        tmrState.Stop()
        Close()
    End Sub

    Private Async Sub btnAccept_Click(sender As Object, e As EventArgs) Handles btnAccept.Click
        If IsChecking OrElse ShownTime.ElapsedMilliseconds < AcceptDelayMs Then Exit Sub
        Dim texts = LocalizationService.ForSection("Mcp.Plan")
        Dim uiForm As MainForm = TryCast(Owner, MainForm)
        If uiForm Is Nothing Then Exit Sub
        If Plan.NeedsExportFolder Then
            Using folderDialog As New FolderBrowserDialog() With {.Description = texts("ExportFolder.Message")}
                Dim isChosen As Boolean = (folderDialog.ShowDialog(Me) = System.Windows.Forms.DialogResult.OK)
                ' The plan may have expired or been withdrawn in the meantime
                If Not isChosen OrElse IsDecided Then Exit Sub
                Plan.SetExportFolder(folderDialog.SelectedPath)
            End Using
        End If
        IsChecking = True
        btnAccept.Enabled = False
        btnReject.Enabled = False
        btnExport.Enabled = False
        lblStatus.Text = texts("Checking.Label")
        UseWaitCursor = True
        Dim problem As String = Nothing
        Dim isOutdated As Boolean = False
        Try
            ' Things may have changed since the plan was made
            McpSnapshotProvider.GetPlanContext(uiForm, Plan.Requests)
            Dim isUpToDate As Boolean = Await Task.Run(Function() Plan.IsUpToDate(New McpSnapshotProvider().ReadPlanData(Plan.Requests, Plan.Context)))
            If IsDisposed Then Exit Sub
            isOutdated = Not isUpToDate OrElse Not Plan.Context.IsSameAs(McpSnapshotProvider.GetPlanContext(uiForm, Plan.Requests))
        Catch ex As McpException
            DynaLog.LogMessage("The plan can't run now: " & ex.Code)
            ' These only need waiting. With the rest, the plan can't be done any more
            If ex.Retryable Then problem = texts("Busy.Message") Else isOutdated = True
        Finally
            UseWaitCursor = False
            IsChecking = False
            lblStatus.Text = ""
            btnReject.Enabled = True
            btnExport.Enabled = True
        End Try

        If problem IsNot Nothing Then
            ThemedMessageBox.Show(Me, problem, Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        If isOutdated Then
            McpPlanStore.Decide(Plan, McpPlanStates.Outdated, "The image changed after the plan was made. Nothing was changed.")
            tmrState.Stop()
            ThemedMessageBox.Show(Me, texts("Outdated.Message"), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            CloseDecided()
            Exit Sub
        End If
        ' False when it expired or was withdrawn in the meantime. It must not run then
        Dim canRun As Boolean = McpPlanStore.Decide(Plan, McpPlanStates.Running)
        CloseDecided()
        If canRun Then RaiseEvent PlanAccepted(Me, EventArgs.Empty)
    End Sub

    ''' <summary>
    ''' Saves the plan as a DISMTools preset instead of running it. The agent can't ask for this, as it would choose where to write
    ''' </summary>
    Private Async Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        If IsChecking Then Exit Sub
        Dim texts = LocalizationService.ForSection("Mcp.Plan")
        Dim presetTexts = LocalizationService.ForSection("PresetExport")
        sfdPreset.Filter = presetTexts("Export.DismToolsFilter")
        sfdPreset.FileName = String.Format("Preset_{0}.dtpreset", Date.Now.ToString("yyyyMMdd-HHmmss"))
        IsChecking = True
        btnAccept.Enabled = False
        btnReject.Enabled = False
        btnExport.Enabled = False
        Dim problem As String = Nothing
        Dim isSaved As Boolean = False
        Try
            Dim tasks As List(Of PresetTask) = McpPlanPreset.GetTasks(Plan, ReportingServices.GetImageEntry(Plan.Context.ImageFile, Plan.Context.ImageIndex))
            Dim image As ChangeImageInfo = ChangeImageInfo.FromMapEntry(ReportingServices.GetImageEntry(Plan.Context.ImageFile, Plan.Context.ImageIndex))
            lblStatus.Text = presetTexts("Export.Progress")
            Dim export As DismToolsPresetExport = Await Task.Run(Function() DismToolsPresetWriter.Prepare(tasks, image))
            If IsDisposed OrElse Not ConfirmIssues(export, tasks.Count, presetTexts) Then Exit Sub
            If sfdPreset.ShowDialog(Me) <> System.Windows.Forms.DialogResult.OK OrElse IsDisposed Then Exit Sub
            Await Task.Run(Sub() DismToolsPresetWriter.Save(export, sfdPreset.FileName))
            isSaved = True
        Catch ex As Exception
            DynaLog.LogMessage("Could not save the plan as a preset. Error message: " & ex.Message)
            problem = presetTexts.Format("Export.Failed", ex.Message)
        Finally
            IsChecking = False
            If Not IsDisposed Then
                lblStatus.Text = ""
                btnReject.Enabled = True
                btnExport.Enabled = True
            End If
        End Try
        If IsDisposed Then Exit Sub
        If problem IsNot Nothing Then ThemedMessageBox.Show(Me, problem, Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
        If Not isSaved Then Exit Sub
        McpPlanStore.Decide(Plan, McpPlanStates.Exported, "The user saved it as a preset instead of running it. Nothing was changed.")
        tmrState.Stop()
        ThemedMessageBox.Show(Me, texts.Format("Exported.Message", sfdPreset.FileName), Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
        CloseDecided()
    End Sub

    ''' <summary>
    ''' Tells the user what can't go in the preset as it is in the plan, and asks whether to go on
    ''' </summary>
    Private Function ConfirmIssues(export As DismToolsPresetExport, taskCount As Integer, presetTexts As SectionLocalizer) As Boolean
        If export.Issues.Count = 0 Then Return True
        Dim issues As String = ChangeHistoryViewer.DescribePresetIssues(export.Issues)
        If export.Issues.Where(Function(issue) issue.ExcludesTask).Select(Function(issue) issue.Task).Distinct().Count() >= taskCount Then
            ThemedMessageBox.Show(Me, presetTexts("Issues.NothingExportable") & vbCrLf & vbCrLf & issues, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        Return ThemedMessageBox.Show(Me, presetTexts("Issues.Message") & vbCrLf & vbCrLf & issues & vbCrLf & vbCrLf & presetTexts("Issues.Question"), Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = System.Windows.Forms.DialogResult.Yes
    End Function

    Private Sub btnReject_Click(sender As Object, e As EventArgs) Handles btnReject.Click
        Close()
    End Sub

    Private Sub McpPlanDialog_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If IsDecided OrElse Plan Is Nothing Then Exit Sub
        If IsChecking AndAlso e.CloseReason = CloseReason.UserClosing Then
            e.Cancel = True
            Exit Sub
        End If
        IsDecided = True
        tmrState.Stop()
        McpPlanStore.Decide(Plan, McpPlanStates.Rejected, "The user rejected it. Do not propose it again unless the user asks for it.")
    End Sub

End Class
