Imports System.Security.Cryptography.X509Certificates

Namespace Api

    ''' <summary>
    ''' Server certificates the user chose to trust although Windows does not (for example the
    ''' self-signed "SDS Server HTTPS" certificate). Entries are SHA-1 thumbprints, so only that
    ''' exact certificate is accepted; a different certificate on the same host is refused again.
    ''' Thread safe: the TLS validation callback reads it from a worker thread.
    ''' </summary>
    Public NotInheritable Class CertificateTrustStore

        Private ReadOnly m_lock As New Object()
        Private ReadOnly m_thumbprints As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

        Public Sub New(Optional thumbprints As IEnumerable(Of String) = Nothing)
            If thumbprints IsNot Nothing Then
                For Each t As String In thumbprints
                    If Not String.IsNullOrWhiteSpace(t) Then m_thumbprints.Add(t.Trim())
                Next
            End If
        End Sub

        Public Function IsTrusted(certificate As X509Certificate) As Boolean
            If certificate Is Nothing Then Return False
            Dim thumbprint As String = New X509Certificate2(certificate).Thumbprint
            SyncLock m_lock
                Return m_thumbprints.Contains(thumbprint)
            End SyncLock
        End Function

        Public Sub Trust(certificate As X509Certificate2)
            If certificate Is Nothing Then Throw New ArgumentNullException("certificate")
            SyncLock m_lock
                m_thumbprints.Add(certificate.Thumbprint)
            End SyncLock
        End Sub

        Public Function ToList() As List(Of String)
            SyncLock m_lock
                Return m_thumbprints.ToList()
            End SyncLock
        End Function

    End Class

End Namespace
