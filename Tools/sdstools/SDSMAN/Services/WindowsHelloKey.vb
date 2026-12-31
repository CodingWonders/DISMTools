Imports System.ComponentModel
Imports System.Runtime.InteropServices
Imports System.Security.Cryptography
Imports System.Security.Principal
Imports System.Text

Namespace Services

    ''' <summary>
    ''' An RSA key of this program kept by Windows Hello (the Microsoft Passport key storage
    ''' provider). Anything can be encrypted with its public half without a prompt; decrypting
    ''' asks for the user's Windows Hello PIN, face or fingerprint every time.
    '''
    ''' Plain NCrypt calls, so it works on consumer PCs (local or Microsoft accounts) and needs no
    ''' Windows Runtime reference. The key belongs to the Windows user running this program and
    ''' is lost when that user resets or removes Windows Hello.
    ''' </summary>
    Public NotInheritable Class WindowsHelloKey

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("WindowsHelloKey")

        Private Const ProviderName As String = "Microsoft Passport Key Storage Provider"
        Private Const KeyPath As String = "//SdsManager/Credentials/SignInKey"

        Private Const NCRYPT_LENGTH_PROPERTY As String = "Length"
        Private Const NCRYPT_KEY_USAGE_PROPERTY As String = "Key Usage"
        Private Const NCRYPT_NGC_CACHE_TYPE_PROPERTY As String = "NgcCacheType"
        Private Const NCRYPT_NGC_CACHE_TYPE_PROPERTY_DEPRECATED As String = "NgcCacheTypeProperty"
        Private Const NCRYPT_WINDOW_HANDLE_PROPERTY As String = "HWND Handle"
        Private Const NCRYPT_USE_CONTEXT_PROPERTY As String = "Use Context"
        Private Const BCRYPT_RSAPUBLIC_BLOB As String = "RSAPUBLICBLOB"
        Private Const BCRYPT_RSA_ALGORITHM As String = "RSA"

        Private Const NCRYPT_ALLOW_DECRYPT_FLAG As Integer = &H1
        Private Const NCRYPT_ALLOW_SIGNING_FLAG As Integer = &H2
        Private Const NCRYPT_NGC_CACHE_TYPE_PROPERTY_AUTH_MANDATORY_FLAG As Integer = &H1
        ' The Windows Hello provider refuses OAEP (NTE_INVALID_PARAMETER with SHA-1 and SHA-256,
        ' tested on Windows 11), so PKCS#1 v1.5 is the only padding it decrypts. Its known weakness
        ' (Bleichenbacher) needs a padding oracle answering many thousands of decryptions; here every
        ' decryption needs a Windows Hello gesture, so no such oracle exists. The data wrapped is
        ' random key material, authenticated by HMAC after unwrapping.
        Private Const NCRYPT_PAD_PKCS1_FLAG As Integer = &H2
        Private Const NCRYPT_SILENT_FLAG As Integer = &H40

        Private Const ERROR_SUCCESS As Integer = 0
        Private Const NTE_BAD_KEYSET As Integer = &H80090016
        Private Const NTE_NOT_FOUND As Integer = &H80090011
        Private Const NTE_NO_KEY As Integer = &H8009000D
        Private Const NTE_USER_CANCELLED As Integer = &H80090036
        Private Const SCARD_W_CANCELLED_BY_USER As Integer = &H8010006E
        Private Const HRESULT_ERROR_CANCELLED As Integer = &H800704C7

        <DllImport("ncrypt.dll", CharSet:=CharSet.Unicode)>
        Private Shared Function NCryptOpenStorageProvider(ByRef provider As IntPtr, providerName As String, flags As Integer) As Integer
        End Function

        <DllImport("ncrypt.dll", CharSet:=CharSet.Unicode)>
        Private Shared Function NCryptOpenKey(provider As IntPtr, ByRef key As IntPtr, keyName As String, legacyKeySpec As Integer, flags As Integer) As Integer
        End Function

        <DllImport("ncrypt.dll", CharSet:=CharSet.Unicode)>
        Private Shared Function NCryptCreatePersistedKey(provider As IntPtr, ByRef key As IntPtr, algorithm As String, keyName As String, legacyKeySpec As Integer, flags As Integer) As Integer
        End Function

        <DllImport("ncrypt.dll", CharSet:=CharSet.Unicode)>
        Private Shared Function NCryptSetProperty(handle As IntPtr, propertyName As String, value As Byte(), valueSize As Integer, flags As Integer) As Integer
        End Function

        <DllImport("ncrypt.dll")>
        Private Shared Function NCryptFinalizeKey(key As IntPtr, flags As Integer) As Integer
        End Function

        <DllImport("ncrypt.dll", CharSet:=CharSet.Unicode)>
        Private Shared Function NCryptExportKey(key As IntPtr, exportKey As IntPtr, blobType As String, parameters As IntPtr,
                                                output As Byte(), outputSize As Integer, ByRef resultSize As Integer, flags As Integer) As Integer
        End Function

        <DllImport("ncrypt.dll")>
        Private Shared Function NCryptDecrypt(key As IntPtr, input As Byte(), inputSize As Integer, paddingInfo As IntPtr,
                                              output As Byte(), outputSize As Integer, ByRef resultSize As Integer, flags As Integer) As Integer
        End Function

        <DllImport("ncrypt.dll")>
        Private Shared Function NCryptDeleteKey(key As IntPtr, flags As Integer) As Integer
        End Function

        <DllImport("ncrypt.dll")>
        Private Shared Function NCryptFreeObject(handle As IntPtr) As Integer
        End Function

        Private Sub New()
        End Sub

        ''' <summary>Full NGC key name: the user's SID, then this program's path.</summary>
        Private Shared ReadOnly Property KeyName As String
            Get
                Using identity As WindowsIdentity = WindowsIdentity.GetCurrent()
                    Return identity.User.Value & KeyPath
                End Using
            End Get
        End Property

        ''' <summary>True when this Windows has the Windows Hello key storage provider.</summary>
        Public Shared Function IsSupported() As Boolean
            Dim provider As IntPtr = IntPtr.Zero
            Try
                Return NCryptOpenStorageProvider(provider, ProviderName, 0) = ERROR_SUCCESS
            Catch ex As DllNotFoundException
                Return False
            Catch ex As EntryPointNotFoundException
                Return False
            Finally
                If provider <> IntPtr.Zero Then NCryptFreeObject(provider)
            End Try
        End Function

        ''' <summary>
        ''' Encrypts up to 245 bytes (RSA PKCS#1 v1.5, see NCRYPT_PAD_PKCS1_FLAG) with the public half of the key. Creates the key when it does not
        ''' exist yet, which shows the Windows Hello prompt once; otherwise there is no prompt.
        ''' </summary>
        ''' <exception cref="OperationCanceledException">The user cancelled the Windows Hello prompt.</exception>
        ''' <exception cref="WindowsHelloException">Windows Hello is not set up or the key could not be made.</exception>
        Public Shared Function Encrypt(owner As IWin32Window, data As Byte()) As Byte()
            Dim provider As IntPtr = OpenProvider()
            Dim key As IntPtr = IntPtr.Zero
            Try
                Dim status As Integer = NCryptOpenKey(provider, key, KeyName, 0, NCRYPT_SILENT_FLAG)
                If status = NTE_BAD_KEYSET OrElse status = NTE_NOT_FOUND OrElse status = NTE_NO_KEY Then
                    key = CreateKey(provider, owner)
                ElseIf status <> ERROR_SUCCESS Then
                    Throw New WindowsHelloException(Loc("WindowsHelloKeyCouldNot.Message"), status)
                End If

                Using rsa As New RSACng(CngKey.Import(ExportPublicKey(key), CngKeyBlobFormat.GenericPublicBlob))
                    Return rsa.Encrypt(data, RSAEncryptionPadding.Pkcs1)
                End Using
            Finally
                If key <> IntPtr.Zero Then NCryptFreeObject(key)
                NCryptFreeObject(provider)
            End Try
        End Function

        ''' <summary>Decrypts what <see cref="Encrypt"/> made. Shows the Windows Hello prompt.</summary>
        ''' <param name="reason">Shown in the prompt, for example "Sign in to SDS on server01".</param>
        ''' <exception cref="OperationCanceledException">The user cancelled the Windows Hello prompt.</exception>
        ''' <exception cref="WindowsHelloException">The key is gone (Windows Hello was reset) or the data does not match it.</exception>
        Public Shared Function Decrypt(owner As IWin32Window, data As Byte(), reason As String) As Byte()
            Dim provider As IntPtr = OpenProvider()
            Dim key As IntPtr = IntPtr.Zero
            Try
                Dim status As Integer = NCryptOpenKey(provider, key, KeyName, 0, 0)
                If status <> ERROR_SUCCESS Then
                    Throw New WindowsHelloException(Loc("WindowsHelloKeySDSManager.Message"), status)
                End If
                SetPromptProperties(key, owner, reason)

                Dim output(511) As Byte
                Dim size As Integer = 0
                status = NCryptDecrypt(key, data, data.Length, IntPtr.Zero, output, output.Length, size, NCRYPT_PAD_PKCS1_FLAG)
                ThrowIfCancelled(status)
                If status <> ERROR_SUCCESS Then
                    Array.Clear(output, 0, output.Length)
                    Throw New WindowsHelloException(Loc("WindowsHelloCouldNotUnlock.Message"), status)
                End If

                Dim result(size - 1) As Byte
                Buffer.BlockCopy(output, 0, result, 0, size)
                Array.Clear(output, 0, output.Length)
                Return result
            Finally
                If key <> IntPtr.Zero Then NCryptFreeObject(key)
                NCryptFreeObject(provider)
            End Try
        End Function

        ''' <summary>Deletes the key, which makes everything encrypted with it unreadable.</summary>
        Public Shared Sub Delete()
            Dim provider As IntPtr = IntPtr.Zero
            If NCryptOpenStorageProvider(provider, ProviderName, 0) <> ERROR_SUCCESS Then Exit Sub
            Try
                Dim key As IntPtr = IntPtr.Zero
                If NCryptOpenKey(provider, key, KeyName, 0, NCRYPT_SILENT_FLAG) = ERROR_SUCCESS Then
                    ' NCryptDeleteKey frees the handle, also when it fails.
                    NCryptDeleteKey(key, 0)
                End If
            Finally
                NCryptFreeObject(provider)
            End Try
        End Sub

        Private Shared Function OpenProvider() As IntPtr
            Dim provider As IntPtr = IntPtr.Zero
            Dim status As Integer = NCryptOpenStorageProvider(provider, ProviderName, 0)
            If status <> ERROR_SUCCESS Then
                Throw New WindowsHelloException(Loc("WindowsHelloNotAvailableComputer.Message"), status)
            End If
            Return provider
        End Function

        Private Shared Function CreateKey(provider As IntPtr, owner As IWin32Window) As IntPtr
            Dim key As IntPtr = IntPtr.Zero
            Dim status As Integer = NCryptCreatePersistedKey(provider, key, BCRYPT_RSA_ALGORITHM, KeyName, 0, 0)
            If status <> ERROR_SUCCESS Then
                Throw New WindowsHelloException(Loc("WindowsHelloNotSetUp.Message"), status)
            End If

            Try
                SetDword(key, NCRYPT_LENGTH_PROPERTY, 2048)
                SetDword(key, NCRYPT_KEY_USAGE_PROPERTY, NCRYPT_ALLOW_DECRYPT_FLAG Or NCRYPT_ALLOW_SIGNING_FLAG)
                ' Ask every time the key is used, not once per Windows sign-in. Older Windows 10
                ' releases know the property by its first name.
                If NCryptSetProperty(key, NCRYPT_NGC_CACHE_TYPE_PROPERTY, BitConverter.GetBytes(NCRYPT_NGC_CACHE_TYPE_PROPERTY_AUTH_MANDATORY_FLAG), 4, 0) <> ERROR_SUCCESS Then
                    SetDword(key, NCRYPT_NGC_CACHE_TYPE_PROPERTY_DEPRECATED, NCRYPT_NGC_CACHE_TYPE_PROPERTY_AUTH_MANDATORY_FLAG)
                End If
                SetPromptProperties(key, owner, Loc("ProtectSavedSDSSignPasswords.Message"))

                status = NCryptFinalizeKey(key, 0)
                ThrowIfCancelled(status)
                If status <> ERROR_SUCCESS Then
                    Throw New WindowsHelloException(Loc("WindowsHelloCouldNotCreate.Message"), status)
                End If
                Return key
            Catch
                NCryptDeleteKey(key, 0)
                Throw
            End Try
        End Function

        Private Shared Function ExportPublicKey(key As IntPtr) As Byte()
            Dim size As Integer = 0
            Dim status As Integer = NCryptExportKey(key, IntPtr.Zero, BCRYPT_RSAPUBLIC_BLOB, IntPtr.Zero, Nothing, 0, size, 0)
            If status <> ERROR_SUCCESS Then Throw New WindowsHelloException(Loc("WindowsHelloKeyCouldNot2.Message"), status)
            Dim blob(size - 1) As Byte
            status = NCryptExportKey(key, IntPtr.Zero, BCRYPT_RSAPUBLIC_BLOB, IntPtr.Zero, blob, blob.Length, size, 0)
            If status <> ERROR_SUCCESS Then Throw New WindowsHelloException(Loc("WindowsHelloKeyCouldNot2.Message"), status)
            Return blob
        End Function

        ''' <summary>Parents the Windows Hello prompt to <paramref name="owner"/> and sets its message.</summary>
        Private Shared Sub SetPromptProperties(key As IntPtr, owner As IWin32Window, reason As String)
            If owner IsNot Nothing Then
                Dim handle As Byte() = If(IntPtr.Size = 8, BitConverter.GetBytes(owner.Handle.ToInt64()), BitConverter.GetBytes(owner.Handle.ToInt32()))
                NCryptSetProperty(key, NCRYPT_WINDOW_HANDLE_PROPERTY, handle, handle.Length, 0)
            End If
            If Not String.IsNullOrEmpty(reason) Then
                Dim text As Byte() = Encoding.Unicode.GetBytes(reason & ChrW(0))
                NCryptSetProperty(key, NCRYPT_USE_CONTEXT_PROPERTY, text, text.Length, 0)
            End If
        End Sub

        Private Shared Sub SetDword(key As IntPtr, propertyName As String, value As Integer)
            Dim status As Integer = NCryptSetProperty(key, propertyName, BitConverter.GetBytes(value), 4, 0)
            If status <> ERROR_SUCCESS Then
                Throw New WindowsHelloException(Loc.Format("WindowsHelloKeyPropertyCould.Message", propertyName), status)
            End If
        End Sub

        Private Shared Sub ThrowIfCancelled(status As Integer)
            If status = NTE_USER_CANCELLED OrElse status = SCARD_W_CANCELLED_BY_USER OrElse status = HRESULT_ERROR_CANCELLED Then
                Throw New OperationCanceledException(Loc("WindowsHelloWasCancelled.Message"))
            End If
        End Sub

    End Class

    ''' <summary>A Windows Hello key operation failed; <see cref="Win32Exception.NativeErrorCode"/> has the NCrypt status.</summary>
    Public Class WindowsHelloException
        Inherits Win32Exception

        Public Sub New(message As String, status As Integer)
            MyBase.New(status, If(status = 0, message, String.Format("{0} (0x{1:X8})", message, status)))
        End Sub

    End Class

End Namespace
