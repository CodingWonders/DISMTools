Imports System.Net
Imports System.Net.NetworkInformation
Imports System.Net.Sockets
Imports System.Security.Cryptography
Imports System.Security.Cryptography.X509Certificates

Namespace Services

    ''' <summary>A certificate of the stores that the SDS server can use for HTTPS.</summary>
    Public NotInheritable Class CertificateChoice
        Public Property Thumbprint As String
        Public Property Location As StoreLocation
        Public Property IssuedTo As String
        Public Property IssuedBy As String
        Public Property FriendlyName As String
        Public Property NotAfter As DateTime
        ''' <summary>Made by this wizard or by New-SdsCertificate.ps1.</summary>
        Public Property IsSdsSelfSigned As Boolean
        ''' <summary>DNS names and IP addresses of the subject alternative name extension.</summary>
        Public Property AlternativeNames As String
    End Class

    ''' <summary>
    ''' The HTTPS certificate of the SDS server and Web Console, done in SDS Manager itself: what
    ''' New-SdsCertificate.ps1 does (self-signed certificate, removal of the previous one, public
    ''' .cer export), plus the list of store certificates the server would accept. The rules match
    ''' Sds.Core.Networking.SdsCertificate, which loads the certificate at server start.
    ''' </summary>
    Public NotInheritable Class SdsCertificates

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("SdsCertificates")

        ''' <summary>Subject and friendly name the server falls back to, and that the script used.</summary>
        Public Const SelfSignedSubject As String = "CN=SDS Server HTTPS"
        Public Const SelfSignedFriendlyName As String = "SDS Server HTTPS"
        Public Const SelfSignedValidityYears As Integer = 2
        Private Const ServerAuthenticationOid As String = "1.3.6.1.5.5.7.3.1"

        Private Sub New()
        End Sub

#Region "Store certificates"

        ''' <summary>
        ''' The certificates of LocalMachine\My the server would load: valid now, meant for servers,
        ''' with a private key this process can open. The SDS service runs as LocalSystem, so only
        ''' the computer store counts. The caller disposes them.
        ''' </summary>
        Public Shared Function GetCandidates() As X509Certificate2Collection
            Dim result As New X509Certificate2Collection()
            Using store As New X509Store(StoreName.My, StoreLocation.LocalMachine)
                Try
                    store.Open(OpenFlags.ReadOnly Or OpenFlags.OpenExistingOnly)
                Catch ex As CryptographicException
                    Return result
                End Try
                For Each certificate As X509Certificate2 In store.Certificates
                    If IsUsable(certificate) Then
                        result.Add(certificate)
                    Else
                        certificate.Dispose()
                    End If
                Next
            End Using
            Return result
        End Function

        ''' <summary>What the wizard shows and keeps of a chosen certificate.</summary>
        Public Shared Function Describe(certificate As X509Certificate2, location As StoreLocation) As CertificateChoice
            Return New CertificateChoice With {
                .Thumbprint = certificate.Thumbprint,
                .Location = location,
                .IssuedTo = certificate.GetNameInfo(X509NameType.SimpleName, False),
                .IssuedBy = certificate.GetNameInfo(X509NameType.SimpleName, True),
                .FriendlyName = certificate.FriendlyName,
                .NotAfter = certificate.NotAfter,
                .IsSdsSelfSigned = IsSdsSelfSigned(certificate),
                .AlternativeNames = DescribeAlternativeNames(certificate)}
        End Function

        ''' <summary>The certificate with that thumbprint in the store, or Nothing. The caller disposes it.</summary>
        Public Shared Function Open(thumbprint As String, location As StoreLocation) As X509Certificate2
            Using store As New X509Store(StoreName.My, location)
                store.Open(OpenFlags.ReadOnly Or OpenFlags.OpenExistingOnly)
                Dim matches As X509Certificate2Collection = store.Certificates.Find(X509FindType.FindByThumbprint, NormalizeThumbprint(thumbprint), False)
                Return If(matches.Count > 0, matches(0), Nothing)
            End Using
        End Function

        ''' <summary>Hex digits only, upper case, as the server stores and compares thumbprints.</summary>
        Public Shared Function NormalizeThumbprint(thumbprint As String) As String
            If String.IsNullOrWhiteSpace(thumbprint) Then Return Nothing
            Dim hex As String = New String(thumbprint.Where(Function(ch As Char) Uri.IsHexDigit(ch)).ToArray()).ToUpperInvariant()
            Return If(hex.Length = 0, Nothing, hex)
        End Function

        ''' <summary>Same test as the server: valid now, for servers, private key that opens.</summary>
        Public Shared Function IsUsable(certificate As X509Certificate2) As Boolean
            Dim now As DateTime = DateTime.Now
            Return certificate.HasPrivateKey AndAlso certificate.NotBefore <= now AndAlso now <= certificate.NotAfter AndAlso
                   IsForServers(certificate) AndAlso CanUsePrivateKey(certificate)
        End Function

        ''' <summary>No EKU extension means any use; otherwise Server Authentication must be listed.</summary>
        Private Shared Function IsForServers(certificate As X509Certificate2) As Boolean
            Dim eku As X509EnhancedKeyUsageExtension = certificate.Extensions.OfType(Of X509EnhancedKeyUsageExtension)().FirstOrDefault()
            Return eku Is Nothing OrElse eku.EnhancedKeyUsages.Cast(Of Oid)().Any(Function(o As Oid) o.Value = ServerAuthenticationOid)
        End Function

        Private Shared Function CanUsePrivateKey(certificate As X509Certificate2) As Boolean
            Try
                Using rsa As RSA = certificate.GetRSAPrivateKey()
                    If rsa IsNot Nothing Then Return True
                End Using
                Using ecdsa As ECDsa = certificate.GetECDsaPrivateKey()
                    Return ecdsa IsNot Nothing
                End Using
            Catch ex As CryptographicException
                Return False
            End Try
        End Function

        Private Shared Function IsSdsSelfSigned(certificate As X509Certificate2) As Boolean
            Return String.Equals(certificate.Subject, SelfSignedSubject, StringComparison.OrdinalIgnoreCase) AndAlso
                   String.Equals(certificate.FriendlyName, SelfSignedFriendlyName, StringComparison.Ordinal)
        End Function

        ''' <summary>The SAN extension as text ("DNS Name=sds01, IP Address=10.0.0.5"), or "" without one.</summary>
        Private Shared Function DescribeAlternativeNames(certificate As X509Certificate2) As String
            For Each extension As X509Extension In certificate.Extensions
                If extension.Oid IsNot Nothing AndAlso extension.Oid.Value = "2.5.29.17" Then
                    Return New AsnEncodedData(extension.Oid, extension.RawData).Format(False)
                End If
            Next
            Return ""
        End Function

#End Region

#Region "Self-signed certificate"

        ''' <summary>
        ''' Names a self-signed certificate covers, as New-SdsCertificate.ps1 chose them: the
        ''' computer name, its FQDN when it has a DNS suffix, localhost; every IPv4 address in use
        ''' (not 169.254.x.x), 127.0.0.1 and ::1.
        ''' </summary>
        Public Shared Sub GetDefaultNames(dnsNames As List(Of String), addresses As List(Of String))
            dnsNames.Add(Environment.MachineName)
            Dim suffix As String = IPGlobalProperties.GetIPGlobalProperties().DomainName
            If Not String.IsNullOrEmpty(suffix) Then dnsNames.Add((Environment.MachineName & "." & suffix).ToLowerInvariant())
            dnsNames.Add("localhost")

            For Each adapter As NetworkInterface In NetworkInterface.GetAllNetworkInterfaces()
                If adapter.OperationalStatus <> OperationalStatus.Up Then Continue For
                For Each unicast As UnicastIPAddressInformation In adapter.GetIPProperties().UnicastAddresses
                    If unicast.Address.AddressFamily <> AddressFamily.InterNetwork Then Continue For
                    Dim text As String = unicast.Address.ToString()
                    If text.StartsWith("169.254.", StringComparison.Ordinal) OrElse text = "127.0.0.1" Then Continue For
                    If Not addresses.Contains(text) Then addresses.Add(text)
                Next
            Next
            addresses.Add("127.0.0.1")
            addresses.Add("::1")
        End Sub

        ''' <summary>
        ''' Creates the self-signed HTTPS certificate in &lt;location&gt;\My: subject
        ''' CN=SDS Server HTTPS, RSA 2048 in a persisted, non-exportable key of the Microsoft
        ''' Software Key Storage Provider, SHA-256, Digital Signature and Key Encipherment, Server
        ''' Authentication, the given names, valid for two years. Returns the certificate as stored;
        ''' the caller disposes it.
        ''' </summary>
        Public Shared Function CreateSelfSigned(location As StoreLocation, dnsNames As IEnumerable(Of String), addresses As IEnumerable(Of String)) As X509Certificate2
            Dim keyParameters As New CngKeyCreationParameters With {
                .Provider = CngProvider.MicrosoftSoftwareKeyStorageProvider,
                .ExportPolicy = CngExportPolicies.None,
                .KeyUsage = CngKeyUsages.Decryption Or CngKeyUsages.Signing,
                .KeyCreationOptions = If(location = StoreLocation.LocalMachine, CngKeyCreationOptions.MachineKey, CngKeyCreationOptions.None)}
            keyParameters.Parameters.Add(New CngProperty("Length", BitConverter.GetBytes(2048), CngPropertyOptions.None))

            ' A named key is persisted; the certificate in the store points to it.
            Dim key As CngKey = CngKey.Create(CngAlgorithm.Rsa, "SDS-HTTPS-" & Guid.NewGuid().ToString("N"), keyParameters)
            Dim stored As Boolean = False
            Try
                Using rsa As New RSACng(key)
                    Dim request As New CertificateRequest(SelfSignedSubject, rsa, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1)
                    request.CertificateExtensions.Add(New X509KeyUsageExtension(X509KeyUsageFlags.DigitalSignature Or X509KeyUsageFlags.KeyEncipherment, True))
                    request.CertificateExtensions.Add(New X509EnhancedKeyUsageExtension(New OidCollection From {New Oid(ServerAuthenticationOid)}, False))
                    Dim names As New SubjectAlternativeNameBuilder()
                    For Each name As String In dnsNames.Distinct(StringComparer.OrdinalIgnoreCase)
                        names.AddDnsName(name)
                    Next
                    For Each address As String In addresses.Distinct()
                        names.AddIpAddress(IPAddress.Parse(address))
                    Next
                    request.CertificateExtensions.Add(names.Build())

                    Dim now As DateTimeOffset = DateTimeOffset.Now
                    Using created As X509Certificate2 = request.CreateSelfSigned(now, now.AddYears(SelfSignedValidityYears))
                        created.FriendlyName = SelfSignedFriendlyName
                        Using store As New X509Store(StoreName.My, location)
                            store.Open(OpenFlags.ReadWrite)
                            store.Add(created)
                        End Using
                        stored = True

                        ' Read it back: the server only takes it if the stored copy opens its key.
                        Dim result As X509Certificate2 = Open(created.Thumbprint, location)
                        If result Is Nothing OrElse Not IsUsable(result) Then
                            If result IsNot Nothing Then result.Dispose()
                            RemoveFromStore(created.Thumbprint, location)
                            stored = False
                            Throw New CryptographicException(Loc("CertificateWasCreatedButPrivate.Message"))
                        End If
                        Return result
                    End Using
                End Using
            Finally
                ' Do not leave an orphaned private key behind when the certificate was not stored.
                If Not stored Then
                    Try
                        key.Delete()
                    Catch ex As CryptographicException
                    End Try
                End If
                key.Dispose()
            End Try
        End Function

        ''' <summary>
        ''' Removes, with their private keys, the self-signed certificates made before (by the wizard
        ''' or New-SdsCertificate.ps1) from &lt;location&gt;\My, except keep. Returns how many.
        ''' </summary>
        Public Shared Function RemovePreviousSelfSigned(location As StoreLocation, Optional keep As String = Nothing) As List(Of String)
            Dim removed As New List(Of String)()
            Dim thumbprints As New List(Of String)()
            Using store As New X509Store(StoreName.My, location)
                store.Open(OpenFlags.ReadOnly Or OpenFlags.OpenExistingOnly)
                For Each certificate As X509Certificate2 In store.Certificates
                    If IsSdsSelfSigned(certificate) AndAlso Not String.Equals(certificate.Thumbprint, NormalizeThumbprint(keep), StringComparison.OrdinalIgnoreCase) Then thumbprints.Add(certificate.Thumbprint)
                    certificate.Dispose()
                Next
            End Using
            For Each thumbprint As String In thumbprints
                RemoveFromStore(thumbprint, location)
                removed.Add(thumbprint)
            Next
            Return removed
        End Function

        ''' <summary>Deletes the private key of a certificate, then the certificate.</summary>
        Private Shared Sub RemoveFromStore(thumbprint As String, location As StoreLocation)
            Using store As New X509Store(StoreName.My, location)
                store.Open(OpenFlags.ReadWrite)
                For Each certificate As X509Certificate2 In store.Certificates.Find(X509FindType.FindByThumbprint, thumbprint, False)
                    Try
                        DeletePrivateKey(certificate)
                        store.Remove(certificate)
                    Finally
                        certificate.Dispose()
                    End Try
                Next
            End Using
        End Sub

        Private Shared Sub DeletePrivateKey(certificate As X509Certificate2)
            If Not certificate.HasPrivateKey Then Exit Sub
            Try
                Using rsa As RSA = certificate.GetRSAPrivateKey()
                    Dim cng As RSACng = TryCast(rsa, RSACng)
                    If cng IsNot Nothing Then
                        cng.Key.Delete()
                        Exit Sub
                    End If
                    Dim csp As RSACryptoServiceProvider = TryCast(rsa, RSACryptoServiceProvider)
                    If csp IsNot Nothing Then
                        csp.PersistKeyInCsp = False
                        csp.Clear()
                    End If
                End Using
            Catch ex As CryptographicException
                ' A key that cannot be opened cannot be deleted either; the certificate still goes.
            End Try
        End Sub

        ''' <summary>Writes the public part (DER .cer) for the browsers that must trust it.</summary>
        Public Shared Sub ExportPublic(certificate As X509Certificate2, file As String)
            IO.Directory.CreateDirectory(IO.Path.GetDirectoryName(file))
            IO.File.WriteAllBytes(file, certificate.Export(X509ContentType.Cert))
        End Sub

#End Region

    End Class

End Namespace
