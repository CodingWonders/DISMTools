# Functions of the SDS helper that talk to the features of the SDS server: image filters, drivers, computer settings, client
# unattend files, answer files and multicast. sdshelper.ps1 loads this file; nothing runs by loading it.

$global:sdsLogFailures = 0
$global:sdsComputerName = $null
$global:sdsLoggedProgress = @{}

$unattendNamespace = "urn:schemas-microsoft-com:unattend"

# ---------------------------------------------------------------------------------------------------------------------
# Waiting and choices
# ---------------------------------------------------------------------------------------------------------------------

function Wait-SdsKey {
    <#
        .SYNOPSIS
            Counts down, and returns $true when a key is pressed before the time is up
    #>
    param (
        [Parameter(Mandatory, Position = 0)] [string] $Message,
        [Parameter(Mandatory, Position = 1)] [int] $Seconds
    )

    # A key that was pressed earlier does not count
    while ([Console]::KeyAvailable) { [Console]::ReadKey($true) | Out-Null }
    $pressed = $false
    for ($left = $Seconds; ($left -gt 0) -and (-not $pressed); $left--) {
        Write-Host "`r$Message ($left) " -NoNewline
        for ($i = 0; ($i -lt 10) -and (-not $pressed); $i++) {
            Start-Sleep -Milliseconds 100
            if ([Console]::KeyAvailable) {
                [Console]::ReadKey($true) | Out-Null
                $pressed = $true
            }
        }
    }
    Write-Host ""
    return $pressed
}

function ConvertTo-SdsSelection {
    <#
        .SYNOPSIS
            Reads a selection such as "1,3-5" and returns the numbers in it, or $null when it is not valid
    #>
    param (
        [Parameter(Mandatory, Position = 0)] [AllowEmptyString()] [string] $Text,
        [Parameter(Mandatory, Position = 1)] [int] $Maximum
    )

    $numbers = @()
    foreach ($part in ($Text -split "[,;\s]+" | Where-Object { $_ -ne "" })) {
        if ($part -notmatch '^(\d{1,5})(?:-(\d{1,5}))?$') { return $null }
        $first = [int]$Matches[1]
        $last = $first
        if ($Matches[2]) { $last = [int]$Matches[2] }
        if (($first -lt 1) -or ($last -gt $Maximum) -or ($first -gt $last)) { return $null }
        $numbers += $first..$last
    }
    if ($numbers.Count -eq 0) { return $null }
    return @($numbers | Sort-Object -Unique)
}

# ---------------------------------------------------------------------------------------------------------------------
# Server and hardware
# ---------------------------------------------------------------------------------------------------------------------

function Get-SdsBootServer {
    <#
        .SYNOPSIS
            Gets the IP address of the server this computer started from, or $null
        .NOTES
            boot.ipxe hands a copy of itself to wimboot, which puts it in System32. SharpPXE has filled in its own address in it.
    #>
    param (
        [string] $ScriptFile = "$env:SYSTEMROOT\system32\sds.ipxe"
    )

    if (-not (Test-Path -Path "$ScriptFile" -PathType Leaf)) { return $null }
    $line = Get-Content -Path "$ScriptFile" | Where-Object { $_ -match '^\s*set\s+base\s+https?://(\[[0-9a-fA-F:.]+\]|[0-9.]+)(?::\d+)?/?\s*$' } | Select-Object -First 1
    if (($null -eq $line) -or ($line -notmatch '://(\[[0-9a-fA-F:.]+\]|[0-9.]+)')) { return $null }
    $address = $Matches[1].Trim("[", "]")
    if ((Test-IPAddressSyntax -ipAddr $address) -eq [IPAddress]::Unknown) { return $null }
    return $address
}

function Get-SdsHardware {
    <#
        .SYNOPSIS
            Gets the SMBIOS values that the filters of images and driver groups are compared with
    #>
    $system = Get-CimInstance Win32_ComputerSystem
    $bios = Get-CimInstance Win32_BIOS
    $enclosure = Get-CimInstance Win32_SystemEnclosure | Select-Object -First 1

    # The names WDS and SDS Manager use in filters, by SMBIOS chassis type
    $chassisNames = @{
        1 = "Other"; 2 = "Unknown Chassis"; 3 = "Desktop"; 4 = "Low Profile Desktop"; 5 = "Pizza Box"; 6 = "Mini Tower"
        7 = "Tower"; 8 = "Portable"; 9 = "Laptop"; 10 = "Notebook"; 11 = "Handheld"; 12 = "Docking Station"
        13 = "All-in-One"; 14 = "Sub-Notebook"; 15 = "Space Saving"; 16 = "Lunch Box"; 17 = "Main System Chassis"
        18 = "Expansion Chassis"; 19 = "Sub Chassis"; 20 = "Bus Expansion Chassis"; 21 = "Peripheral Chassis"
        22 = "Storage Chassis"; 23 = "Rack Mount Chassis"; 24 = "Sealed Case Computer"; 25 = "Multi System Chassis"
        26 = "Compact PCI"; 27 = "Advanced TCA"; 28 = "Blade"; 29 = "Blade Enclosure"; 30 = "Tablet"; 31 = "Convertible"
        32 = "Detachable"; 33 = "IoT Gateway"; 34 = "Embedded PC"; 35 = "Mini PC"; 36 = "Stick PC"
    }
    $chassis = $null
    if (($null -ne $enclosure) -and ($null -ne $enclosure.ChassisTypes) -and ($enclosure.ChassisTypes.Count -gt 0)) {
        # The highest bit says that the chassis has a lock
        $chassis = $chassisNames[[int]$enclosure.ChassisTypes[0] -band 0x7F]
    }

    return @{
        manufacturer = "$($system.Manufacturer)".Trim()
        model = "$($system.Model)".Trim()
        chassisType = $chassis
        biosVendor = "$($bios.Manufacturer)".Trim()
        biosVersion = "$($bios.SMBIOSBIOSVersion)".Trim()
        uuid = (Get-CimInstance Win32_ComputerSystemProduct).UUID
    }
}

function ConvertTo-SdsQuery {
    <#
        .SYNOPSIS
            Makes the query string of an address. Empty values are left out
    #>
    param (
        [Parameter(Mandatory, Position = 0)] [hashtable] $Values
    )

    $pairs = @($Values.Keys | Sort-Object | Where-Object { "$($Values[$_])" -ne "" } | ForEach-Object { "$_=$([Uri]::EscapeDataString("$($Values[$_])"))" })
    if ($pairs.Count -eq 0) { return "" }
    return "?" + ($pairs -join "&")
}

function Get-SdsHttpStatus {
    <#
        .SYNOPSIS
            Gets the HTTP status code of a failed request, or 0 when the server did not answer
    #>
    param (
        [Parameter(Mandatory, Position = 0)] [System.Management.Automation.ErrorRecord] $ErrorRecord
    )

    if ($null -eq $ErrorRecord.Exception.Response) { return 0 }
    return [int]$ErrorRecord.Exception.Response.StatusCode
}

function Get-SdsErrorMessage {
    <#
        .SYNOPSIS
            Gets why a request failed. The server explains it in its answer, which says more than the HTTP status
    #>
    param (
        [Parameter(Mandatory, Position = 0)] [System.Management.Automation.ErrorRecord] $ErrorRecord
    )

    $answer = $null
    if ($null -ne $ErrorRecord.ErrorDetails) { $answer = $ErrorRecord.ErrorDetails.Message }
    try {
        if ([string]::IsNullOrWhiteSpace($answer) -and ($null -ne $ErrorRecord.Exception.Response)) {
            # Windows PowerShell leaves it in the response, and may have read it already
            $stream = $ErrorRecord.Exception.Response.GetResponseStream()
            if ($stream.CanSeek) { $stream.Position = 0 }
            $reader = New-Object System.IO.StreamReader $stream, ([System.Text.Encoding]::UTF8)
            $answer = $reader.ReadToEnd()
        }
        if (-not [string]::IsNullOrWhiteSpace($answer)) {
            $answer = $answer | ConvertFrom-Json
            foreach ($text in @($answer.detail, $answer.title)) {
                if (-not [string]::IsNullOrWhiteSpace($text)) { return $text }
            }
        }
    } catch {
        # Not an answer of the server: the message of the error is used
    }
    return $ErrorRecord.Exception.Message
}

# ---------------------------------------------------------------------------------------------------------------------
# Client logs
# ---------------------------------------------------------------------------------------------------------------------

function Send-SdsLog {
    <#
        .SYNOPSIS
            Sends a client log entry to the SDS server (WDS client logging). Failures are ignored.
    #>
    param (
        [Parameter(Mandatory)] [ValidateSet("Errors", "Warnings", "Info")] [string] $Level,
        [Parameter(Mandatory)] [string] $Phase,
        [Parameter(Mandatory)] [string] $Message
    )

    # A server that is gone must not slow the deployment down with a wait for each entry
    if ($global:sdsLogFailures -ge 3) { return }
    try {
        $imageName = $null
        if ($null -ne $global:sdsDeployment) { $imageName = $global:sdsDeployment.imageName }
        Invoke-SdsApi POST "/api/client/logs" @{ level = $Level; phase = $Phase; message = $Message; macAddress = $global:sdsClientMac; computerName = $global:sdsComputerName; imageName = $imageName } -Anonymous -TimeoutSec 5 | Out-Null
        $global:sdsLogFailures = 0
    } catch {
        # Logging must never stop a deployment.
        $global:sdsLogFailures++
    }
}

function Send-SdsProgress {
    <#
        .SYNOPSIS
            Logs the progress of a long step, once for every 25 percent
    #>
    param (
        [Parameter(Mandatory, Position = 0)] [string] $Phase,
        [Parameter(Mandatory, Position = 1)] [double] $Percent
    )

    $step = [int][Math]::Floor($Percent / 25) * 25
    if (($step -le 0) -or ($step -ge 100)) { return }
    if ($global:sdsLoggedProgress[$Phase] -ge $step) { return }
    $global:sdsLoggedProgress[$Phase] = $step
    Send-SdsLog -Level Info -Phase $Phase -Message "$step% done"
}

# ---------------------------------------------------------------------------------------------------------------------
# Client unattend file
# ---------------------------------------------------------------------------------------------------------------------

function ConvertFrom-SdsClientUnattend {
    <#
        .SYNOPSIS
            Reads what a WDS client unattend file chooses: the account, the image and the disk
        .OUTPUTS
            $null when there is nothing to use in the file
    #>
    param (
        [Parameter(Position = 0)] [AllowNull()] [AllowEmptyString()] [string] $Content,
        [Parameter(Position = 1)] [string] $Architecture = "amd64"
    )

    if ([string]::IsNullOrWhiteSpace($Content)) { return $null }
    $document = New-Object System.Xml.XmlDocument
    $document.XmlResolver = $null
    $document.LoadXml($Content.TrimStart([char]0xFEFF))
    $names = New-Object System.Xml.XmlNamespaceManager $document.NameTable
    $names.AddNamespace("u", $unattendNamespace)

    $setups = @($document.SelectNodes("/u:unattend/u:settings[@pass='windowsPE']/u:component[@name='Microsoft-Windows-Setup']", $names))
    $setup = $setups | Where-Object { $_.GetAttribute("processorArchitecture") -eq $Architecture } | Select-Object -First 1
    if ($null -eq $setup) { return $null }

    $text = {
        param ($path)
        $node = $setup.SelectSingleNode($path, $names)
        if ($null -eq $node) { return $null }
        $value = $node.InnerText.Trim()
        if ($value -eq "") { return $null }
        return $value
    }
    $wds = "u:WindowsDeploymentServices"
    $result = [PSCustomObject]@{
        UserName = & $text "$wds/u:Login/u:Credentials/u:Username"
        Domain = & $text "$wds/u:Login/u:Credentials/u:Domain"
        Password = & $text "$wds/u:Login/u:Credentials/u:Password"
        ImageName = & $text "$wds/u:ImageSelection/u:InstallImage/u:ImageName"
        ImageGroup = & $text "$wds/u:ImageSelection/u:InstallImage/u:ImageGroup"
        FileName = & $text "$wds/u:ImageSelection/u:InstallImage/u:Filename"
        DiskId = & $text "$wds/u:ImageSelection/u:InstallTo/u:DiskID"
        PartitionId = & $text "$wds/u:ImageSelection/u:InstallTo/u:PartitionID"
        Disks = @($setup.SelectNodes("u:DiskConfiguration/u:Disk", $names))
    }

    # "Always" means that the file only fills in the answers, and that the user has to confirm them
    if ((& $text "$wds/u:Login/u:WillShowUI") -eq "Always") { $result.Password = $null }
    if ((& $text "$wds/u:ImageSelection/u:WillShowUI") -eq "Always") { $result.ImageName = $null; $result.FileName = $null; $result.DiskId = $null }
    if ((& $text "u:DiskConfiguration/u:WillShowUI") -eq "Always") { $result.Disks = @() }

    if (($null -eq $result.UserName) -and ($null -eq $result.ImageName) -and ($null -eq $result.FileName) -and ($result.Disks.Count -eq 0)) { return $null }
    return $result
}

function Get-SdsUnattendCredential {
    <#
        .SYNOPSIS
            Gets the account of a client unattend file, or $null when it does not have a complete one
    #>
    param (
        [Parameter(Position = 0)] [AllowNull()] [object] $Unattend
    )

    if (($null -eq $Unattend) -or ($null -eq $Unattend.UserName) -or ($null -eq $Unattend.Password)) { return $null }
    $user = $Unattend.UserName
    if (($null -ne $Unattend.Domain) -and ($user -notmatch '[\\@]')) { $user = "$($Unattend.Domain)\$user" }
    $password = New-Object System.Security.SecureString
    foreach ($character in $Unattend.Password.ToCharArray()) { $password.AppendChar($character) }
    return New-Object System.Management.Automation.PSCredential $user, $password
}

function Find-SdsImage {
    <#
        .SYNOPSIS
            Finds the image that a client unattend file or the settings of the computer choose
        .OUTPUTS
            @{ Image; Automatic }: the image to offer first, and whether it can be installed without asking
    #>
    param (
        [Parameter(Mandatory)] [AllowEmptyCollection()] [object[]] $Images,
        [AllowNull()] [object] $Unattend,
        [AllowNull()] [object] $Configuration
    )

    $image = $null
    $automatic = $false
    if (($null -ne $Unattend) -and (($null -ne $Unattend.FileName) -or ($null -ne $Unattend.ImageName))) {
        $found = @($Images | Where-Object {
            (($null -eq $Unattend.FileName) -or ($_.FileName -eq $Unattend.FileName)) -and
            (($null -eq $Unattend.ImageName) -or ($_.Name -eq $Unattend.ImageName)) -and
            (($null -eq $Unattend.ImageGroup) -or ($_.ImageGroup -eq $Unattend.ImageGroup))
        })
        # Several images with that name: the user has to say which one
        if ($found.Count -gt 0) { $image = $found[0] }
        $automatic = $found.Count -eq 1
    }
    # The image that SDS Manager has for this computer goes before the one of a file that can be for all of them
    if (($null -ne $Configuration) -and ($null -ne $Configuration.installImageId)) {
        $own = $Images | Where-Object { $_.Id -eq $Configuration.installImageId } | Select-Object -First 1
        if ($null -ne $own) { $image = $own }
    }
    return @{ Image = $image; Automatic = $automatic }
}

function New-SdsDiskScript {
    <#
        .SYNOPSIS
            Makes the DiskPart script for the disk configuration of a client unattend file
        .OUTPUTS
            @{ Script; WindowsLetter; SystemLetter; DiskId }. Throws when the file does not say everything that is needed
    #>
    param (
        [Parameter(Mandatory)] [object] $Unattend,
        [Parameter(Mandatory)] [bool] $Uefi,
        [string] $WindowsLetter = "C",
        [string] $SystemLetter = "W"
    )

    $value = {
        param ($element, $name)
        $child = $element[$name]
        if ($null -eq $child) { return "" }
        return $child.InnerText.Trim()
    }
    $number = {
        param ($text, $what)
        if ($text -notmatch '^\d{1,9}$') { throw "The client unattend file has no valid $what." }
        return [int]$text
    }

    if ($Unattend.Disks.Count -eq 0) { throw "The client unattend file has no disk configuration." }
    $diskId = & $number $Unattend.DiskId "disk (InstallTo, DiskID)"
    $partitionId = & $number $Unattend.PartitionId "partition (InstallTo, PartitionID)"

    $script = New-Object 'System.Collections.Generic.List[string]'
    $windowsReady = $false
    $systemReady = $false
    foreach ($disk in $Unattend.Disks) {
        $id = & $number (& $value $disk "DiskID") "disk number"
        $wipe = (& $value $disk "WillWipeDisk") -eq "true"
        $creates = @($disk.GetElementsByTagName("CreatePartition") | Sort-Object { [int](& $value $_ "Order") })
        $modifies = @($disk.GetElementsByTagName("ModifyPartition") | Sort-Object { [int](& $value $_ "Order") })

        $script.Add("sel dis $id")
        if ($wipe) {
            $script.Add("cle")
            $gpt = $Uefi -or (@($creates | Where-Object { @("EFI", "MSR") -contains (& $value $_ "Type") }).Count -gt 0)
            if ($gpt) { $script.Add("conv gpt") } else { $script.Add("conv mbr") }
        }

        # What the file says about a partition, once DiskPart has selected it
        $prepare = {
            param ($modify, $partition, $isEfi)
            $lines = @()
            $active = (-not $Uefi) -and ($null -ne $modify) -and ((& $value $modify "Active") -eq "true")
            $isWindows = ($id -eq $diskId) -and ($partition -eq $partitionId)
            $isSystem = ($id -eq $diskId) -and (-not $isWindows) -and ($isEfi -or $active)

            $format = ""
            $label = "System"
            $typeId = ""
            if ($null -ne $modify) {
                $format = (& $value $modify "Format").ToLowerInvariant()
                # Nothing that would end the text or the line
                $label = (& $value $modify "Label") -replace '["\r\n]', ''
                $typeId = & $value $modify "TypeID"
            }
            if ($isEfi) { $format = "fat32" }
            if ($format -ne "") {
                if (@("ntfs", "fat32", "refs") -notcontains $format) { throw "The client unattend file has an unknown file system: $format" }
                $lines += "for quick fs=$format label=`"$label`""
            }
            if ($isWindows) {
                if ($format -eq "") { throw "The client unattend file does not format the partition for Windows." }
                $lines += "ass letter $WindowsLetter"
            }
            if ($isSystem) { $lines += "ass letter $SystemLetter" }
            if ($active) { $lines += "act" }
            if ($typeId -ne "") {
                if ($typeId -notmatch '^(0x)?[0-9A-Fa-f]{2}$|^\{?[0-9A-Fa-f-]{36}\}?$') { throw "The client unattend file has an unknown partition type: $typeId" }
                $lines += "set id=$($typeId -replace '^0x|[{}]', '')"
            }
            return @{ Lines = $lines; IsWindows = $isWindows; IsSystem = $isSystem }
        }

        $steps = @()
        $done = @()
        $types = @{ "Primary" = "pri"; "EFI" = "efi"; "MSR" = "msr"; "Extended" = "ext"; "Logical" = "log" }
        for ($i = 0; $i -lt $creates.Count; $i++) {
            $type = & $value $creates[$i] "Type"
            if (-not $types.ContainsKey($type)) { throw "The client unattend file has a partition of an unknown type: $type" }
            $line = "cre par $($types[$type])"
            if ((& $value $creates[$i] "Extend") -ne "true") { $line += " size=$(& $number (& $value $creates[$i] "Size") "partition size")" }
            $script.Add($line)
            if (-not $wipe) { continue }

            # On a disk that was cleaned the file numbers the partitions in the order they are created. The real numbers can be
            # others, because Windows can add a reserved partition by itself. DiskPart has the new one selected, so it is
            # prepared right away and no number is needed.
            $partition = $i + 1
            $done += $partition
            if (($id -eq $diskId) -and ($partition -eq $partitionId) -and ($type -ne "Primary") -and ($type -ne "Logical")) {
                throw "The client unattend file installs Windows to a partition of the type $type."
            }
            $modify = $modifies | Where-Object { (& $value $_ "PartitionID") -eq "$partition" } | Select-Object -First 1
            if (($null -ne $modify) -or ($type -eq "EFI")) {
                $step = & $prepare $modify $partition ($type -eq "EFI")
                $step.Lines | ForEach-Object { $script.Add($_) }
                $steps += $step
            }
        }

        foreach ($modify in $modifies) {
            $partition = & $number (& $value $modify "PartitionID") "partition number"
            if ($wipe) {
                if ($done -notcontains $partition) { throw "The client unattend file changes the partition $partition, which it does not create." }
                continue
            }
            $step = & $prepare $modify $partition ($Uefi -and ((& $value $modify "Format") -eq "FAT32"))
            $script.Add("sel par $partition")
            $step.Lines | ForEach-Object { $script.Add($_) }
            $steps += $step
        }
        if (@($steps | Where-Object { $_.IsWindows }).Count -gt 0) { $windowsReady = $true }
        if (@($steps | Where-Object { $_.IsSystem }).Count -gt 0) { $systemReady = $true }
    }
    if (-not $windowsReady) { throw "The client unattend file does not format the partition for Windows." }
    if (-not $systemReady) {
        if ($Uefi) { throw "The client unattend file has no EFI system partition." }
        # BIOS computers can start from the partition of Windows
        $SystemLetter = $WindowsLetter
    }
    $script.Add("exit")
    # Running the script again does no harm when it starts by cleaning every disk that it changes
    $repeatable = @($Unattend.Disks | Where-Object { (& $value $_ "WillWipeDisk") -ne "true" }).Count -eq 0
    return @{ Script = ($script -join "`r`n"); WindowsLetter = $WindowsLetter; SystemLetter = $SystemLetter; DiskId = $diskId; Repeatable = $repeatable }
}

function Invoke-SdsDiskScript {
    <#
        .SYNOPSIS
            Runs the script of New-SdsDiskScript with DiskPart
        .NOTES
            Windows sometimes needs a moment to notice a new partition, and DiskPart stops when it does not see it yet. The
            script is then run again, but only when it cleans the disks first.
        .OUTPUTS
            $true when the volumes for Windows and for the boot files are there
    #>
    param (
        [Parameter(Mandatory)] [hashtable] $Layout,
        [Parameter(Mandatory)] [string] $ScriptFile
    )

    $Layout.Script | Out-File "$ScriptFile" -Force -Encoding ascii
    $attempts = 1
    if ($Layout.Repeatable) { $attempts = 3 }
    for ($attempt = 1; $attempt -le $attempts; $attempt++) {
        if ($attempt -gt 1) { Start-Sleep -Seconds 5 }
        $output = @(diskpart /s "$ScriptFile")
        $code = $LASTEXITCODE
        $output | Out-Host
        # New volumes can take a moment to show up
        for ($i = 0; $i -lt 10; $i++) {
            if (($code -eq 0) -and (Test-Path -Path "$($Layout.WindowsLetter):\") -and (Test-Path -Path "$($Layout.SystemLetter):\")) { return $true }
            if ($code -ne 0) { break }
            Start-Sleep -Seconds 1
        }
        $reason = $output | Where-Object { -not [string]::IsNullOrWhiteSpace($_) } | Select-Object -Last 1
        Send-SdsLog -Level Warnings -Phase "Disk" -Message "The disk configuration failed (attempt $attempt of $attempts, diskpart: $code). $reason"
    }
    return $false
}

# ---------------------------------------------------------------------------------------------------------------------
# Drivers
# ---------------------------------------------------------------------------------------------------------------------

function Get-SdsDrivers {
    <#
        .SYNOPSIS
            Gets the drivers that the driver groups of the server have for this computer and image
    #>
    param (
        [Parameter(Mandatory)] [object] $Image,
        [Parameter(Mandatory)] [hashtable] $Hardware
    )

    $ids = @(Get-CimInstance Win32_PnPEntity | ForEach-Object { $_.HardwareID; $_.CompatibleID } | Where-Object { $_ } | Select-Object -Unique)
    $query = @{
        architecture = $Image.Architecture
        manufacturer = $Hardware.manufacturer
        model = $Hardware.model
        chassisType = $Hardware.chassisType
        biosVendor = $Hardware.biosVendor
        biosVersion = $Hardware.biosVersion
        installImageId = $Image.Id
        hardwareIds = $ids
    }
    return @(Invoke-SdsApi POST "/api/client/drivers/query" $query | ForEach-Object { $_ })
}

function Select-SdsDrivers {
    <#
        .SYNOPSIS
            Lets the user choose which of the matching drivers to include. A policy can answer in advance
        .PARAMETER Unattended
            Includes all of them instead of asking
    #>
    param (
        [Parameter(Mandatory)] [AllowEmptyCollection()] [object[]] $Drivers,
        [switch] $Unattended
    )

    if ($Drivers.Count -eq 0) { return @() }
    $policy = Get-PolicyValue -PolicyName "SDSHCDriverInclusion" -DefaultPolicyValue "AskUser" -ValidOptions @("AskUser", "Always", "Never")
    if ($policy -eq "Never") { return @() }
    if (($policy -eq "Always") -or $Unattended) { return $Drivers }

    while ($true) {
        Show-SectionMessage -sectionTitle "Include drivers" -sectionDescription "The server has $($Drivers.Count) driver package(s) for the hardware of this computer."
        for ($i = 0; $i -lt $Drivers.Count; $i++) {
            $details = $Drivers[$i].className
            if ($Drivers[$i].bootCritical) { $details = "$details, needed to start" }
            Write-Host ("  {0,3}. {1} ({2})" -f ($i + 1), $Drivers[$i].displayName, $details)
        }
        Write-Host "`n- Press Y or ENTER to include all of them"
        Write-Host "- Press N to include none"
        Write-Host "- To include some of them, type their numbers. For example: 1,3-5`n"
        $answer = (Read-Host -Prompt "Do you want to include these drivers? [Y]").Trim()
        if (($answer -eq "") -or ($answer -eq "Y")) { return $Drivers }
        if ($answer -eq "N") { return @() }
        $numbers = ConvertTo-SdsSelection $answer $Drivers.Count
        if ($null -ne $numbers) { return @($numbers | ForEach-Object { $Drivers[$_ - 1] }) }
        Write-Host "Please type Y, N or numbers from the list."
        Start-Sleep -Seconds 2
    }
}

function Get-SdsServerPath {
    <#
        .SYNOPSIS
            Changes the server name of a network path to the address that the user gave
        .NOTES
            The server gives paths with its own name. Windows PE often cannot find it, for example in another DNS domain.
    #>
    param (
        [Parameter(Mandatory, Position = 0)] [string] $Path,
        [Parameter(Mandatory, Position = 1)] [string] $Server
    )

    $address = $Server.Trim("[", "]")
    # Network paths cannot have colons
    if ($address.Contains(":")) { $address = $address.Replace(":", "-").Replace("%", "s") + ".ipv6-literal.net" }
    return $Path -replace '^\\\\[^\\]+', "\\$address"
}

function Add-SdsDrivers {
    <#
        .SYNOPSIS
            Copies the chosen drivers from the server and adds them to the installed image
    #>
    param (
        [Parameter(Mandatory)] [AllowEmptyCollection()] [object[]] $Drivers,
        [Parameter(Mandatory)] [string] $DriveLetter
    )

    if ($Drivers.Count -eq 0) { return }
    Show-SectionMessage -sectionTitle "Including drivers" -sectionDescription "Please wait while Setup adds the drivers of the server to your installation."
    Write-Host "`n`n"
    $local = "$($DriveLetter):\NetInstall\sdsdrivers"
    $failed = @()
    $connected = $false
    try {
        New-Item -Path "$local" -ItemType Directory -Force | Out-Null
        $first = Get-SdsServerPath $Drivers[0].uncPath $authInfo.serverIP
        $share = $first -replace '^(\\\\[^\\]+\\[^\\]+).*$', '$1'
        New-PSDrive -Name "SdsDrivers" -PSProvider FileSystem -Root "$share" -Credential $authInfo.credential -Scope Script -ErrorAction Stop | Out-Null
        $connected = $true

        for ($i = 0; $i -lt $Drivers.Count; $i++) {
            $driver = $Drivers[$i]
            Show-SetupProgressBar -Percent ($i * 100 / $Drivers.Count) -Redraw -Activity "Adding driver $($i + 1) of $($Drivers.Count): $($driver.displayName)"
            $folder = "$local\$i"
            try {
                Copy-Item -Path "$(Get-SdsServerPath $driver.uncPath $authInfo.serverIP)" -Destination "$folder" -Recurse -Force -ErrorAction Stop
                Add-WindowsDriver -Path "$($DriveLetter):\" -Driver "$folder\$($driver.infName)" -ErrorAction Stop | Out-Null
            } catch {
                $failed += $driver.displayName
                Send-SdsLog -Level Warnings -Phase "Drivers" -Message "The driver $($driver.displayName) was not added: $(Get-SdsErrorMessage $_)"
            }
            Remove-Item -Path "$folder" -Recurse -Force -ErrorAction SilentlyContinue
        }
    } catch {
        $failed = @($Drivers | ForEach-Object { $_.displayName })
        Send-SdsLog -Level Errors -Phase "Drivers" -Message "The drivers could not be read from the server: $(Get-SdsErrorMessage $_)"
    } finally {
        Hide-SetupProgressBar
        if ($connected) { Remove-PSDrive -Name "SdsDrivers" -Force -ErrorAction SilentlyContinue }
        Remove-Item -Path "$local" -Recurse -Force -ErrorAction SilentlyContinue
    }
    $added = $Drivers.Count - $failed.Count
    Send-SdsLog -Level Info -Phase "Drivers" -Message "$added of $($Drivers.Count) drivers added"
    if ($failed.Count -gt 0) {
        Write-Host "$($failed.Count) of $($Drivers.Count) drivers could not be added. Windows can still find them later:" -ForegroundColor Yellow
        $failed | ForEach-Object { Write-Host "  - $_" }
        Start-Sleep -Seconds 5
    }
}

# ---------------------------------------------------------------------------------------------------------------------
# Computer settings
# ---------------------------------------------------------------------------------------------------------------------

function Test-SdsComputerName {
    param (
        [Parameter(Mandatory, Position = 0)] [AllowEmptyString()] [string] $Name
    )

    # What Windows accepts as a NetBIOS name, without the characters that are not allowed in DNS
    return ($Name -match '^[A-Za-z0-9-]{1,15}$') -and ($Name -notmatch '^\d+$') -and ($Name -notmatch '^-|-$')
}

function Get-SdsComputerSettings {
    <#
        .SYNOPSIS
            Gets the name of this computer and the domain to join, from SDS Manager and the user
        .OUTPUTS
            @{ Name; Domain; OrganizationalUnit; Credential }. Name and Domain are $null when there is nothing to set
    #>
    param (
        [AllowNull()] [object] $Configuration,
        [switch] $Unattended
    )

    $settings = @{ Name = $null; Domain = $null; OrganizationalUnit = $null; Credential = $null }
    if ($null -eq $Configuration) { return $settings }

    if (-not [string]::IsNullOrWhiteSpace($Configuration.name)) {
        $settings.Name = $Configuration.name.Trim()
    } else {
        # A computer that is not in SDS Manager: the server makes a name with its naming policy
        $suggested = ""
        try {
            $suggested = "$((Invoke-SdsApi POST "/api/client/name" @{ macAddress = $global:sdsClientMac }).name)"
        } catch {
            Send-SdsLog -Level Warnings -Phase "Computer" -Message "The server could not make a computer name: $(Get-SdsErrorMessage $_)"
        }
        if ($Unattended) {
            if ($suggested -ne "") { $settings.Name = $suggested }
        } else {
            Show-SectionMessage -sectionTitle "Name this computer" -sectionDescription "This computer has no name in SDS Manager."
            do {
                if ($suggested -ne "") {
                    $name = (Read-Host -Prompt "Type a name for this computer, or press ENTER to use [$suggested]").Trim()
                    if ($name -eq "") { $name = $suggested }
                } else {
                    $name = (Read-Host -Prompt "Type a name for this computer, or press ENTER to let Windows choose one").Trim()
                }
                $valid = ($name -eq "") -or (Test-SdsComputerName $name)
                if (-not $valid) { Write-Host "A name has up to 15 letters, digits and hyphens, and is not only digits." }
            } until ($valid)
            if ($name -ne "") { $settings.Name = $name }
        }
    }

    if ($Configuration.joinDomain -and (-not [string]::IsNullOrWhiteSpace($Configuration.domain))) {
        $domain = $Configuration.domain.Trim()
        $credential = $authInfo.credential
        $join = $true
        if (-not $Unattended) {
            Show-SectionMessage -sectionTitle "Join the domain" -sectionDescription "This computer has to join the domain $domain."
            Write-Host "- Press ENTER to join it with the account $($credential.UserName)"
            Write-Host "- Press A to use another account"
            Write-Host "- Press N to not join the domain`n"
            do {
                $answer = (Read-Host -Prompt "Which account do you want to use? [ENTER]").Trim()
                switch ($answer) {
                    "A" {
                        $other = Get-Credential -Message "Enter an account that is allowed to join computers to $domain."
                        if ($null -ne $other) { $credential = $other } else { $answer = "?" }
                    }
                    "N" { $join = $false }
                }
            } until (@("", "A", "N") -contains $answer)
        }
        if ($join) {
            $settings.Domain = $domain
            $settings.Credential = $credential
            if (-not [string]::IsNullOrWhiteSpace($Configuration.organizationalUnit)) { $settings.OrganizationalUnit = $Configuration.organizationalUnit.Trim() }
        }
    }
    return $settings
}

# ---------------------------------------------------------------------------------------------------------------------
# Answer files
# ---------------------------------------------------------------------------------------------------------------------

function Read-SdsAnswerFile {
    <#
        .SYNOPSIS
            Loads an answer file, or returns $null when it is not a valid one
    #>
    param (
        [Parameter(Mandatory, Position = 0)] [string] $Path
    )

    try {
        $document = New-Object System.Xml.XmlDocument
        $document.XmlResolver = $null
        $document.PreserveWhitespace = $true
        $document.Load($Path)
        if (($document.DocumentElement.LocalName -ne "unattend") -or ($document.DocumentElement.NamespaceURI -ne $unattendNamespace)) { return $null }
        return , $document
    } catch {
        return $null
    }
}

function Get-SdsImageAnswerFile {
    <#
        .SYNOPSIS
            Gets the answer file that an installed image brings, the one that Windows Setup would use, or $null
        .NOTES
            The order is the one in which Windows Setup looks for them.
    #>
    param (
        [Parameter(Mandatory, Position = 0)] [string] $Root
    )

    $windows = $Root.TrimEnd("\") + "\Windows"
    foreach ($file in @("Panther\Unattend\unattend.xml", "Panther\Unattend\autounattend.xml", "Panther\unattend.xml", "Panther\autounattend.xml", "System32\Sysprep\unattend.xml")) {
        if (Test-Path -Path "$windows\$file" -PathType Leaf) { return "$windows\$file" }
    }
    return $null
}

function Get-SdsAnswerFileNode {
    <#
        .SYNOPSIS
            Gets a setting of the specialize pass from an answer file, or $null
    #>
    param (
        [Parameter(Mandatory)] [System.Xml.XmlDocument] $Document,
        [Parameter(Mandatory)] [string] $Architecture,
        [Parameter(Mandatory)] [string] $Component,
        [Parameter(Mandatory)] [string] $Setting
    )

    $names = New-Object System.Xml.XmlNamespaceManager $Document.NameTable
    $names.AddNamespace("u", $unattendNamespace)
    return $Document.SelectSingleNode("/u:unattend/u:settings[@pass='specialize']/u:component[@name='$Component' and @processorArchitecture='$Architecture']/$Setting", $names)
}

function Get-SdsAnswerFileConflicts {
    <#
        .SYNOPSIS
            Lists what an answer file sets differently from the settings of the computer in SDS Manager
    #>
    param (
        [Parameter(Mandatory)] [System.Xml.XmlDocument] $Document,
        [Parameter(Mandatory)] [string] $Architecture,
        [Parameter(Mandatory)] [hashtable] $Settings
    )

    $conflicts = @()
    if ($null -ne $Settings.Name) {
        $node = Get-SdsAnswerFileNode -Document $Document -Architecture $Architecture -Component "Microsoft-Windows-Shell-Setup" -Setting "u:ComputerName"
        # An asterisk asks for a random name, and %MACHINENAME% for the one of the server
        if (($null -ne $node) -and (@("", "*", "%MACHINENAME%") -notcontains $node.InnerText.Trim()) -and ($node.InnerText.Trim() -ne $Settings.Name)) {
            $conflicts += @{ Setting = "Computer name"; Server = $Settings.Name; File = $node.InnerText.Trim() }
        }
    }
    if ($null -ne $Settings.Domain) {
        $join = "Microsoft-Windows-UnattendedJoin"
        $domain = Get-SdsAnswerFileNode -Document $Document -Architecture $Architecture -Component $join -Setting "u:Identification/u:JoinDomain"
        $workgroup = Get-SdsAnswerFileNode -Document $Document -Architecture $Architecture -Component $join -Setting "u:Identification/u:JoinWorkgroup"
        if (($null -ne $domain) -and (@("", "%MACHINEDOMAIN%") -notcontains $domain.InnerText.Trim()) -and ($domain.InnerText.Trim() -ne $Settings.Domain)) {
            $conflicts += @{ Setting = "Domain"; Server = $Settings.Domain; File = $domain.InnerText.Trim() }
        } elseif (($null -ne $workgroup) -and ($workgroup.InnerText.Trim() -ne "")) {
            $conflicts += @{ Setting = "Domain"; Server = $Settings.Domain; File = "$($workgroup.InnerText.Trim()) (workgroup)" }
        }
    }
    return $conflicts
}

function Set-SdsComputerSettings {
    <#
        .SYNOPSIS
            Writes the name of the computer and the domain to join in an answer file
        .PARAMETER Overwrite
            Also changes what the file sets by itself. Without it, those settings stay as they are
    #>
    param (
        [Parameter(Mandatory)] [System.Xml.XmlDocument] $Document,
        [Parameter(Mandatory)] [string] $Architecture,
        [Parameter(Mandatory)] [hashtable] $Settings,
        [switch] $Overwrite
    )

    $names = New-Object System.Xml.XmlNamespaceManager $Document.NameTable
    $names.AddNamespace("u", $unattendNamespace)

    $getComponent = {
        param ($component)
        $pass = $Document.SelectSingleNode("/u:unattend/u:settings[@pass='specialize']", $names)
        if ($null -eq $pass) {
            $pass = $Document.CreateElement("settings", $unattendNamespace)
            $pass.SetAttribute("pass", "specialize")
            $Document.DocumentElement.AppendChild($pass) | Out-Null
        }
        $node = $Document.SelectSingleNode("/u:unattend/u:settings[@pass='specialize']/u:component[@name='$component' and @processorArchitecture='$Architecture']", $names)
        if ($null -eq $node) {
            $node = $Document.CreateElement("component", $unattendNamespace)
            $node.SetAttribute("name", $component)
            $node.SetAttribute("processorArchitecture", $Architecture)
            $node.SetAttribute("publicKeyToken", "31bf3856ad364e35")
            $node.SetAttribute("language", "neutral")
            $node.SetAttribute("versionScope", "nonSxS")
            $pass.AppendChild($node) | Out-Null
        }
        return $node
    }
    $setChild = {
        param ($parent, $name, $text)
        $child = $parent.SelectSingleNode("u:$name", $names)
        if ($null -eq $child) {
            $child = $Document.CreateElement($name, $unattendNamespace)
            $parent.AppendChild($child) | Out-Null
        }
        if ($null -ne $text) { $child.InnerText = $text }
        return $child
    }

    if ($null -ne $Settings.Name) {
        $shell = & $getComponent "Microsoft-Windows-Shell-Setup"
        $current = $shell.SelectSingleNode("u:ComputerName", $names)
        if ($Overwrite -or ($null -eq $current) -or (@("", "*", "%MACHINENAME%") -contains $current.InnerText.Trim())) {
            & $setChild $shell "ComputerName" $Settings.Name | Out-Null
        }
    }

    if ($null -ne $Settings.Domain) {
        $identification = & $setChild (& $getComponent "Microsoft-Windows-UnattendedJoin") "Identification" $null
        $domain = $identification.SelectSingleNode("u:JoinDomain", $names)
        $workgroup = $identification.SelectSingleNode("u:JoinWorkgroup", $names)
        $own = (($null -ne $domain) -and (@("", "%MACHINEDOMAIN%") -notcontains $domain.InnerText.Trim())) -or ($null -ne $workgroup)
        $sameDomain = $own -and ($null -ne $domain) -and ($domain.InnerText.Trim() -eq $Settings.Domain)
        # A file that joins the same domain already has an account for it
        if ((-not $own) -or ($Overwrite -and (-not $sameDomain))) {
            foreach ($old in @($identification.SelectNodes("u:*", $names))) { $identification.RemoveChild($old) | Out-Null }
            $account = $Settings.Credential.GetNetworkCredential()
            $accountDomain = $account.Domain
            # Without a domain the account is one of the domain to join. A user@domain name has its domain in it.
            if (($accountDomain -eq "") -and (-not $account.UserName.Contains("@"))) { $accountDomain = $Settings.Domain }
            $credentials = & $setChild $identification "Credentials" $null
            if ($accountDomain -ne "") { & $setChild $credentials "Domain" $accountDomain | Out-Null }
            & $setChild $credentials "Username" $account.UserName | Out-Null
            & $setChild $credentials "Password" $account.Password | Out-Null
            & $setChild $identification "JoinDomain" $Settings.Domain | Out-Null
            if ($null -ne $Settings.OrganizationalUnit) { & $setChild $identification "MachineObjectOU" $Settings.OrganizationalUnit | Out-Null }
        }
    }
}

function Select-SdsAnswerFile {
    <#
        .SYNOPSIS
            Asks which answer file to use when both the server and the image have one. A policy can answer in advance
        .OUTPUTS
            "NET" or "WIM"
    #>
    param (
        [Parameter(Mandatory)] [string] $NetworkFile,
        [Parameter(Mandatory)] [string] $ImageFile
    )

    $policy = Get-PolicyValue -PolicyName "AnswerFileConflictResponse" -DefaultPolicyValue "AskUser" -ValidOptions @("AskUser", "PreferISO", "PreferWIM")
    if ($policy -eq "PreferISO") { return "NET" }
    if ($policy -eq "PreferWIM") { return "WIM" }

    Show-SectionMessage -sectionTitle "Select answer file to deploy" -sectionDescription "Setup has detected answer files in both your network and the Windows image you are deploying."
    Write-Host "Unattended answer files have been found in both the network and the Windows image that you are deploying. Specify "
    Write-Host "how you want to proceed, but you may encounter unexpected results if you choose the wrong file.`n"
    foreach ($entry in @(@("Answer file in the network", $NetworkFile), @("Answer file in the Windows image file", $ImageFile))) {
        $info = Get-Item -Path $entry[1] -Force
        Write-Host "    $($entry[0]):`n"
        Write-Host "      - Modification date: $($info.LastWriteTime)"
        Write-Host "      - Size: $([Math]::Round(($info.Length / 1KB), 2)) KB`n"
    }
    Write-Host "Type NET if you want to use the answer file from the network, or WIM if you want to use the one from the Windows"
    Write-Host "image file. To manually review the answer files to see which one is ideal in this situation, press R.`n"
    while ($true) {
        $decision = (Read-Host -Prompt "Specify an option (NET, WIM, or R), and press ENTER").Trim().ToUpperInvariant()
        if (@("NET", "WIM") -contains $decision) { return $decision }
        if ($decision -eq "R") {
            Copy-Item -Path "$NetworkFile" -Destination "$env:TEMP\Unattended file from network.xml" -Force
            Copy-Item -Path "$ImageFile" -Destination "$env:TEMP\Unattended file from Windows image file.xml" -Force
            notepad "$env:TEMP\Unattended file from network.xml"
            notepad "$env:TEMP\Unattended file from Windows image file.xml"
        }
    }
}

function Select-SdsComputerSettings {
    <#
        .SYNOPSIS
            Asks whether the settings of SDS Manager or the ones of the answer file are used when they are different
        .OUTPUTS
            $true to use the ones of SDS Manager
    #>
    param (
        [Parameter(Mandatory)] [object[]] $Conflicts,
        [Parameter(Mandatory)] [bool] $FileIsFromImage,
        [switch] $Unattended
    )

    # The policy chooses between what comes from the network and what comes from the image
    if ($FileIsFromImage) {
        $policy = Get-PolicyValue -PolicyName "AnswerFileConflictResponse" -DefaultPolicyValue "AskUser" -ValidOptions @("AskUser", "PreferISO", "PreferWIM")
        if ($policy -eq "PreferISO") { return $true }
        if ($policy -eq "PreferWIM") { return $false }
    }
    # Both come from the server, and the settings of one computer are more precise than a file for all that use the image
    if ($Unattended -and (-not $FileIsFromImage)) { return $true }

    Show-SectionMessage -sectionTitle "Select computer settings" -sectionDescription "The answer file and SDS Manager have different settings for this computer."
    foreach ($conflict in $Conflicts) {
        Write-Host "    $($conflict.Setting):`n"
        Write-Host "      - SDS Manager: $($conflict.Server)"
        Write-Host "      - Answer file: $($conflict.File)`n"
    }
    Write-Host "The rest of the answer file is used in both cases.`n"
    while ($true) {
        $answer = (Read-Host -Prompt "Type SDS to use the settings of SDS Manager, or FILE to use the ones of the answer file").Trim()
        if ($answer -eq "SDS") { return $true }
        if ($answer -eq "FILE") { return $false }
    }
}

function Set-SdsAnswerFile {
    <#
        .SYNOPSIS
            Chooses the answer file of an installed image, adds the settings of the computer and puts it in place
        .PARAMETER Root
            The drive of the installed image, for example C:\
        .PARAMETER NetworkFile
            The answer file of the server. It does not have to exist
        .OUTPUTS
            $true when nothing failed
    #>
    param (
        [Parameter(Mandatory)] [string] $Root,
        [Parameter(Mandatory)] [string] $NetworkFile,
        [Parameter(Mandatory)] [string] $Architecture,
        [Parameter(Mandatory)] [hashtable] $Settings,
        [switch] $Unattended
    )

    $Root = $Root.TrimEnd("\")
    $network = $null
    $image = $null
    if (Test-Path -Path "$NetworkFile" -PathType Leaf) {
        $network = Read-SdsAnswerFile $NetworkFile
        if ($null -eq $network) {
            Write-Host "The answer file of the server is not valid, so it is not used." -ForegroundColor Yellow
            Send-SdsLog -Level Warnings -Phase "AnswerFile" -Message "The answer file of the server is not valid and was not used"
        }
    }
    $imagePath = Get-SdsImageAnswerFile "$Root\"
    if ($null -ne $imagePath) { $image = Read-SdsAnswerFile $imagePath }

    $source = "none"
    if ($null -ne $network) { $source = "NET" } elseif ($null -ne $image) { $source = "WIM" }
    if (($null -ne $network) -and ($null -ne $imagePath)) {
        if ((Get-FileHash -Path "$NetworkFile").Hash -eq (Get-FileHash -Path "$imagePath").Hash) {
            $source = "WIM"
        } else {
            $source = Select-SdsAnswerFile -NetworkFile $NetworkFile -ImageFile $imagePath
            Send-SdsLog -Level Warnings -Phase "AnswerFile" -Message "The server and the image both have an answer file. Used: $(if ($source -eq "NET") { "server" } else { "image" })"
        }
    }

    $hasSettings = ($null -ne $Settings.Name) -or ($null -ne $Settings.Domain)
    if (($source -eq "none") -and (-not $hasSettings)) { return $true }
    if (($source -eq "WIM") -and (-not $hasSettings)) { return $true }

    # The chosen file as it is. The copy for Sysprep must not get the password of the account that joins the domain.
    if ($source -eq "NET") {
        if ((Start-DismCommand -Verb UnattendApply -ImagePath "$Root" -unattendPath "$NetworkFile") -eq $false) { return $false }
    }
    $target = "$Root\Windows\Panther\unattend.xml"
    if ($hasSettings) {
        $document = $null
        if ($source -eq "NET") { $document = $network }
        if ($source -eq "WIM") {
            if ($null -eq $image) {
                Write-Host "The answer file of the image is not valid, so the settings of the computer cannot be added to it." -ForegroundColor Yellow
                Send-SdsLog -Level Warnings -Phase "AnswerFile" -Message "The answer file of the image is not valid: the name and the domain of the computer were not set"
                return $false
            }
            $document = $image
        }
        if ($null -eq $document) {
            $document = New-Object System.Xml.XmlDocument
            $document.LoadXml("<?xml version=`"1.0`" encoding=`"utf-8`"?><unattend xmlns=`"$unattendNamespace`"></unattend>")
        }
        $useServer = $true
        $conflicts = @(Get-SdsAnswerFileConflicts -Document $document -Architecture $Architecture -Settings $Settings)
        if ($conflicts.Count -gt 0) {
            $useServer = Select-SdsComputerSettings -Conflicts $conflicts -FileIsFromImage ($source -eq "WIM") -Unattended:$Unattended
            Send-SdsLog -Level Warnings -Phase "AnswerFile" -Message "The answer file has other values than SDS Manager ($(($conflicts | ForEach-Object { $_.Setting }) -join ", ")). Used: $(if ($useServer) { "SDS Manager" } else { "answer file" })"
        }
        Set-SdsComputerSettings -Document $document -Architecture $Architecture -Settings $Settings -Overwrite:$useServer
        New-Item -Path "$Root\Windows\Panther" -ItemType Directory -Force | Out-Null
        if (Test-Path -Path "$target" -PathType Leaf) { attrib -r "$target" | Out-Null }
        $document.Save($target)
    }

    # Windows Setup looks in these places first, so the files there would win over the one that was chosen
    foreach ($name in @("Unattend\unattend.xml", "Unattend\autounattend.xml")) {
        $other = "$Root\Windows\Panther\$name"
        if (Test-Path -Path "$other" -PathType Leaf) {
            attrib -r "$other" | Out-Null
            Move-Item -Path "$other" -Destination "$other.bak" -Force
        }
    }
    Send-SdsLog -Level Info -Phase "AnswerFile" -Message "Answer file ready (from: $(switch ($source) { "NET" { "server" } "WIM" { "image" } default { "SDS Manager" } }))"
    return $true
}

# ---------------------------------------------------------------------------------------------------------------------
# Multicast
# ---------------------------------------------------------------------------------------------------------------------

$sdsMulticastSource = @'
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Win32.SafeHandles;

// Receives one file from an SDS multicast transmission. The packets are documented in docs/api/multicast.md of the server.
public sealed class SdsMulticastReceiver : IDisposable
{
    private const int HeaderSize = 32;
    private const uint FsctlSetSparse = 0x000900C4;

    private struct Block { public int Index; public byte[] Data; }

    private readonly uint _session;
    private readonly int _blockSize;
    private readonly long _length;
    private readonly int _total;
    private readonly bool[] _have;
    private readonly FileStream _file;
    private readonly BlockingCollection<Block> _queue = new BlockingCollection<Block>(40000);
    private readonly Thread _writer;
    private Socket _socket;
    private Thread _reader;
    private volatile bool _stop;
    private int _received;
    private long _packets;
    private Exception _error;

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool DeviceIoControl(SafeFileHandle device, uint code, IntPtr input, int inputSize, IntPtr output, int outputSize, out int returned, IntPtr overlapped);

    public SdsMulticastReceiver(string path, long session, int blockSize, long length, int total)
    {
        _session = unchecked((uint)session);
        _blockSize = blockSize;
        _length = length;
        _total = total;
        _have = new bool[total];
        _file = new FileStream(path, FileMode.Create, FileAccess.ReadWrite, FileShare.None, 1 << 20);
        // A sparse file: joining in the middle would otherwise make Windows fill everything before it with zeros first
        int returned;
        DeviceIoControl(_file.SafeFileHandle, FsctlSetSparse, IntPtr.Zero, 0, IntPtr.Zero, 0, out returned, IntPtr.Zero);
        _file.SetLength(length);
        _writer = new Thread(WriteLoop) { IsBackground = true };
        _writer.Start();
    }

    public int Received { get { return Thread.VolatileRead(ref _received); } }
    public long Packets { get { return Interlocked.Read(ref _packets); } }
    public bool IsComplete { get { return Received == _total; } }
    public string Error { get { Exception e = _error; return e == null ? null : e.Message; } }

    // Listens to a stream; a second call changes to another one.
    public void Listen(string address, int port, string local)
    {
        CloseSocket();
        Socket s = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        s.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
        s.ReceiveBufferSize = 16 * 1024 * 1024;
        s.ReceiveTimeout = 500;
        s.Bind(new IPEndPoint(IPAddress.Any, port));
        s.SetSocketOption(SocketOptionLevel.IP, SocketOptionName.AddMembership, new MulticastOption(IPAddress.Parse(address), IPAddress.Parse(local)));
        _socket = s;
        _reader = new Thread(ReadLoop) { IsBackground = true, Priority = ThreadPriority.AboveNormal };
        _reader.Start(s);
    }

    private void ReadLoop(object state)
    {
        Socket s = (Socket)state;
        byte[] buffer = new byte[65536];
        while (!_stop)
        {
            int n;
            try { n = s.Receive(buffer); }
            catch (ObjectDisposedException) { return; }
            catch (SocketException e)
            {
                if (e.SocketErrorCode == SocketError.TimedOut || e.SocketErrorCode == SocketError.MessageSize) continue;
                return;
            }
            if (n < HeaderSize || buffer[0] != 'S' || buffer[1] != 'D' || buffer[2] != 'S' || buffer[3] != 'M' || buffer[4] != 1 || buffer[5] != 1) continue;
            if (BitConverter.ToUInt32(buffer, 8) != _session) continue;
            int index = BitConverter.ToInt32(buffer, 12);
            int size = BitConverter.ToUInt16(buffer, 20);
            if (index < 0 || index >= _total || n < HeaderSize + size) continue;
            // Only the last block is shorter
            if (size != (int)Math.Min(_blockSize, _length - (long)index * _blockSize)) continue;
            Interlocked.Increment(ref _packets);
            if (_have[index]) continue;
            byte[] data = new byte[size];
            Buffer.BlockCopy(buffer, HeaderSize, data, 0, size);
            // When the disk cannot keep up the block is dropped, and asked for again later
            try { _queue.TryAdd(new Block { Index = index, Data = data }); }
            catch (InvalidOperationException) { return; }
        }
    }

    private void WriteLoop()
    {
        try
        {
            foreach (Block b in _queue.GetConsumingEnumerable())
            {
                if (_have[b.Index]) continue;
                long at = (long)b.Index * _blockSize;
                if (_file.Position != at) _file.Position = at;
                _file.Write(b.Data, 0, b.Data.Length);
                _have[b.Index] = true;
                Interlocked.Increment(ref _received);
            }
        }
        catch (Exception e) { _error = e; }
    }

    // The runs of blocks that are missing, as first, count, first, count...
    public int[] GetMissing(int maximumRuns, int maximumBlocks)
    {
        List<int> runs = new List<int>();
        int blocks = 0;
        for (int i = 0; i < _total && runs.Count < maximumRuns * 2 && blocks < maximumBlocks; i++)
        {
            if (_have[i]) continue;
            int first = i;
            while (i < _total && !_have[i] && blocks < maximumBlocks) { i++; blocks++; }
            runs.Add(first);
            runs.Add(i - first);
        }
        return runs.ToArray();
    }

    private void CloseSocket()
    {
        if (_socket != null) _socket.Close();
        if (_reader != null) _reader.Join(2000);
        _socket = null;
        _reader = null;
    }

    public void Dispose()
    {
        _stop = true;
        CloseSocket();
        if (!_queue.IsAddingCompleted) _queue.CompleteAdding();
        _writer.Join(60000);
        _file.Dispose();
    }
}
'@

function Get-SdsTransmission {
    <#
        .SYNOPSIS
            Gets the multicast transmission of an image, or $null when it has none that can be joined
    #>
    param (
        [Parameter(Mandatory, Position = 0)] [int] $ImageId
    )

    try {
        return Invoke-SdsApi GET "/api/multicast" | ForEach-Object { $_ } | Where-Object { ($_.installImageId -eq $ImageId) -and ($_.state -ne "Stopped") } | Select-Object -First 1
    } catch {
        return $null
    }
}

function Get-SdsLocalAddress {
    <#
        .SYNOPSIS
            Gets the IPv4 address of the network adapter that reaches the server
    #>
    $server = $authInfo.serverIP.Trim("[", "]")
    if (-not $server.Contains(":")) {
        $socket = New-Object System.Net.Sockets.UdpClient
        try {
            # Nothing is sent: Windows only chooses the adapter
            $socket.Connect($server, 9)
            return $socket.Client.LocalEndPoint.Address.ToString()
        } finally {
            $socket.Close()
        }
    }
    return (Get-CimInstance Win32_NetworkAdapterConfiguration -Filter "IPEnabled=True" | ForEach-Object { $_.IPAddress } | Where-Object { $_ -match '^\d+\.' } | Select-Object -First 1)
}

function Receive-SdsMulticast {
    <#
        .SYNOPSIS
            Receives an image from its multicast transmission
        .OUTPUTS
            "Done", "Unicast" when the image has to be downloaded instead, or "Failed" when the server does not allow that
    #>
    param (
        [Parameter(Mandatory)] [int] $ImageId,
        [Parameter(Mandatory)] [string] $Destination
    )

    $transmission = $null
    $client = $null
    $receiver = $null
    $result = "Unicast"
    $firewall = $false
    try {
        $transmission = Invoke-SdsApi POST "/api/client/multicast/$ImageId/join" @{ macAddress = $global:sdsClientMac; computerName = $global:sdsComputerName }
        $mac = "$($global:sdsClientMac)" -replace '[^0-9A-Fa-f]', ''
        $client = $transmission.clients | Where-Object { (("$($_.macAddress)" -replace '[^0-9A-Fa-f]', '') -eq $mac) -and ($null -eq $_.leftUtc) } | Select-Object -Last 1
        if ($null -eq $client) { throw "The server did not add this computer to the transmission." }
        Send-SdsLog -Level Info -Phase "Multicast" -Message "Joined the transmission $($transmission.name)"

        # Wait until the server sends
        $shown = ""
        while ($null -eq $transmission.session) {
            if (-not [string]::IsNullOrEmpty($transmission.lastError)) { throw $transmission.lastError }
            if ($transmission.state -eq "Stopped") { throw "The transmission was stopped." }
            $waiting = "The server is preparing the image for the transmission"
            if ($transmission.state -eq "Waiting") {
                $waiting = "Waiting for the transmission to start. Computers connected: $($transmission.connectedClients)"
                if ($null -ne $transmission.startClientThreshold) { $waiting += " of $($transmission.startClientThreshold)" }
            }
            if ($waiting -ne $shown) {
                Show-CenteredTextBox -Text "$waiting . . . Press D to download the image instead." -MaxWidth 100 -CenterOfAll | Out-Host
                $shown = $waiting
            }
            for ($i = 0; $i -lt 30; $i++) {
                Start-Sleep -Milliseconds 100
                if ([Console]::KeyAvailable -and ([Console]::ReadKey($true).Key -eq "D")) { throw "The user chose to download the image." }
            }
            # Tells the server that this computer is still there
            Invoke-SdsApi POST "/api/client/multicast/$($transmission.id)/clients/$($client.id)?percent=0" | Out-Null
            $transmission = Invoke-SdsApi GET "/api/client/multicast/$($transmission.id)"
        }

        $session = $transmission.session
        if ($null -eq ("SdsMulticastReceiver" -as [type])) { Add-Type -TypeDefinition $sdsMulticastSource }
        # The firewall of Windows PE blocks what the server sends
        if (Get-Command wpeutil -ErrorAction SilentlyContinue) {
            wpeutil disablefirewall | Out-Null
            $firewall = $true
        }
        $local = Get-SdsLocalAddress
        $receiver = New-Object SdsMulticastReceiver -ArgumentList $Destination, ([long]$session.sessionId), ([int]$session.blockSize), ([long]$session.fileLength), ([int]$session.totalBlocks)
        $stream = [int]$client.stream
        $listen = {
            $target = $session.streams | Where-Object { $_.index -eq $stream } | Select-Object -First 1
            $receiver.Listen($target.address, $target.port, $local)
        }
        & $listen

        Show-SectionMessage -sectionTitle "Downloading files" -sectionDescription "Setup is receiving the installation image together with other computers."
        Write-Host "`n`n"
        Show-SetupProgressBar -Percent 0 -Redraw -Activity "Setup is receiving the installation image ($([Math]::Round($session.fileLength / 1MB, 1)) MB)..."
        $lastReport = [DateTime]::MinValue
        $lastRequest = [DateTime]::UtcNow
        $lastReceived = 0
        $lastAdvance = [DateTime]::UtcNow
        while (-not $receiver.IsComplete) {
            Start-Sleep -Milliseconds 500
            if ($null -ne $receiver.Error) { throw $receiver.Error }
            $now = [DateTime]::UtcNow
            $received = $receiver.Received
            if ($received -ne $lastReceived) { $lastReceived = $received; $lastAdvance = $now }
            if (($now - $lastAdvance).TotalSeconds -gt 120) { throw "Nothing was received for two minutes. The network may not deliver multicast to this computer." }
            $percent = [Math]::Floor([double]$received * 100 / $session.totalBlocks)
            Show-SetupProgressBar -Percent $percent
            Send-SdsProgress "Multicast" $percent

            if (($now - $lastReport).TotalSeconds -ge 4) {
                $lastReport = $now
                $state = Invoke-SdsApi POST "/api/client/multicast/$($transmission.id)/clients/$($client.id)?percent=$([Math]::Min(99, $percent))"
                if ([int]$state.stream -ne $stream) {
                    # The server moved this computer to a slower or faster stream
                    $stream = [int]$state.stream
                    & $listen
                }
            }
            # After a whole pass, or when it gets quiet, what is missing was lost
            $passed = $receiver.Packets -ge $session.totalBlocks
            $quiet = ($now - $lastAdvance).TotalSeconds -ge 3
            if (($passed -or $quiet) -and (($now - $lastRequest).TotalSeconds -ge 3) -and (-not $receiver.IsComplete)) {
                $lastRequest = $now
                $runs = $receiver.GetMissing(1000, 20000)
                $ranges = @(for ($i = 0; $i -lt $runs.Count; $i += 2) { @{ first = $runs[$i]; count = $runs[$i + 1] } })
                if ($ranges.Count -gt 0) {
                    try {
                        Invoke-SdsApi POST "/api/client/multicast/$($transmission.id)/clients/$($client.id)/nack" @{ ranges = $ranges } | Out-Null
                    } catch {
                        # The queue of the server can be full: they are asked for again. The next report tells if it is more than that.
                    }
                }
            }
        }
        Show-SetupProgressBar -Percent 100
        $receiver.Dispose()
        $receiver = $null
        Hide-SetupProgressBar
        Show-CenteredTextBox -Text "Checking the image . . ." -MaxWidth 100 -CenterOfAll | Out-Host
        if ((Get-FileHash -Path "$Destination" -Algorithm SHA256).Hash -ne $session.sha256) { throw "The received image is damaged." }
        Invoke-SdsApi POST "/api/client/multicast/$($transmission.id)/clients/$($client.id)?percent=100&leave=true" | Out-Null
        $client = $null
        Send-SdsLog -Level Info -Phase "Multicast" -Message "Image received"
        $result = "Done"
    } catch {
        # 409: the server disconnected this computer, and says whether it may download the image instead
        if ((Get-SdsHttpStatus $_) -eq 409) {
            $client = $null
            if (($null -ne $transmission) -and ($null -ne $transmission.session) -and (-not $transmission.session.fallbackToUnicast)) { $result = "Failed" }
        }
        Send-SdsLog -Level Warnings -Phase "Multicast" -Message "The image was not received by multicast: $(Get-SdsErrorMessage $_)"
    } finally {
        if ($null -ne $receiver) { $receiver.Dispose() }
        Hide-SetupProgressBar
        if ($firewall) { wpeutil enablefirewall | Out-Null }
        if ($result -ne "Done") {
            Remove-Item -Path "$Destination" -Force -ErrorAction SilentlyContinue
            if ($null -ne $client) {
                try { Invoke-SdsApi POST "/api/client/multicast/$($transmission.id)/clients/$($client.id)?percent=0&leave=true" | Out-Null } catch { }
            }
        }
    }
    return $result
}
