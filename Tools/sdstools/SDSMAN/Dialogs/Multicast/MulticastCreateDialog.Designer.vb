Namespace Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class MulticastCreateDialog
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
            Me.lblTransmissionName = New SdsManager.ThemedLabel()
            Me.txtTransmissionName = New SdsManager.ThemedTextBox()
            Me.lblInstallImage = New SdsManager.ThemedLabel()
            Me.cboInstallImage = New SdsManager.ThemedComboBox()
            Me.lblTransmissionType = New SdsManager.ThemedLabel()
            Me.cboTransmissionType = New SdsManager.ThemedComboBox()
            Me.lblStartClientThreshold = New SdsManager.ThemedLabel()
            Me.txtStartClientThreshold = New SdsManager.ThemedTextBox()
            Me.lblStartTime = New SdsManager.ThemedLabel()
            Me.dtpStartTime = New SdsManager.ThemedDateTimePicker()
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
            Me.pnlBody.Controls.Add(Me.tblFields)
            Me.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlBody.Location = New System.Drawing.Point(0, 0)
            Me.pnlBody.Name = "pnlBody"
            Me.pnlBody.Padding = New System.Windows.Forms.Padding(16, 12, 16, 4)
            Me.pnlBody.Size = New System.Drawing.Size(540, 166)
            Me.pnlBody.TabIndex = 0
            '
            'lblTransmissionName
            '
            Me.lblTransmissionName.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblTransmissionName.AutoSize = True
            Me.lblTransmissionName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblTransmissionName.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblTransmissionName.Name = "lblTransmissionName"
            Me.lblTransmissionName.Size = New System.Drawing.Size(28, 15)
            Me.lblTransmissionName.TabIndex = 2
            Me.lblTransmissionName.Text = "Name"
            '
            'txtTransmissionName
            '
            Me.txtTransmissionName.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                        Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtTransmissionName.Margin = New System.Windows.Forms.Padding(3, 2, 3, 4)
            Me.txtTransmissionName.Name = "txtTransmissionName"
            Me.txtTransmissionName.Size = New System.Drawing.Size(502, 23)
            Me.txtTransmissionName.TabIndex = 3
            '
            'lblInstallImage
            '
            Me.lblInstallImage.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblInstallImage.AutoSize = True
            Me.lblInstallImage.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblInstallImage.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblInstallImage.Name = "lblInstallImage"
            Me.lblInstallImage.Size = New System.Drawing.Size(91, 15)
            Me.lblInstallImage.TabIndex = 0
            Me.lblInstallImage.Text = "Install image"
            '
            'cboInstallImage
            '
            Me.cboInstallImage.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                        Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cboInstallImage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboInstallImage.FormattingEnabled = True
            Me.cboInstallImage.Margin = New System.Windows.Forms.Padding(3, 2, 3, 4)
            Me.cboInstallImage.Name = "cboInstallImage"
            Me.cboInstallImage.Size = New System.Drawing.Size(242, 23)
            Me.cboInstallImage.TabIndex = 1
            '
            'lblTransmissionType
            '
            Me.lblTransmissionType.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblTransmissionType.AutoSize = True
            Me.lblTransmissionType.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblTransmissionType.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblTransmissionType.Name = "lblTransmissionType"
            Me.lblTransmissionType.Size = New System.Drawing.Size(28, 15)
            Me.lblTransmissionType.TabIndex = 4
            Me.lblTransmissionType.Text = "Start"
            '
            'cboTransmissionType
            '
            Me.cboTransmissionType.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                        Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cboTransmissionType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboTransmissionType.FormattingEnabled = True
            Me.cboTransmissionType.Margin = New System.Windows.Forms.Padding(3, 2, 3, 4)
            Me.cboTransmissionType.Name = "cboTransmissionType"
            Me.cboTransmissionType.Size = New System.Drawing.Size(248, 23)
            Me.cboTransmissionType.TabIndex = 5
            '
            'lblStartClientThreshold
            '
            Me.lblStartClientThreshold.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblStartClientThreshold.AutoSize = True
            Me.lblStartClientThreshold.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblStartClientThreshold.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblStartClientThreshold.Name = "lblStartClientThreshold"
            Me.lblStartClientThreshold.Size = New System.Drawing.Size(248, 15)
            Me.lblStartClientThreshold.TabIndex = 6
            Me.lblStartClientThreshold.Text = "When this many clients wait"
            '
            'txtStartClientThreshold
            '
            Me.txtStartClientThreshold.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                        Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtStartClientThreshold.Margin = New System.Windows.Forms.Padding(3, 2, 9, 4)
            Me.txtStartClientThreshold.Name = "txtStartClientThreshold"
            Me.txtStartClientThreshold.Size = New System.Drawing.Size(242, 23)
            Me.txtStartClientThreshold.TabIndex = 7
            '
            'lblStartTime
            '
            Me.lblStartTime.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblStartTime.AutoSize = True
            Me.lblStartTime.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblStartTime.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblStartTime.Name = "lblStartTime"
            Me.lblStartTime.Size = New System.Drawing.Size(182, 15)
            Me.lblStartTime.TabIndex = 8
            Me.lblStartTime.Text = "At this time"
            '
            'dtpStartTime
            '
            Me.dtpStartTime.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                        Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.dtpStartTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpStartTime.ShowCheckBox = True
            Me.dtpStartTime.Margin = New System.Windows.Forms.Padding(3, 2, 3, 4)
            Me.dtpStartTime.Name = "dtpStartTime"
            Me.dtpStartTime.Size = New System.Drawing.Size(248, 23)
            Me.dtpStartTime.TabIndex = 9
            '
            'tblFields
            '
            Me.tblFields.AutoSize = True
            Me.tblFields.ColumnCount = 2
            Me.tblFields.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
            Me.tblFields.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
            Me.tblFields.Controls.Add(Me.lblTransmissionName, 0, 2)
            Me.tblFields.SetColumnSpan(Me.lblTransmissionName, 2)
            Me.tblFields.Controls.Add(Me.txtTransmissionName, 0, 3)
            Me.tblFields.SetColumnSpan(Me.txtTransmissionName, 2)
            Me.tblFields.Controls.Add(Me.lblInstallImage, 0, 0)
            Me.tblFields.SetColumnSpan(Me.lblInstallImage, 2)
            Me.tblFields.Controls.Add(Me.cboInstallImage, 0, 1)
            Me.tblFields.SetColumnSpan(Me.cboInstallImage, 2)
            Me.tblFields.Controls.Add(Me.lblTransmissionType, 0, 4)
            Me.tblFields.SetColumnSpan(Me.lblTransmissionType, 2)
            Me.tblFields.Controls.Add(Me.cboTransmissionType, 0, 5)
            Me.tblFields.SetColumnSpan(Me.cboTransmissionType, 2)
            Me.tblFields.Controls.Add(Me.lblStartClientThreshold, 0, 6)
            Me.tblFields.Controls.Add(Me.txtStartClientThreshold, 0, 7)
            Me.tblFields.Controls.Add(Me.lblStartTime, 1, 6)
            Me.tblFields.Controls.Add(Me.dtpStartTime, 1, 7)
            Me.tblFields.Dock = System.Windows.Forms.DockStyle.Top
            Me.tblFields.Margin = New System.Windows.Forms.Padding(0)
            Me.tblFields.Name = "tblFields"
            Me.tblFields.RowCount = 8
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.Size = New System.Drawing.Size(508, 150)
            Me.tblFields.TabIndex = 10
            '
            'lblError
            '
            Me.lblError.AutoSize = True
            Me.lblError.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.lblError.ForeColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(28, Byte), Integer))
            Me.lblError.MaximumSize = New System.Drawing.Size(540, 0)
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
            Me.pnlButtons.Location = New System.Drawing.Point(0, 166)
            Me.pnlButtons.Name = "pnlButtons"
            Me.pnlButtons.Padding = New System.Windows.Forms.Padding(12, 8, 12, 12)
            Me.pnlButtons.Size = New System.Drawing.Size(540, 54)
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
            Me.btnOk.Text = "Create"
            Me.btnOk.UseVisualStyleBackColor = True
            '
            'MulticastCreateDialog
            '
            Me.AcceptButton = Me.btnOk
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.BackColor = System.Drawing.Color.White
            Me.CancelButton = Me.btnCancel
            Me.ClientSize = New System.Drawing.Size(540, 220)
            Me.Controls.Add(Me.pnlBody)
            Me.Controls.Add(Me.lblError)
            Me.Controls.Add(Me.pnlButtons)
            Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "MulticastCreateDialog"
            Me.ShowIcon = False
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
            Me.Text = "New multicast transmission"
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
        Friend WithEvents lblTransmissionName As SdsManager.ThemedLabel
        Friend WithEvents txtTransmissionName As SdsManager.ThemedTextBox
        Friend WithEvents lblInstallImage As SdsManager.ThemedLabel
        Friend WithEvents cboInstallImage As SdsManager.ThemedComboBox
        Friend WithEvents lblTransmissionType As SdsManager.ThemedLabel
        Friend WithEvents cboTransmissionType As SdsManager.ThemedComboBox
        Friend WithEvents lblStartClientThreshold As SdsManager.ThemedLabel
        Friend WithEvents txtStartClientThreshold As SdsManager.ThemedTextBox
        Friend WithEvents lblStartTime As SdsManager.ThemedLabel
        Friend WithEvents dtpStartTime As SdsManager.ThemedDateTimePicker
        Friend WithEvents lblError As SdsManager.ThemedLabel
        Friend WithEvents pnlButtons As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnCancel As SdsManager.ThemedButton
        Friend WithEvents btnOk As SdsManager.ThemedButton

    End Class

End Namespace
