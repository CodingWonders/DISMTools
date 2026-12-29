Imports System.Net
Imports System.Threading
Imports SdsManager.Api
Imports SdsManager.Api.Models

Namespace Services

    ''' <summary>
    ''' Signs in to and out of an SDS server, following docs/authentication.md:
    ''' <list type="bullet">
    ''' <item>Windows sign-in: GET /api/auth/me with the current Windows account (Negotiate).</item>
    ''' <item>Windows sign-in as another account: the same, with credentials from the Windows Security dialog.</item>
    ''' <item>Password sign-in: POST /api/auth/login with a Windows user name and password, which
    ''' starts a cookie session (needs HTTPS unless the server is this machine).</item>
    ''' </list>
    ''' Like the Web Console, it refuses accounts that are not at least Readers. All HTTP goes
    ''' through <see cref="SdsRestClient"/>.
    ''' </summary>
    Public NotInheritable Class AuthService

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("AuthService")

        Private Const MePath As String = "api/auth/me"
        Private Const LoginPath As String = "api/auth/login"
        Private Const LogoutPath As String = "api/auth/logout"

        Private ReadOnly m_trustStore As CertificateTrustStore

        Public ReadOnly Property TrustStore As CertificateTrustStore
            Get
                Return m_trustStore
            End Get
        End Property

        Public Sub New(trustStore As CertificateTrustStore)
            m_trustStore = If(trustStore, New CertificateTrustStore())
        End Sub

        ''' <summary>Signs in as the Windows account running this program.</summary>
        Public Async Function SignInWithWindowsAsync(endpoint As SdsServerEndpoint, Optional cancellationToken As CancellationToken = Nothing) As Task(Of SdsSession)
            Dim client As New SdsRestClient(endpoint, SdsAuthMode.Windows, TrustStore)
            Try
                Dim account As AuthInfo = Await client.GetAsync(Of AuthInfo)(MePath, cancellationToken).ConfigureAwait(False)
                EnsureAuthorized(account)
                Return New SdsSession(client, account)
            Catch
                client.Dispose()
                Throw
            End Try
        End Function

        ''' <summary>
        ''' Signs in with Negotiate as another Windows account (credentials from the Windows
        ''' Security dialog, see <see cref="WindowsCredentialPrompt"/>): GET /api/auth/me like
        ''' Windows sign-in, without a cookie session.
        ''' </summary>
        Public Async Function SignInAsWindowsUserAsync(endpoint As SdsServerEndpoint, credential As NetworkCredential, Optional cancellationToken As CancellationToken = Nothing) As Task(Of SdsSession)
            If credential Is Nothing Then Throw New ArgumentNullException("credential")

            Dim client As New SdsRestClient(endpoint, SdsAuthMode.Windows, TrustStore, Nothing, credential)
            Try
                Dim account As AuthInfo = Await client.GetAsync(Of AuthInfo)(MePath, cancellationToken).ConfigureAwait(False)
                EnsureAuthorized(account)
                Return New SdsSession(client, account)
            Catch
                client.Dispose()
                Throw
            End Try
        End Function

        ''' <summary>
        ''' Signs in with a Windows user name (DOMAIN\user, user@domain or a local account of the
        ''' server) and password. The password is only sent in this request and is not kept.
        ''' </summary>
        Public Async Function SignInWithPasswordAsync(endpoint As SdsServerEndpoint, userName As String, password As String, Optional cancellationToken As CancellationToken = Nothing) As Task(Of SdsSession)
            If String.IsNullOrWhiteSpace(userName) Then Throw New ArgumentException(Loc("EnterUserName.Message"), "userName")
            If String.IsNullOrEmpty(password) Then Throw New ArgumentException(Loc("EnterPassword.Message"), "password")

            Dim client As New SdsRestClient(endpoint, SdsAuthMode.Password, TrustStore)
            Try
                Dim body As New LoginRequest With {.UserName = userName.Trim(), .Password = password}
                Dim account As AuthInfo = Await client.PostAsync(Of AuthInfo)(LoginPath, body, cancellationToken).ConfigureAwait(False)
                EnsureAuthorized(account)
                Return New SdsSession(client, account)
            Catch
                client.Dispose()
                Throw
            End Try
        End Function

        ''' <summary>
        ''' Ends the session: for a password session the server deletes the cookie session; a
        ''' Windows session has nothing to end on the server. The session is disposed either way,
        ''' and a server that cannot be reached does not stop the sign-out.
        ''' </summary>
        Public Async Function SignOutAsync(session As SdsSession, Optional cancellationToken As CancellationToken = Nothing) As Task
            If session Is Nothing Then Return
            Try
                If session.AuthMode = SdsAuthMode.Password Then
                    Await session.Client.PostAsync(LogoutPath, Nothing, cancellationToken).ConfigureAwait(False)
                End If
            Catch ex As SdsApiException
                ' Best effort: the cookie session also expires on its own (Sds:SessionMinutes).
                Trace.TraceWarning("SDS sign-out failed: {0}", ex.Message)
            Finally
                session.Dispose()
            End Try
        End Function

        Private Shared Sub EnsureAuthorized(account As AuthInfo)
            If account Is Nothing OrElse Not account.SignedIn Then
                Throw New SdsApiException(HttpStatusCode.Unauthorized, Nothing, Loc("ServerDidNotSignYou.Message"))
            End If
            If Not account.IsReader Then
                Throw New SdsApiException(HttpStatusCode.Forbidden, Nothing,
                    Loc.Format("NotAuthorizedManageSDSMust.Message", account.Name))
            End If
        End Sub

    End Class

End Namespace
