Option Strict On

Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Text
Imports DISMTools.Elements
Imports Microsoft.Win32.SafeHandles

Namespace Utilities.Mcp

    ''' <summary>
    ''' A file that a client wants to add to the image
    ''' </summary>
    Public Class McpPlanFile

        ''' <summary>
        ''' The full path of the file, without links
        ''' </summary>
        Public Property Path As String

        ''' <summary>
        ''' The version of a driver. Nothing if it does not say it
        ''' </summary>
        Public Property DriverVersion As String

        ''' <summary>
        ''' Whether a driver has a valid signature
        ''' </summary>
        Public Property IsSigned As Boolean

        ''' <summary>
        ''' The identity of an AppX package. Nothing until it is needed, or when it can't be read
        ''' </summary>
        Public Property Identity As AppxManifestInfo

    End Class

    ''' <summary>
    ''' The files that a plan adds to the image
    ''' </summary>
    ''' <remarks>
    ''' They are opened with the permissions of the client, so it can't use DISMTools to read files that it can't read by itself. They stay open
    ''' until the plan ends, so nobody can write to them, or replace them, after the user has seen the plan
    ''' </remarks>
    Public NotInheritable Class McpPlanFiles
        Implements IDisposable

        ''' <summary>
        ''' How many files can be kept open for a plan. Drivers can have many
        ''' </summary>
        Private Const MaxFiles As Integer = 5000

        ''' <summary>
        ''' The longest information file of a driver that is read, in bytes
        ''' </summary>
        Private Const MaxInfLength As Long = 16777216

        Private NotInheritable Class NativeMethods

            <StructLayout(LayoutKind.Sequential, CharSet:=CharSet.Unicode)>
            Public Structure SP_INF_SIGNER_INFO
                Public cbSize As UInteger
                <MarshalAs(UnmanagedType.ByValTStr, SizeConst:=260)>
                Public CatalogFile As String
                <MarshalAs(UnmanagedType.ByValTStr, SizeConst:=260)>
                Public DigitalSigner As String
                <MarshalAs(UnmanagedType.ByValTStr, SizeConst:=260)>
                Public DigitalSignerVersion As String
            End Structure

            ' The driver is signed by its publisher, and not by Microsoft. Whether Windows trusts the publisher is another matter
            Public Const ERROR_AUTHENTICODE_TRUSTED_PUBLISHER As Integer = &HE0000241
            Public Const ERROR_AUTHENTICODE_TRUST_NOT_ESTABLISHED As Integer = &HE0000242

            <DllImport("setupapi.dll", CharSet:=CharSet.Unicode, SetLastError:=True)>
            Public Shared Function SetupVerifyInfFile(InfName As String, AltPlatformInfo As IntPtr, ByRef InfSignerInfo As SP_INF_SIGNER_INFO) As <MarshalAs(UnmanagedType.Bool)> Boolean
            End Function

            <DllImport("kernel32.dll", CharSet:=CharSet.Unicode, SetLastError:=True)>
            Public Shared Function GetFinalPathNameByHandle(hFile As SafeFileHandle, lpszFilePath As StringBuilder, cchFilePath As UInteger, dwFlags As UInteger) As UInteger
            End Function

            Private Sub New()
            End Sub

        End Class

        Private ReadOnly SyncRoot As New Object()
        Private ReadOnly Streams As New List(Of FileStream)
        ''' <summary>
        ''' The folders of the drivers, and how many files each one has
        ''' </summary>
        Private ReadOnly DriverFolders As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)

        ''' <summary>
        ''' Opens a file, and keeps it open
        ''' </summary>
        ''' <param name="FilePath">The full path that the client sent</param>
        ''' <param name="ArgumentName">The field that has the path</param>
        ''' <param name="Extensions">The extensions that the file can have</param>
        ''' <param name="RunAsClient">Runs an action with the permissions of the MCP client</param>
        ''' <remarks>Throws an McpException with invalid_argument, path_not_allowed or file_unreadable</remarks>
        Public Function Open(FilePath As String, ArgumentName As String, Extensions As String(), RunAsClient As Action(Of Action)) As McpPlanFile
            Dim fullPath As String = McpImageFileReader.GetFullLocalPath(McpServerOptions.ExpandUserProfile(FilePath), ArgumentName)
            CheckExtension(fullPath, ArgumentName, Extensions)
            Dim finalPath As String = Nothing
            RunForClient(Sub()
                             McpImageFileReader.CheckDrive(fullPath)
                             finalPath = GetFinalPath(KeepOpen(fullPath))
                         End Sub, Path.GetFileName(fullPath) & " does not exist, you can't read it, or another program is writing to it.", RunAsClient)
            ' A link can lead to another drive, or to a file of another kind
            If finalPath Is Nothing Then Throw New McpException(McpErrorCodes.PathNotAllowed, "Only files in local drives are allowed.")
            finalPath = McpImageFileReader.GetFullLocalPath(finalPath, ArgumentName)
            CheckExtension(finalPath, ArgumentName, Extensions)
            Return New McpPlanFile() With {.Path = finalPath}
        End Function

        ''' <summary>
        ''' Opens the information file of a driver, and the rest of the files in its folder
        ''' </summary>
        ''' <remarks>See Open</remarks>
        Public Function OpenDriver(FilePath As String, ArgumentName As String, RunAsClient As Action(Of Action)) As McpPlanFile
            Dim driverFile As McpPlanFile = Open(FilePath, ArgumentName, New String() {".inf"}, RunAsClient)
            Dim folder As String = Path.GetDirectoryName(driverFile.Path)
            If Not DriverFolders.ContainsKey(folder) Then
                RunForClient(Sub()
                                 Dim folderFiles As List(Of String) = GetFolderFiles(folder)
                                 For Each folderFile As String In folderFiles
                                     KeepOpen(folderFile)
                                 Next
                                 DriverFolders(folder) = folderFiles.Count
                             End Sub, "Some files in the folder of " & Path.GetFileName(driverFile.Path) & " can't be read, or another program is writing to them.", RunAsClient)
            End If
            driverFile.DriverVersion = GetDriverVersion(driverFile.Path)
            driverFile.IsSigned = HasSignature(driverFile.Path)
            Return driverFile
        End Function

        Private Shared Sub CheckExtension(FilePath As String, ArgumentName As String, Extensions As String())
            If Not Extensions.Contains(Path.GetExtension(FilePath).ToLowerInvariant()) Then
                Throw New McpException(McpErrorCodes.InvalidArgument, ArgumentName & " must have files with one of these extensions: " & String.Join(", ", Extensions) & ".")
            End If
        End Sub

        ''' <summary>
        ''' Runs an action with the permissions of the client. Do not log anything in it, as the client may not have access to the log
        ''' </summary>
        Private Shared Sub RunForClient(Action As Action, FailureMessage As String, RunAsClient As Action(Of Action))
            Dim failure As Exception = Nothing
            RunAsClient(Sub()
                            Try
                                Action()
                            Catch ex As Exception
                                failure = ex
                            End Try
                        End Sub)
            If failure Is Nothing Then Exit Sub
            If TypeOf failure Is McpException Then Throw failure
            DynaLog.LogMessage("Could not open a file for an MCP client. Error message: " & failure.Message)
            Throw New McpException(McpErrorCodes.FileUnreadable, FailureMessage)
        End Sub

        Private Function KeepOpen(FilePath As String) As FileStream
            If Streams.Count >= MaxFiles Then Throw TooManyFiles()
            ' Others can still read it, like DISM
            Dim stream As New FileStream(FilePath, FileMode.Open, FileAccess.Read, FileShare.Read, 1)
            Streams.Add(stream)
            Return stream
        End Function

        Private Shared Function GetFolderFiles(Folder As String) As List(Of String)
            Dim files As New List(Of String)
            Dim pending As New Stack(Of String)
            pending.Push(Folder)
            While pending.Count > 0
                Dim current As String = pending.Pop()
                files.AddRange(Directory.GetFiles(current))
                If files.Count > MaxFiles Then Throw TooManyFiles()
                For Each subfolder As String In Directory.GetDirectories(current)
                    ' A link could lead to its own parent
                    If (File.GetAttributes(subfolder) And FileAttributes.ReparsePoint) = 0 Then pending.Push(subfolder)
                Next
            End While
            Return files
        End Function

        Private Shared Function TooManyFiles() As McpException
            Return New McpException(McpErrorCodes.InvalidArgument, "There are too many files. Leave each driver in a folder of its own, or propose fewer drivers.")
        End Function

        ''' <summary>
        ''' Whether the folders of the drivers have other files now. The ones they had can't change, but new ones can appear, and a driver that is not
        ''' signed could use them
        ''' </summary>
        Public Function HasNewFiles() As Boolean
            Try
                Return DriverFolders.Any(Function(folder) GetFolderFiles(folder.Key).Count <> folder.Value)
            Catch ex As Exception
                DynaLog.LogMessage("Could not check the folder of a driver. Error message: " & ex.Message)
                Return True
            End Try
        End Function

        ''' <summary>
        ''' Gets where a file really is
        ''' </summary>
        ''' <returns>The path, or Nothing when it is not in a drive with a letter</returns>
        ''' <remarks>If the path had a link, the link could be changed later to lead to another file, even while this one is open</remarks>
        Private Shared Function GetFinalPath(Stream As FileStream) As String
            Const Prefix As String = "\\?\"
            Dim buffer As New StringBuilder(32768)
            Dim length As UInteger = NativeMethods.GetFinalPathNameByHandle(Stream.SafeFileHandle, buffer, CUInt(buffer.Capacity), 0)
            If length = 0 OrElse length >= buffer.Capacity Then Return Nothing
            Dim finalPath As String = buffer.ToString()
            If finalPath.StartsWith(Prefix, StringComparison.Ordinal) Then finalPath = finalPath.Substring(Prefix.Length)
            Return If(finalPath.Length > 3 AndAlso finalPath(1) = ":"c, finalPath, Nothing)
        End Function

        ''' <summary>
        ''' Reads the version of a driver from its information file (DriverVer=date,version)
        ''' </summary>
        Private Shared Function GetDriverVersion(InfFile As String) As String
            Try
                If New FileInfo(InfFile).Length > MaxInfLength Then Return Nothing
                Dim isVersionSection As Boolean = False
                For Each line As String In File.ReadLines(InfFile, Encoding.Default)
                    Dim content As String = line.Split(";"c)(0).Trim()
                    If content.StartsWith("[", StringComparison.Ordinal) Then
                        isVersionSection = content.Equals("[Version]", StringComparison.OrdinalIgnoreCase)
                    ElseIf isVersionSection AndAlso content.IndexOf("="c) > 0 AndAlso content.Split("="c)(0).Trim().Equals("DriverVer", StringComparison.OrdinalIgnoreCase) Then
                        Dim parts As String() = content.Split("="c)(1).Split(","c)
                        Dim driverVersion As Version = Nothing
                        If parts.Length > 1 AndAlso Version.TryParse(parts(1).Trim(), driverVersion) Then Return driverVersion.ToString()
                        Return Nothing
                    End If
                Next
            Catch ex As Exception
                DynaLog.LogMessage("Could not read the version of a driver. Error message: " & ex.Message)
            End Try
            Return Nothing
        End Function

        Private Shared Function HasSignature(InfFile As String) As Boolean
            Try
                Dim signer As New NativeMethods.SP_INF_SIGNER_INFO()
                signer.cbSize = CUInt(Marshal.SizeOf(signer))
                If NativeMethods.SetupVerifyInfFile(InfFile, IntPtr.Zero, signer) Then Return True
                Dim errorCode As Integer = Marshal.GetLastWin32Error()
                DynaLog.LogMessage("Signature of a driver: error " & Hex(errorCode))
                Return errorCode = NativeMethods.ERROR_AUTHENTICODE_TRUSTED_PUBLISHER OrElse errorCode = NativeMethods.ERROR_AUTHENTICODE_TRUST_NOT_ESTABLISHED
            Catch ex As Exception
                DynaLog.LogMessage("Could not check the signature of a driver. Error message: " & ex.Message)
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Closes the files. It can be called more than once
        ''' </summary>
        Public Sub Dispose() Implements IDisposable.Dispose
            SyncLock SyncRoot
                For Each stream As FileStream In Streams
                    stream.Dispose()
                Next
                Streams.Clear()
            End SyncLock
        End Sub

    End Class

End Namespace
