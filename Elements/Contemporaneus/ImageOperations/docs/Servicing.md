# Servicing operations

Namespace: `Elements.Contemporaneus.ImageOperations`

Folder: [Servicing](../Servicing)

This page lists the servicing operations (image cleanup, edition, product key, unattended answer files, Windows PE, OS uninstall) that have a modular implementation, with their options. Every operation also receives the [common options](./CommonOptionKeys.md).

## CleanupImageIO (operation 32)

Source: [Servicing\CleanupImageIO.vb](../Servicing/CleanupImageIO.vb)

Summary: Cleans up or repairs the image being serviced (`/cleanup-image`).

Supports cancellation: **Yes**, except when reverting pending servicing actions. Prerequisite and follow-up steps: none.

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionCleanupTask` | `CleanupTask` | `Integer` | `CleanupTask` | See the `Task` constants below |
| `OptionHideServicePacks` | `HideServicePacks` | `Boolean` | `CleanupHideSP` | Hide Service Packs from the Installed Updates list (`/hidesp`) |
| `OptionResetBase` | `ResetBase` | `Boolean` | `ResetCompBase` | Reset the superseded component base (`/resetbase`) |
| `OptionDeferOperations` | `DeferOperations` | `Boolean` | `DeferCleanupOps` | Defer long-running operations (`/defer`, only with `/resetbase`) |
| `OptionUseRepairSource` | `UseRepairSource` | `Boolean` | `UseCompRepairSource` | Use a different source when repairing |
| `OptionRepairSource` | `RepairSource` | `String` | `ComponentRepairSource` | The repair source. Only used if it exists |
| `OptionLimitWindowsUpdateAccess` | `LimitWindowsUpdateAccess` | `Boolean` | `LimitWUAccess` | Limit access to Windows Update when repairing the active installation |

Tasks: `TaskRevertPendingActions` (0, `/revertpendingactions`), `TaskServicePackCleanup` (1, `/spsuperseded`), `TaskComponentCleanup` (2, `/startcomponentcleanup`), `TaskAnalyzeComponentStore` (3, `/analyzecomponentstore`), `TaskCheckHealth` (4, `/checkhealth`), `TaskScanHealth` (5, `/scanhealth`), `TaskRestoreHealth` (6, `/restorehealth`).

Common options used: `DismProgram`, `BaseArgs`, `TargetImage`, `OnlineMgmt`.

## SetKeyboardLayeredDriverIO (operation 60)

Source: [Servicing\SetKeyboardLayeredDriverIO.vb](../Servicing/SetKeyboardLayeredDriverIO.vb)

Summary: Sets the keyboard layered driver (`/set-layereddriver`). Supports cancellation: **Yes**. Writes its own error level (short format).

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionCurrentDriverType` | `CurrentDriverType` | `Integer` | `currentKeybLayeredDriverType` | The current driver. Only used for logging |
| `OptionNewDriverType` | `NewDriverType` | `Integer` | `KeyboardLayeredDriverType` | The driver to set |

## SetImageEditionIO (operation 71)

Source: [Servicing\SetImageEditionIO.vb](../Servicing/SetImageEditionIO.vb)

Summary: Upgrades the image to another edition (`/set-edition`). The EULA options only apply to the active installation. Supports cancellation: **No**. Writes its own error level (short format).

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionNewEdition` | `NewEdition` | `String` | `imgEditionNewEdition` | The edition to upgrade to |
| `OptionCopyEula` | `CopyEula` | `Boolean` | `imgEditionCopyEula` | Copy the EULA (`/geteula`) |
| `OptionEulaDestination` | `EulaDestination` | `String` | `imgEditionEulaDestination` | Where to copy the EULA |
| `OptionAcceptEula` | `AcceptEula` | `Boolean` | `imgEditionAcceptEula` | Accept the EULA (`/accepteula`) |
| `OptionProductKey` | `ProductKey` | `String` | `imgEditionEditionKey` | The product key used to accept the EULA |

## SetProductKeyIO (operation 72)

Source: [Servicing\SetProductKeyIO.vb](../Servicing/SetProductKeyIO.vb)

Summary: Sets the product key (`/set-productkey`). Supports cancellation: **Yes**. Writes its own error level (short format).

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionProductKey` | `ProductKey` | `String` | `pkSetNewProductKey` | The product key to set |

## ApplyUnattendIO (operation 79)

Source: [Servicing\ApplyUnattendIO.vb](../Servicing/ApplyUnattendIO.vb)

Summary: Copies an unattended answer file to the `Windows\Panther` folder of the image (and `Windows\System32\Sysprep`, if requested). When it cannot be copied, DISM applies it with `/apply-unattend`. Supports cancellation: **Yes**. Writes its own error level (only when DISM runs).

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionUnattendFile` | `UnattendFile` | `String` | `UnattendedFile` | The unattended answer file |
| `OptionCopyToSysprep` | `CopyToSysprep` | `Boolean` | `UnattendedCopyToSysprep` | Also copy it to the Sysprep folder |

## SetScratchSpaceIO (operation 83) and SetTargetPathIO (operation 84)

Sources: [Servicing\SetScratchSpaceIO.vb](../Servicing/SetScratchSpaceIO.vb), [Servicing\SetTargetPathIO.vb](../Servicing/SetTargetPathIO.vb)

Summary: Set the scratch space (`/set-scratchspace`) and the target path (`/set-targetpath`) of a Windows PE image. Support cancellation: **Yes**. Write their own error level (short format).

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `SetScratchSpaceIO.OptionScratchSpace` | `ScratchSpace` | `Integer` | `peNewScratchSpace` | The scratch space, in MB |
| `SetTargetPathIO.OptionTargetPath` | `TargetPath` | `String` | `peNewTargetPath` | The target path |

## InitiateOSUninstallIO (86), RemoveOSUninstallIO (87) and SetOSUninstallWindowIO (88)

Sources: [Servicing\InitiateOSUninstallIO.vb](../Servicing/InitiateOSUninstallIO.vb), [Servicing\RemoveOSUninstallIO.vb](../Servicing/RemoveOSUninstallIO.vb), [Servicing\SetOSUninstallWindowIO.vb](../Servicing/SetOSUninstallWindowIO.vb)

Summary: Start the rollback of the active installation to the previous version of Windows, remove the ability to roll back, or set the number of days during which it can be rolled back. None of them supports cancellation. When the rollback requires a restart (`BC2`), the progress panel restarts the system, like the legacy code.

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `SetOSUninstallWindowIO.OptionDays` | `Days` | `Integer` | `osUninstDayCount` | The number of days |

Notes: like the legacy code, `InitiateOSUninstallIO` does not pass the log path and other base switches to DISM.
