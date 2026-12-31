Namespace Pages

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class MulticastPage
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
            Me.lblTransmissionsActions = New System.Windows.Forms.ToolStripLabel()
            Me.lblSelectedTransmissionActions = New System.Windows.Forms.ToolStripLabel()
            Me.lblSelectedClientActions = New System.Windows.Forms.ToolStripLabel()
            Me.sep1 = New System.Windows.Forms.ToolStripSeparator()
            Me.btnNew = New System.Windows.Forms.ToolStripButton()
            Me.btnRefresh = New System.Windows.Forms.ToolStripButton()
            Me.btnStart = New System.Windows.Forms.ToolStripButton()
            Me.btnStop = New System.Windows.Forms.ToolStripButton()
            Me.btnDelete = New System.Windows.Forms.ToolStripButton()
            Me.splitMain = New SdsManager.ThemedSplitContainer()
            Me.gridTransmissions = New SdsManager.Controls.ItemGrid()
            Me.colName = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colImage = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colType = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colState = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colCriteria = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colClients = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colActivated = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colSession = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colError = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.lblClients = New SdsManager.ThemedLabel()
            Me.lblSession = New SdsManager.ThemedLabel()
            Me.btnDisconnect = New System.Windows.Forms.ToolStripButton()
            Me.gridClients = New SdsManager.Controls.ItemGrid()
            Me.colClientMac = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colClientIp = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colComputer = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colPercent = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colJoined = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colLeft = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colStream = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colReason = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.pnlContent.SuspendLayout()
            Me.tsActions.SuspendLayout()
            CType(Me.splitMain, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.splitMain.Panel1.SuspendLayout()
            Me.splitMain.Panel2.SuspendLayout()
            CType(Me.gridTransmissions, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.gridClients, System.ComponentModel.ISupportInitialize).BeginInit()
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
            Me.lblLead.Text = "Transmissions, their clients and the UDP multicast sessions the server sends them on."
            '
            'tsActions
            '
            Me.tsActions.Dock = System.Windows.Forms.DockStyle.Right
            Me.tsActions.BackColor = System.Drawing.Color.White
            Me.tsActions.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
            Me.tsActions.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.lblTransmissionsActions, Me.btnNew, Me.btnRefresh, Me.lblSelectedTransmissionActions, Me.btnStart, Me.btnStop, Me.sep1, Me.btnDelete, Me.lblSelectedClientActions, Me.btnDisconnect})
            Me.tsActions.Name = "tsActions"
            Me.tsActions.Padding = New System.Windows.Forms.Padding(12, 10, 8, 8)
            Me.tsActions.RenderMode = System.Windows.Forms.ToolStripRenderMode.System
            Me.tsActions.Size = New System.Drawing.Size(180, 560)
            Me.tsActions.TabIndex = 1
            '
            'lblTransmissionsActions
            '
            Me.lblTransmissionsActions.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblTransmissionsActions.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblTransmissionsActions.Name = "lblTransmissionsActions"
            Me.lblTransmissionsActions.Size = New System.Drawing.Size(156, 26)
            Me.lblTransmissionsActions.Text = "Transmissions"
            '
            'lblSelectedTransmissionActions
            '
            Me.lblSelectedTransmissionActions.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblSelectedTransmissionActions.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblSelectedTransmissionActions.Name = "lblSelectedTransmissionActions"
            Me.lblSelectedTransmissionActions.Size = New System.Drawing.Size(156, 26)
            Me.lblSelectedTransmissionActions.Text = "Selected transmission"
            '
            'lblSelectedClientActions
            '
            Me.lblSelectedClientActions.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblSelectedClientActions.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblSelectedClientActions.Name = "lblSelectedClientActions"
            Me.lblSelectedClientActions.Size = New System.Drawing.Size(156, 26)
            Me.lblSelectedClientActions.Text = "Selected client"
            '
            'sep1
            '
            Me.sep1.Name = "sep1"
            Me.sep1.Size = New System.Drawing.Size(156, 6)
            '
            'btnNew
            '
            Me.btnNew.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnNew.Name = "btnNew"
            Me.btnNew.Text = "New transmission"
            Me.btnNew.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnNew.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(95, Byte), Integer), CType(CType(184, Byte), Integer))
            '
            'btnRefresh
            '
            Me.btnRefresh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnRefresh.Name = "btnRefresh"
            Me.btnRefresh.Text = "Refresh"
            '
            'btnStart
            '
            Me.btnStart.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnStart.Name = "btnStart"
            Me.btnStart.Text = "Start"
            '
            'btnStop
            '
            Me.btnStop.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnStop.Name = "btnStop"
            Me.btnStop.Text = "Stop"
            '
            'btnDelete
            '
            Me.btnDelete.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnDelete.Name = "btnDelete"
            Me.btnDelete.Text = "Delete"
            '
            'gridTransmissions
            '
            Me.gridTransmissions.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colName, Me.colImage, Me.colType, Me.colState, Me.colCriteria, Me.colClients, Me.colSession, Me.colActivated, Me.colError})
            Me.gridTransmissions.Dock = System.Windows.Forms.DockStyle.Fill
            Me.gridTransmissions.EmptyText = "No transmissions."
            Me.gridTransmissions.Name = "gridTransmissions"
            Me.gridTransmissions.TabIndex = 0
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
            'colImage
            '
            Me.colImage.HeaderText = "Image"
            Me.colImage.Name = "colImage"
            Me.colImage.ReadOnly = True
            Me.colImage.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colImage.Width = 200
            '
            'colType
            '
            Me.colType.HeaderText = "Type"
            Me.colType.Name = "colType"
            Me.colType.ReadOnly = True
            Me.colType.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colType.Width = 100
            '
            'colState
            '
            Me.colState.HeaderText = "State"
            Me.colState.Name = "colState"
            Me.colState.ReadOnly = True
            Me.colState.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colState.Width = 80
            '
            'colCriteria
            '
            Me.colCriteria.HeaderText = "Start criteria"
            Me.colCriteria.Name = "colCriteria"
            Me.colCriteria.ReadOnly = True
            Me.colCriteria.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colCriteria.Width = 180
            '
            'colClients
            '
            Me.colClients.HeaderText = "Clients"
            Me.colClients.Name = "colClients"
            Me.colClients.ReadOnly = True
            Me.colClients.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colClients.Width = 60
            '
            'colActivated
            '
            Me.colActivated.HeaderText = "Activated"
            Me.colActivated.Name = "colActivated"
            Me.colActivated.ReadOnly = True
            Me.colActivated.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colActivated.Width = 130
            '
            'colSession
            '
            Me.colSession.HeaderText = "Session"
            Me.colSession.Name = "colSession"
            Me.colSession.ReadOnly = True
            Me.colSession.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colSession.Width = 170
            '
            'colError
            '
            Me.colError.HeaderText = "Last error"
            Me.colError.Name = "colError"
            Me.colError.ReadOnly = True
            Me.colError.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colError.Width = 220
            '
            'lblClients
            '
            Me.lblClients.AutoEllipsis = True
            Me.lblClients.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblClients.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblClients.Name = "lblClients"
            Me.lblClients.Size = New System.Drawing.Size(852, 24)
            Me.lblClients.TabIndex = 0
            Me.lblClients.Text = "Clients of the selected transmission"
            '
            'lblSession
            '
            Me.lblSession.AutoEllipsis = True
            Me.lblSession.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblSession.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblSession.Name = "lblSession"
            Me.lblSession.Size = New System.Drawing.Size(852, 24)
            Me.lblSession.TabIndex = 3
            Me.lblSession.Text = ""
            '
            'btnDisconnect
            '
            Me.btnDisconnect.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnDisconnect.Name = "btnDisconnect"
            Me.btnDisconnect.Text = "Disconnect"
            '
            'gridClients
            '
            Me.gridClients.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colClientMac, Me.colClientIp, Me.colComputer, Me.colPercent, Me.colStream, Me.colJoined, Me.colLeft, Me.colReason})
            Me.gridClients.Dock = System.Windows.Forms.DockStyle.Fill
            Me.gridClients.EmptyText = "Select a transmission to see its clients."
            Me.gridClients.Name = "gridClients"
            Me.gridClients.TabIndex = 2
            '
            'colClientMac
            '
            Me.colClientMac.HeaderText = "MAC"
            Me.colClientMac.Name = "colClientMac"
            Me.colClientMac.ReadOnly = True
            Me.colClientMac.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colClientMac.Width = 140
            '
            'colClientIp
            '
            Me.colClientIp.HeaderText = "IP"
            Me.colClientIp.Name = "colClientIp"
            Me.colClientIp.ReadOnly = True
            Me.colClientIp.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colClientIp.Width = 110
            '
            'colComputer
            '
            Me.colComputer.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
            Me.colComputer.HeaderText = "Computer"
            Me.colComputer.MinimumWidth = 120
            Me.colComputer.Name = "colComputer"
            Me.colComputer.ReadOnly = True
            Me.colComputer.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            '
            'colPercent
            '
            Me.colPercent.HeaderText = "Progress"
            Me.colPercent.Name = "colPercent"
            Me.colPercent.ReadOnly = True
            Me.colPercent.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colPercent.Width = 80
            '
            'colJoined
            '
            Me.colJoined.HeaderText = "Joined"
            Me.colJoined.Name = "colJoined"
            Me.colJoined.ReadOnly = True
            Me.colJoined.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colJoined.Width = 130
            '
            'colLeft
            '
            Me.colLeft.HeaderText = "Left"
            Me.colLeft.Name = "colLeft"
            Me.colLeft.ReadOnly = True
            Me.colLeft.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colLeft.Width = 130
            '
            'colStream
            '
            Me.colStream.HeaderText = "Stream"
            Me.colStream.Name = "colStream"
            Me.colStream.ReadOnly = True
            Me.colStream.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colStream.Width = 60
            '
            'colReason
            '
            Me.colReason.HeaderText = "Disconnect reason"
            Me.colReason.Name = "colReason"
            Me.colReason.ReadOnly = True
            Me.colReason.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            Me.colReason.Width = 220
            '
            'splitMain
            '
            Me.splitMain.Dock = System.Windows.Forms.DockStyle.Fill
            Me.splitMain.Name = "splitMain"
            Me.splitMain.Orientation = System.Windows.Forms.Orientation.Horizontal
            Me.splitMain.Panel1.Controls.Add(Me.gridTransmissions)
            Me.splitMain.Panel2.Controls.Add(Me.gridClients)
            Me.splitMain.Panel2.Controls.Add(Me.lblSession)
            Me.splitMain.Panel2.Controls.Add(Me.lblClients)
            Me.splitMain.Size = New System.Drawing.Size(852, 470)
            Me.splitMain.SplitterDistance = 270
            Me.splitMain.TabIndex = 2
            '
            'pnlContent
            '
            Me.pnlContent.Controls.Add(Me.splitMain)
            Me.pnlContent.Controls.Add(Me.lblLead)
            Me.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlContent.Location = New System.Drawing.Point(0, 0)
            Me.pnlContent.Name = "pnlContent"
            Me.pnlContent.Padding = New System.Windows.Forms.Padding(24, 12, 24, 12)
            Me.pnlContent.Size = New System.Drawing.Size(720, 560)
            Me.pnlContent.TabIndex = 0
            '
            'MulticastPage
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.Controls.Add(Me.pnlContent)
            Me.Controls.Add(Me.tsActions)
            Me.Name = "MulticastPage"
            Me.Size = New System.Drawing.Size(900, 560)
            Me.splitMain.Panel1.ResumeLayout(False)
            Me.splitMain.Panel2.ResumeLayout(False)
            Me.splitMain.Panel2.PerformLayout()
            CType(Me.splitMain, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.gridClients, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.gridTransmissions, System.ComponentModel.ISupportInitialize).EndInit()
            Me.pnlContent.ResumeLayout(False)
            Me.pnlContent.PerformLayout()
            Me.tsActions.ResumeLayout(False)
            Me.tsActions.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

        Friend WithEvents lblLead As SdsManager.ThemedLabel
        Friend WithEvents pnlContent As SdsManager.ThemedPanel
        Friend WithEvents tsActions As SdsManager.Controls.ActionSidebar
        Friend WithEvents lblTransmissionsActions As System.Windows.Forms.ToolStripLabel
        Friend WithEvents lblSelectedTransmissionActions As System.Windows.Forms.ToolStripLabel
        Friend WithEvents lblSelectedClientActions As System.Windows.Forms.ToolStripLabel
        Friend WithEvents sep1 As System.Windows.Forms.ToolStripSeparator
        Friend WithEvents btnNew As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnRefresh As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnStart As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnStop As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnDelete As System.Windows.Forms.ToolStripButton
        Friend WithEvents splitMain As SdsManager.ThemedSplitContainer
        Friend WithEvents gridTransmissions As SdsManager.Controls.ItemGrid
        Friend WithEvents colName As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colImage As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colType As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colState As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colCriteria As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colClients As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colActivated As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colSession As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colError As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents lblClients As SdsManager.ThemedLabel
        Friend WithEvents lblSession As SdsManager.ThemedLabel
        Friend WithEvents btnDisconnect As System.Windows.Forms.ToolStripButton
        Friend WithEvents gridClients As SdsManager.Controls.ItemGrid
        Friend WithEvents colClientMac As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colClientIp As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colComputer As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colPercent As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colJoined As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colLeft As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colStream As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colReason As System.Windows.Forms.DataGridViewTextBoxColumn

    End Class

End Namespace
