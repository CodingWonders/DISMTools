Namespace Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class TextViewerDialog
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
            Me.txtContent = New SdsManager.ThemedTextBox()
            Me.pnlButtons = New SdsManager.ThemedFlowLayoutPanel()
            Me.btnClose = New SdsManager.ThemedButton()
            Me.btnCopy = New SdsManager.ThemedButton()
            Me.pnlButtons.SuspendLayout()
            Me.SuspendLayout()
            '
            'txtContent
            '
            Me.txtContent.BackColor = System.Drawing.Color.White
            Me.txtContent.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtContent.Font = New System.Drawing.Font("Consolas", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtContent.Location = New System.Drawing.Point(0, 0)
            Me.txtContent.Multiline = True
            Me.txtContent.Name = "txtContent"
            Me.txtContent.ReadOnly = True
            Me.txtContent.ScrollBars = System.Windows.Forms.ScrollBars.Both
            Me.txtContent.Size = New System.Drawing.Size(744, 476)
            Me.txtContent.TabIndex = 0
            Me.txtContent.WordWrap = False
            '
            'pnlButtons
            '
            Me.pnlButtons.AutoSize = True
            Me.pnlButtons.Controls.Add(Me.btnClose)
            Me.pnlButtons.Controls.Add(Me.btnCopy)
            Me.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.pnlButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
            Me.pnlButtons.Location = New System.Drawing.Point(0, 476)
            Me.pnlButtons.Name = "pnlButtons"
            Me.pnlButtons.Padding = New System.Windows.Forms.Padding(8)
            Me.pnlButtons.Size = New System.Drawing.Size(744, 45)
            Me.pnlButtons.TabIndex = 1
            '
            'btnClose
            '
            Me.btnClose.AutoSize = True
            Me.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel
            Me.btnClose.Name = "btnClose"
            Me.btnClose.Size = New System.Drawing.Size(75, 25)
            Me.btnClose.TabIndex = 0
            Me.btnClose.Text = "Close"
            Me.btnClose.UseVisualStyleBackColor = True
            '
            'btnCopy
            '
            Me.btnCopy.AutoSize = True
            Me.btnCopy.Name = "btnCopy"
            Me.btnCopy.Size = New System.Drawing.Size(75, 25)
            Me.btnCopy.TabIndex = 1
            Me.btnCopy.Text = "Copy"
            Me.btnCopy.UseVisualStyleBackColor = True
            '
            'TextViewerDialog
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.CancelButton = Me.btnClose
            Me.ClientSize = New System.Drawing.Size(744, 521)
            Me.Controls.Add(Me.txtContent)
            Me.Controls.Add(Me.pnlButtons)
            Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "TextViewerDialog"
            Me.ShowIcon = False
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
            Me.Text = "Text"
            Me.pnlButtons.ResumeLayout(False)
            Me.pnlButtons.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents txtContent As SdsManager.ThemedTextBox
        Friend WithEvents pnlButtons As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnClose As SdsManager.ThemedButton
        Friend WithEvents btnCopy As SdsManager.ThemedButton

    End Class

End Namespace
