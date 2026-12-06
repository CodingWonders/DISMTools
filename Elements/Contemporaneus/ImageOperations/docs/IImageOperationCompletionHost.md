# Elements.Contemporaneus.ImageOperations.IImageOperationCompletionHost

Namespace: `Elements.Contemporaneus.ImageOperations`

Source: [Core\IImageOperationCompletionHost.vb](../Core/IImageOperationCompletionHost.vb)

Summary: What image operations can do with the program after they have run: update the project, refresh the mounted images, and so on.

Remarks: The progress panel implements this interface (`ProgressPanel.ProgressPanelCompletionHost`, on top of the real `MainForm` instance) and passes it to `ImageOperation.OnCompletedAsync` and `ImageOperation.ExplainFailure`. Both are called on the UI thread, after all steps have run. Operations never touch `MainForm` directly.

## Properties

| Property | Type | Access | Maps to (MainForm) | Description |
|---|---|---|---|---|
| `RunSucceeded` | Boolean | ReadOnly | — | Whether the whole run succeeded |
| `IsProjectLoaded` | Boolean | ReadOnly | `isProjectLoaded` | Whether a project is loaded |
| `IsOnlineManagement` | Boolean | ReadOnly | `OnlineManagement` | Whether the active installation is being serviced |
| `IsOfflineManagement` | Boolean | ReadOnly | `OfflineManagement` | Whether an offline installation is being serviced |
| `RunsAllBackgroundProcesses` | Boolean | ReadOnly | `RunAllProcs` | Whether all the information of the image is read in the background |
| `ProjectSourceImage` | String | Read/write | `SourceImg` | The image file of the project |
| `ProjectImageIndex` | Integer | Read/write | `ImgIndex` | The index of the image of the project |
| `ProjectMountDir` | String | Read/write | `MountDir` | The mount directory of the project. "N/A" when no image is mounted |
| `ReinitializeCurrentImage` | Boolean | Read/write | `ReinitializeCurImage` | Whether the information of the current image must be read again |
| `IsModified` | Boolean | Read/write | `isModified` | Whether the project has unsaved changes |

## Methods

- `SetBackgroundProcesses(Action, GetImageInfo, GetAdvancedImageInfo)`: sets `bwBackgroundProcessAction`, `bwGetImageInfo` and `bwGetAdvImgInfo`. Actions: 0 for everything, 1 for packages, 2 for features, 3 for AppX packages, 4 for capabilities, 5 for drivers.
- `SetBackgroundProcessAction(Action)`: sets `bwBackgroundProcessAction` only.
- `UpdateProjectProperties(IsMounted, IsReadOnly)`: calls `UpdateProjProperties`.
- `SaveProject()`: calls `SaveDTProj`.
- `LoadProject(ProjectFile, ProjectName)`: calls `LoadDTProj`.
- `RefreshMountedImagesAsync()` (Task): calls `RefreshMountedImagesAsync`.
- `ResetMountedImageState()`: clears the image of the mount dialog and the pending commit operation (`imgCommitOperation`).
- `AppendLog(Text)`: appends text to the log view of the progress panel.
- `HideProgressPanel()`: hides the progress panel, so a dialog can be shown in its place.
- `ShowConversionSuccessDialog()` (Boolean): shows the image conversion success dialog. Returns whether the user wants to see the image in File Explorer.
- `RestartSystem()`: restarts the system in 10 seconds.
