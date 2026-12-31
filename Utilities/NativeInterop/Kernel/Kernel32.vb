Imports System.Runtime.InteropServices

Namespace Utilities.NativeInterop.Kernel

    Public Class Kernel32

        ''' <summary>
        ''' Frees a buffer allocated by ConvertStringSecurityDescriptorToSecurityDescriptor
        ''' </summary>
        ''' <param name="hMem">The buffer to free</param>
        ''' <returns>IntPtr.Zero if the function succeeded; the handle passed in if it did not</returns>
        ''' <remarks>Exported by kernel32, but kept here since it frees AdvApi buffers. Reference: winbase.h</remarks>
        <DllImport("kernel32.dll", SetLastError:=True)>
        Public Shared Function LocalFree(hMem As IntPtr) As IntPtr
        End Function

        ''' <summary>
        ''' Firmware types reported by GetFirmwareType. Reference: winnt.h (FIRMWARE_TYPE)
        ''' </summary>
        Public Enum FirmwareType As Integer
            Unknown = 0
            Bios = 1
            Uefi = 2
        End Enum

        ''' <summary>
        ''' Gets a bitmask of the drive letters that are currently in use. Bit 0 is A:, bit 1 is B:, and so on
        ''' </summary>
        ''' <returns>The bitmask of drive letters in use, or 0 if the function failed</returns>
        ''' <remarks>Reference: fileapi.h</remarks>
        <DllImport("kernel32.dll", SetLastError:=True)>
        Public Shared Function GetLogicalDrives() As UInteger
        End Function

        ''' <summary>
        ''' Mounts a volume on a drive letter or an empty folder
        ''' </summary>
        ''' <param name="lpszVolumeMountPoint">The mount point, with a trailing backslash (for example, Z:\)</param>
        ''' <param name="lpszVolumeName">The volume GUID path, with a trailing backslash (\\?\Volume{GUID}\)</param>
        ''' <returns>True if the function succeeded</returns>
        ''' <remarks>Reference: winbase.h</remarks>
        <DllImport("kernel32.dll", CharSet:=CharSet.Unicode, SetLastError:=True)>
        Public Shared Function SetVolumeMountPoint(lpszVolumeMountPoint As String, lpszVolumeName As String) As <MarshalAs(UnmanagedType.Bool)> Boolean
        End Function

        ''' <summary>
        ''' Removes a drive letter or a mounted folder from a volume
        ''' </summary>
        ''' <param name="lpszVolumeMountPoint">The mount point to remove, with a trailing backslash (for example, Z:\)</param>
        ''' <returns>True if the function succeeded</returns>
        ''' <remarks>Reference: fileapi.h</remarks>
        <DllImport("kernel32.dll", CharSet:=CharSet.Unicode, SetLastError:=True)>
        Public Shared Function DeleteVolumeMountPoint(lpszVolumeMountPoint As String) As <MarshalAs(UnmanagedType.Bool)> Boolean
        End Function

        ''' <summary>
        ''' Gets the firmware type of the computer (BIOS or UEFI)
        ''' </summary>
        ''' <param name="FirmwareType">Receives the firmware type</param>
        ''' <returns>True if the function succeeded</returns>
        ''' <remarks>Available on Windows 8 and later. Reference: winbase.h</remarks>
        <DllImport("kernel32.dll", SetLastError:=True)>
        Public Shared Function GetFirmwareType(ByRef FirmwareType As FirmwareType) As <MarshalAs(UnmanagedType.Bool)> Boolean
        End Function

        Public Const GENERIC_READ As UInteger = &H80000000UI
        Public Const GENERIC_WRITE As UInteger = &H40000000UI
        Public Const FILE_SHARE_READ As UInteger = &H1UI
        Public Const FILE_SHARE_WRITE As UInteger = &H2UI
        Public Const OPEN_EXISTING As UInteger = 3UI

        ''' <summary>
        ''' Gets the partition table of a disk. Reference: winioctl.h
        ''' </summary>
        Public Const IOCTL_DISK_GET_DRIVE_LAYOUT_EX As UInteger = &H70050UI
        ''' <summary>
        ''' Writes the partition table of a disk. Reference: winioctl.h
        ''' </summary>
        Public Const IOCTL_DISK_SET_DRIVE_LAYOUT_EX As UInteger = &H7C054UI
        ''' <summary>
        ''' Makes the disk driver read the partition table again. Reference: winioctl.h
        ''' </summary>
        Public Const IOCTL_DISK_UPDATE_PROPERTIES As UInteger = &H70140UI

        ''' <summary>
        ''' Opens a file or a device, such as \\.\PhysicalDrive0
        ''' </summary>
        ''' <remarks>Reference: fileapi.h</remarks>
        <DllImport("kernel32.dll", CharSet:=CharSet.Unicode, SetLastError:=True)>
        Public Shared Function CreateFile(lpFileName As String, dwDesiredAccess As UInteger, dwShareMode As UInteger, lpSecurityAttributes As IntPtr,
                                          dwCreationDisposition As UInteger, dwFlagsAndAttributes As UInteger, hTemplateFile As IntPtr) As Microsoft.Win32.SafeHandles.SafeFileHandle
        End Function

        ''' <summary>
        ''' Sends a control code to a device driver
        ''' </summary>
        ''' <remarks>Reference: ioapiset.h</remarks>
        <DllImport("kernel32.dll", SetLastError:=True)>
        Public Shared Function DeviceIoControl(hDevice As Microsoft.Win32.SafeHandles.SafeFileHandle, dwIoControlCode As UInteger, lpInBuffer As Byte(), nInBufferSize As Integer,
                                               lpOutBuffer As Byte(), nOutBufferSize As Integer, ByRef lpBytesReturned As Integer, lpOverlapped As IntPtr) As <MarshalAs(UnmanagedType.Bool)> Boolean
        End Function

    End Class

End Namespace