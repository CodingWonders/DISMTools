' DISMTools: operation numbers

' OperationNum          Action
' 00                    Create DISMTools project

' OperationNums for image management (.wim/.ffu/.vhd)
' ---------------------------------------------------
' 01                    Append-Image
' 02                    Apply-FFU
' 03                    Apply-Image
' 04                    Capture-CustomImage
' 05                    Capture-FFU
' 06                    Capture-Image
' 07                    Cleanup-Mountpoints
' 08                    Commit-Image
' 09                    Delete-Image
' 10                    Export-Image
' 11                    Get-ImageInfo
' 12                    Get-MountedImageInfo
' 13                    Get-WIMBootEntry
' 14                    List-Image
' 15                    Mount-Image
' 16                    Optimize-FFU
' 17                    Optimize-Image
' 18                    Remount-Image
' 19                    Split-FFU
' 20                    Split-Image
' 21                    Unmount-Image
' 22                    Update-WIMBootEntry
' 23                    Apply-SiloedPackage

' OperationNums for OS packages (.cab/.msu)
' -----------------------------------------
' 24                    Get-Packages
' 25                    Get-PackageInfo
' 26                    Add-Package
' 27                    Remove-Package
' 28                    Get-Features
' 29                    Get-FeatureInfo
' 30                    Enable-Feature
' 31                    Disable-Feature
' 32                    Cleanup-Image

' OperationNums for provisioning packages (.ppkg)
' -----------------------------------------------
' 33                    Add-ProvisioningPackage
' 34                    Get-ProvisioningPackageInfo
' 35                    Apply-CustomDataImage

' OperationNums for app package (.appx/.appxbundle) servicing
' -----------------------------------------------------------
' 36                    Get-ProvisionedAppxPackages
' 37                    Add-ProvisionedAppxPackage
' 38                    Remove-ProvisionedAppxPackage
' 39                    Optimize-ProvisionedAppxPackages
' 40                    Set-ProvisionedAppxDataFile

' OperationNums for application servicing (.msp)
' ----------------------------------------------
' 41                    Check-AppPatch
' 42                    Get-AppPatchInfo
' 43                    Get-AppPatches
' 44                    Get-AppInfo
' 45                    Get-Apps

' OperationNums for application association servicing
' ---------------------------------------------------
' 46                    Export-DefaultAppAssociations
' 47                    Get-DefaultAppAssociations
' 48                    Import-DefaultAppAssociations
' 49                    Remove-DefaultAppAssociations

' OperationNums for languages and international servicing
' -------------------------------------------------------
' 50                    Get-Intl                (also pass OperationNum 63)
' 51                    Set-UILang
' 52                    Set-UILangFallback
' 53                    Set-SysUILang
' 54                    Set-SysLocale
' 55                    Set-UserLocale
' 56                    Set-InputLocale
' 57                    Set-AllIntl
' 58                    Set-TimeZone
' 59                    Set-SKUIntlDefaults
' 60                    Set-LayeredDriver
' 61                    Gen-LangINI             (also pass OperationNum 63)
' 62                    Set-SetupUILang
' 63                    Distribution

' OperationNums for capabilities package servicing
' ------------------------------------------------
' 64                    Add-Capability
' 65                    Export-Source
' 66                    Get-Capabilities
' 67                    Get-CapabilityInfo
' 68                    Remove-Capability

' OperationNums for Windows Edition-Servicing
' -------------------------------------------
' 69                    Get-CurrentEdition
' 70                    Get-TargetEditions
' 71                    Set-Edition             (from lowest to highest)
' 72                    Set-ProductKey

' OperationNums for Driver Servicing (.inf)
' -----------------------------------------
' 73                    Get-Drivers
' 74                    Get-DriverInfo
' 75                    Add-Driver
' 76                    Remove-Driver           (should be used with care)
' 77                    Export-Driver
' 78                    Import-Driver

' OperationNums for unattended servicing
' --------------------------------------
' 79                    Apply-Unattend

' OperationNums for Windows PE servicing
' --------------------------------------
' 80                    Get-PESettings
' 81                    Get-ScratchSpace
' 82                    Get-TargetPath
' 83                    Set-ScratchSpace
' 84                    Set-TargetPath

' OperationNums for operating system uninstall
' --------------------------------------------
' 85                    Get-OSUninstallWindow
' 86                    Initiate-OSUninstall
' 87                    Remove-OSUninstall
' 88                    Set-OSUninstallWindow

' OperationNums for reserved storage
' ----------------------------------
' 89                    Set-ReservedStorageState
' 90                    Get-ReservedStorageState

' OperationNums for Microsoft Edge servicing
' ------------------------------------------
' 91                    Add-Edge
' 92                    Add-EdgeBrowser
' 93                    Add-EdgeWebView

' DISMTools reserved OperationNums
'---------------------------------
' 980                   Set-ServiceSettings     (reverts service changes from the change history)
' 990                   LoadDTProj
' 991                   ConvertESD-WIM
' 992                   Merge-SWM
' 993                   Get-PkgNames
' 994                   Get-FeatureNamesAndStatus
' 995                   Get-Indexes
' 996                   Switch-Indexes
' 997                   Remount-ReadWrite
' 998                   Replace-FFU


Imports Microsoft.VisualBasic.ControlChars
Imports System.Threading
Imports System.IO
Imports System.Net
Imports System.Text.Encoding
Imports Microsoft.Dism
Imports System.Text.RegularExpressions
Imports DISMTools.Elements
Imports DISMTools.Utilities
Imports System.ComponentModel
Imports System.Runtime.InteropServices
Imports DISMTools.Elements.Contemporaneus.ImageOperations

Public Class ProgressPanel

    Friend NotInheritable Class NativeMethods

        Public Sub New()
        End Sub

        <DllImport("user32.dll")>
        Public Shared Function SendMessage(hwnd As IntPtr, wMsg As UInteger, wParam As UInteger, lParam As IntPtr) As IntPtr
        End Function

    End Class

    Public taskCount As Long
    Dim currentTCont As Integer = 1
    Public OperationNum As Long

    Public IsSuccessful As Boolean
    Public IsDebugged As Boolean

    Public errCode As String

    Public CommandArgs As String = ""                       ' Ubiquitous across OperationNums. DO NOT DELETE !!!
    Public DismVersionChecker As FileVersionInfo
    Public DismProgram As String

    Dim DismExitCode As Integer

    Dim dateStr As String = "DISMTools-"

    Dim mntString As String = ""                            ' Mount directory, necessary for the DISM API

    Dim OnlineMgmt As Boolean                               ' Determine whether to perform actions to the active installation or the mounted Windows image

    Public TaskList As New List(Of Integer)                 ' Task list

    Dim AllDrivers As Boolean                               ' Detects whether the program should detect all image drivers, taken from MainForm

    Public SystemEditor As String                           ' System Editor to launch for logs. Backup file is provided below, in case the specified editor doesn't exist
    Dim SystemEditorBackup As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "system32", "notepad.exe")

    Dim ImgVersion As Version

    Private PreventSystemFromSleeping As Boolean

    ' Initial settings
    Dim DismExe As String
    Dim AutoLogs As Boolean
    Dim LogPath As String
    Dim LogLevel As Integer

    Dim UseScratchDir As Boolean
    Dim AutoScratch As Boolean
    Dim ScratchDirPath As String
    Dim EnglishOut As Boolean
    ' Backup command arguments
    Dim BckArgs As String

    Dim IsExpanded As Boolean
    Private CancelButtonClosesDialog As Boolean


    ' OperationNum: 0
    Public projName As String
    Public projPath As String

    ' OperationNum: 1
    Public AppendixSourceDir As String                      ' Source directory containing the image to append
    Public AppendixDestinationImage As String               ' The destination image to append to
    Public AppendixName As String                           ' Appended image name
    Public AppendixDescription As String                    ' Appended image description
    Public AppendixWimScriptConfig As String                ' Path for WimScript.ini (configuration list file)
    Public AppendixUseWimBoot As Boolean                    ' Determine whether to append the image with WIMBoot configuration
    Public AppendixBootable As Boolean                      ' Determine whether to make target image bootable (Windows PE only)
    Public AppendixCheckIntegrity As Boolean                ' Determine whether to check integrity of the WIM file
    Public AppendixVerify As Boolean                        ' Determine whether to check for errors and file duplication
    Public AppendixReparsePt As Boolean                     ' Determine whether to use the reparse point tag fix
    Public AppendixCaptureExtendedAttribs As Boolean        ' Determine whether to capture extended attributes

    ' OperationNum: 2
    Public FFUApplicationSourceImg As String                ' String which determines which image to apply
    Public FFUApplicationDestDrive As String                ' Gather destination disk ID
    Public FFUApplicationSFUPattern As String               ' Spanned/Split WIM (SWM) file pattern string. Usually "install*.sfu", so don't use an array

    ' OperationNum: 3
    Public ApplicationSourceImg As String                   ' String which determines which image to apply
    Public ApplicationIndex As Integer                      ' Index to apply to destination
    Public ApplicationDestDir As String                     ' Destination directory to apply image to
    Public ApplicationCheckInt As Boolean                   ' Determine whether to check image corruption before applying
    Public ApplicationVerify As Boolean                     ' Determine whether to check for file duplication and errors
    Public ApplicationReparsePt As Boolean                  ' Determine whether to use reparse points
    Public ApplicationSWMPattern As String                  ' Spanned/Split WIM (SWM) file pattern string. Usually "install*.swm", so don't use an array
    Public ApplicationValidateForTD As Boolean              ' Determine whether to validate image for Trusted Desktop (WinPE 4.0+ only)
    Public ApplicationUseWimBoot As Boolean                 ' Determine whether to append image with WIMBoot configuration
    Public ApplicationCompactMode As Boolean                ' Determine whether to apply image in Compact mode (Win10+ only)
    Public ApplicationUseExtAttr As Boolean                 ' Determine whether to apply extended attributes (Win10 1607+ only)

    ' OperationNum: 5
    Public FFUCaptureSourceDrive As String                  ' Source drive to be captured
    Public FFUCaptureDestinationFfuImage As String          ' Destination FFU image
    Public FFUCaptureName As String                         ' Captured FFU name
    Public FFUCaptureDescription As String                  ' Captured FFU description (optional)
    Public FFUCaptureCompressType As Integer                ' Compression used for the capture (0: none; 1: default)

    ' OperationNum: 6
    Public CaptureSourceDir As String                       ' Source directory to be captured
    Public CaptureDestinationImage As String                ' Destination image
    Public CaptureName As String                            ' Captured image name
    Public CaptureDescription As String                     ' Captured image description (optional)
    Public CaptureWimScriptConfig As String                 ' Path for WimScript.ini
    Public CaptureCompressType As Integer                   ' Compression used for the capture (0: none; 1: fast; 2: max)
    Public CaptureBootable As Boolean                       ' Make captured image bootable (WinPE only)
    Public CaptureCheckIntegrity As Boolean                 ' Check integrity of WIM file
    Public CaptureVerify As Boolean                         ' Check for errors and file duplication
    Public CaptureReparsePt As Boolean                      ' Determine whether to use the reparse point tag fix
    Public CaptureUseWimBoot As Boolean                     ' Determine whether to append image with WIMBoot configuration
    Public CaptureExtendedAttributes As Boolean             ' Determine whether to capture extended attributes (Win10 1607+ only)

    ' OperationNum: 9
    Public imgIndexDeletionNames As New List(Of String)     ' Remove volume images by name (it can be a bit confusing by index number. Index 6: 1, 1, 1, 1, 1, 2, 2, 2, 2...)
    Public imgIndexDeletionSourceImg As String              ' Source image to remove volume images from
    Public imgIndexDeletionIntCheck As Boolean              ' Determine whether to check image integrity before removing volume images
    Public imgIndexDeletionUnmount As Boolean               ' Determine whether to unmount source image if it is mounted

    ' OperationNum: 10
    Public imgExportSourceImage As String                   ' The source image to export
    Public imgExportSourceIndex As Integer                  ' The source index to export
    Public imgExportDestinationImage As String              ' The export target
    Public imgExportDestinationUseCustomName As Boolean     ' Determine whether to use a custom destination name
    Public imgExportDestinationName As String               ' The custom destination name
    Public imgExportCompressType As Integer                 ' Compression used for the export (0: none; 1: fast; 2: max; 3: recovery)
    Public imgExportMarkBootable As Boolean                 ' Determine whether to mark the target image as bootable (Windows PE only)
    Public imgExportUseWimBoot As Boolean                   ' Determine whether to append the target image with WIMBoot configurations
    Public imgExportCheckIntegrity As Boolean               ' Determine whether to check the integrity of the image before exporting it

    ' OperationNum: 11

    ' OperationNum: 15
    Public SourceImg As String                              ' Mandatory
    Public ImgIndex As Integer                              ' Mandatory
    Public MountDir As String                               ' Mandatory
    Public isReadOnly As Boolean                            ' Determine whether image will be mounted with read-only permissions
    Public isOptimized As Boolean                           ' Determine whether image will be optimized to mount in a shorter time
    Public isIntegrityTested As Boolean                     ' Determine whether the integrity of the image should be tested before mounting the image

    ' OperationNum: 16
    Public FFUOptimizationSource As String                  ' Source image file to optimize
    Public FFUOptimizationCustomPartitionNum As Integer     ' The number of the partition to optimize. If set to 0, the default one will be used

    ' OperationNum: 17
    Public OptimizationSource As String                     ' Source image file to optimize
    Public OptimizationMode As Integer                      ' The mode with which the image must be optimized (0: boot; 1: wimboot)

    ' OperationNum: 18
    Public remountisReadOnly As Boolean                     ' Determine whether the remount happened because of a read-only mounted image

    ' OperationNum: 19
    Public SFUSplitSourceFile As String                     ' Source image file to be split into SFU files
    Public SFUSplitFileSize As Integer                      ' The maximum size in MB for each created image
    Public SFUSplitTargetFile As String                     ' The path of the SFU files
    Public SFUSplitCheckIntegrity As Boolean                ' Checks the integrity of the source image before splitting it

    ' OperationNum: 20
    Public SWMSplitSourceFile As String                     ' Source image file to be split into SWM files
    Public SWMSplitFileSize As Integer                      ' The maximum size in MB for each created image
    Public SWMSplitTargetFile As String                     ' The path of the SWM files
    Public SWMSplitCheckIntegrity As Boolean                ' Checks the integrity of the source image before splitting it

    ' OperationNum: 21
    Public UMountImgIndex As Integer
    Public UMountLocalDir As Boolean
    Public UMountOp As Integer                              ' 0: commit, then unmount; 1: unmount without saving
    Public RandomMountDir As String                         ' Don't know about that mount dir, other that it was not loaded
    Public CheckImgIntegrity As Boolean
    Public SaveToNewIndex As Boolean

    ' OperationNum: 26
    Public pkgSource As String                              ' Determine where the packages came from
    Dim pkgName As String                                   ' Determine how the package is called
    Public pkgs As New List(Of String)                      ' Package locations. DO NOT DELETE !!!
    Public pkgIgnoreApplicabilityChecks As Boolean          ' If option is checked, ignore applicability checks
    Public pkgPreventIfPendingOnline As Boolean             ' If option is checked, ignore package if online actions are required on the image
    Public pkgAdditionCommit As Boolean                     ' If option is checked, commit image after operations are done
    Public pkgAdditionOp As Integer                         ' 0: recursive operation; 1: selective operation; 2: Microsoft Update Manifest operation
    Public pkgCount As Integer                              ' Gather package count

    ' OperationNum: 27
    Public pkgRemovalNames As New List(Of String)           ' Package names for removal
    Public pkgRemovalFiles As New List(Of String)           ' Package files for removal
    Public pkgRemovalOp As Integer                          ' 0: package names; 1: package files

    ' OperationNum: 30
    Public featEnablementNames As New List(Of String)       ' Features that need to be enabled
    Public featisParentPkgNameUsed As Boolean               ' Determine whether to specify the parent package name for the features
    Public featParentPkgName As String                      ' Parent package name to use when enabling features
    Public featisSourceSpecified As Boolean                 ' Determine whether to use a feature source
    Public featSource As String                             ' Feature source
    Public featEnablementRequiredSources As List(Of String) ' Names of features that require sources
    Public featEnablementOnlyUseSourceWhenNeeded As Boolean ' Determine when to use /source
    Public featParentIsEnabled As Boolean                   ' Determine whether all parent features need to be enabled
    Public featContactWindowsUpdate As Boolean              ' Determine whether to contact Windows Update (WU) for online images
    Public featEnablementCommit As Boolean                  ' Determine whether to commit image after enabling features

    ' OperationNum: 31
    Public featDisablementNames As New List(Of String)      ' Features that need to be disabled
    Public featDisablementParentPkgUsed As Boolean          ' Determine whether to specify the parent package name for the features
    Public featDisablementParentPkg As String               ' Parent package name to use when disabling features
    Public featDisablementRemoveManifest As Boolean         ' Remove feature without removing manifest

    ' OperationNum: 32
    Public CleanupTask As Integer                           ' The task that will be performed on component cleanup, ranging from 0 to 6
    ' CleanupTask = 1
    Public CleanupHideSP As Boolean                         ' Determines whether to hide Service Pack installations from the Installed Updates list
    ' CleanupTask = 2
    Public ResetCompBase As Boolean                         ' Determines whether to perform a component base reset
    Public DeferCleanupOps As Boolean                       ' Determines whether to defer long-running cleanup operations (those that take more than 30 mins)
    ' CleanupTask = 6
    Public UseCompRepairSource As Boolean                   ' Determines whether to use a custom component store repair source
    Public ComponentRepairSource As String                  ' A custom source that will be used for component store repair
    Public LimitWUAccess As Boolean                         ' Determines whether to limit access to Windows Update and strictly use the custom source (only for online images)

    ' OperationNum: 33
    Public ppkgAdditionPackagePath As String                ' The path of the provisioning package to add
    Public ppkgAdditionCatalogPath As String                ' The path of the catalog file to add
    Public ppkgAdditionCommit As Boolean                    ' Determines whether to commit the image after adding the provisioning package

    ' OperationNum: 37
    Public appxAdditionUseLicenseFile As Boolean            ' Determine whether to use a license file
    Public appxAdditionLicenseFile As String                ' License file to use on AppX packages (program limitation: it uses the same license on all AppX packages)
    Public appxAdditionUseCustomDataFile As Boolean         ' Determine whether to use a custom data file for AppX provisioning
    Public appxAdditionCustomDataFile As String             ' Custom data file applied on AppX packages
    Public appxAdditionUseAllRegions As Boolean             ' Determine whether to use all regions for all AppX packages
    Public appxAdditionRegions As String                    ' Regions to apply on AppX packages
    Public appxAdditionPackageList As New List(Of AppxPackage)

    Public appxAdditionCommit As Boolean                    ' Determine whether to commit the image after adding AppX packages

    ' OperationNum: 38
    Public appxRemovalPackages As New List(Of String)       ' AppX packages to remove
    Public appxRemovalPkgNames As New List(Of String)       ' AppX friendly names

    ' OperationNum: 60
    Public currentKeybLayeredDriverType As Integer          ' Integer that defines the current keyboard layered driver
    Public KeyboardLayeredDriverType As Integer             ' Integer that defines the keyboard layered driver to set

    ' OperationNum: 64
    Public capAdditionIds As New List(Of String)            ' IDs of capabilities to add
    Public capAdditionUseSource As Boolean                  ' Determine whether to use a custom source for capability addition
    Public capAdditionSource As String                      ' Capability addition source
    Public capAdditionLimitWUAccess As Boolean              ' Determine whether to limit access to Windows Update and stick to the source specified (online images only)
    Public capAdditionCommit As Boolean                     ' Determine whether to commit image after adding capabilities

    ' OperationNum: 68
    Public capRemovalIds As New List(Of String)             ' IDs of capabilities to remove

    ' OperationNum: 71
    Public imgEditionNewEdition As String                   ' The edition to upgrade the image to
    Public imgEditionCopyEula As Boolean                    ' Determines whether or not to copy the end-user license agreement to a destination (Windows Server installations only)
    Public imgEditionEulaDestination As String              ' The destination to copy the EULA to
    Public imgEditionAcceptEula As Boolean                  ' Determines whether to accept the end-user license agreement (Windows Server installations only)
    Public imgEditionEditionKey As String                   ' The product key with which the EULA will be accepted

    ' OperationNum: 72
    Public pkSetNewProductKey As String                     ' The new product key to set in the Windows image or installation

    ' OperationNum: 75
    Public drvAdditionPkgs As New List(Of String)           ' All drivers to add, whether they are in specified folders or not
    Public drvAdditionFolderRecursiveScan As New List(Of String) ' Folders the program needs to scan recursively on
    Public drvAdditionPackSources As New List(Of Elements.DriverPacks.DriverPackSource) ' Driver folders extracted from driver packs, and where they came from
    Public drvAdditionForceUnsigned As Boolean              ' Determine whether to add unsigned drivers on 64-bit images
    Public drvAdditionCommit As Boolean                     ' Determine whether to save image changes after adding driver packages

    ' OperationNum: 76
    Public drvRemovalPkgs As New List(Of String)            ' All drivers to remove

    ' OperationNum: 77
    Public drvExportTarget As String                        ' Path the drivers will be exported to
    Public drvExportAllDrvs As Boolean                      ' Determines whether to export all drivers, or drivers based on the class name
    Public drvExportSpecificClassNames As String()          ' The class name that the drivers to export have set
    Public drvExportOrganizeClassNameExports As Boolean     ' Determines whether to organize exported drivers using folder named after class names
    Public drvExportWin7Mode As Boolean                     ' Run driver exports in Windows 7 mode

    ' OperationNum: 78
    Public ImportSourceInt As Integer                       ' The import source
    ' ImportSourceInt = 0
    Public DrvImport_SourceImage As String                  ' The mounted image that will act as the source for the driver import
    ' ImportSourceInt = 2
    Public DrvImport_SourceDisk As String                   ' The disk drive that will act as the source for the driver import

    ' OperationNum: 79
    Public UnattendedFile As String                         ' The path of the unattended answer file
    Public UnattendedCopyToSysprep As Boolean               ' Determines whether to copy the unattended answer file to Sysprep

    ' OperationNum: 83
    Public peNewScratchSpace As Integer                     ' New scratch space amount to apply to the Windows PE image

    ' OperationNum: 84
    Public peNewTargetPath As String                        ' New target path to apply to the Windows PE image

    ' <Space for other OperationNums>
    ' OperationNum: 88
    Public osUninstDayCount As Integer                      ' Number of days the user has to uninstall an OS upgrade

    ' OperationNum: 991
    Public imgSrcFile As String                             ' Source image file for conversion
    Public imgConversionIndex As Integer                    ' Index to convert to the target image format
    Public imgDestFile As String                            ' Destination image file for conversion
    Public imgConversionMode As Integer                     ' 0: WIM -> ESD; 1: WIM <- ESD

    ' OperationNum: 992
    Public imgSwmSource As String                           ' Source SWM file to merge its pattern to WIM
    Public imgMergerIndex As Integer                        ' Index of the SWM file of which to export to the merged WIM file
    Public imgWimDestination As String                      ' Destination WIM file to merge SWM files to

    ' OperationNum: 996
    Public SwitchTarget As String                           ' Target to switch indexes from
    Public SwitchSourceIndex As Integer                     ' Source image index
    Public SwitchTargetIndex As Integer                     ' Target image index
    Public SwitchTargetIndexName As String                  ' Target index name
    Public SwitchCommitSourceIndex As Boolean               ' Determine whether to commit source index
    Public SwitchMountAsReadOnly As Boolean                 ' Determine whether to mount target index with read-only permissions
    Public SwitchSourceImg As String                        ' Source image

    ' OperationNum: 997

    ' OperationNum: 998
    Public FFUReplaceSourceFFU As String                    ' Path to source FFU file that will act as a replacement of the destination
    Public FFUReplaceDestinationFFU As String               ' Path to destination FFU file that will be replaced by the source FFU

    ' Miscellaneous error variables

    ' Contemporaneus WAVE 2: modular image operations are hosted in ProgressPanel.ImageOperations.vb

    Private ReferenceImage As WindowsImage


    Private Function ProgressLogText(itemKey As String) As String
        Return LocalizationService.ForSection("Progress.LogText")(itemKey)
    End Function

    Private Sub Cancel_Button_Click(sender As Object, e As EventArgs) Handles Cancel_Button.Click
        If CancelButtonClosesDialog Then
            Close()
            Return
        End If

        If ProgressBW.IsBusy Then RequestOperationCancellation()
    End Sub

    Private Sub LogButton_Click(sender As Object, e As EventArgs) Handles LogButton.Click
        Dim collapsedHeight As Integer = WindowHelper.ScaleLogical(240)
        Dim expandedHeight As Integer = WindowHelper.ScaleLogical(420)
        If Not IsExpanded Then
            LogButton.Text = LocalizationService.ForSection("Progress.Log")("HideLog.Label")
            Height = expandedHeight
        Else
            LogButton.Text = LocalizationService.ForSection("Progress.Log")("ShowLog.Item")
            Height = collapsedHeight
        End If
        IsExpanded = Not IsExpanded
        BodyPanel.Refresh()
        CenterToParent()
    End Sub

    ''' <summary>
    ''' Gathers the initial list of settings to use for DISM
    ''' </summary>
    ''' <remarks>These settings can be configured at any time using the Options dialog</remarks>
    Sub GatherInitialSwitches()
        DynaLog.LogMessage("Getting initial set of switches for DISM...")
        CommandArgs = "/logpath=" & Quote & If(AutoLogs, Application.StartupPath & "\logs\" & GetCurrentDateAndTime(Now), LogPath) & Quote & " /loglevel=" & LogLevel & If(UseScratchDir, If(AutoScratch, If(OnlineMgmt, " /scratchdir=" & Quote & Application.StartupPath & "\scratch" & Quote, " /scratchdir=" & Quote & projPath & "\scr_temp"), If(ScratchDirPath <> "", " /scratchdir=" & Quote & ScratchDirPath & Quote, "")), "") & If(EnglishOut, " /english", "")
        DynaLog.LogMessage("Initial switches: " & CommandArgs)
        BckArgs = CommandArgs
    End Sub

    ''' <summary>
    ''' Sets the name of the log file using the current date and time
    ''' </summary>
    ''' <param name="CurrentDate">The date to add. It is always "Now"</param>
    ''' <returns>This function returns a file name that can be used in log files, file-system friendly on both Unix and Windows</returns>
    ''' <remarks></remarks>
    Function GetCurrentDateAndTime(CurrentDate As Date) As String
        DynaLog.LogMessage("Getting a suitable name for log files with current date...")
        DynaLog.LogMessage("Current date: " & CurrentDate.ToString())
        dateStr = "DISMTools-" & CurrentDate.ToString()
        ' Make sure the file with the name is file-system friendly
        If dateStr.Contains("/") Or dateStr.Contains(":") Then
            dateStr = dateStr.Replace("/", "-").Trim().Replace(":", "-").Trim()
        End If
        dateStr &= ".log"
        Return dateStr
    End Function

    ''' <summary>
    ''' Runs the specified process and returns an exit code
    ''' </summary>
    ''' <param name="FilePath">The path of the file to run</param>
    ''' <param name="CommandArguments">The command-line arguments to pass to the file to run</param>
    ''' <param name="WorkingDirectory">The directory the file is in. This is optional and can be set to fix issues with the file to open</param>
    ''' <param name="DoNotRedirect">Determines whether to redirect output to console text area</param>
    ''' <param name="Cancellation">A token that, when cancelled, asks the process to stop gracefully with Ctrl+C. Only modular operations pass one</param>
    ''' <param name="ProgressReporter">Receives the percentage of the progress bar the process writes to its output. Only modular operations pass one</param>
    ''' <remarks>Any logging is done with DynaLog</remarks>
    Sub RunProcess(FilePath As String, CommandArguments As String, Optional WorkingDirectory As String = "", Optional DoNotRedirect As Boolean = False, Optional Cancellation As CancellationToken = Nothing, Optional ProgressReporter As Action(Of Double) = Nothing)
        Try
            DynaLog.LogMessage("Preparing to run process...")
            DynaLog.LogMessage("- Process path: " & Quote & FilePath & Quote)
            DynaLog.LogMessage("- Arguments: " & CommandArguments)
            DynaLog.LogMessage("- Working directory: " & Quote & WorkingDirectory & Quote)
            DynaLog.LogMessage("- Process command without redirecting output to console? " & If(DoNotRedirect, "Yes", "No"))
            DISMProc.StartInfo.FileName = FilePath
            DISMProc.StartInfo.Arguments = CommandArguments
            If WorkingDirectory <> "" Then
                DISMProc.StartInfo.WorkingDirectory = WorkingDirectory
            End If
            If Debugger.IsAttached Or DoNotRedirect Then
                DISMProc.StartInfo.CreateNoWindow = False
                DISMProc.StartInfo.WindowStyle = ProcessWindowStyle.Normal
            Else
                DISMProc.StartInfo.CreateNoWindow = True
                DISMProc.StartInfo.WindowStyle = ProcessWindowStyle.Hidden
            End If
            If DoNotRedirect Then
                DISMProc.Start()
                ConsoleCtrlHelper.WaitForExit(DISMProc, Cancellation)
                DismExitCode = DISMProc.ExitCode
            Else
                DismExitCode = DISM_LogView.StartProcess(DISMProc.StartInfo.FileName, DISMProc.StartInfo.Arguments, Cancellation, ProgressReporter)
            End If
            DynaLog.LogMessage("Process finished with exit code " & Hex(DismExitCode))
        Catch ex As Exception
            DynaLog.LogMessage("Could not run process. Error message: " & ex.Message)
        End Try
    End Sub

    ''' <summary>
    ''' Sets the DISM program to use and grabs its version information
    ''' </summary>
    Private Sub EnsureDismProgram()
        DynaLog.LogMessage("Setting DISM program and grabbing version information...")
        If DismProgram = "" AndAlso MainForm.Current IsNot Nothing Then DismProgram = MainForm.Current.DismExe
        If Not File.Exists(DismProgram) Then DismProgram = Environment.GetFolderPath(Environment.SpecialFolder.Windows) & "\system32\dism.exe"
        DismVersionChecker = FileVersionInfo.GetVersionInfo(DismProgram)
    End Sub

    Private Function GetTargetImage() As String
        Dim OperationUseQuotes As Boolean
        Dim targetImage As String

        OperationUseQuotes = Not Path.GetPathRoot(MountDir) = MountDir
        targetImage = If(OperationUseQuotes, Quote & MountDir & Quote, MountDir)
        DynaLog.LogMessage("Target image to pass to DISM command arguments: " & targetImage)
        Return targetImage
    End Function

    Private Sub ProgressBW_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles ProgressBW.DoWork
        DynaLog.LogMessage("Running planned steps with the image operation pipeline...")
        RunImageOperationPipeline()
    End Sub

    Sub SaveLog(LogFile As String)
        DynaLog.LogMessage("Saving contents of log to a file...")
        DynaLog.LogMessage("- Log destination: " & Quote & LogFile & Quote)
        DynaLog.LogMessage("Determining if log file exists...")
        If Not File.Exists(LogFile) Then
            DynaLog.LogMessage("Log file does not exist. Attempting to create it...")
            ' Create file
            Try
                File.WriteAllText(LogFile, String.Empty)
            Catch ex As Exception
                DynaLog.LogMessage("Could not create log file. Error message: " & ex.Message)
                LogView.AppendText(CrLf &
                                   ProgressLogText("Warning.The.Contents.Of.The.Log.Window.Could") & ex.Message)
                Exit Sub
            End Try
        End If
        Dim FileLength As Integer = 0
        FileLength = New FileInfo(LogFile).Length
        DynaLog.LogMessage("Size of log file in bytes: " & FileLength)
        Try
            If FileLength <> 0 Then
                File.AppendAllText(LogFile, CrLf & "==================== DISMTools Log Window Contents (" & DateTime.Now.ToString() & ") ====================", ASCII)
            Else
                File.AppendAllText(LogFile, "======================== DISMTools Log File ========================" & CrLf &
                                            "This is an automatically generated log file created by DISMTools." & CrLf &
                                            "This file can be viewed at any time to view successful and/or" & CrLf &
                                            "failed tasks." & CrLf & CrLf &
                                            "This log file is updated every time an operation is performed." & CrLf &
                                            "However, it does not contain the actual DISM log file, which is" & CrLf &
                                            "also automatically generated each time DISM is run from this" & CrLf &
                                            "program. These log files are named: " & CrLf &
                                            "                    " & Quote & "DISMTools-<date/time>.log" & Quote & "                    " & CrLf &
                                            "====================================================================", ASCII)
            End If
            File.AppendAllText(LogFile, CrLf & LogView.Text, ASCII)
        Catch ex As Exception
            DynaLog.LogMessage("Could not log this operation. Error message: " & ex.Message)
        End Try
    End Sub

    Sub SaveDismOutput(OutputFile As String)
        DynaLog.LogMessage("Saving DISM output to a file...")
        DynaLog.LogMessage("- Log destination: " & Quote & OutputFile & Quote)
        If String.IsNullOrEmpty(DISM_LogView.RichTextBox1.Text) Then
            DynaLog.LogMessage("There is no content to save.")
            Exit Sub
        End If
        Try
            If Not File.Exists(OutputFile) Then
                DynaLog.LogMessage("Attempting to create output file...")
                ' Create file
                Try
                    File.WriteAllText(OutputFile, String.Empty)
                Catch ex As Exception
                    DynaLog.LogMessage("Could not create log file. Error message: " & ex.Message)
                    LogView.AppendText(CrLf &
                                       ProgressLogText("Warning.The.Contents.Of.The.Log.Window.Could") & ex.Message)
                    Exit Sub
                End Try
            End If
            File.AppendAllText(OutputFile, DISM_LogView.RichTextBox1.Text, ASCII)
        Catch ex As Exception
            DynaLog.LogMessage("Could not log this operation. Error message: " & ex.Message)
        End Try
    End Sub

    Private Async Sub ProgressBW_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles ProgressBW.RunWorkerCompleted
        TaskList.Clear()
        FinishImageOperationPipeline()
        ClearItemLists()
        If PreventSystemFromSleeping Then
            ' Restore sleep mode
            DynaLog.LogMessage("Restoring system sleep mode...")
            PowerManagementHelper.EnableSystemSleepMode()
        End If
        ' Image operations update the program and explain their failures themselves (see ProgressPanel.ImageOperations.vb)
        Await CompleteImageOperationsAsync()
    End Sub

    ''' <summary>
    ''' Clears the lists of items to process, so items from a run don't leak into the next one
    ''' </summary>
    Private Sub ClearItemLists()
        imgIndexDeletionNames.Clear()
        pkgs.Clear()
        pkgRemovalNames.Clear()
        pkgRemovalFiles.Clear()
        featEnablementNames.Clear()
        featDisablementNames.Clear()
        capAdditionIds.Clear()
        capRemovalIds.Clear()
        ' The AppX package list belongs to the dialog that set it, so it is replaced instead of cleared
        appxAdditionPackageList = New List(Of AppxPackage)
        appxRemovalPackages.Clear()
        appxRemovalPkgNames.Clear()
        drvAdditionPkgs.Clear()
        drvAdditionFolderRecursiveScan.Clear()
        drvAdditionPackSources.Clear()
        drvRemovalPkgs.Clear()
    End Sub

    Sub GetErrorCode(Bypass As Boolean)
        If Bypass Then
            errCode = 0
        Else
            errCode = Hex(Decimal.ToInt32(DismExitCode))
        End If
        Select Case errCode
            Case 0
                IsSuccessful = True
            Case Else
                IsSuccessful = False
        End Select
    End Sub

    Private Sub ProgressPanel_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DynaLog.LogMessage("Preparing to start image operations...")
        Text = LocalizationService.ForSection("Progress")("Progress.Label")
        Label1.Text = LocalizationService.ForSection("Progress")("Image.Operations.Label")
        Label2.Text = LocalizationService.ForSection("Progress")("Wait.Tasks.Label")
        CancelButtonClosesDialog = False
        Cancel_Button.Text = LocalizationService.ForSection("Progress")("Cancel.Button")
        LogButton.Text = If(Not IsExpanded, LocalizationService.ForSection("Progress")("ShowLog.Label"), LocalizationService.ForSection("Progress")("HideLog.Label"))
        LinkLabel1.Text = LocalizationService.ForSection("Progress")("Show.Dismlog.File.Link")
        allTasks.Text = LocalizationService.ForSection("Progress")("Wait.Label")
        currentTask.Text = LocalizationService.ForSection("Progress")("CurrentTask.Label")
        If MainForm.ExpandedProgressPanel AndAlso Not IsExpanded Then
            LogButton.PerformClick()
        End If
        PreventSystemFromSleeping = MainForm.PreventSystemFromSleeping
        If PreventSystemFromSleeping Then
            ' Disable sleep mode now
            DynaLog.LogMessage("Preventing the system from sleeping...")
            PowerManagementHelper.DisableSystemSleepMode()
        End If
        taskCountLbl.Visible = False
        MainForm.bwBackgroundProcessAction = 0
        MainForm.bwGetImageInfo = True
        MainForm.bwGetAdvImgInfo = True
        AllDrivers = MainForm.AllDrivers
        BodyPanel.BorderStyle = BorderStyle.None
        If MainForm.CurrentImage IsNot Nothing Then
            ReferenceImage = MainForm.CurrentImage
            ImgVersion = MainForm.CurrentImage.ImageVersion
        End If
        ' Determine program colors
        BodyPanel.BackColor = CurrentTheme.BackgroundColor
        BodyPanel.ForeColor = CurrentTheme.ForegroundColor
        LogView.BackColor = CurrentTheme.BackgroundColor
        LogView.ForeColor = CurrentTheme.ForegroundColor
        DISM_LogView.RichTextBox1.BackColor = CurrentTheme.BackgroundColor
        DISM_LogView.RichTextBox1.ForeColor = CurrentTheme.ForegroundColor
        LogSwitcherPic1.Image = GetGlyphResource("options_logs")
        LogSwitcherPic2.Image = GetGlyphResource("options_output")
        LogSwitcherPic1.FlatAppearance.MouseOverBackColor = Color.DarkGray
        LogSwitcherPic1.FlatAppearance.MouseDownBackColor = Color.DimGray
        LogSwitcherPic2.FlatAppearance.MouseOverBackColor = Color.DarkGray
        LogSwitcherPic2.FlatAppearance.MouseDownBackColor = Color.DimGray
        LogSwitcherPic1.FlatAppearance.BorderColor = CurrentTheme.ForegroundColor
        LogSwitcherPic2.FlatAppearance.BorderColor = CurrentTheme.ForegroundColor
        CurrentPB.Value = 0
        AllPB.Value = 0
        If LogView.Text <> "" Then LogView.Clear()
        If DISM_LogView.RichTextBox1.Text <> "" Then DISM_LogView.RichTextBox1.Clear()
        ' The Cancel button is shown again when the steps are planned
        Cancel_Button.Visible = False
        ' If running, cancel background processes
        DynaLog.LogMessage("Detecting if background processes are busy...")
        If MainForm.ImgBW.IsBusy Then
            DynaLog.LogMessage("Background processes are running. Cancelling them...")
            ' Make form visible sooner. We may have to set more things up here,
            ' but we'll see
            Visible = True
            LogView.AppendText(ProgressLogText("Cancelling.Background.Processes"))
            MainForm.ImgBW.CancelAsync()
            While MainForm.ImgBW.IsBusy
                Application.DoEvents()
                Thread.Sleep(100)
            End While
            ' TODO: Grab items remaining to finish the background processes
        End If
        ' Cancel detector background worker which can interfere with image operations and cause crashes due to access violations
        DynaLog.LogMessage("Mounted image detector might be busy. Stopping it if it is...")
        MainForm.StopMountedImageDetector()
        DynaLog.LogMessage("Setting mount directory target for operations...")
        DynaLog.LogMessage("Images mounted in this system: " & MainForm.MountedImageList.Count)
        ' Go through all mounted images to determine which one to get info from with the DISM API,
        ' if a project has been loaded and if that project has a mounted image
        If MainForm.MountedImageList.Count > 0 Then
            Dim imageToProcess As WindowsImage = MainForm.MountedImageList.FirstOrDefault(Function(mountedImage) mountedImage.ImageMountDirectory = MainForm.MountDir)
            If imageToProcess IsNot Nothing Then
                mntString = imageToProcess.ImageMountDirectory
            End If
        End If
        If MainForm.OfflineManagement Then mntString = MainForm.MountDir
        DismProgram = MainForm.DismExe
        If MountDir = "" Then MountDir = MainForm.MountDir
        DISMProc.StartInfo.CreateNoWindow = False
        DynaLog.LogMessage("Setting log font settings...")
        Try
            If MainForm.LogFontIsBold Then
                LogView.Font = New Font(MainForm.LogFont, MainForm.LogFontSize, FontStyle.Bold)
            Else
                LogView.Font = New Font(MainForm.LogFont, MainForm.LogFontSize)
            End If
        Catch ex As Exception
            LogView.Font = New Font("Consolas", 11.25)
        End Try
        DISM_LogView.Font = LogView.Font
        MainForm.MenuDesc.Text = LocalizationService.ForSection("Progress")("Performing.Image.Ops.Button")
        MainForm.StatusStrip.BackColor = CurrentTheme.AccentColors(3)
        If Debugger.IsAttached Then
            IsDebugged = True
        Else
            IsDebugged = False
        End If
        LinkLabel1.Visible = False
        DynaLog.LogMessage("Detecting presence of directory in which operation logs are stored...")
        If Not Directory.Exists(Application.StartupPath & "\logs") Then
            Try
                Directory.CreateDirectory(Application.StartupPath & "\logs")
            Catch ex As Exception
                ' don't create such a folder then
            End Try
        End If
        ' Detect settings
        DynaLog.LogMessage("Configuring settings...")
        OnlineMgmt = MainForm.OnlineManagement
        AutoLogs = MainForm.AutoLogs
        LogPath = MainForm.LogFile
        LogLevel = MainForm.LogLevel
        UseScratchDir = MainForm.UseScratch
        AutoScratch = MainForm.AutoScrDir
        ScratchDirPath = MainForm.ScratchDir
        EnglishOut = MainForm.EnglishOutput
        SystemEditor = MainForm.SystemEditor
        DynaLog.LogMessage("Provided system editor for logs: " & Quote & SystemEditor & Quote)
        DynaLog.LogMessage("Checking if provided system editor exists...")
        If Not File.Exists(SystemEditor) Then
            DynaLog.LogMessage("Provided system editor does not exist. Defaulting to notepad...")
            SystemEditor = SystemEditorBackup
        End If
        DynaLog.LogMessage("Preparing scratch directory if program is configured to use default directories...")
        If UseScratchDir And AutoScratch And OnlineMgmt And Not Directory.Exists(Application.StartupPath & "\scratch") Then Directory.CreateDirectory(Application.StartupPath & "\scratch")
        GatherInitialSwitches()
        DynaLog.LogMessage("Detecting tasks in task list...")
        If TaskList IsNot Nothing AndAlso TaskList.Count > 0 Then
            DynaLog.LogMessage("Task count in task list: " & TaskList.Count)
        End If
        ' Plan the steps to run. This also sets the task count, the progress bars, and the Cancel button
        PlanImageOperations()
        taskCountLbl.Visible = True
        DynaLog.LogMessage("Getting state of image registry control panel...")
        If RegistryControlPanel.Visible Then
            DynaLog.LogMessage("Image registry control panel is open. Attempting to close...")
            RegistryControlPanel.Close()
            If RegistryControlPanel.Visible Then
                DynaLog.LogMessage("Second check determined the image registry control panel is still open. Cannot continue performing tasks until it's closed")
                LogView.AppendText(CrLf & ProgressLogText("The.Image.Registry.Hives.Need.To.Be.Unloaded"))
            End If
        End If
        If Not RegistryControlPanel.Visible Then
            DynaLog.LogMessage("The image registry control panel is no longer open. Performing tasks...")
            ProgressBW.RunWorkerAsync()
        Else
            DynaLog.LogMessage("The image registry control panel is still open.")
            Visible = True
            Application.DoEvents()
            Thread.Sleep(2000)
            Close()
        End If
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Try
            DynaLog.LogMessage("Checking if log file exists and opening it in Notepad...")
            If File.Exists(Application.StartupPath & "\logs\" & dateStr) Then
                Process.Start(SystemEditor, Application.StartupPath & "\logs\" & dateStr)
            ElseIf File.Exists(LogPath) Then
                Process.Start(SystemEditor, LogPath)
            End If
        Catch ex As Exception
            If Not File.Exists(SystemEditor) Then
                DynaLog.LogMessage("The system editor was not found on this system.")
                LogView.AppendText(CrLf & ProgressLogText("System.Editor.Was.Not.Found"))
            ElseIf Not File.Exists(Application.StartupPath & "\logs\" & dateStr) Or Not File.Exists(LogPath) Then
                DynaLog.LogMessage("The log file is not found on this system.")
                LogView.AppendText(CrLf & ProgressLogText("The.Log.File.Was.Not.Found"))
            End If
        End Try
    End Sub

    Private Sub BodyPanel_Paint(sender As Object, e As PaintEventArgs) Handles BodyPanel.Paint
        ControlPaint.DrawBorder(e.Graphics, BodyPanel.ClientRectangle, CurrentTheme.AccentColors(1), ButtonBorderStyle.Solid)
    End Sub

    Private Sub ProgressPanel_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        MainForm.MenuDesc.Text = LocalizationService.ForSection("Progress.Close")("Ready.Label")
        MainForm.StatusStrip.BackColor = CurrentTheme.AccentColors(1)
        MainForm.StartMountedImageDetector()
    End Sub

    Sub SwitchLogContext(Context As Integer)
        DynaLog.LogMessage("Switching operation log context...")
        DynaLog.LogMessage("- New Context: " & Context)
        If Context = 0 Then
            NativeMethods.SendMessage(LogView.Handle, &H115, 7, IntPtr.Zero)
        End If
        LogSwitcherPic1.FlatAppearance.BorderSize = If(Context = 0, 1, 0)
        LogSwitcherPic2.FlatAppearance.BorderSize = If(Context = 1, 1, 0)
        DT_OpLogs.Visible = (Context = 0)
        DISM_OpLogs.Visible = (Context = 1)
    End Sub

    Private Sub LogSwitcher1_LinkClicked(sender As Object, e As EventArgs) Handles LogSwitcherPic1.Click
        SwitchLogContext(0)
    End Sub

    Private Sub LogSwitcher2_LinkClicked(sender As Object, e As EventArgs) Handles LogSwitcherPic2.Click
        SwitchLogContext(1)
    End Sub

    Private Sub LogSwitcherPic1_MouseHover(sender As Object, e As EventArgs) Handles LogSwitcherPic1.MouseHover
        Dim olcText As String = ""
                olcText = LocalizationService.ForSection("Progress.Logs.Operation")("Label")
        WindowHelper.DisplayToolTip(sender, olcText)
    End Sub

    Private Sub LogSwitcherPic2_MouseHover(sender As Object, e As EventArgs) Handles LogSwitcherPic2.MouseHover
        Dim olcText As String = ""
                olcText = LocalizationService.ForSection("Progress.Logs.DismOutput")("Label")
        WindowHelper.DisplayToolTip(sender, olcText)
    End Sub

    Private Sub ProgressPanel_SizeChanged(sender As Object, e As EventArgs) Handles MyBase.SizeChanged
        If WindowState = FormWindowState.Maximized Then
            WindowState = FormWindowState.Normal
        End If
    End Sub
End Class
