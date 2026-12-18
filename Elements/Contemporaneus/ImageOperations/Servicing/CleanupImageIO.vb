Imports System.IO
Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Cleans up or repairs the image being serviced (/cleanup-image) (operation 32)
    ''' </summary>
    ''' <remarks>
    ''' Uses the common options DismProgram, BaseArgs, TargetImage and OnlineMgmt. Reverting pending servicing actions cannot
    ''' be cancelled; the other tasks can.
    ''' </remarks>
    Public Class CleanupImageIO
        Inherits ImageOperation

        ''' <summary>
        ''' This operation changes the image mounted at its mount directory, so it is recorded in the change history of the project
        ''' </summary>
        Public Overrides ReadOnly Property ChangeTarget As ImageChangeTarget
            Get
                Return ImageChangeTarget.ServicedImage
            End Get
        End Property

        ''' <summary>
        ''' The cleanup task (Integer). See the Task constants
        ''' </summary>
        Public Const OptionCleanupTask As String = "CleanupTask"
        ''' <summary>
        ''' Whether to hide Service Packs from the Installed Updates list, when cleaning up Service Pack backup files (Boolean)
        ''' </summary>
        Public Const OptionHideServicePacks As String = "HideServicePacks"
        ''' <summary>
        ''' Whether to reset the superseded component base, when cleaning up the component store (Boolean)
        ''' </summary>
        Public Const OptionResetBase As String = "ResetBase"
        ''' <summary>
        ''' Whether to defer long-running operations, when resetting the component base (Boolean)
        ''' </summary>
        Public Const OptionDeferOperations As String = "DeferOperations"
        ''' <summary>
        ''' Whether to use a different source, when repairing the component store (Boolean)
        ''' </summary>
        Public Const OptionUseRepairSource As String = "UseRepairSource"
        ''' <summary>
        ''' The source to use when repairing the component store (String)
        ''' </summary>
        Public Const OptionRepairSource As String = "RepairSource"
        ''' <summary>
        ''' Whether to limit access to Windows Update when repairing the active installation (Boolean)
        ''' </summary>
        Public Const OptionLimitWindowsUpdateAccess As String = "LimitWindowsUpdateAccess"

        ''' <summary>
        ''' Reverts pending servicing actions (/revertpendingactions)
        ''' </summary>
        Public Const TaskRevertPendingActions As Integer = 0
        ''' <summary>
        ''' Cleans up Service Pack backup files (/spsuperseded)
        ''' </summary>
        Public Const TaskServicePackCleanup As Integer = 1
        ''' <summary>
        ''' Cleans up the component store (/startcomponentcleanup)
        ''' </summary>
        Public Const TaskComponentCleanup As Integer = 2
        ''' <summary>
        ''' Analyzes the component store (/analyzecomponentstore)
        ''' </summary>
        Public Const TaskAnalyzeComponentStore As Integer = 3
        ''' <summary>
        ''' Checks the health of the component store (/checkhealth)
        ''' </summary>
        Public Const TaskCheckHealth As Integer = 4
        ''' <summary>
        ''' Scans the health of the component store (/scanhealth)
        ''' </summary>
        Public Const TaskScanHealth As Integer = 5
        ''' <summary>
        ''' Repairs the component store (/restorehealth)
        ''' </summary>
        Public Const TaskRestoreHealth As Integer = 6

        Public Overrides ReadOnly Property SupportsCancellation As Boolean
            Get
                ' Interrupting the reversal of pending actions could leave the image in an inconsistent state
                Return GetOption(Of Integer)(OptionCleanupTask, TaskCheckHealth) <> TaskRevertPendingActions
            End Get
        End Property

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim cleanupTask As Integer = GetOption(Of Integer)(OptionCleanupTask, TaskCheckHealth)
            Dim hideServicePacks As Boolean = GetOption(Of Boolean)(OptionHideServicePacks)
            Dim resetBase As Boolean = GetOption(Of Boolean)(OptionResetBase)
            Dim deferOperations As Boolean = GetOption(Of Boolean)(OptionDeferOperations)
            Dim useRepairSource As Boolean = GetOption(Of Boolean)(OptionUseRepairSource)
            Dim repairSource As String = GetOption(Of String)(OptionRepairSource, "")
            Dim limitWindowsUpdateAccess As Boolean = GetOption(Of Boolean)(OptionLimitWindowsUpdateAccess)
            Dim onlineMgmt As Boolean = GetOption(Of Boolean)(CommonOptionKeys.OnlineMgmt)

            DynaLog.LogMessage("Preparing to clean up the image...")
            DynaLog.LogMessage("Cleanup task: " & cleanupTask)
            ReportLogAllTasks(UiText("Progress.CleanupImage", "Cleaning.Up.Image.Button"))
            CommandArgs = GetOption(Of String)(CommonOptionKeys.BaseArgs, "") &
                          If(onlineMgmt, " /online", " /image=" & GetOption(Of String)(CommonOptionKeys.TargetImage, "")) &
                          " /cleanup-image"
            Select Case cleanupTask
                Case TaskRevertPendingActions
                    DynaLog.LogMessage("Reverting pending servicing actions to a last known good state...")
                    ReportLogCurrTask(UiText("Progress.CleanupImage", "RevertPending.Button"))
                    ReportLogActivity(CrLf & LogText("Reverting.Pending.Servicing.Actions"))
                    CommandArgs &= " /revertpendingactions"
                Case TaskServicePackCleanup
                    DynaLog.LogMessage("Cleaning up Service Pack backup files...")
                    DynaLog.LogMessage("- Hide Service Packs from Installed Updates list? " & If(hideServicePacks, "Yes", "No"))
                    ReportLogCurrTask(UiText("Progress.CleanupImage", "Cleaning.Up.ServicePack.Item"))
                    ReportLogActivity(CrLf & LogText("Cleaning.Up.Service.Pack.Backup.Files") & CrLf &
                                      LogText("Options") & CrLf &
                                      LogText("Hide.Service.Packs.From.The.Installed.Updates.List") & If(hideServicePacks, LogText("Yes"), LogText("No")))
                    CommandArgs &= " /spsuperseded" & If(hideServicePacks, " /hidesp", "")
                Case TaskComponentCleanup
                    DynaLog.LogMessage("Cleaning up component store...")
                    DynaLog.LogMessage("- Reset superseded component base? " & If(resetBase, "Yes", "No"))
                    DynaLog.LogMessage("- Defer long operations? " & If(deferOperations, "Yes", "No"))
                    ReportLogCurrTask(UiText("Progress.CleanupImage", "Cleaning.Up.Component.Item"))
                    ReportLogActivity(CrLf & LogText("Cleaning.Up.The.Component.Store") & CrLf &
                                      LogText("Options") & CrLf &
                                      LogText("Perform.Superseded.Component.Base.Reset") & If(resetBase, LogText("Yes"), LogText("No")) & CrLf &
                                      LogText("Defer.Long.Running.Operations") & If(deferOperations, LogText("Yes"), LogText("No")))
                    CommandArgs &= " /startcomponentcleanup" & If(resetBase, " /resetbase", "") & If(resetBase And deferOperations, " /defer", "")
                Case TaskAnalyzeComponentStore
                    DynaLog.LogMessage("Analyzing component store...")
                    ReportLogCurrTask(UiText("Progress.CleanupImage", "Analyzing.Component.Item"))
                    ReportLogActivity(CrLf & LogText("Analyzing.The.Component.Store"))
                    CommandArgs &= " /analyzecomponentstore"
                Case TaskCheckHealth
                    DynaLog.LogMessage("Checking component store health...")
                    ReportLogCurrTask(UiText("Progress.CleanupImage", "Checking.Comp.Store.Item"))
                    ReportLogActivity(CrLf & LogText("Checking.The.Component.Store.Health"))
                    CommandArgs &= " /checkhealth"
                Case TaskScanHealth
                    DynaLog.LogMessage("Scanning component store...")
                    ReportLogCurrTask(UiText("Progress.CleanupImage", "Scanning.Component.Item"))
                    ReportLogActivity(CrLf & LogText("Scanning.The.Component.Store"))
                    CommandArgs &= " /scanhealth"
                Case TaskRestoreHealth
                    DynaLog.LogMessage("Repairing component store...")
                    DynaLog.LogMessage("- Source: " & Quote & repairSource & Quote)
                    DynaLog.LogMessage("- Limit Windows Update access (only for active installations)? " & If(limitWindowsUpdateAccess, "Yes", "No"))
                    DynaLog.LogMessage("Boot mode of host system: " & SystemInformation.BootMode)
                    ReportLogCurrTask(UiText("Progress.CleanupImage", "Repairing.Component.Item"))
                    ReportLogActivity(CrLf & LogText("Repairing.The.Component.Store") & CrLf &
                                      LogText("Options") & CrLf &
                                      LogText("Use.Different.Source") & If(useRepairSource, LogText("Yes.2") & Quote & repairSource & Quote & ")", LogText("No")) & CrLf &
                                      LogText("Limit.Windows.Update.Access") & If(limitWindowsUpdateAccess And onlineMgmt, LogText("Yes"), If(limitWindowsUpdateAccess And Not onlineMgmt, LogText("No.This.Is.Not.An.Online.Installation"), LogText("No"))) &
                                      If(Not limitWindowsUpdateAccess And onlineMgmt And SystemInformation.BootMode = BootMode.FailSafe, LogText("The.System.Is.In.Safe.Mode"), ""))
                    CommandArgs &= " /restorehealth"
                    ' Like image captures, repairs fail if the source is the root of a volume and is quoted
                    If useRepairSource AndAlso repairSource <> "" AndAlso Directory.Exists(repairSource) Then
                        Dim sourceIsRooted As Boolean = Path.GetPathRoot(repairSource) = repairSource
                        CommandArgs &= " /source=" & If(sourceIsRooted, repairSource, Quote & repairSource & Quote)
                    End If
                    If limitWindowsUpdateAccess And onlineMgmt Then CommandArgs &= " /limitaccess"
            End Select
            ReportIndeterminate(True)
            Dim exitCode As Integer = RunProcess(GetOption(Of String)(CommonOptionKeys.DismProgram, ""), CommandArgs)
            ReportIndeterminate(False)
            ReportLogCurrTask(UiText("Progress.CleanupImage", "Gathering.Error.Level.Item"))
            ReportLogActivity(CrLf & LogText("Gathering.Error.Level"))
            Return ImageOperationResult.FromExitCode(exitCode, IsCancellationRequested)
        End Function

    End Class

End Namespace
