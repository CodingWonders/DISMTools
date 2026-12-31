Namespace Api

    ''' <summary>
    ''' Address of an SDS server: host, scheme and port. Builds the base URI every REST call is
    ''' relative to (<c>http(s)://host:port/</c>).
    ''' </summary>
    Public NotInheritable Class SdsServerEndpoint

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("SdsServerEndpoint")

        ''' <summary>Default HTTP port of the SDS API.</summary>
        Public Const DefaultHttpPort As Integer = 8350

        ''' <summary>Default HTTPS port of the SDS API (Sds:HttpsPort).</summary>
        Public Const DefaultHttpsPort As Integer = 8352

        Private ReadOnly m_host As String

        Public ReadOnly Property Host As String
            Get
                Return m_host
            End Get
        End Property

        Private ReadOnly m_useHttps As Boolean

        Public ReadOnly Property UseHttps As Boolean
            Get
                Return m_useHttps
            End Get
        End Property

        Private ReadOnly m_port As Integer

        Public ReadOnly Property Port As Integer
            Get
                Return m_port
            End Get
        End Property

        Public Sub New(host As String, useHttps As Boolean, Optional port As Integer = 0)
            If String.IsNullOrWhiteSpace(host) Then
                Throw New ArgumentException(Loc("EnterAddressSDSServer.Message"), "host")
            End If

            host = host.Trim()

            ' Accept a pasted URL such as "https://sds01:8352/" and keep only the host part.
            Dim parsed As Uri = Nothing
            If host.Contains("://") AndAlso Uri.TryCreate(host, UriKind.Absolute, parsed) Then
                host = parsed.Host
            End If

            If Uri.CheckHostName(host) = UriHostNameType.Unknown Then
                Throw New ArgumentException(Loc.Format("NotValidServerNameAddress.Message", host), "host")
            End If

            m_host = host
            m_useHttps = useHttps
            m_port = If(port > 0, port, If(useHttps, DefaultHttpsPort, DefaultHttpPort))
        End Sub

        ''' <summary>Base URI of the server, ending with a slash.</summary>
        Public ReadOnly Property BaseUri As Uri
            Get
                Dim builder As New UriBuilder(If(UseHttps, Uri.UriSchemeHttps, Uri.UriSchemeHttp), Host, Port, "/")
                Return builder.Uri
            End Get
        End Property

        Public Overrides Function ToString() As String
            Return BaseUri.ToString()
        End Function

    End Class

End Namespace
