Namespace Controls

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class SourcePicker
        Inherits System.Windows.Forms.UserControl

        'UserControl overrides dispose to clean up the component list.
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
            Me.lblServer = New SdsManager.ThemedLabel()
            Me.txtServerPath = New SdsManager.ThemedTextBox()
            Me.lblLocal = New SdsManager.ThemedLabel()
            Me.pnlLocal = New SdsManager.ThemedPanel()
            Me.txtLocalFile = New SdsManager.ThemedTextBox()
            Me.btnBrowse = New SdsManager.ThemedButton()
            Me.lblStatus = New SdsManager.ThemedLabel()
            Me.pnlLocal.SuspendLayout()
            Me.SuspendLayout()
            '
            'lblServer
            '
            Me.lblServer.AutoSize = True
            Me.lblServer.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblServer.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblServer.Location = New System.Drawing.Point(3, 4)
            Me.lblServer.Name = "lblServer"
            Me.lblServer.Padding = New System.Windows.Forms.Padding(0, 0, 0, 3)
            Me.lblServer.Size = New System.Drawing.Size(81, 18)
            Me.lblServer.TabIndex = 0
            Me.lblServer.Text = "Path on the server"
            '
            'txtServerPath
            '
            Me.txtServerPath.Dock = System.Windows.Forms.DockStyle.Top
            Me.txtServerPath.Location = New System.Drawing.Point(3, 22)
            Me.txtServerPath.Name = "txtServerPath"
            Me.txtServerPath.Size = New System.Drawing.Size(485, 23)
            Me.txtServerPath.TabIndex = 1
            '
            'lblLocal
            '
            Me.lblLocal.AutoSize = True
            Me.lblLocal.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblLocal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblLocal.Location = New System.Drawing.Point(3, 45)
            Me.lblLocal.Name = "lblLocal"
            Me.lblLocal.Padding = New System.Windows.Forms.Padding(0, 8, 0, 3)
            Me.lblLocal.Size = New System.Drawing.Size(145, 26)
            Me.lblLocal.TabIndex = 2
            Me.lblLocal.Text = "or a file on this computer"
            '
            'pnlLocal
            '
            Me.pnlLocal.Controls.Add(Me.txtLocalFile)
            Me.pnlLocal.Controls.Add(Me.btnBrowse)
            Me.pnlLocal.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlLocal.Location = New System.Drawing.Point(3, 71)
            Me.pnlLocal.Name = "pnlLocal"
            Me.pnlLocal.Size = New System.Drawing.Size(485, 26)
            Me.pnlLocal.TabIndex = 3
            '
            'txtLocalFile
            '
            Me.txtLocalFile.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtLocalFile.Location = New System.Drawing.Point(0, 0)
            Me.txtLocalFile.Name = "txtLocalFile"
            Me.txtLocalFile.Size = New System.Drawing.Size(410, 23)
            Me.txtLocalFile.TabIndex = 0
            '
            'btnBrowse
            '
            Me.btnBrowse.AutoSize = True
            Me.btnBrowse.Dock = System.Windows.Forms.DockStyle.Right
            Me.btnBrowse.Location = New System.Drawing.Point(410, 0)
            Me.btnBrowse.Name = "btnBrowse"
            Me.btnBrowse.Size = New System.Drawing.Size(75, 26)
            Me.btnBrowse.TabIndex = 1
            Me.btnBrowse.Text = "Browse..."
            Me.btnBrowse.UseVisualStyleBackColor = True
            '
            'lblStatus
            '
            Me.lblStatus.AutoSize = True
            Me.lblStatus.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblStatus.Location = New System.Drawing.Point(3, 97)
            Me.lblStatus.Name = "lblStatus"
            Me.lblStatus.Size = New System.Drawing.Size(0, 15)
            Me.lblStatus.TabIndex = 4
            '
            'SourcePicker
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.Controls.Add(Me.lblStatus)
            Me.Controls.Add(Me.pnlLocal)
            Me.Controls.Add(Me.lblLocal)
            Me.Controls.Add(Me.txtServerPath)
            Me.Controls.Add(Me.lblServer)
            Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Name = "SourcePicker"
            Me.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
            Me.Size = New System.Drawing.Size(491, 118)
            Me.pnlLocal.ResumeLayout(False)
            Me.pnlLocal.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents lblServer As SdsManager.ThemedLabel
        Friend WithEvents txtServerPath As SdsManager.ThemedTextBox
        Friend WithEvents lblLocal As SdsManager.ThemedLabel
        Friend WithEvents pnlLocal As SdsManager.ThemedPanel
        Friend WithEvents txtLocalFile As SdsManager.ThemedTextBox
        Friend WithEvents btnBrowse As SdsManager.ThemedButton
        Friend WithEvents lblStatus As SdsManager.ThemedLabel

    End Class

End Namespace
