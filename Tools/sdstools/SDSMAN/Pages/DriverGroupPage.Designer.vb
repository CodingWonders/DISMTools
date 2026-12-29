Namespace Pages

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class DriverGroupPage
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
            Me.lblLead = New SdsManager.ThemedLabel()
            Me.pnlContent = New SdsManager.ThemedPanel()
            Me.tsActions = New SdsManager.Controls.ActionSidebar()
            Me.lblDriverGroupActions = New System.Windows.Forms.ToolStripLabel()
            Me.lblSelectedPackageActions = New System.Windows.Forms.ToolStripLabel()
            Me.sep1 = New System.Windows.Forms.ToolStripSeparator()
            Me.btnAddPackages = New System.Windows.Forms.ToolStripButton()
            Me.btnRefresh = New System.Windows.Forms.ToolStripButton()
            Me.btnGroupProperties = New System.Windows.Forms.ToolStripButton()
            Me.btnDetails = New System.Windows.Forms.ToolStripButton()
            Me.btnRemove = New System.Windows.Forms.ToolStripButton()
            Me.gridPackages = New SdsManager.Controls.ItemGrid()
            Me.colName = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colFolder = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colInf = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colClass = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colProvider = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colVersion = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colArch = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colSize = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colState = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.pnlContent.SuspendLayout()
            Me.tsActions.SuspendLayout()
            CType(Me.gridPackages, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'lblLead
            '
            Me.lblLead.AutoEllipsis = True
            Me.lblLead.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblLead.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblLead.Name = "lblLead"
            Me.lblLead.Size = New System.Drawing.Size(852, 28)
            Me.lblLead.TabIndex = 0
            Me.lblLead.Text = "The driver packages of the group."
            '
            'tsActions
            '
            Me.tsActions.Dock = System.Windows.Forms.DockStyle.Right
            Me.tsActions.BackColor = System.Drawing.Color.White
            Me.tsActions.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
            Me.tsActions.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.lblDriverGroupActions, Me.btnAddPackages, Me.btnRefresh, Me.btnGroupProperties, Me.lblSelectedPackageActions, Me.btnDetails, Me.sep1, Me.btnRemove})
            Me.tsActions.Name = "tsActions"
            Me.tsActions.Padding = New System.Windows.Forms.Padding(12, 10, 8, 8)
            Me.tsActions.RenderMode = System.Windows.Forms.ToolStripRenderMode.System
            Me.tsActions.Size = New System.Drawing.Size(180, 560)
            Me.tsActions.TabIndex = 1
            '
            'lblDriverGroupActions
            '
            Me.lblDriverGroupActions.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblDriverGroupActions.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblDriverGroupActions.Name = "lblDriverGroupActions"
            Me.lblDriverGroupActions.Size = New System.Drawing.Size(156, 26)
            Me.lblDriverGroupActions.Text = "Driver group"
            '
            'lblSelectedPackageActions
            '
            Me.lblSelectedPackageActions.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblSelectedPackageActions.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblSelectedPackageActions.Name = "lblSelectedPackageActions"
            Me.lblSelectedPackageActions.Size = New System.Drawing.Size(156, 26)
            Me.lblSelectedPackageActions.Text = "Selected package"
            '
            'sep1
            '
            Me.sep1.Name = "sep1"
            Me.sep1.Size = New System.Drawing.Size(156, 6)
            '
            'btnAddPackages
            '
            Me.btnAddPackages.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnAddPackages.Name = "btnAddPackages"
            Me.btnAddPackages.Text = "Add packages"
            Me.btnAddPackages.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnAddPackages.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(95, Byte), Integer), CType(CType(184, Byte), Integer))
            '
            'btnRefresh
            '
            Me.btnRefresh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnRefresh.Name = "btnRefresh"
            Me.btnRefresh.Text = "Refresh"
            '
            'btnGroupProperties
            '
            Me.btnGroupProperties.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnGroupProperties.Name = "btnGroupProperties"
            Me.btnGroupProperties.Text = "Group properties"
            '
            'btnDetails
            '
            Me.btnDetails.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnDetails.Name = "btnDetails"
            Me.btnDetails.Text = "Properties"
            '
            'btnRemove
            '
            Me.btnRemove.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnRemove.Name = "btnRemove"
            Me.btnRemove.Text = "Remove from group"
            '
            'gridPackages
            '
            Me.gridPackages.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colName, Me.colFolder, Me.colInf, Me.colClass, Me.colProvider, Me.colVersion, Me.colArch, Me.colSize, Me.colState})
            Me.gridPackages.Dock = System.Windows.Forms.DockStyle.Fill
            Me.gridPackages.EmptyText = "No packages in this group. Use ""Add packages"" to add some."
            Me.gridPackages.Name = "gridPackages"
            Me.gridPackages.TabIndex = 2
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
            Me.colFolder.Width = 200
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
            Me.colClass.Width = 100
            '
            'colProvider
            '
            Me.colProvider.HeaderText = "Provider"
            Me.colProvider.Name = "colProvider"
            Me.colProvider.ReadOnly = True
            Me.colProvider.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colProvider.Width = 130
            '
            'colVersion
            '
            Me.colVersion.HeaderText = "Version"
            Me.colVersion.Name = "colVersion"
            Me.colVersion.ReadOnly = True
            Me.colVersion.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colVersion.Width = 150
            '
            'colArch
            '
            Me.colArch.HeaderText = "Arch"
            Me.colArch.Name = "colArch"
            Me.colArch.ReadOnly = True
            Me.colArch.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colArch.Width = 60
            '
            'colSize
            '
            Me.colSize.HeaderText = "Size"
            Me.colSize.Name = "colSize"
            Me.colSize.ReadOnly = True
            Me.colSize.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colSize.Width = 75
            '
            'colState
            '
            Me.colState.HeaderText = "State"
            Me.colState.Name = "colState"
            Me.colState.ReadOnly = True
            Me.colState.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colState.Width = 150
            '
            'pnlContent
            '
            Me.pnlContent.Controls.Add(Me.gridPackages)
            Me.pnlContent.Controls.Add(Me.lblLead)
            Me.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlContent.Location = New System.Drawing.Point(0, 0)
            Me.pnlContent.Name = "pnlContent"
            Me.pnlContent.Padding = New System.Windows.Forms.Padding(24, 12, 24, 12)
            Me.pnlContent.Size = New System.Drawing.Size(720, 560)
            Me.pnlContent.TabIndex = 0
            '
            'DriverGroupPage
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.Controls.Add(Me.pnlContent)
            Me.Controls.Add(Me.tsActions)
            Me.Name = "DriverGroupPage"
            Me.Size = New System.Drawing.Size(900, 560)
            CType(Me.gridPackages, System.ComponentModel.ISupportInitialize).EndInit()
            Me.pnlContent.ResumeLayout(False)
            Me.pnlContent.PerformLayout()
            Me.tsActions.ResumeLayout(False)
            Me.tsActions.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

        Friend WithEvents lblLead As SdsManager.ThemedLabel
        Friend WithEvents pnlContent As SdsManager.ThemedPanel
        Friend WithEvents tsActions As SdsManager.Controls.ActionSidebar
        Friend WithEvents lblDriverGroupActions As System.Windows.Forms.ToolStripLabel
        Friend WithEvents lblSelectedPackageActions As System.Windows.Forms.ToolStripLabel
        Friend WithEvents sep1 As System.Windows.Forms.ToolStripSeparator
        Friend WithEvents btnAddPackages As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnRefresh As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnGroupProperties As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnDetails As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnRemove As System.Windows.Forms.ToolStripButton
        Friend WithEvents gridPackages As SdsManager.Controls.ItemGrid
        Friend WithEvents colName As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colFolder As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colInf As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colClass As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colProvider As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colVersion As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colArch As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colSize As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colState As System.Windows.Forms.DataGridViewTextBoxColumn

    End Class

End Namespace
