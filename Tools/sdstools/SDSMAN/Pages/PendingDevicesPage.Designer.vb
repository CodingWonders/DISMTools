Namespace Pages

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class PendingDevicesPage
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
            Me.lblStatus = New System.Windows.Forms.ToolStripLabel()
            Me.cboStatus = New System.Windows.Forms.ToolStripComboBox()
            Me.pnlContent = New SdsManager.ThemedPanel()
            Me.gridDevices = New SdsManager.Controls.ItemGrid()
            Me.colRequest = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colMac = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colGuid = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colArch = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colIp = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colReportedName = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colStatus = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colFirstSeen = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colLastSeen = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colDecided = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.tsActions = New SdsManager.Controls.ActionSidebar()
            Me.lblPendingDevicesActions = New System.Windows.Forms.ToolStripLabel()
            Me.btnRefresh = New System.Windows.Forms.ToolStripButton()
            Me.btnApproveAll = New System.Windows.Forms.ToolStripButton()
            Me.sep1 = New System.Windows.Forms.ToolStripSeparator()
            Me.btnDeleteRecords = New System.Windows.Forms.ToolStripButton()
            Me.lblSelectedDeviceActions = New System.Windows.Forms.ToolStripLabel()
            Me.btnApprove = New System.Windows.Forms.ToolStripButton()
            Me.btnReject = New System.Windows.Forms.ToolStripButton()
            Me.sep2 = New System.Windows.Forms.ToolStripSeparator()
            Me.btnDelete = New System.Windows.Forms.ToolStripButton()
            Me.tsFilters.SuspendLayout()
            Me.pnlContent.SuspendLayout()
            CType(Me.gridDevices, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tsActions.SuspendLayout()
            Me.SuspendLayout()
            '
            'tsFilters
            '
            Me.tsFilters.BackColor = System.Drawing.Color.White
            Me.tsFilters.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
            Me.tsFilters.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.lblStatus, Me.cboStatus})
            Me.tsFilters.Location = New System.Drawing.Point(24, 12)
            Me.tsFilters.Name = "tsFilters"
            Me.tsFilters.Padding = New System.Windows.Forms.Padding(0, 0, 0, 4)
            Me.tsFilters.RenderMode = System.Windows.Forms.ToolStripRenderMode.System
            Me.tsFilters.Size = New System.Drawing.Size(672, 27)
            Me.tsFilters.TabIndex = 0
            '
            'lblStatus
            '
            Me.lblStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblStatus.Name = "lblStatus"
            Me.lblStatus.Size = New System.Drawing.Size(39, 20)
            Me.lblStatus.Text = "Status"
            '
            'cboStatus
            '
            Me.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboStatus.Name = "cboStatus"
            Me.cboStatus.Size = New System.Drawing.Size(110, 23)
            '
            'pnlContent
            '
            Me.pnlContent.Controls.Add(Me.gridDevices)
            Me.pnlContent.Controls.Add(Me.tsFilters)
            Me.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlContent.Location = New System.Drawing.Point(0, 0)
            Me.pnlContent.Name = "pnlContent"
            Me.pnlContent.Padding = New System.Windows.Forms.Padding(24, 12, 24, 12)
            Me.pnlContent.Size = New System.Drawing.Size(720, 560)
            Me.pnlContent.TabIndex = 0
            '
            'gridDevices
            '
            Me.gridDevices.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colRequest, Me.colMac, Me.colGuid, Me.colArch, Me.colIp, Me.colReportedName, Me.colStatus, Me.colFirstSeen, Me.colLastSeen, Me.colDecided})
            Me.gridDevices.Dock = System.Windows.Forms.DockStyle.Fill
            Me.gridDevices.EmptyText = "No device records."
            Me.gridDevices.Location = New System.Drawing.Point(24, 39)
            Me.gridDevices.Name = "gridDevices"
            Me.gridDevices.Size = New System.Drawing.Size(672, 509)
            Me.gridDevices.TabIndex = 2
            '
            'colRequest
            '
            Me.colRequest.HeaderText = "Request"
            Me.colRequest.Name = "colRequest"
            Me.colRequest.ReadOnly = True
            Me.colRequest.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colRequest.Width = 70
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
            'colIp
            '
            Me.colIp.HeaderText = "IP"
            Me.colIp.Name = "colIp"
            Me.colIp.ReadOnly = True
            Me.colIp.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colIp.Width = 110
            '
            'colReportedName
            '
            Me.colReportedName.HeaderText = "Reported name"
            Me.colReportedName.Name = "colReportedName"
            Me.colReportedName.ReadOnly = True
            Me.colReportedName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colReportedName.Width = 130
            '
            'colStatus
            '
            Me.colStatus.HeaderText = "Status"
            Me.colStatus.Name = "colStatus"
            Me.colStatus.ReadOnly = True
            Me.colStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colStatus.Width = 80
            '
            'colFirstSeen
            '
            Me.colFirstSeen.HeaderText = "First seen"
            Me.colFirstSeen.Name = "colFirstSeen"
            Me.colFirstSeen.ReadOnly = True
            Me.colFirstSeen.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colFirstSeen.Width = 130
            '
            'colLastSeen
            '
            Me.colLastSeen.HeaderText = "Last seen"
            Me.colLastSeen.Name = "colLastSeen"
            Me.colLastSeen.ReadOnly = True
            Me.colLastSeen.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colLastSeen.Width = 130
            '
            'colDecided
            '
            Me.colDecided.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
            Me.colDecided.HeaderText = "Decided"
            Me.colDecided.MinimumWidth = 120
            Me.colDecided.Name = "colDecided"
            Me.colDecided.ReadOnly = True
            Me.colDecided.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            '
            'tsActions
            '
            Me.tsActions.AccessibleName = "Actions"
            Me.tsActions.AutoSize = False
            Me.tsActions.BackColor = System.Drawing.Color.White
            Me.tsActions.Dock = System.Windows.Forms.DockStyle.Right
            Me.tsActions.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
            Me.tsActions.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.lblPendingDevicesActions, Me.btnRefresh, Me.btnApproveAll, Me.sep1, Me.btnDeleteRecords, Me.lblSelectedDeviceActions, Me.btnApprove, Me.btnReject, Me.sep2, Me.btnDelete})
            Me.tsActions.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.VerticalStackWithOverflow
            Me.tsActions.Location = New System.Drawing.Point(720, 0)
            Me.tsActions.Name = "tsActions"
            Me.tsActions.Padding = New System.Windows.Forms.Padding(12, 10, 8, 8)
            Me.tsActions.RenderMode = System.Windows.Forms.ToolStripRenderMode.System
            Me.tsActions.Size = New System.Drawing.Size(180, 560)
            Me.tsActions.TabIndex = 1
            Me.tsActions.TabStop = True
            '
            'lblPendingDevicesActions
            '
            Me.lblPendingDevicesActions.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblPendingDevicesActions.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblPendingDevicesActions.Name = "lblPendingDevicesActions"
            Me.lblPendingDevicesActions.Size = New System.Drawing.Size(160, 26)
            Me.lblPendingDevicesActions.Text = "Pending devices"
            Me.lblPendingDevicesActions.TextAlign = System.Drawing.ContentAlignment.BottomLeft
            '
            'btnRefresh
            '
            Me.btnRefresh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnRefresh.Name = "btnRefresh"
            Me.btnRefresh.Size = New System.Drawing.Size(160, 26)
            Me.btnRefresh.Text = "Refresh"
            Me.btnRefresh.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'btnApproveAll
            '
            Me.btnApproveAll.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnApproveAll.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnApproveAll.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(95, Byte), Integer), CType(CType(184, Byte), Integer))
            Me.btnApproveAll.Name = "btnApproveAll"
            Me.btnApproveAll.Size = New System.Drawing.Size(160, 26)
            Me.btnApproveAll.Text = "Approve all"
            Me.btnApproveAll.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'sep1
            '
            Me.sep1.Name = "sep1"
            Me.sep1.Size = New System.Drawing.Size(159, 6)
            '
            'btnDeleteRecords
            '
            Me.btnDeleteRecords.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnDeleteRecords.Name = "btnDeleteRecords"
            Me.btnDeleteRecords.Size = New System.Drawing.Size(160, 26)
            Me.btnDeleteRecords.Text = "Delete records"
            Me.btnDeleteRecords.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'lblSelectedDeviceActions
            '
            Me.lblSelectedDeviceActions.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblSelectedDeviceActions.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblSelectedDeviceActions.Name = "lblSelectedDeviceActions"
            Me.lblSelectedDeviceActions.Size = New System.Drawing.Size(160, 26)
            Me.lblSelectedDeviceActions.Text = "Selected device"
            Me.lblSelectedDeviceActions.TextAlign = System.Drawing.ContentAlignment.BottomLeft
            '
            'btnApprove
            '
            Me.btnApprove.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnApprove.Name = "btnApprove"
            Me.btnApprove.Size = New System.Drawing.Size(160, 26)
            Me.btnApprove.Text = "Approve"
            Me.btnApprove.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'btnReject
            '
            Me.btnReject.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnReject.Name = "btnReject"
            Me.btnReject.Size = New System.Drawing.Size(160, 26)
            Me.btnReject.Text = "Reject"
            Me.btnReject.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'sep2
            '
            Me.sep2.Name = "sep2"
            Me.sep2.Size = New System.Drawing.Size(159, 6)
            '
            'btnDelete
            '
            Me.btnDelete.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnDelete.Name = "btnDelete"
            Me.btnDelete.Size = New System.Drawing.Size(160, 26)
            Me.btnDelete.Text = "Delete"
            Me.btnDelete.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'PendingDevicesPage
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.Controls.Add(Me.pnlContent)
            Me.Controls.Add(Me.tsActions)
            Me.Name = "PendingDevicesPage"
            Me.Size = New System.Drawing.Size(900, 560)
            Me.Controls.SetChildIndex(Me.tsActions, 0)
            Me.Controls.SetChildIndex(Me.pnlContent, 0)
            Me.tsFilters.ResumeLayout(False)
            Me.tsFilters.PerformLayout()
            Me.pnlContent.ResumeLayout(False)
            Me.pnlContent.PerformLayout()
            CType(Me.gridDevices, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tsActions.ResumeLayout(False)
            Me.tsActions.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents tsFilters As System.Windows.Forms.ToolStrip
        Friend WithEvents pnlContent As SdsManager.ThemedPanel
        Friend WithEvents tsActions As SdsManager.Controls.ActionSidebar
        Friend WithEvents lblPendingDevicesActions As System.Windows.Forms.ToolStripLabel
        Friend WithEvents lblSelectedDeviceActions As System.Windows.Forms.ToolStripLabel
        Friend WithEvents sep1 As System.Windows.Forms.ToolStripSeparator
        Friend WithEvents sep2 As System.Windows.Forms.ToolStripSeparator
        Friend WithEvents lblStatus As System.Windows.Forms.ToolStripLabel
        Friend WithEvents cboStatus As System.Windows.Forms.ToolStripComboBox
        Friend WithEvents btnRefresh As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnApprove As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnReject As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnDelete As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnApproveAll As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnDeleteRecords As System.Windows.Forms.ToolStripButton
        Friend WithEvents gridDevices As SdsManager.Controls.ItemGrid
        Friend WithEvents colRequest As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colMac As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colGuid As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colArch As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colIp As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colReportedName As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colStatus As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colFirstSeen As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colLastSeen As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colDecided As System.Windows.Forms.DataGridViewTextBoxColumn

    End Class

End Namespace
