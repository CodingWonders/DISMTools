Imports System.ComponentModel
Imports System.IO
Imports System.Net
Imports System.Net.Sockets
Imports System.ServiceProcess
Imports System.Text
Imports System.Text.RegularExpressions
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq
Imports SdsManager.Api

Namespace Services

    ''' <summary>
    ''' The SDS installation of this computer: whether there is one, where it is, and which of its programs
    ''' are not running. DISMTools leaves all of this to SDS Manager (see the /localserver switch).
    ''' </summary>
    Public NotInheritable Class LocalServer

        ''' <summary>The file in the deployment root that says that SDS was set up.</summary>
        Public Const MarkerFileName As String = "__SDS__"

        Private Const PxeProcessName As String = "SharpPXE"
        Private Const WebProcessName As String = "SdsWeb"

        Private ReadOnly m_serverExe As String
        Private ReadOnly m_pxeExe As String
        Private ReadOnly m_webExe As String

        Private Sub New(serverExe As String, root As String)
            m_serverExe = serverExe
            m_pxeExe = Path.Combine(root, "PXECORE", "SharpPXE.exe")
            ' SERVER and WEBCLIENT are next to each other in the program folder.
            m_webExe = Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(serverExe)), "WEBCLIENT", "SdsWeb.exe")
        End Sub

        ''' <summary>
        ''' Finds the SDS server set up on this computer, in any folder. Nothing when there is none, or when its
        ''' preparation did not get to the end: no service, no marker, and nothing running.
        ''' </summary>
        Public Shared Function Find() As LocalServer
            Dim serverExe As String = ServerHost.FindServerExecutable()
            If serverExe Is Nothing Then Return Nothing
            Dim root As String = If(ServerHost.ReadConfig().Root, ServerPreparer.DefaultRemoteInstallFolder())
            If Not ServerPreparer.ServiceExists(ServerPreparer.SdsServiceName) AndAlso
               Not File.Exists(Path.Combine(root, MarkerFileName)) AndAlso
               Not IsProcessRunning(ServerHost.ProcessName) Then Return Nothing
            Return New LocalServer(serverExe, root)
        End Function

        ''' <summary>Servers prepared with older DISMTools versions carry their own .NET runtime.</summary>
        Public ReadOnly Property IsSelfContained As Boolean
            Get
                Return File.Exists(Path.Combine(Path.GetDirectoryName(m_serverExe), "coreclr.dll"))
            End Get
        End Property

        Friend ReadOnly Property ServerExe As String
            Get
                Return m_serverExe
            End Get
        End Property

        Friend ReadOnly Property PxeExe As String
            Get
                Return m_pxeExe
            End Get
        End Property

        Friend ReadOnly Property WebExe As String
            Get
                Return m_webExe
            End Get
        End Property

        Friend ReadOnly Property IsPxeRunning As Boolean
            Get
                Return ServerPreparer.ServiceRunning(ServerPreparer.PxeServiceName) OrElse IsProcessRunning(PxeProcessName)
            End Get
        End Property

        Friend ReadOnly Property IsWebRunning As Boolean
            Get
                Return IsProcessRunning(WebProcessName)
            End Get
        End Property

        ''' <summary>True when the SDS server itself runs, as a service or as a program.</summary>
        Public ReadOnly Property IsServerRunning As Boolean
            Get
                If Not ServerPreparer.ServiceExists(ServerPreparer.SdsServiceName) Then Return IsProcessRunning(ServerHost.ProcessName)
                Return ServerPreparer.ServiceRunning(ServerPreparer.SdsServiceName)
            End Get
        End Property

        ''' <summary>
        ''' True when the server, SharpPXE or the web console is installed but not running. A web console that is turned off
        ''' in the settings of the server does not count.
        ''' </summary>
        Public ReadOnly Property HasStoppedPrograms As Boolean
            Get
                Return IsStopped(ServerPreparer.SdsServiceName, ServerHost.ProcessName, m_serverExe) OrElse
                    IsStopped(ServerPreparer.PxeServiceName, PxeProcessName, m_pxeExe) OrElse
                    (IsStopped(Nothing, WebProcessName, m_webExe) AndAlso Not IsWebTurnedOff())
            End Get
        End Property

        ''' <summary>
        ''' Starts what is not running. Needs administrator rights, and can take a minute per service. One that does not
        ''' start does not stop the others: the result says what went wrong, and is Nothing when everything started.
        ''' </summary>
        Public Function StartPrograms() As String
            Dim problems As New StringBuilder()
            StartProgram(ServerPreparer.SdsServiceName, ServerHost.ProcessName, m_serverExe, problems)
            StartProgram(ServerPreparer.PxeServiceName, PxeProcessName, m_pxeExe, problems)
            If IsStopped(Nothing, WebProcessName, m_webExe) Then
                ' Only the server knows whether the web console is turned off, and it may have just been started.
                If IsServerRunning Then WaitForPortAsync(ApiPort(), TimeSpan.FromSeconds(30)).Wait()
                If Not IsWebTurnedOff() Then StartProgram(Nothing, WebProcessName, m_webExe, problems)
            End If
            Return If(problems.Length = 0, Nothing, problems.ToString().TrimEnd())
        End Function

        ''' <summary>
        ''' True when the server says that the web console is turned off. False when it is on, when the server is too old to
        ''' have the setting, and when it does not answer: the web console then finds out by itself.
        ''' </summary>
        Private Function IsWebTurnedOff() As Boolean
            Try
                Dim request As HttpWebRequest = WebRequest.CreateHttp(String.Format("http://localhost:{0}/api/web-console", ApiPort()))
                request.Proxy = Nothing
                request.Timeout = 3000
                Using response As WebResponse = request.GetResponse()
                    Using reader As New StreamReader(response.GetResponseStream())
                        Dim enabled As JToken = JObject.Parse(reader.ReadToEnd())("enabled")
                        Return enabled IsNot Nothing AndAlso enabled.Type = JTokenType.Boolean AndAlso Not CBool(enabled)
                    End Using
                End Using
            Catch ex As Exception When TypeOf ex Is WebException OrElse TypeOf ex Is IOException OrElse TypeOf ex Is JsonException
                Return False
            End Try
        End Function

        ''' <summary>The HTTPS port in the settings of the server, else the usual one. 0 when HTTPS is turned off there.</summary>
        Public Function HttpsPort() As Integer
            Try
                Dim port As JToken = JObject.Parse(File.ReadAllText(Path.Combine(Path.GetDirectoryName(m_serverExe), "appsettings.json"))).SelectToken("Sds.HttpsPort")
                If port IsNot Nothing AndAlso port.Type = JTokenType.Integer Then Return Math.Max(0, CInt(port))
            Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException OrElse TypeOf ex Is JsonException
                ' The usual port
            End Try
            Return SdsServerEndpoint.DefaultHttpsPort
        End Function

        ''' <summary>The HTTP port in the settings of the server, else the usual one.</summary>
        Private Function ApiPort() As Integer
            Try
                Dim urls As String = CStr(JObject.Parse(File.ReadAllText(Path.Combine(Path.GetDirectoryName(m_serverExe), "appsettings.json")))("Urls"))
                Dim found As Match = Regex.Match(If(urls, String.Empty), "http://[^;]*?:(\d{1,5})(?=[/;]|$)", RegexOptions.IgnoreCase)
                If found.Success Then Return Integer.Parse(found.Groups(1).Value)
            Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException OrElse TypeOf ex Is JsonException
                ' The usual port
            End Try
            Return SdsServerEndpoint.DefaultHttpPort
        End Function

        ''' <summary>
        ''' Starts the web console after it was turned on, or ends it after it was turned off. Asks for administrator rights
        ''' when SDS Manager does not have them. The result says what went wrong, and is Nothing when all went well.
        ''' </summary>
        Public Function ApplyWebConsoleSetting(enabled As Boolean) As String
            If enabled = IsWebRunning OrElse Not File.Exists(m_webExe) Then Return Nothing
            Dim elevated As Boolean = ServerHost.GetWindowsAdminState() = WindowsAdminState.Elevated
            Try
                If enabled Then
                    ' It needs the rights to read the private key of the HTTPS certificate.
                    Dim start As New ProcessStartInfo(m_webExe) With {.WorkingDirectory = Path.GetDirectoryName(m_webExe), .WindowStyle = ProcessWindowStyle.Minimized, .UseShellExecute = True}
                    If Not elevated Then start.Verb = "runas"
                    Process.Start(start).Dispose()
                ElseIf elevated Then
                    For Each running As Process In Process.GetProcessesByName(WebProcessName)
                        Using running
                            running.Kill()
                            running.WaitForExit(15000)
                        End Using
                    Next
                Else
                    Dim arguments As String = "/F /IM " & WebProcessName & ".exe"
                    Dim taskKill As String = Path.Combine(Environment.SystemDirectory, "taskkill.exe")
                    Using ending As Process = Process.Start(New ProcessStartInfo(taskKill, arguments) With {.UseShellExecute = True, .Verb = "runas", .WindowStyle = ProcessWindowStyle.Hidden})
                        ending.WaitForExit(15000)
                    End Using
                End If
                Return Nothing
            Catch ex As Exception When TypeOf ex Is Win32Exception OrElse TypeOf ex Is InvalidOperationException
                Return ex.Message
            End Try
        End Function

        ''' <summary>Waits until something listens on a port of this computer. False when nothing does in time.</summary>
        Public Shared Async Function WaitForPortAsync(port As Integer, timeout As TimeSpan) As Task(Of Boolean)
            Dim watch As Stopwatch = Stopwatch.StartNew()
            Do
                Try
                    Using client As New TcpClient()
                        Await client.ConnectAsync("localhost", port)
                        Return True
                    End Using
                Catch ex As SocketException
                    ' Not yet
                End Try
                Await Task.Delay(500)
            Loop While watch.Elapsed < timeout
            Return False
        End Function

        Friend Shared Sub StartProgram(serviceName As String, processName As String, exe As String, problems As StringBuilder)
            Try
                If Not IsStopped(serviceName, processName, exe) Then Exit Sub
                If serviceName IsNot Nothing AndAlso ServerPreparer.ServiceExists(serviceName) Then
                    Using controller As New ServiceController(serviceName)
                        If controller.Status = ServiceControllerStatus.Stopped Then controller.Start()
                        controller.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(60))
                    End Using
                Else
                    Process.Start(New ProcessStartInfo(exe) With {.WorkingDirectory = Path.GetDirectoryName(exe), .WindowStyle = ProcessWindowStyle.Minimized, .UseShellExecute = True}).Dispose()
                End If
            Catch ex As Exception
                ' The reason a service gives is in the inner exception.
                problems.AppendLine(Path.GetFileNameWithoutExtension(exe) & ": " & If(ex.InnerException Is Nothing, ex.Message, ex.InnerException.Message))
            End Try
        End Sub

        ''' <summary>
        ''' True when a program is installed but not running. A service counts instead of the program when there is one;
        ''' a disabled service is left alone, because someone turned it off on purpose.
        ''' </summary>
        Private Shared Function IsStopped(serviceName As String, processName As String, exe As String) As Boolean
            If serviceName IsNot Nothing AndAlso ServerPreparer.ServiceExists(serviceName) Then
                Using controller As New ServiceController(serviceName)
                    Return controller.Status <> ServiceControllerStatus.Running AndAlso controller.StartType <> ServiceStartMode.Disabled
                End Using
            End If
            Return File.Exists(exe) AndAlso Not IsProcessRunning(processName)
        End Function

        Private Shared Function IsProcessRunning(processName As String) As Boolean
            Dim running As Process() = Process.GetProcessesByName(processName)
            For Each p As Process In running
                p.Dispose()
            Next
            Return running.Length > 0
        End Function

    End Class

End Namespace
