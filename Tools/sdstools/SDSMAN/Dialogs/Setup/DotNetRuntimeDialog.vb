Imports System.ComponentModel
Imports System.IO
Imports System.Net
Imports SdsManager.Controls
Imports SdsManager.Services

Namespace Dialogs

    ''' <summary>
    ''' Downloads and installs .NET runtimes. DialogResult is OK only when every runtime SDS needs is
    ''' present afterwards. EnsureInstalled asks first, and shows it only when one is missing.
    ''' </summary>
    Public Class DotNetRuntimeDialog

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("DotNetRuntimeDialog")

        Private Const SdsName As String = "System Deployment Services"

        ' Exit codes of the installers
        Private Const ErrorSuccess As Integer = 0
        Private Const ErrorCancelled As Integer = 1223
        Private Const ErrorInstallUserExit As Integer = 1602
        Private Const ErrorProductVersion As Integer = 1638
        Private Const ErrorSuccessRebootInitiated As Integer = 1641
        Private Const ErrorSuccessRebootRequired As Integer = 3010

        Private ReadOnly m_packages As List(Of DotNetRuntimePackage)
        Private m_downloader As WebClient
        Private m_cancelRequested As Boolean
        Private m_busy As Boolean

        ''' <summary>For the designer.</summary>
        Public Sub New()
            InitializeComponent()
            LocalizeControls()
            ThemeHelper.ApplyColors(Me)
        End Sub

        Public Sub New(packages As List(Of DotNetRuntimePackage))
            Me.New()
            m_packages = packages
        End Sub

        ''' <summary>
        ''' Makes sure that the .NET runtimes SDS needs are installed, offering to install the missing ones.
        ''' </summary>
        ''' <returns>Whether SDS can run.</returns>
        Public Shared Function EnsureInstalled(owner As IWin32Window) As Boolean
            Dim missing As List(Of DotNetRuntimePackage) = DotNetRuntimes.GetMissing()
            If missing.Count = 0 Then Return True

            Dim names As String = String.Join(Environment.NewLine, missing.Select(Function(package As DotNetRuntimePackage) "- " & package.DisplayName))
            If ThemedMessageBox.Show(owner, Loc.Format("Install.Question", names), SdsName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return False
            If DotNetRuntimes.IsConnectionMetered() AndAlso
               ThemedMessageBox.Show(owner, Loc("Metered.Question"), SdsName, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return False

            Using dialog As New DotNetRuntimeDialog(missing)
                If owner Is Nothing Then dialog.StartPosition = FormStartPosition.CenterScreen
                Return dialog.ShowDialog(owner) = DialogResult.OK
            End Using
        End Function

        Protected Overrides Async Sub OnShown(e As EventArgs)
            MyBase.OnShown(e)
            If m_packages Is Nothing Then Exit Sub

            Dim result As DialogResult = DialogResult.Cancel
            Dim folder As String = Path.Combine(Path.GetTempPath(), "SDSMAN_DotNet_" & Guid.NewGuid().ToString("N"))
            m_busy = True
            Try
                Directory.CreateDirectory(folder)
                For Each package As DotNetRuntimePackage In m_packages
                    Await InstallAsync(package, folder)
                Next
                ' Trust what is on the disk, not the exit codes
                Dim stillMissing As List(Of DotNetRuntimePackage) = DotNetRuntimes.GetMissing()
                If stillMissing.Count > 0 Then
                    Throw New InvalidOperationException(Loc.Format("StillMissing.Message", String.Join(", ", stillMissing.Select(Function(package As DotNetRuntimePackage) package.DisplayName))))
                End If
                result = DialogResult.OK
            Catch ex As OperationCanceledException
                ' Cancelled here, or in the UAC prompt
            Catch ex As Exception
                ThemedMessageBox.Show(Me, Loc.Format("InstallFailed.Message", ex.Message), Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                Try
                    If Directory.Exists(folder) Then Directory.Delete(folder, True)
                Catch ex As Exception
                    Trace.WriteLine("Could not delete " & folder & ": " & ex.Message)
                End Try
                m_busy = False
            End Try
            DialogResult = result
        End Sub

        Private Async Function InstallAsync(package As DotNetRuntimePackage, folder As String) As Task
            Dim installer As String = Path.Combine(folder, Path.GetFileName(New Uri(package.Url).LocalPath))
            Await DownloadAsync(package, installer)

            ' The installer runs elevated from a folder the user can write to. Keep it open without write sharing,
            ' so it cannot be replaced after it was checked.
            Using content As New FileStream(installer, FileMode.Open, FileAccess.Read, FileShare.Read)
                If Not Await Task.Run(Function() DotNetRuntimes.MatchesSha512(content, package.Sha512)) Then
                    Throw New InvalidDataException(Loc.Format("HashMismatch.Message", package.DisplayName))
                End If
                If m_cancelRequested Then Throw New OperationCanceledException()

                ' Stopping an installation midway could leave it half done
                btnCancel.Enabled = False
                lblStatus.Text = Loc.Format("Installing.Label", package.DisplayName)
                barProgress.Style = ProgressBarStyle.Marquee

                Dim exitCode As Integer = Await Task.Run(Function() RunInstaller(installer))
                Select Case exitCode
                    Case ErrorSuccess, ErrorProductVersion, ErrorSuccessRebootInitiated, ErrorSuccessRebootRequired
                        ' Installed, or a newer version is already there
                    Case ErrorInstallUserExit, ErrorCancelled
                        Throw New OperationCanceledException()
                    Case Else
                        Throw New InvalidOperationException(Loc.Format("ExitCode.Message", package.DisplayName, exitCode))
                End Select
            End Using
        End Function

        Private Async Function DownloadAsync(package As DotNetRuntimePackage, target As String) As Task
            If m_cancelRequested Then Throw New OperationCanceledException()
            barProgress.Style = ProgressBarStyle.Blocks
            barProgress.Value = 0
            lblStatus.Text = Loc.Format("Downloading.Label", package.DisplayName)
            btnCancel.Enabled = True

            Using client As New WebClient()
                m_downloader = client
                AddHandler client.DownloadProgressChanged,
                    Sub(sender As Object, e As DownloadProgressChangedEventArgs)
                        barProgress.Value = e.ProgressPercentage
                        lblStatus.Text = Loc.Format("DownloadProgress.Label", package.DisplayName, Ui.FormatBytes(e.BytesReceived), Ui.FormatBytes(e.TotalBytesToReceive))
                    End Sub
                Try
                    Await client.DownloadFileTaskAsync(New Uri(package.Url), target)
                Catch ex As Exception When m_cancelRequested
                    Throw New OperationCanceledException()
                Finally
                    m_downloader = Nothing
                End Try
            End Using
        End Function

        Private Shared Function RunInstaller(installer As String) As Integer
            Try
                Using p As Process = Process.Start(New ProcessStartInfo(installer, "/install /quiet /norestart") With {.UseShellExecute = True, .Verb = "runas"})
                    p.WaitForExit()
                    Return p.ExitCode
                End Using
            Catch ex As Win32Exception When ex.NativeErrorCode = ErrorCancelled
                ' The UAC prompt was declined
                Return ErrorCancelled
            End Try
        End Function

        Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
            m_cancelRequested = True
            btnCancel.Enabled = False
            If m_downloader IsNot Nothing Then m_downloader.CancelAsync()
        End Sub

        ''' <summary>The X and Alt+F4 cancel the download; the window closes once it has stopped.</summary>
        Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
            If m_busy Then
                e.Cancel = True
                If btnCancel.Enabled Then btnCancel.PerformClick()
            End If
            MyBase.OnFormClosing(e)
        End Sub

        ''' <summary>Shows the texts of the designer in the language of the program (see the [DotNetRuntimeDialog] section of the language files).</summary>
        Private Sub LocalizeControls()
            Text = Loc("Form.Text")
            lblMessage.Text = Loc("lblMessage.Text")
            btnCancel.Text = Loc("btnCancel.Text")
            lblStatus.Text = ""
        End Sub

    End Class

End Namespace
