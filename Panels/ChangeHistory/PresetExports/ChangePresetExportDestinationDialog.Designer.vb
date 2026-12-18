<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ChangePresetExportDestinationDialog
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ChangePresetExportDestinationDialog))
        Me.ThemedLabel1 = New DISMTools.ThemedLabel()
        Me.linkDTPreset = New DISMTools.ThemedLinkLabel()
        Me.linkNTLitePreset = New DISMTools.ThemedLinkLabel()
        Me.PictureBox2 = New DISMTools.ThemedPictureBox()
        Me.ThemedPictureBox1 = New DISMTools.ThemedPictureBox()
        Me.lblDTPresetDesc = New DISMTools.ThemedLabel()
        Me.lblNTLitePresetDesc = New DISMTools.ThemedLabel()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ThemedPictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ThemedLabel1
        '
        Me.ThemedLabel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ThemedLabel1.AutoEllipsis = True
        Me.ThemedLabel1.Location = New System.Drawing.Point(13, 13)
        Me.ThemedLabel1.Name = "ThemedLabel1"
        Me.ThemedLabel1.Size = New System.Drawing.Size(679, 30)
        Me.ThemedLabel1.TabIndex = 0
        Me.ThemedLabel1.Text = "You can export the changes you made to this Windows image to a preset file you ca" & _
    "n use on other images. Choose the format with which you would like to export you" & _
    "r changes:"
        '
        'linkDTPreset
        '
        Me.linkDTPreset.AutoSize = True
        Me.linkDTPreset.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.linkDTPreset.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline
        Me.linkDTPreset.LinkColor = System.Drawing.Color.DodgerBlue
        Me.linkDTPreset.Location = New System.Drawing.Point(121, 67)
        Me.linkDTPreset.Name = "linkDTPreset"
        Me.linkDTPreset.Size = New System.Drawing.Size(129, 13)
        Me.linkDTPreset.TabIndex = 1
        Me.linkDTPreset.TabStop = True
        Me.linkDTPreset.Text = "DISMTools Preset File"
        '
        'linkNTLitePreset
        '
        Me.linkNTLitePreset.AutoSize = True
        Me.linkNTLitePreset.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.linkNTLitePreset.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline
        Me.linkNTLitePreset.LinkColor = System.Drawing.Color.DodgerBlue
        Me.linkNTLitePreset.Location = New System.Drawing.Point(121, 121)
        Me.linkNTLitePreset.Name = "linkNTLitePreset"
        Me.linkNTLitePreset.Size = New System.Drawing.Size(82, 13)
        Me.linkNTLitePreset.TabIndex = 1
        Me.linkNTLitePreset.TabStop = True
        Me.linkNTLitePreset.Text = "NTLite Preset"
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = Global.DISMTools.My.Resources.Resources.dt_preset
        Me.PictureBox2.Location = New System.Drawing.Point(63, 66)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(48, 48)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.PictureBox2.TabIndex = 3
        Me.PictureBox2.TabStop = False
        '
        'ThemedPictureBox1
        '
        Me.ThemedPictureBox1.Image = Global.DISMTools.My.Resources.Resources.ntlite_preset
        Me.ThemedPictureBox1.Location = New System.Drawing.Point(63, 120)
        Me.ThemedPictureBox1.Name = "ThemedPictureBox1"
        Me.ThemedPictureBox1.Size = New System.Drawing.Size(48, 48)
        Me.ThemedPictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.ThemedPictureBox1.TabIndex = 3
        Me.ThemedPictureBox1.TabStop = False
        '
        'lblDTPresetDesc
        '
        Me.lblDTPresetDesc.AutoEllipsis = True
        Me.lblDTPresetDesc.Location = New System.Drawing.Point(121, 84)
        Me.lblDTPresetDesc.Name = "lblDTPresetDesc"
        Me.lblDTPresetDesc.Size = New System.Drawing.Size(518, 30)
        Me.lblDTPresetDesc.TabIndex = 0
        Me.lblDTPresetDesc.Text = resources.GetString("lblDTPresetDesc.Text")
        '
        'lblNTLitePresetDesc
        '
        Me.lblNTLitePresetDesc.AutoEllipsis = True
        Me.lblNTLitePresetDesc.Location = New System.Drawing.Point(121, 138)
        Me.lblNTLitePresetDesc.Name = "lblNTLitePresetDesc"
        Me.lblNTLitePresetDesc.Size = New System.Drawing.Size(518, 30)
        Me.lblNTLitePresetDesc.TabIndex = 0
        Me.lblNTLitePresetDesc.Text = "Use this option if you want to use the preset in other images managed from NTLite" & _
    ". Resources that were involved in your selected changes will not be packed."
        '
        'ChangePresetExportDestinationDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.ClientSize = New System.Drawing.Size(704, 201)
        Me.Controls.Add(Me.ThemedPictureBox1)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.linkNTLitePreset)
        Me.Controls.Add(Me.linkDTPreset)
        Me.Controls.Add(Me.lblNTLitePresetDesc)
        Me.Controls.Add(Me.lblDTPresetDesc)
        Me.Controls.Add(Me.ThemedLabel1)
        Me.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "ChangePresetExportDestinationDialog"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Export Changes to Preset"
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ThemedPictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ThemedLabel1 As DISMTools.ThemedLabel
    Friend WithEvents linkDTPreset As DISMTools.ThemedLinkLabel
    Friend WithEvents linkNTLitePreset As DISMTools.ThemedLinkLabel
    Friend WithEvents PictureBox2 As DISMTools.ThemedPictureBox
    Friend WithEvents ThemedPictureBox1 As DISMTools.ThemedPictureBox
    Friend WithEvents lblDTPresetDesc As DISMTools.ThemedLabel
    Friend WithEvents lblNTLitePresetDesc As DISMTools.ThemedLabel

End Class
