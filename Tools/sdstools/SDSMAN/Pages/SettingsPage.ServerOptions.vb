Imports System.IO
Imports SdsManager.Api.Models
Imports SdsManager.Controls
Imports SdsManager.Dialogs
Imports SdsManager.Services

Namespace Pages

    ' The Server options tab: staging cleanup, the PXECORE boot image, the place of the deployment
    ' folder and the members of the SDS security groups. These are done on the server machine itself, not through the API,
    ' so the tab only works when SDS Manager runs on the SDS server as a Windows administrator
    ' (being an SDS administrator is not enough).
    Partial Public Class SettingsPage

        ' Whether the tab can be used; checked once, the answer does not change while the page lives.
        Private m_serverOptionsChecked As Boolean
        Private m_serverOptionsAvailable As Boolean
        Private m_server As ServerStatus
        Private m_hostConfig As ServerHostConfig
        Private m_bootImage As String

#Region "Availability"

        Private Async Function LoadServerOptionsAsync() As Task
            If Not m_serverOptionsChecked Then
                m_serverOptionsChecked = True
                m_serverOptionsAvailable = Await CheckServerOptionsAsync()
                pnlServerOptions.Enabled = m_serverOptionsAvailable
            End If
            If m_serverOptionsAvailable Then Await RefreshServerOptionsAsync()
        End Function

        ''' <summary>Both conditions: a Windows administrator (elevated), and SDS Manager running on the SDS server.</summary>
        Private Async Function CheckServerOptionsAsync() As Task(Of Boolean)
            ' The descriptions show even when the tab is unavailable. "Domain controller" is only
            ' said once we know this computer is the server.
            m_hostConfig = Await Task.Run(Function() ServerHost.ReadConfig())
            ShowServerOptionDescriptions(False)
            UpdateGroupButtons()

            Dim reasons As New List(Of String)()

            Select Case ServerHost.GetWindowsAdminState()
                Case WindowsAdminState.NotAdministrator
                    reasons.Add(Loc("YourWindowsAccountNotMember.Message"))
                Case WindowsAdminState.NotElevated
                    reasons.Add(Loc("SDSManagerNotRunningAdministrator.Message"))
            End Select

            Dim onServer As Boolean = Await ServerHost.IsThisMachineAsync(Context.ServerHost)
            If onServer Then
                ' The host is this machine; make sure the server's folders are really here.
                m_server = Await Api.GetServerAsync()
                onServer = m_server.Root IsNot Nothing AndAlso Directory.Exists(m_server.Root)
            End If
            If Not onServer Then
                reasons.Add(Loc.Format("SDSManagerConnectedWhichNot.Message", Context.ServerHost))
            End If

            If reasons.Count = 0 Then
                lblServerOptionsState.ForeColor = Ui.Muted
                lblServerOptionsState.Text = Loc("TheseOptionsWorkDirectlyFiles.Message")
                Return True
            End If
            lblServerOptionsState.ForeColor = Ui.Warn
            lblServerOptionsState.Text = Loc.Format("ServerOptionsAreOnlyAvailable.Message", String.Join(Environment.NewLine, reasons.Select(Function(r) "•  " & r)))
            FitServerOptions()
            Return False
        End Function

#End Region

#Region "Showing"

        Private Async Function RefreshServerOptionsAsync() As Task
            m_server = Await Api.GetServerAsync()
            m_hostConfig = Await Task.Run(Function() ServerHost.ReadConfig())
            ShowServerOptionDescriptions(ServerHost.IsDomainController())
            Await ShowStagingAsync()
            ShowBootImage()
            ShowDeploymentRoot()
            Await ShowGroupsAsync()
            FitServerOptions()
        End Function

        ''' <summary>
        ''' Describes each option in the words of the server documentation. Shown also while the
        ''' tab is unavailable, so the user can read what it would do.
        ''' </summary>
        Private Sub ShowServerOptionDescriptions(isDomainController As Boolean)
            lblStagingInfo.Text = Loc.Format("StagingFolderServerTemporaryFiles.Message", m_hostConfig.StagingRetentionHours)
            lblBootInfo.Text =
                Loc("ComputersStartNetworkLoadWindows.Message")
            lblRootInfo.Text =
                Loc("DeploymentFolderSDSREMINSTHoldsBoot.Message")
            lblGroupsInfo.Text = Loc.Format("MembersCanSeeChangeEverything.Message", m_hostConfig.AdministratorsGroup, m_hostConfig.OperatorsGroup, If(isDomainController, Loc("ServerDomainControllerTheseAre.Message"), ""))
            lblGroupsHeading.Text = Loc.Format("And.Label", m_hostConfig.AdministratorsGroup, m_hostConfig.OperatorsGroup)
            lblAdministrators.Text = m_hostConfig.AdministratorsGroup
            lblOperators.Text = m_hostConfig.OperatorsGroup
        End Sub

        Private Async Function ShowStagingAsync() As Task
            Dim dataDirectory As String = m_server.DataDirectory
            Dim items As Integer = 0
            Dim bytes As Long = Await Task.Run(Function() ServerHost.MeasureStaging(dataDirectory, items))
            lblStagingSize.Text = If(items = 0,
                Loc.Format("StagingEmpty.Message", ServerHost.StagingFolder(dataDirectory)),
                Loc.Format("ItemS.Label", Ui.FormatBytes(bytes), items, ServerHost.StagingFolder(dataDirectory)))
            btnCleanStaging.Enabled = items > 0
        End Function

        Private Sub ShowBootImage()
            m_bootImage = ServerHost.BootImagePath(m_server.Folders.PxeCore)
            If File.Exists(m_bootImage) Then
                Dim info As New FileInfo(m_bootImage)
                lblBootImage.Text = Loc.Format("Changed.Label", m_bootImage, Environment.NewLine, Ui.FormatBytes(info.Length), Ui.FormatDate(info.LastWriteTime))
                btnReplaceBootImage.Text = Loc("btnReplaceBootImage.Text")
            Else
                lblBootImage.Text = Loc.Format("ThereNoBootImageYet.Message", m_bootImage, Environment.NewLine)
                btnReplaceBootImage.Text = Loc("AddBootImage.Message")
            End If
        End Sub

        Private Sub ShowDeploymentRoot()
            ' Without the settings file of the server there is nothing to write the new folder to.
            btnMoveRoot.Enabled = m_hostConfig.SourceFile IsNot Nothing
            lblRoot.Text = If(btnMoveRoot.Enabled, m_server.Root,
                              Loc.Format("CannotMovedAppsettingsJsonServer.Message", m_server.Root, Environment.NewLine))
        End Sub

        Private Async Function ShowGroupsAsync() As Task
            Await ShowGroupAsync(m_hostConfig.AdministratorsGroup, lblAdministrators, lvAdministrators)
            Await ShowGroupAsync(m_hostConfig.OperatorsGroup, lblOperators, lvOperators)
            UpdateGroupButtons()
        End Function

        Private Shared Async Function ShowGroupAsync(group As String, caption As Label, list As ListView) As Task
            caption.Text = group
            ' No color of its own: it follows the page, also when the color mode changes while it is open.
            caption.ForeColor = Color.Empty
            list.Items.Clear()
            Try
                Dim members As List(Of GroupMember) = Await Task.Run(Function() ServerHost.GetGroupMembers(group))
                For Each member As GroupMember In members
                    Dim item As New ListViewItem(New String() {member.Name, member.Kind}) With {.Tag = member}
                    list.Items.Add(item)
                Next
                If members.Count = 0 Then caption.Text = Loc.Format("NoMembers.Label", group)
            Catch ex As Exception
                caption.Text = String.Format("{0}  -  {1}", group, Ui.DescribeError(ex))
                caption.ForeColor = Ui.Bad
            End Try
        End Function

        Private Sub UpdateGroupButtons()
            btnRemoveAdministrator.Enabled = lvAdministrators.SelectedItems.Count > 0
            btnRemoveOperator.Enabled = lvOperators.SelectedItems.Count > 0
        End Sub

        ''' <summary>Wraps the descriptions to the width of the tab.</summary>
        Private Sub FitServerOptions()
            Dim width As Integer = Math.Max(WindowHelper.ScaleLogical(400), pnlServerOptions.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - WindowHelper.ScaleLogical(8))
            lblServerOptionsState.MaximumSize = New Size(tpServerOptions.ClientSize.Width - tpServerOptions.Padding.Horizontal, 0)
            For Each lbl As Label In {lblStagingInfo, lblBootInfo, lblBootImage, lblRootInfo, lblRoot, lblGroupsInfo, lblGroupsHeading}
                lbl.MaximumSize = New Size(width, 0)
            Next
            lblStagingSize.MaximumSize = New Size(Math.Max(WindowHelper.ScaleLogical(200), width - btnCleanStaging.Width - WindowHelper.ScaleLogical(16)), 0)
        End Sub

#End Region

#Region "Actions"

        Private Sub btnCleanStaging_Click(sender As Object, e As EventArgs) Handles btnCleanStaging.Click
            RunAction(AddressOf CleanStagingAsync)
        End Sub

        Private Async Function CleanStagingAsync() As Task
            ' Running jobs read their uploads from staging and write their exports there.
            Dim jobs As List(Of Job) = Await Api.GetJobsAsync()
            Dim active As Integer = jobs.Where(Function(j) Not j.IsFinished).Count()
            If active > 0 Then
                ShowStatus(Loc.Format("JobSAreQueuedRunning.Message", active), Ui.Warn)
                Return
            End If
            If Not Confirm(Loc("btnCleanStaging.Text"),
                           Loc("DeleteEveryTemporaryFileStaging.Message")) Then Return

            Dim dataDirectory As String = m_server.DataDirectory
            Dim result As StagingCleanupResult = Await Task.Run(Function() ServerHost.CleanStaging(dataDirectory))
            Await ShowStagingAsync()
            If result.ItemsSkipped > 0 Then
                ShowStatus(Loc.Format("FreedFileSAreUse.Message", Ui.FormatBytes(result.BytesFreed), result.ItemsSkipped), Ui.Warn)
            Else
                Notify(Loc.Format("StagingCleanedUpFreed.Message", Ui.FormatBytes(result.BytesFreed)))
            End If
        End Function

        Private Sub btnReplaceBootImage_Click(sender As Object, e As EventArgs) Handles btnReplaceBootImage.Click
            RunAction(AddressOf ChooseBootImageAsync)
        End Sub

        Private Async Function ChooseBootImageAsync() As Task
            Dim source As String
            Using picker As New OpenFileDialog With {
                .Title = Loc("ChooseNewBootImage.Label"),
                .Filter = Loc("WindowsPEBootImageWim.Message")}
                If picker.ShowDialog(OwnerWindow) <> DialogResult.OK Then Return
                source = picker.FileName
            End Using
            Await ReplaceBootImageAsync(source)
        End Function

        Private Sub btnCreateBootImage_Click(sender As Object, e As EventArgs) Handles btnCreateBootImage.Click
            RunAction(AddressOf CreateBootImageAsync)
        End Sub

        ''' <summary>Creates a DTPE boot image in the place of the current one.</summary>
        Private Function CreateBootImageAsync() As Task
            Using dialog As New BootImageCreateDialog(m_bootImage, ServerPreparer.FindPackageFolder())
                If RunDialog(dialog) Then
                    ShowBootImage()
                    Notify(Loc("BootImageReplacedComputersStart.Message"))
                End If
            End Using
            Return Task.FromResult(True)
        End Function

        ''' <summary>Checks and confirms a boot image that was chosen or dropped, then copies it in place.</summary>
        Private Async Function ReplaceBootImageAsync(source As String) As Task
            If String.Equals(Path.GetFullPath(source), m_bootImage, StringComparison.OrdinalIgnoreCase) Then
                ShowStatus(Loc("FileAlreadyBootImage.Message"), Ui.Warn)
                Return
            End If
            If Not ServerHost.IsWimFile(source) Then
                ShowStatus(Loc.Format("NotWIMFile.Message", Path.GetFileName(source)), Ui.Bad)
                Return
            End If
            Dim exists As Boolean = File.Exists(m_bootImage)
            If Not Confirm(Loc("ReplaceBootImage.Label"),
                           Loc.Format("UseAsBootImageCopied.Message", source, Environment.NewLine, m_bootImage, If(exists, Loc("CurrentBootImageKeptAs.Message"), ""))) Then Return

            Dim target As String = m_bootImage
            Await TransferProgressDialog.RunAsync(Of Boolean)(OwnerWindow, Loc("ReplaceBootImage.Label"), Loc.Format("Copying.Message", Path.GetFileName(source)),
                Async Function(progress, token)
                    Await ServerHost.ReplaceBootImageAsync(source, target, progress, token)
                    Return True
                End Function)
            ShowBootImage()
            Notify(Loc("BootImageReplacedComputersStart.Message"))
        End Function

        Private Sub btnMoveRoot_Click(sender As Object, e As EventArgs) Handles btnMoveRoot.Click
            RunAction(AddressOf MoveRootAsync)
        End Sub

        Private Async Function MoveRootAsync() As Task
            Dim root As String
            Using dialog As New DeploymentRootMoveDialog(Api, m_server, m_hostConfig.SourceFile)
                If Not RunDialog(dialog) Then Return
                root = dialog.NewRoot
            End Using
            Notify(Loc.Format("DeploymentFolderNow.Message", root))
            Await RefreshServerOptionsAsync()
        End Function

        Private Sub btnAddAdministrator_Click(sender As Object, e As EventArgs) Handles btnAddAdministrator.Click
            RunAction(Function() AddMemberAsync(m_hostConfig.AdministratorsGroup))
        End Sub

        Private Sub btnAddOperator_Click(sender As Object, e As EventArgs) Handles btnAddOperator.Click
            RunAction(Function() AddMemberAsync(m_hostConfig.OperatorsGroup))
        End Sub

        Private Sub btnRemoveAdministrator_Click(sender As Object, e As EventArgs) Handles btnRemoveAdministrator.Click
            RunAction(Function() RemoveMemberAsync(m_hostConfig.AdministratorsGroup, lvAdministrators))
        End Sub

        Private Sub btnRemoveOperator_Click(sender As Object, e As EventArgs) Handles btnRemoveOperator.Click
            RunAction(Function() RemoveMemberAsync(m_hostConfig.OperatorsGroup, lvOperators))
        End Sub

        Private Async Function AddMemberAsync(group As String) As Task
            Dim added As String
            Using dialog As New GroupMemberAddDialog(group)
                If Not RunDialog(dialog) Then Return
                added = dialog.MemberName
            End Using
            Await ShowGroupsAsync()
            Notify(Loc.Format("AddedAppliesNextTimeThey.Message", added, group))
        End Function

        Private Async Function RemoveMemberAsync(group As String, list As ListView) As Task
            Dim members As List(Of GroupMember) = list.SelectedItems.Cast(Of ListViewItem)().Select(Function(i) CType(i.Tag, GroupMember)).ToList()
            If members.Count = 0 Then Return
            Dim names As String = String.Join(Environment.NewLine, members.Select(Function(m) m.Name))
            If Not Confirm(Loc("RemoveMembers.Label"), Loc.Format("Remove.Message", group, Environment.NewLine, names)) Then Return
            For Each member As GroupMember In members
                Dim sid As String = member.Sid
                Await Task.Run(Sub() ServerHost.RemoveGroupMember(group, sid))
            Next
            Await ShowGroupsAsync()
            Notify(Loc.Format("RemovedMemberSAppliesNext.Message", members.Count, group))
        End Function

        Private Sub lvGroups_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvAdministrators.SelectedIndexChanged, lvOperators.SelectedIndexChanged
            UpdateGroupButtons()
        End Sub

#End Region

    End Class

End Namespace
