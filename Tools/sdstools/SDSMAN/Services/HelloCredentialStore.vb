Imports System.IO
Imports System.Net
Imports System.Runtime.InteropServices
Imports System.Security
Imports System.Security.Cryptography
Imports System.Text
Imports Newtonsoft.Json
Imports SdsManager.Api

Namespace Services

    ''' <summary>
    ''' Passwords used for password sign-in (POST /api/auth/login), one per server, kept in
    ''' %LocalAppData%\SdsManager\hello-credentials.json and unlocked with Windows Hello.
    '''
    ''' Each password is encrypted with a random AES-256 key and authenticated with HMAC-SHA256
    ''' over every field of the entry (server, scheme, port, account), so an entry cannot be moved
    ''' to another server or used over another protocol. Those two keys are encrypted (RSA)
    ''' with the <see cref="WindowsHelloKey"/>, so only a Windows Hello prompt of the same Windows
    ''' user on the same PC can read the password back.
    '''
    ''' A saved password is only ever used over HTTPS, or over HTTP to this computer, with the
    ''' scheme and port it was saved for: it is never sent in clear text over the network.
    '''
    ''' What this does not stop: a program running as the same Windows user can open the same
    ''' Windows Hello key and ask for a prompt itself. Each unlock still needs the user's gesture.
    ''' </summary>
    Public NotInheritable Class HelloCredentialStore

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("HelloCredentialStore")

        ''' <summary>2: bound to scheme and port, length-prefixed MAC. Older entries are ignored.</summary>
        Private Const FormatVersion As Integer = 2
        Private Const FileName As String = "hello-credentials.json"

        Private Class Entry
            Public Property Version As Integer
            Public Property Server As String
            Public Property UseHttps As Boolean
            Public Property Port As Integer
            Public Property UserName As String
            Public Property Domain As String
            ''' <summary>AES key and HMAC key (64 bytes), encrypted with the Windows Hello key.</summary>
            Public Property WrappedKeys As String
            Public Property IV As String
            Public Property Ciphertext As String
            Public Property Mac As String
        End Class

        Private Shared ReadOnly Property FolderPath As String
            Get
                Return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SdsManager")
            End Get
        End Property

        Private Shared ReadOnly Property FilePath As String
            Get
                Return Path.Combine(FolderPath, FileName)
            End Get
        End Property

        ''' <summary>Where the first version kept the file; it roamed with the profile.</summary>
        Private Shared ReadOnly Property LegacyFilePath As String
            Get
                Return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SdsManager", FileName)
            End Get
        End Property

        Private Sub New()
        End Sub

        Private Shared m_supported As Boolean?

        ''' <summary>True when this PC has Windows Hello key storage.</summary>
        Public Shared ReadOnly Property IsAvailable As Boolean
            Get
                If Not m_supported.HasValue Then m_supported = WindowsHelloKey.IsSupported()
                Return m_supported.Value
            End Get
        End Property

        ''' <summary>
        ''' True when a password may be saved for and sent to <paramref name="endpoint"/>: over
        ''' HTTPS, or over HTTP only to this computer.
        ''' </summary>
        Public Shared Function CanUse(endpoint As SdsServerEndpoint) As Boolean
            If endpoint Is Nothing Then Return False
            Return endpoint.UseHttps OrElse IsThisComputer(endpoint.Host)
        End Function

        ''' <summary>
        ''' The account saved for <paramref name="endpoint"/> (as typed at sign-in), or Nothing when
        ''' none was saved for this server, scheme and port, or it may not be used there.
        ''' </summary>
        Public Shared Function GetSavedAccount(endpoint As SdsServerEndpoint) As String
            Dim found As Entry = FindUsable(endpoint)
            If found Is Nothing Then Return Nothing
            Return FormatAccount(found.UserName, found.Domain)
        End Function

        ''' <summary>
        ''' Saves the credential for <paramref name="endpoint"/>, replacing what was saved for its
        ''' server. Does nothing when <see cref="CanUse"/> is False. Shows a Windows Hello prompt
        ''' only the first time, to create the key.
        ''' </summary>
        ''' <exception cref="OperationCanceledException">The user cancelled Windows Hello.</exception>
        ''' <exception cref="WindowsHelloException">Windows Hello is not set up.</exception>
        Public Shared Sub Save(owner As IWin32Window, endpoint As SdsServerEndpoint, credential As NetworkCredential)
            If credential Is Nothing Then Throw New ArgumentNullException("credential")
            If Not CanUse(endpoint) Then Exit Sub

            Dim keys(63) As Byte
            Dim iv(15) As Byte
            Dim password As Byte() = Nothing
            Try
                Using random As New RNGCryptoServiceProvider()
                    random.GetBytes(keys)
                    random.GetBytes(iv)
                End Using
                password = ToUnicodeBytes(credential.SecurePassword)

                Dim entry As New Entry With {
                    .Version = FormatVersion,
                    .Server = NormalizeServer(endpoint.Host),
                    .UseHttps = endpoint.UseHttps,
                    .Port = endpoint.Port,
                    .UserName = credential.UserName,
                    .Domain = If(credential.Domain, String.Empty),
                    .IV = Convert.ToBase64String(iv)
                }
                Dim ciphertext As Byte() = AesTransform(keys, iv, password, True)
                entry.Ciphertext = Convert.ToBase64String(ciphertext)
                entry.Mac = Convert.ToBase64String(ComputeMac(keys, entry, iv, ciphertext))
                entry.WrappedKeys = Convert.ToBase64String(WindowsHelloKey.Encrypt(owner, keys))

                Dim entries As List(Of Entry) = LoadEntries()
                entries.RemoveAll(Function(e As Entry) String.Equals(e.Server, entry.Server, StringComparison.OrdinalIgnoreCase))
                entries.Add(entry)
                SaveEntries(entries)
            Finally
                Array.Clear(keys, 0, keys.Length)
                If password IsNot Nothing Then Array.Clear(password, 0, password.Length)
            End Try
        End Sub

        ''' <summary>
        ''' Reads the credential saved for <paramref name="endpoint"/> with a Windows Hello prompt.
        ''' Returns Nothing when <see cref="GetSavedAccount"/> would.
        ''' </summary>
        ''' <exception cref="OperationCanceledException">The user cancelled Windows Hello.</exception>
        ''' <exception cref="WindowsHelloException">Windows Hello was reset or the entry is damaged; it should be forgotten.</exception>
        Public Shared Function Unlock(owner As IWin32Window, endpoint As SdsServerEndpoint) As NetworkCredential
            Dim entry As Entry = FindUsable(endpoint)
            If entry Is Nothing Then Return Nothing

            Dim keys As Byte() = Nothing
            Dim password As Byte() = Nothing
            Try
                Dim reason As String = Loc.Format("SignSDSAs.Message", entry.Server, FormatAccount(entry.UserName, entry.Domain))
                keys = WindowsHelloKey.Decrypt(owner, Convert.FromBase64String(entry.WrappedKeys), reason)
                If keys.Length <> 64 Then Throw New WindowsHelloException(Loc("SavedPasswordDamaged.Message"), 0)

                Dim iv As Byte() = Convert.FromBase64String(entry.IV)
                Dim ciphertext As Byte() = Convert.FromBase64String(entry.Ciphertext)
                Dim expected As Byte() = ComputeMac(keys, entry, iv, ciphertext)
                If Not FixedTimeEquals(expected, Convert.FromBase64String(entry.Mac)) Then
                    Throw New WindowsHelloException(Loc("SavedPasswordDamaged.Message"), 0)
                End If

                password = AesTransform(keys, iv, ciphertext, False)
                Dim secret As New SecureString()
                For i As Integer = 0 To password.Length - 2 Step 2
                    secret.AppendChar(ChrW(password(i) Or (CInt(password(i + 1)) << 8)))
                Next
                secret.MakeReadOnly()
                Return New NetworkCredential(entry.UserName, secret, entry.Domain)
            Catch ex As FormatException
                Throw New WindowsHelloException(Loc("SavedPasswordDamaged.Message"), 0)
            Catch ex As CryptographicException
                Throw New WindowsHelloException(Loc("SavedPasswordDamaged.Message"), 0)
            Finally
                If keys IsNot Nothing Then Array.Clear(keys, 0, keys.Length)
                If password IsNot Nothing Then Array.Clear(password, 0, password.Length)
            End Try
        End Function

        ''' <summary>Forgets the password saved for the server of <paramref name="endpoint"/>, if any.</summary>
        Public Shared Sub Forget(endpoint As SdsServerEndpoint)
            If endpoint Is Nothing Then Exit Sub
            Dim entries As List(Of Entry) = LoadEntries()
            Dim name As String = NormalizeServer(endpoint.Host)
            If entries.RemoveAll(Function(e As Entry) String.Equals(e.Server, name, StringComparison.OrdinalIgnoreCase)) > 0 Then
                SaveEntries(entries)
            End If
        End Sub

        Public Shared Function FormatAccount(userName As String, domain As String) As String
            If String.IsNullOrEmpty(domain) Then Return userName
            Return domain & "\" & userName
        End Function

        ''' <summary>The entry for this server, only when its version, scheme and port match and it may be used there.</summary>
        Private Shared Function FindUsable(endpoint As SdsServerEndpoint) As Entry
            If Not CanUse(endpoint) Then Return Nothing
            Dim name As String = NormalizeServer(endpoint.Host)
            For Each e As Entry In LoadEntries()
                If e.Version = FormatVersion AndAlso
                   String.Equals(e.Server, name, StringComparison.OrdinalIgnoreCase) AndAlso
                   e.UseHttps = endpoint.UseHttps AndAlso
                   e.Port = endpoint.Port Then
                    Return e
                End If
            Next
            Return Nothing
        End Function

        ''' <summary>localhost, a loopback address, or this computer's own name.</summary>
        Private Shared Function IsThisComputer(host As String) As Boolean
            If String.IsNullOrWhiteSpace(host) Then Return False
            Dim name As String = host.Trim().TrimEnd("."c)
            If String.Equals(name, "localhost", StringComparison.OrdinalIgnoreCase) Then Return True
            If String.Equals(name, Environment.MachineName, StringComparison.OrdinalIgnoreCase) Then Return True
            Dim address As IPAddress = Nothing
            If IPAddress.TryParse(name.Trim("["c, "]"c), address) Then Return IPAddress.IsLoopback(address)
            Return False
        End Function

        Private Shared Function NormalizeServer(server As String) As String
            Return If(server, String.Empty).Trim().ToLowerInvariant()
        End Function

        Private Shared Function ToUnicodeBytes(value As SecureString) As Byte()
            Dim pointer As IntPtr = Marshal.SecureStringToGlobalAllocUnicode(value)
            Try
                Dim bytes(value.Length * 2 - 1) As Byte
                Marshal.Copy(pointer, bytes, 0, bytes.Length)
                Return bytes
            Finally
                Marshal.ZeroFreeGlobalAllocUnicode(pointer)
            End Try
        End Function

        ''' <summary>AES-256-CBC with the first 32 bytes of <paramref name="keys"/>.</summary>
        Private Shared Function AesTransform(keys As Byte(), iv As Byte(), data As Byte(), encrypt As Boolean) As Byte()
            Dim aesKey(31) As Byte
            Buffer.BlockCopy(keys, 0, aesKey, 0, 32)
            Try
                Using aes As New AesCryptoServiceProvider With {.KeySize = 256, .Mode = CipherMode.CBC, .Padding = PaddingMode.PKCS7}
                    Using transform As ICryptoTransform = If(encrypt, aes.CreateEncryptor(aesKey, iv), aes.CreateDecryptor(aesKey, iv))
                        Return transform.TransformFinalBlock(data, 0, data.Length)
                    End Using
                End Using
            Finally
                Array.Clear(aesKey, 0, aesKey.Length)
            End Try
        End Function

        ''' <summary>
        ''' HMAC-SHA256 with the last 32 bytes of <paramref name="keys"/> over every field, each
        ''' preceded by its length, so no two different entries give the same input.
        ''' </summary>
        Private Shared Function ComputeMac(keys As Byte(), entry As Entry, iv As Byte(), ciphertext As Byte()) As Byte()
            Dim macKey(31) As Byte
            Buffer.BlockCopy(keys, 32, macKey, 0, 32)
            Try
                Using stream As New MemoryStream()
                    Using writer As New BinaryWriter(stream)
                        writer.Write(Encoding.ASCII.GetBytes("SDSMAN-HELLO"))
                        writer.Write(entry.Version)
                        WriteField(writer, Encoding.UTF8.GetBytes(If(entry.Server, String.Empty)))
                        writer.Write(entry.UseHttps)
                        writer.Write(entry.Port)
                        WriteField(writer, Encoding.UTF8.GetBytes(If(entry.Domain, String.Empty)))
                        WriteField(writer, Encoding.UTF8.GetBytes(If(entry.UserName, String.Empty)))
                        WriteField(writer, iv)
                        WriteField(writer, ciphertext)
                    End Using
                    Using hmac As New HMACSHA256(macKey)
                        Return hmac.ComputeHash(stream.ToArray())
                    End Using
                End Using
            Finally
                Array.Clear(macKey, 0, macKey.Length)
            End Try
        End Function

        Private Shared Sub WriteField(writer As BinaryWriter, value As Byte())
            writer.Write(value.Length)
            writer.Write(value)
        End Sub

        Private Shared Function FixedTimeEquals(a As Byte(), b As Byte()) As Boolean
            If a.Length <> b.Length Then Return False
            Dim diff As Integer = 0
            For i As Integer = 0 To a.Length - 1
                diff = diff Or (CInt(a(i)) Xor CInt(b(i)))
            Next
            Return diff = 0
        End Function

        Private Shared Function LoadEntries() As List(Of Entry)
            RemoveLegacyFile()
            Try
                If File.Exists(FilePath) Then
                    Dim loaded As List(Of Entry) = JsonConvert.DeserializeObject(Of List(Of Entry))(File.ReadAllText(FilePath))
                    If loaded IsNot Nothing Then
                        loaded.RemoveAll(Function(e As Entry) e Is Nothing OrElse String.IsNullOrEmpty(e.Server))
                        Return loaded
                    End If
                End If
            Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException OrElse TypeOf ex Is JsonException
                Trace.TraceWarning("Could not read {0}: {1}", FilePath, ex.Message)
            End Try
            Return New List(Of Entry)()
        End Function

        ''' <summary>
        ''' Writes to a temporary file first and then swaps it in, so a crash or full disk never
        ''' leaves a half-written file behind.
        ''' </summary>
        Private Shared Sub SaveEntries(entries As List(Of Entry))
            Directory.CreateDirectory(FolderPath)
            Dim temporary As String = FilePath & ".tmp"
            File.WriteAllText(temporary, JsonConvert.SerializeObject(entries, Formatting.Indented))
            If File.Exists(FilePath) Then
                File.Replace(temporary, FilePath, Nothing)
            Else
                File.Move(temporary, FilePath)
            End If
        End Sub

        ''' <summary>
        ''' The first version kept the file in the roaming profile, where it followed the user to
        ''' other PCs (useless there, but it named servers and accounts). Its entries are not
        ''' carried over: the next password sign-in saves the password again.
        ''' </summary>
        Private Shared Sub RemoveLegacyFile()
            Try
                If File.Exists(LegacyFilePath) Then File.Delete(LegacyFilePath)
            Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
                Trace.TraceWarning("Could not delete {0}: {1}", LegacyFilePath, ex.Message)
            End Try
        End Sub

    End Class

End Namespace
