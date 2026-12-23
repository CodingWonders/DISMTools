Option Strict On

Imports System.Globalization
Imports DISMTools.Elements.Contemporaneus.ImageOperations
Imports DISMTools.Utilities.ReportingUtilities

Namespace Utilities.Mcp

    ''' <summary>
    ''' The states of a plan. They are part of the MCP format and are never translated
    ''' </summary>
    Public NotInheritable Class McpPlanStates

        ''' <summary>
        ''' The user has not decided yet
        ''' </summary>
        Public Const Waiting As String = "waiting"
        Public Const Running As String = "running"
        ''' <summary>
        ''' It has run. Each change has its own result
        ''' </summary>
        Public Const Finished As String = "finished"
        Public Const Rejected As String = "rejected"
        Public Const Cancelled As String = "cancelled"
        Public Const Expired As String = "expired"
        ''' <summary>
        ''' What it was based on has changed
        ''' </summary>
        Public Const Outdated As String = "outdated"
        ''' <summary>
        ''' The user saved it as a preset instead of running it
        ''' </summary>
        Public Const Exported As String = "exported"

        Private Sub New()
        End Sub

    End Class

    ''' <summary>
    ''' The image that a plan changes, as it was when the plan was made
    ''' </summary>
    Public Class McpPlanContext

        Public Property ProjectPath As String

        ''' <summary>
        ''' The file of the image. Empty when the project has no image, as when one is going to be mounted
        ''' </summary>
        Public Property ImageFile As String

        Public Property ImageIndex As Integer

        Public Property MountDir As String

        ''' <summary>
        ''' Determines whether two contexts are of the same project and mounted image
        ''' </summary>
        Public Function IsSameAs(Other As McpPlanContext) As Boolean
            Return Other IsNot Nothing AndAlso ImageIndex = Other.ImageIndex AndAlso
                String.Equals(ProjectPath, Other.ProjectPath, StringComparison.OrdinalIgnoreCase) AndAlso
                String.Equals(ImageFile, Other.ImageFile, StringComparison.OrdinalIgnoreCase) AndAlso
                String.Equals(MountDir, Other.MountDir, StringComparison.OrdinalIgnoreCase)
        End Function

    End Class

    ''' <summary>
    ''' Something of the image that a plan changes
    ''' </summary>
    Public Class McpPlanRow

        ' What changes. They are part of the MCP format and are never translated
        Public Const StartType As String = "start_type"
        Public Const DelayedStart As String = "delayed_start"
        Public Const MinimalSafeBoot As String = "minimal_safe_boot"
        Public Const NetworkSafeBoot As String = "network_safe_boot"
        Public Const Service As String = "service"
        Public Const Feature As String = "feature"
        Public Const Capability As String = "capability"
        Public Const Package As String = "package"
        Public Const Appx As String = "appx_package"
        Public Const Driver As String = "driver"
        Public Const DriverExport As String = "driver_export"
        Public Const Image As String = "image"
        Public Const KeyboardDriver As String = "keyboard_layered_driver"

        ' The values of Service. The other ones use the names of McpEnumNames, or true and false
        Public Const Present As String = "present"
        Public Const Deleted As String = "deleted"

        ''' <summary>
        ''' The current value of the packages to add, as DISM only checks it when it adds them
        ''' </summary>
        Public Const NotChecked As String = "not_checked"
        Public Const Exported As String = "exported"

        ' The values of Image
        Public Const Mounted As String = "mounted"
        Public Const MountedReadOnly As String = "mounted_read_only"
        Public Const NotMounted As String = "not_mounted"
        Public Const Saved As String = "saved"
        Public Const UnmountedSaved As String = "unmounted_saved"
        Public Const UnmountedDiscarded As String = "unmounted_discarded"

        ''' <summary>
        ''' The name of the item in the image, or the full path of the file to add
        ''' </summary>
        Public Property Name As String

        ''' <summary>
        ''' Whether Name is the path of a file
        ''' </summary>
        Public Property IsFile As Boolean

        Public Property DisplayName As String

        Public Property Setting As String

        ''' <summary>
        ''' The value when the plan was made
        ''' </summary>
        Public Property Current As String

        Public Property Proposed As String

        ''' <summary>
        ''' The step that makes the change
        ''' </summary>
        Public Property RunStep As ImageOperationStep

        ''' <summary>
        ''' The result (see McpEnumNames.OperationStatuses). Nothing until the plan finishes, or when the change was not made
        ''' </summary>
        Public Property Status As String

        Public Property ErrorCode As String

    End Class

    ''' <summary>
    ''' Something that the user should know before accepting a plan
    ''' </summary>
    Public Class McpPlanWarning

        ' They are part of the MCP format and are never translated
        Public Const LoadsAtBoot As String = "loads_at_boot"
        Public Const DriverDisabled As String = "driver_disabled"
        Public Const HasDependents As String = "has_dependents"
        Public Const ServiceDeleted As String = "service_deleted"
        Public Const RestoredFrom As String = "restored_from"
        Public Const SourceNeeded As String = "source_needed"
        Public Const FilesRemoved As String = "files_removed"
        Public Const IncludesParents As String = "includes_parents"
        Public Const FilesToUndo As String = "files_to_undo"
        Public Const NoLicense As String = "no_license"
        Public Const OtherFiles As String = "other_files"
        Public Const UnsignedDriver As String = "unsigned_driver"
        Public Const BootCritical As String = "boot_critical"
        Public Const ImageSaved As String = "image_saved"
        Public Const ChangesDiscarded As String = "changes_discarded"
        Public Const ReadOnlyFile As String = "read_only_file"
        Public Const Reverts As String = "reverts"
        Public Const NotReverted As String = "not_reverted"

        Public Property Code As String

        ''' <summary>
        ''' The item it is about, or the identifier of the change, in those about reverted changes
        ''' </summary>
        Public Property Name As String

        ''' <summary>
        ''' The services that depend on the item, the backup, or the items that stay as they are
        ''' </summary>
        Public Property Details As String()

        ''' <summary>
        ''' The class name of the operation that made the reverted change
        ''' </summary>
        Public Property OperationName As String

        Public Property OperationNumber As Integer

        ''' <summary>
        ''' When the reverted change was made
        ''' </summary>
        Public Property Time As DateTimeOffset

    End Class

    ''' <summary>
    ''' A change of a plan, compared with the image
    ''' </summary>
    Public Class McpPlannedChange

        ''' <summary>
        ''' The kind of change (see McpChangeTypes)
        ''' </summary>
        Public Property Type As String

        ''' <summary>
        ''' The folder with the files that it uses. Nothing if there is none
        ''' </summary>
        Public Property Source As String

        Public ReadOnly Rows As New List(Of McpPlanRow)

        Public ReadOnly Warnings As New List(Of McpPlanWarning)

        ''' <summary>
        ''' The changes to services. Those of the whole plan are made together, so there is only one backup
        ''' </summary>
        Public ReadOnly ServiceSettings As New List(Of ServiceSettingChange)

        ''' <summary>
        ''' The other steps that make the change
        ''' </summary>
        Public ReadOnly Steps As New List(Of ImageOperationStep)

        Public Function AddWarning(Code As String, Name As String, ParamArray Details As String()) As McpPlanWarning
            Dim warning As New McpPlanWarning() With {.Code = Code, .Name = Name, .Details = Details}
            Warnings.Add(warning)
            Return warning
        End Function

        ''' <summary>
        ''' Gets everything that the user sees of the change, to compare it with another one
        ''' </summary>
        Public Function GetSignature() As String
            Return String.Join(vbLf, {Type, Source}.
                               Concat(Rows.Select(Function(row) String.Join(vbTab, row.Name, row.DisplayName, row.Setting, row.Current, row.Proposed))).
                               Concat(Warnings.Select(Function(warning) String.Join(vbTab, {warning.Code, warning.Name}.Concat(warning.Details)))))
        End Function

    End Class

    ''' <summary>
    ''' Changes that an MCP client proposes and the user has to accept
    ''' </summary>
    ''' <remarks>Its contents never change. Its state is only changed by McpPlanStore</remarks>
    Public Class McpPlan

        ''' <summary>
        ''' How long the user has to decide, in minutes
        ''' </summary>
        Public Const LifetimeMinutes As Integer = 15

        Private ReadOnly _id As String = Guid.NewGuid().ToString("N")
        Private ReadOnly _created As DateTimeOffset = DateTimeOffset.Now
        Private ReadOnly _context As McpPlanContext
        Private ReadOnly _reason As String
        Private ReadOnly _requests As List(Of McpChangeRequest)
        Private ReadOnly _changes As List(Of McpPlannedChange)
        Private _steps As List(Of ImageOperationStep)

        Public Sub New(Context As McpPlanContext, Reason As String, Requests As List(Of McpChangeRequest), Changes As List(Of McpPlannedChange))
            _context = Context
            _reason = Reason
            _requests = Requests
            _changes = Changes
            _steps = CreateSteps()
            State = McpPlanStates.Waiting
        End Sub

        Public ReadOnly Property Id As String
            Get
                Return _id
            End Get
        End Property

        Public ReadOnly Property Created As DateTimeOffset
            Get
                Return _created
            End Get
        End Property

        Public ReadOnly Property Expires As DateTimeOffset
            Get
                Return _created.AddMinutes(LifetimeMinutes)
            End Get
        End Property

        Public ReadOnly Property Context As McpPlanContext
            Get
                Return _context
            End Get
        End Property

        ''' <summary>
        ''' Why the client proposes the changes, in its own words
        ''' </summary>
        Public ReadOnly Property Reason As String
            Get
                Return _reason
            End Get
        End Property

        Public ReadOnly Property Changes As List(Of McpPlannedChange)
            Get
                Return _changes
            End Get
        End Property

        ''' <summary>
        ''' What the client asked for
        ''' </summary>
        Public ReadOnly Property Requests As List(Of McpChangeRequest)
            Get
                Return _requests
            End Get
        End Property

        ''' <summary>
        ''' The steps that make the changes, in order
        ''' </summary>
        Public ReadOnly Property Steps As List(Of ImageOperationStep)
            Get
                Return _steps
            End Get
        End Property

        ''' <summary>
        ''' Whether the plan changes services, so DISMTools makes a backup of them
        ''' </summary>
        Public ReadOnly Property ChangesServices As Boolean
            Get
                Return _steps.Any(Function(planStep) planStep.OperationNumber = 980)
            End Get
        End Property

        ''' <summary>
        ''' Whether the image is saved at the end
        ''' </summary>
        Public ReadOnly Property SavesImage As Boolean
            Get
                Return _requests.Any(Function(request) request.SavesImage)
            End Get
        End Property

        ''' <summary>
        ''' Whether it mounts an image
        ''' </summary>
        Public ReadOnly Property MountsImage As Boolean
            Get
                Return _requests.Any(Function(request) request.Type = McpChangeTypes.MountImage)
            End Get
        End Property

        ''' <summary>
        ''' Whether the user has to choose where drivers are exported. Clients can't, as DISMTools can write to folders that they can't
        ''' </summary>
        Public ReadOnly Property NeedsExportFolder As Boolean
            Get
                Return _steps.Any(Function(planStep) planStep.OperationNumber = 77)
            End Get
        End Property

        Public Sub SetExportFolder(Folder As String)
            For Each planStep As ImageOperationStep In _steps.Where(Function(otherStep) otherStep.OperationNumber = 77)
                planStep.OptionOverrides(ExportDriversIO.OptionTarget) = Folder
            Next
        End Sub

        ''' <summary>
        ''' Determines whether the same requests give the same plan
        ''' </summary>
        ''' <param name="Data">The information of the image as it is now</param>
        Public Function IsUpToDate(Data As McpPlanData) As Boolean
            If _requests.Any(Function(request) request.OpenFiles IsNot Nothing AndAlso request.OpenFiles.HasNewFiles()) Then Return False
            Return _changes.Select(Function(change) change.GetSignature()).SequenceEqual(McpPlanBuilder.Build(_requests, Data).Select(Function(change) change.GetSignature()))
        End Function

        Private Function CreateSteps() As List(Of ImageOperationStep)
            Dim planSteps As New List(Of ImageOperationStep)
            Dim serviceChanges As List(Of McpPlannedChange) = _changes.Where(Function(change) change.ServiceSettings.Count > 0).ToList()
            If serviceChanges.Count > 0 Then
                Dim serviceStep As New ImageOperationStep(980, New Dictionary(Of String, Object) From {
                    {SetServiceSettingsIO.OptionServices, serviceChanges.SelectMany(Function(change) change.ServiceSettings).ToList()},
                    {SetServiceSettingsIO.OptionRequireBackup, True}
                })
                planSteps.Add(serviceStep)
                For Each row As McpPlanRow In serviceChanges.SelectMany(Function(change) change.Rows)
                    row.RunStep = serviceStep
                Next
            End If
            For Each change As McpPlannedChange In _changes
                planSteps.AddRange(change.Steps)
                ' Changes with several steps have already set the step of each row
                For Each row As McpPlanRow In change.Rows.Where(Function(otherRow) otherRow.RunStep Is Nothing)
                    row.RunStep = change.Steps(0)
                Next
            Next
            Dim savesImage As Boolean = Me.SavesImage
            For Each planStep As ImageOperationStep In planSteps
                planStep.ProposedByAgent = True
                If savesImage Then
                    ' The user has accepted all the changes, so an image with only some of them must not be saved
                    planStep.ContinueOnFailure = False
                    planStep.StopOnItemFailure = True
                End If
                ' The progress panel can remember the directory of another image
                planStep.OptionOverrides(CommonOptionKeys.MountDir) = _context.MountDir
            Next
            Return planSteps
        End Function

        ''' <summary>
        ''' The state of the plan (see McpPlanStates)
        ''' </summary>
        Public Property State As String

        ''' <summary>
        ''' More information about the state, for the client. Nothing if there is none
        ''' </summary>
        Public Property Message As String

    End Class

    ''' <summary>
    ''' Keeps the plans of this window. Only one can be waiting or running. All members are thread-safe
    ''' </summary>
    Public NotInheritable Class McpPlanStore

        ''' <summary>
        ''' How many plans are remembered, so clients can ask about them later
        ''' </summary>
        Private Const MaxPlans As Integer = 20

        Private Shared ReadOnly SyncRoot As New Object()
        Private Shared ReadOnly Plans As New List(Of McpPlan)

        Private Sub New()
        End Sub

        ''' <summary>
        ''' Whether a plan is waiting or running
        ''' </summary>
        Public Shared Function HasActivePlan() As Boolean
            SyncLock SyncRoot
                ExpireOldPlans()
                Return Plans.Any(Function(plan) plan.State = McpPlanStates.Waiting OrElse plan.State = McpPlanStates.Running)
            End SyncLock
        End Function

        ''' <summary>
        ''' Whether the user has a plan to decide about
        ''' </summary>
        Public Shared Function HasWaitingPlan() As Boolean
            SyncLock SyncRoot
                ExpireOldPlans()
                Return Plans.Any(Function(plan) plan.State = McpPlanStates.Waiting)
            End SyncLock
        End Function

        ''' <summary>
        ''' Whether the user can still decide about a plan
        ''' </summary>
        Public Shared Function IsWaiting(Plan As McpPlan) As Boolean
            SyncLock SyncRoot
                ExpireOldPlans()
                Return Plan.State = McpPlanStates.Waiting
            End SyncLock
        End Function

        ''' <summary>
        ''' Adds a plan
        ''' </summary>
        ''' <returns>False when there is another one waiting or running</returns>
        Public Shared Function TryAdd(NewPlan As McpPlan) As Boolean
            SyncLock SyncRoot
                If HasActivePlan() Then Return False
                Plans.Add(NewPlan)
                If Plans.Count > MaxPlans Then Plans.RemoveAt(0)
                Return True
            End SyncLock
        End Function

        ''' <summary>
        ''' Gets a plan as clients see it
        ''' </summary>
        ''' <remarks>Throws an McpException with plan_not_found when it does not exist</remarks>
        Public Shared Function Describe(PlanId As String) As McpPlanInfo
            SyncLock SyncRoot
                ExpireOldPlans()
                Return CreateInfo(Find(PlanId))
            End SyncLock
        End Function

        ''' <summary>
        ''' Withdraws a plan, if the user has not decided yet
        ''' </summary>
        Public Shared Function Withdraw(PlanId As String) As McpPlanInfo
            SyncLock SyncRoot
                ExpireOldPlans()
                Dim plan As McpPlan = Find(PlanId)
                If plan.State = McpPlanStates.Waiting Then SetState(plan, McpPlanStates.Cancelled, "The agent withdrew it.")
                Return CreateInfo(plan)
            End SyncLock
        End Function

        ''' <summary>
        ''' Changes the state of a plan that is waiting
        ''' </summary>
        ''' <returns>False when it was no longer waiting. In that case, it must not run</returns>
        Public Shared Function Decide(Plan As McpPlan, State As String, Optional Message As String = Nothing) As Boolean
            SyncLock SyncRoot
                ExpireOldPlans()
                If Plan.State <> McpPlanStates.Waiting Then Return False
                SetState(Plan, State, Message)
                Return True
            End SyncLock
        End Function

        ''' <summary>
        ''' Cancels the plan that is waiting, if any
        ''' </summary>
        Public Shared Sub CancelWaiting(Message As String)
            SyncLock SyncRoot
                For Each plan As McpPlan In Plans.Where(Function(waitingPlan) waitingPlan.State = McpPlanStates.Waiting)
                    SetState(plan, McpPlanStates.Cancelled, Message)
                Next
            End SyncLock
        End Sub

        ''' <summary>
        ''' Saves the results of a plan that has run
        ''' </summary>
        ''' <param name="Results">The results of its steps. Nothing when it did not run</param>
        Public Shared Sub Complete(Plan As McpPlan, Results As PipelineResult)
            SyncLock SyncRoot
                Dim rows As List(Of McpPlanRow) = Plan.Changes.SelectMany(Function(change) change.Rows).ToList()
                If Results IsNot Nothing Then
                    For Each row As McpPlanRow In rows
                        Dim position As Integer = Results.Steps.IndexOf(row.RunStep)
                        If position >= 0 AndAlso position < Results.Results.Count Then SetResult(row, Results.Results(position))
                    Next
                End If
                Dim message As String = Nothing
                If rows.All(Function(row) row.Status Is Nothing) Then message = "Nothing was changed. The changes could not be saved, or the user cancelled the operation."
                SetState(Plan, McpPlanStates.Finished, message)
            End SyncLock
        End Sub

        Private Shared Sub SetResult(Row As McpPlanRow, StepResult As ImageOperationResult)
            Dim item As ImageOperationItemResult = StepResult.ItemResults.LastOrDefault(Function(itemResult) String.Equals(itemResult.Name, Row.Name, StringComparison.OrdinalIgnoreCase))
            If item IsNot Nothing Then
                Row.Status = McpEnumNames.GetOperationStatus(item.Status)
                Row.ErrorCode = ChangeRecordBuilder.FormatErrorCode(item.ExitCode)
            ElseIf Row.Setting = McpPlanRow.KeyboardDriver OrElse Row.Setting = McpPlanRow.DriverExport OrElse Row.Setting = McpPlanRow.Image Then
                ' It is not about an item, so the result is the one of the step
                Row.Status = McpEnumNames.GetOperationStatus(StepResult.Status)
                Row.ErrorCode = ChangeRecordBuilder.FormatErrorCode(StepResult.ExitCode)
            End If
        End Sub

        Private Shared Sub SetState(Plan As McpPlan, State As String, Message As String)
            DynaLog.LogMessage("MCP plan " & Plan.Id & ": " & State)
            Plan.State = State
            Plan.Message = Message
            ' DISM can't mount an image to change it while its file is open here
            If State <> McpPlanStates.Waiting AndAlso (State <> McpPlanStates.Running OrElse Plan.MountsImage) Then McpChangeRequest.CloseFiles(Plan.Requests)
        End Sub

        Private Shared Sub ExpireOldPlans()
            For Each plan As McpPlan In Plans.Where(Function(waitingPlan) waitingPlan.State = McpPlanStates.Waiting AndAlso DateTimeOffset.Now >= waitingPlan.Expires)
                SetState(plan, McpPlanStates.Expired, "The user did not answer in " & McpPlan.LifetimeMinutes & " minutes.")
            Next
        End Sub

        Private Shared Function Find(PlanId As String) As McpPlan
            Dim plan As McpPlan = Plans.FirstOrDefault(Function(knownPlan) String.Equals(knownPlan.Id, PlanId, StringComparison.OrdinalIgnoreCase))
            If plan Is Nothing Then Throw New McpException(McpErrorCodes.PlanNotFound, "This window does not have that plan.")
            Return plan
        End Function

        Private Shared Function CreateInfo(Plan As McpPlan) As McpPlanInfo
            Return New McpPlanInfo() With {
                .PlanId = Plan.Id,
                .State = Plan.State,
                .Message = Plan.Message,
                .Created = GetTimeText(Plan.Created),
                .Expires = If(Plan.State = McpPlanStates.Waiting, GetTimeText(Plan.Expires), Nothing),
                .ImageFile = If(String.IsNullOrEmpty(Plan.Context.ImageFile), Nothing, Plan.Context.ImageFile),
                .ImageIndex = Plan.Context.ImageIndex,
                .Changes = Plan.Changes.Select(Function(change) CreateChangeInfo(change, Plan.State)).ToList()
            }
        End Function

        Private Shared Function CreateChangeInfo(Change As McpPlannedChange, PlanState As String) As McpPlannedChangeInfo
            Return New McpPlannedChangeInfo() With {
                .Type = Change.Type,
                .Source = Change.Source,
                .Items = Change.Rows.Select(Function(row) New McpPlannedItemInfo() With {
                                                .Name = row.Name,
                                                .DisplayName = row.DisplayName,
                                                .Setting = row.Setting,
                                                .Current = row.Current,
                                                .Proposed = row.Proposed,
                                                .Status = If(row.Status Is Nothing AndAlso PlanState = McpPlanStates.Finished, "not_run", row.Status),
                                                .ErrorCode = row.ErrorCode
                                            }).ToList(),
                .Warnings = Change.Warnings.Select(Function(warning) New McpPlanWarningInfo() With {
                                                       .Code = warning.Code,
                                                       .Name = warning.Name,
                                                       .Details = warning.Details.ToList()
                                                   }).ToList()
            }
        End Function

        Private Shared Function GetTimeText(Time As DateTimeOffset) As String
            Return Time.ToString("yyyy-MM-ddTHH:mm:sszzz", CultureInfo.InvariantCulture)
        End Function

    End Class

End Namespace
