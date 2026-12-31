Namespace Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class PleaseWaitDialog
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
            Me.lblMessage = New SdsManager.ThemedLabel()
            Me.pnlBody.SuspendLayout()
            Me.SuspendLayout()
            '
            'pnlBody
            '
            Me.pnlBody.Controls.Add(Me.barProgress)
            Me.pnlBody.Controls.Add(Me.lblMessage)
            Me.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlBody.Location = New System.Drawing.Point(0, 0)
            Me.pnlBody.Name = "pnlBody"
            Me.pnlBody.Padding = New System.Windows.Forms.Padding(16)
            Me.pnlBody.Size = New System.Drawing.Size(300, 76)
            Me.pnlBody.TabIndex = 0
            '
            'barProgress
            '
            Me.barProgress.Dock = System.Windows.Forms.DockStyle.Top
            Me.barProgress.Location = New System.Drawing.Point(16, 39)
            Me.barProgress.Name = "barProgress"
            Me.barProgress.Size = New System.Drawing.Size(268, 18)
            Me.barProgress.Style = System.Windows.Forms.ProgressBarStyle.Marquee
            Me.barProgress.TabIndex = 1
            '
            'lblMessage
            '
            Me.lblMessage.AutoSize = True
            Me.lblMessage.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblMessage.Location = New System.Drawing.Point(16, 16)
            Me.lblMessage.Name = "lblMessage"
            Me.lblMessage.Padding = New System.Windows.Forms.Padding(0, 0, 0, 8)
            Me.lblMessage.Size = New System.Drawing.Size(80, 23)
            Me.lblMessage.TabIndex = 0
            Me.lblMessage.Text = "Please wait..."
            '
            'PleaseWaitDialog
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.BackColor = System.Drawing.Color.White
            Me.ClientSize = New System.Drawing.Size(300, 76)
            Me.ControlBox = False
            Me.Controls.Add(Me.pnlBody)
            Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "PleaseWaitDialog"
            Me.ShowIcon = False
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
            Me.Text = "Please Wait"
            Me.pnlBody.ResumeLayout(False)
            Me.pnlBody.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

        Friend WithEvents pnlBody As SdsManager.ThemedPanel
        Friend WithEvents barProgress As SdsManager.ThemedProgressBar
        Friend WithEvents lblMessage As SdsManager.ThemedLabel

    End Class

End Namespace
