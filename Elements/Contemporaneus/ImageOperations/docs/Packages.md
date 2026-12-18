# Package operations

Namespace: `Elements.Contemporaneus.ImageOperations`

Folder: [Packages](../Packages)

This page lists the package operations that have a modular implementation, with their options. Every operation also receives the [common options](./CommonOptionKeys.md).

## AddPackagesIO (operation 26)

Source: [Packages\AddPackagesIO.vb](../Packages/AddPackagesIO.vb)

Summary: Adds packages to the image being serviced. Three modes are available: recursive (DISM scans a folder), selective (each package is checked with the DISM API and added on its own), and update manifest (a single package).

Supports cancellation: **Yes**, before each package and while DISM runs. Writes its own error level in the selective and update manifest modes (one per package).

Prerequisite and follow-up steps: none. When the user asks to save changes afterwards, the dialog queues a commit step (8) after this one, in the same group (`ProgressPanel.QueueOperation`).

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionSource` | `Source` | `String` | `pkgSource` | The folder the packages come from |
| `OptionAdditionMode` | `AdditionMode` | `Integer` | `pkgAdditionOp` | `AdditionModeRecursive` (0), `AdditionModeSelective` (1) or `AdditionModeUpdateManifest` (2) |
| `OptionPackages` | `Packages` | `List(Of String)` | `pkgs` (copied) | The package files to add in the selective and update manifest modes |
| `OptionIgnoreApplicabilityChecks` | `IgnoreApplicabilityChecks` | `Boolean` | `pkgIgnoreApplicabilityChecks` | Ignore applicability checks |
| `OptionPreventIfPendingOnline` | `PreventIfPendingOnline` | `Boolean` | `pkgPreventIfPendingOnline` | Skip packages when online actions are pending |
| `OptionCommit` | `Commit` | `Boolean` | `pkgAdditionCommit` | Whether a commit step has been queued afterwards. Only used for logging |

Common options used: `DismProgram`, `BaseArgs`, `TargetImage`, `OnlineMgmt`, `MountString`.

The result has one `ItemErrorCodes` entry per package processed, and `SuccessfulItems`/`FailedItems`. Like the legacy code, the selective and update manifest modes succeed when at least one package has been added.

Notes:

- In the selective mode, the legacy code skipped packages that were not applicable even when applicability checks were ignored. This module adds them when checks are ignored
- `pkgs` is now a `List(Of String)`. The `pkgLastCheckedPackageName` field has been removed

## RemovePackagesIO (operation 27)

Source: [Packages\RemovePackagesIO.vb](../Packages/RemovePackagesIO.vb)

Summary: Removes packages from the image being serviced, by name or by package file. Each package is checked with the DISM API first, and only removed if it is installed or about to be installed.

Supports cancellation: **Yes**, before each package and while DISM runs. Writes its own error level (one per package). Prerequisite and follow-up steps: none.

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionRemovalMode` | `RemovalMode` | `Integer` | `pkgRemovalOp` | `RemovalModeNames` (0) or `RemovalModeFiles` (1) |
| `OptionPackageNames` | `PackageNames` | `List(Of String)` | `pkgRemovalNames` (copied) | The names of the packages to remove, in mode 0 |
| `OptionPackageFiles` | `PackageFiles` | `List(Of String)` | `pkgRemovalFiles` (copied) | The package files to remove, in mode 1 |

Common options used: `DismProgram`, `BaseArgs`, `TargetImage`, `OnlineMgmt`, `MountString`.

Notes: `pkgRemovalNames` and `pkgRemovalFiles` are now lists, `pkgRemovalCount` is worked out from them, and the `pkgRemovalLastName`/`pkgRemovalLastFile` fields have been removed. The module does not create the unused `tempinfo` folder.

## AddProvisioningPackageIO (operation 33)

Source: [Packages\AddProvisioningPackageIO.vb](../Packages/AddProvisioningPackageIO.vb)

Summary: Adds a provisioning package (.ppkg) to the image being serviced.

Supports cancellation: **Yes**. Writes its own error level (short format).

Prerequisite and follow-up steps: none. When the user asks to save changes afterwards, the dialog queues a commit step (8) after this one, in the same group (`ProgressPanel.QueueOperation`).

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionPackagePath` | `PackagePath` | `String` | `ppkgAdditionPackagePath` | The provisioning package to add |
| `OptionCatalogPath` | `CatalogPath` | `String` | `ppkgAdditionCatalogPath` | The catalog file of the package. Can be empty |
| `OptionCommit` | `Commit` | `Boolean` | `ppkgAdditionCommit` | Whether a commit step has been queued afterwards. Only used for logging |

Common options used: `DismProgram`, `BaseArgs`, `TargetImage`, `OnlineMgmt`.
