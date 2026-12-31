Imports System.IO
Imports Newtonsoft.Json

Namespace Services

    ''' <summary>
    ''' What the program remembers between runs (the sign-in screen and the color mode), stored as JSON in
    ''' %AppData%\SdsManager\logon.json. Passwords are never stored.
    ''' </summary>
    Public NotInheritable Class LogonPreferences

        Public Property ServerAddress As String = String.Empty
        Public Property UseHttps As Boolean = True
        Public Property UseWindowsSignIn As Boolean = True
        Public Property UserName As String = String.Empty

        ''' <summary>With <see cref="UseWindowsSignIn"/>: sign in as another Windows account through the Windows Security dialog.</summary>
        Public Property UseOtherWindowsUser As Boolean = False

        ''' <summary>Last account entered in the Windows Security dialog, filled in next time.</summary>
        Public Property OtherWindowsUserName As String = String.Empty

        ''' <summary>Password sign-in: keep the password, unlocked with Windows Hello (see <see cref="HelloCredentialStore"/>).</summary>
        Public Property RememberWithHello As Boolean = False

        ''' <summary>Color mode of the program: follow Windows, light or dark (as in DISMTools).</summary>
        Public Property ColorMode As ThemeHelper.ColorMode = ThemeHelper.ColorMode.System

        ''' <summary>
        ''' Language of the program: the LanguageCode of a file in the language folder ("es-ES"). Empty follows Windows, or is
        ''' en-US when there is no file for its language (see <see cref="LocalizationService.Initialize"/>).
        ''' </summary>
        Public Property LanguageCode As String = String.Empty

        ''' <summary>
        ''' Minutes without keyboard or mouse input after which the open connection is locked, like a
        ''' locked workstation, until the same account signs in again. 0 turns locking off.
        ''' </summary>
        Public Property IdleLockMinutes As Integer = 10

        ''' <summary>Thumbprints of server certificates the user chose to trust.</summary>
        Public Property TrustedCertificates As New List(Of String)

        Private Shared ReadOnly Property FilePath As String
            Get
                Return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SdsManager", "logon.json")
            End Get
        End Property

        ''' <summary>Loads the saved preferences, or defaults when there are none or the file is unreadable.</summary>
        Public Shared Function Load() As LogonPreferences
            Try
                If File.Exists(FilePath) Then
                    Dim loaded As LogonPreferences = JsonConvert.DeserializeObject(Of LogonPreferences)(File.ReadAllText(FilePath))
                    If loaded IsNot Nothing Then
                        If loaded.TrustedCertificates Is Nothing Then loaded.TrustedCertificates = New List(Of String)
                        Return loaded
                    End If
                End If
            Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException OrElse TypeOf ex Is JsonException
                Trace.TraceWarning("Could not read {0}: {1}", FilePath, ex.Message)
            End Try
            Return New LogonPreferences()
        End Function

        ''' <summary>Saves the preferences. Failures are traced and ignored: they only cost convenience.</summary>
        Public Sub Save()
            Try
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath))
                File.WriteAllText(FilePath, JsonConvert.SerializeObject(Me, Formatting.Indented))
            Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
                Trace.TraceWarning("Could not write {0}: {1}", FilePath, ex.Message)
            End Try
        End Sub

    End Class

End Namespace
