Imports System.ComponentModel
Imports System.Net
Imports System.Runtime.InteropServices
Imports System.Security
Imports System.Text

Namespace Services

    ''' <summary>
    ''' Asks for the credentials of another Windows account with the Windows Security dialog
    ''' (CredUIPromptForWindowsCredentials), for Negotiate (Kerberos/NTLM) sign-in as a user
    ''' other than the one running this program.
    '''
    ''' Only user name and password credentials can be used: HttpClient sends Negotiate with a
    ''' <see cref="NetworkCredential"/>, which needs the password. Smart card and Windows Hello
    ''' (PIN, face, fingerprint) tiles return a marshaled certificate credential instead, which
    ''' is refused with a <see cref="NotSupportedException"/>.
    ''' </summary>
    Public NotInheritable Class WindowsCredentialPrompt

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("WindowsCredentialPrompt")

        Private Const ERROR_SUCCESS As Integer = 0
        Private Const ERROR_INSUFFICIENT_BUFFER As Integer = 122
        Private Const ERROR_CANCELLED As Integer = 1223
        Private Const ERROR_LOGON_FAILURE As Integer = 1326

        ' CredUnPackAuthenticationBuffer: decrypt a password the dialog protected for this user.
        Private Const CRED_PACK_PROTECTED_CREDENTIALS As Integer = &H1

        <StructLayout(LayoutKind.Sequential, CharSet:=CharSet.Unicode)>
        Private Structure CREDUI_INFO
            Public cbSize As Integer
            Public hwndParent As IntPtr
            Public pszMessageText As String
            Public pszCaptionText As String
            Public hbmBanner As IntPtr
        End Structure

        <DllImport("credui.dll", CharSet:=CharSet.Unicode)>
        Private Shared Function CredUIPromptForWindowsCredentials(ByRef uiInfo As CREDUI_INFO, authError As Integer, ByRef authPackage As UInteger,
                                                                  inAuthBuffer As IntPtr, inAuthBufferSize As UInteger,
                                                                  ByRef outAuthBuffer As IntPtr, ByRef outAuthBufferSize As UInteger,
                                                                  ByRef save As Boolean, flags As Integer) As Integer
        End Function

        <DllImport("credui.dll", CharSet:=CharSet.Unicode, SetLastError:=True)>
        Private Shared Function CredPackAuthenticationBuffer(flags As Integer, userName As String, password As String,
                                                             packedCredentials As IntPtr, ByRef packedCredentialsSize As Integer) As Boolean
        End Function

        <DllImport("credui.dll", CharSet:=CharSet.Unicode, SetLastError:=True)>
        Private Shared Function CredUnPackAuthenticationBuffer(flags As Integer, authBuffer As IntPtr, authBufferSize As UInteger,
                                                               userName As StringBuilder, ByRef maxUserName As Integer,
                                                               domainName As StringBuilder, ByRef maxDomainName As Integer,
                                                               password As IntPtr, ByRef maxPassword As Integer) As Boolean
        End Function

        <DllImport("credui.dll", CharSet:=CharSet.Unicode)>
        Private Shared Function CredUIParseUserName(userName As String, user As StringBuilder, userMaxChars As Integer,
                                                    domain As StringBuilder, domainMaxChars As Integer) As Integer
        End Function

        <DllImport("advapi32.dll", CharSet:=CharSet.Unicode)>
        Private Shared Function CredIsMarshaledCredential(marshaledCredential As String) As Boolean
        End Function

        Private Sub New()
        End Sub

        ''' <summary>
        ''' Shows the Windows Security dialog. Returns Nothing when the user cancels.
        ''' </summary>
        ''' <param name="owner">Window the dialog is modal to.</param>
        ''' <param name="serverName">Server named in the dialog's message.</param>
        ''' <param name="userName">User name to fill in, or empty.</param>
        ''' <param name="previousAttemptFailed">True to show "The user name or password is incorrect".</param>
        ''' <exception cref="NotSupportedException">The user chose a smart card or Windows Hello credential.</exception>
        Public Shared Function Prompt(owner As IWin32Window, serverName As String, userName As String, previousAttemptFailed As Boolean) As NetworkCredential
            Dim info As New CREDUI_INFO With {
                .cbSize = Marshal.SizeOf(GetType(CREDUI_INFO)),
                .hwndParent = If(owner Is Nothing, IntPtr.Zero, owner.Handle),
                .pszCaptionText = Loc("SignSDS.Label"),
                .pszMessageText = Loc.Format("EnterCredentialsWindowsAccountManages.Message", serverName)
            }

            Dim inBuffer As IntPtr = IntPtr.Zero
            Dim inBufferSize As Integer = 0
            Dim outBuffer As IntPtr = IntPtr.Zero
            Dim outBufferSize As UInteger = 0
            Try
                If Not String.IsNullOrWhiteSpace(userName) Then
                    inBuffer = PackUserName(userName.Trim(), inBufferSize)
                End If

                Dim authPackage As UInteger = 0
                Dim save As Boolean = False
                Dim result As Integer = CredUIPromptForWindowsCredentials(info, If(previousAttemptFailed, ERROR_LOGON_FAILURE, 0), authPackage,
                                                                          inBuffer, CUInt(inBufferSize), outBuffer, outBufferSize, save, 0)
                If result = ERROR_CANCELLED Then Return Nothing
                If result <> ERROR_SUCCESS Then Throw New Win32Exception(result)

                Return Unpack(outBuffer, outBufferSize)
            Finally
                FreeBuffer(inBuffer, CUInt(inBufferSize), False)
                FreeBuffer(outBuffer, outBufferSize, True)
            End Try
        End Function

        ''' <summary>Packs a user name with no password, to fill in the dialog.</summary>
        Private Shared Function PackUserName(userName As String, ByRef size As Integer) As IntPtr
            size = 0
            CredPackAuthenticationBuffer(0, userName, String.Empty, IntPtr.Zero, size)
            If size <= 0 Then Return IntPtr.Zero

            Dim buffer As IntPtr = Marshal.AllocCoTaskMem(size)
            If Not CredPackAuthenticationBuffer(0, userName, String.Empty, buffer, size) Then
                Marshal.FreeCoTaskMem(buffer)
                size = 0
                Return IntPtr.Zero
            End If
            Return buffer
        End Function

        Private Shared Function Unpack(buffer As IntPtr, bufferSize As UInteger) As NetworkCredential
            Dim userLength As Integer = 0
            Dim domainLength As Integer = 0
            Dim passwordLength As Integer = 0

            ' First call only reports the sizes.
            CredUnPackAuthenticationBuffer(CRED_PACK_PROTECTED_CREDENTIALS, buffer, bufferSize, Nothing, userLength, Nothing, domainLength, IntPtr.Zero, passwordLength)
            Dim sizeError As Integer = Marshal.GetLastWin32Error()
            If sizeError <> ERROR_INSUFFICIENT_BUFFER AndAlso sizeError <> ERROR_SUCCESS Then Throw New Win32Exception(sizeError)

            Dim user As New StringBuilder(Math.Max(userLength, 1))
            Dim domain As New StringBuilder(Math.Max(domainLength, 1))
            Dim passwordBytes As Integer = Math.Max(passwordLength, 1) * 2
            Dim password As IntPtr = Marshal.AllocHGlobal(passwordBytes)
            Try
                If Not CredUnPackAuthenticationBuffer(CRED_PACK_PROTECTED_CREDENTIALS, buffer, bufferSize, user, userLength, domain, domainLength, password, passwordLength) Then
                    Throw New Win32Exception(Marshal.GetLastWin32Error())
                End If

                Dim fullName As String = user.ToString()
                If CredIsMarshaledCredential(fullName) Then
                    Throw New NotSupportedException(Loc("SmartCardWindowsHelloCredentials.Message"))
                End If

                Dim secret As New SecureString()
                ' passwordLength counts the terminating null.
                For i As Integer = 0 To passwordLength - 1
                    Dim c As Char = ChrW(Marshal.ReadInt16(password, i * 2))
                    If c = ChrW(0) Then Exit For
                    secret.AppendChar(c)
                Next
                secret.MakeReadOnly()
                If secret.Length = 0 Then
                    Throw New NotSupportedException(Loc("EnterAccountsPasswordAccountsWithout.Message"))
                End If

                Dim domainName As String = domain.ToString()
                If domainName.Length = 0 Then
                    SplitUserName(fullName, fullName, domainName)
                End If
                Return New NetworkCredential(fullName, secret, domainName)
            Finally
                Marshal.Copy(New Byte(passwordBytes - 1) {}, 0, password, passwordBytes)
                Marshal.FreeHGlobal(password)
            End Try
        End Function

        ''' <summary>Splits DOMAIN\user or user@domain; a UPN is kept whole, which Negotiate accepts.</summary>
        Private Shared Sub SplitUserName(fullName As String, ByRef user As String, ByRef domain As String)
            If fullName.IndexOf("\"c) < 0 Then
                user = fullName
                domain = String.Empty
                Exit Sub
            End If
            Dim userPart As New StringBuilder(514)
            Dim domainPart As New StringBuilder(338)
            If CredUIParseUserName(fullName, userPart, userPart.Capacity, domainPart, domainPart.Capacity) = ERROR_SUCCESS Then
                user = userPart.ToString()
                domain = domainPart.ToString()
            Else
                Dim slash As Integer = fullName.IndexOf("\"c)
                domain = fullName.Substring(0, slash)
                user = fullName.Substring(slash + 1)
            End If
        End Sub

        ''' <summary>Wipes (the dialog's buffer holds the protected password) and frees a CoTaskMem buffer.</summary>
        Private Shared Sub FreeBuffer(buffer As IntPtr, size As UInteger, wipe As Boolean)
            If buffer = IntPtr.Zero Then Exit Sub
            If wipe AndAlso size > 0 Then
                Marshal.Copy(New Byte(CInt(size) - 1) {}, 0, buffer, CInt(size))
            End If
            Marshal.FreeCoTaskMem(buffer)
        End Sub

    End Class

End Namespace
