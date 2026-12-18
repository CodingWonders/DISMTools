# AppX operations

Namespace: `Elements.Contemporaneus.ImageOperations`

Folder: [Appx](../Appx)

This page lists the AppX operations, with their options. Every operation also receives the [common options](./CommonOptionKeys.md).

## AddProvisionedAppxPackagesIO (operation 37)

Source: [Appx\AddProvisionedAppxPackagesIO.vb](../Appx/AddProvisionedAppxPackagesIO.vb)

Summary: Adds provisioned AppX packages to the image being serviced. Encrypted applications are added with PowerShell when the active installation is serviced, and skipped otherwise.

Supports cancellation: **Yes**, before each package and while DISM runs. Writes its own error level (one per package, short format).

Prerequisite and follow-up steps: none. When the user asks to save changes afterwards, the dialog queues a commit step (8) after this one, in the same group (`ProgressPanel.QueueOperation`).

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionPackages` | `Packages` | `List(Of AppxPackage)` | `appxAdditionPackageList` (copied) | The packages to add. Each package carries its license file, custom data file, regions, dependencies and stub preference |
| `OptionUseLicenseFile` | `UseLicenseFile` | `Boolean` | `appxAdditionUseLicenseFile` | Only used for logging |
| `OptionLicenseFile` | `LicenseFile` | `String` | `appxAdditionLicenseFile` | Only used for logging |
| `OptionUseCustomDataFile` | `UseCustomDataFile` | `Boolean` | `appxAdditionUseCustomDataFile` | Only used for logging |
| `OptionCustomDataFile` | `CustomDataFile` | `String` | `appxAdditionCustomDataFile` | Only used for logging |
| `OptionUseAllRegions` | `UseAllRegions` | `Boolean` | `appxAdditionUseAllRegions` | Only used for logging |
| `OptionRegions` | `Regions` | `String` | `appxAdditionRegions` | Only used for logging |
| `OptionCommit` | `Commit` | `Boolean` | `appxAdditionCommit` | Whether a commit step has been queued afterwards. Only used for logging |

Common options used: `DismProgram`, `DismVersionChecker`, `BaseArgs`, `TargetImage`, `OnlineMgmt`, `ImageVersion`.

Notes:

- The legacy code checked the custom data file of each package but passed the one of the dialog to `/customdatapath`. This module passes the one it checked
- Regions and stub package options are only applied when the version of the image is known (the legacy code failed when it was not)
- The `appxAdditionPackages`, `appxAdditionDependencies`, `appxAdditionLastPackage` and `appxAdditionLastDependency` fields have been removed: the packages were already passed with `appxAdditionPackageList`, and `appxAdditionCount` is worked out from it

## RemoveProvisionedAppxPackagesIO (operation 38)

Source: [Appx\RemoveProvisionedAppxPackagesIO.vb](../Appx/RemoveProvisionedAppxPackagesIO.vb)

Summary: Removes provisioned AppX packages. When the active installation is serviced, all packages are removed at once with the `online_appx_removal.ps1` PowerShell helper; otherwise, each package is removed with DISM, after showing whether it is registered to a user.

Supports cancellation: **Yes**, before each package and while DISM runs. Writes its own error level (one per package, short format). Prerequisite and follow-up steps: none.

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionPackageNames` | `PackageNames` | `List(Of String)` | `appxRemovalPackages` (copied) | The full names of the packages to remove |
| `OptionDisplayNames` | `DisplayNames` | `List(Of String)` | `appxRemovalPkgNames` (copied) | Their display names. Only used for logging |

Common options used: `DismProgram`, `BaseArgs`, `TargetImage`, `MountDir`, `OnlineMgmt`.

Notes: like the legacy code, the removal from the active installation is always reported as successful. `appxRemovalPackages` and `appxRemovalPkgNames` are now lists; `appxRemovalCount` is worked out from them, and `appxRemovalLastPackage` has been removed.
