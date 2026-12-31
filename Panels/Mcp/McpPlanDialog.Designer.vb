<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class McpPlanDialog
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
        Me.components = New System.ComponentModel.Container()
        Me.lblIntro = New DISMTools.ThemedLabel()
        Me.lblImage = New DISMTools.ThemedLabel()
        Me.lvChanges = New DISMTools.ThemedListView()
        Me.txtWarnings = New DISMTools.ThemedTextBox()
        Me.lblReason = New DISMTools.ThemedLabel()
        Me.txtReason = New DISMTools.ThemedTextBox()
        Me.lblNotes = New DISMTools.ThemedLabel()
        Me.lblStatus = New DISMTools.ThemedLabel()
        Me.btnAccept = New DISMTools.ThemedButton()
        Me.btnReject = New DISMTools.ThemedButton()
        Me.btnExport = New DISMTools.ThemedButton()
        Me.sfdPreset = New System.Windows.Forms.SaveFileDialog()
        Me.chService = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.chSetting = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.chCurrent = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.chNew = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.tmrState = New System.Windows.Forms.Timer(Me.components)
        Me.SuspendLayout()
        '
        'lblIntro
        '
        Me.lblIntro.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblIntro.Location = New System.Drawing.Point(12, 12)
        Me.lblIntro.Name = "lblIntro"
        Me.lblIntro.Size = New System.Drawing.Size(696, 32)
        Me.lblIntro.TabIndex = 5
        Me.lblIntro.Text = "An AI agent wants to make these changes to the image of your project. Nothing will be changed until you accept them."
        '
        'lblImage
        '
        Me.lblImage.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblImage.AutoEllipsis = True
        Me.lblImage.Location = New System.Drawing.Point(12, 46)
        Me.lblImage.Name = "lblImage"
        Me.lblImage.Size = New System.Drawing.Size(696, 18)
        Me.lblImage.TabIndex = 6
        Me.lblImage.Text = "Image: {0} (index {1})"
        '
        'lvChanges
        '
        Me.lvChanges.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.chService, Me.chSetting, Me.chCurrent, Me.chNew})
        Me.lvChanges.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lvChanges.FullRowSelect = True
        Me.lvChanges.HideSelection = False
        Me.lvChanges.Location = New System.Drawing.Point(12, 70)
        Me.lvChanges.MultiSelect = False
        Me.lvChanges.Name = "lvChanges"
        Me.lvChanges.Size = New System.Drawing.Size(696, 190)
        Me.lvChanges.TabIndex = 0
        Me.lvChanges.UseCompatibleStateImageBehavior = False
        Me.lvChanges.View = System.Windows.Forms.View.Details
        '
        'txtWarnings
        '
        Me.txtWarnings.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtWarnings.Location = New System.Drawing.Point(12, 266)
        Me.txtWarnings.Multiline = True
        Me.txtWarnings.Name = "txtWarnings"
        Me.txtWarnings.ReadOnly = True
        Me.txtWarnings.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtWarnings.Size = New System.Drawing.Size(696, 58)
        Me.txtWarnings.TabIndex = 1
        '
        'lblReason
        '
        Me.lblReason.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblReason.Location = New System.Drawing.Point(12, 332)
        Me.lblReason.Name = "lblReason"
        Me.lblReason.Size = New System.Drawing.Size(696, 16)
        Me.lblReason.TabIndex = 7
        Me.lblReason.Text = "Reason given by the agent (the program has not checked it):"
        '
        'txtReason
        '
        Me.txtReason.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtReason.Location = New System.Drawing.Point(12, 350)
        Me.txtReason.Multiline = True
        Me.txtReason.Name = "txtReason"
        Me.txtReason.ReadOnly = True
        Me.txtReason.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtReason.Size = New System.Drawing.Size(696, 50)
        Me.txtReason.TabIndex = 2
        '
        'lblNotes
        '
        Me.lblNotes.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblNotes.Location = New System.Drawing.Point(12, 408)
        Me.lblNotes.Name = "lblNotes"
        Me.lblNotes.Size = New System.Drawing.Size(696, 34)
        Me.lblNotes.TabIndex = 8
        Me.lblNotes.Text = "Notes"
        '
        'lblStatus
        '
        Me.lblStatus.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblStatus.AutoEllipsis = True
        Me.lblStatus.Location = New System.Drawing.Point(188, 452)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(244, 18)
        Me.lblStatus.TabIndex = 9
        '
        'btnAccept
        '
        Me.btnAccept.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnAccept.Enabled = False
        Me.btnAccept.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.btnAccept.Location = New System.Drawing.Point(438, 446)
        Me.btnAccept.Name = "btnAccept"
        Me.btnAccept.Size = New System.Drawing.Size(150, 25)
        Me.btnAccept.TabIndex = 4
        Me.btnAccept.Text = "Accept and run"
        Me.btnAccept.UseVisualStyleBackColor = True
        '
        'btnReject
        '
        Me.btnReject.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnReject.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.btnReject.Location = New System.Drawing.Point(594, 446)
        Me.btnReject.Name = "btnReject"
        Me.btnReject.Size = New System.Drawing.Size(114, 25)
        Me.btnReject.TabIndex = 3
        Me.btnReject.Text = "Reject"
        Me.btnReject.UseVisualStyleBackColor = True
        '
        'btnExport
        '
        Me.btnExport.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.btnExport.Location = New System.Drawing.Point(12, 446)
        Me.btnExport.Name = "btnExport"
        Me.btnExport.Size = New System.Drawing.Size(170, 25)
        Me.btnExport.TabIndex = 10
        Me.btnExport.Text = "Save as preset..."
        Me.btnExport.UseVisualStyleBackColor = True
        '
        'sfdPreset
        '
        Me.sfdPreset.DefaultExt = "dtpreset"
        Me.sfdPreset.Filter = "DISMTools Presets|*.dtpreset"
        '
        'chService
        '
        Me.chService.Text = "Item"
        Me.chService.Width = 300
        '
        'chSetting
        '
        Me.chSetting.Text = "Setting"
        Me.chSetting.Width = 170
        '
        'chCurrent
        '
        Me.chCurrent.Text = "Current value"
        Me.chCurrent.Width = 105
        '
        'chNew
        '
        Me.chNew.Text = "New value"
        Me.chNew.Width = 105
        '
        'tmrState
        '
        Me.tmrState.Interval = 500
        '
        'McpPlanDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.ClientSize = New System.Drawing.Size(720, 481)
        Me.Controls.Add(Me.lvChanges)
        Me.Controls.Add(Me.txtWarnings)
        Me.Controls.Add(Me.txtReason)
        Me.Controls.Add(Me.btnReject)
        Me.Controls.Add(Me.btnAccept)
        Me.Controls.Add(Me.btnExport)
        Me.Controls.Add(Me.lblIntro)
        Me.Controls.Add(Me.lblImage)
        Me.Controls.Add(Me.lblReason)
        Me.Controls.Add(Me.lblNotes)
        Me.Controls.Add(Me.lblStatus)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(600, 440)
        Me.Name = "McpPlanDialog"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Changes proposed by an AI agent"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblIntro As DISMTools.ThemedLabel
    Friend WithEvents lblImage As DISMTools.ThemedLabel
    Friend WithEvents lvChanges As DISMTools.ThemedListView
    Friend WithEvents txtWarnings As DISMTools.ThemedTextBox
    Friend WithEvents lblReason As DISMTools.ThemedLabel
    Friend WithEvents txtReason As DISMTools.ThemedTextBox
    Friend WithEvents lblNotes As DISMTools.ThemedLabel
    Friend WithEvents lblStatus As DISMTools.ThemedLabel
    Friend WithEvents btnAccept As DISMTools.ThemedButton
    Friend WithEvents btnReject As DISMTools.ThemedButton
    Friend WithEvents btnExport As DISMTools.ThemedButton
    Friend WithEvents sfdPreset As System.Windows.Forms.SaveFileDialog
    Friend WithEvents chService As System.Windows.Forms.ColumnHeader
    Friend WithEvents chSetting As System.Windows.Forms.ColumnHeader
    Friend WithEvents chCurrent As System.Windows.Forms.ColumnHeader
    Friend WithEvents chNew As System.Windows.Forms.ColumnHeader
    Friend WithEvents tmrState As System.Windows.Forms.Timer

End Class
