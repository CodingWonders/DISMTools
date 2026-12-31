Imports System.Net
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Net.Security
Imports System.Security.Cryptography.X509Certificates
Imports System.Text
Imports System.Threading
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Converters
Imports Newtonsoft.Json.Serialization

Namespace Api

    ''' <summary>How a <see cref="SdsRestClient"/> authenticates its requests.</summary>
    Public Enum SdsAuthMode
        ''' <summary>Negotiate (Kerberos/NTLM) with the Windows account running this program, or with
        ''' the explicit credentials of another Windows account (<see cref="SdsRestClient.SignInCredential"/>).</summary>
        Windows
        ''' <summary>The sds.session cookie issued by POST /api/auth/login.</summary>
        Password
    End Enum

    ''' <summary>
    ''' The single place where SDS REST requests are sent. Every other module (sign-in, images,
    ''' drivers...) calls the API through this class and never touches HttpClient directly.
    '''
    ''' It takes care of:
    ''' <list type="bullet">
    ''' <item>the base address and the authentication of the session (Windows or cookie),</item>
    ''' <item>the X-SDS-Request header the server requires for cookie authenticated writes and login,</item>
    ''' <item>JSON in camelCase with enums as strings, nulls left out,</item>
    ''' <item>turning error answers (RFC 7807 problem details) and network failures into <see cref="SdsApiException"/>,</item>
    ''' <item>server certificates the user chose to trust (<see cref="CertificateTrustStore"/>).</item>
    ''' </list>
    ''' One instance is one session: it keeps its cookies until it is disposed.
    ''' </summary>
    Public NotInheritable Class SdsRestClient
        Implements IDisposable

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("SdsRestClient")

        ''' <summary>Header the server requires on login and on cookie authenticated writes (CSRF guard).</summary>
        Public Const RequestHeaderName As String = "X-SDS-Request"

        Private Shared ReadOnly JsonSettings As New JsonSerializerSettings With {
            .ContractResolver = New CamelCasePropertyNamesContractResolver(),
            .NullValueHandling = NullValueHandling.Ignore,
            .DateTimeZoneHandling = DateTimeZoneHandling.RoundtripKind,
            .Converters = New List(Of JsonConverter) From {New StringEnumConverter()}
        }

        Private ReadOnly m_handler As HttpClientHandler
        Private ReadOnly m_http As HttpClient
        Private ReadOnly m_trustStore As CertificateTrustStore

        ' Certificate refused by the last TLS handshake, reported to the caller as
        ' SdsUntrustedCertificateException so it can offer to trust it.
        Private m_rejectedCertificate As X509Certificate2
        Private m_rejectedErrors As SslPolicyErrors

        Private ReadOnly m_endpoint As SdsServerEndpoint

        ' Timeout of ordinary requests. HttpClient.Timeout is infinite so that uploads and
        ' downloads of large WIM files can take as long as they need; see SendRawAsync.
        Private ReadOnly m_requestTimeout As TimeSpan

        Public ReadOnly Property Endpoint As SdsServerEndpoint
            Get
                Return m_endpoint
            End Get
        End Property

        Private ReadOnly m_authMode As SdsAuthMode

        Public ReadOnly Property AuthMode As SdsAuthMode
            Get
                Return m_authMode
            End Get
        End Property

        Private ReadOnly m_signInCredential As NetworkCredential

        ''' <summary>
        ''' Credentials of another Windows account used for Negotiate, or Nothing when a Windows
        ''' session uses the account running this program. Kept for the whole session because
        ''' Negotiate authenticates every new connection.
        ''' </summary>
        Public ReadOnly Property SignInCredential As NetworkCredential
            Get
                Return m_signInCredential
            End Get
        End Property

        ''' <param name="credential">With <see cref="SdsAuthMode.Windows"/>: another Windows account to
        ''' authenticate as with Negotiate instead of the account running this program.</param>
        Public Sub New(endpoint As SdsServerEndpoint, authMode As SdsAuthMode, Optional trustStore As CertificateTrustStore = Nothing, Optional timeout As TimeSpan? = Nothing, Optional credential As NetworkCredential = Nothing)
            If endpoint Is Nothing Then Throw New ArgumentNullException("endpoint")
            If credential IsNot Nothing AndAlso authMode <> SdsAuthMode.Windows Then Throw New ArgumentException(Loc("ExplicitWindowsCredentialsNeedWindows.Message"), "credential")

            m_endpoint = endpoint
            m_authMode = authMode
            m_trustStore = If(trustStore, New CertificateTrustStore())
            m_signInCredential = credential

            m_handler = New HttpClientHandler With {
                .UseDefaultCredentials = (authMode = SdsAuthMode.Windows AndAlso credential Is Nothing),
                .UseCookies = True,
                .CookieContainer = New CookieContainer(),
                .AllowAutoRedirect = False,
                .MaxConnectionsPerServer = 8,
                .AutomaticDecompression = DecompressionMethods.GZip Or DecompressionMethods.Deflate,
                .ServerCertificateCustomValidationCallback = AddressOf ValidateServerCertificate
            }

            If credential IsNot Nothing Then
                ' Offer the credentials only to this server, and only for Windows authentication
                ' (Negotiate, which falls back to NTLM), never Basic or Digest.
                Dim credentials As New CredentialCache()
                credentials.Add(endpoint.BaseUri, "Negotiate", credential)
                credentials.Add(endpoint.BaseUri, "NTLM", credential)
                m_handler.Credentials = credentials
            End If

            m_requestTimeout = If(timeout, TimeSpan.FromSeconds(30))
            m_http = New HttpClient(m_handler, disposeHandler:=True) With {
                .BaseAddress = endpoint.BaseUri,
                .Timeout = Threading.Timeout.InfiniteTimeSpan
            }
            m_http.DefaultRequestHeaders.Accept.Add(New MediaTypeWithQualityHeaderValue("application/json"))
            m_http.DefaultRequestHeaders.Accept.Add(New MediaTypeWithQualityHeaderValue("application/problem+json"))
            m_http.DefaultRequestHeaders.Add(RequestHeaderName, "1")
            m_http.DefaultRequestHeaders.UserAgent.Add(New ProductInfoHeaderValue("SdsManager", GetType(SdsRestClient).Assembly.GetName().Version.ToString()))
        End Sub

        ''' <summary>Store consulted for certificates Windows does not trust.</summary>
        Public ReadOnly Property TrustStore As CertificateTrustStore
            Get
                Return m_trustStore
            End Get
        End Property

#Region "Verbs"

        Public Function GetAsync(Of T)(path As String, Optional cancellationToken As CancellationToken = Nothing) As Task(Of T)
            Return SendAsync(Of T)(HttpMethod.Get, path, Nothing, cancellationToken)
        End Function

        Public Function PostAsync(Of T)(path As String, Optional body As Object = Nothing, Optional cancellationToken As CancellationToken = Nothing) As Task(Of T)
            Return SendAsync(Of T)(HttpMethod.Post, path, body, cancellationToken)
        End Function

        Public Function PostAsync(path As String, Optional body As Object = Nothing, Optional cancellationToken As CancellationToken = Nothing) As Task
            Return SendAsync(Of Object)(HttpMethod.Post, path, body, cancellationToken)
        End Function

        Public Function PutAsync(Of T)(path As String, body As Object, Optional cancellationToken As CancellationToken = Nothing) As Task(Of T)
            Return SendAsync(Of T)(HttpMethod.Put, path, body, cancellationToken)
        End Function

        Public Function PatchAsync(Of T)(path As String, body As Object, Optional cancellationToken As CancellationToken = Nothing) As Task(Of T)
            Return SendAsync(Of T)(New HttpMethod("PATCH"), path, body, cancellationToken)
        End Function

        Public Function DeleteAsync(path As String, Optional cancellationToken As CancellationToken = Nothing) As Task
            Return SendAsync(Of Object)(HttpMethod.Delete, path, Nothing, cancellationToken)
        End Function

#End Region

        ''' <summary>
        ''' Sends a request and returns the deserialized answer. <paramref name="body"/> is sent
        ''' as JSON, except a String which is sent as is (XML endpoints). When <typeparamref name="T"/>
        ''' is String the raw answer is returned. Empty answers (204) give Nothing.
        ''' </summary>
        ''' <param name="timeout">For requests that take long; Nothing uses the normal timeout.</param>
        ''' <param name="path">Path relative to the server, for example "api/auth/me". Escape names with <see cref="Uri.EscapeDataString"/>.</param>
        ''' <exception cref="SdsApiException">The server answered with an error, or could not be reached.</exception>
        ''' <exception cref="SdsUntrustedCertificateException">The server's TLS certificate is not trusted.</exception>
        ''' <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was cancelled.</exception>
        Public Async Function SendAsync(Of T)(method As HttpMethod, path As String, body As Object, Optional cancellationToken As CancellationToken = Nothing, Optional timeout As TimeSpan? = Nothing) As Task(Of T)
            Using request As New HttpRequestMessage(method, path.TrimStart("/"c))
                If body IsNot Nothing Then
                    request.Content = CreateContent(body)
                End If

                Using response As HttpResponseMessage = Await SendRawAsync(request, HttpCompletionOption.ResponseContentRead, If(timeout, m_requestTimeout), cancellationToken).ConfigureAwait(False)
                    Return Await ReadAnswerAsync(Of T)(response).ConfigureAwait(False)
                End Using
            End Using
        End Function

        ''' <summary>
        ''' Sends a file as the raw body (application/octet-stream), for <c>POST /api/uploads</c>.
        ''' There is no timeout: a WIM can take long to send. Progress is reported in percent.
        ''' </summary>
        Public Async Function UploadAsync(Of T)(path As String, content As IO.Stream, Optional progress As IProgress(Of Integer) = Nothing, Optional cancellationToken As CancellationToken = Nothing) As Task(Of T)
            Using request As New HttpRequestMessage(HttpMethod.Post, path.TrimStart("/"c))
                request.Content = New ProgressStreamContent(content, progress)
                request.Content.Headers.ContentType = New MediaTypeHeaderValue("application/octet-stream")

                Using response As HttpResponseMessage = Await SendRawAsync(request, HttpCompletionOption.ResponseContentRead, Threading.Timeout.InfiniteTimeSpan, cancellationToken).ConfigureAwait(False)
                    Return Await ReadAnswerAsync(Of T)(response).ConfigureAwait(False)
                End Using
            End Using
        End Function

        ''' <summary>
        ''' Saves the answer of a GET to <paramref name="destinationFile"/> (staged export files).
        ''' There is no timeout. Progress is reported in percent when the size is known.
        ''' </summary>
        Public Async Function DownloadAsync(path As String, destinationFile As String, Optional progress As IProgress(Of Integer) = Nothing, Optional cancellationToken As CancellationToken = Nothing) As Task
            Using request As New HttpRequestMessage(HttpMethod.Get, path.TrimStart("/"c))
                Using response As HttpResponseMessage = Await SendRawAsync(request, HttpCompletionOption.ResponseHeadersRead, Threading.Timeout.InfiniteTimeSpan, cancellationToken).ConfigureAwait(False)
                    If Not response.IsSuccessStatusCode Then
                        Dim text As String = If(response.Content Is Nothing, String.Empty, Await response.Content.ReadAsStringAsync().ConfigureAwait(False))
                        Throw CreateError(response, text)
                    End If

                    Dim total As Long? = response.Content.Headers.ContentLength
                    Using source As IO.Stream = Await response.Content.ReadAsStreamAsync().ConfigureAwait(False)
                        Using target As New IO.FileStream(destinationFile, IO.FileMode.Create, IO.FileAccess.Write, IO.FileShare.None, 81920, useAsync:=True)
                            Await ProgressStreamContent.CopyAsync(source, target, If(total, 0L), progress, cancellationToken).ConfigureAwait(False)
                        End Using
                    End Using
                End Using
            End Using
        End Function

        ''' <summary>Sends a request with its own timeout and translates network failures.</summary>
        Private Async Function SendRawAsync(request As HttpRequestMessage, completion As HttpCompletionOption, timeout As TimeSpan, cancellationToken As CancellationToken) As Task(Of HttpResponseMessage)
            m_rejectedCertificate = Nothing
            Using timeoutSource As New CancellationTokenSource(timeout)
                Using linked As CancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeoutSource.Token)
                    Try
                        Return Await m_http.SendAsync(request, completion, linked.Token).ConfigureAwait(False)
                    Catch ex As OperationCanceledException When Not cancellationToken.IsCancellationRequested
                        Throw New SdsApiException(0, Nothing, Loc.Format("ServerDidNotAnswerTime.Message", Endpoint.Host), ex)
                    Catch ex As HttpRequestException
                        Throw TranslateConnectionFailure(ex)
                    End Try
                End Using
            End Using
        End Function

        Private Shared Async Function ReadAnswerAsync(Of T)(response As HttpResponseMessage) As Task(Of T)
            Dim text As String = If(response.Content Is Nothing, String.Empty, Await response.Content.ReadAsStringAsync().ConfigureAwait(False))

            If Not response.IsSuccessStatusCode Then
                Throw CreateError(response, text)
            End If

            If String.IsNullOrWhiteSpace(text) Then Return Nothing
            If GetType(T) Is GetType(String) Then Return CType(CObj(text), T)
            Return JsonConvert.DeserializeObject(Of T)(text, JsonSettings)
        End Function

        ''' <summary>Indented JSON with the API's conventions (details views).</summary>
        Public Shared Function ToJson(value As Object) As String
            Return JsonConvert.SerializeObject(value, Formatting.Indented, JsonSettings)
        End Function

        ''' <summary>Parses JSON with the API's conventions (job results).</summary>
        Public Shared Function FromJson(Of T)(json As String) As T
            Return JsonConvert.DeserializeObject(Of T)(json, JsonSettings)
        End Function

        Private Shared Function CreateContent(body As Object) As HttpContent
            Dim raw As String = TryCast(body, String)
            If raw IsNot Nothing Then
                Return New StringContent(raw, Encoding.UTF8, If(raw.TrimStart().StartsWith("<"), "application/xml", "text/plain"))
            End If
            Return New StringContent(JsonConvert.SerializeObject(body, JsonSettings), Encoding.UTF8, "application/json")
        End Function

        Private Shared Function CreateError(response As HttpResponseMessage, text As String) As SdsApiException
            Dim problem As Models.ProblemDetails = Nothing
            If Not String.IsNullOrWhiteSpace(text) Then
                Try
                    problem = JsonConvert.DeserializeObject(Of Models.ProblemDetails)(text, JsonSettings)
                Catch ex As JsonException
                    ' Not problem details (for example an HTML error page from a proxy).
                End Try
            End If

            Dim message As String
            If problem IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(problem.Detail) Then
                message = problem.Detail
            ElseIf problem IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(problem.Title) Then
                message = problem.Title
            Else
                Select Case response.StatusCode
                    Case HttpStatusCode.Unauthorized
                        message = Loc("ServerDidNotAcceptYour.Message")
                    Case HttpStatusCode.Forbidden
                        message = Loc("YourAccountNotAllowedDo.Message")
                    Case HttpStatusCode.NotFound
                        message = Loc("ServerDoesNotKnowAddress.Message")
                    Case CType(429, HttpStatusCode)
                        message = Loc("TooManyAttemptsWaitFew.Message")
                    Case Else
                        message = Loc.Format("ServerAnswered.Message", CInt(response.StatusCode), response.ReasonPhrase)
                End Select
            End If

            Return New SdsApiException(response.StatusCode, problem, message)
        End Function

        Private Function TranslateConnectionFailure(ex As HttpRequestException) As SdsApiException
            Dim rejected As X509Certificate2 = m_rejectedCertificate
            If rejected IsNot Nothing Then
                Return New SdsUntrustedCertificateException(rejected, m_rejectedErrors, ex)
            End If

            ' The useful message is usually on the innermost exception (WebException, SocketException).
            Dim root As Exception = ex
            While root.InnerException IsNot Nothing
                root = root.InnerException
            End While

            Return New SdsApiException(0, Nothing, Loc.Format("CouldNotConnect.Label", Endpoint, root.Message), ex)
        End Function

        Private Function ValidateServerCertificate(request As HttpRequestMessage, certificate As X509Certificate2, chain As X509Chain, errors As SslPolicyErrors) As Boolean
            If errors = SslPolicyErrors.None Then Return True
            If certificate IsNot Nothing AndAlso m_trustStore.IsTrusted(certificate) Then Return True

            If certificate IsNot Nothing Then
                m_rejectedCertificate = New X509Certificate2(certificate)
                m_rejectedErrors = errors
            End If
            Return False
        End Function

        Public Sub Dispose() Implements IDisposable.Dispose
            m_http.Dispose()
        End Sub

    End Class

    ''' <summary>Request content that copies a stream in chunks and reports the progress in percent.</summary>
    Friend NotInheritable Class ProgressStreamContent
        Inherits HttpContent

        Private ReadOnly m_source As IO.Stream
        Private ReadOnly m_progress As IProgress(Of Integer)

        Public Sub New(source As IO.Stream, progress As IProgress(Of Integer))
            m_source = source
            m_progress = progress
        End Sub

        Protected Overrides Function SerializeToStreamAsync(stream As IO.Stream, context As TransportContext) As Task
            Return CopyAsync(m_source, stream, If(m_source.CanSeek, m_source.Length, 0L), m_progress, CancellationToken.None)
        End Function

        Protected Overrides Function TryComputeLength(ByRef length As Long) As Boolean
            If m_source.CanSeek Then
                length = m_source.Length - m_source.Position
                Return True
            End If
            length = 0
            Return False
        End Function

        ''' <summary>Copies <paramref name="source"/> to <paramref name="target"/>, reporting percent of <paramref name="total"/> (0: unknown).</summary>
        Friend Shared Async Function CopyAsync(source As IO.Stream, target As IO.Stream, total As Long, progress As IProgress(Of Integer), cancellationToken As CancellationToken) As Task
            Dim buffer(81919) As Byte
            Dim done As Long = 0
            Dim lastPercent As Integer = -1
            Do
                Dim read As Integer = Await source.ReadAsync(buffer, 0, buffer.Length, cancellationToken).ConfigureAwait(False)
                If read = 0 Then Exit Do
                Await target.WriteAsync(buffer, 0, read, cancellationToken).ConfigureAwait(False)
                done += read
                If progress IsNot Nothing AndAlso total > 0 Then
                    Dim percent As Integer = CInt(done * 100 \ total)
                    If percent <> lastPercent Then
                        lastPercent = percent
                        progress.Report(percent)
                    End If
                End If
            Loop
        End Function

    End Class

End Namespace
