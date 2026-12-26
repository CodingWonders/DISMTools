<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CopyBootDataDialog
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.TableLayoutPanel1 = New DISMTools.ThemedTableLayoutPanel()
        Me.OK_Button = New DISMTools.ThemedButton()
        Me.Cancel_Button = New DISMTools.ThemedButton()
        Me.ImageTaskHeader1 = New DISMTools.ImageTaskHeader()
        Me.ThemedTabControl1 = New DISMTools.ThemedTabControl()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.Ca2023NoteLabel = New DISMTools.ThemedLabel()
        Me.UseCa2023CheckBox = New DISMTools.ThemedCheckBox()
        Me.PartitionStyleGroup = New DISMTools.ThemedGroupBox()
        Me.GptRadioButton = New DISMTools.ThemedRadioButton()
        Me.MbrRadioButton = New DISMTools.ThemedRadioButton()
        Me.ThemedLabel1 = New DISMTools.ThemedLabel()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.NtldrMbrNoteLabel = New DISMTools.ThemedLabel()
        Me.NtldrFilesNoteLabel = New DISMTools.ThemedLabel()
        Me.NtldrFilesBrowseButton = New DISMTools.ThemedButton()
        Me.NtldrFilesTextBox = New DISMTools.ThemedTextBox()
        Me.NtldrFilesLabel = New DISMTools.ThemedLabel()
        Me.NtldrDescLabel = New DISMTools.ThemedLabel()
        Me.ThemedLabel2 = New DISMTools.ThemedLabel()
        Me.ThemedComboBox1 = New DISMTools.ThemedComboBox()
        Me.SourcePartitionLabel = New DISMTools.ThemedLabel()
        Me.SourcePartitionComboBox = New DISMTools.ThemedComboBox()
        Me.TargetPartitionLabel = New DISMTools.ThemedLabel()
        Me.TargetPartitionComboBox = New DISMTools.ThemedComboBox()
        Me.StatusLabel = New DISMTools.ThemedLabel()
        Me.TaskProgressBar = New DISMTools.ThemedProgressBar()
        Me.RefreshButton = New DISMTools.ThemedButton()
        Me.FolderBrowserDialog1 = New System.Windows.Forms.FolderBrowserDialog()
        Me.BootConfigBW = New System.ComponentModel.BackgroundWorker()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.ThemedTabControl1.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        Me.PartitionStyleGroup.SuspendLayout()
        Me.TabPage2.SuspendLayout()
        Me.SuspendLayout()
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TableLayoutPanel1.ColumnCount = 2
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.OK_Button, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.Cancel_Button, 1, 0)
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(626, 410)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 1
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(146, 29)
        Me.TableLayoutPanel1.TabIndex = 12
        '
        'OK_Button
        '
        Me.OK_Button.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.OK_Button.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.OK_Button.Location = New System.Drawing.Point(3, 3)
        Me.OK_Button.Name = "OK_Button"
        Me.OK_Button.Size = New System.Drawing.Size(67, 23)
        Me.OK_Button.TabIndex = 0
        Me.OK_Button.Text = "Create"
        '
        'Cancel_Button
        '
        Me.Cancel_Button.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Cancel_Button.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Cancel_Button.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.Cancel_Button.Location = New System.Drawing.Point(76, 3)
        Me.Cancel_Button.Name = "Cancel_Button"
        Me.Cancel_Button.Size = New System.Drawing.Size(67, 23)
        Me.Cancel_Button.TabIndex = 1
        Me.Cancel_Button.Text = "Close"
        '
        'ImageTaskHeader1
        '
        Me.ImageTaskHeader1.BackColor = System.Drawing.Color.White
        Me.ImageTaskHeader1.Dock = System.Windows.Forms.DockStyle.Top
        Me.ImageTaskHeader1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ImageTaskHeader1.ItemPicture = Nothing
        Me.ImageTaskHeader1.ItemText = "Create boot configuration"
        Me.ImageTaskHeader1.Location = New System.Drawing.Point(0, 0)
        Me.ImageTaskHeader1.MaximumSize = New System.Drawing.Size(19200, 48)
        Me.ImageTaskHeader1.MinimumSize = New System.Drawing.Size(400, 48)
        Me.ImageTaskHeader1.Name = "ImageTaskHeader1"
        Me.ImageTaskHeader1.Size = New System.Drawing.Size(784, 48)
        Me.ImageTaskHeader1.TabIndex = 13
        '
        'ThemedTabControl1
        '
        Me.ThemedTabControl1.Controls.Add(Me.TabPage1)
        Me.ThemedTabControl1.Controls.Add(Me.TabPage2)
        Me.ThemedTabControl1.Location = New System.Drawing.Point(13, 144)
        Me.ThemedTabControl1.Name = "ThemedTabControl1"
        Me.ThemedTabControl1.SelectedIndex = 0
        Me.ThemedTabControl1.Size = New System.Drawing.Size(759, 210)
        Me.ThemedTabControl1.TabIndex = 6
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.Ca2023NoteLabel)
        Me.TabPage1.Controls.Add(Me.UseCa2023CheckBox)
        Me.TabPage1.Controls.Add(Me.PartitionStyleGroup)
        Me.TabPage1.Controls.Add(Me.ThemedLabel1)
        Me.TabPage1.Location = New System.Drawing.Point(4, 22)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(751, 184)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "BOOTMGR"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'Ca2023NoteLabel
        '
        Me.Ca2023NoteLabel.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Ca2023NoteLabel.Location = New System.Drawing.Point(30, 145)
        Me.Ca2023NoteLabel.Name = "Ca2023NoteLabel"
        Me.Ca2023NoteLabel.Size = New System.Drawing.Size(710, 32)
        Me.Ca2023NoteLabel.TabIndex = 3
        Me.Ca2023NoteLabel.Text = "The installation must contain these boot binaries. Computers whose Secure Boot da" & _
    "tabase does not trust this certificate will not start from them."
        '
        'UseCa2023CheckBox
        '
        Me.UseCa2023CheckBox.AutoSize = True
        Me.UseCa2023CheckBox.Enabled = False
        Me.UseCa2023CheckBox.Location = New System.Drawing.Point(12, 124)
        Me.UseCa2023CheckBox.Name = "UseCa2023CheckBox"
        Me.UseCa2023CheckBox.Size = New System.Drawing.Size(352, 17)
        Me.UseCa2023CheckBox.TabIndex = 2
        Me.UseCa2023CheckBox.Text = "Use boot binaries signed with the Windows UEFI CA 2023 certificate"
        Me.UseCa2023CheckBox.UseVisualStyleBackColor = True
        '
        'PartitionStyleGroup
        '
        Me.PartitionStyleGroup.Controls.Add(Me.GptRadioButton)
        Me.PartitionStyleGroup.Controls.Add(Me.MbrRadioButton)
        Me.PartitionStyleGroup.Location = New System.Drawing.Point(12, 43)
        Me.PartitionStyleGroup.Name = "PartitionStyleGroup"
        Me.PartitionStyleGroup.Size = New System.Drawing.Size(728, 70)
        Me.PartitionStyleGroup.TabIndex = 1
        Me.PartitionStyleGroup.TabStop = False
        Me.PartitionStyleGroup.Text = "Partition style"
        '
        'GptRadioButton
        '
        Me.GptRadioButton.AutoSize = True
        Me.GptRadioButton.Location = New System.Drawing.Point(14, 43)
        Me.GptRadioButton.Name = "GptRadioButton"
        Me.GptRadioButton.Size = New System.Drawing.Size(78, 17)
        Me.GptRadioButton.TabIndex = 1
        Me.GptRadioButton.Text = "GPT (UEFI)"
        Me.GptRadioButton.UseVisualStyleBackColor = True
        '
        'MbrRadioButton
        '
        Me.MbrRadioButton.AutoSize = True
        Me.MbrRadioButton.Checked = True
        Me.MbrRadioButton.Location = New System.Drawing.Point(14, 20)
        Me.MbrRadioButton.Name = "MbrRadioButton"
        Me.MbrRadioButton.Size = New System.Drawing.Size(81, 17)
        Me.MbrRadioButton.TabIndex = 0
        Me.MbrRadioButton.TabStop = True
        Me.MbrRadioButton.Text = "MBR (BIOS)"
        Me.MbrRadioButton.UseVisualStyleBackColor = True
        '
        'ThemedLabel1
        '
        Me.ThemedLabel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ThemedLabel1.Location = New System.Drawing.Point(12, 12)
        Me.ThemedLabel1.Name = "ThemedLabel1"
        Me.ThemedLabel1.Size = New System.Drawing.Size(728, 28)
        Me.ThemedLabel1.TabIndex = 0
        Me.ThemedLabel1.Text = "Use this tab to create boot configuration for installations of Windows Vista and " & _
    "later."
        '
        'TabPage2
        '
        Me.TabPage2.Controls.Add(Me.NtldrMbrNoteLabel)
        Me.TabPage2.Controls.Add(Me.NtldrFilesNoteLabel)
        Me.TabPage2.Controls.Add(Me.NtldrFilesBrowseButton)
        Me.TabPage2.Controls.Add(Me.NtldrFilesTextBox)
        Me.TabPage2.Controls.Add(Me.NtldrFilesLabel)
        Me.TabPage2.Controls.Add(Me.NtldrDescLabel)
        Me.TabPage2.Location = New System.Drawing.Point(4, 22)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Size = New System.Drawing.Size(751, 184)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "NTLDR"
        Me.TabPage2.UseVisualStyleBackColor = True
        '
        'NtldrMbrNoteLabel
        '
        Me.NtldrMbrNoteLabel.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.NtldrMbrNoteLabel.Location = New System.Drawing.Point(12, 143)
        Me.NtldrMbrNoteLabel.Name = "NtldrMbrNoteLabel"
        Me.NtldrMbrNoteLabel.Size = New System.Drawing.Size(728, 32)
        Me.NtldrMbrNoteLabel.TabIndex = 5
        Me.NtldrMbrNoteLabel.Text = "NTLDR can only start from disks with the MBR partition style."
        '
        'NtldrFilesNoteLabel
        '
        Me.NtldrFilesNoteLabel.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.NtldrFilesNoteLabel.Location = New System.Drawing.Point(12, 95)
        Me.NtldrFilesNoteLabel.Name = "NtldrFilesNoteLabel"
        Me.NtldrFilesNoteLabel.Size = New System.Drawing.Size(728, 44)
        Me.NtldrFilesNoteLabel.TabIndex = 4
        Me.NtldrFilesNoteLabel.Text = "If NTLDR and NTDETECT.COM are not in the installation partition, they are copied " & _
    "from this folder (for example, the I386 folder of the installation media)."
        '
        'NtldrFilesBrowseButton
        '
        Me.NtldrFilesBrowseButton.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.NtldrFilesBrowseButton.Location = New System.Drawing.Point(640, 65)
        Me.NtldrFilesBrowseButton.Name = "NtldrFilesBrowseButton"
        Me.NtldrFilesBrowseButton.Size = New System.Drawing.Size(100, 23)
        Me.NtldrFilesBrowseButton.TabIndex = 3
        Me.NtldrFilesBrowseButton.Text = "Browse..."
        Me.NtldrFilesBrowseButton.UseVisualStyleBackColor = True
        '
        'NtldrFilesTextBox
        '
        Me.NtldrFilesTextBox.Location = New System.Drawing.Point(12, 66)
        Me.NtldrFilesTextBox.Name = "NtldrFilesTextBox"
        Me.NtldrFilesTextBox.Size = New System.Drawing.Size(622, 21)
        Me.NtldrFilesTextBox.TabIndex = 2
        '
        'NtldrFilesLabel
        '
        Me.NtldrFilesLabel.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.NtldrFilesLabel.AutoSize = True
        Me.NtldrFilesLabel.Location = New System.Drawing.Point(12, 48)
        Me.NtldrFilesLabel.Name = "NtldrFilesLabel"
        Me.NtldrFilesLabel.Size = New System.Drawing.Size(157, 13)
        Me.NtldrFilesLabel.TabIndex = 1
        Me.NtldrFilesLabel.Text = "NT5 boot files folder (optional):"
        '
        'NtldrDescLabel
        '
        Me.NtldrDescLabel.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.NtldrDescLabel.Location = New System.Drawing.Point(12, 12)
        Me.NtldrDescLabel.Name = "NtldrDescLabel"
        Me.NtldrDescLabel.Size = New System.Drawing.Size(728, 28)
        Me.NtldrDescLabel.TabIndex = 0
        Me.NtldrDescLabel.Text = "Use this tab to create boot configuration for installations of Windows 2000, Wind" & _
    "ows XP and Windows Server 2003."
        '
        'ThemedLabel2
        '
        Me.ThemedLabel2.AutoSize = True
        Me.ThemedLabel2.Location = New System.Drawing.Point(15, 63)
        Me.ThemedLabel2.Name = "ThemedLabel2"
        Me.ThemedLabel2.Size = New System.Drawing.Size(65, 13)
        Me.ThemedLabel2.TabIndex = 0
        Me.ThemedLabel2.Text = "Source disk:"
        '
        'ThemedComboBox1
        '
        Me.ThemedComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ThemedComboBox1.FormattingEnabled = True
        Me.ThemedComboBox1.Location = New System.Drawing.Point(180, 60)
        Me.ThemedComboBox1.Name = "ThemedComboBox1"
        Me.ThemedComboBox1.Size = New System.Drawing.Size(592, 21)
        Me.ThemedComboBox1.TabIndex = 1
        '
        'SourcePartitionLabel
        '
        Me.SourcePartitionLabel.AutoSize = True
        Me.SourcePartitionLabel.Location = New System.Drawing.Point(15, 90)
        Me.SourcePartitionLabel.Name = "SourcePartitionLabel"
        Me.SourcePartitionLabel.Size = New System.Drawing.Size(107, 13)
        Me.SourcePartitionLabel.TabIndex = 2
        Me.SourcePartitionLabel.Text = "Installation partition:"
        '
        'SourcePartitionComboBox
        '
        Me.SourcePartitionComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.SourcePartitionComboBox.FormattingEnabled = True
        Me.SourcePartitionComboBox.Location = New System.Drawing.Point(180, 87)
        Me.SourcePartitionComboBox.Name = "SourcePartitionComboBox"
        Me.SourcePartitionComboBox.Size = New System.Drawing.Size(592, 21)
        Me.SourcePartitionComboBox.TabIndex = 3
        '
        'TargetPartitionLabel
        '
        Me.TargetPartitionLabel.AutoSize = True
        Me.TargetPartitionLabel.Location = New System.Drawing.Point(15, 117)
        Me.TargetPartitionLabel.Name = "TargetPartitionLabel"
        Me.TargetPartitionLabel.Size = New System.Drawing.Size(76, 13)
        Me.TargetPartitionLabel.TabIndex = 4
        Me.TargetPartitionLabel.Text = "Boot partition:"
        '
        'TargetPartitionComboBox
        '
        Me.TargetPartitionComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TargetPartitionComboBox.FormattingEnabled = True
        Me.TargetPartitionComboBox.Location = New System.Drawing.Point(180, 114)
        Me.TargetPartitionComboBox.Name = "TargetPartitionComboBox"
        Me.TargetPartitionComboBox.Size = New System.Drawing.Size(592, 21)
        Me.TargetPartitionComboBox.TabIndex = 5
        '
        'StatusLabel
        '
        Me.StatusLabel.AutoEllipsis = True
        Me.StatusLabel.Location = New System.Drawing.Point(13, 362)
        Me.StatusLabel.Name = "StatusLabel"
        Me.StatusLabel.Size = New System.Drawing.Size(759, 16)
        Me.StatusLabel.TabIndex = 7
        Me.StatusLabel.Text = "Ready"
        '
        'TaskProgressBar
        '
        Me.TaskProgressBar.Location = New System.Drawing.Point(13, 382)
        Me.TaskProgressBar.MarqueeAnimationSpeed = 30
        Me.TaskProgressBar.Name = "TaskProgressBar"
        Me.TaskProgressBar.Size = New System.Drawing.Size(759, 14)
        Me.TaskProgressBar.Style = System.Windows.Forms.ProgressBarStyle.Marquee
        Me.TaskProgressBar.TabIndex = 8
        Me.TaskProgressBar.Visible = False
        '
        'RefreshButton
        '
        Me.RefreshButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.RefreshButton.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.RefreshButton.Location = New System.Drawing.Point(13, 413)
        Me.RefreshButton.Name = "RefreshButton"
        Me.RefreshButton.Size = New System.Drawing.Size(120, 23)
        Me.RefreshButton.TabIndex = 10
        Me.RefreshButton.Text = "Refresh disks"
        Me.RefreshButton.UseVisualStyleBackColor = True
        '
        'FolderBrowserDialog1
        '
        Me.FolderBrowserDialog1.ShowNewFolderButton = False
        '
        'BootConfigBW
        '
        '
        'CopyBootDataDialog
        '
        Me.AcceptButton = Me.OK_Button
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.CancelButton = Me.Cancel_Button
        Me.ClientSize = New System.Drawing.Size(784, 451)
        Me.Controls.Add(Me.RefreshButton)
        Me.Controls.Add(Me.TaskProgressBar)
        Me.Controls.Add(Me.StatusLabel)
        Me.Controls.Add(Me.ThemedTabControl1)
        Me.Controls.Add(Me.TargetPartitionComboBox)
        Me.Controls.Add(Me.TargetPartitionLabel)
        Me.Controls.Add(Me.SourcePartitionComboBox)
        Me.Controls.Add(Me.SourcePartitionLabel)
        Me.Controls.Add(Me.ThemedComboBox1)
        Me.Controls.Add(Me.ThemedLabel2)
        Me.Controls.Add(Me.ImageTaskHeader1)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "CopyBootDataDialog"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Create boot configuration"
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.ThemedTabControl1.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        Me.TabPage1.PerformLayout()
        Me.PartitionStyleGroup.ResumeLayout(False)
        Me.PartitionStyleGroup.PerformLayout()
        Me.TabPage2.ResumeLayout(False)
        Me.TabPage2.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents OK_Button As DISMTools.ThemedButton
    Friend WithEvents Cancel_Button As DISMTools.ThemedButton
    Friend WithEvents TableLayoutPanel1 As DISMTools.ThemedTableLayoutPanel
    Friend WithEvents ImageTaskHeader1 As DISMTools.ImageTaskHeader
    Friend WithEvents ThemedTabControl1 As DISMTools.ThemedTabControl
    Friend WithEvents TabPage1 As System.Windows.Forms.TabPage
    Friend WithEvents ThemedComboBox1 As DISMTools.ThemedComboBox
    Friend WithEvents ThemedLabel2 As DISMTools.ThemedLabel
    Friend WithEvents ThemedLabel1 As DISMTools.ThemedLabel
    Friend WithEvents TabPage2 As System.Windows.Forms.TabPage
    Friend WithEvents SourcePartitionLabel As DISMTools.ThemedLabel
    Friend WithEvents SourcePartitionComboBox As DISMTools.ThemedComboBox
    Friend WithEvents TargetPartitionLabel As DISMTools.ThemedLabel
    Friend WithEvents TargetPartitionComboBox As DISMTools.ThemedComboBox
    Friend WithEvents PartitionStyleGroup As DISMTools.ThemedGroupBox
    Friend WithEvents MbrRadioButton As DISMTools.ThemedRadioButton
    Friend WithEvents GptRadioButton As DISMTools.ThemedRadioButton
    Friend WithEvents UseCa2023CheckBox As DISMTools.ThemedCheckBox
    Friend WithEvents Ca2023NoteLabel As DISMTools.ThemedLabel
    Friend WithEvents NtldrDescLabel As DISMTools.ThemedLabel
    Friend WithEvents NtldrFilesLabel As DISMTools.ThemedLabel
    Friend WithEvents NtldrFilesTextBox As DISMTools.ThemedTextBox
    Friend WithEvents NtldrFilesBrowseButton As DISMTools.ThemedButton
    Friend WithEvents NtldrFilesNoteLabel As DISMTools.ThemedLabel
    Friend WithEvents NtldrMbrNoteLabel As DISMTools.ThemedLabel
    Friend WithEvents StatusLabel As DISMTools.ThemedLabel
    Friend WithEvents TaskProgressBar As DISMTools.ThemedProgressBar
    Friend WithEvents RefreshButton As DISMTools.ThemedButton
    Friend WithEvents FolderBrowserDialog1 As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents BootConfigBW As System.ComponentModel.BackgroundWorker

End Class
