Namespace Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class DriverGroupPropertiesDialog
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
            Me.picGroup = New SdsManager.ThemedPictureBox()
            Me.txtName = New SdsManager.ThemedTextBox()
            Me.sepName = New SdsManager.ThemedPanel()
            Me.chkEnabled = New SdsManager.ThemedCheckBox()
            Me.lblDescriptionCaption = New SdsManager.ThemedLabel()
            Me.txtDescription = New SdsManager.ThemedTextBox()
            Me.lblApplicabilityCaption = New SdsManager.ThemedLabel()
            Me.cboApplicability = New SdsManager.ThemedComboBox()
            Me.sepDetails = New SdsManager.ThemedPanel()
            Me.lblPackagesCaption = New SdsManager.ThemedLabel()
            Me.lblPackages = New SdsManager.ThemedLabel()
            Me.lblFiltersCaption = New SdsManager.ThemedLabel()
            Me.lblFilters = New SdsManager.ThemedLabel()
            Me.lblCreatedCaption = New SdsManager.ThemedLabel()
            Me.lblCreated = New SdsManager.ThemedLabel()
            Me.lblIdCaption = New SdsManager.ThemedLabel()
            Me.lblId = New SdsManager.ThemedLabel()
            Me.tpFilters = New SdsManager.ThemedTabPage()
            Me.tblFilters = New SdsManager.ThemedTableLayoutPanel()
            Me.lblFiltersIntro = New SdsManager.ThemedLabel()
            Me.grdFilters = New System.Windows.Forms.DataGridView()
            Me.colType = New System.Windows.Forms.DataGridViewComboBoxColumn()
            Me.colPolicy = New System.Windows.Forms.DataGridViewComboBoxColumn()
            Me.colValues = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.pnlFilterButtons = New SdsManager.ThemedFlowLayoutPanel()
            Me.btnAddFilter = New SdsManager.ThemedButton()
            Me.btnRemoveFilter = New SdsManager.ThemedButton()
            Me.tpPackages = New SdsManager.ThemedTabPage()
            Me.tblPackages = New SdsManager.ThemedTableLayoutPanel()
            Me.lblPackagesIntro = New SdsManager.ThemedLabel()
            Me.lvPackages = New SdsManager.ThemedListView()
            Me.colPackage = New System.Windows.Forms.ColumnHeader()
            Me.colClass = New System.Windows.Forms.ColumnHeader()
            Me.colVersion = New System.Windows.Forms.ColumnHeader()
            Me.colArchitecture = New System.Windows.Forms.ColumnHeader()
            Me.pnlPackageButtons = New SdsManager.ThemedFlowLayoutPanel()
            Me.btnAddPackage = New SdsManager.ThemedButton()
            Me.btnRemovePackage = New SdsManager.ThemedButton()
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
            Me.tpFilters.SuspendLayout()
            Me.tblFilters.SuspendLayout()
            Me.pnlFilterButtons.SuspendLayout()
            Me.tpPackages.SuspendLayout()
            Me.tblPackages.SuspendLayout()
            Me.pnlPackageButtons.SuspendLayout()
            Me.tpAllSettings.SuspendLayout()
            Me.pnlJson.SuspendLayout()
            Me.pnlButtons.SuspendLayout()
            CType(Me.picGroup, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.grdFilters, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'pnlBody
            '
            Me.pnlBody.Controls.Add(Me.tabProperties)
            Me.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlBody.Location = New System.Drawing.Point(0, 0)
            Me.pnlBody.Name = "pnlBody"
            Me.pnlBody.Padding = New System.Windows.Forms.Padding(12, 12, 12, 0)
            Me.pnlBody.Size = New System.Drawing.Size(480, 546)
            Me.pnlBody.TabIndex = 0
            '
            'tabProperties
            '
            Me.tabProperties.Controls.Add(Me.tpGeneral)
            Me.tabProperties.Controls.Add(Me.tpFilters)
            Me.tabProperties.Controls.Add(Me.tpPackages)
            Me.tabProperties.Controls.Add(Me.tpAllSettings)
            Me.tabProperties.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabProperties.Location = New System.Drawing.Point(12, 12)
            Me.tabProperties.Name = "tabProperties"
            Me.tabProperties.Padding = New System.Drawing.Point(8, 4)
            Me.tabProperties.SelectedIndex = 0
            Me.tabProperties.Size = New System.Drawing.Size(456, 534)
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
            Me.tpGeneral.Size = New System.Drawing.Size(448, 504)
            Me.tpGeneral.TabIndex = 0
            Me.tpGeneral.Text = "General"
            '
            'tblGeneral
            '
            Me.tblGeneral.AutoSize = True
            Me.tblGeneral.ColumnCount = 2
            Me.tblGeneral.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            Me.tblGeneral.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tblGeneral.Controls.Add(Me.picGroup, 0, 0)
            Me.tblGeneral.Controls.Add(Me.txtName, 1, 0)
            Me.tblGeneral.Controls.Add(Me.sepName, 0, 1)
            Me.tblGeneral.Controls.Add(Me.chkEnabled, 0, 2)
            Me.tblGeneral.Controls.Add(Me.lblDescriptionCaption, 0, 3)
            Me.tblGeneral.Controls.Add(Me.txtDescription, 1, 3)
            Me.tblGeneral.Controls.Add(Me.lblApplicabilityCaption, 0, 4)
            Me.tblGeneral.Controls.Add(Me.cboApplicability, 1, 4)
            Me.tblGeneral.Controls.Add(Me.sepDetails, 0, 5)
            Me.tblGeneral.Controls.Add(Me.lblPackagesCaption, 0, 6)
            Me.tblGeneral.Controls.Add(Me.lblPackages, 1, 6)
            Me.tblGeneral.Controls.Add(Me.lblFiltersCaption, 0, 7)
            Me.tblGeneral.Controls.Add(Me.lblFilters, 1, 7)
            Me.tblGeneral.Controls.Add(Me.lblCreatedCaption, 0, 8)
            Me.tblGeneral.Controls.Add(Me.lblCreated, 1, 8)
            Me.tblGeneral.Controls.Add(Me.lblIdCaption, 0, 9)
            Me.tblGeneral.Controls.Add(Me.lblId, 1, 9)
            Me.tblGeneral.Dock = System.Windows.Forms.DockStyle.Top
            Me.tblGeneral.Location = New System.Drawing.Point(12, 12)
            Me.tblGeneral.Margin = New System.Windows.Forms.Padding(0)
            Me.tblGeneral.Name = "tblGeneral"
            Me.tblGeneral.RowCount = 10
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
            Me.tblGeneral.Size = New System.Drawing.Size(424, 330)
            Me.tblGeneral.TabIndex = 0
            '
            'picGroup
            '
            Me.picGroup.Margin = New System.Windows.Forms.Padding(4, 4, 8, 8)
            Me.picGroup.Name = "picGroup"
            Me.picGroup.Size = New System.Drawing.Size(32, 32)
            Me.picGroup.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage
            Me.picGroup.TabIndex = 0
            Me.picGroup.TabStop = False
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
            Me.sepName.Size = New System.Drawing.Size(424, 1)
            Me.sepName.TabIndex = 2
            '
            'chkEnabled
            '
            Me.chkEnabled.AutoSize = True
            Me.tblGeneral.SetColumnSpan(Me.chkEnabled, 2)
            Me.chkEnabled.Margin = New System.Windows.Forms.Padding(0, 2, 0, 8)
            Me.chkEnabled.Name = "chkEnabled"
            Me.chkEnabled.Size = New System.Drawing.Size(250, 19)
            Me.chkEnabled.TabIndex = 3
            Me.chkEnabled.Text = "&Enable this driver group"
            Me.chkEnabled.UseVisualStyleBackColor = True
            '
            'lblDescriptionCaption
            '
            Me.lblDescriptionCaption.AutoSize = True
            Me.lblDescriptionCaption.Margin = New System.Windows.Forms.Padding(0, 4, 12, 6)
            Me.lblDescriptionCaption.Name = "lblDescriptionCaption"
            Me.lblDescriptionCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblDescriptionCaption.TabIndex = 4
            Me.lblDescriptionCaption.Text = "Description:"
            '
            'txtDescription
            '
            Me.txtDescription.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtDescription.BackColor = System.Drawing.Color.White
            Me.txtDescription.Margin = New System.Windows.Forms.Padding(0, 0, 0, 8)
            Me.txtDescription.Multiline = True
            Me.txtDescription.Name = "txtDescription"
            Me.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
            Me.txtDescription.Size = New System.Drawing.Size(290, 62)
            Me.txtDescription.TabIndex = 5
            '
            'lblApplicabilityCaption
            '
            Me.lblApplicabilityCaption.AutoSize = True
            Me.lblApplicabilityCaption.Margin = New System.Windows.Forms.Padding(0, 4, 12, 6)
            Me.lblApplicabilityCaption.Name = "lblApplicabilityCaption"
            Me.lblApplicabilityCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblApplicabilityCaption.TabIndex = 6
            Me.lblApplicabilityCaption.Text = "Packages to install:"
            '
            'cboApplicability
            '
            Me.cboApplicability.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cboApplicability.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboApplicability.FormattingEnabled = True
            Me.cboApplicability.Margin = New System.Windows.Forms.Padding(0, 0, 0, 8)
            Me.cboApplicability.Name = "cboApplicability"
            Me.cboApplicability.Size = New System.Drawing.Size(290, 23)
            Me.cboApplicability.TabIndex = 7
            '
            'sepDetails
            '
            Me.sepDetails.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
            Me.tblGeneral.SetColumnSpan(Me.sepDetails, 2)
            Me.sepDetails.Dock = System.Windows.Forms.DockStyle.Fill
            Me.sepDetails.Margin = New System.Windows.Forms.Padding(0, 4, 0, 8)
            Me.sepDetails.Name = "sepDetails"
            Me.sepDetails.Size = New System.Drawing.Size(424, 1)
            Me.sepDetails.TabIndex = 8
            '
            'lblPackagesCaption
            '
            Me.lblPackagesCaption.AutoSize = True
            Me.lblPackagesCaption.Margin = New System.Windows.Forms.Padding(0, 4, 12, 6)
            Me.lblPackagesCaption.Name = "lblPackagesCaption"
            Me.lblPackagesCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblPackagesCaption.TabIndex = 9
            Me.lblPackagesCaption.Text = "Packages:"
            '
            'lblPackages
            '
            Me.lblPackages.AutoSize = True
            Me.lblPackages.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblPackages.MaximumSize = New System.Drawing.Size(270, 0)
            Me.lblPackages.Name = "lblPackages"
            Me.lblPackages.Size = New System.Drawing.Size(80, 15)
            Me.lblPackages.TabIndex = 10
            '
            'lblFiltersCaption
            '
            Me.lblFiltersCaption.AutoSize = True
            Me.lblFiltersCaption.Margin = New System.Windows.Forms.Padding(0, 4, 12, 6)
            Me.lblFiltersCaption.Name = "lblFiltersCaption"
            Me.lblFiltersCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblFiltersCaption.TabIndex = 11
            Me.lblFiltersCaption.Text = "Filters:"
            '
            'lblFilters
            '
            Me.lblFilters.AutoSize = True
            Me.lblFilters.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblFilters.MaximumSize = New System.Drawing.Size(270, 0)
            Me.lblFilters.Name = "lblFilters"
            Me.lblFilters.Size = New System.Drawing.Size(80, 15)
            Me.lblFilters.TabIndex = 12
            '
            'lblCreatedCaption
            '
            Me.lblCreatedCaption.AutoSize = True
            Me.lblCreatedCaption.Margin = New System.Windows.Forms.Padding(0, 4, 12, 6)
            Me.lblCreatedCaption.Name = "lblCreatedCaption"
            Me.lblCreatedCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblCreatedCaption.TabIndex = 13
            Me.lblCreatedCaption.Text = "Created:"
            '
            'lblCreated
            '
            Me.lblCreated.AutoSize = True
            Me.lblCreated.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblCreated.MaximumSize = New System.Drawing.Size(270, 0)
            Me.lblCreated.Name = "lblCreated"
            Me.lblCreated.Size = New System.Drawing.Size(80, 15)
            Me.lblCreated.TabIndex = 14
            '
            'lblIdCaption
            '
            Me.lblIdCaption.AutoSize = True
            Me.lblIdCaption.Margin = New System.Windows.Forms.Padding(0, 4, 12, 6)
            Me.lblIdCaption.Name = "lblIdCaption"
            Me.lblIdCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblIdCaption.TabIndex = 15
            Me.lblIdCaption.Text = "Group ID:"
            '
            'lblId
            '
            Me.lblId.AutoSize = True
            Me.lblId.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblId.MaximumSize = New System.Drawing.Size(270, 0)
            Me.lblId.Name = "lblId"
            Me.lblId.Size = New System.Drawing.Size(80, 15)
            Me.lblId.TabIndex = 16
            '
            'tpFilters
            '
            Me.tpFilters.BackColor = System.Drawing.Color.White
            Me.tpFilters.Controls.Add(Me.tblFilters)
            Me.tpFilters.Location = New System.Drawing.Point(4, 26)
            Me.tpFilters.Name = "tpFilters"
            Me.tpFilters.Padding = New System.Windows.Forms.Padding(12)
            Me.tpFilters.Size = New System.Drawing.Size(448, 504)
            Me.tpFilters.TabIndex = 1
            Me.tpFilters.Text = "Filters"
            '
            'tblFilters
            '
            Me.tblFilters.ColumnCount = 1
            Me.tblFilters.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tblFilters.Controls.Add(Me.lblFiltersIntro, 0, 0)
            Me.tblFilters.Controls.Add(Me.grdFilters, 0, 1)
            Me.tblFilters.Controls.Add(Me.pnlFilterButtons, 0, 2)
            Me.tblFilters.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tblFilters.Location = New System.Drawing.Point(12, 12)
            Me.tblFilters.Margin = New System.Windows.Forms.Padding(0)
            Me.tblFilters.Name = "tblFilters"
            Me.tblFilters.RowCount = 3
            Me.tblFilters.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFilters.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tblFilters.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFilters.Size = New System.Drawing.Size(424, 480)
            Me.tblFilters.TabIndex = 0
            '
            'lblFiltersIntro
            '
            Me.lblFiltersIntro.AutoSize = True
            Me.lblFiltersIntro.Margin = New System.Windows.Forms.Padding(0, 0, 0, 6)
            Me.lblFiltersIntro.MaximumSize = New System.Drawing.Size(424, 0)
            Me.lblFiltersIntro.Name = "lblFiltersIntro"
            Me.lblFiltersIntro.Size = New System.Drawing.Size(200, 15)
            Me.lblFiltersIntro.TabIndex = 0
            Me.lblFiltersIntro.Text = "The group applies to the computers that match every filter, or to all of them when it has none. Separate values with commas."
            '
            'grdFilters
            '
            Me.grdFilters.AllowUserToAddRows = False
            Me.grdFilters.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
            Me.grdFilters.BackgroundColor = System.Drawing.Color.White
            Me.grdFilters.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
            Me.grdFilters.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colType, Me.colPolicy, Me.colValues})
            Me.grdFilters.Dock = System.Windows.Forms.DockStyle.Fill
            Me.grdFilters.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter
            Me.grdFilters.Margin = New System.Windows.Forms.Padding(0)
            Me.grdFilters.Name = "grdFilters"
            Me.grdFilters.RowHeadersVisible = False
            Me.grdFilters.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
            Me.grdFilters.Size = New System.Drawing.Size(424, 400)
            Me.grdFilters.TabIndex = 1
            '
            'colType
            '
            Me.colType.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.colType.FillWeight = 70.0!
            Me.colType.HeaderText = "Type"
            Me.colType.Name = "colType"
            '
            'colPolicy
            '
            Me.colPolicy.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.colPolicy.FillWeight = 75.0!
            Me.colPolicy.HeaderText = "Policy"
            Me.colPolicy.Name = "colPolicy"
            '
            'colValues
            '
            Me.colValues.FillWeight = 140.0!
            Me.colValues.HeaderText = "Values"
            Me.colValues.Name = "colValues"
            Me.colValues.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            '
            'pnlFilterButtons
            '
            Me.pnlFilterButtons.AutoSize = True
            Me.pnlFilterButtons.Controls.Add(Me.btnRemoveFilter)
            Me.pnlFilterButtons.Controls.Add(Me.btnAddFilter)
            Me.pnlFilterButtons.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlFilterButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
            Me.pnlFilterButtons.Margin = New System.Windows.Forms.Padding(0, 8, 0, 0)
            Me.pnlFilterButtons.Name = "pnlFilterButtons"
            Me.pnlFilterButtons.Size = New System.Drawing.Size(424, 28)
            Me.pnlFilterButtons.TabIndex = 2
            Me.pnlFilterButtons.WrapContents = False
            '
            'btnAddFilter
            '
            Me.btnAddFilter.AutoSize = True
            Me.btnAddFilter.Margin = New System.Windows.Forms.Padding(0, 0, 0, 0)
            Me.btnAddFilter.MinimumSize = New System.Drawing.Size(80, 28)
            Me.btnAddFilter.Name = "btnAddFilter"
            Me.btnAddFilter.Size = New System.Drawing.Size(80, 28)
            Me.btnAddFilter.TabIndex = 0
            Me.btnAddFilter.Text = "A&dd"
            Me.btnAddFilter.UseVisualStyleBackColor = True
            '
            'btnRemoveFilter
            '
            Me.btnRemoveFilter.AutoSize = True
            Me.btnRemoveFilter.Margin = New System.Windows.Forms.Padding(6, 0, 0, 0)
            Me.btnRemoveFilter.MinimumSize = New System.Drawing.Size(80, 28)
            Me.btnRemoveFilter.Name = "btnRemoveFilter"
            Me.btnRemoveFilter.Size = New System.Drawing.Size(80, 28)
            Me.btnRemoveFilter.TabIndex = 1
            Me.btnRemoveFilter.Text = "&Remove"
            Me.btnRemoveFilter.UseVisualStyleBackColor = True
            '
            'tpPackages
            '
            Me.tpPackages.BackColor = System.Drawing.Color.White
            Me.tpPackages.Controls.Add(Me.tblPackages)
            Me.tpPackages.Location = New System.Drawing.Point(4, 26)
            Me.tpPackages.Name = "tpPackages"
            Me.tpPackages.Padding = New System.Windows.Forms.Padding(12)
            Me.tpPackages.Size = New System.Drawing.Size(448, 504)
            Me.tpPackages.TabIndex = 2
            Me.tpPackages.Text = "Driver Packages"
            '
            'tblPackages
            '
            Me.tblPackages.ColumnCount = 1
            Me.tblPackages.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tblPackages.Controls.Add(Me.lblPackagesIntro, 0, 0)
            Me.tblPackages.Controls.Add(Me.lvPackages, 0, 1)
            Me.tblPackages.Controls.Add(Me.pnlPackageButtons, 0, 2)
            Me.tblPackages.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tblPackages.Location = New System.Drawing.Point(12, 12)
            Me.tblPackages.Margin = New System.Windows.Forms.Padding(0)
            Me.tblPackages.Name = "tblPackages"
            Me.tblPackages.RowCount = 3
            Me.tblPackages.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblPackages.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tblPackages.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblPackages.Size = New System.Drawing.Size(424, 480)
            Me.tblPackages.TabIndex = 0
            '
            'lblPackagesIntro
            '
            Me.lblPackagesIntro.AutoSize = True
            Me.lblPackagesIntro.Margin = New System.Windows.Forms.Padding(0, 0, 0, 6)
            Me.lblPackagesIntro.MaximumSize = New System.Drawing.Size(424, 0)
            Me.lblPackagesIntro.Name = "lblPackagesIntro"
            Me.lblPackagesIntro.Size = New System.Drawing.Size(200, 15)
            Me.lblPackagesIntro.TabIndex = 0
            Me.lblPackagesIntro.Text = "Driver packages in this group:"
            '
            'lvPackages
            '
            Me.lvPackages.BackColor = System.Drawing.Color.White
            Me.lvPackages.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.colPackage, Me.colClass, Me.colVersion, Me.colArchitecture})
            Me.lvPackages.Dock = System.Windows.Forms.DockStyle.Fill
            Me.lvPackages.FullRowSelect = True
            Me.lvPackages.HideSelection = False
            Me.lvPackages.Margin = New System.Windows.Forms.Padding(0)
            Me.lvPackages.Name = "lvPackages"
            Me.lvPackages.Size = New System.Drawing.Size(424, 400)
            Me.lvPackages.TabIndex = 1
            Me.lvPackages.UseCompatibleStateImageBehavior = False
            Me.lvPackages.View = System.Windows.Forms.View.Details
            '
            'colPackage
            '
            Me.colPackage.Text = "Driver package"
            Me.colPackage.Width = 160
            '
            'colClass
            '
            Me.colClass.Text = "Class"
            Me.colClass.Width = 90
            '
            'colVersion
            '
            Me.colVersion.Text = "Version"
            Me.colVersion.Width = 90
            '
            'colArchitecture
            '
            Me.colArchitecture.Text = "Architecture"
            Me.colArchitecture.Width = 80
            '
            'pnlPackageButtons
            '
            Me.pnlPackageButtons.AutoSize = True
            Me.pnlPackageButtons.Controls.Add(Me.btnRemovePackage)
            Me.pnlPackageButtons.Controls.Add(Me.btnAddPackage)
            Me.pnlPackageButtons.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlPackageButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
            Me.pnlPackageButtons.Margin = New System.Windows.Forms.Padding(0, 8, 0, 0)
            Me.pnlPackageButtons.Name = "pnlPackageButtons"
            Me.pnlPackageButtons.Size = New System.Drawing.Size(424, 28)
            Me.pnlPackageButtons.TabIndex = 2
            Me.pnlPackageButtons.WrapContents = False
            '
            'btnAddPackage
            '
            Me.btnAddPackage.AutoSize = True
            Me.btnAddPackage.Margin = New System.Windows.Forms.Padding(0, 0, 0, 0)
            Me.btnAddPackage.MinimumSize = New System.Drawing.Size(80, 28)
            Me.btnAddPackage.Name = "btnAddPackage"
            Me.btnAddPackage.Size = New System.Drawing.Size(80, 28)
            Me.btnAddPackage.TabIndex = 0
            Me.btnAddPackage.Text = "A&dd..."
            Me.btnAddPackage.UseVisualStyleBackColor = True
            '
            'btnRemovePackage
            '
            Me.btnRemovePackage.AutoSize = True
            Me.btnRemovePackage.Margin = New System.Windows.Forms.Padding(6, 0, 0, 0)
            Me.btnRemovePackage.MinimumSize = New System.Drawing.Size(80, 28)
            Me.btnRemovePackage.Name = "btnRemovePackage"
            Me.btnRemovePackage.Size = New System.Drawing.Size(80, 28)
            Me.btnRemovePackage.TabIndex = 1
            Me.btnRemovePackage.Text = "&Remove"
            Me.btnRemovePackage.UseVisualStyleBackColor = True
            '
            'tpAllSettings
            '
            Me.tpAllSettings.BackColor = System.Drawing.Color.White
            Me.tpAllSettings.Controls.Add(Me.pgSettings)
            Me.tpAllSettings.Controls.Add(Me.pnlJson)
            Me.tpAllSettings.Location = New System.Drawing.Point(4, 26)
            Me.tpAllSettings.Name = "tpAllSettings"
            Me.tpAllSettings.Padding = New System.Windows.Forms.Padding(8)
            Me.tpAllSettings.Size = New System.Drawing.Size(448, 504)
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
            Me.pgSettings.Size = New System.Drawing.Size(432, 488)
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
            Me.pnlJson.Size = New System.Drawing.Size(432, 36)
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
            Me.lblError.MaximumSize = New System.Drawing.Size(480, 0)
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
            Me.pnlButtons.Size = New System.Drawing.Size(480, 56)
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
            'DriverGroupPropertiesDialog
            '
            Me.AcceptButton = Me.btnOk
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.CancelButton = Me.btnCancel
            Me.ClientSize = New System.Drawing.Size(480, 602)
            Me.Controls.Add(Me.pnlBody)
            Me.Controls.Add(Me.lblError)
            Me.Controls.Add(Me.pnlButtons)
            Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "DriverGroupPropertiesDialog"
            Me.ShowIcon = False
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
            Me.Text = "Driver Group Properties"
            Me.pnlBody.ResumeLayout(False)
            Me.tabProperties.ResumeLayout(False)
            Me.tpGeneral.ResumeLayout(False)
            Me.tpGeneral.PerformLayout()
            Me.tblGeneral.ResumeLayout(False)
            Me.tblGeneral.PerformLayout()
            Me.tpFilters.ResumeLayout(False)
            Me.tpFilters.PerformLayout()
            Me.tblFilters.ResumeLayout(False)
            Me.tblFilters.PerformLayout()
            Me.pnlFilterButtons.ResumeLayout(False)
            Me.pnlFilterButtons.PerformLayout()
            Me.tpPackages.ResumeLayout(False)
            Me.tpPackages.PerformLayout()
            Me.tblPackages.ResumeLayout(False)
            Me.tblPackages.PerformLayout()
            Me.pnlPackageButtons.ResumeLayout(False)
            Me.pnlPackageButtons.PerformLayout()
            Me.tpAllSettings.ResumeLayout(False)
            Me.tpAllSettings.PerformLayout()
            Me.pnlJson.ResumeLayout(False)
            Me.pnlJson.PerformLayout()
            Me.pnlButtons.ResumeLayout(False)
            Me.pnlButtons.PerformLayout()
            CType(Me.picGroup, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.grdFilters, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents pnlBody As SdsManager.ThemedPanel
        Friend WithEvents tabProperties As SdsManager.ThemedTabControl
        Friend WithEvents tpGeneral As SdsManager.ThemedTabPage
        Friend WithEvents tblGeneral As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents picGroup As SdsManager.ThemedPictureBox
        Friend WithEvents txtName As SdsManager.ThemedTextBox
        Friend WithEvents sepName As SdsManager.ThemedPanel
        Friend WithEvents chkEnabled As SdsManager.ThemedCheckBox
        Friend WithEvents lblDescriptionCaption As SdsManager.ThemedLabel
        Friend WithEvents txtDescription As SdsManager.ThemedTextBox
        Friend WithEvents lblApplicabilityCaption As SdsManager.ThemedLabel
        Friend WithEvents cboApplicability As SdsManager.ThemedComboBox
        Friend WithEvents sepDetails As SdsManager.ThemedPanel
        Friend WithEvents lblPackagesCaption As SdsManager.ThemedLabel
        Friend WithEvents lblPackages As SdsManager.ThemedLabel
        Friend WithEvents lblFiltersCaption As SdsManager.ThemedLabel
        Friend WithEvents lblFilters As SdsManager.ThemedLabel
        Friend WithEvents lblCreatedCaption As SdsManager.ThemedLabel
        Friend WithEvents lblCreated As SdsManager.ThemedLabel
        Friend WithEvents lblIdCaption As SdsManager.ThemedLabel
        Friend WithEvents lblId As SdsManager.ThemedLabel
        Friend WithEvents tpFilters As SdsManager.ThemedTabPage
        Friend WithEvents tblFilters As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents lblFiltersIntro As SdsManager.ThemedLabel
        Friend WithEvents grdFilters As System.Windows.Forms.DataGridView
        Friend WithEvents colType As System.Windows.Forms.DataGridViewComboBoxColumn
        Friend WithEvents colPolicy As System.Windows.Forms.DataGridViewComboBoxColumn
        Friend WithEvents colValues As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents pnlFilterButtons As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnAddFilter As SdsManager.ThemedButton
        Friend WithEvents btnRemoveFilter As SdsManager.ThemedButton
        Friend WithEvents tpPackages As SdsManager.ThemedTabPage
        Friend WithEvents tblPackages As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents lblPackagesIntro As SdsManager.ThemedLabel
        Friend WithEvents lvPackages As SdsManager.ThemedListView
        Friend WithEvents colPackage As System.Windows.Forms.ColumnHeader
        Friend WithEvents colClass As System.Windows.Forms.ColumnHeader
        Friend WithEvents colVersion As System.Windows.Forms.ColumnHeader
        Friend WithEvents colArchitecture As System.Windows.Forms.ColumnHeader
        Friend WithEvents pnlPackageButtons As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnAddPackage As SdsManager.ThemedButton
        Friend WithEvents btnRemovePackage As SdsManager.ThemedButton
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
