Namespace Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class AclEditorDialog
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
            Me.pnlEntriesButtons = New SdsManager.ThemedFlowLayoutPanel()
            Me.btnAddEntry = New SdsManager.ThemedButton()
            Me.btnRemoveEntry = New SdsManager.ThemedButton()
            Me.grdEntries = New System.Windows.Forms.DataGridView()
            Me.colIdentity = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colAccess = New System.Windows.Forms.DataGridViewComboBoxColumn()
            Me.colType = New System.Windows.Forms.DataGridViewComboBoxColumn()
            Me.lblEntries = New SdsManager.ThemedLabel()
            Me.tblFields = New SdsManager.ThemedTableLayoutPanel()
            Me.chkInheritFromParent = New SdsManager.ThemedCheckBox()
            Me.lblInherited = New SdsManager.ThemedLabel()
            Me.txtInherited = New SdsManager.ThemedTextBox()
            Me.lblError = New SdsManager.ThemedLabel()
            Me.pnlButtons = New SdsManager.ThemedFlowLayoutPanel()
            Me.btnCancel = New SdsManager.ThemedButton()
            Me.btnOk = New SdsManager.ThemedButton()
            Me.pnlBody.SuspendLayout()
            Me.pnlEntriesButtons.SuspendLayout()
            CType(Me.grdEntries, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tblFields.SuspendLayout()
            Me.pnlButtons.SuspendLayout()
            Me.SuspendLayout()
            '
            'pnlBody
            '
            Me.pnlBody.AutoScroll = True
            Me.pnlBody.Controls.Add(Me.pnlEntriesButtons)
            Me.pnlBody.Controls.Add(Me.grdEntries)
            Me.pnlBody.Controls.Add(Me.lblEntries)
            Me.pnlBody.Controls.Add(Me.tblFields)
            Me.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlBody.Location = New System.Drawing.Point(0, 0)
            Me.pnlBody.Name = "pnlBody"
            Me.pnlBody.Padding = New System.Windows.Forms.Padding(16, 12, 16, 4)
            Me.pnlBody.Size = New System.Drawing.Size(780, 354)
            Me.pnlBody.TabIndex = 0
            '
            'pnlEntriesButtons
            '
            Me.pnlEntriesButtons.AutoSize = True
            Me.pnlEntriesButtons.Controls.Add(Me.btnAddEntry)
            Me.pnlEntriesButtons.Controls.Add(Me.btnRemoveEntry)
            Me.pnlEntriesButtons.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlEntriesButtons.Location = New System.Drawing.Point(16, 312)
            Me.pnlEntriesButtons.Name = "pnlEntriesButtons"
            Me.pnlEntriesButtons.Padding = New System.Windows.Forms.Padding(0, 4, 0, 4)
            Me.pnlEntriesButtons.Size = New System.Drawing.Size(748, 41)
            Me.pnlEntriesButtons.TabIndex = 6
            '
            'btnAddEntry
            '
            Me.btnAddEntry.AutoSize = True
            Me.btnAddEntry.Location = New System.Drawing.Point(3, 7)
            Me.btnAddEntry.Name = "btnAddEntry"
            Me.btnAddEntry.Size = New System.Drawing.Size(75, 27)
            Me.btnAddEntry.TabIndex = 7
            Me.btnAddEntry.Text = "Add"
            Me.btnAddEntry.UseVisualStyleBackColor = True
            '
            'btnRemoveEntry
            '
            Me.btnRemoveEntry.AutoSize = True
            Me.btnRemoveEntry.Location = New System.Drawing.Point(84, 7)
            Me.btnRemoveEntry.Name = "btnRemoveEntry"
            Me.btnRemoveEntry.Size = New System.Drawing.Size(75, 27)
            Me.btnRemoveEntry.TabIndex = 8
            Me.btnRemoveEntry.Text = "Remove"
            Me.btnRemoveEntry.UseVisualStyleBackColor = True
            '
            'grdEntries
            '
            Me.grdEntries.AllowUserToAddRows = False
            Me.grdEntries.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
            Me.grdEntries.BackgroundColor = System.Drawing.Color.White
            Me.grdEntries.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
            Me.grdEntries.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colIdentity, Me.colAccess, Me.colType})
            Me.grdEntries.Dock = System.Windows.Forms.DockStyle.Top
            Me.grdEntries.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter
            Me.grdEntries.Location = New System.Drawing.Point(16, 162)
            Me.grdEntries.Name = "grdEntries"
            Me.grdEntries.RowHeadersVisible = False
            Me.grdEntries.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
            Me.grdEntries.Size = New System.Drawing.Size(748, 150)
            Me.grdEntries.TabIndex = 5
            '
            'colIdentity
            '
            Me.colIdentity.FillWeight = 200.0!
            Me.colIdentity.HeaderText = "Identity (DOMAIN\name or S-1-...)"
            Me.colIdentity.Name = "colIdentity"
            Me.colIdentity.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
            '
            'colAccess
            '
            Me.colAccess.FillWeight = 60.0!
            Me.colAccess.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.colAccess.HeaderText = "Access"
            Me.colAccess.Name = "colAccess"
            '
            'colType
            '
            Me.colType.FillWeight = 60.0!
            Me.colType.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.colType.HeaderText = "Type"
            Me.colType.Name = "colType"
            '
            'lblEntries
            '
            Me.lblEntries.AutoSize = True
            Me.lblEntries.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblEntries.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblEntries.Location = New System.Drawing.Point(16, 136)
            Me.lblEntries.MaximumSize = New System.Drawing.Size(748, 0)
            Me.lblEntries.Name = "lblEntries"
            Me.lblEntries.Padding = New System.Windows.Forms.Padding(0, 8, 0, 3)
            Me.lblEntries.Size = New System.Drawing.Size(580, 26)
            Me.lblEntries.TabIndex = 4
            Me.lblEntries.Text = "Explicit entries. For image files they are the WDS user filter: only accounts tha" & _
        "t can read the file see the image."
            '
            'tblFields
            '
            Me.tblFields.AutoSize = True
            Me.tblFields.ColumnCount = 2
            Me.tblFields.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
            Me.tblFields.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
            Me.tblFields.Controls.Add(Me.chkInheritFromParent, 0, 1)
            Me.tblFields.Controls.Add(Me.lblInherited, 0, 2)
            Me.tblFields.Controls.Add(Me.txtInherited, 0, 3)
            Me.tblFields.Dock = System.Windows.Forms.DockStyle.Top
            Me.tblFields.Location = New System.Drawing.Point(16, 12)
            Me.tblFields.Margin = New System.Windows.Forms.Padding(0)
            Me.tblFields.Name = "tblFields"
            Me.tblFields.RowCount = 4
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblFields.Size = New System.Drawing.Size(748, 124)
            Me.tblFields.TabIndex = 3
            '
            'chkInheritFromParent
            '
            Me.chkInheritFromParent.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.chkInheritFromParent.AutoSize = True
            Me.tblFields.SetColumnSpan(Me.chkInheritFromParent, 2)
            Me.chkInheritFromParent.Location = New System.Drawing.Point(3, 2)
            Me.chkInheritFromParent.Margin = New System.Windows.Forms.Padding(3, 2, 3, 4)
            Me.chkInheritFromParent.Name = "chkInheritFromParent"
            Me.chkInheritFromParent.Size = New System.Drawing.Size(742, 19)
            Me.chkInheritFromParent.TabIndex = 0
            Me.chkInheritFromParent.Text = "Inherit permissions from the parent folder"
            Me.chkInheritFromParent.UseVisualStyleBackColor = True
            '
            'lblInherited
            '
            Me.lblInherited.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblInherited.AutoSize = True
            Me.tblFields.SetColumnSpan(Me.lblInherited, 2)
            Me.lblInherited.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblInherited.Location = New System.Drawing.Point(3, 31)
            Me.lblInherited.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblInherited.Name = "lblInherited"
            Me.lblInherited.Size = New System.Drawing.Size(152, 15)
            Me.lblInherited.TabIndex = 1
            Me.lblInherited.Text = "Inherited entries (read only)"
            '
            'txtInherited
            '
            Me.txtInherited.AcceptsReturn = True
            Me.txtInherited.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.tblFields.SetColumnSpan(Me.txtInherited, 2)
            Me.txtInherited.Font = New System.Drawing.Font("Consolas", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtInherited.Location = New System.Drawing.Point(3, 48)
            Me.txtInherited.Margin = New System.Windows.Forms.Padding(3, 2, 3, 4)
            Me.txtInherited.Multiline = True
            Me.txtInherited.Name = "txtInherited"
            Me.txtInherited.ReadOnly = True
            Me.txtInherited.ScrollBars = System.Windows.Forms.ScrollBars.Both
            Me.txtInherited.Size = New System.Drawing.Size(742, 72)
            Me.txtInherited.TabIndex = 2
            Me.txtInherited.WordWrap = False
            '
            'lblError
            '
            Me.lblError.AutoSize = True
            Me.lblError.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.lblError.ForeColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(28, Byte), Integer))
            Me.lblError.Location = New System.Drawing.Point(0, 354)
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
            Me.pnlButtons.Location = New System.Drawing.Point(0, 381)
            Me.pnlButtons.Name = "pnlButtons"
            Me.pnlButtons.Padding = New System.Windows.Forms.Padding(12, 8, 12, 12)
            Me.pnlButtons.Size = New System.Drawing.Size(780, 54)
            Me.pnlButtons.TabIndex = 2
            '
            'btnCancel
            '
            Me.btnCancel.AutoSize = True
            Me.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
            Me.btnCancel.Location = New System.Drawing.Point(665, 11)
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
            Me.btnOk.Location = New System.Drawing.Point(571, 11)
            Me.btnOk.MinimumSize = New System.Drawing.Size(88, 28)
            Me.btnOk.Name = "btnOk"
            Me.btnOk.Size = New System.Drawing.Size(88, 28)
            Me.btnOk.TabIndex = 0
            Me.btnOk.Text = "Save"
            Me.btnOk.UseVisualStyleBackColor = True
            '
            'AclEditorDialog
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.BackColor = System.Drawing.Color.White
            Me.CancelButton = Me.btnCancel
            Me.ClientSize = New System.Drawing.Size(780, 435)
            Me.Controls.Add(Me.pnlBody)
            Me.Controls.Add(Me.lblError)
            Me.Controls.Add(Me.pnlButtons)
            Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "AclEditorDialog"
            Me.ShowIcon = False
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
            Me.Text = "Permissions"
            Me.pnlBody.ResumeLayout(False)
            Me.pnlBody.PerformLayout()
            Me.pnlEntriesButtons.ResumeLayout(False)
            Me.pnlEntriesButtons.PerformLayout()
            CType(Me.grdEntries, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tblFields.ResumeLayout(False)
            Me.tblFields.PerformLayout()
            Me.pnlButtons.ResumeLayout(False)
            Me.pnlButtons.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents pnlBody As SdsManager.ThemedPanel
        Friend WithEvents tblFields As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents chkInheritFromParent As SdsManager.ThemedCheckBox
        Friend WithEvents lblInherited As SdsManager.ThemedLabel
        Friend WithEvents txtInherited As SdsManager.ThemedTextBox
        Friend WithEvents lblEntries As SdsManager.ThemedLabel
        Friend WithEvents grdEntries As System.Windows.Forms.DataGridView
        Friend WithEvents colIdentity As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colAccess As System.Windows.Forms.DataGridViewComboBoxColumn
        Friend WithEvents colType As System.Windows.Forms.DataGridViewComboBoxColumn
        Friend WithEvents pnlEntriesButtons As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnAddEntry As SdsManager.ThemedButton
        Friend WithEvents btnRemoveEntry As SdsManager.ThemedButton
        Friend WithEvents lblError As SdsManager.ThemedLabel
        Friend WithEvents pnlButtons As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnCancel As SdsManager.ThemedButton
        Friend WithEvents btnOk As SdsManager.ThemedButton

    End Class

End Namespace
