Imports System.IO
Imports System.Threading
Imports SdsManager.Api
Imports SdsManager.Api.Models
Imports SdsManager.Controls
Imports SdsManager.Services

Namespace Dialogs

    ''' <summary>
    ''' Moves the deployment root (SDSREMINST) of the SDS server on this computer to another folder.
    ''' The work itself is done by <see cref="DeploymentRootMover"/>.
    ''' </summary>
    Public Class DeploymentRootMoveDialog

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("DeploymentRootMoveDialog")

        ''' <summary>HTTP port of the SDS server.</summary>
        Private Const ApiPort As Integer = 8350

        Private ReadOnly m_api As SdsApi
        Private ReadOnly m_root As String
        Private ReadOnly m_settingsFile As String
        Private ReadOnly m_dataFolder As String
        Private ReadOnly m_measureCancel As New CancellationTokenSource()
        Private m_size As FolderSize
        Private m_measureError As String
        Private m_cancel As CancellationTokenSource
        Private m_running As Boolean
        Private m_progressHeight As Integer
        Private m_moved As Boolean

        ''' <summary>For the designer.</summary>
        Public Sub New()
            InitializeComponent()
            LocalizeControls()
            ThemeHelper.ApplyColors(Me)
        End Sub

        Public Sub New(api As SdsApi, server As ServerStatus, settingsFile As String)
            Me.New()
            m_api = api
            m_root = server.Root
            m_settingsFile = settingsFile
            m_dataFolder = server.DataDirectory
            lblCurrent.Text = m_root
            Dim folderTarget As New Controls.FileDropTarget(txtFolder, Nothing, Sub(folder As String, location As Point) UseFolder(folder))
        End Sub

        ''' <summary>Where the deployment root is after the move.</summary>
        Public ReadOnly Property NewRoot As String
            Get
                Return txtFolder.Text
            End Get
        End Property

        ''' <summary>The progress and the log appear once the move starts.</summary>
        Protected Overrides Sub OnLoad(e As EventArgs)
            MyBase.OnLoad(e)
            m_progressHeight = pnlBody.Height - lblStage.Top
            ShowProgressArea(False)
            CenterToParent()
        End Sub

        Private Sub ShowProgressArea(show As Boolean)
            If lblStage.Visible = show Then Exit Sub
            For Each part As Control In New Control() {lblStage, barProgress, txtLog}
                part.Visible = show
            Next
            ClientSize = New Size(ClientSize.Width, ClientSize.Height + If(show, m_progressHeight, -m_progressHeight))
            Dim area As Rectangle = Screen.FromControl(Me).WorkingArea
            If Bottom > area.Bottom Then Top = Math.Max(area.Top, area.Bottom - Height)
        End Sub

        Protected Overrides Async Sub OnShown(e As EventArgs)
            MyBase.OnShown(e)
            txtFolder.Focus()
            UpdateInfo()
            Try
                m_size = Await Task.Run(Function() DeploymentRootMover.Measure(m_root, m_measureCancel.Token))
            Catch ex As OperationCanceledException
                Exit Sub
            Catch ex As Exception
                m_measureError = ex.Message
            End Try
            If Not IsDisposed AndAlso Not m_running Then UpdateInfo()
        End Sub

#Region "New folder"

        Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
            Using dialog As New FolderBrowserDialog()
                dialog.Description = Loc("ChooseWhereSDSREMINSTGoesPick.Message")
                dialog.ShowNewFolderButton = True
                If dialog.ShowDialog(Me) = DialogResult.OK Then UseFolder(dialog.SelectedPath)
            End Using
        End Sub

        ''' <summary>Takes a folder that was chosen or dropped; a volume root or a folder with content gets SDSREMINST in it.</summary>
        Private Sub UseFolder(folder As String)
            Try
                If Path.GetPathRoot(folder) = folder OrElse Directory.EnumerateFileSystemEntries(folder).Any() Then folder = Path.Combine(folder, ServerPreparer.RemoteInstallFolderName)
            Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
                ' The check under the box tells what is wrong with the folder.
            End Try
            txtFolder.Text = folder
        End Sub

        Private Sub txtFolder_TextChanged(sender As Object, e As EventArgs) Handles txtFolder.TextChanged
            UpdateInfo()
        End Sub

        Private Function CheckFolder() As RootMoveCheck
            Return DeploymentRootMover.Check(m_root, txtFolder.Text, m_settingsFile, m_dataFolder, m_size)
        End Function

        ''' <summary>Shows under the box how the folder would be moved, or why it cannot be used.</summary>
        Private Sub UpdateInfo()
            If m_root Is Nothing OrElse m_running OrElse m_moved Then Exit Sub
            Dim sizeText As String = If(m_size Is Nothing, "", Loc.Format("FileS.Message", Ui.FormatBytes(m_size.Bytes), m_size.Files))
            If m_measureError IsNot Nothing Then
                ShowInfo(Loc.Format("CurrentFolderCouldNotRead.Message", m_measureError), Ui.Bad)
                chkDeleteOld.Enabled = False
                btnOk.Enabled = False
                Exit Sub
            End If
            If txtFolder.Text.Trim().Length = 0 Then
                ShowInfo(If(m_size Is Nothing, Loc("MeasuringCurrentFolder.Message"), sizeText), Ui.Muted)
                chkDeleteOld.Enabled = True
                btnOk.Enabled = False
                Exit Sub
            End If

            Dim check As RootMoveCheck = CheckFolder()
            chkDeleteOld.Enabled = check.Problem IsNot Nothing OrElse Not check.SameVolume
            btnOk.Enabled = check.Problem Is Nothing AndAlso (check.SameVolume OrElse m_size IsNot Nothing)
            If check.Problem IsNot Nothing Then
                ShowInfo(check.Problem, Ui.Bad)
            ElseIf check.SameVolume Then
                ShowInfo(Loc("SameVolumeFolderOnlyRenamed.Message"), Ui.Muted)
            ElseIf m_size Is Nothing Then
                ShowInfo(Loc("MeasuringCurrentFolder.Message"), Ui.Muted)
            Else
                Dim text As String = Loc.Format("AnotherVolumeEverythingCopiedAre.Message", sizeText, Ui.FormatBytes(check.FreeBytes))
                ShowInfo(If(check.Warning Is Nothing, text, text & " " & check.Warning), If(check.Warning Is Nothing, Ui.Muted, Ui.Warn))
            End If
        End Sub

        Private Sub ShowInfo(text As String, color As Color)
            lblInfo.Text = text
            lblInfo.ForeColor = color
        End Sub

#End Region

#Region "Moving"

        Private Async Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
            btnOk.Enabled = False
            Try
                Await MoveAsync()
            Catch ex As Exception
                ShowInfo(Ui.DescribeError(ex), Ui.Bad)
                btnOk.Enabled = True
            End Try
        End Sub

        Private Async Function MoveAsync() As Task
            Dim check As RootMoveCheck = CheckFolder()
            If check.Problem IsNot Nothing Then
                ShowInfo(check.Problem, Ui.Bad)
                Return
            End If
            Dim busy As String = Await DescribeRunningWorkAsync()
            If busy IsNot Nothing Then
                ShowInfo(busy, Ui.Warn)
                btnOk.Enabled = True
                Return
            End If
            Dim deleteOld As Boolean = chkDeleteOld.Checked AndAlso Not check.SameVolume
            Dim connections As Integer = Await Task.Run(Function() DeploymentRootMover.CountShareConnections(m_root))
            If Not Ui.Confirm(Me, Text, Loc.Format("MoveSDSSharpPXEStopUntil.Message", m_root, check.NewRoot, Environment.NewLine, If(connections > 0, Loc.Format("ConnectionSImagesDriversShares.Message", connections), ""), If(deleteOld, Loc("OldFolderDeletedGoodOnce.Message"), ""))) Then
                btnOk.Enabled = True
                Return
            End If

            txtFolder.Text = check.NewRoot
            SetRunning(True)
            txtLog.Clear()
            m_cancel = New CancellationTokenSource()
            Dim options As New RootMoveOptions With {.CurrentRoot = m_root, .NewRoot = check.NewRoot, .SettingsFile = m_settingsFile, .DeleteOldFolder = deleteOld}
            Dim mover As New DeploymentRootMover(options, AddressOf ReadServerRootAsync, AddressOf AppendLog, New Progress(Of ServerPrepProgress)(AddressOf ShowProgress))
            Try
                Await mover.RunAsync(m_cancel.Token)
                m_moved = True
                If mover.Warnings.Count > 0 Then
                    ShowInfo(Loc.Format("DeploymentFolderWasMoved.Message", String.Join(" ", mover.Warnings)), Ui.Warn)
                Else
                    ShowInfo(Loc.Format("DeploymentFolderWasMovedServer.Message", If(check.SameVolume OrElse deleteOld, "", Loc("OldFolderStillThereDelete.Message"))), Ui.Good)
                End If
            Catch ex As OperationCanceledException
                ShowInfo(Loc("MoveWasCancelledServerWas.Message"), Ui.Warn)
            Catch ex As Exception
                ShowInfo(ex.Message, Ui.Bad)
            Finally
                m_cancel.Dispose()
                m_cancel = Nothing
                SetRunning(False)
            End Try
        End Function

        ''' <summary>What the server is doing that the move would break, or Nothing.</summary>
        Private Async Function DescribeRunningWorkAsync() As Task(Of String)
            Dim jobs As List(Of Job) = Await m_api.GetJobsAsync()
            Dim active As Integer = jobs.Where(Function(j As Job) Not j.IsFinished).Count()
            If active > 0 Then Return Loc.Format("JobSAreQueuedRunning.Message", active)
            Dim casts As List(Of MulticastDto) = Await m_api.GetMulticastAsync()
            Dim sending As Integer = casts.Where(Function(c As MulticastDto) c.State = "Active").Count()
            If sending > 0 Then Return Loc.Format("MulticastTransmissionSAreActive.Message", sending)
            Return Nothing
        End Function

        ''' <summary>
        ''' The deployment root the running server reports. The restart can end the session of this
        ''' window, so the Windows account, an administrator of this computer, is tried next.
        ''' </summary>
        Private Async Function ReadServerRootAsync() As Task(Of String)
            Try
                Dim status As ServerStatus = Await m_api.GetServerAsync()
                Return status.Root
            Catch ex As Exception
                Trace.TraceInformation("The session did not answer after the restart: {0}", ex.Message)
            End Try
            Using client As New SdsRestClient(New SdsServerEndpoint("localhost", False, ApiPort), SdsAuthMode.Windows, Nothing, TimeSpan.FromSeconds(10))
                Dim status As ServerStatus = Await New SdsApi(client).GetServerAsync()
                Return status.Root
            End Using
        End Function

        Private Sub SetRunning(running As Boolean)
            m_running = running
            txtFolder.ReadOnly = running OrElse m_moved
            btnBrowse.Enabled = Not running AndAlso Not m_moved
            chkDeleteOld.Enabled = Not running AndAlso Not m_moved
            btnOk.Enabled = Not running AndAlso Not m_moved
            btnOk.Visible = Not m_moved
            btnCancel.Enabled = True
            btnCancel.Text = If(m_moved, Loc("Close.Label"), Loc("btnCancel.Text"))
            If running Then
                ShowProgressArea(True)
                ShowInfo(Loc("DoNotTurnOffServer.Message"), Ui.Warn)
            Else
                lblStage.Text = ""
                If Not m_moved Then barProgress.Value = 0
            End If
        End Sub

        Private Sub ShowProgress(value As ServerPrepProgress)
            ' Reports are posted, so the last ones can arrive after the end.
            If Not m_running Then Exit Sub
            barProgress.Value = Math.Max(0, Math.Min(100, value.Percent))
            lblStage.Text = If(value.Detail, "")
        End Sub

        ''' <summary>Adds a line to the log. Called from worker threads too.</summary>
        Private Sub AppendLog(line As String)
            If InvokeRequired Then
                BeginInvoke(New Action(Of String)(AddressOf AppendLog), line)
                Exit Sub
            End If
            If line.Length = 0 AndAlso txtLog.TextLength = 0 Then Exit Sub
            txtLog.AppendText(line & Environment.NewLine)
        End Sub

        Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
            If m_running Then
                RequestCancel()
            Else
                DialogResult = If(m_moved, DialogResult.OK, DialogResult.Cancel)
            End If
        End Sub

        Private Sub RequestCancel()
            If m_cancel Is Nothing OrElse m_cancel.IsCancellationRequested Then Exit Sub
            m_cancel.Cancel()
            btnCancel.Enabled = False
            ShowInfo(Loc("CancellingServerPutBackAs.Message"), Ui.Warn)
        End Sub

        Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
            ' The server is stopped halfway: finish, or put everything back first.
            If m_running Then
                e.Cancel = True
                RequestCancel()
            Else
                m_measureCancel.Cancel()
                If m_moved Then DialogResult = DialogResult.OK
            End If
            MyBase.OnFormClosing(e)
        End Sub

#End Region

        ''' <summary>Shows the texts of the designer in the language of the program (see the [DeploymentRootMoveDialog] section of the language files).</summary>
        Private Sub LocalizeControls()
            Text = Loc("Form.Text")
            lblIntro.Text = Loc("lblIntro.Text")
            lblCurrentCaption.Text = Loc("lblCurrentCaption.Text")
            lblFolder.Text = Loc("lblFolder.Text")
            btnBrowse.Text = Loc("btnBrowse.Text")
            chkDeleteOld.Text = Loc("chkDeleteOld.Text")
            btnCancel.Text = Loc("btnCancel.Text")
            btnOk.Text = Loc("btnOk.Text")
        End Sub

    End Class

End Namespace
