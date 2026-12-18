# Elements.Contemporaneus.ImageOperations.CommonOptionKeys

Namespace: `Elements.Contemporaneus.ImageOperations`

Source: [Core\CommonOptionKeys.vb](../Core/CommonOptionKeys.vb)

Summary: Names of the options that the host passes to every image operation.

Remarks: Use these constants instead of string literals to avoid typos. Operation-specific keys are declared as constants in each operation class. This class cannot be instantiated.

## Constants

| Constant | Value type | Set from (ProgressPanel) | Description |
|---|---|---|---|
| `DismProgram` | `String` | `DismProgram` | The path of the DISM executable to use |
| `DismVersionChecker` | `FileVersionInfo` | `DismVersionChecker` | Version information of the DISM executable |
| `BaseArgs` | `String` | `BckArgs` | The initial set of DISM switches built from the program settings: log path, log level, scratch directory, English output |
| `TargetImage` | `String` | `GetTargetImage()` | The mount directory, quoted when needed, ready to be passed to `/image=` |
| `MountDir` | `String` | `MountDir` | The mount directory of the image to service |
| `MountString` | `String` | `mntString` | The mount directory to open DISM API sessions on |
| `OnlineMgmt` | `Boolean` | `OnlineMgmt` | Whether the active installation is being serviced |
| `OfflineMgmt` | `Boolean` | `MainForm.OfflineManagement` | Whether an offline installation is being serviced |
| `ImageVersion` | `Version` | `ImgVersion` | The version of the Windows image being serviced, if known |
| `IsDebugged` | `Boolean` | `IsDebugged` | Whether the program is being debugged |
| `LogLevel` | `Integer` | `LogLevel` | The DISM log level configured in the settings: 1 (errors), 2 (errors and warnings), 3 (errors, warnings and information) |
| `AutoLogs` | `Boolean` | `AutoLogs` | Whether DISM log files are created automatically in the logs folder of the program |
| `LogPath` | `String` | `LogPath` | The DISM log file configured in the settings, used when `AutoLogs` is False |
| `QuietOperations` | `Boolean` | `MainForm.QuietOperations` | Whether image operations run quietly. `RunProcess` then passes `/quiet` to DISM |
| `NoRestart` | `Boolean` | `MainForm.SysNoRestart` | Whether the computer must never restart automatically, even when image operations run quietly (see `RestartSwitch`) |
