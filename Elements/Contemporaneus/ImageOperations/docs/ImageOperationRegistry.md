# Elements.Contemporaneus.ImageOperations.ImageOperationRegistry

Namespace: `Elements.Contemporaneus.ImageOperations`

Source: [Core\ImageOperationRegistry.vb](../Core/ImageOperationRegistry.vb)

Summary: The list of modular image operations, by operation number.

Remarks: This is a `Module` (static). To register an operation, add an entry with its operation number (the same one ProgressPanel uses) and a function that creates a new instance. A new instance is created every time an operation runs, so operations never share state. Steps whose operation number is not registered fail with a `NotSupportedException`.

## Methods

- `IsRegistered`
  - Summary: Determines whether an operation number has a modular implementation.
  - Parameters:
    - `OperationNumber` (Integer): The operation number.

- `Create`
  - Summary: Creates a new instance of the operation registered with the specified number.
  - Parameters:
    - `OperationNumber` (Integer): The operation number.
  - Returns: A new `ImageOperation`, or `Nothing` if the operation number is not registered.

- `GetRegisteredOperationNumbers`
  - Summary: Gets the operation numbers that have a modular implementation, sorted.
  - Returns: A `List(Of Integer)`.

## Registered operations

| Number | Class |
|---|---|
| 0 | `CreateProjectIO` |
| 1 | `AppendImageIO` |
| 2 | `ApplyFfuImageIO` |
| 3 | `ApplyImageIO` |
| 5 | `CaptureFfuImageIO` |
| 6 | `CaptureImageIO` |
| 7 | `CleanupMountpointsIO` |
| 8 | `CommitImageIO` |
| 9 | `RemoveVolumeImagesIO` |
| 10 | `ExportImageIO` |
| 15 | `MountImageIO` |
| 16 | `OptimizeFfuImageIO` |
| 17 | `OptimizeImageIO` |
| 18 | `RemountImageIO` |
| 19 | `SplitFfuImageIO` |
| 20 | `SplitImageIO` |
| 21 | `UnmountImageIO` |
| 26 | `AddPackagesIO` |
| 27 | `RemovePackagesIO` |
| 30 | `EnableFeaturesIO` |
| 31 | `DisableFeaturesIO` |
| 32 | `CleanupImageIO` |
| 33 | `AddProvisioningPackageIO` |
| 37 | `AddProvisionedAppxPackagesIO` |
| 38 | `RemoveProvisionedAppxPackagesIO` |
| 60 | `SetKeyboardLayeredDriverIO` |
| 64 | `AddCapabilitiesIO` |
| 68 | `RemoveCapabilitiesIO` |
| 71 | `SetImageEditionIO` |
| 72 | `SetProductKeyIO` |
| 75 | `AddDriversIO` |
| 76 | `RemoveDriversIO` |
| 77 | `ExportDriversIO` |
| 78 | `ImportDriversIO` |
| 79 | `ApplyUnattendIO` |
| 83 | `SetScratchSpaceIO` |
| 84 | `SetTargetPathIO` |
| 86 | `InitiateOSUninstallIO` |
| 87 | `RemoveOSUninstallIO` |
| 88 | `SetOSUninstallWindowIO` |
| 991 | `ConvertImageIO` |
| 992 | `MergeSwmIO` |
| 996 | `SwitchIndexesIO` |
| 998 | `ReplaceFfuFileIO` |
