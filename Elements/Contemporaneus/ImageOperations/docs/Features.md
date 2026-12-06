# Feature operations

Namespace: `Elements.Contemporaneus.ImageOperations`

Folder: [Features](../Features)

This page lists the feature operations that have a modular implementation, with their options. Every operation also receives the [common options](./CommonOptionKeys.md).

## EnableFeaturesIO (operation 30)

Source: [Features\EnableFeaturesIO.vb](../Features/EnableFeaturesIO.vb)

Summary: Enables features in the image being serviced.

Supports cancellation: **Yes**, before each feature and while DISM runs. Writes its own error level (one per feature).

Prerequisite and follow-up steps: none. When the user asks to save changes afterwards, the dialog queues a commit step (8) after this one, in the same group (`ProgressPanel.QueueOperation`).

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionFeatureNames` | `FeatureNames` | `List(Of String)` | `featEnablementNames` (copied) | The features to enable |
| `OptionUseParentPackage` | `UseParentPackage` | `Boolean` | `featisParentPkgNameUsed` | Specify the parent package of the features |
| `OptionParentPackageName` | `ParentPackageName` | `String` | `featParentPkgName` | The parent package |
| `OptionUseSource` | `UseSource` | `Boolean` | `featisSourceSpecified` | Use a feature source |
| `OptionSource` | `Source` | `String` | `featSource` | The feature source |
| `OptionOnlyUseSourceWhenNeeded` | `OnlyUseSourceWhenNeeded` | `Boolean` | `featEnablementOnlyUseSourceWhenNeeded` | Pass the source only to the features that need it |
| `OptionFeaturesRequiringSource` | `FeaturesRequiringSource` | `List(Of String)` | `featEnablementRequiredSources` (copied) | The features that need a source |
| `OptionEnableAllParents` | `EnableAllParents` | `Boolean` | `featParentIsEnabled` | Enable all parent features (`/all`) |
| `OptionContactWindowsUpdate` | `ContactWindowsUpdate` | `Boolean` | `featContactWindowsUpdate` | Contact Windows Update when servicing the active installation |
| `OptionCommit` | `Commit` | `Boolean` | `featEnablementCommit` | Whether a commit step has been queued afterwards. Only used for logging |

Common options used: `DismProgram`, `BaseArgs`, `TargetImage`, `OnlineMgmt`, `MountString`.

Notes: when the information of a feature cannot be read with the DISM API, the legacy code stopped the whole operation; this module logs it and lets DISM process the feature.

## DisableFeaturesIO (operation 31)

Source: [Features\DisableFeaturesIO.vb](../Features/DisableFeaturesIO.vb)

Summary: Disables features in the image being serviced.

Supports cancellation: **Yes**, before each feature and while DISM runs. Writes its own error level (one per feature). Prerequisite and follow-up steps: none.

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionFeatureNames` | `FeatureNames` | `List(Of String)` | `featDisablementNames` (copied) | The features to disable |
| `OptionUseParentPackage` | `UseParentPackage` | `Boolean` | `featDisablementParentPkgUsed` | Specify the parent package of the features |
| `OptionParentPackageName` | `ParentPackageName` | `String` | `featDisablementParentPkg` | The parent package |
| `OptionRemovePayload` | `RemovePayload` | `Boolean` | `Not featDisablementRemoveManifest` | Remove the feature payload as well (`/remove`) |

Common options used: `DismProgram`, `BaseArgs`, `TargetImage`, `OnlineMgmt`, `MountString`.

Notes:

- The legacy code passed the parent package of the *enable* operation (`featParentPkgName`) to `/packagename`. This module uses `featDisablementParentPkg`
- `featDisablementRemoveManifest` is True when the payload is kept. The legacy log said "Remove feature manifest? Yes" exactly when `/remove` was not passed. This module logs what is actually done; the command is unchanged
- When the information of a feature cannot be read with the DISM API, this module logs it and goes on, instead of stopping

The feature name lists (`featEnablementNames`, `featDisablementNames`) are now `List(Of String)`. Their counts are worked out from the lists, and the "last name" fields have been removed.
