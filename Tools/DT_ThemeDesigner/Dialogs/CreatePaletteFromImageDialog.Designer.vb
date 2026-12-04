<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CreatePaletteFromImageDialog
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CreatePaletteFromImageDialog))
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel
        Me.OK_Button = New System.Windows.Forms.Button
        Me.Cancel_Button = New System.Windows.Forms.Button
        Me.Label1 = New System.Windows.Forms.Label
        Me.TextBox1 = New System.Windows.Forms.TextBox
        Me.btnBrowseImage = New System.Windows.Forms.Button
        Me.Label17 = New System.Windows.Forms.Label
        Me.Label16 = New System.Windows.Forms.Label
        Me.Label15 = New System.Windows.Forms.Label
        Me.Label14 = New System.Windows.Forms.Label
        Me.Label13 = New System.Windows.Forms.Label
        Me.Label12 = New System.Windows.Forms.Label
        Me.Label11 = New System.Windows.Forms.Label
        Me.Label10 = New System.Windows.Forms.Label
        Me.Label9 = New System.Windows.Forms.Label
        Me.Label8 = New System.Windows.Forms.Label
        Me.Label7 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.Label18 = New System.Windows.Forms.Label
        Me.flpColorPalette = New System.Windows.Forms.FlowLayoutPanel
        Me.Label19 = New System.Windows.Forms.Label
        Me.Label20 = New System.Windows.Forms.Label
        Me.gbColorDetails = New System.Windows.Forms.GroupBox
        Me.lblDetailColor = New System.Windows.Forms.Label
        Me.lblHex = New System.Windows.Forms.Label
        Me.lblHexValue = New System.Windows.Forms.Label
        Me.lblRgb = New System.Windows.Forms.Label
        Me.lblRgbValue = New System.Windows.Forms.Label
        Me.lblHsl = New System.Windows.Forms.Label
        Me.lblHslValue = New System.Windows.Forms.Label
        Me.lblPosition = New System.Windows.Forms.Label
        Me.lblPositionValue = New System.Windows.Forms.Label
        Me.ofdSourceImage = New System.Windows.Forms.OpenFileDialog
        Me.Label21 = New System.Windows.Forms.Label
        Me.Label22 = New System.Windows.Forms.Label
        Me.pbImageCloseup = New System.Windows.Forms.PictureBox
        Me.pbImagePreview = New System.Windows.Forms.PictureBox
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.TableLayoutPanel1.SuspendLayout()
        Me.gbColorDetails.SuspendLayout()
        CType(Me.pbImageCloseup, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pbImagePreview, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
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
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(858, 700)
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
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(14, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(41, 13)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Image:"
        '
        'TextBox1
        '
        Me.TextBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextBox1.Location = New System.Drawing.Point(61, 13)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(862, 21)
        Me.TextBox1.TabIndex = 2
        '
        'btnBrowseImage
        '
        Me.btnBrowseImage.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnBrowseImage.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.btnBrowseImage.Location = New System.Drawing.Point(929, 12)
        Me.btnBrowseImage.Name = "btnBrowseImage"
        Me.btnBrowseImage.Size = New System.Drawing.Size(75, 23)
        Me.btnBrowseImage.TabIndex = 3
        Me.btnBrowseImage.Text = "Browse..."
        Me.btnBrowseImage.UseVisualStyleBackColor = True
        '
        'Label17
        '
        Me.Label17.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label17.AutoEllipsis = True
        Me.Label17.Location = New System.Drawing.Point(750, 64)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(35, 13)
        Me.Label17.TabIndex = 9
        Me.Label17.Text = "4"
        Me.Label17.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label16
        '
        Me.Label16.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label16.AutoEllipsis = True
        Me.Label16.Location = New System.Drawing.Point(707, 64)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(35, 13)
        Me.Label16.TabIndex = 8
        Me.Label16.Text = "3"
        Me.Label16.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label15
        '
        Me.Label15.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label15.AutoEllipsis = True
        Me.Label15.Location = New System.Drawing.Point(664, 64)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(35, 13)
        Me.Label15.TabIndex = 7
        Me.Label15.Text = "2"
        Me.Label15.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label14
        '
        Me.Label14.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label14.AutoEllipsis = True
        Me.Label14.Location = New System.Drawing.Point(621, 64)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(35, 13)
        Me.Label14.TabIndex = 6
        Me.Label14.Text = "1"
        Me.Label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label13
        '
        Me.Label13.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label13.AutoEllipsis = True
        Me.Label13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label13.Location = New System.Drawing.Point(750, 37)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(37, 21)
        Me.Label13.TabIndex = 5
        '
        'Label12
        '
        Me.Label12.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label12.AutoEllipsis = True
        Me.Label12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label12.Location = New System.Drawing.Point(707, 37)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(37, 21)
        Me.Label12.TabIndex = 5
        '
        'Label11
        '
        Me.Label11.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label11.AutoEllipsis = True
        Me.Label11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label11.Location = New System.Drawing.Point(664, 37)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(37, 21)
        Me.Label11.TabIndex = 5
        '
        'Label10
        '
        Me.Label10.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label10.AutoEllipsis = True
        Me.Label10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label10.Location = New System.Drawing.Point(621, 37)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(37, 21)
        Me.Label10.TabIndex = 5
        '
        'Label9
        '
        Me.Label9.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label9.AutoEllipsis = True
        Me.Label9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label9.Location = New System.Drawing.Point(402, 37)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(37, 21)
        Me.Label9.TabIndex = 5
        '
        'Label8
        '
        Me.Label8.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label8.AutoEllipsis = True
        Me.Label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label8.Location = New System.Drawing.Point(621, 8)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(37, 21)
        Me.Label8.TabIndex = 5
        '
        'Label7
        '
        Me.Label7.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label7.AutoEllipsis = True
        Me.Label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label7.Location = New System.Drawing.Point(402, 8)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(37, 21)
        Me.Label7.TabIndex = 4
        '
        'Label3
        '
        Me.Label3.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(210, 41)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(184, 13)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "Background Color for Inner Sections:"
        '
        'Label4
        '
        Me.Label4.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(472, 12)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(95, 13)
        Me.Label4.TabIndex = 1
        Me.Label4.Text = "Foreground Color:"
        '
        'Label6
        '
        Me.Label6.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(472, 41)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(77, 13)
        Me.Label6.TabIndex = 1
        Me.Label6.Text = "Accent Colors:"
        '
        'Label2
        '
        Me.Label2.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(210, 12)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(95, 13)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Background Color:"
        '
        'Label5
        '
        Me.Label5.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label5.AutoEllipsis = True
        Me.Label5.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(17, 128)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(987, 32)
        Me.Label5.TabIndex = 10
        Me.Label5.Text = resources.GetString("Label5.Text")
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Location = New System.Drawing.Point(13, 164)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(73, 13)
        Me.Label18.TabIndex = 11
        Me.Label18.Text = "Color Palette:"
        '
        'flpColorPalette
        '
        Me.flpColorPalette.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.flpColorPalette.Location = New System.Drawing.Point(13, 181)
        Me.flpColorPalette.Name = "flpColorPalette"
        Me.flpColorPalette.Padding = New System.Windows.Forms.Padding(12)
        Me.flpColorPalette.Size = New System.Drawing.Size(991, 46)
        Me.flpColorPalette.TabIndex = 12
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Location = New System.Drawing.Point(13, 234)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(82, 13)
        Me.Label19.TabIndex = 11
        Me.Label19.Text = "Image Preview:"
        '
        'Label20
        '
        Me.Label20.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label20.AutoSize = True
        Me.Label20.Location = New System.Drawing.Point(806, 234)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(53, 13)
        Me.Label20.TabIndex = 11
        Me.Label20.Text = "Close-up:"
        '
        'gbColorDetails
        '
        Me.gbColorDetails.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gbColorDetails.Controls.Add(Me.lblDetailColor)
        Me.gbColorDetails.Controls.Add(Me.lblHex)
        Me.gbColorDetails.Controls.Add(Me.lblHexValue)
        Me.gbColorDetails.Controls.Add(Me.lblRgb)
        Me.gbColorDetails.Controls.Add(Me.lblRgbValue)
        Me.gbColorDetails.Controls.Add(Me.lblHsl)
        Me.gbColorDetails.Controls.Add(Me.lblHslValue)
        Me.gbColorDetails.Controls.Add(Me.lblPosition)
        Me.gbColorDetails.Controls.Add(Me.lblPositionValue)
        Me.gbColorDetails.Location = New System.Drawing.Point(809, 455)
        Me.gbColorDetails.Name = "gbColorDetails"
        Me.gbColorDetails.Size = New System.Drawing.Size(192, 176)
        Me.gbColorDetails.TabIndex = 15
        Me.gbColorDetails.TabStop = False
        Me.gbColorDetails.Text = "Color Details"
        '
        'lblDetailColor
        '
        Me.lblDetailColor.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblDetailColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblDetailColor.Location = New System.Drawing.Point(16, 24)
        Me.lblDetailColor.Name = "lblDetailColor"
        Me.lblDetailColor.Size = New System.Drawing.Size(160, 40)
        Me.lblDetailColor.TabIndex = 0
        '
        'lblHex
        '
        Me.lblHex.AutoSize = True
        Me.lblHex.Location = New System.Drawing.Point(13, 78)
        Me.lblHex.Name = "lblHex"
        Me.lblHex.Size = New System.Drawing.Size(30, 13)
        Me.lblHex.TabIndex = 1
        Me.lblHex.Text = "Hex:"
        '
        'lblHexValue
        '
        Me.lblHexValue.AutoSize = True
        Me.lblHexValue.Location = New System.Drawing.Point(72, 78)
        Me.lblHexValue.Name = "lblHexValue"
        Me.lblHexValue.Size = New System.Drawing.Size(11, 13)
        Me.lblHexValue.TabIndex = 2
        Me.lblHexValue.Text = "-"
        '
        'lblRgb
        '
        Me.lblRgb.AutoSize = True
        Me.lblRgb.Location = New System.Drawing.Point(13, 102)
        Me.lblRgb.Name = "lblRgb"
        Me.lblRgb.Size = New System.Drawing.Size(31, 13)
        Me.lblRgb.TabIndex = 3
        Me.lblRgb.Text = "RGB:"
        '
        'lblRgbValue
        '
        Me.lblRgbValue.AutoSize = True
        Me.lblRgbValue.Location = New System.Drawing.Point(72, 102)
        Me.lblRgbValue.Name = "lblRgbValue"
        Me.lblRgbValue.Size = New System.Drawing.Size(11, 13)
        Me.lblRgbValue.TabIndex = 4
        Me.lblRgbValue.Text = "-"
        '
        'lblHsl
        '
        Me.lblHsl.AutoSize = True
        Me.lblHsl.Location = New System.Drawing.Point(13, 126)
        Me.lblHsl.Name = "lblHsl"
        Me.lblHsl.Size = New System.Drawing.Size(29, 13)
        Me.lblHsl.TabIndex = 5
        Me.lblHsl.Text = "HSL:"
        '
        'lblHslValue
        '
        Me.lblHslValue.AutoSize = True
        Me.lblHslValue.Location = New System.Drawing.Point(72, 126)
        Me.lblHslValue.Name = "lblHslValue"
        Me.lblHslValue.Size = New System.Drawing.Size(11, 13)
        Me.lblHslValue.TabIndex = 6
        Me.lblHslValue.Text = "-"
        '
        'lblPosition
        '
        Me.lblPosition.AutoSize = True
        Me.lblPosition.Location = New System.Drawing.Point(13, 150)
        Me.lblPosition.Name = "lblPosition"
        Me.lblPosition.Size = New System.Drawing.Size(48, 13)
        Me.lblPosition.TabIndex = 7
        Me.lblPosition.Text = "Position:"
        '
        'lblPositionValue
        '
        Me.lblPositionValue.AutoSize = True
        Me.lblPositionValue.Location = New System.Drawing.Point(72, 150)
        Me.lblPositionValue.Name = "lblPositionValue"
        Me.lblPositionValue.Size = New System.Drawing.Size(11, 13)
        Me.lblPositionValue.TabIndex = 8
        Me.lblPositionValue.Text = "-"
        '
        'ofdSourceImage
        '
        Me.ofdSourceImage.Filter = "JPG files|*.jpg;*.jpeg|PNG files|*.png"
        '
        'Label21
        '
        Me.Label21.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label21.AutoEllipsis = True
        Me.Label21.BackColor = System.Drawing.Color.Black
        Me.Label21.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label21.Location = New System.Drawing.Point(707, 8)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(37, 21)
        Me.Label21.TabIndex = 5
        '
        'Label22
        '
        Me.Label22.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label22.AutoEllipsis = True
        Me.Label22.BackColor = System.Drawing.Color.White
        Me.Label22.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label22.Location = New System.Drawing.Point(750, 8)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(37, 21)
        Me.Label22.TabIndex = 5
        '
        'pbImageCloseup
        '
        Me.pbImageCloseup.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pbImageCloseup.BackColor = System.Drawing.Color.Black
        Me.pbImageCloseup.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pbImageCloseup.Location = New System.Drawing.Point(809, 256)
        Me.pbImageCloseup.Name = "pbImageCloseup"
        Me.pbImageCloseup.Size = New System.Drawing.Size(192, 192)
        Me.pbImageCloseup.TabIndex = 14
        Me.pbImageCloseup.TabStop = False
        '
        'pbImagePreview
        '
        Me.pbImagePreview.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pbImagePreview.BackColor = System.Drawing.Color.Black
        Me.pbImagePreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pbImagePreview.Location = New System.Drawing.Point(13, 256)
        Me.pbImagePreview.Name = "pbImagePreview"
        Me.pbImagePreview.Size = New System.Drawing.Size(790, 438)
        Me.pbImagePreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pbImagePreview.TabIndex = 13
        Me.pbImagePreview.TabStop = False
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.Controls.Add(Me.Label17)
        Me.Panel1.Controls.Add(Me.Label16)
        Me.Panel1.Controls.Add(Me.Label15)
        Me.Panel1.Controls.Add(Me.Label14)
        Me.Panel1.Controls.Add(Me.Label22)
        Me.Panel1.Controls.Add(Me.Label21)
        Me.Panel1.Controls.Add(Me.Label13)
        Me.Panel1.Controls.Add(Me.Label12)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.Label11)
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.Label10)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.Label9)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.Label8)
        Me.Panel1.Controls.Add(Me.Label7)
        Me.Panel1.Location = New System.Drawing.Point(10, 38)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(993, 82)
        Me.Panel1.TabIndex = 16
        '
        'CreatePaletteFromImageDialog
        '
        Me.AcceptButton = Me.OK_Button
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.CancelButton = Me.Cancel_Button
        Me.ClientSize = New System.Drawing.Size(1016, 741)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.gbColorDetails)
        Me.Controls.Add(Me.pbImageCloseup)
        Me.Controls.Add(Me.pbImagePreview)
        Me.Controls.Add(Me.flpColorPalette)
        Me.Controls.Add(Me.Label20)
        Me.Controls.Add(Me.Label19)
        Me.Controls.Add(Me.Label18)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.btnBrowseImage)
        Me.Controls.Add(Me.TextBox1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(800, 720)
        Me.Name = "CreatePaletteFromImageDialog"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Create Theme Palette from Image"
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.gbColorDetails.ResumeLayout(False)
        Me.gbColorDetails.PerformLayout()
        CType(Me.pbImageCloseup, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pbImagePreview, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents OK_Button As System.Windows.Forms.Button
    Friend WithEvents Cancel_Button As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents btnBrowseImage As System.Windows.Forms.Button
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents flpColorPalette As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents pbImagePreview As System.Windows.Forms.PictureBox
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents pbImageCloseup As System.Windows.Forms.PictureBox
    Friend WithEvents gbColorDetails As System.Windows.Forms.GroupBox
    Friend WithEvents lblDetailColor As System.Windows.Forms.Label
    Friend WithEvents lblHex As System.Windows.Forms.Label
    Friend WithEvents lblHexValue As System.Windows.Forms.Label
    Friend WithEvents lblRgb As System.Windows.Forms.Label
    Friend WithEvents lblRgbValue As System.Windows.Forms.Label
    Friend WithEvents lblHsl As System.Windows.Forms.Label
    Friend WithEvents lblHslValue As System.Windows.Forms.Label
    Friend WithEvents lblPosition As System.Windows.Forms.Label
    Friend WithEvents lblPositionValue As System.Windows.Forms.Label
    Friend WithEvents ofdSourceImage As System.Windows.Forms.OpenFileDialog
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents Panel1 As System.Windows.Forms.Panel

End Class
