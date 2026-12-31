Namespace Pages

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class ImagesPage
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
            Me.btnAddImages = New System.Windows.Forms.ToolStripButton()
            Me.btnRefresh = New System.Windows.Forms.ToolStripButton()
            Me.lblGroupActions = New System.Windows.Forms.ToolStripLabel()
            Me.lblImageActions = New System.Windows.Forms.ToolStripLabel()
            Me.sep1 = New System.Windows.Forms.ToolStripSeparator()
            Me.sep2 = New System.Windows.Forms.ToolStripSeparator()
            Me.btnDetails = New System.Windows.Forms.ToolStripButton()
            Me.btnToggle = New System.Windows.Forms.ToolStripButton()
            Me.btnExport = New System.Windows.Forms.ToolStripButton()
            Me.btnCopy = New System.Windows.Forms.ToolStripButton()
            Me.btnMove = New System.Windows.Forms.ToolStripButton()
            Me.btnReplace = New System.Windows.Forms.ToolStripButton()
            Me.btnDelete = New System.Windows.Forms.ToolStripButton()
            Me.gridImages = New SdsManager.Controls.ItemGrid()
            Me.colName = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colFile = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colArch = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colVersion = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colLanguages = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colSize = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colPriority = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colState = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.pnlContent.SuspendLayout()
            Me.tsActions.SuspendLayout()
            CType(Me.gridImages, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'tsActions
            '
            Me.tsActions.BackColor = System.Drawing.Color.White
            Me.tsActions.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
            Me.tsActions.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.lblGroupActions, Me.btnAddImages, Me.btnRefresh, Me.lblImageActions, Me.btnDetails, Me.btnToggle, Me.sep1, Me.btnReplace, Me.btnExport, Me.btnCopy, Me.btnMove, Me.sep2, Me.btnDelete})
            Me.tsActions.Dock = System.Windows.Forms.DockStyle.Right
            Me.tsActions.Name = "tsActions"
            Me.tsActions.Padding = New System.Windows.Forms.Padding(12, 10, 8, 8)
            Me.tsActions.RenderMode = System.Windows.Forms.ToolStripRenderMode.System
            Me.tsActions.Size = New System.Drawing.Size(180, 560)
            Me.tsActions.TabIndex = 1
            '
            'btnAddImages
            '
            Me.btnAddImages.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnAddImages.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnAddImages.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(95, Byte), Integer), CType(CType(184, Byte), Integer))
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
            'sep1
            '
            Me.sep1.Name = "sep1"
            Me.sep1.Size = New System.Drawing.Size(136, 6)
            '
            'sep2
            '
            Me.sep2.Name = "sep2"
            Me.sep2.Size = New System.Drawing.Size(136, 6)
            '
            'lblGroupActions
            '
            Me.lblGroupActions.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblGroupActions.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblGroupActions.Name = "lblGroupActions"
            Me.lblGroupActions.Size = New System.Drawing.Size(136, 26)
            Me.lblGroupActions.Text = "Image group"
            '
            'lblImageActions
            '
            Me.lblImageActions.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblImageActions.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblImageActions.Name = "lblImageActions"
            Me.lblImageActions.Size = New System.Drawing.Size(136, 26)
            Me.lblImageActions.Text = "Selected image"
            '
            'btnDetails
            '
            Me.btnDetails.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnDetails.Name = "btnDetails"
            Me.btnDetails.Size = New System.Drawing.Size(64, 20)
            Me.btnDetails.Text = "Properties"
            '
            'btnToggle
            '
            Me.btnToggle.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnToggle.Name = "btnToggle"
            Me.btnToggle.Size = New System.Drawing.Size(49, 20)
            Me.btnToggle.Text = "Disable"
            '
            'btnExport
            '
            Me.btnExport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnExport.Name = "btnExport"
            Me.btnExport.Size = New System.Drawing.Size(44, 20)
            Me.btnExport.Text = "Export"
            '
            'btnCopy
            '
            Me.btnCopy.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnCopy.Name = "btnCopy"
            Me.btnCopy.Size = New System.Drawing.Size(39, 20)
            Me.btnCopy.Text = "Copy"
            '
            'btnMove
            '
            Me.btnMove.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnMove.Name = "btnMove"
            Me.btnMove.Size = New System.Drawing.Size(41, 20)
            Me.btnMove.Text = "Move"
            '
            'btnReplace
            '
            Me.btnReplace.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnReplace.Name = "btnReplace"
            Me.btnReplace.Size = New System.Drawing.Size(52, 20)
            Me.btnReplace.Text = "Replace"
            '
            'btnDelete
            '
            Me.btnDelete.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnDelete.Name = "btnDelete"
            Me.btnDelete.Size = New System.Drawing.Size(44, 20)
            Me.btnDelete.Text = "Delete"
            '
            'gridImages
            '
            Me.gridImages.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colName, Me.colFile, Me.colArch, Me.colVersion, Me.colLanguages, Me.colSize, Me.colPriority, Me.colState})
            Me.gridImages.Dock = System.Windows.Forms.DockStyle.Fill
            Me.gridImages.EmptyText = "No images. Use ""Add images"", or drop a WIM or ESD file here."
            Me.gridImages.Location = New System.Drawing.Point(24, 12)
            Me.gridImages.Name = "gridImages"
            Me.gridImages.Size = New System.Drawing.Size(682, 536)
            Me.gridImages.TabIndex = 2
            '
            'colName
            '
            Me.colName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
            Me.colName.FillWeight = 32.0!
            Me.colName.HeaderText = "Name"
            Me.colName.MinimumWidth = 120
            Me.colName.Name = "colName"
            Me.colName.ReadOnly = True
            Me.colName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            '
            'colFile
            '
            Me.colFile.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
            Me.colFile.FillWeight = 22.0!
            Me.colFile.HeaderText = "File"
            Me.colFile.MinimumWidth = 95
            Me.colFile.Name = "colFile"
            Me.colFile.ReadOnly = True
            Me.colFile.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            '
            'colArch
            '
            Me.colArch.HeaderText = "Arch"
            Me.colArch.Name = "colArch"
            Me.colArch.ReadOnly = True
            Me.colArch.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colArch.Width = 60
            '
            'colVersion
            '
            Me.colVersion.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
            Me.colVersion.FillWeight = 24.0!
            Me.colVersion.HeaderText = "Version"
            Me.colVersion.MinimumWidth = 95
            Me.colVersion.Name = "colVersion"
            Me.colVersion.ReadOnly = True
            Me.colVersion.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            '
            'colLanguages
            '
            Me.colLanguages.HeaderText = "Languages"
            Me.colLanguages.Name = "colLanguages"
            Me.colLanguages.ReadOnly = True
            Me.colLanguages.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colLanguages.Width = 80
            '
            'colSize
            '
            Me.colSize.HeaderText = "Size"
            Me.colSize.Name = "colSize"
            Me.colSize.ReadOnly = True
            Me.colSize.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colSize.Width = 75
            '
            'colPriority
            '
            Me.colPriority.HeaderText = "Priority"
            Me.colPriority.Name = "colPriority"
            Me.colPriority.ReadOnly = True
            Me.colPriority.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colPriority.Width = 65
            '
            'colState
            '
            Me.colState.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
            Me.colState.FillWeight = 22.0!
            Me.colState.HeaderText = "State"
            Me.colState.MinimumWidth = 95
            Me.colState.Name = "colState"
            Me.colState.ReadOnly = True
            Me.colState.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            '
            'pnlContent
            '
            Me.pnlContent.Controls.Add(Me.gridImages)
            Me.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlContent.Location = New System.Drawing.Point(0, 0)
            Me.pnlContent.Name = "pnlContent"
            Me.pnlContent.Padding = New System.Windows.Forms.Padding(24, 12, 24, 12)
            Me.pnlContent.Size = New System.Drawing.Size(720, 560)
            Me.pnlContent.TabIndex = 0
            '
            'ImagesPage
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.Controls.Add(Me.pnlContent)
            Me.Controls.Add(Me.tsActions)
            Me.Name = "ImagesPage"
            Me.Size = New System.Drawing.Size(900, 560)
            Me.pnlContent.ResumeLayout(False)
            Me.pnlContent.PerformLayout()
            Me.tsActions.ResumeLayout(False)
            Me.tsActions.PerformLayout()
            CType(Me.gridImages, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents pnlContent As SdsManager.ThemedPanel
        Friend WithEvents tsActions As SdsManager.Controls.ActionSidebar
        Friend WithEvents lblGroupActions As System.Windows.Forms.ToolStripLabel
        Friend WithEvents lblImageActions As System.Windows.Forms.ToolStripLabel
        Friend WithEvents btnAddImages As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnRefresh As System.Windows.Forms.ToolStripButton
        Friend WithEvents sep1 As System.Windows.Forms.ToolStripSeparator
        Friend WithEvents sep2 As System.Windows.Forms.ToolStripSeparator
        Friend WithEvents btnDetails As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnToggle As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnExport As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnCopy As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnMove As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnReplace As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnDelete As System.Windows.Forms.ToolStripButton
        Friend WithEvents gridImages As SdsManager.Controls.ItemGrid
        Friend WithEvents colName As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colFile As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colArch As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colVersion As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colLanguages As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colSize As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colPriority As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colState As System.Windows.Forms.DataGridViewTextBoxColumn

    End Class

End Namespace
