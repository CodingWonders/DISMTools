Namespace Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class DriverAddWizard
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
            Me.pnlPages = New SdsManager.ThemedPanel()
            Me.pageDone = New SdsManager.ThemedPanel()
            Me.txtResult = New SdsManager.ThemedTextBox()
            Me.lblDoneNext = New SdsManager.ThemedLabel()
            Me.lblDone = New SdsManager.ThemedLabel()
            Me.lblDoneTitle = New SdsManager.ThemedLabel()
            Me.pageRun = New SdsManager.ThemedPanel()
            Me.lblRunNote = New SdsManager.ThemedLabel()
            Me.barProgress = New SdsManager.ThemedProgressBar()
            Me.lblStage = New SdsManager.ThemedLabel()
            Me.pageReview = New SdsManager.ThemedPanel()
            Me.txtSummary = New SdsManager.ThemedTextBox()
            Me.lblReview = New SdsManager.ThemedLabel()
            Me.pageSettings = New SdsManager.ThemedPanel()
            Me.lblEnabledNote = New SdsManager.ThemedLabel()
            Me.chkEnabled = New SdsManager.ThemedCheckBox()
            Me.lblEnabled = New SdsManager.ThemedLabel()
            Me.pnlArchitectures = New SdsManager.ThemedFlowLayoutPanel()
            Me.chkAmd64 = New SdsManager.ThemedCheckBox()
            Me.chkArm64 = New SdsManager.ThemedCheckBox()
            Me.chkX86 = New SdsManager.ThemedCheckBox()
            Me.rbSomeArchitectures = New SdsManager.ThemedRadioButton()
            Me.rbAllArchitectures = New SdsManager.ThemedRadioButton()
            Me.lblSettingsIntro = New SdsManager.ThemedLabel()
            Me.pageGroups = New SdsManager.ThemedPanel()
            Me.lblNoGroupNote = New SdsManager.ThemedLabel()
            Me.rbNoGroup = New SdsManager.ThemedRadioButton()
            Me.pnlNewGroup = New SdsManager.ThemedPanel()
            Me.tblNewGroup = New SdsManager.ThemedTableLayoutPanel()
            Me.lblGroupName = New SdsManager.ThemedLabel()
            Me.txtGroupName = New SdsManager.ThemedTextBox()
            Me.lblGroupDescription = New SdsManager.ThemedLabel()
            Me.txtGroupDescription = New SdsManager.ThemedTextBox()
            Me.rbNewGroup = New SdsManager.ThemedRadioButton()
            Me.lstGroups = New SdsManager.Controls.CheckList()
            Me.rbExistingGroups = New SdsManager.ThemedRadioButton()
            Me.lblGroupsIntro = New SdsManager.ThemedLabel()
            Me.pageSource = New SdsManager.ThemedPanel()
            Me.lblSourceStatus = New SdsManager.ThemedLabel()
            Me.pnlServerSource = New SdsManager.ThemedPanel()
            Me.txtServerPath = New SdsManager.ThemedTextBox()
            Me.lblServerPath = New SdsManager.ThemedLabel()
            Me.rbServerSource = New SdsManager.ThemedRadioButton()
            Me.srcSource = New SdsManager.Controls.SourcePicker()
            Me.rbLocalSource = New SdsManager.ThemedRadioButton()
            Me.lblSourceIntro = New SdsManager.ThemedLabel()
            Me.pageWelcome = New SdsManager.ThemedPanel()
            Me.lblWelcomeNext = New SdsManager.ThemedLabel()
            Me.lblWelcome = New SdsManager.ThemedLabel()
            Me.lblWelcomeTitle = New SdsManager.ThemedLabel()
            Me.lblError = New SdsManager.ThemedLabel()
            Me.sepHeader = New SdsManager.Controls.WizardSeparator()
            Me.hdrPage = New SdsManager.Controls.WizardHeader()
            Me.wmkSide = New SdsManager.Controls.WizardWatermark()
            Me.sepButtons = New SdsManager.Controls.WizardSeparator()
            Me.pnlButtons = New SdsManager.ThemedFlowLayoutPanel()
            Me.btnCancel = New SdsManager.ThemedButton()
            Me.btnNext = New SdsManager.ThemedButton()
            Me.btnBack = New SdsManager.ThemedButton()
            Me.pnlPages.SuspendLayout()
            Me.pageDone.SuspendLayout()
            Me.pageRun.SuspendLayout()
            Me.pageReview.SuspendLayout()
            Me.pageSettings.SuspendLayout()
            Me.pnlArchitectures.SuspendLayout()
            Me.pageGroups.SuspendLayout()
            Me.pnlNewGroup.SuspendLayout()
            Me.tblNewGroup.SuspendLayout()
            Me.pageSource.SuspendLayout()
            Me.pnlServerSource.SuspendLayout()
            Me.pageWelcome.SuspendLayout()
            Me.pnlButtons.SuspendLayout()
            Me.SuspendLayout()
            '
            'pnlPages
            '
            Me.pnlPages.Controls.Add(Me.pageDone)
            Me.pnlPages.Controls.Add(Me.pageRun)
            Me.pnlPages.Controls.Add(Me.pageReview)
            Me.pnlPages.Controls.Add(Me.pageSettings)
            Me.pnlPages.Controls.Add(Me.pageGroups)
            Me.pnlPages.Controls.Add(Me.pageSource)
            Me.pnlPages.Controls.Add(Me.pageWelcome)
            Me.pnlPages.Controls.Add(Me.lblError)
            Me.pnlPages.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlPages.Location = New System.Drawing.Point(164, 61)
            Me.pnlPages.Name = "pnlPages"
            Me.pnlPages.Padding = New System.Windows.Forms.Padding(16, 12, 16, 8)
            Me.pnlPages.Size = New System.Drawing.Size(556, 405)
            Me.pnlPages.TabIndex = 0
            '
            'pageDone
            '
            Me.pageDone.Controls.Add(Me.txtResult)
            Me.pageDone.Controls.Add(Me.lblDone)
            Me.pageDone.Controls.Add(Me.lblDoneTitle)
            Me.pageDone.Controls.Add(Me.lblDoneNext)
            Me.pageDone.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageDone.Location = New System.Drawing.Point(16, 12)
            Me.pageDone.Name = "pageDone"
            Me.pageDone.Size = New System.Drawing.Size(524, 362)
            Me.pageDone.TabIndex = 6
            Me.pageDone.Visible = False
            '
            'txtResult
            '
            Me.txtResult.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtResult.Location = New System.Drawing.Point(0, 74)
            Me.txtResult.Multiline = True
            Me.txtResult.Name = "txtResult"
            Me.txtResult.ReadOnly = True
            Me.txtResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
            Me.txtResult.Size = New System.Drawing.Size(524, 253)
            Me.txtResult.TabIndex = 2
            '
            'lblDoneNext
            '
            Me.lblDoneNext.AutoSize = True
            Me.lblDoneNext.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.lblDoneNext.Location = New System.Drawing.Point(0, 327)
            Me.lblDoneNext.MaximumSize = New System.Drawing.Size(524, 0)
            Me.lblDoneNext.Name = "lblDoneNext"
            Me.lblDoneNext.Padding = New System.Windows.Forms.Padding(0, 10, 0, 10)
            Me.lblDoneNext.Size = New System.Drawing.Size(524, 35)
            Me.lblDoneNext.TabIndex = 3
            Me.lblDoneNext.Text = "To close the wizard, click Finish."
            '
            'lblDone
            '
            Me.lblDone.AutoSize = True
            Me.lblDone.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblDone.Location = New System.Drawing.Point(0, 43)
            Me.lblDone.MaximumSize = New System.Drawing.Size(524, 0)
            Me.lblDone.Name = "lblDone"
            Me.lblDone.Padding = New System.Windows.Forms.Padding(0, 0, 0, 16)
            Me.lblDone.Size = New System.Drawing.Size(0, 31)
            Me.lblDone.TabIndex = 1
            '
            'lblDoneTitle
            '
            Me.lblDoneTitle.AutoSize = True
            Me.lblDoneTitle.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblDoneTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblDoneTitle.Location = New System.Drawing.Point(0, 0)
            Me.lblDoneTitle.MaximumSize = New System.Drawing.Size(524, 0)
            Me.lblDoneTitle.Name = "lblDoneTitle"
            Me.lblDoneTitle.Padding = New System.Windows.Forms.Padding(0, 4, 0, 14)
            Me.lblDoneTitle.Size = New System.Drawing.Size(374, 43)
            Me.lblDoneTitle.TabIndex = 0
            Me.lblDoneTitle.Text = "Completing the Add Drivers Wizard"
            '
            'pageRun
            '
            Me.pageRun.Controls.Add(Me.lblRunNote)
            Me.pageRun.Controls.Add(Me.barProgress)
            Me.pageRun.Controls.Add(Me.lblStage)
            Me.pageRun.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageRun.Location = New System.Drawing.Point(16, 12)
            Me.pageRun.Name = "pageRun"
            Me.pageRun.Size = New System.Drawing.Size(524, 362)
            Me.pageRun.TabIndex = 5
            Me.pageRun.Visible = False
            '
            'lblRunNote
            '
            Me.lblRunNote.AutoSize = True
            Me.lblRunNote.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblRunNote.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblRunNote.Location = New System.Drawing.Point(0, 43)
            Me.lblRunNote.MaximumSize = New System.Drawing.Size(688, 0)
            Me.lblRunNote.Name = "lblRunNote"
            Me.lblRunNote.Padding = New System.Windows.Forms.Padding(0, 12, 0, 0)
            Me.lblRunNote.Size = New System.Drawing.Size(524, 27)
            Me.lblRunNote.TabIndex = 2
            Me.lblRunNote.Text = "You can close the wizard now. The server keeps adding the drivers, and the Jobs page shows the progress."
            '
            'barProgress
            '
            Me.barProgress.Dock = System.Windows.Forms.DockStyle.Top
            Me.barProgress.Location = New System.Drawing.Point(0, 25)
            Me.barProgress.Name = "barProgress"
            Me.barProgress.Size = New System.Drawing.Size(524, 18)
            Me.barProgress.TabIndex = 1
            '
            'lblStage
            '
            Me.lblStage.AutoSize = True
            Me.lblStage.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblStage.Location = New System.Drawing.Point(0, 0)
            Me.lblStage.MaximumSize = New System.Drawing.Size(688, 0)
            Me.lblStage.Name = "lblStage"
            Me.lblStage.Padding = New System.Windows.Forms.Padding(0, 0, 0, 10)
            Me.lblStage.Size = New System.Drawing.Size(0, 25)
            Me.lblStage.TabIndex = 0
            '
            'pageReview
            '
            Me.pageReview.Controls.Add(Me.txtSummary)
            Me.pageReview.Controls.Add(Me.lblReview)
            Me.pageReview.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageReview.Location = New System.Drawing.Point(16, 12)
            Me.pageReview.Name = "pageReview"
            Me.pageReview.Size = New System.Drawing.Size(524, 362)
            Me.pageReview.TabIndex = 4
            Me.pageReview.Visible = False
            '
            'txtSummary
            '
            Me.txtSummary.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtSummary.Location = New System.Drawing.Point(0, 25)
            Me.txtSummary.Multiline = True
            Me.txtSummary.Name = "txtSummary"
            Me.txtSummary.ReadOnly = True
            Me.txtSummary.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
            Me.txtSummary.Size = New System.Drawing.Size(524, 337)
            Me.txtSummary.TabIndex = 1
            '
            'lblReview
            '
            Me.lblReview.AutoSize = True
            Me.lblReview.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblReview.Location = New System.Drawing.Point(0, 0)
            Me.lblReview.MaximumSize = New System.Drawing.Size(688, 0)
            Me.lblReview.Name = "lblReview"
            Me.lblReview.Padding = New System.Windows.Forms.Padding(0, 0, 0, 10)
            Me.lblReview.Size = New System.Drawing.Size(524, 25)
            Me.lblReview.TabIndex = 0
            Me.lblReview.Text = "Check the settings below. To add the drivers, click Add. To change something, click Back."
            '
            'pageSettings
            '
            Me.pageSettings.Controls.Add(Me.lblEnabledNote)
            Me.pageSettings.Controls.Add(Me.chkEnabled)
            Me.pageSettings.Controls.Add(Me.lblEnabled)
            Me.pageSettings.Controls.Add(Me.pnlArchitectures)
            Me.pageSettings.Controls.Add(Me.rbSomeArchitectures)
            Me.pageSettings.Controls.Add(Me.rbAllArchitectures)
            Me.pageSettings.Controls.Add(Me.lblSettingsIntro)
            Me.pageSettings.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageSettings.Location = New System.Drawing.Point(16, 12)
            Me.pageSettings.Name = "pageSettings"
            Me.pageSettings.Size = New System.Drawing.Size(524, 362)
            Me.pageSettings.TabIndex = 3
            Me.pageSettings.Visible = False
            '
            'lblEnabledNote
            '
            Me.lblEnabledNote.AutoSize = True
            Me.lblEnabledNote.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblEnabledNote.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblEnabledNote.Location = New System.Drawing.Point(0, 166)
            Me.lblEnabledNote.MaximumSize = New System.Drawing.Size(688, 0)
            Me.lblEnabledNote.Name = "lblEnabledNote"
            Me.lblEnabledNote.Padding = New System.Windows.Forms.Padding(22, 0, 0, 0)
            Me.lblEnabledNote.Size = New System.Drawing.Size(524, 20)
            Me.lblEnabledNote.TabIndex = 6
            Me.lblEnabledNote.Text = "Computers never get a disabled driver, even when it is in a driver group."
            '
            'chkEnabled
            '
            Me.chkEnabled.AutoSize = True
            Me.chkEnabled.Checked = True
            Me.chkEnabled.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkEnabled.Dock = System.Windows.Forms.DockStyle.Top
            Me.chkEnabled.Location = New System.Drawing.Point(0, 143)
            Me.chkEnabled.Name = "chkEnabled"
            Me.chkEnabled.Padding = New System.Windows.Forms.Padding(3, 0, 0, 4)
            Me.chkEnabled.Size = New System.Drawing.Size(524, 23)
            Me.chkEnabled.TabIndex = 5
            Me.chkEnabled.Text = "Enable the drivers"
            Me.chkEnabled.UseVisualStyleBackColor = True
            '
            'lblEnabled
            '
            Me.lblEnabled.AutoSize = True
            Me.lblEnabled.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblEnabled.Location = New System.Drawing.Point(0, 108)
            Me.lblEnabled.MaximumSize = New System.Drawing.Size(688, 0)
            Me.lblEnabled.Name = "lblEnabled"
            Me.lblEnabled.Padding = New System.Windows.Forms.Padding(0, 16, 0, 8)
            Me.lblEnabled.Size = New System.Drawing.Size(524, 35)
            Me.lblEnabled.TabIndex = 4
            Me.lblEnabled.Text = "Do you want computers to be able to use the drivers right away?"
            '
            'pnlArchitectures
            '
            Me.pnlArchitectures.AutoSize = True
            Me.pnlArchitectures.Controls.Add(Me.chkAmd64)
            Me.pnlArchitectures.Controls.Add(Me.chkArm64)
            Me.pnlArchitectures.Controls.Add(Me.chkX86)
            Me.pnlArchitectures.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlArchitectures.Location = New System.Drawing.Point(0, 81)
            Me.pnlArchitectures.Name = "pnlArchitectures"
            Me.pnlArchitectures.Padding = New System.Windows.Forms.Padding(19, 0, 0, 0)
            Me.pnlArchitectures.Size = New System.Drawing.Size(524, 27)
            Me.pnlArchitectures.TabIndex = 3
            Me.pnlArchitectures.WrapContents = False
            '
            'chkAmd64
            '
            Me.chkAmd64.AutoSize = True
            Me.chkAmd64.Checked = True
            Me.chkAmd64.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAmd64.Location = New System.Drawing.Point(22, 3)
            Me.chkAmd64.Margin = New System.Windows.Forms.Padding(3, 3, 15, 3)
            Me.chkAmd64.Name = "chkAmd64"
            Me.chkAmd64.Size = New System.Drawing.Size(90, 19)
            Me.chkAmd64.TabIndex = 0
            Me.chkAmd64.Text = "x64 (amd64)"
            Me.chkAmd64.UseVisualStyleBackColor = True
            '
            'chkArm64
            '
            Me.chkArm64.AutoSize = True
            Me.chkArm64.Location = New System.Drawing.Point(130, 3)
            Me.chkArm64.Margin = New System.Windows.Forms.Padding(3, 3, 15, 3)
            Me.chkArm64.Name = "chkArm64"
            Me.chkArm64.Size = New System.Drawing.Size(90, 19)
            Me.chkArm64.TabIndex = 1
            Me.chkArm64.Text = "ARM64"
            Me.chkArm64.UseVisualStyleBackColor = True
            '
            'chkX86
            '
            Me.chkX86.AutoSize = True
            Me.chkX86.Location = New System.Drawing.Point(238, 3)
            Me.chkX86.Margin = New System.Windows.Forms.Padding(3, 3, 15, 3)
            Me.chkX86.Name = "chkX86"
            Me.chkX86.Size = New System.Drawing.Size(90, 19)
            Me.chkX86.TabIndex = 2
            Me.chkX86.Text = "x86 (32-bit)"
            Me.chkX86.UseVisualStyleBackColor = True
            '
            'rbSomeArchitectures
            '
            Me.rbSomeArchitectures.AutoSize = True
            Me.rbSomeArchitectures.Dock = System.Windows.Forms.DockStyle.Top
            Me.rbSomeArchitectures.Location = New System.Drawing.Point(0, 48)
            Me.rbSomeArchitectures.Name = "rbSomeArchitectures"
            Me.rbSomeArchitectures.Padding = New System.Windows.Forms.Padding(3, 10, 0, 4)
            Me.rbSomeArchitectures.Size = New System.Drawing.Size(524, 33)
            Me.rbSomeArchitectures.TabIndex = 2
            Me.rbSomeArchitectures.Text = "Only these architectures:"
            Me.rbSomeArchitectures.UseVisualStyleBackColor = True
            '
            'rbAllArchitectures
            '
            Me.rbAllArchitectures.AutoSize = True
            Me.rbAllArchitectures.Checked = True
            Me.rbAllArchitectures.Dock = System.Windows.Forms.DockStyle.Top
            Me.rbAllArchitectures.Location = New System.Drawing.Point(0, 25)
            Me.rbAllArchitectures.Name = "rbAllArchitectures"
            Me.rbAllArchitectures.Padding = New System.Windows.Forms.Padding(3, 0, 0, 4)
            Me.rbAllArchitectures.Size = New System.Drawing.Size(524, 23)
            Me.rbAllArchitectures.TabIndex = 1
            Me.rbAllArchitectures.TabStop = True
            Me.rbAllArchitectures.Text = "All architectures that the drivers support"
            Me.rbAllArchitectures.UseVisualStyleBackColor = True
            '
            'lblSettingsIntro
            '
            Me.lblSettingsIntro.AutoSize = True
            Me.lblSettingsIntro.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblSettingsIntro.Location = New System.Drawing.Point(0, 0)
            Me.lblSettingsIntro.MaximumSize = New System.Drawing.Size(688, 0)
            Me.lblSettingsIntro.Name = "lblSettingsIntro"
            Me.lblSettingsIntro.Padding = New System.Windows.Forms.Padding(0, 0, 0, 10)
            Me.lblSettingsIntro.Size = New System.Drawing.Size(524, 25)
            Me.lblSettingsIntro.TabIndex = 0
            Me.lblSettingsIntro.Text = "Which computers do you want the drivers for?"
            '
            'pageGroups
            '
            Me.pageGroups.Controls.Add(Me.lblNoGroupNote)
            Me.pageGroups.Controls.Add(Me.rbNoGroup)
            Me.pageGroups.Controls.Add(Me.pnlNewGroup)
            Me.pageGroups.Controls.Add(Me.rbNewGroup)
            Me.pageGroups.Controls.Add(Me.lstGroups)
            Me.pageGroups.Controls.Add(Me.rbExistingGroups)
            Me.pageGroups.Controls.Add(Me.lblGroupsIntro)
            Me.pageGroups.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageGroups.Location = New System.Drawing.Point(16, 12)
            Me.pageGroups.Name = "pageGroups"
            Me.pageGroups.Size = New System.Drawing.Size(524, 362)
            Me.pageGroups.TabIndex = 2
            Me.pageGroups.Visible = False
            '
            'lblNoGroupNote
            '
            Me.lblNoGroupNote.AutoSize = True
            Me.lblNoGroupNote.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblNoGroupNote.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblNoGroupNote.Location = New System.Drawing.Point(0, 317)
            Me.lblNoGroupNote.MaximumSize = New System.Drawing.Size(688, 0)
            Me.lblNoGroupNote.Name = "lblNoGroupNote"
            Me.lblNoGroupNote.Padding = New System.Windows.Forms.Padding(22, 0, 0, 0)
            Me.lblNoGroupNote.Size = New System.Drawing.Size(524, 20)
            Me.lblNoGroupNote.TabIndex = 6
            Me.lblNoGroupNote.Text = "Computers do not get the drivers until you add them to a group."
            '
            'rbNoGroup
            '
            Me.rbNoGroup.AutoSize = True
            Me.rbNoGroup.Dock = System.Windows.Forms.DockStyle.Top
            Me.rbNoGroup.Location = New System.Drawing.Point(0, 284)
            Me.rbNoGroup.Name = "rbNoGroup"
            Me.rbNoGroup.Padding = New System.Windows.Forms.Padding(3, 10, 0, 4)
            Me.rbNoGroup.Size = New System.Drawing.Size(524, 33)
            Me.rbNoGroup.TabIndex = 5
            Me.rbNoGroup.Text = "Do not add the drivers to a group now"
            Me.rbNoGroup.UseVisualStyleBackColor = True
            '
            'pnlNewGroup
            '
            Me.pnlNewGroup.AutoSize = True
            Me.pnlNewGroup.Controls.Add(Me.tblNewGroup)
            Me.pnlNewGroup.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlNewGroup.Location = New System.Drawing.Point(0, 234)
            Me.pnlNewGroup.Name = "pnlNewGroup"
            Me.pnlNewGroup.Padding = New System.Windows.Forms.Padding(19, 0, 0, 0)
            Me.pnlNewGroup.Size = New System.Drawing.Size(524, 50)
            Me.pnlNewGroup.TabIndex = 4
            '
            'tblNewGroup
            '
            Me.tblNewGroup.AutoSize = True
            Me.tblNewGroup.ColumnCount = 2
            Me.tblNewGroup.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
            Me.tblNewGroup.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
            Me.tblNewGroup.Controls.Add(Me.lblGroupName, 0, 0)
            Me.tblNewGroup.Controls.Add(Me.txtGroupName, 0, 1)
            Me.tblNewGroup.Controls.Add(Me.lblGroupDescription, 1, 0)
            Me.tblNewGroup.Controls.Add(Me.txtGroupDescription, 1, 1)
            Me.tblNewGroup.Dock = System.Windows.Forms.DockStyle.Top
            Me.tblNewGroup.Location = New System.Drawing.Point(19, 0)
            Me.tblNewGroup.Margin = New System.Windows.Forms.Padding(0)
            Me.tblNewGroup.Name = "tblNewGroup"
            Me.tblNewGroup.RowCount = 2
            Me.tblNewGroup.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblNewGroup.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblNewGroup.Size = New System.Drawing.Size(505, 50)
            Me.tblNewGroup.TabIndex = 0
            '
            'lblGroupName
            '
            Me.lblGroupName.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblGroupName.AutoSize = True
            Me.lblGroupName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblGroupName.Location = New System.Drawing.Point(3, 6)
            Me.lblGroupName.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblGroupName.Name = "lblGroupName"
            Me.lblGroupName.Size = New System.Drawing.Size(39, 15)
            Me.lblGroupName.TabIndex = 0
            Me.lblGroupName.Text = "Name"
            '
            'txtGroupName
            '
            Me.txtGroupName.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtGroupName.Location = New System.Drawing.Point(3, 23)
            Me.txtGroupName.Margin = New System.Windows.Forms.Padding(3, 2, 9, 4)
            Me.txtGroupName.MaxLength = 128
            Me.txtGroupName.Name = "txtGroupName"
            Me.txtGroupName.Size = New System.Drawing.Size(240, 23)
            Me.txtGroupName.TabIndex = 1
            '
            'lblGroupDescription
            '
            Me.lblGroupDescription.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblGroupDescription.AutoSize = True
            Me.lblGroupDescription.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblGroupDescription.Location = New System.Drawing.Point(255, 6)
            Me.lblGroupDescription.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblGroupDescription.Name = "lblGroupDescription"
            Me.lblGroupDescription.Size = New System.Drawing.Size(122, 15)
            Me.lblGroupDescription.TabIndex = 2
            Me.lblGroupDescription.Text = "Description (optional)"
            '
            'txtGroupDescription
            '
            Me.txtGroupDescription.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtGroupDescription.Location = New System.Drawing.Point(255, 23)
            Me.txtGroupDescription.Margin = New System.Windows.Forms.Padding(3, 2, 9, 4)
            Me.txtGroupDescription.Name = "txtGroupDescription"
            Me.txtGroupDescription.Size = New System.Drawing.Size(241, 23)
            Me.txtGroupDescription.TabIndex = 3
            '
            'rbNewGroup
            '
            Me.rbNewGroup.AutoSize = True
            Me.rbNewGroup.Dock = System.Windows.Forms.DockStyle.Top
            Me.rbNewGroup.Location = New System.Drawing.Point(0, 201)
            Me.rbNewGroup.Name = "rbNewGroup"
            Me.rbNewGroup.Padding = New System.Windows.Forms.Padding(3, 10, 0, 4)
            Me.rbNewGroup.Size = New System.Drawing.Size(524, 33)
            Me.rbNewGroup.TabIndex = 3
            Me.rbNewGroup.Text = "Create a group for them. Each computer gets the drivers that match its hardware:"
            Me.rbNewGroup.UseVisualStyleBackColor = True
            '
            'lstGroups
            '
            Me.lstGroups.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.lstGroups.CheckOnClick = True
            Me.lstGroups.Dock = System.Windows.Forms.DockStyle.Top
            Me.lstGroups.IntegralHeight = False
            Me.lstGroups.Location = New System.Drawing.Point(0, 63)
            Me.lstGroups.Name = "lstGroups"
            Me.lstGroups.Size = New System.Drawing.Size(524, 138)
            Me.lstGroups.TabIndex = 2
            '
            'rbExistingGroups
            '
            Me.rbExistingGroups.AutoSize = True
            Me.rbExistingGroups.Checked = True
            Me.rbExistingGroups.Dock = System.Windows.Forms.DockStyle.Top
            Me.rbExistingGroups.Location = New System.Drawing.Point(0, 40)
            Me.rbExistingGroups.Name = "rbExistingGroups"
            Me.rbExistingGroups.Padding = New System.Windows.Forms.Padding(3, 0, 0, 4)
            Me.rbExistingGroups.Size = New System.Drawing.Size(524, 23)
            Me.rbExistingGroups.TabIndex = 1
            Me.rbExistingGroups.TabStop = True
            Me.rbExistingGroups.Text = "Add the drivers to these driver groups:"
            Me.rbExistingGroups.UseVisualStyleBackColor = True
            '
            'lblGroupsIntro
            '
            Me.lblGroupsIntro.AutoSize = True
            Me.lblGroupsIntro.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblGroupsIntro.Location = New System.Drawing.Point(0, 0)
            Me.lblGroupsIntro.MaximumSize = New System.Drawing.Size(688, 0)
            Me.lblGroupsIntro.Name = "lblGroupsIntro"
            Me.lblGroupsIntro.Padding = New System.Windows.Forms.Padding(0, 0, 0, 10)
            Me.lblGroupsIntro.Size = New System.Drawing.Size(524, 40)
            Me.lblGroupsIntro.TabIndex = 0
            Me.lblGroupsIntro.Text = "Computers get drivers from driver groups. The filters of a group decide which computers it applies to."
            '
            'pageSource
            '
            Me.pageSource.Controls.Add(Me.lblSourceStatus)
            Me.pageSource.Controls.Add(Me.pnlServerSource)
            Me.pageSource.Controls.Add(Me.rbServerSource)
            Me.pageSource.Controls.Add(Me.srcSource)
            Me.pageSource.Controls.Add(Me.rbLocalSource)
            Me.pageSource.Controls.Add(Me.lblSourceIntro)
            Me.pageSource.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageSource.Location = New System.Drawing.Point(16, 12)
            Me.pageSource.Name = "pageSource"
            Me.pageSource.Size = New System.Drawing.Size(524, 362)
            Me.pageSource.TabIndex = 1
            Me.pageSource.Visible = False
            '
            'lblSourceStatus
            '
            Me.lblSourceStatus.AutoSize = True
            Me.lblSourceStatus.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblSourceStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblSourceStatus.Location = New System.Drawing.Point(0, 193)
            Me.lblSourceStatus.MaximumSize = New System.Drawing.Size(688, 0)
            Me.lblSourceStatus.Name = "lblSourceStatus"
            Me.lblSourceStatus.Padding = New System.Windows.Forms.Padding(0, 8, 0, 0)
            Me.lblSourceStatus.Size = New System.Drawing.Size(524, 23)
            Me.lblSourceStatus.TabIndex = 5
            '
            'pnlServerSource
            '
            Me.pnlServerSource.Controls.Add(Me.txtServerPath)
            Me.pnlServerSource.Controls.Add(Me.lblServerPath)
            Me.pnlServerSource.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlServerSource.Location = New System.Drawing.Point(0, 166)
            Me.pnlServerSource.Name = "pnlServerSource"
            Me.pnlServerSource.Padding = New System.Windows.Forms.Padding(22, 0, 3, 0)
            Me.pnlServerSource.Size = New System.Drawing.Size(524, 46)
            Me.pnlServerSource.TabIndex = 4
            '
            'txtServerPath
            '
            Me.txtServerPath.Dock = System.Windows.Forms.DockStyle.Top
            Me.txtServerPath.Location = New System.Drawing.Point(22, 18)
            Me.txtServerPath.Name = "txtServerPath"
            Me.txtServerPath.Size = New System.Drawing.Size(499, 23)
            Me.txtServerPath.TabIndex = 1
            '
            'lblServerPath
            '
            Me.lblServerPath.AutoSize = True
            Me.lblServerPath.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblServerPath.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblServerPath.Location = New System.Drawing.Point(22, 0)
            Me.lblServerPath.Name = "lblServerPath"
            Me.lblServerPath.Padding = New System.Windows.Forms.Padding(0, 0, 0, 3)
            Me.lblServerPath.Size = New System.Drawing.Size(300, 18)
            Me.lblServerPath.TabIndex = 0
            Me.lblServerPath.Text = "Path of a folder (with its subfolders), an INF file or a ZIP file, as the server sees it"
            '
            'rbServerSource
            '
            Me.rbServerSource.AutoSize = True
            Me.rbServerSource.Dock = System.Windows.Forms.DockStyle.Top
            Me.rbServerSource.Location = New System.Drawing.Point(0, 133)
            Me.rbServerSource.Name = "rbServerSource"
            Me.rbServerSource.Padding = New System.Windows.Forms.Padding(3, 10, 0, 4)
            Me.rbServerSource.Size = New System.Drawing.Size(524, 33)
            Me.rbServerSource.TabIndex = 3
            Me.rbServerSource.Text = "The drivers are on the server, or on a share it can read"
            Me.rbServerSource.UseVisualStyleBackColor = True
            '
            'srcSource
            '
            Me.srcSource.AllowServerPath = False
            Me.srcSource.Dock = System.Windows.Forms.DockStyle.Top
            Me.srcSource.FileFilter = "ZIP archives (*.zip)|*.zip"
            Me.srcSource.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.srcSource.LocalCaption = "ZIP file, sent to the server when you click Next"
            Me.srcSource.Location = New System.Drawing.Point(0, 48)
            Me.srcSource.Name = "srcSource"
            Me.srcSource.Padding = New System.Windows.Forms.Padding(22, 0, 3, 4)
            Me.srcSource.ServerCaption = "Path on the server"
            Me.srcSource.ServerPlaceholder = Nothing
            Me.srcSource.Size = New System.Drawing.Size(524, 78)
            Me.srcSource.TabIndex = 2
            '
            'rbLocalSource
            '
            Me.rbLocalSource.AutoSize = True
            Me.rbLocalSource.Checked = True
            Me.rbLocalSource.Dock = System.Windows.Forms.DockStyle.Top
            Me.rbLocalSource.Location = New System.Drawing.Point(0, 25)
            Me.rbLocalSource.Name = "rbLocalSource"
            Me.rbLocalSource.Padding = New System.Windows.Forms.Padding(3, 0, 0, 4)
            Me.rbLocalSource.Size = New System.Drawing.Size(524, 23)
            Me.rbLocalSource.TabIndex = 1
            Me.rbLocalSource.TabStop = True
            Me.rbLocalSource.Text = "The drivers are in a ZIP file on this computer"
            Me.rbLocalSource.UseVisualStyleBackColor = True
            '
            'lblSourceIntro
            '
            Me.lblSourceIntro.AutoSize = True
            Me.lblSourceIntro.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblSourceIntro.Location = New System.Drawing.Point(0, 0)
            Me.lblSourceIntro.MaximumSize = New System.Drawing.Size(688, 0)
            Me.lblSourceIntro.Name = "lblSourceIntro"
            Me.lblSourceIntro.Padding = New System.Windows.Forms.Padding(0, 0, 0, 10)
            Me.lblSourceIntro.Size = New System.Drawing.Size(524, 25)
            Me.lblSourceIntro.TabIndex = 0
            Me.lblSourceIntro.Text = "Every driver found in the location is added. Drivers in setup programs (.exe) must be extracted first."
            '
            'pageWelcome
            '
            Me.pageWelcome.Controls.Add(Me.lblWelcomeNext)
            Me.pageWelcome.Controls.Add(Me.lblWelcome)
            Me.pageWelcome.Controls.Add(Me.lblWelcomeTitle)
            Me.pageWelcome.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageWelcome.Location = New System.Drawing.Point(16, 12)
            Me.pageWelcome.Name = "pageWelcome"
            Me.pageWelcome.Size = New System.Drawing.Size(524, 362)
            Me.pageWelcome.TabIndex = 0
            '
            'lblWelcomeNext
            '
            Me.lblWelcomeNext.AutoSize = True
            Me.lblWelcomeNext.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblWelcomeNext.Location = New System.Drawing.Point(0, 134)
            Me.lblWelcomeNext.MaximumSize = New System.Drawing.Size(524, 0)
            Me.lblWelcomeNext.Name = "lblWelcomeNext"
            Me.lblWelcomeNext.Padding = New System.Windows.Forms.Padding(0, 0, 0, 10)
            Me.lblWelcomeNext.Size = New System.Drawing.Size(130, 25)
            Me.lblWelcomeNext.TabIndex = 2
            Me.lblWelcomeNext.Text = "To continue, click Next."
            '
            'lblWelcome
            '
            Me.lblWelcome.AutoSize = True
            Me.lblWelcome.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblWelcome.Location = New System.Drawing.Point(0, 43)
            Me.lblWelcome.MaximumSize = New System.Drawing.Size(524, 0)
            Me.lblWelcome.Name = "lblWelcome"
            Me.lblWelcome.Padding = New System.Windows.Forms.Padding(0, 0, 0, 16)
            Me.lblWelcome.Size = New System.Drawing.Size(523, 91)
            Me.lblWelcome.TabIndex = 1
            Me.lblWelcome.Text = "This wizard adds driver packages to the server, so that computers can get them when Windows is installed over the network." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "You need the drivers as INF files with the files that belong to them: in a ZIP file on this computer, or in a folder that the server can read."
            '
            'lblWelcomeTitle
            '
            Me.lblWelcomeTitle.AutoSize = True
            Me.lblWelcomeTitle.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblWelcomeTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblWelcomeTitle.Location = New System.Drawing.Point(0, 0)
            Me.lblWelcomeTitle.MaximumSize = New System.Drawing.Size(524, 0)
            Me.lblWelcomeTitle.Name = "lblWelcomeTitle"
            Me.lblWelcomeTitle.Padding = New System.Windows.Forms.Padding(0, 4, 0, 14)
            Me.lblWelcomeTitle.Size = New System.Drawing.Size(377, 43)
            Me.lblWelcomeTitle.TabIndex = 0
            Me.lblWelcomeTitle.Text = "Welcome to the Add Drivers Wizard"
            '
            'lblError
            '
            Me.lblError.AutoSize = True
            Me.lblError.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.lblError.ForeColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(28, Byte), Integer))
            Me.lblError.Location = New System.Drawing.Point(16, 374)
            Me.lblError.MaximumSize = New System.Drawing.Size(688, 0)
            Me.lblError.Name = "lblError"
            Me.lblError.Padding = New System.Windows.Forms.Padding(0, 8, 0, 0)
            Me.lblError.Size = New System.Drawing.Size(0, 23)
            Me.lblError.TabIndex = 7
            Me.lblError.Visible = False
            '
            'sepHeader
            '
            Me.sepHeader.AccessibleRole = System.Windows.Forms.AccessibleRole.Separator
            Me.sepHeader.Dock = System.Windows.Forms.DockStyle.Top
            Me.sepHeader.Location = New System.Drawing.Point(164, 60)
            Me.sepHeader.Name = "sepHeader"
            Me.sepHeader.Size = New System.Drawing.Size(556, 1)
            Me.sepHeader.TabIndex = 3
            Me.sepHeader.TabStop = False
            '
            'hdrPage
            '
            Me.hdrPage.AccessibleRole = System.Windows.Forms.AccessibleRole.StaticText
            Me.hdrPage.BackColor = System.Drawing.Color.White
            Me.hdrPage.Dock = System.Windows.Forms.DockStyle.Top
            Me.hdrPage.Glyph = SdsManager.Controls.WizardGlyph.Driver
            Me.hdrPage.Location = New System.Drawing.Point(164, 0)
            Me.hdrPage.Name = "hdrPage"
            Me.hdrPage.Size = New System.Drawing.Size(556, 60)
            Me.hdrPage.TabIndex = 2
            Me.hdrPage.TabStop = False
            '
            'wmkSide
            '
            Me.wmkSide.AccessibleRole = System.Windows.Forms.AccessibleRole.Graphic
            Me.wmkSide.Dock = System.Windows.Forms.DockStyle.Left
            Me.wmkSide.Glyph = SdsManager.Controls.WizardGlyph.Driver
            Me.wmkSide.Location = New System.Drawing.Point(0, 0)
            Me.wmkSide.Name = "wmkSide"
            Me.wmkSide.Size = New System.Drawing.Size(164, 466)
            Me.wmkSide.TabIndex = 4
            Me.wmkSide.TabStop = False
            '
            'sepButtons
            '
            Me.sepButtons.AccessibleRole = System.Windows.Forms.AccessibleRole.Separator
            Me.sepButtons.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.sepButtons.Location = New System.Drawing.Point(0, 466)
            Me.sepButtons.Name = "sepButtons"
            Me.sepButtons.Size = New System.Drawing.Size(720, 1)
            Me.sepButtons.TabIndex = 5
            Me.sepButtons.TabStop = False
            '
            'pnlButtons
            '
            Me.pnlButtons.AutoSize = True
            Me.pnlButtons.Controls.Add(Me.btnCancel)
            Me.pnlButtons.Controls.Add(Me.btnNext)
            Me.pnlButtons.Controls.Add(Me.btnBack)
            Me.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.pnlButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
            Me.pnlButtons.Location = New System.Drawing.Point(0, 467)
            Me.pnlButtons.Name = "pnlButtons"
            Me.pnlButtons.Padding = New System.Windows.Forms.Padding(12, 10, 12, 12)
            Me.pnlButtons.Size = New System.Drawing.Size(720, 53)
            Me.pnlButtons.TabIndex = 1
            '
            'btnCancel
            '
            Me.btnCancel.AutoSize = True
            Me.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
            Me.btnCancel.Location = New System.Drawing.Point(608, 13)
            Me.btnCancel.Margin = New System.Windows.Forms.Padding(8, 3, 3, 3)
            Me.btnCancel.MinimumSize = New System.Drawing.Size(85, 25)
            Me.btnCancel.Name = "btnCancel"
            Me.btnCancel.Size = New System.Drawing.Size(85, 25)
            Me.btnCancel.TabIndex = 2
            Me.btnCancel.Text = "Cancel"
            Me.btnCancel.UseVisualStyleBackColor = True
            '
            'btnNext
            '
            Me.btnNext.AutoSize = True
            Me.btnNext.Location = New System.Drawing.Point(512, 13)
            Me.btnNext.Margin = New System.Windows.Forms.Padding(0, 3, 3, 3)
            Me.btnNext.MinimumSize = New System.Drawing.Size(85, 25)
            Me.btnNext.Name = "btnNext"
            Me.btnNext.Size = New System.Drawing.Size(85, 25)
            Me.btnNext.TabIndex = 1
            Me.btnNext.Text = "Next >"
            Me.btnNext.UseVisualStyleBackColor = True
            '
            'btnBack
            '
            Me.btnBack.AutoSize = True
            Me.btnBack.Location = New System.Drawing.Point(427, 13)
            Me.btnBack.Margin = New System.Windows.Forms.Padding(3, 3, 0, 3)
            Me.btnBack.MinimumSize = New System.Drawing.Size(85, 25)
            Me.btnBack.Name = "btnBack"
            Me.btnBack.Size = New System.Drawing.Size(85, 25)
            Me.btnBack.TabIndex = 0
            Me.btnBack.Text = "< Back"
            Me.btnBack.UseVisualStyleBackColor = True
            '
            'DriverAddWizard
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.CancelButton = Me.btnCancel
            Me.ClientSize = New System.Drawing.Size(720, 520)
            Me.Controls.Add(Me.pnlPages)
            Me.Controls.Add(Me.sepHeader)
            Me.Controls.Add(Me.hdrPage)
            Me.Controls.Add(Me.wmkSide)
            Me.Controls.Add(Me.sepButtons)
            Me.Controls.Add(Me.pnlButtons)
            Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "DriverAddWizard"
            Me.ShowIcon = False
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
            Me.Text = "Add Drivers Wizard"
            Me.pnlPages.ResumeLayout(False)
            Me.pnlPages.PerformLayout()
            Me.pageDone.ResumeLayout(False)
            Me.pageDone.PerformLayout()
            Me.pageRun.ResumeLayout(False)
            Me.pageRun.PerformLayout()
            Me.pageReview.ResumeLayout(False)
            Me.pageReview.PerformLayout()
            Me.pageSettings.ResumeLayout(False)
            Me.pageSettings.PerformLayout()
            Me.pnlArchitectures.ResumeLayout(False)
            Me.pnlArchitectures.PerformLayout()
            Me.pageGroups.ResumeLayout(False)
            Me.pageGroups.PerformLayout()
            Me.pnlNewGroup.ResumeLayout(False)
            Me.pnlNewGroup.PerformLayout()
            Me.tblNewGroup.ResumeLayout(False)
            Me.tblNewGroup.PerformLayout()
            Me.pageSource.ResumeLayout(False)
            Me.pageSource.PerformLayout()
            Me.pnlServerSource.ResumeLayout(False)
            Me.pnlServerSource.PerformLayout()
            Me.pageWelcome.ResumeLayout(False)
            Me.pageWelcome.PerformLayout()
            Me.pnlButtons.ResumeLayout(False)
            Me.pnlButtons.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents pnlPages As SdsManager.ThemedPanel
        Friend WithEvents pageDone As SdsManager.ThemedPanel
        Friend WithEvents txtResult As SdsManager.ThemedTextBox
        Friend WithEvents lblDoneNext As SdsManager.ThemedLabel
        Friend WithEvents lblDone As SdsManager.ThemedLabel
        Friend WithEvents lblDoneTitle As SdsManager.ThemedLabel
        Friend WithEvents pageRun As SdsManager.ThemedPanel
        Friend WithEvents lblRunNote As SdsManager.ThemedLabel
        Friend WithEvents barProgress As SdsManager.ThemedProgressBar
        Friend WithEvents lblStage As SdsManager.ThemedLabel
        Friend WithEvents pageReview As SdsManager.ThemedPanel
        Friend WithEvents txtSummary As SdsManager.ThemedTextBox
        Friend WithEvents lblReview As SdsManager.ThemedLabel
        Friend WithEvents pageSettings As SdsManager.ThemedPanel
        Friend WithEvents lblEnabledNote As SdsManager.ThemedLabel
        Friend WithEvents chkEnabled As SdsManager.ThemedCheckBox
        Friend WithEvents lblEnabled As SdsManager.ThemedLabel
        Friend WithEvents pnlArchitectures As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents chkAmd64 As SdsManager.ThemedCheckBox
        Friend WithEvents chkArm64 As SdsManager.ThemedCheckBox
        Friend WithEvents chkX86 As SdsManager.ThemedCheckBox
        Friend WithEvents rbSomeArchitectures As SdsManager.ThemedRadioButton
        Friend WithEvents rbAllArchitectures As SdsManager.ThemedRadioButton
        Friend WithEvents lblSettingsIntro As SdsManager.ThemedLabel
        Friend WithEvents pageGroups As SdsManager.ThemedPanel
        Friend WithEvents lblNoGroupNote As SdsManager.ThemedLabel
        Friend WithEvents rbNoGroup As SdsManager.ThemedRadioButton
        Friend WithEvents pnlNewGroup As SdsManager.ThemedPanel
        Friend WithEvents tblNewGroup As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents lblGroupName As SdsManager.ThemedLabel
        Friend WithEvents txtGroupName As SdsManager.ThemedTextBox
        Friend WithEvents lblGroupDescription As SdsManager.ThemedLabel
        Friend WithEvents txtGroupDescription As SdsManager.ThemedTextBox
        Friend WithEvents rbNewGroup As SdsManager.ThemedRadioButton
        Friend WithEvents lstGroups As SdsManager.Controls.CheckList
        Friend WithEvents rbExistingGroups As SdsManager.ThemedRadioButton
        Friend WithEvents lblGroupsIntro As SdsManager.ThemedLabel
        Friend WithEvents pageSource As SdsManager.ThemedPanel
        Friend WithEvents lblSourceStatus As SdsManager.ThemedLabel
        Friend WithEvents pnlServerSource As SdsManager.ThemedPanel
        Friend WithEvents txtServerPath As SdsManager.ThemedTextBox
        Friend WithEvents lblServerPath As SdsManager.ThemedLabel
        Friend WithEvents rbServerSource As SdsManager.ThemedRadioButton
        Friend WithEvents srcSource As SdsManager.Controls.SourcePicker
        Friend WithEvents rbLocalSource As SdsManager.ThemedRadioButton
        Friend WithEvents lblSourceIntro As SdsManager.ThemedLabel
        Friend WithEvents pageWelcome As SdsManager.ThemedPanel
        Friend WithEvents lblWelcomeNext As SdsManager.ThemedLabel
        Friend WithEvents lblWelcome As SdsManager.ThemedLabel
        Friend WithEvents lblWelcomeTitle As SdsManager.ThemedLabel
        Friend WithEvents lblError As SdsManager.ThemedLabel
        Friend WithEvents sepHeader As SdsManager.Controls.WizardSeparator
        Friend WithEvents hdrPage As SdsManager.Controls.WizardHeader
        Friend WithEvents wmkSide As SdsManager.Controls.WizardWatermark
        Friend WithEvents sepButtons As SdsManager.Controls.WizardSeparator
        Friend WithEvents pnlButtons As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnCancel As SdsManager.ThemedButton
        Friend WithEvents btnNext As SdsManager.ThemedButton
        Friend WithEvents btnBack As SdsManager.ThemedButton

    End Class

End Namespace
