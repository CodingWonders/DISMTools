using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32.SafeHandles;

namespace DISMTools.Mcp
{
    internal static class NativeMethods
    {
        private const uint ProcessQueryLimitedInformation = 0x1000;
        private static readonly IntPtr InvalidHandle = new IntPtr(-1);

        // The file times are pairs of 32-bit values in the original structure, so there is no padding before them
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4)]
        private struct FindData
        {
            public uint Attributes;
            public long CreationTime;
            public long LastAccessTime;
            public long LastWriteTime;
            public uint SizeHigh;
            public uint SizeLow;
            public uint Reserved0;
            public uint Reserved1;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string FileName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 14)] public string AlternateFileName;
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr FindFirstFileW(string fileName, out FindData findData);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool FindNextFileW(IntPtr handle, out FindData findData);

        [DllImport("kernel32.dll")]
        private static extern bool FindClose(IntPtr handle);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool GetNamedPipeServerProcessId(SafePipeHandle pipe, out uint serverProcessId);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr OpenProcess(uint access, bool inheritHandle, uint processId);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool QueryFullProcessImageNameW(IntPtr process, uint flags, StringBuilder name, ref uint size);

        [DllImport("kernel32.dll")]
        private static extern bool CloseHandle(IntPtr handle);

        /// <summary>
        /// Gets the names of the pipes of this computer. Directory.GetFiles is not used because it fails when any program
        /// has a pipe whose name is not a valid file name
        /// </summary>
        public static List<string> GetPipeNames()
        {
            var names = new List<string>();
            IntPtr handle = FindFirstFileW(@"\\.\pipe\*", out FindData data);
            if (handle == InvalidHandle) throw new Win32Exception(Marshal.GetLastWin32Error());
            try
            {
                do
                {
                    names.Add(data.FileName);
                }
                while (FindNextFileW(handle, out data));
            }
            finally
            {
                FindClose(handle);
            }
            return names;
        }

        /// <summary>
        /// Gets the ID of the process that is at the other end of a pipe
        /// </summary>
        public static int GetServerProcessId(SafePipeHandle pipe)
        {
            if (!GetNamedPipeServerProcessId(pipe, out uint processId)) throw new Win32Exception(Marshal.GetLastWin32Error());
            return (int)processId;
        }

        /// <summary>
        /// Gets the program of a process. This works with elevated processes too
        /// </summary>
        public static string GetProcessPath(int processId)
        {
            IntPtr process = OpenProcess(ProcessQueryLimitedInformation, false, (uint)processId);
            if (process == IntPtr.Zero) throw new Win32Exception(Marshal.GetLastWin32Error());
            try
            {
                var path = new StringBuilder(32768);
                uint size = (uint)path.Capacity;
                if (!QueryFullProcessImageNameW(process, 0, path, ref size)) throw new Win32Exception(Marshal.GetLastWin32Error());
                return path.ToString();
            }
            finally
            {
                CloseHandle(process);
            }
        }
    }
}
