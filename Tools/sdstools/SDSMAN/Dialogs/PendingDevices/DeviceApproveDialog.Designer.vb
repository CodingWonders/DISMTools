Namespace Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class DeviceApproveDialog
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
            Me.tblFields = New SdsManager.ThemedTableLayoutPanel()
            Me.lblComputerName = New SdsManager.ThemedLabel()
            Me.txtComputerName = New SdsManager.ThemedTextBox()
            Me.lblUser = New SdsManager.ThemedLabel()
            Me.txtUser = New SdsManager.ThemedTextBox()
            Me.lblJoinRights = New SdsManager.ThemedLabel()
            Me.cboJoinRights = New SdsManager.ThemedComboBox()
            Me.lblJoinDomain = New SdsManager.ThemedLabel()
            Me.cboJoinDomain = New SdsManager.ThemedComboBox()
            Me.lblDomain = New SdsManager.ThemedLabel()
            Me.txtDomain = New SdsManager.ThemedTextBox()
            Me.lblOrganizationalUnit = New SdsManager.ThemedLabel()
            Me.txtOrganizationalUnit = New SdsManager.ThemedTextBox()
            Me.lblReferralServer = New SdsManager.ThemedLabel()
            Me.txtReferralServer = New SdsManager.ThemedTextBox()
            Me.lblBootProgram = New SdsManager.ThemedLabel()
            Me.txtBootProgram = New SdsManager.ThemedTextBox()
            Me.lblBootImagePath = New SdsManager.ThemedLabel()
            Me.txtBootImagePath = New SdsManager.ThemedTextBox()
            Me.lblImageGroup = New SdsManager.ThemedLabel()
            Me.txtImageGroup = New SdsManager.ThemedTextBox()
            Me.lblMessage = New SdsManager.ThemedLabel()
            Me.txtMessage = New SdsManager.ThemedTextBox()
            Me.lnkMore = New SdsManager.ThemedLinkLabel()
            Me.lblError = New SdsManager.ThemedLabel()
            Me.pnlButtons = New SdsManager.ThemedFlowLayoutPanel()
            Me.btnCancel = New SdsManager.ThemedButton()
            Me.btnOk = New SdsManager.ThemedButton()
            Me.pnlBody.SuspendLayout()
            Me.tblFields.SuspendLayout()
            Me.pnlButtons.SuspendLayout()
            Me.SuspendLayout()
            '
            'pnlBody
            '
            Me.pnlBody.AutoScroll = True
            Me.pnlBody.Controls.Add(Me.lnkMore)
            Me.pnlBody.Controls.Add(Me.tblFields)
            Me.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlBody.Location = New System.Drawing.Point(0, 0)
            Me.pnlBody.Name = "pnlBody"
            Me.pnlBody.Padding = New System.Windows.Forms.Padding(16, 12, 16, 4)
            Me.pnlBody.Size = New System.Drawing.Size(780, 316)
            Me.pnlBody.TabIndex = 0
            '
            'lblComputerName
            '
            Me.lblComputerName.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblComputerName.AutoSize = True
            Me.lblComputerName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblComputerName.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblComputerName.Name = "lblComputerName"
            Me.lblComputerName.Size = New System.Drawing.Size(91, 15)
            Me.lblComputerName.TabIndex = 0
            Me.lblComputerName.Text = "Computer name"
            '
            'txtComputerName
            '
            Me.txtComputerName.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                        Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtComputerName.Margin = New System.Windows.Forms.Padding(3, 2, 9, 4)
            Me.txtComputerName.Name = "txtComputerName"
            Me.txtComputerName.Size = New System.Drawing.Size(362, 23)
            Me.txtComputerName.TabIndex = 1
            '
            'lblUser
            '
            Me.lblUser.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblUser.AutoSize = True
            Me.lblUser.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblUser.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblUser.Name = "lblUser"
            Me.lblUser.Size = New System.Drawing.Size(203, 15)
            Me.lblUser.TabIndex = 2
            Me.lblUser.Text = "User"
            '
            'txtUser
            '
            Me.txtUser.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                        Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtUser.Margin = New System.Windows.Forms.Padding(3, 2, 3, 4)
            Me.txtUser.Name = "txtUser"
            Me.txtUser.Size = New System.Drawing.Size(368, 23)
            Me.txtUser.TabIndex = 3
            '
            'lblJoinRights
            '
            Me.lblJoinRights.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblJoinRights.AutoSize = True
            Me.lblJoinRights.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblJoinRights.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblJoinRights.Name = "lblJoinRights"
            Me.lblJoinRights.Size = New System.Drawing.Size(77, 15)
            Me.lblJoinRights.TabIndex = 6
            Me.lblJoinRights.Text = "Join rights"
            '
            'cboJoinRights
            '
            Me.cboJoinRights.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                        Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cboJoinRights.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboJoinRights.FormattingEnabled = True
            Me.cboJoinRights.Margin = New System.Windows.Forms.Padding(3, 2, 9, 4)
            Me.cboJoinRights.Name = "cboJoinRights"
            Me.cboJoinRights.Size = New System.Drawing.Size(362, 23)
            Me.cboJoinRights.TabIndex = 7
            '
            'lblJoinDomain
            '
            Me.lblJoinDomain.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblJoinDomain.AutoSize = True
            Me.lblJoinDomain.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblJoinDomain.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblJoinDomain.Name = "lblJoinDomain"
            Me.lblJoinDomain.Size = New System.Drawing.Size(77, 15)
            Me.lblJoinDomain.TabIndex = 8
            Me.lblJoinDomain.Text = "Join domain"
            '
            'cboJoinDomain
            '
            Me.cboJoinDomain.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                        Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cboJoinDomain.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboJoinDomain.FormattingEnabled = True
            Me.cboJoinDomain.Margin = New System.Windows.Forms.Padding(3, 2, 3, 4)
            Me.cboJoinDomain.Name = "cboJoinDomain"
            Me.cboJoinDomain.Size = New System.Drawing.Size(368, 23)
            Me.cboJoinDomain.TabIndex = 9
            '
            'lblDomain
            '
            Me.lblDomain.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblDomain.AutoSize = True
            Me.lblDomain.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblDomain.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblDomain.Name = "lblDomain"
            Me.lblDomain.Size = New System.Drawing.Size(42, 15)
            Me.lblDomain.TabIndex = 10
            Me.lblDomain.Text = "Domain"
            '
            'txtDomain
            '
            Me.txtDomain.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                        Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtDomain.Margin = New System.Windows.Forms.Padding(3, 2, 9, 4)
            Me.txtDomain.Name = "txtDomain"
            Me.txtDomain.Size = New System.Drawing.Size(362, 23)
            Me.txtDomain.TabIndex = 11
            '
            'lblOrganizationalUnit
            '
            Me.lblOrganizationalUnit.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblOrganizationalUnit.AutoSize = True
            Me.lblOrganizationalUnit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblOrganizationalUnit.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblOrganizationalUnit.Name = "lblOrganizationalUnit"
            Me.lblOrganizationalUnit.Size = New System.Drawing.Size(14, 15)
            Me.lblOrganizationalUnit.TabIndex = 12
            Me.lblOrganizationalUnit.Text = "Organizational unit"
            '
            'txtOrganizationalUnit
            '
            Me.txtOrganizationalUnit.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                        Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtOrganizationalUnit.Margin = New System.Windows.Forms.Padding(3, 2, 3, 4)
            Me.txtOrganizationalUnit.Name = "txtOrganizationalUnit"
            Me.txtOrganizationalUnit.Size = New System.Drawing.Size(368, 23)
            Me.txtOrganizationalUnit.TabIndex = 13
            '
            'lblReferralServer
            '
            Me.lblReferralServer.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblReferralServer.AutoSize = True
            Me.lblReferralServer.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblReferralServer.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblReferralServer.Name = "lblReferralServer"
            Me.lblReferralServer.Size = New System.Drawing.Size(105, 15)
            Me.lblReferralServer.TabIndex = 14
            Me.lblReferralServer.Text = "Referral server"
            '
            'txtReferralServer
            '
            Me.txtReferralServer.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                        Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtReferralServer.Margin = New System.Windows.Forms.Padding(3, 2, 9, 4)
            Me.txtReferralServer.Name = "txtReferralServer"
            Me.txtReferralServer.Size = New System.Drawing.Size(362, 23)
            Me.txtReferralServer.TabIndex = 15
            '
            'lblBootProgram
            '
            Me.lblBootProgram.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblBootProgram.AutoSize = True
            Me.lblBootProgram.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblBootProgram.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblBootProgram.Name = "lblBootProgram"
            Me.lblBootProgram.Size = New System.Drawing.Size(84, 15)
            Me.lblBootProgram.TabIndex = 16
            Me.lblBootProgram.Text = "Boot program"
            '
            'txtBootProgram
            '
            Me.txtBootProgram.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                        Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtBootProgram.Margin = New System.Windows.Forms.Padding(3, 2, 3, 4)
            Me.txtBootProgram.Name = "txtBootProgram"
            Me.txtBootProgram.Size = New System.Drawing.Size(368, 23)
            Me.txtBootProgram.TabIndex = 17
            '
            'lblBootImagePath
            '
            Me.lblBootImagePath.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblBootImagePath.AutoSize = True
            Me.lblBootImagePath.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblBootImagePath.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblBootImagePath.Name = "lblBootImagePath"
            Me.lblBootImagePath.Size = New System.Drawing.Size(105, 15)
            Me.lblBootImagePath.TabIndex = 18
            Me.lblBootImagePath.Text = "Boot image path"
            '
            'txtBootImagePath
            '
            Me.txtBootImagePath.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                        Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtBootImagePath.Margin = New System.Windows.Forms.Padding(3, 2, 9, 4)
            Me.txtBootImagePath.Name = "txtBootImagePath"
            Me.txtBootImagePath.Size = New System.Drawing.Size(362, 23)
            Me.txtBootImagePath.TabIndex = 19
            '
            'lblImageGroup
            '
            Me.lblImageGroup.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblImageGroup.AutoSize = True
            Me.lblImageGroup.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblImageGroup.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblImageGroup.Name = "lblImageGroup"
            Me.lblImageGroup.Size = New System.Drawing.Size(161, 15)
            Me.lblImageGroup.TabIndex = 20
            Me.lblImageGroup.Text = "Restrict to image group"
            '
            'txtImageGroup
            '
            Me.txtImageGroup.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                        Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtImageGroup.Margin = New System.Windows.Forms.Padding(3, 2, 3, 4)
            Me.txtImageGroup.Name = "txtImageGroup"
            Me.txtImageGroup.Size = New System.Drawing.Size(368, 23)
            Me.txtImageGroup.TabIndex = 21
            '
            'lblMessage
            '
            Me.lblMessage.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblMessage.AutoSize = True
            Me.lblMessage.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblMessage.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblMessage.Name = "lblMessage"
            Me.lblMessage.Size = New System.Drawing.Size(147, 15)
            Me.lblMessage.TabIndex = 4
            Me.lblMessage.Text = "Message to the client"
            '
            'txtMessage
            '
            Me.txtMessage.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                        Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtMessage.Margin = New System.Windows.Forms.Padding(3, 2, 3, 4)
            Me.txtMessage.Name = "txtMessage"
            Me.txtMessage.Size = New System.Drawing.Size(742, 23)
            Me.txtMessage.TabIndex = 5
            '
            'tblFields
            '
            Me.tblFields.AutoSize = True
            Me.tblFields.ColumnCount = 2
            Me.tblFields.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
            Me.tblFields.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
            Me.tblFields.Controls.Add(Me.lblComputerName, 0, 0)
            Me.tblFields.Controls.Add(Me.txtComputerName, 0, 1)
            Me.tblFields.Controls.Add(Me.lblUser, 1, 0)
            Me.tblFields.Controls.Add(Me.txtUser, 1, 1)
            Me.tblFields.Controls.Add(Me.lblJoinRights, 0, 4)
            Me.tblFields.Controls.Add(Me.cboJoinRights, 0, 5)
            Me.tblFields.Controls.Add(Me.lblJoinDomain, 1, 4)
            Me.tblFields.Controls.Add(Me.cboJoinDomain, 1, 5)
            Me.tblFields.Controls.Add(Me.lblDomain, 0, 6)
            Me.tblFields.Controls.Add(Me.txtDomain, 0, 7)
            Me.tblFields.Controls.Add(Me.lblOrganizationalUnit, 1, 6)
            Me.tblFields.Controls.Add(Me.txtOrganizationalUnit, 1, 7)
            Me.tblFields.Controls.Add(Me.lblReferralServer, 0, 8)
            Me.tblFields.Controls.Add(Me.txtReferralServer, 0, 9)
            Me.tblFields.Controls.Add(Me.lblBootProgram, 1, 8)
            Me.tblFields.Controls.Add(Me.txtBootProgram, 1, 9)
            Me.tblFields.Controls.Add(Me.lblBootImagePath, 0, 10)
            Me.tblFields.Controls.Add(Me.txtBootImagePath, 0, 11)
            Me.tblFields.Controls.Add(Me.lblImageGroup, 1, 10)
            Me.tblFields.Controls.Add(Me.txtImageGroup, 1, 11)
            Me.tblFields.Controls.Add(Me.lblMessage, 0, 2)
            Me.tblFields.SetColumnSpan(Me.lblMessage, 2)
            Me.tblFields.Controls.Add(Me.txtMessage, 0, 3)
            Me.tblFields.SetColumnSpan(Me.txtMessage, 2)
            Me.tblFields.Dock = System.Windows.Forms.DockStyle.Top
            Me.tblFields.Margin = New System.Windows.Forms.Padding(0)
            Me.tblFields.Name = "tblFields"
            Me.tblFields.RowCount = 12
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.Size = New System.Drawing.Size(748, 300)
            Me.tblFields.TabIndex = 22
            '
            'lnkMore
            '
            Me.lnkMore.AutoSize = True
            Me.lnkMore.Dock = System.Windows.Forms.DockStyle.Top
            Me.lnkMore.Name = "lnkMore"
            Me.lnkMore.Padding = New System.Windows.Forms.Padding(0, 8, 0, 4)
            Me.lnkMore.Size = New System.Drawing.Size(77, 27)
            Me.lnkMore.TabIndex = 20
            Me.lnkMore.TabStop = True
            Me.lnkMore.Text = "More options"
            '
            'lblError
            '
            Me.lblError.AutoSize = True
            Me.lblError.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.lblError.ForeColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(28, Byte), Integer))
            Me.lblError.MaximumSize = New System.Drawing.Size(780, 0)
            Me.lblError.Name = "lblError"
            Me.lblError.Padding = New System.Windows.Forms.Padding(16, 4, 16, 8)
            Me.lblError.Size = New System.Drawing.Size(32, 27)
            Me.lblError.TabIndex = 1
            Me.lblError.Visible = False
            '
            'pnlButtons
            '
            Me.pnlButtons.AutoSize = True
            Me.pnlButtons.BackColor = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(249, Byte), Integer))
            Me.pnlButtons.Controls.Add(Me.btnCancel)
            Me.pnlButtons.Controls.Add(Me.btnOk)
            Me.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.pnlButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
            Me.pnlButtons.Location = New System.Drawing.Point(0, 316)
            Me.pnlButtons.Name = "pnlButtons"
            Me.pnlButtons.Padding = New System.Windows.Forms.Padding(12, 8, 12, 12)
            Me.pnlButtons.Size = New System.Drawing.Size(780, 54)
            Me.pnlButtons.TabIndex = 2
            '
            'btnCancel
            '
            Me.btnCancel.AutoSize = True
            Me.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
            Me.btnCancel.MinimumSize = New System.Drawing.Size(88, 28)
            Me.btnCancel.Name = "btnCancel"
            Me.btnCancel.Size = New System.Drawing.Size(88, 28)
            Me.btnCancel.TabIndex = 1
            Me.btnCancel.Text = "Cancel"
            Me.btnCancel.UseVisualStyleBackColor = True
            '
            'btnOk
            '
            Me.btnOk.AutoSize = True
            Me.btnOk.MinimumSize = New System.Drawing.Size(88, 28)
            Me.btnOk.Name = "btnOk"
            Me.btnOk.Size = New System.Drawing.Size(88, 28)
            Me.btnOk.TabIndex = 0
            Me.btnOk.Text = "Approve"
            Me.btnOk.UseVisualStyleBackColor = True
            '
            'DeviceApproveDialog
            '
            Me.AcceptButton = Me.btnOk
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.BackColor = System.Drawing.Color.White
            Me.CancelButton = Me.btnCancel
            Me.ClientSize = New System.Drawing.Size(780, 370)
            Me.Controls.Add(Me.pnlBody)
            Me.Controls.Add(Me.lblError)
            Me.Controls.Add(Me.pnlButtons)
            Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "DeviceApproveDialog"
            Me.ShowIcon = False
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
            Me.Text = "Approve request"
            Me.pnlBody.ResumeLayout(False)
            Me.pnlBody.PerformLayout()
            Me.tblFields.ResumeLayout(False)
            Me.tblFields.PerformLayout()
            Me.pnlButtons.ResumeLayout(False)
            Me.pnlButtons.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents pnlBody As SdsManager.ThemedPanel
        Friend WithEvents tblFields As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents lblComputerName As SdsManager.ThemedLabel
        Friend WithEvents txtComputerName As SdsManager.ThemedTextBox
        Friend WithEvents lblUser As SdsManager.ThemedLabel
        Friend WithEvents txtUser As SdsManager.ThemedTextBox
        Friend WithEvents lblJoinRights As SdsManager.ThemedLabel
        Friend WithEvents cboJoinRights As SdsManager.ThemedComboBox
        Friend WithEvents lblJoinDomain As SdsManager.ThemedLabel
        Friend WithEvents cboJoinDomain As SdsManager.ThemedComboBox
        Friend WithEvents lblDomain As SdsManager.ThemedLabel
        Friend WithEvents txtDomain As SdsManager.ThemedTextBox
        Friend WithEvents lblOrganizationalUnit As SdsManager.ThemedLabel
        Friend WithEvents txtOrganizationalUnit As SdsManager.ThemedTextBox
        Friend WithEvents lblReferralServer As SdsManager.ThemedLabel
        Friend WithEvents txtReferralServer As SdsManager.ThemedTextBox
        Friend WithEvents lblBootProgram As SdsManager.ThemedLabel
        Friend WithEvents txtBootProgram As SdsManager.ThemedTextBox
        Friend WithEvents lblBootImagePath As SdsManager.ThemedLabel
        Friend WithEvents txtBootImagePath As SdsManager.ThemedTextBox
        Friend WithEvents lblImageGroup As SdsManager.ThemedLabel
        Friend WithEvents txtImageGroup As SdsManager.ThemedTextBox
        Friend WithEvents lblMessage As SdsManager.ThemedLabel
        Friend WithEvents txtMessage As SdsManager.ThemedTextBox
        Friend WithEvents lnkMore As SdsManager.ThemedLinkLabel
        Friend WithEvents lblError As SdsManager.ThemedLabel
        Friend WithEvents pnlButtons As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnCancel As SdsManager.ThemedButton
        Friend WithEvents btnOk As SdsManager.ThemedButton

    End Class

End Namespace
