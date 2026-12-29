#requires -version 5.0
#requires -runasadministrator
#                                              ....
#                                         .'^""""""^.
#      '^`'.                            '^"""""""^.
#     .^"""""`'                       .^"""""""^.                ---------------------------------------------------------
#      .^""""""`                      ^"""""""`                  | DISMTools 0.9                                         |
#       ."""""""^.                   `""""""""'           `,`    | The connected place for Windows system administration |
#         '`""""""`.                 """""""""^         `,,,"    ---------------------------------------------------------
#            '^"""""`.               ^""""""""""'.   .`,,,,,^    | Preinstallation Environment (PE) Helper               |
#              .^"""""`.            ."""""""",,,,,,,,,,,,,,,.    ---------------------------------------------------------
#                .^"""""^.        .`",,"""",,,,,,,,,,,,,,,,'     | (C) 2024-2027 CodingWonders Software                  |
#                  .^"""""^.    '`^^"",:,,,,,,,,,,,,,,,,,".      ---------------------------------------------------------
#                    .^"""""^.`+]>,^^"",,:,,,,,,,,,,,,,`.
#                      .^""";_]]]?)}:^^""",,,`'````'..
#                        .;-]]]?(xxxx}:^^^^'
#                       `+]]]?(xxxxxxxr},'
#                     .`:+]?)xxxxxxxxxxxr<.
#                   .`^^^^:(xxxxxxxxxxxxxxr>.
#                 .`^^^^^^^^I(xxxxxxxxxxxxxxr<.
#               .`^^^^^^^^^^^^I(xxxxxxxxxxxxxxr<.
#             .`^^^^^^^^^^^^^^^'`[xxxxxxxxxxxxxxr<.
#           .`^^^^^^^^^^^^^^^'    `}xxxxxxxxxxxxxxr<.
#          `^^":ll:"^^^^^^^'        `}xxxxxxxxxxxxxxr,
#         '^^^I-??]l^^^^^'            `[xxxxxxxxxxxxxx.          This script is provided AS IS, without any warranty. It shouldn't
#         '^^^,<??~,^^^'                `{xxxxxxxxxxxx.          do any damage to your computer, but you still need to be careful over
#          `^^^^^^^^^'                    `{xxxxxxxxr,           what you do with it.
#           .'`^^^`'                        `i1jrt[:.
using namespace System.Collections.Generic

[CmdletBinding(DefaultParameterSetName='Default')]
param (
    [Parameter(Mandatory = $true, Position = 0)] [ValidateSet('StartPEGen', 'StartSDSGen', 'StartApply', 'StartDevelopment', 'Help')] [string]$cmd,
    [Parameter(ParameterSetName = 'StartPEGen', Mandatory = $true, Position = 1)] [string]$arch,
    [Parameter(ParameterSetName = 'StartPEGen', Mandatory = $true, Position = 2)] [string]$imgFiles,
    [Parameter(ParameterSetName = 'StartPEGen', Mandatory = $true, Position = 3)] [string]$isoPath,
    [Parameter(ParameterSetName = 'StartPEGen', Position = 4)] [string]$unattendFile,
    [Parameter(ParameterSetName = 'StartPEGen', Position = 5)] [switch]$copyToVentoy,
    [Parameter(ParameterSetName = 'StartPEGen', Position = 6)] [switch]$bootex,
    [Parameter(ParameterSetName = 'StartPEGen', Position = 7)]
    [Parameter(ParameterSetName = 'StartSDSGen')] [switch]$includeSysDrivers,
    [Parameter(ParameterSetName = 'StartPEGen', Position = 8)] [string]$scratchPath = "",
    [Parameter(ParameterSetName = 'StartPEGen', Position = 9)] [string]$isoLabel = "DISMTools_PE",
    [Parameter(ParameterSetName = 'StartPEGen', Position = 10)] [switch]$onlyUEFI,
    [Parameter(ParameterSetName = 'StartSDSGen', Mandatory = $true, Position = 1)] [string]$wimPath,
    [Parameter(ParameterSetName = 'StartSDSGen')] [ValidateSet('x86', 'amd64', 'arm64')] [string]$sdsArch = "amd64",
    [Parameter(ParameterSetName = 'StartSDSGen')] [string]$cancelFile = "",
    [Parameter(ParameterSetName = 'StartSDSGen')] [string]$bootFilesPath = "",
    [Parameter(ParameterSetName = 'StartDevelopment', Mandatory = $true, Position = 1)] [string]$testArch,
    [Parameter(ParameterSetName = 'StartDevelopment', Mandatory = $true, Position = 2)] [string]$targetPath
)

enum PE_Arch {
    x86 = 0
    amd64 = 1
    # 32-bit ARM support has been removed in 0.7. Here lies the placement of such an architecture
    arm64 = 3
}

enum PartitionTableOverride {
    NoOverride = 0
    AlwaysMBR = 1
    AlwaysGPT = 2
}

enum BootPartitionFileSystem {
    NTFS = 0
    ReFS = 1
}

class TargetImage {
    [int]$index
    [string]$wimPath
    TargetImage() { $this.Init(@{} )}
    # Create constructor
    TargetImage([int]$index, [string]$wimPath) {
        $this.index = $index
        $this.wimPath = $wimPath
    }
}

class DiskLayout {
    [string]$espVolume
    [string]$bootVolume
    [string]$recoveryVolume

    DiskLayout([string]$esp, [string]$boot, [string]$recovery) {
        $this.espVolume = $esp
        $this.bootVolume = $boot
        $this.recoveryVolume = $recovery
    }
}

$tempDir = [IO.Path]::GetTempPath().TrimEnd("\")

if (([Security.Principal.WindowsPrincipal] [Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator) -eq $false)
{
    Write-Host "You need to run this script as an administrator"
    exit 1
}

function Get-KitsRoot {
    param (
        [Parameter(Mandatory = $true, Position = 0)] [bool]$wow64environment
    )

    $adk10KitsRoot = ""

    # if we set the wow64 bit on and we're on a 32-bit system, then we prematurely return the value
    if (($wow64environment -eq $true) -and (-not [Environment]::Is64BitOperatingSystem)) {
        return $adk10KitsRoot
    }

    $regPath = ""
    if ($wow64environment) {
        $regPath = "HKLM:\SOFTWARE\WOW6432Node\Microsoft\Windows Kits\Installed Roots"
    } else {
        $regPath = "HKLM:\SOFTWARE\Microsoft\Windows Kits\Installed Roots"
    }

    if ((Test-Path "$regPath") -eq $false) {
        return $adk10KitsRoot
    }

    try {
        $adk10KitsRoot = Get-ItemPropertyValue -Path $regPath -Name "KitsRoot10" -ErrorAction Stop
    } catch {
        Write-Host "Could not find ADK."
    }

    return $adk10KitsRoot
}

function Test-KitsRootPaths {
    param (
        [Parameter(Mandatory = $true, Position = 0)] [string]$adkKitsRootPath,
        [Parameter(Mandatory = $true, Position = 1)] [string]$adkKitsRootPath_WOW64Environ
    )

    if (Test-Path "$adkKitsRootPath") { return $true }
    if (Test-Path "$adkKitsRootPath_WOW64Environ") { return $true }

    return $false
}

function Start-PEGeneration
{
    <#
        .SYNOPSIS
            Generates a Preinstallation Environment (PE) that contains the Windows image specified in the GUI or via the command line
    #>
    $mountDirectory = ""
    $architecture = [PE_Arch]::($arch)
    $version = "0.9"
    Write-Host "DISMTools $version - Preinstallation Environment Helper"
    Write-Host "(c) 2024-2027. CodingWonders Software. Portions (c) CT Tech Group LLC; (c) JJ Fullmer"
    Write-Host "-----------------------------------------------------------"
    # Start PE generation
    Write-Host "Starting PE generation..."
    # Detect if the Windows ADK is present
    try
    {
        # RAYMAN prompted the change. YEAH!
        $adkKitsRoot = Get-KitsRoot -wow64environment $false
        $adkKitsRoot_WOW64Environ = Get-KitsRoot -wow64environment $true

        $expectedADKPath = "$($adkKitsRoot)Assessment and Deployment Kit"
        $expectedADKPath_WOW64Environ = "$($adkKitsRoot_WOW64Environ)Assessment and Deployment Kit"

        if (-not (Test-KitsRootPaths -adkKitsRootPath "$expectedADKPath" -adkKitsRootPath_WOW64Environ "$expectedADKPath_WOW64Environ")) {
            Write-Host "A Windows Assessment and Deployment Kit (ADK) could not be found on your system. Please install the Windows ADK for Windows 10 (or Windows 11), and its Windows PE plugin, and try again."
            Write-Host "`nPress ENTER to exit"
            Read-Host | Out-Null
            exit 1
        }

        $peToolsPath = ""

        if ($expectedADKPath -ne "Assessment and Deployment Kit") { $peToolsPath = $expectedADKPath }
        if (($peToolsPath -eq "") -and ($expectedADKPath_WOW64Environ -ne "Assessment and Deployment Kit")) { $peToolsPath = $expectedADKPath_WOW64Environ }

        if (-not (Test-Path "$peToolsPath")) {
            Write-Host "A Windows Assessment and Deployment Kit (ADK) could not be found on your system. Please install the Windows ADK for Windows 10 (or Windows 11), and its Windows PE plugin, and try again."
            Write-Host "`nPress ENTER to exit"
            Read-Host | Out-Null
            exit 1
        }

        Write-Host "Using $peToolsPath as the Preinstallation Environment tools path..."

        $taskRootDir = "$($env:SYSTEMDRIVE)\ISOTASKS"
        $taskId = [Random]::new().Next([int]::MaxValue)
        $taskRoot = "$taskRootDir\PEHelperRun_$taskId"

        if (-not (Test-Path "$taskRootDir")) {
            New-Item -Path "$taskRootDir" -ItemType Directory | Out-Null
        }

        $defaultPolicyCopied = $false
        $customPolicyCopied = $false

        if (Test-Path -Path "$((Get-Location).Path)\files\DefaultPolicy.reg" -PathType Leaf) {
            Copy-Item -Path "$((Get-Location).Path)\files\DefaultPolicy.reg" -Destination "$taskRootDir\$($taskId)_DefaultPolicy.reg" -Force
            $defaultPolicyCopied = $true
        }
        if (Test-Path -Path "$((Get-Location).Path)\files\CustomPolicy.reg" -PathType Leaf) {
            Copy-Item -Path "$((Get-Location).Path)\files\CustomPolicy.reg" -Destination "$taskRootDir\$($taskId)_CustomPolicy.reg" -Force
            $customPolicyCopied = $true
        }

        # We don't create the actual task root path because copype will do it for us

        Write-Host "Creating working directory and copying Preinstallation Environment (PE) files..."
        if ((Copy-PEFiles -peToolsPath "$peToolsPath\Windows Preinstallation Environment" -architecture $architecture -targetDir "$taskRoot") -eq $false)
        {
            Write-Host "Preinstallation Environment creation has failed in the PE file copy phase."
            # Present possible reason as to why
            Write-Host "`nMake sure that all of the required ADK components (Deployment Tools and the Windows PE add-on) are"
            Write-Host "installed on your computer. Try uninstalling your existing ADK and letting DISMTools install the"
            Write-Host "latest one for you. All of the pre-requisites will have been met."
            Write-Host "`nPress ENTER to exit"
            Read-Host | Out-Null
            exit 1
        }

        # We can now move the policy files to the actual task root
        if ($defaultPolicyCopied) {
            Move-Item -Path "$taskRootDir\$($taskId)_DefaultPolicy.reg" -Destination "$taskRoot\DefaultPolicy.reg" -Force
        }
        if ($customPolicyCopied) {
            Move-Item -Path "$taskRootDir\$($taskId)_CustomPolicy.reg" -Destination "$taskRoot\CustomPolicy.reg" -Force
        }

        Write-Host "Setting mount directory for operation..."
        $mountDirectory = "$taskRoot\mount"

        Write-Host "Mounting Windows image. Please wait..."
        if ((Start-DismCommand -Verb Mount -ImagePath "$taskRoot\media\sources\boot.wim" -ImageIndex 1 -MountPath "$mountDirectory") -eq $false)
        {
            Write-Host "Preinstallation Environment creation has failed in the PE image mount phase."
            Write-Host "`nPress ENTER to exit"
            Read-Host | Out-Null
            exit 1
        }
        if ((Test-Path "$((Get-Location).Path)\peUpdates") -and ((Get-ChildItem "$((Get-Location).Path)\peUpdates").Count -gt 0))
        {
            Write-Host "Applying Windows PE updates..."
            $updates = Get-ChildItem "$((Get-Location).Path)\peUpdates"
            $successfulUpdates = 0
            $failedUpdates = 0
            if ($updates.Count -gt 0)
            {
                foreach ($update in $updates)
                {
                    $curPkgIndex = $updates.IndexOf($update)
                    if (Test-Path "$update" -PathType Leaf)
                    {
                        Write-Progress -Activity "Adding updates..." -Status "Adding package $($curPkgIndex + 1) of $($updates.Count)" -PercentComplete (($curPkgIndex / $updates.Count) * 100)
                        if ((Start-DismCommand -Verb Add-Package -ImagePath "$mountDirectory" -PackagePath "$update") -eq $true)
                        {
                            $successfulUpdates++
                        }
                        else
                        {
                            $failedUpdates++
                        }
                    }
                }
                Write-Progress -Activity "Adding updates..." -Completed
                Write-Host "==================================================================="
                Write-Host "Update installation summary:"
                Write-Host "- Successful update installations: $successfulUpdates"
                Write-Host "- Failed update installations: $failedUpdates"
                Write-Host "==================================================================="
            }
            Write-Host "Saving changes..."
            Start-DismCommand -Verb Commit -ImagePath "$mountDirectory" | Out-Null
        }
        Write-Host "Copying Windows PE optional components. Please wait..."
        if ((Copy-PEComponents -peToolsPath "$peToolsPath\Windows Preinstallation Environment" -architecture $architecture -targetDir "$taskRoot") -eq $false)
        {
            Write-Host "Preinstallation Environment creation has failed in the PE optional component copy phase."
            Write-Host "`nPress ENTER to exit"
            Read-Host | Out-Null
            exit 1
        }
        Write-Host "Adding OS packages..."
        if ((Add-PEPackages -taskRoot "$taskRoot" -mountDirectory "$mountDirectory" -architecture $architecture) -eq $false)
        {
            Write-Host "Preinstallation Environment creation has failed in the PE package addition phase."
            Write-Host "`nPress ENTER to exit"
            Read-Host | Out-Null
            exit 1
        }
        Write-Host "Saving changes..."
        Start-DismCommand -Verb Commit -ImagePath "$mountDirectory" | Out-Null
        # Perform customization tasks later
        Write-Host "Beginning customizations..."
        if ((Start-PECustomization -taskRoot "$taskRoot" -ImagePath "$mountDirectory" -arch $architecture -testStartNet $false -includeSysDrivers $includeSysDrivers) -eq $false)
        {
            Write-Host "Preinstallation Environment creation has failed in the PE customization phase. Discarding changes..."
            Start-DismCommand -Verb Unmount -ImagePath "$mountDirectory" -Commit $false | Out-Null
            Write-Host "`nPress ENTER to exit"
            Read-Host | Out-Null
            exit 1
        }
        Write-Host "Unmounting image..."
        Start-DismCommand -Verb Unmount -ImagePath "$mountDirectory" -Commit $true | Out-Null
        Write-Host "PE generated successfully"
        # Continue ISO customization
        Write-Host "Copying image file(s). This can take some time..."
        $imgId = 1
        $imgFilesArray = $imgFiles.Split("|")
        $createImageFileMapping = $imgFilesArray.Count -gt 1
        $imageMappingObjects = [List[PSCustomObject]]::new()
        foreach ($imgFile in $imgFilesArray) {
            $totalTime = 0
            if (Test-Path "$imgFile" -PathType Leaf)
            {
                $destinationImageFileName = "install"
                if ($imgId -gt 1) {
                    $destinationImageFileName += "_$imgId"
                }
                $destinationImageFileExtension = [IO.Path]::GetExtension("$imgFile")
                $destinationImageFilePath = "$taskRoot\media\sources\$destinationImageFileName$destinationImageFileExtension"

                # Display initial stats
                Write-Host " --> Source Image File : $imgFile"
                Write-Host " --> Destination Path  : $destinationImageFilePath"
                Write-Host "Copying image file..."
                $totalTime = Measure-Command { Copy-Item -Path "$imgFile" -Destination "$destinationImageFilePath" -Force -Recurse -Container }
                if ($?)
                {
                    Write-Host "The image file has been copied successfully. Time taken: $($totalTime.Minutes) minutes, $($totalTime.Seconds) seconds"
                    $imgId++
                    # Create the mapping object if we need to
                    if ($createImageFileMapping) {
                        $imageMappingObjects.Add([PSCustomObject]@{SourceImage = "$imgFile"; DestinationImage = "$destinationImageFileName$destinationImageFileExtension"})
                    }
                }
                else
                {
                    Write-Host "The image file has not been copied successfully."
                }
            }
        }
        if ($imageMappingObjects.Count -gt 0) {
            $imageMappingObjects | Select-Object @{Name = 'Source File'; Expression = 'SourceImage'}, @{Name = 'Image in Disc'; Expression = 'DestinationImage'} | ConvertTo-Csv -Delimiter '|' -NoTypeInformation | Out-File -FilePath "$taskRoot\media\sources\imagemap.csv"
        }
        Write-Host "Copying setup tools..."
        Copy-Item -Path "$((Get-Location).Path)\PE_Helper.ps1" -Destination "$taskRoot\media" -Verbose -Force -Recurse -Container -ErrorAction SilentlyContinue
        New-Item -Path "$taskRoot\media\files\diskpart" -ItemType Directory | Out-Null
        Copy-Item -Path "$((Get-Location).Path)\files\diskpart\*.dp" -Destination "$taskRoot\media\files\diskpart" -Verbose -Force -Recurse -Container -ErrorAction SilentlyContinue
        New-Item -Path "$taskRoot\media\pxehelpers" -ItemType Directory | Out-Null
        Copy-Item -Path "$((Get-Location).Path)\pxehelpers\*" -Destination "$taskRoot\media\pxehelpers" -Verbose -Force -Recurse -Container -ErrorAction SilentlyContinue
        Copy-Item -Path "$((Get-Location).Path)\files\README1ST.TXT" -Destination "$taskRoot\media\README.TXT" -Verbose -Force -Recurse -Container -ErrorAction SilentlyContinue
        New-Item -Path "$taskRoot\media\Tools\DIM" -ItemType Directory | Out-Null
        Copy-Item -Path "$((Get-Location).Path)\tools\DIM\*" -Destination "$taskRoot\media\Tools\DIM" -Verbose -Force -Recurse -Container -ErrorAction SilentlyContinue
        Copy-Item -Path "$((Get-Location).Path)\files\*.sh" -Destination "$taskRoot\media" -Verbose -Force -Recurse -Container -ErrorAction SilentlyContinue
        Copy-Item -Path "$((Get-Location).Path)\files\boot_image_to_wds.bat" -Destination "$taskRoot\media" -Verbose -Force -Recurse -Container -ErrorAction SilentlyContinue
        Copy-Item -Path "$((Get-Location).Path)\files\install_image_to_wds.ps1" -Destination "$taskRoot\media" -Verbose -Force -Recurse -Container -ErrorAction SilentlyContinue
        if (($unattendFile -ne "") -and (Test-Path "$unattendFile" -PathType Leaf))
        {
            Write-Host "Unattended answer file has been detected. Copying to ISO file..."
            Copy-Item -Path "$unattendFile" -Destination "$taskRoot\media\unattend.xml" -Verbose -Force -Recurse -Container -ErrorAction SilentlyContinue
        }
        Write-Host "Deleting temporary files..."
        Remove-Item -Path "$taskRoot\OCs" -Recurse -Force -ErrorAction SilentlyContinue
        if ($?)
        {
            Write-Host "Temporary files have been deleted successfully"
        }
        else
        {
            Write-Host "Temporary files haven't been deleted successfully"
        }
        # Detect if HotInstall is present in the working directory and copy it to the ISO file
        if (Test-Path -Path "$((Get-Location).Path)\files\HotInstall.zip" -PathType Leaf) {
            Write-Host "HotInstall has been detected. Adding to ISO file to allow installations from full Windows environments..."
            Expand-Archive -Path "$((Get-Location).Path)\files\HotInstall.zip" -Destination "$taskRoot\media" -Force -ErrorAction SilentlyContinue
            if ($?)
            {
                Write-Host "HotInstall has been copied successfully."
            }
            else
            {
                Write-Host "HotInstall could not be copied."
            }
        }
        # Detect if Sysprep Preparator is present in the working directory and copy it to the ISO file
        if (Test-Path -Path "$((Get-Location).Path)\files\SysprepPreparator.zip" -PathType Leaf) {
            Write-Host "Sysprep Preparation Tool has been detected. Adding to ISO file..."
            New-Item -Path "$taskRoot\media\Tools\SysprepPreparator" -ItemType Directory | Out-Null
            Expand-Archive -Path "$((Get-Location).Path)\files\SysprepPreparator.zip" -Destination "$taskRoot\media\Tools\SysprepPreparator" -Force -ErrorAction SilentlyContinue
        }
        if (Test-Path -Path "$((Get-Location).Path)\tools\MainMenu") {
            Write-Host "The main menu has been detected. Adding to ISO file..."
            Copy-Item -Path "$((Get-Location).Path)\tools\MainMenu\*.*" -Destination "$taskRoot\media" -Force -Recurse -Verbose
            $autorunContents = @'

[autorun]
open=autorun.exe
icon=autorun.ico
'@
            $autoRunContents | Out-File -FilePath "$taskRoot\media\autorun.inf" -Encoding utf8 -Force
        }
        Write-Host "The ISO file structure has been successfully created. Creating ISO file..."
        $isoCreationSuccessful = $false
        if ($bootEx) {
            if ($onlyUEFI) {
                $isoCreationSuccessful = New-WinPEIso -taskRoot "$taskRoot" -peToolsPath $peToolsPath -isoLocation $isoPath -bootex -isoLabel "$isoLabel"
            } else {
                $isoCreationSuccessful = New-WinPEIso -taskRoot "$taskRoot" -peToolsPath $peToolsPath -isoLocation $isoPath -bootex -isoLabel "$isoLabel" -includeBIOS
            }
        } else {
            if ($onlyUEFI) {
                $isoCreationSuccessful = New-WinPEIso -taskRoot "$taskRoot" -peToolsPath $peToolsPath -isoLocation $isoPath -isoLabel "$isoLabel"
            } else {
                $isoCreationSuccessful = New-WinPEIso -taskRoot "$taskRoot" -peToolsPath $peToolsPath -isoLocation $isoPath -isoLabel "$isoLabel" -includeBIOS
            }
        }

        if (-not ($isoCreationSuccessful))
        {
            Write-Host "The ISO file has not been created successfully."
            Write-Host "Deleting temporary files..."
            Remove-Item -Path "$taskRoot" -Recurse -Force -ErrorAction SilentlyContinue
            Write-Host "`nPress ENTER to exit"
            Read-Host | Out-Null
            exit 1
        }
        Write-Host "Deleting temporary files..."
        Remove-Item -Path "$taskRoot" -Recurse -Force -ErrorAction SilentlyContinue
        if ($mountDirectory.StartsWith("$tempDir"))
        {
            Remove-Item -Path "$mountDirectory" -Recurse -Force -ErrorAction SilentlyContinue
        }
        Write-Host "The ISO file has been successfully created on the location you specified"
        Start-Sleep -Seconds 1
        if ($copyToVentoy)
        {
            Write-Host "Please insert a Ventoy drive and press ENTER. To create Ventoy drives, follow the guide over at https://www.ventoy.net/en/doc_start.html"
            Read-Host | Out-Null
            $volumes = Get-Volume
            if (($?) -and ($volumes.Count -gt 0))
            {
                foreach ($volume in $volumes)
                {
                    if ($volume -and $volume.FileSystemLabel -ieq "ventoy")
                    {
                        try
                        {
                            $destinationDrive = "$($volume.DriveLetter):\"
                            Write-Host "-------------------------------------------------------------------------------------"
                            Write-Host "  The ISO file is being copied to the Ventoy drive. This can take several minutes,   "
                            Write-Host "  depending on the speed of the target drive and your computer. Do not close this    "
                            Write-Host "  window -- it will be closed automatically after the process completes.             "
                            Write-Host "                                                                                     "
                            Write-Host "  Ventoy drive the ISO file will be copied to: `"$destinationDrive`"                 "
                            Write-Host "-------------------------------------------------------------------------------------"
                            $isoPathName = [IO.Path]::GetFileName("$isoPath")
                            Copy-Item -Path "$isoPath" -Destination "$destinationDrive$isoPathName" -Force -Recurse -Container
                            Write-Host "The ISO file has been successfully copied."
                        }
                        catch
                        {
                            Write-Host "Could not copy the ISO file to the Ventoy drive. You will have to do this manually."
                        }
                        Start-Sleep -Seconds 1
                    }
                }
            }
        }
        exit 0
    }
    catch
    {
        Write-Host "This process is unsuccessful as the following error occurred: $_"
        Write-Host "`nPress ENTER to exit"
        Read-Host | Out-Null
        exit 1
    }

}

function Write-SDSProgress {
    param (
        [Parameter(Mandatory, Position = 0)] [string]$step,
        [Parameter(Mandatory, Position = 1)] [int]$percent
    )
    # SDS Manager reads these lines
    Write-Host "@SDS|$percent|$step"
    if (($cancelFile -ne "") -and (Test-Path -Path "$cancelFile")) { throw "CANCELLED" }
}

function Start-SDSImageGeneration
{
    <#
        .SYNOPSIS
            Generates a Preinstallation Environment (PE) boot image for a System Deployment Services (SDS) server
        .DESCRIPTION
            The image is the same one that Start-PEGeneration puts in ISO files, plus the SDS marker. Clients get it from the
            network, so there are no installation images, disc tools or ISO file here. SDS Manager starts this without a
            window: it never waits for a key, and it always unmounts the image and removes its files.
    #>
    $architecture = [PE_Arch]::($sdsArch)
    # The customization phase uses this variable
    $version = "0.9"
    $taskRoot = ""
    $mountDirectory = ""
    $mounted = $false
    $exitCode = 1
    Write-Host "DISMTools $version - Preinstallation Environment Helper"
    Write-Host "(c) 2024-2027. CodingWonders Software. Portions (c) CT Tech Group LLC; (c) JJ Fullmer"
    Write-Host "-----------------------------------------------------------"
    Write-Host "Starting PE generation for System Deployment Services..."
    try
    {
        $peToolsPath = ""
        foreach ($kitsRoot in @((Get-KitsRoot -wow64environment $false), (Get-KitsRoot -wow64environment $true))) {
            if (($peToolsPath -eq "") -and ("$kitsRoot" -ne "") -and (Test-Path "$($kitsRoot)Assessment and Deployment Kit\Windows Preinstallation Environment\copype.cmd" -PathType Leaf)) {
                $peToolsPath = "$($kitsRoot)Assessment and Deployment Kit"
            }
        }
        if ($peToolsPath -eq "") { throw "The Windows Assessment and Deployment Kit (ADK) and its Windows PE add-on could not be found on your system." }
        Write-Host "Using $peToolsPath as the Preinstallation Environment tools path..."

        $taskRootDir = "$($env:SYSTEMDRIVE)\ISOTASKS"
        if (-not (Test-Path "$taskRootDir")) { New-Item -Path "$taskRootDir" -ItemType Directory | Out-Null }
        $taskRoot = "$taskRootDir\PEHelperRun_$([Random]::new().Next([int]::MaxValue))"
        $mountDirectory = "$taskRoot\mount"
        $bootImage = "$taskRoot\media\sources\boot.wim"

        Write-SDSProgress FILES 2
        if ((Copy-PEFiles -peToolsPath "$peToolsPath\Windows Preinstallation Environment" -architecture $architecture -targetDir "$taskRoot") -eq $false) {
            throw "The Windows PE files could not be copied. Make sure that the Deployment Tools and the Windows PE add-on of the ADK are installed."
        }
        foreach ($policyFile in @("DefaultPolicy.reg", "CustomPolicy.reg")) {
            if (Test-Path -Path "$((Get-Location).Path)\files\$policyFile" -PathType Leaf) {
                Copy-Item -Path "$((Get-Location).Path)\files\$policyFile" -Destination "$taskRoot\$policyFile" -Force
                # There is one setting for the connection attempts of the network helpers, and it is written for the WDS
                # helper. The SDS helper has a policy of its own: it gets the same value.
                $policyLines = [List[string]](Get-Content -Path "$taskRoot\$policyFile")
                $attempts = $policyLines | Where-Object { $_ -match '^"WDSHCConnAttempts"=(.+)$' } | Select-Object -Last 1
                if (($null -ne $attempts) -and (-not ($policyLines -match '^"SDSHCConnAttempts"='))) {
                    $policyLines.Insert($policyLines.IndexOf($attempts) + 1, $attempts.Replace("WDSHCConnAttempts", "SDSHCConnAttempts"))
                    [IO.File]::WriteAllLines("$taskRoot\$policyFile", $policyLines, (New-Object System.Text.UTF8Encoding $false))
                }
            }
        }

        Write-SDSProgress MOUNT 10
        Mount-WindowsImage -ImagePath "$bootImage" -Index 1 -Path "$mountDirectory" -ErrorAction Stop | Out-Null
        $mounted = $true

        if (Test-Path "$((Get-Location).Path)\peUpdates") {
            foreach ($update in @(Get-ChildItem "$((Get-Location).Path)\peUpdates" -File)) {
                Write-SDSProgress UPDATES 15
                if ((Start-DismCommand -Verb Add-Package -ImagePath "$mountDirectory" -PackagePath "$($update.FullName)") -eq $false) {
                    Write-Host "Could not add the update $($update.Name)."
                }
            }
        }

        Write-SDSProgress COMPONENTS 18
        # The function also outputs the folders it creates; its result comes last
        if (@(Copy-PEComponents -peToolsPath "$peToolsPath\Windows Preinstallation Environment" -architecture $architecture -targetDir "$taskRoot")[-1] -eq $false) {
            throw "The Windows PE optional components could not be copied."
        }
        $packageProgress = { param($index, $count) Write-SDSProgress PACKAGES (22 + [int](40 * $index / $count)) }
        $packagesAdded = Add-PEPackages -taskRoot "$taskRoot" -mountDirectory "$mountDirectory" -architecture $architecture -onPackage $packageProgress
        if (($cancelFile -ne "") -and (Test-Path -Path "$cancelFile")) { throw "CANCELLED" }
        if ($packagesAdded -eq $false) { throw "The Windows PE optional components could not be added." }

        Write-SDSProgress CUSTOMIZE 64
        Start-PECustomization -taskRoot "$taskRoot" -imagePath "$mountDirectory" -arch $architecture -testStartNet $false -includeSysDrivers $includeSysDrivers | Out-Host
        # The customization phase goes on after errors. Without these the image is of no use to SDS.
        foreach ($required in @("Windows\System32\startnet.cmd", "Windows\System32\WindowsPowerShell\v1.0\powershell.exe", "pxehelpers\PXEHelpers.Startup.ps1", "pxehelpers\sds\sdshelper.ps1", "pxehelpers\sds\SDSClient.Common.ps1", "DTPE.PolicyHelper.ps1")) {
            if (-not (Test-Path -Path "$mountDirectory\$required" -PathType Leaf)) { throw "The image could not be customized: $required is missing." }
        }

        Write-SDSProgress MARKER 80
        # startnet.cmd and the SDS helper look for this file to know that the computer started from an SDS server.
        # It must not be in the images of ISO files: they would not start local installations.
        [IO.File]::WriteAllText("$mountDirectory\Windows\System32\__SDS__", "DISMTools System Deployment Services boot image`r`n")

        if ($bootFilesPath -ne "") {
            # wimboot needs these next to the image. They are taken now, while it is mounted.
            New-Item -Path "$taskRoot\bootfiles" -ItemType Directory -Force | Out-Null
            foreach ($bootFile in @("BCD", "boot.sdi")) {
                Copy-Item -Path "$mountDirectory\Windows\Boot\DVD\EFI\$bootFile" -Destination "$taskRoot\bootfiles" -Force -ErrorAction Stop
            }
        }

        Write-SDSProgress UNMOUNT 82
        Dismount-WindowsImage -Path "$mountDirectory" -Save -ErrorAction Stop | Out-Null
        $mounted = $false

        Write-SDSProgress COPY 94
        Copy-Item -Path "$bootImage" -Destination "$wimPath.partial" -Force -ErrorAction Stop
        if ($bootFilesPath -ne "") { Copy-Item -Path "$taskRoot\bootfiles\*" -Destination "$bootFilesPath" -Force -ErrorAction Stop }
        Move-Item -Path "$wimPath.partial" -Destination "$wimPath" -Force -ErrorAction Stop
        Write-Host "The boot image has been created successfully."
        Write-Host "@SDS|100|DONE"
        $exitCode = 0
    }
    catch
    {
        if ("$_" -eq "CANCELLED") {
            Write-Host "@SDS|0|CANCELLED"
        } else {
            Write-Host "This process is unsuccessful as the following error occurred: $_"
            Write-Host "@SDS|0|ERROR|$(("$_" -replace '\s+', ' ').Trim())"
        }
    }
    finally
    {
        if ($mounted) {
            Write-Host "Discarding the mounted image..."
            Dismount-WindowsImage -Path "$mountDirectory" -Discard -ErrorAction SilentlyContinue | Out-Null
        }
        Remove-Item -Path "$wimPath.partial" -Force -ErrorAction SilentlyContinue
        if ("$taskRoot" -ne "") { Remove-Item -Path "$taskRoot" -Recurse -Force -ErrorAction SilentlyContinue }
    }
    exit $exitCode
}

function Copy-PEFiles
{
    <#
        .SYNOPSIS
            Copies the Preinstallation Environment (PE) files to a temporary folder in the working directory
        .PARAMETER peToolsPath
            The path of the Preinstallation Environment (PE) tools. By default, this is "Program Files\Windows Kits\10\Assessment and Deployment Kit\Deployment Tools"
        .PARAMETER architecture
            The architecture of the target Preinstallation Environment (PE). Valid options: x86, amd64, arm64
        .PARAMETER targetDir
            The target directory to copy the Preinstallation Environment (PE) files to
        .EXAMPLE
            Copy-PEFiles -peToolsPath "C:\Program Files\Windows Kits\10\Assessment and Deployment Kit\Deployment Tools" -architecture amd64 -targetDir "ISOTEMP"
    #>
    param (
        [Parameter(Mandatory = $true, Position = 0)] [string]$peToolsPath,
        [Parameter(Mandatory = $true, Position = 1)] [PE_Arch]$architecture,
        [Parameter(Mandatory = $true, Position = 2)] [string]$targetDir
    )
    try
    {
        $og_Location = (Get-Location).Path
        Set-Location $peToolsPath
        # Set required environment variables
        Set-Item -Path "env:WinPERoot" -Value "$peToolsPath"
        if ([Environment]::Is64BitOperatingSystem)
        {
            Set-Item -Path "env:OSCDImgRoot" -Value "$peToolsPath\..\Deployment Tools\amd64\Oscdimg"
        }
        else
        {
            Set-Item -Path "env:OSCDImgRoot" -Value "$peToolsPath\..\Deployment Tools\x86\Oscdimg"
        }
        # ADK 10.1.26100.2454 and later copype's call the DISM executable to grab the boot binaries signed with the "Windows UEFI CA 2023" certificate.
        # This relies on yet another environment variable created by DandISetEnv.bat. Create it for our caller for copype to work. This should not matter
        # on older assessment and deployment kits, since they use this variable for nothing.
        #
        # CopyPE sets this variable to its version of DISM. We'll use the system DISM. Basically, all dism executables can mount images with readonly
        # privileges.
        Set-Item -Path "env:DISMRoot" -Value "$env:SYSTEMROOT\system32"
        $copype = Start-Process -FilePath "$peToolsPath\copype.cmd" -ArgumentList "$architecture `"$targetDir`"" -Wait -PassThru -NoNewWindow
        if ($copype.ExitCode -eq 0)
        {
            Write-Host "PE files copied successfully."
        }
        else
        {
            Write-Host "Failed to copy PE files."
        }
        Set-Location $og_Location
        return $($copype.ExitCode -eq 0)
    }
    catch
    {
        Write-Host "Failed to copy PE files."
        return $false
    }
}

function Copy-PEComponents
{
    <#
        .SYNOPSIS
            Copies the Preinstallation Environment (PE) component files to a temporary folder in the working directory
        .PARAMETER peToolsPath
            The path of the Preinstallation Environment (PE) tools. By default, this is "Program Files\Windows Kits\10\Assessment and Deployment Kit\Deployment Tools"
        .PARAMETER architecture
            The architecture of the target Preinstallation Environment (PE). Valid options: x86, amd64, arm64
        .PARAMETER targetDir
            The target directory to copy the Preinstallation Environment (PE) component files to
        .EXAMPLE
            Copy-PEComponents -peToolsPath "C:\Program Files\Windows Kits\10\Assessment and Deployment Kit\Deployment Tools" -architecture amd64 -targetDir "ISOTEMP"
    #>
    param (
        [Parameter(Mandatory = $true, Position = 0)] [string]$peToolsPath,
        [Parameter(Mandatory = $true, Position = 1)] [PE_Arch]$architecture,
        [Parameter(Mandatory = $true, Position = 2)] [string]$targetDir
    )
    try
    {
        New-Item -ItemType Directory -Path "$targetDir\OCs"
        New-Item -ItemType Directory -Path "$targetDir\OCs\en-US"
        $general_OCs = Get-ChildItem -Path "$peToolsPath\$($architecture.ToString())\WinPE_OCs" -File
        $loc_OCs = Get-ChildItem -Path "$peToolsPath\$($architecture.ToString())\WinPE_OCs\en-US" -File
        $copied = 0
        $totalSize = 1

        $OC_Count = $general_OCs.Count
        $OC_CurrentIndex = 0
        foreach ($file in $general_OCs)
        {
            $OC_CurrentIndex = $general_OCs.IndexOf($file)
            Write-Progress -Activity "Copying language-neutral Optional Components..." -Status "Copying Optional Component package $($OC_CurrentIndex + 1) of $($OC_Count)..." -PercentComplete (($OC_CurrentIndex / $OC_Count) * 100)
            Copy-Item -Path "$peToolsPath\$($architecture.ToString())\WinPE_OCs\$($file.Name)" -Destination "$targetDir\OCs" -Force
        }
        Write-Progress -Activity "Copying language-neutral Optional Components..." -Completed

        # Reset counters and begin counting again
        $OC_Count = $loc_OCs.Count
        $OC_CurrentIndex = 0
        foreach ($file in $loc_OCs)
        {
            $OC_CurrentIndex = $loc_OCs.IndexOf($file)
            Write-Progress -Activity "Copying language-specific Optional Components..." -Status "Copying Optional Component package $($OC_CurrentIndex + 1) of $($OC_Count) for English (United States)..." -PercentComplete (($OC_CurrentIndex / $OC_Count) * 100)
            Copy-Item -Path "$peToolsPath\$($architecture.ToString())\WinPE_OCs\en-US\$($file.Name)" -Destination "$targetDir\OCs\en-US" -Force
        }
        Write-Progress -Activity "Copying language-specific Optional Components..." -Completed
        Write-Host "PE components have been copied successfully."
        return $true
    }
    catch
    {
        Write-Host "Failed to copy PE optional components."
        return $false
    }
}

function Add-PEPackages {
    param (
        [Parameter(Mandatory, Position = 0)] [string]$taskRoot,
        [Parameter(Mandatory, Position = 1)] [string]$mountDirectory,
        [Parameter(Mandatory, Position = 2)] [PE_Arch]$architecture,
        # Called before each package with its position and the number of packages
        [Parameter(Position = 3)] [scriptblock]$onPackage = $null
    )

    try
    {
        $pkgs = [List[string]]::new()
        $pkgs.Add("$taskRoot\OCs\WinPE-NetFx.cab")
        $pkgs.Add("$taskRoot\OCs\en-US\WinPE-NetFx_en-us.cab")
        $pkgs.Add("$taskRoot\OCs\WinPE-WMI.cab")
        $pkgs.Add("$taskRoot\OCs\en-US\WinPE-WMI_en-us.cab")
        $pkgs.Add("$taskRoot\OCs\WinPE-PowerShell.cab")
        $pkgs.Add("$taskRoot\OCs\en-US\WinPE-PowerShell_en-us.cab")
        $pkgs.Add("$taskRoot\OCs\WinPE-DismCmdlets.cab")
        $pkgs.Add("$taskRoot\OCs\en-US\WinPE-DismCmdlets_en-us.cab")
        $pkgs.Add("$taskRoot\OCs\WinPE-SecureStartup.cab")
        $pkgs.Add("$taskRoot\OCs\en-US\WinPE-SecureStartup_en-us.cab")
        $pkgs.Add("$taskRoot\OCs\WinPE-EnhancedStorage.cab")
        $pkgs.Add("$taskRoot\OCs\en-US\WinPE-EnhancedStorage_en-us.cab")
        $pkgs.Add("$taskRoot\OCs\WinPE-StorageWMI.cab")
        $pkgs.Add("$taskRoot\OCs\en-US\WinPE-StorageWMI_en-us.cab")
        $pkgs.Add("$taskRoot\OCs\WinPE-WDS-Tools.cab")
        $pkgs.Add("$taskRoot\OCs\en-US\WinPE-WDS-Tools_en-us.cab")
        $pkgs.Add("$taskRoot\OCs\WinPE-SecureBootCmdlets.cab")
        # Add ARM64EC packages
        if ($architecture -eq 'arm64') {
            $pkgs.Add("$taskRoot\OCs\WinPE-x64-Support.cab")
            $pkgs.Add("$taskRoot\OCs\en-US\WinPE-x64-Support_en-us.cab")
        }
        $pkgCount = $pkgs.Count
        $curPkgIndex = 0
        foreach ($pkg in $pkgs)
        {
            $curPkgIndex = $pkgs.IndexOf($pkg)
            Write-Progress -Activity "Adding OS packages..." -Status "Adding OS package $($curPkgIndex + 1) of $($pkgCount): `"$([IO.Path]::GetFileNameWithoutExtension($pkg))`"..." -PercentComplete (($curPkgIndex / $pkgCount) * 100)
            if ($null -ne $onPackage) { & $onPackage $curPkgIndex $pkgCount }
            if (Test-Path $pkg -PathType Leaf)
            {
                Start-DismCommand -Verb Add-Package -ImagePath "$mountDirectory" -PackagePath $pkg | Out-Null
            }
        }
        Write-Progress -Activity "Adding OS packages..." -Completed
        return $true
    }
    catch
    {
        return $false
    }
}

function Start-PECustomization
{
    <#
        .SYNOPSIS
            Starts the customization process of the Windows Preinstallation Environment (PE). This is a process required for the installer to work
        .PARAMETER imagePath
            The path of the mounted Windows PE image
        .PARAMETER arch
            The architecture of the target Windows PE image, which is used to customize the wallpaper
        .PARAMETER testStartNet
            Customizes the "startnet.cmd" file for WinPE testing
        .PARAMETER includeSysDrivers
            Determines whether to include system SCSI adapters and network controllers in the Windows image.
        .EXAMPLE
            Start-PECustomization -imagePath "<Mount Directory>" -arch "amd64" -testStartNet $false
    #>
    param (
        [Parameter(Mandatory, Position = 0)] [string]$taskRoot,
        [Parameter(Mandatory = $true, Position = 1)] [string]$imagePath,
        [Parameter(Mandatory = $true, Position = 2)] [PE_Arch]$arch,
        [Parameter(Mandatory = $true, Position = 3)] [bool]$testStartNet,
        [Parameter(Mandatory = $true, Position = 4)] [bool]$includeSysDrivers
    )
    try
    {
        $imageID = [Random]::new().Next([int]::MaxValue)

        Write-Host "Associated image ID $imageID to the current image."

        if (Test-Path "$imagePath\Windows\system32\winpe.jpg" -PathType Leaf)
        {
            try
            {
                Write-Host "CUSTOMIZATION STEP - Change Wallpaper" -BackgroundColor DarkGreen
                Write-Host "Taking ownership of wallpaper..."
                takeown /F "$imagePath\Windows\system32\winpe.jpg" /A
                Write-Host "Setting Access Control Lists (ACLs) for wallpaper using icacls..."
                icacls "$imagePath\Windows\system32\winpe.jpg" /grant "$(Get-LocalizedUsers -admins $true):(M)" | Out-Host
                icacls "$imagePath\Windows\system32\winpe.jpg" /grant "$(Get-LocalizedUsers -admins $false):(M)" | Out-Host
                Write-Host "Changing wallpaper..."
                if (Test-Path -Path "$((Get-Location).Path)\backgrounds\wallpaper.jpg" -PathType Leaf) {
                    # A wallpaper override has been detected. We'll use it instead.
                    Copy-Item -Path "$((Get-Location).Path)\backgrounds\wallpaper.jpg" -Destination "$imagePath\Windows\system32\winpe.jpg" -Force
                } else {
                    switch ($arch)
                    {
                        x86 {
                            Copy-Item -Path "$((Get-Location).Path)\backgrounds\winpe_x86.jpg" -Destination "$imagePath\Windows\system32\winpe.jpg" -Force
                        }
                        amd64 {
                            Copy-Item -Path "$((Get-Location).Path)\backgrounds\winpe_amd64.jpg" -Destination "$imagePath\Windows\system32\winpe.jpg" -Force
                        }
                        arm64 {
                            Copy-Item -Path "$((Get-Location).Path)\backgrounds\winpe_arm64.jpg" -Destination "$imagePath\Windows\system32\winpe.jpg" -Force
                        }
                        default {
                            Copy-Item -Path "$((Get-Location).Path)\backgrounds\winpe_amd64.jpg" -Destination "$imagePath\Windows\system32\winpe.jpg" -Force
                        }
                    }
                }
                Write-Host "Wallpaper changed"
            }
            catch
            {
                Write-Host "Could not change wallpaper..."
            }
        }
        try
        {
            Write-Host "CUSTOMIZATION STEP - Change Terminal Settings" -BackgroundColor DarkGreen
            Write-Host "Opening registry..."
            if (Open-PERegistry -regFile "$imagePath\Windows\system32\config\DEFAULT" -regName "PE_DefUser_$imageID" -regLoad $true)
            {
                Write-Host "Setting window position..."
                Set-ItemProperty -Path "HKLM:\PE_DefUser_$imageID\Console" -Name "WindowPosition" -Value 6291480
                Write-Host "Closing registry..."
                Open-PERegistry -regFile "$imagePath\Windows\system32\config\DEFAULT" -regName "PE_DefUser_$imageID" -regLoad $false
            }
            else
            {
                Write-Host "Could not modify terminal settings"
            }
        }
        catch
        {
            Write-Host "Could not modify terminal settings"
        }
        $supportedArchitectures = [List[string]]::new()
        $supportedArchitectures.Add("x86")
        $supportedArchitectures.Add("amd64")
        $supportedArchitectures.Add("arm64")
        if ($supportedArchitectures.Contains($arch.ToString()))
        {
            try
            {
                Write-Host "CUSTOMIZATION STEP - Prepare System for Graphical Applications" -BackgroundColor DarkGreen
                Write-Host "Opening registry..."
                if (Open-PERegistry -regFile "$imagePath\Windows\system32\config\SOFTWARE" -regName "WINPESOFT_$imageID" -regLoad $true)
                {
                    Write-Host "Setting CLSID keys..."
                    $clsidKey = "HKLM\WINPESOFT_$imageID\Classes\CLSID\{AE054212-3535-4430-83ED-D501AA6680E6}"
                    reg add "$clsidKey" /f
                    reg add "$clsidKey" /f /ve /t REG_SZ /d "Shell Name Space ListView"
                    reg add "$clsidKey\InprocServer32" /f
                    reg add "$clsidKey\InprocServer32" /f /ve /t REG_EXPAND_SZ /d "%SystemRoot%\system32\explorerframe.dll"
                    reg add "$clsidKey\InprocServer32" /f /v "ThreadingModel" /t REG_SZ /d "Apartment"
                    Write-Host "Closing registry..."
                    reg unload "HKLM\WINPESOFT_$imageID"
                    if (-not $?)
                    {
                        $attempts = 0
                        do
                        {
                            $attempts += 1
                            Start-Sleep -Milliseconds 500
                            reg unload "HKLM\WINPESOFT_$imageID"
                        } until ($?)
                        Write-Host "Registry closed successfully after $($attempts + 1) attempt(s)"
                    }
                }
                else
                {
                    Write-Host "Could not prepare the system for graphical applications"
                }
                Write-Host "Copying DLL files..."
                switch ($arch)
                {
                    x86 {
                        Copy-Item -Path "\Windows\system32\ExplorerFrame.dll" -Destination "$imagePath\Windows\system32" -Force -Verbose
                    }
                    {($arch -eq 'amd64') -or ($arch -eq 'arm64')} {
                        Copy-Item -Path "\Windows\system32\ExplorerFrame.dll" -Destination "$imagePath\Windows\system32" -Force -Verbose
                        Copy-Item -Path "\Windows\SysWOW64\ExplorerFrame.dll" -Destination "$imagePath\Windows\SysWOW64" -Force -Verbose
                    }
                }
                Write-Host "Creating folders..."
                New-Item -Path "$imagePath\Windows\system32\config\systemprofile\Desktop" -ItemType Directory -Force
                Write-Host "The target system is now ready for graphical applications"
            }
            catch
            {
                Write-Host "Could not prepare the system for graphical applications"
            }
            try
            {
                Write-Host "CUSTOMIZATION STEP - Copy First-Party Tools" -BackgroundColor DarkGreen
                Write-Host "Copying Driver Installation Module..."
                New-Item -Path "$imagePath\Tools\DIM" -ItemType Directory | Out-Null
                Copy-Item -Path "$((Get-Location).Path)\tools\DIM\*" -Destination "$imagePath\Tools\DIM" -Verbose -Force -Recurse -Container -ErrorAction SilentlyContinue
                New-Item -Path "$imagePath\Tools\BDE-GUI" -ItemType Directory | Out-Null
                Copy-Item -Path "$((Get-Location).Path)\tools\BDE-GUI\*" -Destination "$imagePath\Tools\BDE-GUI" -Verbose -Force -Recurse -Container -ErrorAction SilentlyContinue
                Write-Host "First-party tools have been successfully copied."
            }
            catch
            {
                Write-Host "Could not copy first-party tools."
            }
        }
        try
        {
            Write-Host "CUSTOMIZATION STEP - Change Startup Commands" -BackgroundColor DarkGreen
            Write-Host "Changing startup commands..."
            Copy-Item -Path "$((Get-Location).Path)\files\startup\startnet.cmd" -Destination "$imagePath\Windows\system32\startnet.cmd" -Force
            if ($testStartNet)
            {
                $contents = Get-Content -Path "$imagePath\Windows\system32\startnet.cmd"
                $contents[5] = "set debug=2"
                Set-Content -Path "$imagePath\Windows\system32\startnet.cmd" -Value $contents -Force
            }
            Copy-Item -Path "$((Get-Location).Path)\files\startup\StartInstall.ps1" -Destination "$imagePath\StartInstall.ps1" -Force
            Copy-Item -Path "$((Get-Location).Path)\files\startup\ChangeKeyboardLayout*.ps1" -Destination "$imagePath" -Force
            Copy-Item -Path "$((Get-Location).Path)\files\startup\DTPE_Inventory.ps1" -Destination "$imagePath\DTPE_Inventory.ps1" -Force
            Copy-Item -Path "$((Get-Location).Path)\files\startup\DTPE.PolicyHelper.ps1" -Destination "$imagePath\DTPE.PolicyHelper.ps1" -Force
            Copy-Item -Path "$((Get-Location).Path)\files\startup\ShowWatermark.ps1" -Destination "$imagePath\ShowWatermark.ps1" -Force
            Copy-Item -Path "$((Get-Location).Path)\files\dim_start\dimstart.bat" -Destination "$imagePath\dimstart.bat" -Force
            Copy-Item -Path "$((Get-Location).Path)\files\startup\menu.ps1" -Destination "$imagePath\menu.ps1" -Force
            Copy-Item -Path "$((Get-Location).Path)\files\rollback_utils\rollback.bat" -Destination "$imagePath\rollback.bat" -Force
            New-Item -Path "$imagePath\scripts" -ItemType Directory | Out-Null
            Copy-Item -Path "$((Get-Location).Path)\files\scripts\*" -Destination "$imagePath\scripts" -Verbose -Force -Recurse -Container -ErrorAction SilentlyContinue
            Write-Host "Startup commands changed"
        }
        catch
        {
            Write-Host "Could not change startup commands"
        }
        try
        {
            Write-Host "CUSTOMIZATION STEP - Miscellaneous Registry Edits" -BackgroundColor DarkGreen
            Write-Host "-- PowerShell Execution Policy --"
            if (-not (Open-PERegistry -regFile "$imagePath\Windows\system32\config\SOFTWARE" -regName "WINPESOFT_$imageID" -regLoad $true)) { throw }
            reg add "HKLM\WINPESOFT_$imageID\Microsoft\PowerShell\1\ShellIds\Microsoft.PowerShell" /v "ExecutionPolicy" /t REG_SZ /d "Unrestricted" /f
            reg add "HKLM\WINPESOFT_$imageID\DISMTools" /f
            reg add "HKLM\WINPESOFT_$imageID\DISMTools\Preinstallation Environment" /f
            reg add "HKLM\WINPESOFT_$imageID\DISMTools\Preinstallation Environment" /f /v "MinBuild" /t REG_SZ /d "$version"
            $codename = "discovery"
            if (Test-Path -Path "$((Get-Location).Path)\version" -PathType Leaf) {
                reg add "HKLM\WINPESOFT_$imageID\DISMTools\Preinstallation Environment" /f /v "FullBuild" /t REG_SZ /d "$($version).dtpe_$codename.$(Get-Content -Path "$((Get-Location).Path)\version")"
            } else {
                reg add "HKLM\WINPESOFT_$imageID\DISMTools\Preinstallation Environment" /f /v "FullBuild" /t REG_SZ /d "$($version).dtpe_$codename.$((Get-Date).ToString('yyMMdd-HHmm'))"
            }
            Open-PERegistry -regFile "$imagePath\Windows\system32\config\SOFTWARE" -regName "WINPESOFT_$imageID" -regLoad $false
            Write-Host "Registry changed."
        }
        catch
        {
            Write-Host "Could not change registry..."
        }
        try
        {
            Write-Host "CUSTOMIZATION STEP - Prepare System for Network-based Installations" -BackgroundColor DarkGreen
            Write-Host "Preparing NetInstall..."
            New-Item -Path "$imagePath\pxehelpers" -ItemType Directory | Out-Null
            Copy-Item -Path "$((Get-Location).Path)\pxehelpers\*" -Destination "$imagePath\pxehelpers" -Verbose -Force -Recurse -Container -ErrorAction SilentlyContinue

            # for SDS we do not need some things
            Remove-Item -Path "$imagePath\pxehelpers\sds\sdsserver\*" -Verbose -Force -Recurse

            Write-Host "The target system is now ready for network-based installations"
        }
        catch
        {
            Write-Host "Could not prepare the system for network-based installations"
        }
        Write-Host "CUSTOMIZATION STEP - Set Scratch Size" -BackgroundColor DarkGreen
        Write-Host "Setting scratch size..."
        dism /English /image="$imagePath" /set-scratchspace=512 | Out-Host
        if ($?)
        {
            Write-Host "Scratch size set."
        }
        else
        {
            Write-Host "Scratch size could not be set."
        }
        try
        {
            $policyVersion = "0.9.0.27011"

            Write-Host "CUSTOMIZATION STEP - Initialize Policy System" -BackgroundColor DarkGreen
            Write-Host "Initializing default Preinstallation Environment policy..."
            if (-not (Open-PERegistry -regFile "$imagePath\Windows\system32\config\SOFTWARE" -regName "WINPESOFT_$imageID" -regLoad $true)) { throw }
            reg add "HKLM\WINPESOFT_$imageID\DISMTools\Preinstallation Environment\Policies" /f
            reg add "HKLM\WINPESOFT_$imageID\DISMTools\Preinstallation Environment\Policies" /f /ve /t REG_SZ /d "PolicyVer=$policyVersion"
            reg add "HKLM\WINPESOFT_$imageID\DISMTools\Preinstallation Environment\Policies" /f /v ShowWatermark /t REG_DWORD /d 0
            reg add "HKLM\WINPESOFT_$imageID\DISMTools\Preinstallation Environment\Policies" /f /v UEFICA23Preference /t REG_SZ /d "AskUser"
            reg add "HKLM\WINPESOFT_$imageID\DISMTools\Preinstallation Environment\Policies" /f /v PartTableOverridePreference /t REG_SZ /d "NoOverride"
            reg add "HKLM\WINPESOFT_$imageID\DISMTools\Preinstallation Environment\Policies" /f /v WDSHCConnAttempts /t REG_DWORD /d 5
            reg add "HKLM\WINPESOFT_$imageID\DISMTools\Preinstallation Environment\Policies" /f /v WDSHCGraphoView /t REG_DWORD /d 1
            reg add "HKLM\WINPESOFT_$imageID\DISMTools\Preinstallation Environment\Policies" /f /v SDSHCDriverInclusion /t REG_SZ /d "AskUser"
            reg add "HKLM\WINPESOFT_$imageID\DISMTools\Preinstallation Environment\Policies" /f /v DTDimShowPnputilOut /t REG_DWORD /d 1
            reg add "HKLM\WINPESOFT_$imageID\DISMTools\Preinstallation Environment\Policies" /f /v AutoUnattendCopytoSysprep /t REG_DWORD /d 0
            reg add "HKLM\WINPESOFT_$imageID\DISMTools\Preinstallation Environment\Policies" /f /v PXEServerPort /t REG_DWORD /d 8080
            reg add "HKLM\WINPESOFT_$imageID\DISMTools\Preinstallation Environment\Policies" /f /v KeyboardLayoutCode /t REG_SZ /d "00000409"
            reg add "HKLM\WINPESOFT_$imageID\DISMTools\Preinstallation Environment\Policies" /f /v KeyboardLayoutOverrideExistingLayout /t REG_DWORD /d 0
            reg add "HKLM\WINPESOFT_$imageID\DISMTools\Preinstallation Environment\Policies" /f /v AnswerFileConflictResponse /t REG_SZ /d "AskUser"
            reg add "HKLM\WINPESOFT_$imageID\DISMTools\Preinstallation Environment\Policies" /f /v ScanBootImages /t REG_DWORD /d 0
            reg add "HKLM\WINPESOFT_$imageID\DISMTools\Preinstallation Environment\Policies" /f /v ImageSelectorDefaultOption /t REG_SZ /d "AskUser"
            reg add "HKLM\WINPESOFT_$imageID\DISMTools\Preinstallation Environment\Policies" /f /v FullyFormatOSVolume /t REG_DWORD /d 0

            # Adapt the policy files to point to the image's unique registry hives
            $nobomEnc = New-Object System.Text.UTF8Encoding $false
            if (Test-Path -Path "$taskRoot\DefaultPolicy.reg" -PathType Leaf) {
                $defaultPolicyContents = Get-Content -Path "$taskRoot\DefaultPolicy.reg" -Raw
                $defaultPolicyContents = $defaultPolicyContents.Replace("\WINPESOFT\", "\WINPESOFT_$imageID\")
                [IO.File]::WriteAllLines("$taskRoot\DefaultPolicy.reg", $defaultPolicyContents, $nobomEnc)
                reg import "$taskRoot\DefaultPolicy.reg"
            }
            if (Test-Path -Path "$taskRoot\CustomPolicy.reg" -PathType Leaf) {
                Write-Host "Importing custom policies..."
                $customPolicyContents = Get-Content -Path "$taskRoot\CustomPolicy.reg" -Raw
                $customPolicyContents = $customPolicyContents.Replace("\WINPESOFT\", "\WINPESOFT_$imageID\")
                [IO.File]::WriteAllLines("$taskRoot\CustomPolicy.reg", $customPolicyContents, $nobomEnc)
                reg import "$taskRoot\CustomPolicy.reg"
            }
            Open-PERegistry -regFile "$imagePath\Windows\system32\config\SOFTWARE" -regName "WINPESOFT_$imageID" -regLoad $false
            Write-Host "Policy System initialized."
        }
        catch
        {
            Write-Host "Could not change registry..."
        }
        if ($includeSysDrivers) {
            try
            {
                Write-Host "CUSTOMIZATION STEP - Include System Drivers" -BackgroundColor DarkGreen
                Write-Host "Getting system storage controllers and network adapters..."
                $sysDrivers = Get-WindowsDriver -Online | Where-Object { @("Net", "SCSIAdapter").Contains($_.ClassName) }
                # We have grabbed the drivers. We'll export them to a directory outside the driver store,
                # then we'll add them.
                $drvCount = $sysDrivers.Count
                $curDrvIndex = 0
                $rootDriverPath = "$taskRoot\Drivers"
                if (-not (Test-Path -Path "$rootDriverPath")) {
                    New-Item -Path "$rootDriverPath" -ItemType Directory | Out-Null
                }
                $successfulExports = 0
                $failedExports = 0
                Write-Host "Exporting available drivers..."
                foreach ($sysDriver in $sysDrivers) {
                    try {
                        $curDrvIndex = $sysDrivers.IndexOf($sysDriver)
                        Write-Progress -Activity "Installing system drivers..." -Status "Exporting driver $($curDrvIndex + 1) of $($drvCount): `"$([IO.Path]::GetFileName($sysDriver.OriginalFileName))`"..." -PercentComplete (($curDrvIndex / $drvCount) * 100)
                        $sysDriverSourcePath = [IO.Path]::GetDirectoryName("$($sysDriver.OriginalFileName)")
                        $sysDriverTargetPath = "$rootDriverPath\$([IO.Path]::GetFileName($sysDriver.OriginalFileName))_$([Random]::new().Next([int]::MaxValue))"
                        New-Item -Path "$sysDriverTargetPath" -ItemType Directory | Out-Null
                        Copy-Item -Path "$sysDriverSourcePath\*.*" -Destination "$sysDriverTargetPath" -Recurse -Force
                        $successfulExports++
                    } catch {
                        Write-Host "Could not export driver $($sysDriver.OriginalFileName)."
                        $failedExports++
                    }
                }
                Write-Host "==================================================================="
                Write-Host "Driver export summary:"
                Write-Host "- Successful driver exports: $successfulExports"
                Write-Host "- Failed driver exports: $failedExports"
                Write-Host "==================================================================="
                Write-Host "Installing drivers..."
                $curDrvIndex = 0
                $infFiles = Get-ChildItem -Path "$rootDriverPath" -Recurse -File -Filter "*.inf"
                $infCount = $infFiles.Count
                $successfulInstallations = 0
                $failedInstallations = 0
                $successfulDrivers = [List[string]]::new()
                $failedDrivers = [List[string]]::new()
                foreach ($infFile in $infFiles) {
                    try {
                        $curDrvIndex = $infFiles.IndexOf($infFile)
                        Write-Progress -Activity "Installing system drivers..." -Status "Installing driver $($curDrvIndex + 1) of $($infCount): `"$([IO.Path]::GetFileName($infFile.FullName))`"..."
                        if ((Start-DismCommand -Verb Add-Driver -ImagePath "$imagePath" -DriverAdditionFile "$($infFile.FullName)" -DriverAdditionRecurse $false) -eq $true)
                        {
                            $successfulInstallations++
                            $driverFilePath = $infFile.FullName.Replace("$taskRoot\Drivers", "$($env:SYSTEMDRIVE)\CWS_DRVS")
                            $successfulDrivers.Add("$driverFilePath")
                        }
                        else
                        {
                            $failedInstallations++
                            # Add the driver to the failed list, so we can display it later
                            $failedDrivers.Add("$($infFile.FullName)")
                        }
                    } catch {

                    }
                }
                Write-Progress -Activity "Installing system drivers..." -Completed
                # We'll make the DTPE think we have added these drivers via the DIM, to automate their
                # installation on the target Windows image.
                Write-Host "Preparing drivers for deployment on target image..."
                try {
                    $winpeDriverRootPath = "$imagePath\CWS_DRVS"
                    New-Item -Path "$winpeDriverRootPath" -ItemType Directory | Out-Null
                    New-Item -Path "$imagePath\DT_InstDrvs.txt" | Out-Null
                    # WDSHC rescans and re-adds the drivers, which we don't want.
                    New-Item -Path "$imagePath\essential_drivers_exported" | Out-Null
                    Copy-Item -Path "$rootDriverPath\*.*" -Destination "$winpeDriverRootPath" -Recurse -Force
                    foreach ($successfulDriver in $successfulDrivers) {
                        $successfulDriver.Replace("$env:SYSTEMDRIVE", "X:") | Out-File "$imagePath\DT_InstDrvs.txt" -Encoding utf8 -Append
                    }
                } catch {

                } finally {
                    try {
                        Remove-Item -Path "$rootDriverPath" -Recurse -Force
                    } catch {

                    }
                }
                # Show results
                Write-Host "==================================================================="
                Write-Host "Driver installation summary:"
                Write-Host "- Successful driver installations: $successfulInstallations"
                Write-Host "- Failed driver installations: $failedInstallations"
                Write-Host "==================================================================="
                if ($failedDrivers.Count -gt 0)
                {
                    Write-Host "  Drivers that could not be installed:"
                    foreach ($failedDriver in $failedDrivers)
                    {
                        Write-Host "  - `"$failedDriver`""
                    }
                }
            }
            catch
            {
                Write-Host "Could not include drivers..."
            }
        }
        Write-Host "Customizations completed."
        return $true
    }
    catch
    {
        return $false
    }
}

function Get-LocalizedUsers
{
    <#
        .SYNOPSIS
            Gets a localized user group representation for ICACLS commands
        .PARAMETER admins
            Determines whether to get a localized user group representation for the Administrators user group
        .OUTPUTS
            A string containing the localized user group
        .EXAMPLE
            Get-LocalizedUsers -admins $true
    #>
    param (
        [Parameter(Mandatory = $true, Position = 0)] [bool]$admins
    )

    $domainRole = Get-CimInstance -Query "SELECT DomainRole FROM Win32_ComputerSystem" | Select-Object -ExpandProperty DomainRole
    $targetSid = ""

    if ($admins) {
        $targetSid = "S-1-5-32-544"
    } else {
        $targetSid = "S-1-5-32-545"
    }

    # DomainRole 4 -- Backup Domain Controller
    # DomainRole 5 -- Primary Domain Controller
    if (@(4, 5).Contains([int]$domainRole)) {
        # The built-in groups are not present in a DC setting and we have to query ADDS.
        return (Get-ADGroup -Filter "objectSid -eq '$($targetSid)'").Name
    } else {
        return (Get-LocalGroup | Where-Object { $_.SID.Value -like "$targetSid" }).Name
    }
}

function Open-PERegistry
{
    <#
        .SYNOPSIS
            Performs actions with the registry hives of the Windows Preinstallation Environment (PE)
        .PARAMETER regFile
            The file of the registry hive to load
        .PARAMETER regName
            The name to use when loading a registry hive
        .PARAMETER regLoad
            Determine whether to load or unload a registry hive
        .EXAMPLE
            Open-PERegistry -regFile "<Mount Directory>\Windows\system32\config\SOFTWARE" -regName "PESoft" -regLoad $true
        .EXAMPLE
            Open-PERegistry -regFile "" -regName "PESoft" -regLoad $false
    #>
    param (
        [Parameter(Mandatory = $true, Position = 0)] [string]$regFile,
        [Parameter(Mandatory = $true, Position = 1)] [string]$regName,
        [Parameter(Mandatory = $true, Position = 2)] [bool]$regLoad
    )
    try
    {
        # The output goes to the host: if it were returned too, callers would take a failure for a success
        if ($regLoad)
        {
            reg load "HKLM\$regName" "$regFile" | Out-Host
        }
        else
        {
            reg unload "HKLM\$regName" | Out-Host
        }
        if ($LASTEXITCODE -ne 0)
        {
            Write-Host "Registry action could not be performed"
            return $false
        }
        Write-Host "Registry action performed successfully"
        return $true
    }
    catch
    {
        return $false
    }
}

function New-WinPEIso
{
    <#
        .SYNOPSIS
            Creates the target ISO file defined either in the GUI or via the command line
        .PARAMETER peToolsPath
            The path of the Preinstallation Environment (PE) tools. By default, this is "Program Files\Windows Kits\10\Assessment and Deployment Kit\Deployment Tools"
        .PARAMETER isoLocation
            The path of the target ISO file
        .PARAMETER bootex
            Determines whether or not to copy the EFI boot binaries signed with the "Windows UEFI CA 2023" certificate
        .EXAMPLE
            New-WinPEIso -peToolsPath "C:\Program Files\Windows Kits\10\Assessment and Deployment Kit\Deployment Tools" -isoLocation "C:\PreInstEnv.iso"
        .EXAMPLE
            New-WinPEIso -peToolsPath "C:\Program Files\Windows Kits\10\Assessment and Deployment Kit\Deployment Tools" -isoLocation "C:\PreInstEnv.iso" -bootex "true"
    #>
    param (
        [Parameter(Mandatory, Position = 0)] [string]$taskRoot,
        [Parameter(Mandatory, Position = 1)] [string]$peToolsPath,
        [Parameter(Mandatory, Position = 2)] [string]$isoLocation,
        [Parameter(Position = 3)] [switch]$bootex,
        [Parameter(Position = 4)] [string]$isoLabel = "DISMTools_PE",
        [Parameter(Position = 5)] [switch]$includeBIOS
    )
    try
    {
        if (Test-Path "$isoLocation" -PathType Leaf)
        {
            # Check if the ISO file exists
            Remove-Item -Path "$isoLocation" -Force
        }
        if ([Environment]::Is64BitOperatingSystem)
        {
            Set-Item -Path "env:NewPath" -Value "$peToolsPath\Deployment Tools\amd64\Oscdimg"
        }
        else
        {
            Set-Item -Path "env:NewPath" -Value "$peToolsPath\Deployment Tools\x86\Oscdimg"
        }
        # Detect whether files are in fwfiles or bootbins - ADK 10.1.26100.2454 and later put boot files in bootbins,
        # not in fwfiles. All of this to add support for the boot binaries signed with this certificate - I'm starting to
        # hate Microsoft's approach to security
        $paths = [List[string]]::new()
        $paths.Add("bootbins")
        $paths.Add("fwfiles")
        $finalPath = ""
        foreach ($path in $paths)
        {
            if (Test-Path "$taskRoot\$path")
            {
                $finalPath = $path
                break
            }
        }
        # Determine status of signed boot managers. This is only the case when the folder is bootbins
        $efiVars = "#pEF,e,b`"$taskRoot\$finalPath\<EFIFILE_REPLACE>`""
        if ($finalPath -eq "bootbins")
        {
            if (($bootex) -and (Test-Path "$taskRoot\$finalPath\efisys_EX.bin" -PathType Leaf))
            {
                $efiVars = $efiVars.Replace("<EFIFILE_REPLACE>", "efisys_EX.bin").Trim()
            }
            else
            {
                $efiVars = $efiVars.Replace("<EFIFILE_REPLACE>", "efisys.bin").Trim()
            }
        }
        else
        {
            $efiVars = $efiVars.Replace("<EFIFILE_REPLACE>", "efisys.bin").Trim()
        }
        if (($includeBIOS) -and (Test-Path "$taskRoot\$finalPath\etfsboot.com" -PathType Leaf))
        {
            Write-Host "Generating ISO file with BIOS and UEFI compatibility..."
            $bootData = "2#p0,e,b`"$taskRoot\$finalPath\etfsboot.com`"$($efiVars)"
        }
        else
        {
            Write-Host "Generating ISO file with UEFI compatibility..."
            $bootData = "1$($efiVars)"
        }

        if ($isoLabel.Length -gt 32) {
            Write-Host "NOTE: ISO label is over 32 characters and will be trimmed to the first 32 characters..."
            $isoLabel = $isoLabel.Substring(0, 32)
        }

        $success = $false

        do {
            $oscdimgProc = Start-Process "$env:NewPath\oscdimg.exe" -ArgumentList "-l`"$isoLabel`" -bootdata:$bootData -u2 -udfver102 `"$taskRoot\media`" `"$isoLocation`"" -Wait -PassThru -NoNewWindow
            $success = ($oscdimgProc.ExitCode -eq 0)
            if ($success -eq $false) {
                Write-Host "Could not generate ISO file. This can happen if the destination file is in use. Trying again after 5 seconds..."
                Start-Sleep -Seconds 5
            }
        } until ($success -eq $true)

        return $success
    }
    catch
    {
        Write-Host "Failed to generate an ISO file."
        return $false
    }
}

function Start-OSApplication
{
    <#
        .SYNOPSIS
            Starts the OS installation stage
    #>
    # Detect if it's run on Windows PE
    if ((Get-ItemPropertyValue -Path 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion' -Name 'EditionID') -ne "WindowsPE")
    {
        Write-Host "This procedure must be run on Windows PE only."
        return
    }
    . "$env:SYSTEMDRIVE\DTPE.PolicyHelper.ps1"
    $installImageFiles = Get-ChildItem -Path "$((Get-Location).Path)sources" -Exclude "boot.wim" | Where-Object { @(".wim", ".esd") -contains $_.Extension }
    if ($installImageFiles.Count -lt 1)
    {
        Write-Host "No Windows image has been found on this drive. An installation image is required. Exiting..."
        exit 1
    }
    $diskGetterDpScript = @'
    lis dis
    exit
'@
    New-Item -Path "$env:SYSTEMDRIVE\files\diskpart" -ItemType Directory -Force | Out-Null
    $override = [PartitionTableOverride]::NoOverride
    $overrideStr = Get-PolicyValue -PolicyName "PartTableOverridePreference" -DefaultPolicyValue "NoOverride" -ValidOptions @("NoOverride", "AlwaysMBR", "AlwaysGPT")
    switch ($overrideStr) {
        "NoOverride" { $override = [PartitionTableOverride]::NoOverride }
        "AlwaysMBR" { $override = [PartitionTableOverride]::AlwaysMBR }
        "AlwaysGPT" { $override = [PartitionTableOverride]::AlwaysGPT }
    }
    $fullFormat = (Get-PolicyValue -PolicyName "FullyFormatOSVolume" -DefaultPolicyValue 0 -ValidOptions @(0, 1)) -eq 1
    $diskGetterDpScript | Out-File "$env:SYSTEMDRIVE\files\diskpart\dp_listdisk.dp" -Force -Encoding utf8
    $drive = Get-Disks
    if ($drive -eq "ERROR")
    {
        Write-Host "Script has failed."
        return
    }
    Write-Host "Selected disk: disk $($drive)"
    $partitionOptions = Get-Partitions $drive $override $fullFormat
    if ($partitionOptions["partitionNumber"] -eq "B")
    {
        do {
            $drive = Get-Disks
            if ($drive -eq "ERROR")
            {
                Write-Host "Script has failed."
                return
            }
            Write-Host "Selected disk: disk $($drive)"
            $partitionOptions = Get-Partitions $drive $override $fullFormat
        } until ($partitionOptions["partitionNumber"] -ne "B")
    }
    if ($partitionOptions["partitionNumber"] -eq 0)
    {
        $msg = "This will perform disk configuration changes on disk $drive. THIS WILL DELETE ALL PARTITIONS IN IT. IF YOU ARE NOT WILLING TO LOSE DATA, DO NOT CONTINUE."
    }
    else
    {
        $msg = "This will perform disk configuration changes on partition $($partitionOptions["partitionNumber"]). THIS WILL FORMAT IT. IF YOU ARE NOT WILLING TO LOSE DATA, DO NOT CONTINUE."
    }
    if (Test-Path "$env:SYSTEMDRIVE\HotInstall") {
        $msg = "$msg`n`nIf you reboot your computer right after disk configuration is written, you will need to boot to installation media in order to install an operating system."
    }
    Write-Host $msg -BackgroundColor Black -ForegroundColor Yellow
    $choice = Read-Host "Are you sure you want to continue (Y/N)"
    if ($choice -ne "Y")
    {
        do
        {
            $partitionOptions = Get-Partitions $drive $override $fullFormat
            if ($partitionOptions["partitionNumber"] -eq "B")
            {
                do {
                    $drive = Get-Disks
                    if ($drive -eq "ERROR")
                    {
                        Write-Host "Script has failed."
                        return
                    }
                    Write-Host "Selected disk: disk $($drive)"
                    $partitionOptions = Get-Partitions $drive $override $fullFormat
                } until ($partitionOptions["partitionNumber"] -ne "B")
            }
            if ($partitionOptions["partitionNumber"] -eq 0)
            {
                $msg = "This will perform disk configuration changes on disk $drive. THIS WILL DELETE ALL PARTITIONS IN IT. IF YOU ARE NOT WILLING TO LOSE DATA, DO NOT CONTINUE.`n"
            }
            else
            {
                $msg = "This will perform disk configuration changes on partition $partition. THIS WILL FORMAT IT. IF YOU ARE NOT WILLING TO LOSE DATA, DO NOT CONTINUE.`n"
            }
            if (Test-Path "$env:SYSTEMDRIVE\HotInstall") {
                $msg = "$msg`n`nIf you reboot your computer right after disk configuration is written, you will need to boot to installation media in order to install an operating system."
            }
            Write-Host $msg -BackgroundColor Black -ForegroundColor Yellow
            $choice = Read-Host "Are you sure you want to continue (Y/N)"
        } until ($choice -eq "Y")
    }
    $driveLetter = ""
    $bootLetter = ""

    # Get-Partitions returns a hashtable. First item is the number, second item is the override.
    $partNumber = $partitionOptions["partitionNumber"]
    $partOverride = $partitionOptions["selectedOverride"]
    $sysPartFullFormat = $partitionOptions["fullClean"]
    $useRefs = $partitionOptions["fstype"] -eq [BootPartitionFileSystem]::ReFS

    if ($partNumber -eq 0)
    {
        # Proceed with default disk configuration
        $diskLayout = Write-DiskConfiguration $drive $true $partNumber $partOverride $sysPartFullFormat $useRefs
        if ($diskLayout -ne $null) {
            # Get the volume letter that was stored in the function
            $driveLetter = $diskLayout.bootVolume
            $bootLetter = $diskLayout.espVolume
        } else {
            # Assume boot drive is C and ESP is W
            $driveLetter = "C"
            $bootLetter = "W"
        }
    }
    else
    {
        # Proceed with custom disk configuration
        Write-DiskConfiguration $drive $false $partNumber [PartitionTableOverride]::NoOverride $sysPartFullFormat $useRefs
        $volLister = @'
        lis vol
        exit
'@
        $volLister | Out-File "$env:SYSTEMDRIVE\files\diskpart\dp_vols.dp" -Force -Encoding utf8
        diskpart /s "$env:SYSTEMDRIVE\files\diskpart\dp_vols.dp" | Out-Host
        $driveLetter = Read-Host "Specify a drive letter"
        if ($driveLetter -eq "")
        {
            do
            {
                Write-Host "No drive letter has been specified."
                $driveLetter = Read-Host "Specify a drive letter"
            } until ($driveLetter -ne "")
        }
        $bootLetter = "W"
    }
    Write-Host "Creating page file for Windows PE..."
    wpeutil createpagefile /path="$($driveLetter):\WinPEpge.sys" /size=256
    $wimFile = Get-WimIndexes
    $serviceableArchitecture = (((Get-CimInstance -Class Win32_Processor | Where-Object { $_.DeviceID -eq "CPU0" }).Architecture) -eq (Get-WindowsImage -ImagePath "$($wimFile.wimPath)" -Index $wimFile.index).Architecture)
    $bootexStr = Get-PolicyValue -PolicyName "UEFICA23Preference" -DefaultPolicyValue "AskUser" -ValidOptions @("AskUser", "UseNever", "UseAlways")
    $usebootex = $false
    $bootexPolicyUsed = $false
    if ($bootexStr -ne "AskUser") { $bootexPolicyUsed = $true }
    switch ($bootexStr) {
        "UseNever" { $usebootex = $false }
        "UseAlways" { $usebootex = $true }
    }
    if (($bootexPolicyUsed -ne $true) -and ($partOverride -eq [PartitionTableOverride]::NoOverride) -and ((Get-Command Confirm-SecureBootUEFI -ErrorAction SilentlyContinue) -ne $null) -and ($env:FIRMWARE_TYPE -eq "UEFI") -and (Confirm-SecureBootUEFI) -and ((bcdboot /? | Select-String "/bootex") -ne $null)) {
        # Quick run-down: we only ask for EFI boot binary when no overrides are used, we find Secure Boot on the system, AND
        # if the provided bcdboot supports bootex.
        Write-Host "Setup has detected that UEFI and Secure Boot are enabled on your computer. You can pick from 2 versions"
        Write-Host "of the EFI boot binary that will later be used when creating boot files:`n"
        Write-Host " - Boot binaries signed with the Microsoft Windows Production PCA 2011 certificate allow for broader"
        Write-Host "   compatibility with UEFI systems that have not yet received the latest Secure Boot DB and DBX updates. These"
        Write-Host "   started expiring in June 2026."
        Write-Host " - Boot binaries signed with the Windows UEFI CA 2023 certificate allow for compatibility with modern systems"
        Write-Host "   that have already received the latest Secure Boot DB and DBX updates. Systems that have not yet received these"
        Write-Host "   updates will not work using these boot binaries.`n"
        if (([System.Text.Encoding]::ASCII.GetString((Get-SecureBootUEFI DB).Bytes) -match 'Windows UEFI CA 2023') -eq $true) {
            Write-Host "You may be able to use the UEFI CA 2023 binaries on this system."
        } else {
            Write-Host "You may not be able to use the UEFI CA 2023 binaries on this system."
        }
        Write-Host "`nYou need to make sure that the target image contains the required boot files if you decide to use"
        Write-Host "the new version of such files. Failure to do so can cause boot issues. These usually occur if you are"
        Write-Host "deploying an image that has not yet received updated UEFI CA 2023 binaries. As a workaround, you can"
        Write-Host "try to disable Secure Boot."
        $bootOptn = Read-Host -Prompt "Do you want to use the updated UEFI CA 2023 binaries? (Y/n)"
        if ($bootOptn -eq "") { $bootOptn = "Y" }
        $usebootex = ($bootOptn -eq "Y")
    }
    Write-Host "Applying Windows image. This can take some time..."
    if ((Start-DismCommand -Verb Apply -ImagePath "$($driveLetter):\" -WimFile "$($wimFile.wimPath)" -WimIndex $wimFile.index) -eq $true)
    {
        Write-Host "The Windows image has been applied successfully."
    }
    else
    {
        Write-Host "Failed to apply the Windows image."
    }
    if ($serviceableArchitecture) { Set-Serviceability -ImagePath "$($driveLetter):\" } else { Write-Host "Serviceability tests will not be run: the image architecture and the PE architecture are different." }
    try {
        $isoUnattendXml = "$((Get-Location).Path)\unattend.xml"
        # Rufus, using WUE, puts the answer file in sources\$OEM$\$$\Panther. We'll scan alternatives and use them,
        # if the user wants to.
        $wueUnattendXml = "$((Get-Location).Path)\sources\`$OEM`$\`$`$\Panther\unattend.xml"        # escape our dollars; we want our dollars; we want our money! -- a krab
        $finalAnswerPath = ""       # store the final path of our answer file
        if ((Test-Path -Path "$isoUnattendXml" -PathType Leaf) -and (Test-Path -Path "$wueUnattendXml" -PathType Leaf)) {
            # Both files exist; ask user to decide which one to use.
            Write-Host "This installation medium appears to be made with Rufus and contains an answer file that was created by said utility."
            Write-Host "At the root of this installation medium is also an answer file copied by DISMTools.`n"
            $useRufus = Read-Host -Prompt "Use the answer file from Rufus instead of the one from DISMTools? (y/N)"
            if ($useRufus -eq "y") {
                $finalAnswerPath = $wueUnattendXml
            } else {
                $finalAnswerPath = $isoUnattendXml
            }
        } elseif (Test-Path -Path "$wueUnattendXml" -PathType Leaf) {
            # Only the Rufus file exists.
            $finalAnswerPath = $wueUnattendXml
        } else {
            # Only our (superior) answer file exists.
            $finalAnswerPath = $isoUnattendXml
        }

        if (Test-Path -Path "$finalAnswerPath" -PathType Leaf)
        {
            # Check if the image already has an answer file in its panther directory. If it does, then that counts
            # as a conflict that must be resolved.
            if (Test-Path -Path "$($driveLetter):\Windows\Panther\unattend.xml" -PathType Leaf) {
                # CONFLICT! The only way we are sure that the files are the same is by hash. If hashes are the same,
                # "throw".
                $isoUnattendInfo = Get-Item -Path "$finalAnswerPath"
                $wimUnattendInfo = Get-Item -Path "$($driveLetter):\Windows\Panther\unattend.xml"

                $isoUnattendHash = (Get-FileHash -Path "$finalAnswerPath").Hash
                $wimUnattendHash = (Get-FileHash -Path "$($driveLetter):\Windows\Panther\unattend.xml").Hash

                if ($isoUnattendHash -eq $wimUnattendHash) {
                    throw
                }

                # The user may have used a policy to handle this conflict automatically. Guess it and use it.
                $policyDecision = Get-PolicyValue -PolicyName "AnswerFileConflictResponse" -DefaultPolicyValue "AskUser" -ValidOptions @("AskUser", "PreferISO", "PreferWIM")
                Write-Host "`n`n"
                Write-Host "Unattended answer files have been found in both the ISO file and the Windows image that you are deploying. Specify "
                Write-Host "how you want to proceed, but you may encounter unexpected results if you choose the wrong file.`n"
                Write-Host "    Answer file in the ISO file:`n"
                Write-Host "      - Creation date: $($isoUnattendInfo.CreationTime)"
                Write-Host "      - Modification date: $($isoUnattendInfo.LastWriteTime)"
                Write-Host "      - Size: $([Math]::Round(($isoUnattendInfo.Length / 1KB), 2)) KB"
                Write-Host ""
                Write-Host "    Answer file in the Windows image file:`n"
                Write-Host "      - Creation date: $($wimUnattendInfo.CreationTime)"
                Write-Host "      - Modification date: $($wimUnattendInfo.LastWriteTime)"
                Write-Host "      - Size: $([Math]::Round(($wimUnattendInfo.Length / 1KB), 2)) KB"
                Write-Host ""
                switch ($policyDecision) {
                    "PreferISO" {
                        Write-Host "Handling conflict with answer file from the ISO file..."
                    }
                    "PreferWIM" {
                        Write-Host "Handling conflict with answer file from Windows image..."
                        throw
                    }
                    "AskUser" {
                        Write-Host "Type ISO if you want to use the answer file from the disc image, or WIM if you want to use the one from the Windows"
                        Write-Host "image file. To manually review the answer files to see which one is ideal in this situation, press R.`n"
                        $decided = $false
                        $decision = ""
                        do {
                            $decision = Read-Host -Prompt "Specify an option (ISO, WIM, or R), and press ENTER"
                            if ($decision -eq "") {
                                # Blank options are not allowed
                                continue
                            }

                            if (-not (@("iso", "wim", "r").Contains($decision.ToLower()))) {
                                # So are options that are not part of the set
                                continue
                            }

                            if ($decision -eq "R") {
                                # Manually review the files
                                $isoUnattendFile = "$env:TEMP\Unattended file from ISO file.xml"
                                $wimUnattendFile = "$env:TEMP\Unattended file from Windows image file.xml"

                                Copy-Item -Path "$finalAnswerPath" -Destination "$isoUnattendFile" -Force
                                Copy-Item -Path "$($driveLetter):\Windows\Panther\unattend.xml" -Destination "$wimUnattendFile" -Force

                                notepad "$isoUnattendFile"
                                notepad "$wimUnattendFile"
                                continue
                            }

                            $decided = $true
                        } until ($decided)

                        # If we chose the one from the WIM, we cancel the operation by "throwing" it out the window
                        if ($decision -eq "WIM") {
                            throw
                        }
                    }
                }
            }

            Write-Host "A possible unattended answer file has been detected, applying it...        " -NoNewline
            if ((Start-DismCommand -Verb UnattendApply -ImagePath "$($driveLetter):" -unattendPath "$finalAnswerPath") -eq $true)
            {
                Write-Host "SUCCESS" -ForegroundColor White -BackgroundColor DarkGreen
            }
            else
            {
                Write-Host "FAILURE" -ForegroundColor Black -BackgroundColor DarkRed
            }
        }
    } catch {

    }
    $driverPath = "$env:SYSTEMDRIVE\DT_InstDrvs.txt"
    if ((Test-Path "$($driveLetter):\`$DISMTOOLS.~LS") -and ($serviceableArchitecture) -and (Test-Path -Path $driverPath -PathType Leaf))
    {
        Write-Host "Adding drivers to the target image..."
        # Add drivers that were previously added to the Windows PE using the DIM
        $drivers = (Get-Content -Path $driverPath | Where-Object { $_.Trim() -ne "" } | Select-Object -Unique)
        $drvCount = $drivers.Count
        $successfulInstallations = 0
        $failedInstallations = 0
        $failedDrivers = [List[string]]::new()
        foreach ($driver in $drivers)
        {
            $curDrvIndex = $drivers.IndexOf($driver)
            if (Test-Path -Path "$driver" -PathType Leaf)
            {
                Write-Progress -Activity "Adding drivers..." -Status "Adding driver $($curDrvIndex + 1) of $($drvCount): `"$([IO.Path]::GetFileName($driver))`"..." -PercentComplete (($curDrvIndex / $drvCount) * 100)
                if ((Start-DismCommand -Verb Add-Driver -ImagePath "$($driveLetter):\" -DriverAdditionFile "$driver" -DriverAdditionRecurse $false) -eq $true)
                {
                    $successfulInstallations++
                }
                else
                {
                    $failedInstallations++
                    # Add the driver to the failed list, so we can display it later
                    $failedDrivers.Add("$driver")
                }
            }
        }
        Write-Progress -Activity "Adding drivers..." -Completed
        # Show results
        Write-Host "==================================================================="
        Write-Host "Driver installation summary:"
        Write-Host "- Successful driver installations: $successfulInstallations"
        Write-Host "- Failed driver installations: $failedInstallations"
        Write-Host "==================================================================="
        if ($failedDrivers.Count -gt 0)
        {
            Write-Host "  Drivers that could not be installed:"
            foreach ($failedDriver in $failedDrivers)
            {
                Write-Host "  - `"$failedDriver`""
            }
        }
        Write-Host "The installer will attempt to perform serviceability tests one more time. Hold on for a bit, this will not take long..."
        # Perform serviceability tests one more time
        if ($serviceableArchitecture) { Set-Serviceability -ImagePath "$($driveLetter):\" } else { Write-Host "Serviceability tests will not be run: the image architecture and the PE architecture are different." }
    }
    if (Test-Path "$($driveLetter):\`$DISMTOOLS.~LS")
    {
        Remove-Item -Path "$($driveLetter):\`$DISMTOOLS.~LS" -Recurse -Force -ErrorAction SilentlyContinue | Out-Null
    }
    New-BootFiles -drLetter $driveLetter -bootPart "auto" -diskId $drive -cleanDrive $($partNumber -eq 0) -espLetter $bootLetter -override $partOverride -bootEx $usebootex
    if ((Get-PolicyValue -PolicyName "KeyboardLayoutOverrideExistingLayout" -DefaultPolicyValue 0 -ValidOptions @(0, 1)) -eq 1) {
        Write-Host "Configuring target system keyboard layout..."
        # Get specified keyboard layout
        $keybLayoutCode = Get-PolicyValue -PolicyName "KeyboardLayoutCode" -DefaultPolicyValue "00000409"
        dism /image=$($driveLetter):\ /set-inputlocale:0409:$keybLayoutCode
    }
    Start-Sleep -Milliseconds 250
    Clear-Host
    Write-Host "`n`n`n`n`n`n`n`n`n`n"
    if ($partOverride -eq [PartitionTableOverride]::NoOverride) {
        Write-Host "The first stage of Setup has completed, and your system will reboot automatically."
    } else {
        Write-Host "The first stage of Setup has completed, and your system will shut down automatically."
    }
    Write-Host "If there are any bootable devices, remove those before proceeding, as your system may boot to this environment again."
    if ($partOverride -eq [PartitionTableOverride]::NoOverride) { Write-Host "When your computer restarts, Setup will continue." }
    Show-Timeout -Seconds 10 -override $partOverride
    if ($partOverride -eq [PartitionTableOverride]::NoOverride) {
        wpeutil reboot
    } else {
        wpeutil shutdown
    }
}

function Get-SystemArchitecture
{
    # Detect CPU architecture and compare with list
    switch (((Get-CimInstance -Class Win32_Processor | Where-Object { $_.DeviceID -eq "CPU0" }).Architecture).ToString())
    {
        "0"{
            return "i386"
        }
        "1"{
            return "mips"
        }
        "2"{
            return "alpha"
        }
        "3"{
            return "powerpc"
        }
        "5"{
            return "arm"
        }
        "6"{
            return "ia64"
        }
        "9"{
            return "amd64"
        }
        "12" {
            return "aarch64"
        }
        default {
            return ""
        }
    }
    return ""
}

function Get-Disks
{
    <#
        .SYNOPSIS
            Gets the available disks with DiskPart
    #>

    # Show disk list with diskpart
    if (Test-Path "$env:SYSTEMDRIVE\files\diskpart\dp_listdisk.dp" -PathType Leaf)
    {
        diskpart /s "$env:SYSTEMDRIVE\files\diskpart\dp_listdisk.dp" | Out-Host
    }
    else
    {
        Write-Host "DISKPART scripts not found."
        return "ERROR"
    }

    # Show additional tools
    Write-Host "- To load drivers, type `"DIM`" and press ENTER"
    if (Test-Path -Path "$env:SYSTEMDRIVE\HotInstall\DSCReport.txt" -PathType Leaf) {
        Write-Host "- To get a look at what disks are applicable for operating system installation, type DSCR"
    }
    Write-Host "- To reload results, press R"
    Write-Host ""

    $destDisk = Read-Host -Prompt "Please choose the disk to apply the image to"
    $destDrive = -1
    try
    {
        $destDrive = [int]$destDisk
        return $destDrive
    }
    catch
    {
        switch ($destDisk)
        {
            "DIM" {
                # Get CPU architecture and launch Driver Installation Module
                $supportedArchitectures = [List[string]]::new()
                $supportedArchitectures.Add("i386")
                $supportedArchitectures.Add("amd64")
                $supportedArchitectures.Add("aarch64")
                $systemArchitecture = Get-SystemArchitecture

                if ($supportedArchitectures.Contains($systemArchitecture))
                {
                    if (Test-Path -Path "$env:SYSTEMDRIVE\Tools\DIM\$systemArchitecture\DT-DIM.exe")
                    {
                        if ((Get-PolicyValue -PolicyName "DTDimShowPnputilOut" -DefaultPolicyValue 1 -ValidOptions @(0,1)) -eq 1) {
                            $compSys = Get-CimInstance -Query "SELECT Manufacturer, Model FROM Win32_ComputerSystem"
                            $baseBrd = Get-CimInstance -Query "SELECT Product FROM Win32_BaseBoard"

                            $manufacturer = $compSys.Manufacturer
                            $model = $compSys.Model
                            $boardModel = $baseBrd.Product

                            @"
These are the device IDs of the hardware devices that could not be detected. Please
install device drivers based on hardware IDs. After installation, please close this window.

To find the drivers for this specific device, please check the following information:
- Manufacturer/Model: $manufacturer $model
- Motherboard model : $boardModel

"@ | Out-File -FilePath "$env:SYSTEMDRIVE\unknowndevs.txt" -Force
                            pnputil /enum-devices /problem | Out-File -FilePath "$env:SYSTEMDRIVE\unknowndevs.txt" -Force -Append
                            notepad "$env:SYSTEMDRIVE\unknowndevs.txt"
                        }
                        Clear-Host
                        Write-Host "Starting the Driver Installation Module...`n`nYou will go back to the disk selection screen after closing the program."
                        Start-Process -FilePath "$env:SYSTEMDRIVE\Tools\DIM\$systemArchitecture\DT-DIM.exe" -Wait
                    }
                }
                Get-Disks
            }
            "DSCR" {
                if (Test-Path -Path "$env:SYSTEMDRIVE\HotInstall\DSCReport.txt" -PathType Leaf) {
                    notepad "$env:SYSTEMDRIVE\HotInstall\DSCReport.txt"
                } else {
                    Write-Host "Either no report has been created or the installation has not been started with HotInstall."
                    Start-Sleep -Seconds 3
                }
                Get-Disks
            }
            "R" {
                # Refresh results
                Get-Disks
            }
            default {
                Write-Host "Please specify a number and try again.`n"
                Get-Disks
            }
        }
    }
}

function Get-Partitions
{
    <#
        .SYNOPSIS
            Gets the partitions of a drive using DiskPart
        .PARAMETER driveNum
            The drive number
        .PARAMETER override
            The partition table override mode
        .PARAMETER fullCleanDrive
            Whether to perform a full format on the main system partition
        .PARAMETER fileSystem
            The file system to use on the main system partition
        .EXAMPLE
            Get-Partitions 0
    #>
    param (
        [Parameter(Mandatory = $true, Position = 0)] [int]$driveNum,
        [Parameter(Position = 1)] [PartitionTableOverride]$override = [PartitionTableOverride]::NoOverride,
        [Parameter(Position = 2)] [bool]$fullCleanDrive = $false,
        [Parameter(Position = 3)] [BootPartitionFileSystem]$fileSystem = [BootPartitionFileSystem]::NTFS
    )

    $partLister = @'
    sel dis <REPLACEME>
    lis par
    exit
'@
    $partLister = $partLister.Replace("<REPLACEME>", $driveNum).Trim()
    $partLister | Out-File -FilePath "$env:SYSTEMDRIVE\files\diskpart\dp_listpart.dp" -Force -Encoding utf8
    $part = -1
    diskpart /s "$env:SYSTEMDRIVE\files\diskpart\dp_listpart.dp" | Out-Host
    Write-Host ""
    Write-Host "- If the selected disk contains no partitions, or if you want to use the entire drive, press ENTER."
    Write-Host "  Otherwise, type a partition number."
    Write-Host "- To reload results, press R."
    if ($fullCleanDrive) {
        Write-Host "`n    The main system partition on the drive you select will be formatted using a full format.`n"
    } else {
        Write-Host "`n    The main system partition on the drive you select will be formatted using a quick format.`n"
    }
    Write-Host "- To change the system partition format behavior, press F."
    Write-Host "- To change the system partition file system, press FS."
    if (-not (Test-Path -Path "$env:SYSTEMDRIVE\HotInstall")) {
        switch ($override) {
            NoOverride {
                Write-Host "`n    No partition table overrides have been set. The selected disk will use MBR on BIOS systems and GPT on UEFI systems.`n"
            }
            AlwaysMBR {
                Write-Host "`n    On a clean drive, a MBR partition table will be used regardless of the platform.`n"
            }
            AlwaysGPT {
                Write-Host "`n    On a clean drive, a GPT partition table will be used regardless of the platform.`n"
            }
        }
        if ($override -eq [PartitionTableOverride]::NoOverride) {
            Write-Host "- To specify a partition table override, press O"
        } else {
            Write-Host "- To specify or change a partition table override, press O"
        }
    }
    Write-Host "- If you have selected the wrong disk, type `"B`" now and press ENTER`n"
    $part = Read-Host -Prompt "Please choose the partition to apply the image to"
    if ($part -eq -1)
    {
        return @{"partitionNumber" = $part; "selectedOverride" = $override; "fullClean" = $fullCleanDrive; "fstype" = $fileSystem}
    }
    elseif ($part -eq "B")
    {
        return @{"partitionNumber" = $part; "selectedOverride" = $override; "fullClean" = $fullCleanDrive; "fstype" = $fileSystem}
    }
    elseif ($part -eq "O")
    {
        if (-not (Test-Path -Path "$env:SYSTEMDRIVE\HotInstall")) {
            Write-Host ""
            Write-Host "Partition table overrides let you configure a disk using a specific partition table regardless of your current"
            Write-Host "platform. This is useful if you are deploying an operating system to another computer using this computer. Do"
            Write-Host "not use partition table overrides if you want to install an operating system to a disk on this computer.`n"
            Write-Host "Partition table overrides will not be used when you specify a partition number on the partition screen. In"
            Write-Host "that case, the existing partition table will be kept."
            Write-Host ""
            Write-Host "Currently," -NoNewline
            switch ($override) {
                NoOverride {
                    if ($env:FIRMWARE_TYPE -eq "UEFI") {
                        Write-Host " a GPT partition table scheme will be used because this computer uses UEFI."
                    } else {
                        Write-Host " a MBR partition table scheme will be used because this computer uses BIOS."
                    }
                }
                AlwaysMBR {
                    Write-Host " a MBR partition table scheme will be used because of an override."
                }
                AlwaysGPT {
                    Write-Host " a GPT partition table scheme will be used because of an override."
                }
            }
            Write-Host ""
            if ($override -ne [PartitionTableOverride]::NoOverride) { Write-Host "- Press C to clear the overrides" }
            if ($override -ne [PartitionTableOverride]::AlwaysMBR) { Write-Host "- Press M to set a MBR partition table override" }
            if ($override -ne [PartitionTableOverride]::AlwaysGPT) { Write-Host "- Press G to set a GPT partition table override" }
            Write-Host "- Press B to go back"
            Write-Host ""
            $overrideOption = Read-Host -Prompt "Select the option that you want to use and press ENTER"
            switch ($overrideOption) {
                "C" { $override = [PartitionTableOverride]::NoOverride }
                "M" {
                    $override = [PartitionTableOverride]::AlwaysMBR
                    if ($env:FIRMWARE_TYPE -eq "Legacy") {
                        Write-Host "You have chosen a MBR partition table override on a computer whose firmware type already"
                        Write-Host "supports MBR. While you can keep using this override, it becomes redundant and, thus, we"
                        Write-Host "recommend that you clear this partition table override."
                        $option = Read-Host -Prompt "Do you want to clear the override? (Y/n)"
                        if ($option -ne "N") { $override = [PartitionTableOverride]::NoOverride }
                    }
                }
                "G" {
                    $override = [PartitionTableOverride]::AlwaysGPT
                    if ($env:FIRMWARE_TYPE -eq "UEFI") {
                        Write-Host "You have chosen a GPT partition table override on a computer whose firmware type already"
                        Write-Host "supports GPT. While you can keep using this override, it becomes redundant and, thus, we"
                        Write-Host "recommend that you clear this partition table override."
                        $option = Read-Host -Prompt "Do you want to clear the override? (Y/n)"
                        if ($option -ne "N") { $override = [PartitionTableOverride]::NoOverride }
                    }
                }
            }
        }
        Get-Partitions $driveNum $override $fullCleanDrive $fileSystem
    }
    elseif ($part -eq "F")
    {
        Write-Host ""
        Write-Host "The system partition of the drive you select will be formatted using your preferred format method out of the"
        Write-Host "following modes:"
        Write-Host "- A quick format quickly deletes the contents of a partition by marking that space as ready to be written."
        Write-Host "  While it saves time, there is the possibility that some data might be recoverable, which may be something"
        Write-Host "  you may not want . . ."
        Write-Host "- A full format deletes the contents of a partition by writing zeroes across the entire partition. This is"
        Write-Host "  good if you want to begin with a fully clean drive, but the operation can take hours, depending on how"
        Write-Host "  big and fast the selected drive is. It may take long enough for the rest of operations done by this installer"
        Write-Host "  to fail as it exceeds the 72-hour usage limit imposed by the Windows Preinstallation Environment"
        Write-Host ""
        Write-Host "Currently, " -NoNewline
        if ($fullCleanDrive) {
            Write-Host "a full format will be performed."
        } else {
            Write-Host "a quick format will be performed."
        }
        Write-Host ""
        Write-Host "Note that the options you set here will be reset if you switch drives."
        Write-Host ""
        Write-Host "- Press Q to perform a quick format on the system partition of the selected drive"
        Write-Host "- Press F to perform a full format on the system partition of the selected drive"
        Write-Host "- Press B to go back"
        Write-Host ""

        $formatOption = Read-Host -Prompt "Select the format option that you want to use and press ENTER"
        switch ($formatOption) {
            "Q" { $fullCleanDrive = $false }
            "F" { $fullCleanDrive = $true }
        }

        Get-Partitions $driveNum $override $fullCleanDrive $fileSystem
    }
    elseif ($part -eq "FS")
    {
        Write-Host ""
        Write-Host "The system partition of the drive you select will be formatted using your preferred file system out of the"
        Write-Host "following options:"
        Write-Host "1. NTFS"
        Write-Host "2. Resilient File System (ReFS)"
        Write-Host ""
        Write-Host "Currently, " -NoNewline
        switch ($fileSystem) {
            NTFS { Write-Host "NTFS will be used. This is the default option." }
            ReFS { Write-Host "ReFS will be used." }
        }
        Write-Host ""
        Write-Host "Note that ReFS boot support is provided as experimental at an image level. This means that the image you"
        Write-Host "deploy here may support booting a ReFS volume correctly, with issues, or not at all. If you continue with"
        Write-Host "ReFS, the system partition will first be formatted as NTFS and, if the current environment supports it, will"
        Write-Host "be re-formatted as ReFS **following your format options**. For example, if you perform a full format with"
        Write-Host "ReFS, the installer will perform a full format twice."
        Write-Host ""
        Write-Host "Also note that the options you set here will be reset if you switch drives."
        Write-Host ""
        $fsOption = Read-Host -Prompt "Select the file system you would like to use by typing it (NTFS or ReFS) and press ENTER, or press B to go back"
        if ($fsOption -ne "B") {
            # if we typed anything other than ReFS we go with NTFS
            if ($fsOption -eq "ReFS") {
                $fileSystem = [BootPartitionFileSystem]::ReFS
            } else {
                $fileSystem = [BootPartitionFileSystem]::NTFS
            }
        }

        Get-Partitions $driveNum $override $fullCleanDrive $fileSystem
    }
    elseif ($part -eq "R")
    {
        Get-Partitions $driveNum $override $fullCleanDrive $fileSystem
    }
    else
    {
        try
        {
            $partition = [int]$part
            return @{"partitionNumber" = $partition; "selectedOverride" = $override; "fullClean" = $fullCleanDrive; "fstype" = $fileSystem}
        }
        catch
        {
            Write-Host "Please specify a number and try again.`n"
            Get-Partitions $driveNum $override $fullCleanDrive $fileSystem
        }
    }
}

function Get-ReFSFormatAbility {
    param (
        [Parameter(Mandatory, Position = 0)] [string]$volumeLetter
    )

    $checkerScript = @"
    sel vol $volumeLetter
    REM fil = filesystems
    fil
    exi
"@

    $checkerScript | Out-File "$env:SYSTEMDRIVE\files\diskpart\refscheck.dp" -Force -Encoding utf8

    return $null -ne (diskpart /s "$env:SYSTEMDRIVE\files\diskpart\refscheck.dp" | Select-String "REFS")
}

function Write-DiskConfiguration
{
    <#
        .SYNOPSIS
            Writes disk configuration using DiskPart
        .PARAMETER diskid
            The index number of the disk
        .PARAMETER cleanDrive
            Determine whether to clean the entire drive. Useful for single-boot scenarios
        .PARAMETER partId
            The partition number
        .PARAMETER override
            The partition table override mode
        .PARAMETER fullOSPartFormat
            Determine whether to perform a full format of the system partition
        .PARAMETER useRefs
            Determine whether to use ReFS
        .NOTES
            The partition ID is 0 if the user decides to clean a drive
        .EXAMPLE
            Write-DiskConfiguration -diskid 0 -cleanDrive $true -partId 0
        .EXAMPLE
            Write-DiskConfiguration -diskid 0 -cleanDrive $false -partId 2
    #>
    param (
        [Parameter(Mandatory = $true, Position = 0)] [int]$diskid,
        [Parameter(Mandatory = $true, Position = 1)] [bool]$cleanDrive,
        [Parameter(Mandatory = $true, Position = 2)] [int]$partId,
        [Parameter(Mandatory = $true, Position = 3)] [PartitionTableOverride]$override,
        [Parameter(Position = 4)] [bool]$fullOSPartFormat = $false,
        [Parameter(Position = 5)] [bool]$useRefs = $false
    )

    Write-Host "Writing disk configuration. Please wait..."

    $formatCommand = ""
    if ($fullOSPartFormat) {
        $formatCommand = "for"
    } else {
        $formatCommand = "for quick"
    }

    if ($cleanDrive)
    {
        $preFormatter = @"
        sel dis #DISKID#
        cle
        exi
"@
        $preFormatter = $preFormatter.Replace("#DISKID#", $diskId).Trim()
        $preFormatter | Out-File "$env:SYSTEMDRIVE\files\diskpart\dp_preformat.dp" -Force -Encoding utf8
        $dpProc = Start-Process -FilePath "$env:SYSTEMROOT\system32\diskpart.exe" -ArgumentList "/s `"$env:SYSTEMDRIVE\files\diskpart\dp_preformat.dp`"" -Wait -PassThru -NoNewWindow

        $espLetter = "W"
        $bootLetter = "C"
        $recoveryLetter = "R"
        $usedLetters = 0
        $espUsed = $false
        $bootUsed = $false
        $recoveryUsed = $false

        Write-Host "Checking letters of mounted drives for conflicts..."

        # One of the three letters mentioned above may be already in use. Check these before assuming they're our targets.
        # This is more the case when you boot the ISO with Ventoy
        # ---
        # Preview 7 Edit -- powershell doesn't consider the count property until we select the object, therefore still causing the issue.
        # Why, you stupid heap of C# junk?????
        if ((Get-Volume | Where-Object { $_.DriveLetter -eq $espLetter } | Select-Object -ExpandProperty DriveLetter).Count -gt 0) {
            Write-Host "The default letter for the EFI System Partition is already in use."
            $usedLetters++
            $espUsed = $true
        }

        if ((Get-Volume | Where-Object { $_.DriveLetter -eq $bootLetter } | Select-Object -ExpandProperty DriveLetter).Count -gt 0) {
            Write-Host "The default letter for the boot partition is already in use."
            $usedLetters++
            $bootUsed = $true
        }

        if ((Get-Volume | Where-Object { $_.DriveLetter -eq $recoveryLetter } | Select-Object -ExpandProperty DriveLetter).Count -gt 0) {
            Write-Host "The default letter for the Windows Recovery Environment partition is already in use."
            $usedLetters++
            $recoveryUsed = $true
        }

        if ($usedLetters -gt 0) {
            Write-Host "After clearing the partitions of disk $diskId, some of the drive letters are still in use by, possibly, external disks. This may cause undesired behavior."
            Write-Host "You will now be shown a list of disks, and you will be given the opportunity to reassign disk letters. You should choose disk letters that are not already in use by the operating system."
            Write-Host "These settings only apply to the disk changes in the Preinstallation Environment."

            Get-Volume | Out-Host        # let's make sure we are outputting this info

            # Ask for all the letters that are producing conflicts

            if ($espUsed) {
                $newEspLetter = Read-Host -Prompt "Provide a volume letter for the EFI System Partition, or press ENTER to use the default letter [$($espLetter)]"
                if ($newEspLetter -ne "") {
                    $espLetter = $newEspLetter
                }
            }

            if ($bootUsed) {
                $newBootLetter = Read-Host -Prompt "Provide a volume letter for the boot partition, or press ENTER to use the default letter [$($bootLetter)]"
                if ($newBootLetter -ne "") {
                    $bootLetter = $newBootLetter
                }
            }

            if ($recoveryUsed) {
                $newRecoveryLetter = Read-Host -Prompt "Provide a volume letter for the Windows Recovery Environment partition, or press ENTER to use the default letter [$($recoveryLetter)]"
                if ($newRecoveryLetter -ne "") {
                    $recoveryLetter = $newRecoveryLetter
                }
            }

        } else {
            Write-Host "No conflicts were detected after clearing the partitions of disk $diskId. Continuing with disk configuration..."
        }

        $formatter = @'
        sel dis #DISKID#
        #GPTPART#
        #MBRPART#
        exi
'@
        $formatter_gpt = @"
        conv gpt
        cre par efi size=512
        for fs=fat32 quick label="System"
        ass letter $espLetter
        cre par msr size=16
        cre par pri
        REM Prevent updates from failing to update WinRE
        shr minimum=2048
        $formatCommand label="Windows"
        ass letter $bootLetter
        cre par pri
        for quick label="Recovery"
        ass letter $recoveryLetter
        set id="de94bba4-06d1-4d40-a16a-bfd50179d6ac"
        gpt attributes=0x8000000000000001
"@
        $formatter_mbr = @"
        cre par pri size=100
        for quick label="System"
        ass letter $espLetter
        REM Important for MBR configurations
        act
        cre par pri
        REM Prevent updates from failing to update WinRE
        shr minimum=2048
        $formatCommand label="Windows"
        ass letter $bootLetter
        cre par pri
        for quick label="Recovery"
        ass letter $recoveryLetter
        set id=27
"@
        $formatter = $formatter.Replace("#DISKID#", $diskId).Trim()
        switch ($override) {
            NoOverride {
                $uefiMode = ($env:firmware_type -eq "UEFI")
                if ($uefiMode)
                {
                    $formatter = $formatter.Replace("#MBRPART#", "REM Unused Partition Block").Trim()
                    $formatter = $formatter.Replace("#GPTPART#", $formatter_gpt).Trim()
                }
                else
                {
                    $formatter = $formatter.Replace("#MBRPART#", $formatter_mbr).Trim()
                    $formatter = $formatter.Replace("#GPTPART#", "REM Unused Partition Block").Trim()
                }
            }
            AlwaysMBR {
                $formatter = $formatter.Replace("#MBRPART#", $formatter_mbr).Trim()
                $formatter = $formatter.Replace("#GPTPART#", "REM Unused Partition Block").Trim()
            }
            AlwaysGPT {
                $formatter = $formatter.Replace("#MBRPART#", "REM Unused Partition Block").Trim()
                $formatter = $formatter.Replace("#GPTPART#", $formatter_gpt).Trim()
            }
        }
        $formatter | Out-File "$env:SYSTEMDRIVE\files\diskpart\dp_format.dp" -Force -Encoding utf8
        $dpProc = Start-Process -FilePath "$env:SYSTEMROOT\system32\diskpart.exe" -ArgumentList "/s `"$env:SYSTEMDRIVE\files\diskpart\dp_format.dp`"" -Wait -PassThru -NoNewWindow
        $finalLayout = [DiskLayout]::new($espLetter, $bootLetter, $recoveryLetter)

        # If we chose to format with ReFS we'll see if we can do ReFS formatting and we'll proceed if we can.
        if ($useRefs) {
            if (Get-ReFSFormatAbility -volumeLetter $bootLetter) {
                Write-Host "Formatting volume with ReFS..."

                if ($fullOSPartFormat) {
                    format "$($bootLetter):" /fs:refs /x /y
                } else {
                    format "$($bootLetter):" /fs:refs /q /x /y
                }
            } else {
                Write-Host "This volume cannot be formatted as ReFS."
            }
        }
    }
    else
    {
        $formatter = @'
        sel dis #DISKID#
        sel par #PARTID#
        $formatCommand label="Windows"
        exit
'@
        $formatter = $formatter.Replace("#DISKID#", $diskId).Trim()
        $formatter = $formatter.Replace("#PARTID#", $partId).Trim()
        $formatter | Out-File "$env:SYSTEMDRIVE\files\diskpart\dp_format.dp" -Force -Encoding utf8
        $dpProc = Start-Process -FilePath "$env:SYSTEMROOT\system32\diskpart.exe" -ArgumentList "/s `"$env:SYSTEMDRIVE\files\diskpart\dp_format.dp`"" -Wait -PassThru -NoNewWindow
    }

    Write-Host "Disk configuration has been written successfully."
    if ($finalLayout -ne $null) {
        return $finalLayout
    }
}

function Get-WimIndexes
{
    <#
        .SYNOPSIS
            Gets the image indexes of the Windows Imaging (WIM) file
    #>
    Import-Module Dism
    $wimPath = ""

    $bootImagesIncluded = (Get-PolicyValue -PolicyName "ScanBootImages" -DefaultPolicyValue 0 -ValidOptions @(0, 1)) -eq 1

    $imageCount = 0
    $imageFiles = $null
    if ($bootImagesIncluded) {
        $imageFiles = Get-ChildItem -Path "$((Get-Location).Path)sources" | Where-Object { @(".wim", ".esd") -contains $_.Extension }
    } else {
        $imageFiles = Get-ChildItem -Path "$((Get-Location).Path)sources" -Exclude "boot.wim" | Where-Object { @(".wim", ".esd") -contains $_.Extension }
    }
    $imageCount = $imageFiles.Count

    $imageSelectorBehavior = Get-PolicyValue -PolicyName "ImageSelectorDefaultOption" -DefaultPolicyValue "AskUser" -ValidOptions @("AskUser", "LargestFirst", "MostRecentFirst")
    # If the behavior is to select the most recent image and boot images are included in the scan, boot.wim
    # will always be chosen because it is the most recent. Exclude boot.wim from scans if so.
    if (($bootImagesIncluded) -and ($imageSelectorBehavior -eq "MostRecentFirst")) {
        $bootImagesIncluded = $false
        $imageCount -= 1
    }

    $canGoBack = $imageCount -gt 1

    $imageMapFile = "$((Get-Location).Path)sources\imagemap.csv"

    if ($imageCount -gt 1) {
        switch ($imageSelectorBehavior) {
            "AskUser" {
                Write-Host "`nMultiple installation images have been found in this installation medium. Please select an image file from the list and press ENTER."
                if (Test-Path -Path "$imageMapFile" -PathType Leaf) {
                    Write-Host "Type `"MAP`" to view which images correspond to which image files during the creation of this installation medium."
                }
                $imageFiles | Out-Host
                $wimPath = Read-Host "Choose the image file to apply"

                if (($wimPath -eq "MAP") -and (Test-Path -Path "$imageMapFile" -PathType Leaf)) {
                    # Show image file mappings
                    Write-Host "`n`nThe source image files on the first column correspond to the image files on the second column. Use this table to"
                    Write-Host "identify what image file to apply."
                    Get-Content -Path "$imageMapFile" | ConvertFrom-Csv -Delimiter '|' | Out-Host | more
                }

                $wimPath = "$((Get-Location).Path)sources\$wimPath"
                if (($wimPath -eq "") -or (-not (Test-Path "$wimPath" -PathType Leaf)))
                {
                    do {
                        $wimPath = Read-Host "Choose the image file to apply"
                        $wimPath = "$((Get-Location).Path)sources\$wimPath"
                    } until (($wimPath -ne "") -and (Test-Path "$wimPath" -PathType Leaf))
                }
            }
            "LargestFirst" {
                $wimPath = ($imageFiles | Sort-Object -Property Length -Descending | Select-Object -First 1).FullName
            }
            "MostRecentFirst" {
                $wimPath = ($imageFiles | Sort-Object -Property LastWriteTime -Descending | Select-Object -First 1).FullName
            }
        }
    } elseif ($imageCount -eq 1) {
        $wimPath = "$((Get-Location).Path)sources\install.wim"
    }
    $imageInformation = (Get-WindowsImage -ImagePath "$wimPath")
    $imageInformation | Format-Table ImageIndex, ImageName | Out-Host
    Write-Host "To get more complete information about the Windows image, type `"INFO`""
    if ($canGoBack) {
        Write-Host "To select a different image file, press B."
    }
    Write-Host ""
    $idx = Read-Host -Prompt "Specify the image index to apply"
    try
    {
        $index = [int]$idx
        $imageCount = $imageInformation.Count
        # return $index
        if (($index -lt 1) -or ($index -gt $imageCount)) {
            Write-Host "An invalid index has been specified."
            throw
        }
        $wimFile = [TargetImage]::new($index, $wimPath)
        return $wimFile
    }
    catch
    {
        if ($idx -eq "INFO") {
            # Get the information, save it to a text file, and go back to the choices
            # We could have used a more visual way, but I fear that it won't be supported by the WinPE .NET Framework
            try
            {
                Write-Progress -Activity "Getting image information..." -Status "Preparing to get image information..." -PercentComplete 0
                $images = [List[Microsoft.Dism.Commands.WimImageInfoObject]]::new()
                $imageCount = $imageInformation.Count
                if ($imageCount -gt 0)
                {
                    for ($i = 0; $i -lt $imageCount; $i++)
                    {
                        Write-Progress -Activity "Getting image information..." -Status "Getting information about index $($i + 1) of $($imageCount)..." -PercentComplete (($i / $imageCount) * 100)
                        try
                        {
                            $images.Add($(Get-WindowsImage -ImagePath "$wimPath" -Index $($i + 1)))
                        }
                        catch
                        {
                            Write-Host "Could not get information about index $($i + 1) of the selected Windows image. Information may be incomplete."
                        }
                    }
                    Write-Progress -Activity "Getting image information..." -Completed
                    # We'll avoid showing the image path over and over again. The user has gotten it once, they don't need to get what the image is
                    # every time
                    $images | Select-Object -ExcludeProperty ImagePath | Format-List | Out-File "$env:SYSTEMDRIVE\imageinfo.txt" -Force -Encoding UTF8
                }
                if (Test-Path "$env:SYSTEMDRIVE\imageinfo.txt" -PathType Leaf)
                {
                    notepad "$env:SYSTEMDRIVE\imageinfo.txt"
                }
                Get-WimIndexes
            }
            catch
            {
                Write-Host "Could not get additional information."
                Get-WimIndexes
            }
        } elseif (($idx -eq "B") -and ($canGoBack)) {
            Get-WimIndexes
        } else {
            Write-Host "Please specify an index and try again.`n"
            Get-WimIndexes
        }
    }
}

function Start-DismCommand
{
    <#
        .SYNOPSIS
            Starts a DISM command/cmdlet
        .PARAMETER Verb
            The DISM action to perform
        .PARAMETER ImagePath
            The target image to perform changes to/WIM file to mount
        .PARAMETER ImageIndex
            The image index to mount
        .PARAMETER MountPath
            The directory to mount the Windows image to
        .PARAMETER Commit
            Determine whether to commit (save) the changes made to a Windows image
        .PARAMETER WimFile
            The source WIM file to apply
        .PARAMETER WimIndex
            The image index to apply
        .PARAMETER PackagePath
            The source package file to add to the Windows image
        .PARAMETER PackageName
            The package to remove from the Windows image
        .PARAMETER FeatureEnablementName
            The feature to enable on the Windows image
        .PARAMETER FeatureEnablementSource
            The source to use for feature enablement
        .PARAMETER FeatureDisablementName
            The feature to disable on the Windows image
        .PARAMETER FeatureDisablementRemove
            Determine whether to remove the manifest of a feature
        .PARAMETER AppxPackageFile
            The application (AppX) package to add to the Windows image
        .PARAMETER AppxLicenseFile
            The license file to add in order to install an application
        .PARAMETER AppxCustomDataFile
            The custom data file for an application
        .PARAMETER AppxRegions
            The regions to make an application available on
        .PARAMETER AppxPackageName
            The name of the application (AppX) package to remove
        .PARAMETER CapabilityAdditionName
            The name of the capability to add
        .PARAMETER CapabilityAdditionSource
            The source to use for capability addition
        .PARAMETER CapabilityRemovalName
            The name of the capability to remove
        .PARAMETER DriverAdditionFile
            The driver package to add to the Windows image
        .PARAMETER DriverAdditionRecurse
            Determine whether to scan a driver folder recursively for additional packages
    #>
    [CmdletBinding(DefaultParameterSetName='Default')]
    param (
        [Parameter(Mandatory = $true, Position=0)] [ValidateSet('Mount', 'Commit', 'Unmount', 'Apply', 'Add-Package', 'Remove-Package', 'Enable-Feature', 'Disable-Feature', 'Add-Appx', 'Remove-Appx', 'Add-Capability', 'Remove-Capability', 'Add-Driver', 'UnattendApply')] [string]$Verb,
        [Parameter(Mandatory = $true, Position=1)] [string]$ImagePath,
        # Parameters for mount command
        [Parameter(ParameterSetName='Mount', Mandatory = $true, Position = 2)] [int]$ImageIndex,
        [Parameter(ParameterSetName='Mount', Mandatory = $true, Position = 3)] [string]$MountPath,
        # Parameters for unmount command
        [Parameter(ParameterSetName='Unmount', Mandatory = $true, Position = 2)] [bool]$Commit,
        # Parameters for application command
        [Parameter(ParameterSetName='Apply', Mandatory = $true, Position=2)] [string]$WimFile,
        [Parameter(ParameterSetName='Apply', Mandatory = $true, Position=3)] [int]$WimIndex,
        # Parameters for package addition
        [Parameter(ParameterSetName='Add-Package', Mandatory = $true, Position=2)] [string]$PackagePath,
        # Parameters for package removal
        [Parameter(ParameterSetName='Remove-Package', Mandatory = $true, Position=2)] [string]$PackageName,
        # Parameters for feature enablement
        [Parameter(ParameterSetName='Enable-Feature', Mandatory = $true, Position=2)] [string]$FeatureEnablementName,
        [Parameter(ParameterSetName='Enable-Feature', Mandatory = $true, Position=3)] [string]$FeatureEnablementSource,
        # Parameters for feature disablement
        [Parameter(ParameterSetName='Disable-Feature', Mandatory = $true, Position=2)] [string]$FeatureDisablementName,
        [Parameter(ParameterSetName='Disable-Feature', Mandatory = $true, Position=3)] [bool]$FeatureDisablementRemove,
        # Parameters for AppX package addition
        [Parameter(ParameterSetName='Add-Appx', Mandatory = $true, Position=2)] [string]$AppxPackageFile,
        [Parameter(ParameterSetName='Add-Appx', Mandatory = $true, Position=3)] [string]$AppxLicenseFile,
        [Parameter(ParameterSetName='Add-Appx', Mandatory = $true, Position=4)] [string]$AppxCustomDataFile,
        [Parameter(ParameterSetName='Add-Appx', Mandatory = $true, Position=5)] [string]$AppxRegions,
        # Parameters for AppX package removal
        [Parameter(ParameterSetName='Remove-Appx', Mandatory = $true, Position=2)] [string]$AppxPackageName,
        # Parameters for capability addition
        [Parameter(ParameterSetName='Add-Capability', Mandatory = $true, Position=2)] [string]$CapabilityAdditionName,
        [Parameter(ParameterSetName='Add-Capability', Mandatory = $true, Position=3)] [string]$CapabilityAdditionSource,
        # Parameters for capability removal
        [Parameter(ParameterSetName='Remove-Capability', Mandatory = $true, Position=2)] [string]$CapabilityRemovalName,
        # Parameters for driver addition
        [Parameter(ParameterSetName='Add-Driver', Mandatory = $true, Position=2)] [string]$DriverAdditionFile,
        [Parameter(ParameterSetName='Add-Driver', Mandatory = $true, Position=3)] [bool]$DriverAdditionRecurse,
        # Parameters for unattended answer file application
        [Parameter(ParameterSetName='UnattendApply', Mandatory = $true, Position=2)] [string]$unattendPath
    )
    try
    {
        switch ($Verb)
        {
            "Mount" {
                Mount-WindowsImage -ImagePath $ImagePath -Index $ImageIndex -Path $MountPath | Out-Null
            }
            "Commit" {
                Save-WindowsImage -Path $ImagePath | Out-Null
            }
            "Unmount" {
                if ($Commit)
                {
                    Dismount-WindowsImage -Path $ImagePath -Save | Out-Null
                }
                else
                {
                    Dismount-WindowsImage -Path $ImagePath -Discard | Out-Null
                }
            }
            "Apply" {
                $dismProc = Start-Process -FilePath "$env:SYSTEMROOT\system32\dism.exe" -ArgumentList "/apply-image /imagefile=`"$WimFile`" /index=$WimIndex /applydir=$ImagePath" -Wait -PassThru -NoNewWindow
                return ($($dismProc.ExitCode) -eq 0)
            }
            "Add-Package" {
                Add-WindowsPackage -Path "$ImagePath" -PackagePath "$PackagePath" -NoRestart | Out-Null
            }
            "Remove-Package" {
                Remove-WindowsPackage -Path "$ImagePath" -PackageName $PackageName -NoRestart | Out-Null
            }
            "Enable-Feature" {
                Enable-WindowsOptionalFeature -Path "$ImagePath" -FeatureName $FeatureEnablementName -LimitAccess -Source "$FeatureEnablementSource" -NoRestart | Out-Null
            }
            "Disable-Feature" {
                if ($FeatureDisablementRemove)
                {
                    Disable-WindowsOptionalFeature -Path "$ImagePath" -FeatureName $FeatureDisablementName -NoRestart -Remove | Out-Null
                }
                else
                {
                    Disable-WindowsOptionalFeature -Path "$ImagePath" -FeatureName $FeatureDisablementName -NoRestart | Out-Null
                }
            }
            "Add-Appx" {
                if ($AppxRegions -eq "all")
                {
                    Add-AppxProvisionedPackage -Path "$ImagePath" -PackagePath "$AppxPackageFile" -LicensePath "$AppxLicenseFile" -CustomDataPath "$AppxCustomDataFile" | Out-Null
                }
                else
                {
                    Add-AppxProvisionedPackage -Path "$ImagePath" -PackagePath "$AppxPackageFile" -LicensePath "$AppxLicenseFile" -CustomDataPath "$AppxCustomDataFile" -Regions "$AppxRegions" | Out-Null
                }
            }
            "Remove-Appx" {
                Remove-AppxProvisionedPackage -Path "$ImagePath" -PackageName $AppxPackageName | Out-Null
            }
            "Add-Capability" {
                Add-WindowsCapability -Path "$ImagePath" -Name $CapabilityAdditionName -LimitAccess -Source "$CapabilityAdditionSource" -NoRestart | Out-Null
            }
            "Remove-Capability" {
                Remove-WindowsCapability -Path "$ImagePath" -Name $CapabilityRemovalName -NoRestart | Out-Null
            }
            "Add-Driver" {
                $scratchDir = ""
                if ((Test-Path -Path "$($ImagePath)`$DISMTOOLS.~LS") -and ((Get-ChildItem "$($ImagePath)`$DISMTOOLS.~LS\PackageTemp" -Directory).Count -eq 1))
                {
                    foreach ($dir in (Get-ChildItem "$($ImagePath)`$DISMTOOLS.~LS\PackageTemp" -Directory))
                    {
                        $scratchDir = $dir.FullName
                    }
                }
                if ($DriverAdditionRecurse)
                {
                    if ($scratchDir -ne "")
                    {
                        Add-WindowsDriver -Path "$ImagePath" -Driver "$DriverAdditionFile" -ScratchDirectory "$scratchDir" -Recurse | Out-Null
                    }
                    else
                    {
                        Add-WindowsDriver -Path "$ImagePath" -Driver "$DriverAdditionFile" -Recurse | Out-Null
                    }
                }
                else
                {
                    if ($scratchDir -ne "")
                    {
                        Add-WindowsDriver -Path "$ImagePath" -Driver "$DriverAdditionFile" -ScratchDirectory "$scratchDir" | Out-Null
                    }
                    else
                    {
                        Add-WindowsDriver -Path "$ImagePath" -Driver "$DriverAdditionFile" | Out-Null
                    }
                }
            }
            "UnattendApply" {
                try
                {
                    # Copy unattended answer file to target image
                    New-Item -ItemType Directory -Force -Path "$ImagePath\Windows\Panther"
                    Copy-Item -Path "$unattendPath" -Destination "$ImagePath\Windows\Panther\unattend.xml" -Force
                    attrib -r "$ImagePath\Windows\Panther\unattend.xml"
                    if ((Get-PolicyValue -PolicyName "AutoUnattendCopytoSysprep" -DefaultPolicyValue 0 -ValidOptions @(0,1)) -eq 1) {
                        New-Item -ItemType Directory -Force -Path "$ImagePath\Windows\System32\Sysprep"
                        Copy-Item -Path "$unattendPath" -Destination "$ImagePath\Windows\System32\Sysprep\unattend.xml" -Force
                        attrib -r "$ImagePath\Windows\System32\Sysprep\unattend.xml"
                    }
                }
                catch
                {
                    Apply-WindowsUnattend -Path "$ImagePath\" -UnattendPath "$unattendPath" -NoRestart
                }
            }
            default {

            }
        }
        return $?
    }
    catch
    {
        Write-Host "Could not run command successfully."
        return $false
    }
}

function Set-Serviceability
{
    <#
        .SYNOPSIS
            Runs the serviceability tests to make sure the Windows image is valid for installation
        .PARAMETER ImagePath
            The path of the deployed image to test
        .NOTES
            Passing the serviceability tests is required for a successful installation. This test may fail due to these reasons:
            - The component store of the image is corrupted. Run "dism /image=<image> /cleanup-image /restorehealth /source=<source> /limitaccess" to attempt repairs
            - The architectures of the Preinstallation Environment (PE) and the target image are different
            If the serviceability tests fail due to the former, the second stage of Windows Setup (windeploy stage) will fail and, because of how the Setup system works in Windows Vista and later, you will not be able to install your image
        .EXAMPLE
            Set-Serviceability -ImagePath "C:"
    #>
    param (
        [Parameter(Mandatory = $true, Position = 0)] [string]$ImagePath
    )
    Write-Host "Starting serviceability tests..."
    # Follow Panther engine steps (https://github.com/CodingWonders/Panther-Diagram)
    Write-Host "Creating temporary directory for serviceability operations..."
    $scratchDir = ""
    $driveLetter = ""
    try
    {
        $folderPath = $ImagePath.Replace("\", "").Trim()
        $driveLetter = $folderPath
        if (-not (Test-Path "$folderPath\`$DISMTOOLS.~LS")) { New-Item -Path "$folderPath\`$DISMTOOLS.~LS" -ItemType Directory | Out-Null }
        $guidStr = [System.Guid]::NewGuid().Guid
        New-Item -Path "$folderPath\`$DISMTOOLS.~LS\PackageTemp\$guidStr" -ItemType Directory | Out-Null
        Write-Host "Successfully created the scratch directory."
        $scratchDir = "$folderPath\`$DISMTOOLS.~LS\PackageTemp\$guidStr"
        New-Item -Path "$folderPath\Windows\Logs\DISMTools" -ItemType Directory -Force -ErrorAction SilentlyContinue | Out-Null
        # Bit of a mouthful, but good for PowerShell verbs (+ scratch dir support)
        if (Test-Path -Path "$folderPath\Windows\Logs\DISMTools")
        {
            dism /image=$ImagePath /logpath="$folderPath\Windows\Logs\DISMTools\serviceability.log" /scratchdir="$scratchDir" /is-serviceable
        }
        else
        {
            dism /image=$ImagePath /scratchdir="$scratchDir" /is-serviceable
        }
    }
    catch
    {
        Write-Host "Could not create temporary directory. Continuing without one. Do note that the serviceability tests might fail."
        # Bit of a mouthful, but good for PowerShell verbs
        dism /image=$ImagePath /is-serviceable
    }
    if ($?)
    {
        Write-Host "Serviceability tests have succeeded. The image is valid."
    }
    else
    {
        Write-Host "Serviceability tests have failed. The image is not valid."
        if (($scratchDir -ne "") -and (Test-Path -Path "$scratchDir"))
        {
            Write-Host "Removing temporary directory..."
            Remove-Item -Path "$scratchDir" -Recurse -Force -ErrorAction SilentlyContinue | Out-Null
            Remove-Item -Path "$driveLetter\`$DISMTOOLS.~LS" -Recurse -Force -ErrorAction SilentlyContinue | Out-Null
        }
    }
}

function New-BootFiles
{
    <#
        .SYNOPSIS
            Creates boot files compatible with BIOS/UEFI systems
        .PARAMETER drLetter
            The drive letter containing the Windows installation
        .PARAMETER bootPart
            The letter of the boot (System Reserved) partition. A value of "auto" can be passed to let the script determine the boot partition
        .PARAMETER diskId
            The index of a disk
        .PARAMETER cleanDrive
            Determine whether to run detections for specific boot scenarios
        .PARAMETER override
            The partition table override mode
        .PARAMETER bootEx
            Determine whether to use the Windows UEFI CA 2023 or the Microsoft Windows Production PCA 2011 boot binaries
        .PARAMETER espLetter
            The letter of the EFI System Partition volume. By default, it's W if not specified
        .EXAMPLE
            New-BootFiles -drLetter "C:" -bootPart "auto" -diskId 0 -cleanDrive $false
        .EXAMPLE
            New-BootFiles -drLetter "C:" -bootPart "auto" -diskId 0 -cleanDrive $false -espLetter "V"
    #>
    param (
        [Parameter(Mandatory = $true, Position = 0)] [string]$drLetter,
        [Parameter(Mandatory = $true, Position = 1)] [string]$bootPart,
        [Parameter(Mandatory = $true, Position = 2)] [int]$diskId,
        [Parameter(Mandatory = $true, Position = 3)] [bool]$cleanDrive,
        [Parameter(Position = 4)] [string]$espLetter = "W",
        [Parameter(Position = 5)] [PartitionTableOverride]$override = [PartitionTableOverride]::NoOverride,
        [Parameter(Position = 6)] [bool]$bootEx = $false
    )

    # Old Windows images don't come with the required UEFI CA 2023 binaries, causing bcdboot
    # to fail. The files in question are in \WINDOWS\Boot\EFI_EX. So, if we can't find the _EX
    # variants of the boot files we disable UEFI CA 2023 support and inform.
    if (($bootEx -eq $true) -and (-not (Test-Path -Path "$($drLetter):\WINDOWS\Boot\EFI_EX"))) {
        Write-Warning "UEFI CA 2023 boot binaries not found on the target installation. Falling back to Microsoft Windows Production PCA 2011..."
        $bootEx = $false
    }

    switch ($override) {
        NoOverride {
            if ($env:firmware_type -eq "UEFI")
            {
                # Make boot files for both BIOS and UEFI firmwares
                if ($bootpart -eq "auto")
                {
                    if (-not $cleanDrive)
                    {
                        foreach ($disk in $(Get-CimInstance -ClassName Win32_DiskPartition))
                        {
                            if (($disk.DiskIndex -eq $diskId) -and ($disk.BootPartition))
                            {
                                $MSRAssign = @"
                                sel dis #DISKID#
                                sel par #VOLNUM#
                                ass letter $espLetter
                                exit
"@
                                $MSRAssign = $MSRAssign.Replace("#DISKID#", $diskId).Trim()
                                $MSRAssign = $MSRAssign.Replace("#VOLNUM#", $($disk.Index + 1)).Trim()
                                $MSRAssign | Out-File "$env:SYSTEMDRIVE\files\diskpart\dp_bootassign.dp" -Force -Encoding utf8
                                diskpart /s "$env:SYSTEMDRIVE\files\diskpart\dp_bootassign.dp" | Out-Host
                            }
                        }

                        if (Test-Path -Path "$env:SYSTEMDRIVE\HotInstall\BcdEntry" -PathType Leaf) {
                            Write-Host "Deleting BCD entry..."
                            $entryGuid = Get-Content -Path "$env:SYSTEMDRIVE\HotInstall\BcdEntry"
                            if ($entryGuid -ne "") {
                                bcdedit /delete $entryGuid /f | Out-Host
                            }
                        }

                        if (Test-Path -Path "$env:SYSTEMDRIVE\HotInstall\BcdEntry_Rollback" -PathType Leaf) {
                            Write-Host "Deleting BCD entry..."
                            $entryGuid = Get-Content -Path "$env:SYSTEMDRIVE\HotInstall\BcdEntry_Rollback"
                            if ($entryGuid -ne "") {
                                bcdedit /delete $entryGuid /f | Out-Host
                            }
                        }
                    }
                    if ($bootEx) {
                        bcdboot "$($drLetter):\Windows" /s "$($espLetter):" /f ALL /bootex
                    } else {
                        # Depending on the version of BCDBOOT there may be a /offline option. If so, use it
                        # as not using it causes bcdboot to keep using the UEFI CA 2023 binary, even though
                        # we said we didn't want to.
                        if ((bcdboot /? | Select-String "/offline") -eq $null) {
                            bcdboot "$($drLetter):\Windows" /s "$($espLetter):" /f ALL
                        } else {
                            bcdboot "$($drLetter):\Windows" /s "$($espLetter):" /f ALL /offline
                        }
                    }
                }
                else
                {
                    if ($bootEx) {
                        bcdboot "$($drLetter):\Windows" /s "$($espLetter):" /f ALL /bootex
                    } else {
                        # Depending on the version of BCDBOOT there may be a /offline option. If so, use it
                        # as not using it causes bcdboot to keep using the UEFI CA 2023 binary, even though
                        # we said we didn't want to.
                        if ((bcdboot /? | Select-String "/offline") -eq $null) {
                            bcdboot "$($drLetter):\Windows" /s "$($espLetter):" /f ALL
                        } else {
                            bcdboot "$($drLetter):\Windows" /s "$($espLetter):" /f ALL /offline
                        }
                    }
                }
            }
            else
            {
                # Install boot sector and make boot files for BIOS
                if ($bootpart -eq "auto")
                {
                    if (-not $cleanDrive)
                    {
                        foreach ($disk in $(Get-CimInstance -ClassName Win32_DiskPartition))
                        {
                            if (($disk.DiskIndex -eq $diskId) -and ($disk.BootPartition))
                            {
                                $MSRAssign = @"
                                sel dis #DISKID#
                                sel par #VOLNUM#
                                ass letter $espLetter
                                exit
"@
                                $MSRAssign = $MSRAssign.Replace("#DISKID#", $diskId).Trim()
                                $MSRAssign = $MSRAssign.Replace("#VOLNUM#", $($disk.Index + 1)).Trim()
                                $MSRAssign | Out-File "$env:SYSTEMDRIVE\files\diskpart\dp_bootassign.dp" -Force -Encoding utf8
                                diskpart /s "$env:SYSTEMDRIVE\files\diskpart\dp_bootassign.dp" | Out-Host
                            }
                        }

                        if (Test-Path -Path "$env:SYSTEMDRIVE\HotInstall\BcdEntry" -PathType Leaf) {
                            Write-Host "Deleting BCD entry..."
                            $entryGuid = Get-Content -Path "$env:SYSTEMDRIVE\HotInstall\BcdEntry"
                            if ($entryGuid -ne "") {
                                bcdedit /delete $entryGuid | Out-Host
                            }
                        }

                        if (Test-Path -Path "$env:SYSTEMDRIVE\HotInstall\BcdEntry_Rollback" -PathType Leaf) {
                            Write-Host "Deleting BCD entry..."
                            $entryGuid = Get-Content -Path "$env:SYSTEMDRIVE\HotInstall\BcdEntry_Rollback"
                            if ($entryGuid -ne "") {
                                bcdedit /delete $entryGuid /f | Out-Host
                            }
                        }
                    }
                    # We have to do this stupid thing to coax bootsect to work for BIOS
                    bootsect /nt60 "$espLetter`:"
                    bootsect /nt60 "$espLetter`:" /mbr
                    bcdboot "$($drLetter):\Windows" /s "$($espLetter):" /f BIOS
                }
                else
                {
                    bootsect /nt60 "$espLetter`:"
                    bootsect /nt60 "$espLetter`:" /mbr
                    bcdboot "$($drLetter):\Windows" /s "$($espLetter):" /f BIOS
                }
            }
        }
        AlwaysMBR {
            # Install boot sector and make boot files for BIOS
            if ($bootpart -eq "auto")
            {
                if (-not $cleanDrive)
                {
                    foreach ($disk in $(Get-CimInstance -ClassName Win32_DiskPartition))
                    {
                        if (($disk.DiskIndex -eq $diskId) -and ($disk.BootPartition))
                        {
                            $MSRAssign = @"
                            sel dis #DISKID#
                            sel par #VOLNUM#
                            ass letter $espLetter
                            exit
"@
                            $MSRAssign = $MSRAssign.Replace("#DISKID#", $diskId).Trim()
                            $MSRAssign = $MSRAssign.Replace("#VOLNUM#", $($disk.Index + 1)).Trim()
                            $MSRAssign | Out-File "$env:SYSTEMDRIVE\files\diskpart\dp_bootassign.dp" -Force -Encoding utf8
                            diskpart /s "$env:SYSTEMDRIVE\files\diskpart\dp_bootassign.dp" | Out-Host
                        }
                    }

                    if (Test-Path -Path "$env:SYSTEMDRIVE\HotInstall\BcdEntry" -PathType Leaf) {
                        Write-Host "Deleting BCD entry..."
                        $entryGuid = Get-Content -Path "$env:SYSTEMDRIVE\HotInstall\BcdEntry"
                        if ($entryGuid -ne "") {
                            bcdedit /delete $entryGuid | Out-Host
                        }
                    }

                    if (Test-Path -Path "$env:SYSTEMDRIVE\HotInstall\BcdEntry_Rollback" -PathType Leaf) {
                        Write-Host "Deleting BCD entry..."
                        $entryGuid = Get-Content -Path "$env:SYSTEMDRIVE\HotInstall\BcdEntry_Rollback"
                        if ($entryGuid -ne "") {
                            bcdedit /delete $entryGuid /f | Out-Host
                        }
                    }
                }
                # We have to do this stupid thing to coax bootsect to work for BIOS
                bootsect /nt60 "$espLetter`:"
                bootsect /nt60 "$espLetter`:" /mbr
                bcdboot "$($drLetter):\Windows" /s "$($espLetter):" /f BIOS
            }
            else
            {
                bootsect /nt60 "$espLetter`:"
                bootsect /nt60 "$espLetter`:" /mbr
                bcdboot "$($drLetter):\Windows" /s "$($espLetter):" /f BIOS
            }
        }
        AlwaysGPT {
            # Make boot files for both BIOS and UEFI firmwares
            if ($bootpart -eq "auto")
            {
                if (-not $cleanDrive)
                {
                    foreach ($disk in $(Get-CimInstance -ClassName Win32_DiskPartition))
                    {
                        if (($disk.DiskIndex -eq $diskId) -and ($disk.BootPartition))
                        {
                            $MSRAssign = @"
                            sel dis #DISKID#
                            sel par #VOLNUM#
                            ass letter $espLetter
                            exit
"@
                            $MSRAssign = $MSRAssign.Replace("#DISKID#", $diskId).Trim()
                            $MSRAssign = $MSRAssign.Replace("#VOLNUM#", $($disk.Index + 1)).Trim()
                            $MSRAssign | Out-File "$env:SYSTEMDRIVE\files\diskpart\dp_bootassign.dp" -Force -Encoding utf8
                            diskpart /s "$env:SYSTEMDRIVE\files\diskpart\dp_bootassign.dp" | Out-Host
                        }
                    }

                    if (Test-Path -Path "$env:SYSTEMDRIVE\HotInstall\BcdEntry" -PathType Leaf) {
                        Write-Host "Deleting BCD entry..."
                        $entryGuid = Get-Content -Path "$env:SYSTEMDRIVE\HotInstall\BcdEntry"
                        if ($entryGuid -ne "") {
                            bcdedit /delete $entryGuid | Out-Host
                        }
                    }

                    if (Test-Path -Path "$env:SYSTEMDRIVE\HotInstall\BcdEntry_Rollback" -PathType Leaf) {
                        Write-Host "Deleting BCD entry..."
                        $entryGuid = Get-Content -Path "$env:SYSTEMDRIVE\HotInstall\BcdEntry_Rollback"
                        if ($entryGuid -ne "") {
                            bcdedit /delete $entryGuid /f | Out-Host
                        }
                    }
                }
                bcdboot "$($drLetter):\Windows" /s "$($espLetter):" /f ALL
            }
            else
            {
                bcdboot "$($drLetter):\Windows" /s "$($espLetter):" /f ALL
            }
        }
    }
}

function Show-Timeout {
    <#
        .SYNOPSIS
            Displays a timeout for the amount of seconds given
        .PARAMETER seconds
            The number of seconds of the timeout. This must be a non-zero, positive number
        .EXAMPLE
            Show-Timeout -seconds 15
    #>
    param (
        [Parameter(Mandatory = $true, Position = 0)] [int]$seconds,
        [Parameter(Position = 1)] [PartitionTableOverride]$override = [PartitionTableOverride]::NoOverride
    )
    for ($i = 0; $i -lt $seconds; $i++)
    {
        if ($override -eq [PartitionTableOverride]::NoOverride) {
            Write-Progress -Activity "Restarting system..." -Status "Your system will restart in $($seconds - $i) seconds" -PercentComplete (($i / $seconds) * 100)
        } else {
            Write-Progress -Activity "Shutting down system..." -Status "Your system will shut down in $($seconds - $i) seconds" -PercentComplete (($i / $seconds) * 100)
        }
        Start-Sleep -Seconds 1
    }
    if ($override -eq [PartitionTableOverride]::NoOverride) {
        Write-Progress -Activity "Restarting system..." -Status "Restarting your system..." -PercentComplete 100
    } else {
        Write-Progress -Activity "Shutting down system..." -Status "Shutting down your system..." -PercentComplete 100
    }
}

function Start-ProjectDevelopment {
    $mountDirectory = ""
    $architecture = [PE_Arch]::($testArch)
    $version = "0.9"
    $ESVer = "0.6.1"
    Write-Host "DISMTools $version - Preinstallation Environment Helper"
    Write-Host "(c) 2024-2027. CodingWonders Software. Portions (c) CT Tech Group LLC; (c) JJ Fullmer"
    Write-Host "-----------------------------------------------------------"
    # Start PE generation
    Write-Host "Starting project creation... (Extensibility Suite version $ESVer)"
    # Detect if the Windows ADK is present
    try
    {
        # RAYMAN prompted the change. YEAH!
        $adkKitsRoot = Get-KitsRoot -wow64environment $false
        $adkKitsRoot_WOW64Environ = Get-KitsRoot -wow64environment $true

        $expectedADKPath = "$($adkKitsRoot)Assessment and Deployment Kit"
        $expectedADKPath_WOW64Environ = "$($adkKitsRoot_WOW64Environ)Assessment and Deployment Kit"

        if ((Test-KitsRootPaths -adkKitsRootPath "$expectedADKPath" -adkKitsRootPath_WOW64Environ "$expectedADKPath_WOW64Environ") -eq $true)
        {
            $peToolsPath = ""

            if ($expectedADKPath -ne "Assessment and Deployment Kit") { $peToolsPath = $expectedADKPath }
            if (($peToolsPath -eq "") -and ($expectedADKPath_WOW64Environ -ne "")) { $peToolsPath = $expectedADKPath_WOW64Environ }

            if (Test-Path "$peToolsPath")
            {
                Write-Host "Using $peToolsPath as the Preinstallation Environment tools path..."

                if (-not (Test-Path "$targetPath"))
                {
                    New-Item -Path "$targetPath" -ItemType Directory | Out-Null
                }
                Write-Host "Creating working directory and copying Preinstallation Environment (PE) files..."
                if ((Copy-PEFiles -peToolsPath "$peToolsPath\Windows Preinstallation Environment" -architecture $architecture -targetDir "$((Get-Location).Path)\ISOTEMP") -eq $false)
                {
                    Write-Host "Preinstallation Environment creation has failed in the PE file copy phase."
                    Write-Host "`nPress ENTER to exit"
                    Read-Host | Out-Null
                    exit 1
                }
                Write-Host "Creating temporary mount directory..."
                try
                {
                    $mountDirectory = "$tempDir\DISMTools_PE_Scratch_$((Get-Date).ToString("MM-dd-yyyy_HH-mm-ss"))_$(Get-Random -Maximum 10000)"
                    New-Item "$mountDirectory" -ItemType Directory | Out-Null
                }
                catch
                {
                    Write-Host "Could not create temporary mount directory. Using default folder..."
                    $mountDirectory = "$((Get-Location).Path)\ISOTEMP\mount"
                }
                Write-Host "Mounting Windows image. Please wait..."
                if ((Start-DismCommand -Verb Mount -ImagePath "$((Get-Location).Path)\ISOTEMP\media\sources\boot.wim" -ImageIndex 1 -MountPath "$mountDirectory") -eq $false)
                {
                    Write-Host "Preinstallation Environment creation has failed in the PE image mount phase."
                    Write-Host "`nPress ENTER to exit"
                    Read-Host | Out-Null
                    exit 1
                }
                Write-Host "Copying Windows PE optional components. Please wait..."
                if ((Copy-PEComponents -peToolsPath "$peToolsPath\Windows Preinstallation Environment" -architecture $architecture -targetDir "$((Get-Location).Path)\ISOTEMP") -eq $false)
                {
                    Write-Host "Preinstallation Environment creation has failed in the PE optional component copy phase."
                    Write-Host "`nPress ENTER to exit"
                    Read-Host | Out-Null
                    exit 1
                }
                Write-Host "Adding OS packages..."
                if ((Add-PEPackages -mountDirectory "$mountDirectory" -architecture $architecture) -eq $false)
                {
                    Write-Host "Preinstallation Environment creation has failed in the PE package addition phase."
                    Write-Host "`nPress ENTER to exit"
                    Read-Host | Out-Null
                    exit 1
                }
                Write-Host "Saving changes..."
                Start-DismCommand -Verb Commit -ImagePath "$mountDirectory" | Out-Null
                # Perform customization tasks later
                Write-Host "Beginning customizations..."
                if ((Start-PECustomization -ImagePath "$mountDirectory" -arch $architecture -testStartNet $true -includeSysDrivers $false) -eq $false)
                {
                    Write-Host "Preinstallation Environment creation has failed in the PE customization phase. Discarding changes..."
                    Start-DismCommand -Verb Unmount -ImagePath "$mountDirectory" -Commit $false | Out-Null
                    Write-Host "`nPress ENTER to exit"
                    Read-Host | Out-Null
                    exit 1
                }
                Write-Host "Unmounting image..."
                Start-DismCommand -Verb Unmount -ImagePath "$mountDirectory" -Commit $true | Out-Null
                Write-Host "PE generated successfully"
                Write-Host "Copying project files..."
                # Copy project files
                Expand-Archive -Path "$((Get-Location).Path)\files\DISMTools-PE.zip" -Destination "$targetPath" -Force
                Write-Host "Project files have been copied."
                if ([Environment]::Is64BitOperatingSystem)
                {
                    Copy-Item -Path "$peToolsPath\Deployment Tools\amd64\Oscdimg\oscdimg.exe" -Destination "$targetPath\ISORoot\oscdimg.exe" -Force -Verbose
                }
                else
                {
                    Copy-Item -Path "$peToolsPath\Deployment Tools\x86\Oscdimg\oscdimg.exe" -Destination "$targetPath\ISORoot\oscdimg.exe" -Force -Verbose
                }
                Write-Host "Copying setup tools..."
                Copy-Item -Path "$((Get-Location).Path)\PE_Helper.ps1" -Destination "$((Get-Location).Path)\ISOTEMP\media" -Verbose -Force -Recurse -Container -ErrorAction SilentlyContinue
                New-Item -Path "$((Get-Location).Path)\ISOTEMP\media\files\diskpart" -ItemType Directory | Out-Null
                Copy-Item -Path "$((Get-Location).Path)\files\diskpart\*.dp" -Destination "$((Get-Location).Path)\ISOTEMP\media\files\diskpart" -Verbose -Force -Recurse -Container -ErrorAction SilentlyContinue
                New-Item -Path "$((Get-Location).Path)\ISOTEMP\media\Tools\DIM" -ItemType Directory | Out-Null
                Copy-Item -Path "$((Get-Location).Path)\tools\DIM\*" -Destination "$((Get-Location).Path)\ISOTEMP\media\Tools\DIM" -Verbose -Force -Recurse -Container -ErrorAction SilentlyContinue
                New-Item -Path "$((Get-Location).Path)\ISOTEMP\media\Tools\RestartDialog" -ItemType Directory | Out-Null
                Copy-Item -Path "$((Get-Location).Path)\tools\RestartDialog\*" -Destination "$((Get-Location).Path)\ISOTEMP\media\Tools\RestartDialog" -Verbose -Force -Recurse -Container -ErrorAction SilentlyContinue
                Write-Host "Deleting temporary files..."
                Remove-Item -Path "$((Get-Location).Path)\ISOTEMP\OCs" -Recurse -Force -ErrorAction SilentlyContinue
                if ($mountDirectory.StartsWith("$tempDir"))
                {
                    Remove-Item -Path "$mountDirectory" -Recurse -Force -ErrorAction SilentlyContinue
                }
                if ($?)
                {
                    Write-Host "Temporary files have been deleted successfully"
                }
                else
                {
                    Write-Host "Temporary files haven't been deleted successfully"
                }
                Write-Host "The file structure has been successfully created. DISMTools will finish preparing the project after 5 seconds."
                Start-Sleep -Seconds 5
                Copy-Item -Path "$((Get-Location).Path)\ISOTEMP\*" -Destination "$targetPath\ISORoot" -Recurse -Force -Verbose -ErrorAction SilentlyContinue
                if ($?)
                {
                    Write-Host "Deleting temporary files..."
                    Remove-Item -Path "$((Get-Location).Path)\ISOTEMP" -Recurse -Force -ErrorAction SilentlyContinue
                    # Delete local DIM src directory - not needed
                    if (Test-Path "$targetPath\ISORoot\media\Tools\DIM\src") { Remove-Item -Path "$targetPath\ISORoot\media\Tools\DIM\src" -Recurse -Force -ErrorAction SilentlyContinue | Out-Null }
                    Write-Host "The project has been successfully created"
                    try
                    {
                        Write-Host "Mounting Windows PE image..."
                        Mount-WindowsImage -ImagePath "$targetPath\ISORoot\media\sources\boot.wim" -Index 1 -Path "$targetPath\mount"
                        Write-Host "Updating the project configuration..."
                        $dtProjConfig = Get-Content -Path "$targetPath\settings\project.ini"
                        # Only update image file, index, and mount point configs. Let DISMTools configure the rest.
                        $dtProjConfig[6] = "ImageFile=`"$targetPath\ISORoot\media\sources\boot.wim`""
                        $dtprojConfig[7] = "ImageIndex=1"
                        $dtProjConfig[8] = "ImageMountPoint=`"$targetPath\mount`""
                        Set-Content -Path "$targetPath\settings\project.ini" -Value $dtprojConfig -Force
                        Write-Host "`nThe generation process is complete! You can start testing your applications on Windows PEs."
                    }
                    catch
                    {
                        Write-Host "Could not mount the target Windows PE image. You will have to do this manually."
                    }
                }
                else
                {
                    Write-Host "Could not finish preparing the project."
                }
                Start-Sleep -Seconds 5
                exit 0
            }
            else
            {
                Write-Host "A Windows Assessment and Deployment Kit (ADK) could not be found on your system. Please install the Windows ADK for Windows 10 (or Windows 11), and its Windows PE plugin, and try again."
                Write-Host "`nPress ENTER to exit"
                Read-Host | Out-Null
                exit 1
            }
        }
        else
        {
            Write-Host "A Windows Assessment and Deployment Kit (ADK) could not be found on your system. Please install the Windows ADK for Windows 10 (or Windows 11), and its Windows PE plugin, and try again."
            Write-Host "`nPress ENTER to exit"
            Read-Host | Out-Null
            exit 1
        }
    }
    catch
    {
        Write-Host "This process is unsuccessful as the following error occurred: $_"
        Write-Host "`nPress ENTER to exit"
        Read-Host | Out-Null
        exit 1
    }
}

$host.UI.RawUI.WindowTitle = "DISMTools - Preinstallation Environment Helper"

if ([Environment]::OSVersion.Platform -ne "Win32NT") {
    Write-Host "This script cannot be run on non-Windows NT platforms. Press ENTER to exit..."
    Read-Host | Out-Null
    exit 1
}

if ($cmd -eq "StartApply")
{
    Start-OSApplication
}
elseif ($cmd -eq "StartPEGen")
{
    Start-PEGeneration
}
elseif ($cmd -eq "StartSDSGen")
{
    Start-SDSImageGeneration
}
elseif ($cmd -eq "StartDevelopment")
{
    Start-ProjectDevelopment
}
elseif ($cmd -eq "Help")
{
    # Show help documentation
    Write-Host "DISMTools - Preinstallation Environment Helper"
    Write-Host "(c) 2024-2026. CodingWonders Software. Portions (c) CT Tech Group LLC; (c) JJ Fullmer"
    Write-Host "-----------------------------------------------------------`n"

    Write-Host "Usage: PE_Helper.ps1 [-cmd] {StartPEGen -arch <arch> -imgFile <imgFile> -isoPath <isoPath> [-unattendFile <answer file>] [-copyToVentoy `"true|false`"] [-bootex `"true|false`"] [-scratchPath <path_to_custom_mount_dir] | StartApply | StartDevelopment -testArch <arch> -targetPath <targetPath> | Help}`n"
    Write-Host " -cmd: Specifies the command to run. Typing this is optional. Valid options: StartPEGen, StartApply, Help`n"
    Write-Host "    StartPEGen: starts the Preinstallation Environment (PE) generation process. Parameters:"
    Write-Host "      -arch: (Mandatory) Specifies the architecture of the target Preinstallation Environment (PE). Valid options:"
    Write-Host "             x86, amd64, arm64"
    Write-Host "      -imgFile: (Mandatory) Specifies the WIM file to copy to the target Preinstallation Environment (PE)"
    Write-Host "      -isoPath: (Mandatory) Specifies the target path of the ISO file"
    Write-Host "      -unattendFile: Specifies an answer file to include in the ISO file. This **overrides** any answer files applied to the image"
    Write-Host "      -copyToVentoy: Determines whether to copy the resulting ISO file to Ventoy drives plugged into the computer"
    Write-Host "      -bootex: Determines whether to use Windows UEFI CA 2023-signed EFI boot binaries (ONLY works with ADK 10.1.26100.2454 and later)"
    Write-Host "      -scratchPath: (Experimental) Specifies a custom location to which the script should mount the image"
    Write-Host "      You need the Windows ADK and the PE plugin, which you can download here:"
    Write-Host "        https://learn.microsoft.com/en-us/windows-hardware/get-started/adk-install"
    Write-Host "    StartSDSGen: creates a boot image (WIM file) for a System Deployment Services server. No ISO file is created. Parameters:"
    Write-Host "      -wimPath: (Mandatory) Specifies the target path of the boot image"
    Write-Host "      -sdsArch: Specifies the architecture of the boot image. Valid options: x86, amd64 (default), arm64"
    Write-Host "      -includeSysDrivers: Includes the storage controllers and network adapters of this computer"
    Write-Host "      -bootFilesPath: Specifies a folder to which the script should copy the BCD and boot.sdi files of the image"
    Write-Host "      -cancelFile: Specifies a file that, once it exists, stops the process after the current step"
    Write-Host "    StartApply: starts the Windows image application process from the Preinstallation Environment (PE). Parameters: none"
    Write-Host "      This can only be run on Windows PE. Starting this action on other environments will fail."
    Write-Host "    StartDevelopment: starts the PE project creation phase. Parameters:"
    Write-Host "      -testArch: (Mandatory) Specifies the architecture of the target Preinstallation Environment (PE). Valid options:"
    Write-Host "                 x86, amd64, arm64"
    Write-Host "      -targetPath: (Mandatory) Specifies the target path for the PE project"
    Write-Host "    Help: shows this help documentation`n"

    Write-Host "Examples:`n"
    Write-Host "    PE_Helper.ps1 [-cmd] StartPEGen -arch amd64 -imgFile `"C:\Whatever.wim`" -isoPath `"C:\dt_pe.iso`" -unattendFile `"unattend.xml`" -copyToVentoy `"false`" -bootex `"false`""
    Write-Host "    PE_Helper.ps1 [-cmd] StartApply"
    Write-Host "    PE_Helper.ps1 [-cmd] StartDevelopment -testArch amd64 -targetPath `"C:\FooBar`""
    Write-Host "    PE_Helper.ps1 [-cmd] Help"
}
else
{
    Write-Host "Invalid command. Available commands: StartApply (begins OS application), StartPEGen (begins custom PE generation), StartSDSGen (creates a boot image for SDS), StartDevelopment, Help"
    exit 1
}
