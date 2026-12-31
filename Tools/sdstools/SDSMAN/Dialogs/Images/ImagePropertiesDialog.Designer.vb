Namespace Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class ImagePropertiesDialog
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
            Me.picImage = New SdsManager.ThemedPictureBox()
            Me.txtName = New SdsManager.ThemedTextBox()
            Me.sepIdentity = New SdsManager.ThemedPanel()
            Me.lblImageTypeCaption = New SdsManager.ThemedLabel()
            Me.lblImageType = New SdsManager.ThemedLabel()
            Me.lblStateCaption = New SdsManager.ThemedLabel()
            Me.lblState = New SdsManager.ThemedLabel()
            Me.lblArchitectureCaption = New SdsManager.ThemedLabel()
            Me.lblArchitecture = New SdsManager.ThemedLabel()
            Me.lblDescriptionCaption = New SdsManager.ThemedLabel()
            Me.txtDescription = New SdsManager.ThemedTextBox()
            Me.lblPriorityCaption = New SdsManager.ThemedLabel()
            Me.txtPriority = New SdsManager.ThemedTextBox()
            Me.sepFile = New SdsManager.ThemedPanel()
            Me.lblGroupCaption = New SdsManager.ThemedLabel()
            Me.lblGroup = New SdsManager.ThemedLabel()
            Me.lblFormatCaption = New SdsManager.ThemedLabel()
            Me.lblFormat = New SdsManager.ThemedLabel()
            Me.lblFileNameCaption = New SdsManager.ThemedLabel()
            Me.lblFileName = New SdsManager.ThemedLabel()
            Me.lblSizeCaption = New SdsManager.ThemedLabel()
            Me.lblSize = New SdsManager.ThemedLabel()
            Me.sepDates = New SdsManager.ThemedPanel()
            Me.lblCreatedCaption = New SdsManager.ThemedLabel()
            Me.lblCreated = New SdsManager.ThemedLabel()
            Me.lblModifiedCaption = New SdsManager.ThemedLabel()
            Me.lblModified = New SdsManager.ThemedLabel()
            Me.sepHal = New SdsManager.ThemedPanel()
            Me.lblHalCaption = New SdsManager.ThemedLabel()
            Me.lblHal = New SdsManager.ThemedLabel()
            Me.sepUnattend = New SdsManager.ThemedPanel()
            Me.chkUnattend = New SdsManager.ThemedCheckBox()
            Me.lblUnattendFileCaption = New SdsManager.ThemedLabel()
            Me.tblUnattendFile = New SdsManager.ThemedTableLayoutPanel()
            Me.txtUnattendFile = New SdsManager.ThemedTextBox()
            Me.btnSelectFile = New SdsManager.ThemedButton()
            Me.tpFilters = New SdsManager.ThemedTabPage()
            Me.tblFilters = New SdsManager.ThemedTableLayoutPanel()
            Me.lblFiltersIntro = New SdsManager.ThemedLabel()
            Me.lvFilters = New SdsManager.ThemedListView()
            Me.colFilterType = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
            Me.colFilterOperator = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
            Me.colFilterValue = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
            Me.flpFilterButtons = New SdsManager.ThemedFlowLayoutPanel()
            Me.btnRemoveFilter = New SdsManager.ThemedButton()
            Me.btnEditFilter = New SdsManager.ThemedButton()
            Me.btnAddFilter = New SdsManager.ThemedButton()
            Me.lblFiltersStatus = New SdsManager.ThemedLabel()
            Me.tpPermissions = New SdsManager.ThemedTabPage()
            Me.tblPermissions = New SdsManager.ThemedTableLayoutPanel()
            Me.lblIdentities = New SdsManager.ThemedLabel()
            Me.lvIdentities = New SdsManager.ThemedListView()
            Me.colIdentity = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
            Me.flpIdentityButtons = New SdsManager.ThemedFlowLayoutPanel()
            Me.btnRemoveIdentity = New SdsManager.ThemedButton()
            Me.btnAddIdentity = New SdsManager.ThemedButton()
            Me.txtNewIdentity = New SdsManager.ThemedTextBox()
            Me.lblPermissionsFor = New SdsManager.ThemedLabel()
            Me.grdPermissions = New System.Windows.Forms.DataGridView()
            Me.colPermission = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colAllow = New System.Windows.Forms.DataGridViewCheckBoxColumn()
            Me.colDeny = New System.Windows.Forms.DataGridViewCheckBoxColumn()
            Me.chkInherit = New SdsManager.ThemedCheckBox()
            Me.lblPermissionsStatus = New SdsManager.ThemedLabel()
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
            CType(Me.picImage, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tblUnattendFile.SuspendLayout()
            Me.tpFilters.SuspendLayout()
            Me.tblFilters.SuspendLayout()
            Me.flpFilterButtons.SuspendLayout()
            Me.tpPermissions.SuspendLayout()
            Me.tblPermissions.SuspendLayout()
            Me.flpIdentityButtons.SuspendLayout()
            CType(Me.grdPermissions, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tpAllSettings.SuspendLayout()
            Me.pnlJson.SuspendLayout()
            Me.pnlButtons.SuspendLayout()
            Me.SuspendLayout()
            '
            'pnlBody
            '
            Me.pnlBody.Controls.Add(Me.tabProperties)
            Me.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlBody.Location = New System.Drawing.Point(0, 0)
            Me.pnlBody.Name = "pnlBody"
            Me.pnlBody.Padding = New System.Windows.Forms.Padding(12, 12, 12, 0)
            Me.pnlBody.Size = New System.Drawing.Size(440, 585)
            Me.pnlBody.TabIndex = 0
            '
            'tabProperties
            '
            Me.tabProperties.Controls.Add(Me.tpGeneral)
            Me.tabProperties.Controls.Add(Me.tpFilters)
            Me.tabProperties.Controls.Add(Me.tpPermissions)
            Me.tabProperties.Controls.Add(Me.tpAllSettings)
            Me.tabProperties.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabProperties.Location = New System.Drawing.Point(12, 12)
            Me.tabProperties.Name = "tabProperties"
            Me.tabProperties.Padding = New System.Drawing.Point(8, 4)
            Me.tabProperties.SelectedIndex = 0
            Me.tabProperties.Size = New System.Drawing.Size(416, 573)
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
            Me.tpGeneral.Size = New System.Drawing.Size(408, 543)
            Me.tpGeneral.TabIndex = 0
            Me.tpGeneral.Text = "General"
            '
            'tblGeneral
            '
            Me.tblGeneral.AutoSize = True
            Me.tblGeneral.ColumnCount = 2
            Me.tblGeneral.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 116.0!))
            Me.tblGeneral.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tblGeneral.Controls.Add(Me.picImage, 0, 0)
            Me.tblGeneral.Controls.Add(Me.txtName, 1, 0)
            Me.tblGeneral.Controls.Add(Me.sepIdentity, 0, 1)
            Me.tblGeneral.Controls.Add(Me.lblImageTypeCaption, 0, 2)
            Me.tblGeneral.Controls.Add(Me.lblImageType, 1, 2)
            Me.tblGeneral.Controls.Add(Me.lblStateCaption, 0, 3)
            Me.tblGeneral.Controls.Add(Me.lblState, 1, 3)
            Me.tblGeneral.Controls.Add(Me.lblArchitectureCaption, 0, 4)
            Me.tblGeneral.Controls.Add(Me.lblArchitecture, 1, 4)
            Me.tblGeneral.Controls.Add(Me.lblDescriptionCaption, 0, 5)
            Me.tblGeneral.Controls.Add(Me.txtDescription, 1, 5)
            Me.tblGeneral.Controls.Add(Me.lblPriorityCaption, 0, 6)
            Me.tblGeneral.Controls.Add(Me.txtPriority, 1, 6)
            Me.tblGeneral.Controls.Add(Me.sepFile, 0, 7)
            Me.tblGeneral.Controls.Add(Me.lblGroupCaption, 0, 8)
            Me.tblGeneral.Controls.Add(Me.lblGroup, 1, 8)
            Me.tblGeneral.Controls.Add(Me.lblFormatCaption, 0, 9)
            Me.tblGeneral.Controls.Add(Me.lblFormat, 1, 9)
            Me.tblGeneral.Controls.Add(Me.lblFileNameCaption, 0, 10)
            Me.tblGeneral.Controls.Add(Me.lblFileName, 1, 10)
            Me.tblGeneral.Controls.Add(Me.lblSizeCaption, 0, 11)
            Me.tblGeneral.Controls.Add(Me.lblSize, 1, 11)
            Me.tblGeneral.Controls.Add(Me.sepDates, 0, 12)
            Me.tblGeneral.Controls.Add(Me.lblCreatedCaption, 0, 13)
            Me.tblGeneral.Controls.Add(Me.lblCreated, 1, 13)
            Me.tblGeneral.Controls.Add(Me.lblModifiedCaption, 0, 14)
            Me.tblGeneral.Controls.Add(Me.lblModified, 1, 14)
            Me.tblGeneral.Controls.Add(Me.sepHal, 0, 15)
            Me.tblGeneral.Controls.Add(Me.lblHalCaption, 0, 16)
            Me.tblGeneral.Controls.Add(Me.lblHal, 1, 16)
            Me.tblGeneral.Controls.Add(Me.sepUnattend, 0, 17)
            Me.tblGeneral.Controls.Add(Me.chkUnattend, 0, 18)
            Me.tblGeneral.Controls.Add(Me.lblUnattendFileCaption, 0, 19)
            Me.tblGeneral.Controls.Add(Me.tblUnattendFile, 1, 19)
            Me.tblGeneral.Dock = System.Windows.Forms.DockStyle.Top
            Me.tblGeneral.Location = New System.Drawing.Point(12, 12)
            Me.tblGeneral.Margin = New System.Windows.Forms.Padding(0)
            Me.tblGeneral.Name = "tblGeneral"
            Me.tblGeneral.RowCount = 20
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblGeneral.Size = New System.Drawing.Size(384, 484)
            Me.tblGeneral.TabIndex = 0
            '
            'picImage
            '
            Me.picImage.Location = New System.Drawing.Point(4, 4)
            Me.picImage.Margin = New System.Windows.Forms.Padding(4, 4, 8, 8)
            Me.picImage.Name = "picImage"
            Me.picImage.Size = New System.Drawing.Size(32, 32)
            Me.picImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage
            Me.picImage.TabIndex = 0
            Me.picImage.TabStop = False
            '
            'txtName
            '
            Me.txtName.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtName.BackColor = System.Drawing.Color.White
            Me.txtName.Location = New System.Drawing.Point(116, 8)
            Me.txtName.Margin = New System.Windows.Forms.Padding(0, 4, 0, 8)
            Me.txtName.Name = "txtName"
            Me.txtName.Size = New System.Drawing.Size(268, 23)
            Me.txtName.TabIndex = 1
            '
            'sepIdentity
            '
            Me.sepIdentity.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
            Me.tblGeneral.SetColumnSpan(Me.sepIdentity, 2)
            Me.sepIdentity.Dock = System.Windows.Forms.DockStyle.Fill
            Me.sepIdentity.Location = New System.Drawing.Point(0, 48)
            Me.sepIdentity.Margin = New System.Windows.Forms.Padding(0, 4, 0, 8)
            Me.sepIdentity.Name = "sepIdentity"
            Me.sepIdentity.Size = New System.Drawing.Size(384, 1)
            Me.sepIdentity.TabIndex = 2
            '
            'lblImageTypeCaption
            '
            Me.lblImageTypeCaption.AutoSize = True
            Me.lblImageTypeCaption.Location = New System.Drawing.Point(0, 61)
            Me.lblImageTypeCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblImageTypeCaption.Name = "lblImageTypeCaption"
            Me.lblImageTypeCaption.Size = New System.Drawing.Size(69, 15)
            Me.lblImageTypeCaption.TabIndex = 3
            Me.lblImageTypeCaption.Text = "Image type:"
            '
            'lblImageType
            '
            Me.lblImageType.AutoSize = True
            Me.lblImageType.Location = New System.Drawing.Point(116, 61)
            Me.lblImageType.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblImageType.Name = "lblImageType"
            Me.lblImageType.Size = New System.Drawing.Size(74, 15)
            Me.lblImageType.TabIndex = 4
            Me.lblImageType.Text = "Install Image"
            '
            'lblStateCaption
            '
            Me.lblStateCaption.AutoSize = True
            Me.lblStateCaption.Location = New System.Drawing.Point(0, 86)
            Me.lblStateCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblStateCaption.Name = "lblStateCaption"
            Me.lblStateCaption.Size = New System.Drawing.Size(36, 15)
            Me.lblStateCaption.TabIndex = 5
            Me.lblStateCaption.Text = "State:"
            '
            'lblState
            '
            Me.lblState.AutoSize = True
            Me.lblState.Location = New System.Drawing.Point(116, 86)
            Me.lblState.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblState.Name = "lblState"
            Me.lblState.Size = New System.Drawing.Size(0, 15)
            Me.lblState.TabIndex = 6
            '
            'lblArchitectureCaption
            '
            Me.lblArchitectureCaption.AutoSize = True
            Me.lblArchitectureCaption.Location = New System.Drawing.Point(0, 111)
            Me.lblArchitectureCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblArchitectureCaption.Name = "lblArchitectureCaption"
            Me.lblArchitectureCaption.Size = New System.Drawing.Size(75, 15)
            Me.lblArchitectureCaption.TabIndex = 7
            Me.lblArchitectureCaption.Text = "Architecture:"
            '
            'lblArchitecture
            '
            Me.lblArchitecture.AutoSize = True
            Me.lblArchitecture.Location = New System.Drawing.Point(116, 111)
            Me.lblArchitecture.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblArchitecture.Name = "lblArchitecture"
            Me.lblArchitecture.Size = New System.Drawing.Size(0, 15)
            Me.lblArchitecture.TabIndex = 8
            '
            'lblDescriptionCaption
            '
            Me.lblDescriptionCaption.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblDescriptionCaption.AutoSize = True
            Me.lblDescriptionCaption.Location = New System.Drawing.Point(0, 140)
            Me.lblDescriptionCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 4)
            Me.lblDescriptionCaption.Name = "lblDescriptionCaption"
            Me.lblDescriptionCaption.Size = New System.Drawing.Size(70, 15)
            Me.lblDescriptionCaption.TabIndex = 9
            Me.lblDescriptionCaption.Text = "&Description:"
            '
            'txtDescription
            '
            Me.txtDescription.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtDescription.BackColor = System.Drawing.Color.White
            Me.txtDescription.Location = New System.Drawing.Point(116, 136)
            Me.txtDescription.Margin = New System.Windows.Forms.Padding(0, 4, 0, 4)
            Me.txtDescription.Name = "txtDescription"
            Me.txtDescription.Size = New System.Drawing.Size(268, 23)
            Me.txtDescription.TabIndex = 10
            '
            'lblPriorityCaption
            '
            Me.lblPriorityCaption.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblPriorityCaption.AutoSize = True
            Me.lblPriorityCaption.Location = New System.Drawing.Point(0, 173)
            Me.lblPriorityCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 4)
            Me.lblPriorityCaption.Name = "lblPriorityCaption"
            Me.lblPriorityCaption.Size = New System.Drawing.Size(48, 15)
            Me.lblPriorityCaption.TabIndex = 11
            Me.lblPriorityCaption.Text = "&Priority:"
            '
            'txtPriority
            '
            Me.txtPriority.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtPriority.BackColor = System.Drawing.Color.White
            Me.txtPriority.Location = New System.Drawing.Point(116, 167)
            Me.txtPriority.Margin = New System.Windows.Forms.Padding(0, 4, 0, 8)
            Me.txtPriority.Name = "txtPriority"
            Me.txtPriority.Size = New System.Drawing.Size(268, 23)
            Me.txtPriority.TabIndex = 12
            '
            'sepFile
            '
            Me.sepFile.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
            Me.tblGeneral.SetColumnSpan(Me.sepFile, 2)
            Me.sepFile.Dock = System.Windows.Forms.DockStyle.Fill
            Me.sepFile.Location = New System.Drawing.Point(0, 202)
            Me.sepFile.Margin = New System.Windows.Forms.Padding(0, 4, 0, 8)
            Me.sepFile.Name = "sepFile"
            Me.sepFile.Size = New System.Drawing.Size(384, 1)
            Me.sepFile.TabIndex = 13
            '
            'lblGroupCaption
            '
            Me.lblGroupCaption.AutoSize = True
            Me.lblGroupCaption.Location = New System.Drawing.Point(0, 215)
            Me.lblGroupCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblGroupCaption.Name = "lblGroupCaption"
            Me.lblGroupCaption.Size = New System.Drawing.Size(78, 15)
            Me.lblGroupCaption.TabIndex = 14
            Me.lblGroupCaption.Text = "Image group:"
            '
            'lblGroup
            '
            Me.lblGroup.AutoSize = True
            Me.lblGroup.Location = New System.Drawing.Point(116, 215)
            Me.lblGroup.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblGroup.Name = "lblGroup"
            Me.lblGroup.Size = New System.Drawing.Size(0, 15)
            Me.lblGroup.TabIndex = 15
            '
            'lblFormatCaption
            '
            Me.lblFormatCaption.AutoSize = True
            Me.lblFormatCaption.Location = New System.Drawing.Point(0, 240)
            Me.lblFormatCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblFormatCaption.Name = "lblFormatCaption"
            Me.lblFormatCaption.Size = New System.Drawing.Size(82, 15)
            Me.lblFormatCaption.TabIndex = 16
            Me.lblFormatCaption.Text = "Image format:"
            '
            'lblFormat
            '
            Me.lblFormat.AutoSize = True
            Me.lblFormat.Location = New System.Drawing.Point(116, 240)
            Me.lblFormat.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblFormat.Name = "lblFormat"
            Me.lblFormat.Size = New System.Drawing.Size(32, 15)
            Me.lblFormat.TabIndex = 17
            Me.lblFormat.Text = "WIM"
            '
            'lblFileNameCaption
            '
            Me.lblFileNameCaption.AutoSize = True
            Me.lblFileNameCaption.Location = New System.Drawing.Point(0, 265)
            Me.lblFileNameCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblFileNameCaption.Name = "lblFileNameCaption"
            Me.lblFileNameCaption.Size = New System.Drawing.Size(61, 15)
            Me.lblFileNameCaption.TabIndex = 18
            Me.lblFileNameCaption.Text = "File name:"
            '
            'lblFileName
            '
            Me.lblFileName.AutoSize = True
            Me.lblFileName.Location = New System.Drawing.Point(116, 265)
            Me.lblFileName.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblFileName.Name = "lblFileName"
            Me.lblFileName.Size = New System.Drawing.Size(0, 15)
            Me.lblFileName.TabIndex = 19
            '
            'lblSizeCaption
            '
            Me.lblSizeCaption.AutoSize = True
            Me.lblSizeCaption.Location = New System.Drawing.Point(0, 290)
            Me.lblSizeCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblSizeCaption.Name = "lblSizeCaption"
            Me.lblSizeCaption.Size = New System.Drawing.Size(83, 15)
            Me.lblSizeCaption.TabIndex = 20
            Me.lblSizeCaption.Text = "Expanded size:"
            '
            'lblSize
            '
            Me.lblSize.AutoSize = True
            Me.lblSize.Location = New System.Drawing.Point(116, 290)
            Me.lblSize.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblSize.Name = "lblSize"
            Me.lblSize.Size = New System.Drawing.Size(0, 15)
            Me.lblSize.TabIndex = 21
            '
            'sepDates
            '
            Me.sepDates.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
            Me.tblGeneral.SetColumnSpan(Me.sepDates, 2)
            Me.sepDates.Dock = System.Windows.Forms.DockStyle.Fill
            Me.sepDates.Location = New System.Drawing.Point(0, 315)
            Me.sepDates.Margin = New System.Windows.Forms.Padding(0, 4, 0, 8)
            Me.sepDates.Name = "sepDates"
            Me.sepDates.Size = New System.Drawing.Size(384, 1)
            Me.sepDates.TabIndex = 22
            '
            'lblCreatedCaption
            '
            Me.lblCreatedCaption.AutoSize = True
            Me.lblCreatedCaption.Location = New System.Drawing.Point(0, 328)
            Me.lblCreatedCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblCreatedCaption.Name = "lblCreatedCaption"
            Me.lblCreatedCaption.Size = New System.Drawing.Size(51, 15)
            Me.lblCreatedCaption.TabIndex = 23
            Me.lblCreatedCaption.Text = "Created:"
            '
            'lblCreated
            '
            Me.lblCreated.AutoSize = True
            Me.lblCreated.Location = New System.Drawing.Point(116, 328)
            Me.lblCreated.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblCreated.Name = "lblCreated"
            Me.lblCreated.Size = New System.Drawing.Size(0, 15)
            Me.lblCreated.TabIndex = 24
            '
            'lblModifiedCaption
            '
            Me.lblModifiedCaption.AutoSize = True
            Me.lblModifiedCaption.Location = New System.Drawing.Point(0, 353)
            Me.lblModifiedCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblModifiedCaption.Name = "lblModifiedCaption"
            Me.lblModifiedCaption.Size = New System.Drawing.Size(58, 15)
            Me.lblModifiedCaption.TabIndex = 25
            Me.lblModifiedCaption.Text = "Modified:"
            '
            'lblModified
            '
            Me.lblModified.AutoSize = True
            Me.lblModified.Location = New System.Drawing.Point(116, 353)
            Me.lblModified.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblModified.Name = "lblModified"
            Me.lblModified.Size = New System.Drawing.Size(0, 15)
            Me.lblModified.TabIndex = 26
            '
            'sepHal
            '
            Me.sepHal.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
            Me.tblGeneral.SetColumnSpan(Me.sepHal, 2)
            Me.sepHal.Dock = System.Windows.Forms.DockStyle.Fill
            Me.sepHal.Location = New System.Drawing.Point(0, 378)
            Me.sepHal.Margin = New System.Windows.Forms.Padding(0, 4, 0, 8)
            Me.sepHal.Name = "sepHal"
            Me.sepHal.Size = New System.Drawing.Size(384, 1)
            Me.sepHal.TabIndex = 27
            '
            'lblHalCaption
            '
            Me.lblHalCaption.AutoSize = True
            Me.lblHalCaption.Location = New System.Drawing.Point(0, 391)
            Me.lblHalCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblHalCaption.Name = "lblHalCaption"
            Me.lblHalCaption.Size = New System.Drawing.Size(59, 15)
            Me.lblHalCaption.TabIndex = 28
            Me.lblHalCaption.Text = "HAL type:"
            '
            'lblHal
            '
            Me.lblHal.AutoSize = True
            Me.lblHal.Location = New System.Drawing.Point(116, 391)
            Me.lblHal.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblHal.Name = "lblHal"
            Me.lblHal.Size = New System.Drawing.Size(0, 15)
            Me.lblHal.TabIndex = 29
            '
            'sepUnattend
            '
            Me.sepUnattend.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
            Me.tblGeneral.SetColumnSpan(Me.sepUnattend, 2)
            Me.sepUnattend.Dock = System.Windows.Forms.DockStyle.Fill
            Me.sepUnattend.Location = New System.Drawing.Point(0, 416)
            Me.sepUnattend.Margin = New System.Windows.Forms.Padding(0, 4, 0, 8)
            Me.sepUnattend.Name = "sepUnattend"
            Me.sepUnattend.Size = New System.Drawing.Size(384, 1)
            Me.sepUnattend.TabIndex = 30
            '
            'chkUnattend
            '
            Me.chkUnattend.AutoSize = True
            Me.tblGeneral.SetColumnSpan(Me.chkUnattend, 2)
            Me.chkUnattend.Location = New System.Drawing.Point(0, 427)
            Me.chkUnattend.Margin = New System.Windows.Forms.Padding(0, 2, 0, 6)
            Me.chkUnattend.Name = "chkUnattend"
            Me.chkUnattend.Size = New System.Drawing.Size(251, 19)
            Me.chkUnattend.TabIndex = 31
            Me.chkUnattend.Text = "Allow image to install in &unattended mode"
            Me.chkUnattend.UseVisualStyleBackColor = True
            '
            'lblUnattendFileCaption
            '
            Me.lblUnattendFileCaption.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblUnattendFileCaption.AutoSize = True
            Me.lblUnattendFileCaption.Location = New System.Drawing.Point(18, 460)
            Me.lblUnattendFileCaption.Margin = New System.Windows.Forms.Padding(18, 4, 8, 4)
            Me.lblUnattendFileCaption.Name = "lblUnattendFileCaption"
            Me.lblUnattendFileCaption.Size = New System.Drawing.Size(78, 15)
            Me.lblUnattendFileCaption.TabIndex = 32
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
            Me.tblUnattendFile.Location = New System.Drawing.Point(116, 452)
            Me.tblUnattendFile.Margin = New System.Windows.Forms.Padding(0)
            Me.tblUnattendFile.Name = "tblUnattendFile"
            Me.tblUnattendFile.RowCount = 1
            Me.tblUnattendFile.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblUnattendFile.Size = New System.Drawing.Size(268, 32)
            Me.tblUnattendFile.TabIndex = 33
            '
            'txtUnattendFile
            '
            Me.txtUnattendFile.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtUnattendFile.BackColor = System.Drawing.Color.White
            Me.txtUnattendFile.Location = New System.Drawing.Point(0, 4)
            Me.txtUnattendFile.Margin = New System.Windows.Forms.Padding(0, 4, 6, 4)
            Me.txtUnattendFile.Name = "txtUnattendFile"
            Me.txtUnattendFile.ReadOnly = True
            Me.txtUnattendFile.Size = New System.Drawing.Size(168, 23)
            Me.txtUnattendFile.TabIndex = 0
            '
            'btnSelectFile
            '
            Me.btnSelectFile.AutoSize = True
            Me.btnSelectFile.Location = New System.Drawing.Point(174, 2)
            Me.btnSelectFile.Margin = New System.Windows.Forms.Padding(0, 2, 0, 2)
            Me.btnSelectFile.MinimumSize = New System.Drawing.Size(88, 28)
            Me.btnSelectFile.Name = "btnSelectFile"
            Me.btnSelectFile.Size = New System.Drawing.Size(94, 28)
            Me.btnSelectFile.TabIndex = 1
            Me.btnSelectFile.Text = "Se&lect File..."
            Me.btnSelectFile.UseVisualStyleBackColor = True
            '
            'tpFilters
            '
            Me.tpFilters.BackColor = System.Drawing.Color.White
            Me.tpFilters.Controls.Add(Me.tblFilters)
            Me.tpFilters.Location = New System.Drawing.Point(4, 26)
            Me.tpFilters.Name = "tpFilters"
            Me.tpFilters.Padding = New System.Windows.Forms.Padding(12)
            Me.tpFilters.Size = New System.Drawing.Size(408, 564)
            Me.tpFilters.TabIndex = 1
            Me.tpFilters.Text = "Filters"
            '
            'tblFilters
            '
            Me.tblFilters.ColumnCount = 1
            Me.tblFilters.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tblFilters.Controls.Add(Me.lblFiltersIntro, 0, 0)
            Me.tblFilters.Controls.Add(Me.lvFilters, 0, 1)
            Me.tblFilters.Controls.Add(Me.flpFilterButtons, 0, 2)
            Me.tblFilters.Controls.Add(Me.lblFiltersStatus, 0, 3)
            Me.tblFilters.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tblFilters.Location = New System.Drawing.Point(12, 12)
            Me.tblFilters.Margin = New System.Windows.Forms.Padding(0)
            Me.tblFilters.Name = "tblFilters"
            Me.tblFilters.RowCount = 4
            Me.tblFilters.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblFilters.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tblFilters.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblFilters.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblFilters.Size = New System.Drawing.Size(384, 540)
            Me.tblFilters.TabIndex = 0
            '
            'lblFiltersIntro
            '
            Me.lblFiltersIntro.AutoSize = True
            Me.lblFiltersIntro.Location = New System.Drawing.Point(0, 0)
            Me.lblFiltersIntro.Margin = New System.Windows.Forms.Padding(0, 0, 0, 10)
            Me.lblFiltersIntro.MaximumSize = New System.Drawing.Size(384, 0)
            Me.lblFiltersIntro.Name = "lblFiltersIntro"
            Me.lblFiltersIntro.Size = New System.Drawing.Size(380, 45)
            Me.lblFiltersIntro.TabIndex = 0
            Me.lblFiltersIntro.Text = "Filters decide which client computers see this image, from the hardware data the c" & _
                "lient reports. A client sees the image only when it meets every filter. With no " & _
                "filters, every client sees it."
            '
            'lvFilters
            '
            Me.lvFilters.BackColor = System.Drawing.Color.White
            Me.lvFilters.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.colFilterType, Me.colFilterOperator, Me.colFilterValue})
            Me.lvFilters.Dock = System.Windows.Forms.DockStyle.Fill
            Me.lvFilters.FullRowSelect = True
            Me.lvFilters.HideSelection = False
            Me.lvFilters.Location = New System.Drawing.Point(0, 55)
            Me.lvFilters.Margin = New System.Windows.Forms.Padding(0)
            Me.lvFilters.MultiSelect = False
            Me.lvFilters.Name = "lvFilters"
            Me.lvFilters.Size = New System.Drawing.Size(384, 437)
            Me.lvFilters.TabIndex = 1
            Me.lvFilters.UseCompatibleStateImageBehavior = False
            Me.lvFilters.View = System.Windows.Forms.View.Details
            '
            'colFilterType
            '
            Me.colFilterType.Text = "Filter Type"
            Me.colFilterType.Width = 100
            '
            'colFilterOperator
            '
            Me.colFilterOperator.Text = "Operator"
            Me.colFilterOperator.Width = 90
            '
            'colFilterValue
            '
            Me.colFilterValue.Text = "Value"
            Me.colFilterValue.Width = 170
            '
            'flpFilterButtons
            '
            Me.flpFilterButtons.AutoSize = True
            Me.flpFilterButtons.Controls.Add(Me.btnRemoveFilter)
            Me.flpFilterButtons.Controls.Add(Me.btnEditFilter)
            Me.flpFilterButtons.Controls.Add(Me.btnAddFilter)
            Me.flpFilterButtons.Dock = System.Windows.Forms.DockStyle.Fill
            Me.flpFilterButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
            Me.flpFilterButtons.Location = New System.Drawing.Point(0, 498)
            Me.flpFilterButtons.Margin = New System.Windows.Forms.Padding(0, 6, 0, 0)
            Me.flpFilterButtons.Name = "flpFilterButtons"
            Me.flpFilterButtons.Size = New System.Drawing.Size(384, 28)
            Me.flpFilterButtons.TabIndex = 2
            Me.flpFilterButtons.WrapContents = False
            '
            'btnRemoveFilter
            '
            Me.btnRemoveFilter.AutoSize = True
            Me.btnRemoveFilter.Location = New System.Drawing.Point(304, 0)
            Me.btnRemoveFilter.Margin = New System.Windows.Forms.Padding(6, 0, 0, 0)
            Me.btnRemoveFilter.MinimumSize = New System.Drawing.Size(80, 28)
            Me.btnRemoveFilter.Name = "btnRemoveFilter"
            Me.btnRemoveFilter.Size = New System.Drawing.Size(80, 28)
            Me.btnRemoveFilter.TabIndex = 2
            Me.btnRemoveFilter.Text = "Re&move"
            Me.btnRemoveFilter.UseVisualStyleBackColor = True
            '
            'btnEditFilter
            '
            Me.btnEditFilter.AutoSize = True
            Me.btnEditFilter.Location = New System.Drawing.Point(218, 0)
            Me.btnEditFilter.Margin = New System.Windows.Forms.Padding(6, 0, 0, 0)
            Me.btnEditFilter.MinimumSize = New System.Drawing.Size(80, 28)
            Me.btnEditFilter.Name = "btnEditFilter"
            Me.btnEditFilter.Size = New System.Drawing.Size(80, 28)
            Me.btnEditFilter.TabIndex = 1
            Me.btnEditFilter.Text = "&Edit..."
            Me.btnEditFilter.UseVisualStyleBackColor = True
            '
            'btnAddFilter
            '
            Me.btnAddFilter.AutoSize = True
            Me.btnAddFilter.Location = New System.Drawing.Point(132, 0)
            Me.btnAddFilter.Margin = New System.Windows.Forms.Padding(6, 0, 0, 0)
            Me.btnAddFilter.MinimumSize = New System.Drawing.Size(80, 28)
            Me.btnAddFilter.Name = "btnAddFilter"
            Me.btnAddFilter.Size = New System.Drawing.Size(80, 28)
            Me.btnAddFilter.TabIndex = 0
            Me.btnAddFilter.Text = "&Add..."
            Me.btnAddFilter.UseVisualStyleBackColor = True
            '
            'lblFiltersStatus
            '
            Me.lblFiltersStatus.AutoSize = True
            Me.lblFiltersStatus.Location = New System.Drawing.Point(0, 534)
            Me.lblFiltersStatus.Margin = New System.Windows.Forms.Padding(0, 8, 0, 0)
            Me.lblFiltersStatus.MaximumSize = New System.Drawing.Size(384, 0)
            Me.lblFiltersStatus.Name = "lblFiltersStatus"
            Me.lblFiltersStatus.Size = New System.Drawing.Size(0, 15)
            Me.lblFiltersStatus.TabIndex = 3
            Me.lblFiltersStatus.Visible = False
            '
            'tpPermissions
            '
            Me.tpPermissions.BackColor = System.Drawing.Color.White
            Me.tpPermissions.Controls.Add(Me.tblPermissions)
            Me.tpPermissions.Location = New System.Drawing.Point(4, 26)
            Me.tpPermissions.Name = "tpPermissions"
            Me.tpPermissions.Padding = New System.Windows.Forms.Padding(12)
            Me.tpPermissions.Size = New System.Drawing.Size(408, 564)
            Me.tpPermissions.TabIndex = 2
            Me.tpPermissions.Text = "User Permissions"
            '
            'tblPermissions
            '
            Me.tblPermissions.ColumnCount = 1
            Me.tblPermissions.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tblPermissions.Controls.Add(Me.lblIdentities, 0, 0)
            Me.tblPermissions.Controls.Add(Me.lvIdentities, 0, 1)
            Me.tblPermissions.Controls.Add(Me.flpIdentityButtons, 0, 2)
            Me.tblPermissions.Controls.Add(Me.lblPermissionsFor, 0, 3)
            Me.tblPermissions.Controls.Add(Me.grdPermissions, 0, 4)
            Me.tblPermissions.Controls.Add(Me.chkInherit, 0, 5)
            Me.tblPermissions.Controls.Add(Me.lblPermissionsStatus, 0, 6)
            Me.tblPermissions.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tblPermissions.Location = New System.Drawing.Point(12, 12)
            Me.tblPermissions.Margin = New System.Windows.Forms.Padding(0)
            Me.tblPermissions.Name = "tblPermissions"
            Me.tblPermissions.RowCount = 7
            Me.tblPermissions.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblPermissions.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
            Me.tblPermissions.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblPermissions.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblPermissions.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
            Me.tblPermissions.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblPermissions.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblPermissions.Size = New System.Drawing.Size(384, 540)
            Me.tblPermissions.TabIndex = 0
            '
            'lblIdentities
            '
            Me.lblIdentities.AutoSize = True
            Me.lblIdentities.Location = New System.Drawing.Point(0, 0)
            Me.lblIdentities.Margin = New System.Windows.Forms.Padding(0, 0, 0, 4)
            Me.lblIdentities.Name = "lblIdentities"
            Me.lblIdentities.Size = New System.Drawing.Size(120, 15)
            Me.lblIdentities.TabIndex = 0
            Me.lblIdentities.Text = "&Group or user names:"
            '
            'lvIdentities
            '
            Me.lvIdentities.BackColor = System.Drawing.Color.White
            Me.lvIdentities.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.colIdentity})
            Me.lvIdentities.Dock = System.Windows.Forms.DockStyle.Fill
            Me.lvIdentities.FullRowSelect = True
            Me.lvIdentities.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None
            Me.lvIdentities.HideSelection = False
            Me.lvIdentities.Location = New System.Drawing.Point(0, 19)
            Me.lvIdentities.Margin = New System.Windows.Forms.Padding(0)
            Me.lvIdentities.MultiSelect = False
            Me.lvIdentities.Name = "lvIdentities"
            Me.lvIdentities.Size = New System.Drawing.Size(384, 203)
            Me.lvIdentities.TabIndex = 1
            Me.lvIdentities.UseCompatibleStateImageBehavior = False
            Me.lvIdentities.View = System.Windows.Forms.View.Details
            '
            'colIdentity
            '
            Me.colIdentity.Text = "Name"
            Me.colIdentity.Width = 360
            '
            'flpIdentityButtons
            '
            Me.flpIdentityButtons.AutoSize = True
            Me.flpIdentityButtons.Controls.Add(Me.btnRemoveIdentity)
            Me.flpIdentityButtons.Controls.Add(Me.btnAddIdentity)
            Me.flpIdentityButtons.Controls.Add(Me.txtNewIdentity)
            Me.flpIdentityButtons.Dock = System.Windows.Forms.DockStyle.Fill
            Me.flpIdentityButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
            Me.flpIdentityButtons.Location = New System.Drawing.Point(0, 228)
            Me.flpIdentityButtons.Margin = New System.Windows.Forms.Padding(0, 6, 0, 8)
            Me.flpIdentityButtons.Name = "flpIdentityButtons"
            Me.flpIdentityButtons.Size = New System.Drawing.Size(384, 28)
            Me.flpIdentityButtons.TabIndex = 2
            Me.flpIdentityButtons.WrapContents = False
            '
            'btnRemoveIdentity
            '
            Me.btnRemoveIdentity.AutoSize = True
            Me.btnRemoveIdentity.Location = New System.Drawing.Point(304, 0)
            Me.btnRemoveIdentity.Margin = New System.Windows.Forms.Padding(6, 0, 0, 0)
            Me.btnRemoveIdentity.MinimumSize = New System.Drawing.Size(80, 28)
            Me.btnRemoveIdentity.Name = "btnRemoveIdentity"
            Me.btnRemoveIdentity.Size = New System.Drawing.Size(80, 28)
            Me.btnRemoveIdentity.TabIndex = 2
            Me.btnRemoveIdentity.Text = "&Remove"
            Me.btnRemoveIdentity.UseVisualStyleBackColor = True
            '
            'btnAddIdentity
            '
            Me.btnAddIdentity.AutoSize = True
            Me.btnAddIdentity.Location = New System.Drawing.Point(218, 0)
            Me.btnAddIdentity.Margin = New System.Windows.Forms.Padding(6, 0, 0, 0)
            Me.btnAddIdentity.MinimumSize = New System.Drawing.Size(80, 28)
            Me.btnAddIdentity.Name = "btnAddIdentity"
            Me.btnAddIdentity.Size = New System.Drawing.Size(80, 28)
            Me.btnAddIdentity.TabIndex = 1
            Me.btnAddIdentity.Text = "A&dd"
            Me.btnAddIdentity.UseVisualStyleBackColor = True
            '
            'txtNewIdentity
            '
            Me.txtNewIdentity.BackColor = System.Drawing.Color.White
            Me.txtNewIdentity.Location = New System.Drawing.Point(2, 2)
            Me.txtNewIdentity.Margin = New System.Windows.Forms.Padding(0, 2, 0, 0)
            Me.txtNewIdentity.Name = "txtNewIdentity"
            Me.txtNewIdentity.Size = New System.Drawing.Size(210, 23)
            Me.txtNewIdentity.TabIndex = 0
            '
            'lblPermissionsFor
            '
            Me.lblPermissionsFor.AutoEllipsis = True
            Me.lblPermissionsFor.Dock = System.Windows.Forms.DockStyle.Fill
            Me.lblPermissionsFor.Location = New System.Drawing.Point(0, 264)
            Me.lblPermissionsFor.Margin = New System.Windows.Forms.Padding(0, 0, 0, 4)
            Me.lblPermissionsFor.Name = "lblPermissionsFor"
            Me.lblPermissionsFor.Size = New System.Drawing.Size(384, 18)
            Me.lblPermissionsFor.TabIndex = 3
            Me.lblPermissionsFor.Text = "Permissions"
            '
            'grdPermissions
            '
            Me.grdPermissions.AllowUserToAddRows = False
            Me.grdPermissions.AllowUserToDeleteRows = False
            Me.grdPermissions.AllowUserToResizeColumns = False
            Me.grdPermissions.AllowUserToResizeRows = False
            Me.grdPermissions.BackgroundColor = System.Drawing.Color.White
            Me.grdPermissions.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None
            Me.grdPermissions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
            Me.grdPermissions.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colPermission, Me.colAllow, Me.colDeny})
            Me.grdPermissions.Dock = System.Windows.Forms.DockStyle.Fill
            Me.grdPermissions.Location = New System.Drawing.Point(0, 286)
            Me.grdPermissions.Margin = New System.Windows.Forms.Padding(0)
            Me.grdPermissions.MultiSelect = False
            Me.grdPermissions.Name = "grdPermissions"
            Me.grdPermissions.ReadOnly = True
            Me.grdPermissions.RowHeadersVisible = False
            Me.grdPermissions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
            Me.grdPermissions.Size = New System.Drawing.Size(384, 203)
            Me.grdPermissions.TabIndex = 4
            '
            'colPermission
            '
            Me.colPermission.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
            Me.colPermission.HeaderText = "Permission"
            Me.colPermission.Name = "colPermission"
            Me.colPermission.ReadOnly = True
            Me.colPermission.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            '
            'colAllow
            '
            Me.colAllow.HeaderText = "Allow"
            Me.colAllow.Name = "colAllow"
            Me.colAllow.ReadOnly = True
            Me.colAllow.Width = 64
            '
            'colDeny
            '
            Me.colDeny.HeaderText = "Deny"
            Me.colDeny.Name = "colDeny"
            Me.colDeny.ReadOnly = True
            Me.colDeny.Width = 64
            '
            'chkInherit
            '
            Me.chkInherit.AutoSize = True
            Me.chkInherit.Location = New System.Drawing.Point(0, 497)
            Me.chkInherit.Margin = New System.Windows.Forms.Padding(0, 8, 0, 4)
            Me.chkInherit.Name = "chkInherit"
            Me.chkInherit.Size = New System.Drawing.Size(310, 19)
            Me.chkInherit.TabIndex = 5
            Me.chkInherit.Text = "&Include inheritable permissions from the image group"
            Me.chkInherit.UseVisualStyleBackColor = True
            '
            'lblPermissionsStatus
            '
            Me.lblPermissionsStatus.AutoSize = True
            Me.lblPermissionsStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblPermissionsStatus.Location = New System.Drawing.Point(0, 524)
            Me.lblPermissionsStatus.Margin = New System.Windows.Forms.Padding(0, 4, 0, 0)
            Me.lblPermissionsStatus.MaximumSize = New System.Drawing.Size(384, 0)
            Me.lblPermissionsStatus.Name = "lblPermissionsStatus"
            Me.lblPermissionsStatus.Size = New System.Drawing.Size(125, 15)
            Me.lblPermissionsStatus.TabIndex = 6
            Me.lblPermissionsStatus.Text = "Loading permissions..."
            '
            'tpAllSettings
            '
            Me.tpAllSettings.BackColor = System.Drawing.Color.White
            Me.tpAllSettings.Controls.Add(Me.pgSettings)
            Me.tpAllSettings.Controls.Add(Me.pnlJson)
            Me.tpAllSettings.Location = New System.Drawing.Point(4, 26)
            Me.tpAllSettings.Name = "tpAllSettings"
            Me.tpAllSettings.Padding = New System.Windows.Forms.Padding(8)
            Me.tpAllSettings.Size = New System.Drawing.Size(408, 564)
            Me.tpAllSettings.TabIndex = 3
            Me.tpAllSettings.Text = "All settings"
            '
            'pgSettings
            '
            Me.pgSettings.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pgSettings.HelpVisible = False
            Me.pgSettings.Location = New System.Drawing.Point(8, 8)
            Me.pgSettings.Name = "pgSettings"
            Me.pgSettings.PropertySort = System.Windows.Forms.PropertySort.Alphabetical
            Me.pgSettings.Size = New System.Drawing.Size(392, 548)
            Me.pgSettings.TabIndex = 0
            Me.pgSettings.ToolbarVisible = False
            '
            'pnlJson
            '
            Me.pnlJson.AutoSize = True
            Me.pnlJson.Controls.Add(Me.btnCopyJson)
            Me.pnlJson.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.pnlJson.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
            Me.pnlJson.Location = New System.Drawing.Point(8, 520)
            Me.pnlJson.Name = "pnlJson"
            Me.pnlJson.Padding = New System.Windows.Forms.Padding(0, 8, 0, 0)
            Me.pnlJson.Size = New System.Drawing.Size(392, 36)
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
            Me.lblError.Location = New System.Drawing.Point(0, 585)
            Me.lblError.MaximumSize = New System.Drawing.Size(440, 0)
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
            Me.pnlButtons.Location = New System.Drawing.Point(0, 606)
            Me.pnlButtons.Name = "pnlButtons"
            Me.pnlButtons.Padding = New System.Windows.Forms.Padding(12, 10, 12, 12)
            Me.pnlButtons.Size = New System.Drawing.Size(440, 56)
            Me.pnlButtons.TabIndex = 2
            '
            'btnApply
            '
            Me.btnApply.AutoSize = True
            Me.btnApply.Enabled = False
            Me.btnApply.Location = New System.Drawing.Point(325, 13)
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
            Me.btnCancel.Location = New System.Drawing.Point(231, 13)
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
            Me.btnOk.Location = New System.Drawing.Point(137, 13)
            Me.btnOk.MinimumSize = New System.Drawing.Size(88, 28)
            Me.btnOk.Name = "btnOk"
            Me.btnOk.Size = New System.Drawing.Size(88, 28)
            Me.btnOk.TabIndex = 0
            Me.btnOk.Text = "OK"
            Me.btnOk.UseVisualStyleBackColor = True
            '
            'ImagePropertiesDialog
            '
            Me.AcceptButton = Me.btnOk
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.CancelButton = Me.btnCancel
            Me.ClientSize = New System.Drawing.Size(440, 662)
            Me.Controls.Add(Me.pnlBody)
            Me.Controls.Add(Me.lblError)
            Me.Controls.Add(Me.pnlButtons)
            Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "ImagePropertiesDialog"
            Me.ShowIcon = False
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
            Me.Text = "Image Properties"
            Me.pnlBody.ResumeLayout(False)
            Me.tabProperties.ResumeLayout(False)
            Me.tpGeneral.ResumeLayout(False)
            Me.tpGeneral.PerformLayout()
            Me.tblGeneral.ResumeLayout(False)
            Me.tblGeneral.PerformLayout()
            CType(Me.picImage, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tblUnattendFile.ResumeLayout(False)
            Me.tblUnattendFile.PerformLayout()
            Me.tpFilters.ResumeLayout(False)
            Me.tblFilters.ResumeLayout(False)
            Me.tblFilters.PerformLayout()
            Me.flpFilterButtons.ResumeLayout(False)
            Me.flpFilterButtons.PerformLayout()
            Me.tpPermissions.ResumeLayout(False)
            Me.tblPermissions.ResumeLayout(False)
            Me.tblPermissions.PerformLayout()
            Me.flpIdentityButtons.ResumeLayout(False)
            Me.flpIdentityButtons.PerformLayout()
            CType(Me.grdPermissions, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tpAllSettings.ResumeLayout(False)
            Me.tpAllSettings.PerformLayout()
            Me.pnlJson.ResumeLayout(False)
            Me.pnlJson.PerformLayout()
            Me.pnlButtons.ResumeLayout(False)
            Me.pnlButtons.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents pnlBody As SdsManager.ThemedPanel
        Friend WithEvents tabProperties As SdsManager.ThemedTabControl
        Friend WithEvents tpGeneral As SdsManager.ThemedTabPage
        Friend WithEvents tblGeneral As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents picImage As SdsManager.ThemedPictureBox
        Friend WithEvents txtName As SdsManager.ThemedTextBox
        Friend WithEvents sepIdentity As SdsManager.ThemedPanel
        Friend WithEvents lblImageTypeCaption As SdsManager.ThemedLabel
        Friend WithEvents lblImageType As SdsManager.ThemedLabel
        Friend WithEvents lblStateCaption As SdsManager.ThemedLabel
        Friend WithEvents lblState As SdsManager.ThemedLabel
        Friend WithEvents lblArchitectureCaption As SdsManager.ThemedLabel
        Friend WithEvents lblArchitecture As SdsManager.ThemedLabel
        Friend WithEvents lblDescriptionCaption As SdsManager.ThemedLabel
        Friend WithEvents txtDescription As SdsManager.ThemedTextBox
        Friend WithEvents lblPriorityCaption As SdsManager.ThemedLabel
        Friend WithEvents txtPriority As SdsManager.ThemedTextBox
        Friend WithEvents sepFile As SdsManager.ThemedPanel
        Friend WithEvents lblGroupCaption As SdsManager.ThemedLabel
        Friend WithEvents lblGroup As SdsManager.ThemedLabel
        Friend WithEvents lblFormatCaption As SdsManager.ThemedLabel
        Friend WithEvents lblFormat As SdsManager.ThemedLabel
        Friend WithEvents lblFileNameCaption As SdsManager.ThemedLabel
        Friend WithEvents lblFileName As SdsManager.ThemedLabel
        Friend WithEvents lblSizeCaption As SdsManager.ThemedLabel
        Friend WithEvents lblSize As SdsManager.ThemedLabel
        Friend WithEvents sepDates As SdsManager.ThemedPanel
        Friend WithEvents lblCreatedCaption As SdsManager.ThemedLabel
        Friend WithEvents lblCreated As SdsManager.ThemedLabel
        Friend WithEvents lblModifiedCaption As SdsManager.ThemedLabel
        Friend WithEvents lblModified As SdsManager.ThemedLabel
        Friend WithEvents sepHal As SdsManager.ThemedPanel
        Friend WithEvents lblHalCaption As SdsManager.ThemedLabel
        Friend WithEvents lblHal As SdsManager.ThemedLabel
        Friend WithEvents sepUnattend As SdsManager.ThemedPanel
        Friend WithEvents chkUnattend As SdsManager.ThemedCheckBox
        Friend WithEvents lblUnattendFileCaption As SdsManager.ThemedLabel
        Friend WithEvents tblUnattendFile As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents txtUnattendFile As SdsManager.ThemedTextBox
        Friend WithEvents btnSelectFile As SdsManager.ThemedButton
        Friend WithEvents tpFilters As SdsManager.ThemedTabPage
        Friend WithEvents tblFilters As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents lblFiltersIntro As SdsManager.ThemedLabel
        Friend WithEvents lvFilters As SdsManager.ThemedListView
        Friend WithEvents colFilterType As System.Windows.Forms.ColumnHeader
        Friend WithEvents colFilterOperator As System.Windows.Forms.ColumnHeader
        Friend WithEvents colFilterValue As System.Windows.Forms.ColumnHeader
        Friend WithEvents flpFilterButtons As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnRemoveFilter As SdsManager.ThemedButton
        Friend WithEvents btnEditFilter As SdsManager.ThemedButton
        Friend WithEvents btnAddFilter As SdsManager.ThemedButton
        Friend WithEvents lblFiltersStatus As SdsManager.ThemedLabel
        Friend WithEvents tpPermissions As SdsManager.ThemedTabPage
        Friend WithEvents tblPermissions As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents lblIdentities As SdsManager.ThemedLabel
        Friend WithEvents lvIdentities As SdsManager.ThemedListView
        Friend WithEvents colIdentity As System.Windows.Forms.ColumnHeader
        Friend WithEvents flpIdentityButtons As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnRemoveIdentity As SdsManager.ThemedButton
        Friend WithEvents btnAddIdentity As SdsManager.ThemedButton
        Friend WithEvents txtNewIdentity As SdsManager.ThemedTextBox
        Friend WithEvents lblPermissionsFor As SdsManager.ThemedLabel
        Friend WithEvents grdPermissions As System.Windows.Forms.DataGridView
        Friend WithEvents colPermission As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colAllow As System.Windows.Forms.DataGridViewCheckBoxColumn
        Friend WithEvents colDeny As System.Windows.Forms.DataGridViewCheckBoxColumn
        Friend WithEvents chkInherit As SdsManager.ThemedCheckBox
        Friend WithEvents lblPermissionsStatus As SdsManager.ThemedLabel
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
