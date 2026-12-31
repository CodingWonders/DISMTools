Namespace Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class PendingDevicePropertiesDialog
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
            Me.lblRequestId = New SdsManager.ThemedLabel()
            Me.txtRequestId = New SdsManager.ThemedTextBox()
            Me.lblReportedName = New SdsManager.ThemedLabel()
            Me.txtReportedName = New SdsManager.ThemedTextBox()
            Me.lblMacAddress = New SdsManager.ThemedLabel()
            Me.txtMacAddress = New SdsManager.ThemedTextBox()
            Me.lblSmbiosGuid = New SdsManager.ThemedLabel()
            Me.txtSmbiosGuid = New SdsManager.ThemedTextBox()
            Me.lblArchitecture = New SdsManager.ThemedLabel()
            Me.txtArchitecture = New SdsManager.ThemedTextBox()
            Me.lblIpAddress = New SdsManager.ThemedLabel()
            Me.txtIpAddress = New SdsManager.ThemedTextBox()
            Me.lblFirstSeen = New SdsManager.ThemedLabel()
            Me.txtFirstSeen = New SdsManager.ThemedTextBox()
            Me.lblLastSeen = New SdsManager.ThemedLabel()
            Me.txtLastSeen = New SdsManager.ThemedTextBox()
            Me.tpApproval = New SdsManager.ThemedTabPage()
            Me.tblApproval = New SdsManager.ThemedTableLayoutPanel()
            Me.lblStatus = New SdsManager.ThemedLabel()
            Me.txtStatus = New SdsManager.ThemedTextBox()
            Me.lblDecided = New SdsManager.ThemedLabel()
            Me.txtDecided = New SdsManager.ThemedTextBox()
            Me.lblDecidedBy = New SdsManager.ThemedLabel()
            Me.txtDecidedBy = New SdsManager.ThemedTextBox()
            Me.lblMessage = New SdsManager.ThemedLabel()
            Me.txtMessage = New SdsManager.ThemedTextBox()
            Me.lblComputerId = New SdsManager.ThemedLabel()
            Me.txtComputerId = New SdsManager.ThemedTextBox()
            Me.tpAllSettings = New SdsManager.ThemedTabPage()
            Me.pgSettings = New System.Windows.Forms.PropertyGrid()
            Me.pnlJson = New SdsManager.ThemedFlowLayoutPanel()
            Me.btnCopyJson = New SdsManager.ThemedButton()
            Me.pnlButtons = New SdsManager.ThemedFlowLayoutPanel()
            Me.btnClose = New SdsManager.ThemedButton()
            Me.pnlBody.SuspendLayout()
            Me.tabProperties.SuspendLayout()
            Me.tpGeneral.SuspendLayout()
            Me.tpApproval.SuspendLayout()
            Me.tblGeneral.SuspendLayout()
            Me.tblApproval.SuspendLayout()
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
            Me.tabProperties.Controls.Add(Me.tpApproval)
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
            Me.tblGeneral.Controls.Add(Me.lblRequestId, 0, 0)
            Me.tblGeneral.Controls.Add(Me.txtRequestId, 1, 0)
            Me.tblGeneral.Controls.Add(Me.lblReportedName, 0, 1)
            Me.tblGeneral.Controls.Add(Me.txtReportedName, 1, 1)
            Me.tblGeneral.Controls.Add(Me.lblMacAddress, 0, 2)
            Me.tblGeneral.Controls.Add(Me.txtMacAddress, 1, 2)
            Me.tblGeneral.Controls.Add(Me.lblSmbiosGuid, 0, 3)
            Me.tblGeneral.Controls.Add(Me.txtSmbiosGuid, 1, 3)
            Me.tblGeneral.Controls.Add(Me.lblArchitecture, 0, 4)
            Me.tblGeneral.Controls.Add(Me.txtArchitecture, 1, 4)
            Me.tblGeneral.Controls.Add(Me.lblIpAddress, 0, 5)
            Me.tblGeneral.Controls.Add(Me.txtIpAddress, 1, 5)
            Me.tblGeneral.Controls.Add(Me.lblFirstSeen, 0, 6)
            Me.tblGeneral.Controls.Add(Me.txtFirstSeen, 1, 6)
            Me.tblGeneral.Controls.Add(Me.lblLastSeen, 0, 7)
            Me.tblGeneral.Controls.Add(Me.txtLastSeen, 1, 7)
            Me.tblGeneral.Dock = System.Windows.Forms.DockStyle.Top
            Me.tblGeneral.Location = New System.Drawing.Point(16, 12)
            Me.tblGeneral.Margin = New System.Windows.Forms.Padding(0)
            Me.tblGeneral.Name = "tblGeneral"
            Me.tblGeneral.RowCount = 8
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
            'lblRequestId
            '
            Me.lblRequestId.AutoSize = True
            Me.lblRequestId.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblRequestId.Margin = New System.Windows.Forms.Padding(0, 6, 8, 6)
            Me.lblRequestId.Name = "lblRequestId"
            Me.lblRequestId.Size = New System.Drawing.Size(80, 15)
            Me.lblRequestId.TabIndex = 0
            Me.lblRequestId.Text = "Request ID:"
            '
            'txtRequestId
            '
            Me.txtRequestId.BackColor = System.Drawing.Color.White
            Me.txtRequestId.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtRequestId.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtRequestId.Margin = New System.Windows.Forms.Padding(0, 6, 0, 6)
            Me.txtRequestId.Name = "txtRequestId"
            Me.txtRequestId.ReadOnly = True
            Me.txtRequestId.Size = New System.Drawing.Size(320, 16)
            Me.txtRequestId.TabIndex = 1
            '
            'lblReportedName
            '
            Me.lblReportedName.AutoSize = True
            Me.lblReportedName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblReportedName.Margin = New System.Windows.Forms.Padding(0, 6, 8, 6)
            Me.lblReportedName.Name = "lblReportedName"
            Me.lblReportedName.Size = New System.Drawing.Size(80, 15)
            Me.lblReportedName.TabIndex = 2
            Me.lblReportedName.Text = "Reported name:"
            '
            'txtReportedName
            '
            Me.txtReportedName.BackColor = System.Drawing.Color.White
            Me.txtReportedName.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtReportedName.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtReportedName.Margin = New System.Windows.Forms.Padding(0, 6, 0, 6)
            Me.txtReportedName.Name = "txtReportedName"
            Me.txtReportedName.ReadOnly = True
            Me.txtReportedName.Size = New System.Drawing.Size(320, 16)
            Me.txtReportedName.TabIndex = 3
            '
            'lblMacAddress
            '
            Me.lblMacAddress.AutoSize = True
            Me.lblMacAddress.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblMacAddress.Margin = New System.Windows.Forms.Padding(0, 6, 8, 6)
            Me.lblMacAddress.Name = "lblMacAddress"
            Me.lblMacAddress.Size = New System.Drawing.Size(80, 15)
            Me.lblMacAddress.TabIndex = 4
            Me.lblMacAddress.Text = "MAC address:"
            '
            'txtMacAddress
            '
            Me.txtMacAddress.BackColor = System.Drawing.Color.White
            Me.txtMacAddress.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtMacAddress.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtMacAddress.Margin = New System.Windows.Forms.Padding(0, 6, 0, 6)
            Me.txtMacAddress.Name = "txtMacAddress"
            Me.txtMacAddress.ReadOnly = True
            Me.txtMacAddress.Size = New System.Drawing.Size(320, 16)
            Me.txtMacAddress.TabIndex = 5
            '
            'lblSmbiosGuid
            '
            Me.lblSmbiosGuid.AutoSize = True
            Me.lblSmbiosGuid.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblSmbiosGuid.Margin = New System.Windows.Forms.Padding(0, 6, 8, 6)
            Me.lblSmbiosGuid.Name = "lblSmbiosGuid"
            Me.lblSmbiosGuid.Size = New System.Drawing.Size(80, 15)
            Me.lblSmbiosGuid.TabIndex = 6
            Me.lblSmbiosGuid.Text = "SMBIOS GUID:"
            '
            'txtSmbiosGuid
            '
            Me.txtSmbiosGuid.BackColor = System.Drawing.Color.White
            Me.txtSmbiosGuid.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtSmbiosGuid.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtSmbiosGuid.Margin = New System.Windows.Forms.Padding(0, 6, 0, 6)
            Me.txtSmbiosGuid.Name = "txtSmbiosGuid"
            Me.txtSmbiosGuid.ReadOnly = True
            Me.txtSmbiosGuid.Size = New System.Drawing.Size(320, 16)
            Me.txtSmbiosGuid.TabIndex = 7
            '
            'lblArchitecture
            '
            Me.lblArchitecture.AutoSize = True
            Me.lblArchitecture.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblArchitecture.Margin = New System.Windows.Forms.Padding(0, 6, 8, 6)
            Me.lblArchitecture.Name = "lblArchitecture"
            Me.lblArchitecture.Size = New System.Drawing.Size(80, 15)
            Me.lblArchitecture.TabIndex = 8
            Me.lblArchitecture.Text = "Architecture:"
            '
            'txtArchitecture
            '
            Me.txtArchitecture.BackColor = System.Drawing.Color.White
            Me.txtArchitecture.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtArchitecture.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtArchitecture.Margin = New System.Windows.Forms.Padding(0, 6, 0, 6)
            Me.txtArchitecture.Name = "txtArchitecture"
            Me.txtArchitecture.ReadOnly = True
            Me.txtArchitecture.Size = New System.Drawing.Size(320, 16)
            Me.txtArchitecture.TabIndex = 9
            '
            'lblIpAddress
            '
            Me.lblIpAddress.AutoSize = True
            Me.lblIpAddress.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblIpAddress.Margin = New System.Windows.Forms.Padding(0, 6, 8, 6)
            Me.lblIpAddress.Name = "lblIpAddress"
            Me.lblIpAddress.Size = New System.Drawing.Size(80, 15)
            Me.lblIpAddress.TabIndex = 10
            Me.lblIpAddress.Text = "IP address:"
            '
            'txtIpAddress
            '
            Me.txtIpAddress.BackColor = System.Drawing.Color.White
            Me.txtIpAddress.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtIpAddress.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtIpAddress.Margin = New System.Windows.Forms.Padding(0, 6, 0, 6)
            Me.txtIpAddress.Name = "txtIpAddress"
            Me.txtIpAddress.ReadOnly = True
            Me.txtIpAddress.Size = New System.Drawing.Size(320, 16)
            Me.txtIpAddress.TabIndex = 11
            '
            'lblFirstSeen
            '
            Me.lblFirstSeen.AutoSize = True
            Me.lblFirstSeen.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblFirstSeen.Margin = New System.Windows.Forms.Padding(0, 6, 8, 6)
            Me.lblFirstSeen.Name = "lblFirstSeen"
            Me.lblFirstSeen.Size = New System.Drawing.Size(80, 15)
            Me.lblFirstSeen.TabIndex = 12
            Me.lblFirstSeen.Text = "First seen:"
            '
            'txtFirstSeen
            '
            Me.txtFirstSeen.BackColor = System.Drawing.Color.White
            Me.txtFirstSeen.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtFirstSeen.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtFirstSeen.Margin = New System.Windows.Forms.Padding(0, 6, 0, 6)
            Me.txtFirstSeen.Name = "txtFirstSeen"
            Me.txtFirstSeen.ReadOnly = True
            Me.txtFirstSeen.Size = New System.Drawing.Size(320, 16)
            Me.txtFirstSeen.TabIndex = 13
            '
            'lblLastSeen
            '
            Me.lblLastSeen.AutoSize = True
            Me.lblLastSeen.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblLastSeen.Margin = New System.Windows.Forms.Padding(0, 6, 8, 6)
            Me.lblLastSeen.Name = "lblLastSeen"
            Me.lblLastSeen.Size = New System.Drawing.Size(80, 15)
            Me.lblLastSeen.TabIndex = 14
            Me.lblLastSeen.Text = "Last seen:"
            '
            'txtLastSeen
            '
            Me.txtLastSeen.BackColor = System.Drawing.Color.White
            Me.txtLastSeen.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtLastSeen.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtLastSeen.Margin = New System.Windows.Forms.Padding(0, 6, 0, 6)
            Me.txtLastSeen.Name = "txtLastSeen"
            Me.txtLastSeen.ReadOnly = True
            Me.txtLastSeen.Size = New System.Drawing.Size(320, 16)
            Me.txtLastSeen.TabIndex = 15
            '
            'tpApproval
            '
            Me.tpApproval.AutoScroll = True
            Me.tpApproval.BackColor = System.Drawing.Color.White
            Me.tpApproval.Controls.Add(Me.tblApproval)
            Me.tpApproval.Location = New System.Drawing.Point(4, 26)
            Me.tpApproval.Name = "tpApproval"
            Me.tpApproval.Padding = New System.Windows.Forms.Padding(16, 12, 16, 12)
            Me.tpApproval.Size = New System.Drawing.Size(488, 464)
            Me.tpApproval.TabIndex = 1
            Me.tpApproval.Text = "Approval"
            '
            'tblApproval
            '
            Me.tblApproval.AutoSize = True
            Me.tblApproval.ColumnCount = 2
            Me.tblApproval.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 136.0!))
            Me.tblApproval.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tblApproval.Controls.Add(Me.lblStatus, 0, 0)
            Me.tblApproval.Controls.Add(Me.txtStatus, 1, 0)
            Me.tblApproval.Controls.Add(Me.lblDecided, 0, 1)
            Me.tblApproval.Controls.Add(Me.txtDecided, 1, 1)
            Me.tblApproval.Controls.Add(Me.lblDecidedBy, 0, 2)
            Me.tblApproval.Controls.Add(Me.txtDecidedBy, 1, 2)
            Me.tblApproval.Controls.Add(Me.lblMessage, 0, 3)
            Me.tblApproval.Controls.Add(Me.txtMessage, 1, 3)
            Me.tblApproval.Controls.Add(Me.lblComputerId, 0, 4)
            Me.tblApproval.Controls.Add(Me.txtComputerId, 1, 4)
            Me.tblApproval.Dock = System.Windows.Forms.DockStyle.Top
            Me.tblApproval.Location = New System.Drawing.Point(16, 12)
            Me.tblApproval.Margin = New System.Windows.Forms.Padding(0)
            Me.tblApproval.Name = "tblApproval"
            Me.tblApproval.RowCount = 5
            Me.tblApproval.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblApproval.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblApproval.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblApproval.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblApproval.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblApproval.Size = New System.Drawing.Size(456, 176)
            Me.tblApproval.TabIndex = 0
            '
            'lblStatus
            '
            Me.lblStatus.AutoSize = True
            Me.lblStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblStatus.Margin = New System.Windows.Forms.Padding(0, 6, 8, 6)
            Me.lblStatus.Name = "lblStatus"
            Me.lblStatus.Size = New System.Drawing.Size(80, 15)
            Me.lblStatus.TabIndex = 0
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
            Me.txtStatus.TabIndex = 1
            '
            'lblDecided
            '
            Me.lblDecided.AutoSize = True
            Me.lblDecided.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblDecided.Margin = New System.Windows.Forms.Padding(0, 6, 8, 6)
            Me.lblDecided.Name = "lblDecided"
            Me.lblDecided.Size = New System.Drawing.Size(80, 15)
            Me.lblDecided.TabIndex = 2
            Me.lblDecided.Text = "Decided:"
            '
            'txtDecided
            '
            Me.txtDecided.BackColor = System.Drawing.Color.White
            Me.txtDecided.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtDecided.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtDecided.Margin = New System.Windows.Forms.Padding(0, 6, 0, 6)
            Me.txtDecided.Name = "txtDecided"
            Me.txtDecided.ReadOnly = True
            Me.txtDecided.Size = New System.Drawing.Size(320, 16)
            Me.txtDecided.TabIndex = 3
            '
            'lblDecidedBy
            '
            Me.lblDecidedBy.AutoSize = True
            Me.lblDecidedBy.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblDecidedBy.Margin = New System.Windows.Forms.Padding(0, 6, 8, 6)
            Me.lblDecidedBy.Name = "lblDecidedBy"
            Me.lblDecidedBy.Size = New System.Drawing.Size(80, 15)
            Me.lblDecidedBy.TabIndex = 4
            Me.lblDecidedBy.Text = "Decided by:"
            '
            'txtDecidedBy
            '
            Me.txtDecidedBy.BackColor = System.Drawing.Color.White
            Me.txtDecidedBy.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtDecidedBy.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtDecidedBy.Margin = New System.Windows.Forms.Padding(0, 6, 0, 6)
            Me.txtDecidedBy.Name = "txtDecidedBy"
            Me.txtDecidedBy.ReadOnly = True
            Me.txtDecidedBy.Size = New System.Drawing.Size(320, 16)
            Me.txtDecidedBy.TabIndex = 5
            '
            'lblMessage
            '
            Me.lblMessage.AutoSize = True
            Me.lblMessage.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblMessage.Margin = New System.Windows.Forms.Padding(0, 6, 8, 6)
            Me.lblMessage.Name = "lblMessage"
            Me.lblMessage.Size = New System.Drawing.Size(80, 15)
            Me.lblMessage.TabIndex = 6
            Me.lblMessage.Text = "Message:"
            '
            'txtMessage
            '
            Me.txtMessage.BackColor = System.Drawing.Color.White
            Me.txtMessage.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtMessage.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtMessage.Margin = New System.Windows.Forms.Padding(0, 6, 0, 6)
            Me.txtMessage.Multiline = True
            Me.txtMessage.Name = "txtMessage"
            Me.txtMessage.ReadOnly = True
            Me.txtMessage.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
            Me.txtMessage.Size = New System.Drawing.Size(320, 52)
            Me.txtMessage.TabIndex = 7
            '
            'lblComputerId
            '
            Me.lblComputerId.AutoSize = True
            Me.lblComputerId.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblComputerId.Margin = New System.Windows.Forms.Padding(0, 6, 8, 6)
            Me.lblComputerId.Name = "lblComputerId"
            Me.lblComputerId.Size = New System.Drawing.Size(80, 15)
            Me.lblComputerId.TabIndex = 8
            Me.lblComputerId.Text = "Computer ID:"
            '
            'txtComputerId
            '
            Me.txtComputerId.BackColor = System.Drawing.Color.White
            Me.txtComputerId.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtComputerId.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtComputerId.Margin = New System.Windows.Forms.Padding(0, 6, 0, 6)
            Me.txtComputerId.Name = "txtComputerId"
            Me.txtComputerId.ReadOnly = True
            Me.txtComputerId.Size = New System.Drawing.Size(320, 16)
            Me.txtComputerId.TabIndex = 9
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
            'PendingDevicePropertiesDialog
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
            Me.Name = "PendingDevicePropertiesDialog"
            Me.ShowIcon = False
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
            Me.Text = "Properties"
            Me.pnlBody.ResumeLayout(False)
            Me.tabProperties.ResumeLayout(False)
            Me.tpGeneral.ResumeLayout(False)
            Me.tpGeneral.PerformLayout()
            Me.tpApproval.ResumeLayout(False)
            Me.tpApproval.PerformLayout()
            Me.tblGeneral.ResumeLayout(False)
            Me.tblGeneral.PerformLayout()
            Me.tblApproval.ResumeLayout(False)
            Me.tblApproval.PerformLayout()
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
        Friend WithEvents lblRequestId As SdsManager.ThemedLabel
        Friend WithEvents txtRequestId As SdsManager.ThemedTextBox
        Friend WithEvents lblReportedName As SdsManager.ThemedLabel
        Friend WithEvents txtReportedName As SdsManager.ThemedTextBox
        Friend WithEvents lblMacAddress As SdsManager.ThemedLabel
        Friend WithEvents txtMacAddress As SdsManager.ThemedTextBox
        Friend WithEvents lblSmbiosGuid As SdsManager.ThemedLabel
        Friend WithEvents txtSmbiosGuid As SdsManager.ThemedTextBox
        Friend WithEvents lblArchitecture As SdsManager.ThemedLabel
        Friend WithEvents txtArchitecture As SdsManager.ThemedTextBox
        Friend WithEvents lblIpAddress As SdsManager.ThemedLabel
        Friend WithEvents txtIpAddress As SdsManager.ThemedTextBox
        Friend WithEvents lblFirstSeen As SdsManager.ThemedLabel
        Friend WithEvents txtFirstSeen As SdsManager.ThemedTextBox
        Friend WithEvents lblLastSeen As SdsManager.ThemedLabel
        Friend WithEvents txtLastSeen As SdsManager.ThemedTextBox
        Friend WithEvents tpApproval As SdsManager.ThemedTabPage
        Friend WithEvents tblApproval As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents lblStatus As SdsManager.ThemedLabel
        Friend WithEvents txtStatus As SdsManager.ThemedTextBox
        Friend WithEvents lblDecided As SdsManager.ThemedLabel
        Friend WithEvents txtDecided As SdsManager.ThemedTextBox
        Friend WithEvents lblDecidedBy As SdsManager.ThemedLabel
        Friend WithEvents txtDecidedBy As SdsManager.ThemedTextBox
        Friend WithEvents lblMessage As SdsManager.ThemedLabel
        Friend WithEvents txtMessage As SdsManager.ThemedTextBox
        Friend WithEvents lblComputerId As SdsManager.ThemedLabel
        Friend WithEvents txtComputerId As SdsManager.ThemedTextBox
        Friend WithEvents tpAllSettings As SdsManager.ThemedTabPage
        Friend WithEvents pgSettings As System.Windows.Forms.PropertyGrid
        Friend WithEvents pnlJson As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnCopyJson As SdsManager.ThemedButton
        Friend WithEvents pnlButtons As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnClose As SdsManager.ThemedButton

    End Class

End Namespace
