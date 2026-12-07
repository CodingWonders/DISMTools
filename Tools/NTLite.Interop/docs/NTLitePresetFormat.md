# NTLite preset format

This document describes the XML files that NTLite uses to store presets, and how `NTLite.Interop` reads and writes them.

**It is unofficial.** NTLite does not publish a schema that we could find. Everything here comes from studying 60 presets: the 4 samples in this repository and 56 public ones, some of which are copies or variants of others. They were saved by 40 NTLite versions, from 1.3.1.5060 (2017) to 2026.11.13137 (2026). Your presets may have elements that are not listed here.

Meanings are marked by how certain they are:

| Mark | Meaning |
|---|---|
| **C** | Confirmed: evident from the files, or documented by Microsoft |
| **I** | Inferred: fits every file we saw, but not documented |
| **U** | Unknown |

Version ranges such as "2.3.4 to 2024.7" are the oldest and newest versions **in which we saw** something. The real ranges can be wider.

## Contents

1. [Overview](#1-overview)
2. [Structure at a glance](#2-structure-at-a-glance)
3. [Conventions](#3-conventions)
4. [Section reference](#4-section-reference)
5. [Details that are easy to miss](#5-details-that-are-easy-to-miss)
6. [Dated snapshots](#6-dated-snapshots)
7. [Differences between versions](#7-differences-between-versions)
8. [Open questions](#8-open-questions)

## 1. Overview

A preset records the changes to make to a Windows image: what to remove, add and configure, and how to save the result. It does not contain the files it uses. Updates, drivers and scripts are stored as paths.

| Property | Value |
|---|---|
| Location | `C:\Program Files\NTLite\Presets` in a default installation |
| Extension | `.xml` |
| Encoding | UTF-8. Most files have a byte order mark, but not all |
| Root element | `Preset` |
| Namespace | `urn:schemas-nliteos-com:pn.v1` |

NTLite's `settings.xml` uses **the same namespace**, but its root element is `GeneralOptions`. Check both the namespace and the root name to identify a preset. `NTLite.Interop` throws `InvalidDataException` for anything else.

The namespace has been the same since 2017, so it does not tell you which variant of the format a file uses. See [section 7](#7-differences-between-versions).

## 2. Structure at a glance

This skeleton has every element and attribute we saw, including old ones. No real preset has all of them. The contents of `component` elements are left out, because they follow Microsoft's answer file settings.

```xml
<?xml version="1.0" encoding="utf-8"?>
<Preset isAutoSaved="false" xmlns="urn:schemas-nliteos-com:pn.v1">
  <!-- Information about the preset -->
  <Date selected="02/18/2026 18:47:11">02/18/2026 18:47:11</Date>
  <Version>1.1</Version>
  <AppInfo>
    <Version>2026.1.10761</Version>
    <Licensed>No</Licensed>
    <Protections>Yes</Protections>
    <Host>Windows 11 Professional 25H2 x64 - 10.0.26200.7840 (en-US)</Host>
  </AppInfo>
  <ImageInfo>
    <Version mode="offline">Windows 11 Professional 24H2 x64 - 10.0.26100.1742 (en-US)</Version>
    <GUID>{00000000-0000-0000-0000-000000000000}</GUID>
  </ImageInfo>

  <!-- What to remove, and what to protect from removal -->
  <RemoveComponents AppRemovalMode="DISM" RemovalMode="Custom" RemovalModeAppCleanup="false" RemovalModeLegacy="true">
    <c>zipfolder 'Zip &amp; Cab folder'</c>
  </RemoveComponents>
  <RemoveComponents date="02/17/2026 10:00:00" />            <!-- Older snapshot: see section 6 -->
  <Compatibility protectHidden="true">
    <ComponentFeatures>
      <Feature enabled="yes">Printing</Feature>
    </ComponentFeatures>
    <MachineDrivers>
      <Machine enabled="yes">HostMachine</Machine>
    </MachineDrivers>
  </Compatibility>
  <Compatibility date="02/17/2026 10:00:00" />

  <!-- Windows features and capabilities -->
  <Features>
    <Feature name="Microsoft-Hyper-V-All">true</Feature>
  </Features>
  <Features date="02/17/2026 10:00:00" />

  <!-- Updates, language packs and apps to add -->
  <Packages>
    <Options>
      <CleanHotfixedLeftovers>1</CleanHotfixedLeftovers>
      <OptimizeAppX>false</OptimizeAppX>
      <UpdateBootManager>false</UpdateBootManager>
      <CleanApps>true</CleanApps>
    </Options>
    <File>C:\Updates\update.msu</File>
  </Packages>
  <Packages date="02/17/2026 10:00:00" />
  <AddPackages>                                              <!-- Old form of Packages -->
    <Package>C:\Updates\update.cab</Package>
  </AddPackages>
  <Commands>
    <PostUpdates></PostUpdates>
  </Commands>

  <!-- Drivers to add -->
  <Drivers showHidden="true">                                <!-- showHidden: old -->
    <Options>
      <ReuseDriverCache>false</ReuseDriverCache>
      <ShowHidden>true</ShowHidden>
    </Options>
    <File>C:\Drivers\driver.inf</File>
    <AddDrivers>                                             <!-- Old form of File -->
      <Driver>C:\Drivers\driver.inf</Driver>
    </AddDrivers>
  </Drivers>
  <Drivers date="02/17/2026 10:00:00" />

  <!-- Unattended setup -->
  <Unattended mode="1">
    <OEMSetupComplete>false</OEMSetupComplete>
    <AnswerFileLocationPanther>true</AnswerFileLocationPanther>
    <AnswerFileLocationBoot>false</AnswerFileLocationBoot>
    <SaveBothArch>false</SaveBothArch>
    <EditionPrompt>false</EditionPrompt>
    <settings pass="specialize">
      <component name="Microsoft-Windows-Shell-Setup">
        <ComputerName>TEST</ComputerName>
      </component>
    </settings>
  </Unattended>
  <Unattended date="02/17/2026 10:00:00" />

  <!-- Settings, services and scheduled tasks -->
  <Tweaks>
    <Settings>
      <TweakGroup name="Explorer">
        <Tweak name="Advanced\HideFileExt">0</Tweak>
      </TweakGroup>
    </Settings>
    <Settings date="02/17/2026 10:00:00" />
    <Services>
      <TweakGroup name="services">
        <Tweak name="WSearch\WSearch">4</Tweak>
      </TweakGroup>
    </Services>
    <Services date="02/17/2026 10:00:00" />
    <ExtraServices>
      <TweakGroup name="drivers">
        <Tweak name="Beep\Beep">4</Tweak>
      </TweakGroup>
    </ExtraServices>
    <ScheduledTasks>
      <TweakGroup name="Tree\Microsoft\Windows\Chkdsk">
        <Tweak name="ProactiveScan\ProactiveScan">remove</Tweak>
      </TweakGroup>
    </ScheduledTasks>
    <Machine />                                              <!-- Old, always empty -->
    <Users />                                                <!-- Old, always empty -->
  </Tweaks>

  <!-- How to save the image -->
  <ApplyOptions>
    <ImageTasks>
      <Task>imageSaveRebuild</Task>
      <Task>imageFormatWim</Task>
      <Task exclusiveOnly="true">tweaksettings_install.wim_01_Professional_64</Task>
    </ImageTasks>
    <AutoIsoFile>NTLite.iso</AutoIsoFile>
    <AutoIsoLabel>NTLite</AutoIsoLabel>
    <AutoSplitSize>4000</AutoSplitSize>
    <WinReMode>Sync</WinReMode>
    <Commands>
      <PostApply></PostApply>
    </Commands>
    <CleanHotfixedLeftovers>0</CleanHotfixedLeftovers>       <!-- Old: now in Packages/Options -->
    <OptimizeAppX>false</OptimizeAppX>                       <!-- Old: now in Packages/Options -->
    <ReuseDriverCache>false</ReuseDriverCache>               <!-- Old: now in Drivers/Options -->
    <SealFeatures>false</SealFeatures>                       <!-- Old -->
  </ApplyOptions>
  <ApplyOptions date="02/17/2026 10:00:00" />

  <!-- What to run after Windows is installed -->
  <Execution BeforeLogonMode="0">
    <Remove>
      <Item type="18">
        <PathOriginal>C:\Image\sources\$OEM$\$$\Setup\FilesU\old.bat</PathOriginal>
        <ParamsOriginal></ParamsOriginal>
        <IndexOriginal>1004</IndexOriginal>
      </Item>
    </Remove>
    <Change>
      <Item type="23">
        <Path>C:\Image\sources\$OEM$\$$\Tools\</Path>
        <Params></Params>
        <DestMode>1</DestMode>
        <DestPath>\Windows\NewTools\</DestPath>
        <Index>1</Index>
        <PathOriginal>C:\Image\sources\$OEM$\$$\Tools\</PathOriginal>
        <ParamsOriginal></ParamsOriginal>
        <IndexOriginal>0</IndexOriginal>
        <DestPathOriginal>\$OEM$\$$\Tools\</DestPathOriginal>
      </Item>
    </Change>
    <Add>
      <Item type="23">
        <Path>C:\Tools</Path>
        <Params></Params>
        <DestMode>1</DestMode>
        <DestPath>\Windows\Tools\</DestPath>
        <Index>0</Index>
      </Item>
    </Add>
  </Execution>
  <Execution date="02/17/2026 10:00:00" />

  <!-- Registry files and power schemes -->
  <Registry>
    <File>C:\Tweaks\tweaks.reg</File>
    <Item>C:\Tweaks\tweaks.reg</Item>                        <!-- Old form of File -->
    <PowerScheme guid="381b4222-f694-41f0-9685-ff5bb260df2e" type="3" activate="true" remove="true">
      <FriendlyName>My power plan</FriendlyName>
      <Description>My description</Description>
    </PowerScheme>
  </Registry>
  <Registry date="02/17/2026 10:00:00" />
</Preset>
```

## 3. Conventions

**Dates** are `MM/dd/yyyy HH:mm:ss`, with the month first, whatever the language of the computer. Versions 1.3.1 to 1.6.3 leave out the seconds. There is no time zone; we take them as local time (**I**). Parse them with the invariant culture, or `02/18/2026` fails on a system that puts the day first.

**Booleans** are written in different ways in different places:

| Style | Used by |
|---|---|
| `true` / `false` | Most elements and attributes |
| `yes` / `no` | `enabled` in `Compatibility` |
| `Yes` / `No` | `Licensed` and `Protections` in `AppInfo` |

**Missing and empty sections.** Any section can be missing. One of the presets has no `Date`, `AppInfo` or `ImageInfo`. An empty section, such as `<Features></Features>`, has no changes, and we treat it like a missing one (**I**).

**Order.** Newer presets tend to use the order shown above, but do not depend on it.

**Comments.** NTLite writes examples as XML comments, such as `<!--<Command>dism /image:[MOUNTDIR] /get-intl</Command>-->`. They are not active settings.

**Paths** are normally absolute paths on the computer that saved the preset, including network paths. These forms need special care:

| Form | Found in | Meaning |
|---|---|---|
| `[UPDATECACHE]\...` | `Packages/File` | NTLite's folder of downloaded updates (**I**) |
| `[MOUNTDIR]` | Example commands | The folder where the image is mounted (**I**) |
| `host_imported\...` | `Drivers` | Drivers that NTLite imported from the host computer (**I**) |

## 4. Section reference

### 4.1. `Preset` (root)

| Item | Type | Meaning | |
|---|---|---|---|
| `@isAutoSaved` | Boolean, optional | Whether NTLite saved the preset automatically | **I** |

**Library:** `IsAutoSaved` (false if missing).

### 4.2. `Date`

When the preset was saved.

| Item | Type | Meaning | |
|---|---|---|---|
| Value | Date | When the preset was saved | **I** |
| `@selected` | Date, optional | Seen from 2026.10 on, and always equal to the value. Probably the selected snapshot: see [section 6](#6-dated-snapshots) | **I** |

NTLite also adds `@selected` to presets that were saved by older versions. The copies of two of our samples in the NTLite folder have it, and the copies in this repository do not. That is the only difference between them.

**Library:** `Date`. `@selected` is not loaded.

### 4.3. `Version`

The version of the preset format (**I**). The only value we saw is `1.1`, from 2026.1 on. Older presets do not have this element.

Do not confuse it with `AppInfo/Version` or `ImageInfo/Version`.

**Library:** not loaded.

### 4.4. `AppInfo`

The copy of NTLite that saved the preset.

| Item | Type | Meaning | |
|---|---|---|---|
| `Version` | Text | The version of NTLite. The numbering went from `2.3.9.9039` to `2023.3.9160` | **C** |
| `Licensed` | `Yes` / `No` | Whether NTLite had a paid license | **I** |
| `Protections` | `Yes` / `No` | Whether component protections were on. We only saw `Yes` | **I** |
| `Host` | Text | The Windows version of the computer | **C** |

**Library:** `NTLiteVersion`. The other items are not loaded.

### 4.5. `ImageInfo`

The Windows image the preset was made with.

| Item | Type | Meaning | |
|---|---|---|---|
| `Version` | Text | Edition, release, architecture, build and language of the image | **C** |
| `Version/@mode` | `offline` / `online` | An image, or the active installation | **I** |
| `GUID` | Text | An identifier of the image. Normally a GUID in braces, but one preset has `a6a10238` | **I** |

`Version` is meant for people. Its format changed over time (`Windows 10 Pro 64-bit - Client 10.0.16299.15 (en-US)`, `Windows 11 Professional 24H2 x64 - 10.0.26100.1742 (en-US)`), so avoid parsing it.

**Library:** `SourceImage` and `SourceImageMode`. **DISMTools:** image information, and the online and offline management modes.

### 4.6. `RemoveComponents`

The components to remove.

| Item | Type | Meaning | |
|---|---|---|---|
| `c` | Text | One component: `id 'Display name'`, or only `id` | **C** |
| `@AppRemovalMode` | `DISM` / `Custom` | How to remove apps: with DISM, or with NTLite's own method. From 2.3.8 on | **I** |
| `@RemovalMode` | `Custom` | From 2026.10 on | **U** |
| `@RemovalModeAppCleanup` | Boolean | From 2026.10 on | **U** |
| `@RemovalModeLegacy` | Boolean | From 2026.10 on | **U** |

```xml
<RemoveComponents AppRemovalMode="DISM">
  <c>Microsoft.BingWeather 'BingWeather'</c>
  <c>kl-0000040a 'Spanish'</c>
  <c>autoplay</c>
</RemoveComponents>
```

IDs come from different places, and nothing marks which is which:

| Kind | Examples |
|---|---|
| AppX package names | `Microsoft.BingWeather`, `Microsoft.WindowsStore` |
| System apps with a GUID as their name | `c5e2524a-ea46-4f67-841f-6a9465d9d515` (File Explorer) |
| NTLite's own IDs | `zipfolder`, `internetexplorer32`, `wlan` |
| Keyboard layouts | `kl-` and the layout ID: `kl-0000040a` |
| Languages and fonts | `langspanish`, `font_simsun` |

The display name depends on the NTLite version. The same GUID above is `'FileExplorer'` in version 2.3.4 and `'File Explorer'` in 2023.3. Compare IDs, not names.

**Library:** `RemovedComponents`. The attributes are not loaded. **DISMTools:** AppX package removal, for the IDs that match the name of an AppX package in the image. NTLite's own components have no DISM equivalent.

### 4.7. `Compatibility`

What NTLite protects from being removed by mistake. It does not change the image by itself (**I**).

| Item | Type | Meaning | |
|---|---|---|---|
| `@protectHidden` | Boolean, optional | Whether hidden components are protected too | **I** |
| `ComponentFeatures/Feature` | Text | A use to keep working: `Printing`, `Discord`, `WindowsUpdate` | **I** |
| `ComponentFeatures/Feature/@enabled` | `yes` / `no` | Whether it is protected | **I** |
| `MachineDrivers/Machine` | Text | A computer whose devices should keep working. `HostMachine` is the current one | **I** |
| `MachineDrivers/Machine/@enabled` | `yes` / `no` | Whether it is protected | **I** |

```xml
<Compatibility protectHidden="true">
  <ComponentFeatures>
    <Feature enabled="yes">Printing</Feature>
    <Feature enabled="no">VPN</Feature>
  </ComponentFeatures>
  <MachineDrivers>
    <Machine enabled="yes">HostMachine</Machine>
    <Machine enabled="no">Hyper-V VM</Machine>
  </MachineDrivers>
</Compatibility>
```

Other machine names match the hardware lists in `C:\Program Files\NTLite\HWLists`, such as `Hyper-V VM.xml`.

These `Feature` elements are **not** Windows features. Those are in the top-level `Features` section.

**Library:** not loaded.

### 4.8. `Features`

Windows features and capabilities to turn on or off.

| Item | Type | Meaning | |
|---|---|---|---|
| `Feature/@name` | Text | The name of the feature or capability, as DISM uses it | **C** |
| `Feature` | Boolean | `true` to enable or add it; `false` to disable or remove it | **I** |

```xml
<Features>
  <Feature name="Microsoft-Hyper-V-All">true</Feature>
  <Feature name="WindowsMediaPlayer">false</Feature>
  <Feature name="App.Support.QuickAssist~~~~0.0.1.0">false</Feature>
</Features>
```

Names with tildes (`~`) are capabilities. See [section 5](#5-details-that-are-easy-to-miss).

**Library:** `Features` and `Capabilities`. **DISMTools:** enabling and disabling features; adding and removing capabilities.

### 4.9. `Packages`

Packages to add, and options for updates. It replaced `AddPackages`, which has `Package` elements instead of `File` elements.

| Item | Type | Meaning | |
|---|---|---|---|
| `File` | Path | A package to add | **C** |
| `Options/CleanHotfixedLeftovers` | `0` to `5` | Cleanup of replaced components. We saw 0, 1, 3, 4 and 5. `0` is probably no cleanup | **I** |
| `Options/OptimizeAppX` | Boolean | Optimization of provisioned apps | **I** |
| `Options/UpdateBootManager` | Boolean | Update of the boot manager | **I** |
| `Options/CleanApps` | Boolean | Seen once, in 2026.11 | **U** |

```xml
<Packages>
  <Options>
    <CleanHotfixedLeftovers>1</CleanHotfixedLeftovers>
  </Options>
  <File>C:\Updates\windows11.0-kb5077744-x64.msu</File>
  <File>[UPDATECACHE]\11.26100.x64\update.cab</File>
</Packages>
```

| Extension | Content | Library | DISMTools |
|---|---|---|---|
| `.cab`, `.msu` | Updates, language packs, features on demand | `Packages` | Package addition |
| `.appx`, `.msix`, `.appxbundle`, `.msixbundle` | Apps | `AppxPackages` | AppX package addition |
| `.exe` | Installers, such as `securityhealthsetup_....exe` | Not loaded | None |

We did not see `.appxbundle` in a preset, but the library accepts it because it is the older equivalent of `.msixbundle`.

**Library:** also `ComponentCleanup`, which has `CleanHotfixedLeftovers` as text. The other options are not loaded. **DISMTools:** component cleanup.

### 4.10. `Commands`

Commands for NTLite to run while it processes the image.

| Item | Type | Meaning | |
|---|---|---|---|
| `PostUpdates` | List | Commands to run after updates are added | **I** |

```xml
<Commands>
  <PostUpdates>
    <!--<Command>dism /image:[MOUNTDIR] /get-intl</Command>-->
  </PostUpdates>
</Commands>
```

No preset we saw has an active command. The `Command` element only appears in NTLite's commented examples. The newest presets have a similar list in `ApplyOptions/Commands/PostApply`.

**Library:** not loaded.

### 4.11. `Drivers`

Drivers to add.

| Item | Type | Meaning | |
|---|---|---|---|
| `File` | Path | The `.inf` file of a driver | **C** |
| `Options/ReuseDriverCache` | Boolean | Whether to use drivers that NTLite already prepared | **I** |
| `Options/ShowHidden` | Boolean | A display option of NTLite's driver list | **I** |
| `@showHidden` | Boolean | The old form of `Options/ShowHidden` | **I** |
| `AddDrivers/Driver` | Path | The old form of `File` | **C** |

```xml
<Drivers>
  <Options>
    <ReuseDriverCache>false</ReuseDriverCache>
    <ShowHidden>true</ShowHidden>
  </Options>
  <File>C:\Drivers\network\driver.inf</File>
  <File>host_imported\driver.inf_amd64_0123456789abcdef\driver.inf</File>
</Drivers>
```

**Library:** `Drivers`. The options are not loaded. **DISMTools:** driver addition.

### 4.12. `Unattended`

Settings for unattended setup.

| Item | Type | Meaning | |
|---|---|---|---|
| `@mode` | `0` / `1` | Probably whether unattended setup is on. Presets with `0` can still have settings | **I** |
| `AnswerFileLocationPanther` | Boolean | Whether to save the answer file in `Windows\Panther` | **I** |
| `AnswerFileLocationBoot` | Boolean | Whether to save the answer file with the installation media | **I** |
| `SaveBothArch` | Boolean | Whether to write the settings for both architectures. We only saw `false` | **I** |
| `EditionPrompt` | Boolean | Whether Setup asks for the edition | **I** |
| `OEMSetupComplete` | Boolean | Until 2024.7 | **U** |
| `settings/@pass` | Text | The configuration pass. We saw `windowsPE`, `specialize` and `oobeSystem` | **C** |
| `settings/component/@name` | Text | The name of the component | **C** |
| Contents of `component` | XML | The settings of the component | **C** |

```xml
<Unattended mode="1">
  <AnswerFileLocationPanther>true</AnswerFileLocationPanther>
  <settings pass="oobeSystem">
    <component name="Microsoft-Windows-Shell-Setup">
      <TimeZone>W. Europe Standard Time</TimeZone>
      <AutoLogon>
        <Enabled>true</Enabled>
        <Username>User</Username>
        <Password>
          <PlainText>true</PlainText>
          <Value></Value>
        </Password>
      </AutoLogon>
    </component>
  </settings>
</Unattended>
```

> [!WARNING]
> These settings can have passwords in plain text and product keys. Check them before you share a preset, and do not write them to logs.

The settings are documented in Microsoft's [unattended setup reference](https://learn.microsoft.com/windows-hardware/customize/desktop/unattend/). They are not a complete answer file: see [section 5](#5-details-that-are-easy-to-miss).

**Library:** `Unattended`, with the mode, passes and components. The other options are not loaded. **DISMTools:** unattended answer files.

### 4.13. `Tweaks`

Changes to settings, services and scheduled tasks. All subsections have the same structure:

```xml
<Tweaks>
  <Settings>
    <TweakGroup name="Explorer">
      <Tweak name="Advanced\HideFileExt">0</Tweak>
    </TweakGroup>
  </Settings>
  <Services>
    <TweakGroup name="services">
      <Tweak name="WSearch\WSearch">4</Tweak>
    </TweakGroup>
  </Services>
  <ExtraServices>
    <TweakGroup name="drivers">
      <Tweak name="Beep\Beep">4</Tweak>
    </TweakGroup>
  </ExtraServices>
  <ScheduledTasks>
    <TweakGroup name="Tree\Microsoft\Windows\Chkdsk">
      <Tweak name="ProactiveScan\ProactiveScan">remove</Tweak>
    </TweakGroup>
  </ScheduledTasks>
</Tweaks>
```

| Subsection | `TweakGroup/@name` | `Tweak/@name` | `Tweak` value |
|---|---|---|---|
| `Settings` | NTLite's category: `Explorer`, `Privacy`, `System` | The last part of the registry key, and the value name (**I**) | The data to write (**I**) |
| `Services` | `services` | The name of the service, twice | Start type (**C**) |
| `ExtraServices` | `drivers` | The name of the device driver, twice | Start type (**C**) |
| `ScheduledTasks` | The folder of the task, after `Tree\` | The name of the task, twice | We only saw `remove` |

#### `Settings`

Values can be numbers (`0`, or negative ones such as `-1332477852`, which seems to be a 32-bit color), text (`Deny`, `22H2`), or anything else (`C:\pagefile.sys 0 0`).

Names such as `Advanced\HideFileExt` do **not** say which hive or complete key they belong to, or the type of the value. NTLite must have a table for that (**I**). Some names do not seem to be real registry names either: Windows has the value `PagingFiles`, and the preset has `Memory Management\PagingFiles1`. You cannot apply these settings with only the preset.

#### `Services` and `ExtraServices`

Start types are the ones that Windows uses in the `Start` value of a service:

| Value | Start type | `ServiceStartType` |
|---|---|---|
| `0` | Boot | `BootLoader` |
| `1` | System | `IOSystem` |
| `2` | Automatic | `Automatic` |
| `3` | Manual | `Manual` |
| `4` | Disabled | `Disabled` |

`Services` only has the values 2, 3 and 4. `ExtraServices` has all of them.

#### `Machine` and `Users`

Only in version 1.3.1, and always empty (**U**).

**Library:** `Services` has both `Services` and `ExtraServices`. `Settings` and `ScheduledTasks` are not loaded. **DISMTools:** service management.

### 4.14. `ApplyOptions`

How to save the image.

| Item | Type | Meaning | |
|---|---|---|---|
| `ImageTasks/Task` | Text | A task to run. See below | |
| `ImageTasks/Task/@exclusiveOnly` | `true` | Seen in one preset, on tasks for a specific image | **U** |
| `AutoIsoFile` | Path or file name | The ISO file to create. It can be there even if no ISO file is created | **I** |
| `AutoIsoLabel` | Text | The label of the ISO file | **I** |
| `AutoSplitSize` | Number | The size of the parts of a split image. We only saw `4000`, so probably megabytes | **I** |
| `WinReMode` | `Sync` | From 2026.9 on. Probably applies the changes to Windows RE too | **I** |
| `Commands/PostApply` | List | Commands to run after the changes are applied. We only saw commented examples | **I** |
| `CleanHotfixedLeftovers` | `0` to `5`, or Boolean | The old place of the option in `Packages/Options`. Boolean until 1.5 | **I** |
| `OptimizeAppX` | Boolean | The old place of the option in `Packages/Options` | **I** |
| `ReuseDriverCache` | Boolean | The old place of the option in `Drivers/Options` | **I** |
| `SealFeatures` | `false` | Only in version 1.3.1 | **U** |

```xml
<ApplyOptions>
  <ImageTasks>
    <Task>imageSaveRebuild</Task>
    <Task>imageFormatEsd</Task>
    <Task>imageOptionsCreateIso</Task>
  </ImageTasks>
  <AutoIsoFile>C:\Images\Custom.iso</AutoIsoFile>
  <AutoIsoLabel>CUSTOM</AutoIsoLabel>
</ApplyOptions>
```

| Task | Meaning | | Library |
|---|---|---|---|
| `imageSaveRebuild` | Save the image and rebuild it, to make it smaller | **I** | `Output.RebuildImage` is true |
| `imageSaveTrim` | Save the image without a complete rebuild | **I** | `Output.RebuildImage` is false |
| `imageFormatWim` | Save as WIM | **I** | `Output.Format` |
| `imageFormatEsd` | Save as ESD | **I** | `Output.Format` |
| `imageFormatSwm` | Save as a split image (SWM) | **I** | `Output.Format` |
| `imageOptionsCreateIso` | Create an ISO file | **I** | `Output.CreateIso` |
| `imageOptionsDontBackupPresetLog` | Do not keep a copy of the preset and log | **I** | Not loaded |
| `<task>_<image>_<index>_<edition>_<architecture>` | Work on a specific image, such as `components_...` or `deledition_install.wim_05_...`, which probably deletes an edition | **I** | Not loaded |

**Library:** `Output`, and `ComponentCleanup` for the old `CleanHotfixedLeftovers`. **DISMTools:** image export, WIM and ESD conversion, image splitting, and ISO file creation.

### 4.15. `Execution`

Files and commands for after Windows is installed. NTLite calls this Post-Setup.

| Item | Type | Meaning | |
|---|---|---|---|
| `@BeforeLogonMode` | `0` | From 2024.7 on | **U** |
| `Add/Item` | | An item to add | **C** |
| `Change/Item` | | An item that is already in the image, with its new and original values | **I** |
| `Remove/Item` | | An item that is already in the image, to remove | **I** |

Each `Item` can have:

| Item | Type | Meaning | |
|---|---|---|---|
| `@type` | Text | The type of the item. See below | |
| `Path` | Path or text | The file or folder, or the command | **C** |
| `Params` | Text | The parameters | **C** |
| `Index` | Number | The position. Items that run for the user start at 1000 | **I** |
| `DestMode` | `1` / `2` | Where or how to copy the file | **U** |
| `DestPath` | Path | The target folder in the image, such as `\Windows\Tools\` | **I** |
| `PathOriginal`, `ParamsOriginal`, `IndexOriginal`, `DestPathOriginal` | | The values before the change, to find the item in the image. Only in `Change` and `Remove` | **I** |

```xml
<Execution BeforeLogonMode="0">
  <Remove></Remove>
  <Change></Change>
  <Add>
    <Item type="19">
      <Path>powercfg</Path>
      <Params>/hibernate off</Params>
      <Index>0</Index>
    </Item>
    <Item type="30">
      <Path>C:\Scripts\setup.ps1</Path>
      <Params></Params>
      <DestMode>2</DestMode>
      <Index>1000</Index>
    </Item>
  </Add>
</Execution>
```

Types are names until 2023.4, and numbers from that version on. These meanings come from what the items have in our presets, so all of them are inferred:

| Type | What we saw | Index |
|---|---|---|
| `Command` | Commands, and some `.exe` and `.msi` files | Below 1000 |
| `FileU` | A file for the user stage | From 1000 |
| `Placeholder` | Nothing but an index | Below 1000 |
| `18` | `.bat`, `.cmd` and `.exe` files. Original paths are in `Setup\FilesU` | From 1000 |
| `19` | Commands | Below 1000 |
| `20` | A command | From 1000 |
| `22`, `23` | Files and folders to copy, often with `DestPath` | Below 1000 |
| `28` | `.reg` files | From 1000 |
| `30` | `.ps1` files | From 1000 |

There are surely more types. Do not depend on this list.

Commands are sometimes split at the first space, with no regard for their meaning. One preset has the line `::Disable Hibernation...`, a batch file comment, as the path `::Disable` with the parameters `Hibernation...`. To get the original line, join `Path` and `Params` with a space.

**Library:** `PostSetupItems`, with the items in `Add` that have a path. `DestMode`, `DestPath`, `Change` and `Remove` are not loaded. **DISMTools:** post-installation scripts in the answer file wizard.

### 4.16. `Registry`

Registry files to import, and changes to power schemes.

| Item | Type | Meaning | |
|---|---|---|---|
| `File` | Path | A `.reg` file, or a `.pow` file with a power scheme | **C** |
| `Item` | Path | The old form of `File`. Seen in version 2.0 | **I** |
| `PowerScheme/@guid` | GUID, without braces | The power scheme. `381b4222-f694-41f0-9685-ff5bb260df2e` is Balanced in Windows | **C** |
| `PowerScheme/@type` | `2` / `3` | All schemes to remove have `3`. Schemes with a new name and description have `2` | **U** |
| `PowerScheme/@activate` | `true`, optional | Make it the active scheme | **I** |
| `PowerScheme/@remove` | `true`, optional | Remove the scheme | **I** |
| `PowerScheme/FriendlyName` | Text, optional | The name to set | **I** |
| `PowerScheme/Description` | Text, optional | The description to set | **I** |

```xml
<Registry>
  <File>C:\Tweaks\explorer.reg</File>
  <PowerScheme guid="a1841308-3541-4fab-bc81-f71556f20b4a" type="3" remove="true" />
</Registry>
```

**Library:** not loaded.

## 5. Details that are easy to miss

### Capabilities are inside `Features`

DISM has separate operations for features and capabilities, but presets have both in `Features`. Capability names always have tildes:

| Name | Kind |
|---|---|
| `WindowsMediaPlayer` | Feature |
| `App.Support.QuickAssist~~~~0.0.1.0` | Capability |
| `Language.Fonts.Thai~~~und-Thai~0.0.1.0` | Capability |
| `WMIC~~~~` | Capability, without a version |

The format is `Name~PublicKeyToken~Architecture~Language~Version`, and most parts are empty. The library uses the tilde to separate them. We saw capabilities from version 2.3.6 on.

### Component entries have two values in one

`<c>zipfolder 'Zip &amp; Cab folder'</c>` is the ID, a space, and the name in single quotes. The name is optional. IDs never have spaces, so the first space followed by a quote is the separator. Names can have almost anything: parentheses, `&`, or other kinds of apostrophes (`'N’Ko'`).

### Service names are doubled

`WSearch\WSearch` is the service `WSearch`. The two parts were the same in all the 2,089 service entries of this form that we checked. The library takes the last one. Version 1.3.1 uses `service_wuauserv` instead.

### `Unattended` is not an answer file

The settings look like the ones in an answer file, but they need changes before Windows Setup can use them:

| | Answer file | Preset |
|---|---|---|
| Root element | `unattend` | `Unattended` |
| Namespace | `urn:schemas-microsoft-com:unattend` | `urn:schemas-nliteos-com:pn.v1` |
| `component` attributes | `name`, `processorArchitecture`, `publicKeyToken`, `language`, `versionScope` | Only `name` |
| List items | `wcm:action="add"` | No attribute |
| Options that are not settings | None | `AnswerFileLocationPanther` and others |

List items can be out of order too. In `GamerOS Windows 11.xml`, the command with `Order` 2 is before the one with `Order` 1.

### The same name has different meanings

| Name | Places |
|---|---|
| `Feature` | A Windows feature in `Features`; a protected use in `Compatibility/ComponentFeatures` |
| `Version` | The format in `Preset`; NTLite in `AppInfo`; Windows in `ImageInfo` |
| `Commands` | In `Preset` and in `ApplyOptions` |
| `Item` | An action in `Execution`; a file path in `Registry` |
| `Settings` and `settings` | Tweaks in `Tweaks`; a configuration pass in `Unattended`. XML names are case-sensitive |

## 6. Dated snapshots

Some presets have the same section several times. One has no `date` attribute, and the others do:

```xml
<Preset xmlns="urn:schemas-nliteos-com:pn.v1">
  <Date selected="10/14/2026 02:07:37">10/14/2026 02:07:37</Date>
  <Packages>
    <File>C:\Updates\new.msu</File>
  </Packages>
  <Packages date="10/14/2026 01:51:57">
    <File>C:\Updates\old.msu</File>
  </Packages>
  <Drivers date="10/14/2026 01:51:57">
    <File>C:\Drivers\old.inf</File>
  </Drivers>
</Preset>
```

We saw this in three presets, from versions 2026.5 and 2026.10.

- The section **without** a date is the current one, and the ones with a date are older snapshots (**I**).
- A snapshot can exist without a current section, like `Drivers` above. We take that as "there are no current changes" (**I**).
- In `Tweaks`, the date is on the subsections, such as `Settings` and `Services`, and not on `Tweaks` (**C**).
- We saw dates on all the sections except `Date`, `Version`, `AppInfo`, `ImageInfo`, `Commands`, `Tweaks` and the old `AddPackages` (**C**).
- In one of the presets, the snapshots are **newer** than `Date`: `Date` is `05/10/2026 10:54:48`, and the snapshots are from `05/10/2026 16:49:18`. `Date` may be when the history started, or the clock may have changed (**U**).

`Date/@selected` may choose which snapshot is in use. It was the same as `Date` in all the files that have it, so we could not check what happens when it is different (**U**).

**If you read presets with other code,** do not take the first section with a name, or join all of them. Skip the ones with a `date` attribute. The library does this everywhere.

## 7. Differences between versions

| Change | Old form | New form |
|---|---|---|
| Packages | `AddPackages/Package` (until 2.0) | `Packages/File` (from 2.3.8; an empty `Packages` from 2.3.4) |
| Drivers | `Drivers/AddDrivers/Driver` (until 2.0) | `Drivers/File` (from 2.3.8) |
| Registry files | `Registry/Item` (2.0) | `Registry/File` (from 2.3.6) |
| Cleanup option | `ApplyOptions/CleanHotfixedLeftovers` (until 2024.7) | `Packages/Options/CleanHotfixedLeftovers` (from 2024.5) |
| Cleanup values | `true` / `false` (until 1.5) | Numbers |
| App optimization | `ApplyOptions/OptimizeAppX` (2.3.8 to 2024.7) | `Packages/Options/OptimizeAppX` (from 2024.5) |
| Driver cache | `ApplyOptions/ReuseDriverCache` (until 2024.7) | `Drivers/Options/ReuseDriverCache` (from 2024.5) |
| Hidden drivers | `Drivers/@showHidden` (until 2024.7) | `Drivers/Options/ShowHidden` (from 2024.5) |
| Commands | `Commands/PostUpdates` (2.3.4 to 2026.1) | `ApplyOptions/Commands/PostApply` (from 2026.4) |
| Service names | `service_wuauserv` (1.3.1) | `wuauserv\wuauserv` |
| Execution types | Names (until 2023.4) | Numbers (from 2023.4) |
| Dates | Without seconds (until 1.6.3) | With seconds (from 1.8) |

The ranges of some forms overlap, so look for the elements and do not decide by the version number.

Additions:

| Version | Added |
|---|---|
| 2.3.4 | `Commands`, `Tweaks/ScheduledTasks`, `Unattended/EditionPrompt` |
| 2.3.6 | Capabilities in `Features` |
| 2.3.8 | `RemoveComponents/@AppRemovalMode` |
| 2024.5 | `Options` in `Packages` and `Drivers`, with `UpdateBootManager` |
| 2024.7 | `Execution/@BeforeLogonMode` |
| 2024.12 | `DestMode` and `DestPath` in execution items |
| 2025.6 | `Registry/PowerScheme` |
| 2026.1 | `Preset/Version` |
| 2026.5 | Dated snapshots |
| 2026.9 | `ApplyOptions/WinReMode` |
| 2026.10 | `Date/@selected`; `@RemovalMode`, `@RemovalModeAppCleanup` and `@RemovalModeLegacy` in `RemoveComponents` |
| 2026.11 | `Packages/Options/CleanApps` |

**Library:** it reads the old and new forms of packages, drivers, the cleanup option, service names and dates. If a preset has both cleanup options, the new one is used.

**Writing.** `NTLitePreset.Save` always writes the newest forms: `Packages/File`, `Drivers/File`, `Packages/Options/CleanHotfixedLeftovers`, `name
ame` service entries and dates with seconds. It also writes `Version` 1.1. It writes only the sections that have content, in the order of [section 2](#2-structure-at-a-glance), and no dated snapshots. `AppInfo` is written only when `NTLiteVersion` is set, and then only with `Version`. Services go to `Services` or `ExtraServices` according to `PresetService.IsDriver`, which the reader sets from the section an entry came from. Unattended components are moved into the preset namespace.

## 8. Open questions

To answer most of these, change one option in NTLite, save a preset, and compare it with one from before the change.

1. What each value of `CleanHotfixedLeftovers` does, and if `2` exists.
2. Whether `Unattended/@mode` has values other than `0` and `1`, and if they really mean off and on.
3. The complete list of `Execution` item types, and the meaning of `DestMode` and `BeforeLogonMode`.
4. Whether items from index 1000 always run for the user. This is needed to choose the right script stage in DISMTools.
5. What `Date/@selected` does when it is different from `Date`, and why snapshots can be newer than `Date`.
6. The other values of `RemovalMode` and `WinReMode`, and what the `RemovalMode...` attributes do.
7. The meaning of `PowerScheme/@type`.
8. What an active command looks like in `PostUpdates` and `PostApply`.
9. Which registry key each name in `Tweaks/Settings` stands for.
10. Whether NTLite needs certain sections, or a certain order, to load a preset. This matters for saving presets.
