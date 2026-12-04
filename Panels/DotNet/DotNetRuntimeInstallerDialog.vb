Imports System.ComponentModel
Imports System.Net
Imports System.Threading.Tasks
Imports DISMTools.Utilities.Converters
Imports DISMTools.Utilities.DotNet

''' <summary>
''' Downloads and installs .NET runtimes. The result is OK only if every runtime required by SDS is present afterwards
''' </summary>
Public Class DotNetRuntimeInstallerDialog

    Private Const ERROR_SUCCESS As Integer = 0
    Private Const ERROR_CANCELLED As Integer = 1223
    Private Const ERROR_INSTALL_USEREXIT As Integer = 1602
    Private Const ERROR_PRODUCT_VERSION As Integer = 1638
    Private Const ERROR_SUCCESS_REBOOT_INITIATED As Integer = 1641
    Private Const ERROR_SUCCESS_REBOOT_REQUIRED As Integer = 3010

    Private ReadOnly packages As List(Of DotNetRuntimePackage)
    Private downloader As WebClient
    Private cancelRequested As Boolean
    Private busy As Boolean

    Public Sub New(packages As List(Of DotNetRuntimePackage))
        InitializeComponent()
        Me.packages = packages
    End Sub

    Private Sub DotNetRuntimeInstallerDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Text = LocalizationService.ForSection("DotNetRuntime")("Window.Title")
        MessageLbl.Text = LocalizationService.ForSection("DotNetRuntime")("Wait.Message")
        StatusLbl.Text = ""
        Cancel_Button.Text = LocalizationService.ForSection("DotNetRuntime")("Cancel.Button")
        BackColor = CurrentTheme.SectionBackgroundColor
        ForeColor = CurrentTheme.ForegroundColor
        Dim handle As IntPtr = WindowHelper.GetWindowHandle(Me)
        WindowHelper.DisableCloseCapability(handle)
        WindowHelper.ToggleDarkTitleBar(handle, CurrentTheme.IsDark)
    End Sub

    Private Async Sub DotNetRuntimeInstallerDialog_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        Dim result As DialogResult = DialogResult.Cancel
        Dim tempDirectory As String = Path.Combine(Path.GetTempPath(), "DT_DotNet_" & Guid.NewGuid().ToString("N"))
        busy = True
        Try
            Directory.CreateDirectory(tempDirectory)
            For Each package As DotNetRuntimePackage In packages
                Await InstallPackageAsync(package, tempDirectory)
            Next
            ' Trust what is on the disk, not the exit codes
            Dim stillMissing As List(Of DotNetRuntimePackage) = DotNetRuntimeHelper.GetMissingSdsRuntimes()
            If stillMissing.Any() Then
                Throw New InvalidOperationException(LocalizationService.ForSection("DotNetRuntime.Error").Format("StillMissing.Message", String.Join(", ", stillMissing.Select(Function(missing) missing.DisplayName))))
            End If
            result = DialogResult.OK
        Catch ex As OperationCanceledException
            DynaLog.LogMessage("The .NET runtime installation has been cancelled.")
        Catch ex As Exception
            DynaLog.LogMessage("Could not install the .NET runtimes. Error message: " & ex.Message)
            ThemedMessageBox.Show(Me, LocalizationService.ForSection("DotNetRuntime.Error").Format("InstallFailed.Message", ex.Message), Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Try
                If Directory.Exists(tempDirectory) Then Directory.Delete(tempDirectory, True)
            Catch ex As Exception
                DynaLog.LogMessage("Could not delete temporary files. Error message: " & ex.Message)
            End Try
            busy = False
        End Try
        DialogResult = result
    End Sub

    Private Async Function InstallPackageAsync(package As DotNetRuntimePackage, tempDirectory As String) As Task
        Dim installerPath As String = Path.Combine(tempDirectory, Path.GetFileName(New Uri(package.Url).LocalPath))
        Await DownloadPackageAsync(package, installerPath)

        ' The installer runs elevated from a directory the user can write to. Keep it open without write sharing
        ' so it can't be replaced after it has been verified.
        Using installerStream As New FileStream(installerPath, FileMode.Open, FileAccess.Read, FileShare.Read)
            Dim isValid As Boolean = Await Task.Run(Function() DotNetRuntimeHelper.MatchesSha512(installerStream, package.Sha512))
            If Not isValid Then
                Throw New InvalidDataException(LocalizationService.ForSection("DotNetRuntime.Error").Format("HashMismatch.Message", package.DisplayName))
            End If
            If cancelRequested Then Throw New OperationCanceledException()

            ' Stopping an installation midway could leave it half done
            Cancel_Button.Enabled = False
            StatusLbl.Text = LocalizationService.ForSection("DotNetRuntime").Format("Installing.Label", package.DisplayName)
            DownloadProgress.Style = ProgressBarStyle.Marquee

            Dim exitCode As Integer = Await Task.Run(Function() RunInstaller(installerPath))
            DynaLog.LogMessage(package.DisplayName & " installer exit code: " & exitCode)
            Select Case exitCode
                Case ERROR_SUCCESS, ERROR_PRODUCT_VERSION, ERROR_SUCCESS_REBOOT_INITIATED, ERROR_SUCCESS_REBOOT_REQUIRED
                    ' Installed, or a newer version is already there
                Case ERROR_INSTALL_USEREXIT, ERROR_CANCELLED
                    Throw New OperationCanceledException()
                Case Else
                    Throw New InvalidOperationException(LocalizationService.ForSection("DotNetRuntime.Error").Format("ExitCode.Message", package.DisplayName, exitCode))
            End Select
        End Using
    End Function

    Private Async Function DownloadPackageAsync(package As DotNetRuntimePackage, installerPath As String) As Task
        If cancelRequested Then Throw New OperationCanceledException()
        DynaLog.LogMessage("Downloading " & package.Url & "...")
        DownloadProgress.Style = ProgressBarStyle.Blocks
        DownloadProgress.Value = 0
        StatusLbl.Text = LocalizationService.ForSection("DotNetRuntime").Format("Downloading.Label", package.DisplayName)
        Cancel_Button.Enabled = True

        ServicePointManager.SecurityProtocol = ServicePointManager.SecurityProtocol Or SecurityProtocolType.Tls12
        Using client As New WebClient()
            downloader = client
            AddHandler client.DownloadProgressChanged,
                Sub(sender As Object, e As DownloadProgressChangedEventArgs)
                    DownloadProgress.Value = e.ProgressPercentage
                    StatusLbl.Text = LocalizationService.ForSection("DotNetRuntime").Format("DownloadProgress.Label", package.DisplayName,
                                                                                            BytesToReadableSize(e.BytesReceived), BytesToReadableSize(e.TotalBytesToReceive))
                End Sub
            Try
                Await client.DownloadFileTaskAsync(New Uri(package.Url), installerPath)
            Catch ex As Exception When cancelRequested
                Throw New OperationCanceledException()
            Finally
                downloader = Nothing
            End Try
        End Using
    End Function

    Private Shared Function RunInstaller(installerPath As String) As Integer
        Try
            Using installer As Process = Process.Start(New ProcessStartInfo() With {
                    .FileName = installerPath,
                    .Arguments = "/install /quiet /norestart",
                    .UseShellExecute = True,
                    .Verb = "runas"
                })
                installer.WaitForExit()
                Return installer.ExitCode
            End Using
        Catch ex As Win32Exception When ex.NativeErrorCode = ERROR_CANCELLED
            ' The elevation prompt was declined
            Return ERROR_CANCELLED
        End Try
    End Function

    Private Sub Cancel_Button_Click(sender As Object, e As EventArgs) Handles Cancel_Button.Click
        cancelRequested = True
        Cancel_Button.Enabled = False
        If downloader IsNot Nothing Then downloader.CancelAsync()
    End Sub

    Private Sub DotNetRuntimeInstallerDialog_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If busy Then e.Cancel = True
    End Sub

End Class
