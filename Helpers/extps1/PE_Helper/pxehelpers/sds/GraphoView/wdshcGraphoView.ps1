$global:images = $null

if (-not (Test-Path -Path "$PSScriptRoot\images.json" -PathType Leaf)) {
    return
}

if (Test-Path -Path "$PSScriptRoot\rescan" -PathType Leaf) {
    Remove-Item -Path "$PSScriptRoot\rescan" -Force
}

$global:imageGroupArray = @()
$global:imageFilesArray = @()

$global:selectedImageGroup = ""
$selectedImageName = ""
$global:selectedImageFileName = ""

$ImgGroupCombo_SelectedIndexChanged = {
    if ($null -ne $global:images) {
        $global:selectedImageGroup = $global:imageGroupArray[$ImgGroupCombo.SelectedIndex]
        # In the order of the name list, so that the same position is the same image in both
        $global:imageFilesArray = @($global:images | Where-Object { $_.ImageGroup -eq "$global:selectedImageGroup" })

        $ImgNameCombo.Items.Clear()
        foreach ($groupImage in $global:imageFilesArray) { $ImgNameCombo.Items.Add($groupImage.Name) | Out-Null }
        $preselected = 0
        for ($i = 0; $i -lt $global:imageFilesArray.Count; $i++) { if ($global:imageFilesArray[$i].Preselected) { $preselected = $i } }
        $ImgNameCombo.SelectedIndex = $preselected
    }
}

$ImgNameCombo_SelectedIndexChanged = {
    if (($null -ne $global:images) -and ($ImgNameCombo.SelectedIndex -ge 0)) {
        $selectedImage = $global:imageFilesArray[$ImgNameCombo.SelectedIndex]
        $global:selectedImageFileName = $selectedImage.FileName

        $ImageDetailsTB.Text = @"
File Name: $($selectedImage.FileName)
Image Name: $($selectedImage.Name)
Image Description: $($selectedImage.Description)
Image Group: $($selectedImage.ImageGroup)
Architecture: $($selectedImage.Architecture)
Languages: $($selectedImage.Languages) (default: $($selectedImage.DefaultLanguage))
Size: $([Math]::Round($selectedImage.Size / 1GB, 2)) GB
Last Modification Time (UTC): $($selectedImage.LastModifyUtc)
Version: $($selectedImage.Version)
Answer file in the server: $(if ($selectedImage.HasUnattend) { "Yes" } else { "No" })
Priority in SDS server: $($selectedImage.Priority)
"@
    }
}

$Select_Button_Click = {
    $WDSHCImagePicker.DialogResult = 'OK'
    $WDSHCImagePicker.Close()
}

$Refresh_Button_Click = {
    New-Item -Path "$PSScriptRoot\rescan" -Force
    $WDSHCImagePicker.DialogResult = 'Cancel'
    $WDSHCImagePicker.Close()
}

Add-Type -AssemblyName System.Windows.Forms
. (Join-Path $PSScriptRoot 'wdshcGraphoView.designer.ps1') | Out-Null
# Room for all the details of an image
$WDSHCImagePicker.ClientSize = New-Object -TypeName System.Drawing.Size -ArgumentList 624, 410

$response = Get-Content -Path "$PSScriptRoot\images.json" -Encoding UTF8 -Raw | ConvertFrom-Json
if ($null -ne $response) {
    $global:images = @($response | ForEach-Object { $_ })
    $global:imageGroupArray = @($global:images | Select-Object -ExpandProperty ImageGroup -Unique)
}

$ImgGroupCombo.Items.Clear()
foreach ($imageGroup in $global:imageGroupArray) { $ImgGroupCombo.Items.Add($imageGroup) | Out-Null }

# Start with the image that SDS Manager has for this computer, or else with the one with the highest priority
$preselectedImage = $global:images | Where-Object { $_.Preselected } | Select-Object -First 1
$startGroup = 0
if ($null -ne $preselectedImage) { $startGroup = [Array]::IndexOf($global:imageGroupArray, $preselectedImage.ImageGroup) }
$ImgGroupCombo.SelectedIndex = $startGroup

$WDSHCImagePicker.ShowDialog() | Out-Null

if ($WDSHCImagePicker.DialogResult -eq 'OK') {
    # Output the selected information to a file
    @{"image" = $global:selectedImageFileName; "group" = $global:selectedImageGroup} | ConvertTo-Json | Out-File "$PSScriptRoot\selected.json" -Encoding UTF8 -Force
}