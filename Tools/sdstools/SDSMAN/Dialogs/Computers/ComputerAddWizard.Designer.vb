Namespace Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class ComputerAddWizard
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
            Me.pageWelcome = New SdsManager.ThemedPanel()
            Me.lblWelcomeTitle = New SdsManager.ThemedLabel()
            Me.lblWelcome = New SdsManager.ThemedLabel()
            Me.lblWelcomeNext = New SdsManager.ThemedLabel()
            Me.pageIdentity = New SdsManager.ThemedPanel()
            Me.lblIdentityIntro = New SdsManager.ThemedLabel()
            Me.tblIdentity = New SdsManager.ThemedTableLayoutPanel()
            Me.lblName = New SdsManager.ThemedLabel()
            Me.txtName = New SdsManager.ThemedTextBox()
            Me.lblArchitecture = New SdsManager.ThemedLabel()
            Me.cboArchitecture = New SdsManager.ThemedComboBox()
            Me.lblMacAddress = New SdsManager.ThemedLabel()
            Me.txtMacAddress = New SdsManager.ThemedTextBox()
            Me.lblSmbiosGuid = New SdsManager.ThemedLabel()
            Me.txtSmbiosGuid = New SdsManager.ThemedTextBox()
            Me.lblDescription = New SdsManager.ThemedLabel()
            Me.txtDescription = New SdsManager.ThemedTextBox()
            Me.pageDomain = New SdsManager.ThemedPanel()
            Me.chkJoinDomain = New SdsManager.ThemedCheckBox()
            Me.tblDomain = New SdsManager.ThemedTableLayoutPanel()
            Me.lblDomain = New SdsManager.ThemedLabel()
            Me.txtDomain = New SdsManager.ThemedTextBox()
            Me.lblOrganizationalUnit = New SdsManager.ThemedLabel()
            Me.txtOrganizationalUnit = New SdsManager.ThemedTextBox()
            Me.lblUser = New SdsManager.ThemedLabel()
            Me.txtUser = New SdsManager.ThemedTextBox()
            Me.lblJoinRights = New SdsManager.ThemedLabel()
            Me.cboJoinRights = New SdsManager.ThemedComboBox()
            Me.lblDomainNote = New SdsManager.ThemedLabel()
            Me.pageDeployment = New SdsManager.ThemedPanel()
            Me.tblDeployment = New SdsManager.ThemedTableLayoutPanel()
            Me.lblReferralServer = New SdsManager.ThemedLabel()
            Me.txtReferralServer = New SdsManager.ThemedTextBox()
            Me.lblBootProgram = New SdsManager.ThemedLabel()
            Me.txtBootProgram = New SdsManager.ThemedTextBox()
            Me.lblBootImagePath = New SdsManager.ThemedLabel()
            Me.txtBootImagePath = New SdsManager.ThemedTextBox()
            Me.lblImageGroup = New SdsManager.ThemedLabel()
            Me.cboImageGroup = New SdsManager.ThemedComboBox()
            Me.lblInstallImage = New SdsManager.ThemedLabel()
            Me.cboInstallImage = New SdsManager.ThemedComboBox()
            Me.lblDeploymentNote = New SdsManager.ThemedLabel()
            Me.pageUnattend = New SdsManager.ThemedPanel()
            Me.lblUnattendIntro = New SdsManager.ThemedLabel()
            Me.tblUnattendFile = New SdsManager.ThemedTableLayoutPanel()
            Me.btnSelectFile = New SdsManager.ThemedButton()
            Me.btnRemoveFile = New SdsManager.ThemedButton()
            Me.txtUnattendFile = New SdsManager.ThemedTextBox()
            Me.pageReview = New SdsManager.ThemedPanel()
            Me.lblReview = New SdsManager.ThemedLabel()
            Me.txtSummary = New SdsManager.ThemedTextBox()
            Me.pageDone = New SdsManager.ThemedPanel()
            Me.lblDoneTitle = New SdsManager.ThemedLabel()
            Me.lblDone = New SdsManager.ThemedLabel()
            Me.chkAddAnother = New SdsManager.ThemedCheckBox()
            Me.lblDoneNext = New SdsManager.ThemedLabel()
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
            Me.pageWelcome.SuspendLayout()
            Me.pageIdentity.SuspendLayout()
            Me.tblIdentity.SuspendLayout()
            Me.pageDomain.SuspendLayout()
            Me.tblDomain.SuspendLayout()
            Me.pageDeployment.SuspendLayout()
            Me.tblDeployment.SuspendLayout()
            Me.pageUnattend.SuspendLayout()
            Me.tblUnattendFile.SuspendLayout()
            Me.pageReview.SuspendLayout()
            Me.pageDone.SuspendLayout()
            Me.pnlButtons.SuspendLayout()
            Me.SuspendLayout()
            '
            'pnlPages
            '
            Me.pnlPages.Controls.Add(Me.pageDone)
            Me.pnlPages.Controls.Add(Me.pageReview)
            Me.pnlPages.Controls.Add(Me.pageUnattend)
            Me.pnlPages.Controls.Add(Me.pageDeployment)
            Me.pnlPages.Controls.Add(Me.pageDomain)
            Me.pnlPages.Controls.Add(Me.pageIdentity)
            Me.pnlPages.Controls.Add(Me.pageWelcome)
            Me.pnlPages.Controls.Add(Me.lblError)
            Me.pnlPages.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlPages.Name = "pnlPages"
            Me.pnlPages.Padding = New System.Windows.Forms.Padding(16, 12, 16, 8)
            Me.pnlPages.Size = New System.Drawing.Size(720, 407)
            Me.pnlPages.TabIndex = 0
            '
            'pageWelcome
            '
            Me.pageWelcome.Controls.Add(Me.lblWelcomeNext)
            Me.pageWelcome.Controls.Add(Me.lblWelcome)
            Me.pageWelcome.Controls.Add(Me.lblWelcomeTitle)
            Me.pageWelcome.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageWelcome.Name = "pageWelcome"
            Me.pageWelcome.Size = New System.Drawing.Size(688, 387)
            Me.pageWelcome.TabIndex = 0
            '
            'lblWelcomeTitle
            '
            Me.lblWelcomeTitle.AutoSize = True
            Me.lblWelcomeTitle.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblWelcomeTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblWelcomeTitle.MaximumSize = New System.Drawing.Size(524, 0)
            Me.lblWelcomeTitle.Name = "lblWelcomeTitle"
            Me.lblWelcomeTitle.Padding = New System.Windows.Forms.Padding(0, 4, 0, 14)
            Me.lblWelcomeTitle.Size = New System.Drawing.Size(524, 43)
            Me.lblWelcomeTitle.TabIndex = 0
            Me.lblWelcomeTitle.Text = "Welcome to the Add Computer Wizard"
            '
            'lblWelcome
            '
            Me.lblWelcome.AutoSize = True
            Me.lblWelcome.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblWelcome.MaximumSize = New System.Drawing.Size(524, 0)
            Me.lblWelcome.Name = "lblWelcome"
            Me.lblWelcome.Padding = New System.Windows.Forms.Padding(0, 0, 0, 16)
            Me.lblWelcome.Size = New System.Drawing.Size(524, 31)
            Me.lblWelcome.TabIndex = 1
            Me.lblWelcome.Text = "This wizard adds a known computer to SDS before it boots from the network for the first time. SDS recognizes it by its MAC address or its SMBIOS GUID, and gives it the name and settings you choose here." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Have the MAC address or the SMBIOS GUID at hand. The firmware setup of the computer shows them, and so does its network boot screen."
            '
            'lblWelcomeNext
            '
            Me.lblWelcomeNext.AutoSize = True
            Me.lblWelcomeNext.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblWelcomeNext.MaximumSize = New System.Drawing.Size(524, 0)
            Me.lblWelcomeNext.Name = "lblWelcomeNext"
            Me.lblWelcomeNext.Padding = New System.Windows.Forms.Padding(0, 0, 0, 10)
            Me.lblWelcomeNext.Size = New System.Drawing.Size(524, 25)
            Me.lblWelcomeNext.TabIndex = 2
            Me.lblWelcomeNext.Text = "To continue, click Next."
            '
            'pageIdentity
            '
            Me.pageIdentity.Controls.Add(Me.tblIdentity)
            Me.pageIdentity.Controls.Add(Me.lblIdentityIntro)
            Me.pageIdentity.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageIdentity.Name = "pageIdentity"
            Me.pageIdentity.Size = New System.Drawing.Size(688, 387)
            Me.pageIdentity.TabIndex = 1
            Me.pageIdentity.Visible = False
            '
            'lblIdentityIntro
            '
            Me.lblIdentityIntro.AutoSize = True
            Me.lblIdentityIntro.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblIdentityIntro.MaximumSize = New System.Drawing.Size(688, 0)
            Me.lblIdentityIntro.Name = "lblIdentityIntro"
            Me.lblIdentityIntro.Padding = New System.Windows.Forms.Padding(0, 0, 0, 10)
            Me.lblIdentityIntro.Size = New System.Drawing.Size(688, 25)
            Me.lblIdentityIntro.TabIndex = 0
            Me.lblIdentityIntro.Text = "Enter a MAC address, an SMBIOS GUID, or both. When both are known, SDS looks for the GUID first."
            '
            'tblIdentity
            '
            Me.tblIdentity.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
            Me.tblIdentity.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
            Me.tblIdentity.Controls.Add(Me.lblName, 0, 0)
            Me.tblIdentity.Controls.Add(Me.txtName, 0, 1)
            Me.tblIdentity.Controls.Add(Me.lblArchitecture, 1, 0)
            Me.tblIdentity.Controls.Add(Me.cboArchitecture, 1, 1)
            Me.tblIdentity.Controls.Add(Me.lblMacAddress, 0, 2)
            Me.tblIdentity.Controls.Add(Me.txtMacAddress, 0, 3)
            Me.tblIdentity.Controls.Add(Me.lblSmbiosGuid, 1, 2)
            Me.tblIdentity.Controls.Add(Me.txtSmbiosGuid, 1, 3)
            Me.tblIdentity.SetColumnSpan(Me.lblDescription, 2)
            Me.tblIdentity.Controls.Add(Me.lblDescription, 0, 4)
            Me.tblIdentity.SetColumnSpan(Me.txtDescription, 2)
            Me.tblIdentity.Controls.Add(Me.txtDescription, 0, 5)
            Me.tblIdentity.AutoSize = True
            Me.tblIdentity.ColumnCount = 2
            Me.tblIdentity.Dock = System.Windows.Forms.DockStyle.Top
            Me.tblIdentity.Margin = New System.Windows.Forms.Padding(0, 0, 0, 0)
            Me.tblIdentity.Name = "tblIdentity"
            Me.tblIdentity.RowCount = 6
            Me.tblIdentity.Size = New System.Drawing.Size(688, 150)
            Me.tblIdentity.TabIndex = 1
            Me.tblIdentity.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblIdentity.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblIdentity.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblIdentity.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblIdentity.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblIdentity.RowStyles.Add(New System.Windows.Forms.RowStyle())
            '
            'lblName
            '
            Me.lblName.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblName.AutoSize = True
            Me.lblName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblName.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblName.Name = "lblName"
            Me.lblName.Size = New System.Drawing.Size(120, 15)
            Me.lblName.TabIndex = 0
            Me.lblName.Text = "Computer name (up to 15 letters, digits or hyphens)"
            '
            'txtName
            '
            Me.txtName.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtName.Margin = New System.Windows.Forms.Padding(3, 2, 9, 4)
            Me.txtName.MaxLength = 15
            Me.txtName.Name = "txtName"
            Me.txtName.Size = New System.Drawing.Size(332, 23)
            Me.txtName.TabIndex = 1
            '
            'lblArchitecture
            '
            Me.lblArchitecture.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblArchitecture.AutoSize = True
            Me.lblArchitecture.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblArchitecture.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblArchitecture.Name = "lblArchitecture"
            Me.lblArchitecture.Size = New System.Drawing.Size(120, 15)
            Me.lblArchitecture.TabIndex = 2
            Me.lblArchitecture.Text = "Architecture"
            '
            'cboArchitecture
            '
            Me.cboArchitecture.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cboArchitecture.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboArchitecture.FormattingEnabled = True
            Me.cboArchitecture.Margin = New System.Windows.Forms.Padding(3, 2, 9, 4)
            Me.cboArchitecture.Name = "cboArchitecture"
            Me.cboArchitecture.Size = New System.Drawing.Size(332, 23)
            Me.cboArchitecture.TabIndex = 3
            '
            'lblMacAddress
            '
            Me.lblMacAddress.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblMacAddress.AutoSize = True
            Me.lblMacAddress.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblMacAddress.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblMacAddress.Name = "lblMacAddress"
            Me.lblMacAddress.Size = New System.Drawing.Size(120, 15)
            Me.lblMacAddress.TabIndex = 4
            Me.lblMacAddress.Text = "MAC address"
            '
            'txtMacAddress
            '
            Me.txtMacAddress.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtMacAddress.Margin = New System.Windows.Forms.Padding(3, 2, 9, 4)
            Me.txtMacAddress.Name = "txtMacAddress"
            Me.txtMacAddress.Size = New System.Drawing.Size(332, 23)
            Me.txtMacAddress.TabIndex = 5
            '
            'lblSmbiosGuid
            '
            Me.lblSmbiosGuid.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblSmbiosGuid.AutoSize = True
            Me.lblSmbiosGuid.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblSmbiosGuid.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblSmbiosGuid.Name = "lblSmbiosGuid"
            Me.lblSmbiosGuid.Size = New System.Drawing.Size(120, 15)
            Me.lblSmbiosGuid.TabIndex = 6
            Me.lblSmbiosGuid.Text = "SMBIOS GUID"
            '
            'txtSmbiosGuid
            '
            Me.txtSmbiosGuid.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtSmbiosGuid.Margin = New System.Windows.Forms.Padding(3, 2, 9, 4)
            Me.txtSmbiosGuid.Name = "txtSmbiosGuid"
            Me.txtSmbiosGuid.Size = New System.Drawing.Size(332, 23)
            Me.txtSmbiosGuid.TabIndex = 7
            '
            'lblDescription
            '
            Me.lblDescription.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblDescription.AutoSize = True
            Me.lblDescription.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblDescription.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblDescription.Name = "lblDescription"
            Me.lblDescription.Size = New System.Drawing.Size(120, 15)
            Me.lblDescription.TabIndex = 8
            Me.lblDescription.Text = "Description (optional)"
            '
            'txtDescription
            '
            Me.txtDescription.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtDescription.Margin = New System.Windows.Forms.Padding(3, 2, 9, 4)
            Me.txtDescription.Name = "txtDescription"
            Me.txtDescription.Size = New System.Drawing.Size(332, 23)
            Me.txtDescription.TabIndex = 9
            '
            'pageDomain
            '
            Me.pageDomain.Controls.Add(Me.lblDomainNote)
            Me.pageDomain.Controls.Add(Me.tblDomain)
            Me.pageDomain.Controls.Add(Me.chkJoinDomain)
            Me.pageDomain.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageDomain.Name = "pageDomain"
            Me.pageDomain.Size = New System.Drawing.Size(688, 387)
            Me.pageDomain.TabIndex = 2
            Me.pageDomain.Visible = False
            '
            'chkJoinDomain
            '
            Me.chkJoinDomain.AutoSize = True
            Me.chkJoinDomain.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkJoinDomain.Checked = True
            Me.chkJoinDomain.Dock = System.Windows.Forms.DockStyle.Top
            Me.chkJoinDomain.Name = "chkJoinDomain"
            Me.chkJoinDomain.Padding = New System.Windows.Forms.Padding(3, 0, 0, 6)
            Me.chkJoinDomain.Size = New System.Drawing.Size(688, 25)
            Me.chkJoinDomain.TabIndex = 0
            Me.chkJoinDomain.Text = "Join the computer to a domain after Windows is installed"
            Me.chkJoinDomain.UseVisualStyleBackColor = True
            '
            'tblDomain
            '
            Me.tblDomain.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
            Me.tblDomain.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
            Me.tblDomain.Controls.Add(Me.lblDomain, 0, 0)
            Me.tblDomain.Controls.Add(Me.txtDomain, 0, 1)
            Me.tblDomain.Controls.Add(Me.lblOrganizationalUnit, 1, 0)
            Me.tblDomain.Controls.Add(Me.txtOrganizationalUnit, 1, 1)
            Me.tblDomain.Controls.Add(Me.lblUser, 0, 2)
            Me.tblDomain.Controls.Add(Me.txtUser, 0, 3)
            Me.tblDomain.Controls.Add(Me.lblJoinRights, 1, 2)
            Me.tblDomain.Controls.Add(Me.cboJoinRights, 1, 3)
            Me.tblDomain.AutoSize = True
            Me.tblDomain.ColumnCount = 2
            Me.tblDomain.Dock = System.Windows.Forms.DockStyle.Top
            Me.tblDomain.Margin = New System.Windows.Forms.Padding(0, 0, 0, 0)
            Me.tblDomain.Name = "tblDomain"
            Me.tblDomain.RowCount = 4
            Me.tblDomain.Size = New System.Drawing.Size(688, 100)
            Me.tblDomain.TabIndex = 1
            Me.tblDomain.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblDomain.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblDomain.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblDomain.RowStyles.Add(New System.Windows.Forms.RowStyle())
            '
            'lblDomain
            '
            Me.lblDomain.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblDomain.AutoSize = True
            Me.lblDomain.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblDomain.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblDomain.Name = "lblDomain"
            Me.lblDomain.Size = New System.Drawing.Size(120, 15)
            Me.lblDomain.TabIndex = 0
            Me.lblDomain.Text = "Domain"
            '
            'txtDomain
            '
            Me.txtDomain.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtDomain.Margin = New System.Windows.Forms.Padding(3, 2, 9, 4)
            Me.txtDomain.Name = "txtDomain"
            Me.txtDomain.Size = New System.Drawing.Size(332, 23)
            Me.txtDomain.TabIndex = 1
            '
            'lblOrganizationalUnit
            '
            Me.lblOrganizationalUnit.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblOrganizationalUnit.AutoSize = True
            Me.lblOrganizationalUnit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblOrganizationalUnit.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblOrganizationalUnit.Name = "lblOrganizationalUnit"
            Me.lblOrganizationalUnit.Size = New System.Drawing.Size(120, 15)
            Me.lblOrganizationalUnit.TabIndex = 2
            Me.lblOrganizationalUnit.Text = "Organizational unit (distinguished name)"
            '
            'txtOrganizationalUnit
            '
            Me.txtOrganizationalUnit.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtOrganizationalUnit.Margin = New System.Windows.Forms.Padding(3, 2, 9, 4)
            Me.txtOrganizationalUnit.Name = "txtOrganizationalUnit"
            Me.txtOrganizationalUnit.Size = New System.Drawing.Size(332, 23)
            Me.txtOrganizationalUnit.TabIndex = 3
            '
            'lblUser
            '
            Me.lblUser.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblUser.AutoSize = True
            Me.lblUser.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblUser.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblUser.Name = "lblUser"
            Me.lblUser.Size = New System.Drawing.Size(120, 15)
            Me.lblUser.TabIndex = 4
            Me.lblUser.Text = "User or group that may deploy the computer"
            '
            'txtUser
            '
            Me.txtUser.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtUser.Margin = New System.Windows.Forms.Padding(3, 2, 9, 4)
            Me.txtUser.Name = "txtUser"
            Me.txtUser.Size = New System.Drawing.Size(332, 23)
            Me.txtUser.TabIndex = 5
            '
            'lblJoinRights
            '
            Me.lblJoinRights.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblJoinRights.AutoSize = True
            Me.lblJoinRights.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblJoinRights.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblJoinRights.Name = "lblJoinRights"
            Me.lblJoinRights.Size = New System.Drawing.Size(120, 15)
            Me.lblJoinRights.TabIndex = 6
            Me.lblJoinRights.Text = "Join rights"
            '
            'cboJoinRights
            '
            Me.cboJoinRights.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cboJoinRights.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboJoinRights.FormattingEnabled = True
            Me.cboJoinRights.Margin = New System.Windows.Forms.Padding(3, 2, 9, 4)
            Me.cboJoinRights.Name = "cboJoinRights"
            Me.cboJoinRights.Size = New System.Drawing.Size(332, 23)
            Me.cboJoinRights.TabIndex = 7
            '
            'lblDomainNote
            '
            Me.lblDomainNote.AutoSize = True
            Me.lblDomainNote.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblDomainNote.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblDomainNote.MaximumSize = New System.Drawing.Size(688, 0)
            Me.lblDomainNote.Name = "lblDomainNote"
            Me.lblDomainNote.Padding = New System.Windows.Forms.Padding(0, 8, 0, 0)
            Me.lblDomainNote.Size = New System.Drawing.Size(688, 23)
            Me.lblDomainNote.TabIndex = 2
            Me.lblDomainNote.Text = "Empty fields use the settings of the server. JoinOnly lets the user join the computer once; Full also lets the user join it again later, after a reinstall."
            '
            'pageDeployment
            '
            Me.pageDeployment.Controls.Add(Me.lblDeploymentNote)
            Me.pageDeployment.Controls.Add(Me.tblDeployment)
            Me.pageDeployment.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageDeployment.Name = "pageDeployment"
            Me.pageDeployment.Size = New System.Drawing.Size(688, 387)
            Me.pageDeployment.TabIndex = 3
            Me.pageDeployment.Visible = False
            '
            'tblDeployment
            '
            Me.tblDeployment.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
            Me.tblDeployment.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
            Me.tblDeployment.Controls.Add(Me.lblReferralServer, 0, 0)
            Me.tblDeployment.Controls.Add(Me.txtReferralServer, 0, 1)
            Me.tblDeployment.Controls.Add(Me.lblBootProgram, 1, 0)
            Me.tblDeployment.Controls.Add(Me.txtBootProgram, 1, 1)
            Me.tblDeployment.SetColumnSpan(Me.lblBootImagePath, 2)
            Me.tblDeployment.Controls.Add(Me.lblBootImagePath, 0, 2)
            Me.tblDeployment.SetColumnSpan(Me.txtBootImagePath, 2)
            Me.tblDeployment.Controls.Add(Me.txtBootImagePath, 0, 3)
            Me.tblDeployment.Controls.Add(Me.lblImageGroup, 0, 4)
            Me.tblDeployment.Controls.Add(Me.cboImageGroup, 0, 5)
            Me.tblDeployment.Controls.Add(Me.lblInstallImage, 1, 4)
            Me.tblDeployment.Controls.Add(Me.cboInstallImage, 1, 5)
            Me.tblDeployment.AutoSize = True
            Me.tblDeployment.ColumnCount = 2
            Me.tblDeployment.Dock = System.Windows.Forms.DockStyle.Top
            Me.tblDeployment.Margin = New System.Windows.Forms.Padding(0, 0, 0, 0)
            Me.tblDeployment.Name = "tblDeployment"
            Me.tblDeployment.RowCount = 6
            Me.tblDeployment.Size = New System.Drawing.Size(688, 150)
            Me.tblDeployment.TabIndex = 0
            Me.tblDeployment.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblDeployment.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblDeployment.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblDeployment.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblDeployment.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblDeployment.RowStyles.Add(New System.Windows.Forms.RowStyle())
            '
            'lblReferralServer
            '
            Me.lblReferralServer.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblReferralServer.AutoSize = True
            Me.lblReferralServer.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblReferralServer.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblReferralServer.Name = "lblReferralServer"
            Me.lblReferralServer.Size = New System.Drawing.Size(120, 15)
            Me.lblReferralServer.TabIndex = 0
            Me.lblReferralServer.Text = "Referral server"
            '
            'txtReferralServer
            '
            Me.txtReferralServer.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtReferralServer.Margin = New System.Windows.Forms.Padding(3, 2, 9, 4)
            Me.txtReferralServer.Name = "txtReferralServer"
            Me.txtReferralServer.Size = New System.Drawing.Size(332, 23)
            Me.txtReferralServer.TabIndex = 1
            '
            'lblBootProgram
            '
            Me.lblBootProgram.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblBootProgram.AutoSize = True
            Me.lblBootProgram.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblBootProgram.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblBootProgram.Name = "lblBootProgram"
            Me.lblBootProgram.Size = New System.Drawing.Size(120, 15)
            Me.lblBootProgram.TabIndex = 2
            Me.lblBootProgram.Text = "Boot program"
            '
            'txtBootProgram
            '
            Me.txtBootProgram.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtBootProgram.Margin = New System.Windows.Forms.Padding(3, 2, 9, 4)
            Me.txtBootProgram.Name = "txtBootProgram"
            Me.txtBootProgram.Size = New System.Drawing.Size(332, 23)
            Me.txtBootProgram.TabIndex = 3
            '
            'lblBootImagePath
            '
            Me.lblBootImagePath.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblBootImagePath.AutoSize = True
            Me.lblBootImagePath.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblBootImagePath.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblBootImagePath.Name = "lblBootImagePath"
            Me.lblBootImagePath.Size = New System.Drawing.Size(120, 15)
            Me.lblBootImagePath.TabIndex = 4
            Me.lblBootImagePath.Text = "Boot image path"
            '
            'txtBootImagePath
            '
            Me.txtBootImagePath.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtBootImagePath.Margin = New System.Windows.Forms.Padding(3, 2, 9, 4)
            Me.txtBootImagePath.Name = "txtBootImagePath"
            Me.txtBootImagePath.Size = New System.Drawing.Size(332, 23)
            Me.txtBootImagePath.TabIndex = 5
            '
            'lblImageGroup
            '
            Me.lblImageGroup.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblImageGroup.AutoSize = True
            Me.lblImageGroup.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblImageGroup.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblImageGroup.Name = "lblImageGroup"
            Me.lblImageGroup.Size = New System.Drawing.Size(120, 15)
            Me.lblImageGroup.TabIndex = 6
            Me.lblImageGroup.Text = "Only show images of this group"
            '
            'cboImageGroup
            '
            Me.cboImageGroup.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cboImageGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboImageGroup.FormattingEnabled = True
            Me.cboImageGroup.Margin = New System.Windows.Forms.Padding(3, 2, 9, 4)
            Me.cboImageGroup.Name = "cboImageGroup"
            Me.cboImageGroup.Size = New System.Drawing.Size(332, 23)
            Me.cboImageGroup.TabIndex = 7
            '
            'lblInstallImage
            '
            Me.lblInstallImage.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblInstallImage.AutoSize = True
            Me.lblInstallImage.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblInstallImage.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblInstallImage.Name = "lblInstallImage"
            Me.lblInstallImage.Size = New System.Drawing.Size(120, 15)
            Me.lblInstallImage.TabIndex = 8
            Me.lblInstallImage.Text = "Preselected install image"
            '
            'cboInstallImage
            '
            Me.cboInstallImage.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cboInstallImage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboInstallImage.FormattingEnabled = True
            Me.cboInstallImage.Margin = New System.Windows.Forms.Padding(3, 2, 9, 4)
            Me.cboInstallImage.Name = "cboInstallImage"
            Me.cboInstallImage.Size = New System.Drawing.Size(332, 23)
            Me.cboInstallImage.TabIndex = 9
            '
            'lblDeploymentNote
            '
            Me.lblDeploymentNote.AutoSize = True
            Me.lblDeploymentNote.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblDeploymentNote.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblDeploymentNote.MaximumSize = New System.Drawing.Size(688, 0)
            Me.lblDeploymentNote.Name = "lblDeploymentNote"
            Me.lblDeploymentNote.Padding = New System.Windows.Forms.Padding(0, 8, 0, 0)
            Me.lblDeploymentNote.Size = New System.Drawing.Size(688, 23)
            Me.lblDeploymentNote.TabIndex = 1
            Me.lblDeploymentNote.Text = "Everything on this page is optional. Leave a field empty to use what the server gives to every computer."
            '
            'pageUnattend
            '
            Me.pageUnattend.Controls.Add(Me.tblUnattendFile)
            Me.pageUnattend.Controls.Add(Me.lblUnattendIntro)
            Me.pageUnattend.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageUnattend.Name = "pageUnattend"
            Me.pageUnattend.Size = New System.Drawing.Size(688, 387)
            Me.pageUnattend.TabIndex = 4
            Me.pageUnattend.Visible = False
            '
            'lblUnattendIntro
            '
            Me.lblUnattendIntro.AutoSize = True
            Me.lblUnattendIntro.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblUnattendIntro.MaximumSize = New System.Drawing.Size(688, 0)
            Me.lblUnattendIntro.Name = "lblUnattendIntro"
            Me.lblUnattendIntro.Padding = New System.Windows.Forms.Padding(0, 0, 0, 10)
            Me.lblUnattendIntro.Size = New System.Drawing.Size(688, 25)
            Me.lblUnattendIntro.TabIndex = 0
            Me.lblUnattendIntro.Text = "To automate Windows Setup on this computer only, select its client unattend file. Without one, the computer uses the unattend file of the server."
            '
            'tblUnattendFile
            '
            Me.tblUnattendFile.AutoSize = True
            Me.tblUnattendFile.ColumnCount = 3
            Me.tblUnattendFile.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tblUnattendFile.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            Me.tblUnattendFile.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            Me.tblUnattendFile.Controls.Add(Me.txtUnattendFile, 0, 0)
            Me.tblUnattendFile.Controls.Add(Me.btnSelectFile, 1, 0)
            Me.tblUnattendFile.Controls.Add(Me.btnRemoveFile, 2, 0)
            Me.tblUnattendFile.Dock = System.Windows.Forms.DockStyle.Top
            Me.tblUnattendFile.Location = New System.Drawing.Point(0, 25)
            Me.tblUnattendFile.Name = "tblUnattendFile"
            Me.tblUnattendFile.RowCount = 1
            Me.tblUnattendFile.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblUnattendFile.Size = New System.Drawing.Size(524, 33)
            Me.tblUnattendFile.TabIndex = 1
            '
            'txtUnattendFile
            '
            Me.txtUnattendFile.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtUnattendFile.Location = New System.Drawing.Point(0, 5)
            Me.txtUnattendFile.Margin = New System.Windows.Forms.Padding(0, 4, 6, 4)
            Me.txtUnattendFile.Name = "txtUnattendFile"
            Me.txtUnattendFile.ReadOnly = True
            Me.txtUnattendFile.Size = New System.Drawing.Size(323, 23)
            Me.txtUnattendFile.TabIndex = 0
            '
            'btnSelectFile
            '
            Me.btnSelectFile.AutoSize = True
            Me.btnSelectFile.Location = New System.Drawing.Point(329, 4)
            Me.btnSelectFile.Margin = New System.Windows.Forms.Padding(0, 4, 6, 4)
            Me.btnSelectFile.MinimumSize = New System.Drawing.Size(85, 25)
            Me.btnSelectFile.Name = "btnSelectFile"
            Me.btnSelectFile.Size = New System.Drawing.Size(98, 25)
            Me.btnSelectFile.TabIndex = 1
            Me.btnSelectFile.Text = "Select File..."
            Me.btnSelectFile.UseVisualStyleBackColor = True
            '
            'btnRemoveFile
            '
            Me.btnRemoveFile.AutoSize = True
            Me.btnRemoveFile.Enabled = False
            Me.btnRemoveFile.Location = New System.Drawing.Point(433, 4)
            Me.btnRemoveFile.Margin = New System.Windows.Forms.Padding(0, 4, 0, 4)
            Me.btnRemoveFile.MinimumSize = New System.Drawing.Size(85, 25)
            Me.btnRemoveFile.Name = "btnRemoveFile"
            Me.btnRemoveFile.Size = New System.Drawing.Size(85, 25)
            Me.btnRemoveFile.TabIndex = 2
            Me.btnRemoveFile.Text = "Remove"
            Me.btnRemoveFile.UseVisualStyleBackColor = True
            '
            'pageReview
            '
            Me.pageReview.Controls.Add(Me.txtSummary)
            Me.pageReview.Controls.Add(Me.lblReview)
            Me.pageReview.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageReview.Name = "pageReview"
            Me.pageReview.Size = New System.Drawing.Size(688, 387)
            Me.pageReview.TabIndex = 5
            Me.pageReview.Visible = False
            '
            'lblReview
            '
            Me.lblReview.AutoSize = True
            Me.lblReview.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblReview.MaximumSize = New System.Drawing.Size(688, 0)
            Me.lblReview.Name = "lblReview"
            Me.lblReview.Padding = New System.Windows.Forms.Padding(0, 0, 0, 10)
            Me.lblReview.Size = New System.Drawing.Size(688, 25)
            Me.lblReview.TabIndex = 0
            Me.lblReview.Text = "Check the settings below. To add the computer, click Add. To change something, click Back."
            '
            'txtSummary
            '
            Me.txtSummary.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtSummary.Multiline = True
            Me.txtSummary.Name = "txtSummary"
            Me.txtSummary.ReadOnly = True
            Me.txtSummary.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
            Me.txtSummary.Size = New System.Drawing.Size(688, 200)
            Me.txtSummary.TabIndex = 1
            Me.txtSummary.WordWrap = True
            '
            'pageDone
            '
            Me.pageDone.Controls.Add(Me.lblDoneNext)
            Me.pageDone.Controls.Add(Me.chkAddAnother)
            Me.pageDone.Controls.Add(Me.lblDone)
            Me.pageDone.Controls.Add(Me.lblDoneTitle)
            Me.pageDone.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageDone.Name = "pageDone"
            Me.pageDone.Size = New System.Drawing.Size(688, 387)
            Me.pageDone.TabIndex = 6
            Me.pageDone.Visible = False
            '
            'lblDoneTitle
            '
            Me.lblDoneTitle.AutoSize = True
            Me.lblDoneTitle.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblDoneTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblDoneTitle.MaximumSize = New System.Drawing.Size(524, 0)
            Me.lblDoneTitle.Name = "lblDoneTitle"
            Me.lblDoneTitle.Padding = New System.Windows.Forms.Padding(0, 4, 0, 14)
            Me.lblDoneTitle.Size = New System.Drawing.Size(524, 43)
            Me.lblDoneTitle.TabIndex = 0
            Me.lblDoneTitle.Text = "Completing the Add Computer Wizard"
            '
            'lblDone
            '
            Me.lblDone.AutoSize = True
            Me.lblDone.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblDone.MaximumSize = New System.Drawing.Size(524, 0)
            Me.lblDone.Name = "lblDone"
            Me.lblDone.Padding = New System.Windows.Forms.Padding(0, 0, 0, 16)
            Me.lblDone.Size = New System.Drawing.Size(524, 31)
            Me.lblDone.TabIndex = 1
            Me.lblDone.Text = ""
            '
            'chkAddAnother
            '
            Me.chkAddAnother.AutoSize = True
            Me.chkAddAnother.Dock = System.Windows.Forms.DockStyle.Top
            Me.chkAddAnother.Name = "chkAddAnother"
            Me.chkAddAnother.Padding = New System.Windows.Forms.Padding(3, 0, 0, 4)
            Me.chkAddAnother.Size = New System.Drawing.Size(524, 23)
            Me.chkAddAnother.TabIndex = 2
            Me.chkAddAnother.Text = "Add another computer with the same settings"
            Me.chkAddAnother.UseVisualStyleBackColor = True
            '
            'lblDoneNext
            '
            Me.lblDoneNext.AutoSize = True
            Me.lblDoneNext.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblDoneNext.MaximumSize = New System.Drawing.Size(524, 0)
            Me.lblDoneNext.Name = "lblDoneNext"
            Me.lblDoneNext.Padding = New System.Windows.Forms.Padding(0, 12, 0, 10)
            Me.lblDoneNext.Size = New System.Drawing.Size(524, 37)
            Me.lblDoneNext.TabIndex = 3
            Me.lblDoneNext.Text = "To close the wizard, click Finish."
            '
            'lblError
            '
            Me.lblError.AutoSize = True
            Me.lblError.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.lblError.ForeColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(28, Byte), Integer))
            Me.lblError.MaximumSize = New System.Drawing.Size(688, 0)
            Me.lblError.Name = "lblError"
            Me.lblError.Padding = New System.Windows.Forms.Padding(0, 8, 0, 0)
            Me.lblError.Size = New System.Drawing.Size(688, 23)
            Me.lblError.TabIndex = 7
            Me.lblError.Visible = False
            '
            'sepHeader
            '
            Me.sepHeader.Dock = System.Windows.Forms.DockStyle.Top
            Me.sepHeader.Name = "sepHeader"
            Me.sepHeader.Size = New System.Drawing.Size(720, 1)
            Me.sepHeader.TabIndex = 3
            '
            'hdrPage
            '
            Me.hdrPage.BackColor = System.Drawing.Color.White
            Me.hdrPage.Dock = System.Windows.Forms.DockStyle.Top
            Me.hdrPage.Glyph = SdsManager.Controls.WizardGlyph.Computer
            Me.hdrPage.Name = "hdrPage"
            Me.hdrPage.Size = New System.Drawing.Size(720, 60)
            Me.hdrPage.TabIndex = 2
            '
            'wmkSide
            '
            Me.wmkSide.Dock = System.Windows.Forms.DockStyle.Left
            Me.wmkSide.Glyph = SdsManager.Controls.WizardGlyph.Computer
            Me.wmkSide.Name = "wmkSide"
            Me.wmkSide.Size = New System.Drawing.Size(164, 468)
            Me.wmkSide.TabIndex = 4
            '
            'sepButtons
            '
            Me.sepButtons.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.sepButtons.Name = "sepButtons"
            Me.sepButtons.Size = New System.Drawing.Size(720, 1)
            Me.sepButtons.TabIndex = 5
            '
            'pnlButtons
            '
            Me.pnlButtons.Controls.Add(Me.btnCancel)
            Me.pnlButtons.Controls.Add(Me.btnNext)
            Me.pnlButtons.Controls.Add(Me.btnBack)
            Me.pnlButtons.AutoSize = True
            Me.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.pnlButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
            Me.pnlButtons.Name = "pnlButtons"
            Me.pnlButtons.Padding = New System.Windows.Forms.Padding(12, 10, 12, 12)
            Me.pnlButtons.Size = New System.Drawing.Size(720, 51)
            Me.pnlButtons.TabIndex = 1
            '
            'btnCancel
            '
            Me.btnCancel.AutoSize = True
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
            Me.btnBack.Margin = New System.Windows.Forms.Padding(3, 3, 0, 3)
            Me.btnBack.MinimumSize = New System.Drawing.Size(85, 25)
            Me.btnBack.Name = "btnBack"
            Me.btnBack.Size = New System.Drawing.Size(85, 25)
            Me.btnBack.TabIndex = 0
            Me.btnBack.Text = "< Back"
            Me.btnBack.UseVisualStyleBackColor = True
            '
            'ComputerAddWizard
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
            Me.Name = "ComputerAddWizard"
            Me.ShowIcon = False
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
            Me.Text = "Add Computer Wizard"
            Me.pnlButtons.ResumeLayout(False)
            Me.pnlButtons.PerformLayout()
            Me.pageDone.ResumeLayout(False)
            Me.pageDone.PerformLayout()
            Me.pageReview.ResumeLayout(False)
            Me.pageReview.PerformLayout()
            Me.tblUnattendFile.ResumeLayout(False)
            Me.tblUnattendFile.PerformLayout()
            Me.pageUnattend.ResumeLayout(False)
            Me.pageUnattend.PerformLayout()
            Me.tblDeployment.ResumeLayout(False)
            Me.tblDeployment.PerformLayout()
            Me.pageDeployment.ResumeLayout(False)
            Me.pageDeployment.PerformLayout()
            Me.tblDomain.ResumeLayout(False)
            Me.tblDomain.PerformLayout()
            Me.pageDomain.ResumeLayout(False)
            Me.pageDomain.PerformLayout()
            Me.tblIdentity.ResumeLayout(False)
            Me.tblIdentity.PerformLayout()
            Me.pageIdentity.ResumeLayout(False)
            Me.pageIdentity.PerformLayout()
            Me.pageWelcome.ResumeLayout(False)
            Me.pageWelcome.PerformLayout()
            Me.pnlPages.ResumeLayout(False)
            Me.pnlPages.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents pnlPages As SdsManager.ThemedPanel
        Friend WithEvents pageWelcome As SdsManager.ThemedPanel
        Friend WithEvents lblWelcomeTitle As SdsManager.ThemedLabel
        Friend WithEvents lblWelcome As SdsManager.ThemedLabel
        Friend WithEvents lblWelcomeNext As SdsManager.ThemedLabel
        Friend WithEvents pageIdentity As SdsManager.ThemedPanel
        Friend WithEvents lblIdentityIntro As SdsManager.ThemedLabel
        Friend WithEvents tblIdentity As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents lblName As SdsManager.ThemedLabel
        Friend WithEvents txtName As SdsManager.ThemedTextBox
        Friend WithEvents lblArchitecture As SdsManager.ThemedLabel
        Friend WithEvents cboArchitecture As SdsManager.ThemedComboBox
        Friend WithEvents lblMacAddress As SdsManager.ThemedLabel
        Friend WithEvents txtMacAddress As SdsManager.ThemedTextBox
        Friend WithEvents lblSmbiosGuid As SdsManager.ThemedLabel
        Friend WithEvents txtSmbiosGuid As SdsManager.ThemedTextBox
        Friend WithEvents lblDescription As SdsManager.ThemedLabel
        Friend WithEvents txtDescription As SdsManager.ThemedTextBox
        Friend WithEvents pageDomain As SdsManager.ThemedPanel
        Friend WithEvents chkJoinDomain As SdsManager.ThemedCheckBox
        Friend WithEvents tblDomain As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents lblDomain As SdsManager.ThemedLabel
        Friend WithEvents txtDomain As SdsManager.ThemedTextBox
        Friend WithEvents lblOrganizationalUnit As SdsManager.ThemedLabel
        Friend WithEvents txtOrganizationalUnit As SdsManager.ThemedTextBox
        Friend WithEvents lblUser As SdsManager.ThemedLabel
        Friend WithEvents txtUser As SdsManager.ThemedTextBox
        Friend WithEvents lblJoinRights As SdsManager.ThemedLabel
        Friend WithEvents cboJoinRights As SdsManager.ThemedComboBox
        Friend WithEvents lblDomainNote As SdsManager.ThemedLabel
        Friend WithEvents pageDeployment As SdsManager.ThemedPanel
        Friend WithEvents tblDeployment As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents lblReferralServer As SdsManager.ThemedLabel
        Friend WithEvents txtReferralServer As SdsManager.ThemedTextBox
        Friend WithEvents lblBootProgram As SdsManager.ThemedLabel
        Friend WithEvents txtBootProgram As SdsManager.ThemedTextBox
        Friend WithEvents lblBootImagePath As SdsManager.ThemedLabel
        Friend WithEvents txtBootImagePath As SdsManager.ThemedTextBox
        Friend WithEvents lblImageGroup As SdsManager.ThemedLabel
        Friend WithEvents cboImageGroup As SdsManager.ThemedComboBox
        Friend WithEvents lblInstallImage As SdsManager.ThemedLabel
        Friend WithEvents cboInstallImage As SdsManager.ThemedComboBox
        Friend WithEvents lblDeploymentNote As SdsManager.ThemedLabel
        Friend WithEvents pageUnattend As SdsManager.ThemedPanel
        Friend WithEvents lblUnattendIntro As SdsManager.ThemedLabel
        Friend WithEvents tblUnattendFile As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents btnSelectFile As SdsManager.ThemedButton
        Friend WithEvents btnRemoveFile As SdsManager.ThemedButton
        Friend WithEvents txtUnattendFile As SdsManager.ThemedTextBox
        Friend WithEvents pageReview As SdsManager.ThemedPanel
        Friend WithEvents lblReview As SdsManager.ThemedLabel
        Friend WithEvents txtSummary As SdsManager.ThemedTextBox
        Friend WithEvents pageDone As SdsManager.ThemedPanel
        Friend WithEvents lblDoneTitle As SdsManager.ThemedLabel
        Friend WithEvents lblDone As SdsManager.ThemedLabel
        Friend WithEvents chkAddAnother As SdsManager.ThemedCheckBox
        Friend WithEvents lblDoneNext As SdsManager.ThemedLabel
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
