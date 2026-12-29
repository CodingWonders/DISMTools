Namespace Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class DriverGroupEditDialog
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
            Me.lblName = New SdsManager.ThemedLabel()
            Me.txtName = New SdsManager.ThemedTextBox()
            Me.lblDescription = New SdsManager.ThemedLabel()
            Me.txtDescription = New SdsManager.ThemedTextBox()
            Me.lblApplicability = New SdsManager.ThemedLabel()
            Me.cboApplicability = New SdsManager.ThemedComboBox()
            Me.chkEnabled = New SdsManager.ThemedCheckBox()
            Me.lblFilters = New SdsManager.ThemedLabel()
            Me.grdFilters = New System.Windows.Forms.DataGridView()
            Me.colType = New System.Windows.Forms.DataGridViewComboBoxColumn()
            Me.colPolicy = New System.Windows.Forms.DataGridViewComboBoxColumn()
            Me.colValues = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.pnlFiltersButtons = New SdsManager.ThemedFlowLayoutPanel()
            Me.btnAddFilter = New SdsManager.ThemedButton()
            Me.btnRemoveFilter = New SdsManager.ThemedButton()
            Me.lblError = New SdsManager.ThemedLabel()
            Me.pnlButtons = New SdsManager.ThemedFlowLayoutPanel()
            Me.btnCancel = New SdsManager.ThemedButton()
            Me.btnOk = New SdsManager.ThemedButton()
            Me.pnlBody.SuspendLayout()
            Me.tblFields.SuspendLayout()
            Me.pnlFiltersButtons.SuspendLayout()
            Me.pnlButtons.SuspendLayout()
            CType(Me.grdFilters, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'pnlBody
            '
            Me.pnlBody.AutoScroll = True
            Me.pnlBody.Controls.Add(Me.pnlFiltersButtons)
            Me.pnlBody.Controls.Add(Me.grdFilters)
            Me.pnlBody.Controls.Add(Me.lblFilters)
            Me.pnlBody.Controls.Add(Me.tblFields)
            Me.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlBody.Location = New System.Drawing.Point(0, 0)
            Me.pnlBody.Name = "pnlBody"
            Me.pnlBody.Padding = New System.Windows.Forms.Padding(16, 12, 16, 4)
            Me.pnlBody.Size = New System.Drawing.Size(780, 332)
            Me.pnlBody.TabIndex = 0
            '
            'lblName
            '
            Me.lblName.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblName.AutoSize = True
            Me.lblName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblName.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblName.Name = "lblName"
            Me.lblName.Size = New System.Drawing.Size(28, 15)
            Me.lblName.TabIndex = 0
            Me.lblName.Text = "Name"
            '
            'txtName
            '
            Me.txtName.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                        Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtName.Margin = New System.Windows.Forms.Padding(3, 2, 9, 4)
            Me.txtName.Name = "txtName"
            Me.txtName.Size = New System.Drawing.Size(362, 23)
            Me.txtName.TabIndex = 1
            '
            'lblDescription
            '
            Me.lblDescription.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblDescription.AutoSize = True
            Me.lblDescription.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblDescription.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblDescription.Name = "lblDescription"
            Me.lblDescription.Size = New System.Drawing.Size(77, 15)
            Me.lblDescription.TabIndex = 2
            Me.lblDescription.Text = "Description"
            '
            'txtDescription
            '
            Me.txtDescription.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                        Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtDescription.Margin = New System.Windows.Forms.Padding(3, 2, 3, 4)
            Me.txtDescription.Name = "txtDescription"
            Me.txtDescription.Size = New System.Drawing.Size(368, 23)
            Me.txtDescription.TabIndex = 3
            '
            'lblApplicability
            '
            Me.lblApplicability.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblApplicability.AutoSize = True
            Me.lblApplicability.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblApplicability.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblApplicability.Name = "lblApplicability"
            Me.lblApplicability.Size = New System.Drawing.Size(91, 15)
            Me.lblApplicability.TabIndex = 4
            Me.lblApplicability.Text = "Applies to"
            '
            'cboApplicability
            '
            Me.cboApplicability.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                        Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cboApplicability.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboApplicability.FormattingEnabled = True
            Me.cboApplicability.Margin = New System.Windows.Forms.Padding(3, 2, 9, 4)
            Me.cboApplicability.Name = "cboApplicability"
            Me.cboApplicability.Size = New System.Drawing.Size(362, 23)
            Me.cboApplicability.TabIndex = 5
            '
            'chkEnabled
            '
            Me.chkEnabled.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                        Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.chkEnabled.AutoSize = True
            Me.chkEnabled.Margin = New System.Windows.Forms.Padding(3, 2, 3, 4)
            Me.chkEnabled.Name = "chkEnabled"
            Me.chkEnabled.Size = New System.Drawing.Size(368, 23)
            Me.chkEnabled.TabIndex = 6
            Me.chkEnabled.Text = "Enabled"
            Me.chkEnabled.UseVisualStyleBackColor = True
            '
            'tblFields
            '
            Me.tblFields.AutoSize = True
            Me.tblFields.ColumnCount = 2
            Me.tblFields.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
            Me.tblFields.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
            Me.tblFields.Controls.Add(Me.lblName, 0, 0)
            Me.tblFields.Controls.Add(Me.txtName, 0, 1)
            Me.tblFields.Controls.Add(Me.lblDescription, 1, 0)
            Me.tblFields.Controls.Add(Me.txtDescription, 1, 1)
            Me.tblFields.Controls.Add(Me.lblApplicability, 0, 2)
            Me.tblFields.Controls.Add(Me.cboApplicability, 0, 3)
            Me.tblFields.Controls.Add(Me.chkEnabled, 1, 3)
            Me.tblFields.Dock = System.Windows.Forms.DockStyle.Top
            Me.tblFields.Margin = New System.Windows.Forms.Padding(0)
            Me.tblFields.Name = "tblFields"
            Me.tblFields.RowCount = 4
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.Size = New System.Drawing.Size(748, 100)
            Me.tblFields.TabIndex = 7
            '
            'lblFilters
            '
            Me.lblFilters.AutoSize = True
            Me.lblFilters.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblFilters.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblFilters.MaximumSize = New System.Drawing.Size(748, 0)
            Me.lblFilters.Name = "lblFilters"
            Me.lblFilters.Padding = New System.Windows.Forms.Padding(0, 8, 0, 3)
            Me.lblFilters.Size = New System.Drawing.Size(748, 25)
            Me.lblFilters.TabIndex = 8
            Me.lblFilters.Text = "The client must match every filter. Separate values with commas."
            '
            'colType
            '
            Me.colType.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.colType.FillWeight = 70.0!
            Me.colType.HeaderText = "Type"
            Me.colType.Name = "colType"
            '
            'colPolicy
            '
            Me.colPolicy.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.colPolicy.FillWeight = 50.0!
            Me.colPolicy.HeaderText = "Policy"
            Me.colPolicy.Name = "colPolicy"
            '
            'colValues
            '
            Me.colValues.FillWeight = 140.0!
            Me.colValues.HeaderText = "Values"
            Me.colValues.Name = "colValues"
            Me.colValues.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            '
            'grdFilters
            '
            Me.grdFilters.AllowUserToAddRows = False
            Me.grdFilters.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
            Me.grdFilters.BackgroundColor = System.Drawing.Color.White
            Me.grdFilters.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
            Me.grdFilters.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colType, Me.colPolicy, Me.colValues})
            Me.grdFilters.Dock = System.Windows.Forms.DockStyle.Top
            Me.grdFilters.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter
            Me.grdFilters.Name = "grdFilters"
            Me.grdFilters.RowHeadersVisible = False
            Me.grdFilters.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
            Me.grdFilters.Size = New System.Drawing.Size(748, 150)
            Me.grdFilters.TabIndex = 9
            '
            'pnlFiltersButtons
            '
            Me.pnlFiltersButtons.AutoSize = True
            Me.pnlFiltersButtons.Controls.Add(Me.btnAddFilter)
            Me.pnlFiltersButtons.Controls.Add(Me.btnRemoveFilter)
            Me.pnlFiltersButtons.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlFiltersButtons.Name = "pnlFiltersButtons"
            Me.pnlFiltersButtons.Padding = New System.Windows.Forms.Padding(0, 4, 0, 4)
            Me.pnlFiltersButtons.Size = New System.Drawing.Size(748, 41)
            Me.pnlFiltersButtons.TabIndex = 10
            '
            'btnAddFilter
            '
            Me.btnAddFilter.AutoSize = True
            Me.btnAddFilter.Name = "btnAddFilter"
            Me.btnAddFilter.Size = New System.Drawing.Size(75, 27)
            Me.btnAddFilter.TabIndex = 11
            Me.btnAddFilter.Text = "Add"
            Me.btnAddFilter.UseVisualStyleBackColor = True
            '
            'btnRemoveFilter
            '
            Me.btnRemoveFilter.AutoSize = True
            Me.btnRemoveFilter.Name = "btnRemoveFilter"
            Me.btnRemoveFilter.Size = New System.Drawing.Size(75, 27)
            Me.btnRemoveFilter.TabIndex = 12
            Me.btnRemoveFilter.Text = "Remove"
            Me.btnRemoveFilter.UseVisualStyleBackColor = True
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
            Me.pnlButtons.Location = New System.Drawing.Point(0, 332)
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
            Me.btnOk.Text = "Save"
            Me.btnOk.UseVisualStyleBackColor = True
            '
            'DriverGroupEditDialog
            '
            Me.AcceptButton = Me.btnOk
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.BackColor = System.Drawing.Color.White
            Me.CancelButton = Me.btnCancel
            Me.ClientSize = New System.Drawing.Size(780, 386)
            Me.Controls.Add(Me.pnlBody)
            Me.Controls.Add(Me.lblError)
            Me.Controls.Add(Me.pnlButtons)
            Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "DriverGroupEditDialog"
            Me.ShowIcon = False
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
            Me.Text = "New driver group"
            CType(Me.grdFilters, System.ComponentModel.ISupportInitialize).EndInit()
            Me.pnlBody.ResumeLayout(False)
            Me.pnlBody.PerformLayout()
            Me.tblFields.ResumeLayout(False)
            Me.tblFields.PerformLayout()
            Me.pnlFiltersButtons.ResumeLayout(False)
            Me.pnlFiltersButtons.PerformLayout()
            Me.pnlButtons.ResumeLayout(False)
            Me.pnlButtons.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents pnlBody As SdsManager.ThemedPanel
        Friend WithEvents tblFields As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents lblName As SdsManager.ThemedLabel
        Friend WithEvents txtName As SdsManager.ThemedTextBox
        Friend WithEvents lblDescription As SdsManager.ThemedLabel
        Friend WithEvents txtDescription As SdsManager.ThemedTextBox
        Friend WithEvents lblApplicability As SdsManager.ThemedLabel
        Friend WithEvents cboApplicability As SdsManager.ThemedComboBox
        Friend WithEvents chkEnabled As SdsManager.ThemedCheckBox
        Friend WithEvents lblFilters As SdsManager.ThemedLabel
        Friend WithEvents grdFilters As System.Windows.Forms.DataGridView
        Friend WithEvents colType As System.Windows.Forms.DataGridViewComboBoxColumn
        Friend WithEvents colPolicy As System.Windows.Forms.DataGridViewComboBoxColumn
        Friend WithEvents colValues As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents pnlFiltersButtons As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnAddFilter As SdsManager.ThemedButton
        Friend WithEvents btnRemoveFilter As SdsManager.ThemedButton
        Friend WithEvents lblError As SdsManager.ThemedLabel
        Friend WithEvents pnlButtons As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnCancel As SdsManager.ThemedButton
        Friend WithEvents btnOk As SdsManager.ThemedButton

    End Class

End Namespace
