#requires -version 5.0
#requires -runasadministrator
#                                              ....
#                                         .'^""""""^.
#      '^`'.                            '^"""""""^.
#     .^"""""`'                       .^"""""""^.                ---------------------------------------------------------
#      .^""""""`                      ^"""""""`                  | DISMTools 0.9                                         |
#       ."""""""^.                   `""""""""'           `,`    | The connected place for Windows system administration |
#         '`""""""`.                 """""""""^         `,,,"    ---------------------------------------------------------
#            '^"""""`.               ^""""""""""'.   .`,,,,,^    | PE Helper - Windows Deployment Services Helper Server |
#              .^"""""`.            ."""""""",,,,,,,,,,,,,,,.    ---------------------------------------------------------
#                .^"""""^.        .`",,"""",,,,,,,,,,,,,,,,'     | (C) 2025-2027 CodingWonders Software                  |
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
#
# Exposed APIs:
#
#   - /api/installimages --> Gets the install images in the WDS store
#   - /api/connect       --> Connects a client to a server
#
#         A client must send data to /api/connect like this (example in PowerShell):
#
#         $json = @{
#             deviceId = "<Device ID>"
#         } | ConvertTo-Json
#
#   - /api/deploy        --> Prepares a server for image deployment to a client
#
#         A client must send data to /api/deploy like this (example in PowerShell):
#
#         $json = @{
#             shareGuid = "<GUID for share, obtained with /api/connect>"
#             image_name = "<File name of image in WDS>"
#             image_group = "<WDS image group>"
#         } | ConvertTo-Json
#
#         This must then be sent as part of the body. Then, mount a network share that will be created to the WinPE
#
#   - /api/clearfiles    --> Clears all the files created during deployment preparation
#   - /api/exit          --> Gracefully close the program
#
#   Settings for the server are declared in the Server Options section.
#
#   Requests are processed concurrently in a runspace pool (see -maxConcurrentRequests), so several
#   clients can prepare deployments at the same time. /api/clearfiles returns 409 while deployments run.

param (
    [int] $sPort = 8080,
    # Maximum number of requests processed at the same time. Requests above this limit wait for a free slot
    [ValidateRange(1, 64)] [int] $maxConcurrentRequests = 8
)

# ----------------------- Server Options -----------------------
$webHost = "*"
$port = $sPort
$tmpImageFolderPath = "$env:SystemDrive\NetInstallWDSTemp"
$shareName = "NetInstallTemp"
# --------------------------------------------------------------

function Write-LogMessage {
    param(
        [string]$message
    )
    # Requests are handled concurrently, so tag each line with the thread that wrote it
    Write-Host "[$(Get-Date)] [T$([System.Threading.Thread]::CurrentThread.ManagedThreadId)] $message"
}

function Get-WindowsRole {
    param(
        [Parameter(Mandatory = $true)] [string]$RoleName
    )
    Write-LogMessage -message "Detecting server role `"$RoleName`"..."
    return (Get-WindowsFeature | Where-Object { $_.Name -match "$RoleName" }).InstallState -eq "Installed"
}

[Console]::TreatControlCAsInput = $true

$version = "0.9"

Clear-Host

$tempDir = [IO.Path]::GetTempPath().TrimEnd("\")

# Start logging stuff
Start-Transcript -Path "$tempDir\DT_WDSHS_Log.log" -Append -NoClobber | Out-Null

Write-Host "DISMTools $version - Windows Deployment Services Helper Server"
Write-Host "(c) 2025-2027. CodingWonders Software"
Write-Host "-----------------------------------------------------------"

Write-LogMessage -message "Checking operating environment..."

if ([Environment]::OSVersion.Platform -ne "Win32NT") {
    Write-Host "This script cannot be run on non-Windows NT platforms. Press ENTER to exit..."
    Read-Host | Out-Null
    return $false
}

$compInfo = Get-ComputerInfo
if ($compInfo.WindowsInstallationType -notlike "Server*") {
    Write-LogMessage -message "This computer is not running Windows Server."
    return $false
}

Write-LogMessage -message "Checking roles..."
if (((Get-WindowsRole -RoleName "WDS") -eq $false) -or ((Get-WindowsRole -RoleName "DHCP") -eq $false)) {
    Write-LogMessage -message "Some required roles are missing on this server. Make sure DHCP and WDS are installed."
    return $false
}

Write-LogMessage -message "Checking share locations..."
$wdsShareLocation = ""
$wdsShareLocation = Get-ItemPropertyValue -Path "HKLM:\SYSTEM\CurrentControlSet\Services\WDSServer\Providers\WDSTFTP" -Name "RootFolder" -ErrorAction SilentlyContinue

Write-LogMessage -message "Starting Windows Deployment Services Web API..."
Write-LogMessage -message "Server Options:"
Write-LogMessage -message " - Web API Host: $webHost"
Write-LogMessage -message " - Web API Port to listen to: $port"
Write-LogMessage -message " - Temporary directory for deployment operations: $tmpImageFolderPath"
Write-LogMessage -message " - Name for SMB network share: $shareName"
Write-LogMessage -message " - Maximum concurrent requests: $maxConcurrentRequests"
# Claim the port before changing anything else on the system. If it is taken there is nothing to clean up
$listener = [System.Net.HttpListener]::new()
$listener.Prefixes.Add("http://$($webHost):$port/api/")
try {
    $listener.Start()
} catch {
    $startError = $_.Exception.GetBaseException()
    Write-LogMessage -message "The server could not be started on port ${port}: $($startError.Message)"
    # 32: port taken by another program. 183: URL already registered, most likely by another helper server
    if (($startError -is [System.Net.HttpListenerException]) -and ($startError.ErrorCode -in @(32, 183))) {
        $portOwners = Get-NetTCPConnection -LocalPort $port -State Listen -ErrorAction SilentlyContinue | Select-Object -ExpandProperty OwningProcess -Unique
        foreach ($portOwner in $portOwners) {
            $ownerName = (Get-Process -Id $portOwner -ErrorAction SilentlyContinue).ProcessName
            Write-LogMessage -message " - Port $port is in use by: $ownerName (PID $portOwner)"
        }
        Write-LogMessage -message "Close the program that is using the port, or start this server on a different port. To choose one, hold SHIFT while launching the server from DISMTools, or use the -sPort parameter."
    }
    Stop-Transcript | Out-Null
    Write-Host "Press ENTER to exit..."
    Read-Host | Out-Null
    return $false
}

Write-LogMessage -message "Creating firewall rules..."
$fwRule = $null
try {
    New-NetFirewallRule -DisplayName "Allow WDS listener on port $port" -Name "AllowListener" -Protocol TCP -LocalPort $port -Action Allow -ErrorAction Stop | Out-Null
    Write-LogMessage -message "Firewall rule creation succeeded. Continuing startup..."
} catch {
    Write-LogMessage -message "$_"
    Write-LogMessage -message "Could not add rule. Port $port may already be allowlisted. Check firewall settings before proceeding. The script, however, will continue"
}

$fwRule = Get-NetFirewallRule -Name "AllowListener"

Write-LogMessage -message "WDS REST API Listener running on http://$($webHost):$port/api/"
Write-LogMessage -message "To shut down, click the `"Stop Server`" button in the Control Panel, which you can access at any time while the server is running at http://localhost:$port/api/wdshome."

# Function to get the list of WDS install images using native WDS cmdlets
function Get-WdsInstallImages {
    try {
        Write-LogMessage -message "Getting images from image groups in WDS store..."
        $imageGroups = Get-WdsInstallImageGroup
        $images = @()
        foreach ($group in $imageGroups) {
            $groupImages = Get-WdsInstallImage -ImageGroup $group.Name | Select-Object FileName, Name, Description, ImageGroup, Size, @{Name='LastModifyUtc'; Expression='LastModificationTime'}, Version, @{Name='Priority'; Expression='DisplayOrder'} | Sort-Object -Property Priority
            $images += $groupImages
        }
        Write-LogMessage -message "Returning $($images.Count) image(s)..."
        return $images
    } catch {
        throw $_
    }
}

# NOTE: these used to be PowerShell classes. Classes are bound to the runspace that defines them,
# and requests are now handled in a runspace pool, so we use plain objects with the same shape.
function New-WdsConnectionInfo {
    param(
        [bool]$success = $false,
        [string]$failReason = "",
        [string]$guid = ""
    )
    return [PSCustomObject]@{
        successful = $success
        failureReason = $failReason
        shareFolderGuid = $guid
    }
}

function New-WdsShareAuthenticationInfo {
    param(
        [string]$srv = "",
        [string]$usr = "",
        [string]$mnt = ""
    )
    return [PSCustomObject]@{
        server = $srv
        username = $usr
        mountPath = $mnt
    }
}

function Start-ServerConnection {
    param (
        [Parameter(Mandatory)] [string]$deviceId
    )
    try {
        Write-LogMessage -message "Checking if device is approved..."
        $allowedDeviceRequests = (Get-WdsClient -PendingClientStatus Approved -ErrorAction Stop)
        $blockedDeviceRequests = (Get-WdsClient -PendingClientStatus Denied -ErrorAction Stop)
        # Start with blocked devices
        if ((($blockedDeviceRequests | Where-Object { $_.DeviceID.Contains($deviceId) }) | Select-Object -ExpandProperty DeviceID).Count -ge 1) {
            Write-LogMessage -message "This device is blocked."
            return New-WdsConnectionInfo -success $false -failReason "This device cannot connect to this server because its request has been denied in the WDS server" -guid ""
        }
        # Continue with allowed devices. If it's not there, it's still pending or its status could not be obtained
        if ((($allowedDeviceRequests | Where-Object { $_.DeviceID.Contains($deviceId) }) | Select-Object -ExpandProperty DeviceId).Count -lt 1) {
            Write-LogMessage -message "This device is neither approved nor blocked."
            return New-WdsConnectionInfo -success $false -failReason "This device cannot connect to this server because its approval is either pending or unknown" -guid ""
        }
        return New-WdsConnectionInfo -success $true -failReason "" -guid ([System.Guid]::NewGuid().Guid)
    } catch {
        if ($Error[0].FullyQualifiedErrorId.Split(",")[0] -eq "0xC1050100") {
            # The Pending Devices policy is not set up. Immediately return true
            return New-WdsConnectionInfo -success $true -failReason "" -guid ([System.Guid]::NewGuid().Guid)
        } else {
            throw $_
        }
    }
}

# Function to deploy a WIM image to the target drive using native WDS cmdlets
function Deploy-WimImage {
    param(
        [string]$shareGuid,
        [string]$ImageName,
        [string]$ImageGroup
    )
    if ($shareGuid -eq "") {
        throw "The Share GUID cannot be empty."
    }
    try {
        $conv = [Guid]$shareGuid
    } catch {
        throw "Invalid format for GUID."
    }
    # Several deployments may run at the same time, so each one gets its own progress bar
    $progress = @{
        Id = ([Math]::Abs($shareGuid.GetHashCode()) % 100000) + 1
        Activity = "WDS Deployment Preparation Work ($shareGuid)"
    }
    # Hold a read lock for the whole deployment so that /api/clearfiles cannot remove files that are in use.
    # Many deployments can hold it at the same time
    $deploymentLock.EnterReadLock()
    try {
        Write-Progress @progress -Status "Please wait..." -PercentComplete 0
        Write-LogMessage -message "Preparing the deployment of a WIM file..."
        try {
            Write-Progress @progress -Status "Preparing NetInstall dir..." -PercentComplete 15
            Write-LogMessage -message "Preparing temporary NetInstall directory..."
            # Only one request at a time may set up the shared folder and the SMB share
            [System.Threading.Monitor]::Enter($shareSetupLock)
            try {
                if (-not (Test-Path -Path "$tmpImageFolderPath")) {
                    New-Item -Path "$tmpImageFolderPath" -ItemType Directory | Out-Null
                }
                if ((Get-SmbShare -Name "$shareName" -ErrorAction SilentlyContinue) -eq $null) {
                    Remove-Item -Path "$tmpImageFolderPath\*.wim" -Recurse -Force -Verbose -ErrorAction SilentlyContinue
                    Write-Progress @progress -Status "Creating SMB network share..." -PercentComplete 30
                    Write-LogMessage -message "Setting network share..."
                    # Create the SMB share if it doesn't exist
                    if (((Get-SmbShare -Name "$shareName" -ErrorAction Ignore) | Select-Object -ExpandProperty Name).Count -le 0) {
                        New-SmbShare -Path "$tmpImageFolderPath" -Name "$shareName" -ReadAccess 'EVERYONE' | Out-Null
                    }
                }
            } finally {
                [System.Threading.Monitor]::Exit($shareSetupLock)
            }
            New-Item -Path "$tmpImageFolderPath\$shareGuid" -ItemType Directory -ErrorAction Stop | Out-Null
            Write-LogMessage -message "Beginning image export..."
            Write-Progress @progress -Status "Getting complete information about specified image..." -PercentComplete 45
            $installImage = (Get-WdsInstallImage -ImageGroup "$ImageGroup" -FileName "$ImageName")
            if ($installImage -eq $null) {
                throw "Image information could not be found"
            }
            Write-Progress @progress -Status "Exporting image to share..." -PercentComplete 60
            $wdsUtilProc = Start-Process "wdsutil" -ArgumentList " /verbose /progress /export-image /image:`"$($installImage.Name)`" /server:$($env:COMPUTERNAME) /imagetype:Install /imagegroup:`"$ImageGroup`" /filename:`"$ImageName`" /destinationimage /filepath:`"$tmpImageFolderPath\$shareGuid\install.wim`" /name:`"$($installImage.Name)`" /overwrite:yes" -NoNewWindow -Wait -PassThru
            if ($wdsUtilProc.ExitCode -ne 0) {
                throw "WDSUtil Exited with Code $($wdsUtilProc.ExitCode)"
            }
            if (Test-Path -Path "$wdsShareLocation\Images\$($ImageGroup)\$([IO.Path]::GetFileNameWithoutExtension("$ImageName"))\Unattend\ImageUnattend.xml" -PathType Leaf) {
                Write-Progress @progress -Status "Copying answer file..." -PercentComplete 80
                try {
                    Copy-Item -Path "$wdsShareLocation\Images\$($ImageGroup)\$([IO.Path]::GetFileNameWithoutExtension("$ImageName"))\Unattend\ImageUnattend.xml" -Destination "$tmpImageFolderPath\$shareGuid\unattend.xml"
                } catch {
                    Write-LogMessage "Could not copy unattended answer file. The target installation will not be unattended"
                }
            }
            Write-Progress @progress -Status "Finishing up..." -PercentComplete 90
            $authInfo = New-WdsShareAuthenticationInfo -srv "$env:COMPUTERNAME" -usr "$env:USERNAME" -mnt "\\$env:COMPUTERNAME\$shareName"
            Write-Progress @progress -Completed
            return $authInfo
        } catch {
            Write-Progress @progress -Completed
            throw $_
        }
    } finally {
        $deploymentLock.ExitReadLock()
    }
}

function Remove-SharedFolderByGuid {
    param (
        [Parameter(Mandatory)] [string]$guid
    )
    if ($guid -eq "") {
        return $false
    }
    try {
        $conv = [Guid]$guid
    } catch {
        return $false
    }
    Remove-Item -Path "$tmpImageFolderPath\$guid" -Recurse -Force -Verbose -ErrorAction SilentlyContinue
    return $true
}

function Clear-Files {
    $smbShare = Get-SmbShare -Name "$shareName" -ErrorAction SilentlyContinue
    $smbShare | Remove-SmbShare -Force -ErrorAction SilentlyContinue
    Remove-Item -Path "$tmpImageFolderPath" -Recurse -Force -Verbose -ErrorAction SilentlyContinue
}

$shutdownRequested = $false
# Set by /api/exit (which runs in a pool runspace) to tell the main loop to stop
$shutdownEvent = New-Object System.Threading.ManualResetEvent $false

# Synchronization shared by all request runspaces:
#  - deploymentLock: deployments take it for reading (many at once), /api/clearfiles takes it for writing
#  - shareSetupLock: serializes creation of the temporary folder and the SMB share
$deploymentLock = New-Object System.Threading.ReaderWriterLockSlim
$shareSetupLock = New-Object System.Object

# Handles a single request. It runs in a runspace from the pool, so many requests can be processed at the same time
$requestHandler = {
    param($context)

    try {
        $request = $context.Request
        $response = $context.Response

        $response.Headers.Add("Access-Control-Allow-Origin", "*")
        $response.Headers.Add("Access-Control-Allow-Methods", "GET, POST, OPTIONS")
        $response.Headers.Add("Access-Control-Allow-Headers", "Content-Type, Authorization")

        $sendJson = {
            param($data, $status = 200)
            $response.StatusCode = $status
            $response.ContentType = "application/json"
            $json = $data | ConvertTo-Json -Depth 4
            $buffer = [System.Text.Encoding]::UTF8.GetBytes($json)
            $response.ContentLength64 = $buffer.Length
            $response.OutputStream.Write($buffer, 0, $buffer.Length)
            $response.OutputStream.Close()
        }

        Write-LogMessage -message "Requested API path: $($request.Url.AbsolutePath)"
        Write-LogMessage -message "API method: $($request.HttpMethod)"

        switch -Wildcard ($request.Url.AbsolutePath) {
            "/api/wdshome" {
                $teamingStatus = ""
                $nicStatus = ""
                $netAdapter = Get-NetIPConfiguration
                if (($netAdapter -ne $null) -and (($netAdapter | Select-Object -ExpandProperty InterfaceAlias).Count -gt 0)) {
                    $nicStatus += "$(($netAdapter | Select-Object -ExpandProperty InterfaceAlias).Count) network adapters were detected:`n<ul>`n"
                    foreach ($nic in $netAdapter) {
                        $nicStatus += @"
                        <li>$($nic.InterfaceAlias -join "; "): $($nic.InterfaceDescription -join "; "):
                            <ul>
                                <li><abbr title="Internet Protocol, version 4">IPv4</abbr> Address: $($nic.IPv4Address.IPAddress -join "; "). Default Gateway: $($nic.IPv4DefaultGateway.NextHop -join "; ")</li>
                                <li><abbr title="Media Access Control">MAC</abbr> Address: $($nic.NetAdapter.LinkLayerAddress -join "; ")</li>
                                <li><abbr title="Internet Protocol, version 6">IPv6</abbr> Link-Local: $($nic.IPv6LinkLocalAddress.IPAddress -join "; "). Default Gateway: $($nic.IPv6DefaultGateway.NextHop -join "; ")</li>
                                <li><abbr title="Domain Name System">DNS</abbr> Servers:
                                    <ul>
                                        $($nic.DNSServer | Where-Object { $_.ServerAddresses.Count -gt 0 } | Foreach-Object {
                                            "<li>$($_.InterfaceAlias -join "; "): $($_.ServerAddresses -join "; ")</li>"
                                        })
                                    </ul>
                                </li>
                                <li>Adapter Speed: $($nic.NetAdapter.LinkSpeed -join "; ")</li>
                            </ul>
                        </li>
"@
                    }
                    $nicStatus += "</ul>"
                } else {
                    $nicStatus += "No network adapters were detected."
                }
                $lbfoTeams = Get-NetLbfoTeam
                if (($lbfoTeams -ne $null) -and (($lbfoTeams | Select-Object -ExpandProperty Name).Count -gt 0)) {
                    $teamingStatus += "$(($lbfoTeams | Select-Object -ExpandProperty Name).Count) NIC teams were set up:`n<ul>`n"
                    foreach ($lbfoTeam in $lbfoTeams) {
                        $teamingStatus += @"
                        <li>$($lbfoTeam.Name)
                            <ul>
                                <li>Members: $($lbfoTeam.Members -join ", ")</li>
                                <li>Teaming Mode: $($lbfoTeam.TeamingMode)</li>
                                <li>Load Balancing Algorithm: $($lbfoTeam.LoadBalancingAlgorithm)</li>
                                <li>Status: $($lbfoTeam.Status)</li>
                            </ul>
                        </li>
"@
                    }
                    $teamingStatus += "</ul>"
                } else {
                    $teamingStatus += "No NIC teams were set up."
                }
                $wsm_html = @"
                <!DOCTYPE html>
                <html>
                    <head>
                        <title>Server Control Panel</title>
                        <meta charset="utf8">
                        <style>
                            * {
                                margin: 0;
                            }
                            body {
                                font-size: 1em;
                                font-family: "Trebuchet MS", "Arial", "Helvetica", sans-serif;
                                display: grid;
                                grid-template-areas:
                                    "header"
                                    "osinfo"
                                    "actions";
                                grid-template-rows: 96px auto 72px;
                                height: 100vh;
                            }
                            button {
                                font-size: 1.125em;
                                font-family: "Trebuchet MS", "Arial", "Helvetica", sans-serif;
                            }
                            button:disabled {
                                background-color: darkgray;
                                color: white;
                            }
                            .important_tab {
                                font-weight: bold;
                            }
                            .important_important_tab {
                                font-weight: bold;
                                text-decoration: underline;
                            }
                            .super_duper_important_tab {
                                font-weight: bold;
                                text-decoration: underline;
                                background-color: gold;
                                color: black;
                            }
                            .header {
                                grid-area: header;
                                padding: 8px;
                                background-color: black;
                                color: white;
                            }
                            .osinfo {
                                grid-area: osinfo;
                                overflow-y: auto;
                                padding: 4px;
                                background-color: #333;
                                color: white;
                            }
                            .actions {
                                grid-area: actions;
                                padding: 8px;
                                background-color: black;
                                color: white;
                            }
                            abbr {
                                cursor: help;
                            }
                            a {
                                text-decoration: none;
                                color: white;
                                transition: 0.25s ease-in-out;
                            }
                            a:hover {
                                text-decoration: underline;
                                color: lightblue;
                            }
                        </style>
                    </head>
                    <body>
                        <div class="header">
                            <h1>Windows Deployment Services Helper Server Control Panel</h1>
                            <p>WDSH Server component version: $version; included with DISMTools $($version).</p>
                        </div>
                        <div class="osinfo">
                            <fieldset>
                                <legend>Information about the REST API Server</legend>
                                <table border="0" cellspacing="2" cellpadding="4">
                                    <tr>
                                        <td class="important_tab">API Host:</td>
                                        <td>$webHost (use $(($netAdapter | Where-Object { $_.NetIPv4Interface.Dhcp -eq 'Disabled' }).IPv4Address.IPAddress -join ", or ") when connecting to it from other clients). <a onclick="displayChooserMessage()" href="#">Which do I choose if I see multiple addresses?</a></td>
                                    </tr>
                                    <tr>
                                        <td class="important_tab">Port to listen to:</td>
                                        <td>$port</td>
                                    </tr>
                                    <tr>
                                        <td class="important_tab">User that started the server:</td>
                                        <td>$env:USERNAME</td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" class="super_duper_important_tab">IMPORTANT! You will need to provide the aforementioned information when connecting from clients</td>
                                    </tr>
                                    <tr>
                                        <td class="important_tab">Temporary folder for network shares:</td>
                                        <td>$tmpImageFolderPath</td>
                                    </tr>
                                    <tr>
                                        <td class="important_tab">Share Name:</td>
                                        <td>$shareName</td>
                                    </tr>
                                </table>
                            </fieldset>
                            <fieldset>
                                <legend>Information about the Operating Environment</legend>

                                <table border="0" cellspacing="2" cellpadding="4">
                                    <tr>
                                        <td colspan="2" class="important_important_tab">System Hardware</td>
                                    </tr>
                                    <tr>
                                        <td class="important_tab">System:</td>
                                        <td>$($compInfo.CsManufacturer) $($compInfo.CsModel)</td>
                                    </tr>
                                    <tr>
                                        <td class="important_tab">Processor:</td>
                                        <td>$($compInfo.CsProcessors[0].Name)</td>
                                    </tr>
                                    <tr>
                                        <td class="important_tab">Memory:</td>
                                        <td>$(((Get-CimInstance Win32_PhysicalMemory) | Measure-Object -Property Capacity -Sum).Sum/1MB) MB</td>
                                    </tr>
                                    <tr>
                                        <td class="important_tab">NTFS Volumes:</td>
                                        <td>
                                            <ul>
                                            $(Get-Volume | Where-Object { $_.DriveType -eq "Fixed" -and $_.FileSystemType -eq "NTFS" -and $_.DriveLetter -ne $null } | Foreach-Object {
                                                "<li>Drive $($_.DriveLetter) (`"$($_.FileSystemLabel)`"). Size: $([Math]::Round($_.Size / 1073741824, 2)) GB (percentage remaining: $([Math]::Round(($_.SizeRemaining / $_.Size) * 100, 2))%)</li>"
                                            })
                                            </ul>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="important_tab">Current Network Adapters (NICs):</td>
                                        <td>$nicStatus</td>
                                    </tr>
                                    <tr>
                                        <td class="important_tab">NIC Teaming:</td>
                                        <td>$teamingStatus</td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" class="important_important_tab">System Software</td>
                                    </tr>
                                    <tr>
                                        <td class="important_tab">Operating system:</td>
                                        <td>$($compInfo.OsName) (NT Version: $($compInfo.OsVersion). Extended Build String: $($compInfo.WindowsBuildLabEx))</td>
                                    </tr>
                                    <tr>
                                        <td class="important_tab">Build Type:</td>
                                        <td>$($compInfo.OsBuildType)</td>
                                    </tr>
                                    <tr>
                                        <td class="important_tab">Installed HotFixes:</td>
                                        <td>
                                            <ul>
                                                $($compInfo.OsHotFixes | ForEach-Object {
                                                    "<li>$($_.HotFixID): $($_.Description). Installed on: $($_.InstalledOn)</li>"
                                                })
                                            </ul>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="important_tab">OS Suites:</td>
                                        <td>$($compInfo.OsSuites -join ", ")</td>
                                    </tr>
                                    <tr>
                                        <td class="important_tab">Logon Server:</td>
                                        <td>$($compInfo.LogonServer)</td>
                                    </tr>
                                    <tr>
                                        <td class="important_tab">Available Environment Variables:</td>
                                        <td style="word-wrap: break-word; word-break: break-all; white-space: normal">
                                            <ul>
                                                $(Get-ChildItem "ENV:" | ForEach-Object {
                                                    "<li><b>$($_.Name)</b>: $($_.Value)</li>"
                                                })
                                            </ul>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="important_tab">Service Pack Version:</td>
                                        <td>$($compInfo.OsServicePackMajorVersion).$($compInfo.OsServicePackMinorVersion)</td>
                                    </tr>
                                    <tr>
                                        <td class="important_tab">Server Level:</td>
                                        <td>$($compInfo.OsServerLevel)</td>
                                    </tr>
                                    <tr>
                                        <td class="important_tab">Architecture:</td>
                                        <td>$($compInfo.OsArchitecture)</td>
                                    </tr>
                                </table>
                            </fieldset>
                        </div>
                        <div class="actions">
                            Actions:
                            <button onclick="invokeCleanup()">Clear Temporary Files</button>
                            <button onclick="invokeExit()">Stop the Server</button>
                            <button onclick="invokeLogViewer()">View Server Logs</button>
                            <button onclick="window.location.reload();">Refresh Page</button>
                            Other actions exposed by the API can only be called by clients.
                            <p align="right"><i>&copy; 2025-2027. <a href="https://github.com/CodingWonders" target="_blank">CodingWonders Software</a></i></p>
                        </div>

                        <script>
                            function invokeCleanup() {
                                fetch('/api/clearfiles', { method: "GET" });
                            }

                            function invokeExit() {
                                fetch('/api/exit', { method: "GET" });
                                alert("The server has stopped. Close this tab now.");
                                let buttons = document.getElementsByTagName("button");
                                for (let i = 0; i < buttons.length; i++) {
                                    buttons[i].disabled = true;
                                }
                            }

                            function invokeLogViewer() {
                                fetch('/api/viewlogs', { method: "GET" });
                            }

                            function displayChooserMessage() {
                                alert("Note the IP address that the client displays when booting to a boot image. Typically, these aren't affected by any DHCP scopes.");
                            }
                        </script>
                    </body>
                </html>
"@
                $buffer = [System.Text.Encoding]::UTF8.GetBytes($wsm_html)
                $response.ContentType = "text/html"
                $response.ContentLength64 = $buffer.Length
                $response.OutputStream.Write($buffer, 0, $buffer.Length)
                $response.OutputStream.Close()
            }
            "/api/installimages" {
                if ($request.HttpMethod -eq "GET") {
                    try {
                        $images = Get-WdsInstallImages
                        $sendJson.Invoke(@{ success = $true; images = $images })
                    } catch {
                        Write-LogMessage -message "Exception caught: $_"
                        $sendJson.Invoke(@{ success = $false; error = $_.Exception.Message }, 500)
                    }
                } else {
                    $sendJson.Invoke(@{ error = "Method not allowed" }, 405)
                }
            }
            "/api/connect" {
                if ($request.HttpMethod -eq "POST") {
                    try {
                        $reader = New-Object IO.StreamReader $request.InputStream
                        $body = $reader.ReadToEnd() | ConvertFrom-Json
                        $deviceId = $body.deviceId

                        $result = Start-ServerConnection -deviceId $deviceId
                        if ($result -ne $null) {
                            $sendJson.Invoke(@{ success = $result.successful; output = $result })
                        }
                    } catch {
                        Write-LogMessage -message "Exception caught: $_"
                        $sendJson.Invoke(@{ success = $false; error = $_.Exception.Message }, 500)
                    }
                } else {
                    $sendJson.Invoke(@{ error = "Method not allowed" }, 405)
                }
            }
            "/api/deploy" {
                if ($request.HttpMethod -eq "POST") {
                    try {
                        $reader = New-Object IO.StreamReader $request.InputStream
                        $body = $reader.ReadToEnd() | ConvertFrom-Json
                        $guid = $body.shareGuid
                        $imageName = $body.image_name
                        $imageGroup = if ($body.image_group) { $body.image_group } else { "ImageGroup1" }

                        $output = Deploy-WimImage -shareGuid $guid -ImageName $imageName -ImageGroup $imageGroup
                        $sendJson.Invoke(@{ success = $true; output = $output })
                    } catch {
                        Write-LogMessage -message "Exception caught: $_"
                        $sendJson.Invoke(@{ success = $false; error = $_.Exception.Message }, 500)
                    }
                } else {
                    $sendJson.Invoke(@{ error = "Method not allowed" }, 405)
                }
            }
            "/api/clearfiles" {
                if ($request.HttpMethod -eq "GET") {
                    # Deployments hold read locks on the temporary files. Don't wait for them to finish
                    if (-not $deploymentLock.TryEnterWriteLock(0)) {
                        Write-LogMessage -message "Cannot clear files: deployments are in progress"
                        $sendJson.Invoke(@{ success = $false; error = "Deployments are in progress. Try again when they have finished." }, 409)
                        break
                    }
                    try {
                        $output = Clear-Files
                        $sendJson.Invoke(@{ success = $true; output = $output })
                    } catch {
                        Write-LogMessage -message "Exception caught: $_"
                        $sendJson.Invoke(@{ success = $false; error = $_.Exception.Message }, 500)
                    } finally {
                        $deploymentLock.ExitWriteLock()
                    }
                } else {
                    $sendJson.Invoke(@{ error = "Method not allowed" }, 405)
                }
            }
            "/api/clearbyguid" {
                if ($request.HttpMethod -eq "POST") {
                    try {
                        $reader = New-Object IO.StreamReader $request.InputStream
                        $body = $reader.ReadToEnd() | ConvertFrom-Json
                        $guid = $body.shareGuid

                        $output = Remove-SharedFolderByGuid -guid $guid
                        $sendJson.Invoke(@{ success = $true })
                    } catch {
                        Write-LogMessage -message "Exception caught: $_"
                        $sendJson.Invoke(@{ success = $false; error = $_.Exception.Message }, 500)
                    }
                } else {
                    $sendJson.Invoke(@{ error = "Method not allowed" }, 405)
                }
            }
            "/api/viewlogs" {
                Start-Process "notepad.exe" -ArgumentList "`"$tempDir\DT_WDSHS_Log.log`""
                $sendJson.Invoke(@{ success = $true })
            }
            "/api/exit" {
                $sendJson.Invoke(@{ success = $true })
                # Requests run in separate runspaces, so signal the main loop instead of throwing
                $shutdownEvent.Set() | Out-Null
            }
            default {
                $sendJson.Invoke(@{ error = "Not found" }, 404)
            }
        }
    } catch {
        Write-LogMessage -message "Unhandled exception while processing request: $_"
        try { $sendJson.Invoke(@{ success = $false; error = $_.Exception.Message }, 500) } catch { }
    } finally {
        # Make sure the client is never left waiting, whatever path the request took
        try { $response.Close() } catch { }
    }
}

# Everything a request handler needs, made available to every runspace in the pool
$sessionState = [System.Management.Automation.Runspaces.InitialSessionState]::CreateDefault()
foreach ($functionName in @("Write-LogMessage", "Get-WdsInstallImages", "New-WdsConnectionInfo", "New-WdsShareAuthenticationInfo", "Start-ServerConnection", "Deploy-WimImage", "Remove-SharedFolderByGuid", "Clear-Files")) {
    $sessionState.Commands.Add([System.Management.Automation.Runspaces.SessionStateFunctionEntry]::new($functionName, (Get-Command $functionName).Definition))
}
foreach ($variableName in @("version", "webHost", "port", "tmpImageFolderPath", "shareName", "wdsShareLocation", "tempDir", "compInfo", "deploymentLock", "shareSetupLock", "shutdownEvent")) {
    $sessionState.Variables.Add([System.Management.Automation.Runspaces.SessionStateVariableEntry]::new($variableName, (Get-Variable -Name $variableName -ValueOnly), $null))
}

$runspacePool = [System.Management.Automation.Runspaces.RunspaceFactory]::CreateRunspacePool(1, $maxConcurrentRequests, $sessionState, $Host)
$runspacePool.Open()
Write-LogMessage -message "Request handler pool ready (up to $maxConcurrentRequests concurrent requests)"

$activeRequests = [System.Collections.Generic.List[object]]::new()

function Complete-FinishedRequests {
    foreach ($activeRequest in @($activeRequests)) {
        if ($activeRequest.Handle.IsCompleted) {
            try {
                $activeRequest.PowerShell.EndInvoke($activeRequest.Handle) | Out-Null
            } catch {
                Write-LogMessage -message "Request $($activeRequest.Path) failed: $_"
            }
            $activeRequest.PowerShell.Dispose()
            $activeRequests.Remove($activeRequest) | Out-Null
        }
    }
}

Start-Process "http://localhost:$port/api/wdshome"

$pendingContext = $null
try {
    Write-LogMessage -message "Ready to listen..."
    while (-not $shutdownRequested) {
        if ($host.UI.RawUI.KeyAvailable -and (3 -eq [int]$host.UI.RawUI.ReadKey("AllowCtrlC,IncludeKeyUp,NoEcho").Character)) {
            Write-LogMessage -message "CTRL + C key pressed"
            $shutdownRequested = $true
            break
        }
        if ($shutdownEvent.WaitOne(0)) {
            Write-LogMessage -message "Shutdown requested through the API"
            $shutdownRequested = $true
            break
        }

        # Wait for a request without blocking, so that CTRL + C and shutdown requests are noticed in time
        if ($pendingContext -eq $null) {
            $pendingContext = $listener.BeginGetContext($null, $null)
        }
        $signaled = [System.Threading.WaitHandle]::WaitAny([System.Threading.WaitHandle[]]@($pendingContext.AsyncWaitHandle, $shutdownEvent), 250)
        if ($signaled -eq 0) {
            $context = $listener.EndGetContext($pendingContext)
            $pendingContext = $null

            # Hand the request over to the pool and immediately go back to listening
            $requestPS = [PowerShell]::Create()
            $requestPS.RunspacePool = $runspacePool
            $requestPS.AddScript($requestHandler.ToString()).AddArgument($context) | Out-Null
            $activeRequests.Add([PSCustomObject]@{
                PowerShell = $requestPS
                Handle = $requestPS.BeginInvoke()
                Path = $context.Request.Url.AbsolutePath
            })
        }

        Complete-FinishedRequests
    }
} catch {
    Write-LogMessage -message "Listener loop stopped: $_"
} finally {
    Write-LogMessage -message "Shutting down..."
    $listener.Stop()
    # Give requests that are still running a moment to finish answering, then stop the rest
    Start-Sleep -Milliseconds 500
    Complete-FinishedRequests
    if ($activeRequests.Count -gt 0) {
        Write-LogMessage -message "Stopping $($activeRequests.Count) request(s) still in progress..."
        foreach ($activeRequest in @($activeRequests)) {
            try { $activeRequest.PowerShell.Stop() } catch { }
            $activeRequest.PowerShell.Dispose()
        }
        $activeRequests.Clear()
    }
    $runspacePool.Close()
    $runspacePool.Dispose()
    Clear-Files | Out-Null
    if ($fwRule -ne $null) {
        Get-NetFirewallRule -Name $($fwRule.Name) | Remove-NetFirewallRule
    }
}

# Clean up
Write-LogMessage -message "Stopping listener..."
$listener.Stop()

Write-LogMessage -message "Shutdown complete."
Stop-Transcript
