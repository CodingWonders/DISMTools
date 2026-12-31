Namespace Pages

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class ClientLogsPage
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
            Me.gridLogs = New SdsManager.Controls.ItemGrid()
            Me.colTime = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colLevel = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colMac = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colIp = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colComputer = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colPhase = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colImage = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colMessage = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.fieldsFilter = New SdsManager.Controls.FieldsPanel()
            Me.tsActions = New SdsManager.Controls.ActionSidebar()
            Me.lblLogEntriesActions = New System.Windows.Forms.ToolStripLabel()
            Me.btnQuery = New System.Windows.Forms.ToolStripButton()
            Me.lblSelectedEntryActions = New System.Windows.Forms.ToolStripLabel()
            Me.btnDetails = New System.Windows.Forms.ToolStripButton()
            Me.pnlContent.SuspendLayout()
            CType(Me.gridLogs, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tsActions.SuspendLayout()
            Me.SuspendLayout()
            '
            'pnlContent
            '
            Me.pnlContent.Controls.Add(Me.gridLogs)
            Me.pnlContent.Controls.Add(Me.fieldsFilter)
            Me.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlContent.Location = New System.Drawing.Point(0, 0)
            Me.pnlContent.Name = "pnlContent"
            Me.pnlContent.Padding = New System.Windows.Forms.Padding(24, 12, 24, 12)
            Me.pnlContent.Size = New System.Drawing.Size(720, 560)
            Me.pnlContent.TabIndex = 0
            '
            'gridLogs
            '
            Me.gridLogs.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colTime, Me.colLevel, Me.colMac, Me.colIp, Me.colComputer, Me.colPhase, Me.colImage, Me.colMessage})
            Me.gridLogs.Dock = System.Windows.Forms.DockStyle.Fill
            Me.gridLogs.EmptyText = "No entries."
            Me.gridLogs.Location = New System.Drawing.Point(24, 122)
            Me.gridLogs.Name = "gridLogs"
            Me.gridLogs.Size = New System.Drawing.Size(672, 426)
            Me.gridLogs.TabIndex = 3
            '
            'colTime
            '
            Me.colTime.HeaderText = "Time"
            Me.colTime.Name = "colTime"
            Me.colTime.ReadOnly = True
            Me.colTime.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colTime.Width = 130
            '
            'colLevel
            '
            Me.colLevel.HeaderText = "Level"
            Me.colLevel.Name = "colLevel"
            Me.colLevel.ReadOnly = True
            Me.colLevel.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colLevel.Width = 75
            '
            'colMac
            '
            Me.colMac.HeaderText = "MAC"
            Me.colMac.Name = "colMac"
            Me.colMac.ReadOnly = True
            Me.colMac.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colMac.Width = 140
            '
            'colIp
            '
            Me.colIp.HeaderText = "IP"
            Me.colIp.Name = "colIp"
            Me.colIp.ReadOnly = True
            Me.colIp.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colIp.Width = 110
            '
            'colComputer
            '
            Me.colComputer.HeaderText = "Computer"
            Me.colComputer.Name = "colComputer"
            Me.colComputer.ReadOnly = True
            Me.colComputer.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colComputer.Width = 120
            '
            'colPhase
            '
            Me.colPhase.HeaderText = "Phase"
            Me.colPhase.Name = "colPhase"
            Me.colPhase.ReadOnly = True
            Me.colPhase.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            '
            'colImage
            '
            Me.colImage.HeaderText = "Image"
            Me.colImage.Name = "colImage"
            Me.colImage.ReadOnly = True
            Me.colImage.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colImage.Width = 140
            '
            'colMessage
            '
            Me.colMessage.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
            Me.colMessage.HeaderText = "Message"
            Me.colMessage.MinimumWidth = 120
            Me.colMessage.Name = "colMessage"
            Me.colMessage.ReadOnly = True
            Me.colMessage.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            '
            'fieldsFilter
            '
            Me.fieldsFilter.Dock = System.Windows.Forms.DockStyle.Top
            Me.fieldsFilter.Location = New System.Drawing.Point(24, 12)
            Me.fieldsFilter.Name = "fieldsFilter"
            Me.fieldsFilter.Size = New System.Drawing.Size(672, 110)
            Me.fieldsFilter.TabIndex = 2
            '
            'tsActions
            '
            Me.tsActions.AccessibleName = "Actions"
            Me.tsActions.AutoSize = False
            Me.tsActions.BackColor = System.Drawing.Color.White
            Me.tsActions.Dock = System.Windows.Forms.DockStyle.Right
            Me.tsActions.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
            Me.tsActions.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.lblLogEntriesActions, Me.btnQuery, Me.lblSelectedEntryActions, Me.btnDetails})
            Me.tsActions.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.VerticalStackWithOverflow
            Me.tsActions.Location = New System.Drawing.Point(720, 0)
            Me.tsActions.Name = "tsActions"
            Me.tsActions.Padding = New System.Windows.Forms.Padding(12, 10, 8, 8)
            Me.tsActions.RenderMode = System.Windows.Forms.ToolStripRenderMode.System
            Me.tsActions.Size = New System.Drawing.Size(180, 560)
            Me.tsActions.TabIndex = 1
            Me.tsActions.TabStop = True
            '
            'lblLogEntriesActions
            '
            Me.lblLogEntriesActions.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblLogEntriesActions.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblLogEntriesActions.Name = "lblLogEntriesActions"
            Me.lblLogEntriesActions.Size = New System.Drawing.Size(160, 26)
            Me.lblLogEntriesActions.Text = "Log entries"
            Me.lblLogEntriesActions.TextAlign = System.Drawing.ContentAlignment.BottomLeft
            '
            'btnQuery
            '
            Me.btnQuery.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnQuery.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnQuery.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(95, Byte), Integer), CType(CType(184, Byte), Integer))
            Me.btnQuery.Name = "btnQuery"
            Me.btnQuery.Size = New System.Drawing.Size(160, 26)
            Me.btnQuery.Text = "Query"
            Me.btnQuery.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'lblSelectedEntryActions
            '
            Me.lblSelectedEntryActions.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblSelectedEntryActions.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblSelectedEntryActions.Name = "lblSelectedEntryActions"
            Me.lblSelectedEntryActions.Size = New System.Drawing.Size(160, 26)
            Me.lblSelectedEntryActions.Text = "Selected entry"
            Me.lblSelectedEntryActions.TextAlign = System.Drawing.ContentAlignment.BottomLeft
            '
            'btnDetails
            '
            Me.btnDetails.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnDetails.Name = "btnDetails"
            Me.btnDetails.Size = New System.Drawing.Size(160, 26)
            Me.btnDetails.Text = "Details"
            Me.btnDetails.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'ClientLogsPage
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.Controls.Add(Me.pnlContent)
            Me.Controls.Add(Me.tsActions)
            Me.Name = "ClientLogsPage"
            Me.Size = New System.Drawing.Size(900, 560)
            Me.Controls.SetChildIndex(Me.tsActions, 0)
            Me.Controls.SetChildIndex(Me.pnlContent, 0)
            Me.pnlContent.ResumeLayout(False)
            CType(Me.gridLogs, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tsActions.ResumeLayout(False)
            Me.tsActions.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents pnlContent As SdsManager.ThemedPanel
        Friend WithEvents tsActions As SdsManager.Controls.ActionSidebar
        Friend WithEvents lblLogEntriesActions As System.Windows.Forms.ToolStripLabel
        Friend WithEvents lblSelectedEntryActions As System.Windows.Forms.ToolStripLabel
        Friend WithEvents btnQuery As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnDetails As System.Windows.Forms.ToolStripButton
        Friend WithEvents fieldsFilter As SdsManager.Controls.FieldsPanel
        Friend WithEvents gridLogs As SdsManager.Controls.ItemGrid
        Friend WithEvents colTime As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colLevel As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colMac As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colIp As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colComputer As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colPhase As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colImage As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colMessage As System.Windows.Forms.DataGridViewTextBoxColumn

    End Class

End Namespace
