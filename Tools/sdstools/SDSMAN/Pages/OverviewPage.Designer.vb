Namespace Pages

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class OverviewPage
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
            Me.lblQuickActions = New System.Windows.Forms.ToolStripLabel()
            Me.btnAddImages = New System.Windows.Forms.ToolStripButton()
            Me.btnImportDrivers = New System.Windows.Forms.ToolStripButton()
            Me.btnAddComputer = New System.Windows.Forms.ToolStripButton()
            Me.btnNewTransmission = New System.Windows.Forms.ToolStripButton()
            Me.lblServerActions = New System.Windows.Forms.ToolStripLabel()
            Me.lblSharesActions = New System.Windows.Forms.ToolStripLabel()
            Me.btnRefresh = New System.Windows.Forms.ToolStripButton()
            Me.btnReconcile = New System.Windows.Forms.ToolStripButton()
            Me.btnOpenImagesShare = New System.Windows.Forms.ToolStripButton()
            Me.btnOpenDriversShare = New System.Windows.Forms.ToolStripButton()
            Me.flowPage = New SdsManager.ThemedFlowLayoutPanel()
            Me.flowTiles = New SdsManager.ThemedFlowLayoutPanel()
            Me.tileImageGroups = New SdsManager.Controls.CountTile()
            Me.tileImages = New SdsManager.Controls.CountTile()
            Me.tileDriverPackages = New SdsManager.Controls.CountTile()
            Me.tileDriverGroups = New SdsManager.Controls.CountTile()
            Me.tileComputers = New SdsManager.Controls.CountTile()
            Me.tilePending = New SdsManager.Controls.CountTile()
            Me.tileMulticast = New SdsManager.Controls.CountTile()
            Me.lblAttentionHeading = New SdsManager.ThemedLabel()
            Me.flowAttention = New SdsManager.ThemedFlowLayoutPanel()
            Me.lblServerHeading = New SdsManager.ThemedLabel()
            Me.tblServer = New SdsManager.ThemedTableLayoutPanel()
            Me.lblServerCaption = New SdsManager.ThemedLabel()
            Me.txtServer = New SdsManager.ThemedTextBox()
            Me.lblVersionCaption = New SdsManager.ThemedLabel()
            Me.txtVersion = New SdsManager.ThemedTextBox()
            Me.lblRootCaption = New SdsManager.ThemedLabel()
            Me.txtRoot = New SdsManager.ThemedTextBox()
            Me.lblImagesShareCaption = New SdsManager.ThemedLabel()
            Me.txtImagesShare = New SdsManager.ThemedTextBox()
            Me.lblDriversShareCaption = New SdsManager.ThemedLabel()
            Me.txtDriversShare = New SdsManager.ThemedTextBox()
            Me.lblPxeCoreCaption = New SdsManager.ThemedLabel()
            Me.txtPxeCore = New SdsManager.ThemedTextBox()
            Me.lblDataDirectoryCaption = New SdsManager.ThemedLabel()
            Me.txtDataDirectory = New SdsManager.ThemedTextBox()
            Me.lblActiveDirectoryCaption = New SdsManager.ThemedLabel()
            Me.txtActiveDirectory = New SdsManager.ThemedTextBox()
            Me.lblJobsHeading = New SdsManager.ThemedLabel()
            Me.gridRecentJobs = New SdsManager.Controls.ItemGrid()
            Me.colCreated = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colType = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colDescription = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colStatus = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.pnlContent.SuspendLayout()
            Me.tsActions.SuspendLayout()
            Me.flowPage.SuspendLayout()
            Me.flowTiles.SuspendLayout()
            Me.tblServer.SuspendLayout()
            CType(Me.gridRecentJobs, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'lblLead
            '
            Me.lblLead.AutoEllipsis = True
            Me.lblLead.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblLead.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblLead.Location = New System.Drawing.Point(24, 12)
            Me.lblLead.Name = "lblLead"
            Me.lblLead.Size = New System.Drawing.Size(1304, 28)
            Me.lblLead.TabIndex = 0
            Me.lblLead.Text = "Connecting..."
            '
            'tsActions
            '
            Me.tsActions.Dock = System.Windows.Forms.DockStyle.Right
            Me.tsActions.BackColor = System.Drawing.Color.White
            Me.tsActions.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
            Me.tsActions.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.lblQuickActions, Me.btnAddImages, Me.btnImportDrivers, Me.btnAddComputer, Me.btnNewTransmission, Me.lblServerActions, Me.btnRefresh, Me.btnReconcile, Me.lblSharesActions, Me.btnOpenImagesShare, Me.btnOpenDriversShare})
            Me.tsActions.Name = "tsActions"
            Me.tsActions.Padding = New System.Windows.Forms.Padding(12, 10, 8, 8)
            Me.tsActions.RenderMode = System.Windows.Forms.ToolStripRenderMode.System
            Me.tsActions.Size = New System.Drawing.Size(180, 663)
            Me.tsActions.TabIndex = 1
            '
            'lblQuickActions
            '
            Me.lblQuickActions.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblQuickActions.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblQuickActions.Name = "lblQuickActions"
            Me.lblQuickActions.Size = New System.Drawing.Size(156, 26)
            Me.lblQuickActions.Text = "Quick actions"
            '
            'btnAddImages
            '
            Me.btnAddImages.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnAddImages.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnAddImages.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(95, Byte), Integer), CType(CType(184, Byte), Integer))
            Me.btnAddImages.Name = "btnAddImages"
            Me.btnAddImages.Size = New System.Drawing.Size(100, 20)
            Me.btnAddImages.Text = "Add images"
            '
            'btnImportDrivers
            '
            Me.btnImportDrivers.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnImportDrivers.Name = "btnImportDrivers"
            Me.btnImportDrivers.Size = New System.Drawing.Size(100, 20)
            Me.btnImportDrivers.Text = "Add drivers"
            '
            'btnAddComputer
            '
            Me.btnAddComputer.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnAddComputer.Name = "btnAddComputer"
            Me.btnAddComputer.Size = New System.Drawing.Size(100, 20)
            Me.btnAddComputer.Text = "Add computer"
            '
            'btnNewTransmission
            '
            Me.btnNewTransmission.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnNewTransmission.Name = "btnNewTransmission"
            Me.btnNewTransmission.Size = New System.Drawing.Size(100, 20)
            Me.btnNewTransmission.Text = "New transmission"
            '
            'lblServerActions
            '
            Me.lblServerActions.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblServerActions.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblServerActions.Name = "lblServerActions"
            Me.lblServerActions.Size = New System.Drawing.Size(156, 26)
            Me.lblServerActions.Text = "Server"
            '
            'lblSharesActions
            '
            Me.lblSharesActions.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblSharesActions.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblSharesActions.Name = "lblSharesActions"
            Me.lblSharesActions.Size = New System.Drawing.Size(156, 26)
            Me.lblSharesActions.Text = "Shares"
            '
            'btnRefresh
            '
            Me.btnRefresh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnRefresh.Name = "btnRefresh"
            Me.btnRefresh.Size = New System.Drawing.Size(50, 20)
            Me.btnRefresh.Text = "Refresh"
            '
            'btnReconcile
            '
            Me.btnReconcile.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnReconcile.Name = "btnReconcile"
            Me.btnReconcile.Size = New System.Drawing.Size(136, 20)
            Me.btnReconcile.Text = "Run consistency check"
            '
            'btnOpenImagesShare
            '
            Me.btnOpenImagesShare.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnOpenImagesShare.Name = "btnOpenImagesShare"
            Me.btnOpenImagesShare.Size = New System.Drawing.Size(112, 20)
            Me.btnOpenImagesShare.Text = "Open images share"
            '
            'btnOpenDriversShare
            '
            Me.btnOpenDriversShare.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnOpenDriversShare.Name = "btnOpenDriversShare"
            Me.btnOpenDriversShare.Size = New System.Drawing.Size(109, 20)
            Me.btnOpenDriversShare.Text = "Open drivers share"
            '
            'flowPage
            '
            Me.flowPage.AutoScroll = True
            Me.flowPage.Controls.Add(Me.flowTiles)
            Me.flowPage.Controls.Add(Me.lblAttentionHeading)
            Me.flowPage.Controls.Add(Me.flowAttention)
            Me.flowPage.Controls.Add(Me.lblServerHeading)
            Me.flowPage.Controls.Add(Me.tblServer)
            Me.flowPage.Controls.Add(Me.lblJobsHeading)
            Me.flowPage.Controls.Add(Me.gridRecentJobs)
            Me.flowPage.Dock = System.Windows.Forms.DockStyle.Fill
            Me.flowPage.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
            Me.flowPage.Location = New System.Drawing.Point(24, 67)
            Me.flowPage.Name = "flowPage"
            Me.flowPage.Size = New System.Drawing.Size(1304, 561)
            Me.flowPage.TabIndex = 2
            Me.flowPage.WrapContents = False
            '
            'flowTiles
            '
            Me.flowTiles.AutoSize = True
            Me.flowTiles.Controls.Add(Me.tileImageGroups)
            Me.flowTiles.Controls.Add(Me.tileImages)
            Me.flowTiles.Controls.Add(Me.tileDriverPackages)
            Me.flowTiles.Controls.Add(Me.tileDriverGroups)
            Me.flowTiles.Controls.Add(Me.tileComputers)
            Me.flowTiles.Controls.Add(Me.tilePending)
            Me.flowTiles.Controls.Add(Me.tileMulticast)
            Me.flowTiles.Location = New System.Drawing.Point(0, 0)
            Me.flowTiles.Margin = New System.Windows.Forms.Padding(0, 0, 0, 12)
            Me.flowTiles.MaximumSize = New System.Drawing.Size(830, 0)
            Me.flowTiles.Name = "flowTiles"
            Me.flowTiles.Size = New System.Drawing.Size(800, 172)
            Me.flowTiles.TabIndex = 0
            '
            'tileImageGroups
            '
            Me.tileImageGroups.Caption = "Image groups"
            Me.tileImageGroups.Location = New System.Drawing.Point(0, 0)
            Me.tileImageGroups.Name = "tileImageGroups"
            Me.tileImageGroups.TabIndex = 0
            '
            'tileImages
            '
            Me.tileImages.Caption = "Install images"
            Me.tileImages.Location = New System.Drawing.Point(160, 0)
            Me.tileImages.Name = "tileImages"
            Me.tileImages.TabIndex = 1
            '
            'tileDriverPackages
            '
            Me.tileDriverPackages.Caption = "Driver packages"
            Me.tileDriverPackages.Location = New System.Drawing.Point(320, 0)
            Me.tileDriverPackages.Name = "tileDriverPackages"
            Me.tileDriverPackages.TabIndex = 2
            '
            'tileDriverGroups
            '
            Me.tileDriverGroups.Caption = "Driver groups"
            Me.tileDriverGroups.Location = New System.Drawing.Point(480, 0)
            Me.tileDriverGroups.Name = "tileDriverGroups"
            Me.tileDriverGroups.TabIndex = 3
            '
            'tileComputers
            '
            Me.tileComputers.Caption = "Known computers"
            Me.tileComputers.Location = New System.Drawing.Point(640, 0)
            Me.tileComputers.Name = "tileComputers"
            Me.tileComputers.TabIndex = 4
            '
            'tilePending
            '
            Me.tilePending.Caption = "Pending devices"
            Me.tilePending.Location = New System.Drawing.Point(0, 86)
            Me.tilePending.Name = "tilePending"
            Me.tilePending.TabIndex = 5
            '
            'tileMulticast
            '
            Me.tileMulticast.Caption = "Multicast"
            Me.tileMulticast.Location = New System.Drawing.Point(160, 86)
            Me.tileMulticast.Name = "tileMulticast"
            Me.tileMulticast.TabIndex = 6
            '
            'lblAttentionHeading
            '
            Me.lblAttentionHeading.AutoSize = True
            Me.lblAttentionHeading.Font = New System.Drawing.Font("Segoe UI Semibold", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblAttentionHeading.Location = New System.Drawing.Point(0, 188)
            Me.lblAttentionHeading.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblAttentionHeading.Name = "lblAttentionHeading"
            Me.lblAttentionHeading.Size = New System.Drawing.Size(118, 20)
            Me.lblAttentionHeading.TabIndex = 1
            Me.lblAttentionHeading.Text = "Needs attention"
            '
            'flowAttention
            '
            Me.flowAttention.AutoSize = True
            Me.flowAttention.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
            Me.flowAttention.Location = New System.Drawing.Point(0, 214)
            Me.flowAttention.Margin = New System.Windows.Forms.Padding(0, 0, 0, 12)
            Me.flowAttention.Name = "flowAttention"
            Me.flowAttention.Size = New System.Drawing.Size(0, 0)
            Me.flowAttention.TabIndex = 2
            Me.flowAttention.WrapContents = False
            '
            'lblServerHeading
            '
            Me.lblServerHeading.AutoSize = True
            Me.lblServerHeading.Font = New System.Drawing.Font("Segoe UI Semibold", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblServerHeading.Location = New System.Drawing.Point(0, 230)
            Me.lblServerHeading.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblServerHeading.Name = "lblServerHeading"
            Me.lblServerHeading.Size = New System.Drawing.Size(54, 20)
            Me.lblServerHeading.TabIndex = 3
            Me.lblServerHeading.Text = "Server"
            '
            'tblServer
            '
            Me.tblServer.AutoSize = True
            Me.tblServer.ColumnCount = 2
            Me.tblServer.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150.0!))
            Me.tblServer.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tblServer.Controls.Add(Me.lblServerCaption, 0, 0)
            Me.tblServer.Controls.Add(Me.txtServer, 1, 0)
            Me.tblServer.Controls.Add(Me.lblVersionCaption, 0, 1)
            Me.tblServer.Controls.Add(Me.txtVersion, 1, 1)
            Me.tblServer.Controls.Add(Me.lblRootCaption, 0, 2)
            Me.tblServer.Controls.Add(Me.txtRoot, 1, 2)
            Me.tblServer.Controls.Add(Me.lblImagesShareCaption, 0, 3)
            Me.tblServer.Controls.Add(Me.txtImagesShare, 1, 3)
            Me.tblServer.Controls.Add(Me.lblDriversShareCaption, 0, 4)
            Me.tblServer.Controls.Add(Me.txtDriversShare, 1, 4)
            Me.tblServer.Controls.Add(Me.lblPxeCoreCaption, 0, 5)
            Me.tblServer.Controls.Add(Me.txtPxeCore, 1, 5)
            Me.tblServer.Controls.Add(Me.lblDataDirectoryCaption, 0, 6)
            Me.tblServer.Controls.Add(Me.txtDataDirectory, 1, 6)
            Me.tblServer.Controls.Add(Me.lblActiveDirectoryCaption, 0, 7)
            Me.tblServer.Controls.Add(Me.txtActiveDirectory, 1, 7)
            Me.tblServer.Location = New System.Drawing.Point(0, 256)
            Me.tblServer.Margin = New System.Windows.Forms.Padding(0, 0, 0, 12)
            Me.tblServer.Name = "tblServer"
            Me.tblServer.RowCount = 8
            Me.tblServer.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblServer.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblServer.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblServer.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblServer.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblServer.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblServer.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblServer.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblServer.Size = New System.Drawing.Size(250, 187)
            Me.tblServer.TabIndex = 4
            '
            'lblServerCaption
            '
            Me.lblServerCaption.AutoSize = True
            Me.lblServerCaption.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblServerCaption.Location = New System.Drawing.Point(0, 4)
            Me.lblServerCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 4)
            Me.lblServerCaption.Name = "lblServerCaption"
            Me.lblServerCaption.Size = New System.Drawing.Size(39, 15)
            Me.lblServerCaption.TabIndex = 0
            Me.lblServerCaption.Text = "Server"
            '
            'txtServer
            '
            Me.txtServer.BackColor = System.Drawing.Color.White
            Me.txtServer.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtServer.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtServer.Location = New System.Drawing.Point(150, 4)
            Me.txtServer.Margin = New System.Windows.Forms.Padding(0, 4, 0, 4)
            Me.txtServer.Name = "txtServer"
            Me.txtServer.ReadOnly = True
            Me.txtServer.Size = New System.Drawing.Size(100, 16)
            Me.txtServer.TabIndex = 1
            '
            'lblVersionCaption
            '
            Me.lblVersionCaption.AutoSize = True
            Me.lblVersionCaption.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblVersionCaption.Location = New System.Drawing.Point(0, 28)
            Me.lblVersionCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 4)
            Me.lblVersionCaption.Name = "lblVersionCaption"
            Me.lblVersionCaption.Size = New System.Drawing.Size(45, 15)
            Me.lblVersionCaption.TabIndex = 2
            Me.lblVersionCaption.Text = "Version"
            '
            'txtVersion
            '
            Me.txtVersion.BackColor = System.Drawing.Color.White
            Me.txtVersion.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtVersion.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtVersion.Location = New System.Drawing.Point(150, 28)
            Me.txtVersion.Margin = New System.Windows.Forms.Padding(0, 4, 0, 4)
            Me.txtVersion.Name = "txtVersion"
            Me.txtVersion.ReadOnly = True
            Me.txtVersion.Size = New System.Drawing.Size(100, 16)
            Me.txtVersion.TabIndex = 3
            '
            'lblRootCaption
            '
            Me.lblRootCaption.AutoSize = True
            Me.lblRootCaption.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblRootCaption.Location = New System.Drawing.Point(0, 52)
            Me.lblRootCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 4)
            Me.lblRootCaption.Name = "lblRootCaption"
            Me.lblRootCaption.Size = New System.Drawing.Size(32, 15)
            Me.lblRootCaption.TabIndex = 4
            Me.lblRootCaption.Text = "Root"
            '
            'txtRoot
            '
            Me.txtRoot.BackColor = System.Drawing.Color.White
            Me.txtRoot.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtRoot.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtRoot.Font = New System.Drawing.Font("Consolas", 9.0!)
            Me.txtRoot.Location = New System.Drawing.Point(150, 52)
            Me.txtRoot.Margin = New System.Windows.Forms.Padding(0, 4, 0, 4)
            Me.txtRoot.Name = "txtRoot"
            Me.txtRoot.ReadOnly = True
            Me.txtRoot.Size = New System.Drawing.Size(100, 15)
            Me.txtRoot.TabIndex = 5
            '
            'lblImagesShareCaption
            '
            Me.lblImagesShareCaption.AutoSize = True
            Me.lblImagesShareCaption.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblImagesShareCaption.Location = New System.Drawing.Point(0, 75)
            Me.lblImagesShareCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 4)
            Me.lblImagesShareCaption.Name = "lblImagesShareCaption"
            Me.lblImagesShareCaption.Size = New System.Drawing.Size(76, 15)
            Me.lblImagesShareCaption.TabIndex = 6
            Me.lblImagesShareCaption.Text = "Images share"
            '
            'txtImagesShare
            '
            Me.txtImagesShare.BackColor = System.Drawing.Color.White
            Me.txtImagesShare.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtImagesShare.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtImagesShare.Font = New System.Drawing.Font("Consolas", 9.0!)
            Me.txtImagesShare.Location = New System.Drawing.Point(150, 75)
            Me.txtImagesShare.Margin = New System.Windows.Forms.Padding(0, 4, 0, 4)
            Me.txtImagesShare.Name = "txtImagesShare"
            Me.txtImagesShare.ReadOnly = True
            Me.txtImagesShare.Size = New System.Drawing.Size(100, 15)
            Me.txtImagesShare.TabIndex = 7
            '
            'lblDriversShareCaption
            '
            Me.lblDriversShareCaption.AutoSize = True
            Me.lblDriversShareCaption.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblDriversShareCaption.Location = New System.Drawing.Point(0, 98)
            Me.lblDriversShareCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 4)
            Me.lblDriversShareCaption.Name = "lblDriversShareCaption"
            Me.lblDriversShareCaption.Size = New System.Drawing.Size(74, 15)
            Me.lblDriversShareCaption.TabIndex = 8
            Me.lblDriversShareCaption.Text = "Drivers share"
            '
            'txtDriversShare
            '
            Me.txtDriversShare.BackColor = System.Drawing.Color.White
            Me.txtDriversShare.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtDriversShare.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtDriversShare.Font = New System.Drawing.Font("Consolas", 9.0!)
            Me.txtDriversShare.Location = New System.Drawing.Point(150, 98)
            Me.txtDriversShare.Margin = New System.Windows.Forms.Padding(0, 4, 0, 4)
            Me.txtDriversShare.Name = "txtDriversShare"
            Me.txtDriversShare.ReadOnly = True
            Me.txtDriversShare.Size = New System.Drawing.Size(100, 15)
            Me.txtDriversShare.TabIndex = 9
            '
            'lblPxeCoreCaption
            '
            Me.lblPxeCoreCaption.AutoSize = True
            Me.lblPxeCoreCaption.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblPxeCoreCaption.Location = New System.Drawing.Point(0, 121)
            Me.lblPxeCoreCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 4)
            Me.lblPxeCoreCaption.Name = "lblPxeCoreCaption"
            Me.lblPxeCoreCaption.Size = New System.Drawing.Size(57, 15)
            Me.lblPxeCoreCaption.TabIndex = 10
            Me.lblPxeCoreCaption.Text = "PXECORE"
            '
            'txtPxeCore
            '
            Me.txtPxeCore.BackColor = System.Drawing.Color.White
            Me.txtPxeCore.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtPxeCore.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtPxeCore.Font = New System.Drawing.Font("Consolas", 9.0!)
            Me.txtPxeCore.Location = New System.Drawing.Point(150, 121)
            Me.txtPxeCore.Margin = New System.Windows.Forms.Padding(0, 4, 0, 4)
            Me.txtPxeCore.Name = "txtPxeCore"
            Me.txtPxeCore.ReadOnly = True
            Me.txtPxeCore.Size = New System.Drawing.Size(100, 15)
            Me.txtPxeCore.TabIndex = 11
            '
            'lblDataDirectoryCaption
            '
            Me.lblDataDirectoryCaption.AutoSize = True
            Me.lblDataDirectoryCaption.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblDataDirectoryCaption.Location = New System.Drawing.Point(0, 144)
            Me.lblDataDirectoryCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 4)
            Me.lblDataDirectoryCaption.Name = "lblDataDirectoryCaption"
            Me.lblDataDirectoryCaption.Size = New System.Drawing.Size(81, 15)
            Me.lblDataDirectoryCaption.TabIndex = 12
            Me.lblDataDirectoryCaption.Text = "Data directory"
            '
            'txtDataDirectory
            '
            Me.txtDataDirectory.BackColor = System.Drawing.Color.White
            Me.txtDataDirectory.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtDataDirectory.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtDataDirectory.Font = New System.Drawing.Font("Consolas", 9.0!)
            Me.txtDataDirectory.Location = New System.Drawing.Point(150, 144)
            Me.txtDataDirectory.Margin = New System.Windows.Forms.Padding(0, 4, 0, 4)
            Me.txtDataDirectory.Name = "txtDataDirectory"
            Me.txtDataDirectory.ReadOnly = True
            Me.txtDataDirectory.Size = New System.Drawing.Size(100, 15)
            Me.txtDataDirectory.TabIndex = 13
            '
            'lblActiveDirectoryCaption
            '
            Me.lblActiveDirectoryCaption.AutoSize = True
            Me.lblActiveDirectoryCaption.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblActiveDirectoryCaption.Location = New System.Drawing.Point(0, 167)
            Me.lblActiveDirectoryCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 4)
            Me.lblActiveDirectoryCaption.Name = "lblActiveDirectoryCaption"
            Me.lblActiveDirectoryCaption.Size = New System.Drawing.Size(91, 15)
            Me.lblActiveDirectoryCaption.TabIndex = 14
            Me.lblActiveDirectoryCaption.Text = "Active Directory"
            '
            'txtActiveDirectory
            '
            Me.txtActiveDirectory.BackColor = System.Drawing.Color.White
            Me.txtActiveDirectory.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtActiveDirectory.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtActiveDirectory.Location = New System.Drawing.Point(150, 167)
            Me.txtActiveDirectory.Margin = New System.Windows.Forms.Padding(0, 4, 0, 4)
            Me.txtActiveDirectory.Name = "txtActiveDirectory"
            Me.txtActiveDirectory.ReadOnly = True
            Me.txtActiveDirectory.Size = New System.Drawing.Size(100, 16)
            Me.txtActiveDirectory.TabIndex = 15
            '
            'lblJobsHeading
            '
            Me.lblJobsHeading.AutoSize = True
            Me.lblJobsHeading.Font = New System.Drawing.Font("Segoe UI Semibold", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblJobsHeading.Location = New System.Drawing.Point(0, 459)
            Me.lblJobsHeading.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblJobsHeading.Name = "lblJobsHeading"
            Me.lblJobsHeading.Size = New System.Drawing.Size(87, 20)
            Me.lblJobsHeading.TabIndex = 5
            Me.lblJobsHeading.Text = "Recent jobs"
            '
            'gridRecentJobs
            '
            Me.gridRecentJobs.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colCreated, Me.colType, Me.colDescription, Me.colStatus})
            Me.gridRecentJobs.EmptyText = "No jobs yet."
            Me.gridRecentJobs.Location = New System.Drawing.Point(3, 488)
            Me.gridRecentJobs.MultiSelect = False
            Me.gridRecentJobs.Name = "gridRecentJobs"
            Me.gridRecentJobs.Size = New System.Drawing.Size(800, 190)
            Me.gridRecentJobs.TabIndex = 6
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
            Me.colStatus.Width = 110
            '
            'pnlContent
            '
            Me.pnlContent.Controls.Add(Me.flowPage)
            Me.pnlContent.Controls.Add(Me.lblLead)
            Me.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlContent.Location = New System.Drawing.Point(0, 0)
            Me.pnlContent.Name = "pnlContent"
            Me.pnlContent.Padding = New System.Windows.Forms.Padding(24, 12, 24, 12)
            Me.pnlContent.Size = New System.Drawing.Size(1172, 663)
            Me.pnlContent.TabIndex = 0
            '
            'OverviewPage
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.Controls.Add(Me.pnlContent)
            Me.Controls.Add(Me.tsActions)
            Me.Name = "OverviewPage"
            Me.Size = New System.Drawing.Size(1352, 663)
            Me.pnlContent.ResumeLayout(False)
            Me.pnlContent.PerformLayout()
            Me.tsActions.ResumeLayout(False)
            Me.tsActions.PerformLayout()
            Me.flowPage.ResumeLayout(False)
            Me.flowPage.PerformLayout()
            Me.flowTiles.ResumeLayout(False)
            Me.tblServer.ResumeLayout(False)
            Me.tblServer.PerformLayout()
            CType(Me.gridRecentJobs, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents lblLead As SdsManager.ThemedLabel
        Friend WithEvents pnlContent As SdsManager.ThemedPanel
        Friend WithEvents tsActions As SdsManager.Controls.ActionSidebar
        Friend WithEvents lblQuickActions As System.Windows.Forms.ToolStripLabel
        Friend WithEvents btnAddImages As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnImportDrivers As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnAddComputer As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnNewTransmission As System.Windows.Forms.ToolStripButton
        Friend WithEvents lblServerActions As System.Windows.Forms.ToolStripLabel
        Friend WithEvents lblSharesActions As System.Windows.Forms.ToolStripLabel
        Friend WithEvents btnRefresh As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnReconcile As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnOpenImagesShare As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnOpenDriversShare As System.Windows.Forms.ToolStripButton
        Friend WithEvents flowPage As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents flowTiles As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents tileImageGroups As SdsManager.Controls.CountTile
        Friend WithEvents tileImages As SdsManager.Controls.CountTile
        Friend WithEvents tileDriverPackages As SdsManager.Controls.CountTile
        Friend WithEvents tileDriverGroups As SdsManager.Controls.CountTile
        Friend WithEvents tileComputers As SdsManager.Controls.CountTile
        Friend WithEvents tilePending As SdsManager.Controls.CountTile
        Friend WithEvents tileMulticast As SdsManager.Controls.CountTile
        Friend WithEvents lblAttentionHeading As SdsManager.ThemedLabel
        Friend WithEvents flowAttention As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents lblServerHeading As SdsManager.ThemedLabel
        Friend WithEvents tblServer As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents lblServerCaption As SdsManager.ThemedLabel
        Friend WithEvents txtServer As SdsManager.ThemedTextBox
        Friend WithEvents lblVersionCaption As SdsManager.ThemedLabel
        Friend WithEvents txtVersion As SdsManager.ThemedTextBox
        Friend WithEvents lblRootCaption As SdsManager.ThemedLabel
        Friend WithEvents txtRoot As SdsManager.ThemedTextBox
        Friend WithEvents lblImagesShareCaption As SdsManager.ThemedLabel
        Friend WithEvents txtImagesShare As SdsManager.ThemedTextBox
        Friend WithEvents lblDriversShareCaption As SdsManager.ThemedLabel
        Friend WithEvents txtDriversShare As SdsManager.ThemedTextBox
        Friend WithEvents lblPxeCoreCaption As SdsManager.ThemedLabel
        Friend WithEvents txtPxeCore As SdsManager.ThemedTextBox
        Friend WithEvents lblDataDirectoryCaption As SdsManager.ThemedLabel
        Friend WithEvents txtDataDirectory As SdsManager.ThemedTextBox
        Friend WithEvents lblActiveDirectoryCaption As SdsManager.ThemedLabel
        Friend WithEvents txtActiveDirectory As SdsManager.ThemedTextBox
        Friend WithEvents lblJobsHeading As SdsManager.ThemedLabel
        Friend WithEvents gridRecentJobs As SdsManager.Controls.ItemGrid
        Friend WithEvents colCreated As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colType As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colDescription As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colStatus As System.Windows.Forms.DataGridViewTextBoxColumn

    End Class

End Namespace
