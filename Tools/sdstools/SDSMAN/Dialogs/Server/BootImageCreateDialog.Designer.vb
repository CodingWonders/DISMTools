Namespace Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class BootImageCreateDialog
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
            Me.barProgress = New SdsManager.ThemedProgressBar()
            Me.lblStage = New SdsManager.ThemedLabel()
            Me.chkDrivers = New SdsManager.ThemedCheckBox()
            Me.lblRequirements = New SdsManager.ThemedLabel()
            Me.lblLead = New SdsManager.ThemedLabel()
            Me.lblError = New SdsManager.ThemedLabel()
            Me.pnlButtons = New SdsManager.ThemedFlowLayoutPanel()
            Me.btnCancel = New SdsManager.ThemedButton()
            Me.btnOk = New SdsManager.ThemedButton()
            Me.pnlBody.SuspendLayout()
            Me.pnlButtons.SuspendLayout()
            Me.SuspendLayout()
            '
            'pnlBody
            '
            Me.pnlBody.Controls.Add(Me.barProgress)
            Me.pnlBody.Controls.Add(Me.lblStage)
            Me.pnlBody.Controls.Add(Me.chkDrivers)
            Me.pnlBody.Controls.Add(Me.lblRequirements)
            Me.pnlBody.Controls.Add(Me.lblLead)
            Me.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlBody.Location = New System.Drawing.Point(0, 0)
            Me.pnlBody.Name = "pnlBody"
            Me.pnlBody.Padding = New System.Windows.Forms.Padding(16, 12, 16, 12)
            Me.pnlBody.Size = New System.Drawing.Size(560, 200)
            Me.pnlBody.TabIndex = 0
            '
            'barProgress
            '
            Me.barProgress.Dock = System.Windows.Forms.DockStyle.Top
            Me.barProgress.Name = "barProgress"
            Me.barProgress.Size = New System.Drawing.Size(528, 16)
            Me.barProgress.TabIndex = 6
            Me.barProgress.Visible = False
            '
            'lblStage
            '
            Me.lblStage.AutoSize = True
            Me.lblStage.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblStage.MaximumSize = New System.Drawing.Size(528, 0)
            Me.lblStage.Name = "lblStage"
            Me.lblStage.Padding = New System.Windows.Forms.Padding(0, 10, 0, 6)
            Me.lblStage.Size = New System.Drawing.Size(528, 31)
            Me.lblStage.TabIndex = 5
            Me.lblStage.Visible = False
            '
            'chkDrivers
            '
            Me.chkDrivers.AutoSize = True
            Me.chkDrivers.Dock = System.Windows.Forms.DockStyle.Top
            Me.chkDrivers.Name = "chkDrivers"
            Me.chkDrivers.Padding = New System.Windows.Forms.Padding(0, 0, 0, 0)
            Me.chkDrivers.Size = New System.Drawing.Size(528, 27)
            Me.chkDrivers.TabIndex = 4
            Me.chkDrivers.Text = "Include the storage and network drivers of this computer"
            Me.chkDrivers.UseVisualStyleBackColor = True
            '
            'lblRequirements
            '
            Me.lblRequirements.AutoSize = True
            Me.lblRequirements.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblRequirements.MaximumSize = New System.Drawing.Size(528, 0)
            Me.lblRequirements.Name = "lblRequirements"
            Me.lblRequirements.Padding = New System.Windows.Forms.Padding(0, 0, 0, 14)
            Me.lblRequirements.Size = New System.Drawing.Size(528, 29)
            Me.lblRequirements.TabIndex = 1
            '
            'lblLead
            '
            Me.lblLead.AutoSize = True
            Me.lblLead.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblLead.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblLead.MaximumSize = New System.Drawing.Size(528, 0)
            Me.lblLead.Name = "lblLead"
            Me.lblLead.Padding = New System.Windows.Forms.Padding(0, 0, 0, 10)
            Me.lblLead.Size = New System.Drawing.Size(528, 55)
            Me.lblLead.TabIndex = 0
            '
            'lblError
            '
            Me.lblError.AutoSize = True
            Me.lblError.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.lblError.ForeColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(28, Byte), Integer))
            Me.lblError.MaximumSize = New System.Drawing.Size(560, 0)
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
            Me.pnlButtons.Location = New System.Drawing.Point(0, 200)
            Me.pnlButtons.Name = "pnlButtons"
            Me.pnlButtons.Padding = New System.Windows.Forms.Padding(12, 8, 12, 12)
            Me.pnlButtons.Size = New System.Drawing.Size(560, 54)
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
            'BootImageCreateDialog
            '
            Me.AcceptButton = Me.btnOk
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.BackColor = System.Drawing.Color.White
            Me.CancelButton = Me.btnCancel
            Me.ClientSize = New System.Drawing.Size(560, 254)
            Me.Controls.Add(Me.pnlBody)
            Me.Controls.Add(Me.lblError)
            Me.Controls.Add(Me.pnlButtons)
            Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "BootImageCreateDialog"
            Me.ShowIcon = False
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
            Me.Text = "Create DTPE boot image"
            Me.pnlBody.ResumeLayout(False)
            Me.pnlBody.PerformLayout()
            Me.pnlButtons.ResumeLayout(False)
            Me.pnlButtons.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents pnlBody As SdsManager.ThemedPanel
        Friend WithEvents barProgress As SdsManager.ThemedProgressBar
        Friend WithEvents lblStage As SdsManager.ThemedLabel
        Friend WithEvents chkDrivers As SdsManager.ThemedCheckBox
        Friend WithEvents lblRequirements As SdsManager.ThemedLabel
        Friend WithEvents lblLead As SdsManager.ThemedLabel
        Friend WithEvents lblError As SdsManager.ThemedLabel
        Friend WithEvents pnlButtons As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnCancel As SdsManager.ThemedButton
        Friend WithEvents btnOk As SdsManager.ThemedButton

    End Class

End Namespace
