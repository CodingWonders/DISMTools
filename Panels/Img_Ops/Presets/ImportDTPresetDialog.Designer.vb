<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ImportDTPresetDialog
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
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.OK_Button = New DISMTools.ThemedButton()
        Me.Cancel_Button = New DISMTools.ThemedButton()
        Me.ImageTaskHeader1 = New DISMTools.ImageTaskHeader()
        Me.ThemedLabel1 = New DISMTools.ThemedLabel()
        Me.ThemedTextBox1 = New DISMTools.ThemedTextBox()
        Me.btnBrowsePreset = New DISMTools.ThemedButton()
        Me.ThemedLabel2 = New DISMTools.ThemedLabel()
        Me.ThemedListView1 = New DISMTools.ThemedListView()
        Me.chTask = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.chItems = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.chStatus = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ThemedGroupBox1 = New DISMTools.ThemedGroupBox()
        Me.btnBrowseMountDir = New DISMTools.ThemedButton()
        Me.txtMountDir = New DISMTools.ThemedTextBox()
        Me.lblMountDir = New DISMTools.ThemedLabel()
        Me.cbImageIndex = New DISMTools.ThemedComboBox()
        Me.lblImageIndex = New DISMTools.ThemedLabel()
        Me.btnBrowseImage = New DISMTools.ThemedButton()
        Me.txtImageFile = New DISMTools.ThemedTextBox()
        Me.lblImageFile = New DISMTools.ThemedLabel()
        Me.rbMountImageFile = New DISMTools.ThemedRadioButton()
        Me.lblMountedImage = New DISMTools.ThemedLabel()
        Me.rbMountedImage = New DISMTools.ThemedRadioButton()
        Me.ThemedLabel3 = New DISMTools.ThemedLabel()
        Me.grpPresetInfo = New DISMTools.ThemedGroupBox()
        Me.lblPresetInfo = New DISMTools.ThemedLabel()
        Me.ofdPreset = New System.Windows.Forms.OpenFileDialog()
        Me.ofdImage = New System.Windows.Forms.OpenFileDialog()
        Me.fbdMountDir = New System.Windows.Forms.FolderBrowserDialog()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.ThemedGroupBox1.SuspendLayout()
        Me.grpPresetInfo.SuspendLayout()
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
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(850, 671)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 1
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(146, 29)
        Me.TableLayoutPanel1.TabIndex = 8
        '
        'OK_Button
        '
        Me.OK_Button.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.OK_Button.Enabled = False
        Me.OK_Button.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.OK_Button.Location = New System.Drawing.Point(3, 3)
        Me.OK_Button.Name = "OK_Button"
        Me.OK_Button.Size = New System.Drawing.Size(67, 23)
        Me.OK_Button.TabIndex = 0
        Me.OK_Button.Text = "OK"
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
        Me.Cancel_Button.Text = "Cancel"
        '
        'ImageTaskHeader1
        '
        Me.ImageTaskHeader1.BackColor = System.Drawing.Color.White
        Me.ImageTaskHeader1.Dock = System.Windows.Forms.DockStyle.Top
        Me.ImageTaskHeader1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ImageTaskHeader1.ItemPicture = Global.DISMTools.My.Resources.Resources.dt_preset_32px
        Me.ImageTaskHeader1.ItemText = "Import DISMTools Preset"
        Me.ImageTaskHeader1.Location = New System.Drawing.Point(0, 0)
        Me.ImageTaskHeader1.MaximumSize = New System.Drawing.Size(19200, 48)
        Me.ImageTaskHeader1.MinimumSize = New System.Drawing.Size(400, 48)
        Me.ImageTaskHeader1.Name = "ImageTaskHeader1"
        Me.ImageTaskHeader1.Size = New System.Drawing.Size(1008, 48)
        Me.ImageTaskHeader1.TabIndex = 9
        '
        'ThemedLabel1
        '
        Me.ThemedLabel1.AutoSize = True
        Me.ThemedLabel1.Location = New System.Drawing.Point(13, 58)
        Me.ThemedLabel1.Name = "ThemedLabel1"
        Me.ThemedLabel1.Size = New System.Drawing.Size(88, 13)
        Me.ThemedLabel1.TabIndex = 0
        Me.ThemedLabel1.Text = "Preset to import:"
        '
        'ThemedTextBox1
        '
        Me.ThemedTextBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ThemedTextBox1.Location = New System.Drawing.Point(108, 55)
        Me.ThemedTextBox1.Name = "ThemedTextBox1"
        Me.ThemedTextBox1.Size = New System.Drawing.Size(787, 21)
        Me.ThemedTextBox1.TabIndex = 1
        '
        'btnBrowsePreset
        '
        Me.btnBrowsePreset.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnBrowsePreset.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.btnBrowsePreset.Location = New System.Drawing.Point(901, 55)
        Me.btnBrowsePreset.Name = "btnBrowsePreset"
        Me.btnBrowsePreset.Size = New System.Drawing.Size(95, 23)
        Me.btnBrowsePreset.TabIndex = 2
        Me.btnBrowsePreset.Text = "Browse..."
        Me.btnBrowsePreset.UseVisualStyleBackColor = True
        '
        'ThemedLabel2
        '
        Me.ThemedLabel2.AutoSize = True
        Me.ThemedLabel2.Location = New System.Drawing.Point(13, 84)
        Me.ThemedLabel2.Name = "ThemedLabel2"
        Me.ThemedLabel2.Size = New System.Drawing.Size(295, 13)
        Me.ThemedLabel2.TabIndex = 3
        Me.ThemedLabel2.Text = "From the list below, select the tasks you would like to apply:"
        '
        'ThemedListView1
        '
        Me.ThemedListView1.CheckBoxes = True
        Me.ThemedListView1.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.chTask, Me.chItems, Me.chStatus})
        Me.ThemedListView1.FullRowSelect = True
        Me.ThemedListView1.HideSelection = False
        Me.ThemedListView1.Location = New System.Drawing.Point(12, 104)
        Me.ThemedListView1.MultiSelect = False
        Me.ThemedListView1.Name = "ThemedListView1"
        Me.ThemedListView1.ShowItemToolTips = True
        Me.ThemedListView1.Size = New System.Drawing.Size(984, 240)
        Me.ThemedListView1.TabIndex = 4
        Me.ThemedListView1.UseCompatibleStateImageBehavior = False
        Me.ThemedListView1.View = System.Windows.Forms.View.Details
        '
        'chTask
        '
        Me.chTask.Text = "Task"
        Me.chTask.Width = 280
        '
        'chItems
        '
        Me.chItems.Text = "Items"
        Me.chItems.Width = 400
        '
        'chStatus
        '
        Me.chStatus.Text = "Status"
        Me.chStatus.Width = 280
        '
        'ThemedGroupBox1
        '
        Me.ThemedGroupBox1.Controls.Add(Me.btnBrowseMountDir)
        Me.ThemedGroupBox1.Controls.Add(Me.txtMountDir)
        Me.ThemedGroupBox1.Controls.Add(Me.lblMountDir)
        Me.ThemedGroupBox1.Controls.Add(Me.cbImageIndex)
        Me.ThemedGroupBox1.Controls.Add(Me.lblImageIndex)
        Me.ThemedGroupBox1.Controls.Add(Me.btnBrowseImage)
        Me.ThemedGroupBox1.Controls.Add(Me.txtImageFile)
        Me.ThemedGroupBox1.Controls.Add(Me.lblImageFile)
        Me.ThemedGroupBox1.Controls.Add(Me.rbMountImageFile)
        Me.ThemedGroupBox1.Controls.Add(Me.lblMountedImage)
        Me.ThemedGroupBox1.Controls.Add(Me.rbMountedImage)
        Me.ThemedGroupBox1.Controls.Add(Me.ThemedLabel3)
        Me.ThemedGroupBox1.Location = New System.Drawing.Point(12, 452)
        Me.ThemedGroupBox1.Name = "ThemedGroupBox1"
        Me.ThemedGroupBox1.Size = New System.Drawing.Size(984, 210)
        Me.ThemedGroupBox1.TabIndex = 6
        Me.ThemedGroupBox1.TabStop = False
        Me.ThemedGroupBox1.Text = "Target Image"
        '
        'btnBrowseMountDir
        '
        Me.btnBrowseMountDir.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.btnBrowseMountDir.Location = New System.Drawing.Point(886, 173)
        Me.btnBrowseMountDir.Name = "btnBrowseMountDir"
        Me.btnBrowseMountDir.Size = New System.Drawing.Size(85, 23)
        Me.btnBrowseMountDir.TabIndex = 11
        Me.btnBrowseMountDir.Text = "Browse..."
        Me.btnBrowseMountDir.UseVisualStyleBackColor = True
        '
        'txtMountDir
        '
        Me.txtMountDir.Location = New System.Drawing.Point(160, 174)
        Me.txtMountDir.Name = "txtMountDir"
        Me.txtMountDir.Size = New System.Drawing.Size(720, 21)
        Me.txtMountDir.TabIndex = 10
        '
        'lblMountDir
        '
        Me.lblMountDir.AutoSize = True
        Me.lblMountDir.Location = New System.Drawing.Point(35, 177)
        Me.lblMountDir.Name = "lblMountDir"
        Me.lblMountDir.Size = New System.Drawing.Size(87, 13)
        Me.lblMountDir.TabIndex = 9
        Me.lblMountDir.Text = "Mount directory:"
        '
        'cbImageIndex
        '
        Me.cbImageIndex.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbImageIndex.FormattingEnabled = True
        Me.cbImageIndex.Location = New System.Drawing.Point(160, 144)
        Me.cbImageIndex.Name = "cbImageIndex"
        Me.cbImageIndex.Size = New System.Drawing.Size(811, 21)
        Me.cbImageIndex.TabIndex = 8
        '
        'lblImageIndex
        '
        Me.lblImageIndex.AutoSize = True
        Me.lblImageIndex.Location = New System.Drawing.Point(35, 147)
        Me.lblImageIndex.Name = "lblImageIndex"
        Me.lblImageIndex.Size = New System.Drawing.Size(39, 13)
        Me.lblImageIndex.TabIndex = 7
        Me.lblImageIndex.Text = "Index:"
        '
        'btnBrowseImage
        '
        Me.btnBrowseImage.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.btnBrowseImage.Location = New System.Drawing.Point(886, 113)
        Me.btnBrowseImage.Name = "btnBrowseImage"
        Me.btnBrowseImage.Size = New System.Drawing.Size(85, 23)
        Me.btnBrowseImage.TabIndex = 6
        Me.btnBrowseImage.Text = "Browse..."
        Me.btnBrowseImage.UseVisualStyleBackColor = True
        '
        'txtImageFile
        '
        Me.txtImageFile.Location = New System.Drawing.Point(160, 114)
        Me.txtImageFile.Name = "txtImageFile"
        Me.txtImageFile.Size = New System.Drawing.Size(720, 21)
        Me.txtImageFile.TabIndex = 5
        '
        'lblImageFile
        '
        Me.lblImageFile.AutoSize = True
        Me.lblImageFile.Location = New System.Drawing.Point(35, 117)
        Me.lblImageFile.Name = "lblImageFile"
        Me.lblImageFile.Size = New System.Drawing.Size(58, 13)
        Me.lblImageFile.TabIndex = 4
        Me.lblImageFile.Text = "Image file:"
        '
        'rbMountImageFile
        '
        Me.rbMountImageFile.AutoSize = True
        Me.rbMountImageFile.Location = New System.Drawing.Point(17, 90)
        Me.rbMountImageFile.Name = "rbMountImageFile"
        Me.rbMountImageFile.Size = New System.Drawing.Size(243, 17)
        Me.rbMountImageFile.TabIndex = 3
        Me.rbMountImageFile.Text = "Mount an image file and apply the preset to it"
        Me.rbMountImageFile.UseVisualStyleBackColor = True
        '
        'lblMountedImage
        '
        Me.lblMountedImage.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblMountedImage.AutoEllipsis = True
        Me.lblMountedImage.Location = New System.Drawing.Point(35, 66)
        Me.lblMountedImage.Name = "lblMountedImage"
        Me.lblMountedImage.Size = New System.Drawing.Size(936, 15)
        Me.lblMountedImage.TabIndex = 2
        Me.lblMountedImage.Text = "No image is mounted in this project."
        '
        'rbMountedImage
        '
        Me.rbMountedImage.AutoSize = True
        Me.rbMountedImage.Checked = True
        Me.rbMountedImage.Location = New System.Drawing.Point(17, 44)
        Me.rbMountedImage.Name = "rbMountedImage"
        Me.rbMountedImage.Size = New System.Drawing.Size(187, 17)
        Me.rbMountedImage.TabIndex = 1
        Me.rbMountedImage.TabStop = True
        Me.rbMountedImage.Text = "The image mounted in this project"
        Me.rbMountedImage.UseVisualStyleBackColor = True
        '
        'ThemedLabel3
        '
        Me.ThemedLabel3.AutoSize = True
        Me.ThemedLabel3.Location = New System.Drawing.Point(14, 22)
        Me.ThemedLabel3.Name = "ThemedLabel3"
        Me.ThemedLabel3.Size = New System.Drawing.Size(149, 13)
        Me.ThemedLabel3.TabIndex = 0
        Me.ThemedLabel3.Text = "Image to apply the preset to:"
        '
        'grpPresetInfo
        '
        Me.grpPresetInfo.Controls.Add(Me.lblPresetInfo)
        Me.grpPresetInfo.Location = New System.Drawing.Point(12, 350)
        Me.grpPresetInfo.Name = "grpPresetInfo"
        Me.grpPresetInfo.Size = New System.Drawing.Size(984, 96)
        Me.grpPresetInfo.TabIndex = 5
        Me.grpPresetInfo.TabStop = False
        Me.grpPresetInfo.Text = "Preset Information"
        '
        'lblPresetInfo
        '
        Me.lblPresetInfo.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblPresetInfo.AutoEllipsis = True
        Me.lblPresetInfo.Location = New System.Drawing.Point(14, 20)
        Me.lblPresetInfo.Name = "lblPresetInfo"
        Me.lblPresetInfo.Size = New System.Drawing.Size(957, 68)
        Me.lblPresetInfo.TabIndex = 0
        Me.lblPresetInfo.Text = "Choose a preset to see its information."
        '
        'ofdPreset
        '
        Me.ofdPreset.Filter = "DISMTools Presets|*.dtpreset"
        '
        'ofdImage
        '
        Me.ofdImage.Filter = "Windows images|*.wim;*.vhd;*.vhdx"
        '
        'ImportDTPresetDialog
        '
        Me.AcceptButton = Me.OK_Button
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.CancelButton = Me.Cancel_Button
        Me.ClientSize = New System.Drawing.Size(1008, 712)
        Me.Controls.Add(Me.grpPresetInfo)
        Me.Controls.Add(Me.ThemedGroupBox1)
        Me.Controls.Add(Me.ThemedListView1)
        Me.Controls.Add(Me.btnBrowsePreset)
        Me.Controls.Add(Me.ThemedTextBox1)
        Me.Controls.Add(Me.ThemedLabel2)
        Me.Controls.Add(Me.ThemedLabel1)
        Me.Controls.Add(Me.ImageTaskHeader1)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "ImportDTPresetDialog"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Import DISMTools Preset"
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.ThemedGroupBox1.ResumeLayout(False)
        Me.ThemedGroupBox1.PerformLayout()
        Me.grpPresetInfo.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents OK_Button As DISMTools.ThemedButton
    Friend WithEvents Cancel_Button As DISMTools.ThemedButton
    Friend WithEvents ImageTaskHeader1 As DISMTools.ImageTaskHeader
    Friend WithEvents ThemedLabel1 As DISMTools.ThemedLabel
    Friend WithEvents ThemedTextBox1 As DISMTools.ThemedTextBox
    Friend WithEvents btnBrowsePreset As DISMTools.ThemedButton
    Friend WithEvents ThemedLabel2 As DISMTools.ThemedLabel
    Friend WithEvents ThemedListView1 As DISMTools.ThemedListView
    Friend WithEvents ThemedGroupBox1 As DISMTools.ThemedGroupBox
    Friend WithEvents ThemedLabel3 As DISMTools.ThemedLabel
    Friend WithEvents chTask As System.Windows.Forms.ColumnHeader
    Friend WithEvents chItems As System.Windows.Forms.ColumnHeader
    Friend WithEvents chStatus As System.Windows.Forms.ColumnHeader
    Friend WithEvents rbMountedImage As DISMTools.ThemedRadioButton
    Friend WithEvents lblMountedImage As DISMTools.ThemedLabel
    Friend WithEvents rbMountImageFile As DISMTools.ThemedRadioButton
    Friend WithEvents lblImageFile As DISMTools.ThemedLabel
    Friend WithEvents txtImageFile As DISMTools.ThemedTextBox
    Friend WithEvents btnBrowseImage As DISMTools.ThemedButton
    Friend WithEvents lblImageIndex As DISMTools.ThemedLabel
    Friend WithEvents cbImageIndex As DISMTools.ThemedComboBox
    Friend WithEvents lblMountDir As DISMTools.ThemedLabel
    Friend WithEvents txtMountDir As DISMTools.ThemedTextBox
    Friend WithEvents btnBrowseMountDir As DISMTools.ThemedButton
    Friend WithEvents grpPresetInfo As DISMTools.ThemedGroupBox
    Friend WithEvents lblPresetInfo As DISMTools.ThemedLabel
    Friend WithEvents ofdPreset As System.Windows.Forms.OpenFileDialog
    Friend WithEvents ofdImage As System.Windows.Forms.OpenFileDialog
    Friend WithEvents fbdMountDir As System.Windows.Forms.FolderBrowserDialog

End Class
