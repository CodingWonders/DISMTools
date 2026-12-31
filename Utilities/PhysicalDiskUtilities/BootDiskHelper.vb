Imports DISMTools.Utilities.NativeInterop.Kernel
Imports System.ComponentModel

Namespace Utilities

    ''' <summary>
    ''' A physical disk, as reported by the storage management provider
    ''' </summary>
    Public Class BootDiskInfo

        ''' <summary>
        ''' MBR partition style (MSFT_Disk.PartitionStyle)
        ''' </summary>
        Public Const PartitionStyleMbr As Integer = 1
        ''' <summary>
        ''' GPT partition style (MSFT_Disk.PartitionStyle)
        ''' </summary>
        Public Const PartitionStyleGpt As Integer = 2

        Public Property Number As Integer
        Public Property FriendlyName As String = ""
        Public Property Size As ULong
        Public Property PartitionStyle As Integer
        Public Property IsBoot As Boolean
        Public Property IsSystem As Boolean
        Public Property IsReadOnly As Boolean
        Public Property IsOffline As Boolean
        Public Property Partitions As New List(Of BootPartitionInfo)
        ''' <summary>
        ''' The text shown in lists. Set by the code that shows the disk
        ''' </summary>
        Public Property DisplayText As String = ""

        Public Overrides Function ToString() As String
            Return DisplayText
        End Function

    End Class

    ''' <summary>
    ''' A partition of a physical disk, as reported by the storage management provider
    ''' </summary>
    Public Class BootPartitionInfo

        Public Const GptTypeEsp As String = "{c12a7328-f81f-11d2-ba4b-00a0c93ec93b}"
        Public Const GptTypeMsr As String = "{e3c9e316-0b5c-4db8-817d-f92df00215ae}"

        Public Property DiskNumber As Integer
        Public Property PartitionNumber As Integer
        Public Property Offset As ULong
        Public Property Size As ULong
        ''' <summary>
        ''' The drive letter of the partition, without colon. Empty if it has none
        ''' </summary>
        Public Property DriveLetter As String = ""
        ''' <summary>
        ''' The volume GUID path of the partition (\\?\Volume{GUID}\). Empty if the partition has no volume
        ''' </summary>
        Public Property VolumePath As String = ""
        Public Property GptType As String = ""
        Public Property MbrType As Integer
        Public Property IsActive As Boolean
        Public Property IsPrimary As Boolean = True
        Public Property FileSystem As String = ""
        Public Property Label As String = ""
        ''' <summary>
        ''' The text shown in lists. Set by the code that shows the partition
        ''' </summary>
        Public Property DisplayText As String = ""

        Public ReadOnly Property IsEsp As Boolean
            Get
                Return GptType.Equals(GptTypeEsp, StringComparison.OrdinalIgnoreCase) OrElse MbrType = &HEF
            End Get
        End Property

        Public ReadOnly Property IsMsr As Boolean
            Get
                Return GptType.Equals(GptTypeMsr, StringComparison.OrdinalIgnoreCase)
            End Get
        End Property

        ''' <summary>
        ''' Determines whether the partition is the container of logical partitions in an MBR disk
        ''' </summary>
        Public ReadOnly Property IsExtendedContainer As Boolean
            Get
                Return MbrType = &H5 OrElse MbrType = &HF OrElse MbrType = &H85
            End Get
        End Property

        Public Overrides Function ToString() As String
            Return DisplayText
        End Function

    End Class

    ''' <summary>
    ''' Helpers to list disks and partitions, assign temporary drive letters, and detect installations of Windows for the
    ''' boot configuration tool
    ''' </summary>
    Public Class BootDiskHelper

        Private Const StorageNamespace As String = "root\Microsoft\Windows\Storage"

        ''' <summary>
        ''' Gets the disks of the system, with their partitions
        ''' </summary>
        ''' <returns>The list of disks, sorted by disk number</returns>
        Public Shared Function GetDisks() As List(Of BootDiskInfo)
            Dim disks As New List(Of BootDiskInfo)

            DynaLog.LogMessage("Getting disks from the storage management provider...")
            Dim diskMOC As ManagementObjectCollection = WMIHelper.GetResultsFromManagementQuery("SELECT Number, FriendlyName, Size, PartitionStyle, IsBoot, IsSystem, IsReadOnly, IsOffline FROM MSFT_Disk", StorageNamespace)
            If diskMOC Is Nothing Then Return disks

            For Each diskMO As ManagementObject In diskMOC
                Dim disk As New BootDiskInfo()
                disk.Number = ToInt(diskMO("Number"))
                disk.FriendlyName = ToStr(diskMO("FriendlyName"))
                disk.Size = ToULong(diskMO("Size"))
                disk.PartitionStyle = ToInt(diskMO("PartitionStyle"))
                disk.IsBoot = ToBool(diskMO("IsBoot"))
                disk.IsSystem = ToBool(diskMO("IsSystem"))
                disk.IsReadOnly = ToBool(diskMO("IsReadOnly"))
                disk.IsOffline = ToBool(diskMO("IsOffline"))
                disks.Add(disk)
            Next

            ' Volumes hold the file system and the label. We map them by volume GUID path
            Dim volumes As New Dictionary(Of String, KeyValuePair(Of String, String))(StringComparer.OrdinalIgnoreCase)
            Dim volumeMOC As ManagementObjectCollection = WMIHelper.GetResultsFromManagementQuery("SELECT Path, FileSystem, FileSystemLabel FROM MSFT_Volume", StorageNamespace)
            If volumeMOC IsNot Nothing Then
                For Each volumeMO As ManagementObject In volumeMOC
                    Dim volumePath As String = ToStr(volumeMO("Path"))
                    If volumePath <> "" AndAlso Not volumes.ContainsKey(volumePath) Then
                        volumes.Add(volumePath, New KeyValuePair(Of String, String)(ToStr(volumeMO("FileSystem")), ToStr(volumeMO("FileSystemLabel"))))
                    End If
                Next
            End If

            ' Win32_DiskPartition tells us whether an MBR partition is primary or logical
            Dim logicalPartitions As New List(Of String)
            Dim win32PartMOC As ManagementObjectCollection = WMIHelper.GetResultsFromManagementQuery("SELECT DiskIndex, StartingOffset, PrimaryPartition FROM Win32_DiskPartition")
            If win32PartMOC IsNot Nothing Then
                For Each win32PartMO As ManagementObject In win32PartMOC
                    If Not ToBool(win32PartMO("PrimaryPartition")) Then
                        logicalPartitions.Add(ToInt(win32PartMO("DiskIndex")) & ":" & ToULong(win32PartMO("StartingOffset")))
                    End If
                Next
            End If

            Dim partitionMOC As ManagementObjectCollection = WMIHelper.GetResultsFromManagementQuery("SELECT DiskNumber, PartitionNumber, Offset, Size, DriveLetter, AccessPaths, GptType, MbrType, IsActive FROM MSFT_Partition", StorageNamespace)
            If partitionMOC IsNot Nothing Then
                For Each partitionMO As ManagementObject In partitionMOC
                    Dim part As New BootPartitionInfo()
                    part.DiskNumber = ToInt(partitionMO("DiskNumber"))
                    part.PartitionNumber = ToInt(partitionMO("PartitionNumber"))
                    part.Offset = ToULong(partitionMO("Offset"))
                    part.Size = ToULong(partitionMO("Size"))
                    part.DriveLetter = ToDriveLetter(partitionMO("DriveLetter"))
                    part.GptType = ToStr(partitionMO("GptType"))
                    part.MbrType = ToInt(partitionMO("MbrType"))
                    part.IsActive = ToBool(partitionMO("IsActive"))
                    part.IsPrimary = Not logicalPartitions.Contains(part.DiskNumber & ":" & part.Offset)

                    Dim accessPaths As String() = TryCast(partitionMO("AccessPaths"), String())
                    If accessPaths IsNot Nothing Then
                        For Each accessPath As String In accessPaths
                            If accessPath.StartsWith("\\?\Volume", StringComparison.OrdinalIgnoreCase) Then
                                part.VolumePath = accessPath
                                Exit For
                            End If
                        Next
                    End If

                    If part.VolumePath <> "" AndAlso volumes.ContainsKey(part.VolumePath) Then
                        part.FileSystem = volumes(part.VolumePath).Key
                        part.Label = volumes(part.VolumePath).Value
                    End If

                    Dim parentDisk As BootDiskInfo = disks.FirstOrDefault(Function(d) d.Number = part.DiskNumber)
                    If parentDisk IsNot Nothing AndAlso Not part.IsExtendedContainer Then parentDisk.Partitions.Add(part)
                Next
            End If

            For Each disk As BootDiskInfo In disks
                disk.Partitions = disk.Partitions.OrderBy(Function(p) p.Offset).ToList()
                DynaLog.LogMessage(String.Format("- Disk {0} ({1}): partition style {2}, {3} partitions", disk.Number, disk.FriendlyName, disk.PartitionStyle, disk.Partitions.Count))
            Next

            Return disks.OrderBy(Function(d) d.Number).ToList()
        End Function

        ''' <summary>
        ''' Gets the ARC partition number of a partition, as NTLDR counts them in BOOT.INI: primary partitions first, then
        ''' logical partitions, starting from 1
        ''' </summary>
        ''' <param name="Disk">The disk that holds the partition</param>
        ''' <param name="Partition">The partition</param>
        ''' <returns>The ARC partition number, or 0 if the partition is not in the disk</returns>
        Public Shared Function GetArcPartitionNumber(Disk As BootDiskInfo, Partition As BootPartitionInfo) As Integer
            Dim ordered As New List(Of BootPartitionInfo)
            ordered.AddRange(Disk.Partitions.Where(Function(p) p.IsPrimary).OrderBy(Function(p) p.Offset))
            ordered.AddRange(Disk.Partitions.Where(Function(p) Not p.IsPrimary).OrderBy(Function(p) p.Offset))
            For i As Integer = 0 To ordered.Count - 1
                If ordered(i).Offset = Partition.Offset Then Return i + 1
            Next
            Return 0
        End Function

        ''' <summary>
        ''' Assigns a temporary drive letter to a volume, from Z: downwards
        ''' </summary>
        ''' <param name="VolumePath">The volume GUID path (\\?\Volume{GUID}\)</param>
        ''' <returns>The drive letter that was assigned, without colon</returns>
        ''' <exception cref="Win32Exception">No drive letter could be assigned</exception>
        Public Shared Function AssignTemporaryDriveLetter(VolumePath As String) As String
            If Not VolumePath.EndsWith("\") Then VolumePath &= "\"
            Dim usedLetters As UInteger = Kernel32.GetLogicalDrives()
            Dim lastError As Integer = 0
            For letterIndex As Integer = 25 To 3 Step -1
                If (usedLetters And (1UI << letterIndex)) <> 0 Then Continue For
                Dim letter As String = ChrW(AscW("A"c) + letterIndex)
                DynaLog.LogMessage(String.Format("Trying to mount volume {0} on {1}:\...", VolumePath, letter))
                If Kernel32.SetVolumeMountPoint(letter & ":\", VolumePath) Then
                    DynaLog.LogMessage("The volume has been mounted on " & letter & ":\")
                    Return letter
                End If
                lastError = Runtime.InteropServices.Marshal.GetLastWin32Error()
                DynaLog.LogMessage("Could not mount the volume. Error code: " & lastError)
                ' ERROR_DIR_NOT_EMPTY or ERROR_FILE_EXISTS mean that the letter was taken meanwhile. Other errors are final
                If lastError <> 145 AndAlso lastError <> 80 AndAlso lastError <> 183 Then Exit For
            Next
            Throw New Win32Exception(If(lastError = 0, 85, lastError))
        End Function

        ''' <summary>
        ''' Removes a drive letter that was assigned with AssignTemporaryDriveLetter
        ''' </summary>
        ''' <param name="DriveLetter">The drive letter, without colon</param>
        ''' <returns>True if the letter was removed</returns>
        Public Shared Function RemoveDriveLetter(DriveLetter As String) As Boolean
            If String.IsNullOrEmpty(DriveLetter) Then Return True
            DynaLog.LogMessage("Removing temporary drive letter " & DriveLetter & ":\...")
            Dim result As Boolean = Kernel32.DeleteVolumeMountPoint(DriveLetter & ":\")
            If Not result Then DynaLog.LogMessage("Could not remove the drive letter. Error code: " & Runtime.InteropServices.Marshal.GetLastWin32Error())
            Return result
        End Function

        ''' <summary>
        ''' Gets the firmware type of this computer
        ''' </summary>
        Public Shared Function GetHostFirmwareType() As Kernel32.FirmwareType
            Dim firmware As Kernel32.FirmwareType = Kernel32.FirmwareType.Unknown
            Try
                If Not Kernel32.GetFirmwareType(firmware) Then firmware = Kernel32.FirmwareType.Unknown
            Catch ex As Exception
                firmware = Kernel32.FirmwareType.Unknown
            End Try
            Return firmware
        End Function

        ' Layout of DRIVE_LAYOUT_INFORMATION_EX and PARTITION_INFORMATION_EX (winioctl.h). Both are the same in 32-bit
        ' and 64-bit processes: the header is 48 bytes and each partition entry is 144 bytes
        Private Const LayoutHeaderSize As Integer = 48
        Private Const LayoutEntrySize As Integer = 144
        Private Const EntryStartingOffset As Integer = 8
        Private Const EntryRewritePartition As Integer = 28
        Private Const EntryMbrPartitionType As Integer = 32
        Private Const EntryMbrBootIndicator As Integer = 33
        Private Const PartitionStyleMbrLayout As Integer = 0

        ''' <summary>
        ''' Marks a partition of an MBR disk as active and clears the active flag of the other partitions, writing the
        ''' partition table through the disk driver (IOCTL_DISK_GET/SET_DRIVE_LAYOUT_EX)
        ''' </summary>
        ''' <param name="DiskNumber">The number of the disk (as in \\.\PhysicalDriveN)</param>
        ''' <param name="PartitionOffset">The starting offset of the partition to mark as active, in bytes</param>
        ''' <exception cref="Win32Exception">The disk could not be opened, read or written</exception>
        ''' <exception cref="InvalidOperationException">The disk is not MBR, the layout is not the expected one, or the partition was not found</exception>
        Public Shared Sub SetActivePartition(DiskNumber As Integer, PartitionOffset As ULong)
            DynaLog.LogMessage(String.Format("Marking the partition at offset {0} of disk {1} as active...", PartitionOffset, DiskNumber))
            Using diskHandle As Microsoft.Win32.SafeHandles.SafeFileHandle = Kernel32.CreateFile("\\.\PhysicalDrive" & DiskNumber,
                                                                                                  Kernel32.GENERIC_READ Or Kernel32.GENERIC_WRITE,
                                                                                                  Kernel32.FILE_SHARE_READ Or Kernel32.FILE_SHARE_WRITE,
                                                                                                  IntPtr.Zero, Kernel32.OPEN_EXISTING, 0, IntPtr.Zero)
                If diskHandle.IsInvalid Then Throw New Win32Exception(Runtime.InteropServices.Marshal.GetLastWin32Error())

                ' Read the partition table, growing the buffer until it fits (ERROR_INSUFFICIENT_BUFFER is 122)
                Dim layout() As Byte = New Byte(LayoutHeaderSize + LayoutEntrySize * 16 - 1) {}
                Dim returned As Integer = 0
                Do
                    If Kernel32.DeviceIoControl(diskHandle, Kernel32.IOCTL_DISK_GET_DRIVE_LAYOUT_EX, Nothing, 0, layout, layout.Length, returned, IntPtr.Zero) Then Exit Do
                    Dim readError As Integer = Runtime.InteropServices.Marshal.GetLastWin32Error()
                    If readError <> 122 OrElse layout.Length > 1048576 Then Throw New Win32Exception(readError)
                    layout = New Byte(layout.Length * 2 - 1) {}
                Loop

                If BitConverter.ToInt32(layout, 0) <> PartitionStyleMbrLayout Then Throw New InvalidOperationException("The disk does not use the MBR partition style")
                Dim count As Integer = BitConverter.ToInt32(layout, 4)
                Dim layoutSize As Integer = LayoutHeaderSize + count * LayoutEntrySize
                If count < 0 OrElse returned <> layoutSize Then
                    Throw New InvalidOperationException(String.Format("Unexpected partition layout size: {0} bytes for {1} entries", returned, count))
                End If

                Dim found As Boolean = False
                For i As Integer = 0 To count - 1
                    Dim entry As Integer = LayoutHeaderSize + i * LayoutEntrySize
                    Dim isTarget As Boolean = layout(entry + EntryMbrPartitionType) <> 0 AndAlso
                                              CULng(BitConverter.ToInt64(layout, entry + EntryStartingOffset)) = PartitionOffset
                    If isTarget Then found = True
                    layout(entry + EntryMbrBootIndicator) = If(isTarget, CByte(1), CByte(0))
                    layout(entry + EntryRewritePartition) = 1
                Next
                If Not found Then Throw New InvalidOperationException("The partition was not found in the partition table of the disk")

                If Not Kernel32.DeviceIoControl(diskHandle, Kernel32.IOCTL_DISK_SET_DRIVE_LAYOUT_EX, layout, layoutSize, Nothing, 0, returned, IntPtr.Zero) Then
                    Throw New Win32Exception(Runtime.InteropServices.Marshal.GetLastWin32Error())
                End If
                ' The new table is already written; refreshing the driver's view of it is best effort
                Kernel32.DeviceIoControl(diskHandle, Kernel32.IOCTL_DISK_UPDATE_PROPERTIES, Nothing, 0, Nothing, 0, returned, IntPtr.Zero)
            End Using
            DynaLog.LogMessage("The partition has been marked as active")
        End Sub

        ''' <summary>
        ''' Finds the Windows directory of an installation (Windows or WINNT) in the root of a volume
        ''' </summary>
        ''' <param name="VolumeRoot">The root of the volume (for example, Z:\)</param>
        ''' <returns>The full path of the Windows directory, or an empty string if the volume holds no installation</returns>
        Public Shared Function FindWindowsDirectory(VolumeRoot As String) As String
            For Each candidate As String In New String() {"Windows", "WINNT"}
                Dim windowsDir As String = Path.Combine(VolumeRoot, candidate)
                If File.Exists(Path.Combine(windowsDir, "system32\ntoskrnl.exe")) Then Return windowsDir
            Next
            Return ""
        End Function

        ''' <summary>
        ''' Gets the version of an installation from its kernel
        ''' </summary>
        ''' <param name="WindowsDirectory">The Windows directory of the installation</param>
        ''' <returns>The version of the kernel, or Nothing if it could not be read</returns>
        Public Shared Function GetInstallationVersion(WindowsDirectory As String) As Version
            Try
                Dim kernelInfo As FileVersionInfo = FileVersionInfo.GetVersionInfo(Path.Combine(WindowsDirectory, "system32\ntoskrnl.exe"))
                Return New Version(kernelInfo.FileMajorPart, kernelInfo.FileMinorPart, kernelInfo.FileBuildPart, kernelInfo.FilePrivatePart)
            Catch ex As Exception
                Return Nothing
            End Try
        End Function

        ''' <summary>
        ''' Determines whether an installation has the boot binaries signed with the Windows UEFI CA 2023 certificate
        ''' </summary>
        ''' <param name="WindowsDirectory">The Windows directory of the installation</param>
        Public Shared Function SupportsUefiCa2023(WindowsDirectory As String) As Boolean
            Return File.Exists(Path.Combine(WindowsDirectory, "Boot\EFI_EX\bootmgfw_EX.efi"))
        End Function

        ''' <summary>
        ''' Gets the name of the host architecture, as the Windows ADK names its folders (x86, amd64, arm64)
        ''' </summary>
        Public Shared Function GetHostAdkArchitecture() As String
            Dim hostArch As String = Environment.GetEnvironmentVariable("PROCESSOR_ARCHITEW6432")
            If String.IsNullOrEmpty(hostArch) Then hostArch = Environment.GetEnvironmentVariable("PROCESSOR_ARCHITECTURE")
            Select Case If(hostArch, "").ToUpperInvariant()
                Case "AMD64"
                    Return "amd64"
                Case "ARM64"
                    Return "arm64"
            End Select
            Return "x86"
        End Function

        Private Shared Function ToStr(Value As Object) As String
            If Value Is Nothing Then Return ""
            Return Value.ToString().Trim()
        End Function

        Private Shared Function ToInt(Value As Object) As Integer
            If Value Is Nothing Then Return 0
            Try
                Return Convert.ToInt32(Value)
            Catch ex As Exception
                Return 0
            End Try
        End Function

        Private Shared Function ToULong(Value As Object) As ULong
            If Value Is Nothing Then Return 0
            Try
                Return Convert.ToUInt64(Value)
            Catch ex As Exception
                Return 0
            End Try
        End Function

        Private Shared Function ToBool(Value As Object) As Boolean
            If Value Is Nothing Then Return False
            Try
                Return Convert.ToBoolean(Value)
            Catch ex As Exception
                Return False
            End Try
        End Function

        Private Shared Function ToDriveLetter(Value As Object) As String
            If Value Is Nothing Then Return ""
            Dim letter As Char
            If TypeOf Value Is Char Then
                letter = DirectCast(Value, Char)
            Else
                Try
                    letter = ChrW(Convert.ToInt32(Value))
                Catch ex As Exception
                    Return ""
                End Try
            End If
            If Char.IsLetter(letter) Then Return letter.ToString().ToUpperInvariant()
            Return ""
        End Function

    End Class

End Namespace
