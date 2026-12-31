Namespace Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class ImageFilterDialog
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
            Me.lblType = New SdsManager.ThemedLabel()
            Me.cboType = New SdsManager.ThemedComboBox()
            Me.lblOperator = New SdsManager.ThemedLabel()
            Me.cboOperator = New SdsManager.ThemedComboBox()
            Me.lblValue = New SdsManager.ThemedLabel()
            Me.pnlValue = New SdsManager.ThemedPanel()
            Me.txtValue = New SdsManager.ThemedTextBox()
            Me.cboValue = New SdsManager.ThemedComboBox()
            Me.btnAddValue = New SdsManager.ThemedButton()
            Me.lblValues = New SdsManager.ThemedLabel()
            Me.lstValues = New SdsManager.ThemedListBox()
            Me.btnRemoveValue = New SdsManager.ThemedButton()
            Me.lblHint = New SdsManager.ThemedLabel()
            Me.lblError = New SdsManager.ThemedLabel()
            Me.pnlButtons = New SdsManager.ThemedFlowLayoutPanel()
            Me.btnCancel = New SdsManager.ThemedButton()
            Me.btnOk = New SdsManager.ThemedButton()
            Me.pnlBody.SuspendLayout()
            Me.tblFields.SuspendLayout()
            Me.pnlValue.SuspendLayout()
            Me.pnlButtons.SuspendLayout()
            Me.SuspendLayout()
            '
            'pnlBody
            '
            Me.pnlBody.Controls.Add(Me.tblFields)
            Me.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlBody.Location = New System.Drawing.Point(0, 0)
            Me.pnlBody.Name = "pnlBody"
            Me.pnlBody.Padding = New System.Windows.Forms.Padding(16, 14, 16, 4)
            Me.pnlBody.Size = New System.Drawing.Size(420, 352)
            Me.pnlBody.TabIndex = 0
            '
            'tblFields
            '
            Me.tblFields.ColumnCount = 3
            Me.tblFields.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 84.0!))
            Me.tblFields.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tblFields.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.Controls.Add(Me.lblType, 0, 0)
            Me.tblFields.Controls.Add(Me.cboType, 1, 0)
            Me.tblFields.Controls.Add(Me.lblOperator, 0, 1)
            Me.tblFields.Controls.Add(Me.cboOperator, 1, 1)
            Me.tblFields.Controls.Add(Me.lblValue, 0, 2)
            Me.tblFields.Controls.Add(Me.pnlValue, 1, 2)
            Me.tblFields.Controls.Add(Me.btnAddValue, 2, 2)
            Me.tblFields.Controls.Add(Me.lblValues, 0, 3)
            Me.tblFields.Controls.Add(Me.lstValues, 0, 4)
            Me.tblFields.Controls.Add(Me.btnRemoveValue, 2, 4)
            Me.tblFields.Controls.Add(Me.lblHint, 0, 5)
            Me.tblFields.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tblFields.Location = New System.Drawing.Point(16, 14)
            Me.tblFields.Margin = New System.Windows.Forms.Padding(0)
            Me.tblFields.Name = "tblFields"
            Me.tblFields.RowCount = 6
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.Size = New System.Drawing.Size(388, 334)
            Me.tblFields.TabIndex = 0
            '
            'lblType
            '
            Me.lblType.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblType.AutoSize = True
            Me.lblType.Margin = New System.Windows.Forms.Padding(0, 0, 6, 8)
            Me.lblType.Name = "lblType"
            Me.lblType.Size = New System.Drawing.Size(62, 15)
            Me.lblType.TabIndex = 0
            Me.lblType.Text = "Filter &type:"
            '
            'cboType
            '
            Me.cboType.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.tblFields.SetColumnSpan(Me.cboType, 2)
            Me.cboType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboType.Margin = New System.Windows.Forms.Padding(0, 0, 0, 8)
            Me.cboType.Name = "cboType"
            Me.cboType.Size = New System.Drawing.Size(304, 23)
            Me.cboType.TabIndex = 1
            '
            'lblOperator
            '
            Me.lblOperator.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblOperator.AutoSize = True
            Me.lblOperator.Margin = New System.Windows.Forms.Padding(0, 0, 6, 8)
            Me.lblOperator.Name = "lblOperator"
            Me.lblOperator.Size = New System.Drawing.Size(57, 15)
            Me.lblOperator.TabIndex = 2
            Me.lblOperator.Text = "O&perator:"
            '
            'cboOperator
            '
            Me.cboOperator.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.tblFields.SetColumnSpan(Me.cboOperator, 2)
            Me.cboOperator.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboOperator.Margin = New System.Windows.Forms.Padding(0, 0, 0, 8)
            Me.cboOperator.Name = "cboOperator"
            Me.cboOperator.Size = New System.Drawing.Size(304, 23)
            Me.cboOperator.TabIndex = 3
            '
            'lblValue
            '
            Me.lblValue.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblValue.AutoSize = True
            Me.lblValue.Margin = New System.Windows.Forms.Padding(0, 0, 6, 8)
            Me.lblValue.Name = "lblValue"
            Me.lblValue.Size = New System.Drawing.Size(38, 15)
            Me.lblValue.TabIndex = 4
            Me.lblValue.Text = "&Value:"
            '
            'pnlValue
            '
            Me.pnlValue.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.pnlValue.Controls.Add(Me.txtValue)
            Me.pnlValue.Controls.Add(Me.cboValue)
            Me.pnlValue.Margin = New System.Windows.Forms.Padding(0, 0, 6, 8)
            Me.pnlValue.Name = "pnlValue"
            Me.pnlValue.Size = New System.Drawing.Size(218, 23)
            Me.pnlValue.TabIndex = 5
            '
            'txtValue
            '
            Me.txtValue.BackColor = System.Drawing.Color.White
            Me.txtValue.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtValue.Location = New System.Drawing.Point(0, 0)
            Me.txtValue.Name = "txtValue"
            Me.txtValue.Size = New System.Drawing.Size(218, 23)
            Me.txtValue.TabIndex = 0
            '
            'cboValue
            '
            Me.cboValue.Dock = System.Windows.Forms.DockStyle.Fill
            Me.cboValue.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboValue.Location = New System.Drawing.Point(0, 0)
            Me.cboValue.MaxDropDownItems = 16
            Me.cboValue.Name = "cboValue"
            Me.cboValue.Size = New System.Drawing.Size(218, 23)
            Me.cboValue.TabIndex = 1
            Me.cboValue.Visible = False
            '
            'btnAddValue
            '
            Me.btnAddValue.AutoSize = True
            Me.btnAddValue.Margin = New System.Windows.Forms.Padding(0, 0, 0, 8)
            Me.btnAddValue.MinimumSize = New System.Drawing.Size(80, 28)
            Me.btnAddValue.Name = "btnAddValue"
            Me.btnAddValue.Size = New System.Drawing.Size(80, 28)
            Me.btnAddValue.TabIndex = 6
            Me.btnAddValue.Text = "&Add"
            Me.btnAddValue.UseVisualStyleBackColor = True
            '
            'lblValues
            '
            Me.lblValues.AutoSize = True
            Me.tblFields.SetColumnSpan(Me.lblValues, 3)
            Me.lblValues.Margin = New System.Windows.Forms.Padding(0, 4, 0, 4)
            Me.lblValues.Name = "lblValues"
            Me.lblValues.Size = New System.Drawing.Size(240, 15)
            Me.lblValues.TabIndex = 7
            Me.lblValues.Text = "The client's value must be &one of these values:"
            '
            'lstValues
            '
            Me.lstValues.BackColor = System.Drawing.Color.White
            Me.tblFields.SetColumnSpan(Me.lstValues, 2)
            Me.lstValues.Dock = System.Windows.Forms.DockStyle.Fill
            Me.lstValues.IntegralHeight = False
            Me.lstValues.ItemHeight = 15
            Me.lstValues.Margin = New System.Windows.Forms.Padding(0, 0, 6, 0)
            Me.lstValues.Name = "lstValues"
            Me.lstValues.Size = New System.Drawing.Size(302, 150)
            Me.lstValues.TabIndex = 8
            '
            'btnRemoveValue
            '
            Me.btnRemoveValue.Anchor = System.Windows.Forms.AnchorStyles.Top
            Me.btnRemoveValue.AutoSize = True
            Me.btnRemoveValue.Margin = New System.Windows.Forms.Padding(0)
            Me.btnRemoveValue.MinimumSize = New System.Drawing.Size(80, 28)
            Me.btnRemoveValue.Name = "btnRemoveValue"
            Me.btnRemoveValue.Size = New System.Drawing.Size(80, 28)
            Me.btnRemoveValue.TabIndex = 9
            Me.btnRemoveValue.Text = "&Remove"
            Me.btnRemoveValue.UseVisualStyleBackColor = True
            '
            'lblHint
            '
            Me.lblHint.AutoSize = True
            Me.tblFields.SetColumnSpan(Me.lblHint, 3)
            Me.lblHint.Margin = New System.Windows.Forms.Padding(0, 8, 0, 0)
            Me.lblHint.MaximumSize = New System.Drawing.Size(388, 0)
            Me.lblHint.Name = "lblHint"
            Me.lblHint.Size = New System.Drawing.Size(380, 45)
            Me.lblHint.TabIndex = 10
            '
            'lblError
            '
            Me.lblError.AutoSize = True
            Me.lblError.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.lblError.ForeColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(28, Byte), Integer))
            Me.lblError.MaximumSize = New System.Drawing.Size(420, 0)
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
            Me.pnlButtons.Location = New System.Drawing.Point(0, 352)
            Me.pnlButtons.Name = "pnlButtons"
            Me.pnlButtons.Padding = New System.Windows.Forms.Padding(12, 8, 12, 12)
            Me.pnlButtons.Size = New System.Drawing.Size(420, 54)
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
            Me.btnOk.Text = "OK"
            Me.btnOk.UseVisualStyleBackColor = True
            '
            'ImageFilterDialog
            '
            Me.AcceptButton = Me.btnOk
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.BackColor = System.Drawing.Color.White
            Me.CancelButton = Me.btnCancel
            Me.ClientSize = New System.Drawing.Size(420, 406)
            Me.Controls.Add(Me.pnlBody)
            Me.Controls.Add(Me.lblError)
            Me.Controls.Add(Me.pnlButtons)
            Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "ImageFilterDialog"
            Me.ShowIcon = False
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
            Me.Text = "Add Filter"
            Me.pnlBody.ResumeLayout(False)
            Me.pnlValue.ResumeLayout(False)
            Me.pnlValue.PerformLayout()
            Me.tblFields.ResumeLayout(False)
            Me.tblFields.PerformLayout()
            Me.pnlButtons.ResumeLayout(False)
            Me.pnlButtons.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents pnlBody As SdsManager.ThemedPanel
        Friend WithEvents tblFields As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents lblType As SdsManager.ThemedLabel
        Friend WithEvents cboType As SdsManager.ThemedComboBox
        Friend WithEvents lblOperator As SdsManager.ThemedLabel
        Friend WithEvents cboOperator As SdsManager.ThemedComboBox
        Friend WithEvents lblValue As SdsManager.ThemedLabel
        Friend WithEvents pnlValue As SdsManager.ThemedPanel
        Friend WithEvents txtValue As SdsManager.ThemedTextBox
        Friend WithEvents cboValue As SdsManager.ThemedComboBox
        Friend WithEvents btnAddValue As SdsManager.ThemedButton
        Friend WithEvents lblValues As SdsManager.ThemedLabel
        Friend WithEvents lstValues As SdsManager.ThemedListBox
        Friend WithEvents btnRemoveValue As SdsManager.ThemedButton
        Friend WithEvents lblHint As SdsManager.ThemedLabel
        Friend WithEvents lblError As SdsManager.ThemedLabel
        Friend WithEvents pnlButtons As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnCancel As SdsManager.ThemedButton
        Friend WithEvents btnOk As SdsManager.ThemedButton

    End Class

End Namespace
