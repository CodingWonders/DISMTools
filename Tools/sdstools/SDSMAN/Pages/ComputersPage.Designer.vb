Namespace Pages

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class ComputersPage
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
            Me.tsFilters = New System.Windows.Forms.ToolStrip()
            Me.txtSearch = New System.Windows.Forms.ToolStripTextBox()
            Me.btnSearch = New System.Windows.Forms.ToolStripButton()
            Me.pnlContent = New SdsManager.ThemedPanel()
            Me.gridComputers = New SdsManager.Controls.ItemGrid()
            Me.colName = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colDescription = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colMac = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colGuid = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colArch = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colDomain = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colOrigin = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colDirectory = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colLastSeen = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.tsActions = New SdsManager.Controls.ActionSidebar()
            Me.lblKnownComputersActions = New System.Windows.Forms.ToolStripLabel()
            Me.btnAdd = New System.Windows.Forms.ToolStripButton()
            Me.lblSelectedComputerActions = New System.Windows.Forms.ToolStripLabel()
            Me.btnDetails = New System.Windows.Forms.ToolStripButton()
            Me.btnUnattend = New System.Windows.Forms.ToolStripButton()
            Me.btnSync = New System.Windows.Forms.ToolStripButton()
            Me.sep1 = New System.Windows.Forms.ToolStripSeparator()
            Me.btnDelete = New System.Windows.Forms.ToolStripButton()
            Me.tsFilters.SuspendLayout()
            Me.pnlContent.SuspendLayout()
            CType(Me.gridComputers, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tsActions.SuspendLayout()
            Me.SuspendLayout()
            '
            'tsFilters
            '
            Me.tsFilters.BackColor = System.Drawing.Color.White
            Me.tsFilters.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
            Me.tsFilters.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.txtSearch, Me.btnSearch})
            Me.tsFilters.Location = New System.Drawing.Point(24, 12)
            Me.tsFilters.Name = "tsFilters"
            Me.tsFilters.Padding = New System.Windows.Forms.Padding(0, 0, 0, 4)
            Me.tsFilters.RenderMode = System.Windows.Forms.ToolStripRenderMode.System
            Me.tsFilters.Size = New System.Drawing.Size(672, 27)
            Me.tsFilters.TabIndex = 0
            '
            'txtSearch
            '
            Me.txtSearch.Name = "txtSearch"
            Me.txtSearch.Size = New System.Drawing.Size(180, 23)
            '
            'btnSearch
            '
            Me.btnSearch.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnSearch.Name = "btnSearch"
            Me.btnSearch.Size = New System.Drawing.Size(46, 20)
            Me.btnSearch.Text = "Search"
            '
            'pnlContent
            '
            Me.pnlContent.Controls.Add(Me.gridComputers)
            Me.pnlContent.Controls.Add(Me.tsFilters)
            Me.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlContent.Location = New System.Drawing.Point(0, 0)
            Me.pnlContent.Name = "pnlContent"
            Me.pnlContent.Padding = New System.Windows.Forms.Padding(24, 12, 24, 12)
            Me.pnlContent.Size = New System.Drawing.Size(720, 560)
            Me.pnlContent.TabIndex = 0
            '
            'gridComputers
            '
            Me.gridComputers.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colName, Me.colDescription, Me.colMac, Me.colGuid, Me.colArch, Me.colDomain, Me.colOrigin, Me.colDirectory, Me.colLastSeen})
            Me.gridComputers.Dock = System.Windows.Forms.DockStyle.Fill
            Me.gridComputers.EmptyText = "No known computers."
            Me.gridComputers.Location = New System.Drawing.Point(24, 39)
            Me.gridComputers.Name = "gridComputers"
            Me.gridComputers.Size = New System.Drawing.Size(672, 509)
            Me.gridComputers.TabIndex = 2
            '
            'colName
            '
            Me.colName.HeaderText = "Name"
            Me.colName.Name = "colName"
            Me.colName.ReadOnly = True
            Me.colName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colName.Width = 140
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
            'colMac
            '
            Me.colMac.HeaderText = "MAC"
            Me.colMac.Name = "colMac"
            Me.colMac.ReadOnly = True
            Me.colMac.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colMac.Width = 140
            '
            'colGuid
            '
            Me.colGuid.HeaderText = "SMBIOS GUID"
            Me.colGuid.Name = "colGuid"
            Me.colGuid.ReadOnly = True
            Me.colGuid.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colGuid.Width = 270
            '
            'colArch
            '
            Me.colArch.HeaderText = "Arch"
            Me.colArch.Name = "colArch"
            Me.colArch.ReadOnly = True
            Me.colArch.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colArch.Width = 60
            '
            'colDomain
            '
            Me.colDomain.HeaderText = "Domain / OU"
            Me.colDomain.Name = "colDomain"
            Me.colDomain.ReadOnly = True
            Me.colDomain.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colDomain.Width = 180
            '
            'colOrigin
            '
            Me.colOrigin.HeaderText = "Origin"
            Me.colOrigin.Name = "colOrigin"
            Me.colOrigin.ReadOnly = True
            Me.colOrigin.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colOrigin.Width = 90
            '
            'colDirectory
            '
            Me.colDirectory.HeaderText = "AD"
            Me.colDirectory.Name = "colDirectory"
            Me.colDirectory.ReadOnly = True
            Me.colDirectory.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colDirectory.Width = 80
            '
            'colLastSeen
            '
            Me.colLastSeen.HeaderText = "Last seen"
            Me.colLastSeen.Name = "colLastSeen"
            Me.colLastSeen.ReadOnly = True
            Me.colLastSeen.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colLastSeen.Width = 130
            '
            'tsActions
            '
            Me.tsActions.AccessibleName = "Actions"
            Me.tsActions.AutoSize = False
            Me.tsActions.BackColor = System.Drawing.Color.White
            Me.tsActions.Dock = System.Windows.Forms.DockStyle.Right
            Me.tsActions.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
            Me.tsActions.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.lblKnownComputersActions, Me.btnAdd, Me.lblSelectedComputerActions, Me.btnDetails, Me.btnUnattend, Me.btnSync, Me.sep1, Me.btnDelete})
            Me.tsActions.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.VerticalStackWithOverflow
            Me.tsActions.Location = New System.Drawing.Point(720, 0)
            Me.tsActions.Name = "tsActions"
            Me.tsActions.Padding = New System.Windows.Forms.Padding(12, 10, 8, 8)
            Me.tsActions.RenderMode = System.Windows.Forms.ToolStripRenderMode.System
            Me.tsActions.Size = New System.Drawing.Size(180, 560)
            Me.tsActions.TabIndex = 1
            Me.tsActions.TabStop = True
            '
            'lblKnownComputersActions
            '
            Me.lblKnownComputersActions.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblKnownComputersActions.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblKnownComputersActions.Name = "lblKnownComputersActions"
            Me.lblKnownComputersActions.Size = New System.Drawing.Size(160, 26)
            Me.lblKnownComputersActions.Text = "Known computers"
            Me.lblKnownComputersActions.TextAlign = System.Drawing.ContentAlignment.BottomLeft
            '
            'btnAdd
            '
            Me.btnAdd.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnAdd.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnAdd.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(95, Byte), Integer), CType(CType(184, Byte), Integer))
            Me.btnAdd.Name = "btnAdd"
            Me.btnAdd.Size = New System.Drawing.Size(160, 26)
            Me.btnAdd.Text = "Add computer"
            Me.btnAdd.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'lblSelectedComputerActions
            '
            Me.lblSelectedComputerActions.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblSelectedComputerActions.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblSelectedComputerActions.Name = "lblSelectedComputerActions"
            Me.lblSelectedComputerActions.Size = New System.Drawing.Size(160, 26)
            Me.lblSelectedComputerActions.Text = "Selected computer"
            Me.lblSelectedComputerActions.TextAlign = System.Drawing.ContentAlignment.BottomLeft
            '
            'btnDetails
            '
            Me.btnDetails.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnDetails.Name = "btnDetails"
            Me.btnDetails.Size = New System.Drawing.Size(160, 26)
            Me.btnDetails.Text = "Properties"
            Me.btnDetails.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'btnUnattend
            '
            Me.btnUnattend.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnUnattend.Name = "btnUnattend"
            Me.btnUnattend.Size = New System.Drawing.Size(160, 26)
            Me.btnUnattend.Text = "Unattend"
            Me.btnUnattend.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'btnSync
            '
            Me.btnSync.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnSync.Name = "btnSync"
            Me.btnSync.Size = New System.Drawing.Size(160, 26)
            Me.btnSync.Text = "AD sync"
            Me.btnSync.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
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
            'ComputersPage
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.Controls.Add(Me.pnlContent)
            Me.Controls.Add(Me.tsActions)
            Me.Name = "ComputersPage"
            Me.Size = New System.Drawing.Size(900, 560)
            Me.Controls.SetChildIndex(Me.tsActions, 0)
            Me.Controls.SetChildIndex(Me.pnlContent, 0)
            Me.tsFilters.ResumeLayout(False)
            Me.tsFilters.PerformLayout()
            Me.pnlContent.ResumeLayout(False)
            Me.pnlContent.PerformLayout()
            CType(Me.gridComputers, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tsActions.ResumeLayout(False)
            Me.tsActions.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents tsFilters As System.Windows.Forms.ToolStrip
        Friend WithEvents pnlContent As SdsManager.ThemedPanel
        Friend WithEvents tsActions As SdsManager.Controls.ActionSidebar
        Friend WithEvents lblKnownComputersActions As System.Windows.Forms.ToolStripLabel
        Friend WithEvents lblSelectedComputerActions As System.Windows.Forms.ToolStripLabel
        Friend WithEvents sep1 As System.Windows.Forms.ToolStripSeparator
        Friend WithEvents txtSearch As System.Windows.Forms.ToolStripTextBox
        Friend WithEvents btnSearch As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnAdd As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnDetails As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnUnattend As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnSync As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnDelete As System.Windows.Forms.ToolStripButton
        Friend WithEvents gridComputers As SdsManager.Controls.ItemGrid
        Friend WithEvents colName As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colDescription As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colMac As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colGuid As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colArch As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colDomain As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colOrigin As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colDirectory As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colLastSeen As System.Windows.Forms.DataGridViewTextBoxColumn

    End Class

End Namespace
