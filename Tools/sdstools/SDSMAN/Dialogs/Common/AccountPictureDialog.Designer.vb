Namespace Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class AccountPictureDialog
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
            Me.chkUpright = New SdsManager.ThemedCheckBox()
            Me.tblZoom = New SdsManager.ThemedTableLayoutPanel()
            Me.lblZoom = New SdsManager.ThemedLabel()
            Me.trkZoom = New SdsManager.ThemedTrackBar()
            Me.picCrop = New SdsManager.Controls.PictureCropper()
            Me.lblLead = New SdsManager.ThemedLabel()
            Me.pnlButtons = New SdsManager.ThemedFlowLayoutPanel()
            Me.btnCancel = New SdsManager.ThemedButton()
            Me.btnOk = New SdsManager.ThemedButton()
            Me.pnlBody.SuspendLayout()
            Me.tblZoom.SuspendLayout()
            CType(Me.trkZoom, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.pnlButtons.SuspendLayout()
            Me.SuspendLayout()
            '
            'pnlBody
            '
            Me.pnlBody.Controls.Add(Me.chkUpright)
            Me.pnlBody.Controls.Add(Me.tblZoom)
            Me.pnlBody.Controls.Add(Me.picCrop)
            Me.pnlBody.Controls.Add(Me.lblLead)
            Me.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlBody.Location = New System.Drawing.Point(0, 0)
            Me.pnlBody.Name = "pnlBody"
            Me.pnlBody.Padding = New System.Windows.Forms.Padding(16, 12, 16, 8)
            Me.pnlBody.Size = New System.Drawing.Size(400, 443)
            Me.pnlBody.TabIndex = 0
            '
            'chkUpright
            '
            Me.chkUpright.AutoSize = True
            Me.chkUpright.Checked = True
            Me.chkUpright.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkUpright.Dock = System.Windows.Forms.DockStyle.Top
            Me.chkUpright.Location = New System.Drawing.Point(16, 410)
            Me.chkUpright.Name = "chkUpright"
            Me.chkUpright.Padding = New System.Windows.Forms.Padding(0, 4, 0, 4)
            Me.chkUpright.Size = New System.Drawing.Size(368, 27)
            Me.chkUpright.TabIndex = 3
            Me.chkUpright.Text = "Turn the photo upright"
            Me.chkUpright.UseVisualStyleBackColor = True
            '
            'tblZoom
            '
            Me.tblZoom.ColumnCount = 2
            Me.tblZoom.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            Me.tblZoom.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tblZoom.Controls.Add(Me.lblZoom, 0, 0)
            Me.tblZoom.Controls.Add(Me.trkZoom, 1, 0)
            Me.tblZoom.Dock = System.Windows.Forms.DockStyle.Top
            Me.tblZoom.Location = New System.Drawing.Point(16, 372)
            Me.tblZoom.Name = "tblZoom"
            Me.tblZoom.Padding = New System.Windows.Forms.Padding(0, 6, 0, 0)
            Me.tblZoom.RowCount = 1
            Me.tblZoom.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tblZoom.Size = New System.Drawing.Size(368, 38)
            Me.tblZoom.TabIndex = 2
            '
            'lblZoom
            '
            Me.lblZoom.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblZoom.AutoSize = True
            Me.lblZoom.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblZoom.Margin = New System.Windows.Forms.Padding(0, 0, 6, 0)
            Me.lblZoom.Name = "lblZoom"
            Me.lblZoom.Size = New System.Drawing.Size(39, 15)
            Me.lblZoom.TabIndex = 0
            Me.lblZoom.Text = "Zoom"
            '
            'trkZoom
            '
            Me.trkZoom.AutoSize = False
            Me.trkZoom.Dock = System.Windows.Forms.DockStyle.Fill
            Me.trkZoom.LargeChange = 50
            Me.trkZoom.Margin = New System.Windows.Forms.Padding(0)
            Me.trkZoom.Maximum = 500
            Me.trkZoom.Minimum = 100
            Me.trkZoom.Name = "trkZoom"
            Me.trkZoom.Size = New System.Drawing.Size(323, 32)
            Me.trkZoom.SmallChange = 10
            Me.trkZoom.TabIndex = 1
            Me.trkZoom.TickStyle = System.Windows.Forms.TickStyle.None
            Me.trkZoom.Value = 100
            '
            'picCrop
            '
            Me.picCrop.Dock = System.Windows.Forms.DockStyle.Top
            Me.picCrop.Location = New System.Drawing.Point(16, 52)
            Me.picCrop.Name = "picCrop"
            Me.picCrop.Size = New System.Drawing.Size(368, 320)
            Me.picCrop.TabIndex = 1
            '
            'lblLead
            '
            Me.lblLead.AutoSize = True
            Me.lblLead.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblLead.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblLead.Location = New System.Drawing.Point(16, 12)
            Me.lblLead.MaximumSize = New System.Drawing.Size(368, 0)
            Me.lblLead.Name = "lblLead"
            Me.lblLead.Padding = New System.Windows.Forms.Padding(0, 0, 0, 10)
            Me.lblLead.Size = New System.Drawing.Size(368, 40)
            Me.lblLead.TabIndex = 0
            Me.lblLead.Text = "Drag the picture to move it. Use the slider or the mouse wheel to zoom in or out."
            '
            'pnlButtons
            '
            Me.pnlButtons.AutoSize = True
            Me.pnlButtons.BackColor = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(249, Byte), Integer))
            Me.pnlButtons.Controls.Add(Me.btnCancel)
            Me.pnlButtons.Controls.Add(Me.btnOk)
            Me.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.pnlButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
            Me.pnlButtons.Location = New System.Drawing.Point(0, 443)
            Me.pnlButtons.Name = "pnlButtons"
            Me.pnlButtons.Padding = New System.Windows.Forms.Padding(12, 8, 12, 12)
            Me.pnlButtons.Size = New System.Drawing.Size(400, 54)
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
            Me.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK
            Me.btnOk.MinimumSize = New System.Drawing.Size(88, 28)
            Me.btnOk.Name = "btnOk"
            Me.btnOk.Size = New System.Drawing.Size(88, 28)
            Me.btnOk.TabIndex = 0
            Me.btnOk.Text = "Use picture"
            Me.btnOk.UseVisualStyleBackColor = True
            '
            'AccountPictureDialog
            '
            Me.AcceptButton = Me.btnOk
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.BackColor = System.Drawing.Color.White
            Me.CancelButton = Me.btnCancel
            Me.ClientSize = New System.Drawing.Size(400, 497)
            Me.Controls.Add(Me.pnlBody)
            Me.Controls.Add(Me.pnlButtons)
            Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "AccountPictureDialog"
            Me.ShowIcon = False
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
            Me.Text = "Adjust picture"
            Me.pnlBody.ResumeLayout(False)
            Me.pnlBody.PerformLayout()
            Me.tblZoom.ResumeLayout(False)
            Me.tblZoom.PerformLayout()
            CType(Me.trkZoom, System.ComponentModel.ISupportInitialize).EndInit()
            Me.pnlButtons.ResumeLayout(False)
            Me.pnlButtons.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents pnlBody As SdsManager.ThemedPanel
        Friend WithEvents chkUpright As SdsManager.ThemedCheckBox
        Friend WithEvents tblZoom As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents lblZoom As SdsManager.ThemedLabel
        Friend WithEvents trkZoom As SdsManager.ThemedTrackBar
        Friend WithEvents picCrop As SdsManager.Controls.PictureCropper
        Friend WithEvents lblLead As SdsManager.ThemedLabel
        Friend WithEvents pnlButtons As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnCancel As SdsManager.ThemedButton
        Friend WithEvents btnOk As SdsManager.ThemedButton

    End Class

End Namespace
