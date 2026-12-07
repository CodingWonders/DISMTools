Imports System.Threading
Imports System.Threading.Tasks
Imports Microsoft.Dism
Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' The base class for image operations run by the progress panel
    ''' </summary>
    ''' <remarks>
    ''' To add an image operation, create a class that inherits this base class, override RunOperation, and register it in
    ''' ImageOperationRegistry. Operations never touch forms: they read their options, report progress through the Report
    ''' methods, and run processes through RunProcess. The host (ProgressPanel) attaches everything before running them.
    ''' This code must remain compatible with the VS2012 compiler (VB 11): do not use null propagation, string interpolation,
    ''' NameOf, or read-only auto-properties.
    ''' </remarks>
    Public MustInherit Class ImageOperation

        ''' <summary>
        ''' The options of this operation. Values are stored as objects and are meant to be cast to their real type with GetOption
        ''' </summary>
        Protected Friend OperationOptions As New Dictionary(Of String, Object)

        ''' <summary>
        ''' Runs processes on behalf of this operation. Attached by the host
        ''' </summary>
        Protected Friend ProcessExecutor As ProcessExecutorDelegate = Nothing

        ''' <summary>
        ''' Shows a message box owned by the host. Attached by the host
        ''' </summary>
        Protected Friend MessagePrompter As Func(Of String, MsgBoxStyle, String, MsgBoxResult) = Nothing

        ''' <summary>
        ''' The token that is cancelled when the user requests cancellation. Attached by the host
        ''' </summary>
        Protected Friend Cancellation As CancellationToken = CancellationToken.None

        ''' <summary>
        ''' The command-line arguments that this operation is building
        ''' </summary>
        Protected Friend Overridable Property CommandArgs As String = ""

        ''' <summary>
        ''' The file name of the last DISM log file that this operation generated with GetCurrentDateAndTime
        ''' </summary>
        Protected Friend dateStr As String = "DISMTools-"

        Public Sub New()
            OperationOptions = New Dictionary(Of String, Object)
        End Sub

        ''' <summary>
        ''' Runs the image operation
        ''' </summary>
        ''' <returns>An ImageOperationResult object with the exit code and final status of the operation</returns>
        ''' <remarks>Catch the exceptions you can handle and return ImageOperationResult.Failed. The host also guards against unhandled exceptions.</remarks>
        Public MustOverride Function RunOperation() As ImageOperationResult

        ''' <summary>
        ''' Determines whether this operation can be interrupted while it runs
        ''' </summary>
        ''' <remarks>
        ''' Override this and return False when interrupting the operation halfway through is worse than waiting for it to
        ''' finish (for example, saving or unmounting an image). In that case, Ctrl+C is not sent to DISM, the operation
        ''' finishes, and the remaining steps are cancelled.
        ''' </remarks>
        Public Overridable ReadOnly Property SupportsCancellation As Boolean
            Get
                Return True
            End Get
        End Property

        ''' <summary>
        ''' Determines whether this operation writes the error level to the log itself
        ''' </summary>
        ''' <remarks>
        ''' By default, the host writes the error level after the operation returns. Override this and return True when the
        ''' operation writes it in a different format (see ReportInlineErrorLevel), or when it does not run DISM at all.
        ''' </remarks>
        Public Overridable ReadOnly Property WritesOwnErrorLevel As Boolean
            Get
                Return False
            End Get
        End Property

        ''' <summary>
        ''' The name of this operation, in the language of the program (see ImageOperationNames)
        ''' </summary>
        Public ReadOnly Property DisplayName As String
            Get
                Return ImageOperationNames.GetDisplayName(Me.GetType().Name)
            End Get
        End Property

        ''' <summary>
        ''' What this operation changes, for the change history of a project
        ''' </summary>
        ''' <remarks>
        ''' None by default: the operation is not recorded. Return ServicedImage when the operation changes the image mounted at
        ''' GetChangeMountDirectory (servicing, saving, unmounting...), and MountedImage when it mounts the image described by
        ''' GetChangeImage.
        ''' </remarks>
        Public Overridable ReadOnly Property ChangeTarget As ImageChangeTarget
            Get
                Return ImageChangeTarget.None
            End Get
        End Property

        ''' <summary>
        ''' Gets the mount directory of the image that this operation changes, for the change history
        ''' </summary>
        ''' <returns>The MountDir common option by default</returns>
        Public Overridable Function GetChangeMountDirectory() As String
            Return GetOption(Of String)(CommonOptionKeys.MountDir, "")
        End Function

        ''' <summary>
        ''' Gets the image file and index that this operation mounts, for the change history. Only used when ChangeTarget is MountedImage
        ''' </summary>
        ''' <returns>The image file (key) and index (value). An empty image file by default</returns>
        Public Overridable Function GetChangeImage() As KeyValuePair(Of String, Integer)
            Return New KeyValuePair(Of String, Integer)("", 0)
        End Function

        ''' <summary>
        ''' Gets the options of this operation to write to the change history
        ''' </summary>
        ''' <returns>A copy of the options, without the common options (see CommonOptionKeys)</returns>
        ''' <remarks>Override this to hide or transform sensitive values, such as product keys. Call the base implementation and change its copy</remarks>
        Public Overridable Function GetChangeOptions() As Dictionary(Of String, Object)
            Dim changeOptions As New Dictionary(Of String, Object)
            If OperationOptions Is Nothing Then Return changeOptions
            For Each operationOption As KeyValuePair(Of String, Object) In OperationOptions
                If Not CommonOptionKeys.IsCommonOption(operationOption.Key) Then changeOptions.Add(operationOption.Key, operationOption.Value)
            Next
            Return changeOptions
        End Function

        ''' <summary>
        ''' Gets the value of a common option, for the change history
        ''' </summary>
        ''' <param name="Key">The option key (see CommonOptionKeys)</param>
        Public Function GetCommonOption(Key As String) As Object
            Return GetProperty(Key)
        End Function

        ''' <summary>
        ''' Updates the program after this operation has succeeded: the project, the mounted images, and so on
        ''' </summary>
        ''' <param name="Result">The result of this operation</param>
        ''' <param name="Host">What the operation can do with the program</param>
        ''' <returns>A task that completes when the program has been updated</returns>
        ''' <remarks>
        ''' Called on the UI thread, after all steps have run, for every step that succeeded (or was skipped), in order. It is
        ''' also called for the steps that succeeded in a run that failed or was cancelled, so the project matches what was
        ''' actually done. Does nothing by default.
        ''' </remarks>
        Public Overridable Function OnCompletedAsync(Result As ImageOperationResult, Host As IImageOperationCompletionHost) As Task
            Return CompletedTask()
        End Function

        ''' <summary>
        ''' Explains why this operation failed, when the error code alone does not explain it
        ''' </summary>
        ''' <param name="ErrorCode">The error code of the failure, in hexadecimal</param>
        ''' <param name="Host">What the operation can do with the program</param>
        ''' <returns>The explanation to show in the log, or Nothing to let the progress panel explain the error code</returns>
        ''' <remarks>Called on the UI thread when the run fails because of this operation. Common error codes (image already mounted, read-only image...) are explained by the progress panel before this is called</remarks>
        Public Overridable Function ExplainFailure(ErrorCode As String, Host As IImageOperationCompletionHost) As String
            Return Nothing
        End Function

        ''' <summary>
        ''' Gets a task that has already completed, for completion hooks that do not wait for anything
        ''' </summary>
        Protected Shared Function CompletedTask() As Task
            Return Task.FromResult(0)
        End Function

        ''' <summary>
        ''' Updates the project after an operation that services the image (packages, features, AppX packages, capabilities, drivers)
        ''' </summary>
        ''' <param name="Host">What the operation can do with the program</param>
        ''' <param name="BackgroundAction">The background process action to run next (see IImageOperationCompletionHost.SetBackgroundProcesses), or -1 for none</param>
        ''' <param name="SkipImageInfo">Whether the background processes skip the basic and advanced image information</param>
        ''' <remarks>The project is only saved when neither the active installation nor an offline installation is being serviced</remarks>
        Protected Shared Sub UpdateServicedProject(Host As IImageOperationCompletionHost, BackgroundAction As Integer, SkipImageInfo As Boolean)
            DynaLog.LogMessage("Updating project configuration and saving project...")
            If BackgroundAction >= 0 AndAlso Not Host.RunsAllBackgroundProcesses Then
                If SkipImageInfo Then
                    Host.SetBackgroundProcesses(BackgroundAction, False, False)
                Else
                    Host.SetBackgroundProcessAction(BackgroundAction)
                End If
            End If
            If Not Host.IsOnlineManagement And Not Host.IsOfflineManagement Then Host.SaveProject()
            Host.UpdateProjectProperties(True, False)
        End Sub

        ''' <summary>
        ''' Gets the steps that must run before this operation
        ''' </summary>
        ''' <returns>A list of steps. Empty by default</returns>
        ''' <remarks>
        ''' Work out the steps from the options of this operation only. Only declare steps that are part of what the
        ''' operation is (for example, saving changes to an FFU image takes four steps). Steps that come from an option of the
        ''' caller (such as unmounting the image first) are queued by the caller in the task list instead.
        ''' </remarks>
        Public Overridable Function GetPrerequisiteSteps() As List(Of ImageOperationStep)
            Return New List(Of ImageOperationStep)
        End Function

        ''' <summary>
        ''' Gets the steps that must run after this operation (for example, saving changes)
        ''' </summary>
        ''' <returns>A list of steps. Empty by default</returns>
        ''' <remarks>
        ''' Work out the steps from the options of this operation only. Only declare steps that are part of what the
        ''' operation is (for example, switching indexes is an unmount followed by a mount). Steps that come from an option of
        ''' the caller (such as saving changes afterwards) are queued by the caller in the task list instead, with
        ''' ImageOperationStep.CreateSaveChangesStep.
        ''' </remarks>
        Public Overridable Function GetFollowUpSteps() As List(Of ImageOperationStep)
            Return New List(Of ImageOperationStep)
        End Function

#Region "Options"

        ''' <summary>
        ''' Gets the value of an option without casting it
        ''' </summary>
        ''' <param name="PropertyName">The name of the option</param>
        ''' <returns>The value of the option, or Nothing if it does not exist</returns>
        Protected Function GetProperty(PropertyName As String) As Object
            If OperationOptions Is Nothing OrElse Not OperationOptions.ContainsKey(PropertyName) Then Return Nothing
            Return OperationOptions(PropertyName)
        End Function

        ''' <summary>
        ''' Gets the value of an option, cast to the specified type
        ''' </summary>
        ''' <typeparam name="T">The type to cast the value to</typeparam>
        ''' <param name="Key">The name of the option</param>
        ''' <param name="DefaultValue">The value to return when the option does not exist or is Nothing</param>
        ''' <returns>The value of the option, cast to T</returns>
        ''' <remarks>Values are converted with CType, so numeric conversions (for example, Decimal to Integer) work</remarks>
        Protected Function GetOption(Of T)(Key As String, Optional DefaultValue As T = Nothing) As T
            Dim value As Object = GetProperty(Key)
            If value Is Nothing Then Return DefaultValue
            Return CType(value, T)
        End Function

        ''' <summary>
        ''' Determines whether an option has been specified
        ''' </summary>
        ''' <param name="Key">The name of the option</param>
        Protected Function HasOption(Key As String) As Boolean
            Return OperationOptions IsNot Nothing AndAlso OperationOptions.ContainsKey(Key)
        End Function

#End Region

#Region "Action Reporters"
        ''' <summary>
        ''' Appends text to the log view of the host
        ''' </summary>
        Protected Friend LogActivityReporter As Action(Of String) = Nothing
        ''' <summary>
        ''' Sets the text describing the overall operation
        ''' </summary>
        Protected Friend LogAllTasksReporter As Action(Of String) = Nothing
        ''' <summary>
        ''' Sets the text describing the current task
        ''' </summary>
        Protected Friend LogCurrTaskReporter As Action(Of String) = Nothing
        ''' <summary>
        ''' Reports numeric progress of the current task (value, maximum)
        ''' </summary>
        Protected Friend ProgressReporter As Action(Of Integer, Integer) = Nothing
        ''' <summary>
        ''' Switches the progress of the current task between indeterminate (True) and determinate (False)
        ''' </summary>
        Protected Friend ProgressStyleReporter As Action(Of Boolean) = Nothing
#End Region

        ''' <summary>
        ''' Appends text to the log view of the host
        ''' </summary>
        ''' <param name="LogMessage">The text to append. Add line breaks yourself</param>
        Public Sub ReportLogActivity(LogMessage As String)
            ' null propagation is not used here to enable backcompat with vs2012
            If LogActivityReporter IsNot Nothing Then LogActivityReporter.Invoke(LogMessage)
        End Sub

        ''' <summary>
        ''' Sets the text describing the overall operation
        ''' </summary>
        ''' <param name="AllTasksMessage">The text to show</param>
        Public Sub ReportLogAllTasks(AllTasksMessage As String)
            If LogAllTasksReporter IsNot Nothing Then LogAllTasksReporter.Invoke(AllTasksMessage)
        End Sub

        ''' <summary>
        ''' Sets the text describing the current task
        ''' </summary>
        ''' <param name="CurrTaskMessage">The text to show</param>
        Public Sub ReportLogCurrTask(CurrTaskMessage As String)
            If LogCurrTaskReporter IsNot Nothing Then LogCurrTaskReporter.Invoke(CurrTaskMessage)
        End Sub

        ''' <summary>
        ''' The scale used to report progress to the host. Progress is always reported as a value out of this maximum, so the bar does not change scale while an operation runs
        ''' </summary>
        Public Const ProgressScale As Integer = 1000

        ''' <summary>
        ''' Reports numeric progress of the current task
        ''' </summary>
        ''' <param name="Value">The current value</param>
        ''' <param name="Maximum">The maximum value</param>
        ''' <remarks>
        ''' Use this for operations made of fixed stages (for example, 3 of 6 folders created). For operations that process
        ''' items with DISM, use ReportItemStarted instead, so the progress of DISM fills the part of the bar of each item
        ''' </remarks>
        Public Sub ReportProgress(Value As Integer, Maximum As Integer)
            If Maximum < 1 Then Exit Sub
            ItemNumber = 0
            ItemCount = 0
            ReportFraction(Math.Max(0, Math.Min(Value, Maximum)) / CDbl(Maximum))
        End Sub

        ''' <summary>
        ''' Reports that the operation starts processing an item
        ''' </summary>
        ''' <param name="ItemNumber">The number of the item, starting at 1</param>
        ''' <param name="ItemCount">The number of items</param>
        ''' <remarks>
        ''' The bar is moved to the start of the item (the items before it are done). The progress that DISM then reports
        ''' while it processes the item fills the part of the bar that belongs to the item (see ReportProcessProgress), so the
        ''' bar moves forward smoothly from one item to the next
        ''' </remarks>
        Public Sub ReportItemStarted(ItemNumber As Integer, ItemCount As Integer)
            ' A new item starts: the details gathered from now on belong to it
            PendingItemStarted = DateTimeOffset.Now
            PendingItemDetails = New List(Of KeyValuePair(Of String, Object))
            If ItemCount < 1 Then Exit Sub
            Me.ItemNumber = Math.Max(1, Math.Min(ItemNumber, ItemCount))
            Me.ItemCount = ItemCount
            ProcessProgressFloor = 0
            ReportFraction((Me.ItemNumber - 1) / CDbl(ItemCount))
        End Sub

        ''' <summary>
        ''' The item being processed, as last reported with ReportItemStarted. 0 when no item is being processed
        ''' </summary>
        Private ItemNumber As Integer = 0

        ''' <summary>
        ''' The number of items, as last reported with ReportItemStarted. 0 when no item is being processed
        ''' </summary>
        Private ItemCount As Integer = 0

        ''' <summary>
        ''' Whether the process that is running has reported progress yet
        ''' </summary>
        Private ProcessProgressStarted As Boolean

        ''' <summary>
        ''' The highest progress (0 to 1) reported by the process that is running, or by the item being processed
        ''' </summary>
        Private ProcessProgressFloor As Double

        ''' <summary>
        ''' Reports the progress of the process or DISM API call that is running, as a percentage
        ''' </summary>
        ''' <param name="Percentage">The percentage, from 0 to 100</param>
        ''' <remarks>
        ''' RunProcess and CreateDismProgressCallback call this for you, with the progress bar of DISM. While an item is being
        ''' processed (see ReportItemStarted), the percentage fills the part of the bar that belongs to that item; otherwise,
        ''' it fills the whole bar. The progress never goes backwards within a process or an item, even when DISM starts a new
        ''' progress bar. The first time a process reports progress, the bar stops being indeterminate
        ''' </remarks>
        Public Sub ReportProcessProgress(Percentage As Double)
            If Not ProcessProgressStarted Then
                ProcessProgressStarted = True
                ReportIndeterminate(False)
            End If
            Dim processFraction As Double = Math.Max(0, Math.Min(100, Percentage)) / 100
            If processFraction < ProcessProgressFloor Then processFraction = ProcessProgressFloor
            ProcessProgressFloor = processFraction
            If ItemCount > 0 Then
                ReportFraction(((ItemNumber - 1) + processFraction) / ItemCount)
            Else
                ReportFraction(processFraction)
            End If
        End Sub

        ''' <summary>
        ''' Sends progress to the host, as a value out of ProgressScale
        ''' </summary>
        ''' <param name="Fraction">The progress, from 0 to 1</param>
        Private Sub ReportFraction(Fraction As Double)
            If ProgressReporter IsNot Nothing Then ProgressReporter.Invoke(CInt(Math.Round(Math.Max(0, Math.Min(1, Fraction)) * ProgressScale)), ProgressScale)
        End Sub

        ''' <summary>
        ''' Switches the progress of the current task between indeterminate and determinate
        ''' </summary>
        ''' <param name="Indeterminate">True to show a marquee, False to show blocks</param>
        Public Sub ReportIndeterminate(Indeterminate As Boolean)
            If ProgressStyleReporter IsNot Nothing Then ProgressStyleReporter.Invoke(Indeterminate)
        End Sub

#Region "Localization"

        ''' <summary>
        ''' Gets a localized string of the log view (section Progress.LogText)
        ''' </summary>
        ''' <param name="ItemKey">The key of the string</param>
        Protected Function LogText(ItemKey As String) As String
            Return LocalizationService.ForSection("Progress.LogText")(ItemKey)
        End Function

        ''' <summary>
        ''' Gets a localized string from a section of the language files
        ''' </summary>
        ''' <param name="SectionName">The section of the string</param>
        ''' <param name="ItemKey">The key of the string</param>
        Protected Function UiText(SectionName As String, ItemKey As String) As String
            Return LocalizationService.ForSection(SectionName)(ItemKey)
        End Function

        ''' <summary>
        ''' Gets a localized string from a section of the language files, formatted with the specified arguments
        ''' </summary>
        ''' <param name="SectionName">The section of the string</param>
        ''' <param name="ItemKey">The key of the string</param>
        ''' <param name="Args">The arguments to format the string with</param>
        Protected Function UiTextFormat(SectionName As String, ItemKey As String, ParamArray Args As Object()) As String
            Return LocalizationService.ForSection(SectionName).Format(ItemKey, Args)
        End Function

#End Region

#Region "Cancellation"

        ''' <summary>
        ''' Determines whether the user has requested cancellation and this operation supports it
        ''' </summary>
        ''' <remarks>This is always False for operations whose SupportsCancellation property is False. Those operations always run to the end</remarks>
        Public ReadOnly Property IsCancellationRequested As Boolean
            Get
                Return ProcessCancellation.IsCancellationRequested
            End Get
        End Property

        ''' <summary>
        ''' Throws an OperationCanceledException if the user has requested cancellation and this operation supports it
        ''' </summary>
        ''' <remarks>Call this at safe points, such as before processing each item. The host turns the exception into a cancelled result. It does nothing for operations whose SupportsCancellation property is False</remarks>
        Protected Sub ThrowIfCancelled()
            ProcessCancellation.ThrowIfCancellationRequested()
        End Sub

        ''' <summary>
        ''' The token to give to processes and DISM API calls. It never gets cancelled for operations that do not support cancellation
        ''' </summary>
        Protected ReadOnly Property ProcessCancellation As CancellationToken
            Get
                If SupportsCancellation Then Return Cancellation
                Return CancellationToken.None
            End Get
        End Property

#End Region

#Region "Utilities"

        ''' <summary>
        ''' Sets the name of the log file using the current date and time
        ''' </summary>
        ''' <param name="CurrentDate">The date to add. It is always "Now"</param>
        ''' <returns>This function returns a file name that can be used in log files, file-system friendly on both Unix and Windows</returns>
        ''' <remarks></remarks>
        Function GetCurrentDateAndTime(CurrentDate As Date) As String
            DynaLog.LogMessage("Getting a suitable name for log files with current date...")
            DynaLog.LogMessage("Current date: " & CurrentDate.ToString())
            dateStr = "DISMTools-" & CurrentDate.ToString()
            ' Make sure the file with the name is file-system friendly
            If dateStr.Contains("/") Or dateStr.Contains(":") Then
                dateStr = dateStr.Replace("/", "-").Trim().Replace(":", "-").Trim()
            End If
            dateStr &= ".log"
            Return dateStr
        End Function

        ''' <summary>
        ''' Formats an exit code the same way ProgressPanel does (hexadecimal, without prefix)
        ''' </summary>
        ''' <param name="ExitCode">The exit code to format</param>
        ''' <returns>The exit code in hexadecimal</returns>
        ''' <remarks>Codes of 8 digits or more are shown with a "0x" prefix in the log, which is added by the localized text</remarks>
        Public Shared Function FormatErrorCode(ExitCode As Integer) As String
            Return Hex(ExitCode)
        End Function

        ''' <summary>
        ''' Formats the error code of an item for ImageOperationResult.ItemErrorCodes: hexadecimal, with a "0x" prefix when it has 8 digits or more
        ''' </summary>
        ''' <param name="ExitCode">The exit code or HRESULT to format</param>
        Public Shared Function FormatItemErrorCode(ExitCode As Integer) As String
            Dim hexCode As String = Hex(ExitCode)
            If hexCode.Length >= 8 Then Return "0x" & hexCode
            Return hexCode
        End Function

        ''' <summary>
        ''' Records the exit code of an item processed by DISM: writes "Getting error level..." and the error level (hexadecimal) to the log, and updates the result
        ''' </summary>
        ''' <param name="ExitCode">The exit code of DISM for the item</param>
        ''' <param name="Result">The result of the operation. Its ItemErrorCodes, SuccessfulItems and FailedItems are updated</param>
        ''' <param name="LastFailureCode">Updated with the exit code when the item failed</param>
        ''' <returns>False when the item failed because the user cancelled the operation; the result is then marked as cancelled and the operation must stop</returns>
        ''' <param name="ItemName">The name or path of the item, for the change history (see ImageOperationResult.ItemResults). Nothing to not record it</param>
        ''' <remarks>This is the per-item format of the feature and capability operations</remarks>
        Protected Function RecordItemExitCode(ExitCode As Integer, Result As ImageOperationResult, ByRef LastFailureCode As Integer, Optional ItemName As String = Nothing) As Boolean
            Dim errorText As String = Hex(ExitCode)
            ReportLogActivity(CrLf & LogText("Getting.Error.Level"))
            If errorText.Length >= 8 Then
                ReportLogActivity(LogText("Error.Level.0x.2") & errorText)
            Else
                ReportLogActivity(LogText("Error.Level.2") & errorText)
            End If
            Result.ItemErrorCodes.Add(FormatItemErrorCode(ExitCode))
            If ItemName IsNot Nothing Then RecordItemResult(Result, ItemName, ExitCode)
            If ExitCode = 0 Then
                Result.SuccessfulItems += 1
                Return True
            End If
            Result.FailedItems += 1
            LastFailureCode = ExitCode
            If IsCancellationRequested Then
                Result.Status = ImageOperationStatus.Cancelled
                Result.ExitCode = ExitCode
                Return False
            End If
            Return True
        End Function

        ''' <summary>
        ''' Records the name, status and exit code of an item in ImageOperationResult.ItemResults, for the change history. Writes nothing to the log and does not update the counters
        ''' </summary>
        ''' <param name="Result">The result of the operation</param>
        ''' <param name="ItemName">The name or path of the item: the property used to run the task for it</param>
        ''' <param name="ExitCode">The exit code of the item</param>
        ''' <param name="Status">The status of the item. When not given, it is worked out from the exit code: succeeded when it is 0, cancelled when it is not and the user requested cancellation, failed otherwise</param>
        Protected Sub RecordItemResult(Result As ImageOperationResult, ItemName As String, ExitCode As Integer, Optional Status As Nullable(Of ImageOperationStatus) = Nothing)
            If Result Is Nothing Then Exit Sub
            Dim itemStatus As ImageOperationStatus
            If Status.HasValue Then
                itemStatus = Status.Value
            ElseIf ExitCode = 0 Then
                itemStatus = ImageOperationStatus.Succeeded
            ElseIf IsCancellationRequested Then
                itemStatus = ImageOperationStatus.Cancelled
            Else
                itemStatus = ImageOperationStatus.Failed
            End If
            Dim itemResult As New ImageOperationItemResult(ItemName, ExitCode, itemStatus)
            ' The item takes the details gathered since it started (see ReportItemStarted and AddItemDetail)
            itemResult.Started = PendingItemStarted
            itemResult.Ended = DateTimeOffset.Now
            itemResult.Details = PendingItemDetails
            PendingItemStarted = DateTimeOffset.MinValue
            PendingItemDetails = New List(Of KeyValuePair(Of String, Object))
            Result.ItemResults.Add(itemResult)
        End Sub

        ''' <summary>
        ''' When the item being processed started, as reported by ReportItemStarted
        ''' </summary>
        Private PendingItemStarted As DateTimeOffset = DateTimeOffset.MinValue

        ''' <summary>
        ''' The details of the item being processed, given to the item when it is recorded
        ''' </summary>
        Private PendingItemDetails As New List(Of KeyValuePair(Of String, Object))

        ''' <summary>
        ''' Adds information about the item being processed, for the change history (for example, the description of a package)
        ''' </summary>
        ''' <param name="Key">A language-neutral key, such as PackageName. Its label is in the [ChangeReport.ItemDetails] section of the language files</param>
        ''' <param name="Value">The value. Keep it as it is (a string, a Boolean, a DISM enumeration, a list...); it is converted when it is recorded and translated when it is shown</param>
        ''' <remarks>
        ''' Call this between ReportItemStarted and the call that records the item (RecordItemExitCode with an item name, or
        ''' RecordItemResult). Values that are Nothing or empty strings are not added. Adding a key again replaces its value
        ''' </remarks>
        Protected Sub AddItemDetail(Key As String, Value As Object)
            If String.IsNullOrEmpty(Key) OrElse Value Is Nothing Then Exit Sub
            If TypeOf Value Is String AndAlso String.IsNullOrWhiteSpace(DirectCast(Value, String)) Then Exit Sub
            For idx As Integer = 0 To PendingItemDetails.Count - 1
                If String.Equals(PendingItemDetails(idx).Key, Key, StringComparison.OrdinalIgnoreCase) Then
                    PendingItemDetails(idx) = New KeyValuePair(Of String, Object)(Key, Value)
                    Exit Sub
                End If
            Next
            PendingItemDetails.Add(New KeyValuePair(Of String, Object)(Key, Value))
        End Sub

        ''' <summary>
        ''' Finishes the result of an operation that processes items: writes the error code of every item to the log, and sets the final status
        ''' </summary>
        ''' <param name="Result">The result of the operation</param>
        ''' <param name="LastFailureCode">The exit code of the last item that failed, or 0</param>
        ''' <param name="SummaryKey">The key (section Progress.LogText) of the text shown before the list of error codes</param>
        ''' <param name="ItemKey">The key (section Progress.LogText) of the text shown before each item number</param>
        ''' <param name="RestartKey">The key (section Progress.LogText) of the text shown when an item requires a restart (BC2). Empty to show nothing</param>
        ''' <returns>The result. Like the legacy code, it succeeds when at least one item succeeded</returns>
        Protected Function FinishItemResult(Result As ImageOperationResult, LastFailureCode As Integer, SummaryKey As String, ItemKey As String, RestartKey As String) As ImageOperationResult
            ReportProgress(1, 1)
            ReportLogActivity(CrLf & LogText(SummaryKey) & CrLf)
            For idx As Integer = 0 To Result.ItemErrorCodes.Count - 1
                ReportLogActivity(CrLf & LogText(ItemKey) & (idx + 1) & ": " & Result.ItemErrorCodes(idx))
            Next
            If Not String.IsNullOrEmpty(RestartKey) AndAlso Result.ItemErrorCodes.Contains("BC2") Then
                DynaLog.LogMessage("A system restart is needed to fully apply some items.")
                ReportLogActivity(CrLf & LogText(RestartKey))
            End If
            If Result.SuccessfulItems > 0 Then
                Result.Status = ImageOperationStatus.Succeeded
                Result.ExitCode = 0
            Else
                Result.Status = ImageOperationStatus.Failed
                Result.ExitCode = If(LastFailureCode <> 0, LastFailureCode, -1)
            End If
            Return Result
        End Function

        ''' <summary>
        ''' Copies the contents of a directory, and any subdirectories within the directory, to a given destination
        ''' </summary>
        ''' <param name="SourceDirectory">The directory to copy</param>
        ''' <param name="DestinationDirectory">The destination of the copied files. It is created if it does not exist</param>
        ''' <returns>Whether the copy succeeded</returns>
        Protected Shared Function CopyDirectoryRecursive(SourceDirectory As String, DestinationDirectory As String) As Boolean
            If Not IO.Directory.Exists(SourceDirectory) Then Return False
            Try
                If Not IO.Directory.Exists(DestinationDirectory) Then IO.Directory.CreateDirectory(DestinationDirectory)
                For Each dirInSource As String In IO.Directory.GetDirectories(SourceDirectory, "*", IO.SearchOption.AllDirectories)
                    Dim relativePath As String = dirInSource.Substring(SourceDirectory.Length).TrimStart(IO.Path.DirectorySeparatorChar, IO.Path.AltDirectorySeparatorChar)
                    Dim destinationPath As String = IO.Path.Combine(DestinationDirectory, relativePath)
                    If Not IO.Directory.Exists(destinationPath) Then IO.Directory.CreateDirectory(destinationPath)
                Next
                For Each fileToCopy As String In IO.Directory.GetFiles(SourceDirectory, "*", IO.SearchOption.AllDirectories)
                    Dim relativePath As String = fileToCopy.Substring(SourceDirectory.Length).TrimStart(IO.Path.DirectorySeparatorChar, IO.Path.AltDirectorySeparatorChar)
                    IO.File.Copy(fileToCopy, IO.Path.Combine(DestinationDirectory, relativePath), True)
                Next
            Catch ex As Exception
                DynaLog.LogMessage("Could not copy " & Quote & SourceDirectory & Quote & ". Error message: " & ex.Message)
                Return False
            End Try
            Return True
        End Function

        ''' <summary>
        ''' Writes the error level in the short format used by some operations ("Getting error level..." followed by the error level in the same line)
        ''' </summary>
        ''' <param name="ExitCode">The exit code to write</param>
        ''' <param name="IncludeHeader">Whether to write "Getting error level..." before the error level</param>
        ''' <remarks>Codes that have less than 8 hexadecimal digits are written in decimal, like the legacy code. Operations that use this must return True in WritesOwnErrorLevel</remarks>
        Protected Sub ReportInlineErrorLevel(ExitCode As Integer, Optional IncludeHeader As Boolean = True)
            Dim errorText As String
            If Hex(ExitCode).Length < 8 Then
                errorText = CStr(ExitCode)
            Else
                errorText = Hex(ExitCode)
            End If
            If IncludeHeader Then ReportLogActivity(CrLf & LogText("Getting.Error.Level"))
            If errorText.Length >= 8 Then
                ReportLogActivity(LogText("Error.Level.0x.2") & errorText)
            Else
                ReportLogActivity(LogText("Error.Level.2") & errorText)
            End If
        End Sub

        ''' <summary>
        ''' Writes the error level in the standard format, the same one the host writes after an operation returns
        ''' </summary>
        ''' <param name="ExitCode">The exit code to write</param>
        ''' <remarks>Use this for intermediate DISM runs inside an operation. The host still writes the error level of the final result unless WritesOwnErrorLevel is True</remarks>
        Protected Sub ReportErrorLevel(ExitCode As Integer)
            Dim errorText As String = FormatErrorCode(ExitCode)
            If errorText.Length >= 8 Then
                ReportLogActivity(CrLf & CrLf & LogText("Error.Level.0x") & errorText)
            Else
                ReportLogActivity(CrLf & CrLf & LogText("Error.Level") & errorText)
            End If
        End Sub

        ''' <summary>
        ''' Gets the version information of the DISM executable (common option DismVersionChecker)
        ''' </summary>
        ''' <returns>The version information, or Nothing if it has not been given</returns>
        Protected Function GetDismVersion() As FileVersionInfo
            Return GetOption(Of FileVersionInfo)(CommonOptionKeys.DismVersionChecker)
        End Function

        ''' <summary>
        ''' Determines whether the DISM executable is the Windows 7 version (6.1), which does not support many actions
        ''' </summary>
        ''' <param name="DismVersion">The version information of the DISM executable</param>
        Protected Shared Function IsWindows7Dism(DismVersion As FileVersionInfo) As Boolean
            Return DismVersion IsNot Nothing AndAlso DismVersion.ProductMajorPart = 6 AndAlso DismVersion.ProductMinorPart = 1
        End Function

        ''' <summary>
        ''' Creates a failed result for an action that the DISM executable does not support
        ''' </summary>
        ''' <param name="ActionName">The name of the action, for logging</param>
        Protected Function NotSupportedResult(ActionName As String) As ImageOperationResult
            Dim dismVersion As FileVersionInfo = GetDismVersion()
            Dim versionText As String = "unknown"
            If dismVersion IsNot Nothing Then versionText = dismVersion.ProductVersion
            DynaLog.LogMessage("The action " & Quote & ActionName & Quote & " is not supported by this version of DISM (" & versionText & ").")
            Return ImageOperationResult.Failed(New NotSupportedException("The action " & Quote & ActionName & Quote & " is not supported by this version of DISM (" & versionText & ")."))
        End Function

        ''' <summary>
        ''' Initializes the DISM API with the log level and log file configured in the settings (common options LogLevel, AutoLogs and LogPath)
        ''' </summary>
        ''' <remarks>Call DismApi.Shutdown when you are done. RunDismApi does not use this, because it opens a session on the image</remarks>
        Protected Sub InitializeDismApiWithLogging()
            Dim logLevel As DismLogLevel
            Select Case GetOption(Of Integer)(CommonOptionKeys.LogLevel, 3)
                Case 1
                    logLevel = DismLogLevel.LogErrors
                Case 2
                    logLevel = DismLogLevel.LogErrorsWarnings
                Case Else
                    logLevel = DismLogLevel.LogErrorsWarningsInfo
            End Select
            Dim logFile As String
            If GetOption(Of Boolean)(CommonOptionKeys.AutoLogs, True) Then
                logFile = Application.StartupPath & "\logs\" & GetCurrentDateAndTime(Now)
            Else
                logFile = GetOption(Of String)(CommonOptionKeys.LogPath, "")
            End If
            DynaLog.LogMessage("Initializing API...")
            DismApi.Initialize(logLevel, logFile)
        End Sub

        ''' <summary>
        ''' Shuts down the DISM API, ignoring any errors
        ''' </summary>
        Protected Shared Sub ShutdownDismApi()
            Try
                DynaLog.LogMessage("Shutting down API...")
                DismApi.Shutdown()
            Catch ex As Exception
                ' Nothing to do
            End Try
        End Sub

        ''' <summary>
        ''' Runs the specified process and returns an exit code
        ''' </summary>
        ''' <param name="FilePath">The path of the file to run</param>
        ''' <param name="CommandArguments">The command-line arguments to pass to the file to run</param>
        ''' <param name="WorkingDirectory">The directory the file is in. This is optional and can be set to fix issues with the file to open</param>
        ''' <param name="DoNotRedirect">Determines whether to redirect output to console text area</param>
        ''' <returns>The exit code of the process, or -1 if no host has been attached</returns>
        ''' <remarks>
        ''' When the user requests cancellation, the host asks the process to stop with Ctrl+C (only when SupportsCancellation
        ''' is True) and waits for it to exit. When the output is redirected, the progress bar that DISM writes is shown in the
        ''' progress bar of the host (see ReportProcessProgress)
        ''' </remarks>
        Public Function RunProcess(FilePath As String, CommandArguments As String, Optional WorkingDirectory As String = "", Optional DoNotRedirect As Boolean = False) As Integer
            If GetOption(Of Boolean)(CommonOptionKeys.QuietOperations) AndAlso IsDismProgram(FilePath) Then
                ' Global options must come before the servicing command
                DynaLog.LogMessage("Image operations run quietly. Passing /quiet to DISM...")
                CommandArguments = "/quiet " & CommandArguments
            End If
            If ProcessExecutor IsNot Nothing Then
                ProcessProgressStarted = False
                ProcessProgressFloor = 0
                Return ProcessExecutor(FilePath, CommandArguments, WorkingDirectory, DoNotRedirect, ProcessCancellation, AddressOf ReportProcessProgress)
            End If
            Return -1
        End Function

        ''' <summary>
        ''' Determines whether a file is the DISM executable used by the operations (common option DismProgram)
        ''' </summary>
        ''' <param name="FilePath">The path of the file</param>
        Protected Function IsDismProgram(FilePath As String) As Boolean
            Dim dismProgram As String = GetOption(Of String)(CommonOptionKeys.DismProgram, "")
            If String.IsNullOrEmpty(FilePath) OrElse String.IsNullOrEmpty(dismProgram) Then Return False
            Try
                Return String.Equals(IO.Path.GetFullPath(FilePath), IO.Path.GetFullPath(dismProgram), StringComparison.OrdinalIgnoreCase)
            Catch ex As Exception
                Return String.Equals(FilePath, dismProgram, StringComparison.OrdinalIgnoreCase)
            End Try
        End Function

        ''' <summary>
        ''' The switch that keeps DISM from restarting the computer, to add to servicing commands that may need a restart: " /norestart", or an empty string
        ''' </summary>
        ''' <remarks>
        ''' It is always " /norestart", except when image operations run quietly and the user has not asked to never restart
        ''' (common options QuietOperations and NoRestart): then DISM may restart the computer by itself, as the settings
        ''' explain. Without /quiet, DISM would ask whether to restart, and nobody could answer
        ''' </remarks>
        Protected ReadOnly Property RestartSwitch As String
            Get
                If GetOption(Of Boolean)(CommonOptionKeys.QuietOperations) AndAlso Not GetOption(Of Boolean)(CommonOptionKeys.NoRestart) Then Return ""
                Return " /norestart"
            End Get
        End Property

        ''' <summary>
        ''' Shows a message box owned by the host
        ''' </summary>
        ''' <param name="Prompt">The message to show</param>
        ''' <param name="Buttons">The buttons and icon of the message box</param>
        ''' <param name="Title">The title of the message box</param>
        ''' <returns>The button the user clicked, or 0 if no host has been attached</returns>
        Protected Function ShowMessage(Prompt As String, Optional Buttons As MsgBoxStyle = MsgBoxStyle.OkOnly, Optional Title As String = Nothing) As MsgBoxResult
            If MessagePrompter Is Nothing Then Return 0
            Return MessagePrompter.Invoke(Prompt, Buttons, Title)
        End Function

        ''' <summary>
        ''' Opens a DISM API session on the image being serviced
        ''' </summary>
        ''' <returns>An online session when servicing the active installation, an offline session on the MountString option otherwise</returns>
        ''' <remarks>The DISM API must have been initialized. RunDismApi takes care of that</remarks>
        Protected Function OpenDismSession() As DismSession
            If GetOption(Of Boolean)(CommonOptionKeys.OnlineMgmt) Then Return DismApi.OpenOnlineSession()
            Return DismApi.OpenOfflineSession(GetOption(Of String)(CommonOptionKeys.MountString, ""))
        End Function

        ''' <summary>
        ''' Initializes the DISM API, opens a session on the image being serviced, runs the specified function, and shuts down the API
        ''' </summary>
        ''' <typeparam name="T">The type of the value returned by the function</typeparam>
        ''' <param name="Action">The function to run with the session</param>
        ''' <returns>The value returned by the function</returns>
        ''' <remarks>Exceptions thrown by the DISM API are not caught here. Pass CreateDismProgressCallback() to long-running API calls so they report progress and can be cancelled</remarks>
        Protected Function RunDismApi(Of T)(Action As Func(Of DismSession, T)) As T
            DynaLog.LogMessage("Initializing API...")
            DismApi.Initialize(DismLogLevel.LogErrors)
            Try
                Using session As DismSession = OpenDismSession()
                    Return Action.Invoke(session)
                End Using
            Finally
                Try
                    DynaLog.LogMessage("Shutting down API...")
                    DismApi.Shutdown()
                Catch ex As Exception
                    ' Nothing to do
                End Try
            End Try
        End Function

        ''' <summary>
        ''' Creates a DISM API progress callback that reports progress to the host and cancels the API call when the user requests cancellation
        ''' </summary>
        ''' <param name="OnProgress">An optional action to run with each progress report</param>
        ''' <returns>A callback to pass to DISM API functions</returns>
        ''' <remarks>The API call is only cancelled when SupportsCancellation is True</remarks>
        Protected Function CreateDismProgressCallback(Optional OnProgress As Action(Of DismProgress) = Nothing) As DismProgressCallback
            Return Sub(progress As DismProgress)
                       If SupportsCancellation AndAlso Cancellation.IsCancellationRequested Then progress.Cancel = True
                       If progress.Total > 0 Then ReportProcessProgress(Math.Min(progress.Current, progress.Total) * 100.0 / progress.Total)
                       If OnProgress IsNot Nothing Then OnProgress.Invoke(progress)
                   End Sub
        End Function

#End Region

    End Class

End Namespace
