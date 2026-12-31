Option Strict On

Imports System.Text.Json
Imports System.Text.RegularExpressions

Namespace Utilities.Mcp

    ''' <summary>
    ''' What MCP clients can read, as the user has chosen in the options of the program
    ''' </summary>
    ''' <remarks>
    ''' It is read again for every request, so changes apply at once. Whatever its values are, installation modes are always read-only,
    ''' and only the user that runs DISMTools can connect
    ''' </remarks>
    Public Class McpServerOptions

        ''' <summary>
        ''' Takes the place of the profile folder of the user in paths
        ''' </summary>
        Public Const UserProfileVariable As String = "%USERPROFILE%"

        Private _allowInstallations As Boolean = True
        Private _allowImageFiles As Boolean = True
        Private _allowChangeHistory As Boolean = True

        ''' <summary>
        ''' Whether the installation managed in online or offline mode can be read. If not, only projects can
        ''' </summary>
        Public Property AllowInstallations As Boolean
            Get
                Return _allowInstallations
            End Get
            Set(value As Boolean)
                _allowInstallations = value
            End Set
        End Property

        ''' <summary>
        ''' Whether image files (WIM, ESD and SWM) that are not mounted can be read
        ''' </summary>
        Public Property AllowImageFiles As Boolean
            Get
                Return _allowImageFiles
            End Get
            Set(value As Boolean)
                _allowImageFiles = value
            End Set
        End Property

        ''' <summary>
        ''' Whether the change history of the project can be read
        ''' </summary>
        Public Property AllowChangeHistory As Boolean
            Get
                Return _allowChangeHistory
            End Get
            Set(value As Boolean)
                _allowChangeHistory = value
            End Set
        End Property

        ''' <summary>
        ''' Whether the profile folder of the user, which has their name, is replaced with %USERPROFILE% in the paths that are sent
        ''' </summary>
        Public Property HideUserName As Boolean

        ''' <summary>
        ''' Whether clients can propose changes to the image of the project. The user has to accept each plan, whatever this value is
        ''' </summary>
        Public Property AllowChanges As Boolean

        ''' <summary>
        ''' Gets the error for something that these options do not allow
        ''' </summary>
        Public Shared Function NotAllowed(What As String) As McpException
            Return New McpException(McpErrorCodes.NotAllowed, "The user does not allow " & What & ". It can be allowed in the MCP options of DISMTools.")
        End Function

        ''' <summary>
        ''' Replaces the profile folder of the user in the paths of an answer
        ''' </summary>
        ''' <param name="Json">The answer, serialized with the default encoder</param>
        Public Shared Function HideUserProfile(Json As String) As String
            Dim profileFolder As String = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)
            If String.IsNullOrEmpty(profileFolder) Then Return Json
            ' Another folder can start with the same name, so a separator or the end of the text must follow
            Return Regex.Replace(Json, Regex.Escape(JsonEncodedText.Encode(profileFolder).ToString()) & "(?=\\\\|"")", UserProfileVariable, RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant)
        End Function

        ''' <summary>
        ''' Gets the real path of one that begins with %USERPROFILE%, as clients only know that one when the name of the user is hidden. Other
        ''' variables are not expanded
        ''' </summary>
        Public Shared Function ExpandUserProfile(FilePath As String) As String
            If FilePath Is Nothing OrElse Not FilePath.StartsWith(UserProfileVariable & "\", StringComparison.OrdinalIgnoreCase) Then Return FilePath
            Return Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) & FilePath.Substring(UserProfileVariable.Length)
        End Function

    End Class

End Namespace
