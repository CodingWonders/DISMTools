Namespace Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class DotNetRuntimeDialog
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
            Me.lblMessage = New SdsManager.ThemedLabel()
            Me.lblStatus = New SdsManager.ThemedLabel()
            Me.barProgress = New SdsManager.ThemedProgressBar()
            Me.btnCancel = New SdsManager.ThemedButton()
            Me.SuspendLayout()
            '
            'lblMessage
            '
            Me.lblMessage.Location = New System.Drawing.Point(13, 13)
            Me.lblMessage.Name = "lblMessage"
            Me.lblMessage.Size = New System.Drawing.Size(558, 48)
            Me.lblMessage.TabIndex = 0
            Me.lblMessage.Text = "Please wait while SDS Manager downloads and installs the .NET runtimes needed by the System Deployment Services. This can take some time, depending on your network connection speed."
            '
            'lblStatus
            '
            Me.lblStatus.AutoEllipsis = True
            Me.lblStatus.Location = New System.Drawing.Point(13, 68)
            Me.lblStatus.Name = "lblStatus"
            Me.lblStatus.Size = New System.Drawing.Size(558, 17)
            Me.lblStatus.TabIndex = 1
            '
            'barProgress
            '
            Me.barProgress.Location = New System.Drawing.Point(13, 91)
            Me.barProgress.Name = "barProgress"
            Me.barProgress.Size = New System.Drawing.Size(558, 23)
            Me.barProgress.TabIndex = 2
            '
            'btnCancel
            '
            Me.btnCancel.Location = New System.Drawing.Point(481, 126)
            Me.btnCancel.Name = "btnCancel"
            Me.btnCancel.Size = New System.Drawing.Size(90, 25)
            Me.btnCancel.TabIndex = 3
            Me.btnCancel.Text = "Cancel"
            Me.btnCancel.UseVisualStyleBackColor = True
            '
            'DotNetRuntimeDialog
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.ClientSize = New System.Drawing.Size(584, 163)
            Me.Controls.Add(Me.btnCancel)
            Me.Controls.Add(Me.barProgress)
            Me.Controls.Add(Me.lblStatus)
            Me.Controls.Add(Me.lblMessage)
            Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "DotNetRuntimeDialog"
            Me.ShowIcon = False
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
            Me.Text = "Installing .NET runtimes"
            Me.ResumeLayout(False)

        End Sub

        Friend WithEvents lblMessage As SdsManager.ThemedLabel
        Friend WithEvents lblStatus As SdsManager.ThemedLabel
        Friend WithEvents barProgress As SdsManager.ThemedProgressBar
        Friend WithEvents btnCancel As SdsManager.ThemedButton

    End Class

End Namespace
