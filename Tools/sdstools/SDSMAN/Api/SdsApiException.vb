Imports System.Net
Imports System.Net.Security
Imports System.Security.Cryptography.X509Certificates

Namespace Api

    ''' <summary>
    ''' An SDS API call that did not succeed. Carries the HTTP status and the RFC 7807 problem
    ''' details the server returned (title and detail are meant to be shown to the administrator).
    ''' A status of 0 means the server could not be reached at all.
    ''' </summary>
    Public Class SdsApiException
        Inherits Exception

        Private ReadOnly m_statusCode As HttpStatusCode

        Public ReadOnly Property StatusCode As HttpStatusCode
            Get
                Return m_statusCode
            End Get
        End Property

        Private ReadOnly m_problem As Models.ProblemDetails

        Public ReadOnly Property Problem As Models.ProblemDetails
            Get
                Return m_problem
            End Get
        End Property

        Public Sub New(statusCode As HttpStatusCode, problem As Models.ProblemDetails, message As String, Optional inner As Exception = Nothing)
            MyBase.New(message, inner)
            m_statusCode = statusCode
            m_problem = problem
        End Sub

        ''' <summary>True when the request never got an HTTP answer (DNS, refused, TLS, timeout).</summary>
        Public ReadOnly Property IsConnectionFailure As Boolean
            Get
                Return StatusCode = 0
            End Get
        End Property

    End Class

    ''' <summary>
    ''' The server presented a TLS certificate that Windows does not trust (typically the
    ''' self-signed "SDS Server HTTPS" certificate). The caller may show it to the user and, when
    ''' accepted, trust it through <see cref="CertificateTrustStore.Trust"/> and retry.
    ''' </summary>
    Public NotInheritable Class SdsUntrustedCertificateException
        Inherits SdsApiException

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("SdsUntrustedCertificateException")

        Private ReadOnly m_certificate As X509Certificate2

        Public ReadOnly Property Certificate As X509Certificate2
            Get
                Return m_certificate
            End Get
        End Property

        Private ReadOnly m_policyErrors As SslPolicyErrors

        Public ReadOnly Property PolicyErrors As SslPolicyErrors
            Get
                Return m_policyErrors
            End Get
        End Property

        Public Sub New(certificate As X509Certificate2, errors As SslPolicyErrors, inner As Exception)
            MyBase.New(0, Nothing, Loc("ServersCertificateNotTrustedComputer.Message"), inner)
            m_certificate = certificate
            m_policyErrors = errors
        End Sub

    End Class

End Namespace
