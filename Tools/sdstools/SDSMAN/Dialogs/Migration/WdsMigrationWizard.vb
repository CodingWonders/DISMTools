Imports System.Text
Imports System.Threading
Imports SdsManager.Api.Models
Imports SdsManager.Controls
Imports SdsManager.Services

Namespace Dialogs

    ''' <summary>
    ''' Wizard that migrates the WDS server of the SDS server machine to SDS: checks the prerequisites,
    ''' reads WDS, lets the user choose what to bring over, confirms, then runs
    ''' <see cref="WdsMigrator"/> with a log. The SDS server does the reading and copying, so SDS
    ''' Manager can run on any computer. Only offered when WDS runs on the server.
    ''' DialogResult is OK when a migration ran, so the caller reloads what it shows.
    ''' </summary>
    Public Class WdsMigrationWizard

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("WdsMigrationWizard")

        Private Enum WizardPage
            Welcome
            Inventory
            Options
            Confirm
            Run
            Done
        End Enum

        Private Shared ReadOnly Property PageTitles As String()
            Get
                Return {
            "", Loc("ChooseWhatMigrate.Label"), Loc("Options.Label"), Loc("ReadyMigrate.Label"), Loc("Migrating.Label"), ""}
            End Get
        End Property

        Private Shared ReadOnly Property PageSubtitles As String()
            Get
                Return {
            "",
            Loc("ChooseWhichPartsWDSServer.Message"),
            Loc("ChooseBootImageWhatHappens.Message"),
            Loc("ReviewChangesWizardAboutMake.Message"),
            Loc("WizardBringingWDSServerOver.Message"),
            ""}
            End Get
        End Property

        Private ReadOnly m_api As SdsApi
        Private ReadOnly m_serverHost As String
        Private ReadOnly m_isAdmin As Boolean
        Private m_page As WizardPage
        Private m_ready As Boolean
        Private m_inventory As WdsInventory
        Private m_existingGroups As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Private m_options As WdsMigrationOptions
        Private m_running As Boolean
        Private m_ran As Boolean
        Private m_cancel As CancellationTokenSource
        Private m_updatingChecks As Boolean

        ''' <summary>For the designer.</summary>
        Public Sub New()
            InitializeComponent()
            LocalizeControls()
            ThemeHelper.ApplyColors(Me)
        End Sub

        Public Sub New(api As SdsApi, serverHost As String, isAdmin As Boolean)
            Me.New()
            m_api = api
            m_serverHost = serverHost
            m_isAdmin = isAdmin
        End Sub

        Protected Overrides Async Sub OnShown(e As EventArgs)
            MyBase.OnShown(e)
            ShowPage(WizardPage.Welcome)
            If m_api IsNot Nothing Then Await CheckPrerequisitesAsync()
        End Sub

#Region "Navigation"

        Private Sub ShowPage(page As WizardPage)
            m_page = page
            For Each panel As Control In {pageWelcome, pageInventory, pageOptions, pageConfirm, pageRun, pageDone}
                panel.Visible = False
            Next
            Dim exterior As Boolean = page = WizardPage.Welcome OrElse page = WizardPage.Done
            wmkSide.Visible = exterior
            hdrPage.Visible = Not exterior
            sepHeader.Visible = Not exterior
            pnlPages.BackColor = If(exterior, Ui.Window, Ui.FormBack)
            hdrPage.Title = PageTitles(page)
            hdrPage.Subtitle = PageSubtitles(page)
            Select Case page
                Case WizardPage.Welcome : pageWelcome.Visible = True
                Case WizardPage.Inventory : pageInventory.Visible = True
                Case WizardPage.Options : pageOptions.Visible = True
                Case WizardPage.Confirm : pageConfirm.Visible = True
                Case WizardPage.Run : pageRun.Visible = True
                Case WizardPage.Done : pageDone.Visible = True
            End Select
            UpdateButtons()
            If btnNext.Enabled Then btnNext.Select()
        End Sub

        Private Sub UpdateButtons()
            btnBack.Enabled = m_page > WizardPage.Welcome AndAlso m_page < WizardPage.Run AndAlso Not UseWaitCursor
            btnSaveLog.Visible = m_page >= WizardPage.Run AndAlso Not m_running
            Select Case m_page
                Case WizardPage.Welcome
                    btnNext.Text = Loc("btnNext.Text")
                    btnNext.Enabled = m_ready AndAlso Not UseWaitCursor
                Case WizardPage.Confirm
                    btnNext.Text = Loc("Migrate.Label")
                    btnNext.Enabled = True
                Case WizardPage.Run
                    btnNext.Text = Loc("btnNext.Text")
                    btnNext.Enabled = Not m_running
                Case WizardPage.Done
                    btnNext.Text = Loc("Finish.Label")
                    btnNext.Enabled = True
                Case Else
                    btnNext.Text = Loc("btnNext.Text")
                    btnNext.Enabled = Not UseWaitCursor
            End Select
            btnCancel.Text = If(m_running, Loc("Stop.Label"), Loc("btnCancel.Text"))
            If m_running Then
                btnCancel.Enabled = m_cancel IsNot Nothing AndAlso Not m_cancel.IsCancellationRequested
            Else
                ' Nothing is left to cancel once the migration ended.
                btnCancel.Enabled = m_page < WizardPage.Run
            End If
            AcceptButton = If(btnNext.Enabled, btnNext, Nothing)
        End Sub

        Private Async Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
            Select Case m_page
                Case WizardPage.Welcome
                    If Await ReadWdsAsync() Then ShowPage(WizardPage.Inventory)
                Case WizardPage.Inventory
                    FillBootImages()
                    ShowPage(WizardPage.Options)
                Case WizardPage.Options
                    m_options = BuildOptions()
                    txtSummary.Text = DescribeOptions(m_options)
                    ShowPage(WizardPage.Confirm)
                Case WizardPage.Confirm
                    ShowPage(WizardPage.Run)
                    Await RunMigrationAsync()
                Case WizardPage.Run
                    lblDone.Text = lblResult.Text
                    lblDone.ForeColor = lblResult.ForeColor
                    ShowPage(WizardPage.Done)
                Case WizardPage.Done
                    DialogResult = If(m_ran, DialogResult.OK, DialogResult.Cancel)
            End Select
        End Sub

        Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
            If m_page > WizardPage.Welcome AndAlso m_page < WizardPage.Run Then ShowPage(CType(m_page - 1, WizardPage))
        End Sub

        Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
            If m_running Then
                RequestStop()
            Else
                DialogResult = If(m_ran, DialogResult.OK, DialogResult.Cancel)
            End If
        End Sub

        Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
            ' The migration cannot be abandoned halfway: stop it and wait for the current step.
            If m_running Then
                e.Cancel = True
                RequestStop()
            End If
            MyBase.OnFormClosing(e)
        End Sub

        Private Sub RequestStop()
            If m_cancel Is Nothing OrElse m_cancel.IsCancellationRequested Then Exit Sub
            If Not Ui.Confirm(Me, Loc("StopMigration.Label"), Loc("StopMigrationAfterCurrentStep.Message")) Then Exit Sub
            m_cancel.Cancel()
            lblStage.Text = Loc("StoppingAfterCurrentStep.Message")
            UpdateButtons()
        End Sub

        Private Sub SetBusy(busy As Boolean)
            UseWaitCursor = busy
            UpdateButtons()
        End Sub

#End Region

#Region "Step 1: prerequisites"

        ''' <summary>WDS must run on the SDS server machine, and the account must be an SDS administrator.</summary>
        Private Async Function CheckPrerequisitesAsync() As Task
            SetBusy(True)
            lblChecks.ForeColor = Ui.Muted
            lblChecks.Text = Loc.Format("Checking.Message", m_serverHost)
            Dim problems As New List(Of String)()
            Try
                If Not m_isAdmin Then problems.Add(Loc("YourSDSAccountNotSDS.Message"))
                Dim status As WdsStatus = Await m_api.GetWdsStatusAsync()
                If status Is Nothing Then
                    problems.Add(Loc.Format("SDSServerTooOldMigrate.Message", m_serverHost))
                ElseIf Not status.Running Then
                    problems.Add(Loc.Format(If(status.Installed, "WDSServiceWDSServerNotRunning.Message", "HasNoWindowsDeploymentServices.Message"), m_serverHost))
                End If
            Catch ex As Exception
                problems.Add(Ui.DescribeError(ex))
            End Try

            m_ready = problems.Count = 0
            If m_ready Then
                lblChecks.ForeColor = Ui.Good
                lblChecks.Text = Loc.Format("RunsWDSSDSYouAre.Message", m_serverHost)
            Else
                lblChecks.ForeColor = Ui.Bad
                lblChecks.Text = Loc.Format("MigrationCannotStart.Label", String.Join(Environment.NewLine, problems.Select(Function(p As String) "•  " & p)))
            End If
            SetBusy(False)
            If btnNext.Enabled Then btnNext.Select()
        End Function

#End Region

#Region "Step 2: inventory"

        Private Async Function ReadWdsAsync() As Task(Of Boolean)
            SetBusy(True)
            lblChecks.ForeColor = Ui.Muted
            lblChecks.Text = Loc("ReadingWDSServerCanTake.Message")
            Try
                m_inventory = Await m_api.GetWdsInventoryAsync()
                m_existingGroups = New HashSet(Of String)((Await m_api.GetImageGroupsAsync()).Select(Function(g As ImageGroupDto) g.Name), StringComparer.OrdinalIgnoreCase)
                FillInventory()
                lblChecks.ForeColor = Ui.Good
                lblChecks.Text = Loc("WDSServerWasRead.Message")
                Return True
            Catch ex As Exception
                lblChecks.ForeColor = Ui.Bad
                lblChecks.Text = Loc.Format("WDSServerCouldNotRead.Message", Ui.DescribeError(ex))
                Return False
            Finally
                SetBusy(False)
            End Try
        End Function

        Private Sub FillInventory()
            ' The list is filled while its page is hidden. Without a window yet, it would add the
            ' items to the native control when the page shows, raising ItemChecked for each checked
            ' item while its item list is half built. Create the window now, while those events are ignored.
            Dim handle As IntPtr = lvInventory.Handle
            m_updatingChecks = True
            lvInventory.BeginUpdate()
            lvInventory.Items.Clear()
            lvInventory.Groups.Clear()
            Dim settings As ListViewGroup = lvInventory.Groups.Add("settings", Loc("Server.Label"))
            Dim images As ListViewGroup = lvInventory.Groups.Add("images", Loc("ImageGroupsInstallImages.Label"))
            Dim drivers As ListViewGroup = lvInventory.Groups.Add("drivers", Loc("DriverGroupsDriverPackages.Label"))
            Dim devices As ListViewGroup = lvInventory.Groups.Add("devices", Loc("PrestagedDevices.Label"))
            Dim multicast As ListViewGroup = lvInventory.Groups.Add("multicast", Loc("MulticastTransmissions.Label"))

            Dim s As WdsServerSettings = m_inventory.Settings
            AddItem(settings, Loc("ServerSettings.Label"), Loc.Format("AnswerNamingLoggingMulticast.Label", If(Not s.AnswerClients, Loc("NoClients.Label"), If(s.AnswerOnlyKnownClients, Loc("KnownClients.Label"), Loc("AllClients.Label"))), If(s.NamingPolicy, Loc("Default.Label")), If(s.ClientLoggingEnabled, Loc("On.Label"), Loc("Off.Label")), s.MulticastStart, s.MulticastEnd), "settings", True)
            If m_inventory.ClientUnattend.Count > 0 Then
                AddItem(settings, Loc("ClientUnattendFiles.Label"), String.Join(", ", m_inventory.ClientUnattend.Keys), "unattend", True)
            End If

            For Each group As WdsImageGroup In m_inventory.ImageGroups.OrderBy(Function(g As WdsImageGroup) g.Name, StringComparer.OrdinalIgnoreCase)
                Dim exists As Boolean = m_existingGroups.Contains(group.Name)
                AddItem(images, Loc.Format("Group.Label", group.Name),
                        If(exists, Loc("AlreadyExistsSDSSkipped.Label"), Loc.Format("ImageSCopy.Label", group.Images.Count, Ui.FormatBytes(group.Bytes))),
                        group, Not exists)
                For Each image As WdsInstallImage In group.Images.OrderBy(Function(i As WdsInstallImage) i.Name, StringComparer.OrdinalIgnoreCase)
                    AddItem(images, "      " & image.Name,
                            String.Format("{0}, {1}{2}{3}{4}", image.FileName, image.Architecture, If(image.Enabled, "", Loc("Disabled.Label")), If(image.HasUnattend, Loc("Unattend.Label"), ""), WithComma(DescribeFilters(image.Filters))),
                            image, Not exists)
                Next
            Next

            For Each group As WdsDriverGroup In m_inventory.DriverGroups
                AddItem(drivers, Loc.Format("Group.Label", group.Name), Loc.Format("PackageS.Label", Ui.DescribeValue("DriverApplicability", If(group.Applicability, "Matched")), group.PackageIds.Count, If(group.Enabled, "", Loc("Disabled.Label")), WithComma(DescribeFilters(group.Filters))), group, True)
            Next
            For Each package As WdsDriverPackage In m_inventory.DriverPackages
                AddItem(drivers, package.Name, String.Format("{0} {1}, {2}, {3}{4}", package.Provider, package.Version, package.ClassName, package.Architecture,
                        If(package.Groups.Count > 0, Loc.Format("In.Label", String.Join(", ", package.Groups)), "")), package, True)
            Next

            For Each client As WdsClient In m_inventory.Clients
                AddItem(devices, client.Name, String.Format("{0}{1}", client.DeviceId, If(String.IsNullOrEmpty(client.Group), "", Loc.Format("Group2.Label", client.Group))), client, True)
            Next
            For Each t As WdsTransmission In m_inventory.Transmissions
                AddItem(multicast, t.Name, String.Format("{0}\{1}, {2}", t.ImageGroup, t.FileName, Ui.DescribeValue("MulticastType", t.Type)), t, True)
            Next

            ' Say so when a category is empty, rather than leaving the group out.
            For Each group As ListViewGroup In {images, drivers, devices, multicast}
                If group.Items.Count = 0 Then
                    Dim none As ListViewItem = AddItem(group, Loc("NoneWDS.Label"), "", Nothing, False)
                    none.ForeColor = Ui.Muted
                End If
            Next
            lvInventory.EndUpdate()
            m_updatingChecks = False

            Dim notes As New List(Of String)(m_inventory.Warnings)
            notes.Add(Loc("PendingDeviceRecordsAreNot.Message"))
            lblInventoryNotes.Text = String.Join(Environment.NewLine, notes.Select(Function(n As String) "•  " & n))
        End Sub

        Private Function AddItem(group As ListViewGroup, text As String, details As String, tag As Object, checked As Boolean) As ListViewItem
            Dim item As New ListViewItem(New String() {text, details}, group) With {.Tag = tag, .Checked = checked}
            lvInventory.Items.Add(item)
            Return item
        End Function

        ''' <summary>Keeps groups and their images consistent: no image without its group, no group (with images) without images.</summary>
        Private Sub lvInventory_ItemChecked(sender As Object, e As ItemCheckedEventArgs) Handles lvInventory.ItemChecked
            If m_updatingChecks OrElse m_inventory Is Nothing OrElse e.Item Is Nothing Then Exit Sub
            m_updatingChecks = True
            Try
                If e.Item.Tag Is Nothing Then
                    e.Item.Checked = False
                End If
                Dim group As WdsImageGroup = TryCast(e.Item.Tag, WdsImageGroup)
                If group IsNot Nothing Then
                    If m_existingGroups.Contains(group.Name) Then e.Item.Checked = False
                    For Each item As ListViewItem In ItemsOf(group.Images.Cast(Of Object)())
                        item.Checked = e.Item.Checked
                    Next
                End If
                Dim image As WdsInstallImage = TryCast(e.Item.Tag, WdsInstallImage)
                If image IsNot Nothing Then
                    Dim owner As WdsImageGroup = m_inventory.ImageGroups.First(Function(g As WdsImageGroup) g.Images.Contains(image))
                    If m_existingGroups.Contains(owner.Name) Then
                        e.Item.Checked = False
                    ElseIf e.Item.Checked Then
                        For Each item As ListViewItem In ItemsOf({owner})
                            item.Checked = True
                        Next
                    End If
                End If
            Finally
                m_updatingChecks = False
            End Try
        End Sub

        Private Function ItemsOf(tags As IEnumerable(Of Object)) As IEnumerable(Of ListViewItem)
            Dim wanted As New HashSet(Of Object)(tags)
            Return lvInventory.Items.Cast(Of ListViewItem)().Where(Function(i As ListViewItem) i IsNot Nothing AndAlso i.Tag IsNot Nothing AndAlso wanted.Contains(i.Tag)).ToList()
        End Function

        Private Function Checked(Of T As Class)() As List(Of T)
            Return lvInventory.Items.Cast(Of ListViewItem)().Where(Function(i As ListViewItem) i IsNot Nothing AndAlso i.Checked AndAlso TypeOf i.Tag Is T).Select(Function(i As ListViewItem) DirectCast(i.Tag, T)).ToList()
        End Function

        Private Function IsChecked(tag As String) As Boolean
            Return lvInventory.Items.Cast(Of ListViewItem)().Any(Function(i As ListViewItem) i IsNot Nothing AndAlso i.Checked AndAlso TypeOf i.Tag Is String AndAlso CStr(i.Tag) = tag)
        End Function

        Private Shared Function WithComma(text As String) As String
            Return If(text.Length = 0, "", ", " & text)
        End Function

        ''' <summary>"filters: Manufacturer = Lenovo; Model &lt;&gt; X, Y", or nothing without filters.</summary>
        Private Shared Function DescribeFilters(filters As List(Of WdsFilter)) As String
            If filters.Count = 0 Then Return ""
            Return Loc.Format("Filters.Label", String.Join("; ", filters.Select(Function(f As WdsFilter) String.Format("{0} {1} {2}", Ui.DescribeValue("FilterType", f.Type), If(f.Policy = "Exclude", "<>", If(f.Policy = "Include", "=", f.Policy)), String.Join(", ", f.Values)))))
        End Function

#End Region

#Region "Step 3: options"

        ''' <summary>An entry of the boot image list: a WDS boot image, or Nothing to keep the SDS one.</summary>
        Private NotInheritable Class BootChoice
            Public Property Image As WdsBootImage
            Public Property Caption As String
            Public Overrides Function ToString() As String
                Return Caption
            End Function
        End Class

        Private Sub FillBootImages()
            If cboBootImage.Items.Count > 0 Then Exit Sub
            cboBootImage.Items.Add(New BootChoice With {.Caption = Loc("KeepCurrentSDSBootImage.Message")})
            ' The order WDS shows them in: priority, then name.
            Dim ordered As List(Of WdsBootImage) = m_inventory.BootImages.
                OrderBy(Function(b As WdsBootImage) If(b.Enabled, 0, 1)).
                ThenBy(Function(b As WdsBootImage) b.Priority).
                ThenBy(Function(b As WdsBootImage) b.Name, StringComparer.OrdinalIgnoreCase).ToList()
            For Each boot As WdsBootImage In ordered
                cboBootImage.Items.Add(New BootChoice With {.Image = boot, .Caption = String.Format("{0}  ({1}, {2}, {3}{4})",
                    boot.Name, boot.Architecture, boot.FileName, Ui.FormatBytes(boot.Size), If(boot.Enabled, "", Loc("Disabled.Label")))})
            Next
            ' SDS boots x64 clients with its boot image; offer the first x64 one WDS lists.
            Dim preferred As WdsBootImage = ordered.FirstOrDefault(Function(b As WdsBootImage) b.Enabled AndAlso b.Architecture = "x64")
            cboBootImage.SelectedIndex = If(preferred Is Nothing, 0, ordered.IndexOf(preferred) + 1)

            lblBootNote.Text = If(m_inventory.BootImages.Count = 0,
                Loc("WDSHasNoBootImages.Message"),
                Loc.Format("SDSServesOneBootImage.Message", m_inventory.BootImages.Count))
        End Sub

#End Region

#Region "Step 4: confirm"

        Private Function BuildOptions() As WdsMigrationOptions
            Dim options As New WdsMigrationOptions With {
                .Settings = IsChecked("settings"),
                .ClientUnattend = IsChecked("unattend"),
                .StopWds = chkStopWds.Checked}
            Dim boot As BootChoice = TryCast(cboBootImage.SelectedItem, BootChoice)
            If boot IsNot Nothing Then options.BootImage = boot.Image
            For Each g As WdsImageGroup In Checked(Of WdsImageGroup)()
                options.ImageGroups.Add(g)
            Next
            For Each i As WdsInstallImage In Checked(Of WdsInstallImage)()
                options.Images.Add(i)
            Next
            For Each g As WdsDriverGroup In Checked(Of WdsDriverGroup)()
                options.DriverGroups.Add(g)
            Next
            For Each p As WdsDriverPackage In Checked(Of WdsDriverPackage)()
                options.DriverPackages.Add(p)
            Next
            For Each c As WdsClient In Checked(Of WdsClient)()
                options.Clients.Add(c)
            Next
            For Each t As WdsTransmission In Checked(Of WdsTransmission)()
                options.Transmissions.Add(t)
            Next
            Return options
        End Function

        Private Function DescribeOptions(options As WdsMigrationOptions) As String
            Dim text As New StringBuilder()
            Dim line As Action(Of String) = Sub(value As String) text.AppendLine(value)
            line(If(options.Settings, Loc("ReplaceSDSServerSettingsWDS.Message"), Loc("KeepSDSServerSettings.Message")))
            If options.ClientUnattend Then line(Loc.Format("SetClientUnattendFiles.Message", String.Join(", ", m_inventory.ClientUnattend.Keys)))
            If options.ImageGroups.Count > 0 Then
                Dim bytes As Long = options.ImageGroups.Sum(Function(g As WdsImageGroup) g.Bytes)
                line(Loc.Format("CopyImageGroupSInstall.Message", options.ImageGroups.Count, options.Images.Count, Ui.FormatBytes(bytes)))
                For Each g As WdsImageGroup In options.ImageGroups
                    line(String.Format("      {0}: {1}", g.Name, String.Join(", ", g.Images.Where(Function(i As WdsInstallImage) options.Images.Contains(i)).Select(Function(i As WdsInstallImage) i.Name & If(i.Filters.Count > 0, " (" & DescribeFilters(i.Filters) & ")", "")))))
                Next
            End If
            line(If(options.BootImage Is Nothing, Loc("KeepSDSBootImage.Message"), Loc.Format("MakeSDSBootImage.Message", options.BootImage.Name)))
            If options.DriverGroups.Count > 0 Then line(Loc.Format("CreateDriverGroupSTheir.Message", options.DriverGroups.Count, String.Join(", ", options.DriverGroups.Select(Function(g As WdsDriverGroup) g.Name))))
            If options.DriverPackages.Count > 0 Then line(Loc.Format("ImportDriverPackageSInto.Message", options.DriverPackages.Count))
            If options.Clients.Count > 0 Then line(Loc.Format("AddPrestagedDeviceSAs.Message", options.Clients.Count))
            If options.Transmissions.Count > 0 Then line(Loc.Format("CreateMulticastTransmissionS.Message", options.Transmissions.Count))
            If options.StopWds Then line(Loc("StopWDSServiceSetDisabled.Message"))
            Return text.ToString()
        End Function

#End Region

#Region "Step 5: run"

        Private Async Function RunMigrationAsync() As Task
            m_running = True
            m_ran = True
            m_cancel = New CancellationTokenSource()
            txtLog.Clear()
            lblResult.Text = ""
            barProgress.Value = 0
            UpdateButtons()

            Dim progress As New Progress(Of WdsMigrationEvent)(AddressOf ShowProgress)
            Dim summary As WdsMigrationSummary = Nothing
            Try
                summary = Await New WdsMigrator(m_api, m_inventory, m_options, progress).RunAsync(m_cancel.Token)
            Catch ex As Exception
                AppendLog(WdsMigrationLevel.Error, Loc.Format("MigrationStopped.Label", Ui.DescribeError(ex)))
            End Try

            m_running = False
            If summary Is Nothing Then
                lblStage.Text = Loc("MigrationFailed.Label")
                lblResult.ForeColor = Ui.Bad
                lblResult.Text = Loc("MigrationStoppedErrorSeeLog.Message")
            Else
                lblStage.Text = If(summary.Cancelled, Loc("MigrationStopped2.Label"), Loc("MigrationFinished.Label"))
                lblResult.ForeColor = If(summary.Failed > 0, Ui.Bad, If(summary.Skipped > 0 OrElse summary.Cancelled, Ui.Warn, Ui.Good))
                lblResult.Text = Loc.Format("ItemSMigratedSkippedFailed.Message", summary.Migrated, summary.Skipped, summary.Failed)
            End If
            UpdateButtons()
        End Function

        Private Sub ShowProgress(e As WdsMigrationEvent)
            If e.Stage IsNot Nothing Then lblStage.Text = e.Stage
            If e.Percent >= 0 Then barProgress.Value = Math.Max(0, Math.Min(100, e.Percent))
            If e.Message IsNot Nothing Then AppendLog(e.Level, e.Message)
        End Sub

        Private Sub AppendLog(level As WdsMigrationLevel, message As String)
            Dim prefix As String
            Select Case level
                Case WdsMigrationLevel.Success : prefix = (Loc("OK.Label") & " ").PadRight(9)
                Case WdsMigrationLevel.Warning : prefix = (Loc("NOTE.Label") & " ").PadRight(9)
                Case WdsMigrationLevel.Error : prefix = (Loc("ERROR.Label") & " ").PadRight(9)
                Case Else : prefix = "       "
            End Select
            txtLog.AppendText(String.Format("{0:HH:mm:ss}  {1}{2}{3}", DateTime.Now, prefix, message, Environment.NewLine))
        End Sub

        Private Sub btnSaveLog_Click(sender As Object, e As EventArgs) Handles btnSaveLog.Click
            Using picker As New SaveFileDialog With {
                .Title = Loc("SaveMigrationLog.Label"),
                .Filter = Loc("TextFilesTxtTxtAll.Message"),
                .FileName = Loc.Format("WDSMigrationTxt.Label", DateTime.Now)}
                If picker.ShowDialog(Me) <> DialogResult.OK Then Exit Sub
                Try
                    IO.File.WriteAllText(picker.FileName, lblResult.Text & Environment.NewLine & Environment.NewLine & txtLog.Text)
                Catch ex As Exception When TypeOf ex Is IO.IOException OrElse TypeOf ex Is UnauthorizedAccessException
                    Ui.ShowError(Me, Loc("SaveMigrationLog.Label"), ex)
                End Try
            End Using
        End Sub

#End Region

        ''' <summary>Shows the texts of the designer in the language of the program (see the [WdsMigrationWizard] section of the language files).</summary>
        Private Sub LocalizeControls()
            Text = Loc("Form.Text")
            btnCancel.Text = Loc("btnCancel.Text")
            btnNext.Text = Loc("btnNext.Text")
            btnBack.Text = Loc("btnBack.Text")
            btnSaveLog.Text = Loc("btnSaveLog.Text")
            lblConfirm.Text = Loc("lblConfirm.Text")
            lblStopWdsNote.Text = Loc("lblStopWdsNote.Text")
            chkStopWds.Text = Loc("chkStopWds.Text")
            lblBootImage.Text = Loc("lblBootImage.Text")
            colItem.Text = Loc("colItem.Text")
            colDetails.Text = Loc("colDetails.Text")
            lblInventory.Text = Loc("lblInventory.Text")
            lblWelcome.Text = Loc("lblWelcome.Text")
            lblWelcomeTitle.Text = Loc("lblWelcomeTitle.Text")
            lblDoneNext.Text = Loc("lblDoneNext.Text")
            lblDoneTitle.Text = Loc("lblDoneTitle.Text")
        End Sub

    End Class

End Namespace
