# Elements.Contemporaneus.ImageOperations.ImageOperation

Namespace: `Elements.Contemporaneus.ImageOperations`

Source: [Core\ImageOperation.vb](../Core/ImageOperation.vb)

Summary: The base class for image operations run by the progress panel.

Remarks: To add an image operation, create a class that inherits this base class, override `RunOperation`, and register it in `ImageOperationRegistry`. Operations never touch forms: they read their options, report progress through the `Report` methods, and run processes through `RunProcess`. The host (`ProgressPanel`) attaches everything before running them. This code must remain compatible with the VS2012 compiler (VB 11).

## Constructors

This class is `MustInherit` (abstract in VB).

- `New()`
  - Summary: Creates an operation with an empty set of options.

## Methods

- `RunOperation`
  - Summary: Runs the image operation.
  - Returns: An `ImageOperationResult` object with the exit code and final status of the operation.
  - Remarks: `MustOverride`. Catch the exceptions you can handle and return `ImageOperationResult.Failed`. The host also guards against unhandled exceptions.

- `OnCompletedAsync`
  - Summary: Updates the program after this operation has succeeded: the project, the mounted images, and so on.
  - Parameters:
    - `Result` (ImageOperationResult): The result of this operation.
    - `Host` (IImageOperationCompletionHost): What the operation can do with the program.
  - Returns: A `Task` that completes when the program has been updated.
  - Remarks: `Overridable`. Called on the UI thread, after all steps have run, for every step that succeeded (or was skipped), in order, also in runs that failed or were cancelled. Does nothing by default.

- `ExplainFailure`
  - Summary: Explains why this operation failed, when the error code alone does not explain it.
  - Parameters:
    - `ErrorCode` (String): The error code of the failure, in hexadecimal.
    - `Host` (IImageOperationCompletionHost): What the operation can do with the program.
  - Returns: The explanation to show in the log, or `Nothing` to let the progress panel explain the error code.
  - Remarks: `Overridable`. Called on the UI thread when the run fails because of this operation. Common error codes are explained by the progress panel first.

- `CompletedTask` (Shared)
  - Summary: Gets a task that has already completed, for completion hooks that do not wait for anything.

- `UpdateServicedProject` (Shared)
  - Summary: Updates the project after an operation that services the image (packages, features, AppX packages, capabilities, drivers).
  - Parameters:
    - `Host` (IImageOperationCompletionHost): What the operation can do with the program.
    - `BackgroundAction` (Integer): The background process action to run next, or -1 for none.
    - `SkipImageInfo` (Boolean): Whether the background processes skip the basic and advanced image information.
  - Remarks: The project is only saved when neither the active installation nor an offline installation is being serviced.

- `GetPrerequisiteSteps`
  - Summary: Gets the steps that must run before this operation.
  - Returns: A `List(Of ImageOperationStep)`. Empty by default.
  - Remarks: `Overridable`. Work out the steps from the options of this operation only. Only declare steps that are part of what the operation is (for example, saving changes to an FFU image takes four steps). Steps that come from an option of the caller (such as unmounting the image first) are queued by the caller in the task list instead.

- `GetFollowUpSteps`
  - Summary: Gets the steps that must run after this operation (for example, saving changes).
  - Returns: A `List(Of ImageOperationStep)`. Empty by default.
  - Remarks: `Overridable`. Same rules as `GetPrerequisiteSteps` (for example, switching indexes is an unmount followed by a mount). Saving changes afterwards is queued by the caller with `ImageOperationStep.CreateSaveChangesStep`.

- `GetProperty`
  - Summary: Gets the value of an option without casting it.
  - Parameters:
    - `PropertyName` (String): The name of the option.
  - Returns: The value of the option, or `Nothing` if it does not exist.

- `GetOption(Of T)`
  - Summary: Gets the value of an option, cast to the specified type.
  - Parameters:
    - `Key` (String): The name of the option.
    - `DefaultValue` (T, optional): The value to return when the option does not exist or is `Nothing`.
  - Returns: The value of the option, cast to `T`.
  - Remarks: Values are converted with `CType`, so numeric conversions (for example, `Decimal` to `Integer`) work.

- `HasOption`
  - Summary: Determines whether an option has been specified.
  - Parameters:
    - `Key` (String): The name of the option.

- `ReportLogActivity`
  - Summary: Appends text to the log view of the host.
  - Parameters:
    - `LogMessage` (String): The text to append. Add line breaks yourself.

- `ReportLogAllTasks`
  - Summary: Sets the text describing the overall operation.
  - Parameters:
    - `AllTasksMessage` (String): The text to show.

- `ReportLogCurrTask`
  - Summary: Sets the text describing the current task.
  - Parameters:
    - `CurrTaskMessage` (String): The text to show.

- `ReportProgress`
  - Summary: Reports numeric progress of the current task.
  - Parameters:
    - `Value` (Integer): The current value.
    - `Maximum` (Integer): The maximum value.
  - Remarks: Use this for operations made of fixed stages (for example, 3 of 6 folders created). For operations that process items with DISM, use `ReportItemStarted` instead.

- `ReportItemStarted`
  - Summary: Reports that the operation starts processing an item.
  - Parameters:
    - `ItemNumber` (Integer): The number of the item, starting at 1.
    - `ItemCount` (Integer): The number of items.
  - Remarks: The bar is moved to the start of the item (the items before it are done). The progress that DISM then reports while it processes the item fills the part of the bar that belongs to the item, so the bar moves forward smoothly from one item to the next.

- `ReportProcessProgress`
  - Summary: Reports the progress of the process or DISM API call that is running, as a percentage.
  - Parameters:
    - `Percentage` (Double): The percentage, from 0 to 100.
  - Remarks: `RunProcess` and `CreateDismProgressCallback` call this for you, with the progress bar of DISM. While an item is being processed (see `ReportItemStarted`), the percentage fills the part of the bar that belongs to that item; otherwise, it fills the whole bar. When DISM goes back (for example, when it starts a new progress bar after reaching 100%), the bar goes back with it, but never below the start of the item being processed. The first time a process reports progress, the bar stops being indeterminate.

- `ReportIndeterminate`
  - Summary: Switches the progress of the current task between indeterminate and determinate.
  - Parameters:
    - `Indeterminate` (Boolean): True to show a marquee, False to show blocks.

- `LogText`
  - Summary: Gets a localized string of the log view (section `Progress.LogText`).
  - Parameters:
    - `ItemKey` (String): The key of the string.

- `UiText`
  - Summary: Gets a localized string from a section of the language files.
  - Parameters:
    - `SectionName` (String): The section of the string.
    - `ItemKey` (String): The key of the string.

- `UiTextFormat`
  - Summary: Gets a localized string from a section of the language files, formatted with the specified arguments.
  - Parameters:
    - `SectionName` (String): The section of the string.
    - `ItemKey` (String): The key of the string.
    - `Args` (Object(), ParamArray): The arguments to format the string with.

- `ThrowIfCancelled`
  - Summary: Throws an `OperationCanceledException` if the user has requested cancellation and this operation supports it.
  - Remarks: Call this at safe points, such as before processing each item. The host turns the exception into a cancelled result. It does nothing for operations whose `SupportsCancellation` property is False.

- `GetCurrentDateAndTime`
  - Summary: Sets the name of the log file using the current date and time.
  - Parameters:
    - `CurrentDate` (Date): The date to add. It is always `Now`.
  - Returns: A file name that can be used in log files, file-system friendly on both Unix and Windows. It is also stored in `dateStr`.

- `FormatItemErrorCode` (Shared)
  - Summary: Formats the error code of an item for `ImageOperationResult.ItemErrorCodes`: hexadecimal, with a "0x" prefix when it has 8 digits or more.
  - Parameters:
    - `ExitCode` (Integer): The exit code or HRESULT to format.

- `RecordItemExitCode`
  - Summary: Records the exit code of an item processed by DISM: writes "Getting error level..." and the error level (hexadecimal) to the log, and updates the result.
  - Parameters:
    - `ExitCode` (Integer): The exit code of DISM for the item.
    - `Result` (ImageOperationResult): The result of the operation. Its `ItemErrorCodes`, `SuccessfulItems` and `FailedItems` are updated.
    - `LastFailureCode` (Integer, ByRef): Updated with the exit code when the item failed.
  - Returns: False when the item failed because the user cancelled the operation; the result is then marked as cancelled and the operation must stop.

- `FinishItemResult`
  - Summary: Finishes the result of an operation that processes items: writes the error code of every item to the log, warns when an item requires a restart (BC2), and sets the final status.
  - Parameters:
    - `Result` (ImageOperationResult): The result of the operation.
    - `LastFailureCode` (Integer): The exit code of the last item that failed, or 0.
    - `SummaryKey`, `ItemKey`, `RestartKey` (String): Keys (section `Progress.LogText`) of the texts shown before the list of error codes, before each item number, and when an item requires a restart. `RestartKey` can be empty to show nothing.
  - Returns: The result. Like the legacy code, it succeeds when at least one item succeeded.

- `CopyDirectoryRecursive` (Shared)
  - Summary: Copies the contents of a directory, and any subdirectories within the directory, to a given destination.
  - Parameters:
    - `SourceDirectory` (String): The directory to copy.
    - `DestinationDirectory` (String): The destination of the copied files. It is created if it does not exist.
  - Returns: Whether the copy succeeded.

- `FormatErrorCode` (Shared)
  - Summary: Formats an exit code the same way ProgressPanel does (hexadecimal, without prefix).
  - Parameters:
    - `ExitCode` (Integer): The exit code to format.
  - Returns: The exit code in hexadecimal.

- `ReportInlineErrorLevel`
  - Summary: Writes the error level in the short format used by some operations ("Getting error level..." followed by the error level in the same line).
  - Parameters:
    - `ExitCode` (Integer): The exit code to write.
    - `IncludeHeader` (Boolean, optional): Whether to write "Getting error level..." before the error level. True by default.
  - Remarks: Codes that have less than 8 hexadecimal digits are written in decimal, like the legacy code. Operations that use this must return True in `WritesOwnErrorLevel`.

- `ReportErrorLevel`
  - Summary: Writes the error level in the standard format, the same one the host writes after an operation returns.
  - Parameters:
    - `ExitCode` (Integer): The exit code to write.
  - Remarks: Use this for intermediate DISM runs inside an operation. The host still writes the error level of the final result unless `WritesOwnErrorLevel` is True.

- `GetDismVersion`
  - Summary: Gets the version information of the DISM executable (common option `DismVersionChecker`).
  - Returns: A `FileVersionInfo`, or `Nothing` if it has not been given.

- `IsWindows7Dism` (Shared)
  - Summary: Determines whether the DISM executable is the Windows 7 version (6.1), which does not support many actions.
  - Parameters:
    - `DismVersion` (FileVersionInfo): The version information of the DISM executable.

- `NotSupportedResult`
  - Summary: Creates a failed result for an action that the DISM executable does not support.
  - Parameters:
    - `ActionName` (String): The name of the action, for logging.

- `InitializeDismApiWithLogging`
  - Summary: Initializes the DISM API with the log level and log file configured in the settings (common options `LogLevel`, `AutoLogs` and `LogPath`).
  - Remarks: Call `ShutdownDismApi` when you are done. `RunDismApi` does not use this, because it opens a session on the image.

- `ShutdownDismApi` (Shared)
  - Summary: Shuts down the DISM API, ignoring any errors.

- `RunProcess`
  - Summary: Runs the specified process and returns an exit code.
  - Parameters:
    - `FilePath` (String): The path of the file to run.
    - `CommandArguments` (String): The command-line arguments to pass to the file to run.
    - `WorkingDirectory` (String, optional): The working directory of the process.
    - `DoNotRedirect` (Boolean, optional): Determines whether to show the process in its own window instead of redirecting its output.
  - Returns: The exit code of the process, or -1 if no host has been attached.
  - Remarks: When image operations run quietly (common option `QuietOperations`) and the file is DISM, `/quiet` is put before the arguments. When the user requests cancellation, the host asks the process to stop with Ctrl+C (only when `SupportsCancellation` is True) and waits for it to exit. When the output is redirected, the progress bar that DISM writes is shown in the progress bar of the host (see `ReportProcessProgress`).

- `IsDismProgram`
  - Summary: Determines whether a file is the DISM executable used by the operations (common option `DismProgram`).
  - Parameters:
    - `FilePath` (String): The path of the file.

- `ShowMessage`
  - Summary: Shows a message box owned by the host.
  - Parameters:
    - `Prompt` (String): The message to show.
    - `Buttons` (MsgBoxStyle, optional): The buttons and icon of the message box.
    - `Title` (String, optional): The title of the message box.
  - Returns: The button the user clicked, or 0 if no host has been attached.

- `OpenDismSession`
  - Summary: Opens a DISM API session on the image being serviced.
  - Returns: An online session when servicing the active installation, an offline session on the `MountString` option otherwise.
  - Remarks: The DISM API must have been initialized. `RunDismApi` takes care of that.

- `RunDismApi(Of T)`
  - Summary: Initializes the DISM API, opens a session on the image being serviced, runs the specified function, and shuts down the API.
  - Parameters:
    - `Action` (Func(Of DismSession, T)): The function to run with the session.
  - Returns: The value returned by the function.
  - Remarks: Exceptions thrown by the DISM API are not caught. Pass `CreateDismProgressCallback()` to long-running API calls so they report progress and can be cancelled.

- `CreateDismProgressCallback`
  - Summary: Creates a DISM API progress callback that reports progress to the host and cancels the API call when the user requests cancellation.
  - Parameters:
    - `OnProgress` (Action(Of DismProgress), optional): An action to run with each progress report.
  - Returns: A `DismProgressCallback` to pass to DISM API functions.
  - Remarks: The progress is reported with `ReportProcessProgress`. The API call is only cancelled when `SupportsCancellation` is True.

## Properties

- `SupportsCancellation` (Boolean, `Overridable ReadOnly`)
  - Summary: Determines whether this operation can be interrupted while it runs. True by default.
  - Remarks: Return False when interrupting the operation halfway through is worse than waiting for it to finish. In that case, Ctrl+C is not sent to DISM, the operation finishes, and the remaining steps are cancelled.

- `WritesOwnErrorLevel` (Boolean, `Overridable ReadOnly`)
  - Summary: Determines whether this operation writes the error level to the log itself. False by default.
  - Remarks: By default, the host writes the error level after the operation returns. Return True when the operation writes it in a different format (see `ReportInlineErrorLevel`), or when it does not run DISM at all.

- `IsCancellationRequested` (Boolean, `ReadOnly`)
  - Summary: Determines whether the user has requested cancellation and this operation supports it.

- `ProcessCancellation` (CancellationToken, `Protected ReadOnly`)
  - Summary: The token to give to processes and DISM API calls. It never gets cancelled for operations that do not support cancellation.

- `RestartSwitch` (String, `Protected ReadOnly`)
  - Summary: The switch that keeps DISM from restarting the computer, to add to servicing commands that may need a restart: `" /norestart"`, or an empty string.
  - Remarks: It is always `" /norestart"`, except when image operations run quietly and the user has not asked to never restart (common options `QuietOperations` and `NoRestart`): then DISM may restart the computer by itself, as the settings explain.

- `CommandArgs` (String, `Protected Friend Overridable`)
  - Summary: The command-line arguments that this operation is building.

## Constants

- `ProgressScale`
  - Summary: The scale used to report progress to the host. Progress is always reported as a value out of this maximum, so the bar does not change scale while an operation runs.
  - Type: `Integer` (value `1000`)

## Fields

These fields are set by the host (`Protected Friend`). Operations should not change them.

- `OperationOptions` (`Dictionary(Of String, Object)`): The options of this operation.
- `ProcessExecutor` (`ProcessExecutorDelegate`): Runs processes on behalf of this operation. It receives the path, arguments, working directory, whether to redirect output, the cancellation token, and a callback for the percentage of the progress bar the process writes.
- `MessagePrompter` (`Func(Of String, MsgBoxStyle, String, MsgBoxResult)`): Shows a message box owned by the host.
- `Cancellation` (`CancellationToken`): The token that is cancelled when the user requests cancellation.
- `LogActivityReporter`, `LogAllTasksReporter`, `LogCurrTaskReporter` (`Action(Of String)`): Reporters used by the `ReportLog*` methods.
- `ProgressReporter` (`Action(Of Integer, Integer)`): Reporter used by `ReportProgress`.
- `ProgressStyleReporter` (`Action(Of Boolean)`): Reporter used by `ReportIndeterminate`.
- `dateStr` (String): The file name of the last DISM log file generated with `GetCurrentDateAndTime`.
