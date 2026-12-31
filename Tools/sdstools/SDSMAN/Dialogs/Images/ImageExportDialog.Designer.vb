Namespace Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class ImageExportDialog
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
            Me.rbDownload = New SdsManager.ThemedRadioButton()
            Me.rbServer = New SdsManager.ThemedRadioButton()
            Me.txtDestinationPath = New SdsManager.ThemedTextBox()
            Me.chkAppend = New SdsManager.ThemedCheckBox()
            Me.lblExportName = New SdsManager.ThemedLabel()
            Me.txtExportName = New SdsManager.ThemedTextBox()
            Me.lblExportDescription = New SdsManager.ThemedLabel()
            Me.txtExportDescription = New SdsManager.ThemedTextBox()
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
            Me.pnlBody.Size = New System.Drawing.Size(780, 166)
            Me.pnlBody.TabIndex = 0
            '
            'rbDownload
            '
            Me.rbDownload.AutoSize = True
            Me.rbDownload.Margin = New System.Windows.Forms.Padding(3, 4, 3, 2)
            Me.rbDownload.Name = "rbDownload"
            Me.rbDownload.Size = New System.Drawing.Size(180, 19)
            Me.rbDownload.TabIndex = 0
            Me.rbDownload.TabStop = True
            Me.rbDownload.Text = "Download it to this computer"
            Me.rbDownload.UseVisualStyleBackColor = True
            '
            'rbServer
            '
            Me.rbServer.AutoSize = True
            Me.rbServer.Margin = New System.Windows.Forms.Padding(3, 4, 3, 2)
            Me.rbServer.Name = "rbServer"
            Me.rbServer.Size = New System.Drawing.Size(180, 19)
            Me.rbServer.TabIndex = 1
            Me.rbServer.TabStop = True
            Me.rbServer.Text = "Save it on the server"
            Me.rbServer.UseVisualStyleBackColor = True
            '
            'txtDestinationPath
            '
            Me.txtDestinationPath.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                        Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtDestinationPath.Margin = New System.Windows.Forms.Padding(22, 2, 3, 4)
            Me.txtDestinationPath.Name = "txtDestinationPath"
            Me.txtDestinationPath.Size = New System.Drawing.Size(742, 23)
            Me.txtDestinationPath.TabIndex = 2
            '
            'chkAppend
            '
            Me.chkAppend.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                        Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.chkAppend.AutoSize = True
            Me.chkAppend.Margin = New System.Windows.Forms.Padding(22, 2, 9, 4)
            Me.chkAppend.Name = "chkAppend"
            Me.chkAppend.Size = New System.Drawing.Size(362, 23)
            Me.chkAppend.TabIndex = 3
            Me.chkAppend.Text = "Add it to the file if it already exists"
            Me.chkAppend.UseVisualStyleBackColor = True
            '
            'lblExportName
            '
            Me.lblExportName.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblExportName.AutoSize = True
            Me.lblExportName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblExportName.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblExportName.Name = "lblExportName"
            Me.lblExportName.Size = New System.Drawing.Size(133, 15)
            Me.lblExportName.TabIndex = 4
            Me.lblExportName.Text = "Exported image name"
            '
            'txtExportName
            '
            Me.txtExportName.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                        Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtExportName.Margin = New System.Windows.Forms.Padding(3, 2, 9, 4)
            Me.txtExportName.Name = "txtExportName"
            Me.txtExportName.Size = New System.Drawing.Size(368, 23)
            Me.txtExportName.TabIndex = 5
            '
            'lblExportDescription
            '
            Me.lblExportDescription.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblExportDescription.AutoSize = True
            Me.lblExportDescription.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblExportDescription.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblExportDescription.Name = "lblExportDescription"
            Me.lblExportDescription.Size = New System.Drawing.Size(140, 15)
            Me.lblExportDescription.TabIndex = 6
            Me.lblExportDescription.Text = "Exported description"
            '
            'txtExportDescription
            '
            Me.txtExportDescription.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                        Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtExportDescription.Margin = New System.Windows.Forms.Padding(3, 2, 3, 4)
            Me.txtExportDescription.Name = "txtExportDescription"
            Me.txtExportDescription.Size = New System.Drawing.Size(362, 23)
            Me.txtExportDescription.TabIndex = 7
            '
            'tblFields
            '
            Me.tblFields.AutoSize = True
            Me.tblFields.ColumnCount = 2
            Me.tblFields.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
            Me.tblFields.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
            Me.tblFields.Controls.Add(Me.rbDownload, 0, 0)
            Me.tblFields.SetColumnSpan(Me.rbDownload, 2)
            Me.tblFields.Controls.Add(Me.rbServer, 0, 1)
            Me.tblFields.SetColumnSpan(Me.rbServer, 2)
            Me.tblFields.Controls.Add(Me.txtDestinationPath, 0, 2)
            Me.tblFields.SetColumnSpan(Me.txtDestinationPath, 2)
            Me.tblFields.Controls.Add(Me.chkAppend, 0, 3)
            Me.tblFields.SetColumnSpan(Me.chkAppend, 2)
            Me.tblFields.Controls.Add(Me.lblExportName, 0, 4)
            Me.tblFields.Controls.Add(Me.txtExportName, 0, 5)
            Me.tblFields.Controls.Add(Me.lblExportDescription, 1, 4)
            Me.tblFields.Controls.Add(Me.txtExportDescription, 1, 5)
            Me.tblFields.Dock = System.Windows.Forms.DockStyle.Top
            Me.tblFields.Margin = New System.Windows.Forms.Padding(0)
            Me.tblFields.Name = "tblFields"
            Me.tblFields.RowCount = 6
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblFields.Size = New System.Drawing.Size(748, 150)
            Me.tblFields.TabIndex = 7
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
            Me.lnkMore.Text = "Change its name or description"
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
            Me.btnOk.Text = "Export"
            Me.btnOk.UseVisualStyleBackColor = True
            '
            'ImageExportDialog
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
            Me.Name = "ImageExportDialog"
            Me.ShowIcon = False
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
            Me.Text = "Export image"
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
        Friend WithEvents rbDownload As SdsManager.ThemedRadioButton
        Friend WithEvents rbServer As SdsManager.ThemedRadioButton
        Friend WithEvents txtDestinationPath As SdsManager.ThemedTextBox
        Friend WithEvents chkAppend As SdsManager.ThemedCheckBox
        Friend WithEvents lblExportName As SdsManager.ThemedLabel
        Friend WithEvents txtExportName As SdsManager.ThemedTextBox
        Friend WithEvents lblExportDescription As SdsManager.ThemedLabel
        Friend WithEvents txtExportDescription As SdsManager.ThemedTextBox
        Friend WithEvents lnkMore As SdsManager.ThemedLinkLabel
        Friend WithEvents lblError As SdsManager.ThemedLabel
        Friend WithEvents pnlButtons As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnCancel As SdsManager.ThemedButton
        Friend WithEvents btnOk As SdsManager.ThemedButton

    End Class

End Namespace
