Imports System.IO
Imports System.Net
Imports System.Text

Namespace Services

    ''' <summary>
    ''' Sets up the DHCP Server role of this computer for network boot, next to a SharpPXE that does not answer DHCP
    ''' itself. Every scope with the address of this server gets policies, because a client asks twice: the firmware
    ''' needs the boot file for its architecture, and iPXE, which that file starts, needs the address of boot.ipxe.
    ''' With one option 67 for everybody iPXE gets no script, or loads itself again.
    ''' </summary>
    ''' <remarks>
    ''' Uses the DhcpServer module of Windows PowerShell, which is there when the role is (Windows Server 2012 and later).
    ''' It can run again: its policies are updated, and other policies are left alone.
    ''' </remarks>
    Public NotInheritable Class DhcpBootSetup

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("DhcpBootSetup")

        Private Sub New()
        End Sub

        ''' <summary>
        ''' Applies the settings. Throws when that fails, with a message fit for the user.
        ''' </summary>
        ''' <param name="server">IPv4 address of this server on the network the clients boot from.</param>
        ''' <param name="scriptUrl">Address of boot.ipxe.</param>
        ''' <param name="bios">Boot file for BIOS clients. An empty one gets no policy, as with the other files.</param>
        ''' <param name="backupFolder">Where the DHCP configuration is saved before it is changed.</param>
        ''' <param name="log">Gets what was done, a line at a time.</param>
        Public Shared Sub Apply(server As String, scriptUrl As String, bios As String, uefiX64 As String, uefiIa32 As String, uefiArm64 As String, backupFolder As String, log As Action(Of String))
            Dim address As IPAddress = Nothing
            If Not IPAddress.TryParse(server, address) OrElse address.AddressFamily <> Sockets.AddressFamily.InterNetwork OrElse IPAddress.IsLoopback(address) Then
                Throw New InvalidOperationException(Loc("NoServerAddress.Message"))
            End If
            Directory.CreateDirectory(backupFolder)
            Dim backup As String = Path.Combine(backupFolder, "DhcpBackup_" & Date.Now.ToString("yyyyMMdd_HHmmss", Globalization.CultureInfo.InvariantCulture) & ".xml")

            Dim script As New StringBuilder()
            script.AppendLine("$server = " & Quote(server))
            script.AppendLine("$scriptUrl = " & Quote(scriptUrl))
            script.AppendLine("$backup = " & Quote(backup))
            script.AppendLine("$bios = " & Quote(bios))
            script.AppendLine("$x64 = " & Quote(uefiX64))
            script.AppendLine("$ia32 = " & Quote(uefiIa32))
            script.AppendLine("$arm64 = " & Quote(uefiArm64))
            script.AppendLine(ScriptText)

            Dim failure As String = Nothing
            Dim info As New ProcessStartInfo(PowerShellPath(), "-NoProfile -NonInteractive -ExecutionPolicy Bypass -EncodedCommand " & Convert.ToBase64String(Encoding.Unicode.GetBytes(script.ToString()))) With {
                .UseShellExecute = False,
                .CreateNoWindow = True,
                .RedirectStandardOutput = True,
                .StandardOutputEncoding = Encoding.UTF8,
                .WorkingDirectory = Environment.SystemDirectory}
            Dim done As Boolean = False
            Using p As Process = Process.Start(info)
                Do
                    Dim line As String = p.StandardOutput.ReadLine()
                    If line Is Nothing Then Exit Do
                    Dim parts As String() = line.Split(ControlChars.Tab)
                    Select Case parts(0)
                        Case "BACKUP"
                            log(Loc.Format("Backup.Message", parts(1)))
                        Case "OPTION60"
                            log(Loc("Option60Removed.Message"))
                        Case "POLICY"
                            log(Loc.Format("Policy.Message", parts(1), parts(2), parts(3)))
                        Case "INACTIVE"
                            log(Loc.Format("ScopeInactive.Message", parts(1)))
                        Case "NOTAUTHORIZED"
                            log(Loc.Format("NotAuthorized.Message", parts(1)))
                        Case "NOSCOPE"
                            failure = Loc.Format("NoScope.Message", server)
                        Case "ERROR"
                            failure = parts(1)
                        Case "DONE"
                            done = True
                    End Select
                Loop
                p.WaitForExit()
                If failure Is Nothing AndAlso Not done Then failure = Loc.Format("PowerShellEnded.Message", p.ExitCode)
            End Using
            If failure IsNot Nothing Then Throw New InvalidOperationException(failure)
        End Sub

        Private Shared Function PowerShellPath() As String
            Return Path.Combine(Environment.SystemDirectory, "WindowsPowerShell", "v1.0", "powershell.exe")
        End Function

        ''' <summary>A PowerShell string literal.</summary>
        Private Shared Function Quote(value As String) As String
            Return "'" & If(value, String.Empty).Replace("'", "''") & "'"
        End Function

        ''' <summary>
        ''' Says what it does with one line per item: a word, and values after tabs. A client sends more than the name of
        ''' its architecture ("PXEClient:Arch:00007:UNDI:003016"), so its vendor class is compared with a wildcard.
        ''' </summary>
        Private Shared ReadOnly ScriptText As String = <![CDATA[
$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'
[Console]::OutputEncoding = New-Object Text.UTF8Encoding $false
function Say { [Console]::Out.WriteLine((($args | ForEach-Object { ([string]$_) -replace '\s+', ' ' }) -join "`t")) }
function Get-Network($address, $mask) {
    $a = ([Net.IPAddress]$address).GetAddressBytes(); $m = ([Net.IPAddress]$mask).GetAddressBytes()
    (0..3 | ForEach-Object { $a[$_] -band $m[$_] }) -join '.'
}
function Get-ClassName($type, $data, $name) {
    $found = Get-DhcpServerv4Class -Type $type | Where-Object { $_.AsciiData -ceq $data } | Select-Object -First 1
    if ($found) { return [string]$found.Name }
    Add-DhcpServerv4Class -Name $name -Type $type -Data $data
    $name
}
function Set-BootPolicy($scope, $name, $file, $condition) {
    # Created again rather than changed, so that its conditions are always these.
    Get-DhcpServerv4Policy -ScopeId $scope -ErrorAction SilentlyContinue | Where-Object { $_.Name -eq $name } | Remove-DhcpServerv4Policy
    Add-DhcpServerv4Policy -Name $name -ScopeId $scope -Condition OR @condition
    Set-DhcpServerv4OptionValue -ScopeId $scope -PolicyName $name -OptionId 67 -Value $file
    Say POLICY $scope $name $file
}
try {
    Import-Module DhcpServer
    $scopes = @(Get-DhcpServerv4Scope | Where-Object { (Get-Network $server $_.SubnetMask) -eq [string]$_.ScopeId })
    if ($scopes.Count -eq 0) { Say NOSCOPE; exit 0 }
    Export-DhcpServer -File $backup -Force
    Say BACKUP $backup

    # WDS leaves option 60 behind. It sends clients to a boot service on port 4011 that SharpPXE does not run in this mode.
    $removed = $false
    if (Get-DhcpServerv4OptionValue -OptionId 60 -ErrorAction SilentlyContinue) { Remove-DhcpServerv4OptionValue -OptionId 60; $removed = $true }
    foreach ($s in $scopes) {
        if (Get-DhcpServerv4OptionValue -ScopeId $s.ScopeId -OptionId 60 -ErrorAction SilentlyContinue) { Remove-DhcpServerv4OptionValue -ScopeId $s.ScopeId -OptionId 60; $removed = $true }
    }
    if ($removed) { Say OPTION60 }

    $ipxe = Get-ClassName User 'iPXE' 'iPXE'
    $clients = @(
        @('SDS UEFI x64', $x64, @('00007', '00009')),
        @('SDS UEFI IA32', $ia32, @('00006')),
        @('SDS UEFI ARM64', $arm64, @('00011')),
        @('SDS BIOS', $bios, @('00000')))
    foreach ($s in $scopes) {
        $id = [string]$s.ScopeId
        Set-DhcpServerv4OptionValue -ScopeId $id -OptionId 66 -Value $server
        foreach ($c in $clients) {
            if (-not $c[1]) {
                Get-DhcpServerv4Policy -ScopeId $id -ErrorAction SilentlyContinue | Where-Object { $_.Name -eq $c[0] } | Remove-DhcpServerv4Policy
                continue
            }
            $match = @('EQ')
            foreach ($a in $c[2]) { $match += (Get-ClassName Vendor "PXEClient:Arch:$a" "SDS PXE arch $a") + '*' }
            Set-BootPolicy $id $c[0] $c[1] @{ VendorClass = $match }
        }
        # iPXE sends the vendor class of the firmware as well: its policy has to come first.
        Set-BootPolicy $id 'SDS iPXE' $scriptUrl @{ UserClass = @('EQ', $ipxe); ProcessingOrder = 1 }
        if ([string]$s.State -ne 'Active') { Say INACTIVE $id }
    }

    # In a domain, Windows only hands out addresses from servers that are authorized in Active Directory.
    if ((Get-WmiObject Win32_ComputerSystem).PartOfDomain) {
        try { if (-not (Get-DhcpServerInDC | Where-Object { [string]$_.IPAddress -eq $server })) { Say NOTAUTHORIZED $server } } catch { }
    }
    Say DONE
} catch { Say ERROR $_.Exception.Message }
]]>.Value

    End Class

End Namespace
