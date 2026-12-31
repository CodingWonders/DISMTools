Namespace Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class DriverPackWizard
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
            Me.pnlPages = New SdsManager.ThemedPanel()
            Me.pageDone = New SdsManager.ThemedPanel()
            Me.txtResult = New SdsManager.ThemedTextBox()
            Me.lblDoneNext = New SdsManager.ThemedLabel()
            Me.lblDone = New SdsManager.ThemedLabel()
            Me.lblDoneTitle = New SdsManager.ThemedLabel()
            Me.pageRun = New SdsManager.ThemedPanel()
            Me.lblRunNote = New SdsManager.ThemedLabel()
            Me.barProgress = New SdsManager.ThemedProgressBar()
            Me.lblStage = New SdsManager.ThemedLabel()
            Me.pageReview = New SdsManager.ThemedPanel()
            Me.txtSummary = New SdsManager.ThemedTextBox()
            Me.lblReview = New SdsManager.ThemedLabel()
            Me.pageWelcome = New SdsManager.ThemedPanel()
            Me.lblWelcomeNext = New SdsManager.ThemedLabel()
            Me.lblWelcome = New SdsManager.ThemedLabel()
            Me.lblWelcomeTitle = New SdsManager.ThemedLabel()
            Me.lblError = New SdsManager.ThemedLabel()
            Me.sepHeader = New SdsManager.Controls.WizardSeparator()
            Me.hdrPage = New SdsManager.Controls.WizardHeader()
            Me.wmkSide = New SdsManager.Controls.WizardWatermark()
            Me.sepButtons = New SdsManager.Controls.WizardSeparator()
            Me.pnlButtons = New SdsManager.ThemedFlowLayoutPanel()
            Me.btnCancel = New SdsManager.ThemedButton()
            Me.btnNext = New SdsManager.ThemedButton()
            Me.btnBack = New SdsManager.ThemedButton()
            Me.pageDrivers = New SdsManager.ThemedPanel()
            Me.lvItems = New SdsManager.ThemedListView()
            Me.colItem = New System.Windows.Forms.ColumnHeader()
            Me.colCount = New System.Windows.Forms.ColumnHeader()
            Me.lblDriversIntro = New SdsManager.ThemedLabel()
            Me.chkX86 = New SdsManager.ThemedCheckBox()
            Me.chkEnabled = New SdsManager.ThemedCheckBox()
            Me.pageModel = New SdsManager.ThemedPanel()
            Me.lvModels = New SdsManager.ThemedListView()
            Me.colModel = New System.Windows.Forms.ColumnHeader()
            Me.colSystem = New System.Windows.Forms.ColumnHeader()
            Me.colSize = New System.Windows.Forms.ColumnHeader()
            Me.txtSearch = New SdsManager.ThemedTextBox()
            Me.lblModelIntro = New SdsManager.ThemedLabel()
            Me.lblModelNote = New SdsManager.ThemedLabel()
            Me.pageSource = New SdsManager.ThemedPanel()
            Me.lblCatalogNote = New SdsManager.ThemedLabel()
            Me.pnlCatalog = New SdsManager.ThemedPanel()
            Me.cboMaker = New SdsManager.ThemedComboBox()
            Me.lblMaker = New SdsManager.ThemedLabel()
            Me.rbCatalog = New SdsManager.ThemedRadioButton()
            Me.pnlFile = New SdsManager.ThemedTableLayoutPanel()
            Me.lblFile = New SdsManager.ThemedLabel()
            Me.txtFile = New SdsManager.ThemedTextBox()
            Me.btnBrowse = New SdsManager.ThemedButton()
            Me.rbFile = New SdsManager.ThemedRadioButton()
            Me.lblSourceIntro = New SdsManager.ThemedLabel()
            Me.pnlPages.SuspendLayout()
            Me.pageDrivers.SuspendLayout()
            Me.pageModel.SuspendLayout()
            Me.pageSource.SuspendLayout()
            Me.pnlCatalog.SuspendLayout()
            Me.pnlFile.SuspendLayout()
            Me.pageDone.SuspendLayout()
            Me.pageRun.SuspendLayout()
            Me.pageReview.SuspendLayout()
            Me.pageWelcome.SuspendLayout()
            Me.pnlButtons.SuspendLayout()
            Me.SuspendLayout()
            '
            'pnlPages
            '
            Me.pnlPages.Controls.Add(Me.pageDone)
            Me.pnlPages.Controls.Add(Me.pageRun)
            Me.pnlPages.Controls.Add(Me.pageReview)
            Me.pnlPages.Controls.Add(Me.pageDrivers)
            Me.pnlPages.Controls.Add(Me.pageModel)
            Me.pnlPages.Controls.Add(Me.pageSource)
            Me.pnlPages.Controls.Add(Me.pageWelcome)
            Me.pnlPages.Controls.Add(Me.lblError)
            Me.pnlPages.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlPages.Location = New System.Drawing.Point(164, 61)
            Me.pnlPages.Name = "pnlPages"
            Me.pnlPages.Padding = New System.Windows.Forms.Padding(16, 12, 16, 8)
            Me.pnlPages.Size = New System.Drawing.Size(556, 405)
            Me.pnlPages.TabIndex = 0
            '
            'pageDone
            '
            Me.pageDone.Controls.Add(Me.txtResult)
            Me.pageDone.Controls.Add(Me.lblDone)
            Me.pageDone.Controls.Add(Me.lblDoneTitle)
            Me.pageDone.Controls.Add(Me.lblDoneNext)
            Me.pageDone.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageDone.Location = New System.Drawing.Point(16, 12)
            Me.pageDone.Name = "pageDone"
            Me.pageDone.Size = New System.Drawing.Size(524, 362)
            Me.pageDone.TabIndex = 6
            Me.pageDone.Visible = False
            '
            'txtResult
            '
            Me.txtResult.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtResult.Location = New System.Drawing.Point(0, 74)
            Me.txtResult.Multiline = True
            Me.txtResult.Name = "txtResult"
            Me.txtResult.ReadOnly = True
            Me.txtResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
            Me.txtResult.Size = New System.Drawing.Size(524, 253)
            Me.txtResult.TabIndex = 2
            '
            'lblDoneNext
            '
            Me.lblDoneNext.AutoSize = True
            Me.lblDoneNext.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.lblDoneNext.Location = New System.Drawing.Point(0, 327)
            Me.lblDoneNext.MaximumSize = New System.Drawing.Size(524, 0)
            Me.lblDoneNext.Name = "lblDoneNext"
            Me.lblDoneNext.Padding = New System.Windows.Forms.Padding(0, 10, 0, 10)
            Me.lblDoneNext.Size = New System.Drawing.Size(524, 35)
            Me.lblDoneNext.TabIndex = 3
            Me.lblDoneNext.Text = "To close the wizard, click Finish."
            '
            'lblDone
            '
            Me.lblDone.AutoSize = True
            Me.lblDone.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblDone.Location = New System.Drawing.Point(0, 43)
            Me.lblDone.MaximumSize = New System.Drawing.Size(524, 0)
            Me.lblDone.Name = "lblDone"
            Me.lblDone.Padding = New System.Windows.Forms.Padding(0, 0, 0, 16)
            Me.lblDone.Size = New System.Drawing.Size(0, 31)
            Me.lblDone.TabIndex = 1
            '
            'lblDoneTitle
            '
            Me.lblDoneTitle.AutoSize = True
            Me.lblDoneTitle.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblDoneTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblDoneTitle.Location = New System.Drawing.Point(0, 0)
            Me.lblDoneTitle.MaximumSize = New System.Drawing.Size(524, 0)
            Me.lblDoneTitle.Name = "lblDoneTitle"
            Me.lblDoneTitle.Padding = New System.Windows.Forms.Padding(0, 4, 0, 14)
            Me.lblDoneTitle.Size = New System.Drawing.Size(374, 43)
            Me.lblDoneTitle.TabIndex = 0
            Me.lblDoneTitle.Text = "Completing the Add Driver Pack Wizard"
            '
            'pageRun
            '
            Me.pageRun.Controls.Add(Me.lblRunNote)
            Me.pageRun.Controls.Add(Me.barProgress)
            Me.pageRun.Controls.Add(Me.lblStage)
            Me.pageRun.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageRun.Location = New System.Drawing.Point(16, 12)
            Me.pageRun.Name = "pageRun"
            Me.pageRun.Size = New System.Drawing.Size(524, 362)
            Me.pageRun.TabIndex = 5
            Me.pageRun.Visible = False
            '
            'lblRunNote
            '
            Me.lblRunNote.AutoSize = True
            Me.lblRunNote.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblRunNote.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblRunNote.Location = New System.Drawing.Point(0, 43)
            Me.lblRunNote.MaximumSize = New System.Drawing.Size(688, 0)
            Me.lblRunNote.Name = "lblRunNote"
            Me.lblRunNote.Padding = New System.Windows.Forms.Padding(0, 12, 0, 0)
            Me.lblRunNote.Size = New System.Drawing.Size(524, 27)
            Me.lblRunNote.TabIndex = 2
            Me.lblRunNote.Text = "You can close the wizard now. The server keeps adding the drivers, and the Jobs page shows the progress."
            '
            'barProgress
            '
            Me.barProgress.Dock = System.Windows.Forms.DockStyle.Top
            Me.barProgress.Location = New System.Drawing.Point(0, 25)
            Me.barProgress.Name = "barProgress"
            Me.barProgress.Size = New System.Drawing.Size(524, 18)
            Me.barProgress.TabIndex = 1
            '
            'lblStage
            '
            Me.lblStage.AutoSize = True
            Me.lblStage.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblStage.Location = New System.Drawing.Point(0, 0)
            Me.lblStage.MaximumSize = New System.Drawing.Size(688, 0)
            Me.lblStage.Name = "lblStage"
            Me.lblStage.Padding = New System.Windows.Forms.Padding(0, 0, 0, 10)
            Me.lblStage.Size = New System.Drawing.Size(0, 25)
            Me.lblStage.TabIndex = 0
            '
            'pageReview
            '
            Me.pageReview.Controls.Add(Me.txtSummary)
            Me.pageReview.Controls.Add(Me.lblReview)
            Me.pageReview.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageReview.Location = New System.Drawing.Point(16, 12)
            Me.pageReview.Name = "pageReview"
            Me.pageReview.Size = New System.Drawing.Size(524, 362)
            Me.pageReview.TabIndex = 4
            Me.pageReview.Visible = False
            '
            'txtSummary
            '
            Me.txtSummary.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtSummary.Location = New System.Drawing.Point(0, 25)
            Me.txtSummary.Multiline = True
            Me.txtSummary.Name = "txtSummary"
            Me.txtSummary.ReadOnly = True
            Me.txtSummary.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
            Me.txtSummary.Size = New System.Drawing.Size(524, 337)
            Me.txtSummary.TabIndex = 1
            '
            'lblReview
            '
            Me.lblReview.AutoSize = True
            Me.lblReview.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblReview.Location = New System.Drawing.Point(0, 0)
            Me.lblReview.MaximumSize = New System.Drawing.Size(688, 0)
            Me.lblReview.Name = "lblReview"
            Me.lblReview.Padding = New System.Windows.Forms.Padding(0, 0, 0, 10)
            Me.lblReview.Size = New System.Drawing.Size(524, 25)
            Me.lblReview.TabIndex = 0
            Me.lblReview.Text = "Check the settings below. To add the drivers, click Add. To change something, click Back."
            '
            'pageDrivers
            '
            Me.pageDrivers.Controls.Add(Me.lvItems)
            Me.pageDrivers.Controls.Add(Me.lblDriversIntro)
            Me.pageDrivers.Controls.Add(Me.chkX86)
            Me.pageDrivers.Controls.Add(Me.chkEnabled)
            Me.pageDrivers.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageDrivers.Location = New System.Drawing.Point(16, 12)
            Me.pageDrivers.Name = "pageDrivers"
            Me.pageDrivers.Size = New System.Drawing.Size(688, 362)
            Me.pageDrivers.TabIndex = 3
            Me.pageDrivers.Visible = False
            '
            'lvItems
            '
            Me.lvItems.CheckBoxes = True
            Me.lvItems.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.colItem, Me.colCount})
            Me.lvItems.Dock = System.Windows.Forms.DockStyle.Fill
            Me.lvItems.FullRowSelect = True
            Me.lvItems.HideSelection = False
            Me.lvItems.Location = New System.Drawing.Point(0, 40)
            Me.lvItems.Name = "lvItems"
            Me.lvItems.Size = New System.Drawing.Size(688, 260)
            Me.lvItems.TabIndex = 1
            Me.lvItems.UseCompatibleStateImageBehavior = False
            Me.lvItems.View = System.Windows.Forms.View.Details
            '
            'colItem
            '
            Me.colItem.Text = "Name"
            Me.colItem.Width = 540
            '
            'colCount
            '
            Me.colCount.Text = "Drivers"
            Me.colCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            Me.colCount.Width = 110
            '
            'lblDriversIntro
            '
            Me.lblDriversIntro.AutoSize = True
            Me.lblDriversIntro.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblDriversIntro.Location = New System.Drawing.Point(0, 0)
            Me.lblDriversIntro.MaximumSize = New System.Drawing.Size(688, 0)
            Me.lblDriversIntro.Name = "lblDriversIntro"
            Me.lblDriversIntro.Padding = New System.Windows.Forms.Padding(0, 0, 0, 10)
            Me.lblDriversIntro.Size = New System.Drawing.Size(688, 40)
            Me.lblDriversIntro.TabIndex = 0
            Me.lblDriversIntro.Text = "Select the drivers to add."
            '
            'chkX86
            '
            Me.chkX86.AutoSize = True
            Me.chkX86.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.chkX86.Location = New System.Drawing.Point(0, 312)
            Me.chkX86.Name = "chkX86"
            Me.chkX86.Padding = New System.Windows.Forms.Padding(3, 10, 0, 4)
            Me.chkX86.Size = New System.Drawing.Size(688, 33)
            Me.chkX86.TabIndex = 2
            Me.chkX86.Text = "Also add the drivers for 32-bit Windows (x86)"
            Me.chkX86.UseVisualStyleBackColor = True
            '
            'chkEnabled
            '
            Me.chkEnabled.AutoSize = True
            Me.chkEnabled.Checked = True
            Me.chkEnabled.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkEnabled.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.chkEnabled.Location = New System.Drawing.Point(0, 345)
            Me.chkEnabled.Name = "chkEnabled"
            Me.chkEnabled.Padding = New System.Windows.Forms.Padding(3, 0, 0, 4)
            Me.chkEnabled.Size = New System.Drawing.Size(688, 23)
            Me.chkEnabled.TabIndex = 3
            Me.chkEnabled.Text = "Let computers use the drivers right away"
            Me.chkEnabled.UseVisualStyleBackColor = True
            '
            'pageModel
            '
            Me.pageModel.Controls.Add(Me.lvModels)
            Me.pageModel.Controls.Add(Me.txtSearch)
            Me.pageModel.Controls.Add(Me.lblModelIntro)
            Me.pageModel.Controls.Add(Me.lblModelNote)
            Me.pageModel.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageModel.Location = New System.Drawing.Point(16, 12)
            Me.pageModel.Name = "pageModel"
            Me.pageModel.Size = New System.Drawing.Size(688, 362)
            Me.pageModel.TabIndex = 2
            Me.pageModel.Visible = False
            '
            'lvModels
            '
            Me.lvModels.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.colModel, Me.colSystem, Me.colSize})
            Me.lvModels.Dock = System.Windows.Forms.DockStyle.Fill
            Me.lvModels.FullRowSelect = True
            Me.lvModels.HideSelection = False
            Me.lvModels.Location = New System.Drawing.Point(0, 40)
            Me.lvModels.MultiSelect = False
            Me.lvModels.Name = "lvModels"
            Me.lvModels.Size = New System.Drawing.Size(688, 260)
            Me.lvModels.TabIndex = 2
            Me.lvModels.UseCompatibleStateImageBehavior = False
            Me.lvModels.View = System.Windows.Forms.View.Details
            '
            'colModel
            '
            Me.colModel.Text = "Model"
            Me.colModel.Width = 330
            '
            'colSystem
            '
            Me.colSystem.Text = "Operating system"
            Me.colSystem.Width = 235
            '
            'colSize
            '
            Me.colSize.Text = "Size"
            Me.colSize.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            Me.colSize.Width = 85
            '
            'txtSearch
            '
            Me.txtSearch.Dock = System.Windows.Forms.DockStyle.Top
            Me.txtSearch.Location = New System.Drawing.Point(0, 25)
            Me.txtSearch.Name = "txtSearch"
            Me.txtSearch.Size = New System.Drawing.Size(688, 23)
            Me.txtSearch.TabIndex = 1
            '
            'lblModelIntro
            '
            Me.lblModelIntro.AutoSize = True
            Me.lblModelIntro.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblModelIntro.Location = New System.Drawing.Point(0, 0)
            Me.lblModelIntro.MaximumSize = New System.Drawing.Size(688, 0)
            Me.lblModelIntro.Name = "lblModelIntro"
            Me.lblModelIntro.Padding = New System.Windows.Forms.Padding(0, 0, 0, 10)
            Me.lblModelIntro.Size = New System.Drawing.Size(688, 25)
            Me.lblModelIntro.TabIndex = 0
            Me.lblModelIntro.Text = "Select the model of the computers and the operating system you install on them."
            '
            'lblModelNote
            '
            Me.lblModelNote.AutoSize = True
            Me.lblModelNote.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.lblModelNote.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblModelNote.Location = New System.Drawing.Point(0, 339)
            Me.lblModelNote.MaximumSize = New System.Drawing.Size(688, 0)
            Me.lblModelNote.Name = "lblModelNote"
            Me.lblModelNote.Padding = New System.Windows.Forms.Padding(0, 8, 0, 0)
            Me.lblModelNote.Size = New System.Drawing.Size(688, 23)
            Me.lblModelNote.TabIndex = 3
            '
            'pageSource
            '
            Me.pageSource.Controls.Add(Me.lblCatalogNote)
            Me.pageSource.Controls.Add(Me.pnlCatalog)
            Me.pageSource.Controls.Add(Me.rbCatalog)
            Me.pageSource.Controls.Add(Me.pnlFile)
            Me.pageSource.Controls.Add(Me.rbFile)
            Me.pageSource.Controls.Add(Me.lblSourceIntro)
            Me.pageSource.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageSource.Location = New System.Drawing.Point(16, 12)
            Me.pageSource.Name = "pageSource"
            Me.pageSource.Size = New System.Drawing.Size(688, 362)
            Me.pageSource.TabIndex = 1
            Me.pageSource.Visible = False
            '
            'lblCatalogNote
            '
            Me.lblCatalogNote.AutoSize = True
            Me.lblCatalogNote.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblCatalogNote.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblCatalogNote.Location = New System.Drawing.Point(0, 190)
            Me.lblCatalogNote.MaximumSize = New System.Drawing.Size(688, 0)
            Me.lblCatalogNote.Name = "lblCatalogNote"
            Me.lblCatalogNote.Padding = New System.Windows.Forms.Padding(22, 6, 0, 0)
            Me.lblCatalogNote.Size = New System.Drawing.Size(688, 50)
            Me.lblCatalogNote.TabIndex = 5
            Me.lblCatalogNote.Text = "The catalogs are the ones that Dell, HP and Lenovo publish. This computer needs an Internet connection, and room for the pack, which can be several gigabytes."
            '
            'pnlCatalog
            '
            Me.pnlCatalog.Controls.Add(Me.cboMaker)
            Me.pnlCatalog.Controls.Add(Me.lblMaker)
            Me.pnlCatalog.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlCatalog.Location = New System.Drawing.Point(0, 140)
            Me.pnlCatalog.Name = "pnlCatalog"
            Me.pnlCatalog.Padding = New System.Windows.Forms.Padding(22, 0, 3, 0)
            Me.pnlCatalog.Size = New System.Drawing.Size(688, 54)
            Me.pnlCatalog.TabIndex = 4
            '
            'cboMaker
            '
            Me.cboMaker.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboMaker.Location = New System.Drawing.Point(22, 25)
            Me.cboMaker.Name = "cboMaker"
            Me.cboMaker.Size = New System.Drawing.Size(240, 23)
            Me.cboMaker.TabIndex = 1
            '
            'lblMaker
            '
            Me.lblMaker.AutoSize = True
            Me.lblMaker.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblMaker.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblMaker.Location = New System.Drawing.Point(22, 0)
            Me.lblMaker.Name = "lblMaker"
            Me.lblMaker.Padding = New System.Windows.Forms.Padding(0, 0, 0, 3)
            Me.lblMaker.Size = New System.Drawing.Size(79, 18)
            Me.lblMaker.TabIndex = 0
            Me.lblMaker.Text = "Manufacturer"
            '
            'rbCatalog
            '
            Me.rbCatalog.AutoSize = True
            Me.rbCatalog.Dock = System.Windows.Forms.DockStyle.Top
            Me.rbCatalog.Location = New System.Drawing.Point(0, 108)
            Me.rbCatalog.Name = "rbCatalog"
            Me.rbCatalog.Padding = New System.Windows.Forms.Padding(3, 10, 0, 4)
            Me.rbCatalog.Size = New System.Drawing.Size(688, 33)
            Me.rbCatalog.TabIndex = 3
            Me.rbCatalog.Text = "Download a pack from the catalog of a computer manufacturer"
            Me.rbCatalog.UseVisualStyleBackColor = True
            '
            'pnlFile
            '
            Me.pnlFile.AutoSize = True
            Me.pnlFile.ColumnCount = 2
            Me.pnlFile.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.pnlFile.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            Me.pnlFile.Controls.Add(Me.lblFile, 0, 0)
            Me.pnlFile.Controls.Add(Me.txtFile, 0, 1)
            Me.pnlFile.Controls.Add(Me.btnBrowse, 1, 1)
            Me.pnlFile.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlFile.Location = New System.Drawing.Point(0, 63)
            Me.pnlFile.Name = "pnlFile"
            Me.pnlFile.Padding = New System.Windows.Forms.Padding(19, 0, 0, 0)
            Me.pnlFile.RowCount = 2
            Me.pnlFile.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.pnlFile.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.pnlFile.Size = New System.Drawing.Size(688, 49)
            Me.pnlFile.TabIndex = 2
            '
            'lblFile
            '
            Me.lblFile.AutoSize = True
            Me.lblFile.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblFile.Location = New System.Drawing.Point(22, 0)
            Me.lblFile.Name = "lblFile"
            Me.lblFile.Size = New System.Drawing.Size(200, 15)
            Me.lblFile.TabIndex = 0
            Me.lblFile.Text = "Driver pack file (.dtdrvpak)"
            '
            'txtFile
            '
            Me.txtFile.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtFile.Location = New System.Drawing.Point(22, 20)
            Me.txtFile.Name = "txtFile"
            Me.txtFile.Size = New System.Drawing.Size(570, 23)
            Me.txtFile.TabIndex = 1
            '
            'btnBrowse
            '
            Me.btnBrowse.Anchor = System.Windows.Forms.AnchorStyles.Right
            Me.btnBrowse.AutoSize = True
            Me.btnBrowse.Location = New System.Drawing.Point(600, 18)
            Me.btnBrowse.MinimumSize = New System.Drawing.Size(85, 25)
            Me.btnBrowse.Name = "btnBrowse"
            Me.btnBrowse.Size = New System.Drawing.Size(85, 25)
            Me.btnBrowse.TabIndex = 2
            Me.btnBrowse.Text = "Browse..."
            Me.btnBrowse.UseVisualStyleBackColor = True
            '
            'rbFile
            '
            Me.rbFile.AutoSize = True
            Me.rbFile.Checked = True
            Me.rbFile.Dock = System.Windows.Forms.DockStyle.Top
            Me.rbFile.Location = New System.Drawing.Point(0, 40)
            Me.rbFile.Name = "rbFile"
            Me.rbFile.Padding = New System.Windows.Forms.Padding(3, 0, 0, 4)
            Me.rbFile.Size = New System.Drawing.Size(688, 23)
            Me.rbFile.TabIndex = 1
            Me.rbFile.TabStop = True
            Me.rbFile.Text = "Use a pack that was made with the Driver Pack Creator of DISMTools"
            Me.rbFile.UseVisualStyleBackColor = True
            '
            'lblSourceIntro
            '
            Me.lblSourceIntro.AutoSize = True
            Me.lblSourceIntro.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblSourceIntro.Location = New System.Drawing.Point(0, 0)
            Me.lblSourceIntro.MaximumSize = New System.Drawing.Size(688, 0)
            Me.lblSourceIntro.Name = "lblSourceIntro"
            Me.lblSourceIntro.Padding = New System.Windows.Forms.Padding(0, 0, 0, 10)
            Me.lblSourceIntro.Size = New System.Drawing.Size(688, 40)
            Me.lblSourceIntro.TabIndex = 0
            Me.lblSourceIntro.Text = "A driver pack has the drivers of one or more computer models."
            '
            'pageWelcome
            '
            Me.pageWelcome.Controls.Add(Me.lblWelcomeNext)
            Me.pageWelcome.Controls.Add(Me.lblWelcome)
            Me.pageWelcome.Controls.Add(Me.lblWelcomeTitle)
            Me.pageWelcome.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageWelcome.Location = New System.Drawing.Point(16, 12)
            Me.pageWelcome.Name = "pageWelcome"
            Me.pageWelcome.Size = New System.Drawing.Size(524, 362)
            Me.pageWelcome.TabIndex = 0
            '
            'lblWelcomeNext
            '
            Me.lblWelcomeNext.AutoSize = True
            Me.lblWelcomeNext.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblWelcomeNext.Location = New System.Drawing.Point(0, 134)
            Me.lblWelcomeNext.MaximumSize = New System.Drawing.Size(524, 0)
            Me.lblWelcomeNext.Name = "lblWelcomeNext"
            Me.lblWelcomeNext.Padding = New System.Windows.Forms.Padding(0, 0, 0, 10)
            Me.lblWelcomeNext.Size = New System.Drawing.Size(130, 25)
            Me.lblWelcomeNext.TabIndex = 2
            Me.lblWelcomeNext.Text = "To continue, click Next."
            '
            'lblWelcome
            '
            Me.lblWelcome.AutoSize = True
            Me.lblWelcome.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblWelcome.Location = New System.Drawing.Point(0, 43)
            Me.lblWelcome.MaximumSize = New System.Drawing.Size(524, 0)
            Me.lblWelcome.Name = "lblWelcome"
            Me.lblWelcome.Padding = New System.Windows.Forms.Padding(0, 0, 0, 16)
            Me.lblWelcome.Size = New System.Drawing.Size(523, 91)
            Me.lblWelcome.TabIndex = 1
            Me.lblWelcome.Text = "This wizard adds the drivers of a driver pack to the server."
            '
            'lblWelcomeTitle
            '
            Me.lblWelcomeTitle.AutoSize = True
            Me.lblWelcomeTitle.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblWelcomeTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblWelcomeTitle.Location = New System.Drawing.Point(0, 0)
            Me.lblWelcomeTitle.MaximumSize = New System.Drawing.Size(524, 0)
            Me.lblWelcomeTitle.Name = "lblWelcomeTitle"
            Me.lblWelcomeTitle.Padding = New System.Windows.Forms.Padding(0, 4, 0, 14)
            Me.lblWelcomeTitle.Size = New System.Drawing.Size(377, 43)
            Me.lblWelcomeTitle.TabIndex = 0
            Me.lblWelcomeTitle.Text = "Welcome to the Add Driver Pack Wizard"
            '
            'lblError
            '
            Me.lblError.AutoSize = True
            Me.lblError.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.lblError.ForeColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(28, Byte), Integer))
            Me.lblError.Location = New System.Drawing.Point(16, 374)
            Me.lblError.MaximumSize = New System.Drawing.Size(688, 0)
            Me.lblError.Name = "lblError"
            Me.lblError.Padding = New System.Windows.Forms.Padding(0, 8, 0, 0)
            Me.lblError.Size = New System.Drawing.Size(0, 23)
            Me.lblError.TabIndex = 7
            Me.lblError.Visible = False
            '
            'sepHeader
            '
            Me.sepHeader.AccessibleRole = System.Windows.Forms.AccessibleRole.Separator
            Me.sepHeader.Dock = System.Windows.Forms.DockStyle.Top
            Me.sepHeader.Location = New System.Drawing.Point(164, 60)
            Me.sepHeader.Name = "sepHeader"
            Me.sepHeader.Size = New System.Drawing.Size(556, 1)
            Me.sepHeader.TabIndex = 3
            Me.sepHeader.TabStop = False
            '
            'hdrPage
            '
            Me.hdrPage.AccessibleRole = System.Windows.Forms.AccessibleRole.StaticText
            Me.hdrPage.BackColor = System.Drawing.Color.White
            Me.hdrPage.Dock = System.Windows.Forms.DockStyle.Top
            Me.hdrPage.Glyph = SdsManager.Controls.WizardGlyph.Driver
            Me.hdrPage.Location = New System.Drawing.Point(164, 0)
            Me.hdrPage.Name = "hdrPage"
            Me.hdrPage.Size = New System.Drawing.Size(556, 60)
            Me.hdrPage.TabIndex = 2
            Me.hdrPage.TabStop = False
            '
            'wmkSide
            '
            Me.wmkSide.AccessibleRole = System.Windows.Forms.AccessibleRole.Graphic
            Me.wmkSide.Dock = System.Windows.Forms.DockStyle.Left
            Me.wmkSide.Glyph = SdsManager.Controls.WizardGlyph.Driver
            Me.wmkSide.Location = New System.Drawing.Point(0, 0)
            Me.wmkSide.Name = "wmkSide"
            Me.wmkSide.Size = New System.Drawing.Size(164, 466)
            Me.wmkSide.TabIndex = 4
            Me.wmkSide.TabStop = False
            '
            'sepButtons
            '
            Me.sepButtons.AccessibleRole = System.Windows.Forms.AccessibleRole.Separator
            Me.sepButtons.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.sepButtons.Location = New System.Drawing.Point(0, 466)
            Me.sepButtons.Name = "sepButtons"
            Me.sepButtons.Size = New System.Drawing.Size(720, 1)
            Me.sepButtons.TabIndex = 5
            Me.sepButtons.TabStop = False
            '
            'pnlButtons
            '
            Me.pnlButtons.AutoSize = True
            Me.pnlButtons.Controls.Add(Me.btnCancel)
            Me.pnlButtons.Controls.Add(Me.btnNext)
            Me.pnlButtons.Controls.Add(Me.btnBack)
            Me.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.pnlButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
            Me.pnlButtons.Location = New System.Drawing.Point(0, 467)
            Me.pnlButtons.Name = "pnlButtons"
            Me.pnlButtons.Padding = New System.Windows.Forms.Padding(12, 10, 12, 12)
            Me.pnlButtons.Size = New System.Drawing.Size(720, 53)
            Me.pnlButtons.TabIndex = 1
            '
            'btnCancel
            '
            Me.btnCancel.AutoSize = True
            Me.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
            Me.btnCancel.Location = New System.Drawing.Point(608, 13)
            Me.btnCancel.Margin = New System.Windows.Forms.Padding(8, 3, 3, 3)
            Me.btnCancel.MinimumSize = New System.Drawing.Size(85, 25)
            Me.btnCancel.Name = "btnCancel"
            Me.btnCancel.Size = New System.Drawing.Size(85, 25)
            Me.btnCancel.TabIndex = 2
            Me.btnCancel.Text = "Cancel"
            Me.btnCancel.UseVisualStyleBackColor = True
            '
            'btnNext
            '
            Me.btnNext.AutoSize = True
            Me.btnNext.Location = New System.Drawing.Point(512, 13)
            Me.btnNext.Margin = New System.Windows.Forms.Padding(0, 3, 3, 3)
            Me.btnNext.MinimumSize = New System.Drawing.Size(85, 25)
            Me.btnNext.Name = "btnNext"
            Me.btnNext.Size = New System.Drawing.Size(85, 25)
            Me.btnNext.TabIndex = 1
            Me.btnNext.Text = "Next >"
            Me.btnNext.UseVisualStyleBackColor = True
            '
            'btnBack
            '
            Me.btnBack.AutoSize = True
            Me.btnBack.Location = New System.Drawing.Point(427, 13)
            Me.btnBack.Margin = New System.Windows.Forms.Padding(3, 3, 0, 3)
            Me.btnBack.MinimumSize = New System.Drawing.Size(85, 25)
            Me.btnBack.Name = "btnBack"
            Me.btnBack.Size = New System.Drawing.Size(85, 25)
            Me.btnBack.TabIndex = 0
            Me.btnBack.Text = "< Back"
            Me.btnBack.UseVisualStyleBackColor = True
            '
            'DriverPackWizard
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.CancelButton = Me.btnCancel
            Me.ClientSize = New System.Drawing.Size(720, 520)
            Me.Controls.Add(Me.pnlPages)
            Me.Controls.Add(Me.sepHeader)
            Me.Controls.Add(Me.hdrPage)
            Me.Controls.Add(Me.wmkSide)
            Me.Controls.Add(Me.sepButtons)
            Me.Controls.Add(Me.pnlButtons)
            Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "DriverPackWizard"
            Me.ShowIcon = False
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
            Me.Text = "Add Driver Pack Wizard"
            Me.pnlPages.ResumeLayout(False)
            Me.pnlPages.PerformLayout()
            Me.pageDone.ResumeLayout(False)
            Me.pageDone.PerformLayout()
            Me.pageRun.ResumeLayout(False)
            Me.pageRun.PerformLayout()
            Me.pageReview.ResumeLayout(False)
            Me.pageReview.PerformLayout()
            Me.pageDrivers.ResumeLayout(False)
            Me.pageDrivers.PerformLayout()
            Me.pageModel.ResumeLayout(False)
            Me.pageModel.PerformLayout()
            Me.pageSource.ResumeLayout(False)
            Me.pageSource.PerformLayout()
            Me.pnlCatalog.ResumeLayout(False)
            Me.pnlCatalog.PerformLayout()
            Me.pnlFile.ResumeLayout(False)
            Me.pnlFile.PerformLayout()
            Me.pageWelcome.ResumeLayout(False)
            Me.pageWelcome.PerformLayout()
            Me.pnlButtons.ResumeLayout(False)
            Me.pnlButtons.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents pnlPages As SdsManager.ThemedPanel
        Friend WithEvents pageDone As SdsManager.ThemedPanel
        Friend WithEvents txtResult As SdsManager.ThemedTextBox
        Friend WithEvents lblDoneNext As SdsManager.ThemedLabel
        Friend WithEvents lblDone As SdsManager.ThemedLabel
        Friend WithEvents lblDoneTitle As SdsManager.ThemedLabel
        Friend WithEvents pageRun As SdsManager.ThemedPanel
        Friend WithEvents lblRunNote As SdsManager.ThemedLabel
        Friend WithEvents barProgress As SdsManager.ThemedProgressBar
        Friend WithEvents lblStage As SdsManager.ThemedLabel
        Friend WithEvents pageReview As SdsManager.ThemedPanel
        Friend WithEvents txtSummary As SdsManager.ThemedTextBox
        Friend WithEvents lblReview As SdsManager.ThemedLabel
        Friend WithEvents pageDrivers As SdsManager.ThemedPanel
        Friend WithEvents lvItems As SdsManager.ThemedListView
        Friend WithEvents colItem As System.Windows.Forms.ColumnHeader
        Friend WithEvents colCount As System.Windows.Forms.ColumnHeader
        Friend WithEvents lblDriversIntro As SdsManager.ThemedLabel
        Friend WithEvents chkX86 As SdsManager.ThemedCheckBox
        Friend WithEvents chkEnabled As SdsManager.ThemedCheckBox
        Friend WithEvents pageModel As SdsManager.ThemedPanel
        Friend WithEvents lvModels As SdsManager.ThemedListView
        Friend WithEvents colModel As System.Windows.Forms.ColumnHeader
        Friend WithEvents colSystem As System.Windows.Forms.ColumnHeader
        Friend WithEvents colSize As System.Windows.Forms.ColumnHeader
        Friend WithEvents txtSearch As SdsManager.ThemedTextBox
        Friend WithEvents lblModelIntro As SdsManager.ThemedLabel
        Friend WithEvents lblModelNote As SdsManager.ThemedLabel
        Friend WithEvents pageSource As SdsManager.ThemedPanel
        Friend WithEvents lblCatalogNote As SdsManager.ThemedLabel
        Friend WithEvents pnlCatalog As SdsManager.ThemedPanel
        Friend WithEvents cboMaker As SdsManager.ThemedComboBox
        Friend WithEvents lblMaker As SdsManager.ThemedLabel
        Friend WithEvents rbCatalog As SdsManager.ThemedRadioButton
        Friend WithEvents pnlFile As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents lblFile As SdsManager.ThemedLabel
        Friend WithEvents txtFile As SdsManager.ThemedTextBox
        Friend WithEvents btnBrowse As SdsManager.ThemedButton
        Friend WithEvents rbFile As SdsManager.ThemedRadioButton
        Friend WithEvents lblSourceIntro As SdsManager.ThemedLabel
        Friend WithEvents pageWelcome As SdsManager.ThemedPanel
        Friend WithEvents lblWelcomeNext As SdsManager.ThemedLabel
        Friend WithEvents lblWelcome As SdsManager.ThemedLabel
        Friend WithEvents lblWelcomeTitle As SdsManager.ThemedLabel
        Friend WithEvents lblError As SdsManager.ThemedLabel
        Friend WithEvents sepHeader As SdsManager.Controls.WizardSeparator
        Friend WithEvents hdrPage As SdsManager.Controls.WizardHeader
        Friend WithEvents wmkSide As SdsManager.Controls.WizardWatermark
        Friend WithEvents sepButtons As SdsManager.Controls.WizardSeparator
        Friend WithEvents pnlButtons As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnCancel As SdsManager.ThemedButton
        Friend WithEvents btnNext As SdsManager.ThemedButton
        Friend WithEvents btnBack As SdsManager.ThemedButton

    End Class

End Namespace
