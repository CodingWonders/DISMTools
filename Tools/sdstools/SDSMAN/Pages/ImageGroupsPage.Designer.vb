Namespace Pages

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class ImageGroupsPage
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
            Me.tsActions = New SdsManager.Controls.ActionSidebar()
            Me.lblImageGroupsActions = New System.Windows.Forms.ToolStripLabel()
            Me.lblSelectedGroupActions = New System.Windows.Forms.ToolStripLabel()
            Me.sep1 = New System.Windows.Forms.ToolStripSeparator()
            Me.btnNewGroup = New System.Windows.Forms.ToolStripButton()
            Me.btnAddImages = New System.Windows.Forms.ToolStripButton()
            Me.btnRefresh = New System.Windows.Forms.ToolStripButton()
            Me.btnEdit = New System.Windows.Forms.ToolStripButton()
            Me.btnPermissions = New System.Windows.Forms.ToolStripButton()
            Me.btnCompact = New System.Windows.Forms.ToolStripButton()
            Me.btnShowImages = New System.Windows.Forms.ToolStripButton()
            Me.btnDelete = New System.Windows.Forms.ToolStripButton()
            Me.gridGroups = New SdsManager.Controls.ItemGrid()
            Me.colName = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colDescription = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colImages = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colResource = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colUncPath = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colModified = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.pnlContent.SuspendLayout()
            Me.tsActions.SuspendLayout()
            CType(Me.gridGroups, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'tsActions
            '
            Me.tsActions.Dock = System.Windows.Forms.DockStyle.Right
            Me.tsActions.BackColor = System.Drawing.Color.White
            Me.tsActions.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
            Me.tsActions.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.lblImageGroupsActions, Me.btnNewGroup, Me.btnAddImages, Me.btnRefresh, Me.lblSelectedGroupActions, Me.btnShowImages, Me.btnEdit, Me.btnPermissions, Me.btnCompact, Me.sep1, Me.btnDelete})
            Me.tsActions.Name = "tsActions"
            Me.tsActions.Padding = New System.Windows.Forms.Padding(12, 10, 8, 8)
            Me.tsActions.RenderMode = System.Windows.Forms.ToolStripRenderMode.System
            Me.tsActions.Size = New System.Drawing.Size(180, 560)
            Me.tsActions.TabIndex = 1
            '
            'lblImageGroupsActions
            '
            Me.lblImageGroupsActions.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblImageGroupsActions.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblImageGroupsActions.Name = "lblImageGroupsActions"
            Me.lblImageGroupsActions.Size = New System.Drawing.Size(156, 26)
            Me.lblImageGroupsActions.Text = "Image groups"
            '
            'lblSelectedGroupActions
            '
            Me.lblSelectedGroupActions.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblSelectedGroupActions.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblSelectedGroupActions.Name = "lblSelectedGroupActions"
            Me.lblSelectedGroupActions.Size = New System.Drawing.Size(156, 26)
            Me.lblSelectedGroupActions.Text = "Selected group"
            '
            'sep1
            '
            Me.sep1.Name = "sep1"
            Me.sep1.Size = New System.Drawing.Size(156, 6)
            '
            'btnNewGroup
            '
            Me.btnNewGroup.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnNewGroup.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnNewGroup.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(95, Byte), Integer), CType(CType(184, Byte), Integer))
            Me.btnNewGroup.Name = "btnNewGroup"
            Me.btnNewGroup.Size = New System.Drawing.Size(73, 20)
            Me.btnNewGroup.Text = "New group"
            '
            'btnAddImages
            '
            Me.btnAddImages.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnAddImages.Name = "btnAddImages"
            Me.btnAddImages.Size = New System.Drawing.Size(75, 20)
            Me.btnAddImages.Text = "Add images"
            '
            'btnRefresh
            '
            Me.btnRefresh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnRefresh.Name = "btnRefresh"
            Me.btnRefresh.Size = New System.Drawing.Size(50, 20)
            Me.btnRefresh.Text = "Refresh"
            '
            'btnEdit
            '
            Me.btnEdit.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnEdit.Name = "btnEdit"
            Me.btnEdit.Size = New System.Drawing.Size(31, 20)
            Me.btnEdit.Text = "Edit"
            '
            'btnPermissions
            '
            Me.btnPermissions.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnPermissions.Name = "btnPermissions"
            Me.btnPermissions.Size = New System.Drawing.Size(74, 20)
            Me.btnPermissions.Text = "Permissions"
            '
            'btnCompact
            '
            Me.btnCompact.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnCompact.Name = "btnCompact"
            Me.btnCompact.Size = New System.Drawing.Size(60, 20)
            Me.btnCompact.Text = "Compact"
            '
            'btnShowImages
            '
            Me.btnShowImages.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnShowImages.Name = "btnShowImages"
            Me.btnShowImages.Size = New System.Drawing.Size(81, 20)
            Me.btnShowImages.Text = "Show images"
            '
            'btnDelete
            '
            Me.btnDelete.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnDelete.Name = "btnDelete"
            Me.btnDelete.Size = New System.Drawing.Size(44, 20)
            Me.btnDelete.Text = "Delete"
            '
            'gridGroups
            '
            Me.gridGroups.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colName, Me.colDescription, Me.colImages, Me.colResource, Me.colUncPath, Me.colModified})
            Me.gridGroups.Dock = System.Windows.Forms.DockStyle.Fill
            Me.gridGroups.EmptyText = "No image groups. Create one, then add images to it."
            Me.gridGroups.Location = New System.Drawing.Point(24, 39)
            Me.gridGroups.Name = "gridGroups"
            Me.gridGroups.Size = New System.Drawing.Size(852, 509)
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
            'colImages
            '
            Me.colImages.HeaderText = "Images"
            Me.colImages.Name = "colImages"
            Me.colImages.ReadOnly = True
            Me.colImages.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colImages.Width = 70
            '
            'colResource
            '
            Me.colResource.HeaderText = "Res.RWM"
            Me.colResource.Name = "colResource"
            Me.colResource.ReadOnly = True
            Me.colResource.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colResource.Width = 90
            '
            'colUncPath
            '
            Me.colUncPath.HeaderText = "UNC path"
            Me.colUncPath.Name = "colUncPath"
            Me.colUncPath.ReadOnly = True
            Me.colUncPath.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colUncPath.Width = 260
            '
            'colModified
            '
            Me.colModified.HeaderText = "Modified"
            Me.colModified.Name = "colModified"
            Me.colModified.ReadOnly = True
            Me.colModified.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colModified.Width = 130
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
            'ImageGroupsPage
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.Controls.Add(Me.pnlContent)
            Me.Controls.Add(Me.tsActions)
            Me.Name = "ImageGroupsPage"
            Me.Size = New System.Drawing.Size(900, 560)
            Me.pnlContent.ResumeLayout(False)
            Me.pnlContent.PerformLayout()
            Me.tsActions.ResumeLayout(False)
            Me.tsActions.PerformLayout()
            CType(Me.gridGroups, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents pnlContent As SdsManager.ThemedPanel
        Friend WithEvents tsActions As SdsManager.Controls.ActionSidebar
        Friend WithEvents lblImageGroupsActions As System.Windows.Forms.ToolStripLabel
        Friend WithEvents lblSelectedGroupActions As System.Windows.Forms.ToolStripLabel
        Friend WithEvents sep1 As System.Windows.Forms.ToolStripSeparator
        Friend WithEvents btnNewGroup As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnAddImages As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnRefresh As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnEdit As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnPermissions As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnCompact As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnShowImages As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnDelete As System.Windows.Forms.ToolStripButton
        Friend WithEvents gridGroups As SdsManager.Controls.ItemGrid
        Friend WithEvents colName As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colDescription As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colImages As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colResource As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colUncPath As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colModified As System.Windows.Forms.DataGridViewTextBoxColumn

    End Class

End Namespace
