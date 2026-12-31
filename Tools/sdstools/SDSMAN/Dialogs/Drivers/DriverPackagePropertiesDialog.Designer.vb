Namespace Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class DriverPackagePropertiesDialog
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
            Me.tabProperties = New SdsManager.ThemedTabControl()
            Me.tpGeneral = New SdsManager.ThemedTabPage()
            Me.tblGeneral = New SdsManager.ThemedTableLayoutPanel()
            Me.picPackage = New SdsManager.ThemedPictureBox()
            Me.txtName = New SdsManager.ThemedTextBox()
            Me.sepName = New SdsManager.ThemedPanel()
            Me.chkEnabled = New SdsManager.ThemedCheckBox()
            Me.lblProviderCaption = New SdsManager.ThemedLabel()
            Me.lblProvider = New SdsManager.ThemedLabel()
            Me.lblClassCaption = New SdsManager.ThemedLabel()
            Me.lblClass = New SdsManager.ThemedLabel()
            Me.lblClassGuidCaption = New SdsManager.ThemedLabel()
            Me.lblClassGuid = New SdsManager.ThemedLabel()
            Me.lblVersionCaption = New SdsManager.ThemedLabel()
            Me.lblVersion = New SdsManager.ThemedLabel()
            Me.lblDateCaption = New SdsManager.ThemedLabel()
            Me.lblDate = New SdsManager.ThemedLabel()
            Me.lblArchitectureCaption = New SdsManager.ThemedLabel()
            Me.lblArchitecture = New SdsManager.ThemedLabel()
            Me.sepTraits = New SdsManager.ThemedPanel()
            Me.lblSignedCaption = New SdsManager.ThemedLabel()
            Me.lblSigned = New SdsManager.ThemedLabel()
            Me.lblBootCriticalCaption = New SdsManager.ThemedLabel()
            Me.lblBootCritical = New SdsManager.ThemedLabel()
            Me.lblSizeCaption = New SdsManager.ThemedLabel()
            Me.lblSize = New SdsManager.ThemedLabel()
            Me.lblImportedCaption = New SdsManager.ThemedLabel()
            Me.lblImported = New SdsManager.ThemedLabel()
            Me.sepFiles = New SdsManager.ThemedPanel()
            Me.lblIdCaption = New SdsManager.ThemedLabel()
            Me.lblId = New SdsManager.ThemedLabel()
            Me.lblInfCaption = New SdsManager.ThemedLabel()
            Me.lblInf = New SdsManager.ThemedLabel()
            Me.lblCatalogCaption = New SdsManager.ThemedLabel()
            Me.lblCatalog = New SdsManager.ThemedLabel()
            Me.lblLocationCaption = New SdsManager.ThemedLabel()
            Me.lblLocation = New SdsManager.ThemedLabel()
            Me.tpDrivers = New SdsManager.ThemedTabPage()
            Me.tblDrivers = New SdsManager.ThemedTableLayoutPanel()
            Me.lblDriversIntro = New SdsManager.ThemedLabel()
            Me.lvHardwareIds = New SdsManager.ThemedListView()
            Me.colHardwareId = New System.Windows.Forms.ColumnHeader()
            Me.colHardwareDescription = New System.Windows.Forms.ColumnHeader()
            Me.tpGroups = New SdsManager.ThemedTabPage()
            Me.tblGroups = New SdsManager.ThemedTableLayoutPanel()
            Me.lblGroupsIntro = New SdsManager.ThemedLabel()
            Me.lvGroups = New SdsManager.ThemedListView()
            Me.colGroup = New System.Windows.Forms.ColumnHeader()
            Me.colGroupDescription = New System.Windows.Forms.ColumnHeader()
            Me.tblGroupButtons = New SdsManager.ThemedTableLayoutPanel()
            Me.cboAddGroup = New SdsManager.ThemedComboBox()
            Me.btnAddGroup = New SdsManager.ThemedButton()
            Me.btnRemoveGroup = New SdsManager.ThemedButton()
            Me.tpAllSettings = New SdsManager.ThemedTabPage()
            Me.pgSettings = New System.Windows.Forms.PropertyGrid()
            Me.pnlJson = New SdsManager.ThemedFlowLayoutPanel()
            Me.btnCopyJson = New SdsManager.ThemedButton()
            Me.lblError = New SdsManager.ThemedLabel()
            Me.pnlButtons = New SdsManager.ThemedFlowLayoutPanel()
            Me.btnApply = New SdsManager.ThemedButton()
            Me.btnCancel = New SdsManager.ThemedButton()
            Me.btnOk = New SdsManager.ThemedButton()
            Me.pnlBody.SuspendLayout()
            Me.tabProperties.SuspendLayout()
            Me.tpGeneral.SuspendLayout()
            Me.tblGeneral.SuspendLayout()
            Me.tpDrivers.SuspendLayout()
            Me.tblDrivers.SuspendLayout()
            Me.tpGroups.SuspendLayout()
            Me.tblGroups.SuspendLayout()
            Me.tblGroupButtons.SuspendLayout()
            Me.tpAllSettings.SuspendLayout()
            Me.pnlJson.SuspendLayout()
            Me.pnlButtons.SuspendLayout()
            CType(Me.picPackage, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'pnlBody
            '
            Me.pnlBody.Controls.Add(Me.tabProperties)
            Me.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlBody.Location = New System.Drawing.Point(0, 0)
            Me.pnlBody.Name = "pnlBody"
            Me.pnlBody.Padding = New System.Windows.Forms.Padding(12, 12, 12, 0)
            Me.pnlBody.Size = New System.Drawing.Size(424, 546)
            Me.pnlBody.TabIndex = 0
            '
            'tabProperties
            '
            Me.tabProperties.Controls.Add(Me.tpGeneral)
            Me.tabProperties.Controls.Add(Me.tpDrivers)
            Me.tabProperties.Controls.Add(Me.tpGroups)
            Me.tabProperties.Controls.Add(Me.tpAllSettings)
            Me.tabProperties.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabProperties.Location = New System.Drawing.Point(12, 12)
            Me.tabProperties.Name = "tabProperties"
            Me.tabProperties.Padding = New System.Drawing.Point(8, 4)
            Me.tabProperties.SelectedIndex = 0
            Me.tabProperties.Size = New System.Drawing.Size(400, 534)
            Me.tabProperties.TabIndex = 0
            '
            'tpGeneral
            '
            Me.tpGeneral.AutoScroll = True
            Me.tpGeneral.BackColor = System.Drawing.Color.White
            Me.tpGeneral.Controls.Add(Me.tblGeneral)
            Me.tpGeneral.Location = New System.Drawing.Point(4, 26)
            Me.tpGeneral.Name = "tpGeneral"
            Me.tpGeneral.Padding = New System.Windows.Forms.Padding(12)
            Me.tpGeneral.Size = New System.Drawing.Size(392, 504)
            Me.tpGeneral.TabIndex = 0
            Me.tpGeneral.Text = "General"
            '
            'tblGeneral
            '
            Me.tblGeneral.AutoSize = True
            Me.tblGeneral.ColumnCount = 2
            Me.tblGeneral.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 128.0!))
            Me.tblGeneral.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tblGeneral.Controls.Add(Me.picPackage, 0, 0)
            Me.tblGeneral.Controls.Add(Me.txtName, 1, 0)
            Me.tblGeneral.Controls.Add(Me.sepName, 0, 1)
            Me.tblGeneral.Controls.Add(Me.chkEnabled, 0, 2)
            Me.tblGeneral.Controls.Add(Me.lblProviderCaption, 0, 3)
            Me.tblGeneral.Controls.Add(Me.lblProvider, 1, 3)
            Me.tblGeneral.Controls.Add(Me.lblClassCaption, 0, 4)
            Me.tblGeneral.Controls.Add(Me.lblClass, 1, 4)
            Me.tblGeneral.Controls.Add(Me.lblClassGuidCaption, 0, 5)
            Me.tblGeneral.Controls.Add(Me.lblClassGuid, 1, 5)
            Me.tblGeneral.Controls.Add(Me.lblVersionCaption, 0, 6)
            Me.tblGeneral.Controls.Add(Me.lblVersion, 1, 6)
            Me.tblGeneral.Controls.Add(Me.lblDateCaption, 0, 7)
            Me.tblGeneral.Controls.Add(Me.lblDate, 1, 7)
            Me.tblGeneral.Controls.Add(Me.lblArchitectureCaption, 0, 8)
            Me.tblGeneral.Controls.Add(Me.lblArchitecture, 1, 8)
            Me.tblGeneral.Controls.Add(Me.sepTraits, 0, 9)
            Me.tblGeneral.Controls.Add(Me.lblSignedCaption, 0, 10)
            Me.tblGeneral.Controls.Add(Me.lblSigned, 1, 10)
            Me.tblGeneral.Controls.Add(Me.lblBootCriticalCaption, 0, 11)
            Me.tblGeneral.Controls.Add(Me.lblBootCritical, 1, 11)
            Me.tblGeneral.Controls.Add(Me.lblSizeCaption, 0, 12)
            Me.tblGeneral.Controls.Add(Me.lblSize, 1, 12)
            Me.tblGeneral.Controls.Add(Me.lblImportedCaption, 0, 13)
            Me.tblGeneral.Controls.Add(Me.lblImported, 1, 13)
            Me.tblGeneral.Controls.Add(Me.sepFiles, 0, 14)
            Me.tblGeneral.Controls.Add(Me.lblIdCaption, 0, 15)
            Me.tblGeneral.Controls.Add(Me.lblId, 1, 15)
            Me.tblGeneral.Controls.Add(Me.lblInfCaption, 0, 16)
            Me.tblGeneral.Controls.Add(Me.lblInf, 1, 16)
            Me.tblGeneral.Controls.Add(Me.lblCatalogCaption, 0, 17)
            Me.tblGeneral.Controls.Add(Me.lblCatalog, 1, 17)
            Me.tblGeneral.Controls.Add(Me.lblLocationCaption, 0, 18)
            Me.tblGeneral.Controls.Add(Me.lblLocation, 1, 18)
            Me.tblGeneral.Dock = System.Windows.Forms.DockStyle.Top
            Me.tblGeneral.Location = New System.Drawing.Point(12, 12)
            Me.tblGeneral.Margin = New System.Windows.Forms.Padding(0)
            Me.tblGeneral.Name = "tblGeneral"
            Me.tblGeneral.RowCount = 19
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGeneral.Size = New System.Drawing.Size(368, 520)
            Me.tblGeneral.TabIndex = 0
            '
            'picPackage
            '
            Me.picPackage.Margin = New System.Windows.Forms.Padding(4, 4, 8, 8)
            Me.picPackage.Name = "picPackage"
            Me.picPackage.Size = New System.Drawing.Size(32, 32)
            Me.picPackage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage
            Me.picPackage.TabIndex = 0
            Me.picPackage.TabStop = False
            '
            'txtName
            '
            Me.txtName.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtName.BackColor = System.Drawing.Color.White
            Me.txtName.Margin = New System.Windows.Forms.Padding(0, 4, 0, 8)
            Me.txtName.Name = "txtName"
            Me.txtName.Size = New System.Drawing.Size(250, 23)
            Me.txtName.TabIndex = 1
            '
            'sepName
            '
            Me.sepName.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
            Me.tblGeneral.SetColumnSpan(Me.sepName, 2)
            Me.sepName.Dock = System.Windows.Forms.DockStyle.Fill
            Me.sepName.Margin = New System.Windows.Forms.Padding(0, 4, 0, 8)
            Me.sepName.Name = "sepName"
            Me.sepName.Size = New System.Drawing.Size(368, 1)
            Me.sepName.TabIndex = 2
            '
            'chkEnabled
            '
            Me.chkEnabled.AutoSize = True
            Me.tblGeneral.SetColumnSpan(Me.chkEnabled, 2)
            Me.chkEnabled.Margin = New System.Windows.Forms.Padding(0, 2, 0, 8)
            Me.chkEnabled.Name = "chkEnabled"
            Me.chkEnabled.Size = New System.Drawing.Size(250, 19)
            Me.chkEnabled.TabIndex = 3
            Me.chkEnabled.Text = "&Enable this driver package"
            Me.chkEnabled.UseVisualStyleBackColor = True
            '
            'lblProviderCaption
            '
            Me.lblProviderCaption.AutoSize = True
            Me.lblProviderCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblProviderCaption.Name = "lblProviderCaption"
            Me.lblProviderCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblProviderCaption.TabIndex = 4
            Me.lblProviderCaption.Text = "Provider:"
            '
            'lblProvider
            '
            Me.lblProvider.AutoSize = True
            Me.lblProvider.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblProvider.MaximumSize = New System.Drawing.Size(240, 0)
            Me.lblProvider.Name = "lblProvider"
            Me.lblProvider.Size = New System.Drawing.Size(60, 15)
            Me.lblProvider.TabIndex = 5
            '
            'lblClassCaption
            '
            Me.lblClassCaption.AutoSize = True
            Me.lblClassCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblClassCaption.Name = "lblClassCaption"
            Me.lblClassCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblClassCaption.TabIndex = 6
            Me.lblClassCaption.Text = "Class:"
            '
            'lblClass
            '
            Me.lblClass.AutoSize = True
            Me.lblClass.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblClass.MaximumSize = New System.Drawing.Size(240, 0)
            Me.lblClass.Name = "lblClass"
            Me.lblClass.Size = New System.Drawing.Size(60, 15)
            Me.lblClass.TabIndex = 7
            '
            'lblClassGuidCaption
            '
            Me.lblClassGuidCaption.AutoSize = True
            Me.lblClassGuidCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblClassGuidCaption.Name = "lblClassGuidCaption"
            Me.lblClassGuidCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblClassGuidCaption.TabIndex = 8
            Me.lblClassGuidCaption.Text = "Class GUID:"
            '
            'lblClassGuid
            '
            Me.lblClassGuid.AutoSize = True
            Me.lblClassGuid.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblClassGuid.MaximumSize = New System.Drawing.Size(240, 0)
            Me.lblClassGuid.Name = "lblClassGuid"
            Me.lblClassGuid.Size = New System.Drawing.Size(60, 15)
            Me.lblClassGuid.TabIndex = 9
            '
            'lblVersionCaption
            '
            Me.lblVersionCaption.AutoSize = True
            Me.lblVersionCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblVersionCaption.Name = "lblVersionCaption"
            Me.lblVersionCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblVersionCaption.TabIndex = 10
            Me.lblVersionCaption.Text = "Version:"
            '
            'lblVersion
            '
            Me.lblVersion.AutoSize = True
            Me.lblVersion.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblVersion.MaximumSize = New System.Drawing.Size(240, 0)
            Me.lblVersion.Name = "lblVersion"
            Me.lblVersion.Size = New System.Drawing.Size(60, 15)
            Me.lblVersion.TabIndex = 11
            '
            'lblDateCaption
            '
            Me.lblDateCaption.AutoSize = True
            Me.lblDateCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblDateCaption.Name = "lblDateCaption"
            Me.lblDateCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblDateCaption.TabIndex = 12
            Me.lblDateCaption.Text = "Date:"
            '
            'lblDate
            '
            Me.lblDate.AutoSize = True
            Me.lblDate.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblDate.MaximumSize = New System.Drawing.Size(240, 0)
            Me.lblDate.Name = "lblDate"
            Me.lblDate.Size = New System.Drawing.Size(60, 15)
            Me.lblDate.TabIndex = 13
            '
            'lblArchitectureCaption
            '
            Me.lblArchitectureCaption.AutoSize = True
            Me.lblArchitectureCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblArchitectureCaption.Name = "lblArchitectureCaption"
            Me.lblArchitectureCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblArchitectureCaption.TabIndex = 14
            Me.lblArchitectureCaption.Text = "Architecture:"
            '
            'lblArchitecture
            '
            Me.lblArchitecture.AutoSize = True
            Me.lblArchitecture.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblArchitecture.MaximumSize = New System.Drawing.Size(240, 0)
            Me.lblArchitecture.Name = "lblArchitecture"
            Me.lblArchitecture.Size = New System.Drawing.Size(60, 15)
            Me.lblArchitecture.TabIndex = 15
            '
            'sepTraits
            '
            Me.sepTraits.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
            Me.tblGeneral.SetColumnSpan(Me.sepTraits, 2)
            Me.sepTraits.Dock = System.Windows.Forms.DockStyle.Fill
            Me.sepTraits.Margin = New System.Windows.Forms.Padding(0, 4, 0, 8)
            Me.sepTraits.Name = "sepTraits"
            Me.sepTraits.Size = New System.Drawing.Size(368, 1)
            Me.sepTraits.TabIndex = 16
            '
            'lblSignedCaption
            '
            Me.lblSignedCaption.AutoSize = True
            Me.lblSignedCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblSignedCaption.Name = "lblSignedCaption"
            Me.lblSignedCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblSignedCaption.TabIndex = 17
            Me.lblSignedCaption.Text = "Signed:"
            '
            'lblSigned
            '
            Me.lblSigned.AutoSize = True
            Me.lblSigned.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblSigned.MaximumSize = New System.Drawing.Size(240, 0)
            Me.lblSigned.Name = "lblSigned"
            Me.lblSigned.Size = New System.Drawing.Size(60, 15)
            Me.lblSigned.TabIndex = 18
            '
            'lblBootCriticalCaption
            '
            Me.lblBootCriticalCaption.AutoSize = True
            Me.lblBootCriticalCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblBootCriticalCaption.Name = "lblBootCriticalCaption"
            Me.lblBootCriticalCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblBootCriticalCaption.TabIndex = 19
            Me.lblBootCriticalCaption.Text = "Boot critical:"
            '
            'lblBootCritical
            '
            Me.lblBootCritical.AutoSize = True
            Me.lblBootCritical.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblBootCritical.MaximumSize = New System.Drawing.Size(240, 0)
            Me.lblBootCritical.Name = "lblBootCritical"
            Me.lblBootCritical.Size = New System.Drawing.Size(60, 15)
            Me.lblBootCritical.TabIndex = 20
            '
            'lblSizeCaption
            '
            Me.lblSizeCaption.AutoSize = True
            Me.lblSizeCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblSizeCaption.Name = "lblSizeCaption"
            Me.lblSizeCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblSizeCaption.TabIndex = 21
            Me.lblSizeCaption.Text = "Size:"
            '
            'lblSize
            '
            Me.lblSize.AutoSize = True
            Me.lblSize.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblSize.MaximumSize = New System.Drawing.Size(240, 0)
            Me.lblSize.Name = "lblSize"
            Me.lblSize.Size = New System.Drawing.Size(60, 15)
            Me.lblSize.TabIndex = 22
            '
            'lblImportedCaption
            '
            Me.lblImportedCaption.AutoSize = True
            Me.lblImportedCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblImportedCaption.Name = "lblImportedCaption"
            Me.lblImportedCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblImportedCaption.TabIndex = 23
            Me.lblImportedCaption.Text = "Imported:"
            '
            'lblImported
            '
            Me.lblImported.AutoSize = True
            Me.lblImported.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblImported.MaximumSize = New System.Drawing.Size(240, 0)
            Me.lblImported.Name = "lblImported"
            Me.lblImported.Size = New System.Drawing.Size(60, 15)
            Me.lblImported.TabIndex = 24
            '
            'sepFiles
            '
            Me.sepFiles.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
            Me.tblGeneral.SetColumnSpan(Me.sepFiles, 2)
            Me.sepFiles.Dock = System.Windows.Forms.DockStyle.Fill
            Me.sepFiles.Margin = New System.Windows.Forms.Padding(0, 4, 0, 8)
            Me.sepFiles.Name = "sepFiles"
            Me.sepFiles.Size = New System.Drawing.Size(368, 1)
            Me.sepFiles.TabIndex = 25
            '
            'lblIdCaption
            '
            Me.lblIdCaption.AutoSize = True
            Me.lblIdCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblIdCaption.Name = "lblIdCaption"
            Me.lblIdCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblIdCaption.TabIndex = 26
            Me.lblIdCaption.Text = "Package ID:"
            '
            'lblId
            '
            Me.lblId.AutoSize = True
            Me.lblId.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblId.MaximumSize = New System.Drawing.Size(240, 0)
            Me.lblId.Name = "lblId"
            Me.lblId.Size = New System.Drawing.Size(60, 15)
            Me.lblId.TabIndex = 27
            '
            'lblInfCaption
            '
            Me.lblInfCaption.AutoSize = True
            Me.lblInfCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblInfCaption.Name = "lblInfCaption"
            Me.lblInfCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblInfCaption.TabIndex = 28
            Me.lblInfCaption.Text = "INF file:"
            '
            'lblInf
            '
            Me.lblInf.AutoSize = True
            Me.lblInf.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblInf.MaximumSize = New System.Drawing.Size(240, 0)
            Me.lblInf.Name = "lblInf"
            Me.lblInf.Size = New System.Drawing.Size(60, 15)
            Me.lblInf.TabIndex = 29
            '
            'lblCatalogCaption
            '
            Me.lblCatalogCaption.AutoSize = True
            Me.lblCatalogCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblCatalogCaption.Name = "lblCatalogCaption"
            Me.lblCatalogCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblCatalogCaption.TabIndex = 30
            Me.lblCatalogCaption.Text = "Catalog file:"
            '
            'lblCatalog
            '
            Me.lblCatalog.AutoSize = True
            Me.lblCatalog.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblCatalog.MaximumSize = New System.Drawing.Size(240, 0)
            Me.lblCatalog.Name = "lblCatalog"
            Me.lblCatalog.Size = New System.Drawing.Size(60, 15)
            Me.lblCatalog.TabIndex = 31
            '
            'lblLocationCaption
            '
            Me.lblLocationCaption.AutoSize = True
            Me.lblLocationCaption.Margin = New System.Windows.Forms.Padding(0, 4, 8, 6)
            Me.lblLocationCaption.Name = "lblLocationCaption"
            Me.lblLocationCaption.Size = New System.Drawing.Size(80, 15)
            Me.lblLocationCaption.TabIndex = 32
            Me.lblLocationCaption.Text = "Location:"
            '
            'lblLocation
            '
            Me.lblLocation.AutoSize = True
            Me.lblLocation.Margin = New System.Windows.Forms.Padding(0, 4, 0, 6)
            Me.lblLocation.MaximumSize = New System.Drawing.Size(240, 0)
            Me.lblLocation.Name = "lblLocation"
            Me.lblLocation.Size = New System.Drawing.Size(60, 15)
            Me.lblLocation.TabIndex = 33
            '
            'tpDrivers
            '
            Me.tpDrivers.BackColor = System.Drawing.Color.White
            Me.tpDrivers.Controls.Add(Me.tblDrivers)
            Me.tpDrivers.Location = New System.Drawing.Point(4, 26)
            Me.tpDrivers.Name = "tpDrivers"
            Me.tpDrivers.Padding = New System.Windows.Forms.Padding(12)
            Me.tpDrivers.Size = New System.Drawing.Size(392, 504)
            Me.tpDrivers.TabIndex = 1
            Me.tpDrivers.Text = "Drivers"
            '
            'tblDrivers
            '
            Me.tblDrivers.ColumnCount = 1
            Me.tblDrivers.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tblDrivers.Controls.Add(Me.lblDriversIntro, 0, 0)
            Me.tblDrivers.Controls.Add(Me.lvHardwareIds, 0, 1)
            Me.tblDrivers.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tblDrivers.Location = New System.Drawing.Point(12, 12)
            Me.tblDrivers.Margin = New System.Windows.Forms.Padding(0)
            Me.tblDrivers.Name = "tblDrivers"
            Me.tblDrivers.RowCount = 2
            Me.tblDrivers.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblDrivers.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tblDrivers.Size = New System.Drawing.Size(368, 480)
            Me.tblDrivers.TabIndex = 0
            '
            'lblDriversIntro
            '
            Me.lblDriversIntro.AutoSize = True
            Me.lblDriversIntro.Margin = New System.Windows.Forms.Padding(0, 0, 0, 6)
            Me.lblDriversIntro.MaximumSize = New System.Drawing.Size(368, 0)
            Me.lblDriversIntro.Name = "lblDriversIntro"
            Me.lblDriversIntro.Size = New System.Drawing.Size(200, 15)
            Me.lblDriversIntro.TabIndex = 0
            Me.lblDriversIntro.Text = "Hardware IDs this package installs drivers for:"
            '
            'lvHardwareIds
            '
            Me.lvHardwareIds.BackColor = System.Drawing.Color.White
            Me.lvHardwareIds.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.colHardwareId, Me.colHardwareDescription})
            Me.lvHardwareIds.Dock = System.Windows.Forms.DockStyle.Fill
            Me.lvHardwareIds.FullRowSelect = True
            Me.lvHardwareIds.HideSelection = False
            Me.lvHardwareIds.Margin = New System.Windows.Forms.Padding(0)
            Me.lvHardwareIds.Name = "lvHardwareIds"
            Me.lvHardwareIds.Size = New System.Drawing.Size(368, 400)
            Me.lvHardwareIds.TabIndex = 1
            Me.lvHardwareIds.UseCompatibleStateImageBehavior = False
            Me.lvHardwareIds.View = System.Windows.Forms.View.Details
            '
            'colHardwareId
            '
            Me.colHardwareId.Text = "Hardware ID"
            Me.colHardwareId.Width = 210
            '
            'colHardwareDescription
            '
            Me.colHardwareDescription.Text = "Description"
            Me.colHardwareDescription.Width = 150
            '
            'tpGroups
            '
            Me.tpGroups.BackColor = System.Drawing.Color.White
            Me.tpGroups.Controls.Add(Me.tblGroups)
            Me.tpGroups.Location = New System.Drawing.Point(4, 26)
            Me.tpGroups.Name = "tpGroups"
            Me.tpGroups.Padding = New System.Windows.Forms.Padding(12)
            Me.tpGroups.Size = New System.Drawing.Size(392, 504)
            Me.tpGroups.TabIndex = 2
            Me.tpGroups.Text = "Driver Groups"
            '
            'tblGroups
            '
            Me.tblGroups.ColumnCount = 1
            Me.tblGroups.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tblGroups.Controls.Add(Me.lblGroupsIntro, 0, 0)
            Me.tblGroups.Controls.Add(Me.lvGroups, 0, 1)
            Me.tblGroups.Controls.Add(Me.tblGroupButtons, 0, 2)
            Me.tblGroups.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tblGroups.Location = New System.Drawing.Point(12, 12)
            Me.tblGroups.Margin = New System.Windows.Forms.Padding(0)
            Me.tblGroups.Name = "tblGroups"
            Me.tblGroups.RowCount = 3
            Me.tblGroups.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGroups.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tblGroups.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGroups.Size = New System.Drawing.Size(368, 480)
            Me.tblGroups.TabIndex = 0
            '
            'lblGroupsIntro
            '
            Me.lblGroupsIntro.AutoSize = True
            Me.lblGroupsIntro.Margin = New System.Windows.Forms.Padding(0, 0, 0, 6)
            Me.lblGroupsIntro.MaximumSize = New System.Drawing.Size(368, 0)
            Me.lblGroupsIntro.Name = "lblGroupsIntro"
            Me.lblGroupsIntro.Size = New System.Drawing.Size(200, 15)
            Me.lblGroupsIntro.TabIndex = 0
            Me.lblGroupsIntro.Text = "This driver package is a member of these driver groups:"
            '
            'lvGroups
            '
            Me.lvGroups.BackColor = System.Drawing.Color.White
            Me.lvGroups.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.colGroup, Me.colGroupDescription})
            Me.lvGroups.Dock = System.Windows.Forms.DockStyle.Fill
            Me.lvGroups.FullRowSelect = True
            Me.lvGroups.HideSelection = False
            Me.lvGroups.Margin = New System.Windows.Forms.Padding(0)
            Me.lvGroups.Name = "lvGroups"
            Me.lvGroups.Size = New System.Drawing.Size(368, 400)
            Me.lvGroups.TabIndex = 1
            Me.lvGroups.UseCompatibleStateImageBehavior = False
            Me.lvGroups.View = System.Windows.Forms.View.Details
            '
            'colGroup
            '
            Me.colGroup.Text = "Driver group"
            Me.colGroup.Width = 150
            '
            'colGroupDescription
            '
            Me.colGroupDescription.Text = "Description"
            Me.colGroupDescription.Width = 210
            '
            'tblGroupButtons
            '
            Me.tblGroupButtons.AutoSize = True
            Me.tblGroupButtons.ColumnCount = 3
            Me.tblGroupButtons.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tblGroupButtons.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            Me.tblGroupButtons.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            Me.tblGroupButtons.Controls.Add(Me.cboAddGroup, 0, 0)
            Me.tblGroupButtons.Controls.Add(Me.btnAddGroup, 1, 0)
            Me.tblGroupButtons.Controls.Add(Me.btnRemoveGroup, 2, 0)
            Me.tblGroupButtons.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tblGroupButtons.Margin = New System.Windows.Forms.Padding(0, 8, 0, 0)
            Me.tblGroupButtons.Name = "tblGroupButtons"
            Me.tblGroupButtons.RowCount = 1
            Me.tblGroupButtons.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblGroupButtons.Size = New System.Drawing.Size(368, 32)
            Me.tblGroupButtons.TabIndex = 2
            '
            'cboAddGroup
            '
            Me.cboAddGroup.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cboAddGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboAddGroup.Margin = New System.Windows.Forms.Padding(0, 2, 6, 2)
            Me.cboAddGroup.Name = "cboAddGroup"
            Me.cboAddGroup.Size = New System.Drawing.Size(180, 23)
            Me.cboAddGroup.TabIndex = 0
            '
            'btnAddGroup
            '
            Me.btnAddGroup.AutoSize = True
            Me.btnAddGroup.Margin = New System.Windows.Forms.Padding(0, 0, 0, 0)
            Me.btnAddGroup.MinimumSize = New System.Drawing.Size(80, 28)
            Me.btnAddGroup.Name = "btnAddGroup"
            Me.btnAddGroup.Size = New System.Drawing.Size(80, 28)
            Me.btnAddGroup.TabIndex = 1
            Me.btnAddGroup.Text = "A&dd"
            Me.btnAddGroup.UseVisualStyleBackColor = True
            '
            'btnRemoveGroup
            '
            Me.btnRemoveGroup.AutoSize = True
            Me.btnRemoveGroup.Margin = New System.Windows.Forms.Padding(6, 0, 0, 0)
            Me.btnRemoveGroup.MinimumSize = New System.Drawing.Size(80, 28)
            Me.btnRemoveGroup.Name = "btnRemoveGroup"
            Me.btnRemoveGroup.Size = New System.Drawing.Size(80, 28)
            Me.btnRemoveGroup.TabIndex = 2
            Me.btnRemoveGroup.Text = "&Remove"
            Me.btnRemoveGroup.UseVisualStyleBackColor = True
            '
            'tpAllSettings
            '
            Me.tpAllSettings.BackColor = System.Drawing.Color.White
            Me.tpAllSettings.Controls.Add(Me.pgSettings)
            Me.tpAllSettings.Controls.Add(Me.pnlJson)
            Me.tpAllSettings.Location = New System.Drawing.Point(4, 26)
            Me.tpAllSettings.Name = "tpAllSettings"
            Me.tpAllSettings.Padding = New System.Windows.Forms.Padding(8)
            Me.tpAllSettings.Size = New System.Drawing.Size(392, 504)
            Me.tpAllSettings.TabIndex = 3
            Me.tpAllSettings.Text = "All settings"
            '
            'pgSettings
            '
            Me.pgSettings.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pgSettings.HelpVisible = False
            Me.pgSettings.Location = New System.Drawing.Point(8, 8)
            Me.pgSettings.Name = "pgSettings"
            Me.pgSettings.PropertySort = System.Windows.Forms.PropertySort.Alphabetical
            Me.pgSettings.Size = New System.Drawing.Size(376, 488)
            Me.pgSettings.TabIndex = 0
            Me.pgSettings.ToolbarVisible = False
            '
            'pnlJson
            '
            Me.pnlJson.AutoSize = True
            Me.pnlJson.Controls.Add(Me.btnCopyJson)
            Me.pnlJson.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.pnlJson.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
            Me.pnlJson.Location = New System.Drawing.Point(8, 460)
            Me.pnlJson.Name = "pnlJson"
            Me.pnlJson.Padding = New System.Windows.Forms.Padding(0, 8, 0, 0)
            Me.pnlJson.Size = New System.Drawing.Size(376, 36)
            Me.pnlJson.TabIndex = 1
            Me.pnlJson.WrapContents = False
            '
            'btnCopyJson
            '
            Me.btnCopyJson.AutoSize = True
            Me.btnCopyJson.Margin = New System.Windows.Forms.Padding(0)
            Me.btnCopyJson.MinimumSize = New System.Drawing.Size(88, 28)
            Me.btnCopyJson.Name = "btnCopyJson"
            Me.btnCopyJson.Size = New System.Drawing.Size(88, 28)
            Me.btnCopyJson.TabIndex = 0
            Me.btnCopyJson.Text = "Copy JSON"
            Me.btnCopyJson.UseVisualStyleBackColor = True
            '
            'lblError
            '
            Me.lblError.AutoSize = True
            Me.lblError.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.lblError.ForeColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(28, Byte), Integer))
            Me.lblError.MaximumSize = New System.Drawing.Size(424, 0)
            Me.lblError.Name = "lblError"
            Me.lblError.Padding = New System.Windows.Forms.Padding(12, 6, 12, 0)
            Me.lblError.Size = New System.Drawing.Size(24, 21)
            Me.lblError.TabIndex = 1
            Me.lblError.Visible = False
            '
            'pnlButtons
            '
            Me.pnlButtons.AutoSize = True
            Me.pnlButtons.Controls.Add(Me.btnApply)
            Me.pnlButtons.Controls.Add(Me.btnCancel)
            Me.pnlButtons.Controls.Add(Me.btnOk)
            Me.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.pnlButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
            Me.pnlButtons.Location = New System.Drawing.Point(0, 546)
            Me.pnlButtons.Name = "pnlButtons"
            Me.pnlButtons.Padding = New System.Windows.Forms.Padding(12, 10, 12, 12)
            Me.pnlButtons.Size = New System.Drawing.Size(424, 56)
            Me.pnlButtons.TabIndex = 2
            '
            'btnApply
            '
            Me.btnApply.AutoSize = True
            Me.btnApply.Enabled = False
            Me.btnApply.MinimumSize = New System.Drawing.Size(88, 28)
            Me.btnApply.Name = "btnApply"
            Me.btnApply.Size = New System.Drawing.Size(88, 28)
            Me.btnApply.TabIndex = 2
            Me.btnApply.Text = "&Apply"
            Me.btnApply.UseVisualStyleBackColor = True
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
            Me.btnOk.Text = "OK"
            Me.btnOk.UseVisualStyleBackColor = True
            '
            'DriverPackagePropertiesDialog
            '
            Me.AcceptButton = Me.btnOk
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.CancelButton = Me.btnCancel
            Me.ClientSize = New System.Drawing.Size(424, 602)
            Me.Controls.Add(Me.pnlBody)
            Me.Controls.Add(Me.lblError)
            Me.Controls.Add(Me.pnlButtons)
            Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "DriverPackagePropertiesDialog"
            Me.ShowIcon = False
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
            Me.Text = "Driver Package Properties"
            Me.pnlBody.ResumeLayout(False)
            Me.tabProperties.ResumeLayout(False)
            Me.tpGeneral.ResumeLayout(False)
            Me.tpGeneral.PerformLayout()
            Me.tblGeneral.ResumeLayout(False)
            Me.tblGeneral.PerformLayout()
            Me.tpDrivers.ResumeLayout(False)
            Me.tpDrivers.PerformLayout()
            Me.tblDrivers.ResumeLayout(False)
            Me.tblDrivers.PerformLayout()
            Me.tpGroups.ResumeLayout(False)
            Me.tpGroups.PerformLayout()
            Me.tblGroups.ResumeLayout(False)
            Me.tblGroups.PerformLayout()
            Me.tblGroupButtons.ResumeLayout(False)
            Me.tblGroupButtons.PerformLayout()
            Me.tpAllSettings.ResumeLayout(False)
            Me.tpAllSettings.PerformLayout()
            Me.pnlJson.ResumeLayout(False)
            Me.pnlJson.PerformLayout()
            Me.pnlButtons.ResumeLayout(False)
            Me.pnlButtons.PerformLayout()
            CType(Me.picPackage, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents pnlBody As SdsManager.ThemedPanel
        Friend WithEvents tabProperties As SdsManager.ThemedTabControl
        Friend WithEvents tpGeneral As SdsManager.ThemedTabPage
        Friend WithEvents tblGeneral As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents picPackage As SdsManager.ThemedPictureBox
        Friend WithEvents txtName As SdsManager.ThemedTextBox
        Friend WithEvents sepName As SdsManager.ThemedPanel
        Friend WithEvents chkEnabled As SdsManager.ThemedCheckBox
        Friend WithEvents lblProviderCaption As SdsManager.ThemedLabel
        Friend WithEvents lblProvider As SdsManager.ThemedLabel
        Friend WithEvents lblClassCaption As SdsManager.ThemedLabel
        Friend WithEvents lblClass As SdsManager.ThemedLabel
        Friend WithEvents lblClassGuidCaption As SdsManager.ThemedLabel
        Friend WithEvents lblClassGuid As SdsManager.ThemedLabel
        Friend WithEvents lblVersionCaption As SdsManager.ThemedLabel
        Friend WithEvents lblVersion As SdsManager.ThemedLabel
        Friend WithEvents lblDateCaption As SdsManager.ThemedLabel
        Friend WithEvents lblDate As SdsManager.ThemedLabel
        Friend WithEvents lblArchitectureCaption As SdsManager.ThemedLabel
        Friend WithEvents lblArchitecture As SdsManager.ThemedLabel
        Friend WithEvents sepTraits As SdsManager.ThemedPanel
        Friend WithEvents lblSignedCaption As SdsManager.ThemedLabel
        Friend WithEvents lblSigned As SdsManager.ThemedLabel
        Friend WithEvents lblBootCriticalCaption As SdsManager.ThemedLabel
        Friend WithEvents lblBootCritical As SdsManager.ThemedLabel
        Friend WithEvents lblSizeCaption As SdsManager.ThemedLabel
        Friend WithEvents lblSize As SdsManager.ThemedLabel
        Friend WithEvents lblImportedCaption As SdsManager.ThemedLabel
        Friend WithEvents lblImported As SdsManager.ThemedLabel
        Friend WithEvents sepFiles As SdsManager.ThemedPanel
        Friend WithEvents lblIdCaption As SdsManager.ThemedLabel
        Friend WithEvents lblId As SdsManager.ThemedLabel
        Friend WithEvents lblInfCaption As SdsManager.ThemedLabel
        Friend WithEvents lblInf As SdsManager.ThemedLabel
        Friend WithEvents lblCatalogCaption As SdsManager.ThemedLabel
        Friend WithEvents lblCatalog As SdsManager.ThemedLabel
        Friend WithEvents lblLocationCaption As SdsManager.ThemedLabel
        Friend WithEvents lblLocation As SdsManager.ThemedLabel
        Friend WithEvents tpDrivers As SdsManager.ThemedTabPage
        Friend WithEvents tblDrivers As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents lblDriversIntro As SdsManager.ThemedLabel
        Friend WithEvents lvHardwareIds As SdsManager.ThemedListView
        Friend WithEvents colHardwareId As System.Windows.Forms.ColumnHeader
        Friend WithEvents colHardwareDescription As System.Windows.Forms.ColumnHeader
        Friend WithEvents tpGroups As SdsManager.ThemedTabPage
        Friend WithEvents tblGroups As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents lblGroupsIntro As SdsManager.ThemedLabel
        Friend WithEvents lvGroups As SdsManager.ThemedListView
        Friend WithEvents colGroup As System.Windows.Forms.ColumnHeader
        Friend WithEvents colGroupDescription As System.Windows.Forms.ColumnHeader
        Friend WithEvents tblGroupButtons As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents cboAddGroup As SdsManager.ThemedComboBox
        Friend WithEvents btnAddGroup As SdsManager.ThemedButton
        Friend WithEvents btnRemoveGroup As SdsManager.ThemedButton
        Friend WithEvents tpAllSettings As SdsManager.ThemedTabPage
        Friend WithEvents pgSettings As System.Windows.Forms.PropertyGrid
        Friend WithEvents pnlJson As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnCopyJson As SdsManager.ThemedButton
        Friend WithEvents lblError As SdsManager.ThemedLabel
        Friend WithEvents pnlButtons As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnApply As SdsManager.ThemedButton
        Friend WithEvents btnCancel As SdsManager.ThemedButton
        Friend WithEvents btnOk As SdsManager.ThemedButton

    End Class

End Namespace
