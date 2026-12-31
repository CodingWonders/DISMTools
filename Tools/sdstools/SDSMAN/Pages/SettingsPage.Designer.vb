Namespace Pages

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class SettingsPage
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
            Me.lblSettingsActions = New System.Windows.Forms.ToolStripLabel()
            Me.btnSave = New System.Windows.Forms.ToolStripButton()
            Me.btnReload = New System.Windows.Forms.ToolStripButton()
            Me.tabSettings = New SdsManager.ThemedTabControl()
            Me.tpClientResponse = New SdsManager.ThemedTabPage()
            Me.fieldsClientResponse = New SdsManager.Controls.FieldsPanel()
            Me.tpNaming = New SdsManager.ThemedTabPage()
            Me.fieldsNaming = New SdsManager.Controls.FieldsPanel()
            Me.tpLogging = New SdsManager.ThemedTabPage()
            Me.fieldsLogging = New SdsManager.Controls.FieldsPanel()
            Me.tpMulticast = New SdsManager.ThemedTabPage()
            Me.tpWebConsole = New SdsManager.ThemedTabPage()
            Me.fieldsMulticast = New SdsManager.Controls.FieldsPanel()
            Me.fieldsWebConsole = New SdsManager.Controls.FieldsPanel()
            Me.tblWebConsole = New SdsManager.ThemedTableLayoutPanel()
            Me.lblWebConsoleHeading = New SdsManager.ThemedLabel()
            Me.lblWebConsoleInfo = New SdsManager.ThemedLabel()
            Me.lblWebConsoleState = New SdsManager.ThemedLabel()
            Me.lnkWebConsole = New SdsManager.ThemedLinkLabel()
            Me.lblWebConsoleNote = New SdsManager.ThemedLabel()
            Me.tpUnattend = New SdsManager.ThemedTabPage()
            Me.btnEditUnattend = New SdsManager.ThemedButton()
            Me.btnRemoveUnattend = New SdsManager.ThemedButton()
            Me.cboArchitecture = New SdsManager.ThemedComboBox()
            Me.lblArchitecture = New SdsManager.ThemedLabel()
            Me.lblUnattendHint = New SdsManager.ThemedLabel()
            Me.lblUnattendState = New SdsManager.ThemedLabel()
            Me.tpServerOptions = New SdsManager.ThemedTabPage()
            Me.pnlServerOptions = New SdsManager.ThemedPanel()
            Me.tblServerOptions = New SdsManager.ThemedTableLayoutPanel()
            Me.lblStagingHeading = New SdsManager.ThemedLabel()
            Me.lblStagingInfo = New SdsManager.ThemedLabel()
            Me.flpStaging = New SdsManager.ThemedFlowLayoutPanel()
            Me.btnCleanStaging = New SdsManager.ThemedButton()
            Me.lblStagingSize = New SdsManager.ThemedLabel()
            Me.lblBootHeading = New SdsManager.ThemedLabel()
            Me.lblBootInfo = New SdsManager.ThemedLabel()
            Me.lblBootImage = New SdsManager.ThemedLabel()
            Me.flpBoot = New SdsManager.ThemedFlowLayoutPanel()
            Me.btnReplaceBootImage = New SdsManager.ThemedButton()
            Me.btnCreateBootImage = New SdsManager.ThemedButton()
            Me.lblRootHeading = New SdsManager.ThemedLabel()
            Me.lblRootInfo = New SdsManager.ThemedLabel()
            Me.lblRoot = New SdsManager.ThemedLabel()
            Me.flpRoot = New SdsManager.ThemedFlowLayoutPanel()
            Me.btnMoveRoot = New SdsManager.ThemedButton()
            Me.lblGroupsHeading = New SdsManager.ThemedLabel()
            Me.lblGroupsInfo = New SdsManager.ThemedLabel()
            Me.tblGroups = New SdsManager.ThemedTableLayoutPanel()
            Me.lblAdministrators = New SdsManager.ThemedLabel()
            Me.lblOperators = New SdsManager.ThemedLabel()
            Me.lvAdministrators = New SdsManager.ThemedListView()
            Me.colAdministratorName = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
            Me.colAdministratorKind = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
            Me.lvOperators = New SdsManager.ThemedListView()
            Me.colOperatorName = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
            Me.colOperatorKind = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
            Me.flpAdministrators = New SdsManager.ThemedFlowLayoutPanel()
            Me.btnAddAdministrator = New SdsManager.ThemedButton()
            Me.btnRemoveAdministrator = New SdsManager.ThemedButton()
            Me.flpOperators = New SdsManager.ThemedFlowLayoutPanel()
            Me.btnAddOperator = New SdsManager.ThemedButton()
            Me.btnRemoveOperator = New SdsManager.ThemedButton()
            Me.lblServerOptionsState = New SdsManager.ThemedLabel()
            Me.pnlContent.SuspendLayout()
            Me.tsActions.SuspendLayout()
            Me.tabSettings.SuspendLayout()
            Me.tpClientResponse.SuspendLayout()
            Me.tpNaming.SuspendLayout()
            Me.tpLogging.SuspendLayout()
            Me.tpMulticast.SuspendLayout()
            Me.tpWebConsole.SuspendLayout()
            Me.tblWebConsole.SuspendLayout()
            Me.tpUnattend.SuspendLayout()
            Me.tpServerOptions.SuspendLayout()
            Me.pnlServerOptions.SuspendLayout()
            Me.tblServerOptions.SuspendLayout()
            Me.flpStaging.SuspendLayout()
            Me.flpBoot.SuspendLayout()
            Me.flpRoot.SuspendLayout()
            Me.tblGroups.SuspendLayout()
            Me.flpAdministrators.SuspendLayout()
            Me.flpOperators.SuspendLayout()
            Me.SuspendLayout()
            '
            'tsActions
            '
            Me.tsActions.Dock = System.Windows.Forms.DockStyle.Right
            Me.tsActions.BackColor = System.Drawing.Color.White
            Me.tsActions.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
            Me.tsActions.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.lblSettingsActions, Me.btnSave, Me.btnReload})
            Me.tsActions.Name = "tsActions"
            Me.tsActions.Padding = New System.Windows.Forms.Padding(12, 10, 8, 8)
            Me.tsActions.RenderMode = System.Windows.Forms.ToolStripRenderMode.System
            Me.tsActions.Size = New System.Drawing.Size(180, 663)
            Me.tsActions.TabIndex = 1
            '
            'lblSettingsActions
            '
            Me.lblSettingsActions.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblSettingsActions.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblSettingsActions.Name = "lblSettingsActions"
            Me.lblSettingsActions.Size = New System.Drawing.Size(156, 26)
            Me.lblSettingsActions.Text = "Settings"
            '
            'btnSave
            '
            Me.btnSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnSave.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnSave.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(95, Byte), Integer), CType(CType(184, Byte), Integer))
            Me.btnSave.Name = "btnSave"
            Me.btnSave.Size = New System.Drawing.Size(85, 19)
            Me.btnSave.Text = "Save settings"
            '
            'btnReload
            '
            Me.btnReload.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
            Me.btnReload.Name = "btnReload"
            Me.btnReload.Size = New System.Drawing.Size(97, 19)
            Me.btnReload.Text = "Discard changes"
            '
            'tabSettings
            '
            Me.tabSettings.Controls.Add(Me.tpClientResponse)
            Me.tabSettings.Controls.Add(Me.tpNaming)
            Me.tabSettings.Controls.Add(Me.tpLogging)
            Me.tabSettings.Controls.Add(Me.tpMulticast)
            Me.tabSettings.Controls.Add(Me.tpWebConsole)
            Me.tabSettings.Controls.Add(Me.tpUnattend)
            Me.tabSettings.Controls.Add(Me.tpServerOptions)
            Me.tabSettings.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabSettings.Location = New System.Drawing.Point(24, 38)
            Me.tabSettings.Multiline = True
            Me.tabSettings.Name = "tabSettings"
            Me.tabSettings.Padding = New System.Drawing.Point(12, 4)
            Me.tabSettings.SelectedIndex = 0
            Me.tabSettings.Size = New System.Drawing.Size(1304, 590)
            Me.tabSettings.TabIndex = 2
            '
            'tpClientResponse
            '
            Me.tpClientResponse.AutoScroll = True
            Me.tpClientResponse.BackColor = System.Drawing.Color.White
            Me.tpClientResponse.Controls.Add(Me.fieldsClientResponse)
            Me.tpClientResponse.Location = New System.Drawing.Point(4, 26)
            Me.tpClientResponse.Name = "tpClientResponse"
            Me.tpClientResponse.Padding = New System.Windows.Forms.Padding(16, 12, 16, 12)
            Me.tpClientResponse.Size = New System.Drawing.Size(1296, 560)
            Me.tpClientResponse.TabIndex = 0
            Me.tpClientResponse.Text = "Client response"
            '
            'fieldsClientResponse
            '
            Me.fieldsClientResponse.Location = New System.Drawing.Point(16, 12)
            Me.fieldsClientResponse.Name = "fieldsClientResponse"
            Me.fieldsClientResponse.Size = New System.Drawing.Size(776, 148)
            Me.fieldsClientResponse.TabIndex = 0
            '
            'tpNaming
            '
            Me.tpNaming.AutoScroll = True
            Me.tpNaming.BackColor = System.Drawing.Color.White
            Me.tpNaming.Controls.Add(Me.fieldsNaming)
            Me.tpNaming.Location = New System.Drawing.Point(4, 26)
            Me.tpNaming.Name = "tpNaming"
            Me.tpNaming.Padding = New System.Windows.Forms.Padding(16, 12, 16, 12)
            Me.tpNaming.Size = New System.Drawing.Size(1296, 560)
            Me.tpNaming.TabIndex = 1
            Me.tpNaming.Text = "Naming and domain"
            '
            'fieldsNaming
            '
            Me.fieldsNaming.Location = New System.Drawing.Point(16, 12)
            Me.fieldsNaming.Name = "fieldsNaming"
            Me.fieldsNaming.Size = New System.Drawing.Size(776, 188)
            Me.fieldsNaming.TabIndex = 0
            '
            'tpLogging
            '
            Me.tpLogging.AutoScroll = True
            Me.tpLogging.BackColor = System.Drawing.Color.White
            Me.tpLogging.Controls.Add(Me.fieldsLogging)
            Me.tpLogging.Location = New System.Drawing.Point(4, 26)
            Me.tpLogging.Name = "tpLogging"
            Me.tpLogging.Padding = New System.Windows.Forms.Padding(16, 12, 16, 12)
            Me.tpLogging.Size = New System.Drawing.Size(1296, 560)
            Me.tpLogging.TabIndex = 2
            Me.tpLogging.Text = "Client logging"
            '
            'fieldsLogging
            '
            Me.fieldsLogging.Location = New System.Drawing.Point(16, 12)
            Me.fieldsLogging.Name = "fieldsLogging"
            Me.fieldsLogging.Size = New System.Drawing.Size(776, 88)
            Me.fieldsLogging.TabIndex = 0
            '
            'tpMulticast
            '
            Me.tpMulticast.AutoScroll = True
            Me.tpMulticast.BackColor = System.Drawing.Color.White
            Me.tpMulticast.Controls.Add(Me.fieldsMulticast)
            Me.tpMulticast.Location = New System.Drawing.Point(4, 26)
            Me.tpMulticast.Name = "tpMulticast"
            Me.tpMulticast.Padding = New System.Windows.Forms.Padding(16, 12, 16, 12)
            Me.tpMulticast.Size = New System.Drawing.Size(1296, 560)
            Me.tpMulticast.TabIndex = 3
            Me.tpMulticast.Text = "Multicast"
            '
            'fieldsMulticast
            '
            Me.fieldsMulticast.Location = New System.Drawing.Point(16, 12)
            Me.fieldsMulticast.Name = "fieldsMulticast"
            Me.fieldsMulticast.Size = New System.Drawing.Size(776, 168)
            Me.fieldsMulticast.TabIndex = 0
            '
            'tpWebConsole
            '
            Me.tpWebConsole.AutoScroll = True
            Me.tpWebConsole.BackColor = System.Drawing.Color.White
            Me.tpWebConsole.Controls.Add(Me.tblWebConsole)
            Me.tpWebConsole.Location = New System.Drawing.Point(4, 26)
            Me.tpWebConsole.Name = "tpWebConsole"
            Me.tpWebConsole.Padding = New System.Windows.Forms.Padding(16, 12, 16, 12)
            Me.tpWebConsole.Size = New System.Drawing.Size(1296, 560)
            Me.tpWebConsole.TabIndex = 6
            Me.tpWebConsole.Text = "Web console"
            '
            'tblWebConsole
            '
            Me.tblWebConsole.AutoSize = True
            Me.tblWebConsole.ColumnCount = 1
            Me.tblWebConsole.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tblWebConsole.Controls.Add(Me.lblWebConsoleHeading, 0, 0)
            Me.tblWebConsole.Controls.Add(Me.lblWebConsoleInfo, 0, 1)
            Me.tblWebConsole.Controls.Add(Me.lblWebConsoleState, 0, 2)
            Me.tblWebConsole.Controls.Add(Me.lnkWebConsole, 0, 3)
            Me.tblWebConsole.Controls.Add(Me.fieldsWebConsole, 0, 4)
            Me.tblWebConsole.Controls.Add(Me.lblWebConsoleNote, 0, 5)
            Me.tblWebConsole.Dock = System.Windows.Forms.DockStyle.Top
            Me.tblWebConsole.Location = New System.Drawing.Point(16, 12)
            Me.tblWebConsole.Name = "tblWebConsole"
            Me.tblWebConsole.RowCount = 6
            Me.tblWebConsole.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblWebConsole.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblWebConsole.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblWebConsole.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblWebConsole.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblWebConsole.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblWebConsole.Size = New System.Drawing.Size(1264, 200)
            Me.tblWebConsole.TabIndex = 0
            '
            'lblWebConsoleHeading
            '
            Me.lblWebConsoleHeading.AutoSize = True
            Me.lblWebConsoleHeading.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblWebConsoleHeading.Margin = New System.Windows.Forms.Padding(3, 0, 3, 4)
            Me.lblWebConsoleHeading.MaximumSize = New System.Drawing.Size(900, 0)
            Me.lblWebConsoleHeading.Name = "lblWebConsoleHeading"
            Me.lblWebConsoleHeading.Size = New System.Drawing.Size(265, 15)
            Me.lblWebConsoleHeading.TabIndex = 0
            Me.lblWebConsoleHeading.Text = "Manage SDS from a web browser"
            '
            'lblWebConsoleInfo
            '
            Me.lblWebConsoleInfo.AutoSize = True
            Me.lblWebConsoleInfo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblWebConsoleInfo.Margin = New System.Windows.Forms.Padding(3, 0, 3, 12)
            Me.lblWebConsoleInfo.MaximumSize = New System.Drawing.Size(900, 0)
            Me.lblWebConsoleInfo.Name = "lblWebConsoleInfo"
            Me.lblWebConsoleInfo.Size = New System.Drawing.Size(265, 15)
            Me.lblWebConsoleInfo.TabIndex = 1
            Me.lblWebConsoleInfo.Text = "The web console is a web page with the tools of SDS Manager: images, drivers, computers, multicast transmissions and the settings of the server. It opens in any browser on the network, with nothing to install, and people sign in with the same accounts."
            '
            'lblWebConsoleState
            '
            Me.lblWebConsoleState.AutoSize = True
            Me.lblWebConsoleState.Margin = New System.Windows.Forms.Padding(3, 0, 3, 2)
            Me.lblWebConsoleState.MaximumSize = New System.Drawing.Size(900, 0)
            Me.lblWebConsoleState.Name = "lblWebConsoleState"
            Me.lblWebConsoleState.Size = New System.Drawing.Size(265, 15)
            Me.lblWebConsoleState.TabIndex = 2
            Me.lblWebConsoleState.Text = ""
            '
            'lnkWebConsole
            '
            Me.lnkWebConsole.AutoSize = True
            Me.lnkWebConsole.Margin = New System.Windows.Forms.Padding(3, 0, 3, 12)
            Me.lnkWebConsole.MaximumSize = New System.Drawing.Size(900, 0)
            Me.lnkWebConsole.Name = "lnkWebConsole"
            Me.lnkWebConsole.Size = New System.Drawing.Size(265, 15)
            Me.lnkWebConsole.TabIndex = 3
            Me.lnkWebConsole.Text = "http://localhost:8351"
            '
            'lblWebConsoleNote
            '
            Me.lblWebConsoleNote.AutoSize = True
            Me.lblWebConsoleNote.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblWebConsoleNote.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblWebConsoleNote.MaximumSize = New System.Drawing.Size(900, 0)
            Me.lblWebConsoleNote.Name = "lblWebConsoleNote"
            Me.lblWebConsoleNote.Size = New System.Drawing.Size(265, 15)
            Me.lblWebConsoleNote.TabIndex = 5
            Me.lblWebConsoleNote.Text = "While it is turned off, its address only shows a notice, pages that are already open stop working, and SDS Manager does not start it on the server. SDS Manager itself keeps working, and you can turn the web console on again here."
            '
            'fieldsWebConsole
            '
            Me.fieldsWebConsole.Margin = New System.Windows.Forms.Padding(0)
            Me.fieldsWebConsole.Name = "fieldsWebConsole"
            Me.fieldsWebConsole.Size = New System.Drawing.Size(776, 28)
            Me.fieldsWebConsole.TabIndex = 4
            '
            'tpUnattend
            '
            Me.tpUnattend.AutoScroll = True
            Me.tpUnattend.BackColor = System.Drawing.Color.White
            Me.tpUnattend.Controls.Add(Me.btnEditUnattend)
            Me.tpUnattend.Controls.Add(Me.btnRemoveUnattend)
            Me.tpUnattend.Controls.Add(Me.cboArchitecture)
            Me.tpUnattend.Controls.Add(Me.lblArchitecture)
            Me.tpUnattend.Controls.Add(Me.lblUnattendHint)
            Me.tpUnattend.Controls.Add(Me.lblUnattendState)
            Me.tpUnattend.Location = New System.Drawing.Point(4, 26)
            Me.tpUnattend.Name = "tpUnattend"
            Me.tpUnattend.Padding = New System.Windows.Forms.Padding(16, 12, 16, 12)
            Me.tpUnattend.Size = New System.Drawing.Size(1296, 560)
            Me.tpUnattend.TabIndex = 4
            Me.tpUnattend.Text = "Client unattend"
            '
            'btnEditUnattend
            '
            Me.btnEditUnattend.AutoSize = True
            Me.btnEditUnattend.Location = New System.Drawing.Point(236, 39)
            Me.btnEditUnattend.Name = "btnEditUnattend"
            Me.btnEditUnattend.Size = New System.Drawing.Size(80, 25)
            Me.btnEditUnattend.TabIndex = 3
            Me.btnEditUnattend.Text = "Select File..."
            Me.btnEditUnattend.UseVisualStyleBackColor = True
            '
            'cboArchitecture
            '
            Me.cboArchitecture.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboArchitecture.Location = New System.Drawing.Point(104, 40)
            Me.cboArchitecture.Name = "cboArchitecture"
            Me.cboArchitecture.Size = New System.Drawing.Size(120, 23)
            Me.cboArchitecture.TabIndex = 2
            '
            'lblArchitecture
            '
            Me.lblArchitecture.AutoSize = True
            Me.lblArchitecture.Location = New System.Drawing.Point(16, 44)
            Me.lblArchitecture.Name = "lblArchitecture"
            Me.lblArchitecture.Size = New System.Drawing.Size(72, 15)
            Me.lblArchitecture.TabIndex = 1
            Me.lblArchitecture.Text = "Architecture"
            '
            'btnRemoveUnattend
            '
            Me.btnRemoveUnattend.AutoSize = True
            Me.btnRemoveUnattend.Enabled = False
            Me.btnRemoveUnattend.Location = New System.Drawing.Point(326, 39)
            Me.btnRemoveUnattend.Name = "btnRemoveUnattend"
            Me.btnRemoveUnattend.Size = New System.Drawing.Size(80, 25)
            Me.btnRemoveUnattend.TabIndex = 4
            Me.btnRemoveUnattend.Text = "Remove"
            Me.btnRemoveUnattend.UseVisualStyleBackColor = True
            '
            'lblUnattendState
            '
            Me.lblUnattendState.AutoSize = True
            Me.lblUnattendState.Location = New System.Drawing.Point(16, 76)
            Me.lblUnattendState.Name = "lblUnattendState"
            Me.lblUnattendState.Size = New System.Drawing.Size(0, 15)
            Me.lblUnattendState.TabIndex = 5
            '
            'lblUnattendHint
            '
            Me.lblUnattendHint.AutoSize = True
            Me.lblUnattendHint.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblUnattendHint.Location = New System.Drawing.Point(16, 12)
            Me.lblUnattendHint.Name = "lblUnattendHint"
            Me.lblUnattendHint.Size = New System.Drawing.Size(503, 15)
            Me.lblUnattendHint.TabIndex = 0
            Me.lblUnattendHint.Text = "Default WDS client unattend sent to clients of an architecture that have no devic" & _
        "e specific one."
            '
            'tpServerOptions
            '
            Me.tpServerOptions.BackColor = System.Drawing.Color.White
            Me.tpServerOptions.Controls.Add(Me.pnlServerOptions)
            Me.tpServerOptions.Controls.Add(Me.lblServerOptionsState)
            Me.tpServerOptions.Location = New System.Drawing.Point(4, 26)
            Me.tpServerOptions.Name = "tpServerOptions"
            Me.tpServerOptions.Padding = New System.Windows.Forms.Padding(16, 12, 16, 12)
            Me.tpServerOptions.Size = New System.Drawing.Size(1296, 560)
            Me.tpServerOptions.TabIndex = 5
            Me.tpServerOptions.Text = "Server options"
            '
            'pnlServerOptions
            '
            Me.pnlServerOptions.AutoScroll = True
            Me.pnlServerOptions.Controls.Add(Me.tblServerOptions)
            Me.pnlServerOptions.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlServerOptions.Enabled = False
            Me.pnlServerOptions.Location = New System.Drawing.Point(16, 35)
            Me.pnlServerOptions.Name = "pnlServerOptions"
            Me.pnlServerOptions.Size = New System.Drawing.Size(1264, 513)
            Me.pnlServerOptions.TabIndex = 1
            '
            'tblServerOptions
            '
            Me.tblServerOptions.AutoSize = True
            Me.tblServerOptions.ColumnCount = 1
            Me.tblServerOptions.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tblServerOptions.Controls.Add(Me.lblStagingHeading, 0, 0)
            Me.tblServerOptions.Controls.Add(Me.lblStagingInfo, 0, 1)
            Me.tblServerOptions.Controls.Add(Me.flpStaging, 0, 2)
            Me.tblServerOptions.Controls.Add(Me.lblBootHeading, 0, 3)
            Me.tblServerOptions.Controls.Add(Me.lblBootInfo, 0, 4)
            Me.tblServerOptions.Controls.Add(Me.lblBootImage, 0, 5)
            Me.tblServerOptions.Controls.Add(Me.flpBoot, 0, 6)
            Me.tblServerOptions.Controls.Add(Me.lblRootHeading, 0, 7)
            Me.tblServerOptions.Controls.Add(Me.lblRootInfo, 0, 8)
            Me.tblServerOptions.Controls.Add(Me.lblRoot, 0, 9)
            Me.tblServerOptions.Controls.Add(Me.flpRoot, 0, 10)
            Me.tblServerOptions.Controls.Add(Me.lblGroupsHeading, 0, 11)
            Me.tblServerOptions.Controls.Add(Me.lblGroupsInfo, 0, 12)
            Me.tblServerOptions.Controls.Add(Me.tblGroups, 0, 13)
            Me.tblServerOptions.Dock = System.Windows.Forms.DockStyle.Top
            Me.tblServerOptions.Location = New System.Drawing.Point(0, 0)
            Me.tblServerOptions.Margin = New System.Windows.Forms.Padding(0)
            Me.tblServerOptions.Name = "tblServerOptions"
            Me.tblServerOptions.RowCount = 14
            Me.tblServerOptions.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblServerOptions.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblServerOptions.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblServerOptions.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblServerOptions.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblServerOptions.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblServerOptions.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblServerOptions.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblServerOptions.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblServerOptions.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblServerOptions.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblServerOptions.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblServerOptions.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblServerOptions.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblServerOptions.Size = New System.Drawing.Size(1264, 501)
            Me.tblServerOptions.TabIndex = 0
            '
            'lblStagingHeading
            '
            Me.lblStagingHeading.AutoSize = True
            Me.lblStagingHeading.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblStagingHeading.Location = New System.Drawing.Point(3, 0)
            Me.lblStagingHeading.Margin = New System.Windows.Forms.Padding(3, 0, 3, 4)
            Me.lblStagingHeading.MaximumSize = New System.Drawing.Size(900, 0)
            Me.lblStagingHeading.Name = "lblStagingHeading"
            Me.lblStagingHeading.Size = New System.Drawing.Size(110, 19)
            Me.lblStagingHeading.TabIndex = 0
            Me.lblStagingHeading.Text = "Staging cleanup"
            '
            'lblStagingInfo
            '
            Me.lblStagingInfo.AutoSize = True
            Me.lblStagingInfo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblStagingInfo.Location = New System.Drawing.Point(3, 23)
            Me.lblStagingInfo.Margin = New System.Windows.Forms.Padding(3, 0, 3, 4)
            Me.lblStagingInfo.MaximumSize = New System.Drawing.Size(900, 0)
            Me.lblStagingInfo.Name = "lblStagingInfo"
            Me.lblStagingInfo.Size = New System.Drawing.Size(265, 15)
            Me.lblStagingInfo.TabIndex = 1
            Me.lblStagingInfo.Text = "Staging is where the server keeps temporary files."
            '
            'flpStaging
            '
            Me.flpStaging.AutoSize = True
            Me.flpStaging.Controls.Add(Me.btnCleanStaging)
            Me.flpStaging.Controls.Add(Me.lblStagingSize)
            Me.flpStaging.Location = New System.Drawing.Point(3, 46)
            Me.flpStaging.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
            Me.flpStaging.Name = "flpStaging"
            Me.flpStaging.Size = New System.Drawing.Size(155, 28)
            Me.flpStaging.TabIndex = 2
            Me.flpStaging.WrapContents = False
            '
            'btnCleanStaging
            '
            Me.btnCleanStaging.AutoSize = True
            Me.btnCleanStaging.Location = New System.Drawing.Point(0, 0)
            Me.btnCleanStaging.Margin = New System.Windows.Forms.Padding(0, 0, 8, 0)
            Me.btnCleanStaging.MinimumSize = New System.Drawing.Size(88, 28)
            Me.btnCleanStaging.Name = "btnCleanStaging"
            Me.btnCleanStaging.Size = New System.Drawing.Size(140, 28)
            Me.btnCleanStaging.TabIndex = 0
            Me.btnCleanStaging.Text = "Clean up staging"
            Me.btnCleanStaging.UseVisualStyleBackColor = True
            '
            'lblStagingSize
            '
            Me.lblStagingSize.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblStagingSize.AutoSize = True
            Me.lblStagingSize.Location = New System.Drawing.Point(152, 6)
            Me.lblStagingSize.Margin = New System.Windows.Forms.Padding(4, 0, 3, 0)
            Me.lblStagingSize.Name = "lblStagingSize"
            Me.lblStagingSize.Size = New System.Drawing.Size(0, 15)
            Me.lblStagingSize.TabIndex = 1
            '
            'lblBootHeading
            '
            Me.lblBootHeading.AutoSize = True
            Me.lblBootHeading.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblBootHeading.Location = New System.Drawing.Point(3, 98)
            Me.lblBootHeading.Margin = New System.Windows.Forms.Padding(3, 20, 3, 4)
            Me.lblBootHeading.MaximumSize = New System.Drawing.Size(900, 0)
            Me.lblBootHeading.Name = "lblBootHeading"
            Me.lblBootHeading.Size = New System.Drawing.Size(80, 19)
            Me.lblBootHeading.TabIndex = 3
            Me.lblBootHeading.Text = "Boot image"
            '
            'lblBootInfo
            '
            Me.lblBootInfo.AutoSize = True
            Me.lblBootInfo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblBootInfo.Location = New System.Drawing.Point(3, 121)
            Me.lblBootInfo.Margin = New System.Windows.Forms.Padding(3, 0, 3, 4)
            Me.lblBootInfo.MaximumSize = New System.Drawing.Size(900, 0)
            Me.lblBootInfo.Name = "lblBootInfo"
            Me.lblBootInfo.Size = New System.Drawing.Size(376, 15)
            Me.lblBootInfo.TabIndex = 4
            Me.lblBootInfo.Text = "The boot image is what clients load when they start from the network."
            '
            'lblBootImage
            '
            Me.lblBootImage.AutoSize = True
            Me.lblBootImage.Location = New System.Drawing.Point(3, 140)
            Me.lblBootImage.Margin = New System.Windows.Forms.Padding(3, 0, 3, 4)
            Me.lblBootImage.MaximumSize = New System.Drawing.Size(900, 0)
            Me.lblBootImage.Name = "lblBootImage"
            Me.lblBootImage.Size = New System.Drawing.Size(0, 15)
            Me.lblBootImage.TabIndex = 5
            '
            'flpBoot
            '
            Me.flpBoot.AutoSize = True
            Me.flpBoot.Controls.Add(Me.btnReplaceBootImage)
            Me.flpBoot.Controls.Add(Me.btnCreateBootImage)
            Me.flpBoot.Location = New System.Drawing.Point(3, 163)
            Me.flpBoot.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
            Me.flpBoot.Name = "flpBoot"
            Me.flpBoot.Size = New System.Drawing.Size(148, 28)
            Me.flpBoot.TabIndex = 6
            Me.flpBoot.WrapContents = False
            '
            'btnReplaceBootImage
            '
            Me.btnReplaceBootImage.AutoSize = True
            Me.btnReplaceBootImage.Location = New System.Drawing.Point(0, 0)
            Me.btnReplaceBootImage.Margin = New System.Windows.Forms.Padding(0, 0, 8, 0)
            Me.btnReplaceBootImage.MinimumSize = New System.Drawing.Size(88, 28)
            Me.btnReplaceBootImage.Name = "btnReplaceBootImage"
            Me.btnReplaceBootImage.Size = New System.Drawing.Size(140, 28)
            Me.btnReplaceBootImage.TabIndex = 0
            Me.btnReplaceBootImage.Text = "Replace boot image..."
            Me.btnReplaceBootImage.UseVisualStyleBackColor = True
            '
            'btnCreateBootImage
            '
            Me.btnCreateBootImage.AutoSize = True
            Me.btnCreateBootImage.Location = New System.Drawing.Point(148, 0)
            Me.btnCreateBootImage.Margin = New System.Windows.Forms.Padding(0, 0, 8, 0)
            Me.btnCreateBootImage.MinimumSize = New System.Drawing.Size(88, 28)
            Me.btnCreateBootImage.Name = "btnCreateBootImage"
            Me.btnCreateBootImage.Size = New System.Drawing.Size(160, 28)
            Me.btnCreateBootImage.TabIndex = 1
            Me.btnCreateBootImage.Text = "Create DTPE boot image..."
            Me.btnCreateBootImage.UseVisualStyleBackColor = True
            '
            'lblRootHeading
            '
            Me.lblRootHeading.AutoSize = True
            Me.lblRootHeading.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblRootHeading.Location = New System.Drawing.Point(3, 98)
            Me.lblRootHeading.Margin = New System.Windows.Forms.Padding(3, 20, 3, 4)
            Me.lblRootHeading.MaximumSize = New System.Drawing.Size(900, 0)
            Me.lblRootHeading.Name = "lblRootHeading"
            Me.lblRootHeading.Size = New System.Drawing.Size(80, 19)
            Me.lblRootHeading.TabIndex = 7
            Me.lblRootHeading.Text = "Deployment folder"
            '
            'lblRootInfo
            '
            Me.lblRootInfo.AutoSize = True
            Me.lblRootInfo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblRootInfo.Location = New System.Drawing.Point(3, 121)
            Me.lblRootInfo.Margin = New System.Windows.Forms.Padding(3, 0, 3, 4)
            Me.lblRootInfo.MaximumSize = New System.Drawing.Size(900, 0)
            Me.lblRootInfo.Name = "lblRootInfo"
            Me.lblRootInfo.Size = New System.Drawing.Size(376, 15)
            Me.lblRootInfo.TabIndex = 8
            Me.lblRootInfo.Text = "The deployment folder holds the boot files, install images and drivers."
            '
            'lblRoot
            '
            Me.lblRoot.AutoSize = True
            Me.lblRoot.Location = New System.Drawing.Point(3, 140)
            Me.lblRoot.Margin = New System.Windows.Forms.Padding(3, 0, 3, 4)
            Me.lblRoot.MaximumSize = New System.Drawing.Size(900, 0)
            Me.lblRoot.Name = "lblRoot"
            Me.lblRoot.Size = New System.Drawing.Size(0, 15)
            Me.lblRoot.TabIndex = 9
            '
            'flpRoot
            '
            Me.flpRoot.AutoSize = True
            Me.flpRoot.Controls.Add(Me.btnMoveRoot)
            Me.flpRoot.Location = New System.Drawing.Point(3, 163)
            Me.flpRoot.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
            Me.flpRoot.Name = "flpRoot"
            Me.flpRoot.Size = New System.Drawing.Size(148, 28)
            Me.flpRoot.TabIndex = 10
            Me.flpRoot.WrapContents = False
            '
            'btnMoveRoot
            '
            Me.btnMoveRoot.AutoSize = True
            Me.btnMoveRoot.Location = New System.Drawing.Point(0, 0)
            Me.btnMoveRoot.Margin = New System.Windows.Forms.Padding(0, 0, 8, 0)
            Me.btnMoveRoot.MinimumSize = New System.Drawing.Size(88, 28)
            Me.btnMoveRoot.Name = "btnMoveRoot"
            Me.btnMoveRoot.Size = New System.Drawing.Size(140, 28)
            Me.btnMoveRoot.TabIndex = 0
            Me.btnMoveRoot.Text = "Move deployment folder..."
            Me.btnMoveRoot.UseVisualStyleBackColor = True
            '
            'lblGroupsHeading
            '
            Me.lblGroupsHeading.AutoSize = True
            Me.lblGroupsHeading.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblGroupsHeading.Location = New System.Drawing.Point(3, 215)
            Me.lblGroupsHeading.Margin = New System.Windows.Forms.Padding(3, 20, 3, 4)
            Me.lblGroupsHeading.MaximumSize = New System.Drawing.Size(900, 0)
            Me.lblGroupsHeading.Name = "lblGroupsHeading"
            Me.lblGroupsHeading.Size = New System.Drawing.Size(136, 19)
            Me.lblGroupsHeading.TabIndex = 11
            Me.lblGroupsHeading.Text = "Group Memberships"
            '
            'lblGroupsInfo
            '
            Me.lblGroupsInfo.AutoSize = True
            Me.lblGroupsInfo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblGroupsInfo.Location = New System.Drawing.Point(3, 238)
            Me.lblGroupsInfo.Margin = New System.Windows.Forms.Padding(3, 0, 3, 4)
            Me.lblGroupsInfo.MaximumSize = New System.Drawing.Size(900, 0)
            Me.lblGroupsInfo.Name = "lblGroupsInfo"
            Me.lblGroupsInfo.Size = New System.Drawing.Size(211, 15)
            Me.lblGroupsInfo.TabIndex = 12
            Me.lblGroupsInfo.Text = "These groups decide who can use SDS."
            '
            'tblGroups
            '
            Me.tblGroups.ColumnCount = 2
            Me.tblGroups.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
            Me.tblGroups.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
            Me.tblGroups.Controls.Add(Me.lblAdministrators, 0, 0)
            Me.tblGroups.Controls.Add(Me.lblOperators, 1, 0)
            Me.tblGroups.Controls.Add(Me.lvAdministrators, 0, 1)
            Me.tblGroups.Controls.Add(Me.lvOperators, 1, 1)
            Me.tblGroups.Controls.Add(Me.flpAdministrators, 0, 2)
            Me.tblGroups.Controls.Add(Me.flpOperators, 1, 2)
            Me.tblGroups.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tblGroups.Location = New System.Drawing.Point(0, 261)
            Me.tblGroups.Margin = New System.Windows.Forms.Padding(0, 4, 0, 0)
            Me.tblGroups.Name = "tblGroups"
            Me.tblGroups.RowCount = 3
            Me.tblGroups.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblGroups.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 180.0!))
            Me.tblGroups.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblGroups.Size = New System.Drawing.Size(1264, 240)
            Me.tblGroups.TabIndex = 13
            '
            'lblAdministrators
            '
            Me.lblAdministrators.AutoSize = True
            Me.lblAdministrators.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblAdministrators.Location = New System.Drawing.Point(3, 4)
            Me.lblAdministrators.Margin = New System.Windows.Forms.Padding(3, 4, 3, 2)
            Me.lblAdministrators.Name = "lblAdministrators"
            Me.lblAdministrators.Size = New System.Drawing.Size(115, 15)
            Me.lblAdministrators.TabIndex = 0
            Me.lblAdministrators.Text = "SDS Administrators"
            '
            'lblOperators
            '
            Me.lblOperators.AutoSize = True
            Me.lblOperators.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblOperators.Location = New System.Drawing.Point(635, 4)
            Me.lblOperators.Margin = New System.Windows.Forms.Padding(3, 4, 3, 2)
            Me.lblOperators.Name = "lblOperators"
            Me.lblOperators.Size = New System.Drawing.Size(89, 15)
            Me.lblOperators.TabIndex = 1
            Me.lblOperators.Text = "SDS Operators"
            '
            'lvAdministrators
            '
            Me.lvAdministrators.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.colAdministratorName, Me.colAdministratorKind})
            Me.lvAdministrators.Dock = System.Windows.Forms.DockStyle.Fill
            Me.lvAdministrators.FullRowSelect = True
            Me.lvAdministrators.HideSelection = False
            Me.lvAdministrators.Location = New System.Drawing.Point(3, 23)
            Me.lvAdministrators.Margin = New System.Windows.Forms.Padding(3, 2, 12, 4)
            Me.lvAdministrators.Name = "lvAdministrators"
            Me.lvAdministrators.Size = New System.Drawing.Size(617, 174)
            Me.lvAdministrators.TabIndex = 2
            Me.lvAdministrators.UseCompatibleStateImageBehavior = False
            Me.lvAdministrators.View = System.Windows.Forms.View.Details
            '
            'colAdministratorName
            '
            Me.colAdministratorName.Text = "Name"
            Me.colAdministratorName.Width = 280
            '
            'colAdministratorKind
            '
            Me.colAdministratorKind.Text = "Type"
            Me.colAdministratorKind.Width = 120
            '
            'lvOperators
            '
            Me.lvOperators.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.colOperatorName, Me.colOperatorKind})
            Me.lvOperators.Dock = System.Windows.Forms.DockStyle.Fill
            Me.lvOperators.FullRowSelect = True
            Me.lvOperators.HideSelection = False
            Me.lvOperators.Location = New System.Drawing.Point(635, 23)
            Me.lvOperators.Margin = New System.Windows.Forms.Padding(3, 2, 12, 4)
            Me.lvOperators.Name = "lvOperators"
            Me.lvOperators.Size = New System.Drawing.Size(617, 174)
            Me.lvOperators.TabIndex = 3
            Me.lvOperators.UseCompatibleStateImageBehavior = False
            Me.lvOperators.View = System.Windows.Forms.View.Details
            '
            'colOperatorName
            '
            Me.colOperatorName.Text = "Name"
            Me.colOperatorName.Width = 280
            '
            'colOperatorKind
            '
            Me.colOperatorKind.Text = "Type"
            Me.colOperatorKind.Width = 120
            '
            'flpAdministrators
            '
            Me.flpAdministrators.AutoSize = True
            Me.flpAdministrators.Controls.Add(Me.btnAddAdministrator)
            Me.flpAdministrators.Controls.Add(Me.btnRemoveAdministrator)
            Me.flpAdministrators.Location = New System.Drawing.Point(3, 205)
            Me.flpAdministrators.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
            Me.flpAdministrators.Name = "flpAdministrators"
            Me.flpAdministrators.Size = New System.Drawing.Size(296, 28)
            Me.flpAdministrators.TabIndex = 4
            Me.flpAdministrators.WrapContents = False
            '
            'btnAddAdministrator
            '
            Me.btnAddAdministrator.AutoSize = True
            Me.btnAddAdministrator.Location = New System.Drawing.Point(0, 0)
            Me.btnAddAdministrator.Margin = New System.Windows.Forms.Padding(0, 0, 8, 0)
            Me.btnAddAdministrator.MinimumSize = New System.Drawing.Size(88, 28)
            Me.btnAddAdministrator.Name = "btnAddAdministrator"
            Me.btnAddAdministrator.Size = New System.Drawing.Size(140, 28)
            Me.btnAddAdministrator.TabIndex = 0
            Me.btnAddAdministrator.Text = "Add..."
            Me.btnAddAdministrator.UseVisualStyleBackColor = True
            '
            'btnRemoveAdministrator
            '
            Me.btnRemoveAdministrator.AutoSize = True
            Me.btnRemoveAdministrator.Location = New System.Drawing.Point(148, 0)
            Me.btnRemoveAdministrator.Margin = New System.Windows.Forms.Padding(0, 0, 8, 0)
            Me.btnRemoveAdministrator.MinimumSize = New System.Drawing.Size(88, 28)
            Me.btnRemoveAdministrator.Name = "btnRemoveAdministrator"
            Me.btnRemoveAdministrator.Size = New System.Drawing.Size(140, 28)
            Me.btnRemoveAdministrator.TabIndex = 1
            Me.btnRemoveAdministrator.Text = "Remove"
            Me.btnRemoveAdministrator.UseVisualStyleBackColor = True
            '
            'flpOperators
            '
            Me.flpOperators.AutoSize = True
            Me.flpOperators.Controls.Add(Me.btnAddOperator)
            Me.flpOperators.Controls.Add(Me.btnRemoveOperator)
            Me.flpOperators.Location = New System.Drawing.Point(635, 205)
            Me.flpOperators.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
            Me.flpOperators.Name = "flpOperators"
            Me.flpOperators.Size = New System.Drawing.Size(296, 28)
            Me.flpOperators.TabIndex = 5
            Me.flpOperators.WrapContents = False
            '
            'btnAddOperator
            '
            Me.btnAddOperator.AutoSize = True
            Me.btnAddOperator.Location = New System.Drawing.Point(0, 0)
            Me.btnAddOperator.Margin = New System.Windows.Forms.Padding(0, 0, 8, 0)
            Me.btnAddOperator.MinimumSize = New System.Drawing.Size(88, 28)
            Me.btnAddOperator.Name = "btnAddOperator"
            Me.btnAddOperator.Size = New System.Drawing.Size(140, 28)
            Me.btnAddOperator.TabIndex = 0
            Me.btnAddOperator.Text = "Add..."
            Me.btnAddOperator.UseVisualStyleBackColor = True
            '
            'btnRemoveOperator
            '
            Me.btnRemoveOperator.AutoSize = True
            Me.btnRemoveOperator.Location = New System.Drawing.Point(148, 0)
            Me.btnRemoveOperator.Margin = New System.Windows.Forms.Padding(0, 0, 8, 0)
            Me.btnRemoveOperator.MinimumSize = New System.Drawing.Size(88, 28)
            Me.btnRemoveOperator.Name = "btnRemoveOperator"
            Me.btnRemoveOperator.Size = New System.Drawing.Size(140, 28)
            Me.btnRemoveOperator.TabIndex = 1
            Me.btnRemoveOperator.Text = "Remove"
            Me.btnRemoveOperator.UseVisualStyleBackColor = True
            '
            'lblServerOptionsState
            '
            Me.lblServerOptionsState.AutoSize = True
            Me.lblServerOptionsState.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblServerOptionsState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(157, Byte), Integer), CType(CType(93, Byte), Integer), CType(CType(0, Byte), Integer))
            Me.lblServerOptionsState.Location = New System.Drawing.Point(16, 12)
            Me.lblServerOptionsState.MaximumSize = New System.Drawing.Size(1264, 0)
            Me.lblServerOptionsState.Name = "lblServerOptionsState"
            Me.lblServerOptionsState.Padding = New System.Windows.Forms.Padding(0, 0, 0, 8)
            Me.lblServerOptionsState.Size = New System.Drawing.Size(257, 23)
            Me.lblServerOptionsState.TabIndex = 0
            Me.lblServerOptionsState.Text = "Checking whether server options are available..."
            '
            'pnlContent
            '
            Me.pnlContent.Controls.Add(Me.tabSettings)
            Me.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlContent.Location = New System.Drawing.Point(0, 0)
            Me.pnlContent.Name = "pnlContent"
            Me.pnlContent.Padding = New System.Windows.Forms.Padding(24, 12, 24, 12)
            Me.pnlContent.Size = New System.Drawing.Size(1172, 663)
            Me.pnlContent.TabIndex = 0
            '
            'SettingsPage
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.Controls.Add(Me.pnlContent)
            Me.Controls.Add(Me.tsActions)
            Me.Name = "SettingsPage"
            Me.Size = New System.Drawing.Size(1352, 663)
            Me.pnlContent.ResumeLayout(False)
            Me.pnlContent.PerformLayout()
            Me.tsActions.ResumeLayout(False)
            Me.tsActions.PerformLayout()
            Me.tabSettings.ResumeLayout(False)
            Me.tpClientResponse.ResumeLayout(False)
            Me.tpNaming.ResumeLayout(False)
            Me.tpLogging.ResumeLayout(False)
            Me.tpMulticast.ResumeLayout(False)
            Me.tpWebConsole.ResumeLayout(False)
            Me.tpWebConsole.PerformLayout()
            Me.tblWebConsole.ResumeLayout(False)
            Me.tblWebConsole.PerformLayout()
            Me.tpUnattend.ResumeLayout(False)
            Me.tpUnattend.PerformLayout()
            Me.tpServerOptions.ResumeLayout(False)
            Me.tpServerOptions.PerformLayout()
            Me.pnlServerOptions.ResumeLayout(False)
            Me.pnlServerOptions.PerformLayout()
            Me.tblServerOptions.ResumeLayout(False)
            Me.tblServerOptions.PerformLayout()
            Me.flpStaging.ResumeLayout(False)
            Me.flpStaging.PerformLayout()
            Me.flpBoot.ResumeLayout(False)
            Me.flpBoot.PerformLayout()
            Me.flpRoot.ResumeLayout(False)
            Me.flpRoot.PerformLayout()
            Me.tblGroups.ResumeLayout(False)
            Me.tblGroups.PerformLayout()
            Me.flpAdministrators.ResumeLayout(False)
            Me.flpAdministrators.PerformLayout()
            Me.flpOperators.ResumeLayout(False)
            Me.flpOperators.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents pnlContent As SdsManager.ThemedPanel
        Friend WithEvents tsActions As SdsManager.Controls.ActionSidebar
        Friend WithEvents lblSettingsActions As System.Windows.Forms.ToolStripLabel
        Friend WithEvents btnSave As System.Windows.Forms.ToolStripButton
        Friend WithEvents btnReload As System.Windows.Forms.ToolStripButton
        Friend WithEvents tabSettings As SdsManager.ThemedTabControl
        Friend WithEvents tpClientResponse As SdsManager.ThemedTabPage
        Friend WithEvents fieldsClientResponse As SdsManager.Controls.FieldsPanel
        Friend WithEvents tpNaming As SdsManager.ThemedTabPage
        Friend WithEvents fieldsNaming As SdsManager.Controls.FieldsPanel
        Friend WithEvents tpLogging As SdsManager.ThemedTabPage
        Friend WithEvents fieldsLogging As SdsManager.Controls.FieldsPanel
        Friend WithEvents tpMulticast As SdsManager.ThemedTabPage
        Friend WithEvents tpWebConsole As SdsManager.ThemedTabPage
        Friend WithEvents fieldsMulticast As SdsManager.Controls.FieldsPanel
        Friend WithEvents fieldsWebConsole As SdsManager.Controls.FieldsPanel
        Friend WithEvents tblWebConsole As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents lblWebConsoleHeading As SdsManager.ThemedLabel
        Friend WithEvents lblWebConsoleInfo As SdsManager.ThemedLabel
        Friend WithEvents lblWebConsoleState As SdsManager.ThemedLabel
        Friend WithEvents lnkWebConsole As SdsManager.ThemedLinkLabel
        Friend WithEvents lblWebConsoleNote As SdsManager.ThemedLabel
        Friend WithEvents tpUnattend As SdsManager.ThemedTabPage
        Friend WithEvents lblUnattendHint As SdsManager.ThemedLabel
        Friend WithEvents lblUnattendState As SdsManager.ThemedLabel
        Friend WithEvents lblArchitecture As SdsManager.ThemedLabel
        Friend WithEvents cboArchitecture As SdsManager.ThemedComboBox
        Friend WithEvents btnEditUnattend As SdsManager.ThemedButton
        Friend WithEvents btnRemoveUnattend As SdsManager.ThemedButton
        Friend WithEvents tpServerOptions As SdsManager.ThemedTabPage
        Friend WithEvents pnlServerOptions As SdsManager.ThemedPanel
        Friend WithEvents tblServerOptions As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents lblServerOptionsState As SdsManager.ThemedLabel
        Friend WithEvents lblStagingHeading As SdsManager.ThemedLabel
        Friend WithEvents lblStagingInfo As SdsManager.ThemedLabel
        Friend WithEvents flpStaging As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnCleanStaging As SdsManager.ThemedButton
        Friend WithEvents lblStagingSize As SdsManager.ThemedLabel
        Friend WithEvents lblBootHeading As SdsManager.ThemedLabel
        Friend WithEvents lblBootInfo As SdsManager.ThemedLabel
        Friend WithEvents lblBootImage As SdsManager.ThemedLabel
        Friend WithEvents flpBoot As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnReplaceBootImage As SdsManager.ThemedButton
        Friend WithEvents btnCreateBootImage As SdsManager.ThemedButton
        Friend WithEvents lblRootHeading As SdsManager.ThemedLabel
        Friend WithEvents lblRootInfo As SdsManager.ThemedLabel
        Friend WithEvents lblRoot As SdsManager.ThemedLabel
        Friend WithEvents flpRoot As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnMoveRoot As SdsManager.ThemedButton
        Friend WithEvents lblGroupsHeading As SdsManager.ThemedLabel
        Friend WithEvents lblGroupsInfo As SdsManager.ThemedLabel
        Friend WithEvents tblGroups As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents lblAdministrators As SdsManager.ThemedLabel
        Friend WithEvents lblOperators As SdsManager.ThemedLabel
        Friend WithEvents lvAdministrators As SdsManager.ThemedListView
        Friend WithEvents colAdministratorName As System.Windows.Forms.ColumnHeader
        Friend WithEvents colAdministratorKind As System.Windows.Forms.ColumnHeader
        Friend WithEvents lvOperators As SdsManager.ThemedListView
        Friend WithEvents colOperatorName As System.Windows.Forms.ColumnHeader
        Friend WithEvents colOperatorKind As System.Windows.Forms.ColumnHeader
        Friend WithEvents flpAdministrators As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnAddAdministrator As SdsManager.ThemedButton
        Friend WithEvents btnRemoveAdministrator As SdsManager.ThemedButton
        Friend WithEvents flpOperators As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnAddOperator As SdsManager.ThemedButton
        Friend WithEvents btnRemoveOperator As SdsManager.ThemedButton

    End Class

End Namespace
