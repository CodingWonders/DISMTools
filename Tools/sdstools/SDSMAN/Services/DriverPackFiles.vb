Imports System.ComponentModel
Imports System.IO
Imports System.IO.Compression
Imports System.Net.Http
Imports System.Security.Cryptography
Imports System.Text.RegularExpressions
Imports System.Threading

Namespace Services

    ''' <summary>
    ''' The files of driver packs: downloads them, unpacks the formats that DISMTools and the computer manufacturers use, and
    ''' packs the chosen drivers in the ZIP file that a server imports.
    ''' </summary>
    Public NotInheritable Class DriverPackFiles

        ''' <summary>Extension of the driver packs of the Driver Pack Creator.</summary>
        Public Const PackExtension As String = ".dtdrvpak"

        Private Const BufferSize As Integer = 128 * 1024
        ''' <summary>"The operation was canceled by the user", when they refuse the administrator prompt.</summary>
        Private Const ERROR_CANCELLED As Integer = 1223

        Private Sub New()
        End Sub

        Private Shared ReadOnly Property Loc As SectionLocalizer
            Get
                Return LocalizationService.ForSection("DriverPackFiles")
            End Get
        End Property

#Region "Folders"

        ''' <summary>Creates an empty folder. Its name is short because the paths in driver packs are long.</summary>
        Public Shared Function CreateTemporaryFolder() As String
            Dim folder As String = Path.Combine(Path.GetTempPath(), "SDSDP_" & Guid.NewGuid().ToString("N").Substring(0, 8))
            Directory.CreateDirectory(folder)
            Return folder
        End Function

        ''' <summary>Deletes a folder made by <see cref="CreateTemporaryFolder"/>. What cannot be deleted stays in the temporary folder.</summary>
        Public Shared Sub DeleteFolder(folder As String)
            Try
                Dim root As New DirectoryInfo(LongPath(folder))
                If Not root.Exists Then Exit Sub
                For Each file As FileInfo In root.EnumerateFiles("*", SearchOption.AllDirectories)
                    If file.IsReadOnly Then file.IsReadOnly = False
                Next
                root.Delete(True)
            Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
                Debug.WriteLine(folder & " was not deleted: " & ex.Message)
            End Try
        End Sub

        ''' <summary>The path in the form that may be longer than 260 characters, which happens in driver packs.</summary>
        Public Shared Function LongPath(path As String) As String
            If path.StartsWith("\\?\", StringComparison.Ordinal) Then Return path
            If path.StartsWith("\\", StringComparison.Ordinal) Then Return "\\?\UNC\" & path.Substring(2)
            Return "\\?\" & path
        End Function

#End Region

#Region "Download"

        ''' <summary>
        ''' Downloads a file and compares it with its hash: SHA-256, or MD5 when that is all there is. A file that is not
        ''' the expected one is deleted, because the packs of some manufacturers are programs.
        ''' </summary>
        Public Shared Async Function DownloadAsync(url As String, destination As String, sha256 As String, md5 As String, progress As IProgress(Of Integer), cancellationToken As CancellationToken) As Task
            Dim expected As String = If(String.IsNullOrEmpty(sha256), md5, sha256)
            Dim complete As Boolean = False
            Try
                Using hash As HashAlgorithm = If(String.IsNullOrEmpty(sha256), CType(System.Security.Cryptography.MD5.Create(), HashAlgorithm), System.Security.Cryptography.SHA256.Create())
                    Using client As New HttpClient() With {.Timeout = Timeout.InfiniteTimeSpan}
                        Using response As HttpResponseMessage = Await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(False)
                            response.EnsureSuccessStatusCode()
                            Dim total As Long = If(response.Content.Headers.ContentLength, 0L)
                            Using source As Stream = Await response.Content.ReadAsStreamAsync().ConfigureAwait(False)
                                Using target As New FileStream(destination, FileMode.Create, FileAccess.Write, FileShare.None, BufferSize, True)
                                    Await CopyAsync(source, target, hash, total, progress, cancellationToken).ConfigureAwait(False)
                                End Using
                            End Using
                        End Using
                    End Using
                    If Not String.IsNullOrEmpty(expected) AndAlso Not BitConverter.ToString(hash.Hash).Replace("-", "").Equals(expected, StringComparison.OrdinalIgnoreCase) Then
                        Throw New InvalidDataException(Loc.Format("WrongHash.Message", Path.GetFileName(destination)))
                    End If
                End Using
                complete = True
            Finally
                If Not complete AndAlso File.Exists(destination) Then File.Delete(destination)
            End Try
        End Function

        Private Shared Async Function CopyAsync(source As Stream, target As Stream, hash As HashAlgorithm, total As Long, progress As IProgress(Of Integer), cancellationToken As CancellationToken) As Task
            Dim buffer(BufferSize - 1) As Byte
            Dim done As Long = 0
            Dim lastPercent As Integer = -1
            Do
                ' A connection that stops answering would otherwise keep the window open for good.
                Dim reading As Task(Of Integer) = source.ReadAsync(buffer, 0, buffer.Length, cancellationToken)
                If Await Task.WhenAny(reading, Task.Delay(60000, cancellationToken)).ConfigureAwait(False) IsNot reading Then
                    cancellationToken.ThrowIfCancellationRequested()
                    Throw New IOException(Loc("NoAnswer.Message"))
                End If
                Dim count As Integer = Await reading.ConfigureAwait(False)
                If count = 0 Then Exit Do
                hash.TransformBlock(buffer, 0, count, Nothing, 0)
                Await target.WriteAsync(buffer, 0, count, cancellationToken).ConfigureAwait(False)
                done += count
                Dim percent As Integer = If(total > 0, CInt(done * 100 \ total), 0)
                If percent <> lastPercent Then progress.Report(percent)
                lastPercent = percent
            Loop
            If total > 0 AndAlso done < total Then Throw New IOException(Loc("Incomplete.Message"))
            hash.TransformFinalBlock(buffer, 0, 0)
        End Function

#End Region

#Region "Unpack"

        ''' <summary>Unpacks a driver pack of a manufacturer or of the Driver Pack Creator in a folder.</summary>
        ''' <param name="maker">The manufacturer the pack was downloaded from, Nothing for a file of the user.</param>
        Public Shared Sub Unpack(file As String, folder As String, maker As ComputerMaker?, progress As IProgress(Of Integer), cancellationToken As CancellationToken)
            If maker.HasValue AndAlso maker.Value = ComputerMaker.Lenovo Then
                ' An Inno Setup program, which 7-Zip cannot read. With EXTRACT it only writes its files to the folder.
                RunExtractor(file, String.Format("/VERYSILENT /SUPPRESSMSGBOXES /NORESTART /DIR=""{0}"" /EXTRACT=""YES""", folder), cancellationToken)
            Else
                UnpackArchive(file, folder, progress, cancellationToken)
            End If
        End Sub

        ''' <summary>
        ''' Unpacks an archive with 7-Zip, except for the empty files of a ZIP archive, which are created here. The Driver Pack
        ''' Creator used to write them as compressed files without data, and 7-Zip fails with a data error on those.
        ''' </summary>
        Private Shared Sub UnpackArchive(archive As String, folder As String, progress As IProgress(Of Integer), cancellationToken As CancellationToken)
            Dim emptyFiles As List(Of String) = FindEmptyFiles(archive)
            If emptyFiles.Count = 0 Then
                RunSevenZip(archive, folder, String.Empty, progress, cancellationToken)
                Exit Sub
            End If

            Dim listFile As String = Path.GetTempFileName()
            Try
                File.WriteAllLines(listFile, emptyFiles.ToArray(), New System.Text.UTF8Encoding(False))
                ' -spd: the names in the list are not patterns
                RunSevenZip(archive, folder, String.Format(" -spd -scsUTF-8 -x@""{0}""", listFile), progress, cancellationToken)
            Finally
                File.Delete(listFile)
            End Try

            For Each name As String In emptyFiles
                Dim target As String = LongPath(Path.Combine(Path.GetFullPath(folder), SafeName(name)))
                Directory.CreateDirectory(target.Substring(0, target.LastIndexOf("\"c)))
                Using created As New FileStream(target, FileMode.Create)
                End Using
            Next
        End Sub

        ''' <summary>The names of the files without data in a ZIP archive. An archive of another format has none.</summary>
        Private Shared Function FindEmptyFiles(archive As String) As List(Of String)
            Dim names As New List(Of String)()
            Using source As New FileStream(archive, FileMode.Open, FileAccess.Read, FileShare.Read)
                If Not HasZipDirectory(source) Then Return names
                Try
                    Using zip As New ZipArchive(source, ZipArchiveMode.Read)
                        For Each entry As ZipArchiveEntry In zip.Entries
                            ' The name of a folder is empty. Names that point outside of the folder are left to 7-Zip.
                            If entry.Name.Length = 0 OrElse entry.Length > 0 OrElse entry.CompressedLength > 0 Then Continue For
                            If SafeName(entry.FullName) IsNot Nothing Then names.Add(entry.FullName.Replace("/"c, "\"c))
                        Next
                    End Using
                Catch ex As Exception When TypeOf ex Is InvalidDataException OrElse TypeOf ex Is ArgumentException
                    ' The archive is damaged, or a name has characters that .NET does not accept. 7-Zip deals with both.
                    names.Clear()
                End Try
            End Using
            Return names
        End Function

        ''' <summary>
        ''' Checks if a file ends with the directory of a ZIP archive. ZipArchive reads the whole file to find that out, which
        ''' takes minutes with the packs of some manufacturers.
        ''' </summary>
        Private Shared Function HasZipDirectory(source As FileStream) As Boolean
            ' The record has 22 bytes and a comment of up to 65535
            Dim tail(CInt(Math.Min(source.Length, 22L + 65535L)) - 1) As Byte
            source.Seek(-tail.Length, SeekOrigin.End)
            Dim done As Integer = 0
            Do While done < tail.Length
                Dim count As Integer = source.Read(tail, done, tail.Length - done)
                If count = 0 Then Exit Do
                done += count
            Loop
            For i As Integer = done - 22 To 0 Step -1
                If tail(i) = &H50 AndAlso tail(i + 1) = &H4B AndAlso tail(i + 2) = 5 AndAlso tail(i + 3) = 6 Then Return True
            Next
            Return False
        End Function

        ''' <summary>
        ''' The path of a file of an archive with the characters that Windows does not allow replaced as 7-Zip does, or Nothing
        ''' when it is not a path inside of the folder.
        ''' </summary>
        Private Shared Function SafeName(name As String) As String
            Dim parts() As String = name.Replace("/"c, "\"c).Split("\"c)
            For i As Integer = 0 To parts.Length - 1
                If parts(i).Trim(" "c, "."c).Length = 0 Then Return Nothing
                For Each invalid As Char In Path.GetInvalidFileNameChars()
                    parts(i) = parts(i).Replace(invalid, "_"c)
                Next
            Next
            Return String.Join("\", parts)
        End Function

        ''' <summary>7z.exe, which comes with SDS Manager and with DISMTools.</summary>
        Private Shared Function FindSevenZip() As String
            Dim utilities As String = Path.Combine(Application.StartupPath, "..", "..", "bin", "utils")
            Dim found As String = {Path.Combine(Application.StartupPath, "7z.exe"),
                                   Path.Combine(utilities, If(Environment.Is64BitOperatingSystem, "x64", "x86"), "7z.exe")}.FirstOrDefault(AddressOf File.Exists)
            If found Is Nothing Then Throw New FileNotFoundException(Loc("NoSevenZip.Message"))
            Return found
        End Function

        Private Shared Sub RunSevenZip(archive As String, folder As String, options As String, progress As IProgress(Of Integer), cancellationToken As CancellationToken)
            Dim info As New ProcessStartInfo(FindSevenZip(), String.Format("x ""{0}"" -o""{1}"" -y -bso0 -bse2 -bsp1{2}", archive, folder, options)) With {
                .UseShellExecute = False, .CreateNoWindow = True, .RedirectStandardInput = True, .RedirectStandardOutput = True, .RedirectStandardError = True}
            Dim errors As New System.Text.StringBuilder()
            Using p As New Process With {.StartInfo = info}
                AddHandler p.ErrorDataReceived, Sub(sender As Object, e As DataReceivedEventArgs) If Not String.IsNullOrWhiteSpace(e.Data) Then errors.AppendLine(e.Data)
                p.Start()
                p.BeginErrorReadLine()
                ' An archive with a password fails instead of waiting for it.
                p.StandardInput.Close()
                Using registration As CancellationTokenRegistration = cancellationToken.Register(Sub() StopProcess(p))
                    ' The progress is one line that is written over with backspaces: " 42% 17 - name".
                    Dim pending As String = String.Empty
                    Dim buffer(1023) As Char
                    Do
                        Dim count As Integer = p.StandardOutput.Read(buffer, 0, buffer.Length)
                        If count = 0 Then Exit Do
                        pending &= New String(buffer, 0, count)
                        Dim found As MatchCollection = Regex.Matches(pending, "(\d{1,3})%")
                        If found.Count > 0 Then progress.Report(Math.Min(100, CInt(found(found.Count - 1).Groups(1).Value)))
                        If pending.Length > 8 Then pending = pending.Substring(pending.Length - 8)
                    Loop
                    p.WaitForExit()
                End Using
                cancellationToken.ThrowIfCancellationRequested()
                ' 1 is a warning, such as data after the end of the archive.
                If p.ExitCode > 1 Then Throw New InvalidDataException(Loc.Format("UnpackFailed.Message", Path.GetFileName(archive), If(errors.Length = 0, "7-Zip: " & p.ExitCode, errors.ToString().Trim())))
            End Using
        End Sub

        ''' <summary>Runs the program that a manufacturer packs its drivers in. Windows asks for administrator rights when it needs them.</summary>
        Private Shared Sub RunExtractor(program As String, arguments As String, cancellationToken As CancellationToken)
            Try
                Using p As Process = Process.Start(New ProcessStartInfo(program, arguments) With {.UseShellExecute = True, .WindowStyle = ProcessWindowStyle.Hidden})
                    Do Until p.WaitForExit(300)
                        If Not cancellationToken.IsCancellationRequested Then Continue Do
                        StopProcess(p)
                        cancellationToken.ThrowIfCancellationRequested()
                    Loop
                    If p.ExitCode <> 0 Then Throw New InvalidDataException(Loc.Format("UnpackFailed.Message", Path.GetFileName(program), p.ExitCode))
                End Using
            Catch ex As Win32Exception When ex.NativeErrorCode = ERROR_CANCELLED
                Throw New UnauthorizedAccessException(Loc("RefusedRights.Message"), ex)
            End Try
        End Sub

        Private Shared Sub StopProcess(p As Process)
            Try
                If Not p.HasExited Then p.Kill()
            Catch ex As Exception When TypeOf ex Is InvalidOperationException OrElse TypeOf ex Is Win32Exception
                ' It ended by itself, or it runs with more rights than this program
            End Try
        End Sub

        ''' <summary>Unpacks a cabinet with the tool of Windows.</summary>
        Public Shared Sub ExpandCabinet(cabinet As String, folder As String)
            Dim info As New ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "expand.exe"), String.Format("-r ""{0}"" ""{1}""", cabinet, folder)) With {.UseShellExecute = False, .CreateNoWindow = True}
            Using p As Process = Process.Start(info)
                p.WaitForExit()
                If p.ExitCode <> 0 Then Throw New InvalidDataException(Loc.Format("UnpackFailed.Message", Path.GetFileName(cabinet), p.ExitCode))
            End Using
        End Sub

#End Region

#Region "Pack"

        ''' <summary>
        ''' Packs drivers in a ZIP file for POST /api/drivers/import: every INF with the files of its folder. The server
        ''' imports all the INF files it finds, so the ones that were not chosen are left out.
        ''' </summary>
        ''' <param name="root">The folder the paths in the ZIP file start from.</param>
        Public Shared Sub Pack(root As String, infFiles As IEnumerable(Of String), zipFile As String, progress As IProgress(Of Integer), cancellationToken As CancellationToken)
            Dim start As Integer = LongPath(root).TrimEnd("\"c).Length + 1
            Dim chosen As New HashSet(Of String)(infFiles.Select(AddressOf LongPath), StringComparer.OrdinalIgnoreCase)
            Dim files As New Dictionary(Of String, FileInfo)(StringComparer.OrdinalIgnoreCase)
            For Each folder As String In chosen.Select(Function(inf As String) Path.GetDirectoryName(inf)).Distinct(StringComparer.OrdinalIgnoreCase)
                For Each file As FileInfo In New DirectoryInfo(folder).EnumerateFiles("*", SearchOption.AllDirectories)
                    If file.Extension.Equals(".inf", StringComparison.OrdinalIgnoreCase) AndAlso Not chosen.Contains(file.FullName) Then Continue For
                    files(file.FullName) = file
                Next
            Next
            Dim total As Long = Math.Max(1L, files.Values.Sum(Function(f As FileInfo) f.Length))
            Dim done As Long = 0
            Dim lastPercent As Integer = -1
            Dim buffer(BufferSize - 1) As Byte
            Using archive As New ZipArchive(New FileStream(zipFile, FileMode.Create), ZipArchiveMode.Create)
                For Each file As FileInfo In files.Values
                    Dim entry As ZipArchiveEntry = archive.CreateEntry(file.FullName.Substring(start).Replace("\"c, "/"c), CompressionLevel.Fastest)
                    Using source As New FileStream(file.FullName, FileMode.Open, FileAccess.Read, FileShare.Read)
                        Using target As Stream = entry.Open()
                            Do
                                cancellationToken.ThrowIfCancellationRequested()
                                Dim count As Integer = source.Read(buffer, 0, buffer.Length)
                                If count = 0 Then Exit Do
                                target.Write(buffer, 0, count)
                                done += count
                                Dim percent As Integer = CInt(done * 100 \ total)
                                If percent <> lastPercent Then progress.Report(percent)
                                lastPercent = percent
                            Loop
                        End Using
                    End Using
                Next
            End Using
        End Sub

#End Region

    End Class

End Namespace
