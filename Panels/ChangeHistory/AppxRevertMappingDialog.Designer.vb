<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AppxRevertMappingDialog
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
        Me.lblDescription = New DISMTools.ThemedLabel()
        Me.lvPackages = New DISMTools.ThemedListView()
        Me.chPackageFile = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.chIdentity = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.chApplication = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.pnlApplication = New DISMTools.ThemedPanel()
        Me.cbApplication = New DISMTools.ThemedComboBox()
        Me.lblApplication = New DISMTools.ThemedLabel()
        Me.pnlButtons = New DISMTools.ThemedPanel()
        Me.TableLayoutPanel1 = New DISMTools.ThemedTableLayoutPanel()
        Me.OK_Button = New DISMTools.ThemedButton()
        Me.Cancel_Button = New DISMTools.ThemedButton()
        Me.pnlApplication.SuspendLayout()
        Me.pnlButtons.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblDescription
        '
        Me.lblDescription.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblDescription.Location = New System.Drawing.Point(12, 12)
        Me.lblDescription.Name = "lblDescription"
        Me.lblDescription.Size = New System.Drawing.Size(796, 48)
        Me.lblDescription.TabIndex = 0
        Me.lblDescription.Text = "Description"
        '
        'lvPackages
        '
        Me.lvPackages.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.chPackageFile, Me.chIdentity, Me.chApplication})
        Me.lvPackages.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lvPackages.FullRowSelect = True
        Me.lvPackages.HideSelection = False
        Me.lvPackages.Location = New System.Drawing.Point(12, 60)
        Me.lvPackages.MultiSelect = False
        Me.lvPackages.Name = "lvPackages"
        Me.lvPackages.Size = New System.Drawing.Size(796, 284)
        Me.lvPackages.TabIndex = 1
        Me.lvPackages.UseCompatibleStateImageBehavior = False
        Me.lvPackages.View = System.Windows.Forms.View.Details
        '
        'chPackageFile
        '
        Me.chPackageFile.Text = "Package file"
        Me.chPackageFile.Width = 260
        '
        'chIdentity
        '
        Me.chIdentity.Text = "Package"
        Me.chIdentity.Width = 230
        '
        'chApplication
        '
        Me.chApplication.Text = "Application to remove"
        Me.chApplication.Width = 300
        '
        'pnlApplication
        '
        Me.pnlApplication.Controls.Add(Me.cbApplication)
        Me.pnlApplication.Controls.Add(Me.lblApplication)
        Me.pnlApplication.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlApplication.Location = New System.Drawing.Point(12, 344)
        Me.pnlApplication.Name = "pnlApplication"
        Me.pnlApplication.Size = New System.Drawing.Size(796, 36)
        Me.pnlApplication.TabIndex = 2
        '
        'cbApplication
        '
        Me.cbApplication.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cbApplication.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbApplication.Enabled = False
        Me.cbApplication.FormattingEnabled = True
        Me.cbApplication.Location = New System.Drawing.Point(120, 9)
        Me.cbApplication.Name = "cbApplication"
        Me.cbApplication.Size = New System.Drawing.Size(676, 21)
        Me.cbApplication.TabIndex = 1
        '
        'lblApplication
        '
        Me.lblApplication.AutoSize = True
        Me.lblApplication.Location = New System.Drawing.Point(0, 12)
        Me.lblApplication.Name = "lblApplication"
        Me.lblApplication.Size = New System.Drawing.Size(63, 13)
        Me.lblApplication.TabIndex = 0
        Me.lblApplication.Text = "Application:"
        '
        'pnlButtons
        '
        Me.pnlButtons.Controls.Add(Me.TableLayoutPanel1)
        Me.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlButtons.Location = New System.Drawing.Point(12, 380)
        Me.pnlButtons.Name = "pnlButtons"
        Me.pnlButtons.Size = New System.Drawing.Size(796, 48)
        Me.pnlButtons.TabIndex = 3
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TableLayoutPanel1.ColumnCount = 2
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.OK_Button, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.Cancel_Button, 1, 0)
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(642, 13)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 1
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(154, 29)
        Me.TableLayoutPanel1.TabIndex = 0
        '
        'OK_Button
        '
        Me.OK_Button.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.OK_Button.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.OK_Button.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.OK_Button.Location = New System.Drawing.Point(3, 3)
        Me.OK_Button.Name = "OK_Button"
        Me.OK_Button.Size = New System.Drawing.Size(71, 23)
        Me.OK_Button.TabIndex = 0
        Me.OK_Button.Text = "OK"
        Me.OK_Button.UseVisualStyleBackColor = True
        '
        'Cancel_Button
        '
        Me.Cancel_Button.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Cancel_Button.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Cancel_Button.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.Cancel_Button.Location = New System.Drawing.Point(80, 3)
        Me.Cancel_Button.Name = "Cancel_Button"
        Me.Cancel_Button.Size = New System.Drawing.Size(71, 23)
        Me.Cancel_Button.TabIndex = 1
        Me.Cancel_Button.Text = "Cancel"
        Me.Cancel_Button.UseVisualStyleBackColor = True
        '
        'AppxRevertMappingDialog
        '
        Me.AcceptButton = Me.OK_Button
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.Cancel_Button
        Me.ClientSize = New System.Drawing.Size(820, 440)
        Me.Controls.Add(Me.lvPackages)
        Me.Controls.Add(Me.pnlApplication)
        Me.Controls.Add(Me.pnlButtons)
        Me.Controls.Add(Me.lblDescription)
        Me.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(560, 320)
        Me.Name = "AppxRevertMappingDialog"
        Me.Padding = New System.Windows.Forms.Padding(12)
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Choose the applications to remove"
        Me.pnlApplication.ResumeLayout(False)
        Me.pnlApplication.PerformLayout()
        Me.pnlButtons.ResumeLayout(False)
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents lblDescription As DISMTools.ThemedLabel
    Friend WithEvents lvPackages As DISMTools.ThemedListView
    Friend WithEvents chPackageFile As System.Windows.Forms.ColumnHeader
    Friend WithEvents chIdentity As System.Windows.Forms.ColumnHeader
    Friend WithEvents chApplication As System.Windows.Forms.ColumnHeader
    Friend WithEvents pnlApplication As DISMTools.ThemedPanel
    Friend WithEvents cbApplication As DISMTools.ThemedComboBox
    Friend WithEvents lblApplication As DISMTools.ThemedLabel
    Friend WithEvents pnlButtons As DISMTools.ThemedPanel
    Friend WithEvents TableLayoutPanel1 As DISMTools.ThemedTableLayoutPanel
    Friend WithEvents OK_Button As DISMTools.ThemedButton
    Friend WithEvents Cancel_Button As DISMTools.ThemedButton
End Class
