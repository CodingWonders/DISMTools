Imports SdsManager.Api.Models
Imports SdsManager.Controls
Imports System.Text

Namespace Pages

    ''' <summary>
    ''' The server's home page (web console "Overview"): object counts that open their page,
    ''' what needs attention (pending devices, failed and running jobs), the server's storage
    ''' locations, recent jobs, the consistency check, and the most common tasks as quick actions.
    ''' </summary>
    Public Class OverviewPage

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("OverviewPage")

        Private m_status As ServerStatus
        ''' <summary>What flowAttention shows, to leave it alone while it stays the same.</summary>
        Private m_attention As String

        Public Sub New(context As PageContext)
            MyBase.New(context)
            InitializeComponent()
            LocalizeControls()

            gridRecentJobs.SetKey(Of Job)(Function(j) j.Id)
            gridRecentJobs.Bind(Of Job)(colCreated, Function(j) Ui.FormatDate(j.CreatedUtc), sortBy:=Function(j) j.CreatedUtc)
            gridRecentJobs.Bind(Of Job)(colType, Function(j) Ui.DescribeValue("JobType", j.Type))
            gridRecentJobs.Bind(Of Job)(colDescription, Function(j) If(String.IsNullOrEmpty(j.Error), j.Description, j.Description & " - " & j.Error))
            gridRecentJobs.Bind(Of Job)(colStatus, Function(j) If(j.IsFinished, Ui.DescribeValue("JobStatus", j.Status), String.Format("{0} {1}%", Ui.DescribeValue("JobStatus", j.Status), j.Progress)), color:=AddressOf JobsPage.StatusColor)

            ' Each tile opens the page of what it counts.
            LinkTile(tileImageGroups, "ImageGroupsNode")
            LinkTile(tileImages, "ImageGroupsNode")
            LinkTile(tileDriverPackages, "DriverPackagesNode")
            LinkTile(tileDriverGroups, "DriverGroupsNode")
            LinkTile(tileComputers, "ComputersNode")
            LinkTile(tilePending, "PendingNode")
            LinkTile(tileMulticast, "MulticastNode")

            tsActions.SetGlyph(btnAddImages, "file_glyph")
            tsActions.SetGlyph(btnImportDrivers, "file_glyph")
            tsActions.SetGlyph(btnAddComputer, "add_glyph")
            tsActions.SetGlyph(btnNewTransmission, "add_glyph")
            tsActions.SetGlyph(btnRefresh, "refresh_glyph")
            tsActions.SetGlyph(btnReconcile, "check_glyph")
            tsActions.SetGlyph(btnOpenImagesShare, "open_folder_glyph")
            tsActions.SetGlyph(btnOpenDriversShare, "open_folder_glyph")

            SetupActions({btnAddImages, btnImportDrivers, btnAddComputer, btnNewTransmission, btnReconcile})
            IsInitialized = True
        End Sub

        Private ReadOnly Property ImagesShare As String
            Get
                If m_status Is Nothing OrElse m_status.Shares Is Nothing Then Return Nothing
                Return m_status.Shares.Images
            End Get
        End Property

        Private ReadOnly Property DriversShare As String
            Get
                If m_status Is Nothing OrElse m_status.Shares Is Nothing Then Return Nothing
                Return m_status.Shares.Drivers
            End Get
        End Property

        Private Sub LinkTile(tile As CountTile, key As String)
            AddHandler tile.Click, Sub() Navigate(key)
        End Sub

        Public Overrides ReadOnly Property Topics As String()
            Get
                Return {"imageGroups", "images", "drivers", "driverGroups", "computers", "pendingDevices", "multicast", "jobs"}
            End Get
        End Property

        Public Overrides ReadOnly Property PollSeconds As Integer
            Get
                Return 5
            End Get
        End Property

        Protected Overrides Async Function LoadAsync() As Task
            Dim statusTask As Task(Of ServerStatus) = Api.GetServerAsync()
            Dim jobsTask As Task(Of List(Of Job)) = Api.GetJobsAsync(20)
            m_status = Await statusTask
            Dim jobs As List(Of Job) = Await jobsTask
            Dim s As ServerStatus = m_status

            lblLead.Text = Loc.Format("ConnectedSDS.Message", s.Server, s.Version)
            ShowCounts(If(s.Counts, New ServerCounts()))
            ShowAttention(If(s.Counts, New ServerCounts()), jobs)

            txtServer.Text = s.Server
            txtVersion.Text = s.Version
            txtRoot.Text = s.Root
            txtImagesShare.Text = ImagesShare
            txtDriversShare.Text = DriversShare
            txtPxeCore.Text = If(s.Folders Is Nothing OrElse s.Folders.PxeCore Is Nothing, String.Empty, s.Folders.PxeCore)
            txtDataDirectory.Text = s.DataDirectory
            txtActiveDirectory.Text = If(s.ActiveDirectory, Loc("Enabled.Label"), Loc("DisabledLocalDatabaseOnly.Label"))
            btnOpenImagesShare.Enabled = Not String.IsNullOrEmpty(ImagesShare)
            btnOpenDriversShare.Enabled = Not String.IsNullOrEmpty(DriversShare)

            gridRecentJobs.SetItems(jobs.Take(6))
            gridRecentJobs.Height = gridRecentJobs.ColumnHeadersHeight + Math.Max(3, Math.Min(6, jobs.Count)) * gridRecentJobs.RowTemplate.Height + WindowHelper.ScaleLogical(4)
            FitWidth()
        End Function

        Private Sub ShowCounts(c As ServerCounts)
            tileImageGroups.Count = c.ImageGroups
            tileImages.Count = c.Images
            tileDriverPackages.Count = c.DriverPackages
            tileDriverGroups.Count = c.DriverGroups
            tileComputers.Count = c.Computers
            tilePending.Count = c.PendingDevices
            tilePending.CountColor = If(c.PendingDevices > 0, Ui.Warn, Color.Black)
            tileMulticast.Count = c.MulticastTransmissions
        End Sub

        Private Sub ShowAttention(c As ServerCounts, jobs As List(Of Job))
            Dim cutoff As Date = DateTime.UtcNow.AddDays(-1)
            Dim failed As List(Of Job) = jobs.Where(Function(j) j.Status = "Failed" AndAlso If(j.CompletedUtc, j.CreatedUtc) >= cutoff).ToList()
            Dim running As List(Of Job) = jobs.Where(Function(j) Not j.IsFinished).ToList()

            Dim shown As String = String.Join("|", c.PendingDevices, failed.Count, If(failed.Count > 0, failed(0).Description, String.Empty), running.Count, c.ImageGroups = 0)
            If shown = m_attention Then Exit Sub
            m_attention = shown
            flowAttention.SuspendLayout()
            For Each old As Control In flowAttention.Controls.Cast(Of Control)().ToList()
                old.Dispose()
            Next

            If c.PendingDevices > 0 Then
                AddAttention(Loc.Format("DeviceSWaitingApproval.Label", c.PendingDevices), "PendingNode", Ui.Warn)
            End If
            If failed.Count > 0 Then
                AddAttention(Loc.Format("JobSFailedLast24.Message", failed.Count, failed(0).Description), "JobsNode", Ui.Bad)
            End If
            If running.Count > 0 Then
                AddAttention(Loc.Format("JobSRunning.Label", running.Count), "JobsNode", Ui.Accent)
            End If
            If c.ImageGroups = 0 Then
                AddAttention(Loc("NoImageGroupYetCreate.Message"), "ImageGroupsNode", Ui.Muted)
            End If
            If flowAttention.Controls.Count = 0 Then
                flowAttention.Controls.Add(New ThemedLabel With {.Text = Loc("NothingNeedsAttention.Message"), .AutoSize = True, .ForeColor = Ui.Good})
            End If
            flowAttention.ResumeLayout()
        End Sub

        Private Sub AddAttention(text As String, key As String, color As Color)
            Dim link As New ThemedLinkLabel With {.Text = text, .AutoSize = True, .LinkColor = color, .ActiveLinkColor = color, .LinkBehavior = LinkBehavior.HoverUnderline, .Margin = WindowHelper.ScalePaddingLogical(0, 2, 0, 2)}
            AddHandler link.LinkClicked, Sub() Navigate(key)
            flowAttention.Controls.Add(link)
        End Sub

        ''' <summary>The blocks of the page follow the width of the window.</summary>
        Private Sub FitWidth()
            If Not IsInitialized Then Exit Sub
            Dim width As Integer = Math.Max(WindowHelper.ScaleLogical(300), flowPage.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - WindowHelper.ScaleLogical(4))
            flowTiles.MaximumSize = New Size(width, 0)
            ' The table sizes itself; pinning min and max width makes its value column fill the page.
            tblServer.MinimumSize = New Size(width, 0)
            tblServer.MaximumSize = New Size(width, 0)
            gridRecentJobs.Width = width
        End Sub

        Private Sub flowPage_Resize(sender As Object, e As EventArgs) Handles flowPage.Resize
            FitWidth()
        End Sub

        Private Sub gridRecentJobs_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles gridRecentJobs.CellDoubleClick
            Navigate("JobsNode")
        End Sub

        Private Sub btnAddImages_Click(sender As Object, e As EventArgs) Handles btnAddImages.Click
            RunAction(AddressOf AddImagesToAnyGroupAsync)
        End Sub

        Private Sub btnImportDrivers_Click(sender As Object, e As EventArgs) Handles btnImportDrivers.Click
            RunAction(Function() AddDriversAsync(Nothing))
        End Sub

        Private Sub btnAddComputer_Click(sender As Object, e As EventArgs) Handles btnAddComputer.Click
            RunAction(AddressOf AddComputerAsync)
        End Sub

        Private Sub btnNewTransmission_Click(sender As Object, e As EventArgs) Handles btnNewTransmission.Click
            RunAction(AddressOf NewTransmissionAsync)
        End Sub

        ''' <summary>The wizard can create a group, which this page does not load: the tree is told here.</summary>
        Private Async Function AddImagesToAnyGroupAsync() As Task
            Await AddImagesAsync(Nothing)
            If Context.ImageGroupsChanged IsNot Nothing Then Context.ImageGroupsChanged.Invoke(Await Api.GetImageGroupsAsync())
        End Function

        Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
            RunAction(AddressOf LoadAsync)
        End Sub

        Private Sub btnReconcile_Click(sender As Object, e As EventArgs) Handles btnReconcile.Click
            RunAction(AddressOf ReconcileAsync)
        End Sub

        Private Sub btnOpenImagesShare_Click(sender As Object, e As EventArgs) Handles btnOpenImagesShare.Click
            OpenShare(ImagesShare)
        End Sub

        Private Sub btnOpenDriversShare_Click(sender As Object, e As EventArgs) Handles btnOpenDriversShare.Click
            OpenShare(DriversShare)
        End Sub

        Private Shared Sub OpenShare(path As String)
            If Not String.IsNullOrEmpty(path) Then Process.Start("explorer.exe", """" & path & """")
        End Sub

        Private Async Function ReconcileAsync() As Task
            If Not Confirm(Loc("btnReconcile.Text"), Loc("CompareDatabaseIMAGESDRIVERSFolders.Message")) Then Return
            Dim report As ReconcileReport = Await Api.ReconcileAsync()
            Await LoadAsync()
            Ui.ShowText(OwnerWindow, Loc("ConsistencyReport.Label"), FormatReport(report))
            Notify(Loc("ConsistencyCheckFinished.Message"))
        End Function

        Private Shared Function FormatReport(r As ReconcileReport) As String
            Dim text As New StringBuilder()
            Dim section As Action(Of String, List(Of String)) = Sub(title As String, items As List(Of String))
                                                                    text.AppendFormat("{0}: {1}", title, If(items Is Nothing, 0, items.Count)).AppendLine()
                                                                    If items IsNot Nothing Then
                                                                        For Each item As String In items
                                                                            text.Append("    ").AppendLine(item)
                                                                        Next
                                                                    End If
                                                                End Sub
            section(Loc("ImageGroupsImported.Label"), r.GroupsImported)
            section(Loc("ImageGroupsRecreated.Label"), r.GroupsRecreated)
            section(Loc("ImagesImported.Label"), r.ImagesImported)
            section(Loc("ImagesMissing.Label"), r.ImagesMissing)
            section(Loc("ImagesRestored.Label"), r.ImagesRestored)
            section(Loc("DriverPackagesImported.Label"), r.DriversImported)
            section(Loc("DriverPackagesMissing.Label"), r.DriversMissing)
            section(Loc("DriverFoldersIgnored.Label"), r.DriverFoldersIgnored)
            section(Loc("Errors.Label"), r.Errors)
            Return text.ToString()
        End Function

        ''' <summary>Shows the texts of the designer in the language of the program (see the [OverviewPage] section of the language files).</summary>
        Private Sub LocalizeControls()
            lblLead.Text = Loc("lblLead.Text")
            lblQuickActions.Text = Loc("lblQuickActions.Text")
            btnAddImages.Text = Loc("btnAddImages.Text")
            btnImportDrivers.Text = Loc("btnImportDrivers.Text")
            btnAddComputer.Text = Loc("btnAddComputer.Text")
            btnNewTransmission.Text = Loc("btnNewTransmission.Text")
            lblServerActions.Text = Loc("lblServerActions.Text")
            lblSharesActions.Text = Loc("lblSharesActions.Text")
            btnRefresh.Text = Loc("btnRefresh.Text")
            btnReconcile.Text = Loc("btnReconcile.Text")
            btnOpenImagesShare.Text = Loc("btnOpenImagesShare.Text")
            btnOpenDriversShare.Text = Loc("btnOpenDriversShare.Text")
            tileImageGroups.Caption = Loc("tileImageGroups.Caption")
            tileImages.Caption = Loc("tileImages.Caption")
            tileDriverPackages.Caption = Loc("tileDriverPackages.Caption")
            tileDriverGroups.Caption = Loc("tileDriverGroups.Caption")
            tileComputers.Caption = Loc("tileComputers.Caption")
            tilePending.Caption = Loc("tilePending.Caption")
            tileMulticast.Caption = Loc("tileMulticast.Caption")
            lblAttentionHeading.Text = Loc("lblAttentionHeading.Text")
            lblServerHeading.Text = Loc("lblServerHeading.Text")
            lblServerCaption.Text = Loc("lblServerCaption.Text")
            lblVersionCaption.Text = Loc("lblVersionCaption.Text")
            lblRootCaption.Text = Loc("lblRootCaption.Text")
            lblImagesShareCaption.Text = Loc("lblImagesShareCaption.Text")
            lblDriversShareCaption.Text = Loc("lblDriversShareCaption.Text")
            lblDataDirectoryCaption.Text = Loc("lblDataDirectoryCaption.Text")
            lblActiveDirectoryCaption.Text = Loc("lblActiveDirectoryCaption.Text")
            lblJobsHeading.Text = Loc("lblJobsHeading.Text")
            gridRecentJobs.EmptyText = Loc("gridRecentJobs.EmptyText")
            colCreated.HeaderText = Loc("colCreated.HeaderText")
            colType.HeaderText = Loc("colType.HeaderText")
            colDescription.HeaderText = Loc("colDescription.HeaderText")
            colStatus.HeaderText = Loc("colStatus.HeaderText")
            Ui.FitActions(tsActions)
        End Sub

    End Class

End Namespace
