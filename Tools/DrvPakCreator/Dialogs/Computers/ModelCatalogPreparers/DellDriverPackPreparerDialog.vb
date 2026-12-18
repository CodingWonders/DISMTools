Imports System.Windows.Forms
Imports System.IO
Imports System.Net
Imports DrvPakCreator.Utilities
Imports System.Threading
Imports System.ComponentModel
Imports DrvPakCreator.Classes.ProgressReporting
Imports System.Security.Cryptography

Public Class DellDriverPackPreparerDialog

    Public DriverPackUri As String
    Public DestinationExtractedDriverPackDir As String
    Private DriverPackPath As String
    ''' <summary>Expected SHA-256 hash of the driver pack. Takes precedence over the MD5 hash if both are provided.</summary>
    Public DriverPackSHA256 As String
    ''' <summary>Expected MD5 hash of the driver pack. Dell always provides this one in its catalog.</summary>
    Public DriverPackMD5 As String

    Private Downloader As New WebClient()
    Private ProgressString As String

    Private DownloadSpeed As Long

    Private sw As New Stopwatch()
    Private ts As New TimeSpan()

    Private DownloadError As Exception

    ' --- EXTRACTOR ---
    Private CurrentTaskStatus As TaskReporter
    Private unzipper As New ZipExtractor()

    Private Sub DellDriverPackPreparerDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        BackColor = CurrentTheme.SectionBackgroundColor
        ForeColor = CurrentTheme.ForegroundColor

        ProgressTask1.SetColors()
        ProgressTask2.SetColors()

        WindowHelper.ToggleDarkTitleBar(Handle, CurrentTheme.IsDark)

        ProgressTask1.TaskStatus = ProgressTaskStatus.InProgress
        ProgressTask2.TaskStatus = ProgressTaskStatus.NotStarted
        DownloadError = Nothing
        WindowHelper.DisableCloseCapability(Handle)
        DriverPackPath = Path.Combine(Path.GetTempPath(), Path.GetFileName(New Uri(DriverPackUri).LocalPath))
        DestinationExtractedDriverPackDir = Path.Combine(Path.GetTempPath(), String.Format("DELLDRVPACK_{0}", New Random().Next()))

        RemoveHandler unzipper.ProgressChanged, AddressOf OnZipProgress
        AddHandler unzipper.ProgressChanged, AddressOf OnZipProgress

#If VBC_VER >= 10.0 Then
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12
#Else
    ' NOT SUPPORTED; FORCE STANDARD TLS FOR OLD WINDOWS WININET
    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls
#End If

        ' This dialog is shown multiple times through its default instance, so make sure the
        ' handlers are only attached once
        RemoveHandler Downloader.DownloadProgressChanged, AddressOf WebClient_DownloadProgressChanged
        RemoveHandler Downloader.DownloadFileCompleted, AddressOf WebClient_DownloadFileCompleted
        AddHandler Downloader.DownloadProgressChanged, AddressOf WebClient_DownloadProgressChanged
        AddHandler Downloader.DownloadFileCompleted, AddressOf WebClient_DownloadFileCompleted

        ResetDownloadStatus()
        sw.Start()
        tmrDownloadStatus.Start()

        ' Called from the UI thread, so WebClient's events are marshalled back to it
        Downloader.DownloadFileAsync(New Uri(DriverPackUri), DriverPackPath)
    End Sub

    ''' <summary>
    ''' Resets the download speed, ETA and status shown by this dialog, so they don't carry over
    ''' from a previous download.
    ''' </summary>
    Private Sub ResetDownloadStatus()
        tmrDownloadStatus.Stop()
        sw.Reset()
        ts = TimeSpan.Zero
        DownloadSpeed = 0
        ProgressString = "Downloading driver pack..."
        StatusLbl.Text = ProgressString
        ProgressTask1.TaskPercentage = -1
        ProgressTask2.TaskPercentage = -1
    End Sub

    Private Sub WebClient_DownloadProgressChanged(ByVal sender As Object, ByVal e As DownloadProgressChangedEventArgs)
        ProgressTask1.TaskPercentage = e.ProgressPercentage
        Dim useFrenchSizeUnits As Boolean = My.Computer.Info.InstalledUICulture.ThreeLetterWindowsLanguageName.Equals("FRA", StringComparison.OrdinalIgnoreCase)
        ProgressString = String.Format("Downloading driver pack... ({0} of {1} downloaded).", Converters.BytesToReadableSize(e.BytesReceived, useFrenchSizeUnits), Converters.BytesToReadableSize(e.TotalBytesToReceive, useFrenchSizeUnits))
        If sw.Elapsed.TotalSeconds > 0 Then
            DownloadSpeed = CLng(Math.Round(e.BytesReceived / sw.Elapsed.TotalSeconds, 2))
        End If
        If e.TotalBytesToReceive > 0 AndAlso DownloadSpeed > 0 Then
            ts = TimeSpan.FromSeconds((e.TotalBytesToReceive - e.BytesReceived) / CDbl(DownloadSpeed))
        End If
    End Sub

    Private Sub WebClient_DownloadFileCompleted(ByVal sender As Object, ByVal e As AsyncCompletedEventArgs)
        ProgressTask1.TaskStatus = IIf(e.Error Is Nothing, ProgressTaskStatus.Succeeded, ProgressTaskStatus.Failed)
        ProgressTask1.TaskPercentage = -1
        sw.Stop()
        tmrDownloadStatus.Stop()
        If e.Error IsNot Nothing Then
            DownloadError = e.Error
            MessageBox.Show(Me, DownloadError.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
            DialogResult = Windows.Forms.DialogResult.Cancel
            Close()
            Exit Sub
        End If

        StatusLbl.Text = "Verifying driver pack integrity..."
        Refresh()
        If Not VerifyDriverPackIntegrity() Then
            MessageBox.Show(Me, "The download may not have been performed correctly.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If

        StatusLbl.Text = "Unpacking driver pack. This will take some time..."
        ProgressTask2.TaskStatus = ProgressTaskStatus.InProgress
        Thread.Sleep(500)
        If Not bwPakUnpack.IsBusy Then
            bwPakUnpack.RunWorkerAsync()
        End If
    End Sub

    Private Function VerifyDriverPackIntegrity() As Boolean
        Dim expectedHash As String = ""
        Dim hashCalculator As HashAlgorithm = Nothing

        If DriverPackSHA256 <> "" Then
            expectedHash = DriverPackSHA256
            hashCalculator = SHA256.Create()
        ElseIf DriverPackMD5 <> "" Then
            expectedHash = DriverPackMD5
            hashCalculator = MD5.Create()
        Else
            ' Nothing to compare against
            Return True
        End If

        Try
            Using sr As Stream = File.OpenRead(DriverPackPath)
                Dim obtainedHash As Byte() = hashCalculator.ComputeHash(sr)
                Dim obtainedHashString As String = BitConverter.ToString(obtainedHash).Replace("-", "").ToLowerInvariant()

                Return obtainedHashString = expectedHash.ToLowerInvariant()
            End Using
        Catch ex As Exception
            ' The hash could not be calculated; don't block the user
            Return True
        Finally
            CType(hashCalculator, IDisposable).Dispose()
        End Try
    End Function

    Private Sub tmrDownloadStatus_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tmrDownloadStatus.Tick
        StatusLbl.Text = ProgressString

        ' Append download speed and ETA to the status
        Dim downloadSpeedString As String = String.Format("Speed: {0}/s", Converters.BytesToReadableSize(DownloadSpeed, My.Computer.Info.InstalledUICulture.ThreeLetterWindowsLanguageName.Equals("FRA", StringComparison.OrdinalIgnoreCase))), _
            downloadETAString As String = String.Format("ETA: {0}:{1:00} seconds", ts.Minutes, ts.Seconds)

        StatusLbl.Text &= String.Format(" {0}. {1}", downloadSpeedString, downloadETAString)
    End Sub

    Private Sub OnZipProgress(ByVal sender As Object, ByVal e As ZipProgressEventArgs)
        Dim msg As String = String.Format("({0}/{1}) Unpacking file {2}", e.FilesProcessed, e.TotalFiles, Path.GetFileName(e.CurrentFile.Replace("/", "\")))
        ReportFileUnpack(New TaskReporter(msg, e.Percentage))
    End Sub

    Private Sub ReportFileUnpack(ByVal OperationStatus As TaskReporter)
        CurrentTaskStatus = OperationStatus
        bwPakUnpack.ReportProgress(OperationStatus.Percentage)
    End Sub

    Private Sub bwPakUnpack_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bwPakUnpack.DoWork
        UnpackDriverPack()
    End Sub

    Private Sub UnpackDriverPack()
        If Path.GetExtension(DriverPackPath).Equals(".exe", StringComparison.OrdinalIgnoreCase) Then
            ' Dell Update Packages (self-extracting executables) extract their contents with /s /e=<dir>
            If Not Directory.Exists(DestinationExtractedDriverPackDir) Then Directory.CreateDirectory(DestinationExtractedDriverPackDir)

            Dim extractorProcess As New Process()
            With extractorProcess
                .StartInfo = New ProcessStartInfo()
                With .StartInfo
                    .FileName = DriverPackPath
                    .Arguments = String.Format("/s /e={0}{1}{0}", Quote, DestinationExtractedDriverPackDir)
                    .WindowStyle = ProcessWindowStyle.Hidden
                End With
            End With
            extractorProcess.Start()
            extractorProcess.WaitForExit()
            If extractorProcess.ExitCode <> 0 Then
                Throw New Exception(String.Format("The driver pack extractor exited with code {0}.", extractorProcess.ExitCode))
            End If
        Else
            ' CAB (or ZIP) driver packs are unpacked with 7-Zip
            unzipper.SevenZipExecutablePath = Path.Combine(Application.StartupPath, "7z.exe")
            unzipper.ExtractAll(DriverPackPath, DestinationExtractedDriverPackDir)
        End If
    End Sub

    Private Sub bwPakUnpack_RunWorkerCompleted(ByVal sender As System.Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwPakUnpack.RunWorkerCompleted
        ProgressTask2.TaskStatus = IIf(e.Error Is Nothing, ProgressTaskStatus.Succeeded, ProgressTaskStatus.Failed)
        Refresh()
        If e.Error IsNot Nothing Then
            MessageBox.Show(Me, e.Error.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
            DialogResult = Windows.Forms.DialogResult.Cancel
            Close()
            Exit Sub
        End If

        Try
            StatusLbl.Text = "Deleting temporary files..."
            Refresh()
            File.Delete(DriverPackPath)
        Catch ex As Exception

        End Try
        StatusLbl.Text = "Done"
        Refresh()
        DialogResult = Windows.Forms.DialogResult.OK
        Close()
    End Sub
End Class
