Namespace Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class JobProgressDialog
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
            Me.lblError = New SdsManager.ThemedLabel()
            Me.barProgress = New SdsManager.ThemedProgressBar()
            Me.lblStatus = New SdsManager.ThemedLabel()
            Me.pnlButtons = New SdsManager.ThemedFlowLayoutPanel()
            Me.btnClose = New SdsManager.ThemedButton()
            Me.pnlBody.SuspendLayout()
            Me.pnlButtons.SuspendLayout()
            Me.SuspendLayout()
            '
            'pnlBody
            '
            Me.pnlBody.Controls.Add(Me.lblError)
            Me.pnlBody.Controls.Add(Me.barProgress)
            Me.pnlBody.Controls.Add(Me.lblStatus)
            Me.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlBody.Location = New System.Drawing.Point(0, 0)
            Me.pnlBody.Name = "pnlBody"
            Me.pnlBody.Padding = New System.Windows.Forms.Padding(16)
            Me.pnlBody.Size = New System.Drawing.Size(460, 99)
            Me.pnlBody.TabIndex = 0
            '
            'lblError
            '
            Me.lblError.AutoSize = True
            Me.lblError.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblError.ForeColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(28, Byte), Integer))
            Me.lblError.Location = New System.Drawing.Point(16, 57)
            Me.lblError.MaximumSize = New System.Drawing.Size(428, 0)
            Me.lblError.Name = "lblError"
            Me.lblError.Padding = New System.Windows.Forms.Padding(0, 8, 0, 0)
            Me.lblError.Size = New System.Drawing.Size(0, 23)
            Me.lblError.TabIndex = 2
            '
            'barProgress
            '
            Me.barProgress.Dock = System.Windows.Forms.DockStyle.Top
            Me.barProgress.Location = New System.Drawing.Point(16, 39)
            Me.barProgress.Name = "barProgress"
            Me.barProgress.Size = New System.Drawing.Size(428, 18)
            Me.barProgress.TabIndex = 1
            '
            'lblStatus
            '
            Me.lblStatus.AutoSize = True
            Me.lblStatus.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblStatus.Location = New System.Drawing.Point(16, 16)
            Me.lblStatus.MaximumSize = New System.Drawing.Size(428, 0)
            Me.lblStatus.Name = "lblStatus"
            Me.lblStatus.Padding = New System.Windows.Forms.Padding(0, 0, 0, 8)
            Me.lblStatus.Size = New System.Drawing.Size(0, 23)
            Me.lblStatus.TabIndex = 0
            '
            'pnlButtons
            '
            Me.pnlButtons.AutoSize = True
            Me.pnlButtons.BackColor = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(249, Byte), Integer))
            Me.pnlButtons.Controls.Add(Me.btnClose)
            Me.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.pnlButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
            Me.pnlButtons.Location = New System.Drawing.Point(0, 99)
            Me.pnlButtons.Name = "pnlButtons"
            Me.pnlButtons.Padding = New System.Windows.Forms.Padding(12, 8, 12, 12)
            Me.pnlButtons.Size = New System.Drawing.Size(460, 51)
            Me.pnlButtons.TabIndex = 1
            '
            'btnClose
            '
            Me.btnClose.AutoSize = True
            Me.btnClose.Name = "btnClose"
            Me.btnClose.Size = New System.Drawing.Size(115, 25)
            Me.btnClose.TabIndex = 0
            Me.btnClose.Text = "Run in background"
            Me.btnClose.UseVisualStyleBackColor = True
            '
            'JobProgressDialog
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.BackColor = System.Drawing.Color.White
            Me.CancelButton = Me.btnClose
            Me.ClientSize = New System.Drawing.Size(460, 150)
            Me.Controls.Add(Me.pnlBody)
            Me.Controls.Add(Me.pnlButtons)
            Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "JobProgressDialog"
            Me.ShowIcon = False
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
            Me.Text = "Job"
            Me.pnlBody.ResumeLayout(False)
            Me.pnlBody.PerformLayout()
            Me.pnlButtons.ResumeLayout(False)
            Me.pnlButtons.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents pnlBody As SdsManager.ThemedPanel
        Friend WithEvents lblError As SdsManager.ThemedLabel
        Friend WithEvents barProgress As SdsManager.ThemedProgressBar
        Friend WithEvents lblStatus As SdsManager.ThemedLabel
        Friend WithEvents pnlButtons As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnClose As SdsManager.ThemedButton

    End Class

End Namespace
