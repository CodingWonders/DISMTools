Namespace Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class JobPropertiesDialog
        Inherits System.Windows.Forms.Form

        'Form overrides dispose to clean up the component list.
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
            Me.pnlBody = New SdsManager.ThemedPanel()
            Me.tabProperties = New SdsManager.ThemedTabControl()
            Me.tpGeneral = New SdsManager.ThemedTabPage()
            Me.tblGeneral = New SdsManager.ThemedTableLayoutPanel()
            Me.lblType = New SdsManager.ThemedLabel()
            Me.txtType = New SdsManager.ThemedTextBox()
            Me.lblDescription = New SdsManager.ThemedLabel()
            Me.txtDescription = New SdsManager.ThemedTextBox()
            Me.lblStatus = New SdsManager.ThemedLabel()
            Me.txtStatus = New SdsManager.ThemedTextBox()
            Me.lblStage = New SdsManager.ThemedLabel()
            Me.txtStage = New SdsManager.ThemedTextBox()
            Me.lblRequestedBy = New SdsManager.ThemedLabel()
            Me.txtRequestedBy = New SdsManager.ThemedTextBox()
            Me.lblCreated = New SdsManager.ThemedLabel()
            Me.txtCreated = New SdsManager.ThemedTextBox()
            Me.lblStarted = New SdsManager.ThemedLabel()
            Me.txtStarted = New SdsManager.ThemedTextBox()
            Me.lblCompleted = New SdsManager.ThemedLabel()
            Me.txtCompleted = New SdsManager.ThemedTextBox()
            Me.lblDuration = New SdsManager.ThemedLabel()
            Me.txtDuration = New SdsManager.ThemedTextBox()
            Me.lblJobId = New SdsManager.ThemedLabel()
            Me.txtJobId = New SdsManager.ThemedTextBox()
            Me.lblError = New SdsManager.ThemedLabel()
            Me.txtError = New SdsManager.ThemedTextBox()
            Me.tpResult = New SdsManager.ThemedTabPage()
            Me.txtResult = New SdsManager.ThemedTextBox()
            Me.tpAllSettings = New SdsManager.ThemedTabPage()
            Me.pgSettings = New System.Windows.Forms.PropertyGrid()
            Me.pnlJson = New SdsManager.ThemedFlowLayoutPanel()
            Me.btnCopyJson = New SdsManager.ThemedButton()
            Me.pnlButtons = New SdsManager.ThemedFlowLayoutPanel()
            Me.btnClose = New SdsManager.ThemedButton()
            Me.btnNext = New SdsManager.ThemedButton()
            Me.btnPrevious = New SdsManager.ThemedButton()
            Me.pnlBody.SuspendLayout()
            Me.tabProperties.SuspendLayout()
            Me.tpGeneral.SuspendLayout()
            Me.tpResult.SuspendLayout()
            Me.tblGeneral.SuspendLayout()
            Me.tpAllSettings.SuspendLayout()
            Me.pnlJson.SuspendLayout()
            Me.pnlButtons.SuspendLayout()
            Me.SuspendLayout()
            '
            'pnlBody
            '
            Me.pnlBody.Controls.Add(Me.tabProperties)
            Me.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlBody.Location = New System.Drawing.Point(0, 0)
            Me.pnlBody.Name = "pnlBody"
            Me.pnlBody.Padding = New System.Windows.Forms.Padding(12, 12, 12, 0)
            Me.pnlBody.Size = New System.Drawing.Size(520, 506)
            Me.pnlBody.TabIndex = 0
            '
            'tabProperties
            '
            Me.tabProperties.Controls.Add(Me.tpGeneral)
            Me.tabProperties.Controls.Add(Me.tpResult)
            Me.tabProperties.Controls.Add(Me.tpAllSettings)
            Me.tabProperties.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabProperties.Location = New System.Drawing.Point(12, 12)
            Me.tabProperties.Name = "tabProperties"
            Me.tabProperties.Padding = New System.Drawing.Point(12, 4)
            Me.tabProperties.SelectedIndex = 0
            Me.tabProperties.Size = New System.Drawing.Size(496, 494)
            Me.tabProperties.TabIndex = 0
            '
            'tpGeneral
            '
            Me.tpGeneral.AutoScroll = True
            Me.tpGeneral.BackColor = System.Drawing.Color.White
            Me.tpGeneral.Controls.Add(Me.tblGeneral)
            Me.tpGeneral.Location = New System.Drawing.Point(4, 26)
            Me.tpGeneral.Name = "tpGeneral"
            Me.tpGeneral.Padding = New System.Windows.Forms.Padding(16, 12, 16, 12)
            Me.tpGeneral.Size = New System.Drawing.Size(488, 464)
            Me.tpGeneral.TabIndex = 0
            Me.tpGeneral.Text = "General"
            '
            'tblGeneral
            '
            Me.tblGeneral.AutoSize = True
            Me.tblGeneral.ColumnCount = 2
            Me.tblGeneral.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 136.0!))
            Me.tblGeneral.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tblGeneral.Controls.Add(Me.lblType, 0, 0)
            Me.tblGeneral.Controls.Add(Me.txtType, 1, 0)
            Me.tblGeneral.Controls.Add(Me.lblDescription, 0, 1)
            Me.tblGeneral.Controls.Add(Me.txtDescription, 1, 1)
            Me.tblGeneral.Controls.Add(Me.lblStatus, 0, 2)
            Me.tblGeneral.Controls.Add(Me.txtStatus, 1, 2)
            Me.tblGeneral.Controls.Add(Me.lblStage, 0, 3)
            Me.tblGeneral.Controls.Add(Me.txtStage, 1, 3)
            Me.tblGeneral.Controls.Add(Me.lblRequestedBy, 0, 4)
            Me.tblGeneral.Controls.Add(Me.txtRequestedBy, 1, 4)
            Me.tblGeneral.Controls.Add(Me.lblCreated, 0, 5)
            Me.tblGeneral.Controls.Add(Me.txtCreated, 1, 5)
            Me.tblGeneral.Controls.Add(Me.lblStarted, 0, 6)
            Me.tblGeneral.Controls.Add(Me.txtStarted, 1, 6)
            Me.tblGeneral.Controls.Add(Me.lblCompleted, 0, 7)
            Me.tblGeneral.Controls.Add(Me.txtCompleted, 1, 7)
            Me.tblGeneral.Controls.Add(Me.lblDuration, 0, 8)
            Me.tblGeneral.Controls.Add(Me.txtDuration, 1, 8)
            Me.tblGeneral.Controls.Add(Me.lblJobId, 0, 9)
            Me.tblGeneral.Controls.Add(Me.txtJobId, 1, 9)
            Me.tblGeneral.Controls.Add(Me.lblError, 0, 10)
            Me.tblGeneral.Controls.Add(Me.txtError, 1, 10)
            Me.tblGeneral.Dock = System.Windows.Forms.DockStyle.Top
            Me.tblGeneral.Location = New System.Drawing.Point(16, 12)
            Me.tblGeneral.Margin = New System.Windows.Forms.Padding(0)
            Me.tblGeneral.Name = "tblGeneral"
            Me.tblGeneral.RowCount = 11
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.Size = New System.Drawing.Size(456, 224)
            Me.tblGeneral.TabIndex = 0
            '
            'lblType
            '
            Me.lblType.AutoSize = True
            Me.lblType.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblType.Margin = New System.Windows.Forms.Padding(0, 6, 8, 6)
            Me.lblType.Name = "lblType"
            Me.lblType.Size = New System.Drawing.Size(80, 15)
            Me.lblType.TabIndex = 0
            Me.lblType.Text = "Type:"
            '
            'txtType
            '
            Me.txtType.BackColor = System.Drawing.Color.White
            Me.txtType.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtType.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtType.Margin = New System.Windows.Forms.Padding(0, 6, 0, 6)
            Me.txtType.Name = "txtType"
            Me.txtType.ReadOnly = True
            Me.txtType.Size = New System.Drawing.Size(320, 16)
            Me.txtType.TabIndex = 1
            '
            'lblDescription
            '
            Me.lblDescription.AutoSize = True
            Me.lblDescription.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblDescription.Margin = New System.Windows.Forms.Padding(0, 6, 8, 6)
            Me.lblDescription.Name = "lblDescription"
            Me.lblDescription.Size = New System.Drawing.Size(80, 15)
            Me.lblDescription.TabIndex = 2
            Me.lblDescription.Text = "Description:"
            '
            'txtDescription
            '
            Me.txtDescription.BackColor = System.Drawing.Color.White
            Me.txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtDescription.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtDescription.Margin = New System.Windows.Forms.Padding(0, 6, 0, 6)
            Me.txtDescription.Multiline = True
            Me.txtDescription.Name = "txtDescription"
            Me.txtDescription.ReadOnly = True
            Me.txtDescription.Size = New System.Drawing.Size(320, 34)
            Me.txtDescription.TabIndex = 3
            '
            'lblStatus
            '
            Me.lblStatus.AutoSize = True
            Me.lblStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblStatus.Margin = New System.Windows.Forms.Padding(0, 6, 8, 6)
            Me.lblStatus.Name = "lblStatus"
            Me.lblStatus.Size = New System.Drawing.Size(80, 15)
            Me.lblStatus.TabIndex = 4
            Me.lblStatus.Text = "Status:"
            '
            'txtStatus
            '
            Me.txtStatus.BackColor = System.Drawing.Color.White
            Me.txtStatus.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtStatus.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtStatus.Margin = New System.Windows.Forms.Padding(0, 6, 0, 6)
            Me.txtStatus.Name = "txtStatus"
            Me.txtStatus.ReadOnly = True
            Me.txtStatus.Size = New System.Drawing.Size(320, 16)
            Me.txtStatus.TabIndex = 5
            '
            'lblStage
            '
            Me.lblStage.AutoSize = True
            Me.lblStage.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblStage.Margin = New System.Windows.Forms.Padding(0, 6, 8, 6)
            Me.lblStage.Name = "lblStage"
            Me.lblStage.Size = New System.Drawing.Size(80, 15)
            Me.lblStage.TabIndex = 6
            Me.lblStage.Text = "Current step:"
            '
            'txtStage
            '
            Me.txtStage.BackColor = System.Drawing.Color.White
            Me.txtStage.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtStage.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtStage.Margin = New System.Windows.Forms.Padding(0, 6, 0, 6)
            Me.txtStage.Name = "txtStage"
            Me.txtStage.ReadOnly = True
            Me.txtStage.Size = New System.Drawing.Size(320, 16)
            Me.txtStage.TabIndex = 7
            '
            'lblRequestedBy
            '
            Me.lblRequestedBy.AutoSize = True
            Me.lblRequestedBy.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblRequestedBy.Margin = New System.Windows.Forms.Padding(0, 6, 8, 6)
            Me.lblRequestedBy.Name = "lblRequestedBy"
            Me.lblRequestedBy.Size = New System.Drawing.Size(80, 15)
            Me.lblRequestedBy.TabIndex = 8
            Me.lblRequestedBy.Text = "Requested by:"
            '
            'txtRequestedBy
            '
            Me.txtRequestedBy.BackColor = System.Drawing.Color.White
            Me.txtRequestedBy.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtRequestedBy.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtRequestedBy.Margin = New System.Windows.Forms.Padding(0, 6, 0, 6)
            Me.txtRequestedBy.Name = "txtRequestedBy"
            Me.txtRequestedBy.ReadOnly = True
            Me.txtRequestedBy.Size = New System.Drawing.Size(320, 16)
            Me.txtRequestedBy.TabIndex = 9
            '
            'lblCreated
            '
            Me.lblCreated.AutoSize = True
            Me.lblCreated.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblCreated.Margin = New System.Windows.Forms.Padding(0, 6, 8, 6)
            Me.lblCreated.Name = "lblCreated"
            Me.lblCreated.Size = New System.Drawing.Size(80, 15)
            Me.lblCreated.TabIndex = 10
            Me.lblCreated.Text = "Created:"
            '
            'txtCreated
            '
            Me.txtCreated.BackColor = System.Drawing.Color.White
            Me.txtCreated.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtCreated.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtCreated.Margin = New System.Windows.Forms.Padding(0, 6, 0, 6)
            Me.txtCreated.Name = "txtCreated"
            Me.txtCreated.ReadOnly = True
            Me.txtCreated.Size = New System.Drawing.Size(320, 16)
            Me.txtCreated.TabIndex = 11
            '
            'lblStarted
            '
            Me.lblStarted.AutoSize = True
            Me.lblStarted.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblStarted.Margin = New System.Windows.Forms.Padding(0, 6, 8, 6)
            Me.lblStarted.Name = "lblStarted"
            Me.lblStarted.Size = New System.Drawing.Size(80, 15)
            Me.lblStarted.TabIndex = 12
            Me.lblStarted.Text = "Started:"
            '
            'txtStarted
            '
            Me.txtStarted.BackColor = System.Drawing.Color.White
            Me.txtStarted.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtStarted.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtStarted.Margin = New System.Windows.Forms.Padding(0, 6, 0, 6)
            Me.txtStarted.Name = "txtStarted"
            Me.txtStarted.ReadOnly = True
            Me.txtStarted.Size = New System.Drawing.Size(320, 16)
            Me.txtStarted.TabIndex = 13
            '
            'lblCompleted
            '
            Me.lblCompleted.AutoSize = True
            Me.lblCompleted.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblCompleted.Margin = New System.Windows.Forms.Padding(0, 6, 8, 6)
            Me.lblCompleted.Name = "lblCompleted"
            Me.lblCompleted.Size = New System.Drawing.Size(80, 15)
            Me.lblCompleted.TabIndex = 14
            Me.lblCompleted.Text = "Completed:"
            '
            'txtCompleted
            '
            Me.txtCompleted.BackColor = System.Drawing.Color.White
            Me.txtCompleted.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtCompleted.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtCompleted.Margin = New System.Windows.Forms.Padding(0, 6, 0, 6)
            Me.txtCompleted.Name = "txtCompleted"
            Me.txtCompleted.ReadOnly = True
            Me.txtCompleted.Size = New System.Drawing.Size(320, 16)
            Me.txtCompleted.TabIndex = 15
            '
            'lblDuration
            '
            Me.lblDuration.AutoSize = True
            Me.lblDuration.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblDuration.Margin = New System.Windows.Forms.Padding(0, 6, 8, 6)
            Me.lblDuration.Name = "lblDuration"
            Me.lblDuration.Size = New System.Drawing.Size(80, 15)
            Me.lblDuration.TabIndex = 16
            Me.lblDuration.Text = "Duration:"
            '
            'txtDuration
            '
            Me.txtDuration.BackColor = System.Drawing.Color.White
            Me.txtDuration.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtDuration.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtDuration.Margin = New System.Windows.Forms.Padding(0, 6, 0, 6)
            Me.txtDuration.Name = "txtDuration"
            Me.txtDuration.ReadOnly = True
            Me.txtDuration.Size = New System.Drawing.Size(320, 16)
            Me.txtDuration.TabIndex = 17
            '
            'lblJobId
            '
            Me.lblJobId.AutoSize = True
            Me.lblJobId.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblJobId.Margin = New System.Windows.Forms.Padding(0, 6, 8, 6)
            Me.lblJobId.Name = "lblJobId"
            Me.lblJobId.Size = New System.Drawing.Size(80, 15)
            Me.lblJobId.TabIndex = 18
            Me.lblJobId.Text = "Job ID:"
            '
            'txtJobId
            '
            Me.txtJobId.BackColor = System.Drawing.Color.White
            Me.txtJobId.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtJobId.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtJobId.Margin = New System.Windows.Forms.Padding(0, 6, 0, 6)
            Me.txtJobId.Name = "txtJobId"
            Me.txtJobId.ReadOnly = True
            Me.txtJobId.Size = New System.Drawing.Size(320, 16)
            Me.txtJobId.TabIndex = 19
            '
            'lblError
            '
            Me.lblError.AutoSize = True
            Me.lblError.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblError.Margin = New System.Windows.Forms.Padding(0, 6, 8, 6)
            Me.lblError.Name = "lblError"
            Me.lblError.Size = New System.Drawing.Size(80, 15)
            Me.lblError.TabIndex = 20
            Me.lblError.Text = "Error:"
            '
            'txtError
            '
            Me.txtError.BackColor = System.Drawing.Color.White
            Me.txtError.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtError.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtError.Margin = New System.Windows.Forms.Padding(0, 6, 0, 6)
            Me.txtError.Multiline = True
            Me.txtError.Name = "txtError"
            Me.txtError.ReadOnly = True
            Me.txtError.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
            Me.txtError.Size = New System.Drawing.Size(320, 76)
            Me.txtError.TabIndex = 21
            '
            'tpResult
            '
            Me.tpResult.BackColor = System.Drawing.Color.White
            Me.tpResult.Controls.Add(Me.txtResult)
            Me.tpResult.Location = New System.Drawing.Point(4, 26)
            Me.tpResult.Name = "tpResult"
            Me.tpResult.Padding = New System.Windows.Forms.Padding(8)
            Me.tpResult.Size = New System.Drawing.Size(488, 464)
            Me.tpResult.TabIndex = 1
            Me.tpResult.Text = "Result"
            '
            'txtResult
            '
            Me.txtResult.BackColor = System.Drawing.Color.White
            Me.txtResult.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtResult.Location = New System.Drawing.Point(8, 8)
            Me.txtResult.Multiline = True
            Me.txtResult.Name = "txtResult"
            Me.txtResult.ReadOnly = True
            Me.txtResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
            Me.txtResult.Size = New System.Drawing.Size(472, 448)
            Me.txtResult.TabIndex = 0
            '
            'tpAllSettings
            '
            Me.tpAllSettings.BackColor = System.Drawing.Color.White
            Me.tpAllSettings.Controls.Add(Me.pgSettings)
            Me.tpAllSettings.Controls.Add(Me.pnlJson)
            Me.tpAllSettings.Location = New System.Drawing.Point(4, 26)
            Me.tpAllSettings.Name = "tpAllSettings"
            Me.tpAllSettings.Padding = New System.Windows.Forms.Padding(8)
            Me.tpAllSettings.Size = New System.Drawing.Size(488, 464)
            Me.tpAllSettings.TabIndex = 2
            Me.tpAllSettings.Text = "All settings"
            '
            'pgSettings
            '
            Me.pgSettings.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pgSettings.HelpVisible = False
            Me.pgSettings.Location = New System.Drawing.Point(8, 8)
            Me.pgSettings.Name = "pgSettings"
            Me.pgSettings.PropertySort = System.Windows.Forms.PropertySort.Alphabetical
            Me.pgSettings.Size = New System.Drawing.Size(472, 448)
            Me.pgSettings.TabIndex = 0
            Me.pgSettings.ToolbarVisible = False
            '
            'pnlJson
            '
            Me.pnlJson.AutoSize = True
            Me.pnlJson.Controls.Add(Me.btnCopyJson)
            Me.pnlJson.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.pnlJson.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
            Me.pnlJson.Location = New System.Drawing.Point(8, 420)
            Me.pnlJson.Name = "pnlJson"
            Me.pnlJson.Padding = New System.Windows.Forms.Padding(0, 8, 0, 0)
            Me.pnlJson.Size = New System.Drawing.Size(472, 36)
            Me.pnlJson.TabIndex = 1
            Me.pnlJson.WrapContents = False
            '
            'btnCopyJson
            '
            Me.btnCopyJson.AutoSize = True
            Me.btnCopyJson.Margin = New System.Windows.Forms.Padding(0)
            Me.btnCopyJson.MinimumSize = New System.Drawing.Size(88, 28)
            Me.btnCopyJson.Name = "btnCopyJson"
            Me.btnCopyJson.Size = New System.Drawing.Size(88, 28)
            Me.btnCopyJson.TabIndex = 0
            Me.btnCopyJson.Text = "Copy JSON"
            Me.btnCopyJson.UseVisualStyleBackColor = True
            '
            'pnlButtons
            '
            Me.pnlButtons.AutoSize = True
            Me.pnlButtons.BackColor = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(249, Byte), Integer))
            Me.pnlButtons.Controls.Add(Me.btnClose)
            Me.pnlButtons.Controls.Add(Me.btnNext)
            Me.pnlButtons.Controls.Add(Me.btnPrevious)
            Me.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.pnlButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
            Me.pnlButtons.Location = New System.Drawing.Point(0, 506)
            Me.pnlButtons.Name = "pnlButtons"
            Me.pnlButtons.Padding = New System.Windows.Forms.Padding(12, 8, 12, 12)
            Me.pnlButtons.Size = New System.Drawing.Size(520, 54)
            Me.pnlButtons.TabIndex = 1
            '
            'btnClose
            '
            Me.btnClose.AutoSize = True
            Me.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel
            Me.btnClose.MinimumSize = New System.Drawing.Size(88, 28)
            Me.btnClose.Name = "btnClose"
            Me.btnClose.Size = New System.Drawing.Size(88, 28)
            Me.btnClose.TabIndex = 0
            Me.btnClose.Text = "Close"
            Me.btnClose.UseVisualStyleBackColor = True
            '
            'btnNext
            '
            Me.btnNext.AutoSize = True
            Me.btnNext.MinimumSize = New System.Drawing.Size(88, 28)
            Me.btnNext.Name = "btnNext"
            Me.btnNext.Size = New System.Drawing.Size(88, 28)
            Me.btnNext.TabIndex = 2
            Me.btnNext.Text = "Next >"
            Me.btnNext.UseVisualStyleBackColor = True
            '
            'btnPrevious
            '
            Me.btnPrevious.AutoSize = True
            Me.btnPrevious.MinimumSize = New System.Drawing.Size(88, 28)
            Me.btnPrevious.Name = "btnPrevious"
            Me.btnPrevious.Size = New System.Drawing.Size(88, 28)
            Me.btnPrevious.TabIndex = 3
            Me.btnPrevious.Text = "< Previous"
            Me.btnPrevious.UseVisualStyleBackColor = True
            '
            'JobPropertiesDialog
            '
            Me.AcceptButton = Me.btnClose
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.BackColor = System.Drawing.Color.White
            Me.CancelButton = Me.btnClose
            Me.ClientSize = New System.Drawing.Size(520, 560)
            Me.Controls.Add(Me.pnlBody)
            Me.Controls.Add(Me.pnlButtons)
            Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "JobPropertiesDialog"
            Me.ShowIcon = False
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
            Me.Text = "Properties"
            Me.pnlBody.ResumeLayout(False)
            Me.tabProperties.ResumeLayout(False)
            Me.tpGeneral.ResumeLayout(False)
            Me.tpGeneral.PerformLayout()
            Me.tpResult.ResumeLayout(False)
            Me.tpResult.PerformLayout()
            Me.tblGeneral.ResumeLayout(False)
            Me.tblGeneral.PerformLayout()
            Me.tpAllSettings.ResumeLayout(False)
            Me.tpAllSettings.PerformLayout()
            Me.pnlJson.ResumeLayout(False)
            Me.pnlJson.PerformLayout()
            Me.pnlButtons.ResumeLayout(False)
            Me.pnlButtons.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents pnlBody As SdsManager.ThemedPanel
        Friend WithEvents tabProperties As SdsManager.ThemedTabControl
        Friend WithEvents tpGeneral As SdsManager.ThemedTabPage
        Friend WithEvents tblGeneral As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents lblType As SdsManager.ThemedLabel
        Friend WithEvents txtType As SdsManager.ThemedTextBox
        Friend WithEvents lblDescription As SdsManager.ThemedLabel
        Friend WithEvents txtDescription As SdsManager.ThemedTextBox
        Friend WithEvents lblStatus As SdsManager.ThemedLabel
        Friend WithEvents txtStatus As SdsManager.ThemedTextBox
        Friend WithEvents lblStage As SdsManager.ThemedLabel
        Friend WithEvents txtStage As SdsManager.ThemedTextBox
        Friend WithEvents lblRequestedBy As SdsManager.ThemedLabel
        Friend WithEvents txtRequestedBy As SdsManager.ThemedTextBox
        Friend WithEvents lblCreated As SdsManager.ThemedLabel
        Friend WithEvents txtCreated As SdsManager.ThemedTextBox
        Friend WithEvents lblStarted As SdsManager.ThemedLabel
        Friend WithEvents txtStarted As SdsManager.ThemedTextBox
        Friend WithEvents lblCompleted As SdsManager.ThemedLabel
        Friend WithEvents txtCompleted As SdsManager.ThemedTextBox
        Friend WithEvents lblDuration As SdsManager.ThemedLabel
        Friend WithEvents txtDuration As SdsManager.ThemedTextBox
        Friend WithEvents lblJobId As SdsManager.ThemedLabel
        Friend WithEvents txtJobId As SdsManager.ThemedTextBox
        Friend WithEvents lblError As SdsManager.ThemedLabel
        Friend WithEvents txtError As SdsManager.ThemedTextBox
        Friend WithEvents tpResult As SdsManager.ThemedTabPage
        Friend WithEvents txtResult As SdsManager.ThemedTextBox
        Friend WithEvents tpAllSettings As SdsManager.ThemedTabPage
        Friend WithEvents pgSettings As System.Windows.Forms.PropertyGrid
        Friend WithEvents pnlJson As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnCopyJson As SdsManager.ThemedButton
        Friend WithEvents pnlButtons As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnClose As SdsManager.ThemedButton
        Friend WithEvents btnNext As SdsManager.ThemedButton
        Friend WithEvents btnPrevious As SdsManager.ThemedButton

    End Class

End Namespace
