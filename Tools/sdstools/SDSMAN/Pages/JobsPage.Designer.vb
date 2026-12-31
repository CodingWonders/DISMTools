Namespace Pages

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class JobsPage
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
            Me.gridJobs = New SdsManager.Controls.ItemGrid()
            Me.colCreated = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colType = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colDescription = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colStatus = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colProgress = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colRequestedBy = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colCompleted = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.tsActions = New SdsManager.Controls.ActionSidebar()
            Me.lblJobsActions = New System.Windows.Forms.ToolStripLabel()
            Me.btnRefresh = New System.Windows.Forms.ToolStripButton()
            Me.btnAutoRefresh = New System.Windows.Forms.ToolStripButton()
            Me.lblSelectedJobActions = New System.Windows.Forms.ToolStripLabel()
            Me.btnDetails = New System.Windows.Forms.ToolStripButton()
            Me.btnDownload = New System.Windows.Forms.ToolStripButton()
            Me.pnlContent.SuspendLayout()
            CType(Me.gridJobs, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tsActions.SuspendLayout()
            Me.SuspendLayout()
            '
            'pnlContent
            '
            Me.pnlContent.Controls.Add(Me.gridJobs)
            Me.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlContent.Location = New System.Drawing.Point(0, 0)
            Me.pnlContent.Name = "pnlContent"
            Me.pnlContent.Padding = New System.Windows.Forms.Padding(24, 12, 24, 12)
            Me.pnlContent.Size = New System.Drawing.Size(720, 560)
            Me.pnlContent.TabIndex = 0
            '
            'gridJobs
            '
            Me.gridJobs.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colCreated, Me.colType, Me.colDescription, Me.colStatus, Me.colProgress, Me.colRequestedBy, Me.colCompleted})
            Me.gridJobs.Dock = System.Windows.Forms.DockStyle.Fill
            Me.gridJobs.EmptyText = "No jobs yet."
            Me.gridJobs.Location = New System.Drawing.Point(24, 12)
            Me.gridJobs.Name = "gridJobs"
            Me.gridJobs.Size = New System.Drawing.Size(672, 536)
            Me.gridJobs.TabIndex = 2
            '
            'colCreated
            '
            Me.colCreated.HeaderText = "Created"
            Me.colCreated.Name = "colCreated"
            Me.colCreated.ReadOnly = True
            Me.colCreated.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colCreated.Width = 130
            '
            'colType
            '
            Me.colType.HeaderText = "Type"
            Me.colType.Name = "colType"
            Me.colType.ReadOnly = True
            Me.colType.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colType.Width = 110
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
            'colStatus
            '
            Me.colStatus.HeaderText = "Status"
            Me.colStatus.Name = "colStatus"
            Me.colStatus.ReadOnly = True
            Me.colStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colStatus.Width = 90
            '
            'colProgress
            '
            Me.colProgress.HeaderText = "Progress"
            Me.colProgress.Name = "colProgress"
            Me.colProgress.ReadOnly = True
            Me.colProgress.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colProgress.Width = 210
            '
            'colRequestedBy
            '
            Me.colRequestedBy.HeaderText = "By"
            Me.colRequestedBy.Name = "colRequestedBy"
            Me.colRequestedBy.ReadOnly = True
            Me.colRequestedBy.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colRequestedBy.Width = 170
            '
            'colCompleted
            '
            Me.colCompleted.HeaderText = "Completed"
            Me.colCompleted.Name = "colCompleted"
            Me.colCompleted.ReadOnly = True
            Me.colCompleted.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colCompleted.Width = 130
            '
            'tsActions
            '
            Me.tsActions.AccessibleName = "Actions"
            Me.tsActions.AutoSize = False
            Me.tsActions.BackColor = System.Drawing.Color.White
            Me.tsActions.Dock = System.Windows.Forms.DockStyle.Right
            Me.tsActions.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
            Me.tsActions.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.lblJobsActions, Me.btnRefresh, Me.btnAutoRefresh, Me.lblSelectedJobActions, Me.btnDetails, Me.btnDownload})
            Me.tsActions.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.VerticalStackWithOverflow
            Me.tsActions.Location = New System.Drawing.Point(720, 0)
            Me.tsActions.Name = "tsActions"
            Me.tsActions.Padding = New System.Windows.Forms.Padding(12, 10, 8, 8)
            Me.tsActions.RenderMode = System.Windows.Forms.ToolStripRenderMode.System
            Me.tsActions.Size = New System.Drawing.Size(180, 560)
            Me.tsActions.TabIndex = 1
            Me.tsActions.TabStop = True
            '
            'lblJobsActions
            '
            Me.lblJobsActions.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblJobsActions.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblJobsActions.Name = "lblJobsActions"
            Me.lblJobsActions.Size = New System.Drawing.Size(160, 26)
            Me.lblJobsActions.Text = "Jobs"
            Me.lblJobsActions.TextAlign = System.Drawing.ContentAlignment.BottomLeft
            '
            'btnRefresh
            '
            Me.btnRefresh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnRefresh.Name = "btnRefresh"
            Me.btnRefresh.Size = New System.Drawing.Size(160, 26)
            Me.btnRefresh.Text = "Refresh"
            Me.btnRefresh.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'btnAutoRefresh
            '
            Me.btnAutoRefresh.Checked = True
            Me.btnAutoRefresh.CheckOnClick = True
            Me.btnAutoRefresh.CheckState = System.Windows.Forms.CheckState.Checked
            Me.btnAutoRefresh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnAutoRefresh.Name = "btnAutoRefresh"
            Me.btnAutoRefresh.Size = New System.Drawing.Size(160, 26)
            Me.btnAutoRefresh.Text = "Update automatically"
            Me.btnAutoRefresh.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'lblSelectedJobActions
            '
            Me.lblSelectedJobActions.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblSelectedJobActions.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblSelectedJobActions.Name = "lblSelectedJobActions"
            Me.lblSelectedJobActions.Size = New System.Drawing.Size(160, 26)
            Me.lblSelectedJobActions.Text = "Selected job"
            Me.lblSelectedJobActions.TextAlign = System.Drawing.ContentAlignment.BottomLeft
            '
            'btnDetails
            '
            Me.btnDetails.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnDetails.Name = "btnDetails"
            Me.btnDetails.Size = New System.Drawing.Size(160, 26)
            Me.btnDetails.Text = "Properties"
            Me.btnDetails.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'btnDownload
            '
            Me.btnDownload.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnDownload.Name = "btnDownload"
            Me.btnDownload.Size = New System.Drawing.Size(160, 26)
            Me.btnDownload.Text = "Download"
            Me.btnDownload.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'JobsPage
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.Controls.Add(Me.pnlContent)
            Me.Controls.Add(Me.tsActions)
            Me.Name = "JobsPage"
            Me.Size = New System.Drawing.Size(900, 560)
            Me.Controls.SetChildIndex(Me.tsActions, 0)
            Me.Controls.SetChildIndex(Me.pnlContent, 0)
            Me.pnlContent.ResumeLayout(False)
            CType(Me.gridJobs, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tsActions.ResumeLayout(False)
            Me.tsActions.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents pnlContent As SdsManager.ThemedPanel
        Friend WithEvents tsActions As SdsManager.Controls.ActionSidebar
        Friend WithEvents lblJobsActions As System.Windows.Forms.ToolStripLabel
        Friend WithEvents lblSelectedJobActions As System.Windows.Forms.ToolStripLabel
        Friend WithEvents btnRefresh As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnAutoRefresh As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnDetails As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnDownload As System.Windows.Forms.ToolStripButton
        Friend WithEvents gridJobs As SdsManager.Controls.ItemGrid
        Friend WithEvents colCreated As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colType As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colDescription As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colStatus As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colProgress As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colRequestedBy As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colCompleted As System.Windows.Forms.DataGridViewTextBoxColumn

    End Class

End Namespace
