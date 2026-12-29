<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PECustomizerDialog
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(PECustomizerDialog))
        Dim ListViewItem1 As System.Windows.Forms.ListViewItem = New System.Windows.Forms.ListViewItem(New String() {"install.wim", "7.83 GB", "29/07/2026"}, -1)
        Dim ListViewItem2 As System.Windows.Forms.ListViewItem = New System.Windows.Forms.ListViewItem(New String() {"install_apps.wim", "10.4 GB", "18/07/2026"}, -1)
        Me.TableLayoutPanel1 = New DISMTools.ThemedTableLayoutPanel()
        Me.OK_Button = New DISMTools.ThemedButton()
        Me.Cancel_Button = New DISMTools.ThemedButton()
        Me.Label1 = New DISMTools.ThemedLabel()
        Me.GroupBox1 = New DISMTools.ThemedGroupBox()
        Me.Button1 = New DISMTools.ThemedButton()
        Me.CheckBox1 = New DISMTools.ThemedCheckBox()
        Me.TextBox1 = New DISMTools.ThemedTextBox()
        Me.Label2 = New DISMTools.ThemedLabel()
        Me.CheckBox2 = New DISMTools.ThemedCheckBox()
        Me.CheckBox3 = New DISMTools.ThemedCheckBox()
        Me.CheckBox4 = New DISMTools.ThemedCheckBox()
        Me.Label3 = New DISMTools.ThemedLabel()
        Me.ComboBox1 = New DISMTools.ThemedComboBox()
        Me.Label4 = New DISMTools.ThemedLabel()
        Me.Label5 = New DISMTools.ThemedLabel()
        Me.ComboBox2 = New DISMTools.ThemedComboBox()
        Me.Label6 = New DISMTools.ThemedLabel()
        Me.NumericUpDown1 = New DISMTools.ThemedNumericUpDown()
        Me.Label7 = New DISMTools.ThemedLabel()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.CheckBox5 = New DISMTools.ThemedCheckBox()
        Me.Label8 = New DISMTools.ThemedLabel()
        Me.NumericUpDown2 = New DISMTools.ThemedNumericUpDown()
        Me.Label9 = New DISMTools.ThemedLabel()
        Me.ListView1 = New DISMTools.ThemedListView()
        Me.ColumnHeader1 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader2 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Label10 = New DISMTools.ThemedLabel()
        Me.TextBox2 = New DISMTools.ThemedTextBox()
        Me.DefaultPolicySaveButton = New DISMTools.ThemedButton()
        Me.TabControl1 = New DISMTools.ThemedTabControl()
        Me.TabPage1 = New DISMTools.ThemedTabPage()
        Me.TabPage2 = New DISMTools.ThemedTabPage()
        Me.TabPage3 = New DISMTools.ThemedTabPage()
        Me.Label11 = New DISMTools.ThemedLabel()
        Me.CheckBox6 = New DISMTools.ThemedCheckBox()
        Me.TabPage4 = New DISMTools.ThemedTabPage()
        Me.Label13 = New DISMTools.ThemedLabel()
        Me.Label12 = New DISMTools.ThemedLabel()
        Me.ComboBox3 = New DISMTools.ThemedComboBox()
        Me.TabPage5 = New DISMTools.ThemedTabPage()
        Me.GroupBox2 = New DISMTools.ThemedGroupBox()
        Me.ListView2 = New DISMTools.ThemedListView()
        Me.ColumnHeader3 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader4 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader5 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ComboBox4 = New DISMTools.ThemedComboBox()
        Me.ComboBox5 = New DISMTools.ThemedComboBox()
        Me.Label17 = New DISMTools.ThemedLabel()
        Me.Label16 = New DISMTools.ThemedLabel()
        Me.Label15 = New DISMTools.ThemedLabel()
        Me.CheckBox7 = New DISMTools.ThemedCheckBox()
        Me.Label14 = New DISMTools.ThemedLabel()
        Me.CheckBox8 = New DISMTools.ThemedCheckBox()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.NumericUpDown1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NumericUpDown2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabControl1.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        Me.TabPage2.SuspendLayout()
        Me.TabPage3.SuspendLayout()
        Me.TabPage4.SuspendLayout()
        Me.TabPage5.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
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
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(466, 432)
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
        Me.Label1.Location = New System.Drawing.Point(13, 13)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(287, 13)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Customize the Preinstallation Environment for this session:"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Button1)
        Me.GroupBox1.Controls.Add(Me.CheckBox1)
        Me.GroupBox1.Controls.Add(Me.TextBox1)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Location = New System.Drawing.Point(34, 38)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(556, 100)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Wallpaper"
        '
        'Button1
        '
        Me.Button1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.Button1.Location = New System.Drawing.Point(465, 40)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 23)
        Me.Button1.TabIndex = 4
        Me.Button1.Text = "Browse..."
        Me.Button1.UseVisualStyleBackColor = True
        '
        'CheckBox1
        '
        Me.CheckBox1.AutoSize = True
        Me.CheckBox1.Location = New System.Drawing.Point(19, 69)
        Me.CheckBox1.Name = "CheckBox1"
        Me.CheckBox1.Size = New System.Drawing.Size(199, 17)
        Me.CheckBox1.TabIndex = 3
        Me.CheckBox1.Text = "Use my current desktop background"
        Me.CheckBox1.UseVisualStyleBackColor = True
        '
        'TextBox1
        '
        Me.TextBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextBox1.Location = New System.Drawing.Point(19, 41)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.ReadOnly = True
        Me.TextBox1.Size = New System.Drawing.Size(440, 21)
        Me.TextBox1.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(16, 24)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(206, 13)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Path to custom wallpaper (JPG files only):"
        '
        'CheckBox2
        '
        Me.CheckBox2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CheckBox2.AutoEllipsis = True
        Me.CheckBox2.Location = New System.Drawing.Point(12, 12)
        Me.CheckBox2.Name = "CheckBox2"
        Me.CheckBox2.Size = New System.Drawing.Size(508, 17)
        Me.CheckBox2.TabIndex = 3
        Me.CheckBox2.Text = "Show version information on the top-left corner of the primary screen"
        Me.CheckBox2.UseVisualStyleBackColor = True
        '
        'CheckBox3
        '
        Me.CheckBox3.AutoSize = True
        Me.CheckBox3.Checked = True
        Me.CheckBox3.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckBox3.Location = New System.Drawing.Point(12, 12)
        Me.CheckBox3.Name = "CheckBox3"
        Me.CheckBox3.Size = New System.Drawing.Size(324, 17)
        Me.CheckBox3.TabIndex = 3
        Me.CheckBox3.Text = "Display images and groups in a WDS server in a graphical view"
        Me.CheckBox3.UseVisualStyleBackColor = True
        '
        'CheckBox4
        '
        Me.CheckBox4.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CheckBox4.AutoEllipsis = True
        Me.CheckBox4.CheckAlign = System.Drawing.ContentAlignment.TopLeft
        Me.CheckBox4.Checked = True
        Me.CheckBox4.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckBox4.Location = New System.Drawing.Point(12, 35)
        Me.CheckBox4.Name = "CheckBox4"
        Me.CheckBox4.Size = New System.Drawing.Size(502, 32)
        Me.CheckBox4.TabIndex = 3
        Me.CheckBox4.Text = "Show a report with hardware IDs of unknown devices when launching the Driver Inst" & _
    "allation Module"
        Me.CheckBox4.TextAlign = System.Drawing.ContentAlignment.TopLeft
        Me.CheckBox4.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label3.AutoEllipsis = True
        Me.Label3.Location = New System.Drawing.Point(9, 108)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(508, 13)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "Default partition table override:"
        '
        'ComboBox1
        '
        Me.ComboBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Items.AddRange(New Object() {"Do not use a partition table override", "Default to using a MBR partition table regardless of the firmware type", "Default to using a GPT partition table regardless of the firmware type"})
        Me.ComboBox1.Location = New System.Drawing.Point(9, 125)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(511, 21)
        Me.ComboBox1.TabIndex = 4
        Me.ComboBox1.Text = "Do not use a partition table override"
        '
        'Label4
        '
        Me.Label4.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label4.AutoEllipsis = True
        Me.Label4.Location = New System.Drawing.Point(28, 153)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(489, 13)
        Me.Label4.TabIndex = 1
        Me.Label4.Text = "Partition table overrides affect both disk configuration and boot file creation p" & _
    "rocedures taken."
        '
        'Label5
        '
        Me.Label5.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label5.AutoEllipsis = True
        Me.Label5.Location = New System.Drawing.Point(9, 176)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(508, 13)
        Me.Label5.TabIndex = 1
        Me.Label5.Text = "On supported UEFI systems with Secure Boot and Windows UEFI CA 2023 certificates:" & _
    ""
        '
        'ComboBox2
        '
        Me.ComboBox2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ComboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox2.FormattingEnabled = True
        Me.ComboBox2.Items.AddRange(New Object() {"Ask me which version of the boot binary to use", "Default to boot binaries signed with Microsoft Windows Production PCA 2011", "Default to boot binaries signed with Windows UEFI CA 2023, if available on my tar" & _
                "get image"})
        Me.ComboBox2.Location = New System.Drawing.Point(9, 192)
        Me.ComboBox2.Name = "ComboBox2"
        Me.ComboBox2.Size = New System.Drawing.Size(511, 21)
        Me.ComboBox2.TabIndex = 4
        Me.ComboBox2.Text = "Ask me which version of the boot binary to use"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(9, 40)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(455, 13)
        Me.Label6.TabIndex = 5
        Me.Label6.Text = "Amount of connection attempts that should be considered when connecting to a WDS " & _
    "server:"
        '
        'NumericUpDown1
        '
        Me.NumericUpDown1.Location = New System.Drawing.Point(199, 60)
        Me.NumericUpDown1.Maximum = New Decimal(New Integer() {16, 0, 0, 0})
        Me.NumericUpDown1.Minimum = New Decimal(New Integer() {2, 0, 0, 0})
        Me.NumericUpDown1.Name = "NumericUpDown1"
        Me.NumericUpDown1.Size = New System.Drawing.Size(58, 21)
        Me.NumericUpDown1.TabIndex = 6
        Me.NumericUpDown1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.NumericUpDown1.Value = New Decimal(New Integer() {5, 0, 0, 0})
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(263, 62)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(113, 13)
        Me.Label7.TabIndex = 5
        Me.Label7.Text = "connection attempt(s)"
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.Filter = "JPG files|*.jpg"
        '
        'CheckBox5
        '
        Me.CheckBox5.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CheckBox5.AutoEllipsis = True
        Me.CheckBox5.CheckAlign = System.Drawing.ContentAlignment.TopLeft
        Me.CheckBox5.Location = New System.Drawing.Point(12, 73)
        Me.CheckBox5.Name = "CheckBox5"
        Me.CheckBox5.Size = New System.Drawing.Size(508, 32)
        Me.CheckBox5.TabIndex = 3
        Me.CheckBox5.Text = "Copy unattended answer files specified in the ISO creator to the Sysprep director" & _
    "y of the target system"
        Me.CheckBox5.UseVisualStyleBackColor = True
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(9, 90)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(324, 13)
        Me.Label8.TabIndex = 5
        Me.Label8.Text = "Port to be used by PXE Helper clients to send requests by default:"
        '
        'NumericUpDown2
        '
        Me.NumericUpDown2.Location = New System.Drawing.Point(199, 110)
        Me.NumericUpDown2.Maximum = New Decimal(New Integer() {65535, 0, 0, 0})
        Me.NumericUpDown2.Minimum = New Decimal(New Integer() {80, 0, 0, 0})
        Me.NumericUpDown2.Name = "NumericUpDown2"
        Me.NumericUpDown2.Size = New System.Drawing.Size(177, 21)
        Me.NumericUpDown2.TabIndex = 6
        Me.NumericUpDown2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.NumericUpDown2.Value = New Decimal(New Integer() {8080, 0, 0, 0})
        '
        'Label9
        '
        Me.Label9.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label9.AutoEllipsis = True
        Me.Label9.Location = New System.Drawing.Point(12, 12)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(508, 13)
        Me.Label9.TabIndex = 5
        Me.Label9.Text = "Pick the default keyboard layout to use in the Preinstallation Environment from t" & _
    "he list below:"
        '
        'ListView1
        '
        Me.ListView1.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnHeader1, Me.ColumnHeader2})
        Me.ListView1.FullRowSelect = True
        Me.ListView1.Location = New System.Drawing.Point(12, 36)
        Me.ListView1.MultiSelect = False
        Me.ListView1.Name = "ListView1"
        Me.ListView1.Size = New System.Drawing.Size(508, 128)
        Me.ListView1.TabIndex = 7
        Me.ListView1.UseCompatibleStateImageBehavior = False
        Me.ListView1.View = System.Windows.Forms.View.Details
        '
        'ColumnHeader1
        '
        Me.ColumnHeader1.Text = "Layout Code"
        Me.ColumnHeader1.Width = 96
        '
        'ColumnHeader2
        '
        Me.ColumnHeader2.Text = "Layout Name"
        Me.ColumnHeader2.Width = 384
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(12, 174)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(207, 13)
        Me.Label10.TabIndex = 1
        Me.Label10.Text = "Layout code of selected keyboard layout:"
        '
        'TextBox2
        '
        Me.TextBox2.Location = New System.Drawing.Point(225, 171)
        Me.TextBox2.Name = "TextBox2"
        Me.TextBox2.ReadOnly = True
        Me.TextBox2.Size = New System.Drawing.Size(295, 21)
        Me.TextBox2.TabIndex = 8
        '
        'DefaultPolicySaveButton
        '
        Me.DefaultPolicySaveButton.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DefaultPolicySaveButton.Location = New System.Drawing.Point(12, 435)
        Me.DefaultPolicySaveButton.Name = "DefaultPolicySaveButton"
        Me.DefaultPolicySaveButton.Size = New System.Drawing.Size(160, 23)
        Me.DefaultPolicySaveButton.TabIndex = 9
        Me.DefaultPolicySaveButton.Text = "Save to default policies"
        Me.DefaultPolicySaveButton.UseVisualStyleBackColor = True
        '
        'TabControl1
        '
        Me.TabControl1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TabControl1.Controls.Add(Me.TabPage1)
        Me.TabControl1.Controls.Add(Me.TabPage2)
        Me.TabControl1.Controls.Add(Me.TabPage3)
        Me.TabControl1.Controls.Add(Me.TabPage4)
        Me.TabControl1.Controls.Add(Me.TabPage5)
        Me.TabControl1.Location = New System.Drawing.Point(34, 144)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(556, 282)
        Me.TabControl1.TabIndex = 10
        '
        'TabPage1
        '
        Me.TabPage1.AutoScroll = True
        Me.TabPage1.Controls.Add(Me.CheckBox8)
        Me.TabPage1.Controls.Add(Me.CheckBox2)
        Me.TabPage1.Controls.Add(Me.CheckBox4)
        Me.TabPage1.Controls.Add(Me.Label3)
        Me.TabPage1.Controls.Add(Me.Label4)
        Me.TabPage1.Controls.Add(Me.ComboBox1)
        Me.TabPage1.Controls.Add(Me.Label5)
        Me.TabPage1.Controls.Add(Me.ComboBox2)
        Me.TabPage1.Controls.Add(Me.CheckBox5)
        Me.TabPage1.Location = New System.Drawing.Point(4, 22)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(548, 256)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "General"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(9, 142)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(400, 13)
        Me.Label17.TabIndex = 7
        Me.Label17.Text = "When an SDS server has drivers for the computer:"
        '
        'ComboBox5
        '
        Me.ComboBox5.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ComboBox5.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox5.FormattingEnabled = True
        Me.ComboBox5.Items.AddRange(New Object() {"Ask me which drivers to include", "Always include all of them", "Never include them"})
        Me.ComboBox5.Location = New System.Drawing.Point(12, 162)
        Me.ComboBox5.Name = "ComboBox5"
        Me.ComboBox5.Size = New System.Drawing.Size(511, 21)
        Me.ComboBox5.TabIndex = 8
        '
        'TabPage2
        '
        Me.TabPage2.AutoScroll = True
        Me.TabPage2.Controls.Add(Me.CheckBox3)
        Me.TabPage2.Controls.Add(Me.Label6)
        Me.TabPage2.Controls.Add(Me.Label7)
        Me.TabPage2.Controls.Add(Me.NumericUpDown1)
        Me.TabPage2.Controls.Add(Me.NumericUpDown2)
        Me.TabPage2.Controls.Add(Me.Label8)
        Me.TabPage2.Controls.Add(Me.ComboBox5)
        Me.TabPage2.Controls.Add(Me.Label17)
        Me.TabPage2.Location = New System.Drawing.Point(4, 22)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(548, 256)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "PXE Helpers"
        Me.TabPage2.UseVisualStyleBackColor = True
        '
        'TabPage3
        '
        Me.TabPage3.AutoScroll = True
        Me.TabPage3.Controls.Add(Me.Label11)
        Me.TabPage3.Controls.Add(Me.CheckBox6)
        Me.TabPage3.Controls.Add(Me.Label9)
        Me.TabPage3.Controls.Add(Me.Label10)
        Me.TabPage3.Controls.Add(Me.TextBox2)
        Me.TabPage3.Controls.Add(Me.ListView1)
        Me.TabPage3.Location = New System.Drawing.Point(4, 22)
        Me.TabPage3.Name = "TabPage3"
        Me.TabPage3.Size = New System.Drawing.Size(548, 256)
        Me.TabPage3.TabIndex = 2
        Me.TabPage3.Text = "Keyboard Layouts"
        Me.TabPage3.UseVisualStyleBackColor = True
        '
        'Label11
        '
        Me.Label11.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label11.AutoEllipsis = True
        Me.Label11.Location = New System.Drawing.Point(28, 222)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(492, 13)
        Me.Label11.TabIndex = 10
        Me.Label11.Text = "This option will only take effect on images that don't have any answer files appl" & _
    "ied."
        '
        'CheckBox6
        '
        Me.CheckBox6.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CheckBox6.AutoEllipsis = True
        Me.CheckBox6.Location = New System.Drawing.Point(12, 198)
        Me.CheckBox6.Name = "CheckBox6"
        Me.CheckBox6.Size = New System.Drawing.Size(508, 17)
        Me.CheckBox6.TabIndex = 9
        Me.CheckBox6.Text = "Override keyboard layouts used by target images with the one I select here"
        Me.CheckBox6.UseVisualStyleBackColor = True
        '
        'TabPage4
        '
        Me.TabPage4.Controls.Add(Me.Label13)
        Me.TabPage4.Controls.Add(Me.Label12)
        Me.TabPage4.Controls.Add(Me.ComboBox3)
        Me.TabPage4.Location = New System.Drawing.Point(4, 22)
        Me.TabPage4.Name = "TabPage4"
        Me.TabPage4.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage4.Size = New System.Drawing.Size(548, 256)
        Me.TabPage4.TabIndex = 3
        Me.TabPage4.Text = "Unattended Deployments"
        Me.TabPage4.UseVisualStyleBackColor = True
        '
        'Label13
        '
        Me.Label13.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label13.AutoEllipsis = True
        Me.Label13.Location = New System.Drawing.Point(12, 60)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(508, 128)
        Me.Label13.TabIndex = 5
        Me.Label13.Text = resources.GetString("Label13.Text")
        Me.Label13.Visible = False
        '
        'Label12
        '
        Me.Label12.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label12.AutoEllipsis = True
        Me.Label12.Location = New System.Drawing.Point(12, 12)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(508, 13)
        Me.Label12.TabIndex = 5
        Me.Label12.Text = "If an unattended answer file exists in both the ISO file and the Windows image fi" & _
    "le:"
        '
        'ComboBox3
        '
        Me.ComboBox3.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ComboBox3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox3.FormattingEnabled = True
        Me.ComboBox3.Items.AddRange(New Object() {"Ask me how to resolve the conflict", "Handle the conflict by using the answer file of the ISO file", "Handle the conflict by using the answer file of the Windows image file"})
        Me.ComboBox3.Location = New System.Drawing.Point(12, 32)
        Me.ComboBox3.Name = "ComboBox3"
        Me.ComboBox3.Size = New System.Drawing.Size(511, 21)
        Me.ComboBox3.TabIndex = 6
        Me.ComboBox3.Text = "Ask me how to resolve the conflict"
        '
        'TabPage5
        '
        Me.TabPage5.Controls.Add(Me.GroupBox2)
        Me.TabPage5.Controls.Add(Me.CheckBox7)
        Me.TabPage5.Controls.Add(Me.Label14)
        Me.TabPage5.Location = New System.Drawing.Point(4, 22)
        Me.TabPage5.Name = "TabPage5"
        Me.TabPage5.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage5.Size = New System.Drawing.Size(548, 256)
        Me.TabPage5.TabIndex = 4
        Me.TabPage5.Text = "Installation Media"
        Me.TabPage5.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox2.Controls.Add(Me.ListView2)
        Me.GroupBox2.Controls.Add(Me.ComboBox4)
        Me.GroupBox2.Controls.Add(Me.Label16)
        Me.GroupBox2.Controls.Add(Me.Label15)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 71)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(508, 179)
        Me.GroupBox2.TabIndex = 8
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Image Selector Settings"
        '
        'ListView2
        '
        Me.ListView2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ListView2.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnHeader3, Me.ColumnHeader4, Me.ColumnHeader5})
        Me.ListView2.FullRowSelect = True
        Me.ListView2.GridLines = True
        Me.ListView2.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None
        Me.ListView2.Items.AddRange(New System.Windows.Forms.ListViewItem() {ListViewItem1, ListViewItem2})
        Me.ListView2.Location = New System.Drawing.Point(13, 113)
        Me.ListView2.Name = "ListView2"
        Me.ListView2.Size = New System.Drawing.Size(485, 60)
        Me.ListView2.TabIndex = 8
        Me.ListView2.UseCompatibleStateImageBehavior = False
        Me.ListView2.View = System.Windows.Forms.View.Details
        '
        'ColumnHeader3
        '
        Me.ColumnHeader3.Text = "File Name"
        Me.ColumnHeader3.Width = 256
        '
        'ColumnHeader4
        '
        Me.ColumnHeader4.Text = "Size"
        Me.ColumnHeader4.Width = 96
        '
        'ColumnHeader5
        '
        Me.ColumnHeader5.Text = "Last Modified"
        Me.ColumnHeader5.Width = 96
        '
        'ComboBox4
        '
        Me.ComboBox4.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ComboBox4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox4.FormattingEnabled = True
        Me.ComboBox4.Items.AddRange(New Object() {"Allow me to select the image file to deploy", "Automatically deploy the biggest image file", "Automatically deploy the most recent image file (based on file modification dates" & _
                ")"})
        Me.ComboBox4.Location = New System.Drawing.Point(13, 69)
        Me.ComboBox4.Name = "ComboBox4"
        Me.ComboBox4.Size = New System.Drawing.Size(485, 21)
        Me.ComboBox4.TabIndex = 7
        Me.ComboBox4.Text = "Allow me to select the image file to deploy"
        '
        'Label16
        '
        Me.Label16.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(10, 96)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(51, 13)
        Me.Label16.TabIndex = 6
        Me.Label16.Text = "Example:"
        '
        'Label15
        '
        Me.Label15.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label15.AutoEllipsis = True
        Me.Label15.Location = New System.Drawing.Point(10, 24)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(488, 42)
        Me.Label15.TabIndex = 6
        Me.Label15.Text = resources.GetString("Label15.Text")
        '
        'CheckBox7
        '
        Me.CheckBox7.AutoSize = True
        Me.CheckBox7.Location = New System.Drawing.Point(12, 48)
        Me.CheckBox7.Name = "CheckBox7"
        Me.CheckBox7.Size = New System.Drawing.Size(383, 17)
        Me.CheckBox7.TabIndex = 7
        Me.CheckBox7.Text = "Include boot images when scanning ISO files for available Windows images"
        Me.CheckBox7.UseVisualStyleBackColor = True
        '
        'Label14
        '
        Me.Label14.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label14.AutoEllipsis = True
        Me.Label14.Location = New System.Drawing.Point(12, 12)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(508, 30)
        Me.Label14.TabIndex = 6
        Me.Label14.Text = "Configure the behavior of the operating system installer when scanning your ISO f" & _
    "iles for available Windows images. These settings only take effect when performi" & _
    "ng local installations."
        '
        'CheckBox8
        '
        Me.CheckBox8.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CheckBox8.AutoEllipsis = True
        Me.CheckBox8.Location = New System.Drawing.Point(12, 219)
        Me.CheckBox8.Name = "CheckBox8"
        Me.CheckBox8.Size = New System.Drawing.Size(508, 17)
        Me.CheckBox8.TabIndex = 3
        Me.CheckBox8.Text = "Perform a full format of a system partition after selecting a disk"
        Me.CheckBox8.UseVisualStyleBackColor = True
        '
        'PECustomizerDialog
        '
        Me.AcceptButton = Me.OK_Button
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.CancelButton = Me.Cancel_Button
        Me.ClientSize = New System.Drawing.Size(624, 473)
        Me.Controls.Add(Me.TabControl1)
        Me.Controls.Add(Me.DefaultPolicySaveButton)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "PECustomizerDialog"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Customize Preinstallation Environment"
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.NumericUpDown1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NumericUpDown2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabControl1.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        Me.TabPage2.ResumeLayout(False)
        Me.TabPage2.PerformLayout()
        Me.TabPage3.ResumeLayout(False)
        Me.TabPage3.PerformLayout()
        Me.TabPage4.ResumeLayout(False)
        Me.TabPage5.ResumeLayout(False)
        Me.TabPage5.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents TableLayoutPanel1 As DISMTools.ThemedTableLayoutPanel
    Friend WithEvents OK_Button As DISMTools.ThemedButton
    Friend WithEvents Cancel_Button As DISMTools.ThemedButton
    Friend WithEvents Label1 As DISMTools.ThemedLabel
    Friend WithEvents GroupBox1 As DISMTools.ThemedGroupBox
    Friend WithEvents Button1 As DISMTools.ThemedButton
    Friend WithEvents CheckBox1 As DISMTools.ThemedCheckBox
    Friend WithEvents TextBox1 As DISMTools.ThemedTextBox
    Friend WithEvents Label2 As DISMTools.ThemedLabel
    Friend WithEvents CheckBox2 As DISMTools.ThemedCheckBox
    Friend WithEvents CheckBox3 As DISMTools.ThemedCheckBox
    Friend WithEvents CheckBox4 As DISMTools.ThemedCheckBox
    Friend WithEvents Label3 As DISMTools.ThemedLabel
    Friend WithEvents ComboBox1 As DISMTools.ThemedComboBox
    Friend WithEvents Label4 As DISMTools.ThemedLabel
    Friend WithEvents Label5 As DISMTools.ThemedLabel
    Friend WithEvents ComboBox2 As DISMTools.ThemedComboBox
    Friend WithEvents Label6 As DISMTools.ThemedLabel
    Friend WithEvents NumericUpDown1 As DISMTools.ThemedNumericUpDown
    Friend WithEvents Label7 As DISMTools.ThemedLabel
    Friend WithEvents OpenFileDialog1 As System.Windows.Forms.OpenFileDialog
    Friend WithEvents CheckBox5 As DISMTools.ThemedCheckBox
    Friend WithEvents Label8 As DISMTools.ThemedLabel
    Friend WithEvents NumericUpDown2 As DISMTools.ThemedNumericUpDown
    Friend WithEvents Label9 As DISMTools.ThemedLabel
    Friend WithEvents ListView1 As DISMTools.ThemedListView
    Friend WithEvents ColumnHeader1 As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColumnHeader2 As System.Windows.Forms.ColumnHeader
    Friend WithEvents Label10 As DISMTools.ThemedLabel
    Friend WithEvents TextBox2 As DISMTools.ThemedTextBox
    Friend WithEvents DefaultPolicySaveButton As DISMTools.ThemedButton
    Friend WithEvents TabControl1 As DISMTools.ThemedTabControl
    Friend WithEvents TabPage1 As DISMTools.ThemedTabPage
    Friend WithEvents TabPage2 As DISMTools.ThemedTabPage
    Friend WithEvents TabPage3 As DISMTools.ThemedTabPage
    Friend WithEvents Label11 As DISMTools.ThemedLabel
    Friend WithEvents CheckBox6 As DISMTools.ThemedCheckBox
    Friend WithEvents TabPage4 As DISMTools.ThemedTabPage
    Friend WithEvents Label12 As DISMTools.ThemedLabel
    Friend WithEvents ComboBox3 As DISMTools.ThemedComboBox
    Friend WithEvents Label13 As DISMTools.ThemedLabel
    Friend WithEvents TabPage5 As DISMTools.ThemedTabPage
    Friend WithEvents GroupBox2 As DISMTools.ThemedGroupBox
    Friend WithEvents ListView2 As DISMTools.ThemedListView
    Friend WithEvents ColumnHeader3 As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColumnHeader4 As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColumnHeader5 As System.Windows.Forms.ColumnHeader
    Friend WithEvents ComboBox4 As DISMTools.ThemedComboBox
    Friend WithEvents ComboBox5 As DISMTools.ThemedComboBox
    Friend WithEvents Label17 As DISMTools.ThemedLabel
    Friend WithEvents Label16 As DISMTools.ThemedLabel
    Friend WithEvents Label15 As DISMTools.ThemedLabel
    Friend WithEvents CheckBox7 As DISMTools.ThemedCheckBox
    Friend WithEvents Label14 As DISMTools.ThemedLabel
    Friend WithEvents CheckBox8 As DISMTools.ThemedCheckBox

End Class
