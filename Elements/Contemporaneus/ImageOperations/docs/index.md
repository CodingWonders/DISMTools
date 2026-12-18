# Image operations: developer guide

DISMTools performs image operations (mounting an image, adding packages, enabling features...) in the **progress panel** (`Panels\DoWork\ProgressPanel.vb`). Each operation is a class that inherits `ImageOperation`, reads its options, reports progress, and returns a result, without touching any form. Operations used to be private methods of the progress panel, selected by an operation number; the operation numbers are still used to identify them.

This document shows you how image operations work and how to write a new one. It follows the same approach as the Preparation Tasks of the Sysprep Preparation Tool.

## Overview

There are four pieces:

- **Image operations** (`ImageOperation`): one class per operation. They live in `Elements\Contemporaneus\ImageOperations\<Category>\` and are named `<Verb><Noun>IO`, like `MountImageIO`
- **Steps** (`ImageOperationStep`): an entry of a task list. A step is an operation number, optional option overrides, and whether the run can continue if the step fails
- **The pipeline** (`ImageOperationPipeline`): plans the steps (adding the prerequisite and follow-up steps that operations declare) and runs them one after another, like a task list. It is the equivalent of the Sysprep Preparation Tool's `RunTasks`
- **The registry** (`ImageOperationRegistry`): the list of operations, by operation number

The progress panel is the **host**. When it loads, it plans the steps; then, in its background worker, it runs them with the pipeline. For each step, the host creates a fresh operation from the registry, gives it its options, attaches its reporters and services, and runs it. Steps whose operation number is not registered fail. When all steps have run, the operations update the program (see [After the operations run](#after-the-operations-run)). All the hosting code lives in `Panels\DoWork\ProgressPanel.ImageOperations.vb`.

```
Caller (MainForm, dialogs)
  │  sets ProgressPanel fields, OperationNum / TaskList / TaskSteps
  ▼
ProgressPanel_Load ──► PlanImageOperations ──► ImageOperationPipeline.Expand
  ▼
ProgressBW_DoWork ──► RunImageOperationPipeline ──► ImageOperationPipeline.Run
                                                       │ for each step
                                                       ▼
                                          RunStep ──► RunModularOperation ──► ImageOperation.RunOperation
  ▼
ProgressBW_RunWorkerCompleted ──► CompleteImageOperationsAsync ──► ImageOperation.OnCompletedAsync / ExplainFailure
```

## Language requirements

Image operations must compile with the **VS2012 compiler (VB 11)**. Do not use:

- Null propagation (`?.`): use `If x IsNot Nothing Then x.Invoke(...)`
- String interpolation (`$"..."`): use `&` or `String.Format`
- `NameOf`: use a string literal
- Read-only auto-properties (`Public ReadOnly Property X As T` without a body): write the `Get` block
- Multi-line string literals: use `&` and `CrLf`
- Comments after an implicit line continuation inside a statement: put the comment on its own line
- `TypeOf x IsNot T`: use `Not TypeOf x Is T`
- `#Region` inside methods
- Tuples

You can check this by building with `msbuild DISMTools.vbproj /p:LangVersion=11`.

## Creating a new image operation

1. Create a class in the appropriate `Elements\Contemporaneus\ImageOperations\<Category>\` folder (`ImageFile`, `Packages`, `Features`, `Capabilities`, `Appx`, `Drivers`, `Servicing`, `Projects`). To respect naming conventions, end its name in `IO`.

2. Wrap the class with the following Namespace block, and inherit the base class:

```vb
Namespace Elements.Contemporaneus.ImageOperations

    Public Class WhateverIO
        Inherits ImageOperation

        Public Overrides Function RunOperation() As ImageOperationResult
            ' ...
        End Function

    End Class

End Namespace
```

3. Add the file to `DISMTools.vbproj`. This is an old-style project, so files are not picked up automatically:

```xml
<Compile Include="Elements\Contemporaneus\ImageOperations\ImageFile\WhateverIO.vb" />
```

4. Map its options and register it (see [Options](#options) and [Registering your operation](#registering-your-operation)).

5. Give it a name that people can read. Add an entry to the `[ImageOperations.Names]` section of **every** language file, with the class name as the key:

```ini
[ImageOperations.Names]
WhateverIO=Do whatever
```

The name is what the change history shows (`ChangeHistoryEntry.OperationDisplayName`), and you can get it anywhere with `ImageOperationNames.GetDisplayName(classNameOrNumber)` or the `DisplayName` property of an operation. Change records store the class name, so names follow the language the program runs in. Operations without a name get one made from their class name (`WhateverIO` becomes "Whatever"), so a missing name never stops the program, but it is not translated.

### A complete example

This is a trimmed-down version of `MountImageIO`:

```vb
Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    Public Class MountImageIO
        Inherits ImageOperation

        Public Const OptionSourceImg As String = "SourceImg"
        Public Const OptionImgIndex As String = "ImgIndex"

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim sourceImg As String = GetOption(Of String)(OptionSourceImg, "")
            Dim imgIndex As Integer = GetOption(Of Integer)(OptionImgIndex, 1)
            Dim mountDir As String = GetOption(Of String)(CommonOptionKeys.MountDir, "")

            DynaLog.LogMessage("Preparing to mount the Windows image...")
            ReportLogAllTasks(UiText("Progress.MountImage", "MountingImage.Button"))
            ReportLogCurrTask(UiText("Progress.MountImage", "Mounting.Image.Button"))
            ReportLogActivity(CrLf & LogText("Mounting.Image"))

            ThrowIfCancelled()

            CommandArgs = "/logpath=" & Quote & Application.StartupPath & "\logs\" & GetCurrentDateAndTime(Now) & Quote &
                          " /english /mount-image /imagefile=" & Quote & sourceImg & Quote &
                          " /index=" & imgIndex & " /mountdir=" & Quote & mountDir & Quote
            Dim exitCode As Integer = RunProcess(GetOption(Of String)(CommonOptionKeys.DismProgram, ""), CommandArgs)

            ReportLogCurrTask(UiText("Progress.MountImage", "Gathering.Error.Level.Item"))
            ReportLogActivity(CrLf & LogText("Gathering.Error.Level"))
            Return ImageOperationResult.FromExitCode(exitCode, IsCancellationRequested)
        End Function

    End Class

End Namespace
```

The host writes the error level to the log after the operation returns, so you don't need to.

## Options

Operations receive their options in a `Dictionary(Of String, Object)`. Values are stored as objects and **cast to their real type when you read them**, with `GetOption(Of T)`:

```vb
Dim imgIndex As Integer = GetOption(Of Integer)("ImgIndex", 1)       ' 1 if the option does not exist
Dim readOnlyMount As Boolean = GetOption(Of Boolean)("IsReadOnly")   ' False if the option does not exist
```

`GetOption` converts with `CType`, so numeric conversions (for example, `Decimal` to `Integer`) work. `HasOption(key)` tells you whether an option has been given, and `GetProperty(key)` returns the raw value.

**Common options** are given to every operation. Their names are constants of `CommonOptionKeys`:

| Key | Type | Description |
|---|---|---|
| `DismProgram` | `String` | Path of the DISM executable |
| `DismVersionChecker` | `FileVersionInfo` | Version of the DISM executable |
| `BaseArgs` | `String` | Initial DISM switches from the settings (log path, log level, scratch directory, English output) |
| `TargetImage` | `String` | Mount directory, quoted when needed, ready for `/image=` |
| `MountDir` | `String` | Mount directory of the image |
| `MountString` | `String` | Mount directory to open DISM API sessions on |
| `OnlineMgmt` | `Boolean` | Whether the active installation is being serviced |
| `OfflineMgmt` | `Boolean` | Whether an offline installation is being serviced |
| `ImageVersion` | `Version` | Version of the image, if known |
| `IsDebugged` | `Boolean` | Whether a debugger is attached |
| `LogLevel` | `Integer` | DISM log level from the settings (1: errors, 2: errors and warnings, 3: errors, warnings and information) |
| `AutoLogs` | `Boolean` | Whether DISM log files are created automatically in the `logs` folder |
| `LogPath` | `String` | DISM log file from the settings, used when `AutoLogs` is False |
| `QuietOperations` | `Boolean` | Whether image operations run quietly (`/quiet`) |
| `NoRestart` | `Boolean` | Whether the computer must never restart automatically, even when image operations run quietly |

**Operation-specific options** are declared as `Public Const` keys in the operation class (for example, `MountImageIO.OptionSourceImg`). To give them values, add a `Case` for your operation number to `BuildOperationOptions` in `ProgressPanel.ImageOperations.vb`, mapping the progress panel's public fields:

```vb
Case 15
    Return New Dictionary(Of String, Object) From {
        {MountImageIO.OptionSourceImg, SourceImg},
        {MountImageIO.OptionImgIndex, ImgIndex}
    }
```

Lists of items must be **copied** into the options (`New List(Of String)(pkgs)`), so each step has its own items even if another step changes the panel's list. Steps can also carry option overrides, which replace the options built by the panel (see [Multi-operation runs](#multi-operation-runs)).

The options of every operation are listed in the API pages of each category, such as [ImageFile](./ImageFile.md).

## Reporting progress

Operations report progress with these methods. The host shows them in the progress panel; if there is no host, they do nothing.

| Method | What it does in the progress panel |
|---|---|
| `ReportLogAllTasks(text)` | Sets the label that describes the overall operation (`allTasks`) |
| `ReportLogCurrTask(text)` | Sets the label that describes the current task (`currentTask`) |
| `ReportLogActivity(text)` | Appends text to the log view (`LogView`). Add line breaks yourself |
| `ReportProgress(value, maximum)` | Sets the current task progress bar (`CurrentPB`). For operations made of fixed stages |
| `ReportItemStarted(itemNumber, itemCount)` | Moves the current task progress bar to the start of an item. For operations that process items |
| `ReportProcessProgress(percentage)` | Sets the current task progress bar from the progress of a process or DISM API call. Called for you (see below) |
| `ReportIndeterminate(True/False)` | Switches the current task progress bar between a marquee and blocks |

The "Tasks: x/y" label is updated by the pipeline, one step at a time. The all-tasks progress bar (`AllPB`) follows the progress of every step: each planned step owns an equal part of it, and whatever moves the current task progress bar (`ReportProgress`, `ReportProcessProgress`, the progress of DISM) also fills that part. Step 2 of 4 at 50% shows 37.5%. With a single step, both bars match. When the progress of a step goes back, the all-tasks bar goes back with it, but never below the start of that step.

**DISM progress is shown automatically.** When DISM runs through `RunProcess` (with its output redirected, the default), the progress bar it writes to its output (`[=====   45.0%   ]`) is read as it is written, and the current task progress bar follows it. DISM API calls that receive `CreateDismProgressCallback()` do the same. The first time a process reports progress, the bar stops being a marquee. While an item is being processed (see `ReportItemStarted`), the progress of DISM fills only the part of the bar that belongs to that item: item 2 starts at 25% of 4 items, and at 50% it shows 37.5%. The bar follows DISM: when DISM goes back within the same command (for example, it reaches 100% and then starts a new progress bar), the bar goes back too, but never below the start of the item being processed, so moving from one item to the next never moves it back. Progress is always sent to the host on the same scale (`ImageOperation.ProgressScale`, 1000), so the bar never changes scale while an operation runs. Processes run with `DoNotRedirect` (PnPUtil, PowerShell) report no progress.

Operations that process items report the item they start processing, before running DISM for it:

```vb
Dim packages As List(Of String) = GetOption(Of List(Of String))("Packages", New List(Of String))
For idx As Integer = 0 To packages.Count - 1
    ThrowIfCancelled()
    ReportItemStarted(idx + 1, packages.Count)
    ReportLogCurrTask(UiTextFormat("Progress.AddPackages", "AddingPackage.Item", idx + 1, packages.Count))
    ' ...
Next
```

Also call `DynaLog.LogMessage` generously. You will want to diagnose issues quickly.

## Localization

Every string shown to the user must come from the language files (`language\*.ini`):

- `LogText(key)` gets a string from the `Progress.LogText` section, used by the log view
- `UiText(section, key)` gets a string from any section
- `UiTextFormat(section, key, args...)` gets a string and formats it

Reuse the keys of the legacy code whenever possible, so the log reads exactly the same. If you need new keys, add them to **every** language file (in English for languages that have not been translated yet). Missing keys throw an exception at run time.

## Running DISM

- `RunProcess(file, arguments, [workingDirectory], [doNotRedirect])` runs a process through the host and returns its exit code. Output is redirected to the DISM output view. When the user has chosen to run image operations quietly, `RunProcess` puts `/quiet` before the arguments of DISM (not of other programs, such as PnPUtil or PowerShell). DISM then shows no progress, so the bar only moves with `ReportItemStarted` and `ReportProgress`
- Add `RestartSwitch` to servicing commands that may need a restart (adding packages, enabling features...): `... & RestartSwitch & " /add-package ..."`. It is `" /norestart"`, except when the user runs image operations quietly and has not asked to never restart, in which case DISM may restart the computer by itself, as the settings explain. Without `/quiet`, DISM would ask whether to restart, and nobody could answer
- `RunDismApi(Function(session) ...)` initializes the DISM API, opens a session on the image being serviced (online or offline, based on the common options), runs your function, and shuts down the API
- `CreateDismProgressCallback()` creates a progress callback for long-running DISM API calls. It reports progress and cancels the call when the user requests cancellation
- `GetCurrentDateAndTime(Now)` gets a log file name for `/logpath`. The host uses the last one so the "Show DISM log file" link opens it
- `FormatErrorCode(exitCode)` formats an exit code like the progress panel does (hexadecimal)
- `CopyDirectoryRecursive(source, destination)` copies a folder and its subfolders
- `GetDismVersion()` gets the version of the DISM executable, and `IsWindows7Dism(version)` tells you whether it is DISM 6.1, which does not support many actions. Return `NotSupportedResult("action")` when the action is not supported
- `InitializeDismApiWithLogging()` and `ShutdownDismApi()` initialize and shut down the DISM API with the log level and log file from the settings, for API calls that do not need a session (for example, `DismApi.CleanupMountpoints`)

### Error level

After the operation returns, the host writes the error level to the log (`Error level: ...`). Some operations write it in a different format, or do not run DISM at all. Those override `WritesOwnErrorLevel` and return `True`. `ReportInlineErrorLevel(exitCode)` writes the short format used by the optimize and split operations (`Getting error level... Error level: ...`). `ReportErrorLevel(exitCode)` writes the standard format, for intermediate DISM runs.

### Results

Return one of these from `RunOperation`:

- `ImageOperationResult.FromExitCode(exitCode, IsCancellationRequested)`: succeeded if the exit code is 0, cancelled if it is not and the user requested cancellation, failed otherwise
- `ImageOperationResult.Succeeded()`, `Failed(ex)`, `Cancelled()`, `Skipped()`

Operations that process items can also fill `ItemErrorCodes`, `SuccessfulItems`, `FailedItems`, and `Outputs`. Two helpers do most of the work for them:

- `RecordItemExitCode(exitCode, result, lastFailureCode, [itemName])` writes the error level of an item to the log, adds it to `ItemErrorCodes`, and updates the counters. When you give the name of the item, it is also added to `ItemResults` (see [Change history](#change-history)). It returns `False` when the item failed because the user cancelled the operation: stop and return the result
- `FinishItemResult(result, lastFailureCode, summaryKey, itemKey, restartKey)` writes the error code of every item, warns when an item requires a restart, and sets the final status: like the legacy code, the operation succeeds when at least one item succeeded

```vb
Dim result As ImageOperationResult = ImageOperationResult.Succeeded()
Dim lastFailureCode As Integer = 0
For idx As Integer = 0 To featureNames.Count - 1
    ThrowIfCancelled()
    ReportItemStarted(idx + 1, featureNames.Count)
    CommandArgs = GetOption(Of String)(CommonOptionKeys.BaseArgs, "") & " /image=" & GetOption(Of String)(CommonOptionKeys.TargetImage, "") & " /enable-feature /featurename=" & featureNames(idx)
    Dim exitCode As Integer = RunProcess(GetOption(Of String)(CommonOptionKeys.DismProgram, ""), CommandArgs)
    If Not RecordItemExitCode(exitCode, result, lastFailureCode, featureNames(idx)) Then Return result
Next
Return FinishItemResult(result, lastFailureCode, "Gathering.Error.Level.For.Selected.Features", "Feature.No", "Some.Features.Require.A.System.Restart.To.Be")
```

### Change history

When a project is loaded, the reporting services (`Utilities\ReportingUtilities\ReportingServices.vb`) record every change made to the image of the project in its image change history, stored in the `reports` folder of the project. The project tree shows this folder as **Image changes**:

```
<project>\reports\
  ImageMap.xml                    ' image file + index -> GUID generated by DISMTools, and the details of the image
  {guid}\
    20261206-185828-123.xml       ' one change per operation that finished, named after its date and time
```

The progress panel records a change right after each step runs (`RecordImageChange` in `ProgressPanel.ImageOperations.vb`), whether it succeeded, failed or was cancelled. A change holds the program information, the operation number, start and end times, the run it belongs to, the image (from the image map), the options of the operation, and its result: the status and error code, plus the name, status and error code of every item for operations that process items. Nothing is recorded while servicing the active installation or an offline installation. Recording errors are logged and never make an operation fail.

Your operation decides whether it is recorded:

- `ChangeTarget`: `None` (the default) is not recorded. `ServicedImage` is recorded when its mount directory (`GetChangeMountDirectory`, the `MountDir` common option by default) is the mount directory of the project image: return it from operations that change the mounted image (servicing, saving, unmounting...). `MountedImage` is for operations that mount an image (`GetChangeImage` returns its file and index); the image becomes the image of the project for the next steps of the run
- `GetChangeOptions`: the options written to the change. By default, every option except the common ones. Override it to hide sensitive values, as `SetProductKeyIO` does with the product key
- Items: give the name of every item you process to `RecordItemExitCode`, or call `RecordItemResult(result, itemName, exitCode, [status])` when you write the error level yourself. Use the property that runs the task for that item (the package file for package additions, the feature name for feature enablement...). Record skipped items too, with `ImageOperationStatus.Skipped`
- Item details: while an item is processed (after `ReportItemStarted`, before it is recorded), call `AddItemDetail(key, value)` with whatever you learn about it: the description of a package, the state of a feature, the provider of a driver... The recorded item takes those details, and the time it started and ended. Keep values as they are (strings, Booleans, DISM enumerations, numbers, lists): they are recorded without translating them, and the change report translates them (DISM states, release types and architectures through `Casters`, sizes for keys ending in `Size`). Add a label for each new key to the `[ChangeReport.ItemDetails]` section of every language file

#### Exporting reports

The **Generate Report...** button of the change history viewer saves the selected changes (or every change of the image when none is selected) as:

- an HTML file: the same page the viewer shows (`ChangeReportBuilder.BuildHtml`), self-contained
- an Excel or OpenDocument spreadsheet (`ChangeReportExcelExporter`, through Excel automation like the image information report, so it needs Excel). `ChangeReportStatistics` works out the numbers without Excel; the exporter writes five sheets: **Summary** (the image, the totals, and charts of the changes and items by result), **Tasks** (per task, with a stacked chart of results and a chart of the average time), **Timeline** (per day from the first change to the last, with charts of the changes and the time spent), **Changes** and **Items** (filterable tables with highlighted results and data bars). All text comes from the `[ChangeExport]` section of the language files, and statuses and item details are translated like in the HTML report

New tasks need nothing extra to appear in the exports: they use the display name, item column title and item detail labels the HTML report uses.

#### Changes made outside image operations

Changes that are not made by image operations are recorded too, with `ChangeRecordBuilder.CreateRecord`, which fills in the program, the image and the times. Such changes have no operation number (-1) and are recorded with a name of their own, which goes in the `[ImageOperations.Names]` section of the language files like the class names of operations.

Service changes are the first of them (`ServiceChangeRecorder`, `Utilities\ReportingUtilities\ServiceChangeRecorder.vb`). The service management window takes a snapshot of the services when it loads them, and records a change named `ServiceManagement` after saving. It has an item per service whose settings changed, with the result of its registry changes (`SaveServiceInformation` reports one per service), and details for what changed: `Deleted` (with `BackupFile`, the backup made before deleting it), and `StartType`, `DelayedStart`, `MinimalSafeBoot` and `NetworkSafeBoot`, each with the value before the change as `Previous<Key>`. Services whose settings did not change are left out, and nothing is recorded when no setting changed. Service changes are reverted with `SetServiceSettingsIO` (operation 980), which reads the services from the image, applies the settings it is given and saves them the same way, recording the same details.

The service and environment variable helpers load registry hives under names with an ID of their own (`RegistryHiveName`, such as `HKLM\1234567_zSYSTEM`), like the registry control panel, so they never collide with each other or with hives left loaded.

Before saving services, `SaveServiceInformation` backs them up to an XML file on the desktop (`CurrentServiceInformation_20261207-120000.xml`, through `ServiceInformationBackup`). It holds every service key with all its values and subkeys, and the services in `SafeBoot\Minimal` and `SafeBoot\Network`, by their names relative to the control set, so it does not depend on the ID of the hive. Values keep their exact type and data: strings and numbers are written as text when they read back to the same bytes, and as hexadecimal (`Encoding="Hex"`) otherwise. `RestoreServiceInformation` restores a backup, or some of its services, to an image: it loads the hive under a new ID, converts the backup to a registry file pointing to it, and imports it. A restored service replaces its key (so deleted services come back), unless something in it could not be read when it was backed up; then the backup is written over it.

`SaveServiceInformation` gives the path of the backup to its callers (`reportBackupFile`), and the service management window records it as the `BackupFile` detail of deleted services. Reverting their deletion restores them from that backup: `ServiceSettingChange.RestoreFromBackup` makes `SetServiceSettingsIO` restore the service before applying any other setting, and records its item with `Restored` and `BackupFile`. Backups are kept on the desktop, so a deletion can only be reverted while its backup is still there.

The backups of the environment variable helper are still registry files that refer to the key of the hive, so their file names carry its ID (`SysEnvVarInformation_1234567_20261207-120000.reg`). To restore one, load the hive under the name with that ID before importing it.

#### Reverting changes

The change history viewer can revert changes, through `ChangeReverter` (`Utilities\ReportingUtilities\ChangeReverter.vb`). It runs the opposite task on the items that succeeded, as ordinary steps in the progress panel. Each step carries `RevertsChange` (the file name of the change it undoes), which is recorded as the `Reverts` attribute of the new change, so the report and later reverts know about it.

| Change | Reverted with | Cannot be reverted when |
|--------|---------------|-------------------------|
| Enable features (30) | Disable features (31), keeping the payload | |
| Disable features (31) | Enable features (30), without a source | The payload was removed |
| Add packages (26) | Remove packages by name (27), using the recorded `PackageName` | No name was recorded (MSU files) |
| Remove packages (27) | Add packages (26) from the same files | They were removed by name, or the files no longer exist |
| Add AppX packages (37) | Remove AppX packages (38), by the full name of the provisioned package each one became (see below) | No package can be matched to an application in the image. AppX package removals (38) cannot be reverted |
| Add capabilities (64) | Remove capabilities (68) | |
| Set keyboard layered driver (60) | Set keyboard layered driver (60) back | The image had none before |
| Service changes (`ServiceManagement`, and `SetServiceSettingsIO`, 980) | Set service settings (980) back to the recorded `Previous` values. Deleted services are restored from the backup recorded as `BackupFile` | Deleted services have no backup (it was moved or deleted, or the change was recorded before backups were), services were restored from a backup (they cannot be deleted again), or their previous settings were not recorded |

Anything else cannot be reverted. On top of that, a change cannot be reverted when something done afterwards made it permanent or threw it away: an edition change, a component store cleanup that resets the base (packages only), an unmount that discarded the changes (or saved them to a new index) before they were saved, or a later change that already reverted it. A later change that touched the same items (features, packages, capabilities or AppX packages, by name) depends on the change: the viewer refuses to revert the change alone and warns the user, who can revert the later change first or select both to revert them together, newest first. Items that cannot be undone (such as MSU files in a package addition) are listed in the confirmation and stay as they are.

Removing a provisioned AppX package needs its full name (`Name_Version_Architecture_ResourceId_PublisherId`), which the change does not record. Before reverting AppX package additions, the viewer runs `AppxRevertMatcher.Prepare` in the background: for every package that was added, it reads the identity from the manifest of the package file when the file still exists (`AppxManifestScanner`, the same scanner the AppX addition dialog uses), or from the details the change recorded. It then looks for provisioned packages with the same name, narrowing them down by version and architecture (bundles are provisioned with the version and architecture of their main package). When one package is left, that is the match; otherwise `AppxRevertMappingDialog` asks the user which application to remove for each package, suggesting the closest one, or to keep it. The final full names go into the removal step.

To make a new operation revertible, add its opposite in `ChangeReverter.BuildSteps`, its item keys in `GetDomain` and `GetSucceededKeys`, and any new reason to `ChangeRevertBlocker`, with a `Reason.<Name>` text in the `[ChangeRevert]` section of every language file.

#### Exporting changes to presets

The **Export to preset...** button of the change history viewer turns the selected changes (or every change of the image when none is selected) into a preset, in one of two formats. Both start from `PresetTaskCollector` (`Utilities\PresetUtilities`), which keeps the net effect of the changes:

- Changes that only open, save or close the image (8, 15, 18, 21, 83 and 84) are left out, because presets apply to a mounted image.
- Failed and cancelled changes are left out. Other changes keep only the items that succeeded, and their list options are narrowed to those items.
- A change that was reverted later loses the items the revert undid. The revert is left out when the change it reverts is exported too.
- Service changes from the service management window become tasks of `SetServiceSettingsIO` (980), with the new settings read from the item details (`ServiceChangeRecorder.ReadSettings`).

Each writer first prepares the preset, collecting a `PresetExportIssue` for anything it cannot express as recorded, and then saves it. Before saving, the viewer lists the issues in a themed message box and asks whether to go on. The reasons have a `Reason.<Name>` text in the `[PresetExport]` section of the language files.

**DISMTools presets (`.dtpreset`)** are ZIP files written by `DismToolsPresetWriter`:

- `preset.xml` comes first. It holds the tasks, each with its operation number, its options as recorded (`ChangeValue`, as in change records) and the names of its items, plus the resources.
- The files the tasks use go under `resources/`, and the options that pointed to them are changed to `{PresetRoot}\resources\...` paths. `DismToolsPreset.ResolvePath` turns those back into paths once the preset is extracted.
- What gets packed:
  - Packages (26), including the CAB and MSU files of a package folder or the folder of an update manifest.
  - Package files of removals by file (27).
  - AppX packages (37), each in its own folder with its dependencies, license file and custom data file. Dependencies are added to the package as `DependencyFile` properties.
  - Drivers (75): the folder of each INF file, driver folders, and the driver packs drivers were chosen from. These drivers become `{PresetRoot}\resources\driverpacks\<pack>.dtdrvpak#<driver ID>`.
  - Provisioning packages and their catalogs (33), and answer files (79).
- What is not packed:
  - Feature, capability and repair sources are not packed.
  - Files that no longer exist keep their paths.
  - Product keys are dropped, because changes only record them masked.
  - Driver imports from another image (78) are left out.
- `DismToolsPresetReader` reads the tasks back, or extracts the whole preset.
- Archives are written with `ZipCompressor.CreateZip(entries, ...)`, which takes the name of each entry and the file to store under it, so nothing is copied first. Entry names that are not ASCII are written as UTF-8.

**NTLite presets (`.xml`)** are written by `NTLitePresetExporter` through the `NTLite.Interop` library (`Tools\NTLite.Interop`, whose `docs\NTLitePresetFormat.md` describes the format). NTLite presets keep paths instead of files, and can only express some tasks:

| Tasks | NTLite preset |
|---|---|
| Features (30, 31) and capabilities (64, 68) | `Features`, enabled or disabled. When one is changed more than once, the last change is kept |
| Packages (26) | `Packages`. Package folders are listed file by file; update manifests are left out |
| AppX packages (37) | `Packages`, dependencies first. Folders and encrypted packages are left out, and so are license files, custom data files, regions and stub options |
| AppX package removals (38) | `RemoveComponents`, by the name part of the full name |
| Drivers (75) | `Drivers`, as INF files. Driver folders are listed file by file. Drivers from driver packs are left out |
| Service changes (980) | `Tweaks/Services` (or `ExtraServices` for the boot and system start types). Delayed start, Safe Mode settings and deleted services are left out |
| Anything else | Left out |

Two details make these exports possible, and new code that adds AppX packages or drivers must keep recording them:

- `AddProvisionedAppxPackagesIO` records the `DependencyFiles` of each package, even when there are none. Changes recorded before that get a `DependenciesNotRecorded` issue.
- `AddDriversIO` takes the `DriverPackSources` option from the driver dialog (`DriverPackSource`: the extracted folder, the pack and the driver ID). It records `DriverPackFile` and `DriverPackDriverId` for each driver from a pack, because the extracted folders are deleted after the run.

To export a new operation, add what it packs to `DismToolsPresetWriter.AddTask`, its NTLite equivalent (or nothing) to `NTLitePresetExporter.AddTask`, and the list options to narrow in `PresetTaskCollector.NarrowOptions`.

#### Importing presets

The Quick Start group of the main window opens the import dialogs in `Panels\Img_Ops\Presets`. Both list what the preset holds, with a checkbox and a status for each task or entry, and apply the checked ones to the mounted image of the project as ordinary steps in the progress panel. When no image is mounted, they can mount an image file first. The logic lives apart from the dialogs, in `Utilities\PresetUtilities`:

- `DismToolsPresetImporter` plans each task of a `.dtpreset` (`Plan`), extracts the preset and the driver packs the checked tasks use (`Extract`), and rebuilds the recorded options as typed step options. Files that are missing skip the item, or run the task without them, and the dialog lists them before anything runs.
- `NTLitePresetImporter` turns an NTLite preset into entries (`Load`), matches the apps to remove with the AppX packages provisioned in the image (`MatchAppxRemovals`), and builds the steps (`BuildSteps`). It reads the manifests of AppX packages to add framework packages as dependencies of the apps that need them.

Like the change reverter, both supply every option key of each operation, because the progress panel fills the keys a step leaves out from its own fields. To import a new operation, add how its options are rebuilt to `DismToolsPresetImporter`, and, when NTLite presets have an equivalent, to `NTLitePresetImporter`.


## Cancellation

The Cancel button of the progress panel is visible while operations run. When the user confirms, the host cancels a `CancellationToken` that every operation receives:

- **Between steps**, the pipeline stops. The remaining steps (follow-up steps included) do not run and are marked as cancelled
- **Inside your operation**, call `ThrowIfCancelled()` at safe points, such as before processing each item. Items already processed stay processed. You can also check `IsCancellationRequested`
- **While DISM runs**, the host asks it to stop with **Ctrl+C**, exactly like a user pressing Ctrl+C in a console. DISM then rolls back and cleans up. The host keeps waiting for DISM to exit on its own, and it normally returns `0x800704C7` (`ERROR_CANCELLED`)
- **During DISM API calls**, callbacks created with `CreateDismProgressCallback` set `DismProgress.Cancel`, which is the DISM API's own cancellation mechanism

DISM processes are **never killed**. Killing DISM in the middle of an operation can leave a mounted image in a corrupt state.

Some operations should not be interrupted halfway through, because a half-finished operation is worse than waiting (saving or unmounting an image, for instance). Override `SupportsCancellation` and return `False`:

```vb
Public Overrides ReadOnly Property SupportsCancellation As Boolean
    Get
        Return False
    End Get
End Property
```

In that case, Ctrl+C is not sent, `ThrowIfCancelled` does nothing, `IsCancellationRequested` is `False`, and the operation runs to the end. The pipeline then cancels the remaining steps.

## Multi-operation runs

Several operations can run in a single progress panel:

- **Task lists**. The caller fills `ProgressPanel.TaskList` with operation numbers (for example, `TaskList.AddRange({21, 15})` to unmount an image and mount another one), or `ProgressPanel.TaskSteps` with `ImageOperationStep` objects when steps need their own options:

```vb
ProgressPanel.TaskSteps.Add(New ImageOperationStep(21))
ProgressPanel.TaskSteps.Add(New ImageOperationStep(15, New Dictionary(Of String, Object) From {
                                                          {MountImageIO.OptionSourceImg, "D:\sources\install.wim"},
                                                          {MountImageIO.OptionImgIndex, 1}
                                                      }))
```

`TaskSteps` is preferred over `TaskList`, and both over `OperationNum`.

- **Steps queued on behalf of another step**. When a dialog offers an option that runs another operation before or after the main one (saving changes afterwards, unmounting the image first), the dialog queues that step in the task list itself and sets its `JoinsPreviousGroup` property, so it counts as one unit with the step before it (see below). The progress panel has two helpers for the dialogs:

```vb
' Add packages, then save changes if the user asked for it
ProgressPanel.OperationNum = 26
ProgressPanel.QueueOperation(26, ProgressPanel.pkgAdditionCommit)

' Remove volume images, unmounting the image file first when it is mounted
ProgressPanel.OperationNum = 9
ProgressPanel.QueueVolumeImageRemoval()
```

`ImageOperationStep.CreateSaveChangesStep()` creates the commit step (8) with `JoinsPreviousGroup` set. The `Commit` options of the operations are now only used to write "save changes afterwards? yes/no" in the log.

- **Built-in steps**. Some operations are made of several steps by nature, whoever calls them. They declare those steps by overriding `GetPrerequisiteSteps` and `GetFollowUpSteps`, based on their own options:
  - `CommitImageIO` saves the changes of FFU images with four prerequisite steps (capture to a temporary FFU file, unmount discarding changes, replace the original file, mount again), each with its own option overrides. The first three have `ContinueOnFailure` set to `False`, so the changes are never discarded unless they have been captured. Every caller that saves changes, including the commit steps queued by the dialogs, gets this behaviour without knowing about FFU images
  - `SwitchIndexesIO` shows its options, then declares an unmount step and a mount step

Do not declare steps that come from an option of the caller: queue them in the task list instead. Declared steps are the **same type** as task list entries, and the pipeline expands them into a flat list before anything runs, in the same group as the step that declared them. A declared step **must not depend on state left behind by the step that declared it**: give it everything it needs through option overrides.

If a step fails, the pipeline continues with the next one, like the legacy task list, unless the step's `ContinueOnFailure` property is `False` (in which case the remaining steps of the whole run are skipped).

The result of a run is worked out **per group**. A requested step, the requested steps after it whose `JoinsPreviousGroup` property is `True`, and all the steps they declare form a group (`ImageOperationStep.GroupIndex`), and a group fails when any of its steps fails. Like the legacy task list, a run is successful when at least as many groups succeeded as failed. This way, a successful step that saves changes never hides the failure of the step before it. When a run fails, the progress panel explains the error of the last step that failed.

Operations never run other operations themselves: anything that must happen before or after an operation is a step. When something must be retried or undone depending on the result of a DISM run (for example, unmounting discarding changes when they cannot be saved), it belongs inside the operation that runs DISM, as an option (see `UnmountImageIO.OptionDiscardOnCommitFailure`). 

## After the operations run

When all steps have run, the progress panel lets each operation update the program and, if the run failed, explain why. Both happen on the UI thread, through an `IImageOperationCompletionHost` that gives access to the project and the program: operations never touch `MainForm` directly.

### Completion hooks

Override `OnCompletedAsync` to update the program after your operation succeeded: save the project, refresh the mounted images, tell the background processes what to read next, and so on.

```vb
Public Overrides Async Function OnCompletedAsync(Result As ImageOperationResult, Host As IImageOperationCompletionHost) As Task
    Host.ProjectMountDir = GetOption(Of String)(CommonOptionKeys.MountDir, "")
    Host.SetBackgroundProcesses(0, True, True)
    Await Host.RefreshMountedImagesAsync()
    Host.UpdateProjectProperties(True, GetOption(Of Boolean)(OptionIsReadOnly))
    Host.SaveProject()
End Function
```

Hooks that do not wait for anything return `CompletedTask()` instead of being `Async`. Operations that service the image (packages, features, AppX packages, capabilities, drivers) call `UpdateServicedProject(Host, backgroundAction, skipImageInfo)`, which does what the legacy code did after them.

Hooks run for every step that succeeded (or was skipped), in order, **also in task lists and in runs that failed or were cancelled**. The legacy code only updated the program after a single operation, so after a task list such as `{21, 15}` the project was not updated at all; now the unmount step and the mount step each update it. Check `Host.RunSucceeded` when a hook should only act after a fully successful run (for example, to show a dialog in place of the progress panel).

A hook that throws is logged and does not stop the other hooks.

### Explaining failures

When a run fails, the progress panel explains the error code of the step that failed. Common error codes (image already mounted, read-only image, open handles, partial unmount, read-only source) are explained first. Then the operation that failed is asked with `ExplainFailure(errorCode, host)`: return the text to show, or `Nothing` to let the progress panel explain the error code with the rest of its known codes or the Windows error message.

```vb
Public Overrides Function ExplainFailure(ErrorCode As String, Host As IImageOperationCompletionHost) As String
    Return LogText("No.Packages.Have.Been.Added.Successfully.Try.Looking")
End Function
```

### What each operation does after it runs

| Operation | Completion hook | Failure explanation |
|---|---|---|
| `CreateProjectIO` (0) | Loads the new project | — |
| `CommitImageIO` (8), `ApplyUnattendIO` (79) | Saves the project | — |
| `RemoveVolumeImagesIO` (9) | Explains how to mount the remaining volume images (successful runs only) | — |
| `MountImageIO` (15) | Makes the image the image of the project, refreshes the mounted images, saves the project | — |
| `RemountImageIO` (18) | Refreshes the mounted images and, if it is the image of the project, reads its information again | — |
| `SplitImageIO` (20) | Refreshes the mounted images | — |
| `UnmountImageIO` (21) | If it was the image of the project, removes it from the project and saves it. Refreshes the mounted images | — |
| `AddPackagesIO` (26), `RemovePackagesIO` (27) | Updates the project (packages) | No package added / removed |
| `EnableFeaturesIO` (30), `DisableFeaturesIO` (31) | Updates the project (features) | No feature enabled / disabled |
| `AddProvisioningPackageIO` (33) | Updates the project | — |
| `AddProvisionedAppxPackagesIO` (37), `RemoveProvisionedAppxPackagesIO` (38) | Updates the project (AppX packages) | — |
| `AddCapabilitiesIO` (64), `RemoveCapabilitiesIO` (68) | Updates the project (capabilities) | — |
| `AddDriversIO` (75), `RemoveDriversIO` (76), `ImportDriversIO` (78) | Updates the project (drivers) | Import: the cause could not be determined |
| `InitiateOSUninstallIO` (86) | — | When a restart is required (BC2), restarts the system in 10 seconds |
| `ConvertImageIO` (991) | Shows the conversion success dialog (successful runs only) | — |

Capturing an image and mounting it (`{6, 21, 15}`) and switching indexes (996, which declares an unmount and a mount step) are covered by the hooks of the unmount and mount steps.

## Registering your operation

When your operation is finished, register it in `ImageOperationRegistry.vb` with its operation number (the same number the progress panel uses):

```vb
Private ReadOnly OperationFactories As New Dictionary(Of Integer, Func(Of ImageOperation)) From {
    {15, Function() New MountImageIO()},
    {21, Function() New UnmountImageIO()}
}
```

A new instance is created every time the operation runs, so operations never share state.

Finally, test your operation:

1. Run the operation. Check the log view, the DISM output, and that both progress bars move
2. Run it in a task list with other operations, and with any steps its dialog queues (such as saving changes afterwards)
3. Make the operation fail (for example, mount an image to a folder that is not empty) and check that the error explanation is the right one
4. Cancel the operation while it runs and check that DISM cleans up after itself
5. Check that the project is updated afterwards (see [After the operations run](#after-the-operations-run))

## Best practices

- Document your code with XML comments
- Never touch forms, controls, or `MainForm` from an operation. Operations run in a background thread. Use the reporters and the host services while running, and the completion host in `OnCompletedAsync` and `ExplainFailure`
- Catch the exceptions you can handle and return `ImageOperationResult.Failed`. The host also guards against unhandled exceptions, but your operation knows better what to log
- Call DynaLog
- Mark methods that are unique to your operation as `Private`
- Reuse existing localization keys

## Operation table

The operations, by operation number. `ProgressPanel.vb` also lists them in a comment at the top.

| Number | Operation | Class |
|---|---|---|
| 0 | Create project | `CreateProjectIO` |
| 1 | Append image | `AppendImageIO` |
| 2 | Apply FFU image | `ApplyFfuImageIO` |
| 3 | Apply image | `ApplyImageIO` |
| 5 | Capture FFU image | `CaptureFfuImageIO` |
| 6 | Capture image | `CaptureImageIO` |
| 7 | Clean up mount points | `CleanupMountpointsIO` |
| 8 | Commit image | `CommitImageIO` |
| 9 | Remove volume images | `RemoveVolumeImagesIO` |
| 10 | Export image | `ExportImageIO` |
| 15 | Mount image | `MountImageIO` |
| 16 | Optimize FFU image | `OptimizeFfuImageIO` |
| 17 | Optimize image | `OptimizeImageIO` |
| 18 | Remount image | `RemountImageIO` |
| 19 | Split FFU image | `SplitFfuImageIO` |
| 20 | Split image | `SplitImageIO` |
| 21 | Unmount image | `UnmountImageIO` |
| 26 | Add packages | `AddPackagesIO` |
| 27 | Remove packages | `RemovePackagesIO` |
| 30 | Enable features | `EnableFeaturesIO` |
| 31 | Disable features | `DisableFeaturesIO` |
| 32 | Clean up image | `CleanupImageIO` |
| 33 | Add provisioning package | `AddProvisioningPackageIO` |
| 37 | Add provisioned AppX packages | `AddProvisionedAppxPackagesIO` |
| 38 | Remove provisioned AppX packages | `RemoveProvisionedAppxPackagesIO` |
| 60 | Set keyboard layered driver | `SetKeyboardLayeredDriverIO` |
| 64 | Add capabilities | `AddCapabilitiesIO` |
| 68 | Remove capabilities | `RemoveCapabilitiesIO` |
| 71 | Set image edition | `SetImageEditionIO` |
| 72 | Set product key | `SetProductKeyIO` |
| 75 | Add drivers | `AddDriversIO` |
| 76 | Remove drivers | `RemoveDriversIO` |
| 77 | Export drivers | `ExportDriversIO` |
| 78 | Import drivers | `ImportDriversIO` |
| 79 | Apply unattended answer file | `ApplyUnattendIO` |
| 83 | Set scratch space | `SetScratchSpaceIO` |
| 84 | Set target path | `SetTargetPathIO` |
| 86 | Initiate OS uninstall | `InitiateOSUninstallIO` |
| 87 | Remove OS uninstall | `RemoveOSUninstallIO` |
| 88 | Set OS uninstall window | `SetOSUninstallWindowIO` |
| 991 | Convert image | `ConvertImageIO` |
| 992 | Merge SWM files | `MergeSwmIO` |
| 996 | Switch image indexes | `SwitchIndexesIO` |
| 998 | Replace FFU file | `ReplaceFfuFileIO` |

## API reference

- [ImageOperation](./ImageOperation.md)
- [ImageOperationResult](./ImageOperationResult.md)
- [ImageOperationStep](./ImageOperationStep.md)
- [ImageOperationPipeline](./ImageOperationPipeline.md)
- [PipelineResult](./PipelineResult.md)
- [ImageOperationRegistry](./ImageOperationRegistry.md)
- [CommonOptionKeys](./CommonOptionKeys.md)
- [IImageOperationCompletionHost](./IImageOperationCompletionHost.md)
- Operations: [ImageFile](./ImageFile.md), [Packages](./Packages.md), [Features](./Features.md), [Capabilities](./Capabilities.md), [Appx](./Appx.md), [Drivers](./Drivers.md), [Servicing](./Servicing.md), [Projects](./Projects.md)

> [!NOTE]
> The APIs and this documentation may change at any time while the migration is in progress.
