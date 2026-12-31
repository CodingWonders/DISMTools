Imports SdsManager.Api
Imports SdsManager.Api.Models

Namespace Services

    ''' <summary>
    ''' A signed in connection to an SDS server: the REST client that carries the credentials
    ''' (or session cookie) and the account it is signed in as. Every management module uses
    ''' Client to call the API.
    ''' </summary>
    Public NotInheritable Class SdsSession
        Implements IDisposable

        Private ReadOnly m_client As SdsRestClient

        Public ReadOnly Property Client As SdsRestClient
            Get
                Return m_client
            End Get
        End Property

        Private ReadOnly m_account As AuthInfo

        Public ReadOnly Property Account As AuthInfo
            Get
                Return m_account
            End Get
        End Property

        Friend Sub New(client As SdsRestClient, account As AuthInfo)
            m_client = client
            m_account = account
        End Sub

        Public ReadOnly Property Endpoint As SdsServerEndpoint
            Get
                Return Client.Endpoint
            End Get
        End Property

        Public ReadOnly Property IsAdmin As Boolean
            Get
                Return Account.IsAdmin
            End Get
        End Property

        ''' <summary>"Admin" or "Reader".</summary>
        Public ReadOnly Property Role As String
            Get
                Return Account.Role
            End Get
        End Property

        Public ReadOnly Property AuthMode As SdsAuthMode
            Get
                Return Client.AuthMode
            End Get
        End Property

        Public Sub Dispose() Implements IDisposable.Dispose
            Client.Dispose()
        End Sub

    End Class

End Namespace
