Namespace Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class ComputerPropertiesDialog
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
            Me.pnlBody = New SdsManager.ThemedPanel()
            Me.tabProperties = New SdsManager.ThemedTabControl()
            Me.tpGeneral = New SdsManager.ThemedTabPage()
            Me.tblGeneral = New SdsManager.ThemedTableLayoutPanel()
            Me.picComputer = New SdsManager.ThemedPictureBox()
            Me.txtName = New SdsManager.ThemedTextBox()
            Me.sepName = New SdsManager.ThemedPanel()
            Me.lblMacCaption = New SdsManager.ThemedLabel()
            Me.txtMac = New SdsManager.ThemedTextBox()
            Me.lblGuidCaption = New SdsManager.ThemedLabel()
            Me.txtGuid = New SdsManager.ThemedTextBox()
            Me.lblArchitectureCaption = New SdsManager.ThemedLabel()
            Me.cboArchitecture = New SdsManager.ThemedComboBox()
            Me.lblDescriptionCaption = New SdsManager.ThemedLabel()
            Me.txtDescription = New SdsManager.ThemedTextBox()
            Me.sepOrigin = New SdsManager.ThemedPanel()
            Me.lblOriginCaption = New SdsManager.ThemedLabel()
            Me.lblOrigin = New SdsManager.ThemedLabel()
            Me.lblLastSeenCaption = New SdsManager.ThemedLabel()
            Me.lblLastSeen = New SdsManager.ThemedLabel()
            Me.sepDates = New SdsManager.ThemedPanel()
            Me.lblCreatedCaption = New SdsManager.ThemedLabel()
            Me.lblCreated = New SdsManager.ThemedLabel()
            Me.lblModifiedCaption = New SdsManager.ThemedLabel()
            Me.lblModified = New SdsManager.ThemedLabel()
            Me.tpBoot = New SdsManager.ThemedTabPage()
            Me.tblBoot = New SdsManager.ThemedTableLayoutPanel()
            Me.lblBootIntro = New SdsManager.ThemedLabel()
            Me.lblReferralCaption = New SdsManager.ThemedLabel()
            Me.txtReferralServer = New SdsManager.ThemedTextBox()
            Me.lblBootProgramCaption = New SdsManager.ThemedLabel()
            Me.txtBootProgram = New SdsManager.ThemedTextBox()
            Me.lblBootImageCaption = New SdsManager.ThemedLabel()
            Me.txtBootImage = New SdsManager.ThemedTextBox()
            Me.sepInstall = New SdsManager.ThemedPanel()
            Me.lblImageGroupCaption = New SdsManager.ThemedLabel()
            Me.txtImageGroup = New SdsManager.ThemedTextBox()
            Me.lblInstallImageCaption = New SdsManager.ThemedLabel()
            Me.cboInstallImage = New SdsManager.ThemedComboBox()
            Me.tpUnattend = New SdsManager.ThemedTabPage()
            Me.tblUnattend = New SdsManager.ThemedTableLayoutPanel()
            Me.lblUnattendIntro = New SdsManager.ThemedLabel()
            Me.chkUnattend = New SdsManager.ThemedCheckBox()
            Me.lblUnattendFileCaption = New SdsManager.ThemedLabel()
            Me.tblUnattendFile = New SdsManager.ThemedTableLayoutPanel()
            Me.txtUnattendFile = New SdsManager.ThemedTextBox()
            Me.btnSelectFile = New SdsManager.ThemedButton()
            Me.tpDomain = New SdsManager.ThemedTabPage()
            Me.tblDomain = New SdsManager.ThemedTableLayoutPanel()
            Me.chkJoinDomain = New SdsManager.ThemedCheckBox()
            Me.lblDomainCaption = New SdsManager.ThemedLabel()
            Me.txtDomain = New SdsManager.ThemedTextBox()
            Me.lblOuCaption = New SdsManager.ThemedLabel()
            Me.txtOrganizationalUnit = New SdsManager.ThemedTextBox()
            Me.lblUserCaption = New SdsManager.ThemedLabel()
            Me.txtUser = New SdsManager.ThemedTextBox()
            Me.lblJoinRightsCaption = New SdsManager.ThemedLabel()
            Me.flpJoinRights = New SdsManager.ThemedFlowLayoutPanel()
            Me.rbJoinOnly = New SdsManager.ThemedRadioButton()
            Me.rbFullRights = New SdsManager.ThemedRadioButton()
            Me.sepDirectory = New SdsManager.ThemedPanel()
            Me.lblSyncCaption = New SdsManager.ThemedLabel()
            Me.lblSync = New SdsManager.ThemedLabel()
            Me.lblDnCaption = New SdsManager.ThemedLabel()
            Me.lblDn = New SdsManager.ThemedLabel()
            Me.lblDirectoryErrorCaption = New SdsManager.ThemedLabel()
            Me.lblDirectoryError = New SdsManager.ThemedLabel()
            Me.tpAllSettings = New SdsManager.ThemedTabPage()
            Me.pgSettings = New System.Windows.Forms.PropertyGrid()
            Me.pnlJson = New SdsManager.ThemedFlowLayoutPanel()
            Me.btnCopyJson = New SdsManager.ThemedButton()
            Me.lblError = New SdsManager.ThemedLabel()
            Me.pnlButtons = New SdsManager.ThemedFlowLayoutPanel()
            Me.btnApply = New SdsManager.ThemedButton()
            Me.btnCancel = New SdsManager.ThemedButton()
            Me.btnOk = New SdsManager.ThemedButton()
            Me.pnlBody.SuspendLayout()
            Me.tabProperties.SuspendLayout()
            Me.tpGeneral.SuspendLayout()
            Me.tblGeneral.SuspendLayout()
            Me.tpBoot.SuspendLayout()
            Me.tblBoot.SuspendLayout()
            Me.tpUnattend.SuspendLayout()
            Me.tblUnattend.SuspendLayout()
            Me.tblUnattendFile.SuspendLayout()
            Me.tpDomain.SuspendLayout()
            Me.tblDomain.SuspendLayout()
            Me.flpJoinRights.SuspendLayout()
            Me.tpAllSettings.SuspendLayout()
            Me.pnlJson.SuspendLayout()
            Me.pnlButtons.SuspendLayout()
            CType(Me.picComputer, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'pnlBody
            '
            Me.pnlBody.Controls.Add(Me.tabProperties)
            Me.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlBody.Location = New System.Drawing.Point(0, 0)
            Me.pnlBody.Name = "pnlBody"
            Me.pnlBody.Padding = New System.Windows.Forms.Padding(12, 12, 12, 0)
            Me.pnlBody.Size = New System.Drawing.Size(424, 546)
            Me.pnlBody.TabIndex = 0
            '
            'tabProperties
            '
            Me.tabProperties.Controls.Add(Me.tpGeneral)
            Me.tabProperties.Controls.Add(Me.tpBoot)
            Me.tabProperties.Controls.Add(Me.tpUnattend)
            Me.tabProperties.Controls.Add(Me.tpDomain)
            Me.tabProperties.Controls.Add(Me.tpAllSettings)
            Me.tabProperties.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabProperties.Location = New System.Drawing.Point(12, 12)
            Me.tabProperties.Name = "tabProperties"
            Me.tabProperties.Padding = New System.Drawing.Point(8, 4)
            Me.tabProperties.SelectedIndex = 0
            Me.tabProperties.Size = New System.Drawing.Size(400, 534)
            Me.tabProperties.TabIndex = 0
            '
            'tpGeneral
            '
            Me.tpGeneral.AutoScroll = True
            Me.tpGeneral.BackColor = System.Drawing.Color.White
            Me.tpGeneral.Controls.Add(Me.tblGeneral)
            Me.tpGeneral.Location = New System.Drawing.Point(4, 26)
            Me.tpGeneral.Name = "tpGeneral"
            Me.tpGeneral.Padding = New System.Windows.Forms.Padding(12)
            Me.tpGeneral.Size = New System.Drawing.Size(392, 504)
            Me.tpGeneral.TabIndex = 0
            Me.tpGeneral.Text = "General"
            '
            'tblGeneral
            '
            Me.tblGeneral.AutoSize = True
            Me.tblGeneral.ColumnCount = 2
            Me.tblGeneral.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 128.0!))
            Me.tblGeneral.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tblGeneral.Controls.Add(Me.picComputer, 0, 0)
            Me.tblGeneral.Controls.Add(Me.txtName, 1, 0)
            Me.tblGeneral.Controls.Add(Me.sepName, 0, 1)
            Me.tblGeneral.Controls.Add(Me.lblMacCaption, 0, 2)
            Me.tblGeneral.Controls.Add(Me.txtMac, 1, 2)
            Me.tblGeneral.Controls.Add(Me.lblGuidCaption, 0, 3)
            Me.tblGeneral.Controls.Add(Me.txtGuid, 1, 3)
            Me.tblGeneral.Controls.Add(Me.lblArchitectureCaption, 0, 4)
            Me.tblGeneral.Controls.Add(Me.cboArchitecture, 1, 4)
            Me.tblGeneral.Controls.Add(Me.lblDescriptionCaption, 0, 5)
            Me.tblGeneral.Controls.Add(Me.txtDescription, 1, 5)
            Me.tblGeneral.Controls.Add(Me.sepOrigin, 0, 6)
            Me.tblGeneral.Controls.Add(Me.lblOriginCaption, 0, 7)
            Me.tblGeneral.Controls.Add(Me.lblOrigin, 1, 7)
            Me.tblGeneral.Controls.Add(Me.lblLastSeenCaption, 0, 8)
            Me.tblGeneral.Controls.Add(Me.lblLastSeen, 1, 8)
            Me.tblGeneral.Controls.Add(Me.sepDates, 0, 9)
            Me.tblGeneral.Controls.Add(Me.lblCreatedCaption, 0, 10)
            Me.tblGeneral.Controls.Add(Me.lblCreated, 1, 10)
            Me.tblGeneral.Controls.Add(Me.lblModifiedCaption, 0, 11)
            Me.tblGeneral.Controls.Add(Me.lblModified, 1, 11)
            Me.tblGeneral.Dock = System.Windows.Forms.DockStyle.Top
            Me.tblGeneral.Location = New System.Drawing.Point(12, 12)
            Me.tblGeneral.Margin = New System.Windows.Forms.Padding(0)
            Me.tblGeneral.Name = "tblGeneral"
            Me.tblGeneral.RowCount = 12
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.Size = New System.Drawing.Size(368, 360)
            Me.tblGeneral.TabIndex = 0
            '
            'picComputer
            '
            Me.picComputer.Margin = New System.Windows.Forms.Padding(4, 4, 8, 8)
            Me.picComputer.Name = "picComputer"
            Me.picComputer.Size = New System.Drawing.Size(32, 32)
            Me.picComputer.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage
            Me.picComputer.TabIndex = 0
            Me.picComputer.TabStop = False
            '
            'txtName
            '
            Me.txtName.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtName.BackColor = System.Drawing.Color.White
            Me.txtName.Margin = New System.Windows.Forms.Padding(0, 4, 0, 8)
            Me.txtName.Name = "txtName"
            Me.txtName.Size = New System.Drawing.Size(250, 23)
            Me.txtName.TabIndex = 1
            '
            'sepName
            '
            Me.sepName.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
            Me.tblGeneral.SetColumnSpan(Me.sepName, 2)
            Me.sepName.Dock = System.Windows.Forms.DockStyle.Fill
            Me.sepName.Margin = New System.Windows.Forms.Padding(0, 4, 0, 8)
            Me.sepName.Name = "sepName"
            Me.sepName.Size = New System.Drawing.Size(368, 1)
            Me.sepName.TabIndex = 2
            '
            'lblMacCaption
            '
            Me.lblMacCaption.AutoSize = True
            Me.lblMacCaption.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblMacCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblMacCaption.Name = "lblMacCaption"
            Me.lblMacCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblMacCaption.TabIndex = 3
            Me.lblMacCaption.Text = "&MAC address:"
            '
            'txtMac
            '
            Me.txtMac.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtMac.BackColor = System.Drawing.Color.White
            Me.txtMac.Margin = New System.Windows.Forms.Padding(0, 4, 0, 4)
            Me.txtMac.Name = "txtMac"
            Me.txtMac.Size = New System.Drawing.Size(250, 23)
            Me.txtMac.TabIndex = 4
            '
            'lblGuidCaption
            '
            Me.lblGuidCaption.AutoSize = True
            Me.lblGuidCaption.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblGuidCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblGuidCaption.Name = "lblGuidCaption"
            Me.lblGuidCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblGuidCaption.TabIndex = 5
            Me.lblGuidCaption.Text = "SMBIOS &GUID:"
            '
            'txtGuid
            '
            Me.txtGuid.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtGuid.BackColor = System.Drawing.Color.White
            Me.txtGuid.Margin = New System.Windows.Forms.Padding(0, 4, 0, 4)
            Me.txtGuid.Name = "txtGuid"
            Me.txtGuid.Size = New System.Drawing.Size(250, 23)
            Me.txtGuid.TabIndex = 6
            '
            'lblArchitectureCaption
            '
            Me.lblArchitectureCaption.AutoSize = True
            Me.lblArchitectureCaption.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblArchitectureCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblArchitectureCaption.Name = "lblArchitectureCaption"
            Me.lblArchitectureCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblArchitectureCaption.TabIndex = 7
            Me.lblArchitectureCaption.Text = "&Architecture:"
            '
            'cboArchitecture
            '
            Me.cboArchitecture.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboArchitecture.Margin = New System.Windows.Forms.Padding(0, 4, 0, 4)
            Me.cboArchitecture.Name = "cboArchitecture"
            Me.cboArchitecture.Size = New System.Drawing.Size(140, 23)
            Me.cboArchitecture.TabIndex = 8
            '
            'lblDescriptionCaption
            '
            Me.lblDescriptionCaption.AutoSize = True
            Me.lblDescriptionCaption.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblDescriptionCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblDescriptionCaption.Name = "lblDescriptionCaption"
            Me.lblDescriptionCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblDescriptionCaption.TabIndex = 9
            Me.lblDescriptionCaption.Text = "&Description:"
            '
            'txtDescription
            '
            Me.txtDescription.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtDescription.BackColor = System.Drawing.Color.White
            Me.txtDescription.Margin = New System.Windows.Forms.Padding(0, 4, 0, 8)
            Me.txtDescription.Name = "txtDescription"
            Me.txtDescription.Size = New System.Drawing.Size(250, 23)
            Me.txtDescription.TabIndex = 10
            '
            'sepOrigin
            '
            Me.sepOrigin.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
            Me.tblGeneral.SetColumnSpan(Me.sepOrigin, 2)
            Me.sepOrigin.Dock = System.Windows.Forms.DockStyle.Fill
            Me.sepOrigin.Margin = New System.Windows.Forms.Padding(0, 4, 0, 8)
            Me.sepOrigin.Name = "sepOrigin"
            Me.sepOrigin.Size = New System.Drawing.Size(368, 1)
            Me.sepOrigin.TabIndex = 11
            '
            'lblOriginCaption
            '
            Me.lblOriginCaption.AutoSize = True
            Me.lblOriginCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblOriginCaption.Name = "lblOriginCaption"
            Me.lblOriginCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblOriginCaption.TabIndex = 12
            Me.lblOriginCaption.Text = "Origin:"
            '
            'lblOrigin
            '
            Me.lblOrigin.AutoSize = True
            Me.lblOrigin.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblOrigin.Name = "lblOrigin"
            Me.lblOrigin.Size = New System.Drawing.Size(60, 15)
            Me.lblOrigin.TabIndex = 13
            '
            'lblLastSeenCaption
            '
            Me.lblLastSeenCaption.AutoSize = True
            Me.lblLastSeenCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblLastSeenCaption.Name = "lblLastSeenCaption"
            Me.lblLastSeenCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblLastSeenCaption.TabIndex = 14
            Me.lblLastSeenCaption.Text = "Last seen:"
            '
            'lblLastSeen
            '
            Me.lblLastSeen.AutoSize = True
            Me.lblLastSeen.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblLastSeen.Name = "lblLastSeen"
            Me.lblLastSeen.Size = New System.Drawing.Size(60, 15)
            Me.lblLastSeen.TabIndex = 15
            '
            'sepDates
            '
            Me.sepDates.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
            Me.tblGeneral.SetColumnSpan(Me.sepDates, 2)
            Me.sepDates.Dock = System.Windows.Forms.DockStyle.Fill
            Me.sepDates.Margin = New System.Windows.Forms.Padding(0, 4, 0, 8)
            Me.sepDates.Name = "sepDates"
            Me.sepDates.Size = New System.Drawing.Size(368, 1)
            Me.sepDates.TabIndex = 16
            '
            'lblCreatedCaption
            '
            Me.lblCreatedCaption.AutoSize = True
            Me.lblCreatedCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblCreatedCaption.Name = "lblCreatedCaption"
            Me.lblCreatedCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblCreatedCaption.TabIndex = 17
            Me.lblCreatedCaption.Text = "Created:"
            '
            'lblCreated
            '
            Me.lblCreated.AutoSize = True
            Me.lblCreated.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblCreated.MaximumSize = New System.Drawing.Size(240, 0)
            Me.lblCreated.Name = "lblCreated"
            Me.lblCreated.Size = New System.Drawing.Size(60, 15)
            Me.lblCreated.TabIndex = 18
            '
            'lblModifiedCaption
            '
            Me.lblModifiedCaption.AutoSize = True
            Me.lblModifiedCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblModifiedCaption.Name = "lblModifiedCaption"
            Me.lblModifiedCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblModifiedCaption.TabIndex = 19
            Me.lblModifiedCaption.Text = "Modified:"
            '
            'lblModified
            '
            Me.lblModified.AutoSize = True
            Me.lblModified.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblModified.MaximumSize = New System.Drawing.Size(240, 0)
            Me.lblModified.Name = "lblModified"
            Me.lblModified.Size = New System.Drawing.Size(60, 15)
            Me.lblModified.TabIndex = 20
            '
            'tpBoot
            '
            Me.tpBoot.AutoScroll = True
            Me.tpBoot.BackColor = System.Drawing.Color.White
            Me.tpBoot.Controls.Add(Me.tblBoot)
            Me.tpBoot.Location = New System.Drawing.Point(4, 26)
            Me.tpBoot.Name = "tpBoot"
            Me.tpBoot.Padding = New System.Windows.Forms.Padding(12)
            Me.tpBoot.Size = New System.Drawing.Size(392, 504)
            Me.tpBoot.TabIndex = 1
            Me.tpBoot.Text = "Boot"
            '
            'tblBoot
            '
            Me.tblBoot.AutoSize = True
            Me.tblBoot.ColumnCount = 2
            Me.tblBoot.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 128.0!))
            Me.tblBoot.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tblBoot.Controls.Add(Me.lblBootIntro, 0, 0)
            Me.tblBoot.Controls.Add(Me.lblReferralCaption, 0, 1)
            Me.tblBoot.Controls.Add(Me.txtReferralServer, 1, 1)
            Me.tblBoot.Controls.Add(Me.lblBootProgramCaption, 0, 2)
            Me.tblBoot.Controls.Add(Me.txtBootProgram, 1, 2)
            Me.tblBoot.Controls.Add(Me.lblBootImageCaption, 0, 3)
            Me.tblBoot.Controls.Add(Me.txtBootImage, 1, 3)
            Me.tblBoot.Controls.Add(Me.sepInstall, 0, 4)
            Me.tblBoot.Controls.Add(Me.lblImageGroupCaption, 0, 5)
            Me.tblBoot.Controls.Add(Me.txtImageGroup, 1, 5)
            Me.tblBoot.Controls.Add(Me.lblInstallImageCaption, 0, 6)
            Me.tblBoot.Controls.Add(Me.cboInstallImage, 1, 6)
            Me.tblBoot.Dock = System.Windows.Forms.DockStyle.Top
            Me.tblBoot.Location = New System.Drawing.Point(12, 12)
            Me.tblBoot.Margin = New System.Windows.Forms.Padding(0)
            Me.tblBoot.Name = "tblBoot"
            Me.tblBoot.RowCount = 7
            Me.tblBoot.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblBoot.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblBoot.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblBoot.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblBoot.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblBoot.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblBoot.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblBoot.Size = New System.Drawing.Size(368, 230)
            Me.tblBoot.TabIndex = 0
            '
            'lblBootIntro
            '
            Me.lblBootIntro.AutoSize = True
            Me.tblBoot.SetColumnSpan(Me.lblBootIntro, 2)
            Me.lblBootIntro.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblBootIntro.Margin = New System.Windows.Forms.Padding(0, 0, 0, 10)
            Me.lblBootIntro.MaximumSize = New System.Drawing.Size(368, 0)
            Me.lblBootIntro.Name = "lblBootIntro"
            Me.lblBootIntro.Size = New System.Drawing.Size(360, 30)
            Me.lblBootIntro.TabIndex = 0
            Me.lblBootIntro.Text = "How this computer boots from the network and what it installs. Leave a field empty to use the server's settings."
            '
            'lblReferralCaption
            '
            Me.lblReferralCaption.AutoSize = True
            Me.lblReferralCaption.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblReferralCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblReferralCaption.Name = "lblReferralCaption"
            Me.lblReferralCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblReferralCaption.TabIndex = 1
            Me.lblReferralCaption.Text = "&Referral server:"
            '
            'txtReferralServer
            '
            Me.txtReferralServer.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtReferralServer.BackColor = System.Drawing.Color.White
            Me.txtReferralServer.Margin = New System.Windows.Forms.Padding(0, 4, 0, 4)
            Me.txtReferralServer.Name = "txtReferralServer"
            Me.txtReferralServer.Size = New System.Drawing.Size(250, 23)
            Me.txtReferralServer.TabIndex = 2
            '
            'lblBootProgramCaption
            '
            Me.lblBootProgramCaption.AutoSize = True
            Me.lblBootProgramCaption.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblBootProgramCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblBootProgramCaption.Name = "lblBootProgramCaption"
            Me.lblBootProgramCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblBootProgramCaption.TabIndex = 3
            Me.lblBootProgramCaption.Text = "Boot &program:"
            '
            'txtBootProgram
            '
            Me.txtBootProgram.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtBootProgram.BackColor = System.Drawing.Color.White
            Me.txtBootProgram.Margin = New System.Windows.Forms.Padding(0, 4, 0, 4)
            Me.txtBootProgram.Name = "txtBootProgram"
            Me.txtBootProgram.Size = New System.Drawing.Size(250, 23)
            Me.txtBootProgram.TabIndex = 4
            '
            'lblBootImageCaption
            '
            Me.lblBootImageCaption.AutoSize = True
            Me.lblBootImageCaption.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblBootImageCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblBootImageCaption.Name = "lblBootImageCaption"
            Me.lblBootImageCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblBootImageCaption.TabIndex = 5
            Me.lblBootImageCaption.Text = "Boot &image:"
            '
            'txtBootImage
            '
            Me.txtBootImage.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtBootImage.BackColor = System.Drawing.Color.White
            Me.txtBootImage.Margin = New System.Windows.Forms.Padding(0, 4, 0, 8)
            Me.txtBootImage.Name = "txtBootImage"
            Me.txtBootImage.Size = New System.Drawing.Size(250, 23)
            Me.txtBootImage.TabIndex = 6
            '
            'sepInstall
            '
            Me.sepInstall.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
            Me.tblBoot.SetColumnSpan(Me.sepInstall, 2)
            Me.sepInstall.Dock = System.Windows.Forms.DockStyle.Fill
            Me.sepInstall.Margin = New System.Windows.Forms.Padding(0, 4, 0, 8)
            Me.sepInstall.Name = "sepInstall"
            Me.sepInstall.Size = New System.Drawing.Size(368, 1)
            Me.sepInstall.TabIndex = 7
            '
            'lblImageGroupCaption
            '
            Me.lblImageGroupCaption.AutoSize = True
            Me.lblImageGroupCaption.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblImageGroupCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblImageGroupCaption.Name = "lblImageGroupCaption"
            Me.lblImageGroupCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblImageGroupCaption.TabIndex = 8
            Me.lblImageGroupCaption.Text = "Image &group:"
            '
            'txtImageGroup
            '
            Me.txtImageGroup.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtImageGroup.BackColor = System.Drawing.Color.White
            Me.txtImageGroup.Margin = New System.Windows.Forms.Padding(0, 4, 0, 4)
            Me.txtImageGroup.Name = "txtImageGroup"
            Me.txtImageGroup.Size = New System.Drawing.Size(250, 23)
            Me.txtImageGroup.TabIndex = 9
            '
            'lblInstallImageCaption
            '
            Me.lblInstallImageCaption.AutoSize = True
            Me.lblInstallImageCaption.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblInstallImageCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblInstallImageCaption.Name = "lblInstallImageCaption"
            Me.lblInstallImageCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblInstallImageCaption.TabIndex = 10
            Me.lblInstallImageCaption.Text = "&Install image:"
            '
            'cboInstallImage
            '
            Me.cboInstallImage.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cboInstallImage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboInstallImage.FormattingEnabled = True
            Me.cboInstallImage.Margin = New System.Windows.Forms.Padding(0, 4, 0, 4)
            Me.cboInstallImage.Name = "cboInstallImage"
            Me.cboInstallImage.Size = New System.Drawing.Size(250, 23)
            Me.cboInstallImage.TabIndex = 11
            '
            'tpUnattend
            '
            Me.tpUnattend.AutoScroll = True
            Me.tpUnattend.BackColor = System.Drawing.Color.White
            Me.tpUnattend.Controls.Add(Me.tblUnattend)
            Me.tpUnattend.Location = New System.Drawing.Point(4, 26)
            Me.tpUnattend.Name = "tpUnattend"
            Me.tpUnattend.Padding = New System.Windows.Forms.Padding(12)
            Me.tpUnattend.Size = New System.Drawing.Size(392, 504)
            Me.tpUnattend.TabIndex = 2
            Me.tpUnattend.Text = "Unattend"
            '
            'tblUnattend
            '
            Me.tblUnattend.AutoSize = True
            Me.tblUnattend.ColumnCount = 2
            Me.tblUnattend.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 128.0!))
            Me.tblUnattend.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tblUnattend.Controls.Add(Me.lblUnattendIntro, 0, 0)
            Me.tblUnattend.Controls.Add(Me.chkUnattend, 0, 1)
            Me.tblUnattend.Controls.Add(Me.lblUnattendFileCaption, 0, 2)
            Me.tblUnattend.Controls.Add(Me.tblUnattendFile, 1, 2)
            Me.tblUnattend.Dock = System.Windows.Forms.DockStyle.Top
            Me.tblUnattend.Location = New System.Drawing.Point(12, 12)
            Me.tblUnattend.Margin = New System.Windows.Forms.Padding(0)
            Me.tblUnattend.Name = "tblUnattend"
            Me.tblUnattend.RowCount = 3
            Me.tblUnattend.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblUnattend.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblUnattend.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblUnattend.Size = New System.Drawing.Size(368, 120)
            Me.tblUnattend.TabIndex = 0
            '
            'lblUnattendIntro
            '
            Me.lblUnattendIntro.AutoSize = True
            Me.tblUnattend.SetColumnSpan(Me.lblUnattendIntro, 2)
            Me.lblUnattendIntro.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblUnattendIntro.Margin = New System.Windows.Forms.Padding(0, 0, 0, 10)
            Me.lblUnattendIntro.MaximumSize = New System.Drawing.Size(368, 0)
            Me.lblUnattendIntro.Name = "lblUnattendIntro"
            Me.lblUnattendIntro.Size = New System.Drawing.Size(360, 30)
            Me.lblUnattendIntro.TabIndex = 0
            Me.lblUnattendIntro.Text = "A device-specific client unattend file answers the Windows Deployment Services client screens for this computer only, in place of the server's file."
            '
            'chkUnattend
            '
            Me.chkUnattend.AutoSize = True
            Me.tblUnattend.SetColumnSpan(Me.chkUnattend, 2)
            Me.chkUnattend.Margin = New System.Windows.Forms.Padding(0, 2, 0, 8)
            Me.chkUnattend.Name = "chkUnattend"
            Me.chkUnattend.Size = New System.Drawing.Size(250, 19)
            Me.chkUnattend.TabIndex = 1
            Me.chkUnattend.Text = "&Use a device-specific WDS client unattend file"
            Me.chkUnattend.UseVisualStyleBackColor = True
            '
            'lblUnattendFileCaption
            '
            Me.lblUnattendFileCaption.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblUnattendFileCaption.AutoSize = True
            Me.lblUnattendFileCaption.Margin = New System.Windows.Forms.Padding(18, 4, 8, 4)
            Me.lblUnattendFileCaption.Name = "lblUnattendFileCaption"
            Me.lblUnattendFileCaption.Size = New System.Drawing.Size(77, 15)
            Me.lblUnattendFileCaption.TabIndex = 2
            Me.lblUnattendFileCaption.Text = "Unattend file:"
            '
            'tblUnattendFile
            '
            Me.tblUnattendFile.AutoSize = True
            Me.tblUnattendFile.ColumnCount = 2
            Me.tblUnattendFile.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tblUnattendFile.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            Me.tblUnattendFile.Controls.Add(Me.txtUnattendFile, 0, 0)
            Me.tblUnattendFile.Controls.Add(Me.btnSelectFile, 1, 0)
            Me.tblUnattendFile.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tblUnattendFile.Margin = New System.Windows.Forms.Padding(0)
            Me.tblUnattendFile.Name = "tblUnattendFile"
            Me.tblUnattendFile.RowCount = 1
            Me.tblUnattendFile.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblUnattendFile.Size = New System.Drawing.Size(252, 32)
            Me.tblUnattendFile.TabIndex = 3
            '
            'txtUnattendFile
            '
            Me.txtUnattendFile.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtUnattendFile.BackColor = System.Drawing.Color.White
            Me.txtUnattendFile.Margin = New System.Windows.Forms.Padding(0, 4, 6, 4)
            Me.txtUnattendFile.Name = "txtUnattendFile"
            Me.txtUnattendFile.ReadOnly = True
            Me.txtUnattendFile.Size = New System.Drawing.Size(152, 23)
            Me.txtUnattendFile.TabIndex = 0
            '
            'btnSelectFile
            '
            Me.btnSelectFile.AutoSize = True
            Me.btnSelectFile.Margin = New System.Windows.Forms.Padding(0, 2, 0, 2)
            Me.btnSelectFile.MinimumSize = New System.Drawing.Size(88, 28)
            Me.btnSelectFile.Name = "btnSelectFile"
            Me.btnSelectFile.Size = New System.Drawing.Size(94, 28)
            Me.btnSelectFile.TabIndex = 1
            Me.btnSelectFile.Text = "Se&lect File..."
            Me.btnSelectFile.UseVisualStyleBackColor = True
            '
            'tpDomain
            '
            Me.tpDomain.AutoScroll = True
            Me.tpDomain.BackColor = System.Drawing.Color.White
            Me.tpDomain.Controls.Add(Me.tblDomain)
            Me.tpDomain.Location = New System.Drawing.Point(4, 26)
            Me.tpDomain.Name = "tpDomain"
            Me.tpDomain.Padding = New System.Windows.Forms.Padding(12)
            Me.tpDomain.Size = New System.Drawing.Size(392, 504)
            Me.tpDomain.TabIndex = 3
            Me.tpDomain.Text = "Join Domain"
            '
            'tblDomain
            '
            Me.tblDomain.AutoSize = True
            Me.tblDomain.ColumnCount = 2
            Me.tblDomain.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 128.0!))
            Me.tblDomain.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tblDomain.Controls.Add(Me.chkJoinDomain, 0, 0)
            Me.tblDomain.Controls.Add(Me.lblDomainCaption, 0, 1)
            Me.tblDomain.Controls.Add(Me.txtDomain, 1, 1)
            Me.tblDomain.Controls.Add(Me.lblOuCaption, 0, 2)
            Me.tblDomain.Controls.Add(Me.txtOrganizationalUnit, 1, 2)
            Me.tblDomain.Controls.Add(Me.lblUserCaption, 0, 3)
            Me.tblDomain.Controls.Add(Me.txtUser, 1, 3)
            Me.tblDomain.Controls.Add(Me.lblJoinRightsCaption, 0, 4)
            Me.tblDomain.Controls.Add(Me.flpJoinRights, 1, 4)
            Me.tblDomain.Controls.Add(Me.sepDirectory, 0, 5)
            Me.tblDomain.Controls.Add(Me.lblSyncCaption, 0, 6)
            Me.tblDomain.Controls.Add(Me.lblSync, 1, 6)
            Me.tblDomain.Controls.Add(Me.lblDnCaption, 0, 7)
            Me.tblDomain.Controls.Add(Me.lblDn, 1, 7)
            Me.tblDomain.Controls.Add(Me.lblDirectoryErrorCaption, 0, 8)
            Me.tblDomain.Controls.Add(Me.lblDirectoryError, 1, 8)
            Me.tblDomain.Dock = System.Windows.Forms.DockStyle.Top
            Me.tblDomain.Location = New System.Drawing.Point(12, 12)
            Me.tblDomain.Margin = New System.Windows.Forms.Padding(0)
            Me.tblDomain.Name = "tblDomain"
            Me.tblDomain.RowCount = 9
            Me.tblDomain.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblDomain.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblDomain.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblDomain.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblDomain.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblDomain.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblDomain.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblDomain.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblDomain.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblDomain.Size = New System.Drawing.Size(368, 290)
            Me.tblDomain.TabIndex = 0
            '
            'chkJoinDomain
            '
            Me.chkJoinDomain.AutoSize = True
            Me.tblDomain.SetColumnSpan(Me.chkJoinDomain, 2)
            Me.chkJoinDomain.Margin = New System.Windows.Forms.Padding(0, 2, 0, 8)
            Me.chkJoinDomain.Name = "chkJoinDomain"
            Me.chkJoinDomain.Size = New System.Drawing.Size(250, 19)
            Me.chkJoinDomain.TabIndex = 0
            Me.chkJoinDomain.Text = "&Join the computer to a domain"
            Me.chkJoinDomain.UseVisualStyleBackColor = True
            '
            'lblDomainCaption
            '
            Me.lblDomainCaption.AutoSize = True
            Me.lblDomainCaption.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblDomainCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblDomainCaption.Name = "lblDomainCaption"
            Me.lblDomainCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblDomainCaption.TabIndex = 1
            Me.lblDomainCaption.Text = "&Domain:"
            '
            'txtDomain
            '
            Me.txtDomain.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtDomain.BackColor = System.Drawing.Color.White
            Me.txtDomain.Margin = New System.Windows.Forms.Padding(0, 4, 0, 4)
            Me.txtDomain.Name = "txtDomain"
            Me.txtDomain.Size = New System.Drawing.Size(250, 23)
            Me.txtDomain.TabIndex = 2
            '
            'lblOuCaption
            '
            Me.lblOuCaption.AutoSize = True
            Me.lblOuCaption.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblOuCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblOuCaption.Name = "lblOuCaption"
            Me.lblOuCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblOuCaption.TabIndex = 3
            Me.lblOuCaption.Text = "&Organizational unit:"
            '
            'txtOrganizationalUnit
            '
            Me.txtOrganizationalUnit.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtOrganizationalUnit.BackColor = System.Drawing.Color.White
            Me.txtOrganizationalUnit.Margin = New System.Windows.Forms.Padding(0, 4, 0, 4)
            Me.txtOrganizationalUnit.Name = "txtOrganizationalUnit"
            Me.txtOrganizationalUnit.Size = New System.Drawing.Size(250, 23)
            Me.txtOrganizationalUnit.TabIndex = 4
            '
            'lblUserCaption
            '
            Me.lblUserCaption.AutoSize = True
            Me.lblUserCaption.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblUserCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblUserCaption.Name = "lblUserCaption"
            Me.lblUserCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblUserCaption.TabIndex = 5
            Me.lblUserCaption.Text = "&User:"
            '
            'txtUser
            '
            Me.txtUser.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtUser.BackColor = System.Drawing.Color.White
            Me.txtUser.Margin = New System.Windows.Forms.Padding(0, 4, 0, 4)
            Me.txtUser.Name = "txtUser"
            Me.txtUser.Size = New System.Drawing.Size(250, 23)
            Me.txtUser.TabIndex = 6
            '
            'lblJoinRightsCaption
            '
            Me.lblJoinRightsCaption.AutoSize = True
            Me.lblJoinRightsCaption.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblJoinRightsCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblJoinRightsCaption.Name = "lblJoinRightsCaption"
            Me.lblJoinRightsCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblJoinRightsCaption.TabIndex = 7
            Me.lblJoinRightsCaption.Text = "Join rights:"
            '
            'flpJoinRights
            '
            Me.flpJoinRights.AutoSize = True
            Me.flpJoinRights.Controls.Add(Me.rbJoinOnly)
            Me.flpJoinRights.Controls.Add(Me.rbFullRights)
            Me.flpJoinRights.Dock = System.Windows.Forms.DockStyle.Fill
            Me.flpJoinRights.Margin = New System.Windows.Forms.Padding(0, 4, 0, 8)
            Me.flpJoinRights.Name = "flpJoinRights"
            Me.flpJoinRights.Size = New System.Drawing.Size(252, 23)
            Me.flpJoinRights.TabIndex = 8
            Me.flpJoinRights.WrapContents = False
            '
            'rbJoinOnly
            '
            Me.rbJoinOnly.AutoSize = True
            Me.rbJoinOnly.Margin = New System.Windows.Forms.Padding(0, 2, 16, 0)
            Me.rbJoinOnly.Name = "rbJoinOnly"
            Me.rbJoinOnly.Size = New System.Drawing.Size(78, 19)
            Me.rbJoinOnly.TabIndex = 0
            Me.rbJoinOnly.TabStop = True
            Me.rbJoinOnly.Text = "Join o&nly"
            Me.rbJoinOnly.UseVisualStyleBackColor = True
            '
            'rbFullRights
            '
            Me.rbFullRights.AutoSize = True
            Me.rbFullRights.Margin = New System.Windows.Forms.Padding(0, 2, 16, 0)
            Me.rbFullRights.Name = "rbFullRights"
            Me.rbFullRights.Size = New System.Drawing.Size(78, 19)
            Me.rbFullRights.TabIndex = 1
            Me.rbFullRights.TabStop = True
            Me.rbFullRights.Text = "&Full"
            Me.rbFullRights.UseVisualStyleBackColor = True
            '
            'sepDirectory
            '
            Me.sepDirectory.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
            Me.tblDomain.SetColumnSpan(Me.sepDirectory, 2)
            Me.sepDirectory.Dock = System.Windows.Forms.DockStyle.Fill
            Me.sepDirectory.Margin = New System.Windows.Forms.Padding(0, 4, 0, 8)
            Me.sepDirectory.Name = "sepDirectory"
            Me.sepDirectory.Size = New System.Drawing.Size(368, 1)
            Me.sepDirectory.TabIndex = 9
            '
            'lblSyncCaption
            '
            Me.lblSyncCaption.AutoSize = True
            Me.lblSyncCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblSyncCaption.Name = "lblSyncCaption"
            Me.lblSyncCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblSyncCaption.TabIndex = 10
            Me.lblSyncCaption.Text = "Directory sync:"
            '
            'lblSync
            '
            Me.lblSync.AutoSize = True
            Me.lblSync.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblSync.Name = "lblSync"
            Me.lblSync.Size = New System.Drawing.Size(60, 15)
            Me.lblSync.TabIndex = 11
            '
            'lblDnCaption
            '
            Me.lblDnCaption.AutoSize = True
            Me.lblDnCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblDnCaption.Name = "lblDnCaption"
            Me.lblDnCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblDnCaption.TabIndex = 12
            Me.lblDnCaption.Text = "Distinguished name:"
            '
            'lblDn
            '
            Me.lblDn.AutoSize = True
            Me.lblDn.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblDn.MaximumSize = New System.Drawing.Size(240, 0)
            Me.lblDn.Name = "lblDn"
            Me.lblDn.Size = New System.Drawing.Size(60, 15)
            Me.lblDn.TabIndex = 13
            '
            'lblDirectoryErrorCaption
            '
            Me.lblDirectoryErrorCaption.AutoSize = True
            Me.lblDirectoryErrorCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblDirectoryErrorCaption.Name = "lblDirectoryErrorCaption"
            Me.lblDirectoryErrorCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblDirectoryErrorCaption.TabIndex = 14
            Me.lblDirectoryErrorCaption.Text = "Directory error:"
            '
            'lblDirectoryError
            '
            Me.lblDirectoryError.AutoSize = True
            Me.lblDirectoryError.ForeColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(28, Byte), Integer))
            Me.lblDirectoryError.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblDirectoryError.MaximumSize = New System.Drawing.Size(240, 0)
            Me.lblDirectoryError.Name = "lblDirectoryError"
            Me.lblDirectoryError.Size = New System.Drawing.Size(60, 15)
            Me.lblDirectoryError.TabIndex = 15
            '
            'tpAllSettings
            '
            Me.tpAllSettings.BackColor = System.Drawing.Color.White
            Me.tpAllSettings.Controls.Add(Me.pgSettings)
            Me.tpAllSettings.Controls.Add(Me.pnlJson)
            Me.tpAllSettings.Location = New System.Drawing.Point(4, 26)
            Me.tpAllSettings.Name = "tpAllSettings"
            Me.tpAllSettings.Padding = New System.Windows.Forms.Padding(8)
            Me.tpAllSettings.Size = New System.Drawing.Size(392, 504)
            Me.tpAllSettings.TabIndex = 4
            Me.tpAllSettings.Text = "All settings"
            '
            'pgSettings
            '
            Me.pgSettings.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pgSettings.HelpVisible = False
            Me.pgSettings.Location = New System.Drawing.Point(8, 8)
            Me.pgSettings.Name = "pgSettings"
            Me.pgSettings.PropertySort = System.Windows.Forms.PropertySort.Alphabetical
            Me.pgSettings.Size = New System.Drawing.Size(376, 488)
            Me.pgSettings.TabIndex = 0
            Me.pgSettings.ToolbarVisible = False
            '
            'pnlJson
            '
            Me.pnlJson.AutoSize = True
            Me.pnlJson.Controls.Add(Me.btnCopyJson)
            Me.pnlJson.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.pnlJson.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
            Me.pnlJson.Location = New System.Drawing.Point(8, 460)
            Me.pnlJson.Name = "pnlJson"
            Me.pnlJson.Padding = New System.Windows.Forms.Padding(0, 8, 0, 0)
            Me.pnlJson.Size = New System.Drawing.Size(376, 36)
            Me.pnlJson.TabIndex = 1
            Me.pnlJson.WrapContents = False
            '
            'btnCopyJson
            '
            Me.btnCopyJson.AutoSize = True
            Me.btnCopyJson.Margin = New System.Windows.Forms.Padding(0)
            Me.btnCopyJson.MinimumSize = New System.Drawing.Size(88, 28)
            Me.btnCopyJson.Name = "btnCopyJson"
            Me.btnCopyJson.Size = New System.Drawing.Size(88, 28)
            Me.btnCopyJson.TabIndex = 0
            Me.btnCopyJson.Text = "Copy JSON"
            Me.btnCopyJson.UseVisualStyleBackColor = True
            '
            'lblError
            '
            Me.lblError.AutoSize = True
            Me.lblError.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.lblError.ForeColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(28, Byte), Integer))
            Me.lblError.MaximumSize = New System.Drawing.Size(424, 0)
            Me.lblError.Name = "lblError"
            Me.lblError.Padding = New System.Windows.Forms.Padding(12, 6, 12, 0)
            Me.lblError.Size = New System.Drawing.Size(24, 21)
            Me.lblError.TabIndex = 1
            Me.lblError.Visible = False
            '
            'pnlButtons
            '
            Me.pnlButtons.AutoSize = True
            Me.pnlButtons.Controls.Add(Me.btnApply)
            Me.pnlButtons.Controls.Add(Me.btnCancel)
            Me.pnlButtons.Controls.Add(Me.btnOk)
            Me.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.pnlButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
            Me.pnlButtons.Location = New System.Drawing.Point(0, 546)
            Me.pnlButtons.Name = "pnlButtons"
            Me.pnlButtons.Padding = New System.Windows.Forms.Padding(12, 10, 12, 12)
            Me.pnlButtons.Size = New System.Drawing.Size(424, 56)
            Me.pnlButtons.TabIndex = 2
            '
            'btnApply
            '
            Me.btnApply.AutoSize = True
            Me.btnApply.Enabled = False
            Me.btnApply.MinimumSize = New System.Drawing.Size(88, 28)
            Me.btnApply.Name = "btnApply"
            Me.btnApply.Size = New System.Drawing.Size(88, 28)
            Me.btnApply.TabIndex = 2
            Me.btnApply.Text = "&Apply"
            Me.btnApply.UseVisualStyleBackColor = True
            '
            'btnCancel
            '
            Me.btnCancel.AutoSize = True
            Me.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
            Me.btnCancel.MinimumSize = New System.Drawing.Size(88, 28)
            Me.btnCancel.Name = "btnCancel"
            Me.btnCancel.Size = New System.Drawing.Size(88, 28)
            Me.btnCancel.TabIndex = 1
            Me.btnCancel.Text = "Cancel"
            Me.btnCancel.UseVisualStyleBackColor = True
            '
            'btnOk
            '
            Me.btnOk.AutoSize = True
            Me.btnOk.MinimumSize = New System.Drawing.Size(88, 28)
            Me.btnOk.Name = "btnOk"
            Me.btnOk.Size = New System.Drawing.Size(88, 28)
            Me.btnOk.TabIndex = 0
            Me.btnOk.Text = "OK"
            Me.btnOk.UseVisualStyleBackColor = True
            '
            'ComputerPropertiesDialog
            '
            Me.AcceptButton = Me.btnOk
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.CancelButton = Me.btnCancel
            Me.ClientSize = New System.Drawing.Size(424, 602)
            Me.Controls.Add(Me.pnlBody)
            Me.Controls.Add(Me.lblError)
            Me.Controls.Add(Me.pnlButtons)
            Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "ComputerPropertiesDialog"
            Me.ShowIcon = False
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
            Me.Text = "Computer Properties"
            Me.pnlBody.ResumeLayout(False)
            Me.tabProperties.ResumeLayout(False)
            Me.tpGeneral.ResumeLayout(False)
            Me.tpGeneral.PerformLayout()
            Me.tblGeneral.ResumeLayout(False)
            Me.tblGeneral.PerformLayout()
            Me.tpBoot.ResumeLayout(False)
            Me.tpBoot.PerformLayout()
            Me.tblBoot.ResumeLayout(False)
            Me.tblBoot.PerformLayout()
            Me.tpUnattend.ResumeLayout(False)
            Me.tpUnattend.PerformLayout()
            Me.tblUnattend.ResumeLayout(False)
            Me.tblUnattend.PerformLayout()
            Me.tblUnattendFile.ResumeLayout(False)
            Me.tblUnattendFile.PerformLayout()
            Me.tpDomain.ResumeLayout(False)
            Me.tpDomain.PerformLayout()
            Me.tblDomain.ResumeLayout(False)
            Me.tblDomain.PerformLayout()
            Me.flpJoinRights.ResumeLayout(False)
            Me.flpJoinRights.PerformLayout()
            Me.tpAllSettings.ResumeLayout(False)
            Me.tpAllSettings.PerformLayout()
            Me.pnlJson.ResumeLayout(False)
            Me.pnlJson.PerformLayout()
            Me.pnlButtons.ResumeLayout(False)
            Me.pnlButtons.PerformLayout()
            CType(Me.picComputer, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents pnlBody As SdsManager.ThemedPanel
        Friend WithEvents tabProperties As SdsManager.ThemedTabControl
        Friend WithEvents tpGeneral As SdsManager.ThemedTabPage
        Friend WithEvents tblGeneral As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents picComputer As SdsManager.ThemedPictureBox
        Friend WithEvents txtName As SdsManager.ThemedTextBox
        Friend WithEvents sepName As SdsManager.ThemedPanel
        Friend WithEvents lblMacCaption As SdsManager.ThemedLabel
        Friend WithEvents txtMac As SdsManager.ThemedTextBox
        Friend WithEvents lblGuidCaption As SdsManager.ThemedLabel
        Friend WithEvents txtGuid As SdsManager.ThemedTextBox
        Friend WithEvents lblArchitectureCaption As SdsManager.ThemedLabel
        Friend WithEvents cboArchitecture As SdsManager.ThemedComboBox
        Friend WithEvents lblDescriptionCaption As SdsManager.ThemedLabel
        Friend WithEvents txtDescription As SdsManager.ThemedTextBox
        Friend WithEvents sepOrigin As SdsManager.ThemedPanel
        Friend WithEvents lblOriginCaption As SdsManager.ThemedLabel
        Friend WithEvents lblOrigin As SdsManager.ThemedLabel
        Friend WithEvents lblLastSeenCaption As SdsManager.ThemedLabel
        Friend WithEvents lblLastSeen As SdsManager.ThemedLabel
        Friend WithEvents sepDates As SdsManager.ThemedPanel
        Friend WithEvents lblCreatedCaption As SdsManager.ThemedLabel
        Friend WithEvents lblCreated As SdsManager.ThemedLabel
        Friend WithEvents lblModifiedCaption As SdsManager.ThemedLabel
        Friend WithEvents lblModified As SdsManager.ThemedLabel
        Friend WithEvents tpBoot As SdsManager.ThemedTabPage
        Friend WithEvents tblBoot As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents lblBootIntro As SdsManager.ThemedLabel
        Friend WithEvents lblReferralCaption As SdsManager.ThemedLabel
        Friend WithEvents txtReferralServer As SdsManager.ThemedTextBox
        Friend WithEvents lblBootProgramCaption As SdsManager.ThemedLabel
        Friend WithEvents txtBootProgram As SdsManager.ThemedTextBox
        Friend WithEvents lblBootImageCaption As SdsManager.ThemedLabel
        Friend WithEvents txtBootImage As SdsManager.ThemedTextBox
        Friend WithEvents sepInstall As SdsManager.ThemedPanel
        Friend WithEvents lblImageGroupCaption As SdsManager.ThemedLabel
        Friend WithEvents txtImageGroup As SdsManager.ThemedTextBox
        Friend WithEvents lblInstallImageCaption As SdsManager.ThemedLabel
        Friend WithEvents cboInstallImage As SdsManager.ThemedComboBox
        Friend WithEvents tpUnattend As SdsManager.ThemedTabPage
        Friend WithEvents tblUnattend As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents lblUnattendIntro As SdsManager.ThemedLabel
        Friend WithEvents chkUnattend As SdsManager.ThemedCheckBox
        Friend WithEvents lblUnattendFileCaption As SdsManager.ThemedLabel
        Friend WithEvents tblUnattendFile As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents txtUnattendFile As SdsManager.ThemedTextBox
        Friend WithEvents btnSelectFile As SdsManager.ThemedButton
        Friend WithEvents tpDomain As SdsManager.ThemedTabPage
        Friend WithEvents tblDomain As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents chkJoinDomain As SdsManager.ThemedCheckBox
        Friend WithEvents lblDomainCaption As SdsManager.ThemedLabel
        Friend WithEvents txtDomain As SdsManager.ThemedTextBox
        Friend WithEvents lblOuCaption As SdsManager.ThemedLabel
        Friend WithEvents txtOrganizationalUnit As SdsManager.ThemedTextBox
        Friend WithEvents lblUserCaption As SdsManager.ThemedLabel
        Friend WithEvents txtUser As SdsManager.ThemedTextBox
        Friend WithEvents lblJoinRightsCaption As SdsManager.ThemedLabel
        Friend WithEvents flpJoinRights As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents rbJoinOnly As SdsManager.ThemedRadioButton
        Friend WithEvents rbFullRights As SdsManager.ThemedRadioButton
        Friend WithEvents sepDirectory As SdsManager.ThemedPanel
        Friend WithEvents lblSyncCaption As SdsManager.ThemedLabel
        Friend WithEvents lblSync As SdsManager.ThemedLabel
        Friend WithEvents lblDnCaption As SdsManager.ThemedLabel
        Friend WithEvents lblDn As SdsManager.ThemedLabel
        Friend WithEvents lblDirectoryErrorCaption As SdsManager.ThemedLabel
        Friend WithEvents lblDirectoryError As SdsManager.ThemedLabel
        Friend WithEvents tpAllSettings As SdsManager.ThemedTabPage
        Friend WithEvents pgSettings As System.Windows.Forms.PropertyGrid
        Friend WithEvents pnlJson As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnCopyJson As SdsManager.ThemedButton
        Friend WithEvents lblError As SdsManager.ThemedLabel
        Friend WithEvents pnlButtons As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnApply As SdsManager.ThemedButton
        Friend WithEvents btnCancel As SdsManager.ThemedButton
        Friend WithEvents btnOk As SdsManager.ThemedButton

    End Class

End Namespace
