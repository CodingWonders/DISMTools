<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ImportNTLitePresetDialog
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
        Me.chItem = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.chDetails = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.chStatus = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ThemedGroupBox1 = New DISMTools.ThemedGroupBox()
        Me.cbImageIndex = New DISMTools.ThemedComboBox()
        Me.lblImageIndex = New DISMTools.ThemedLabel()
        Me.btnBrowseImage = New DISMTools.ThemedButton()
        Me.txtImageFile = New DISMTools.ThemedTextBox()
        Me.lblImageFile = New DISMTools.ThemedLabel()
        Me.lblTargetImage = New DISMTools.ThemedLabel()
        Me.ThemedLabel3 = New DISMTools.ThemedLabel()
        Me.ThemedGroupBox2 = New DISMTools.ThemedGroupBox()
        Me.lblPresetInfo = New DISMTools.ThemedLabel()
        Me.ofdPreset = New System.Windows.Forms.OpenFileDialog()
        Me.ofdImage = New System.Windows.Forms.OpenFileDialog()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.ThemedGroupBox1.SuspendLayout()
        Me.ThemedGroupBox2.SuspendLayout()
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
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(850, 564)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 1
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(146, 29)
        Me.TableLayoutPanel1.TabIndex = 0
        '
        'OK_Button
        '
        Me.OK_Button.Anchor = System.Windows.Forms.AnchorStyles.None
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
        Me.ImageTaskHeader1.ItemPicture = Global.DISMTools.My.Resources.Resources.ntlite_preset_32px
        Me.ImageTaskHeader1.ItemText = "Import NTLite Preset"
        Me.ImageTaskHeader1.Location = New System.Drawing.Point(0, 0)
        Me.ImageTaskHeader1.MaximumSize = New System.Drawing.Size(19200, 48)
        Me.ImageTaskHeader1.MinimumSize = New System.Drawing.Size(400, 48)
        Me.ImageTaskHeader1.Name = "ImageTaskHeader1"
        Me.ImageTaskHeader1.Size = New System.Drawing.Size(1008, 48)
        Me.ImageTaskHeader1.TabIndex = 1
        '
        'ThemedLabel1
        '
        Me.ThemedLabel1.AutoSize = True
        Me.ThemedLabel1.Location = New System.Drawing.Point(13, 58)
        Me.ThemedLabel1.Name = "ThemedLabel1"
        Me.ThemedLabel1.Size = New System.Drawing.Size(88, 13)
        Me.ThemedLabel1.TabIndex = 2
        Me.ThemedLabel1.Text = "Preset to import:"
        '
        'ThemedTextBox1
        '
        Me.ThemedTextBox1.Location = New System.Drawing.Point(108, 55)
        Me.ThemedTextBox1.Name = "ThemedTextBox1"
        Me.ThemedTextBox1.Size = New System.Drawing.Size(787, 21)
        Me.ThemedTextBox1.TabIndex = 3
        '
        'btnBrowsePreset
        '
        Me.btnBrowsePreset.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnBrowsePreset.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.btnBrowsePreset.Location = New System.Drawing.Point(901, 55)
        Me.btnBrowsePreset.Name = "btnBrowsePreset"
        Me.btnBrowsePreset.Size = New System.Drawing.Size(95, 23)
        Me.btnBrowsePreset.TabIndex = 4
        Me.btnBrowsePreset.Text = "Browse..."
        Me.btnBrowsePreset.UseVisualStyleBackColor = True
        '
        'ThemedLabel2
        '
        Me.ThemedLabel2.AutoSize = True
        Me.ThemedLabel2.Location = New System.Drawing.Point(13, 84)
        Me.ThemedLabel2.Name = "ThemedLabel2"
        Me.ThemedLabel2.Size = New System.Drawing.Size(295, 13)
        Me.ThemedLabel2.TabIndex = 2
        Me.ThemedLabel2.Text = "From the list below, select the tasks you would like to apply:"
        '
        'ThemedListView1
        '
        Me.ThemedListView1.CheckBoxes = True
        Me.ThemedListView1.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.chItem, Me.chDetails, Me.chStatus})
        Me.ThemedListView1.FullRowSelect = True
        Me.ThemedListView1.HideSelection = False
        Me.ThemedListView1.Location = New System.Drawing.Point(12, 104)
        Me.ThemedListView1.Name = "ThemedListView1"
        Me.ThemedListView1.ShowItemToolTips = True
        Me.ThemedListView1.Size = New System.Drawing.Size(984, 240)
        Me.ThemedListView1.TabIndex = 5
        Me.ThemedListView1.UseCompatibleStateImageBehavior = False
        Me.ThemedListView1.View = System.Windows.Forms.View.Details
        '
        'chItem
        '
        Me.chItem.Text = "Item"
        Me.chItem.Width = 300
        '
        'chDetails
        '
        Me.chDetails.Text = "Details"
        Me.chDetails.Width = 380
        '
        'chStatus
        '
        Me.chStatus.Text = "Status"
        Me.chStatus.Width = 280
        '
        'ThemedGroupBox1
        '
        Me.ThemedGroupBox1.Controls.Add(Me.cbImageIndex)
        Me.ThemedGroupBox1.Controls.Add(Me.lblImageIndex)
        Me.ThemedGroupBox1.Controls.Add(Me.btnBrowseImage)
        Me.ThemedGroupBox1.Controls.Add(Me.txtImageFile)
        Me.ThemedGroupBox1.Controls.Add(Me.lblImageFile)
        Me.ThemedGroupBox1.Controls.Add(Me.lblTargetImage)
        Me.ThemedGroupBox1.Controls.Add(Me.ThemedLabel3)
        Me.ThemedGroupBox1.Location = New System.Drawing.Point(12, 446)
        Me.ThemedGroupBox1.Name = "ThemedGroupBox1"
        Me.ThemedGroupBox1.Size = New System.Drawing.Size(984, 110)
        Me.ThemedGroupBox1.TabIndex = 7
        Me.ThemedGroupBox1.TabStop = False
        Me.ThemedGroupBox1.Text = "Target Image"
        '
        'cbImageIndex
        '
        Me.cbImageIndex.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbImageIndex.Enabled = False
        Me.cbImageIndex.FormattingEnabled = True
        Me.cbImageIndex.Location = New System.Drawing.Point(96, 76)
        Me.cbImageIndex.Name = "cbImageIndex"
        Me.cbImageIndex.Size = New System.Drawing.Size(450, 21)
        Me.cbImageIndex.TabIndex = 8
        '
        'lblImageIndex
        '
        Me.lblImageIndex.AutoSize = True
        Me.lblImageIndex.Location = New System.Drawing.Point(14, 79)
        Me.lblImageIndex.Name = "lblImageIndex"
        Me.lblImageIndex.Size = New System.Drawing.Size(39, 13)
        Me.lblImageIndex.TabIndex = 7
        Me.lblImageIndex.Text = "Index:"
        '
        'btnBrowseImage
        '
        Me.btnBrowseImage.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.btnBrowseImage.Location = New System.Drawing.Point(873, 46)
        Me.btnBrowseImage.Name = "btnBrowseImage"
        Me.btnBrowseImage.Size = New System.Drawing.Size(95, 23)
        Me.btnBrowseImage.TabIndex = 6
        Me.btnBrowseImage.Text = "Browse..."
        Me.btnBrowseImage.UseVisualStyleBackColor = True
        '
        'txtImageFile
        '
        Me.txtImageFile.Location = New System.Drawing.Point(96, 47)
        Me.txtImageFile.Name = "txtImageFile"
        Me.txtImageFile.Size = New System.Drawing.Size(771, 21)
        Me.txtImageFile.TabIndex = 5
        '
        'lblImageFile
        '
        Me.lblImageFile.AutoSize = True
        Me.lblImageFile.Location = New System.Drawing.Point(14, 50)
        Me.lblImageFile.Name = "lblImageFile"
        Me.lblImageFile.Size = New System.Drawing.Size(58, 13)
        Me.lblImageFile.TabIndex = 4
        Me.lblImageFile.Text = "Image file:"
        '
        'lblTargetImage
        '
        Me.lblTargetImage.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTargetImage.AutoEllipsis = True
        Me.lblTargetImage.Location = New System.Drawing.Point(169, 22)
        Me.lblTargetImage.Name = "lblTargetImage"
        Me.lblTargetImage.Size = New System.Drawing.Size(800, 13)
        Me.lblTargetImage.TabIndex = 3
        Me.lblTargetImage.Text = "No image is mounted in this project."
        '
        'ThemedLabel3
        '
        Me.ThemedLabel3.AutoSize = True
        Me.ThemedLabel3.Location = New System.Drawing.Point(14, 22)
        Me.ThemedLabel3.Name = "ThemedLabel3"
        Me.ThemedLabel3.Size = New System.Drawing.Size(149, 13)
        Me.ThemedLabel3.TabIndex = 2
        Me.ThemedLabel3.Text = "Image to apply the preset to:"
        '
        'ThemedGroupBox2
        '
        Me.ThemedGroupBox2.Controls.Add(Me.lblPresetInfo)
        Me.ThemedGroupBox2.Location = New System.Drawing.Point(12, 350)
        Me.ThemedGroupBox2.Name = "ThemedGroupBox2"
        Me.ThemedGroupBox2.Size = New System.Drawing.Size(984, 90)
        Me.ThemedGroupBox2.TabIndex = 6
        Me.ThemedGroupBox2.TabStop = False
        Me.ThemedGroupBox2.Text = "Preset Information"
        '
        'lblPresetInfo
        '
        Me.lblPresetInfo.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblPresetInfo.Location = New System.Drawing.Point(14, 20)
        Me.lblPresetInfo.Name = "lblPresetInfo"
        Me.lblPresetInfo.Size = New System.Drawing.Size(956, 66)
        Me.lblPresetInfo.TabIndex = 0
        Me.lblPresetInfo.Text = "Choose a preset to see its information."
        '
        'ofdPreset
        '
        Me.ofdPreset.Filter = "NTLite presets|*.xml"
        Me.ofdPreset.Title = "Choose an NTLite preset"
        '
        'ofdImage
        '
        Me.ofdImage.Filter = "WIM files|*.wim|VHD(X) files|*.vhd;*.vhdx"
        Me.ofdImage.Title = "Choose the image to apply the preset to"
        '
        'ImportNTLitePresetDialog
        '
        Me.AcceptButton = Me.OK_Button
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.CancelButton = Me.Cancel_Button
        Me.ClientSize = New System.Drawing.Size(1008, 601)
        Me.Controls.Add(Me.ThemedGroupBox2)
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
        Me.Name = "ImportNTLitePresetDialog"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Import NTLite Preset"
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.ThemedGroupBox1.ResumeLayout(False)
        Me.ThemedGroupBox1.PerformLayout()
        Me.ThemedGroupBox2.ResumeLayout(False)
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
    Friend WithEvents chItem As System.Windows.Forms.ColumnHeader
    Friend WithEvents chDetails As System.Windows.Forms.ColumnHeader
    Friend WithEvents chStatus As System.Windows.Forms.ColumnHeader
    Friend WithEvents lblTargetImage As DISMTools.ThemedLabel
    Friend WithEvents lblImageFile As DISMTools.ThemedLabel
    Friend WithEvents txtImageFile As DISMTools.ThemedTextBox
    Friend WithEvents btnBrowseImage As DISMTools.ThemedButton
    Friend WithEvents lblImageIndex As DISMTools.ThemedLabel
    Friend WithEvents cbImageIndex As DISMTools.ThemedComboBox
    Friend WithEvents ThemedGroupBox2 As DISMTools.ThemedGroupBox
    Friend WithEvents lblPresetInfo As DISMTools.ThemedLabel
    Friend WithEvents ofdPreset As System.Windows.Forms.OpenFileDialog
    Friend WithEvents ofdImage As System.Windows.Forms.OpenFileDialog

End Class
