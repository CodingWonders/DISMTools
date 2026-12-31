Imports System.ComponentModel
Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Security.AccessControl
Imports System.Security.Principal
Imports System.ServiceProcess
Imports System.Threading
Imports Microsoft.Win32
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq
Imports SdsManager.Controls
Imports System.Text
Imports System.Text.RegularExpressions

Namespace Services

    ''' <summary>What to move, and where.</summary>
    Public NotInheritable Class RootMoveOptions
        ''' <summary>The deployment root (SDSREMINST) the server uses now.</summary>
        Public Property CurrentRoot As String
        ''' <summary>The new deployment root: a folder that does not exist yet, or an empty one.</summary>
        Public Property NewRoot As String
        ''' <summary>The appsettings.json of the SDS server.</summary>
        Public Property SettingsFile As String
        ''' <summary>After a copy to another volume: delete the old folder once the server works from the new one.</summary>
        Public Property DeleteOldFolder As Boolean
    End Class

    ''' <summary>Whether a folder can be the new deployment root.</summary>
    Public NotInheritable Class RootMoveCheck
        ''' <summary>Why the folder cannot be used; Nothing when it can.</summary>
        Public Property Problem As String
        ''' <summary>Something to know that does not prevent the move; Nothing when there is nothing.</summary>
        Public Property Warning As String
        ''' <summary>The full path of the new root.</summary>
        Public Property NewRoot As String
        ''' <summary>True when the folder is only renamed; False when everything is copied to another volume.</summary>
        Public Property SameVolume As Boolean
        Public Property FreeBytes As Long
    End Class

    ''' <summary>Size of a folder tree.</summary>
    Public NotInheritable Class FolderSize
        Public Property Bytes As Long
        Public Property Files As Integer
        ''' <summary>The first junction or folder link found in the tree, Nothing when there is none.</summary>
        Public Property Link As String
    End Class

    ''' <summary>A network share, with what is needed to create it again for another folder.</summary>
    Public NotInheritable Class NetworkShare
        Public Property Name As String
        Public Property Path As String
        Public Property Type As UInteger
        Public Property Remark As String
        Public Property MaxUses As Integer
        Public Property CurrentUses As Integer
        ''' <summary>Share permissions (self-relative security descriptor), Nothing when the share has none.</summary>
        Public Property Security As Byte()
        ''' <summary>Caching, access based enumeration and encryption (SHI1005 flags).</summary>
        Public Property Flags As Integer
    End Class

    ''' <summary>The move failed. The message tells whether everything was put back.</summary>
    Public NotInheritable Class RootMoveException
        Inherits Exception

        Private ReadOnly m_restored As Boolean

        Public Sub New(message As String, restored As Boolean, inner As Exception)
            MyBase.New(message, inner)
            m_restored = restored
        End Sub

        ''' <summary>True when the server is back in the state it had before the move.</summary>
        Public ReadOnly Property Restored As Boolean
            Get
                Return m_restored
            End Get
        End Property
    End Class

    ''' <summary>
    ''' Moves the deployment root (SDSREMINST) of the SDS server on this computer to another folder:
    ''' the files with their permissions, the network shares, the paths in appsettings.json and
    ''' SharpPXE.ini, and the SharpPXE service. SDS and SharpPXE are stopped meanwhile. Every step
    ''' records how to undo it, so a move that fails or is cancelled leaves the server as it was.
    ''' </summary>
    ''' <remarks>
    ''' The files must be in place before SDS starts with the new root: at startup it marks images
    ''' without files as missing. It also never changes a share that exists, so shares are
    ''' recreated here. The members that touch services and shares are overridable, so the rest can
    ''' be tested on a computer that is not an SDS server.
    ''' </remarks>
    Public Class DeploymentRootMover

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("DeploymentRootMover")

        ''' <summary>Free space left on the target volume after the copy.</summary>
        Private Const SpareBytes As Long = 512L * 1024 * 1024

        ''' <summary>How long the server gets to answer with the new root.</summary>
        Private Shared ReadOnly StartTimeout As TimeSpan = TimeSpan.FromMinutes(3)

        Private ReadOnly m_options As RootMoveOptions
        Private ReadOnly m_readRoot As Func(Of Task(Of String))
        Private ReadOnly m_log As Action(Of String)
        Private ReadOnly m_progress As IProgress(Of ServerPrepProgress)
        Private ReadOnly m_undo As New Stack(Of KeyValuePair(Of String, Action))()
        Private ReadOnly m_warnings As New List(Of String)()
        Private m_token As CancellationToken
        Private m_sameVolume As Boolean
        Private m_lastPercent As Integer = -1
        Private m_lastDetail As String

        ''' <param name="readRoot">Asks the running server for its deployment root.</param>
        Public Sub New(options As RootMoveOptions, readRoot As Func(Of Task(Of String)), log As Action(Of String), progress As IProgress(Of ServerPrepProgress))
            m_options = options
            m_readRoot = readRoot
            m_log = log
            m_progress = progress
        End Sub

        ''' <summary>What did not work after the move itself succeeded, such as deleting the old folder.</summary>
        Public ReadOnly Property Warnings As List(Of String)
            Get
                Return m_warnings
            End Get
        End Property

#Region "Checks"

        ''' <summary>
        ''' Checks a new location. <paramref name="size"/> is the size of the current root, or
        ''' Nothing while it is still being measured (free space is then not compared).
        ''' </summary>
        Public Shared Function Check(currentRoot As String, newRoot As String, settingsFile As String, dataFolder As String, size As FolderSize) As RootMoveCheck
            Dim result As New RootMoveCheck()
            Try
                CheckLocation(result, currentRoot, newRoot, settingsFile, dataFolder, size)
            Catch ex As Exception When TypeOf ex Is ArgumentException OrElse TypeOf ex Is NotSupportedException OrElse TypeOf ex Is IOException OrElse
                                       TypeOf ex Is UnauthorizedAccessException OrElse TypeOf ex Is Win32Exception
                result.Problem = Loc.Format("FolderCannotUsed.Label", ex.Message)
            End Try
            Return result
        End Function

        Private Shared Sub CheckLocation(result As RootMoveCheck, currentRoot As String, newRoot As String, settingsFile As String, dataFolder As String, size As FolderSize)
            newRoot = If(newRoot, "").Trim()
            If Not Regex.IsMatch(newRoot, "^[A-Za-z]:[\\/]") Then
                result.Problem = Loc("EnterFullLocalPathExample.Message")
                Exit Sub
            End If
            newRoot = Normalize(newRoot)
            currentRoot = Normalize(currentRoot)
            result.NewRoot = newRoot

            If newRoot.Length <= 3 Then
                result.Problem = Loc("SDSREMINSTNeedsFolderOwnNot.Message")
            ElseIf String.Equals(newRoot, currentRoot, StringComparison.OrdinalIgnoreCase) Then
                result.Problem = Loc("CurrentLocation.Message")
            ElseIf IsInside(newRoot, currentRoot) OrElse IsInside(currentRoot, newRoot) Then
                result.Problem = Loc("NewFolderCurrentOneCannot.Message")
            ElseIf IsInside(newRoot, Environment.GetFolderPath(Environment.SpecialFolder.Windows)) Then
                result.Problem = Loc("SDSREMINSTCannotWindowsFolder.Message")
            ElseIf File.Exists(newRoot) Then
                result.Problem = Loc("ThereFileName.Message")
            ElseIf Directory.Exists(newRoot) AndAlso Directory.EnumerateFileSystemEntries(newRoot).Any() Then
                result.Problem = Loc("FolderNotEmptyChooseNew.Message")
            ElseIf (File.GetAttributes(currentRoot) And FileAttributes.ReparsePoint) <> 0 Then
                result.Problem = Loc.Format("CurrentFolderLinkAnotherFolder.Message", currentRoot)
            End If
            If result.Problem IsNot Nothing Then Exit Sub

            Dim programs As String = Path.GetDirectoryName(Path.GetFullPath(settingsFile))
            If IsInside(programs, currentRoot) Then
                result.Problem = Loc.Format("SDSServerProgramsAreCurrent.Message", programs)
                Exit Sub
            End If
            If Overlaps(newRoot, programs) Then
                result.Problem = Loc("KeepSDSREMINSTApartSDSServer.Message")
                Exit Sub
            End If
            If Not String.IsNullOrWhiteSpace(dataFolder) Then
                Dim data As String = Normalize(Environment.ExpandEnvironmentVariables(dataFolder))
                If Overlaps(newRoot, data) Then
                    result.Problem = Loc("KeepSDSREMINSTApartSDSData.Message")
                    Exit Sub
                End If
            End If

            Dim volume As String = VolumeOf(newRoot)
            If Not Directory.Exists(volume) Then
                result.Problem = Loc.Format("VolumeNotAvailable.Message", volume.TrimEnd("\"c))
                Exit Sub
            End If
            If GetDriveType(volume) <> DRIVE_FIXED OrElse Not String.Equals(FileSystemOf(volume), "NTFS", StringComparison.OrdinalIgnoreCase) Then
                result.Problem = Loc.Format("NotLocalNTFSVolumeSDSREMINST.Message", volume.TrimEnd("\"c))
                Exit Sub
            End If

            Dim available As ULong = 0
            Dim total As ULong = 0
            Dim free As ULong = 0
            If Not GetDiskFreeSpaceEx(volume, available, total, free) Then Throw New Win32Exception()
            result.FreeBytes = CLng(available)
            result.SameVolume = String.Equals(volume, VolumeOf(currentRoot), StringComparison.OrdinalIgnoreCase)
            If result.SameVolume OrElse size Is Nothing Then Exit Sub

            If size.Link IsNot Nothing Then
                result.Problem = Loc.Format("LinkAnotherFolderWhichCannot.Message", size.Link)
            ElseIf result.FreeBytes < size.Bytes + SpareBytes Then
                result.Problem = Loc.Format("VolumeDoesNotHaveEnough.Message", volume.TrimEnd("\"c), FormatSize(size.Bytes + SpareBytes), FormatSize(result.FreeBytes))
            ElseIf String.Equals(volume.TrimEnd("\"c), ServerPreparer.SystemDrive(), StringComparison.OrdinalIgnoreCase) Then
                result.Warning = Loc("WindowsVolumeImagesGrowQuickly.Message")
            End If
        End Sub

        ''' <summary>Files and bytes in a folder tree. Links to other folders are reported, not followed.</summary>
        Public Shared Function Measure(folder As String, token As CancellationToken) As FolderSize
            Dim result As New FolderSize()
            MeasureTree(New DirectoryInfo(LongPath(folder)), result, token)
            Return result
        End Function

        Private Shared Sub MeasureTree(folder As DirectoryInfo, result As FolderSize, token As CancellationToken)
            For Each entry As FileSystemInfo In folder.EnumerateFileSystemInfos()
                token.ThrowIfCancellationRequested()
                Dim child As DirectoryInfo = TryCast(entry, DirectoryInfo)
                If child Is Nothing Then
                    result.Files += 1
                    result.Bytes += DirectCast(entry, FileInfo).Length
                ElseIf (child.Attributes And FileAttributes.ReparsePoint) <> 0 Then
                    If result.Link Is Nothing Then result.Link = ShortPath(child.FullName)
                Else
                    MeasureTree(child, result, token)
                End If
            Next
        End Sub

        ''' <summary>Connections open now to the shares of the deployment root.</summary>
        Public Shared Function CountShareConnections(root As String) As Integer
            Return ReadAllShares().Where(Function(s As NetworkShare) IsSameOrInside(s.Path, root)).Sum(Function(s As NetworkShare) s.CurrentUses)
        End Function

#End Region

#Region "Run"

        ''' <summary>
        ''' Moves the root. When a step fails, what was done is undone and
        ''' <see cref="RootMoveException"/> is thrown; when the user cancelled and everything was put
        ''' back, <see cref="OperationCanceledException"/>.
        ''' </summary>
        Public Async Function RunAsync(token As CancellationToken) As Task
            m_token = token
            m_options.CurrentRoot = Normalize(m_options.CurrentRoot)
            m_options.NewRoot = Normalize(m_options.NewRoot)

            Dim failure As Exception = Nothing
            Try
                m_sameVolume = CanRename()
                Await RunStepAsync(Loc("StoppingSharpPXESDS.Label"), 0, AddressOf StopStep)
                Await RunStepAsync(Loc("ClosingNetworkShares.Label"), 4, AddressOf CloseSharesStep)
                If m_sameVolume Then
                    Await RunStepAsync(Loc("MovingFolder.Label"), 6, AddressOf RenameStep)
                Else
                    Await RunStepAsync(Loc("CopyingFiles.Label"), 6, AddressOf CopyStep)
                End If
                Await RunStepAsync(Loc("ChangingPathsSettings.Message"), 86, AddressOf SettingsStep)
                Await RunStepAsync(Loc("ChangingSharpPXEService.Label"), 88, AddressOf ServiceStep)
                Await RunStepAsync(Loc("SharingNewFolders.Label"), 89, AddressOf OpenSharesStep)
                Await RunStepAsync(Loc("StartingSDS.Label"), 90, AddressOf StartServerStep)
                Await VerifyAsync()
                Await RunStepAsync(Loc("StartingSharpPXE.Label"), 96, AddressOf StartPxeStep)
            Catch ex As Exception
                failure = ex
            End Try

            If failure IsNot Nothing Then
                Dim restored As Boolean = Await Task.Run(Function() Rollback(failure))
                If restored AndAlso TypeOf failure Is OperationCanceledException Then Throw New OperationCanceledException()
                Dim reason As String = If(TypeOf failure Is OperationCanceledException, Loc("MoveWasCancelled.Message"), failure.Message.TrimEnd().TrimEnd("."c) & ".")
                Throw New RootMoveException(reason & " " & If(restored,
                    Loc("ServerWasPutBackAs.Message"),
                    Loc("SomeChangesCouldNotUndone.Message")), restored, failure)
            End If

            ' From here on the server works from the new folder: problems are only reported.
            m_undo.Clear()
            If Not m_sameVolume Then
                If m_options.DeleteOldFolder Then
                    Await Task.Run(AddressOf DeleteOldFolder)
                Else
                    Log("")
                    Log(Loc.Format("OldFolderWasKept.Label", m_options.CurrentRoot))
                End If
            End If
            Report(100, Nothing)
        End Function

        Private Async Function RunStepAsync(title As String, percent As Integer, work As Action) As Task
            m_token.ThrowIfCancellationRequested()
            Log("")
            Log("== " & title)
            Report(percent, title)
            Await Task.Run(work)
        End Function

        ''' <summary>Undoes the finished steps, last one first. Returns False when one of them could not be undone.</summary>
        Private Function Rollback(failure As Exception) As Boolean
            Log("")
            Log(If(TypeOf failure Is OperationCanceledException, Loc("Cancelled.Message"), Loc.Format("FAILED.Label", failure.Message)))
            If m_undo.Count = 0 Then Return True
            Log(Loc("PuttingEverythingBack.Label"))
            Dim restored As Boolean = True
            While m_undo.Count > 0
                Dim undo As KeyValuePair(Of String, Action) = m_undo.Pop()
                Report(Math.Max(0, m_lastPercent), undo.Key)
                Log("  " & undo.Key)
                Try
                    undo.Value.Invoke()
                Catch ex As Exception
                    restored = False
                    Log(Loc.Format("CouldNotDo.Label", ex.Message))
                End Try
            End While
            Return restored
        End Function

        Private Sub OnUndo(description As String, action As Action)
            m_undo.Push(New KeyValuePair(Of String, Action)(description, action))
        End Sub

        Protected Sub Log(line As String)
            m_log(line)
        End Sub

        Private Sub Report(percent As Integer, detail As String)
            If percent = m_lastPercent AndAlso String.Equals(detail, m_lastDetail, StringComparison.Ordinal) Then Exit Sub
            m_lastPercent = percent
            m_lastDetail = detail
            m_progress.Report(New ServerPrepProgress With {.Percent = percent, .Detail = detail})
        End Sub

        Private Sub StopStep()
            FindPrograms()
            OnUndo(Loc("StartingWhatRanBefore.Label"), Sub() StartPrograms(False, True, True))
            StopPrograms()
        End Sub

        Private Sub CloseSharesStep()
            m_shares = ReadShares().Where(Function(s As NetworkShare) IsSameOrInside(s.Path, m_options.CurrentRoot)).ToList()
            If m_shares.Count = 0 Then Log(Loc("NoShareUsesCurrentFolder.Message"))
            For Each item As NetworkShare In m_shares
                Dim share As NetworkShare = item
                RemoveShare(share.Name)
                OnUndo(Loc.Format("SharingAs.Label", share.Path, share.Name), Sub() CreateShare(share, share.Path))
                Log(String.Format("  {0} ({1})", share.Name, share.Path))
            Next
        End Sub

        Private Sub OpenSharesStep()
            For Each item As NetworkShare In m_shares
                Dim share As NetworkShare = item
                Dim target As String = ReplaceRoot(share.Path, m_options.CurrentRoot, m_options.NewRoot)
                CreateShare(share, target)
                OnUndo(Loc.Format("ClosingShare.Label", share.Name), Sub() RemoveShare(share.Name))
                Log(String.Format("  {0} -> {1}", share.Name, target))
            Next
        End Sub

        Private Sub StartServerStep()
            OnUndo(Loc("StoppingSDSSharpPXE.Label"), AddressOf StopPrograms)
            StartPrograms(True, True, False)
        End Sub

        Private Sub StartPxeStep()
            StartPrograms(True, False, True)
        End Sub

        ''' <summary>Waits until the server answers, and checks that it uses the new root.</summary>
        Private Async Function VerifyAsync() As Task
            Log(Loc("WaitingServerAnswer.Message"))
            Report(92, Loc("WaitingSDSServerAnswer.Message"))
            Dim deadline As DateTime = DateTime.UtcNow.Add(StartTimeout)
            Dim root As String = Nothing
            Dim lastError As String = Nothing
            Do
                m_token.ThrowIfCancellationRequested()
                Try
                    root = Await m_readRoot()
                Catch ex As Exception
                    lastError = ex.Message
                End Try
                If root IsNot Nothing Then Exit Do
                If DateTime.UtcNow > deadline Then Throw New TimeoutException(Loc.Format("SDSServerDidNotAnswer.Message", StartTimeout.TotalMinutes, lastError))
                Await Task.Delay(2000, m_token)
            Loop
            If Not String.Equals(Normalize(root), m_options.NewRoot, StringComparison.OrdinalIgnoreCase) Then
                Throw New InvalidOperationException(Loc.Format("ServerStartedButUsesInstead.Message", root))
            End If
            Log(Loc.Format("ServerUses.Label", root))
        End Function

#End Region

#Region "Files"

        ''' <summary>True when the folder can be renamed to its new place instead of copied.</summary>
        Protected Overridable Function CanRename() As Boolean
            Return String.Equals(VolumeOf(m_options.CurrentRoot), VolumeOf(m_options.NewRoot), StringComparison.OrdinalIgnoreCase)
        End Function

        ''' <summary>Creates the parent folders of the new root, removing on undo those that were not there.</summary>
        Private Sub CreateParents()
            Dim missing As New Stack(Of String)()
            Dim parent As String = Path.GetDirectoryName(m_options.NewRoot)
            While parent IsNot Nothing AndAlso Not Directory.Exists(LongPath(parent))
                missing.Push(parent)
                parent = Path.GetDirectoryName(parent)
            End While
            While missing.Count > 0
                Dim folder As String = missing.Pop()
                Directory.CreateDirectory(LongPath(folder))
                OnUndo(Loc.Format("Removing.Label", folder), Sub() Directory.Delete(LongPath(folder), False))
            End While
        End Sub

        Private Sub RenameStep()
            Dim source As String = LongPath(m_options.CurrentRoot)
            Dim target As String = LongPath(m_options.NewRoot)
            CreateParents()
            If Directory.Exists(target) Then
                ' A rename needs a free name. Fails when the folder is not empty.
                Directory.Delete(target, False)
                OnUndo(Loc.Format("CreatingEmptyFolder.Label", m_options.NewRoot), Sub() Directory.CreateDirectory(target))
            End If
            Try
                Directory.Move(source, target)
            Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
                Throw New IOException(Loc.Format("CouldNotMovedProgramMay.Message", m_options.CurrentRoot, ex.Message), ex)
            End Try
            OnUndo(Loc.Format("MovingFolderBack.Label", m_options.CurrentRoot), Sub() Directory.Move(target, source))
            Log(String.Format("  {0} -> {1}", m_options.CurrentRoot, m_options.NewRoot))
        End Sub

        Private m_totalBytes As Long
        Private m_copiedBytes As Long
        Private m_copiedFiles As Integer

        Private Sub CopyStep()
            Dim size As FolderSize = Measure(m_options.CurrentRoot, m_token)
            If size.Link IsNot Nothing Then Throw New IOException(Loc.Format("LinkAnotherFolderWhichCannot2.Message", size.Link))
            m_totalBytes = size.Bytes
            m_copiedBytes = 0
            m_copiedFiles = 0
            Log(Loc.Format("FileS.Label", size.Files, FormatSize(size.Bytes)))

            CreateParents()
            Dim target As New DirectoryInfo(LongPath(m_options.NewRoot))
            If target.Exists Then
                If target.EnumerateFileSystemInfos().Any() Then Throw New IOException(Loc.Format("NotEmpty.Message", m_options.NewRoot))
                Dim previous As String = target.GetAccessControl(AccessControlSections.Access).GetSecurityDescriptorSddlForm(AccessControlSections.Access)
                OnUndo(Loc.Format("Emptying.Label", m_options.NewRoot),
                       Sub()
                           DeleteTree(target.FullName, True)
                           Dim security As New DirectorySecurity()
                           security.SetSecurityDescriptorSddlForm(previous, AccessControlSections.Access)
                           Directory.SetAccessControl(target.FullName, security)
                       End Sub)
            Else
                target.Create()
                OnUndo(Loc.Format("DeletingCopy.Label", m_options.NewRoot), Sub() DeleteTree(target.FullName, False))
            End If

            Dim source As New DirectoryInfo(LongPath(m_options.CurrentRoot))
            CopyRootAccess(source.FullName, target.FullName)
            CopyTree(source, target.FullName)

            Dim copied As FolderSize = Measure(m_options.NewRoot, m_token)
            If copied.Files <> size.Files OrElse copied.Bytes <> size.Bytes Then
                Throw New IOException(Loc.Format("CopyNotCompleteFileS.Message", copied.Files, copied.Bytes, size.Files, size.Bytes))
            End If
            Log(Loc("EveryFileWasCopiedSize.Message"))
        End Sub

        Private Sub CopyTree(source As DirectoryInfo, target As String)
            For Each file As FileInfo In source.EnumerateFiles()
                m_token.ThrowIfCancellationRequested()
                Dim destination As String = target & "\" & file.Name
                CopyOneFile(file, destination)
                CopyAccess(file.FullName, destination, False)
            Next
            For Each folder As DirectoryInfo In source.EnumerateDirectories()
                m_token.ThrowIfCancellationRequested()
                Dim destination As String = target & "\" & folder.Name
                Directory.CreateDirectory(destination)
                CopyTree(folder, destination)
                ' After the content: the permissions of the folder may not let us write in it.
                CopyAccess(folder.FullName, destination, True)
                Dim attributes As FileAttributes = folder.Attributes And (FileAttributes.Hidden Or FileAttributes.System Or FileAttributes.ReadOnly)
                If attributes <> 0 Then IO.File.SetAttributes(destination, attributes Or FileAttributes.Directory)
            Next
        End Sub

        Private Sub CopyOneFile(file As FileInfo, destination As String)
            Dim name As String = ShortPath(file.FullName).Substring(m_options.CurrentRoot.Length + 1)
            Dim before As Long = m_copiedBytes
            Dim routine As CopyProgressRoutine =
                Function(totalSize As Long, transferred As Long, streamSize As Long, streamTransferred As Long, streamNumber As Integer, reason As Integer, sourceHandle As IntPtr, targetHandle As IntPtr, data As IntPtr) As Integer
                    ReportCopy(before + transferred, name)
                    Return If(m_token.IsCancellationRequested, PROGRESS_CANCEL, PROGRESS_CONTINUE)
                End Function
            Dim cancel As Integer = 0
            If Not CopyFileEx(file.FullName, destination, routine, IntPtr.Zero, cancel, COPY_FILE_FAIL_IF_EXISTS) Then
                Dim code As Integer = Marshal.GetLastWin32Error()
                m_token.ThrowIfCancellationRequested()
                Throw New IOException(Loc.Format("CouldNotCopied.Label", ShortPath(file.FullName), New Win32Exception(code).Message))
            End If
            GC.KeepAlive(routine)
            m_copiedBytes = before + file.Length
            m_copiedFiles += 1
            ReportCopy(m_copiedBytes, name)
        End Sub

        Private Sub ReportCopy(bytes As Long, name As String)
            Dim fraction As Double = If(m_totalBytes > 0, Math.Min(1.0, bytes / CDbl(m_totalBytes)), 1.0)
            Report(6 + CInt(Math.Floor(fraction * 79)), Loc.Format("Of.Label", FormatSize(bytes), FormatSize(m_totalBytes), name))
        End Sub

        ''' <summary>
        ''' Gives the new root the permissions that apply to the old one, inherited ones included:
        ''' the volumes may have other permissions, and the move must not change who gets in.
        ''' </summary>
        Private Shared Sub CopyRootAccess(source As String, target As String)
            Dim security As DirectorySecurity = Directory.GetAccessControl(source, AccessControlSections.Access)
            If Not security.AreAccessRulesProtected Then security.SetAccessRuleProtection(True, True)
            Dim copy As New DirectorySecurity()
            copy.SetSecurityDescriptorSddlForm(security.GetSecurityDescriptorSddlForm(AccessControlSections.Access), AccessControlSections.Access)
            Directory.SetAccessControl(target, copy)
        End Sub

        ''' <summary>
        ''' Copies the permissions set on a file or folder itself: on images they are the user filter.
        ''' Without any, the copy already inherits the right ones from its folder.
        ''' </summary>
        Private Shared Sub CopyAccess(source As String, target As String, isFolder As Boolean)
            Dim security As FileSystemSecurity
            If isFolder Then
                security = Directory.GetAccessControl(source, AccessControlSections.Access)
            Else
                security = IO.File.GetAccessControl(source, AccessControlSections.Access)
            End If
            If Not security.AreAccessRulesProtected AndAlso security.GetAccessRules(True, False, GetType(SecurityIdentifier)).Count = 0 Then Exit Sub

            Dim sddl As String = security.GetSecurityDescriptorSddlForm(AccessControlSections.Access)
            If isFolder Then
                Dim copy As New DirectorySecurity()
                copy.SetSecurityDescriptorSddlForm(sddl, AccessControlSections.Access)
                Directory.SetAccessControl(target, copy)
            Else
                Dim copy As New FileSecurity()
                copy.SetSecurityDescriptorSddlForm(sddl, AccessControlSections.Access)
                IO.File.SetAccessControl(target, copy)
            End If
        End Sub

        ''' <summary>Deletes a folder tree, read-only files too. Links to other folders are removed, not followed.</summary>
        Private Shared Sub DeleteTree(folder As String, keepFolder As Boolean)
            For Each entry As FileSystemInfo In New DirectoryInfo(folder).GetFileSystemInfos()
                Dim child As DirectoryInfo = TryCast(entry, DirectoryInfo)
                If child Is Nothing Then
                    If (entry.Attributes And FileAttributes.ReadOnly) <> 0 Then entry.Attributes = FileAttributes.Normal
                    entry.Delete()
                ElseIf (child.Attributes And FileAttributes.ReparsePoint) <> 0 Then
                    child.Delete(False)
                Else
                    DeleteTree(child.FullName, False)
                End If
            Next
            If keepFolder Then Exit Sub
            Dim info As New DirectoryInfo(folder)
            If (info.Attributes And FileAttributes.ReadOnly) <> 0 Then info.Attributes = FileAttributes.Directory
            info.Delete(False)
        End Sub

        Private Sub DeleteOldFolder()
            Log("")
            Log(Loc("DeletingOldFolder.Label"))
            Report(98, Loc("DeletingOldFolder2.Label"))
            Try
                DeleteTree(LongPath(m_options.CurrentRoot), False)
                Log("  " & m_options.CurrentRoot)
            Catch ex As Exception
                Dim warning As String = Loc.Format("OldFolderCouldNotDeleted.Message", m_options.CurrentRoot, ex.Message)
                m_warnings.Add(warning)
                Log(Loc.Format("WARNING.Label", warning))
            End Try
        End Sub

#End Region

#Region "Settings"

        Private Sub SettingsStep()
            Dim file As String = m_options.SettingsFile
            Dim settings As JObject = JObject.Parse(IO.File.ReadAllText(file))
            Dim sds As JObject = TryCast(settings("Sds"), JObject)
            If sds Is Nothing Then
                sds = New JObject()
                settings("Sds") = sds
            End If
            ' SDS builds its root as <Volume>\SDSREMINST; anything else needs RootOverride.
            Dim volume As String = m_options.NewRoot.Substring(0, 2)
            sds("Volume") = volume
            If String.Equals(m_options.NewRoot, volume & "\" & ServerPreparer.RemoteInstallFolderName, StringComparison.OrdinalIgnoreCase) Then
                sds.Remove("RootOverride")
            Else
                sds("RootOverride") = m_options.NewRoot
            End If
            Dim data As String = CStr(sds("DataDirectory"))
            If Not String.IsNullOrWhiteSpace(data) Then sds("DataDirectory") = ReplaceRoot(data, m_options.CurrentRoot, m_options.NewRoot)
            RewriteFile(file, settings.ToString(Formatting.Indented))

            Dim ini As String = Path.Combine(m_options.NewRoot, "PXECORE", ServerHost.PxeConfigFileName)
            If IO.File.Exists(ini) Then
                Dim text As String = IO.File.ReadAllText(ini)
                Dim changed As String = ReplaceRoot(text, m_options.CurrentRoot, m_options.NewRoot)
                If changed <> text Then RewriteFile(ini, changed)
            End If
        End Sub

        Private Sub RewriteFile(file As String, text As String)
            Dim previous As Byte() = IO.File.ReadAllBytes(file)
            OnUndo(Loc.Format("Restoring.Label", file), Sub() IO.File.WriteAllBytes(file, previous))
            IO.File.WriteAllText(file, text)
            Log("  " & file)
        End Sub

        ''' <summary>
        ''' Replaces a folder in every path of text that is that folder or inside it. A folder that only
        ''' starts with the same name (C:\SDSREMINST2) is left alone.
        ''' </summary>
        Public Shared Function ReplaceRoot(text As String, oldRoot As String, newRoot As String) As String
            Dim pattern As String = "(?<![\w\\/])" & Regex.Escape(oldRoot).Replace("\\", "[\\/]") & "(?=[\\/""]|[ \t]+[;#]|[ \t]*\r?$)"
            Return Regex.Replace(text, pattern, Function(m As Match) newRoot, RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant Or RegexOptions.Multiline)
        End Function

#End Region

#Region "Services"

        ''' <summary>One of the two servers: what it was before the move.</summary>
        Private NotInheritable Class ServerProgram
            Public Property ServiceName As String
            Public Property ProcessName As String
            Public Property ServiceWasRunning As Boolean
            ''' <summary>The programs that ran outside the service (in a console).</summary>
            Public Property ConsolePrograms As New List(Of String)()
        End Class

        Private m_server As ServerProgram
        Private m_pxe As ServerProgram
        Private m_shares As New List(Of NetworkShare)()

        ''' <summary>Remembers what runs now, so exactly that is started again.</summary>
        Protected Overridable Sub FindPrograms()
            m_server = FindProgram(ServerPreparer.SdsServiceName, ServerHost.ProcessName)
            m_pxe = FindProgram(ServerPreparer.PxeServiceName, "SharpPXE")
        End Sub

        Private Shared Function FindProgram(serviceName As String, processName As String) As ServerProgram
            Dim program As New ServerProgram With {.ServiceName = serviceName, .ProcessName = processName, .ServiceWasRunning = ServerPreparer.ServiceRunning(serviceName)}
            If program.ServiceWasRunning Then Return program
            For Each p As Process In Process.GetProcessesByName(processName)
                Using p
                    program.ConsolePrograms.Add(p.MainModule.FileName)
                End Using
            Next
            Return program
        End Function

        Protected Overridable Sub StopPrograms()
            StopProgram(m_pxe)
            StopProgram(m_server)
        End Sub

        Private Sub StopProgram(program As ServerProgram)
            If ServerPreparer.ServiceExists(program.ServiceName) Then
                Using controller As New ServiceController(program.ServiceName)
                    If controller.Status <> ServiceControllerStatus.Stopped Then
                        Log(Loc.Format("StoppingService.Message", program.ServiceName))
                        If controller.Status <> ServiceControllerStatus.StopPending Then controller.Stop()
                        controller.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(60))
                    End If
                End Using
            End If
            ' A stopped service may still be closing its files; a console program is ended here.
            For Each p As Process In Process.GetProcessesByName(program.ProcessName)
                Using p
                    If program.ServiceWasRunning AndAlso p.WaitForExit(15000) Then Continue For
                    Log(Loc.Format("EndingProcess.Message", program.ProcessName, p.Id))
                    p.Kill()
                    p.WaitForExit(15000)
                End Using
            Next
        End Sub

        ''' <summary>Starts what ran before the move, from the new root or from the current one.</summary>
        Protected Overridable Sub StartPrograms(fromNewRoot As Boolean, server As Boolean, pxe As Boolean)
            If server AndAlso m_server IsNot Nothing Then StartProgram(m_server, fromNewRoot)
            If pxe AndAlso m_pxe IsNot Nothing Then
                If m_pxe.ServiceWasRunning OrElse m_pxe.ConsolePrograms.Count > 0 Then UpdatePxeFirewallRule(If(fromNewRoot, m_options.NewRoot, m_options.CurrentRoot))
                StartProgram(m_pxe, fromNewRoot)
            End If
        End Sub

        Private Sub StartProgram(program As ServerProgram, fromNewRoot As Boolean)
            If program.ServiceWasRunning Then
                Using controller As New ServiceController(program.ServiceName)
                    If controller.Status = ServiceControllerStatus.Running Then Exit Sub
                    Log(Loc.Format("StartingService.Message", program.ServiceName))
                    If controller.Status <> ServiceControllerStatus.StartPending Then controller.Start()
                    controller.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(60))
                End Using
                Exit Sub
            End If
            If program.ConsolePrograms.Count > 0 AndAlso Process.GetProcessesByName(program.ProcessName).Length > 0 Then Exit Sub
            For Each previous As String In program.ConsolePrograms
                Dim exe As String = If(fromNewRoot, ReplaceRoot(previous, m_options.CurrentRoot, m_options.NewRoot), previous)
                Log(Loc.Format("StartingMinimizedConsole.Message", exe))
                Process.Start(New ProcessStartInfo(exe) With {.WorkingDirectory = Path.GetDirectoryName(exe), .WindowStyle = ProcessWindowStyle.Minimized, .UseShellExecute = True}).Dispose()
            Next
        End Sub

        ''' <summary>
        ''' The firewall rule of SharpPXE names its program file. SharpPXE corrects the rule itself,
        ''' unless firewall=0 in SharpPXE.ini says that the administrator takes care of it.
        ''' </summary>
        Private Sub UpdatePxeFirewallRule(root As String)
            Dim folder As String = Path.Combine(root, "PXECORE")
            Dim exe As String = Path.Combine(folder, "SharpPXE.exe")
            Dim ini As String = Path.Combine(folder, ServerHost.PxeConfigFileName)
            If Not File.Exists(exe) Then Exit Sub
            If File.Exists(ini) AndAlso Regex.IsMatch(File.ReadAllText(ini), "^[ \t]*firewall[ \t]*=[ \t]*(0|false|no|off)\b", RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant Or RegexOptions.Multiline) Then
                Log(Loc("SharpPXEDoesNotManageFirewall.Message"))
                Exit Sub
            End If
            Try
                Using p As Process = Process.Start(New ProcessStartInfo(exe, "--firewall") With {.UseShellExecute = False, .CreateNoWindow = True, .WorkingDirectory = folder})
                    If Not p.WaitForExit(30000) Then
                        p.Kill()
                        Log(Loc("WARNINGSharpPXEDidNotFinish.Message"))
                    ElseIf p.ExitCode <> 0 Then
                        Log(Loc.Format("WARNINGSharpPXECouldNotUpdate.Message", p.ExitCode))
                    End If
                End Using
            Catch ex As Win32Exception
                Log(Loc.Format("WARNINGSharpPXECouldNotUpdate2.Message", ex.Message))
            End Try
        End Sub

        ''' <summary>Changes the program path of the SharpPXE service, keeping its other settings.</summary>
        Protected Overridable Sub ServiceStep()
            Dim name As String = ServerPreparer.PxeServiceName
            If Not ServerPreparer.ServiceExists(name) Then
                Log(Loc("SharpPXENotInstalledAsService.Message"))
                Exit Sub
            End If
            Dim command As String
            Using key As RegistryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\CurrentControlSet\Services\" & name)
                command = CStr(key.GetValue("ImagePath", "", RegistryValueOptions.DoNotExpandEnvironmentNames))
            End Using
            Dim changed As String = ReplaceRoot(command, m_options.CurrentRoot, m_options.NewRoot)
            If changed = command Then
                Log(Loc.Format("ServiceDoesNotRunDeployment.Message", command))
                Exit Sub
            End If
            SetServiceCommand(name, changed)
            OnUndo(Loc("RestoringSharpPXEService.Label"), Sub() SetServiceCommand(name, command))
            Log("  " & changed)
        End Sub

        Private Shared Sub SetServiceCommand(name As String, command As String)
            Dim manager As IntPtr = OpenSCManager(Nothing, Nothing, SC_MANAGER_CONNECT)
            If manager = IntPtr.Zero Then Throw New Win32Exception()
            Try
                Dim service As IntPtr = OpenService(manager, name, SERVICE_CHANGE_CONFIG)
                If service = IntPtr.Zero Then Throw New Win32Exception()
                Try
                    If Not ChangeServiceConfig(service, SERVICE_NO_CHANGE, SERVICE_NO_CHANGE, SERVICE_NO_CHANGE, command, Nothing, IntPtr.Zero, Nothing, Nothing, Nothing, Nothing) Then Throw New Win32Exception()
                Finally
                    CloseServiceHandle(service)
                End Try
            Finally
                CloseServiceHandle(manager)
            End Try
        End Sub

#End Region

#Region "Shares"

        Protected Overridable Function ReadShares() As List(Of NetworkShare)
            Return ReadAllShares()
        End Function

        ''' <summary>The folder shares of this computer, without the administrative ones (C$, ADMIN$).</summary>
        Private Shared Function ReadAllShares() As List(Of NetworkShare)
            Dim result As New List(Of NetworkShare)()
            Dim buffer As IntPtr = IntPtr.Zero
            Dim read As Integer = 0
            Dim total As Integer = 0
            Dim resumeHandle As Integer = 0
            CheckShareResult(NetShareEnum(Nothing, 502, buffer, -1, read, total, resumeHandle), Loc("NetworkSharesCouldNotRead.Message"))
            Try
                Dim size As Integer = Marshal.SizeOf(GetType(SHARE_INFO_502))
                For i As Integer = 0 To read - 1
                    Dim info As SHARE_INFO_502 = CType(Marshal.PtrToStructure(IntPtr.Add(buffer, i * size), GetType(SHARE_INFO_502)), SHARE_INFO_502)
                    ' Type 0 is a permanent disk share; the special ones have the high bit set.
                    If info.shi502_type <> 0UI OrElse String.IsNullOrEmpty(info.shi502_path) Then Continue For
                    Dim share As New NetworkShare With {
                        .Name = info.shi502_netname, .Path = info.shi502_path, .Type = info.shi502_type, .Remark = info.shi502_remark,
                        .MaxUses = info.shi502_max_uses, .CurrentUses = info.shi502_current_uses, .Flags = ReadShareFlags(info.shi502_netname)}
                    If info.shi502_security_descriptor <> IntPtr.Zero Then
                        Dim security(GetSecurityDescriptorLength(info.shi502_security_descriptor) - 1) As Byte
                        Marshal.Copy(info.shi502_security_descriptor, security, 0, security.Length)
                        share.Security = security
                    End If
                    result.Add(share)
                Next
            Finally
                If buffer <> IntPtr.Zero Then NetApiBufferFree(buffer)
            End Try
            Return result
        End Function

        Private Shared Function ReadShareFlags(name As String) As Integer
            Dim buffer As IntPtr = IntPtr.Zero
            If NetShareGetInfo(Nothing, name, 1005, buffer) <> 0 Then Return 0
            Try
                ' The two lowest flags tell that the share is in DFS and cannot be set.
                Return Marshal.ReadInt32(buffer) And Not 3
            Finally
                NetApiBufferFree(buffer)
            End Try
        End Function

        Protected Overridable Sub RemoveShare(name As String)
            CheckShareResult(NetShareDel(Nothing, name, 0), Loc.Format("ShareCouldNotClosed.Message", name))
        End Sub

        ''' <summary>Creates a share like the given one for another folder: same name, permissions and options.</summary>
        Protected Overridable Sub CreateShare(share As NetworkShare, folder As String)
            Dim handle As GCHandle = Nothing
            If share.Security IsNot Nothing Then handle = GCHandle.Alloc(share.Security, GCHandleType.Pinned)
            Try
                Dim info As New SHARE_INFO_502 With {
                    .shi502_netname = share.Name, .shi502_type = share.Type, .shi502_remark = share.Remark, .shi502_max_uses = share.MaxUses,
                    .shi502_path = folder, .shi502_security_descriptor = If(share.Security Is Nothing, IntPtr.Zero, handle.AddrOfPinnedObject())}
                Dim parameter As Integer = 0
                CheckShareResult(NetShareAdd(Nothing, 502, info, parameter), Loc.Format("CouldNotSharedAs.Label", folder, share.Name))
            Finally
                If handle.IsAllocated Then handle.Free()
            End Try
            If share.Flags <> 0 Then
                Dim flags As Integer = share.Flags
                Dim parameter As Integer = 0
                Dim status As Integer = NetShareSetInfo(Nothing, share.Name, 1005, flags, parameter)
                If status <> 0 Then
                    Dim warning As String = Loc.Format("CachingEncryptionOptionsShareCould.Message", share.Name, status)
                    m_warnings.Add(warning)
                    Log(Loc.Format("WARNING.Label", warning))
                End If
            End If
        End Sub

        Private Shared Sub CheckShareResult(status As Integer, what As String)
            If status = 0 Then Exit Sub
            Throw New InvalidOperationException(Loc.Format("Error.Message", what, New Win32Exception(status).Message.TrimEnd("."c), status))
        End Sub

#End Region

#Region "Paths"

        Private Shared Function Normalize(folder As String) As String
            Dim full As String = Path.GetFullPath(folder)
            Return If(full.Length > 3, full.TrimEnd("\"c), full)
        End Function

        Private Shared Function IsInside(folder As String, parent As String) As Boolean
            Return folder.StartsWith(parent.TrimEnd("\"c) & "\", StringComparison.OrdinalIgnoreCase)
        End Function

        Private Shared Function IsSameOrInside(folder As String, parent As String) As Boolean
            Return IsInside(folder.TrimEnd("\"c) & "\", parent)
        End Function

        Private Shared Function Overlaps(a As String, b As String) As Boolean
            Return IsSameOrInside(a, b) OrElse IsSameOrInside(b, a)
        End Function

        ''' <summary>The path without the 260 character limit (driver packages can have deep folders).</summary>
        Private Shared Function LongPath(folder As String) As String
            Return If(folder.StartsWith("\\?\", StringComparison.Ordinal), folder, "\\?\" & folder)
        End Function

        Private Shared Function ShortPath(folder As String) As String
            Return If(folder.StartsWith("\\?\", StringComparison.Ordinal), folder.Substring(4), folder)
        End Function

        ''' <summary>The volume a folder is on: D:\, or the folder where a volume is mounted. The folder may not exist yet.</summary>
        Private Shared Function VolumeOf(folder As String) As String
            Dim existing As String = folder
            While Not Directory.Exists(existing)
                Dim parent As String = Path.GetDirectoryName(existing)
                If parent Is Nothing Then Return Path.GetPathRoot(folder)
                existing = parent
            End While
            Dim volume As New StringBuilder(1024)
            If Not GetVolumePathName(existing, volume, volume.Capacity) Then Throw New Win32Exception()
            Return volume.ToString()
        End Function

        Private Shared Function FileSystemOf(volume As String) As String
            Dim name As New StringBuilder(64)
            If Not GetVolumeInformation(volume, Nothing, 0, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, name, name.Capacity) Then Throw New Win32Exception()
            Return name.ToString()
        End Function

        Private Shared Function FormatSize(bytes As Long) As String
            Return Ui.FormatBytes(bytes)
        End Function

#End Region

#Region "Native"

        Private Const DRIVE_FIXED As Integer = 3
        Private Const COPY_FILE_FAIL_IF_EXISTS As Integer = 1
        Private Const PROGRESS_CONTINUE As Integer = 0
        Private Const PROGRESS_CANCEL As Integer = 1
        Private Const SC_MANAGER_CONNECT As Integer = 1
        Private Const SERVICE_CHANGE_CONFIG As Integer = 2
        Private Const SERVICE_NO_CHANGE As Integer = -1

        Private Delegate Function CopyProgressRoutine(totalSize As Long, transferred As Long, streamSize As Long, streamTransferred As Long, streamNumber As Integer, reason As Integer, sourceHandle As IntPtr, targetHandle As IntPtr, data As IntPtr) As Integer

        <StructLayout(LayoutKind.Sequential, CharSet:=CharSet.Unicode)>
        Private Structure SHARE_INFO_502
            <MarshalAs(UnmanagedType.LPWStr)> Public shi502_netname As String
            Public shi502_type As UInteger
            <MarshalAs(UnmanagedType.LPWStr)> Public shi502_remark As String
            Public shi502_permissions As Integer
            Public shi502_max_uses As Integer
            Public shi502_current_uses As Integer
            <MarshalAs(UnmanagedType.LPWStr)> Public shi502_path As String
            <MarshalAs(UnmanagedType.LPWStr)> Public shi502_passwd As String
            Public shi502_reserved As Integer
            Public shi502_security_descriptor As IntPtr
        End Structure

        <DllImport("kernel32.dll", CharSet:=CharSet.Unicode, SetLastError:=True)>
        Private Shared Function CopyFileEx(existingFile As String, newFile As String, routine As CopyProgressRoutine, data As IntPtr, ByRef cancel As Integer, flags As Integer) As <MarshalAs(UnmanagedType.Bool)> Boolean
        End Function

        <DllImport("kernel32.dll", CharSet:=CharSet.Unicode, SetLastError:=True)>
        Private Shared Function GetVolumePathName(fileName As String, volumePath As StringBuilder, length As Integer) As <MarshalAs(UnmanagedType.Bool)> Boolean
        End Function

        <DllImport("kernel32.dll", CharSet:=CharSet.Unicode, SetLastError:=True)>
        Private Shared Function GetVolumeInformation(root As String, volumeName As StringBuilder, volumeNameSize As Integer, serialNumber As IntPtr, maximumComponent As IntPtr, flags As IntPtr, fileSystem As StringBuilder, fileSystemSize As Integer) As <MarshalAs(UnmanagedType.Bool)> Boolean
        End Function

        <DllImport("kernel32.dll", CharSet:=CharSet.Unicode)>
        Private Shared Function GetDriveType(root As String) As Integer
        End Function

        <DllImport("kernel32.dll", CharSet:=CharSet.Unicode, SetLastError:=True)>
        Private Shared Function GetDiskFreeSpaceEx(folder As String, ByRef available As ULong, ByRef total As ULong, ByRef free As ULong) As <MarshalAs(UnmanagedType.Bool)> Boolean
        End Function

        <DllImport("advapi32.dll")>
        Private Shared Function GetSecurityDescriptorLength(descriptor As IntPtr) As Integer
        End Function

        <DllImport("advapi32.dll", CharSet:=CharSet.Unicode, SetLastError:=True)>
        Private Shared Function OpenSCManager(machine As String, database As String, access As Integer) As IntPtr
        End Function

        <DllImport("advapi32.dll", CharSet:=CharSet.Unicode, SetLastError:=True)>
        Private Shared Function OpenService(manager As IntPtr, name As String, access As Integer) As IntPtr
        End Function

        <DllImport("advapi32.dll", CharSet:=CharSet.Unicode, SetLastError:=True)>
        Private Shared Function ChangeServiceConfig(service As IntPtr, serviceType As Integer, startType As Integer, errorControl As Integer, binaryPath As String, loadOrderGroup As String, tagId As IntPtr, dependencies As String, account As String, password As String, displayName As String) As <MarshalAs(UnmanagedType.Bool)> Boolean
        End Function

        <DllImport("advapi32.dll")>
        Private Shared Function CloseServiceHandle(handle As IntPtr) As <MarshalAs(UnmanagedType.Bool)> Boolean
        End Function

        <DllImport("netapi32.dll", CharSet:=CharSet.Unicode)>
        Private Shared Function NetShareEnum(server As String, level As Integer, ByRef buffer As IntPtr, maxLength As Integer, ByRef entriesRead As Integer, ByRef totalEntries As Integer, ByRef resumeHandle As Integer) As Integer
        End Function

        <DllImport("netapi32.dll", CharSet:=CharSet.Unicode)>
        Private Shared Function NetShareGetInfo(server As String, name As String, level As Integer, ByRef buffer As IntPtr) As Integer
        End Function

        <DllImport("netapi32.dll", CharSet:=CharSet.Unicode)>
        Private Shared Function NetShareSetInfo(server As String, name As String, level As Integer, ByRef flags As Integer, ByRef parameterError As Integer) As Integer
        End Function

        <DllImport("netapi32.dll", CharSet:=CharSet.Unicode)>
        Private Shared Function NetShareAdd(server As String, level As Integer, ByRef info As SHARE_INFO_502, ByRef parameterError As Integer) As Integer
        End Function

        <DllImport("netapi32.dll", CharSet:=CharSet.Unicode)>
        Private Shared Function NetShareDel(server As String, name As String, reserved As Integer) As Integer
        End Function

        <DllImport("netapi32.dll")>
        Private Shared Function NetApiBufferFree(buffer As IntPtr) As Integer
        End Function

#End Region

    End Class

End Namespace
