Namespace Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class DriverGroupAddPackagesDialog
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
            Me.lblPackages = New SdsManager.ThemedLabel()
            Me.lvPackages = New SdsManager.ThemedListView()
            Me.colPackage = New System.Windows.Forms.ColumnHeader()
            Me.colClass = New System.Windows.Forms.ColumnHeader()
            Me.colVersion = New System.Windows.Forms.ColumnHeader()
            Me.colArchitecture = New System.Windows.Forms.ColumnHeader()
            Me.colInf = New System.Windows.Forms.ColumnHeader()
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
            Me.pnlBody.AutoScroll = True
            Me.pnlBody.Controls.Add(Me.lvPackages)
            Me.pnlBody.Controls.Add(Me.lblPackages)
            Me.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlBody.Location = New System.Drawing.Point(0, 0)
            Me.pnlBody.Name = "pnlBody"
            Me.pnlBody.Padding = New System.Windows.Forms.Padding(16, 12, 16, 4)
            Me.pnlBody.Size = New System.Drawing.Size(780, 261)
            Me.pnlBody.TabIndex = 0
            '
            'lblPackages
            '
            Me.lblPackages.AutoSize = True
            Me.lblPackages.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblPackages.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblPackages.MaximumSize = New System.Drawing.Size(748, 0)
            Me.lblPackages.Name = "lblPackages"
            Me.lblPackages.Padding = New System.Windows.Forms.Padding(0, 8, 0, 3)
            Me.lblPackages.Size = New System.Drawing.Size(748, 25)
            Me.lblPackages.TabIndex = 0
            Me.lblPackages.Text = "Tick the packages to add to the group"
            '
            'lvPackages
            '
            Me.lvPackages.CheckBoxes = True
            Me.lvPackages.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.colPackage, Me.colClass, Me.colVersion, Me.colArchitecture, Me.colInf})
            Me.lvPackages.Dock = System.Windows.Forms.DockStyle.Top
            Me.lvPackages.FullRowSelect = True
            Me.lvPackages.HideSelection = False
            Me.lvPackages.Name = "lvPackages"
            Me.lvPackages.Size = New System.Drawing.Size(748, 300)
            Me.lvPackages.TabIndex = 1
            Me.lvPackages.UseCompatibleStateImageBehavior = False
            Me.lvPackages.View = System.Windows.Forms.View.Details
            '
            'colPackage
            '
            Me.colPackage.Text = "Driver package"
            Me.colPackage.Width = 300
            '
            'colClass
            '
            Me.colClass.Text = "Class"
            Me.colClass.Width = 110
            '
            'colVersion
            '
            Me.colVersion.Text = "Version"
            Me.colVersion.Width = 110
            '
            'colArchitecture
            '
            Me.colArchitecture.Text = "Architecture"
            Me.colArchitecture.Width = 85
            '
            'colInf
            '
            Me.colInf.Text = "INF"
            Me.colInf.Width = 120
            '
            'lblError
            '
            Me.lblError.AutoSize = True
            Me.lblError.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.lblError.ForeColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(28, Byte), Integer))
            Me.lblError.MaximumSize = New System.Drawing.Size(780, 0)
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
            Me.pnlButtons.Location = New System.Drawing.Point(0, 261)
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
            Me.btnOk.Text = "Add"
            Me.btnOk.UseVisualStyleBackColor = True
            '
            'DriverGroupAddPackagesDialog
            '
            Me.AcceptButton = Me.btnOk
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.BackColor = System.Drawing.Color.White
            Me.CancelButton = Me.btnCancel
            Me.ClientSize = New System.Drawing.Size(780, 315)
            Me.Controls.Add(Me.pnlBody)
            Me.Controls.Add(Me.lblError)
            Me.Controls.Add(Me.pnlButtons)
            Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "DriverGroupAddPackagesDialog"
            Me.ShowIcon = False
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
            Me.Text = "Add packages"
            Me.pnlBody.ResumeLayout(False)
            Me.pnlBody.PerformLayout()
            Me.pnlButtons.ResumeLayout(False)
            Me.pnlButtons.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents pnlBody As SdsManager.ThemedPanel
        Friend WithEvents lblPackages As SdsManager.ThemedLabel
        Friend WithEvents lvPackages As SdsManager.ThemedListView
        Friend WithEvents colPackage As System.Windows.Forms.ColumnHeader
        Friend WithEvents colClass As System.Windows.Forms.ColumnHeader
        Friend WithEvents colVersion As System.Windows.Forms.ColumnHeader
        Friend WithEvents colArchitecture As System.Windows.Forms.ColumnHeader
        Friend WithEvents colInf As System.Windows.Forms.ColumnHeader
        Friend WithEvents lblError As SdsManager.ThemedLabel
        Friend WithEvents pnlButtons As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnCancel As SdsManager.ThemedButton
        Friend WithEvents btnOk As SdsManager.ThemedButton

    End Class

End Namespace
