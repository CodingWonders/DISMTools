Namespace Pages

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class DriverGroupsPage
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
            Me.gridGroups = New SdsManager.Controls.ItemGrid()
            Me.colName = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colDescription = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colEnabled = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colApplicability = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colFilters = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colPackages = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colCreated = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.tsActions = New SdsManager.Controls.ActionSidebar()
            Me.lblDriverGroupsActions = New System.Windows.Forms.ToolStripLabel()
            Me.btnNewGroup = New System.Windows.Forms.ToolStripButton()
            Me.btnRefresh = New System.Windows.Forms.ToolStripButton()
            Me.lblSelectedGroupActions = New System.Windows.Forms.ToolStripLabel()
            Me.btnPackages = New System.Windows.Forms.ToolStripButton()
            Me.btnDetails = New System.Windows.Forms.ToolStripButton()
            Me.sep1 = New System.Windows.Forms.ToolStripSeparator()
            Me.btnDelete = New System.Windows.Forms.ToolStripButton()
            Me.pnlContent.SuspendLayout()
            CType(Me.gridGroups, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tsActions.SuspendLayout()
            Me.SuspendLayout()
            '
            'pnlContent
            '
            Me.pnlContent.Controls.Add(Me.gridGroups)
            Me.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlContent.Location = New System.Drawing.Point(0, 0)
            Me.pnlContent.Name = "pnlContent"
            Me.pnlContent.Padding = New System.Windows.Forms.Padding(24, 12, 24, 12)
            Me.pnlContent.Size = New System.Drawing.Size(720, 560)
            Me.pnlContent.TabIndex = 0
            '
            'gridGroups
            '
            Me.gridGroups.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colName, Me.colDescription, Me.colEnabled, Me.colApplicability, Me.colFilters, Me.colPackages, Me.colCreated})
            Me.gridGroups.Dock = System.Windows.Forms.DockStyle.Fill
            Me.gridGroups.EmptyText = "No driver groups."
            Me.gridGroups.Location = New System.Drawing.Point(24, 12)
            Me.gridGroups.Name = "gridGroups"
            Me.gridGroups.Size = New System.Drawing.Size(672, 536)
            Me.gridGroups.TabIndex = 2
            '
            'colName
            '
            Me.colName.HeaderText = "Name"
            Me.colName.Name = "colName"
            Me.colName.ReadOnly = True
            Me.colName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colName.Width = 180
            '
            'colDescription
            '
            Me.colDescription.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
            Me.colDescription.HeaderText = "Description"
            Me.colDescription.MinimumWidth = 120
            Me.colDescription.Name = "colDescription"
            Me.colDescription.ReadOnly = True
            Me.colDescription.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            '
            'colEnabled
            '
            Me.colEnabled.HeaderText = "Enabled"
            Me.colEnabled.Name = "colEnabled"
            Me.colEnabled.ReadOnly = True
            Me.colEnabled.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colEnabled.Width = 80
            '
            'colApplicability
            '
            Me.colApplicability.HeaderText = "Applicability"
            Me.colApplicability.Name = "colApplicability"
            Me.colApplicability.ReadOnly = True
            Me.colApplicability.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            '
            'colFilters
            '
            Me.colFilters.HeaderText = "Filters"
            Me.colFilters.Name = "colFilters"
            Me.colFilters.ReadOnly = True
            Me.colFilters.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colFilters.Width = 260
            '
            'colPackages
            '
            Me.colPackages.HeaderText = "Packages"
            Me.colPackages.Name = "colPackages"
            Me.colPackages.ReadOnly = True
            Me.colPackages.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colPackages.Width = 70
            '
            'colCreated
            '
            Me.colCreated.HeaderText = "Created"
            Me.colCreated.Name = "colCreated"
            Me.colCreated.ReadOnly = True
            Me.colCreated.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colCreated.Width = 130
            '
            'tsActions
            '
            Me.tsActions.AccessibleName = "Actions"
            Me.tsActions.AutoSize = False
            Me.tsActions.BackColor = System.Drawing.Color.White
            Me.tsActions.Dock = System.Windows.Forms.DockStyle.Right
            Me.tsActions.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
            Me.tsActions.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.lblDriverGroupsActions, Me.btnNewGroup, Me.btnRefresh, Me.lblSelectedGroupActions, Me.btnPackages, Me.btnDetails, Me.sep1, Me.btnDelete})
            Me.tsActions.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.VerticalStackWithOverflow
            Me.tsActions.Location = New System.Drawing.Point(720, 0)
            Me.tsActions.Name = "tsActions"
            Me.tsActions.Padding = New System.Windows.Forms.Padding(12, 10, 8, 8)
            Me.tsActions.RenderMode = System.Windows.Forms.ToolStripRenderMode.System
            Me.tsActions.Size = New System.Drawing.Size(180, 560)
            Me.tsActions.TabIndex = 1
            Me.tsActions.TabStop = True
            '
            'lblDriverGroupsActions
            '
            Me.lblDriverGroupsActions.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblDriverGroupsActions.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblDriverGroupsActions.Name = "lblDriverGroupsActions"
            Me.lblDriverGroupsActions.Size = New System.Drawing.Size(160, 26)
            Me.lblDriverGroupsActions.Text = "Driver groups"
            Me.lblDriverGroupsActions.TextAlign = System.Drawing.ContentAlignment.BottomLeft
            '
            'btnNewGroup
            '
            Me.btnNewGroup.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnNewGroup.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnNewGroup.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(95, Byte), Integer), CType(CType(184, Byte), Integer))
            Me.btnNewGroup.Name = "btnNewGroup"
            Me.btnNewGroup.Size = New System.Drawing.Size(160, 26)
            Me.btnNewGroup.Text = "New group"
            Me.btnNewGroup.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'btnRefresh
            '
            Me.btnRefresh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnRefresh.Name = "btnRefresh"
            Me.btnRefresh.Size = New System.Drawing.Size(160, 26)
            Me.btnRefresh.Text = "Refresh"
            Me.btnRefresh.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'lblSelectedGroupActions
            '
            Me.lblSelectedGroupActions.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblSelectedGroupActions.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblSelectedGroupActions.Name = "lblSelectedGroupActions"
            Me.lblSelectedGroupActions.Size = New System.Drawing.Size(160, 26)
            Me.lblSelectedGroupActions.Text = "Selected group"
            Me.lblSelectedGroupActions.TextAlign = System.Drawing.ContentAlignment.BottomLeft
            '
            'btnPackages
            '
            Me.btnPackages.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnPackages.Name = "btnPackages"
            Me.btnPackages.Size = New System.Drawing.Size(160, 26)
            Me.btnPackages.Text = "Show packages"
            Me.btnPackages.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'btnDetails
            '
            Me.btnDetails.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnDetails.Name = "btnDetails"
            Me.btnDetails.Size = New System.Drawing.Size(160, 26)
            Me.btnDetails.Text = "Properties"
            Me.btnDetails.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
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
            'DriverGroupsPage
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.Controls.Add(Me.pnlContent)
            Me.Controls.Add(Me.tsActions)
            Me.Name = "DriverGroupsPage"
            Me.Size = New System.Drawing.Size(900, 560)
            Me.Controls.SetChildIndex(Me.tsActions, 0)
            Me.Controls.SetChildIndex(Me.pnlContent, 0)
            Me.pnlContent.ResumeLayout(False)
            CType(Me.gridGroups, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tsActions.ResumeLayout(False)
            Me.tsActions.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents pnlContent As SdsManager.ThemedPanel
        Friend WithEvents tsActions As SdsManager.Controls.ActionSidebar
        Friend WithEvents lblDriverGroupsActions As System.Windows.Forms.ToolStripLabel
        Friend WithEvents lblSelectedGroupActions As System.Windows.Forms.ToolStripLabel
        Friend WithEvents sep1 As System.Windows.Forms.ToolStripSeparator
        Friend WithEvents btnNewGroup As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnRefresh As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnDetails As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnPackages As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnDelete As System.Windows.Forms.ToolStripButton
        Friend WithEvents gridGroups As SdsManager.Controls.ItemGrid
        Friend WithEvents colName As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colDescription As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colEnabled As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colApplicability As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colFilters As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colPackages As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colCreated As System.Windows.Forms.DataGridViewTextBoxColumn

    End Class

End Namespace
