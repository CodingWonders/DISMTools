Imports System.Runtime.InteropServices
Imports System.Threading

''' <summary>
''' Helpers to ask console processes, such as DISM, to stop gracefully
''' </summary>
''' <remarks>
''' Processes are asked to stop with Ctrl+C, the same as a user pressing it in a console window. DISM handles Ctrl+C by
''' rolling back and cleaning up the current operation. Processes are never killed, because killing DISM in the middle of
''' an operation can leave a mounted image in a corrupt state.
''' </remarks>
Public NotInheritable Class ConsoleCtrlHelper

    Private NotInheritable Class NativeMethods

        Private Sub New()
        End Sub

        <DllImport("kernel32.dll", SetLastError:=True)>
        Public Shared Function AttachConsole(dwProcessId As UInteger) As <MarshalAs(UnmanagedType.Bool)> Boolean
        End Function

        <DllImport("kernel32.dll", SetLastError:=True)>
        Public Shared Function FreeConsole() As <MarshalAs(UnmanagedType.Bool)> Boolean
        End Function

        <DllImport("kernel32.dll", SetLastError:=True)>
        Public Shared Function SetConsoleCtrlHandler(HandlerRoutine As IntPtr, <MarshalAs(UnmanagedType.Bool)> Add As Boolean) As <MarshalAs(UnmanagedType.Bool)> Boolean
        End Function

        <DllImport("kernel32.dll", SetLastError:=True)>
        Public Shared Function GenerateConsoleCtrlEvent(dwCtrlEvent As UInteger, dwProcessGroupId As UInteger) As <MarshalAs(UnmanagedType.Bool)> Boolean
        End Function

    End Class

    Private Const CTRL_C_EVENT As UInteger = 0

    ''' <summary>
    ''' The time, in milliseconds, to wait for the Ctrl+C event to be delivered before this program handles Ctrl+C again
    ''' </summary>
    Private Const CtrlEventDeliveryDelay As Integer = 500

    ''' <summary>
    ''' The time, in milliseconds, between checks for cancellation while waiting for a process
    ''' </summary>
    Private Const WaitInterval As Integer = 250

    Private Shared ReadOnly CtrlLock As New Object()

    Private Sub New()
    End Sub

    ''' <summary>
    ''' Sends Ctrl+C to the console of a process
    ''' </summary>
    ''' <param name="TargetProcess">The process to send Ctrl+C to. It must be a console process</param>
    ''' <returns>Whether the event could be sent</returns>
    ''' <remarks>
    ''' This program attaches to the console of the process, ignores Ctrl+C itself while the event is delivered, and detaches.
    ''' Every process attached to that console receives the event.
    ''' </remarks>
    Public Shared Function SendCtrlC(TargetProcess As Process) As Boolean
        If TargetProcess Is Nothing Then Return False
        SyncLock CtrlLock
            Try
                If TargetProcess.HasExited Then Return True
                Dim processId As UInteger = CUInt(TargetProcess.Id)
                If Not NativeMethods.AttachConsole(processId) Then
                    ' We may already be attached to a console. Detach and try again
                    NativeMethods.FreeConsole()
                    If Not NativeMethods.AttachConsole(processId) Then
                        DynaLog.LogMessage("Could not attach to the console of process " & processId & ". Error code: " & Marshal.GetLastWin32Error())
                        Return False
                    End If
                End If
                Dim eventSent As Boolean = False
                Try
                    ' Ignore Ctrl+C in this program while the event is delivered
                    NativeMethods.SetConsoleCtrlHandler(IntPtr.Zero, True)
                    eventSent = NativeMethods.GenerateConsoleCtrlEvent(CTRL_C_EVENT, 0)
                    If Not eventSent Then
                        DynaLog.LogMessage("Could not send Ctrl+C to process " & processId & ". Error code: " & Marshal.GetLastWin32Error())
                    End If
                    Thread.Sleep(CtrlEventDeliveryDelay)
                Finally
                    NativeMethods.FreeConsole()
                    NativeMethods.SetConsoleCtrlHandler(IntPtr.Zero, False)
                End Try
                Return eventSent
            Catch ex As Exception
                DynaLog.LogMessage("Could not send Ctrl+C to the process. Error message: " & ex.Message)
                Return False
            End Try
        End SyncLock
    End Function

    ''' <summary>
    ''' Waits for a process to exit. If cancellation is requested while waiting, asks the process to stop with Ctrl+C once and keeps waiting for it to exit on its own
    ''' </summary>
    ''' <param name="TargetProcess">The process to wait for</param>
    ''' <param name="Cancellation">A token that, when cancelled, makes this method send Ctrl+C to the process</param>
    ''' <remarks>When the token cannot be cancelled, this is the same as calling WaitForExit</remarks>
    Public Shared Sub WaitForExit(TargetProcess As Process, Cancellation As CancellationToken)
        If TargetProcess Is Nothing Then Exit Sub
        If Not Cancellation.CanBeCanceled Then
            TargetProcess.WaitForExit()
            Exit Sub
        End If
        Dim ctrlCSent As Boolean = False
        While Not TargetProcess.WaitForExit(WaitInterval)
            If Not ctrlCSent AndAlso Cancellation.IsCancellationRequested Then
                ctrlCSent = True
                DynaLog.LogMessage("Cancellation was requested. Asking process " & TargetProcess.Id & " to stop with Ctrl+C...")
                If SendCtrlC(TargetProcess) Then
                    DynaLog.LogMessage("Ctrl+C was sent. Waiting for the process to exit on its own...")
                Else
                    DynaLog.LogMessage("Ctrl+C could not be sent. Waiting for the process to finish...")
                End If
            End If
        End While
        ' Wait again without a timeout so redirected output is flushed
        TargetProcess.WaitForExit()
    End Sub

End Class
