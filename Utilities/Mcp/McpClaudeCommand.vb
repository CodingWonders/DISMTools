Option Strict On

Imports System.ComponentModel
Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Security.Principal
Imports System.Text

Namespace Utilities.Mcp

    ''' <summary>
    ''' Runs the command of Claude Code, which is the only safe way of changing its configuration
    ''' </summary>
    ''' <remarks>
    ''' DISMTools is elevated, and the command is in a folder that any program of the user can write to. It is always started with the
    ''' permissions of the desktop, never with those of DISMTools
    ''' </remarks>
    Friend Module McpClaudeCommand

        Private Const TimeoutMilliseconds As Integer = 60000

#Region "Native methods"

        Private Const PROCESS_QUERY_LIMITED_INFORMATION As Integer = &H1000
        Private Const TOKEN_ASSIGN_PRIMARY As Integer = &H1
        Private Const TOKEN_DUPLICATE As Integer = &H2
        Private Const TOKEN_QUERY As Integer = &H8
        Private Const TOKEN_ADJUST_DEFAULT As Integer = &H80
        Private Const TOKEN_ADJUST_SESSIONID As Integer = &H100
        Private Const SecurityImpersonation As Integer = 2
        Private Const TokenPrimary As Integer = 1
        Private Const CREATE_NO_WINDOW As Integer = &H8000000
        Private Const WAIT_OBJECT_0 As Integer = 0

        <StructLayout(LayoutKind.Sequential, CharSet:=CharSet.Unicode)>
        Private Structure STARTUPINFO
            Public cb As Integer
            Public lpReserved As String
            Public lpDesktop As String
            Public lpTitle As String
            Public dwX As Integer
            Public dwY As Integer
            Public dwXSize As Integer
            Public dwYSize As Integer
            Public dwXCountChars As Integer
            Public dwYCountChars As Integer
            Public dwFillAttribute As Integer
            Public dwFlags As Integer
            Public wShowWindow As Short
            Public cbReserved2 As Short
            Public lpReserved2 As IntPtr
            Public hStdInput As IntPtr
            Public hStdOutput As IntPtr
            Public hStdError As IntPtr
        End Structure

        <StructLayout(LayoutKind.Sequential)>
        Private Structure PROCESS_INFORMATION
            Public hProcess As IntPtr
            Public hThread As IntPtr
            Public dwProcessId As Integer
            Public dwThreadId As Integer
        End Structure

        <DllImport("user32.dll")>
        Private Function GetShellWindow() As IntPtr
        End Function

        <DllImport("user32.dll")>
        Private Function GetWindowThreadProcessId(hWnd As IntPtr, ByRef lpdwProcessId As Integer) As Integer
        End Function

        <DllImport("kernel32.dll", SetLastError:=True)>
        Private Function OpenProcess(dwDesiredAccess As Integer, <MarshalAs(UnmanagedType.Bool)> bInheritHandle As Boolean, dwProcessId As Integer) As IntPtr
        End Function

        <DllImport("advapi32.dll", SetLastError:=True)>
        Private Function OpenProcessToken(ProcessHandle As IntPtr, DesiredAccess As Integer, ByRef TokenHandle As IntPtr) As <MarshalAs(UnmanagedType.Bool)> Boolean
        End Function

        <DllImport("advapi32.dll", SetLastError:=True)>
        Private Function DuplicateTokenEx(hExistingToken As IntPtr, dwDesiredAccess As Integer, lpTokenAttributes As IntPtr, ImpersonationLevel As Integer, TokenType As Integer, ByRef phNewToken As IntPtr) As <MarshalAs(UnmanagedType.Bool)> Boolean
        End Function

        <DllImport("advapi32.dll", CharSet:=CharSet.Unicode, SetLastError:=True)>
        Private Function CreateProcessWithTokenW(hToken As IntPtr, dwLogonFlags As Integer, lpApplicationName As String, lpCommandLine As StringBuilder, dwCreationFlags As Integer, lpEnvironment As IntPtr, lpCurrentDirectory As String, ByRef lpStartupInfo As STARTUPINFO, ByRef lpProcessInformation As PROCESS_INFORMATION) As <MarshalAs(UnmanagedType.Bool)> Boolean
        End Function

        <DllImport("kernel32.dll", SetLastError:=True)>
        Private Function WaitForSingleObject(hHandle As IntPtr, dwMilliseconds As Integer) As Integer
        End Function

        <DllImport("kernel32.dll", SetLastError:=True)>
        Private Function GetExitCodeProcess(hProcess As IntPtr, ByRef lpExitCode As Integer) As <MarshalAs(UnmanagedType.Bool)> Boolean
        End Function

        <DllImport("kernel32.dll", SetLastError:=True)>
        Private Function TerminateProcess(hProcess As IntPtr, uExitCode As Integer) As <MarshalAs(UnmanagedType.Bool)> Boolean
        End Function

        <DllImport("kernel32.dll")>
        Private Function CloseHandle(hObject As IntPtr) As <MarshalAs(UnmanagedType.Bool)> Boolean
        End Function

#End Region

        ''' <summary>
        ''' Looks for the command where its installers leave it, and then in the PATH
        ''' </summary>
        ''' <returns>The full path, or nothing when it is not there</returns>
        Public Function Find(UserProfile As String, AppData As String) As String
            Dim folders As New List(Of String) From {Path.Combine(UserProfile, ".local", "bin"), Path.Combine(AppData, "npm")}
            folders.AddRange(If(Environment.GetEnvironmentVariable("PATH"), "").Split(";"c))
            For Each folder As String In folders
                Try
                    folder = folder.Trim().Trim(""""c)
                    If folder = "" OrElse Not Path.IsPathRooted(folder) Then Continue For
                    For Each fileName As String In {"claude.exe", "claude.cmd"}
                        Dim command As String = Path.Combine(folder, fileName)
                        If File.Exists(command) Then Return command
                    Next
                Catch ex As ArgumentException
                    ' The PATH can have anything in it
                End Try
            Next
            Return Nothing
        End Function

        ''' <summary>
        ''' Runs the command without elevation, and waits for it
        ''' </summary>
        ''' <returns>The exit code</returns>
        Public Function Run(CommandPath As String, Arguments As String) As Integer
            Dim applicationPath As String = CommandPath
            Dim commandLine As String = """" & CommandPath & """ " & Arguments
            If Path.GetExtension(CommandPath).Equals(".cmd", StringComparison.OrdinalIgnoreCase) Then
                applicationPath = Path.Combine(Environment.SystemDirectory, "cmd.exe")
                commandLine = """" & applicationPath & """ /d /s /c """ & commandLine & """"
            End If

            Dim token As IntPtr = GetDesktopToken()
            Try
                Dim startup As New STARTUPINFO()
                startup.cb = Marshal.SizeOf(GetType(STARTUPINFO))
                Dim process As New PROCESS_INFORMATION()
                If Not CreateProcessWithTokenW(token, 0, applicationPath, New StringBuilder(commandLine), CREATE_NO_WINDOW, IntPtr.Zero,
                                               Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), startup, process) Then Throw New Win32Exception()
                Try
                    If WaitForSingleObject(process.hProcess, TimeoutMilliseconds) <> WAIT_OBJECT_0 Then
                        TerminateProcess(process.hProcess, 1)
                        Throw New TimeoutException("Claude Code did not answer in time")
                    End If
                    Dim exitCode As Integer = 0
                    If Not GetExitCodeProcess(process.hProcess, exitCode) Then Throw New Win32Exception()
                    DynaLog.LogMessage("The command of Claude Code has finished with exit code " & exitCode)
                    Return exitCode
                Finally
                    CloseHandle(process.hThread)
                    CloseHandle(process.hProcess)
                End Try
            Finally
                CloseHandle(token)
            End Try
        End Function

        ''' <summary>
        ''' Gets a token with the permissions of the desktop. It is refused if it is elevated, or if it is of another user, as that one has another configuration
        ''' </summary>
        Private Function GetDesktopToken() As IntPtr
            Dim processId As Integer = 0
            GetWindowThreadProcessId(GetShellWindow(), processId)
            If processId = 0 Then Throw New InvalidOperationException("The Windows desktop is not running. Copy the command instead")

            Dim process As IntPtr = OpenProcess(PROCESS_QUERY_LIMITED_INFORMATION, False, processId)
            If process = IntPtr.Zero Then Throw New Win32Exception()
            Dim desktopToken As IntPtr = IntPtr.Zero
            Try
                If Not OpenProcessToken(process, TOKEN_DUPLICATE Or TOKEN_QUERY, desktopToken) Then Throw New Win32Exception()
                Using desktopUser As New WindowsIdentity(desktopToken)
                    Using currentUser As WindowsIdentity = WindowsIdentity.GetCurrent()
                        If Not desktopUser.User.Equals(currentUser.User) Then Throw New InvalidOperationException("DISMTools is running as another user. Copy the command instead")
                    End Using
                    If New WindowsPrincipal(desktopUser).IsInRole(WindowsBuiltInRole.Administrator) Then Throw New InvalidOperationException("The command can't be run without administrator rights. Copy it instead")
                End Using
                Dim token As IntPtr = IntPtr.Zero
                If Not DuplicateTokenEx(desktopToken, TOKEN_ASSIGN_PRIMARY Or TOKEN_DUPLICATE Or TOKEN_QUERY Or TOKEN_ADJUST_DEFAULT Or TOKEN_ADJUST_SESSIONID,
                                        IntPtr.Zero, SecurityImpersonation, TokenPrimary, token) Then Throw New Win32Exception()
                Return token
            Finally
                If desktopToken <> IntPtr.Zero Then CloseHandle(desktopToken)
                CloseHandle(process)
            End Try
        End Function

    End Module

End Namespace
