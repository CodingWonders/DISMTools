Imports System.Net
Imports System.Net.Http
Imports System.Net.NetworkInformation
Imports System.Threading
Imports SdsManager.Api
Imports SdsManager.Api.Models

Namespace Services

    ''' <summary>
    ''' Watches the server of a session: says what changed there, and whether it can still be reached. It keeps one request
    ''' open that the server answers when something changes (GET /api/changes), so nothing is read while nothing
    ''' changes. Servers without it are asked from time to time instead. The events are raised on the thread that
    ''' created the watcher.
    ''' </summary>
    Public NotInheritable Class ServerWatcher
        Implements IDisposable

        ''' <summary>How long the server keeps a request waiting. Also how often a connection that is quiet is checked.</summary>
        Private Const WaitSeconds As Integer = 15
        ''' <summary>How much later than that the answer may come.</summary>
        Private Const GraceSeconds As Integer = 8

        ''' <summary>Seconds between the attempts while the server cannot be reached.</summary>
        Private Shared ReadOnly RetrySeconds As Integer() = {2, 3, 5, 10, 15}

        Private ReadOnly m_client As SdsRestClient
        Private ReadOnly m_context As SynchronizationContext = SynchronizationContext.Current
        Private ReadOnly m_stop As New CancellationTokenSource()
        ''' <summary>Ends the wait that is under way.</summary>
        Private m_wake As CancellationTokenSource
        Private m_token As String
        Private m_hasChanges As Boolean = True
        Private m_checkNow As Boolean
        Private m_lost As Boolean
        Private m_pollSeconds As Integer = WaitSeconds
        Private m_alwaysPoll As Boolean

        ''' <summary>Data changed on the server: the topics of GET /api/changes, or Nothing when it can be anything.</summary>
        Public Event Changed(topics As ICollection(Of String))

        ''' <summary>It is time to read the open page again, because the server cannot tell whether it changed.</summary>
        Public Event Polled()

        ''' <summary>The server cannot be reached. Raised again after each attempt that fails.</summary>
        Public Event ConnectionLost()

        Public Event ConnectionRestored()

        ''' <summary>The server no longer accepts the session. Nothing is watched after this.</summary>
        Public Event SessionEnded()

        Public Sub New(client As SdsRestClient)
            m_client = client
            AddHandler NetworkChange.NetworkAddressChanged, AddressOf NetworkAddressChanged
        End Sub

        ''' <summary>True between ConnectionLost and ConnectionRestored.</summary>
        Public ReadOnly Property IsLost As Boolean
            Get
                Return m_lost
            End Get
        End Property

        ''' <summary>How often Polled is raised.</summary>
        ''' <param name="always">Also with a server that tells what changed: the page shows more than the server tells about.</param>
        Public Sub SetPolling(seconds As Integer, always As Boolean)
            Dim sooner As Boolean = If(m_hasChanges, always AndAlso Not m_alwaysPoll, seconds < m_pollSeconds)
            m_pollSeconds = seconds
            m_alwaysPoll = always
            If sooner AndAlso Not m_lost Then Wake()
        End Sub

        ''' <summary>Checks the connection right away: a request has just failed, or the user asks for it.</summary>
        Public Sub CheckNow()
            m_checkNow = True
            Wake()
        End Sub

        Private Sub Wake()
            If m_wake IsNot Nothing Then m_wake.Cancel()
        End Sub

        ''' <summary>Another network, or none: a cable was pulled, or the Wi-Fi changed.</summary>
        Private Sub NetworkAddressChanged(sender As Object, e As EventArgs)
            m_context.Post(Sub(state As Object) If Not m_stop.IsCancellationRequested Then CheckNow(), Nothing)
        End Sub

        Public Async Sub Start()
            Dim failures As Integer = 0
            Do Until m_stop.IsCancellationRequested
                Dim quick As Boolean = m_checkNow OrElse failures > 0
                m_checkNow = False
                If Not m_hasChanges AndAlso Not quick Then
                    If Not Await WaitAsync(m_pollSeconds) Then Continue Do
                End If

                Dim answer As ChangeSet = Nothing
                Dim failure As SdsApiException = Nothing
                Dim woken As Boolean
                Using wake As CancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(m_stop.Token)
                    m_wake = wake
                    Try
                        If m_hasChanges Then
                            Dim seconds As Integer = If(quick, 0, If(m_alwaysPoll, m_pollSeconds, WaitSeconds))
                            answer = Await m_client.SendAsync(Of ChangeSet)(HttpMethod.Get, "api/changes" & SdsApi.Query("since", m_token, "wait", seconds), Nothing, wake.Token, TimeSpan.FromSeconds(seconds + GraceSeconds))
                        Else
                            Await m_client.GetAsync(Of AuthInfo)("api/auth/me", wake.Token)
                        End If
                    Catch ex As OperationCanceledException
                        ' Woken
                    Catch ex As SdsApiException
                        failure = ex
                    Catch ex As Exception
                        failure = New SdsApiException(0, Nothing, ex.Message, ex)
                    End Try
                    m_wake = Nothing
                    woken = wake.IsCancellationRequested
                End Using
                If m_stop.IsCancellationRequested Then Exit Do
                If woken Then Continue Do

                If failure IsNot Nothing Then
                    If failure.StatusCode = HttpStatusCode.NotFound AndAlso m_hasChanges Then
                        ' An older server
                        m_hasChanges = False
                        Continue Do
                    End If
                    failures += 1
                    ' One failure can be chance: the second one, a moment later, is not.
                    If failures >= 2 Then
                        If failure.StatusCode = HttpStatusCode.Unauthorized OrElse failure.StatusCode = HttpStatusCode.Forbidden Then
                            RaiseEvent SessionEnded()
                            Exit Do
                        End If
                        m_lost = True
                        RaiseEvent ConnectionLost()
                    End If
                    Await WaitAsync(If(failures < 2, 1, RetrySeconds(Math.Min(failures - 2, RetrySeconds.Length - 1))))
                    Continue Do
                End If

                failures = 0
                If m_lost Then
                    m_lost = False
                    ' The server may have been updated meanwhile.
                    m_hasChanges = True
                    RaiseEvent ConnectionRestored()
                End If
                If answer Is Nothing Then
                    If Not quick Then RaiseEvent Polled()
                    Continue Do
                End If
                Dim first As Boolean = m_token Is Nothing
                m_token = answer.Token
                If first Then Continue Do
                If answer.All Then
                    RaiseEvent Changed(Nothing)
                ElseIf answer.Changed IsNot Nothing AndAlso answer.Changed.Count > 0 Then
                    RaiseEvent Changed(answer.Changed)
                ElseIf m_alwaysPoll AndAlso Not quick Then
                    RaiseEvent Polled()
                End If
            Loop
        End Sub

        ''' <summary>Returns False when something ended the wait early.</summary>
        Private Async Function WaitAsync(seconds As Integer) As Task(Of Boolean)
            Using wake As CancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(m_stop.Token)
                m_wake = wake
                Try
                    Await Task.Delay(TimeSpan.FromSeconds(seconds), wake.Token)
                    Return True
                Catch ex As OperationCanceledException
                    Return False
                Finally
                    m_wake = Nothing
                End Try
            End Using
        End Function

        Public Sub Dispose() Implements IDisposable.Dispose
            RemoveHandler NetworkChange.NetworkAddressChanged, AddressOf NetworkAddressChanged
            m_stop.Cancel()
        End Sub

    End Class

End Namespace
