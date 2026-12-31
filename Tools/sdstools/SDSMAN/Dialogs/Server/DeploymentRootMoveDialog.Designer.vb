Namespace Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class DeploymentRootMoveDialog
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
            Me.lblIntro = New SdsManager.ThemedLabel()
            Me.lblCurrentCaption = New SdsManager.ThemedLabel()
            Me.lblCurrent = New SdsManager.ThemedLabel()
            Me.lblFolder = New SdsManager.ThemedLabel()
            Me.txtFolder = New SdsManager.ThemedTextBox()
            Me.btnBrowse = New SdsManager.ThemedButton()
            Me.lblInfo = New SdsManager.ThemedLabel()
            Me.chkDeleteOld = New SdsManager.ThemedCheckBox()
            Me.lblStage = New SdsManager.ThemedLabel()
            Me.barProgress = New SdsManager.ThemedProgressBar()
            Me.txtLog = New SdsManager.ThemedTextBox()
            Me.pnlButtons = New SdsManager.ThemedFlowLayoutPanel()
            Me.btnCancel = New SdsManager.ThemedButton()
            Me.btnOk = New SdsManager.ThemedButton()
            Me.pnlBody.SuspendLayout()
            Me.pnlButtons.SuspendLayout()
            Me.SuspendLayout()
            '
            'pnlBody
            '
            Me.pnlBody.Controls.Add(Me.lblIntro)
            Me.pnlBody.Controls.Add(Me.lblCurrentCaption)
            Me.pnlBody.Controls.Add(Me.lblCurrent)
            Me.pnlBody.Controls.Add(Me.lblFolder)
            Me.pnlBody.Controls.Add(Me.txtFolder)
            Me.pnlBody.Controls.Add(Me.btnBrowse)
            Me.pnlBody.Controls.Add(Me.lblInfo)
            Me.pnlBody.Controls.Add(Me.chkDeleteOld)
            Me.pnlBody.Controls.Add(Me.lblStage)
            Me.pnlBody.Controls.Add(Me.barProgress)
            Me.pnlBody.Controls.Add(Me.txtLog)
            Me.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlBody.Location = New System.Drawing.Point(0, 0)
            Me.pnlBody.Name = "pnlBody"
            Me.pnlBody.Size = New System.Drawing.Size(640, 450)
            Me.pnlBody.TabIndex = 0
            '
            'lblIntro
            '
            Me.lblIntro.Location = New System.Drawing.Point(16, 12)
            Me.lblIntro.Name = "lblIntro"
            Me.lblIntro.Size = New System.Drawing.Size(608, 48)
            Me.lblIntro.TabIndex = 0
            Me.lblIntro.Text = "Moves SDSREMINST (boot files, install images and drivers) to another folder of this server. SDS and SharpPXE are stopped until the move is finished: no computer can start from the network or install Windows meanwhile."
            '
            'lblCurrentCaption
            '
            Me.lblCurrentCaption.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblCurrentCaption.Location = New System.Drawing.Point(16, 70)
            Me.lblCurrentCaption.Name = "lblCurrentCaption"
            Me.lblCurrentCaption.Size = New System.Drawing.Size(608, 16)
            Me.lblCurrentCaption.TabIndex = 1
            Me.lblCurrentCaption.Text = "Current folder"
            '
            'lblCurrent
            '
            Me.lblCurrent.AutoEllipsis = True
            Me.lblCurrent.Location = New System.Drawing.Point(16, 88)
            Me.lblCurrent.Name = "lblCurrent"
            Me.lblCurrent.Size = New System.Drawing.Size(608, 18)
            Me.lblCurrent.TabIndex = 2
            Me.lblCurrent.UseMnemonic = False
            '
            'lblFolder
            '
            Me.lblFolder.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblFolder.Location = New System.Drawing.Point(16, 116)
            Me.lblFolder.Name = "lblFolder"
            Me.lblFolder.Size = New System.Drawing.Size(608, 16)
            Me.lblFolder.TabIndex = 3
            Me.lblFolder.Text = "&New folder"
            '
            'txtFolder
            '
            Me.txtFolder.Location = New System.Drawing.Point(16, 134)
            Me.txtFolder.Name = "txtFolder"
            Me.txtFolder.Size = New System.Drawing.Size(512, 23)
            Me.txtFolder.TabIndex = 4
            '
            'btnBrowse
            '
            Me.btnBrowse.Location = New System.Drawing.Point(534, 133)
            Me.btnBrowse.Name = "btnBrowse"
            Me.btnBrowse.Size = New System.Drawing.Size(90, 25)
            Me.btnBrowse.TabIndex = 5
            Me.btnBrowse.Text = "Browse..."
            Me.btnBrowse.UseVisualStyleBackColor = True
            '
            'lblInfo
            '
            Me.lblInfo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblInfo.Location = New System.Drawing.Point(16, 162)
            Me.lblInfo.Name = "lblInfo"
            Me.lblInfo.Size = New System.Drawing.Size(608, 48)
            Me.lblInfo.TabIndex = 6
            Me.lblInfo.UseMnemonic = False
            '
            'chkDeleteOld
            '
            Me.chkDeleteOld.Location = New System.Drawing.Point(16, 214)
            Me.chkDeleteOld.Name = "chkDeleteOld"
            Me.chkDeleteOld.Size = New System.Drawing.Size(608, 20)
            Me.chkDeleteOld.TabIndex = 7
            Me.chkDeleteOld.Text = "&Delete the old folder after the move"
            Me.chkDeleteOld.UseVisualStyleBackColor = True
            '
            'lblStage
            '
            Me.lblStage.AutoEllipsis = True
            Me.lblStage.Location = New System.Drawing.Point(16, 244)
            Me.lblStage.Name = "lblStage"
            Me.lblStage.Size = New System.Drawing.Size(608, 18)
            Me.lblStage.TabIndex = 8
            Me.lblStage.UseMnemonic = False
            '
            'barProgress
            '
            Me.barProgress.Location = New System.Drawing.Point(16, 264)
            Me.barProgress.Name = "barProgress"
            Me.barProgress.Size = New System.Drawing.Size(608, 16)
            Me.barProgress.TabIndex = 9
            '
            'txtLog
            '
            Me.txtLog.Multiline = True
            Me.txtLog.Location = New System.Drawing.Point(16, 288)
            Me.txtLog.Name = "txtLog"
            Me.txtLog.ReadOnly = True
            Me.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Both
            Me.txtLog.Size = New System.Drawing.Size(608, 150)
            Me.txtLog.TabIndex = 10
            Me.txtLog.WordWrap = False
            '
            'pnlButtons
            '
            Me.pnlButtons.AutoSize = True
            Me.pnlButtons.BackColor = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(249, Byte), Integer))
            Me.pnlButtons.Controls.Add(Me.btnCancel)
            Me.pnlButtons.Controls.Add(Me.btnOk)
            Me.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.pnlButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
            Me.pnlButtons.Location = New System.Drawing.Point(0, 450)
            Me.pnlButtons.Name = "pnlButtons"
            Me.pnlButtons.Padding = New System.Windows.Forms.Padding(12, 8, 12, 12)
            Me.pnlButtons.Size = New System.Drawing.Size(640, 54)
            Me.pnlButtons.TabIndex = 1
            '
            'btnCancel
            '
            Me.btnCancel.AutoSize = True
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
            Me.btnOk.Text = "Move"
            Me.btnOk.UseVisualStyleBackColor = True
            '
            'DeploymentRootMoveDialog
            '
            Me.AcceptButton = Me.btnOk
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.BackColor = System.Drawing.Color.White
            Me.CancelButton = Me.btnCancel
            Me.ClientSize = New System.Drawing.Size(640, 504)
            Me.Controls.Add(Me.pnlBody)
            Me.Controls.Add(Me.pnlButtons)
            Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "DeploymentRootMoveDialog"
            Me.ShowIcon = False
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
            Me.Text = "Move deployment folder"
            Me.pnlBody.ResumeLayout(False)
            Me.pnlBody.PerformLayout()
            Me.pnlButtons.ResumeLayout(False)
            Me.pnlButtons.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents pnlBody As SdsManager.ThemedPanel
        Friend WithEvents lblIntro As SdsManager.ThemedLabel
        Friend WithEvents lblCurrentCaption As SdsManager.ThemedLabel
        Friend WithEvents lblCurrent As SdsManager.ThemedLabel
        Friend WithEvents lblFolder As SdsManager.ThemedLabel
        Friend WithEvents txtFolder As SdsManager.ThemedTextBox
        Friend WithEvents btnBrowse As SdsManager.ThemedButton
        Friend WithEvents lblInfo As SdsManager.ThemedLabel
        Friend WithEvents chkDeleteOld As SdsManager.ThemedCheckBox
        Friend WithEvents lblStage As SdsManager.ThemedLabel
        Friend WithEvents barProgress As SdsManager.ThemedProgressBar
        Friend WithEvents txtLog As SdsManager.ThemedTextBox
        Friend WithEvents pnlButtons As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnCancel As SdsManager.ThemedButton
        Friend WithEvents btnOk As SdsManager.ThemedButton

    End Class

End Namespace
