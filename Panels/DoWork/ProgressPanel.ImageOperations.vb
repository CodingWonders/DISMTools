Imports System.ComponentModel
Imports System.Threading
Imports System.Threading.Tasks
Imports DISMTools.Elements
Imports DISMTools.Elements.Contemporaneus.ImageOperations
Imports DISMTools.Utilities.ReportingUtilities

' Contemporaneus WAVE 2: hosting of image operations.
'
' The progress panel plans every requested operation, runs it with the image operation pipeline, and lets it update the
' program when it completes. The operations themselves are in Elements\Contemporaneus\ImageOperations, and are listed
' in ImageOperationRegistry.
Partial Class ProgressPanel

    ''' <summary>
    ''' The steps to run, with optional option overrides. When this list has items, it is used instead of TaskList and OperationNum
    ''' </summary>
    ''' <remarks>Cleared after the operations finish</remarks>
    Public TaskSteps As New List(Of ImageOperationStep)

    ''' <summary>
    ''' The results of the last run. Nothing when it did not get to run
    ''' </summary>
    Public LastRunResult As PipelineResult

    ''' <summary>
    ''' The steps that will run, after adding the prerequisite and follow-up steps of each requested step
    ''' </summary>
    Private PlannedSteps As New List(Of ImageOperationStep)

    ''' <summary>
    ''' The pipeline that runs the planned steps
    ''' </summary>
    Private ReadOnly OperationPipeline As New ImageOperationPipeline()

    ''' <summary>
    ''' Cancelled when the user requests cancellation. Created when the steps are planned and disposed when they finish
    ''' </summary>
    Private OperationCancellation As CancellationTokenSource

    ''' <summary>
    ''' Whether the last run was stopped because the user requested cancellation
    ''' </summary>
    Private OperationWasCancelled As Boolean

    ''' <summary>
    ''' Whether the operation that is running can be interrupted
    ''' </summary>
    Private CurrentOperationSupportsCancellation As Boolean = True

    ''' <summary>
    ''' The index of the last step that started running
    ''' </summary>
    Private LastStartedStepIndex As Integer = -1

    ''' <summary>
    ''' Whether an offline installation is being serviced. Taken from MainForm when the steps are planned
    ''' </summary>
    Private OfflineMgmt As Boolean

    ''' <summary>
    ''' Whether image operations run quietly (/quiet). Taken from MainForm when the steps are planned
    ''' </summary>
    Private QuietOperations As Boolean

    ''' <summary>
    ''' Whether the computer must never restart automatically, even when image operations run quietly. Taken from MainForm when the steps are planned
    ''' </summary>
    Private SystemNoRestart As Boolean

    ''' <summary>
    ''' The modular operations that succeeded (or were skipped) in the last run, in order, with their results. Their completion hooks run when the run finishes
    ''' </summary>
    Private CompletedOperations As New List(Of KeyValuePair(Of ImageOperation, ImageOperationResult))

    ''' <summary>
    ''' The last modular operation that failed in the last run. It is asked to explain the failure
    ''' </summary>
    Private LastFailedOperation As ImageOperation

    ''' <summary>
    ''' Whether the changes made in this run are recorded in the change history of the project. Worked out when the steps are planned
    ''' </summary>
    Private RecordsImageChanges As Boolean

    ''' <summary>
    ''' The GUID of this run. Changes made in the same run share it
    ''' </summary>
    Private ChangeRunId As Guid = Guid.Empty

    ''' <summary>
    ''' The image of the project, as it is while the steps run: the image file, its index and its mount directory. Updated when a step mounts or unmounts the image
    ''' </summary>
    Private ChangeImageFile As String = ""
    Private ChangeImageIndex As Integer
    Private ChangeMountDir As String = ""

#Region "Reporters"

    Private Event AllTasksLogReported(AllTasksMessage As String)
    Private Event CurrTaskLogReported(CurrTaskMessage As String)
    Private Event LogActivityReported(LogMessage As String)

    Private Sub OnAllTasksLogReported(AllTasksMessage As String) Handles Me.AllTasksLogReported
        UiThread.RunOnUi(Me, Sub() allTasks.Text = AllTasksMessage)
    End Sub

    Private Sub OnCurrTaskLogReported(CurrTaskMessage As String) Handles Me.CurrTaskLogReported
        UiThread.RunOnUi(Me, Sub() currentTask.Text = CurrTaskMessage)
    End Sub

    Private Sub OnLogActivityReported(LogMessage As String) Handles Me.LogActivityReported
        UiThread.RunOnUi(Me, Sub() LogView.AppendText(LogMessage))
    End Sub

    Private Sub ReportAllTasks(AllTasksMessage As String)
        RaiseEvent AllTasksLogReported(AllTasksMessage)
    End Sub

    Private Sub ReportCurrTask(CurrTaskMessage As String)
        RaiseEvent CurrTaskLogReported(CurrTaskMessage)
    End Sub

    Private Sub ReportLogActivity(LogMessage As String)
        RaiseEvent LogActivityReported(LogMessage)
    End Sub

    ''' <summary>
    ''' Shows numeric progress of the current task in the current task progress bar, and the matching progress in the all-tasks progress bar
    ''' </summary>
    Private Sub ReportOperationProgress(Value As Integer, Maximum As Integer)
        If Maximum < 1 Then Exit Sub
        Dim stepFraction As Double = Math.Max(0, Math.Min(Value, Maximum)) / Maximum
        UiThread.RunOnUi(Me, Sub()
                                 ' Modular operations always report on the same scale, so the maximum only changes when a step starts
                                 If CurrentPB.Maximum <> Maximum Then CurrentPB.Maximum = Maximum
                                 CurrentPB.Value = Math.Max(0, Math.Min(Value, Maximum))
                                 UpdateOverallProgress(stepFraction)
                             End Sub)
    End Sub

    ''' <summary>
    ''' How many units of the all-tasks progress bar each planned step owns. This is the scale the current task progress
    ''' bar uses, so both bars show the same value when a single step runs, and the all-tasks bar moves as smoothly as the
    ''' current task bar
    ''' </summary>
    Private Const StepProgressUnits As Integer = ImageOperation.ProgressScale

    ''' <summary>
    ''' Moves the all-tasks progress bar forward to the progress of the step that is running. Called on the UI thread
    ''' </summary>
    ''' <param name="StepFraction">How much of the step that is running has been done, from 0 to 1</param>
    ''' <remarks>
    ''' Each planned step owns an equal part of the bar (StepProgressUnits units of AllPB.Maximum, which is the number of
    ''' planned steps times StepProgressUnits). The bar follows the step that is running, also when its progress goes back (for
    ''' example, when DISM starts a new progress bar), but never goes below the start of that step
    ''' </remarks>
    Private Sub UpdateOverallProgress(StepFraction As Double)
        Dim stepIndex As Integer = Math.Max(0, LastStartedStepIndex)
        Dim overallValue As Integer = CInt(Math.Round((stepIndex + Math.Max(0, Math.Min(1, StepFraction))) * StepProgressUnits))
        overallValue = Math.Min(overallValue, AllPB.Maximum)
        overallValue = Math.Max(overallValue, Math.Min(stepIndex * StepProgressUnits, AllPB.Maximum))
        If overallValue <> AllPB.Value Then AllPB.Value = overallValue
    End Sub

    ''' <summary>
    ''' Switches the current task progress bar between a marquee and blocks
    ''' </summary>
    Private Sub ReportOperationProgressStyle(Indeterminate As Boolean)
        UiThread.RunOnUi(Me, Sub() CurrentPB.Style = If(Indeterminate, ProgressBarStyle.Marquee, ProgressBarStyle.Blocks))
    End Sub

    Private Function CancellationText(ItemKey As String) As String
        Return LocalizationService.ForSection("Progress.Cancellation")(ItemKey)
    End Function

#End Region

#Region "Host services"

    ''' <summary>
    ''' Runs a process on behalf of a modular operation and returns its exit code
    ''' </summary>
    ''' <remarks>This uses RunProcess, so processes get output redirection and a console window when debugging</remarks>
    Private Function RunProcessForOperation(FilePath As String, CommandArguments As String, WorkingDirectory As String, DoNotRedirect As Boolean, Cancellation As CancellationToken, ProgressReporter As Action(Of Double)) As Integer
        ' RunProcess does not set an exit code when the process cannot be started. Do not report a success in that case
        DismExitCode = -1
        RunProcess(FilePath, CommandArguments, WorkingDirectory, DoNotRedirect, Cancellation, ProgressReporter)
        Return DismExitCode
    End Function

    ''' <summary>
    ''' Shows a message box on behalf of a modular operation
    ''' </summary>
    Private Function PromptForOperation(Prompt As String, Buttons As MsgBoxStyle, Title As String) As MsgBoxResult
        Return UiThread.MsgBoxOnUi(Me, Prompt, Buttons, Title)
    End Function

    ''' <summary>
    ''' Attaches the reporters, the process executor, and the other services of this panel to an operation
    ''' </summary>
    ''' <param name="Operation">The operation to attach the host to</param>
    Private Sub AttachOperationHost(Operation As ImageOperation)
        Operation.LogAllTasksReporter = AddressOf ReportAllTasks
        Operation.LogCurrTaskReporter = AddressOf ReportCurrTask
        Operation.LogActivityReporter = AddressOf ReportLogActivity
        Operation.ProgressReporter = AddressOf ReportOperationProgress
        Operation.ProgressStyleReporter = AddressOf ReportOperationProgressStyle
        Operation.ProcessExecutor = AddressOf RunProcessForOperation
        Operation.MessagePrompter = AddressOf PromptForOperation
        If OperationCancellation IsNot Nothing Then
            Operation.Cancellation = OperationCancellation.Token
        Else
            Operation.Cancellation = CancellationToken.None
        End If
    End Sub

#End Region

#Region "Options"

    ''' <summary>
    ''' Builds the options that every modular operation receives
    ''' </summary>
    ''' <param name="TargetImage">The mount directory, quoted when needed</param>
    Private Function BuildCommonOptions(TargetImage As String) As Dictionary(Of String, Object)
        Return New Dictionary(Of String, Object) From {
            {CommonOptionKeys.DismProgram, DismProgram},
            {CommonOptionKeys.DismVersionChecker, DismVersionChecker},
            {CommonOptionKeys.BaseArgs, BckArgs},
            {CommonOptionKeys.TargetImage, TargetImage},
            {CommonOptionKeys.MountDir, MountDir},
            {CommonOptionKeys.MountString, mntString},
            {CommonOptionKeys.OnlineMgmt, OnlineMgmt},
            {CommonOptionKeys.OfflineMgmt, OfflineMgmt},
            {CommonOptionKeys.ImageVersion, ImgVersion},
            {CommonOptionKeys.IsDebugged, IsDebugged},
            {CommonOptionKeys.LogLevel, LogLevel},
            {CommonOptionKeys.AutoLogs, AutoLogs},
            {CommonOptionKeys.LogPath, LogPath},
            {CommonOptionKeys.QuietOperations, QuietOperations},
            {CommonOptionKeys.NoRestart, SystemNoRestart}
        }
    End Function

    ''' <summary>
    ''' Maps the public fields of this panel to the options of a modular operation
    ''' </summary>
    ''' <param name="OperationNumber">The operation number</param>
    ''' <returns>The options of the operation. Lists are copied, so each step has its own items</returns>
    Private Function BuildOperationOptions(OperationNumber As Integer) As Dictionary(Of String, Object)
        ' Regions are not allowed inside methods in VB 11, so cases are grouped with comments
        Select Case OperationNumber
            ' --- Project Management
            Case 0
                Return New Dictionary(Of String, Object) From {
                    {CreateProjectIO.OptionProjectName, projName},
                    {CreateProjectIO.OptionProjectPath, projPath}
                }
            ' --- Image File Management
            Case 1
                Return New Dictionary(Of String, Object) From {
                    {AppendImageIO.OptionSourceDir, AppendixSourceDir},
                    {AppendImageIO.OptionDestinationImage, AppendixDestinationImage},
                    {AppendImageIO.OptionName, AppendixName},
                    {AppendImageIO.OptionDescription, AppendixDescription},
                    {AppendImageIO.OptionWimScriptConfig, AppendixWimScriptConfig},
                    {AppendImageIO.OptionUseWimBoot, AppendixUseWimBoot},
                    {AppendImageIO.OptionBootable, AppendixBootable},
                    {AppendImageIO.OptionCheckIntegrity, AppendixCheckIntegrity},
                    {AppendImageIO.OptionVerify, AppendixVerify},
                    {AppendImageIO.OptionReparsePointFix, AppendixReparsePt},
                    {AppendImageIO.OptionExtendedAttributes, AppendixCaptureExtendedAttribs}
                }
            Case 2
                Return New Dictionary(Of String, Object) From {
                    {ApplyFfuImageIO.OptionSourceImg, FFUApplicationSourceImg},
                    {ApplyFfuImageIO.OptionDestinationDrive, FFUApplicationDestDrive},
                    {ApplyFfuImageIO.OptionSfuPattern, FFUApplicationSFUPattern}
                }
            Case 3
                Return New Dictionary(Of String, Object) From {
                    {ApplyImageIO.OptionSourceImg, ApplicationSourceImg},
                    {ApplyImageIO.OptionIndex, ApplicationIndex},
                    {ApplyImageIO.OptionDestinationDir, ApplicationDestDir},
                    {ApplyImageIO.OptionCheckIntegrity, ApplicationCheckInt},
                    {ApplyImageIO.OptionVerify, ApplicationVerify},
                    {ApplyImageIO.OptionReparsePointFix, ApplicationReparsePt},
                    {ApplyImageIO.OptionSwmPattern, ApplicationSWMPattern},
                    {ApplyImageIO.OptionValidateForTrustedDesktop, ApplicationValidateForTD},
                    {ApplyImageIO.OptionUseWimBoot, ApplicationUseWimBoot},
                    {ApplyImageIO.OptionCompactMode, ApplicationCompactMode},
                    {ApplyImageIO.OptionExtendedAttributes, ApplicationUseExtAttr}
                }
            Case 5
                Return New Dictionary(Of String, Object) From {
                    {CaptureFfuImageIO.OptionSourceDrive, FFUCaptureSourceDrive},
                    {CaptureFfuImageIO.OptionDestinationImage, FFUCaptureDestinationFfuImage},
                    {CaptureFfuImageIO.OptionName, FFUCaptureName},
                    {CaptureFfuImageIO.OptionDescription, FFUCaptureDescription},
                    {CaptureFfuImageIO.OptionCompressType, FFUCaptureCompressType}
                }
            Case 6
                Return New Dictionary(Of String, Object) From {
                    {CaptureImageIO.OptionSourceDir, CaptureSourceDir},
                    {CaptureImageIO.OptionDestinationImage, CaptureDestinationImage},
                    {CaptureImageIO.OptionName, CaptureName},
                    {CaptureImageIO.OptionDescription, CaptureDescription},
                    {CaptureImageIO.OptionWimScriptConfig, CaptureWimScriptConfig},
                    {CaptureImageIO.OptionCompressType, CaptureCompressType},
                    {CaptureImageIO.OptionBootable, CaptureBootable},
                    {CaptureImageIO.OptionCheckIntegrity, CaptureCheckIntegrity},
                    {CaptureImageIO.OptionVerify, CaptureVerify},
                    {CaptureImageIO.OptionReparsePointFix, CaptureReparsePt},
                    {CaptureImageIO.OptionUseWimBoot, CaptureUseWimBoot},
                    {CaptureImageIO.OptionExtendedAttributes, CaptureExtendedAttributes}
                }
            Case 7
                ' This operation only uses the common options
                Return New Dictionary(Of String, Object)
            Case 8
                Dim commitOptions As New Dictionary(Of String, Object) From {
                    {CommitImageIO.OptionImageFile, ""},
                    {CommitImageIO.OptionFfuMountDiskPath, ""},
                    {CommitImageIO.OptionImageName, ""},
                    {CommitImageIO.OptionImageDescription, ""}
                }
                If ReferenceImage IsNot Nothing Then
                    commitOptions(CommitImageIO.OptionImageFile) = ReferenceImage.ImageFile
                    commitOptions(CommitImageIO.OptionImageName) = ReferenceImage.ImageName
                    commitOptions(CommitImageIO.OptionImageDescription) = ReferenceImage.ImageDescription
                    If ReferenceImage.FFUInfo IsNot Nothing Then commitOptions(CommitImageIO.OptionFfuMountDiskPath) = ReferenceImage.FFUInfo.MountDiskPath
                End If
                Return commitOptions
            Case 9
                ' When the image file must be unmounted first, the caller queues the unmount step (see QueueVolumeImageRemoval)
                Return New Dictionary(Of String, Object) From {
                    {RemoveVolumeImagesIO.OptionSourceImg, imgIndexDeletionSourceImg},
                    {RemoveVolumeImagesIO.OptionImageNames, New List(Of String)(imgIndexDeletionNames)},
                    {RemoveVolumeImagesIO.OptionCheckIntegrity, imgIndexDeletionIntCheck}
                }
            Case 10
                Return New Dictionary(Of String, Object) From {
                    {ExportImageIO.OptionSourceImage, imgExportSourceImage},
                    {ExportImageIO.OptionSourceIndex, imgExportSourceIndex},
                    {ExportImageIO.OptionDestinationImage, imgExportDestinationImage},
                    {ExportImageIO.OptionUseCustomName, imgExportDestinationUseCustomName},
                    {ExportImageIO.OptionDestinationName, imgExportDestinationName},
                    {ExportImageIO.OptionCompressType, imgExportCompressType},
                    {ExportImageIO.OptionBootable, imgExportMarkBootable},
                    {ExportImageIO.OptionUseWimBoot, imgExportUseWimBoot},
                    {ExportImageIO.OptionCheckIntegrity, imgExportCheckIntegrity}
                }
            Case 15
                Return New Dictionary(Of String, Object) From {
                    {MountImageIO.OptionSourceImg, SourceImg},
                    {MountImageIO.OptionImgIndex, ImgIndex},
                    {MountImageIO.OptionIsReadOnly, isReadOnly},
                    {MountImageIO.OptionIsOptimized, isOptimized},
                    {MountImageIO.OptionIsIntegrityTested, isIntegrityTested}
                }
            Case 16
                Return New Dictionary(Of String, Object) From {
                    {OptimizeFfuImageIO.OptionSource, FFUOptimizationSource},
                    {OptimizeFfuImageIO.OptionPartitionNumber, FFUOptimizationCustomPartitionNum}
                }
            Case 17
                Return New Dictionary(Of String, Object) From {
                    {OptimizeImageIO.OptionSource, OptimizationSource},
                    {OptimizeImageIO.OptionMode, OptimizationMode}
                }
            Case 18
                Return New Dictionary(Of String, Object) From {
                    {RemountImageIO.OptionIsReadOnly, remountisReadOnly}
                }
            Case 19
                Return New Dictionary(Of String, Object) From {
                    {SplitFfuImageIO.OptionSourceFile, SFUSplitSourceFile},
                    {SplitFfuImageIO.OptionFileSize, SFUSplitFileSize},
                    {SplitFfuImageIO.OptionTargetFile, SFUSplitTargetFile},
                    {SplitFfuImageIO.OptionCheckIntegrity, SFUSplitCheckIntegrity}
                }
            Case 20
                Return New Dictionary(Of String, Object) From {
                    {SplitImageIO.OptionSourceFile, SWMSplitSourceFile},
                    {SplitImageIO.OptionFileSize, SWMSplitFileSize},
                    {SplitImageIO.OptionTargetFile, SWMSplitTargetFile},
                    {SplitImageIO.OptionCheckIntegrity, SWMSplitCheckIntegrity}
                }
            Case 21
                ' When the image to unmount is not the one mounted in the project, use the other mount directory
                Return New Dictionary(Of String, Object) From {
                    {UnmountImageIO.OptionUnmountDir, If(UMountLocalDir, MountDir, RandomMountDir)},
                    {UnmountImageIO.OptionUnmountOperation, UMountOp},
                    {UnmountImageIO.OptionCheckIntegrity, CheckImgIntegrity},
                    {UnmountImageIO.OptionAppend, SaveToNewIndex},
                    {UnmountImageIO.OptionImgIndex, UMountImgIndex}
                }
            ' --- Package/Feature Management
            Case 26
                Return New Dictionary(Of String, Object) From {
                    {AddPackagesIO.OptionSource, pkgSource},
                    {AddPackagesIO.OptionAdditionMode, pkgAdditionOp},
                    {AddPackagesIO.OptionPackages, New List(Of String)(pkgs)},
                    {AddPackagesIO.OptionIgnoreApplicabilityChecks, pkgIgnoreApplicabilityChecks},
                    {AddPackagesIO.OptionPreventIfPendingOnline, pkgPreventIfPendingOnline},
                    {AddPackagesIO.OptionCommit, pkgAdditionCommit}
                }
            Case 27
                Return New Dictionary(Of String, Object) From {
                    {RemovePackagesIO.OptionRemovalMode, pkgRemovalOp},
                    {RemovePackagesIO.OptionPackageNames, New List(Of String)(pkgRemovalNames)},
                    {RemovePackagesIO.OptionPackageFiles, New List(Of String)(pkgRemovalFiles)}
                }
            Case 30
                Return New Dictionary(Of String, Object) From {
                    {EnableFeaturesIO.OptionFeatureNames, New List(Of String)(featEnablementNames)},
                    {EnableFeaturesIO.OptionUseParentPackage, featisParentPkgNameUsed},
                    {EnableFeaturesIO.OptionParentPackageName, featParentPkgName},
                    {EnableFeaturesIO.OptionUseSource, featisSourceSpecified},
                    {EnableFeaturesIO.OptionSource, featSource},
                    {EnableFeaturesIO.OptionOnlyUseSourceWhenNeeded, featEnablementOnlyUseSourceWhenNeeded},
                    {EnableFeaturesIO.OptionFeaturesRequiringSource, If(featEnablementRequiredSources Is Nothing, New List(Of String), New List(Of String)(featEnablementRequiredSources))},
                    {EnableFeaturesIO.OptionEnableAllParents, featParentIsEnabled},
                    {EnableFeaturesIO.OptionContactWindowsUpdate, featContactWindowsUpdate},
                    {EnableFeaturesIO.OptionCommit, featEnablementCommit}
                }
            Case 31
                ' featDisablementRemoveManifest is True when the payload must be kept, so it is inverted here
                Return New Dictionary(Of String, Object) From {
                    {DisableFeaturesIO.OptionFeatureNames, New List(Of String)(featDisablementNames)},
                    {DisableFeaturesIO.OptionUseParentPackage, featDisablementParentPkgUsed},
                    {DisableFeaturesIO.OptionParentPackageName, featDisablementParentPkg},
                    {DisableFeaturesIO.OptionRemovePayload, Not featDisablementRemoveManifest}
                }
            Case 32
                Return New Dictionary(Of String, Object) From {
                    {CleanupImageIO.OptionCleanupTask, CleanupTask},
                    {CleanupImageIO.OptionHideServicePacks, CleanupHideSP},
                    {CleanupImageIO.OptionResetBase, ResetCompBase},
                    {CleanupImageIO.OptionDeferOperations, DeferCleanupOps},
                    {CleanupImageIO.OptionUseRepairSource, UseCompRepairSource},
                    {CleanupImageIO.OptionRepairSource, ComponentRepairSource},
                    {CleanupImageIO.OptionLimitWindowsUpdateAccess, LimitWUAccess}
                }
            ' --- Provisioning Package Management
            Case 33
                Return New Dictionary(Of String, Object) From {
                    {AddProvisioningPackageIO.OptionPackagePath, ppkgAdditionPackagePath},
                    {AddProvisioningPackageIO.OptionCatalogPath, ppkgAdditionCatalogPath},
                    {AddProvisioningPackageIO.OptionCommit, ppkgAdditionCommit}
                }
            ' --- AppX Package Management
            Case 37
                Return New Dictionary(Of String, Object) From {
                    {AddProvisionedAppxPackagesIO.OptionPackages, New List(Of AppxPackage)(appxAdditionPackageList)},
                    {AddProvisionedAppxPackagesIO.OptionUseLicenseFile, appxAdditionUseLicenseFile},
                    {AddProvisionedAppxPackagesIO.OptionLicenseFile, appxAdditionLicenseFile},
                    {AddProvisionedAppxPackagesIO.OptionUseCustomDataFile, appxAdditionUseCustomDataFile},
                    {AddProvisionedAppxPackagesIO.OptionCustomDataFile, appxAdditionCustomDataFile},
                    {AddProvisionedAppxPackagesIO.OptionUseAllRegions, appxAdditionUseAllRegions},
                    {AddProvisionedAppxPackagesIO.OptionRegions, appxAdditionRegions},
                    {AddProvisionedAppxPackagesIO.OptionCommit, appxAdditionCommit}
                }
            Case 38
                Return New Dictionary(Of String, Object) From {
                    {RemoveProvisionedAppxPackagesIO.OptionPackageNames, New List(Of String)(appxRemovalPackages)},
                    {RemoveProvisionedAppxPackagesIO.OptionDisplayNames, New List(Of String)(appxRemovalPkgNames)}
                }
            ' --- Language Management
            Case 60
                Return New Dictionary(Of String, Object) From {
                    {SetKeyboardLayeredDriverIO.OptionCurrentDriverType, currentKeybLayeredDriverType},
                    {SetKeyboardLayeredDriverIO.OptionNewDriverType, KeyboardLayeredDriverType}
                }
            ' --- Capability Management
            Case 64
                Return New Dictionary(Of String, Object) From {
                    {AddCapabilitiesIO.OptionCapabilityIds, New List(Of String)(capAdditionIds)},
                    {AddCapabilitiesIO.OptionUseSource, capAdditionUseSource},
                    {AddCapabilitiesIO.OptionSource, capAdditionSource},
                    {AddCapabilitiesIO.OptionLimitWindowsUpdateAccess, capAdditionLimitWUAccess},
                    {AddCapabilitiesIO.OptionCommit, capAdditionCommit}
                }
            Case 68
                Return New Dictionary(Of String, Object) From {
                    {RemoveCapabilitiesIO.OptionCapabilityIds, New List(Of String)(capRemovalIds)}
                }
            ' --- Edition Management
            Case 71
                Return New Dictionary(Of String, Object) From {
                    {SetImageEditionIO.OptionNewEdition, imgEditionNewEdition},
                    {SetImageEditionIO.OptionCopyEula, imgEditionCopyEula},
                    {SetImageEditionIO.OptionEulaDestination, imgEditionEulaDestination},
                    {SetImageEditionIO.OptionAcceptEula, imgEditionAcceptEula},
                    {SetImageEditionIO.OptionProductKey, imgEditionEditionKey}
                }
            Case 72
                Return New Dictionary(Of String, Object) From {
                    {SetProductKeyIO.OptionProductKey, pkSetNewProductKey}
                }
            ' --- Driver Management
            Case 75
                Return New Dictionary(Of String, Object) From {
                    {AddDriversIO.OptionDriverPackages, New List(Of String)(drvAdditionPkgs)},
                    {AddDriversIO.OptionRecursiveFolders, New List(Of String)(drvAdditionFolderRecursiveScan)},
                    {AddDriversIO.OptionDriverPackSources, New List(Of Elements.DriverPacks.DriverPackSource)(drvAdditionPackSources)},
                    {AddDriversIO.OptionForceUnsigned, drvAdditionForceUnsigned},
                    {AddDriversIO.OptionCommit, drvAdditionCommit}
                }
            Case 76
                Return New Dictionary(Of String, Object) From {
                    {RemoveDriversIO.OptionDriverPackages, New List(Of String)(drvRemovalPkgs)},
                    {RemoveDriversIO.OptionAllDrivers, AllDrivers}
                }
            Case 77
                Return New Dictionary(Of String, Object) From {
                    {ExportDriversIO.OptionTarget, drvExportTarget},
                    {ExportDriversIO.OptionExportAll, drvExportAllDrvs},
                    {ExportDriversIO.OptionClassNames, If(drvExportSpecificClassNames Is Nothing, New List(Of String), New List(Of String)(drvExportSpecificClassNames))},
                    {ExportDriversIO.OptionOrganizeByClass, drvExportOrganizeClassNameExports},
                    {ExportDriversIO.OptionWindows7Mode, drvExportWin7Mode},
                    {ExportDriversIO.OptionAllDrivers, AllDrivers}
                }
            Case 78
                Return New Dictionary(Of String, Object) From {
                    {ImportDriversIO.OptionSourceType, ImportSourceInt},
                    {ImportDriversIO.OptionSourceImage, DrvImport_SourceImage},
                    {ImportDriversIO.OptionSourceDisk, DrvImport_SourceDisk}
                }
            ' --- Unattended Answer File Management
            Case 79
                Return New Dictionary(Of String, Object) From {
                    {ApplyUnattendIO.OptionUnattendFile, UnattendedFile},
                    {ApplyUnattendIO.OptionCopyToSysprep, UnattendedCopyToSysprep}
                }
            ' --- Windows PE Management
            Case 83
                Return New Dictionary(Of String, Object) From {
                    {SetScratchSpaceIO.OptionScratchSpace, peNewScratchSpace}
                }
            Case 84
                Return New Dictionary(Of String, Object) From {
                    {SetTargetPathIO.OptionTargetPath, peNewTargetPath}
                }
            ' --- OS Uninstall Management
            Case 86, 87
                ' These operations only use the common options
                Return New Dictionary(Of String, Object)
            Case 88
                Return New Dictionary(Of String, Object) From {
                    {SetOSUninstallWindowIO.OptionDays, osUninstDayCount}
                }
            ' --- Miscellaneous DISMTools Tasks
            Case 991
                Return New Dictionary(Of String, Object) From {
                    {ConvertImageIO.OptionSourceImage, imgSrcFile},
                    {ConvertImageIO.OptionIndex, imgConversionIndex},
                    {ConvertImageIO.OptionDestinationImage, imgDestFile},
                    {ConvertImageIO.OptionMode, imgConversionMode}
                }
            Case 992
                Return New Dictionary(Of String, Object) From {
                    {MergeSwmIO.OptionSourceImage, imgSwmSource},
                    {MergeSwmIO.OptionIndex, imgMergerIndex},
                    {MergeSwmIO.OptionDestinationImage, imgWimDestination}
                }
            Case 996
                Return New Dictionary(Of String, Object) From {
                    {SwitchIndexesIO.OptionSourceImg, SwitchSourceImg},
                    {SwitchIndexesIO.OptionTargetMountDir, SwitchTarget},
                    {SwitchIndexesIO.OptionSourceIndex, SwitchSourceIndex},
                    {SwitchIndexesIO.OptionTargetIndex, SwitchTargetIndex},
                    {SwitchIndexesIO.OptionTargetIndexName, SwitchTargetIndexName},
                    {SwitchIndexesIO.OptionCommitSourceIndex, SwitchCommitSourceIndex},
                    {SwitchIndexesIO.OptionMountAsReadOnly, SwitchMountAsReadOnly}
                }
            Case 998
                Return New Dictionary(Of String, Object) From {
                    {ReplaceFfuFileIO.OptionSourceFfu, FFUReplaceSourceFFU},
                    {ReplaceFfuFileIO.OptionDestinationFfu, FFUReplaceDestinationFFU}
                }
        End Select
        Return New Dictionary(Of String, Object)
    End Function

    Private Shared Sub MergeOptions(Target As Dictionary(Of String, Object), Source As Dictionary(Of String, Object))
        If Source Is Nothing Then Exit Sub
        For Each optionPair As KeyValuePair(Of String, Object) In Source
            Target(optionPair.Key) = optionPair.Value
        Next
    End Sub

    Private Function GetTargetImageForOperations() As String
        If MountDir <> "" Then Return GetTargetImage()
        Return ""
    End Function

    ''' <summary>
    ''' Creates a modular operation for a step and gives it its options
    ''' </summary>
    ''' <param name="StepToRun">The step</param>
    ''' <param name="TargetImage">The mount directory, quoted when needed</param>
    ''' <returns>The configured operation, or Nothing if the step has no modular implementation</returns>
    Private Function CreateConfiguredOperation(StepToRun As ImageOperationStep, TargetImage As String) As ImageOperation
        Dim operation As ImageOperation = ImageOperationRegistry.Create(StepToRun.OperationNumber)
        If operation Is Nothing Then Return Nothing
        Dim operationOptions As Dictionary(Of String, Object) = BuildCommonOptions(TargetImage)
        MergeOptions(operationOptions, BuildOperationOptions(StepToRun.OperationNumber))
        MergeOptions(operationOptions, StepToRun.OptionOverrides)
        operation.OperationOptions = operationOptions
        Return operation
    End Function

#End Region

#Region "Planning and running"

    ''' <summary>
    ''' Gets the steps requested by the caller: TaskSteps, TaskList, or OperationNum, in that order of preference
    ''' </summary>
    Private Function GetRequestedSteps() As List(Of ImageOperationStep)
        Dim requestedSteps As New List(Of ImageOperationStep)
        If TaskSteps IsNot Nothing AndAlso TaskSteps.Count > 0 Then
            requestedSteps.AddRange(TaskSteps)
        ElseIf TaskList IsNot Nothing AndAlso TaskList.Count >= 2 Then
            For Each operationNumber As Integer In TaskList
                requestedSteps.Add(New ImageOperationStep(operationNumber))
            Next
        Else
            requestedSteps.Add(New ImageOperationStep(CInt(OperationNum)))
        End If
        Return requestedSteps
    End Function

    ''' <summary>
    ''' Queues an operation in the task list and, when requested, a step that saves changes to the image afterwards. Called by the dialogs before showing the panel
    ''' </summary>
    ''' <param name="OperationNumber">The operation number</param>
    ''' <param name="SaveChangesAfterwards">Whether to queue a commit step (8) after the operation, in the same group</param>
    Public Sub QueueOperation(OperationNumber As Integer, Optional SaveChangesAfterwards As Boolean = False)
        TaskSteps.Clear()
        TaskSteps.Add(New ImageOperationStep(OperationNumber))
        If SaveChangesAfterwards Then TaskSteps.Add(ImageOperationStep.CreateSaveChangesStep())
        DynaLog.LogMessage("Queued operation " & OperationNumber & If(SaveChangesAfterwards, ", followed by a step that saves changes", "") & ".")
    End Sub

    ''' <summary>
    ''' Queues the removal of volume images (9) and, when the image file is mounted, an unmount step before it. Called by the volume image deletion dialog before showing the panel
    ''' </summary>
    ''' <remarks>
    ''' Uses the fields the dialog sets: imgIndexDeletionUnmount, MountDir, UMountOp and UMountImgIndex. The unmount step stops
    ''' the run if it fails, and shares the group of the removal
    ''' </remarks>
    Public Sub QueueVolumeImageRemoval()
        TaskSteps.Clear()
        If imgIndexDeletionUnmount Then
            TaskSteps.Add(New ImageOperationStep(21, New Dictionary(Of String, Object) From {
                                                     {UnmountImageIO.OptionUnmountDir, MountDir},
                                                     {UnmountImageIO.OptionUnmountOperation, UMountOp},
                                                     {UnmountImageIO.OptionCheckIntegrity, False},
                                                     {UnmountImageIO.OptionAppend, False},
                                                     {UnmountImageIO.OptionImgIndex, UMountImgIndex}
                                                 }, False))
        End If
        Dim removalStep As New ImageOperationStep(9)
        removalStep.JoinsPreviousGroup = True
        TaskSteps.Add(removalStep)
        DynaLog.LogMessage("Queued the removal of volume images" & If(imgIndexDeletionUnmount, ", after unmounting the image file", "") & ".")
    End Sub

    ''' <summary>
    ''' Plans the steps to run and sets up the task count, the progress bars, and cancellation. Called when the panel loads, on the UI thread
    ''' </summary>
    Private Sub PlanImageOperations()
        DynaLog.LogMessage("Planning image operations...")
        OperationWasCancelled = False
        CompletedOperations.Clear()
        LastFailedOperation = Nothing
        LastRunResult = Nothing
        LastStartedStepIndex = -1
        OfflineMgmt = MainForm.OfflineManagement
        QuietOperations = MainForm.QuietOperations
        SystemNoRestart = MainForm.SysNoRestart
        DynaLog.LogMessage("- Run image operations quietly? " & If(QuietOperations, "Yes", "No") & ". Never restart automatically? " & If(SystemNoRestart, "Yes", "No"))
        PlanImageChangeRecording()
        If OperationCancellation IsNot Nothing Then OperationCancellation.Dispose()
        OperationCancellation = New CancellationTokenSource()

        OperationPipeline.OperationFactory = Function(StepToPlan As ImageOperationStep) CreateConfiguredOperation(StepToPlan, GetTargetImageForOperations())
        OperationPipeline.StepRunner = AddressOf RunStep
        OperationPipeline.StepStartedReporter = AddressOf OnPipelineStepStarted
        OperationPipeline.StepFinishedReporter = AddressOf OnPipelineStepFinished

        Dim requestedSteps As List(Of ImageOperationStep) = GetRequestedSteps()
        ' Steps queued on behalf of the step before them (such as saving changes) do not make a task list of their own
        Dim requestedGroups As Integer = 0
        For idx As Integer = 0 To requestedSteps.Count - 1
            If idx = 0 OrElse Not requestedSteps(idx).JoinsPreviousGroup Then requestedGroups += 1
        Next
        If requestedGroups >= 2 Then
            OperationNum = 1000
        ElseIf TaskSteps IsNot Nothing AndAlso TaskSteps.Count >= 1 Then
            OperationNum = requestedSteps(0).OperationNumber
        End If
        PlannedSteps = OperationPipeline.Expand(requestedSteps)
        DynaLog.LogMessage("Requested steps: " & requestedSteps.Count & ". Planned steps: " & PlannedSteps.Count)
        For Each plannedStep As ImageOperationStep In PlannedSteps
            DynaLog.LogMessage("- " & plannedStep.ToString() & If(ImageOperationRegistry.IsRegistered(plannedStep.OperationNumber), "", " (not registered)"))
        Next

        If PlannedSteps.Count >= 2 Then
            taskCount = PlannedSteps.Count
            AllPB.Maximum = PlannedSteps.Count * StepProgressUnits
            taskCountLbl.Text = LocalizationService.ForSection("Progress").Format("TaskCount.Label", PlannedSteps.Count)
        Else
            ' A single step
            taskCount = 1
            AllPB.Maximum = StepProgressUnits
            taskCountLbl.Text = LocalizationService.ForSection("Progress.GetTasks").Format("Tasks.Label", 1)
            CenterToParent()
        End If

        ' Image operations can be cancelled
        Cancel_Button.Text = LocalizationService.ForSection("Progress")("Cancel.Button")
        Cancel_Button.Enabled = True
        Cancel_Button.Visible = True
    End Sub

    ''' <summary>
    ''' Runs the planned steps. Called by the background worker
    ''' </summary>
    Private Sub RunImageOperationPipeline()
        Dim pipelineToken As CancellationToken = CancellationToken.None
        If OperationCancellation IsNot Nothing Then pipelineToken = OperationCancellation.Token
        Dim runResult As PipelineResult = OperationPipeline.Run(PlannedSteps, pipelineToken)
        LastRunResult = runResult
        OperationWasCancelled = runResult.WasCancelled
        IsSuccessful = runResult.IsSuccessful
        ' Show the explanation of the error that made the run fail, not the error level of the last step
        If Not IsSuccessful AndAlso Not OperationWasCancelled AndAlso runResult.LastFailedResult IsNot Nothing AndAlso runResult.LastFailedResult.ExitCode <> -1 Then
            errCode = ImageOperation.FormatErrorCode(runResult.LastFailedResult.ExitCode)
        End If
        DynaLog.LogMessage("Are overall tasks successful? " & If(IsSuccessful, "Yes", "No"))
    End Sub

    ''' <summary>
    ''' Cleans up after the planned steps have run. Called when the background worker completes, on the UI thread
    ''' </summary>
    Private Sub FinishImageOperationPipeline()
        TaskSteps.Clear()
        PlannedSteps = New List(Of ImageOperationStep)
        CurrentOperationSupportsCancellation = True
        If OperationCancellation IsNot Nothing Then
            OperationCancellation.Dispose()
            OperationCancellation = Nothing
        End If
        Cancel_Button.Enabled = True
    End Sub

    ''' <summary>
    ''' Runs a step with the image operation registered for its operation number
    ''' </summary>
    Private Function RunStep(StepToRun As ImageOperationStep) As ImageOperationResult
        If ImageOperationRegistry.IsRegistered(StepToRun.OperationNumber) Then Return RunModularOperation(StepToRun)
        DynaLog.LogMessage("Operation " & StepToRun.OperationNumber & " is not registered. It will not run.")
        Return ImageOperationResult.Failed(New NotSupportedException("Operation " & StepToRun.OperationNumber & " is not registered."))
    End Function

    ''' <summary>
    ''' Runs a step with the image operation registered for its operation number
    ''' </summary>
    Private Function RunModularOperation(StepToRun As ImageOperationStep) As ImageOperationResult
        DynaLog.LogMessage("Running operation " & StepToRun.OperationNumber & "...")
        EnsureDismProgram()
        UiThread.RunOnUi(Me, Sub()
                                 CurrentPB.Value = 0
                                 CurrentPB.Maximum = ImageOperation.ProgressScale
                             End Sub)

        Dim result As ImageOperationResult = Nothing
        Dim started As DateTimeOffset = DateTimeOffset.Now
        Dim operation As ImageOperation = CreateConfiguredOperation(StepToRun, GetTargetImageForOperations())
        If operation Is Nothing Then
            result = ImageOperationResult.Failed(New InvalidOperationException("Operation " & StepToRun.OperationNumber & " is not registered."))
        Else
            AttachOperationHost(operation)
            ' Restore the previous value afterwards, in case operations are nested
            Dim previousSupportsCancellation As Boolean = CurrentOperationSupportsCancellation
            CurrentOperationSupportsCancellation = operation.SupportsCancellation
            Try
                result = operation.RunOperation()
            Catch ex As OperationCanceledException
                DynaLog.LogMessage("The operation was cancelled.")
                result = ImageOperationResult.Cancelled()
            Catch ex As Exception
                DynaLog.LogMessage("The operation could not be completed. Error message: " & ex.Message)
                ReportLogActivity(CrLf & ex.Message)
                result = ImageOperationResult.Failed(ex)
            Finally
                CurrentOperationSupportsCancellation = previousSupportsCancellation
            End Try
            If result Is Nothing Then result = ImageOperationResult.Failed(New InvalidOperationException("The operation did not return a result."))
            ' Let the "Show DISM log file" link open the log file of this operation
            If operation.dateStr <> "DISMTools-" Then dateStr = operation.dateStr
        End If

        ApplyOperationResult(StepToRun, result, operation IsNot Nothing AndAlso operation.WritesOwnErrorLevel)
        If operation IsNot Nothing Then RecordImageChange(StepToRun, operation, result, started, DateTimeOffset.Now)
        If operation IsNot Nothing Then
            ' Remember the operation, so it can update the program or explain its failure when the run finishes
            If result.IsSuccessful Then
                CompletedOperations.Add(New KeyValuePair(Of ImageOperation, ImageOperationResult)(operation, result))
            ElseIf result.Status = ImageOperationStatus.Failed Then
                LastFailedOperation = operation
            End If
        End If
        UiThread.RunOnUi(Me, Sub() CurrentPB.Value = CurrentPB.Maximum)
        If PlannedSteps.Count < 2 Then UiThread.RunOnUi(Me, Sub() AllPB.Value = AllPB.Maximum)
        Thread.Sleep(1000)
        Return result
    End Function

    ''' <summary>
    ''' Copies the result of a modular operation to the fields the rest of this panel uses, and writes the error level to the log
    ''' </summary>
    ''' <param name="StepToRun">The step that ran</param>
    ''' <param name="Result">The result of the operation</param>
    ''' <param name="WritesOwnErrorLevel">Whether the operation has written the error level itself</param>
    Private Sub ApplyOperationResult(StepToRun As ImageOperationStep, Result As ImageOperationResult, WritesOwnErrorLevel As Boolean)
        If Result.Status = ImageOperationStatus.Skipped Then
            GetErrorCode(True)
        Else
            DismExitCode = Result.ExitCode
            GetErrorCode(False)
        End If
        If Result.Status = ImageOperationStatus.Cancelled Then IsSuccessful = False
        ApplyOperationSpecificResult(StepToRun, Result)
        If Not WritesOwnErrorLevel Then
            If errCode.Length >= 8 Then
                ReportLogActivity(CrLf & CrLf & ProgressLogText("Error.Level.0x") & errCode)
            Else
                ReportLogActivity(CrLf & CrLf & ProgressLogText("Error.Level") & errCode)
            End If
        End If
        If Result.Status = ImageOperationStatus.Cancelled Then
            ReportLogActivity(CrLf & CancellationText("Operation.Cancelled.Log"))
        End If
    End Sub

    ''' <summary>
    ''' Applies operation-specific results to the fields of this panel
    ''' </summary>
    Private Sub ApplyOperationSpecificResult(StepToRun As ImageOperationStep, Result As ImageOperationResult)
        Select Case StepToRun.OperationNumber
            Case 21
                ' When the unmounted image was not the one mounted in the project, the panel's mount directory becomes the
                ' other mount directory, so later steps of the same run use it. This is only done when the unmount used the
                ' panel's settings
                Dim usesOverride As Boolean = StepToRun.OptionOverrides IsNot Nothing AndAlso StepToRun.OptionOverrides.ContainsKey(UnmountImageIO.OptionUnmountDir)
                If Not usesOverride AndAlso Not UMountLocalDir Then MountDir = RandomMountDir
        End Select
    End Sub

#Region "Change history"

    ''' <summary>
    ''' Works out whether the changes of this run are recorded, and takes a snapshot of the image of the project. Called when the steps are planned, on the UI thread
    ''' </summary>
    ''' <remarks>Changes are only recorded when a project is loaded, the reporting services are running, and neither the active installation nor an offline installation is being serviced</remarks>
    Private Sub PlanImageChangeRecording()
        RecordsImageChanges = ReportingServices.IsRunning AndAlso MainForm.isProjectLoaded AndAlso
                              Not MainForm.OnlineManagement AndAlso Not MainForm.OfflineManagement
        ChangeRunId = Guid.NewGuid()
        ChangeImageFile = ""
        ChangeImageIndex = 0
        ChangeMountDir = ""
        If Not RecordsImageChanges Then Exit Sub
        If MainForm.IsImageMounted AndAlso ReportingServices.IsValidImageFile(MainForm.SourceImg) Then
            ChangeImageFile = MainForm.SourceImg
            ChangeImageIndex = MainForm.ImgIndex
            ChangeMountDir = MainForm.MountDir
        End If
        DynaLog.LogMessage("Changes to the image of the project will be recorded. Run ID: " & ChangeRunId.ToString())
    End Sub

    ''' <summary>
    ''' Records the change made by a step in the change history of the project, when the operation changes the image of the project. Never throws
    ''' </summary>
    ''' <param name="StepToRun">The step that ran</param>
    ''' <param name="Operation">The operation that ran</param>
    ''' <param name="Result">The result of the operation</param>
    ''' <param name="Started">When the operation started</param>
    ''' <param name="Ended">When the operation finished</param>
    Private Sub RecordImageChange(StepToRun As ImageOperationStep, Operation As ImageOperation, Result As ImageOperationResult, Started As DateTimeOffset, Ended As DateTimeOffset)
        If Not RecordsImageChanges Then Exit Sub
        Try
            ' Skipped steps did not change anything
            If Result.Status = ImageOperationStatus.Skipped Then Exit Sub
            If CBool(Operation.GetCommonOption(CommonOptionKeys.OnlineMgmt)) OrElse CBool(Operation.GetCommonOption(CommonOptionKeys.OfflineMgmt)) Then Exit Sub

            Dim imageFile As String = ""
            Dim imageIndex As Integer = 0
            Dim operationMountDir As String = Operation.GetChangeMountDirectory()
            Select Case Operation.ChangeTarget
                Case ImageChangeTarget.ServicedImage
                    ' Only the image of the project is recorded
                    If ChangeImageFile = "" OrElse Not IsSameDirectory(operationMountDir, ChangeMountDir) Then Exit Sub
                    imageFile = ChangeImageFile
                    imageIndex = ChangeImageIndex
                Case ImageChangeTarget.MountedImage
                    Dim mountedImage As KeyValuePair(Of String, Integer) = Operation.GetChangeImage()
                    imageFile = mountedImage.Key
                    imageIndex = mountedImage.Value
                    If Not ReportingServices.IsValidImageFile(imageFile) Then Exit Sub
                Case Else
                    Exit Sub
            End Select

            Dim imageId As Guid
            If Operation.ChangeTarget = ImageChangeTarget.MountedImage AndAlso Result.IsSuccessful Then
                ' The image is now mounted: register it with its mount point GUID
                imageId = ReportingServices.RegisterImage(imageFile, imageIndex, operationMountDir)
            Else
                imageId = ReportingServices.GetOrCreateImageId(imageFile, imageIndex)
            End If
            If imageId = Guid.Empty Then Exit Sub

            Dim imageEntry As ImageMapEntry = ReportingServices.GetImageEntry(imageFile, imageIndex)
            Dim change As ImageChangeRecord =
                ChangeRecordBuilder.Build(Operation, StepToRun, LastStartedStepIndex, ChangeRunId, Result, Started, Ended, imageEntry, operationMountDir)
            ReportingServices.RecordChange(change)

            ' Keep the image of the project up to date for the next steps of this run
            If Result.IsSuccessful Then
                If Operation.ChangeTarget = ImageChangeTarget.MountedImage Then
                    ChangeImageFile = imageFile
                    ChangeImageIndex = imageIndex
                    ChangeMountDir = operationMountDir
                ElseIf TypeOf Operation Is UnmountImageIO Then
                    ChangeImageFile = ""
                    ChangeImageIndex = 0
                    ChangeMountDir = ""
                End If
            End If
        Catch ex As Exception
            DynaLog.LogMessage("Could not record the change made by operation " & StepToRun.OperationNumber & ". Error message: " & ex.Message)
        End Try
    End Sub

    ''' <summary>
    ''' Determines whether two paths point to the same directory, ignoring case, quotes and trailing separators
    ''' </summary>
    Private Shared Function IsSameDirectory(FirstPath As String, SecondPath As String) As Boolean
        If String.IsNullOrWhiteSpace(FirstPath) OrElse String.IsNullOrWhiteSpace(SecondPath) Then Return False
        Return String.Equals(NormalizeDirectory(FirstPath), NormalizeDirectory(SecondPath), StringComparison.OrdinalIgnoreCase)
    End Function

    Private Shared Function NormalizeDirectory(DirectoryPath As String) As String
        Dim normalized As String = DirectoryPath.Trim().Trim(""""c)
        Try
            normalized = IO.Path.GetFullPath(normalized)
        Catch ex As Exception
        End Try
        Return normalized.TrimEnd(IO.Path.DirectorySeparatorChar, IO.Path.AltDirectorySeparatorChar)
    End Function

#End Region

    Private Sub OnPipelineStepStarted(Index As Integer, Total As Integer, StartedStep As ImageOperationStep)
        LastStartedStepIndex = Index
        If Total < 2 Then Exit Sub
        currentTCont = Index + 1
        UiThread.RunOnUi(Me, Sub() taskCountLbl.Text = LocalizationService.ForSection("Progress").Format("Tasks.Label", Index + 1, Total))
    End Sub

    Private Sub OnPipelineStepFinished(Index As Integer, Total As Integer, FinishedStep As ImageOperationStep, Result As ImageOperationResult)
        If Index > LastStartedStepIndex Then
            ' This step did not run
            ReportLogActivity(CrLf & LocalizationService.ForSection("Progress.Cancellation").Format("Step.NotRun.Log", Index + 1, Total))
            Exit Sub
        End If
        If Total < 2 Then Exit Sub
        If Result.Status = ImageOperationStatus.Cancelled Then Exit Sub
        UiThread.RunOnUi(Me, Sub() AllPB.Value = Math.Min((Index + 1) * StepProgressUnits, AllPB.Maximum))
    End Sub

#End Region

#Region "Completion"

    ''' <summary>
    ''' Gives image operations access to the program when they complete. Every member runs on the UI thread
    ''' </summary>
    Private NotInheritable Class ProgressPanelCompletionHost
        Implements IImageOperationCompletionHost

        Private ReadOnly Panel As ProgressPanel
        Private ReadOnly Main As MainForm
        Private ReadOnly Succeeded As Boolean

        Public Sub New(Panel As ProgressPanel, Main As MainForm, Succeeded As Boolean)
            Me.Panel = Panel
            Me.Main = Main
            Me.Succeeded = Succeeded
        End Sub

        Public ReadOnly Property RunSucceeded As Boolean Implements IImageOperationCompletionHost.RunSucceeded
            Get
                Return Succeeded
            End Get
        End Property

        Public ReadOnly Property IsProjectLoaded As Boolean Implements IImageOperationCompletionHost.IsProjectLoaded
            Get
                Return Main.isProjectLoaded
            End Get
        End Property

        Public ReadOnly Property IsOnlineManagement As Boolean Implements IImageOperationCompletionHost.IsOnlineManagement
            Get
                Return Main.OnlineManagement
            End Get
        End Property

        Public ReadOnly Property IsOfflineManagement As Boolean Implements IImageOperationCompletionHost.IsOfflineManagement
            Get
                Return Main.OfflineManagement
            End Get
        End Property

        Public ReadOnly Property RunsAllBackgroundProcesses As Boolean Implements IImageOperationCompletionHost.RunsAllBackgroundProcesses
            Get
                Return Main.RunAllProcs
            End Get
        End Property

        Public Property ProjectSourceImage As String Implements IImageOperationCompletionHost.ProjectSourceImage
            Get
                Return Main.SourceImg
            End Get
            Set(value As String)
                Main.SourceImg = value
            End Set
        End Property

        Public Property ProjectImageIndex As Integer Implements IImageOperationCompletionHost.ProjectImageIndex
            Get
                Return Main.ImgIndex
            End Get
            Set(value As Integer)
                Main.ImgIndex = value
            End Set
        End Property

        Public Property ProjectMountDir As String Implements IImageOperationCompletionHost.ProjectMountDir
            Get
                Return Main.MountDir
            End Get
            Set(value As String)
                Main.MountDir = value
            End Set
        End Property

        Public Property ReinitializeCurrentImage As Boolean Implements IImageOperationCompletionHost.ReinitializeCurrentImage
            Get
                Return Main.ReinitializeCurImage
            End Get
            Set(value As Boolean)
                Main.ReinitializeCurImage = value
            End Set
        End Property

        Public Property IsModified As Boolean Implements IImageOperationCompletionHost.IsModified
            Get
                Return Main.isModified
            End Get
            Set(value As Boolean)
                Main.isModified = value
            End Set
        End Property

        ''' <summary>
        ''' What the operations of this run have asked the background processes to read so far, or -1 for nothing
        ''' </summary>
        Private requestedAction As Integer = -1
        Private startBackgroundProcesses As Boolean

        ''' <remarks>
        ''' The completion hooks run in order, and the background processes run once for all of them. When several operations ask for
        ''' different things (as when features and capabilities are changed in the same run, or when an image is mounted and changed),
        ''' everything is read, so that no list is left as it was before the changes
        ''' </remarks>
        Public Sub SetBackgroundProcesses(Action As Integer, GetImageInfo As Boolean, GetAdvancedImageInfo As Boolean) Implements IImageOperationCompletionHost.SetBackgroundProcesses
            If requestedAction = -1 Then
                requestedAction = Action
                Main.bwGetImageInfo = GetImageInfo
                Main.bwGetAdvImgInfo = GetAdvancedImageInfo
            Else
                If requestedAction <> Action Then requestedAction = 0
                Main.bwGetImageInfo = Main.bwGetImageInfo Or GetImageInfo
                Main.bwGetAdvImgInfo = Main.bwGetAdvImgInfo Or GetAdvancedImageInfo
            End If
            Main.bwBackgroundProcessAction = requestedAction
        End Sub

        ''' <remarks>The progress panel asks for all the image information when it is opened, so that is what is read</remarks>
        Public Sub SetBackgroundProcessAction(Action As Integer) Implements IImageOperationCompletionHost.SetBackgroundProcessAction
            SetBackgroundProcesses(Action, True, True)
        End Sub

        ''' <remarks>The background processes are not started here, as later operations may have more for them to read. See FinishHooks</remarks>
        Public Sub UpdateProjectProperties(IsMounted As Boolean, IsReadOnly As Boolean) Implements IImageOperationCompletionHost.UpdateProjectProperties
            Main.UpdateProjProperties(IsMounted, IsReadOnly, True)
            startBackgroundProcesses = IsMounted
        End Sub

        ''' <summary>
        ''' Starts the background processes if an operation needs them. Call this once all the completion hooks have run
        ''' </summary>
        Public Sub FinishHooks()
            If Not startBackgroundProcesses Then Exit Sub
            startBackgroundProcesses = False
            If Main.ImgBW.IsBusy Then
                DynaLog.LogMessage("Background processes are busy.")
            Else
                DynaLog.LogMessage("Starting background processes...")
                Main.ImgBW.RunWorkerAsync()
            End If
        End Sub

        Public Sub SaveProject() Implements IImageOperationCompletionHost.SaveProject
            Main.SaveDTProj()
        End Sub

        Public Sub LoadProject(ProjectFile As String, ProjectName As String) Implements IImageOperationCompletionHost.LoadProject
            Main.LoadDTProj(ProjectFile, ProjectName, True, False)
        End Sub

        Public Function RefreshMountedImagesAsync() As Task Implements IImageOperationCompletionHost.RefreshMountedImagesAsync
            Return Main.RefreshMountedImagesAsync()
        End Function

        Public Sub ResetMountedImageState() Implements IImageOperationCompletionHost.ResetMountedImageState
            ' The program has a bug where mounting the same image after doing this results in the image file being ""
            ImgMount.TextBox1.Text = ""
            ' Let the program close on later occasions
            If Main.imgCommitOperation <> -1 Then Main.imgCommitOperation = -1
        End Sub

        Public Sub AppendLog(Text As String) Implements IImageOperationCompletionHost.AppendLog
            Panel.LogView.AppendText(Text)
        End Sub

        Public Sub HideProgressPanel() Implements IImageOperationCompletionHost.HideProgressPanel
            Panel.Visible = False
        End Sub

        Public Function ShowConversionSuccessDialog() As Boolean Implements IImageOperationCompletionHost.ShowConversionSuccessDialog
            ImgConversionSuccessDialog.ShowDialog(Main)
            Return ImgConversionSuccessDialog.DialogResult = System.Windows.Forms.DialogResult.OK
        End Function

        Public Sub RestartSystem() Implements IImageOperationCompletionHost.RestartSystem
            Dim restartProc As New Process()
            restartProc.StartInfo.FileName = Environment.GetFolderPath(Environment.SpecialFolder.Windows) & "\system32\shutdown.exe"
            restartProc.StartInfo.Arguments = "/r /t 10 /c " & Quote & "Shutdown initiated by DISMTools" & Quote
            restartProc.StartInfo.CreateNoWindow = True
            restartProc.StartInfo.WindowStyle = ProcessWindowStyle.Hidden
            restartProc.Start()
        End Sub

    End Class

    ''' <summary>
    ''' Runs the completion hooks of the operations that succeeded, in order
    ''' </summary>
    ''' <param name="CompletionHost">The completion host to give the operations</param>
    Private Async Function RunCompletionHooksAsync(CompletionHost As ProgressPanelCompletionHost) As Task
        For Each completed As KeyValuePair(Of ImageOperation, ImageOperationResult) In CompletedOperations
            Dim hookException As Exception = Nothing
            Try
                Await completed.Key.OnCompletedAsync(completed.Value, CompletionHost)
            Catch ex As Exception
                hookException = ex
            End Try
            If hookException IsNot Nothing Then
                ' A failing hook must not stop the others, nor leave the panel open forever
                DynaLog.LogMessage("The completion hook of " & completed.Key.GetType().Name & " failed. Error message: " & hookException.Message)
            End If
        Next
        CompletedOperations.Clear()
        CompletionHost.FinishHooks()
    End Function

    ''' <summary>
    ''' Explains why the run failed: common error codes first, then the operation that failed, then the rest of the known error codes
    ''' </summary>
    ''' <param name="CompletionHost">The completion host to give the operation that failed</param>
    Private Sub ExplainModularFailure(CompletionHost As IImageOperationCompletionHost)
        Select Case errCode
            Case "C1420126"
                ' An image that was selected for mounting is already mounted
                LogView.AppendText(CrLf & ProgressLogText("The.Specified.Image.Is.Already.Mounted.This.Command") & Quote & ProgressLogText("Orphaned") & Quote & ProgressLogText("Images"))
                Exit Sub
            Case "C142010C"
                ' The image, with read-only permissions, was attempted to be written
                LogView.AppendText(CrLf & ProgressLogText("The.Program.Tried.To.Save.Changes.To.An") & CrLf &
                                          ProgressLogText("To.Solve.This.Close.This.Dialog.And.Click") & Quote & ProgressLogText("Tools.Remount.Image.With.Write.Permissions") & Quote & CrLf &
                                          ProgressLogText("Do.Note.That.If.The.Image.Came.From"))
                Exit Sub
            Case "C1420117"
                ' Some applications (or hidden processes) have open handles on the mount dir
                LogView.AppendText(CrLf & ProgressLogText("The.Program.Tried.To.Unmount.The.Image.But") & CrLf &
                                          ProgressLogText("Make.Sure.No.Application.Or.Process.Is.Using") & CrLf &
                                          ProgressLogText("If.The.Error.Occurred.At.The.End.Of"))
                Exit Sub
            Case "C142011D"
                ' A partial unmount or an in-progress mount operation happened
                LogView.AppendText(CrLf & ProgressLogText("The.Mounted.Image.Cannot.Be.Committed.Back.Into") & CrLf &
                                          ProgressLogText("A.Partial.Unmount.Might.Have.Happened.Or.The") & CrLf &
                                          ProgressLogText("If.The.Image.Was.Unmounted.Whilst.Saving.Changes"))
                Exit Sub
            Case "C1510111"
                ' The image, marked to mount with read-write permissions, came from a read-only source (e.g., a Windows installation disc)
                LogView.AppendText(CrLf & ProgressLogText("The.Source.File.Comes.From.A.Read.Only") & CrLf &
                                          ProgressLogText("Please.Re.Specify.The.Image.In.The.Mount") & Quote & ProgressLogText("Read.Only") & Quote & ProgressLogText("Check.Box.You.Can.Also.Try.Copying.The"))
                Exit Sub
            Case "00000087"
                ' Internal errors
                LogView.AppendText(CrLf & ProgressLogText("There.Is.Essential.Data.That.Was.Not.Picked"))
                Exit Sub
        End Select

        ' Let the operation that failed explain it
        If LastFailedOperation IsNot Nothing Then
            Dim operationExplanation As String = Nothing
            Try
                operationExplanation = LastFailedOperation.ExplainFailure(errCode, CompletionHost)
            Catch ex As Exception
                DynaLog.LogMessage("The operation could not explain its failure. Error message: " & ex.Message)
            End Try
            If operationExplanation IsNot Nothing Then
                LogView.AppendText(CrLf & operationExplanation)
                Exit Sub
            End If
        End If

        Select Case errCode
            Case "00000001"
                ' Nothing to explain
            Case "C000013A"
                ' Keyboard interrupt (Ctrl-C) or forced program closure
                LogView.AppendText(CrLf & ProgressLogText("The.Program.Has.Suffered.A.Keyboard.Interrupt.Or"))
            Case "800F0806"
                ' There are pending image operations
                LogView.AppendText(CrLf & ProgressLogText("The.Operation.Could.Not.Be.Performed.Because.This"))
            Case "BC2"
                DynaLog.LogMessage("The task has succeded but requires a restart...")
                LogView.AppendText(CrLf & ProgressLogText("The.Specified.Operation.Completed.Successfully.But.Requires.A"))
            Case Else
                Try
                    Dim exitDesc As New Win32Exception(Int32.Parse(errCode, Globalization.NumberStyles.HexNumber))
                    LogView.AppendText(CrLf & CrLf & exitDesc.Message)
                Catch ex As Exception
                    ' Errors that weren't added to the database
                    LogView.AppendText(CrLf & ProgressLogText("This.Error.Has.Not.Yet.Been.Added.To"))
                End Try
        End Select
    End Sub

    ''' <summary>
    ''' Finishes a run of modular operations: runs their completion hooks, saves the logs, and closes the panel or shows what went wrong. Called when the background worker completes, on the UI thread
    ''' </summary>
    Private Async Function CompleteImageOperationsAsync() As Task
        Dim main As MainForm = UiThread.MainUi
        If main Is Nothing Then main = MainForm
        Dim completionHost As New ProgressPanelCompletionHost(Me, main, IsSuccessful)
        ' The operations may have changed the services, or the image that is mounted
        Utilities.Mcp.McpServiceReader.Forget()

        If IsSuccessful Then
            DynaLog.LogMessage("Tasks have been successful.")
            Try
                CurrentPB.Value = CurrentPB.Maximum
            Catch ex As Exception
                ' Continue
            End Try
            AllPB.Value = AllPB.Maximum
            Refresh()
            main.isModified = True
            If OperationNum < 993 And Not OperationNum = 0 Then Await Task.Delay(2000)
            Await RunCompletionHooksAsync(completionHost)
            DynaLog.LogMessage("Saving operation logs...")
            SaveLog(Application.StartupPath & "\logs\DISMTools.log")
            SaveDismOutput(Application.StartupPath & "\logs\DISM_Output_" & Date.Now.ToString("yy-MM-dd-HH-mm-ss") & ".log")
            main.MenuDesc.Text = LocalizationService.ForSection("Progress.Background")("Ready.Label")
            TaskList.Clear()
            main.StatusStrip.BackColor = CurrentTheme.AccentColors(1)
            main.StartMountedImageDetector()
            Close()
            Exit Function
        End If

        DynaLog.LogMessage("Tasks have not been successful.")
        ' Keep the project in line with the steps that did succeed
        Await RunCompletionHooksAsync(completionHost)
        Cancel_Button.Visible = True
        Cancel_Button.Enabled = True
        Label1.Text = LocalizationService.ForSection("Progress.Background")("Perform.Image.Label")
        Label2.Text = LocalizationService.ForSection("Progress.Background")("Error.Has.Message")
        CurrentPB.Value = CurrentPB.Maximum
        AllPB.Value = AllPB.Maximum
        If Not IsExpanded Then LogButton.PerformClick()
        CancelButtonClosesDialog = True
        Cancel_Button.Text = LocalizationService.ForSection("Progress.Background")("Ok.Button")
        LinkLabel1.Visible = True
        DynaLog.LogMessage("Error code: " & errCode)
        If OperationWasCancelled Then
            DynaLog.LogMessage("The operations were cancelled by the user.")
            Label1.Text = LocalizationService.ForSection("Progress.Cancellation")("Cancelled.Label")
            Label2.Text = LocalizationService.ForSection("Progress.Cancellation")("Cancelled.Message")
            LogView.AppendText(CrLf & CrLf & LocalizationService.ForSection("Progress.Cancellation")("Cancelled.Log"))
        Else
            ExplainModularFailure(completionHost)
        End If
        LastFailedOperation = Nothing
        LogView.AppendText(CrLf & CrLf & ProgressLogText("For.Detailed.Information.Consider.Reading.The.DISM.Operation"))
        main.MenuDesc.Text = LocalizationService.ForSection("Progress.Background")("Ready.Item")
        main.StatusStrip.BackColor = CurrentTheme.AccentColors(1)
        SaveLog(Application.StartupPath & "\logs\DISMTools.log")
        SaveDismOutput(Application.StartupPath & "\logs\DISM_Output_" & Date.Now.ToString("yy-MM-dd-HH-mm-ss") & ".log")
    End Function

#End Region

#Region "Cancellation"

    ''' <summary>
    ''' Asks the user to confirm, then requests cancellation of the running operations. Called from the Cancel button, on the UI thread
    ''' </summary>
    Private Sub RequestOperationCancellation()
        If OperationCancellation Is Nothing OrElse OperationCancellation.IsCancellationRequested Then Exit Sub
        Dim answer As MsgBoxResult = ThemedMessageBox.MsgBox(CancellationText("Cancel.Confirm.Message"), MsgBoxStyle.YesNo Or MsgBoxStyle.Question, CancellationText("Cancel.Confirm.Title"))
        If answer <> MsgBoxResult.Yes Then Exit Sub
        ' The operations may have finished while the user was answering
        If OperationCancellation Is Nothing OrElse Not ProgressBW.IsBusy Then Exit Sub
        DynaLog.LogMessage("The user requested cancellation of the image operations.")
        OperationCancellation.Cancel()
        Cancel_Button.Enabled = False
        Cancel_Button.Text = CancellationText("Cancelling.Button")
        If CurrentOperationSupportsCancellation Then
            currentTask.Text = CancellationText("Waiting.Label")
            LogView.AppendText(CrLf & CrLf & CancellationText("Requested.Log"))
        Else
            DynaLog.LogMessage("The current operation cannot be interrupted. The remaining steps will be cancelled when it finishes.")
            LogView.AppendText(CrLf & CrLf & CancellationText("Deferred.Log"))
        End If
    End Sub

#End Region

End Class
