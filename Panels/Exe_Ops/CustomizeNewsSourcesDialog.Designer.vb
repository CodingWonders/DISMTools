<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CustomizeNewsSourcesDialog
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
        Me.ThemedLabel1 = New DISMTools.ThemedLabel()
        Me.lvSources = New DISMTools.ThemedListView()
        Me.chSourceName = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.chSourceUri = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ThemedGroupBox1 = New DISMTools.ThemedGroupBox()
        Me.NoSourceSelectedPanel = New DISMTools.ThemedPanel()
        Me.ThemedLabel2 = New DISMTools.ThemedLabel()
        Me.SourceDetailsPanel = New DISMTools.ThemedPanel()
        Me.ThemedButton3 = New DISMTools.ThemedButton()
        Me.ThemedTextBox2 = New DISMTools.ThemedTextBox()
        Me.ThemedLabel4 = New DISMTools.ThemedLabel()
        Me.ThemedTextBox1 = New DISMTools.ThemedTextBox()
        Me.ThemedLabel3 = New DISMTools.ThemedLabel()
        Me.btnAddSource = New DISMTools.ThemedButton()
        Me.btnRemoveSource = New DISMTools.ThemedButton()
        Me.ThemedLabel5 = New DISMTools.ThemedLabel()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.ThemedGroupBox1.SuspendLayout()
        Me.NoSourceSelectedPanel.SuspendLayout()
        Me.SourceDetailsPanel.SuspendLayout()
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
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(546, 340)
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
        'ThemedLabel1
        '
        Me.ThemedLabel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ThemedLabel1.AutoEllipsis = True
        Me.ThemedLabel1.Location = New System.Drawing.Point(13, 13)
        Me.ThemedLabel1.Name = "ThemedLabel1"
        Me.ThemedLabel1.Size = New System.Drawing.Size(679, 30)
        Me.ThemedLabel1.TabIndex = 1
        Me.ThemedLabel1.Text = "Use this dialog to customize the news sources for which you would like to receive" & _
    " news in the home screen. Once you're done customizing the news sources, click O" & _
    "K to save your changes:"
        '
        'lvSources
        '
        Me.lvSources.CheckBoxes = True
        Me.lvSources.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.chSourceName, Me.chSourceUri})
        Me.lvSources.FullRowSelect = True
        Me.lvSources.Location = New System.Drawing.Point(12, 46)
        Me.lvSources.Name = "lvSources"
        Me.lvSources.Size = New System.Drawing.Size(680, 129)
        Me.lvSources.TabIndex = 2
        Me.lvSources.UseCompatibleStateImageBehavior = False
        Me.lvSources.View = System.Windows.Forms.View.Details
        '
        'chSourceName
        '
        Me.chSourceName.Text = "Source"
        Me.chSourceName.Width = 256
        '
        'chSourceUri
        '
        Me.chSourceUri.Text = "URL"
        Me.chSourceUri.Width = 384
        '
        'ThemedGroupBox1
        '
        Me.ThemedGroupBox1.Controls.Add(Me.NoSourceSelectedPanel)
        Me.ThemedGroupBox1.Controls.Add(Me.SourceDetailsPanel)
        Me.ThemedGroupBox1.Location = New System.Drawing.Point(12, 214)
        Me.ThemedGroupBox1.Name = "ThemedGroupBox1"
        Me.ThemedGroupBox1.Size = New System.Drawing.Size(680, 120)
        Me.ThemedGroupBox1.TabIndex = 3
        Me.ThemedGroupBox1.TabStop = False
        Me.ThemedGroupBox1.Text = "News Source Details"
        '
        'NoSourceSelectedPanel
        '
        Me.NoSourceSelectedPanel.Controls.Add(Me.ThemedLabel2)
        Me.NoSourceSelectedPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.NoSourceSelectedPanel.Location = New System.Drawing.Point(3, 17)
        Me.NoSourceSelectedPanel.Name = "NoSourceSelectedPanel"
        Me.NoSourceSelectedPanel.Size = New System.Drawing.Size(674, 100)
        Me.NoSourceSelectedPanel.TabIndex = 0
        '
        'ThemedLabel2
        '
        Me.ThemedLabel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ThemedLabel2.Location = New System.Drawing.Point(0, 0)
        Me.ThemedLabel2.Name = "ThemedLabel2"
        Me.ThemedLabel2.Size = New System.Drawing.Size(674, 100)
        Me.ThemedLabel2.TabIndex = 0
        Me.ThemedLabel2.Text = "Select a source from the list above to customize it."
        Me.ThemedLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'SourceDetailsPanel
        '
        Me.SourceDetailsPanel.Controls.Add(Me.ThemedButton3)
        Me.SourceDetailsPanel.Controls.Add(Me.ThemedTextBox2)
        Me.SourceDetailsPanel.Controls.Add(Me.ThemedLabel4)
        Me.SourceDetailsPanel.Controls.Add(Me.ThemedTextBox1)
        Me.SourceDetailsPanel.Controls.Add(Me.ThemedLabel3)
        Me.SourceDetailsPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SourceDetailsPanel.Location = New System.Drawing.Point(3, 17)
        Me.SourceDetailsPanel.Name = "SourceDetailsPanel"
        Me.SourceDetailsPanel.Size = New System.Drawing.Size(674, 100)
        Me.SourceDetailsPanel.TabIndex = 0
        '
        'ThemedButton3
        '
        Me.ThemedButton3.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.ThemedButton3.Location = New System.Drawing.Point(512, 45)
        Me.ThemedButton3.Name = "ThemedButton3"
        Me.ThemedButton3.Size = New System.Drawing.Size(134, 23)
        Me.ThemedButton3.TabIndex = 4
        Me.ThemedButton3.Text = "Validate Source URL"
        Me.ThemedButton3.UseVisualStyleBackColor = True
        '
        'ThemedTextBox2
        '
        Me.ThemedTextBox2.Location = New System.Drawing.Point(134, 46)
        Me.ThemedTextBox2.Name = "ThemedTextBox2"
        Me.ThemedTextBox2.Size = New System.Drawing.Size(372, 21)
        Me.ThemedTextBox2.TabIndex = 1
        '
        'ThemedLabel4
        '
        Me.ThemedLabel4.AutoSize = True
        Me.ThemedLabel4.Location = New System.Drawing.Point(28, 49)
        Me.ThemedLabel4.Name = "ThemedLabel4"
        Me.ThemedLabel4.Size = New System.Drawing.Size(66, 13)
        Me.ThemedLabel4.TabIndex = 0
        Me.ThemedLabel4.Text = "Source URL:"
        '
        'ThemedTextBox1
        '
        Me.ThemedTextBox1.Location = New System.Drawing.Point(134, 19)
        Me.ThemedTextBox1.Name = "ThemedTextBox1"
        Me.ThemedTextBox1.Size = New System.Drawing.Size(512, 21)
        Me.ThemedTextBox1.TabIndex = 1
        '
        'ThemedLabel3
        '
        Me.ThemedLabel3.AutoSize = True
        Me.ThemedLabel3.Location = New System.Drawing.Point(28, 22)
        Me.ThemedLabel3.Name = "ThemedLabel3"
        Me.ThemedLabel3.Size = New System.Drawing.Size(74, 13)
        Me.ThemedLabel3.TabIndex = 0
        Me.ThemedLabel3.Text = "Source Name:"
        '
        'btnAddSource
        '
        Me.btnAddSource.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.btnAddSource.Location = New System.Drawing.Point(536, 181)
        Me.btnAddSource.Name = "btnAddSource"
        Me.btnAddSource.Size = New System.Drawing.Size(75, 23)
        Me.btnAddSource.TabIndex = 4
        Me.btnAddSource.Text = "Add"
        Me.btnAddSource.UseVisualStyleBackColor = True
        '
        'btnRemoveSource
        '
        Me.btnRemoveSource.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.btnRemoveSource.Location = New System.Drawing.Point(617, 181)
        Me.btnRemoveSource.Name = "btnRemoveSource"
        Me.btnRemoveSource.Size = New System.Drawing.Size(75, 23)
        Me.btnRemoveSource.TabIndex = 4
        Me.btnRemoveSource.Text = "Remove"
        Me.btnRemoveSource.UseVisualStyleBackColor = True
        '
        'ThemedLabel5
        '
        Me.ThemedLabel5.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ThemedLabel5.AutoSize = True
        Me.ThemedLabel5.Location = New System.Drawing.Point(13, 186)
        Me.ThemedLabel5.Name = "ThemedLabel5"
        Me.ThemedLabel5.Size = New System.Drawing.Size(409, 13)
        Me.ThemedLabel5.TabIndex = 1
        Me.ThemedLabel5.Text = "Uncheck a news source above to not show news without removing the feed source."
        '
        'CustomizeNewsSourcesDialog
        '
        Me.AcceptButton = Me.OK_Button
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.CancelButton = Me.Cancel_Button
        Me.ClientSize = New System.Drawing.Size(704, 381)
        Me.Controls.Add(Me.btnRemoveSource)
        Me.Controls.Add(Me.btnAddSource)
        Me.Controls.Add(Me.ThemedGroupBox1)
        Me.Controls.Add(Me.lvSources)
        Me.Controls.Add(Me.ThemedLabel5)
        Me.Controls.Add(Me.ThemedLabel1)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "CustomizeNewsSourcesDialog"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Customize News Sources"
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.ThemedGroupBox1.ResumeLayout(False)
        Me.NoSourceSelectedPanel.ResumeLayout(False)
        Me.SourceDetailsPanel.ResumeLayout(False)
        Me.SourceDetailsPanel.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents OK_Button As DISMTools.ThemedButton
    Friend WithEvents Cancel_Button As DISMTools.ThemedButton
    Friend WithEvents ThemedLabel1 As DISMTools.ThemedLabel
    Friend WithEvents lvSources As DISMTools.ThemedListView
    Friend WithEvents chSourceName As System.Windows.Forms.ColumnHeader
    Friend WithEvents chSourceUri As System.Windows.Forms.ColumnHeader
    Friend WithEvents ThemedGroupBox1 As DISMTools.ThemedGroupBox
    Friend WithEvents SourceDetailsPanel As DISMTools.ThemedPanel
    Friend WithEvents ThemedButton3 As DISMTools.ThemedButton
    Friend WithEvents ThemedTextBox2 As DISMTools.ThemedTextBox
    Friend WithEvents ThemedLabel4 As DISMTools.ThemedLabel
    Friend WithEvents ThemedTextBox1 As DISMTools.ThemedTextBox
    Friend WithEvents ThemedLabel3 As DISMTools.ThemedLabel
    Friend WithEvents NoSourceSelectedPanel As DISMTools.ThemedPanel
    Friend WithEvents ThemedLabel2 As DISMTools.ThemedLabel
    Friend WithEvents btnAddSource As DISMTools.ThemedButton
    Friend WithEvents btnRemoveSource As DISMTools.ThemedButton
    Friend WithEvents ThemedLabel5 As DISMTools.ThemedLabel

End Class
