<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DotNetRuntimeInstallerDialog
    Inherits System.Windows.Forms.Form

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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.MessageLbl = New DISMTools.ThemedLabel()
        Me.StatusLbl = New DISMTools.ThemedLabel()
        Me.DownloadProgress = New DISMTools.ThemedProgressBar()
        Me.Cancel_Button = New DISMTools.ThemedButton()
        Me.SuspendLayout()
        '
        'MessageLbl
        '
        Me.MessageLbl.AutoEllipsis = True
        Me.MessageLbl.Location = New System.Drawing.Point(13, 13)
        Me.MessageLbl.Name = "MessageLbl"
        Me.MessageLbl.Size = New System.Drawing.Size(558, 42)
        Me.MessageLbl.TabIndex = 0
        Me.MessageLbl.Text = "Please wait while DISMTools downloads and installs the .NET runtimes."
        '
        'StatusLbl
        '
        Me.StatusLbl.AutoEllipsis = True
        Me.StatusLbl.Location = New System.Drawing.Point(13, 62)
        Me.StatusLbl.Name = "StatusLbl"
        Me.StatusLbl.Size = New System.Drawing.Size(558, 16)
        Me.StatusLbl.TabIndex = 1
        Me.StatusLbl.Text = "Status"
        '
        'DownloadProgress
        '
        Me.DownloadProgress.Location = New System.Drawing.Point(13, 84)
        Me.DownloadProgress.Name = "DownloadProgress"
        Me.DownloadProgress.Size = New System.Drawing.Size(558, 23)
        Me.DownloadProgress.TabIndex = 2
        '
        'Cancel_Button
        '
        Me.Cancel_Button.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.Cancel_Button.Location = New System.Drawing.Point(496, 118)
        Me.Cancel_Button.Name = "Cancel_Button"
        Me.Cancel_Button.Size = New System.Drawing.Size(75, 23)
        Me.Cancel_Button.TabIndex = 3
        Me.Cancel_Button.Text = "Cancel"
        Me.Cancel_Button.UseVisualStyleBackColor = True
        '
        'DotNetRuntimeInstallerDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.ClientSize = New System.Drawing.Size(584, 153)
        Me.Controls.Add(Me.Cancel_Button)
        Me.Controls.Add(Me.DownloadProgress)
        Me.Controls.Add(Me.StatusLbl)
        Me.Controls.Add(Me.MessageLbl)
        Me.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "DotNetRuntimeInstallerDialog"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Installing .NET runtimes"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MessageLbl As DISMTools.ThemedLabel
    Friend WithEvents StatusLbl As DISMTools.ThemedLabel
    Friend WithEvents DownloadProgress As DISMTools.ThemedProgressBar
    Friend WithEvents Cancel_Button As DISMTools.ThemedButton

End Class
