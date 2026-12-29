Namespace Pages

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class DriversPage
        Inherits SdsManager.Pages.SdsPage

        'UserControl overrides dispose to clean up the component list.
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
            Me.pnlContent = New SdsManager.ThemedPanel()
            Me.gridDrivers = New SdsManager.Controls.ItemGrid()
            Me.colName = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colFolder = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colInf = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colClass = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colProvider = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colVersion = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colArch = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colHardwareIds = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colSize = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colGroups = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colState = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.tsFilters = New System.Windows.Forms.ToolStrip()
            Me.lblArchitecture = New System.Windows.Forms.ToolStripLabel()
            Me.cboArchitecture = New System.Windows.Forms.ToolStripComboBox()
            Me.lblClass = New System.Windows.Forms.ToolStripLabel()
            Me.txtClass = New System.Windows.Forms.ToolStripTextBox()
            Me.lblDriverGroup = New System.Windows.Forms.ToolStripLabel()
            Me.cboDriverGroup = New System.Windows.Forms.ToolStripComboBox()
            Me.lblEnabled = New System.Windows.Forms.ToolStripLabel()
            Me.cboEnabled = New System.Windows.Forms.ToolStripComboBox()
            Me.txtSearch = New System.Windows.Forms.ToolStripTextBox()
            Me.btnApplyFilters = New System.Windows.Forms.ToolStripButton()
            Me.tsActions = New SdsManager.Controls.ActionSidebar()
            Me.lblDriverPackagesActions = New System.Windows.Forms.ToolStripLabel()
            Me.btnImport = New System.Windows.Forms.ToolStripButton()
            Me.btnAddPack = New System.Windows.Forms.ToolStripButton()
            Me.btnRefresh = New System.Windows.Forms.ToolStripButton()
            Me.lblSelectedPackageActions = New System.Windows.Forms.ToolStripLabel()
            Me.btnDetails = New System.Windows.Forms.ToolStripButton()
            Me.btnToggle = New System.Windows.Forms.ToolStripButton()
            Me.btnAddToGroup = New System.Windows.Forms.ToolStripButton()
            Me.sep1 = New System.Windows.Forms.ToolStripSeparator()
            Me.btnDelete = New System.Windows.Forms.ToolStripButton()
            Me.pnlContent.SuspendLayout()
            CType(Me.gridDrivers, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tsFilters.SuspendLayout()
            Me.tsActions.SuspendLayout()
            Me.SuspendLayout()
            '
            'pnlContent
            '
            Me.pnlContent.Controls.Add(Me.gridDrivers)
            Me.pnlContent.Controls.Add(Me.tsFilters)
            Me.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlContent.Location = New System.Drawing.Point(0, 0)
            Me.pnlContent.Name = "pnlContent"
            Me.pnlContent.Padding = New System.Windows.Forms.Padding(24, 12, 24, 12)
            Me.pnlContent.Size = New System.Drawing.Size(720, 560)
            Me.pnlContent.TabIndex = 0
            '
            'gridDrivers
            '
            Me.gridDrivers.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colName, Me.colFolder, Me.colInf, Me.colClass, Me.colProvider, Me.colVersion, Me.colArch, Me.colHardwareIds, Me.colSize, Me.colGroups, Me.colState})
            Me.gridDrivers.Dock = System.Windows.Forms.DockStyle.Fill
            Me.gridDrivers.EmptyText = "No driver packages match."
            Me.gridDrivers.Location = New System.Drawing.Point(24, 41)
            Me.gridDrivers.Name = "gridDrivers"
            Me.gridDrivers.Size = New System.Drawing.Size(672, 507)
            Me.gridDrivers.TabIndex = 3
            '
            'colName
            '
            Me.colName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
            Me.colName.HeaderText = "Name"
            Me.colName.MinimumWidth = 120
            Me.colName.Name = "colName"
            Me.colName.ReadOnly = True
            Me.colName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            '
            'colFolder
            '
            Me.colFolder.HeaderText = "Folder"
            Me.colFolder.Name = "colFolder"
            Me.colFolder.ReadOnly = True
            Me.colFolder.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colFolder.Width = 220
            '
            'colInf
            '
            Me.colInf.HeaderText = "INF"
            Me.colInf.Name = "colInf"
            Me.colInf.ReadOnly = True
            Me.colInf.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colInf.Width = 110
            '
            'colClass
            '
            Me.colClass.HeaderText = "Class"
            Me.colClass.Name = "colClass"
            Me.colClass.ReadOnly = True
            Me.colClass.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colClass.Width = 90
            '
            'colProvider
            '
            Me.colProvider.HeaderText = "Provider"
            Me.colProvider.Name = "colProvider"
            Me.colProvider.ReadOnly = True
            Me.colProvider.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colProvider.Width = 120
            '
            'colVersion
            '
            Me.colVersion.HeaderText = "Version"
            Me.colVersion.Name = "colVersion"
            Me.colVersion.ReadOnly = True
            Me.colVersion.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colVersion.Width = 130
            '
            'colArch
            '
            Me.colArch.HeaderText = "Arch"
            Me.colArch.Name = "colArch"
            Me.colArch.ReadOnly = True
            Me.colArch.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colArch.Width = 60
            '
            'colHardwareIds
            '
            Me.colHardwareIds.HeaderText = "HW ids"
            Me.colHardwareIds.Name = "colHardwareIds"
            Me.colHardwareIds.ReadOnly = True
            Me.colHardwareIds.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colHardwareIds.Width = 60
            '
            'colSize
            '
            Me.colSize.HeaderText = "Size"
            Me.colSize.Name = "colSize"
            Me.colSize.ReadOnly = True
            Me.colSize.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colSize.Width = 70
            '
            'colGroups
            '
            Me.colGroups.HeaderText = "Groups"
            Me.colGroups.Name = "colGroups"
            Me.colGroups.ReadOnly = True
            Me.colGroups.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colGroups.Width = 120
            '
            'colState
            '
            Me.colState.HeaderText = "State"
            Me.colState.Name = "colState"
            Me.colState.ReadOnly = True
            Me.colState.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colState.Width = 150
            '
            'tsFilters
            '
            Me.tsFilters.BackColor = System.Drawing.Color.White
            Me.tsFilters.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
            Me.tsFilters.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.lblArchitecture, Me.cboArchitecture, Me.lblClass, Me.txtClass, Me.lblDriverGroup, Me.cboDriverGroup, Me.lblEnabled, Me.cboEnabled, Me.txtSearch, Me.btnApplyFilters})
            Me.tsFilters.Location = New System.Drawing.Point(24, 12)
            Me.tsFilters.Name = "tsFilters"
            Me.tsFilters.Padding = New System.Windows.Forms.Padding(0, 0, 0, 4)
            Me.tsFilters.RenderMode = System.Windows.Forms.ToolStripRenderMode.System
            Me.tsFilters.Size = New System.Drawing.Size(672, 29)
            Me.tsFilters.TabIndex = 2
            '
            'lblArchitecture
            '
            Me.lblArchitecture.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblArchitecture.Name = "lblArchitecture"
            Me.lblArchitecture.Size = New System.Drawing.Size(72, 22)
            Me.lblArchitecture.Text = "Architecture"
            '
            'cboArchitecture
            '
            Me.cboArchitecture.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboArchitecture.Name = "cboArchitecture"
            Me.cboArchitecture.Size = New System.Drawing.Size(80, 25)
            '
            'lblClass
            '
            Me.lblClass.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblClass.Name = "lblClass"
            Me.lblClass.Size = New System.Drawing.Size(34, 22)
            Me.lblClass.Text = "Class"
            '
            'txtClass
            '
            Me.txtClass.Name = "txtClass"
            Me.txtClass.Size = New System.Drawing.Size(100, 25)
            '
            'lblDriverGroup
            '
            Me.lblDriverGroup.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblDriverGroup.Name = "lblDriverGroup"
            Me.lblDriverGroup.Size = New System.Drawing.Size(40, 22)
            Me.lblDriverGroup.Text = "Group"
            '
            'cboDriverGroup
            '
            Me.cboDriverGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboDriverGroup.Name = "cboDriverGroup"
            Me.cboDriverGroup.Size = New System.Drawing.Size(130, 25)
            '
            'lblEnabled
            '
            Me.lblEnabled.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblEnabled.Name = "lblEnabled"
            Me.lblEnabled.Size = New System.Drawing.Size(33, 22)
            Me.lblEnabled.Text = "State"
            '
            'cboEnabled
            '
            Me.cboEnabled.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboEnabled.Name = "cboEnabled"
            Me.cboEnabled.Size = New System.Drawing.Size(90, 25)
            '
            'txtSearch
            '
            Me.txtSearch.Name = "txtSearch"
            Me.txtSearch.Size = New System.Drawing.Size(180, 23)
            '
            'btnApplyFilters
            '
            Me.btnApplyFilters.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnApplyFilters.Name = "btnApplyFilters"
            Me.btnApplyFilters.Size = New System.Drawing.Size(74, 19)
            Me.btnApplyFilters.Text = "Apply filters"
            '
            'tsActions
            '
            Me.tsActions.AccessibleName = "Actions"
            Me.tsActions.AutoSize = False
            Me.tsActions.BackColor = System.Drawing.Color.White
            Me.tsActions.Dock = System.Windows.Forms.DockStyle.Right
            Me.tsActions.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
            Me.tsActions.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.lblDriverPackagesActions, Me.btnImport, Me.btnAddPack, Me.btnRefresh, Me.lblSelectedPackageActions, Me.btnDetails, Me.btnToggle, Me.btnAddToGroup, Me.sep1, Me.btnDelete})
            Me.tsActions.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.VerticalStackWithOverflow
            Me.tsActions.Location = New System.Drawing.Point(720, 0)
            Me.tsActions.Name = "tsActions"
            Me.tsActions.Padding = New System.Windows.Forms.Padding(12, 10, 8, 8)
            Me.tsActions.RenderMode = System.Windows.Forms.ToolStripRenderMode.System
            Me.tsActions.Size = New System.Drawing.Size(180, 560)
            Me.tsActions.TabIndex = 1
            Me.tsActions.TabStop = True
            '
            'lblDriverPackagesActions
            '
            Me.lblDriverPackagesActions.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblDriverPackagesActions.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblDriverPackagesActions.Name = "lblDriverPackagesActions"
            Me.lblDriverPackagesActions.Size = New System.Drawing.Size(160, 26)
            Me.lblDriverPackagesActions.Text = "Driver packages"
            Me.lblDriverPackagesActions.TextAlign = System.Drawing.ContentAlignment.BottomLeft
            '
            'btnImport
            '
            Me.btnImport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnImport.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnImport.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(95, Byte), Integer), CType(CType(184, Byte), Integer))
            Me.btnImport.Name = "btnImport"
            Me.btnImport.Size = New System.Drawing.Size(160, 26)
            Me.btnImport.Text = "Add drivers"
            Me.btnImport.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'btnAddPack
            '
            Me.btnAddPack.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnAddPack.Name = "btnAddPack"
            Me.btnAddPack.Size = New System.Drawing.Size(160, 26)
            Me.btnAddPack.Text = "Add driver pack"
            Me.btnAddPack.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'btnRefresh
            '
            Me.btnRefresh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnRefresh.Name = "btnRefresh"
            Me.btnRefresh.Size = New System.Drawing.Size(160, 26)
            Me.btnRefresh.Text = "Refresh"
            Me.btnRefresh.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'lblSelectedPackageActions
            '
            Me.lblSelectedPackageActions.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblSelectedPackageActions.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblSelectedPackageActions.Name = "lblSelectedPackageActions"
            Me.lblSelectedPackageActions.Size = New System.Drawing.Size(160, 26)
            Me.lblSelectedPackageActions.Text = "Selected package"
            Me.lblSelectedPackageActions.TextAlign = System.Drawing.ContentAlignment.BottomLeft
            '
            'btnDetails
            '
            Me.btnDetails.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnDetails.Name = "btnDetails"
            Me.btnDetails.Size = New System.Drawing.Size(160, 26)
            Me.btnDetails.Text = "Properties"
            Me.btnDetails.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'btnToggle
            '
            Me.btnToggle.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnToggle.Name = "btnToggle"
            Me.btnToggle.Size = New System.Drawing.Size(160, 26)
            Me.btnToggle.Text = "Disable"
            Me.btnToggle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'btnAddToGroup
            '
            Me.btnAddToGroup.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnAddToGroup.Name = "btnAddToGroup"
            Me.btnAddToGroup.Size = New System.Drawing.Size(160, 26)
            Me.btnAddToGroup.Text = "Add to group"
            Me.btnAddToGroup.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'sep1
            '
            Me.sep1.Name = "sep1"
            Me.sep1.Size = New System.Drawing.Size(159, 6)
            '
            'btnDelete
            '
            Me.btnDelete.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnDelete.Name = "btnDelete"
            Me.btnDelete.Size = New System.Drawing.Size(160, 26)
            Me.btnDelete.Text = "Delete"
            Me.btnDelete.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'DriversPage
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.Controls.Add(Me.pnlContent)
            Me.Controls.Add(Me.tsActions)
            Me.Name = "DriversPage"
            Me.Size = New System.Drawing.Size(900, 560)
            Me.Controls.SetChildIndex(Me.tsActions, 0)
            Me.Controls.SetChildIndex(Me.pnlContent, 0)
            Me.pnlContent.ResumeLayout(False)
            Me.pnlContent.PerformLayout()
            CType(Me.gridDrivers, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tsFilters.ResumeLayout(False)
            Me.tsFilters.PerformLayout()
            Me.tsActions.ResumeLayout(False)
            Me.tsActions.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents pnlContent As SdsManager.ThemedPanel
        Friend WithEvents tsActions As SdsManager.Controls.ActionSidebar
        Friend WithEvents lblDriverPackagesActions As System.Windows.Forms.ToolStripLabel
        Friend WithEvents lblSelectedPackageActions As System.Windows.Forms.ToolStripLabel
        Friend WithEvents sep1 As System.Windows.Forms.ToolStripSeparator
        Friend WithEvents btnImport As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnAddPack As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnRefresh As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnDetails As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnToggle As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnAddToGroup As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnDelete As System.Windows.Forms.ToolStripButton
        Friend WithEvents tsFilters As System.Windows.Forms.ToolStrip
        Friend WithEvents lblArchitecture As System.Windows.Forms.ToolStripLabel
        Friend WithEvents cboArchitecture As System.Windows.Forms.ToolStripComboBox
        Friend WithEvents lblClass As System.Windows.Forms.ToolStripLabel
        Friend WithEvents txtClass As System.Windows.Forms.ToolStripTextBox
        Friend WithEvents lblDriverGroup As System.Windows.Forms.ToolStripLabel
        Friend WithEvents cboDriverGroup As System.Windows.Forms.ToolStripComboBox
        Friend WithEvents lblEnabled As System.Windows.Forms.ToolStripLabel
        Friend WithEvents cboEnabled As System.Windows.Forms.ToolStripComboBox
        Friend WithEvents txtSearch As System.Windows.Forms.ToolStripTextBox
        Friend WithEvents btnApplyFilters As System.Windows.Forms.ToolStripButton
        Friend WithEvents gridDrivers As SdsManager.Controls.ItemGrid
        Friend WithEvents colName As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colFolder As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colInf As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colClass As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colProvider As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colVersion As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colArch As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colHardwareIds As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colSize As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colGroups As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colState As System.Windows.Forms.DataGridViewTextBoxColumn

    End Class

End Namespace
