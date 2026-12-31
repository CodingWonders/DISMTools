Imports System.IO
Imports System.Security.Cryptography.X509Certificates
Imports System.Text
Imports System.Threading
Imports SdsManager.Controls
Imports SdsManager.Services

Namespace Dialogs

    ''' <summary>
    ''' Prepares this computer as an SDS server: SDS and SharpPXE as Windows services, the
    ''' SDSREMINST location, the PXE answer mode and the initial client policy. Shown only when
    ''' SDS Manager starts with /preparesrv. The work itself is done by <see cref="ServerPreparer"/>.
    ''' </summary>
    Public Class ServerPrepWizard

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("ServerPrepWizard")

        Private Enum WizardPage
            Welcome
            Components
            Folders
            Network
            Https
            Policy
            Review
            Run
            Done
        End Enum

        Private Shared ReadOnly Property PageTitles As String()
            Get
                Return {
            "", Loc("ComponentsServices.Label"), Loc("Folders.Label"), Loc("NetworkBoot.Label"), Loc("HTTPSCertificate.Label"), Loc("ClientPolicy.Label"), Loc("ReadySetUpServer.Message"), Loc("SettingUpServer.Label"), ""}
            End Get
        End Property

        Private Shared ReadOnly Property PageSubtitles As String()
            Get
                Return {
            "",
            Loc("ChooseWhatInstallWhichServices.Message"),
            Loc("ChooseWhereImagesProgramsData.Message"),
            Loc("ChooseHowComputersFindServer.Message"),
            Loc("ChooseCertificateProtectsSignIns.Message"),
            Loc("ChooseWhichComputersServerAnswers.Message"),
            Loc("ReviewYourChoices.Message"),
            Loc("WizardInstallingConfiguringSDS.Message"),
            ""}
            End Get
        End Property

        Private m_page As WizardPage
        Private m_blocked As Boolean
        Private m_dhcpServerRunning As Boolean
        Private m_options As ServerPrepOptions
        Private m_running As Boolean
        Private m_succeeded As Boolean
        Private m_cancel As CancellationTokenSource

        Public Sub New()
            InitializeComponent()
            LocalizeControls()
            ThemeHelper.ApplyColors(Me)
        End Sub

        ''' <summary>True when the user asked to open SDS Manager after a successful setup.</summary>
        Public ReadOnly Property OpenManagerRequested As Boolean
            Get
                Return m_succeeded AndAlso (chkOpenManager.Checked OrElse MigrateWdsRequested)
            End Get
        End Property

        ''' <summary>True when the user asked to migrate from the WDS server on this computer after a successful setup.</summary>
        Public ReadOnly Property MigrateWdsRequested As Boolean
            Get
                Return m_succeeded AndAlso chkMigrateWds.Visible AndAlso chkMigrateWds.Checked
            End Get
        End Property

        ''' <summary>
        ''' Folder of the SDS packages given on the command line (/sdssource). Empty lets the wizard
        ''' look for the packages itself. Set it before the wizard is shown.
        ''' </summary>
        Public Property PackageFolder As String

        ''' <summary>The folders and the boot image can be dropped from Explorer on their boxes.</summary>
        Private Sub AddDropTargets()
            Dim targets As FileDropTarget() = {
                New FileDropTarget(txtPackageFolder, Nothing, Sub(folder As String, location As Point) txtPackageFolder.Text = folder),
                New FileDropTarget(txtRemoteInstall, Nothing, Sub(folder As String, location As Point) UseRemoteInstallFolder(folder)),
                New FileDropTarget(txtInstallFolder, Nothing, Sub(folder As String, location As Point) txtInstallFolder.Text = folder),
                New FileDropTarget(txtDataFolder, Nothing, Sub(folder As String, location As Point) txtDataFolder.Text = folder),
                New FileDropTarget(txtBootImage, {".wim"}, Sub(file As String, location As Point) UseBootImage(file))}
        End Sub

        Protected Overrides Sub OnShown(e As EventArgs)
            MyBase.OnShown(e)
            AddDropTargets()
            If String.IsNullOrWhiteSpace(PackageFolder) Then
                txtPackageFolder.Text = ServerPreparer.FindPackageFolder()
            Else
                ' A relative path is relative to the folder SDS Manager was started from.
                Dim folder As String = PackageFolder.Trim()
                Try
                    folder = Path.GetFullPath(Environment.ExpandEnvironmentVariables(folder))
                Catch ex As Exception When TypeOf ex Is ArgumentException OrElse TypeOf ex Is NotSupportedException OrElse TypeOf ex Is PathTooLongException
                    ' Shown as typed; the Components page reports that no package is there.
                End Try
                txtPackageFolder.Text = folder
            End If
            FillFolders()
            FillAddresses()
            RunChecks()
            ShowPage(WizardPage.Welcome)
        End Sub

#Region "Navigation"

        Private Sub ShowPage(page As WizardPage)
            m_page = page
            For Each panel As Control In {pageWelcome, pageComponents, pageFolders, pageNetwork, pageHttps, pagePolicy, pageReview, pageRun, pageDone}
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
                Case WizardPage.Components
                    pageComponents.Visible = True
                    UpdatePackageStatus()
                Case WizardPage.Folders
                    pageFolders.Visible = True
                    UpdateFolderInfo()
                Case WizardPage.Network
                    pageNetwork.Visible = True
                    UpdateNetworkNotes()
                Case WizardPage.Https
                    pageHttps.Visible = True
                    PrepareHttpsPage()
                Case WizardPage.Policy
                    pagePolicy.Visible = True
                    UpdatePolicyControls()
                Case WizardPage.Review : pageReview.Visible = True
                Case WizardPage.Run : pageRun.Visible = True
                Case WizardPage.Done : pageDone.Visible = True
            End Select
            UpdateButtons()
            If btnNext.Enabled Then btnNext.Select()
        End Sub

        Private Sub UpdateButtons()
            btnBack.Enabled = m_page > WizardPage.Welcome AndAlso m_page < WizardPage.Run
            btnSaveLog.Visible = m_page = WizardPage.Done
            Select Case m_page
                Case WizardPage.Welcome
                    btnNext.Text = Loc("btnNext.Text")
                    btnNext.Enabled = Not m_blocked
                Case WizardPage.Review
                    btnNext.Text = Loc("SetUp.Label")
                    btnNext.Enabled = True
                Case WizardPage.Run
                    btnNext.Text = Loc("btnNext.Text")
                    btnNext.Enabled = False
                Case WizardPage.Done
                    btnNext.Text = Loc("Finish.Label")
                    btnNext.Enabled = True
                Case Else
                    btnNext.Text = Loc("btnNext.Text")
                    btnNext.Enabled = True
            End Select
            btnCancel.Text = If(m_running, Loc("Stop.Label"), Loc("btnCancel.Text"))
            btnCancel.Enabled = m_page <> WizardPage.Done AndAlso Not (m_running AndAlso m_cancel IsNot Nothing AndAlso m_cancel.IsCancellationRequested)
            AcceptButton = If(btnNext.Enabled, btnNext, Nothing)
        End Sub

        Private Async Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
            Select Case m_page
                Case WizardPage.Welcome
                    ShowPage(WizardPage.Components)
                Case WizardPage.Components
                    If ValidateComponents() Then ShowPage(WizardPage.Folders)
                Case WizardPage.Folders
                    If ValidateFolders() Then ShowPage(WizardPage.Network)
                Case WizardPage.Network
                    If ValidateNetwork() Then ShowPage(WizardPage.Https)
                Case WizardPage.Https
                    If ValidateHttps() Then ShowPage(WizardPage.Policy)
                Case WizardPage.Policy
                    m_options = BuildOptions()
                    txtSummary.Text = DescribeOptions(m_options)
                    ShowPage(WizardPage.Review)
                Case WizardPage.Review
                    If Not EnsureRuntimes() Then Exit Sub
                    ShowPage(WizardPage.Run)
                    Await RunSetupAsync()
                    ShowPage(WizardPage.Done)
                Case WizardPage.Done
                    DialogResult = If(m_succeeded, DialogResult.OK, DialogResult.Cancel)
            End Select
        End Sub

        Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
            If m_page > WizardPage.Welcome AndAlso m_page < WizardPage.Run Then ShowPage(CType(m_page - 1, WizardPage))
        End Sub

        Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
            If m_running Then
                RequestStop()
            Else
                DialogResult = DialogResult.Cancel
            End If
        End Sub

        Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
            ' A step cannot be abandoned halfway: stop after the current one.
            If m_running Then
                e.Cancel = True
                RequestStop()
            End If
            MyBase.OnFormClosing(e)
        End Sub

        Private Sub RequestStop()
            If m_cancel Is Nothing OrElse m_cancel.IsCancellationRequested Then Exit Sub
            m_cancel.Cancel()
            lblStage.Text = Loc("StoppingAfterCurrentStep.Message")
            UpdateButtons()
        End Sub

#End Region

#Region "Welcome"

        Private Sub RunChecks()
            Dim text As New StringBuilder()
            m_blocked = False

            Select Case ServerHost.GetWindowsAdminState()
                Case WindowsAdminState.Elevated
                    AddCheck(text, True, Loc("SDSManagerRunsAdministratorRights.Message"))
                Case Else
                    AddCheck(text, False, Loc("SDSManagerDoesNotRun.Message"))
                    m_blocked = True
            End Select

            If ServerPreparer.ServiceRunning("WDSServer") Then
                AddCheck(text, False, Loc("WindowsDeploymentServicesRunningUses.Message"), True)
            Else
                Dim tftpConflict As String = ServerPreparer.DescribeTftpConflict()
                If tftpConflict IsNot Nothing Then
                    AddCheck(text, False, tftpConflict & ". SharpPXE needs UDP port 69 for TFTP, and PXE clients always use that port, so it cannot be changed. Free it before clients boot.", True)
                Else
                    AddCheck(text, True, Loc("WindowsDeploymentServicesNotRunning.Message"))
                End If
            End If

            m_dhcpServerRunning = ServerPreparer.ServiceRunning("DHCPServer")
            If m_dhcpServerRunning Then
                AddCheck(text, False, Loc("DHCPServerRoleRunsComputer.Message"), True)
            Else
                AddCheck(text, True, Loc("NoDHCPServerRunsComputer.Message"))
            End If

            Dim ntfs As Integer = DriveInfo.GetDrives().Where(Function(d) IsNtfsFixed(d)).Count()
            If ntfs > 0 Then
                AddCheck(text, True, Loc.Format("LocalNTFSVolumeSCan.Message", ntfs))
            Else
                AddCheck(text, False, Loc("NoLocalNTFSVolumeWas.Message"))
                m_blocked = True
            End If

            If ServerPreparer.ServiceExists(ServerPreparer.SdsServiceName) OrElse LocalServer.Find() IsNot Nothing Then
                AddCheck(text, False, Loc("SDSAlreadySetUpHere.Message"), True)
            End If

            If cboAddress.Items.Count = 0 Then
                AddCheck(text, False, Loc("NoNetworkAdapterIPv4Address.Message"), True)
            End If

            lblChecks.Text = text.ToString()
        End Sub

        Private Shared Sub AddCheck(text As StringBuilder, ok As Boolean, message As String, Optional warningOnly As Boolean = False)
            text.Append(If(ok, ChrW(&H2714), If(warningOnly, ChrW(&H26A0), ChrW(&H2716)))).Append("   ").AppendLine(message).AppendLine()
        End Sub

        Private Shared Function IsNtfsFixed(drive As DriveInfo) As Boolean
            Try
                Return drive.DriveType = DriveType.Fixed AndAlso drive.IsReady AndAlso String.Equals(drive.DriveFormat, "NTFS", StringComparison.OrdinalIgnoreCase)
            Catch ex As IOException
                Return False
            End Try
        End Function

#End Region

#Region "Components"

        Private Sub btnBrowsePackages_Click(sender As Object, e As EventArgs) Handles btnBrowsePackages.Click
            Dim folder As String = PickFolder(Loc("ChooseFolderHoldsSdsServerPackage.Message"), txtPackageFolder.Text)
            If folder IsNot Nothing Then txtPackageFolder.Text = folder
        End Sub

        Private Sub txtPackageFolder_TextChanged(sender As Object, e As EventArgs) Handles txtPackageFolder.TextChanged
            If m_page = WizardPage.Components Then UpdatePackageStatus()
        End Sub

        Private Sub UpdatePackageStatus()
            Dim folder As String = txtPackageFolder.Text.Trim()
            Dim server As String = ServerPreparer.FindPackage(folder, ServerPreparer.ServerPackagePattern)
            Dim web As String = ServerPreparer.FindPackage(folder, ServerPreparer.WebPackagePattern)

            Dim lines As New StringBuilder()
            lines.AppendLine(If(server Is Nothing, Loc("SDSServerPackageNotFound.Label"), Loc.Format("SDSServerPackage.Label", Path.GetFileName(server))))
            lines.AppendLine(If(web Is Nothing, Loc("WebConsolePackageNotFound.Label"), Loc.Format("WebConsolePackage.Label", Path.GetFileName(web))))
            lblPackageStatus.Text = lines.ToString()
            lblPackageStatus.ForeColor = If(server Is Nothing, Ui.Bad, Ui.Muted)

            chkWebConsole.Enabled = web IsNot Nothing
            If web Is Nothing Then chkWebConsole.Checked = False
        End Sub

        Private Function ValidateComponents() As Boolean
            If ServerPreparer.FindPackage(txtPackageFolder.Text.Trim(), ServerPreparer.ServerPackagePattern) Is Nothing Then
                ThemedMessageBox.Show(Me, Loc("FolderHasNoSdsServerPackage.Message"), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtPackageFolder.Focus()
                Return False
            End If
            Return True
        End Function

#End Region

#Region "Folders"

        ' The deployment root of the SDS server that is already set up here, or Nothing.
        Private m_existingRoot As String

        ''' <summary>Suggests the folders of the server that is already set up here, or the usual ones.</summary>
        Private Sub FillFolders()
            txtRemoteInstall.Text = ServerPreparer.DefaultRemoteInstallFolder()
            txtInstallFolder.Text = ServerPreparer.DefaultInstallFolder()
            txtDataFolder.Text = ServerPreparer.DefaultDataFolder()

            Dim config As ServerHostConfig = ServerHost.ReadConfig()
            If config.Root Is Nothing Then Exit Sub
            txtRemoteInstall.Text = config.Root
            If config.DataDirectory IsNot Nothing Then txtDataFolder.Text = config.DataDirectory
            ' The server is in the SERVER folder of the program folder.
            Dim serverFolder As String = Path.GetDirectoryName(config.SourceFile)
            If String.Equals(Path.GetFileName(serverFolder), "SERVER", StringComparison.OrdinalIgnoreCase) Then txtInstallFolder.Text = Path.GetDirectoryName(serverFolder)
            If Directory.Exists(config.Root) Then m_existingRoot = config.Root.TrimEnd("\"c)
        End Sub

        Private Sub btnBrowseRemoteInstall_Click(sender As Object, e As EventArgs) Handles btnBrowseRemoteInstall.Click
            Dim folder As String = PickFolder(Loc("ChooseWhereSDSREMINSTGoesPick.Message"), txtRemoteInstall.Text)
            If folder IsNot Nothing Then UseRemoteInstallFolder(folder)
        End Sub

        Private Sub UseRemoteInstallFolder(folder As String)
            ' A bare volume gets the standard folder name, like the server's own default.
            If Path.GetPathRoot(folder).TrimEnd("\"c) = folder.TrimEnd("\"c) Then folder = Path.Combine(folder, ServerPreparer.RemoteInstallFolderName)
            txtRemoteInstall.Text = folder
        End Sub

        Private Sub btnBrowseInstall_Click(sender As Object, e As EventArgs) Handles btnBrowseInstall.Click
            Dim folder As String = PickFolder(Loc("ChooseProgramFolderSDSServer.Message"), txtInstallFolder.Text)
            If folder IsNot Nothing Then txtInstallFolder.Text = folder
        End Sub

        Private Sub btnBrowseData_Click(sender As Object, e As EventArgs) Handles btnBrowseData.Click
            Dim folder As String = PickFolder(Loc("ChooseFolderSDSDatabaseLogs.Message"), txtDataFolder.Text)
            If folder IsNot Nothing Then txtDataFolder.Text = folder
        End Sub

        Private Sub txtRemoteInstall_TextChanged(sender As Object, e As EventArgs) Handles txtRemoteInstall.TextChanged
            If m_page = WizardPage.Folders Then UpdateFolderInfo()
        End Sub

        ''' <summary>Volume, free space and warnings for the SDSREMINST path, shown under it.</summary>
        Private Sub UpdateFolderInfo()
            Dim problem As String = Nothing
            Dim warning As String = Nothing
            Dim info As String = CheckRemoteInstall(txtRemoteInstall.Text.Trim(), problem, warning)
            If problem IsNot Nothing Then
                lblRemoteInstallInfo.Text = problem
                lblRemoteInstallInfo.ForeColor = Ui.Bad
            ElseIf warning IsNot Nothing Then
                lblRemoteInstallInfo.Text = info & Environment.NewLine & warning
                lblRemoteInstallInfo.ForeColor = Ui.Warn
            Else
                lblRemoteInstallInfo.Text = info
                lblRemoteInstallInfo.ForeColor = Ui.Muted
            End If
        End Sub

        Private Shared Function CheckRemoteInstall(folder As String, ByRef problem As String, ByRef warning As String) As String
            If folder.Length = 0 OrElse Not IsRootedLocalPath(folder) Then
                problem = Loc("EnterFullLocalPathExample.Message")
                Return Nothing
            End If
            Dim root As String = Path.GetPathRoot(Path.GetFullPath(folder))
            If root.TrimEnd("\"c) = Path.GetFullPath(folder).TrimEnd("\"c) Then
                problem = Loc("SDSREMINSTNeedsFolderOwnNot.Message")
                Return Nothing
            End If
            Dim drive As New DriveInfo(root)
            If Not IsNtfsFixed(drive) Then
                problem = Loc.Format("NotLocalNTFSVolumeSDSREMINST.Message", root.TrimEnd("\"c))
                Return Nothing
            End If
            Dim info As String = Loc.Format("VolumeFree.Message", root.TrimEnd("\"c), If(String.IsNullOrEmpty(drive.VolumeLabel), Loc("NoLabel.Label"), drive.VolumeLabel), FormatSize(drive.AvailableFreeSpace), FormatSize(drive.TotalSize))
            If String.Equals(root.TrimEnd("\"c), ServerPreparer.SystemDrive(), StringComparison.OrdinalIgnoreCase) Then
                warning = Loc("WindowsVolumeImagesGrowQuickly.Message")
            ElseIf drive.AvailableFreeSpace < 20L * 1024 * 1024 * 1024 Then
                warning = Loc("LessThan20GBFree.Message")
            End If
            If Not String.Equals(Path.GetFileName(folder.TrimEnd("\"c)), ServerPreparer.RemoteInstallFolderName, StringComparison.OrdinalIgnoreCase) Then
                warning = Loc.Format("FolderNotNamedSDSREMINSTRoot.Message", If(warning Is Nothing, "", warning & " "))
            End If
            Return info
        End Function

        Private Function ValidateFolders() As Boolean
            Dim problem As String = Nothing
            Dim warning As String = Nothing
            CheckRemoteInstall(txtRemoteInstall.Text.Trim(), problem, warning)
            If problem IsNot Nothing Then Return Refuse(problem, txtRemoteInstall)
            If m_existingRoot IsNot Nothing AndAlso Not String.Equals(Path.GetFullPath(txtRemoteInstall.Text.Trim()).TrimEnd("\"c), m_existingRoot, StringComparison.OrdinalIgnoreCase) Then
                Return Refuse(Loc.Format("SDSAlreadyKeepsImagesDrivers.Message", m_existingRoot), txtRemoteInstall)
            End If
            If Not IsRootedLocalPath(txtInstallFolder.Text.Trim()) Then Return Refuse(Loc("EnterFullLocalPathProgram.Message"), txtInstallFolder)
            If txtDataFolder.Text.Trim().Length > 0 AndAlso Not IsRootedLocalPath(txtDataFolder.Text.Trim()) Then Return Refuse(Loc("EnterFullLocalPathData.Message"), txtDataFolder)
            Dim remote As String = Path.GetFullPath(txtRemoteInstall.Text.Trim()).TrimEnd("\"c) & "\"
            Dim program As String = Path.GetFullPath(txtInstallFolder.Text.Trim()).TrimEnd("\"c) & "\"
            If remote.StartsWith(program, StringComparison.OrdinalIgnoreCase) OrElse program.StartsWith(remote, StringComparison.OrdinalIgnoreCase) Then
                Return Refuse(Loc("KeepProgramFolderSDSREMINSTApart.Message"), txtInstallFolder)
            End If
            Return True
        End Function

        Private Shared Function IsRootedLocalPath(folder As String) As Boolean
            Try
                Return folder.Length >= 3 AndAlso Char.IsLetter(folder(0)) AndAlso folder(1) = ":"c AndAlso (folder(2) = "\"c OrElse folder(2) = "/"c) AndAlso
                       folder.IndexOfAny(Path.GetInvalidPathChars()) < 0 AndAlso Path.GetFullPath(folder).Length > 0
            Catch ex As Exception
                Return False
            End Try
        End Function

        Private Shared Function FormatSize(bytes As Long) As String
            Return Loc.Format("GB.Label", bytes / 1024.0 / 1024.0 / 1024.0)
        End Function

#End Region

#Region "Network"

        ' The PE Helper that creates boot images, Nothing when there is none.
        Private m_peHelper As String

        Private Sub FillAddresses()
            cboAddress.Items.Clear()
            For Each address As BootAddress In ServerPreparer.GetBootAddresses()
                cboAddress.Items.Add(address)
            Next
            If cboAddress.Items.Count > 0 Then cboAddress.SelectedIndex = 0
            ' With several adapters, answering on all of them reaches networks that have their own PXE service.
            chkBindOnly.Checked = cboAddress.Items.Count > 1
            chkBindOnly.Enabled = cboAddress.Items.Count > 0
            rbTftpOnly.Checked = ServerPreparer.ServiceRunning("DHCPServer")
            rbProxyDhcp.Checked = Not rbTftpOnly.Checked
        End Sub

        Private Sub UpdateNetworkNotes()
            If cboAddress.Items.Count = 0 Then
                lblAddressNote.Text = Loc("NoAdapterUpBootIpxe.Message")
                lblAddressNote.ForeColor = Ui.Warn
            Else
                Dim address As BootAddress = TryCast(cboAddress.SelectedItem, BootAddress)
                lblAddressNote.Text = If(address IsNot Nothing AndAlso address.IsVirtual,
                                         Loc("LooksLikeVirtualAdapterVPN.Message"),
                                         Loc("ClientsDownloadWinPEAddressOver.Message"))
                lblAddressNote.ForeColor = If(address IsNot Nothing AndAlso address.IsVirtual, Ui.Warn, Ui.Muted)
            End If
            UpdateBootImageOptions()
            chkConfigureDhcp.Visible = m_dhcpServerRunning
            chkConfigureDhcp.Enabled = rbTftpOnly.Checked
        End Sub

        Private Sub rbTftpOnly_CheckedChanged(sender As Object, e As EventArgs) Handles rbTftpOnly.CheckedChanged
            chkConfigureDhcp.Enabled = rbTftpOnly.Checked
        End Sub

        Private Sub cboAddress_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboAddress.SelectedIndexChanged
            If m_page = WizardPage.Network Then UpdateNetworkNotes()
        End Sub

        Private Sub btnBrowseBootImage_Click(sender As Object, e As EventArgs) Handles btnBrowseBootImage.Click
            Using dialog As New OpenFileDialog()
                dialog.Title = Loc("ChooseWinPEBootImage.Label")
                dialog.Filter = Loc("WindowsImagesWimWimAll.Message")
                If txtBootImage.Text.Trim().Length > 0 AndAlso File.Exists(txtBootImage.Text.Trim()) Then dialog.FileName = txtBootImage.Text.Trim()
                If dialog.ShowDialog(Me) = DialogResult.OK Then UseBootImage(dialog.FileName)
            End Using
        End Sub

        Private Sub UseBootImage(file As String)
            rbBootExisting.Checked = True
            txtBootImage.Text = file
        End Sub

        Private Sub txtBootImage_TextChanged(sender As Object, e As EventArgs) Handles txtBootImage.TextChanged
            If txtBootImage.Focused AndAlso txtBootImage.TextLength > 0 Then rbBootExisting.Checked = True
        End Sub

        ''' <summary>A boot image can only be created with DISMTools and the Windows ADK: says what is missing.</summary>
        Private Sub UpdateBootImageOptions()
            m_peHelper = DtpeImageBuilder.FindHelper(txtPackageFolder.Text)
            Dim missing As List(Of DtpeRequirement) = DtpeImageBuilder.FindMissing(m_peHelper)
            Dim texts As SectionLocalizer = LocalizationService.ForSection("BootImageCreateDialog")
            rbBootCreate.Enabled = missing.Count = 0
            If Not rbBootCreate.Enabled Then rbBootExisting.Checked = True
            chkBootDrivers.Enabled = rbBootCreate.Checked
            rbBootExisting.Text = Loc(If(HasBootImage(), "rbBootExisting.Text", "BootImageRequired.Label"))
            lblBootCreateNote.Text = If(missing.Count = 0, Loc("BootCreateReady.Message"), Loc.Format("BootCreateMissing.Message", String.Join("; ", missing.Select(Function(m As DtpeRequirement) texts(m.ToString() & ".Label")))))
            lblBootCreateNote.ForeColor = If(missing.Count = 0, Ui.Muted, Ui.Warn)
        End Sub

        ''' <summary>True when the server was set up before and has a boot image, which can stay.</summary>
        Private Function HasBootImage() As Boolean
            Try
                Return File.Exists(ServerHost.BootImagePath(Path.Combine(Path.GetFullPath(txtRemoteInstall.Text.Trim()), "PXECORE")))
            Catch ex As Exception When TypeOf ex Is ArgumentException OrElse TypeOf ex Is NotSupportedException OrElse TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
                Return False
            End Try
        End Function

        Private Sub rbBootCreate_CheckedChanged(sender As Object, e As EventArgs) Handles rbBootCreate.CheckedChanged
            chkBootDrivers.Enabled = rbBootCreate.Checked
        End Sub

        Private Function ValidateNetwork() As Boolean
            If rbProxyDhcp.Checked AndAlso m_dhcpServerRunning Then
                If ThemedMessageBox.Show(Me, Loc("DHCPServerRoleRunsComputer2.Message"), Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return False
            End If
            Dim image As String = txtBootImage.Text.Trim()
            ' Without one, computers find the server and then have nothing to start.
            If rbBootExisting.Checked AndAlso image.Length = 0 AndAlso Not HasBootImage() Then Return Refuse(Loc("BootImageRequired.Message"), txtBootImage)
            If rbBootExisting.Checked AndAlso image.Length > 0 Then
                If Not File.Exists(image) Then Return Refuse(Loc("BootImageWasNotFound.Message"), txtBootImage)
                Try
                    If Not ServerHost.IsWimFile(image) Then Return Refuse(Loc("FileNotWIMImage.Message"), txtBootImage)
                Catch ex As IOException
                    Return Refuse(Loc.Format("BootImageCannotRead.Message", ex.Message), txtBootImage)
                End Try
            End If
            Return True
        End Function

#End Region

#Region "HTTPS"

        Private m_httpsPrepared As Boolean
        ' The certificate chosen in the Windows Security dialog (always LocalMachine\My), or Nothing.
        Private m_certificate As CertificateChoice

        ''' <summary>Describes the self-signed option, and preselects what an earlier setup chose.</summary>
        Private Sub PrepareHttpsPage()
            Dim names As New List(Of String)()
            Dim addresses As New List(Of String)()
            SdsCertificates.GetDefaultNames(names, addresses)
            lblCreateNote.Text = Loc.Format("SubjectValidYearsClientsDo.Message", SdsCertificates.SelfSignedSubject, SdsCertificates.SelfSignedValidityYears, String.Join(", ", names.Concat(addresses)))
            If m_httpsPrepared Then Exit Sub
            m_httpsPrepared = True

            ' Running the wizard again keeps the choice made the last time.
            Dim configured As String = ServerPreparer.ReadConfiguredThumbprint(txtInstallFolder.Text.Trim())
            If configured IsNot Nothing AndAlso configured.Length = 0 Then
                rbHttpsNone.Checked = True
            ElseIf configured IsNot Nothing Then
                Using certificate As X509Certificate2 = SdsCertificates.Open(configured, StoreLocation.LocalMachine)
                    If certificate IsNot Nothing AndAlso SdsCertificates.IsUsable(certificate) Then
                        m_certificate = SdsCertificates.Describe(certificate, StoreLocation.LocalMachine)
                        rbHttpsExisting.Checked = True
                    End If
                End Using
            End If
            UpdateHttpsControls()
        End Sub

        Private Sub HttpsOption_CheckedChanged(sender As Object, e As EventArgs) Handles rbHttpsCreate.CheckedChanged, rbHttpsExisting.CheckedChanged, rbHttpsNone.CheckedChanged
            UpdateHttpsControls()
        End Sub

        Private Sub UpdateHttpsControls()
            chkRemoveOldCertificates.Enabled = rbHttpsCreate.Checked
            btnViewCertificate.Enabled = m_certificate IsNot Nothing
            If m_certificate Is Nothing Then
                lblSelectedCertificate.Text = Loc("lblSelectedCertificate.Text")
                lblSelectedCertificate.ForeColor = Ui.Muted
                lblCertificateNote.Text = Loc("ChooseOpensWindowsCertificateSelection.Message")
            Else
                Dim c As CertificateChoice = m_certificate
                lblSelectedCertificate.Text = Loc.Format("IssuedIssuedExpiresThumbprint.Message",
                                                            c.IssuedTo, If(String.IsNullOrEmpty(c.FriendlyName), "", " (" & c.FriendlyName & ")"), c.IssuedBy, c.NotAfter.ToShortDateString(), c.Thumbprint)
                lblSelectedCertificate.ForeColor = ForeColor
                lblCertificateNote.Text = If(String.IsNullOrEmpty(c.AlternativeNames), Loc("CertificateHasNoAlternativeNames.Message"), Loc.Format("Covers.Label", c.AlternativeNames))
            End If
        End Sub

        Private Sub btnChooseCertificate_Click(sender As Object, e As EventArgs) Handles btnChooseCertificate.Click
            Dim candidates As X509Certificate2Collection = SdsCertificates.GetCandidates()
            Try
                If candidates.Count = 0 Then
                    ThemedMessageBox.Show(Me, Loc("NoCertificateComputerStoreLocalMachine.Message"), Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Exit Sub
                End If
                Dim chosen As X509Certificate2Collection = X509Certificate2UI.SelectFromCollection(candidates, Loc("HTTPSCertificate.Label"),
                    Loc("ChooseCertificateSDSServerWeb.Message"), X509SelectionFlag.SingleSelection, Handle)
                If chosen.Count = 0 Then Exit Sub
                m_certificate = SdsCertificates.Describe(chosen(0), StoreLocation.LocalMachine)
                rbHttpsExisting.Checked = True
                UpdateHttpsControls()
            Finally
                For Each certificate As X509Certificate2 In candidates
                    certificate.Dispose()
                Next
            End Try
        End Sub

        Private Sub btnViewCertificate_Click(sender As Object, e As EventArgs) Handles btnViewCertificate.Click
            If m_certificate Is Nothing Then Exit Sub
            Using certificate As X509Certificate2 = SdsCertificates.Open(m_certificate.Thumbprint, StoreLocation.LocalMachine)
                If certificate Is Nothing Then
                    ThemedMessageBox.Show(Me, Loc("CertificateNoLongerComputerStore.Message"), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    m_certificate = Nothing
                    UpdateHttpsControls()
                    Exit Sub
                End If
                X509Certificate2UI.DisplayCertificate(certificate, Handle)
            End Using
        End Sub

        Private Function SelectedCertificate() As CertificateChoice
            Return If(rbHttpsExisting.Checked, m_certificate, Nothing)
        End Function

        Private Function ValidateHttps() As Boolean
            If rbHttpsExisting.Checked AndAlso m_certificate Is Nothing Then Return Refuse(Loc("ChooseCertificateAnotherOption.Message"), btnChooseCertificate)
            Return True
        End Function

#End Region

#Region "Policy"

        Private Sub PolicyOption_CheckedChanged(sender As Object, e As EventArgs) Handles rbRespondNone.CheckedChanged, rbRespondKnown.CheckedChanged, rbRespondAll.CheckedChanged
            UpdatePolicyControls()
        End Sub

        Private Sub chkRequireApproval_CheckedChanged(sender As Object, e As EventArgs) Handles chkRequireApproval.CheckedChanged
            UpdatePolicyControls()
        End Sub

        Private Sub UpdatePolicyControls()
            chkRequireApproval.Enabled = rbRespondAll.Checked
            Dim approval As Boolean = rbRespondAll.Checked AndAlso chkRequireApproval.Checked
            lblPendingMessage.Enabled = approval
            txtPendingMessage.Enabled = approval
            If rbRespondNone.Checked Then
                lblPolicyNote.Text = Loc("NoComputerCanBootServer.Message")
            ElseIf rbRespondKnown.Checked Then
                lblPolicyNote.Text = Loc("OnlyComputersAddedSDSManager.Message")
            ElseIf approval Then
                lblPolicyNote.Text = Loc("UnknownComputersWaitBootUntil.Message")
            Else
                lblPolicyNote.Text = Loc("EveryComputerNetworkPXEBoots.Message")
            End If
        End Sub

#End Region

#Region "Review and run"

        Private Function BuildOptions() As ServerPrepOptions
            Dim address As BootAddress = TryCast(cboAddress.SelectedItem, BootAddress)
            Dim selected As CertificateChoice = SelectedCertificate()
            Dim policy As String = If(rbRespondNone.Checked, "RespondToNone", If(rbRespondKnown.Checked, "KnownOnly", "All"))
            Return New ServerPrepOptions With {
                .PackageFolder = txtPackageFolder.Text.Trim(),
                .InstallFolder = Path.GetFullPath(txtInstallFolder.Text.Trim()),
                .RemoteInstallFolder = Path.GetFullPath(txtRemoteInstall.Text.Trim()),
                .DataFolder = If(txtDataFolder.Text.Trim().Length = 0, "", Path.GetFullPath(txtDataFolder.Text.Trim())),
                .InstallWebConsole = chkWebConsole.Checked,
                .Https = If(rbHttpsCreate.Checked, HttpsMode.CreateSelfSigned, If(rbHttpsExisting.Checked, HttpsMode.Existing, HttpsMode.None)),
                .CertificateThumbprint = If(selected IsNot Nothing, selected.Thumbprint, Nothing),
                .CertificateLocation = StoreLocation.LocalMachine,
                .RemovePreviousCertificates = chkRemoveOldCertificates.Checked,
                .SdsAsService = chkSdsService.Checked,
                .PxeAsService = chkPxeService.Checked,
                .PxeMode = If(rbProxyDhcp.Checked, PxeAnswerMode.ProxyDhcp, PxeAnswerMode.TftpHttpOnly),
                .ConfigureDhcp = m_dhcpServerRunning AndAlso rbTftpOnly.Checked AndAlso chkConfigureDhcp.Checked,
                .BindAddress = If(address IsNot Nothing AndAlso chkBindOnly.Checked, address.Address, ""),
                .BootServerAddress = If(address IsNot Nothing, address.Address, "127.0.0.1"),
                .BootImage = If(rbBootExisting.Checked, txtBootImage.Text.Trim(), ""),
                .CreateBootImageWith = If(rbBootCreate.Checked, m_peHelper, Nothing),
                .BootImageDrivers = chkBootDrivers.Checked,
                .ResponsePolicy = policy,
                .RequireApproval = policy = "All" AndAlso chkRequireApproval.Checked,
                .PendingMessage = txtPendingMessage.Text.Trim()}
        End Function

        Private Shared Function DescribeOptions(o As ServerPrepOptions) As String
            Dim text As New StringBuilder()
            text.AppendLine(Loc("Programs.Label"))
            AddField(text, Loc("Packages.Label"), o.PackageFolder)
            AddField(text, Loc("SDSServer.Label"), Path.Combine(o.InstallFolder, "SERVER") & "  " & If(o.SdsAsService, Loc("WindowsServiceSDSAutomatic.Label"), Loc("ConsoleApplication.Label")))
            AddField(text, Loc("WebConsole.Label"), If(o.InstallWebConsole, Path.Combine(o.InstallFolder, "WEBCLIENT"), Loc("NotInstalled.Label")))
            Select Case o.Https
                Case HttpsMode.CreateSelfSigned
                    AddField(text, Loc("HTTPSCertificate.Label"), Loc.Format("CreateSelfSignedCertificateLocalMachine.Message", If(o.RemovePreviousCertificates, Loc("ReplacingPreviousOne.Label"), "")))
                Case HttpsMode.Existing
                    AddField(text, Loc("HTTPSCertificate.Label"), Loc.Format("My.Label", o.CertificateThumbprint, o.CertificateLocation))
                Case Else
                    AddField(text, Loc("HTTPSCertificate.Label"), Loc("NoneHTTPOnly.Label"))
            End Select
            text.AppendLine()
            text.AppendLine(Loc("Folders.Label"))
            AddField(text, Loc("DeploymentRoot.Label"), o.RemoteInstallFolder)
            AddField(text, Loc("SharpPXE.Label"), Path.Combine(o.RemoteInstallFolder, "PXECORE") & "  " & If(o.PxeAsService, Loc("WindowsServiceSharpPXEAutomatic.Label"), Loc("ConsoleApplication.Label")))
            AddField(text, Loc("Data.Label"), If(String.IsNullOrEmpty(o.DataFolder), ServerPreparer.DefaultDataFolder(), o.DataFolder))
            text.AppendLine()
            text.AppendLine(Loc("NetworkBoot.Label"))
            AddField(text, Loc("AnswerMode.Label"), If(o.PxeMode = PxeAnswerMode.ProxyDhcp, Loc("ProxyDHCPNextExistingDHCPServer.Message"), If(o.ConfigureDhcp, Loc("TFTPHTTPOnlyDhcpSetUp.Message"), Loc("TFTPHTTPOnlySetDHCP.Message"))))
            AddField(text, Loc("Serve.Label"), If(String.IsNullOrEmpty(o.BindAddress), Loc("EveryAdapter.Label"), o.BindAddress))
            AddField(text, Loc("WinPEAddress.Label"), "http://" & o.BootServerAddress & "/")
            AddField(text, Loc("HTTPPort.Label"), Loc("OneSharpPXEIni80Default.Message"))
            AddField(text, Loc("BootImage.Label"), If(o.CreateBootImageWith IsNot Nothing, Loc("BootImageCreated.Label"), If(String.IsNullOrEmpty(o.BootImage), Loc("Unchanged.Label"), o.BootImage)))
            text.AppendLine()
            text.AppendLine(Loc("ClientPolicy.Label"))
            Select Case o.ResponsePolicy
                Case "RespondToNone" : text.AppendLine(Loc("DoNotAnswerAnyComputer.Label"))
                Case "KnownOnly" : text.AppendLine(Loc("AnswerKnownComputersOnly.Label"))
                Case Else : text.AppendLine(Loc.Format("AnswerEveryComputer.Label", If(o.RequireApproval, Loc("UnknownOnesAfterAdministratorApproval.Label"), "")))
            End Select
            If o.RequireApproval AndAlso Not String.IsNullOrEmpty(o.PendingMessage) Then AddField(text, Loc("MessageWhileWaiting.Label"), o.PendingMessage)
            Return text.ToString()
        End Function

        ''' <summary>Adds an indented "caption: value" line, with the values lined up.</summary>
        Private Shared Sub AddField(text As StringBuilder, caption As String, value As String)
            text.Append("  ").Append((caption & ":").PadRight(26)).Append(" ").AppendLine(value)
        End Sub

        ''' <summary>The server cannot start without its .NET runtimes: install them before anything changes, unless the package has them.</summary>
        Private Function EnsureRuntimes() As Boolean
            Try
                If ServerPreparer.IsSelfContained(ServerPreparer.FindPackage(m_options.PackageFolder, ServerPreparer.ServerPackagePattern)) Then Return True
            Catch ex As Exception
                ' A package that cannot be read is reported by the setup.
                Return True
            End Try
            Return DotNetRuntimeDialog.EnsureInstalled(Me)
        End Function

        Private Async Function RunSetupAsync() As Task
            m_running = True
            m_cancel = New CancellationTokenSource()
            txtLog.Clear()
            barProgress.Value = 0
            lblStage.Text = Loc("SettingUpSDSTakesFew.Message")
            lblStageDetail.Text = ""
            UpdateButtons()
            UseWaitCursor = True

            StartBlurbs()

            Dim progress As New Progress(Of ServerPrepProgress)(AddressOf ShowProgress)
            Dim preparer As New ServerPreparer(m_options, AddressOf AppendLog, progress)
            Try
                Await preparer.RunAsync(m_cancel.Token)
                m_succeeded = True
                AppendLog("")
                AppendLog(Loc("Done.Message"))
                lblDone.Text = Loc.Format("ComputerNowSDSServerNext.Message", If(String.IsNullOrEmpty(m_options.BootImage), Loc("BootImageStillOneSharpPXE.Message"), ""))
                lblDone.ForeColor = Ui.Muted
            Catch ex As OperationCanceledException
                AppendLog("")
                AppendLog(Loc("StoppedStepsAboveStayDone.Message"))
                lblDone.Text = Loc("SetupWasStoppedBeforeFinished.Message")
                lblDone.ForeColor = Ui.Warn
            Catch ex As Exception
                AppendLog("")
                AppendLog(Loc.Format("FAILED.Label", ex.Message))
                lblDone.Text = Loc.Format("SetupDidNotFinishLog.Message", ex.Message)
                lblDone.ForeColor = Ui.Bad
            Finally
                m_running = False
                StopBlurbs()
                UseWaitCursor = False
                m_cancel.Dispose()
                m_cancel = Nothing
            End Try
            txtDoneLog.Text = txtLog.Text
            chkOpenManager.Visible = m_succeeded
            ' WDS is still there when it ran during setup: offer to bring its content over now.
            Dim wds As Boolean = m_succeeded AndAlso WdsReader.IsWdsServerRunning()
            chkMigrateWds.Visible = wds
            lblMigrateNote.Visible = wds
            chkMigrateWds.Checked = wds
        End Function

        ''' <summary>Port of the web console (Urls in its appsettings.json).</summary>
        Private Const WebConsolePort As Integer = 8351

        ' What SDS can do, a title and a text each, shown in turn while the server is set up.
        Private m_blurbs As List(Of KeyValuePair(Of String, String))
        Private m_blurb As Integer

        Private Sub StartBlurbs()
            m_blurbs = New List(Of KeyValuePair(Of String, String))()
            ' Only true when the web console is installed.
            If m_options.InstallWebConsole Then AddBlurb("Phone", String.Format("http://{0}:{1}", m_options.BootServerAddress, WebConsolePort))
            For Each name As String In {"Groups", "Drivers", "Approval", "Multicast", "Unattended", "Wds", "Languages"}
                AddBlurb(name)
            Next
            m_blurb = 0
            ShowBlurb()
            pnlBlurb.BackColor = Ui.Surface
            pnlBlurb.Visible = True
            BlurbTimer.Start()
        End Sub

        Private Sub AddBlurb(name As String, ParamArray args As Object())
            m_blurbs.Add(New KeyValuePair(Of String, String)(Loc("Blurb." & name & ".Title"), Loc.Format("Blurb." & name & ".Text", args)))
        End Sub

        Private Sub ShowBlurb()
            lblBlurbTitle.Text = m_blurbs(m_blurb).Key
            lblBlurb.Text = m_blurbs(m_blurb).Value
        End Sub

        Private Sub StopBlurbs()
            BlurbTimer.Stop()
            pnlBlurb.Visible = False
        End Sub

        Private Sub BlurbTimer_Tick(sender As Object, e As EventArgs) Handles BlurbTimer.Tick
            m_blurb = (m_blurb + 1) Mod m_blurbs.Count
            ShowBlurb()
        End Sub

        Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
            BlurbTimer.Dispose()
            MyBase.OnFormClosed(e)
        End Sub

        ''' <summary>Overall percentage on the bar, the current operation (DISM, copy, extraction) under it.</summary>
        Private Sub ShowProgress(value As ServerPrepProgress)
            barProgress.Value = Math.Max(0, Math.Min(100, value.Percent))
            lblStageDetail.Text = If(value.Detail, "")
        End Sub

        ''' <summary>Adds a line to the log. Called from worker threads too.</summary>
        Private Sub AppendLog(line As String)
            If InvokeRequired Then
                BeginInvoke(New Action(Of String)(AddressOf AppendLog), line)
                Exit Sub
            End If
            txtLog.AppendText(line & Environment.NewLine)
            If line.StartsWith("== ", StringComparison.Ordinal) Then lblStage.Text = line.Substring(3) & "..."
        End Sub

        Private Sub chkMigrateWds_CheckedChanged(sender As Object, e As EventArgs) Handles chkMigrateWds.CheckedChanged
            ' The migration runs in SDS Manager, so it opens either way.
            If chkMigrateWds.Checked Then chkOpenManager.Checked = True
            chkOpenManager.Enabled = Not chkMigrateWds.Checked
        End Sub

        Private Sub btnSaveLog_Click(sender As Object, e As EventArgs) Handles btnSaveLog.Click
            Using dialog As New SaveFileDialog()
                dialog.Filter = Loc("TextFilesTxtTxt.Label")
                dialog.FileName = String.Format("SdsServerSetup_{0:yyyyMMdd-HHmmss}.txt", DateTime.Now)
                If dialog.ShowDialog(Me) = DialogResult.OK Then File.WriteAllText(dialog.FileName, txtDoneLog.Text)
            End Using
        End Sub

#End Region

#Region "Helpers"

        Private Function PickFolder(description As String, current As String) As String
            Using dialog As New FolderBrowserDialog()
                dialog.Description = description
                dialog.ShowNewFolderButton = True
                If Directory.Exists(current) Then dialog.SelectedPath = current
                If dialog.ShowDialog(Me) = DialogResult.OK Then Return dialog.SelectedPath
            End Using
            Return Nothing
        End Function

        Private Function Refuse(message As String, field As Control) As Boolean
            ThemedMessageBox.Show(Me, message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            field.Focus()
            Return False
        End Function

#End Region

        ''' <summary>Shows the texts of the designer in the language of the program (see the [ServerPrepWizard] section of the language files).</summary>
        Private Sub LocalizeControls()
            Text = Loc("Form.Text")
            btnCancel.Text = Loc("btnCancel.Text")
            btnNext.Text = Loc("btnNext.Text")
            btnBack.Text = Loc("btnBack.Text")
            btnSaveLog.Text = Loc("btnSaveLog.Text")
            lblWelcomeTitle.Text = Loc("lblWelcomeTitle.Text")
            lblWelcome.Text = Loc("lblWelcome.Text")
            lblComponentsIntro.Text = Loc("lblComponentsIntro.Text")
            lblPackageFolder.Text = Loc("lblPackageFolder.Text")
            btnBrowsePackages.Text = Loc("btnBrowsePackages.Text")
            chkWebConsole.Text = Loc("chkWebConsole.Text")
            grpServices.Text = Loc("grpServices.Text")
            chkSdsService.Text = Loc("chkSdsService.Text")
            chkPxeService.Text = Loc("chkPxeService.Text")
            lblServicesNote.Text = Loc("lblServicesNote.Text")
            lblFoldersIntro.Text = Loc("lblFoldersIntro.Text")
            lblRemoteInstall.Text = Loc("lblRemoteInstall.Text")
            btnBrowseRemoteInstall.Text = Loc("btnBrowseRemoteInstall.Text")
            lblInstallFolder.Text = Loc("lblInstallFolder.Text")
            btnBrowseInstall.Text = Loc("btnBrowseInstall.Text")
            lblDataFolder.Text = Loc("lblDataFolder.Text")
            btnBrowseData.Text = Loc("btnBrowseData.Text")
            lblDataNote.Text = Loc("lblDataNote.Text")
            lblNetworkIntro.Text = Loc("lblNetworkIntro.Text")
            lblAddress.Text = Loc("lblAddress.Text")
            chkBindOnly.Text = Loc("chkBindOnly.Text")
            rbProxyDhcp.Text = Loc("rbProxyDhcp.Text")
            lblProxyNote.Text = Loc("lblProxyNote.Text")
            rbTftpOnly.Text = Loc("rbTftpOnly.Text")
            lblTftpNote.Text = Loc("lblTftpNote.Text")
            chkConfigureDhcp.Text = Loc("chkConfigureDhcp.Text")
            rbBootExisting.Text = Loc("rbBootExisting.Text")
            rbBootCreate.Text = Loc("rbBootCreate.Text")
            chkBootDrivers.Text = LocalizationService.ForSection("BootImageCreateDialog")("chkDrivers.Text")
            btnBrowseBootImage.Text = Loc("btnBrowseBootImage.Text")
            lblHttpsIntro.Text = Loc("lblHttpsIntro.Text")
            rbHttpsCreate.Text = Loc("rbHttpsCreate.Text")
            chkRemoveOldCertificates.Text = Loc("chkRemoveOldCertificates.Text")
            rbHttpsExisting.Text = Loc("rbHttpsExisting.Text")
            lblSelectedCertificate.Text = Loc("lblSelectedCertificate.Text")
            btnChooseCertificate.Text = Loc("btnChooseCertificate.Text")
            btnViewCertificate.Text = Loc("btnViewCertificate.Text")
            rbHttpsNone.Text = Loc("rbHttpsNone.Text")
            lblPolicyIntro.Text = Loc("lblPolicyIntro.Text")
            rbRespondNone.Text = Loc("rbRespondNone.Text")
            rbRespondKnown.Text = Loc("rbRespondKnown.Text")
            rbRespondAll.Text = Loc("rbRespondAll.Text")
            chkRequireApproval.Text = Loc("chkRequireApproval.Text")
            lblPendingMessage.Text = Loc("lblPendingMessage.Text")
            lblReview.Text = Loc("lblReview.Text")
            lblDoneTitle.Text = Loc("lblDoneTitle.Text")
            chkOpenManager.Text = Loc("chkOpenManager.Text")
            chkMigrateWds.Text = Loc("chkMigrateWds.Text")
            lblMigrateNote.Text = Loc("lblMigrateNote.Text")
        End Sub

    End Class

End Namespace
