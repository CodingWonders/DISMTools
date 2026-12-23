Option Strict On

Imports System.ComponentModel
Imports System.IO
Imports WimgApi.Interop

Namespace Utilities.Mcp

    ''' <summary>
    ''' Gets the images of a WIM, ESD or SWM file for MCP clients
    ''' </summary>
    Public NotInheritable Class McpImageFileReader

        Private Shared ReadOnly AllowedExtensions As String() = {".wim", ".esd", ".swm"}

        Private Sub New()
        End Sub

        ''' <summary>
        ''' Gets the information of an image file
        ''' </summary>
        ''' <param name="ImagePath">The full path of the file</param>
        ''' <param name="RunAsClient">Runs an action with the permissions of the MCP client</param>
        ''' <remarks>
        ''' Everything runs with the permissions of the client, which usually is not elevated: it must not use DISMTools to read files that it
        ''' can't read by itself. Do not log anything in that action, as the client may not have access to the log.
        ''' Throws an McpException with invalid_argument, path_not_allowed or file_unreadable when the file can't be read
        ''' </remarks>
        Public Shared Function Read(ImagePath As String, RunAsClient As Action(Of Action)) As McpImageFile
            Dim fullPath As String = GetLocalPath(ImagePath)
            Dim fileInfo As WimFileInfo = Nothing
            Dim failure As Exception = Nothing
            RunAsClient(Sub()
                            Try
                                ' Elevated programs do not see the network drives of the user, so this check also has to run as the client
                                CheckDrive(fullPath)
                                fileInfo = WimReader.GetWimInfo(fullPath)
                            Catch ex As Exception
                                failure = ex
                            End Try
                        End Sub)
            If failure IsNot Nothing Then
                If TypeOf failure Is McpException Then Throw failure
                DynaLog.LogMessage("Could not read an image file for an MCP client. Error message: " & failure.Message)
                Throw New McpException(McpErrorCodes.FileUnreadable, GetFailureMessage(failure))
            End If
            Return CreateResult(fileInfo)
        End Function

        ''' <summary>
        ''' Makes sure that a path is a full path to an image file in a local drive
        ''' </summary>
        ''' <remarks>Other paths can make Windows contact another computer, or open something that is not a file</remarks>
        Private Shared Function GetLocalPath(ImagePath As String) As String
            Dim fullPath As String = GetFullLocalPath(ImagePath, "path")
            If Not AllowedExtensions.Contains(Path.GetExtension(fullPath).ToLowerInvariant()) Then
                Throw New McpException(McpErrorCodes.InvalidArgument, "path must be a file with one of these extensions: " & String.Join(", ", AllowedExtensions) & ".")
            End If
            Return fullPath
        End Function

        ''' <summary>
        ''' Makes sure that a path is a full path in a local drive
        ''' </summary>
        Friend Shared Function GetFullLocalPath(ImagePath As String, ArgumentName As String) As String
            If String.IsNullOrWhiteSpace(ImagePath) Then Throw New McpException(McpErrorCodes.InvalidArgument, ArgumentName & " is missing.")
            If Not HasDriveRoot(ImagePath) Then Throw PathNotAllowed("Only full paths in local drives are allowed, such as C:\images\install.wim.")
            Dim fullPath As String
            Try
                fullPath = Path.GetFullPath(ImagePath)
            Catch ex As Exception
                Throw New McpException(McpErrorCodes.InvalidArgument, ArgumentName & " is not valid.")
            End Try
            ' GetFullPath turns device names, such as CON, into device paths. A second colon opens an alternate stream
            If Not HasDriveRoot(fullPath) OrElse fullPath.IndexOf(":"c, 2) >= 0 Then Throw PathNotAllowed("Only full paths in local drives are allowed, such as C:\images\install.wim.")
            Return fullPath
        End Function

        ''' <summary>
        ''' Gets the full path of a folder with the files of features or capabilities
        ''' </summary>
        ''' <remarks>
        ''' The client must be able to read it, so it can't use DISMTools to read other folders. The files can still change before DISM reads them,
        ''' but DISM checks their signatures. Throws an McpException with invalid_argument, path_not_allowed or file_unreadable
        ''' </remarks>
        Public Shared Function GetLocalFolder(FolderPath As String, RunAsClient As Action(Of Action)) As String
            Dim fullPath As String = GetFullLocalPath(FolderPath, "source").TrimEnd("\"c)
            Dim failure As Exception = Nothing
            RunAsClient(Sub()
                            Try
                                CheckDrive(fullPath)
                                ' Also fails when it is a file, or when the client can't list it
                                Directory.GetFileSystemEntries(fullPath)
                            Catch ex As Exception
                                failure = ex
                            End Try
                        End Sub)
            If failure Is Nothing Then Return fullPath
            If TypeOf failure Is McpException Then Throw failure
            Throw New McpException(McpErrorCodes.FileUnreadable, "source is not a folder that you can read.")
        End Function

        Private Shared Function HasDriveRoot(FilePath As String) As Boolean
            If FilePath.Length < 4 OrElse FilePath(1) <> ":"c OrElse (FilePath(2) <> "\"c AndAlso FilePath(2) <> "/"c) Then Return False
            Dim drive As Char = Char.ToUpperInvariant(FilePath(0))
            Return drive >= "A"c AndAlso drive <= "Z"c
        End Function

        Friend Shared Sub CheckDrive(FullPath As String)
            Dim driveType As DriveType = New DriveInfo(FullPath.Substring(0, 1)).DriveType
            If driveType = DriveType.Network Then Throw PathNotAllowed("Network drives are not allowed.")
        End Sub

        Private Shared Function PathNotAllowed(Message As String) As McpException
            Return New McpException(McpErrorCodes.PathNotAllowed, Message)
        End Function

        Private Shared Function GetFailureMessage(Failure As Exception) As String
            If TypeOf Failure Is FileNotFoundException Then Return "The file does not exist, or you do not have permission to read it."
            Dim windowsError As Win32Exception = TryCast(Failure, Win32Exception)
            If windowsError IsNot Nothing Then Return "The file could not be opened as a Windows image. Windows error " & windowsError.NativeErrorCode & ": " & windowsError.Message
            Return "The file could not be read as a Windows image."
        End Function

        Private Shared Function CreateResult(FileInfo As WimFileInfo) As McpImageFile
            Return New McpImageFile() With {
                .Path = FileInfo.Path,
                .Compression = FileInfo.Compression,
                .PartNumber = FileInfo.PartNumber,
                .TotalParts = FileInfo.TotalParts,
                .BootIndex = FileInfo.BootIndex,
                .TotalBytes = NullIfZero(FileInfo.TotalBytes),
                .Images = FileInfo.Images.Select(Function(image) CreateImage(image)).ToList()
            }
        End Function

        Private Shared Function CreateImage(Image As WimImageInfo) As McpFileImage
            Dim imageVersion As Version = Nothing
            Dim hasVersion As Boolean = Version.TryParse(Image.Version, imageVersion)
            Return New McpFileImage() With {
                .Index = Image.Index,
                .Name = NullIfEmpty(Image.Name),
                .Description = NullIfEmpty(Image.Description),
                .Edition = NullIfEmpty(Image.EditionId),
                .InstallationType = NullIfEmpty(Image.InstallationType),
                .Architecture = GetArchitecture(Image.Architecture),
                .Version = If(hasVersion, imageVersion.ToString(), Nothing),
                .Languages = Image.Languages,
                .DefaultLanguage = NullIfEmpty(Image.DefaultLanguage),
                .TotalBytes = NullIfZero(Image.TotalBytes),
                .FileCount = NullIfZero(Image.FileCount),
                .DirectoryCount = NullIfZero(Image.DirectoryCount),
                .Created = Image.CreationTimeUtc,
                .Modified = Image.LastModificationTimeUtc
            }
        End Function

        ''' <summary>
        ''' Converts the architecture names of WimReader to the ones of McpEnumNames
        ''' </summary>
        Private Shared Function GetArchitecture(Architecture As String) As String
            Select Case Architecture
                Case "x86", "x64" : Return Architecture
                Case "ARM" : Return "arm"
                Case "ARM64" : Return "arm64"
                Case "IA64" : Return "ia64"
            End Select
            ' Images that do not have Windows have no architecture
            Return If(String.IsNullOrEmpty(Architecture), Nothing, "unknown")
        End Function

        Private Shared Function NullIfEmpty(Text As String) As String
            Return If(String.IsNullOrEmpty(Text), Nothing, Text)
        End Function

        Private Shared Function NullIfZero(Number As Long) As Nullable(Of Long)
            If Number = 0 Then Return Nothing
            Return Number
        End Function

    End Class

End Namespace
