# Driver operations

Namespace: `Elements.Contemporaneus.ImageOperations`

Folder: [Drivers](../Drivers)

This page lists the driver operations, with their options. Every operation also receives the [common options](./CommonOptionKeys.md). PnPUtil helpers and the parser of the output of `dism /get-drivers` (for Windows 7 images) are in [DriverOperationHelpers.vb](../Drivers/DriverOperationHelpers.vb).

## AddDriversIO (operation 75)

Source: [Drivers\AddDriversIO.vb](../Drivers/AddDriversIO.vb)

Summary: Adds driver packages to the image being serviced: with PnPUtil for the active installation, with DISM otherwise.

Supports cancellation: **Yes**, before each driver package and while DISM or PnPUtil runs. Writes its own error level (one per driver package).

Prerequisite and follow-up steps: none. When the user asks to save changes afterwards, the dialog queues a commit step (8) after this one, in the same group (`ProgressPanel.QueueOperation`).

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionDriverPackages` | `DriverPackages` | `List(Of String)` | `drvAdditionPkgs` (copied) | The INF files or folders to add |
| `OptionRecursiveFolders` | `RecursiveFolders` | `List(Of String)` | `drvAdditionFolderRecursiveScan` (copied) | The folders that must be scanned recursively |
| `OptionForceUnsigned` | `ForceUnsigned` | `Boolean` | `drvAdditionForceUnsigned` | Force the installation of unsigned drivers |
| `OptionCommit` | `Commit` | `Boolean` | `drvAdditionCommit` | Whether a commit step has been queued afterwards. Only used for logging |

## RemoveDriversIO (operation 76)

Source: [Drivers\RemoveDriversIO.vb](../Drivers/RemoveDriversIO.vb)

Summary: Removes driver packages from the image being serviced: with PnPUtil for the active installation, with DISM otherwise. The information of each driver is shown first.

Supports cancellation: **Yes**, before each driver package and while DISM or PnPUtil runs. Writes its own error level (one per driver package). Prerequisite and follow-up steps: none.

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionDriverPackages` | `DriverPackages` | `List(Of String)` | `drvRemovalPkgs` (copied) | The published names (oemX.inf) of the driver packages |
| `OptionAllDrivers` | `AllDrivers` | `Boolean` | `AllDrivers` | Also read inbox drivers, to show their information |

## ExportDriversIO (operation 77)

Source: [Drivers\ExportDriversIO.vb](../Drivers/ExportDriversIO.vb)

Summary: Exports third-party drivers to a folder. All drivers are exported with `/export-driver`; drivers of specific classes are read from the image and copied one by one, optionally into folders named after their class.

Supports cancellation: **Yes**, before each driver copied and while DISM runs. Writes its own error level (short format). Prerequisite and follow-up steps: none.

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionTarget` | `Target` | `String` | `drvExportTarget` | The folder to export the drivers to |
| `OptionExportAll` | `ExportAll` | `Boolean` | `drvExportAllDrvs` | Export all drivers |
| `OptionClassNames` | `ClassNames` | `List(Of String)` | `drvExportSpecificClassNames` (copied) | The classes of the drivers to export |
| `OptionOrganizeByClass` | `OrganizeByClass` | `Boolean` | `drvExportOrganizeClassNameExports` | Put drivers into folders named after their class (selective exports only) |
| `OptionWindows7Mode` | `Windows7Mode` | `Boolean` | `drvExportWin7Mode` | Read drivers by parsing the output of DISM |
| `OptionAllDrivers` | `AllDrivers` | `Boolean` | `AllDrivers` | Include inbox drivers when reading the drivers of a Windows 7 image |

Notes: the legacy Windows 7 code reported the exit code of another process when `/get-drivers` failed. The 150 lines of duplicated parsing code are now a single helper.

## ImportDriversIO (operation 78)

Source: [Drivers\ImportDriversIO.vb](../Drivers/ImportDriversIO.vb)

Summary: Imports the third-party drivers of another installation or image: exports them to a temporary `export_temp` folder, adds them to the image being serviced, and deletes the folder.

Supports cancellation: **Yes**, between steps and while DISM runs. Writes its own error level (short format). Prerequisite and follow-up steps: none.

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionSourceType` | `SourceType` | `Integer` | `ImportSourceInt` | `SourceWindowsImage` (0), `SourceActiveInstallation` (1) or `SourceOfflineInstallation` (2) |
| `OptionSourceImage` | `SourceImage` | `String` | `DrvImport_SourceImage` | The mount directory of the source image |
| `OptionSourceDisk` | `SourceDisk` | `String` | `DrvImport_SourceDisk` | The drive of the source installation |

Notes: the legacy code did not set a result when the export from the source failed or the temporary folder could not be created, so the panel showed the result of an earlier operation. This module reports those failures.

All driver lists (`drvAdditionPkgs`, `drvAdditionFolderRecursiveScan`, `drvRemovalPkgs`) are now `List(Of String)`; their counts are worked out from them, and the "last package" fields have been removed. When the information of a driver cannot be read with the DISM API, the modules log it and go on, instead of stopping.
