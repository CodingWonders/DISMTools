Option Strict On

Imports System.Globalization
Imports System.IO.Pipes
Imports System.Runtime.InteropServices
Imports System.Security.AccessControl
Imports System.Security.Principal
Imports System.Text
Imports System.Threading
Imports System.Threading.Tasks
Imports Microsoft.Win32.SafeHandles

Namespace Utilities.Mcp

    ''' <summary>
    ''' Lets the MCP helper connect to this window with a named pipe
    ''' </summary>
    ''' <remarks>
    ''' DISMTools runs elevated and MCP clients usually do not, so they cannot use the standard streams of this process. Only the
    ''' user that runs DISMTools can connect, and never from another computer. Messages are lines of JSON in UTF-8.
    ''' Every Await needs ConfigureAwait(False), so the server never depends on the UI thread or on what other code leaves in a pool thread
    ''' </remarks>
    Public Class McpPipeServer
        Implements IDisposable

        Private Const ERROR_PIPE_LOCAL As Integer = 229

        <DllImport("kernel32.dll", CharSet:=CharSet.Unicode, SetLastError:=True, EntryPoint:="GetNamedPipeClientComputerNameW")>
        Private Shared Function GetNamedPipeClientComputerName(Pipe As SafePipeHandle, ClientComputerName As StringBuilder, ClientComputerNameLength As UInteger) As <MarshalAs(UnmanagedType.Bool)> Boolean
        End Function

        Private Const PipeNamePrefix As String = "DISMTools.Mcp."
        Private Const MaxConnections As Integer = 4
        Private Const MaxRequestBytes As Integer = 64 * 1024
        Private Const BufferBytes As Integer = 4096

        ''' <summary>
        ''' How long a connection can stay without sending a complete message, in milliseconds
        ''' </summary>
        Private Const IdleTimeoutMs As Integer = 60000

        ''' <summary>
        ''' How long to wait before trying again when a pipe cannot be created, in milliseconds
        ''' </summary>
        Private Const RetryDelayMs As Integer = 5000

        Private ReadOnly State As IMcpStateProvider
        Private ReadOnly RequestAnswered As Action
        Private ReadOnly Stopping As New CancellationTokenSource()
        Private ReadOnly SyncRoot As New Object()
        Private ReadOnly OpenPipes As New List(Of NamedPipeServerStream)
        Private IsStarted As Boolean
        Private IsStopped As Boolean

        ''' <param name="StateProvider">Gets the state of the program</param>
        ''' <param name="OnRequestAnswered">Called after answering a client, on a background thread. It must return at once</param>
        Public Sub New(StateProvider As IMcpStateProvider, Optional OnRequestAnswered As Action = Nothing)
            If StateProvider Is Nothing Then Throw New ArgumentNullException("StateProvider")
            State = StateProvider
            RequestAnswered = OnRequestAnswered
        End Sub

        ''' <summary>
        ''' Gets the name of the pipe of this process: DISMTools.Mcp.(session ID).(process ID)
        ''' </summary>
        Public Shared Function GetPipeName() As String
            Using currentProcess As Process = Process.GetCurrentProcess()
                Return PipeNamePrefix & currentProcess.SessionId.ToString(CultureInfo.InvariantCulture) & "." & currentProcess.Id.ToString(CultureInfo.InvariantCulture)
            End Using
        End Function

        ''' <summary>
        ''' Gets who can use the pipe
        ''' </summary>
        ''' <remarks>
        ''' The user can read and write, but cannot create instances of the pipe: otherwise, a program that is not elevated could answer
        ''' in the name of DISMTools. Creating them needs the Administrators group, which is only enabled in elevated processes
        ''' </remarks>
        Public Shared Function CreatePipeSecurity() As PipeSecurity
            Dim security As New PipeSecurity()
            Using identity As WindowsIdentity = WindowsIdentity.GetCurrent()
                security.AddAccessRule(New PipeAccessRule(New SecurityIdentifier(WellKnownSidType.NetworkSid, Nothing), PipeAccessRights.FullControl, AccessControlType.Deny))
                security.AddAccessRule(New PipeAccessRule(identity.User, PipeAccessRights.ReadWrite, AccessControlType.Allow))
                security.AddAccessRule(New PipeAccessRule(New SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, Nothing), PipeAccessRights.CreateNewInstance, AccessControlType.Allow))
            End Using
            Return security
        End Function

        ''' <summary>
        ''' Starts waiting for connections in the background
        ''' </summary>
        Public Sub Start()
            SyncLock SyncRoot
                If IsStarted OrElse IsStopped Then Exit Sub
                IsStarted = True
            End SyncLock
            DynaLog.LogMessage("Starting MCP pipe server...")
            For connection As Integer = 1 To MaxConnections
                Dim unused As Task = Task.Run(AddressOf ServeConnectionsAsync)
            Next
        End Sub

        ''' <summary>
        ''' Closes every connection and stops waiting for new ones
        ''' </summary>
        Public Sub [Stop]()
            Dim pipesToClose As List(Of NamedPipeServerStream)
            SyncLock SyncRoot
                If IsStopped Then Exit Sub
                IsStopped = True
                pipesToClose = New List(Of NamedPipeServerStream)(OpenPipes)
                OpenPipes.Clear()
            End SyncLock
            DynaLog.LogMessage("Stopping MCP pipe server...")
            Stopping.Cancel()
            For Each pipe As NamedPipeServerStream In pipesToClose
                pipe.Dispose()
            Next
        End Sub

        Public Sub Dispose() Implements IDisposable.Dispose
            [Stop]()
        End Sub

        ''' <summary>
        ''' Serves one connection after another until the server stops
        ''' </summary>
        Private Async Function ServeConnectionsAsync() As Task
            While Not Stopping.IsCancellationRequested
                Dim isCreated As Boolean = False
                Try
                    Using pipe As NamedPipeServerStream = CreatePipe()
                        If pipe Is Nothing Then Exit While
                        isCreated = True
                        Try
                            Await pipe.WaitForConnectionAsync(Stopping.Token).ConfigureAwait(False)
                            If IsRemoteClient(pipe) Then
                                DynaLog.LogMessage("An MCP connection that came through the network was refused.")
                                Continue While
                            End If
                            Await ServeConnectionAsync(pipe).ConfigureAwait(False)
                        Finally
                            ForgetPipe(pipe)
                        End Try
                    End Using
                Catch ex As Exception
                    If Stopping.IsCancellationRequested Then Exit While
                    DynaLog.LogMessage("An MCP connection has failed. Error message: " & ex.Message)
                    ' Clients that go away end up here too. Nothing to do about them: just wait for the next one
                End Try
                If Not isCreated Then
                    Try
                        Await Task.Delay(RetryDelayMs, Stopping.Token).ConfigureAwait(False)
                    Catch ex As OperationCanceledException
                        Exit While
                    End Try
                End If
            End While
        End Function

        ''' <summary>
        ''' Determines whether a client is connected through the network, even if it is on this computer
        ''' </summary>
        ''' <remarks>The NETWORK rule of CreatePipeSecurity does not cover connections that this computer makes to its own network name</remarks>
        Private Shared Function IsRemoteClient(Pipe As NamedPipeServerStream) As Boolean
            Dim computerName As New StringBuilder(256)
            If GetNamedPipeClientComputerName(Pipe.SafePipeHandle, computerName, CUInt(computerName.Capacity * 2)) Then Return True
            ' Refuse the client too when Windows cannot tell
            Return Marshal.GetLastWin32Error() <> ERROR_PIPE_LOCAL
        End Function

        ''' <summary>
        ''' Creates an instance of the pipe
        ''' </summary>
        ''' <returns>The pipe, or Nothing when the server has stopped</returns>
        Private Function CreatePipe() As NamedPipeServerStream
            SyncLock SyncRoot
                If IsStopped Then Return Nothing
                Dim pipe As New NamedPipeServerStream(GetPipeName(), PipeDirection.InOut, MaxConnections, PipeTransmissionMode.Byte,
                                                      PipeOptions.Asynchronous, BufferBytes, BufferBytes, CreatePipeSecurity())
                OpenPipes.Add(pipe)
                Return pipe
            End SyncLock
        End Function

        Private Sub ForgetPipe(Pipe As NamedPipeServerStream)
            SyncLock SyncRoot
                OpenPipes.Remove(Pipe)
            End SyncLock
        End Sub

        ''' <summary>
        ''' Answers the requests of a client until it disconnects
        ''' </summary>
        Private Async Function ServeConnectionAsync(Pipe As NamedPipeServerStream) As Task
            Dim router As New McpRequestRouter(State, Sub(work) Pipe.RunAsClient(New PipeStreamImpersonationWorker(Sub() work())))
            Dim received As New List(Of Byte)
            Dim buffer(BufferBytes - 1) As Byte
            While True
                Dim lineEnd As Integer = received.IndexOf(10)
                If lineEnd < 0 Then
                    If received.Count > MaxRequestBytes Then
                        Await SendAsync(Pipe, router.HandleTooLong()).ConfigureAwait(False)
                        Exit While
                    End If
                    Dim pendingRead As Task(Of Integer) = Pipe.ReadAsync(buffer, 0, buffer.Length)
                    If Not Await CompletesInTimeAsync(pendingRead).ConfigureAwait(False) Then Exit While
                    Dim bytesRead As Integer = Await pendingRead.ConfigureAwait(False)
                    If bytesRead = 0 Then Exit While
                    received.AddRange(buffer.Take(bytesRead))
                    Continue While
                End If
                If lineEnd > MaxRequestBytes Then
                    Await SendAsync(Pipe, router.HandleTooLong()).ConfigureAwait(False)
                    Exit While
                End If
                Dim line As String = Encoding.UTF8.GetString(received.GetRange(0, lineEnd).ToArray())
                received.RemoveRange(0, lineEnd + 1)
                Dim response As McpResponse = router.Handle(line)
                If RequestAnswered IsNot Nothing AndAlso Not response.ClosesConnection Then RequestAnswered.Invoke()
                If Not Await SendAsync(Pipe, response).ConfigureAwait(False) OrElse response.ClosesConnection Then Exit While
            End While
        End Function

        ''' <summary>
        ''' Sends an answer
        ''' </summary>
        ''' <returns>False when the client did not read it in time</returns>
        Private Async Function SendAsync(Pipe As NamedPipeServerStream, Response As McpResponse) As Task(Of Boolean)
            Dim content As Byte() = Encoding.UTF8.GetBytes(Response.Json & vbLf)
            Dim pendingWrite As Task = Pipe.WriteAsync(content, 0, content.Length)
            If Not Await CompletesInTimeAsync(pendingWrite).ConfigureAwait(False) Then Return False
            Await pendingWrite.ConfigureAwait(False)
            Return True
        End Function

        ''' <summary>
        ''' Waits for a pipe operation, for no longer than IdleTimeoutMs
        ''' </summary>
        ''' <returns>False when it takes too long. The caller must then close the pipe, which ends the operation</returns>
        Private Async Function CompletesInTimeAsync(PendingOperation As Task) As Task(Of Boolean)
            Using timeout As CancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(Stopping.Token)
                Dim finished As Task = Await Task.WhenAny(PendingOperation, Task.Delay(IdleTimeoutMs, timeout.Token)).ConfigureAwait(False)
                timeout.Cancel()
                If finished Is PendingOperation Then Return True
            End Using
            ' Closing the pipe makes the operation fail. Observe that failure, as nothing else will
            Dim unused As Task = PendingOperation.ContinueWith(Sub(failed) DynaLog.LogMessage("An idle MCP connection was closed."), TaskContinuationOptions.OnlyOnFaulted)
            Return False
        End Function

    End Class

End Namespace
