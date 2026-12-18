# Image file operations

Namespace: `Elements.Contemporaneus.ImageOperations`

Folder: [ImageFile](../ImageFile)

This page lists the image file management and miscellaneous image operations that have a modular implementation, with their options. Every operation also receives the [common options](./CommonOptionKeys.md).

## MountImageIO (operation 15)

Source: [ImageFile\MountImageIO.vb](../ImageFile/MountImageIO.vb)

Summary: Mounts a Windows image.

Supports cancellation: **Yes**. DISM cleans up a mount that has been cancelled with Ctrl+C.

Prerequisite and follow-up steps: none.

### Options

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionSourceImg` | `SourceImg` | `String` | `SourceImg` | The image file to mount |
| `OptionImgIndex` | `ImgIndex` | `Integer` | `ImgIndex` | The index of the image to mount |
| `OptionIsReadOnly` | `IsReadOnly` | `Boolean` | `isReadOnly` | Whether to mount the image with read-only permissions |
| `OptionIsOptimized` | `IsOptimized` | `Boolean` | `isOptimized` | Whether to optimize mount times |
| `OptionIsIntegrityTested` | `IsIntegrityTested` | `Boolean` | `isIntegrityTested` | Whether to check the integrity of the image before mounting it |

Common options used: `DismProgram`, `DismVersionChecker`, `MountDir`.

### Notes

- Uses `/mount-wim /wimfile=` with DISM 6.1 (Windows 7) and `/mount-image /imagefile=` with newer versions
- Removes the read-only attribute of the image file when mounting with write permissions, like the legacy code
- Builds its own `/logpath` instead of using `BaseArgs`, like the legacy code

## ApplyFfuImageIO (operation 2)

Source: [ImageFile\ApplyFfuImageIO.vb](../ImageFile/ApplyFfuImageIO.vb)

Summary: Applies an FFU image to a physical drive. Not supported by DISM 6.1.

Supports cancellation: **Yes**. Prerequisite and follow-up steps: none.

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionSourceImg` | `SourceImg` | `String` | `FFUApplicationSourceImg` | The FFU image file to apply |
| `OptionDestinationDrive` | `DestinationDrive` | `String` | `FFUApplicationDestDrive` | The physical drive to apply the image to |
| `OptionSfuPattern` | `SfuPattern` | `String` | `FFUApplicationSFUPattern` | The pattern of the split FFU (SFU) files. Empty if the image is not split |

Notes: the legacy code showed the options of the WIM application operation in the log. This module shows the FFU source and the target drive instead.

## CaptureFfuImageIO (operation 5)

Source: [ImageFile\CaptureFfuImageIO.vb](../ImageFile/CaptureFfuImageIO.vb)

Summary: Captures a physical drive to an FFU image. Not supported by DISM 6.1.

Supports cancellation: **Yes**. Prerequisite and follow-up steps: none.

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionSourceDrive` | `SourceDrive` | `String` | `FFUCaptureSourceDrive` | The physical drive to capture |
| `OptionDestinationImage` | `DestinationImage` | `String` | `FFUCaptureDestinationFfuImage` | The FFU image file to create |
| `OptionName` | `Name` | `String` | `FFUCaptureName` | The name of the captured image |
| `OptionDescription` | `Description` | `String` | `FFUCaptureDescription` | The description of the captured image. Can be empty |
| `OptionCompressType` | `CompressType` | `Integer` | `FFUCaptureCompressType` | 0: none; 1: default |

## CleanupMountpointsIO (operation 7)

Source: [ImageFile\CleanupMountpointsIO.vb](../ImageFile/CleanupMountpointsIO.vb)

Summary: Deletes the resources of old or corrupted mounted images with the DISM API.

Supports cancellation: **No** (the DISM API call cannot be interrupted). Prerequisite and follow-up steps: none.

No specific options. Common options used: `LogLevel`, `AutoLogs`, `LogPath`.

## CommitImageIO (operation 8)

Source: [ImageFile\CommitImageIO.vb](../ImageFile/CommitImageIO.vb)

Summary: Saves the changes of a mounted image.

Supports cancellation: **No**.

Prerequisite steps (FFU images only): 5 (capture the mounted disk to a temporary FFU file), 21 (unmount discarding changes), 998 (replace the original FFU file), 15 (mount again). The first three have `ContinueOnFailure` set to `False`. The commit step itself is then skipped. Follow-up steps: none.

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionImageFile` | `ImageFile` | `String` | `ReferenceImage.ImageFile` | The image file of the mounted image. Used to detect FFU images |
| `OptionFfuMountDiskPath` | `FfuMountDiskPath` | `String` | `ReferenceImage.FFUInfo.MountDiskPath` | The disk on which an FFU image is mounted |
| `OptionImageName` | `ImageName` | `String` | `ReferenceImage.ImageName` | The name of the image, used when capturing FFU images |
| `OptionImageDescription` | `ImageDescription` | `String` | `ReferenceImage.ImageDescription` | The description of the image, used when capturing FFU images |

Common options used: `DismProgram`, `DismVersionChecker`, `MountDir`.

Notes: the legacy code went on with the FFU steps when one failed, so a failed capture could be followed by an unmount that discarded the changes. The steps now stop instead.

## OptimizeFfuImageIO (operation 16)

Source: [ImageFile\OptimizeFfuImageIO.vb](../ImageFile/OptimizeFfuImageIO.vb)

Summary: Optimizes an FFU image so it can be applied to drives of different sizes. Requires DISM 10.

Supports cancellation: **Yes**. Writes its own error level (short format). Prerequisite and follow-up steps: none.

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionSource` | `Source` | `String` | `FFUOptimizationSource` | The FFU image file to optimize |
| `OptionPartitionNumber` | `PartitionNumber` | `Integer` | `FFUOptimizationCustomPartitionNum` | The partition to optimize. 0 optimizes the default partition |

Common options used: `DismProgram`, `DismVersionChecker`, `BaseArgs`.

## OptimizeImageIO (operation 17)

Source: [ImageFile\OptimizeImageIO.vb](../ImageFile/OptimizeImageIO.vb)

Summary: Optimizes a Windows image to reduce online configuration time or for WIMBoot. Requires DISM 10.

Supports cancellation: **Yes**. Writes its own error level (short format). Prerequisite and follow-up steps: none.

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionSource` | `Source` | `String` | `OptimizationSource` | The image to optimize |
| `OptionMode` | `Mode` | `Integer` | `OptimizationMode` | 0: reduce online configuration time (`/boot`); 1: prepare for WIMBoot (`/wimboot`) |

Common options used: `DismProgram`, `DismVersionChecker`, `BaseArgs`.

## RemountImageIO (operation 18)

Source: [ImageFile\RemountImageIO.vb](../ImageFile/RemountImageIO.vb)

Summary: Reloads the servicing session of a mounted image with the DISM API.

Supports cancellation: **No** (the DISM API call cannot be interrupted). Prerequisite and follow-up steps: none.

No specific options. Common options used: `MountDir`, `LogLevel`, `AutoLogs`, `LogPath`.

## SplitFfuImageIO (operation 19)

Source: [ImageFile\SplitFfuImageIO.vb](../ImageFile/SplitFfuImageIO.vb)

Summary: Splits an FFU file into SFU files. Not supported by DISM 6.1. DISM 6.2 and 6.3 use `/split-ffu`; DISM 10 uses `/split-image`.

Supports cancellation: **Yes**. Writes its own error level (short format). Prerequisite and follow-up steps: none.

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionSourceFile` | `SourceFile` | `String` | `SFUSplitSourceFile` | The FFU file to split |
| `OptionFileSize` | `FileSize` | `Integer` | `SFUSplitFileSize` | The maximum size of each SFU file, in MB |
| `OptionTargetFile` | `TargetFile` | `String` | `SFUSplitTargetFile` | The name and path of the first SFU file |
| `OptionCheckIntegrity` | `CheckIntegrity` | `Boolean` | `SFUSplitCheckIntegrity` | Whether to check the integrity of the image first |

Common options used: `DismProgram`, `DismVersionChecker`, `BaseArgs`.

## SplitImageIO (operation 20)

Source: [ImageFile\SplitImageIO.vb](../ImageFile/SplitImageIO.vb)

Summary: Splits a WIM file into SWM files. Not supported by DISM 6.1.

Supports cancellation: **Yes**. Writes its own error level (short format). Prerequisite and follow-up steps: none.

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionSourceFile` | `SourceFile` | `String` | `SWMSplitSourceFile` | The WIM file to split |
| `OptionFileSize` | `FileSize` | `Integer` | `SWMSplitFileSize` | The maximum size of each SWM file, in MB |
| `OptionTargetFile` | `TargetFile` | `String` | `SWMSplitTargetFile` | The name and path of the first SWM file |
| `OptionCheckIntegrity` | `CheckIntegrity` | `Boolean` | `SWMSplitCheckIntegrity` | Whether to check the integrity of the image first |

Common options used: `DismProgram`, `DismVersionChecker`, `BaseArgs`.

## UnmountImageIO (operation 21)

Source: [ImageFile\UnmountImageIO.vb](../ImageFile/UnmountImageIO.vb)

Summary: Unmounts a Windows image, saving or discarding its changes.

Supports cancellation: **No**. Prerequisite and follow-up steps: none.

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionUnmountDir` | `UnmountDir` | `String` | `MountDir`, or `RandomMountDir` when `UMountLocalDir` is False | The mount directory of the image to unmount |
| `OptionUnmountOperation` | `UnmountOperation` | `Integer` | `UMountOp` | `UnmountOperationCommit` (0) or `UnmountOperationDiscard` (1) |
| `OptionCheckIntegrity` | `CheckIntegrity` | `Boolean` | `CheckImgIntegrity` | Whether to check the integrity of the image before saving changes |
| `OptionAppend` | `Append` | `Boolean` | `SaveToNewIndex` | Whether to save the changes to a new index |
| `OptionImgIndex` | `ImgIndex` | `Integer` | `UMountImgIndex` | The index of the mounted image. Only used for logging |
| `OptionDiscardOnCommitFailure` | `DiscardOnCommitFailure` | `Boolean` | — (set by `SwitchIndexesIO`) | When saving changes fails, unmount again discarding them, so the image does not stay mounted |

Common options used: `DismProgram`, `DismVersionChecker`, `MountDir`.

Notes: like the legacy code, when `UMountLocalDir` is False the panel's `MountDir` becomes `RandomMountDir` after the unmount (unless `UnmountDir` was given as an override).

## ConvertImageIO (operation 991)

Source: [ImageFile\ConvertImageIO.vb](../ImageFile/ConvertImageIO.vb)

Summary: Converts an image between the WIM and ESD formats by exporting one of its indexes. Not supported by DISM 6.1.

Supports cancellation: **Yes**. Prerequisite and follow-up steps: none.

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionSourceImage` | `SourceImage` | `String` | `imgSrcFile` | The image file to convert |
| `OptionIndex` | `Index` | `Integer` | `imgConversionIndex` | The index to convert |
| `OptionDestinationImage` | `DestinationImage` | `String` | `imgDestFile` | The image file to create |
| `OptionMode` | `Mode` | `Integer` | `imgConversionMode` | 0: WIM to ESD; 1: ESD to WIM |

## MergeSwmIO (operation 992)

Source: [ImageFile\MergeSwmIO.vb](../ImageFile/MergeSwmIO.vb)

Summary: Merges a set of SWM files into a WIM file by exporting one of its indexes. Not supported by DISM 6.1.

Supports cancellation: **Yes**. Prerequisite and follow-up steps: none.

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionSourceImage` | `SourceImage` | `String` | `imgSwmSource` | The first SWM file of the set |
| `OptionIndex` | `Index` | `Integer` | `imgMergerIndex` | The index to export |
| `OptionDestinationImage` | `DestinationImage` | `String` | `imgWimDestination` | The WIM file to create |

## ReplaceFfuFileIO (operation 998)

Source: [ImageFile\ReplaceFfuFileIO.vb](../ImageFile/ReplaceFfuFileIO.vb)

Summary: Replaces an FFU file with another one. Used to save the changes of mounted FFU images. Does not run DISM.

Supports cancellation: **No**. Writes its own error level (none). Prerequisite and follow-up steps: none.

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionSourceFfu` | `SourceFfu` | `String` | `FFUReplaceSourceFFU` | The FFU file that replaces the destination file. It is moved |
| `OptionDestinationFfu` | `DestinationFfu` | `String` | `FFUReplaceDestinationFFU` | The FFU file to replace |

## AppendImageIO (operation 1)

Source: [ImageFile\AppendImageIO.vb](../ImageFile/AppendImageIO.vb)

Summary: Captures a directory or drive and appends it to an existing image file as a new index. Not supported by DISM 6.1.

Supports cancellation: **Yes**. Prerequisite and follow-up steps: none.

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionSourceDir` | `SourceDir` | `String` | `AppendixSourceDir` | The directory or drive to capture |
| `OptionDestinationImage` | `DestinationImage` | `String` | `AppendixDestinationImage` | The image file to append to |
| `OptionName` | `Name` | `String` | `AppendixName` | The name of the new index |
| `OptionDescription` | `Description` | `String` | `AppendixDescription` | The description of the new index. Can be empty |
| `OptionWimScriptConfig` | `WimScriptConfig` | `String` | `AppendixWimScriptConfig` | A configuration list file with exclusions. Can be empty |
| `OptionUseWimBoot` | `UseWimBoot` | `Boolean` | `AppendixUseWimBoot` | Append with WIMBoot configuration |
| `OptionBootable` | `Bootable` | `Boolean` | `AppendixBootable` | Mark the new index as bootable |
| `OptionCheckIntegrity` | `CheckIntegrity` | `Boolean` | `AppendixCheckIntegrity` | Check the integrity of the image |
| `OptionVerify` | `Verify` | `Boolean` | `AppendixVerify` | Check for file errors |
| `OptionReparsePointFix` | `ReparsePointFix` | `Boolean` | `AppendixReparsePt` | Use the reparse point tag fix |
| `OptionExtendedAttributes` | `ExtendedAttributes` | `Boolean` | `AppendixCaptureExtendedAttribs` | Capture extended attributes |

## ApplyImageIO (operation 3)

Source: [ImageFile\ApplyImageIO.vb](../ImageFile/ApplyImageIO.vb)

Summary: Applies an index of an image file to a directory or drive. Not supported by DISM 6.1.

Supports cancellation: **Yes**. Prerequisite and follow-up steps: none.

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionSourceImg` | `SourceImg` | `String` | `ApplicationSourceImg` | The image file to apply |
| `OptionIndex` | `Index` | `Integer` | `ApplicationIndex` | The index to apply |
| `OptionDestinationDir` | `DestinationDir` | `String` | `ApplicationDestDir` | The directory or drive to apply the image to |
| `OptionCheckIntegrity` | `CheckIntegrity` | `Boolean` | `ApplicationCheckInt` | Check the integrity of the image |
| `OptionVerify` | `Verify` | `Boolean` | `ApplicationVerify` | Check for file errors |
| `OptionReparsePointFix` | `ReparsePointFix` | `Boolean` | `ApplicationReparsePt` | Use the reparse point tag fix |
| `OptionSwmPattern` | `SwmPattern` | `String` | `ApplicationSWMPattern` | The pattern of the SWM files. Empty if the image is not split |
| `OptionValidateForTrustedDesktop` | `ValidateForTrustedDesktop` | `Boolean` | `ApplicationValidateForTD` | Validate the image for Trusted Desktop |
| `OptionUseWimBoot` | `UseWimBoot` | `Boolean` | `ApplicationUseWimBoot` | Apply with WIMBoot configuration |
| `OptionCompactMode` | `CompactMode` | `Boolean` | `ApplicationCompactMode` | Apply in compact mode |
| `OptionExtendedAttributes` | `ExtendedAttributes` | `Boolean` | `ApplicationUseExtAttr` | Apply extended attributes |

## CaptureImageIO (operation 6)

Source: [ImageFile\CaptureImageIO.vb](../ImageFile/CaptureImageIO.vb)

Summary: Captures a directory or drive to a new image file. Not supported by DISM 6.1.

Supports cancellation: **Yes**. Prerequisite and follow-up steps: none. Mounting the captured image afterwards is queued by the capture dialog in the task list (`{6, 21, 15}`).

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionSourceDir` | `SourceDir` | `String` | `CaptureSourceDir` | The directory or drive to capture |
| `OptionDestinationImage` | `DestinationImage` | `String` | `CaptureDestinationImage` | The image file to create |
| `OptionName` | `Name` | `String` | `CaptureName` | The name of the captured image |
| `OptionDescription` | `Description` | `String` | `CaptureDescription` | The description of the captured image. Can be empty |
| `OptionWimScriptConfig` | `WimScriptConfig` | `String` | `CaptureWimScriptConfig` | A configuration list file with exclusions. Can be empty |
| `OptionCompressType` | `CompressType` | `Integer` | `CaptureCompressType` | 0: none; 1: fast; 2: maximum |
| `OptionBootable` | `Bootable` | `Boolean` | `CaptureBootable` | Mark the image as bootable |
| `OptionCheckIntegrity` | `CheckIntegrity` | `Boolean` | `CaptureCheckIntegrity` | Check the integrity of the image |
| `OptionVerify` | `Verify` | `Boolean` | `CaptureVerify` | Check for file errors |
| `OptionReparsePointFix` | `ReparsePointFix` | `Boolean` | `CaptureReparsePt` | Use the reparse point tag fix |
| `OptionUseWimBoot` | `UseWimBoot` | `Boolean` | `CaptureUseWimBoot` | Capture with WIMBoot configuration |
| `OptionExtendedAttributes` | `ExtendedAttributes` | `Boolean` | `CaptureExtendedAttributes` | Capture extended attributes |

## RemoveVolumeImagesIO (operation 9)

Source: [ImageFile\RemoveVolumeImagesIO.vb](../ImageFile/RemoveVolumeImagesIO.vb)

Summary: Removes volume images (indexes) from an image file, by name.

Supports cancellation: **Yes**, before each volume image. Writes its own error level (one per volume image, short format).

Prerequisite and follow-up steps: none. When the image file is mounted, the volume image deletion dialog queues an unmount step (21) before this one, in the same group, which stops the run if it fails (`ProgressPanel.QueueVolumeImageRemoval`).

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionSourceImg` | `SourceImg` | `String` | `imgIndexDeletionSourceImg` | The image file to remove volume images from |
| `OptionImageNames` | `ImageNames` | `List(Of String)` | `imgIndexDeletionNames` (copied) | The names of the volume images to remove |
| `OptionCheckIntegrity` | `CheckIntegrity` | `Boolean` | `imgIndexDeletionIntCheck` | Check the integrity of the image |

The result has one `ItemErrorCodes` entry per volume image, and `SuccessfulItems`/`FailedItems`.

Notes:

- The legacy code only reported the error of the last volume image. This module reports a failure if any volume image could not be removed
- The legacy unmount used `RandomMountDir` when the mounted image was not the project's, which the volume image deletion dialog never sets. The unmount step now uses the mount directory the dialog found
- `imgIndexDeletionNames` is now a `List(Of String)`. The `imgIndexDeletionLastName` and `imgIndexDeletionCount` fields have been removed

## ExportImageIO (operation 10)

Source: [ImageFile\ExportImageIO.vb](../ImageFile/ExportImageIO.vb)

Summary: Exports an index of an image file to another image file. Not supported by DISM 6.1.

Supports cancellation: **Yes**. Prerequisite and follow-up steps: none.

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionSourceImage` | `SourceImage` | `String` | `imgExportSourceImage` | The image file to export from |
| `OptionSourceIndex` | `SourceIndex` | `Integer` | `imgExportSourceIndex` | The index to export |
| `OptionDestinationImage` | `DestinationImage` | `String` | `imgExportDestinationImage` | The image file to export to |
| `OptionUseCustomName` | `UseCustomName` | `Boolean` | `imgExportDestinationUseCustomName` | Give the exported index a custom name |
| `OptionDestinationName` | `DestinationName` | `String` | `imgExportDestinationName` | The custom name |
| `OptionCompressType` | `CompressType` | `Integer` | `imgExportCompressType` | 0: none; 1: fast; 2: maximum; 3: recovery (ESD) |
| `OptionBootable` | `Bootable` | `Boolean` | `imgExportMarkBootable` | Mark the exported index as bootable |
| `OptionUseWimBoot` | `UseWimBoot` | `Boolean` | `imgExportUseWimBoot` | Export with WIMBoot configuration |
| `OptionCheckIntegrity` | `CheckIntegrity` | `Boolean` | `imgExportCheckIntegrity` | Check the integrity of the image first |

Common options used: `DismProgram`, `DismVersionChecker`, `BaseArgs`.

## SwitchIndexesIO (operation 996)

Source: [ImageFile\SwitchIndexesIO.vb](../ImageFile/SwitchIndexesIO.vb)

Summary: Switches the index of a mounted image. This operation only shows its options; the work is done by its follow-up steps.

Supports cancellation: **Yes** (the unmount step does not).

Follow-up steps: 21 (unmount, saving or discarding changes; if saving fails, unmount again discarding them; stops the run if it fails), then 15 (mount the target index in the same mount directory). Prerequisite steps: none.

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionSourceImg` | `SourceImg` | `String` | `SwitchSourceImg` | The image file whose index is switched |
| `OptionTargetMountDir` | `TargetMountDir` | `String` | `SwitchTarget` | The mount directory of the image |
| `OptionSourceIndex` | `SourceIndex` | `Integer` | `SwitchSourceIndex` | The index that is mounted now |
| `OptionTargetIndex` | `TargetIndex` | `Integer` | `SwitchTargetIndex` | The index to mount |
| `OptionTargetIndexName` | `TargetIndexName` | `String` | `SwitchTargetIndexName` | The name of the index to mount. Only used for logging |
| `OptionCommitSourceIndex` | `CommitSourceIndex` | `Boolean` | `SwitchCommitSourceIndex` | Save the changes of the index that is mounted now |
| `OptionMountAsReadOnly` | `MountAsReadOnly` | `Boolean` | `SwitchMountAsReadOnly` | Mount the target index with read-only permissions |

Notes: the progress panel now shows 3 tasks for this operation instead of 2, and the mount step writes the standard mount log.

## Unsupported DISM versions

When an action is not supported by the DISM executable (for example, splitting images with DISM 6.1), the legacy code ran DISM with incomplete arguments. These modules return a failed result instead, with a `NotSupportedException` logged to DynaLog.
