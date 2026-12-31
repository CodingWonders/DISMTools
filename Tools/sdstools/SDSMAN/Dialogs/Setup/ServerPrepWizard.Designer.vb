Namespace Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class ServerPrepWizard
        Inherits System.Windows.Forms.Form

        'Form overrides dispose to clean up the component list.
        <System.Diagnostics.DebuggerNonUserCode()> _
        Protected Overrides Sub Dispose(ByVal disposing As Boolean)
            Try
                If disposing AndAlso components IsNot Nothing Then
                    components.Dispose()
                End If
            Finally
                MyBase.Dispose(disposing)
            End Try
        End Sub

        'Required by the Windows Form Designer
        Private components As System.ComponentModel.IContainer

        'NOTE: The following procedure is required by the Windows Form Designer
        'It can be modified using the Windows Form Designer.
        'Do not modify it using the code editor.
        <System.Diagnostics.DebuggerStepThrough()> _
        Private Sub InitializeComponent()
            Me.hdrPage = New SdsManager.Controls.WizardHeader()
            Me.sepHeader = New SdsManager.Controls.WizardSeparator()
            Me.sepButtons = New SdsManager.Controls.WizardSeparator()
            Me.wmkSide = New SdsManager.Controls.WizardWatermark()
            Me.pnlButtons = New SdsManager.ThemedFlowLayoutPanel()
            Me.btnCancel = New SdsManager.ThemedButton()
            Me.btnNext = New SdsManager.ThemedButton()
            Me.btnBack = New SdsManager.ThemedButton()
            Me.btnSaveLog = New SdsManager.ThemedButton()
            Me.pnlPages = New SdsManager.ThemedPanel()
            Me.pageWelcome = New SdsManager.ThemedPanel()
            Me.pageComponents = New SdsManager.ThemedPanel()
            Me.pageFolders = New SdsManager.ThemedPanel()
            Me.pageNetwork = New SdsManager.ThemedPanel()
            Me.pageHttps = New SdsManager.ThemedPanel()
            Me.pagePolicy = New SdsManager.ThemedPanel()
            Me.pageReview = New SdsManager.ThemedPanel()
            Me.pageRun = New SdsManager.ThemedPanel()
            Me.pageDone = New SdsManager.ThemedPanel()
            Me.lblWelcomeTitle = New SdsManager.ThemedLabel()
            Me.lblWelcome = New SdsManager.ThemedLabel()
            Me.lblChecks = New SdsManager.ThemedLabel()
            Me.lblComponentsIntro = New SdsManager.ThemedLabel()
            Me.lblPackageFolder = New SdsManager.ThemedLabel()
            Me.txtPackageFolder = New SdsManager.ThemedTextBox()
            Me.btnBrowsePackages = New SdsManager.ThemedButton()
            Me.lblPackageStatus = New SdsManager.ThemedLabel()
            Me.chkWebConsole = New SdsManager.ThemedCheckBox()
            Me.grpServices = New SdsManager.ThemedGroupBox()
            Me.chkSdsService = New SdsManager.ThemedCheckBox()
            Me.chkPxeService = New SdsManager.ThemedCheckBox()
            Me.lblServicesNote = New SdsManager.ThemedLabel()
            Me.lblFoldersIntro = New SdsManager.ThemedLabel()
            Me.lblRemoteInstall = New SdsManager.ThemedLabel()
            Me.txtRemoteInstall = New SdsManager.ThemedTextBox()
            Me.btnBrowseRemoteInstall = New SdsManager.ThemedButton()
            Me.lblRemoteInstallInfo = New SdsManager.ThemedLabel()
            Me.lblInstallFolder = New SdsManager.ThemedLabel()
            Me.txtInstallFolder = New SdsManager.ThemedTextBox()
            Me.btnBrowseInstall = New SdsManager.ThemedButton()
            Me.lblDataFolder = New SdsManager.ThemedLabel()
            Me.txtDataFolder = New SdsManager.ThemedTextBox()
            Me.btnBrowseData = New SdsManager.ThemedButton()
            Me.lblDataNote = New SdsManager.ThemedLabel()
            Me.lblNetworkIntro = New SdsManager.ThemedLabel()
            Me.lblAddress = New SdsManager.ThemedLabel()
            Me.cboAddress = New SdsManager.ThemedComboBox()
            Me.chkBindOnly = New SdsManager.ThemedCheckBox()
            Me.lblAddressNote = New SdsManager.ThemedLabel()
            Me.rbProxyDhcp = New SdsManager.ThemedRadioButton()
            Me.lblProxyNote = New SdsManager.ThemedLabel()
            Me.rbTftpOnly = New SdsManager.ThemedRadioButton()
            Me.lblTftpNote = New SdsManager.ThemedLabel()
            Me.chkConfigureDhcp = New SdsManager.ThemedCheckBox()
            Me.pnlBootImage = New SdsManager.ThemedPanel()
            Me.rbBootExisting = New SdsManager.ThemedRadioButton()
            Me.rbBootCreate = New SdsManager.ThemedRadioButton()
            Me.lblBootCreateNote = New SdsManager.ThemedLabel()
            Me.chkBootDrivers = New SdsManager.ThemedCheckBox()
            Me.txtBootImage = New SdsManager.ThemedTextBox()
            Me.btnBrowseBootImage = New SdsManager.ThemedButton()
            Me.lblHttpsIntro = New SdsManager.ThemedLabel()
            Me.rbHttpsCreate = New SdsManager.ThemedRadioButton()
            Me.lblCreateNote = New SdsManager.ThemedLabel()
            Me.chkRemoveOldCertificates = New SdsManager.ThemedCheckBox()
            Me.rbHttpsExisting = New SdsManager.ThemedRadioButton()
            Me.lblSelectedCertificate = New SdsManager.ThemedLabel()
            Me.btnChooseCertificate = New SdsManager.ThemedButton()
            Me.btnViewCertificate = New SdsManager.ThemedButton()
            Me.lblCertificateNote = New SdsManager.ThemedLabel()
            Me.rbHttpsNone = New SdsManager.ThemedRadioButton()
            Me.lblPolicyIntro = New SdsManager.ThemedLabel()
            Me.rbRespondNone = New SdsManager.ThemedRadioButton()
            Me.rbRespondKnown = New SdsManager.ThemedRadioButton()
            Me.rbRespondAll = New SdsManager.ThemedRadioButton()
            Me.chkRequireApproval = New SdsManager.ThemedCheckBox()
            Me.lblPendingMessage = New SdsManager.ThemedLabel()
            Me.txtPendingMessage = New SdsManager.ThemedTextBox()
            Me.lblPolicyNote = New SdsManager.ThemedLabel()
            Me.lblReview = New SdsManager.ThemedLabel()
            Me.txtSummary = New SdsManager.ThemedTextBox()
            Me.lblStage = New SdsManager.ThemedLabel()
            Me.barProgress = New SdsManager.ThemedProgressBar()
            Me.lblStageDetail = New SdsManager.ThemedLabel()
            Me.txtLog = New SdsManager.ThemedTextBox()
            Me.pnlBlurb = New SdsManager.ThemedPanel()
            Me.lblBlurbTitle = New SdsManager.ThemedLabel()
            Me.lblBlurb = New SdsManager.ThemedLabel()
            Me.BlurbTimer = New System.Windows.Forms.Timer()
            Me.lblDoneTitle = New SdsManager.ThemedLabel()
            Me.lblDone = New SdsManager.ThemedLabel()
            Me.chkOpenManager = New SdsManager.ThemedCheckBox()
            Me.chkMigrateWds = New SdsManager.ThemedCheckBox()
            Me.lblMigrateNote = New SdsManager.ThemedLabel()
            Me.txtDoneLog = New SdsManager.ThemedTextBox()
            Me.pnlButtons.SuspendLayout()
            Me.pnlPages.SuspendLayout()
            Me.pageWelcome.SuspendLayout()
            Me.pageComponents.SuspendLayout()
            Me.pageFolders.SuspendLayout()
            Me.pageNetwork.SuspendLayout()
            Me.pnlBootImage.SuspendLayout()
            Me.pageHttps.SuspendLayout()
            Me.pagePolicy.SuspendLayout()
            Me.pageReview.SuspendLayout()
            Me.pageRun.SuspendLayout()
            Me.pnlBlurb.SuspendLayout()
            Me.pageDone.SuspendLayout()
            Me.grpServices.SuspendLayout()
            Me.SuspendLayout()
            '
            'hdrPage
            '
            Me.hdrPage.BackColor = System.Drawing.Color.White
            Me.hdrPage.Dock = System.Windows.Forms.DockStyle.Top
            Me.hdrPage.Glyph = SdsManager.Controls.WizardGlyph.Server
            Me.hdrPage.Location = New System.Drawing.Point(0, 0)
            Me.hdrPage.Name = "hdrPage"
            Me.hdrPage.Size = New System.Drawing.Size(760, 60)
            Me.hdrPage.TabIndex = 2
            '
            'sepHeader
            '
            Me.sepHeader.Dock = System.Windows.Forms.DockStyle.Top
            Me.sepHeader.Location = New System.Drawing.Point(0, 60)
            Me.sepHeader.Name = "sepHeader"
            Me.sepHeader.Size = New System.Drawing.Size(760, 1)
            Me.sepHeader.TabIndex = 3
            '
            'sepButtons
            '
            Me.sepButtons.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.sepButtons.Location = New System.Drawing.Point(0, 520)
            Me.sepButtons.Name = "sepButtons"
            Me.sepButtons.Size = New System.Drawing.Size(760, 1)
            Me.sepButtons.TabIndex = 5
            '
            'wmkSide
            '
            Me.wmkSide.Dock = System.Windows.Forms.DockStyle.Left
            Me.wmkSide.Glyph = SdsManager.Controls.WizardGlyph.Server
            Me.wmkSide.Location = New System.Drawing.Point(0, 0)
            Me.wmkSide.Name = "wmkSide"
            Me.wmkSide.Size = New System.Drawing.Size(164, 520)
            Me.wmkSide.TabIndex = 4
            '
            'pnlButtons
            '
            Me.pnlButtons.AutoSize = True
            Me.pnlButtons.Controls.Add(Me.btnCancel)
            Me.pnlButtons.Controls.Add(Me.btnNext)
            Me.pnlButtons.Controls.Add(Me.btnBack)
            Me.pnlButtons.Controls.Add(Me.btnSaveLog)
            Me.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.pnlButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
            Me.pnlButtons.Location = New System.Drawing.Point(0, 489)
            Me.pnlButtons.Name = "pnlButtons"
            Me.pnlButtons.Padding = New System.Windows.Forms.Padding(12, 8, 12, 12)
            Me.pnlButtons.Size = New System.Drawing.Size(760, 51)
            Me.pnlButtons.TabIndex = 1
            '
            'btnCancel
            '
            Me.btnCancel.AutoSize = True
            Me.btnCancel.Margin = New System.Windows.Forms.Padding(8, 3, 3, 3)
            Me.btnCancel.Name = "btnCancel"
            Me.btnCancel.Size = New System.Drawing.Size(85, 25)
            Me.btnCancel.TabIndex = 0
            Me.btnCancel.Text = "Cancel"
            Me.btnCancel.UseVisualStyleBackColor = True
            '
            'btnNext
            '
            Me.btnNext.AutoSize = True
            Me.btnNext.Margin = New System.Windows.Forms.Padding(0, 3, 3, 3)
            Me.btnNext.Name = "btnNext"
            Me.btnNext.Size = New System.Drawing.Size(85, 25)
            Me.btnNext.TabIndex = 1
            Me.btnNext.Text = "Next >"
            Me.btnNext.UseVisualStyleBackColor = True
            '
            'btnBack
            '
            Me.btnBack.AutoSize = True
            Me.btnBack.Margin = New System.Windows.Forms.Padding(3, 3, 0, 3)
            Me.btnBack.Name = "btnBack"
            Me.btnBack.Size = New System.Drawing.Size(85, 25)
            Me.btnBack.TabIndex = 2
            Me.btnBack.Text = "< Back"
            Me.btnBack.UseVisualStyleBackColor = True
            '
            'btnSaveLog
            '
            Me.btnSaveLog.AutoSize = True
            Me.btnSaveLog.Name = "btnSaveLog"
            Me.btnSaveLog.Size = New System.Drawing.Size(85, 25)
            Me.btnSaveLog.TabIndex = 3
            Me.btnSaveLog.Text = "Save log..."
            Me.btnSaveLog.UseVisualStyleBackColor = True
            Me.btnSaveLog.Visible = False
            '
            'pnlPages
            '
            Me.pnlPages.Controls.Add(Me.pageDone)
            Me.pnlPages.Controls.Add(Me.pageRun)
            Me.pnlPages.Controls.Add(Me.pageReview)
            Me.pnlPages.Controls.Add(Me.pagePolicy)
            Me.pnlPages.Controls.Add(Me.pageHttps)
            Me.pnlPages.Controls.Add(Me.pageNetwork)
            Me.pnlPages.Controls.Add(Me.pageFolders)
            Me.pnlPages.Controls.Add(Me.pageComponents)
            Me.pnlPages.Controls.Add(Me.pageWelcome)
            Me.pnlPages.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlPages.Location = New System.Drawing.Point(0, 60)
            Me.pnlPages.Name = "pnlPages"
            Me.pnlPages.Padding = New System.Windows.Forms.Padding(16, 8, 16, 8)
            Me.pnlPages.Size = New System.Drawing.Size(760, 429)
            Me.pnlPages.TabIndex = 0
            '
            'pageWelcome
            '
            Me.pageWelcome.Controls.Add(Me.lblWelcomeTitle)
            Me.pageWelcome.Controls.Add(Me.lblWelcome)
            Me.pageWelcome.Controls.Add(Me.lblChecks)
            Me.pageWelcome.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageWelcome.Location = New System.Drawing.Point(16, 8)
            Me.pageWelcome.Name = "pageWelcome"
            Me.pageWelcome.Size = New System.Drawing.Size(728, 413)
            Me.pageWelcome.TabIndex = 0
            '
            'pageComponents
            '
            Me.pageComponents.Controls.Add(Me.lblComponentsIntro)
            Me.pageComponents.Controls.Add(Me.lblPackageFolder)
            Me.pageComponents.Controls.Add(Me.txtPackageFolder)
            Me.pageComponents.Controls.Add(Me.btnBrowsePackages)
            Me.pageComponents.Controls.Add(Me.lblPackageStatus)
            Me.pageComponents.Controls.Add(Me.chkWebConsole)
            Me.pageComponents.Controls.Add(Me.grpServices)
            Me.pageComponents.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageComponents.Location = New System.Drawing.Point(16, 8)
            Me.pageComponents.Name = "pageComponents"
            Me.pageComponents.Size = New System.Drawing.Size(728, 413)
            Me.pageComponents.TabIndex = 1
            Me.pageComponents.Visible = False
            '
            'pageFolders
            '
            Me.pageFolders.Controls.Add(Me.lblFoldersIntro)
            Me.pageFolders.Controls.Add(Me.lblRemoteInstall)
            Me.pageFolders.Controls.Add(Me.txtRemoteInstall)
            Me.pageFolders.Controls.Add(Me.btnBrowseRemoteInstall)
            Me.pageFolders.Controls.Add(Me.lblRemoteInstallInfo)
            Me.pageFolders.Controls.Add(Me.lblInstallFolder)
            Me.pageFolders.Controls.Add(Me.txtInstallFolder)
            Me.pageFolders.Controls.Add(Me.btnBrowseInstall)
            Me.pageFolders.Controls.Add(Me.lblDataFolder)
            Me.pageFolders.Controls.Add(Me.txtDataFolder)
            Me.pageFolders.Controls.Add(Me.btnBrowseData)
            Me.pageFolders.Controls.Add(Me.lblDataNote)
            Me.pageFolders.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageFolders.Location = New System.Drawing.Point(16, 8)
            Me.pageFolders.Name = "pageFolders"
            Me.pageFolders.Size = New System.Drawing.Size(728, 413)
            Me.pageFolders.TabIndex = 2
            Me.pageFolders.Visible = False
            '
            'pageNetwork
            '
            Me.pageNetwork.Controls.Add(Me.lblNetworkIntro)
            Me.pageNetwork.Controls.Add(Me.lblAddress)
            Me.pageNetwork.Controls.Add(Me.cboAddress)
            Me.pageNetwork.Controls.Add(Me.chkBindOnly)
            Me.pageNetwork.Controls.Add(Me.lblAddressNote)
            Me.pageNetwork.Controls.Add(Me.rbProxyDhcp)
            Me.pageNetwork.Controls.Add(Me.lblProxyNote)
            Me.pageNetwork.Controls.Add(Me.rbTftpOnly)
            Me.pageNetwork.Controls.Add(Me.lblTftpNote)
            Me.pageNetwork.Controls.Add(Me.chkConfigureDhcp)
            Me.pageNetwork.Controls.Add(Me.pnlBootImage)
            Me.pageNetwork.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageNetwork.Location = New System.Drawing.Point(16, 8)
            Me.pageNetwork.Name = "pageNetwork"
            Me.pageNetwork.Size = New System.Drawing.Size(728, 413)
            Me.pageNetwork.TabIndex = 3
            Me.pageNetwork.Visible = False
            '
            'pageHttps
            '
            Me.pageHttps.Controls.Add(Me.lblHttpsIntro)
            Me.pageHttps.Controls.Add(Me.rbHttpsCreate)
            Me.pageHttps.Controls.Add(Me.lblCreateNote)
            Me.pageHttps.Controls.Add(Me.chkRemoveOldCertificates)
            Me.pageHttps.Controls.Add(Me.rbHttpsExisting)
            Me.pageHttps.Controls.Add(Me.lblSelectedCertificate)
            Me.pageHttps.Controls.Add(Me.btnChooseCertificate)
            Me.pageHttps.Controls.Add(Me.btnViewCertificate)
            Me.pageHttps.Controls.Add(Me.lblCertificateNote)
            Me.pageHttps.Controls.Add(Me.rbHttpsNone)
            Me.pageHttps.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageHttps.Location = New System.Drawing.Point(16, 8)
            Me.pageHttps.Name = "pageHttps"
            Me.pageHttps.Size = New System.Drawing.Size(728, 413)
            Me.pageHttps.TabIndex = 4
            Me.pageHttps.Visible = False
            '
            'pagePolicy
            '
            Me.pagePolicy.Controls.Add(Me.lblPolicyIntro)
            Me.pagePolicy.Controls.Add(Me.rbRespondNone)
            Me.pagePolicy.Controls.Add(Me.rbRespondKnown)
            Me.pagePolicy.Controls.Add(Me.rbRespondAll)
            Me.pagePolicy.Controls.Add(Me.chkRequireApproval)
            Me.pagePolicy.Controls.Add(Me.lblPendingMessage)
            Me.pagePolicy.Controls.Add(Me.txtPendingMessage)
            Me.pagePolicy.Controls.Add(Me.lblPolicyNote)
            Me.pagePolicy.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pagePolicy.Location = New System.Drawing.Point(16, 8)
            Me.pagePolicy.Name = "pagePolicy"
            Me.pagePolicy.Size = New System.Drawing.Size(728, 413)
            Me.pagePolicy.TabIndex = 5
            Me.pagePolicy.Visible = False
            '
            'pageReview
            '
            Me.pageReview.Controls.Add(Me.lblReview)
            Me.pageReview.Controls.Add(Me.txtSummary)
            Me.pageReview.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageReview.Location = New System.Drawing.Point(16, 8)
            Me.pageReview.Name = "pageReview"
            Me.pageReview.Size = New System.Drawing.Size(728, 413)
            Me.pageReview.TabIndex = 6
            Me.pageReview.Visible = False
            '
            'pageRun
            '
            Me.pageRun.Controls.Add(Me.lblStage)
            Me.pageRun.Controls.Add(Me.barProgress)
            Me.pageRun.Controls.Add(Me.lblStageDetail)
            Me.pageRun.Controls.Add(Me.pnlBlurb)
            Me.pageRun.Controls.Add(Me.txtLog)
            Me.pageRun.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageRun.Location = New System.Drawing.Point(16, 8)
            Me.pageRun.Name = "pageRun"
            Me.pageRun.Size = New System.Drawing.Size(728, 413)
            Me.pageRun.TabIndex = 7
            Me.pageRun.Visible = False
            '
            'pageDone
            '
            Me.pageDone.Controls.Add(Me.lblDoneTitle)
            Me.pageDone.Controls.Add(Me.lblDone)
            Me.pageDone.Controls.Add(Me.chkOpenManager)
            Me.pageDone.Controls.Add(Me.chkMigrateWds)
            Me.pageDone.Controls.Add(Me.lblMigrateNote)
            Me.pageDone.Controls.Add(Me.txtDoneLog)
            Me.pageDone.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageDone.Location = New System.Drawing.Point(16, 8)
            Me.pageDone.Name = "pageDone"
            Me.pageDone.Size = New System.Drawing.Size(728, 413)
            Me.pageDone.TabIndex = 8
            Me.pageDone.Visible = False
            '
            'lblWelcomeTitle
            '
            Me.lblWelcomeTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblWelcomeTitle.Location = New System.Drawing.Point(0, 4)
            Me.lblWelcomeTitle.Name = "lblWelcomeTitle"
            Me.lblWelcomeTitle.Size = New System.Drawing.Size(564, 30)
            Me.lblWelcomeTitle.TabIndex = 0
            Me.lblWelcomeTitle.Text = "Welcome to the Server Preparation Wizard"
            '
            'lblWelcome
            '
            Me.lblWelcome.Location = New System.Drawing.Point(0, 44)
            Me.lblWelcome.Name = "lblWelcome"
            Me.lblWelcome.Size = New System.Drawing.Size(564, 138)
            Me.lblWelcome.TabIndex = 1
            Me.lblWelcome.Text = "This wizard turns this computer into a System Deployment Services (SDS) server. It installs the SDS server and the SharpPXE boot server as Windows services, creates the deployment folder (SDSREMINST) where you choose, and sets which computers the server answers." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Before you start, have the SDS server package at hand (DISMTools ships it) and, ideally, a separate NTFS volume for images. The checks below were run on this computer:"
            '
            'lblChecks
            '
            Me.lblChecks.Location = New System.Drawing.Point(0, 190)
            Me.lblChecks.Name = "lblChecks"
            Me.lblChecks.Size = New System.Drawing.Size(564, 310)
            Me.lblChecks.TabIndex = 2
            '
            'lblComponentsIntro
            '
            Me.lblComponentsIntro.Location = New System.Drawing.Point(0, 0)
            Me.lblComponentsIntro.Name = "lblComponentsIntro"
            Me.lblComponentsIntro.Size = New System.Drawing.Size(728, 40)
            Me.lblComponentsIntro.TabIndex = 0
            Me.lblComponentsIntro.Text = "Choose where the SDS packages are and which parts to install. The SDS server and SharpPXE are required; the web console is an optional browser front end."
            '
            'lblPackageFolder
            '
            Me.lblPackageFolder.AutoSize = True
            Me.lblPackageFolder.Location = New System.Drawing.Point(0, 48)
            Me.lblPackageFolder.Name = "lblPackageFolder"
            Me.lblPackageFolder.Size = New System.Drawing.Size(300, 15)
            Me.lblPackageFolder.TabIndex = 1
            Me.lblPackageFolder.Text = "Folder with the SDS packages:"
            '
            'txtPackageFolder
            '
            Me.txtPackageFolder.Location = New System.Drawing.Point(0, 68)
            Me.txtPackageFolder.Name = "txtPackageFolder"
            Me.txtPackageFolder.Size = New System.Drawing.Size(620, 23)
            Me.txtPackageFolder.TabIndex = 2
            '
            'btnBrowsePackages
            '
            Me.btnBrowsePackages.Location = New System.Drawing.Point(628, 67)
            Me.btnBrowsePackages.Name = "btnBrowsePackages"
            Me.btnBrowsePackages.Size = New System.Drawing.Size(90, 25)
            Me.btnBrowsePackages.TabIndex = 3
            Me.btnBrowsePackages.Text = "Browse..."
            Me.btnBrowsePackages.UseVisualStyleBackColor = True
            '
            'lblPackageStatus
            '
            Me.lblPackageStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblPackageStatus.Location = New System.Drawing.Point(0, 98)
            Me.lblPackageStatus.Name = "lblPackageStatus"
            Me.lblPackageStatus.Size = New System.Drawing.Size(728, 36)
            Me.lblPackageStatus.TabIndex = 4
            '
            'chkWebConsole
            '
            Me.chkWebConsole.AutoSize = True
            Me.chkWebConsole.Location = New System.Drawing.Point(0, 146)
            Me.chkWebConsole.Name = "chkWebConsole"
            Me.chkWebConsole.Size = New System.Drawing.Size(600, 19)
            Me.chkWebConsole.TabIndex = 5
            Me.chkWebConsole.Text = "Install the web console (SdsWeb; runs as a console application, it has no service mode)"
            Me.chkWebConsole.UseVisualStyleBackColor = True
            '
            'grpServices
            '
            Me.grpServices.Controls.Add(Me.chkSdsService)
            Me.grpServices.Controls.Add(Me.chkPxeService)
            Me.grpServices.Controls.Add(Me.lblServicesNote)
            Me.grpServices.Location = New System.Drawing.Point(0, 190)
            Me.grpServices.Name = "grpServices"
            Me.grpServices.Size = New System.Drawing.Size(728, 120)
            Me.grpServices.TabIndex = 6
            Me.grpServices.Text = "Services"
            '
            'chkSdsService
            '
            Me.chkSdsService.AutoSize = True
            Me.chkSdsService.Checked = True
            Me.chkSdsService.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkSdsService.Location = New System.Drawing.Point(14, 26)
            Me.chkSdsService.Name = "chkSdsService"
            Me.chkSdsService.Size = New System.Drawing.Size(690, 19)
            Me.chkSdsService.TabIndex = 0
            Me.chkSdsService.Text = "Run the SDS server as the Windows service ""SDS"" (starts with Windows)"
            Me.chkSdsService.UseVisualStyleBackColor = True
            '
            'chkPxeService
            '
            Me.chkPxeService.AutoSize = True
            Me.chkPxeService.Checked = True
            Me.chkPxeService.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkPxeService.Location = New System.Drawing.Point(14, 52)
            Me.chkPxeService.Name = "chkPxeService"
            Me.chkPxeService.Size = New System.Drawing.Size(690, 19)
            Me.chkPxeService.TabIndex = 1
            Me.chkPxeService.Text = "Run SharpPXE as the Windows service ""SharpPXE"" (starts with Windows)"
            Me.chkPxeService.UseVisualStyleBackColor = True
            '
            'lblServicesNote
            '
            Me.lblServicesNote.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblServicesNote.Location = New System.Drawing.Point(14, 80)
            Me.lblServicesNote.Name = "lblServicesNote"
            Me.lblServicesNote.Size = New System.Drawing.Size(690, 32)
            Me.lblServicesNote.TabIndex = 2
            Me.lblServicesNote.Text = "A part that does not run as a service is started in a minimized console window now, and must be started again after each restart."
            '
            'lblFoldersIntro
            '
            Me.lblFoldersIntro.Location = New System.Drawing.Point(0, 0)
            Me.lblFoldersIntro.Name = "lblFoldersIntro"
            Me.lblFoldersIntro.Size = New System.Drawing.Size(728, 40)
            Me.lblFoldersIntro.TabIndex = 0
            Me.lblFoldersIntro.Text = "SDSREMINST holds the boot files (PXECORE), install images (IMAGES) and drivers (DRIVERS). IMAGES and DRIVERS are shared on the network, so it should be on a large NTFS volume, apart from Windows if you can."
            '
            'lblRemoteInstall
            '
            Me.lblRemoteInstall.AutoSize = True
            Me.lblRemoteInstall.Location = New System.Drawing.Point(0, 48)
            Me.lblRemoteInstall.Name = "lblRemoteInstall"
            Me.lblRemoteInstall.Size = New System.Drawing.Size(300, 15)
            Me.lblRemoteInstall.TabIndex = 1
            Me.lblRemoteInstall.Text = "Deployment folder (SDSREMINST):"
            '
            'txtRemoteInstall
            '
            Me.txtRemoteInstall.Location = New System.Drawing.Point(0, 68)
            Me.txtRemoteInstall.Name = "txtRemoteInstall"
            Me.txtRemoteInstall.Size = New System.Drawing.Size(620, 23)
            Me.txtRemoteInstall.TabIndex = 2
            '
            'btnBrowseRemoteInstall
            '
            Me.btnBrowseRemoteInstall.Location = New System.Drawing.Point(628, 67)
            Me.btnBrowseRemoteInstall.Name = "btnBrowseRemoteInstall"
            Me.btnBrowseRemoteInstall.Size = New System.Drawing.Size(90, 25)
            Me.btnBrowseRemoteInstall.TabIndex = 3
            Me.btnBrowseRemoteInstall.Text = "Browse..."
            Me.btnBrowseRemoteInstall.UseVisualStyleBackColor = True
            '
            'lblRemoteInstallInfo
            '
            Me.lblRemoteInstallInfo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblRemoteInstallInfo.Location = New System.Drawing.Point(0, 98)
            Me.lblRemoteInstallInfo.Name = "lblRemoteInstallInfo"
            Me.lblRemoteInstallInfo.Size = New System.Drawing.Size(728, 62)
            Me.lblRemoteInstallInfo.TabIndex = 4
            '
            'lblInstallFolder
            '
            Me.lblInstallFolder.AutoSize = True
            Me.lblInstallFolder.Location = New System.Drawing.Point(0, 170)
            Me.lblInstallFolder.Name = "lblInstallFolder"
            Me.lblInstallFolder.Size = New System.Drawing.Size(300, 15)
            Me.lblInstallFolder.TabIndex = 5
            Me.lblInstallFolder.Text = "Program folder (the server goes to SERVER, the console to WEBCLIENT):"
            '
            'txtInstallFolder
            '
            Me.txtInstallFolder.Location = New System.Drawing.Point(0, 190)
            Me.txtInstallFolder.Name = "txtInstallFolder"
            Me.txtInstallFolder.Size = New System.Drawing.Size(620, 23)
            Me.txtInstallFolder.TabIndex = 6
            '
            'btnBrowseInstall
            '
            Me.btnBrowseInstall.Location = New System.Drawing.Point(628, 189)
            Me.btnBrowseInstall.Name = "btnBrowseInstall"
            Me.btnBrowseInstall.Size = New System.Drawing.Size(90, 25)
            Me.btnBrowseInstall.TabIndex = 7
            Me.btnBrowseInstall.Text = "Browse..."
            Me.btnBrowseInstall.UseVisualStyleBackColor = True
            '
            'lblDataFolder
            '
            Me.lblDataFolder.AutoSize = True
            Me.lblDataFolder.Location = New System.Drawing.Point(0, 226)
            Me.lblDataFolder.Name = "lblDataFolder"
            Me.lblDataFolder.Size = New System.Drawing.Size(300, 15)
            Me.lblDataFolder.TabIndex = 8
            Me.lblDataFolder.Text = "Data folder (database, logs and staging files):"
            '
            'txtDataFolder
            '
            Me.txtDataFolder.Location = New System.Drawing.Point(0, 246)
            Me.txtDataFolder.Name = "txtDataFolder"
            Me.txtDataFolder.Size = New System.Drawing.Size(620, 23)
            Me.txtDataFolder.TabIndex = 9
            '
            'btnBrowseData
            '
            Me.btnBrowseData.Location = New System.Drawing.Point(628, 245)
            Me.btnBrowseData.Name = "btnBrowseData"
            Me.btnBrowseData.Size = New System.Drawing.Size(90, 25)
            Me.btnBrowseData.TabIndex = 10
            Me.btnBrowseData.Text = "Browse..."
            Me.btnBrowseData.UseVisualStyleBackColor = True
            '
            'lblDataNote
            '
            Me.lblDataNote.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblDataNote.Location = New System.Drawing.Point(0, 276)
            Me.lblDataNote.Name = "lblDataNote"
            Me.lblDataNote.Size = New System.Drawing.Size(728, 32)
            Me.lblDataNote.TabIndex = 11
            Me.lblDataNote.Text = "The data folder stays off the network shares on purpose. Uploads are staged here before they are added, so leave room for an image or two."
            '
            'lblNetworkIntro
            '
            Me.lblNetworkIntro.Location = New System.Drawing.Point(0, 0)
            Me.lblNetworkIntro.Name = "lblNetworkIntro"
            Me.lblNetworkIntro.Size = New System.Drawing.Size(728, 40)
            Me.lblNetworkIntro.TabIndex = 0
            Me.lblNetworkIntro.Text = "SharpPXE gives booting computers iPXE, which then downloads WinPE from this server over HTTP. Choose the network the clients boot from and how SharpPXE fits next to your DHCP server."
            '
            'lblAddress
            '
            Me.lblAddress.AutoSize = True
            Me.lblAddress.Location = New System.Drawing.Point(0, 48)
            Me.lblAddress.Name = "lblAddress"
            Me.lblAddress.Size = New System.Drawing.Size(300, 15)
            Me.lblAddress.TabIndex = 1
            Me.lblAddress.Text = "Address clients reach this server on:"
            '
            'cboAddress
            '
            Me.cboAddress.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboAddress.Location = New System.Drawing.Point(0, 68)
            Me.cboAddress.Name = "cboAddress"
            Me.cboAddress.Size = New System.Drawing.Size(440, 23)
            Me.cboAddress.TabIndex = 2
            '
            'chkBindOnly
            '
            Me.chkBindOnly.AutoSize = True
            Me.chkBindOnly.Location = New System.Drawing.Point(456, 70)
            Me.chkBindOnly.Name = "chkBindOnly"
            Me.chkBindOnly.Size = New System.Drawing.Size(270, 19)
            Me.chkBindOnly.TabIndex = 3
            Me.chkBindOnly.Text = "Serve PXE on this adapter only"
            Me.chkBindOnly.UseVisualStyleBackColor = True
            '
            'lblAddressNote
            '
            Me.lblAddressNote.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblAddressNote.Location = New System.Drawing.Point(0, 96)
            Me.lblAddressNote.Name = "lblAddressNote"
            Me.lblAddressNote.Size = New System.Drawing.Size(728, 20)
            Me.lblAddressNote.TabIndex = 4
            '
            'rbProxyDhcp
            '
            Me.rbProxyDhcp.AutoSize = True
            Me.rbProxyDhcp.Checked = True
            Me.rbProxyDhcp.Location = New System.Drawing.Point(0, 126)
            Me.rbProxyDhcp.Name = "rbProxyDhcp"
            Me.rbProxyDhcp.Size = New System.Drawing.Size(700, 19)
            Me.rbProxyDhcp.TabIndex = 5
            Me.rbProxyDhcp.Text = "Add boot information to the answers of the existing DHCP server (proxyDHCP)"
            Me.rbProxyDhcp.UseVisualStyleBackColor = True
            '
            'lblProxyNote
            '
            Me.lblProxyNote.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblProxyNote.Location = New System.Drawing.Point(18, 147)
            Me.lblProxyNote.Name = "lblProxyNote"
            Me.lblProxyNote.Size = New System.Drawing.Size(700, 33)
            Me.lblProxyNote.TabIndex = 6
            Me.lblProxyNote.Text = "For networks whose DHCP server is a router, another machine or a non-Microsoft service. Nothing on the DHCP server changes; SharpPXE hands out no addresses."
            '
            'rbTftpOnly
            '
            Me.rbTftpOnly.AutoSize = True
            Me.rbTftpOnly.Location = New System.Drawing.Point(0, 182)
            Me.rbTftpOnly.Name = "rbTftpOnly"
            Me.rbTftpOnly.Size = New System.Drawing.Size(700, 19)
            Me.rbTftpOnly.TabIndex = 7
            Me.rbTftpOnly.Text = "Do not answer DHCP; serve boot files over TFTP and HTTP only"
            Me.rbTftpOnly.UseVisualStyleBackColor = True
            '
            'lblTftpNote
            '
            Me.lblTftpNote.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblTftpNote.Location = New System.Drawing.Point(18, 203)
            Me.lblTftpNote.Name = "lblTftpNote"
            Me.lblTftpNote.Size = New System.Drawing.Size(700, 33)
            Me.lblTftpNote.TabIndex = 8
            Me.lblTftpNote.Text = "For a DHCP Server role, which owns UDP port 67. It has to send option 66 (this address), option 67 (the boot file of each kind of computer), and to iPXE the address of boot.ipxe as option 67."
            '
            'chkConfigureDhcp
            '
            Me.chkConfigureDhcp.AutoSize = True
            Me.chkConfigureDhcp.Checked = True
            Me.chkConfigureDhcp.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkConfigureDhcp.Location = New System.Drawing.Point(18, 236)
            Me.chkConfigureDhcp.Name = "chkConfigureDhcp"
            Me.chkConfigureDhcp.Size = New System.Drawing.Size(700, 19)
            Me.chkConfigureDhcp.TabIndex = 9
            Me.chkConfigureDhcp.Text = "Set up the DHCP server of this computer for network boot"
            Me.chkConfigureDhcp.UseVisualStyleBackColor = True
            '
            'pnlBootImage
            '
            Me.pnlBootImage.Controls.Add(Me.rbBootExisting)
            Me.pnlBootImage.Controls.Add(Me.txtBootImage)
            Me.pnlBootImage.Controls.Add(Me.btnBrowseBootImage)
            Me.pnlBootImage.Controls.Add(Me.rbBootCreate)
            Me.pnlBootImage.Controls.Add(Me.lblBootCreateNote)
            Me.pnlBootImage.Controls.Add(Me.chkBootDrivers)
            Me.pnlBootImage.Location = New System.Drawing.Point(0, 262)
            Me.pnlBootImage.Name = "pnlBootImage"
            Me.pnlBootImage.Size = New System.Drawing.Size(728, 148)
            Me.pnlBootImage.TabIndex = 10
            '
            'rbBootExisting
            '
            Me.rbBootExisting.AutoSize = True
            Me.rbBootExisting.Checked = True
            Me.rbBootExisting.Location = New System.Drawing.Point(0, 2)
            Me.rbBootExisting.Name = "rbBootExisting"
            Me.rbBootExisting.Size = New System.Drawing.Size(400, 19)
            Me.rbBootExisting.TabIndex = 0
            Me.rbBootExisting.TabStop = True
            Me.rbBootExisting.Text = "Use this boot image (leave it empty to keep the current one):"
            Me.rbBootExisting.UseVisualStyleBackColor = True
            '
            'txtBootImage
            '
            Me.txtBootImage.Location = New System.Drawing.Point(18, 25)
            Me.txtBootImage.Name = "txtBootImage"
            Me.txtBootImage.Size = New System.Drawing.Size(602, 23)
            Me.txtBootImage.TabIndex = 1
            '
            'btnBrowseBootImage
            '
            Me.btnBrowseBootImage.Location = New System.Drawing.Point(628, 24)
            Me.btnBrowseBootImage.Name = "btnBrowseBootImage"
            Me.btnBrowseBootImage.Size = New System.Drawing.Size(90, 25)
            Me.btnBrowseBootImage.TabIndex = 2
            Me.btnBrowseBootImage.Text = "Browse..."
            Me.btnBrowseBootImage.UseVisualStyleBackColor = True
            '
            'rbBootCreate
            '
            Me.rbBootCreate.AutoSize = True
            Me.rbBootCreate.Location = New System.Drawing.Point(0, 57)
            Me.rbBootCreate.Name = "rbBootCreate"
            Me.rbBootCreate.Size = New System.Drawing.Size(400, 19)
            Me.rbBootCreate.TabIndex = 3
            Me.rbBootCreate.Text = "Create a DTPE boot image with the Windows ADK of this computer"
            Me.rbBootCreate.UseVisualStyleBackColor = True
            '
            'lblBootCreateNote
            '
            Me.lblBootCreateNote.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblBootCreateNote.Location = New System.Drawing.Point(18, 78)
            Me.lblBootCreateNote.Name = "lblBootCreateNote"
            Me.lblBootCreateNote.Size = New System.Drawing.Size(700, 33)
            Me.lblBootCreateNote.TabIndex = 4
            '
            'chkBootDrivers
            '
            Me.chkBootDrivers.AutoSize = True
            Me.chkBootDrivers.Enabled = False
            Me.chkBootDrivers.Location = New System.Drawing.Point(18, 114)
            Me.chkBootDrivers.Name = "chkBootDrivers"
            Me.chkBootDrivers.Size = New System.Drawing.Size(400, 19)
            Me.chkBootDrivers.TabIndex = 5
            Me.chkBootDrivers.Text = "Include the storage and network drivers of this computer"
            Me.chkBootDrivers.UseVisualStyleBackColor = True
            '
            'lblHttpsIntro
            '
            Me.lblHttpsIntro.Location = New System.Drawing.Point(0, 0)
            Me.lblHttpsIntro.Name = "lblHttpsIntro"
            Me.lblHttpsIntro.Size = New System.Drawing.Size(728, 40)
            Me.lblHttpsIntro.TabIndex = 0
            Me.lblHttpsIntro.Text = "Password sign-in from other computers needs HTTPS. The SDS server (port 8352) and the web console share one certificate, which they find by the thumbprint the wizard stores in their settings."
            '
            'rbHttpsCreate
            '
            Me.rbHttpsCreate.AutoSize = True
            Me.rbHttpsCreate.Checked = True
            Me.rbHttpsCreate.Location = New System.Drawing.Point(0, 48)
            Me.rbHttpsCreate.Name = "rbHttpsCreate"
            Me.rbHttpsCreate.Size = New System.Drawing.Size(700, 19)
            Me.rbHttpsCreate.TabIndex = 1
            Me.rbHttpsCreate.Text = "Create a self-signed certificate for this server"
            Me.rbHttpsCreate.UseVisualStyleBackColor = True
            '
            'lblCreateNote
            '
            Me.lblCreateNote.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblCreateNote.Location = New System.Drawing.Point(18, 69)
            Me.lblCreateNote.Name = "lblCreateNote"
            Me.lblCreateNote.Size = New System.Drawing.Size(710, 49)
            Me.lblCreateNote.TabIndex = 2
            '
            'chkRemoveOldCertificates
            '
            Me.chkRemoveOldCertificates.AutoSize = True
            Me.chkRemoveOldCertificates.Checked = True
            Me.chkRemoveOldCertificates.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkRemoveOldCertificates.Location = New System.Drawing.Point(18, 118)
            Me.chkRemoveOldCertificates.Name = "chkRemoveOldCertificates"
            Me.chkRemoveOldCertificates.Size = New System.Drawing.Size(700, 19)
            Me.chkRemoveOldCertificates.TabIndex = 3
            Me.chkRemoveOldCertificates.Text = "Remove self-signed SDS certificates made before, with their private keys"
            Me.chkRemoveOldCertificates.UseVisualStyleBackColor = True
            '
            'rbHttpsExisting
            '
            Me.rbHttpsExisting.AutoSize = True
            Me.rbHttpsExisting.Location = New System.Drawing.Point(0, 146)
            Me.rbHttpsExisting.Name = "rbHttpsExisting"
            Me.rbHttpsExisting.Size = New System.Drawing.Size(700, 19)
            Me.rbHttpsExisting.TabIndex = 4
            Me.rbHttpsExisting.Text = "Use a certificate of the computer store, for example one issued by your certification authority"
            Me.rbHttpsExisting.UseVisualStyleBackColor = True
            '
            'lblSelectedCertificate
            '
            Me.lblSelectedCertificate.Location = New System.Drawing.Point(18, 170)
            Me.lblSelectedCertificate.Name = "lblSelectedCertificate"
            Me.lblSelectedCertificate.Size = New System.Drawing.Size(604, 62)
            Me.lblSelectedCertificate.TabIndex = 5
            Me.lblSelectedCertificate.Text = "No certificate chosen."
            '
            'btnChooseCertificate
            '
            Me.btnChooseCertificate.Location = New System.Drawing.Point(630, 168)
            Me.btnChooseCertificate.Name = "btnChooseCertificate"
            Me.btnChooseCertificate.Size = New System.Drawing.Size(90, 25)
            Me.btnChooseCertificate.TabIndex = 6
            Me.btnChooseCertificate.Text = "Choose..."
            Me.btnChooseCertificate.UseVisualStyleBackColor = True
            '
            'btnViewCertificate
            '
            Me.btnViewCertificate.Location = New System.Drawing.Point(630, 198)
            Me.btnViewCertificate.Name = "btnViewCertificate"
            Me.btnViewCertificate.Size = New System.Drawing.Size(90, 25)
            Me.btnViewCertificate.TabIndex = 7
            Me.btnViewCertificate.Text = "View..."
            Me.btnViewCertificate.UseVisualStyleBackColor = True
            '
            'lblCertificateNote
            '
            Me.lblCertificateNote.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblCertificateNote.Location = New System.Drawing.Point(18, 238)
            Me.lblCertificateNote.Name = "lblCertificateNote"
            Me.lblCertificateNote.Size = New System.Drawing.Size(710, 32)
            Me.lblCertificateNote.TabIndex = 8
            '
            'rbHttpsNone
            '
            Me.rbHttpsNone.AutoSize = True
            Me.rbHttpsNone.Location = New System.Drawing.Point(0, 280)
            Me.rbHttpsNone.Name = "rbHttpsNone"
            Me.rbHttpsNone.Size = New System.Drawing.Size(700, 19)
            Me.rbHttpsNone.TabIndex = 9
            Me.rbHttpsNone.Text = "HTTP only (password sign-in then works only on this computer; Windows sign-in works everywhere)"
            Me.rbHttpsNone.UseVisualStyleBackColor = True
            '
            'lblPolicyIntro
            '
            Me.lblPolicyIntro.Location = New System.Drawing.Point(0, 0)
            Me.lblPolicyIntro.Name = "lblPolicyIntro"
            Me.lblPolicyIntro.Size = New System.Drawing.Size(728, 40)
            Me.lblPolicyIntro.TabIndex = 0
            Me.lblPolicyIntro.Text = "Choose which computers this server answers when they PXE boot. Known computers are the ones in SDS Manager under Computers. You can change this at any time in Settings."
            '
            'rbRespondNone
            '
            Me.rbRespondNone.AutoSize = True
            Me.rbRespondNone.Location = New System.Drawing.Point(0, 52)
            Me.rbRespondNone.Name = "rbRespondNone"
            Me.rbRespondNone.Size = New System.Drawing.Size(700, 19)
            Me.rbRespondNone.TabIndex = 1
            Me.rbRespondNone.Text = "Answer no computer (set the server up first, open it later)"
            Me.rbRespondNone.UseVisualStyleBackColor = True
            '
            'rbRespondKnown
            '
            Me.rbRespondKnown.AutoSize = True
            Me.rbRespondKnown.Checked = True
            Me.rbRespondKnown.Location = New System.Drawing.Point(0, 80)
            Me.rbRespondKnown.Name = "rbRespondKnown"
            Me.rbRespondKnown.Size = New System.Drawing.Size(700, 19)
            Me.rbRespondKnown.TabIndex = 2
            Me.rbRespondKnown.Text = "Answer known computers only"
            Me.rbRespondKnown.UseVisualStyleBackColor = True
            '
            'rbRespondAll
            '
            Me.rbRespondAll.AutoSize = True
            Me.rbRespondAll.Location = New System.Drawing.Point(0, 108)
            Me.rbRespondAll.Name = "rbRespondAll"
            Me.rbRespondAll.Size = New System.Drawing.Size(700, 19)
            Me.rbRespondAll.TabIndex = 3
            Me.rbRespondAll.Text = "Answer every computer, known or not"
            Me.rbRespondAll.UseVisualStyleBackColor = True
            '
            'chkRequireApproval
            '
            Me.chkRequireApproval.AutoSize = True
            Me.chkRequireApproval.Checked = True
            Me.chkRequireApproval.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkRequireApproval.Location = New System.Drawing.Point(20, 134)
            Me.chkRequireApproval.Name = "chkRequireApproval"
            Me.chkRequireApproval.Size = New System.Drawing.Size(680, 19)
            Me.chkRequireApproval.TabIndex = 4
            Me.chkRequireApproval.Text = "Unknown computers wait for approval under Pending devices"
            Me.chkRequireApproval.UseVisualStyleBackColor = True
            '
            'lblPendingMessage
            '
            Me.lblPendingMessage.AutoSize = True
            Me.lblPendingMessage.Location = New System.Drawing.Point(20, 164)
            Me.lblPendingMessage.Name = "lblPendingMessage"
            Me.lblPendingMessage.Size = New System.Drawing.Size(400, 15)
            Me.lblPendingMessage.TabIndex = 5
            Me.lblPendingMessage.Text = "Message shown on a computer while it waits (empty keeps the server default):"
            '
            'txtPendingMessage
            '
            Me.txtPendingMessage.Location = New System.Drawing.Point(20, 184)
            Me.txtPendingMessage.Name = "txtPendingMessage"
            Me.txtPendingMessage.Size = New System.Drawing.Size(680, 23)
            Me.txtPendingMessage.TabIndex = 6
            '
            'lblPolicyNote
            '
            Me.lblPolicyNote.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblPolicyNote.Location = New System.Drawing.Point(0, 226)
            Me.lblPolicyNote.Name = "lblPolicyNote"
            Me.lblPolicyNote.Size = New System.Drawing.Size(728, 48)
            Me.lblPolicyNote.TabIndex = 7
            '
            'lblReview
            '
            Me.lblReview.Location = New System.Drawing.Point(0, 0)
            Me.lblReview.Name = "lblReview"
            Me.lblReview.Size = New System.Drawing.Size(728, 40)
            Me.lblReview.TabIndex = 0
            Me.lblReview.Text = "The wizard is ready. Check the choices below, then click Set up. Existing images, drivers and the SDS database are never removed; a server set up before is updated."
            '
            'txtSummary
            '
            Me.txtSummary.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtSummary.Font = New System.Drawing.Font("Consolas", 9.0!)
            Me.txtSummary.Location = New System.Drawing.Point(0, 44)
            Me.txtSummary.Multiline = True
            Me.txtSummary.Name = "txtSummary"
            Me.txtSummary.ReadOnly = True
            Me.txtSummary.ScrollBars = System.Windows.Forms.ScrollBars.Both
            Me.txtSummary.Size = New System.Drawing.Size(728, 369)
            Me.txtSummary.TabIndex = 1
            Me.txtSummary.WordWrap = False
            '
            'lblStage
            '
            Me.lblStage.Location = New System.Drawing.Point(0, 0)
            Me.lblStage.Name = "lblStage"
            Me.lblStage.Size = New System.Drawing.Size(728, 20)
            Me.lblStage.TabIndex = 0
            '
            'barProgress
            '
            Me.barProgress.Location = New System.Drawing.Point(0, 24)
            Me.barProgress.Name = "barProgress"
            Me.barProgress.Size = New System.Drawing.Size(728, 18)
            Me.barProgress.TabIndex = 1
            '
            'lblStageDetail
            '
            Me.lblStageDetail.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblStageDetail.Location = New System.Drawing.Point(0, 46)
            Me.lblStageDetail.Name = "lblStageDetail"
            Me.lblStageDetail.Size = New System.Drawing.Size(728, 18)
            Me.lblStageDetail.TabIndex = 2
            '
            'pnlBlurb
            '
            Me.pnlBlurb.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.pnlBlurb.Controls.Add(Me.lblBlurb)
            Me.pnlBlurb.Controls.Add(Me.lblBlurbTitle)
            Me.pnlBlurb.Location = New System.Drawing.Point(0, 70)
            Me.pnlBlurb.Name = "pnlBlurb"
            Me.pnlBlurb.Padding = New System.Windows.Forms.Padding(12, 8, 12, 8)
            Me.pnlBlurb.Size = New System.Drawing.Size(728, 80)
            Me.pnlBlurb.TabIndex = 3
            Me.pnlBlurb.Visible = False
            '
            'lblBlurb
            '
            Me.lblBlurb.Dock = System.Windows.Forms.DockStyle.Fill
            Me.lblBlurb.Location = New System.Drawing.Point(12, 30)
            Me.lblBlurb.Name = "lblBlurb"
            Me.lblBlurb.Size = New System.Drawing.Size(704, 42)
            Me.lblBlurb.TabIndex = 1
            Me.lblBlurb.UseMnemonic = False
            '
            'lblBlurbTitle
            '
            Me.lblBlurbTitle.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblBlurbTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!)
            Me.lblBlurbTitle.Location = New System.Drawing.Point(12, 8)
            Me.lblBlurbTitle.Name = "lblBlurbTitle"
            Me.lblBlurbTitle.Size = New System.Drawing.Size(704, 22)
            Me.lblBlurbTitle.TabIndex = 0
            Me.lblBlurbTitle.UseMnemonic = False
            '
            'BlurbTimer
            '
            Me.BlurbTimer.Interval = 15000
            '
            'txtLog
            '
            Me.txtLog.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtLog.Font = New System.Drawing.Font("Consolas", 9.0!)
            Me.txtLog.Location = New System.Drawing.Point(0, 158)
            Me.txtLog.Multiline = True
            Me.txtLog.Name = "txtLog"
            Me.txtLog.ReadOnly = True
            Me.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Both
            Me.txtLog.Size = New System.Drawing.Size(728, 255)
            Me.txtLog.TabIndex = 4
            Me.txtLog.WordWrap = False
            '
            'lblDoneTitle
            '
            Me.lblDoneTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblDoneTitle.Location = New System.Drawing.Point(0, 4)
            Me.lblDoneTitle.Name = "lblDoneTitle"
            Me.lblDoneTitle.Size = New System.Drawing.Size(564, 30)
            Me.lblDoneTitle.TabIndex = 0
            Me.lblDoneTitle.Text = "Completing the Server Preparation Wizard"
            '
            'lblDone
            '
            Me.lblDone.Location = New System.Drawing.Point(0, 44)
            Me.lblDone.Name = "lblDone"
            Me.lblDone.Size = New System.Drawing.Size(564, 104)
            Me.lblDone.TabIndex = 1
            '
            'chkOpenManager
            '
            Me.chkOpenManager.AutoSize = True
            Me.chkOpenManager.Checked = True
            Me.chkOpenManager.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkOpenManager.Location = New System.Drawing.Point(0, 154)
            Me.chkOpenManager.Name = "chkOpenManager"
            Me.chkOpenManager.Size = New System.Drawing.Size(400, 19)
            Me.chkOpenManager.TabIndex = 2
            Me.chkOpenManager.Text = "Open SDS Manager now"
            Me.chkOpenManager.UseVisualStyleBackColor = True
            '
            'chkMigrateWds
            '
            Me.chkMigrateWds.AutoSize = True
            Me.chkMigrateWds.Location = New System.Drawing.Point(0, 180)
            Me.chkMigrateWds.Name = "chkMigrateWds"
            Me.chkMigrateWds.Size = New System.Drawing.Size(564, 19)
            Me.chkMigrateWds.TabIndex = 3
            Me.chkMigrateWds.Text = "Migrate images, drivers and settings from the WDS server on this computer"
            Me.chkMigrateWds.UseVisualStyleBackColor = True
            '
            'lblMigrateNote
            '
            Me.lblMigrateNote.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblMigrateNote.Location = New System.Drawing.Point(18, 201)
            Me.lblMigrateNote.Name = "lblMigrateNote"
            Me.lblMigrateNote.Size = New System.Drawing.Size(546, 34)
            Me.lblMigrateNote.TabIndex = 4
            Me.lblMigrateNote.Text = "SDS Manager signs in to this server and starts the migration wizard. It can stop WDS at the end, so SharpPXE gets the network boot ports."
            '
            'txtDoneLog
            '
            Me.txtDoneLog.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtDoneLog.Font = New System.Drawing.Font("Consolas", 9.0!)
            Me.txtDoneLog.Location = New System.Drawing.Point(0, 240)
            Me.txtDoneLog.Multiline = True
            Me.txtDoneLog.Name = "txtDoneLog"
            Me.txtDoneLog.ReadOnly = True
            Me.txtDoneLog.ScrollBars = System.Windows.Forms.ScrollBars.Both
            Me.txtDoneLog.Size = New System.Drawing.Size(728, 173)
            Me.txtDoneLog.TabIndex = 5
            Me.txtDoneLog.WordWrap = False
            '
            'ServerPrepWizard
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.ClientSize = New System.Drawing.Size(760, 572)
            Me.Controls.Add(Me.pnlPages)
            Me.Controls.Add(Me.sepHeader)
            Me.Controls.Add(Me.hdrPage)
            Me.Controls.Add(Me.wmkSide)
            Me.Controls.Add(Me.sepButtons)
            Me.Controls.Add(Me.pnlButtons)
            Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.Name = "ServerPrepWizard"
            Me.ShowIcon = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Prepare this server for SDS"
            Me.pnlButtons.ResumeLayout(False)
            Me.pnlButtons.PerformLayout()
            Me.pnlPages.ResumeLayout(False)
            Me.pageWelcome.ResumeLayout(False)
            Me.pageWelcome.PerformLayout()
            Me.pageComponents.ResumeLayout(False)
            Me.pageComponents.PerformLayout()
            Me.pageFolders.ResumeLayout(False)
            Me.pageFolders.PerformLayout()
            Me.pnlBootImage.ResumeLayout(False)
            Me.pnlBootImage.PerformLayout()
            Me.pageNetwork.ResumeLayout(False)
            Me.pageNetwork.PerformLayout()
            Me.pageHttps.ResumeLayout(False)
            Me.pageHttps.PerformLayout()
            Me.pagePolicy.ResumeLayout(False)
            Me.pagePolicy.PerformLayout()
            Me.pageReview.ResumeLayout(False)
            Me.pageReview.PerformLayout()
            Me.pnlBlurb.ResumeLayout(False)
            Me.pageRun.ResumeLayout(False)
            Me.pageRun.PerformLayout()
            Me.pageDone.ResumeLayout(False)
            Me.pageDone.PerformLayout()
            Me.grpServices.ResumeLayout(False)
            Me.grpServices.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents hdrPage As SdsManager.Controls.WizardHeader
        Friend WithEvents sepHeader As SdsManager.Controls.WizardSeparator
        Friend WithEvents sepButtons As SdsManager.Controls.WizardSeparator
        Friend WithEvents wmkSide As SdsManager.Controls.WizardWatermark
        Friend WithEvents pnlButtons As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnCancel As SdsManager.ThemedButton
        Friend WithEvents btnNext As SdsManager.ThemedButton
        Friend WithEvents btnBack As SdsManager.ThemedButton
        Friend WithEvents btnSaveLog As SdsManager.ThemedButton
        Friend WithEvents pnlPages As SdsManager.ThemedPanel
        Friend WithEvents pageWelcome As SdsManager.ThemedPanel
        Friend WithEvents pageComponents As SdsManager.ThemedPanel
        Friend WithEvents pageFolders As SdsManager.ThemedPanel
        Friend WithEvents pageNetwork As SdsManager.ThemedPanel
        Friend WithEvents pageHttps As SdsManager.ThemedPanel
        Friend WithEvents pagePolicy As SdsManager.ThemedPanel
        Friend WithEvents pageReview As SdsManager.ThemedPanel
        Friend WithEvents pageRun As SdsManager.ThemedPanel
        Friend WithEvents pageDone As SdsManager.ThemedPanel
        Friend WithEvents lblWelcomeTitle As SdsManager.ThemedLabel
        Friend WithEvents lblWelcome As SdsManager.ThemedLabel
        Friend WithEvents lblChecks As SdsManager.ThemedLabel
        Friend WithEvents lblComponentsIntro As SdsManager.ThemedLabel
        Friend WithEvents lblPackageFolder As SdsManager.ThemedLabel
        Friend WithEvents txtPackageFolder As SdsManager.ThemedTextBox
        Friend WithEvents btnBrowsePackages As SdsManager.ThemedButton
        Friend WithEvents lblPackageStatus As SdsManager.ThemedLabel
        Friend WithEvents chkWebConsole As SdsManager.ThemedCheckBox
        Friend WithEvents grpServices As SdsManager.ThemedGroupBox
        Friend WithEvents chkSdsService As SdsManager.ThemedCheckBox
        Friend WithEvents chkPxeService As SdsManager.ThemedCheckBox
        Friend WithEvents lblServicesNote As SdsManager.ThemedLabel
        Friend WithEvents lblFoldersIntro As SdsManager.ThemedLabel
        Friend WithEvents lblRemoteInstall As SdsManager.ThemedLabel
        Friend WithEvents txtRemoteInstall As SdsManager.ThemedTextBox
        Friend WithEvents btnBrowseRemoteInstall As SdsManager.ThemedButton
        Friend WithEvents lblRemoteInstallInfo As SdsManager.ThemedLabel
        Friend WithEvents lblInstallFolder As SdsManager.ThemedLabel
        Friend WithEvents txtInstallFolder As SdsManager.ThemedTextBox
        Friend WithEvents btnBrowseInstall As SdsManager.ThemedButton
        Friend WithEvents lblDataFolder As SdsManager.ThemedLabel
        Friend WithEvents txtDataFolder As SdsManager.ThemedTextBox
        Friend WithEvents btnBrowseData As SdsManager.ThemedButton
        Friend WithEvents lblDataNote As SdsManager.ThemedLabel
        Friend WithEvents lblNetworkIntro As SdsManager.ThemedLabel
        Friend WithEvents lblAddress As SdsManager.ThemedLabel
        Friend WithEvents cboAddress As SdsManager.ThemedComboBox
        Friend WithEvents chkBindOnly As SdsManager.ThemedCheckBox
        Friend WithEvents lblAddressNote As SdsManager.ThemedLabel
        Friend WithEvents rbProxyDhcp As SdsManager.ThemedRadioButton
        Friend WithEvents lblProxyNote As SdsManager.ThemedLabel
        Friend WithEvents rbTftpOnly As SdsManager.ThemedRadioButton
        Friend WithEvents lblTftpNote As SdsManager.ThemedLabel
        Friend WithEvents chkConfigureDhcp As SdsManager.ThemedCheckBox
        Friend WithEvents pnlBootImage As SdsManager.ThemedPanel
        Friend WithEvents rbBootExisting As SdsManager.ThemedRadioButton
        Friend WithEvents rbBootCreate As SdsManager.ThemedRadioButton
        Friend WithEvents lblBootCreateNote As SdsManager.ThemedLabel
        Friend WithEvents chkBootDrivers As SdsManager.ThemedCheckBox
        Friend WithEvents txtBootImage As SdsManager.ThemedTextBox
        Friend WithEvents btnBrowseBootImage As SdsManager.ThemedButton
        Friend WithEvents lblHttpsIntro As SdsManager.ThemedLabel
        Friend WithEvents rbHttpsCreate As SdsManager.ThemedRadioButton
        Friend WithEvents lblCreateNote As SdsManager.ThemedLabel
        Friend WithEvents chkRemoveOldCertificates As SdsManager.ThemedCheckBox
        Friend WithEvents rbHttpsExisting As SdsManager.ThemedRadioButton
        Friend WithEvents lblSelectedCertificate As SdsManager.ThemedLabel
        Friend WithEvents btnChooseCertificate As SdsManager.ThemedButton
        Friend WithEvents btnViewCertificate As SdsManager.ThemedButton
        Friend WithEvents lblCertificateNote As SdsManager.ThemedLabel
        Friend WithEvents rbHttpsNone As SdsManager.ThemedRadioButton
        Friend WithEvents lblPolicyIntro As SdsManager.ThemedLabel
        Friend WithEvents rbRespondNone As SdsManager.ThemedRadioButton
        Friend WithEvents rbRespondKnown As SdsManager.ThemedRadioButton
        Friend WithEvents rbRespondAll As SdsManager.ThemedRadioButton
        Friend WithEvents chkRequireApproval As SdsManager.ThemedCheckBox
        Friend WithEvents lblPendingMessage As SdsManager.ThemedLabel
        Friend WithEvents txtPendingMessage As SdsManager.ThemedTextBox
        Friend WithEvents lblPolicyNote As SdsManager.ThemedLabel
        Friend WithEvents lblReview As SdsManager.ThemedLabel
        Friend WithEvents txtSummary As SdsManager.ThemedTextBox
        Friend WithEvents lblStage As SdsManager.ThemedLabel
        Friend WithEvents barProgress As SdsManager.ThemedProgressBar
        Friend WithEvents lblStageDetail As SdsManager.ThemedLabel
        Friend WithEvents txtLog As SdsManager.ThemedTextBox
        Friend WithEvents pnlBlurb As SdsManager.ThemedPanel
        Friend WithEvents lblBlurbTitle As SdsManager.ThemedLabel
        Friend WithEvents lblBlurb As SdsManager.ThemedLabel
        Friend WithEvents BlurbTimer As System.Windows.Forms.Timer
        Friend WithEvents lblDoneTitle As SdsManager.ThemedLabel
        Friend WithEvents lblDone As SdsManager.ThemedLabel
        Friend WithEvents chkOpenManager As SdsManager.ThemedCheckBox
        Friend WithEvents chkMigrateWds As SdsManager.ThemedCheckBox
        Friend WithEvents lblMigrateNote As SdsManager.ThemedLabel
        Friend WithEvents txtDoneLog As SdsManager.ThemedTextBox

    End Class

End Namespace
