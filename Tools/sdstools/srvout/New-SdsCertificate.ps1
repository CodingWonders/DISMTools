<#
.SYNOPSIS
    Creates the self-signed HTTPS certificate for the SDS server.

.DESCRIPTION
    Password sign-in from another machine needs HTTPS on the SDS API. This script creates a
    self-signed certificate the server can use for its HTTPS endpoint, so a lab or test server
    works without a certificate authority. In production, prefer a certificate from your CA.

    The certificate covers the computer name (and its FQDN when the computer is in a domain),
    localhost and the machine's IP addresses, because browsers check the name in the address
    bar against the certificate. Its subject is always "CN=SDS Server HTTPS". The server and
    the Web Console find it by its thumbprint, which this script stores in their application
    settings (appsettings.json).

    Steps:
      1. Work out the names and addresses the certificate must cover.
      2. Remove certificates this script created before in the same store (see -KeepExisting).
      3. Create the certificate in <StoreLocation>\My (LocalMachine\My unless told otherwise),
         valid for 2 years from the moment it is created, with a private key that cannot be
         exported. Run the script again to renew it before it expires.
      4. Export the public certificate (.cer) for the browsers that must trust it.
      5. Store the thumbprint in the application settings: Sds:HttpsCertificateThumbprint in the
         server's appsettings.json (next to this script), and HttpsCertificateThumbprint in the
         Web Console's appsettings.json when the console is found on this machine (running,
         installed as a service, or in an SdsWeb folder next to the server's folder).
      6. Restart the SDS service when asked (-Restart), or say what to do next.

    Nothing has to be configured by hand: at startup the server loads the certificate with the
    stored thumbprint and, when it is valid, adds an HTTPS endpoint on port 8352 (setting Sds:HttpsPort) limited to TLS 1.2 and
    1.3, and adds the port to its firewall rule. The Web Console on the same machine then calls
    the API over HTTPS by itself. Explicit Kestrel:Endpoints settings turn this off.

    Ships next to SdsServer.exe. Works with Windows PowerShell 5.1 and PowerShell 7.

.PARAMETER StoreLocation
    LocalMachine (default): the machine store, which the SDS service and an elevated server
    read; needs an elevated prompt. CurrentUser only when the server runs unelevated under
    your own account.

.PARAMETER DnsName
    Host names to cover. Defaults to the computer name, its FQDN when it is in a domain, and
    localhost.

.PARAMETER IPAddress
    IP addresses to cover. Defaults to every IPv4 address in use on this machine (link-local
    169.254.x.x left out), plus 127.0.0.1 and ::1. A browser that opens the server by an
    address the certificate does not list shows a warning, so run the script again after an
    address change.

.PARAMETER ExportPath
    Where to write the public certificate. Defaults to SdsServer.cer next to this script.

.PARAMETER SettingsPath
    The server's appsettings.json. Defaults to appsettings.json next to this script (the
    script ships next to SdsServer.exe).

.PARAMETER WebSettingsPath
    The Web Console's appsettings.json. Defaults to the one of the console found on this
    machine; when none is found, only the server's settings are changed.

.PARAMETER KeepExisting
    Keep certificates this script created before. By default they are removed (with their
    private keys) so the server does not pick an old one. A server that is running keeps using
    the certificate it loaded at startup, so restart it after running this script (-Restart
    does that for the SDS service); until then its HTTPS connections fail.

.PARAMETER Restart
    Restart the SDS Windows service afterwards, when it is running, so HTTPS is on right away.
    Deployments in progress are interrupted.

.EXAMPLE
    .\New-SdsCertificate.ps1 -Restart
    Creates the certificate in LocalMachine\My (run as administrator) and restarts the SDS
    service, which then serves HTTPS on port 8352.

.EXAMPLE
    .\New-SdsCertificate.ps1 -StoreLocation CurrentUser -DnsName sds01,sds01.contoso.com,localhost
    Creates the certificate for a server that runs under your account, for the given names.
#>
[CmdletBinding(SupportsShouldProcess)]
param(
    [ValidateSet('LocalMachine', 'CurrentUser')]
    [string] $StoreLocation = 'LocalMachine',

    [string[]] $DnsName,

    [string[]] $IPAddress,

    # Default worked out below: Windows PowerShell 5.1 leaves $PSScriptRoot empty in param()
    # defaults when the script is started with powershell.exe -File.
    [string] $ExportPath,

    [string] $SettingsPath,

    [string[]] $WebSettingsPath,

    [switch] $KeepExisting,

    [switch] $Restart
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

# Load the modules used below up front, outside -WhatIf: modules loaded on first use inherit it,
# which skips creating their aliases and, in Windows PowerShell 5.1, the Cert: drive itself.
$whatIf = $WhatIfPreference
$WhatIfPreference = $false
# Microsoft.PowerShell.Security (the Cert: drive) is loaded the usual way, by using one of its
# commands: importing it explicitly breaks in Windows PowerShell 5.1 (duplicate type data).
$null = Get-ExecutionPolicy
if (-not (Get-PSDrive -Name Cert -ErrorAction SilentlyContinue)) {
    throw 'The Cert: drive is not available (module Microsoft.PowerShell.Security did not load).'
}
Import-Module CimCmdlets, NetTCPIP, PKI
$WhatIfPreference = $whatIf

$subject = 'CN=SDS Server HTTPS'
$friendlyName = 'SDS Server HTTPS'

# Fixed validity: 2 years from the moment of creation.
$validYears = 2

$scriptFolder = if ($PSScriptRoot) { $PSScriptRoot } else { Split-Path -Parent $MyInvocation.MyCommand.Path }
if (-not $ExportPath) {
    $ExportPath = Join-Path $scriptFolder 'SdsServer.cer'
}
if (-not $SettingsPath) {
    $SettingsPath = Join-Path $scriptFolder 'appsettings.json'
}

# Sets "<Name>": "<Value>" in an appsettings.json file, inside the top-level object $Section
# (or at the top level when $Section is empty). Edits the text in place so comments, order and
# formatting stay as they are; falls back to rewriting the JSON when the file has an unusual shape.
function Set-SdsJsonSetting {
    param([string] $Path, [string] $Section, [string] $Name, [string] $Value)

    $text = [IO.File]::ReadAllText($Path)
    $existing = '("' + [regex]::Escape($Name) + '"\s*:\s*)("[^"]*"|null)'
    if ([regex]::IsMatch($text, $existing)) {
        $text = ([regex] $existing).Replace($text, { param($m) $m.Groups[1].Value + '"' + $Value + '"' }, 1)
    }
    else {
        $open = if ($Section) { '"' + [regex]::Escape($Section) + '"\s*:\s*\{' } else { '\A\s*\{' }
        $match = [regex]::Match($text, $open)
        if ($match.Success) {
            $newline = if ($text.Contains("`r`n")) { "`r`n" } else { "`n" }
            $after = $text.Substring($match.Index + $match.Length)
            $indent = [regex]::Match($after, '\A\s*?\n([ \t]*)"').Groups[1].Value
            if (-not $indent) { $indent = if ($Section) { '    ' } else { '  ' } }
            $isEmpty = [regex]::IsMatch($after, '\A\s*\}')
            $entry = $newline + $indent + '"' + $Name + '": "' + $Value + '"' + $(if ($isEmpty) { '' } else { ',' })
            $text = $text.Insert($match.Index + $match.Length, $entry)
        }
        else {
            $json = $text | ConvertFrom-Json
            if ($Section) {
                if (-not $json.PSObject.Properties[$Section]) {
                    $json | Add-Member -NotePropertyName $Section -NotePropertyValue ([pscustomobject]@{})
                }
                $json.$Section | Add-Member -NotePropertyName $Name -NotePropertyValue $Value -Force
            }
            else {
                $json | Add-Member -NotePropertyName $Name -NotePropertyValue $Value -Force
            }
            $text = $json | ConvertTo-Json -Depth 32
        }
    }

    [IO.File]::WriteAllText($Path, $text, (New-Object Text.UTF8Encoding $false))
}

# appsettings.json files of the Web Console on this machine: the running SdsWeb process, an
# installed service that runs SdsWeb.exe, and an SdsWeb folder next to the server's folder.
function Find-SdsWebSettings {
    $folders = @()
    $folders += @(Get-Process -Name 'SdsWeb' -ErrorAction SilentlyContinue |
        ForEach-Object { try { Split-Path -Parent $_.Path } catch { } })
    $folders += @(Get-CimInstance Win32_Service -ErrorAction SilentlyContinue |
        Where-Object { $_.PathName -match 'SdsWeb\.exe' } |
        ForEach-Object { Split-Path -Parent ($_.PathName -replace '^\s*"?([^"]*?SdsWeb\.exe).*$', '$1') })
    $folders += Join-Path (Split-Path -Parent $scriptFolder) 'SdsWeb'
    $folders += $scriptFolder
    @($folders |
        Where-Object { $_ -and ((Test-Path (Join-Path $_ 'SdsWeb.exe')) -or (Test-Path (Join-Path $_ 'SdsWeb.dll'))) } |
        ForEach-Object { Join-Path $_ 'appsettings.json' } |
        Where-Object { Test-Path $_ } |
        ForEach-Object { (Resolve-Path $_).Path } |
        Select-Object -Unique)
}

# Windows Server 2012 and 2012 R2 (NT 6.2 / 6.3) ship the first version of New-SelfSignedCertificate,
# which only takes -DnsName, -CertStoreLocation and -CloneCert. There, the same certificate is made
# with the CertEnroll COM API instead. Every other system keeps using New-SelfSignedCertificate.
function Test-SdsWindowsServer2012 {
    $os = Get-CimInstance Win32_OperatingSystem
    $version = [version] $os.Version
    # ProductType: 1 = workstation, 2 = domain controller, 3 = server.
    ($os.ProductType -ne 1) -and ($version.Major -eq 6) -and ($version.Minor -eq 2 -or $version.Minor -eq 3)
}

# Creates the same certificate New-SelfSignedCertificate makes below (RSA 2048 in the Microsoft
# Software Key Storage Provider, non-exportable key, SHA256, Digital Signature and Key Encipherment,
# Server Authentication, the given SANs) with CertEnroll, and returns it from the store.
function New-SdsCertificateWithCertEnroll {
    param(
        [string] $Subject,
        [string] $FriendlyName,
        [string[]] $DnsName,
        [string[]] $IPAddress,
        [string] $StoreLocation,
        [datetime] $NotBefore,
        [datetime] $NotAfter
    )

    $machine = $StoreLocation -eq 'LocalMachine'

    $name = New-Object -ComObject X509Enrollment.CX500DistinguishedName
    $name.Encode($Subject, 0)                                   # XCN_CERT_NAME_STR_NONE

    $rsa = New-Object -ComObject X509Enrollment.CObjectId
    $rsa.InitializeFromAlgorithmName(3, 0, 0, 'RSA')            # XCN_CRYPT_PUBKEY_ALG_OID_GROUP_ID

    $key = New-Object -ComObject X509Enrollment.CX509PrivateKey
    $key.ProviderName = 'Microsoft Software Key Storage Provider'
    $key.Algorithm = $rsa
    $key.Length = 2048
    $key.KeySpec = 0                                            # XCN_AT_NONE (CNG key)
    $key.KeyUsage = 0x3                                         # XCN_NCRYPT_ALLOW_DECRYPT_FLAG | XCN_NCRYPT_ALLOW_SIGNING_FLAG
    $key.ExportPolicy = 0                                       # XCN_NCRYPT_ALLOW_EXPORT_NONE
    $key.MachineContext = $machine
    $key.Create()

    try {
        $request = New-Object -ComObject X509Enrollment.CX509CertificateRequestCertificate
        $context = if ($machine) { 2 } else { 1 }               # ContextMachine / ContextUser
        $request.InitializeFromPrivateKey($context, $key, '')
        $request.Subject = $name
        $request.Issuer = $name
        # CertEnroll reads these dates as UTC.
        $request.NotBefore = $NotBefore.ToUniversalTime()
        $request.NotAfter = $NotAfter.ToUniversalTime()

        $keyUsage = New-Object -ComObject X509Enrollment.CX509ExtensionKeyUsage
        $keyUsage.InitializeEncode(0x80 -bor 0x20)              # DigitalSignature | KeyEncipherment
        $keyUsage.Critical = $true
        $request.X509Extensions.Add($keyUsage)

        $serverAuth = New-Object -ComObject X509Enrollment.CObjectId
        $serverAuth.InitializeFromValue('1.3.6.1.5.5.7.3.1')
        $usages = New-Object -ComObject X509Enrollment.CObjectIds
        $usages.Add($serverAuth)
        $enhancedKeyUsage = New-Object -ComObject X509Enrollment.CX509ExtensionEnhancedKeyUsage
        $enhancedKeyUsage.InitializeEncode($usages)
        $request.X509Extensions.Add($enhancedKeyUsage)

        $alternativeNames = New-Object -ComObject X509Enrollment.CAlternativeNames
        foreach ($dns in $DnsName) {
            $entry = New-Object -ComObject X509Enrollment.CAlternativeName
            $entry.InitializeFromString(3, $dns)                # XCN_CERT_ALT_NAME_DNS_NAME
            $alternativeNames.Add($entry)
        }
        foreach ($address in $IPAddress) {
            $bytes = ([Net.IPAddress]::Parse($address)).GetAddressBytes()
            $entry = New-Object -ComObject X509Enrollment.CAlternativeName
            $entry.InitializeFromRawData(8, 1, [Convert]::ToBase64String($bytes))   # XCN_CERT_ALT_NAME_IP_ADDRESS, XCN_CRYPT_STRING_BASE64
            $alternativeNames.Add($entry)
        }
        $sanExtension = New-Object -ComObject X509Enrollment.CX509ExtensionAlternativeNames
        $sanExtension.InitializeEncode($alternativeNames)
        $request.X509Extensions.Add($sanExtension)

        $sha256 = New-Object -ComObject X509Enrollment.CObjectId
        $sha256.InitializeFromAlgorithmName(1, 0, 0, 'SHA256')  # XCN_CRYPT_HASH_ALG_OID_GROUP_ID
        $request.HashAlgorithm = $sha256
        $request.Encode()

        $enrollment = New-Object -ComObject X509Enrollment.CX509Enrollment
        $enrollment.InitializeFromRequest($request)
        $enrollment.CertificateFriendlyName = $FriendlyName
        $signed = $enrollment.CreateRequest(1)                  # XCN_CRYPT_STRING_BASE64
        $enrollment.InstallResponse(2, $signed, 1, '')          # AllowUntrustedRoot
    }
    catch {
        # Do not leave an orphaned private key behind when the certificate could not be made.
        try { $key.Delete() } catch { }
        throw
    }

    $thumbprint = (New-Object Security.Cryptography.X509Certificates.X509Certificate2 (, [Convert]::FromBase64String($signed))).Thumbprint
    Get-Item -Path "Cert:\$StoreLocation\My\$thumbprint"
}

$storePath = "Cert:\$StoreLocation\My"

if ($StoreLocation -eq 'LocalMachine') {
    $principal = [Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()
    if (-not $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {
        throw 'Creating a certificate in LocalMachine\My needs an elevated prompt. Run PowerShell as administrator, or use -StoreLocation CurrentUser when the server runs under your account.'
    }
}

# ---------------------------------------------------------------------
# Step 1: names and addresses
# ---------------------------------------------------------------------
if (-not $DnsName) {
    $DnsName = @($env:COMPUTERNAME)
    $computer = Get-CimInstance Win32_ComputerSystem
    if ($computer.PartOfDomain) {
        $DnsName += "$($env:COMPUTERNAME).$($computer.Domain)".ToLowerInvariant()
    }
    $DnsName += 'localhost'
}

if (-not $IPAddress) {
    $IPAddress = @(Get-NetIPAddress -AddressFamily IPv4 |
        Where-Object { $_.IPAddress -notlike '169.254.*' -and $_.IPAddress -ne '127.0.0.1' } |
        Select-Object -ExpandProperty IPAddress)
    $IPAddress += '127.0.0.1', '::1'
}

foreach ($address in $IPAddress) {
    $parsed = $null
    if (-not [Net.IPAddress]::TryParse($address, [ref] $parsed)) {
        throw "'$address' is not an IP address."
    }
}

$DnsName = @($DnsName | Select-Object -Unique)
$IPAddress = @($IPAddress | Select-Object -Unique)
$san = @($DnsName | ForEach-Object { "DNS=$_" }) + @($IPAddress | ForEach-Object { "IPAddress=$_" })

# ---------------------------------------------------------------------
# Step 2: previous certificates from this script
# ---------------------------------------------------------------------
$removedPrevious = $false
if (-not $KeepExisting) {
    $previous = @(Get-ChildItem $storePath | Where-Object { $_.FriendlyName -eq $friendlyName -and $_.Subject -eq $subject })
    foreach ($old in $previous) {
        if ($PSCmdlet.ShouldProcess("$storePath\$($old.Thumbprint) (expires $($old.NotAfter))", 'Remove previous SDS certificate and its private key')) {
            Remove-Item -Path "$storePath\$($old.Thumbprint)" -DeleteKey
            $removedPrevious = $true
        }
    }
}

# ---------------------------------------------------------------------
# Step 3: the certificate
# ---------------------------------------------------------------------
if (-not $PSCmdlet.ShouldProcess($storePath, "Create '$subject' for $($san -join ', ')")) {
    return
}

$createdAt = Get-Date
if (Test-SdsWindowsServer2012) {
    Write-Verbose 'Windows Server 2012 / 2012 R2: creating the certificate with CertEnroll.'
    $certificate = New-SdsCertificateWithCertEnroll `
        -Subject $subject `
        -FriendlyName $friendlyName `
        -DnsName $DnsName `
        -IPAddress $IPAddress `
        -StoreLocation $StoreLocation `
        -NotBefore $createdAt `
        -NotAfter $createdAt.AddYears($validYears)
}
else {
    $certificate = New-SelfSignedCertificate `
        -Subject $subject `
        -FriendlyName $friendlyName `
        -TextExtension @("2.5.29.17={text}$($san -join '&')") `
        -CertStoreLocation $storePath `
        -Type SSLServerAuthentication `
        -Provider 'Microsoft Software Key Storage Provider' `
        -KeyAlgorithm RSA `
        -KeyLength 2048 `
        -HashAlgorithm SHA256 `
        -KeyUsage DigitalSignature, KeyEncipherment `
        -KeyExportPolicy NonExportable `
        -NotBefore $createdAt `
        -NotAfter $createdAt.AddYears($validYears)
}

# ---------------------------------------------------------------------
# Step 4: public certificate for the browsers
# ---------------------------------------------------------------------
$exportFolder = Split-Path -Parent $ExportPath
if ($exportFolder -and -not (Test-Path $exportFolder)) {
    New-Item -ItemType Directory -Path $exportFolder | Out-Null
}
Export-Certificate -Cert $certificate -FilePath $ExportPath -Type CERT | Out-Null

# ---------------------------------------------------------------------
# Step 5: thumbprint in the application settings
# ---------------------------------------------------------------------
$thumbprint = $certificate.Thumbprint
$storedIn = @()
if (Test-Path $SettingsPath) {
    Set-SdsJsonSetting -Path $SettingsPath -Section 'Sds' -Name 'HttpsCertificateThumbprint' -Value $thumbprint
    $storedIn += $SettingsPath
}
else {
    Write-Warning "$SettingsPath does not exist, so the server's setting Sds:HttpsCertificateThumbprint was not set. Set it to $thumbprint, or run the script with -SettingsPath."
}

if (-not $WebSettingsPath) {
    $WebSettingsPath = Find-SdsWebSettings
}
foreach ($webSettings in @($WebSettingsPath)) {
    if (-not (Test-Path $webSettings)) {
        Write-Warning "$webSettings does not exist; the Web Console's setting HttpsCertificateThumbprint was not set there."
        continue
    }
    Set-SdsJsonSetting -Path $webSettings -Section '' -Name 'HttpsCertificateThumbprint' -Value $thumbprint
    $storedIn += $webSettings
}

# ---------------------------------------------------------------------
# Step 6: what to do next
# ---------------------------------------------------------------------
Write-Host ''
Write-Host "Created $subject in $storePath" -ForegroundColor Green
Write-Host "  Thumbprint : $($certificate.Thumbprint)"
Write-Host "  Valid      : $($certificate.NotBefore) to $($certificate.NotAfter) ($validYears years)"
Write-Host "  Covers     : $($san -join ', ')"
Write-Host "  Public cert: $ExportPath"
foreach ($file in $storedIn) {
    Write-Host "  Stored in  : $file"
}
Write-Host ''
$service = Get-Service -Name 'SDS' -ErrorAction SilentlyContinue
$restarted = $false
if ($Restart -and $service -and $service.Status -eq 'Running') {
    if ($PSCmdlet.ShouldProcess('Windows service SDS', 'Restart')) {
        Restart-Service -Name 'SDS'
        $restarted = $true
        Write-Host 'Restarted the SDS service. HTTPS is now on (port 8352 unless Sds:HttpsPort says otherwise).' -ForegroundColor Green
    }
}
else {
    Write-Host 'Restart the SDS server: it loads this certificate and turns on HTTPS by itself (port 8352'
    Write-Host 'unless Sds:HttpsPort says otherwise), opens the port in its firewall rule, and the Web'
    Write-Host 'Console on this machine (restart it too) answers https:// on its port and redirects http://'
    Write-Host 'there. Nothing has to be edited.'
    if ($service) {
        Write-Host 'The SDS service can be restarted with: Restart-Service SDS (or run this script with -Restart).'
    }
}

# A running server loads the certificate once, at startup. If it is still using the one just
# removed, its key is gone and every HTTPS connection fails until the server restarts.
if (-not $restarted -and $removedPrevious -and (Get-Process -Name 'SdsServer' -ErrorAction SilentlyContinue)) {
    Write-Host ''
    Write-Warning 'SdsServer is running and still uses the previous certificate, which was just removed together with its private key. HTTPS connections to it fail until it is restarted: restart it now.'
}
Write-Host ''
Write-Host 'Browsers do not trust a self-signed certificate. The Web Console handles it: on the sign-in'
Write-Host 'page, a browser that has not accepted the certificate is taken to the warning once and back.'
Write-Host "To avoid the warning altogether, import $(Split-Path -Leaf $ExportPath) on the client machines."
