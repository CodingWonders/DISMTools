Namespace Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class ImageAddWizard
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
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ImageAddWizard))
            Me.pnlPages = New SdsManager.ThemedPanel()
            Me.pageDone = New SdsManager.ThemedPanel()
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
            Me.pageSettings = New SdsManager.ThemedPanel()
            Me.txtUnattendFile = New SdsManager.ThemedTextBox()
            Me.tblUnattendFile = New SdsManager.ThemedTableLayoutPanel()
            Me.btnSelectFile = New SdsManager.ThemedButton()
            Me.btnRemoveFile = New SdsManager.ThemedButton()
            Me.lblUnattend = New SdsManager.ThemedLabel()
            Me.tblSettings = New SdsManager.ThemedTableLayoutPanel()
            Me.lblImageName = New SdsManager.ThemedLabel()
            Me.txtImageName = New SdsManager.ThemedTextBox()
            Me.lblDescription = New SdsManager.ThemedLabel()
            Me.txtDescription = New SdsManager.ThemedTextBox()
            Me.lblFileName = New SdsManager.ThemedLabel()
            Me.txtFileName = New SdsManager.ThemedTextBox()
            Me.lblPriority = New SdsManager.ThemedLabel()
            Me.txtPriority = New SdsManager.ThemedTextBox()
            Me.chkEnabled = New SdsManager.ThemedCheckBox()
            Me.pageImages = New SdsManager.ThemedPanel()
            Me.lvImages = New SdsManager.ThemedListView()
            Me.colName = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
            Me.colArchitecture = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
            Me.colVersion = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
            Me.colLanguages = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
            Me.colSize = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
            Me.pnlSelection = New SdsManager.ThemedFlowLayoutPanel()
            Me.btnSelectAll = New SdsManager.ThemedButton()
            Me.btnSelectNone = New SdsManager.ThemedButton()
            Me.lblSelection = New SdsManager.ThemedLabel()
            Me.lblImagesIntro = New SdsManager.ThemedLabel()
            Me.pageSource = New SdsManager.ThemedPanel()
            Me.lblSourceStatus = New SdsManager.ThemedLabel()
            Me.srcSource = New SdsManager.Controls.SourcePicker()
            Me.lblSourceIntro = New SdsManager.ThemedLabel()
            Me.pageGroup = New SdsManager.ThemedPanel()
            Me.pnlNewGroup = New SdsManager.ThemedPanel()
            Me.tblNewGroup = New SdsManager.ThemedTableLayoutPanel()
            Me.lblGroupName = New SdsManager.ThemedLabel()
            Me.txtGroupName = New SdsManager.ThemedTextBox()
            Me.lblGroupDescription = New SdsManager.ThemedLabel()
            Me.txtGroupDescription = New SdsManager.ThemedTextBox()
            Me.rbNewGroup = New SdsManager.ThemedRadioButton()
            Me.pnlExistingGroup = New SdsManager.ThemedPanel()
            Me.cboGroup = New SdsManager.ThemedComboBox()
            Me.rbExistingGroup = New SdsManager.ThemedRadioButton()
            Me.lblGroupIntro = New SdsManager.ThemedLabel()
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
            Me.pnlPages.SuspendLayout()
            Me.pageDone.SuspendLayout()
            Me.pageRun.SuspendLayout()
            Me.pageReview.SuspendLayout()
            Me.pageSettings.SuspendLayout()
            Me.tblUnattendFile.SuspendLayout()
            Me.tblSettings.SuspendLayout()
            Me.pageImages.SuspendLayout()
            Me.pnlSelection.SuspendLayout()
            Me.pageSource.SuspendLayout()
            Me.pageGroup.SuspendLayout()
            Me.pnlNewGroup.SuspendLayout()
            Me.tblNewGroup.SuspendLayout()
            Me.pnlExistingGroup.SuspendLayout()
            Me.pageWelcome.SuspendLayout()
            Me.pnlButtons.SuspendLayout()
            Me.SuspendLayout()
            '
            'pnlPages
            '
            Me.pnlPages.Controls.Add(Me.pageDone)
            Me.pnlPages.Controls.Add(Me.pageRun)
            Me.pnlPages.Controls.Add(Me.pageReview)
            Me.pnlPages.Controls.Add(Me.pageSettings)
            Me.pnlPages.Controls.Add(Me.pageImages)
            Me.pnlPages.Controls.Add(Me.pageSource)
            Me.pnlPages.Controls.Add(Me.pageGroup)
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
            Me.pageDone.Controls.Add(Me.lblDoneNext)
            Me.pageDone.Controls.Add(Me.lblDone)
            Me.pageDone.Controls.Add(Me.lblDoneTitle)
            Me.pageDone.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageDone.Location = New System.Drawing.Point(16, 12)
            Me.pageDone.Name = "pageDone"
            Me.pageDone.Size = New System.Drawing.Size(524, 362)
            Me.pageDone.TabIndex = 7
            Me.pageDone.Visible = False
            '
            'lblDoneNext
            '
            Me.lblDoneNext.AutoSize = True
            Me.lblDoneNext.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblDoneNext.Location = New System.Drawing.Point(0, 74)
            Me.lblDoneNext.MaximumSize = New System.Drawing.Size(524, 0)
            Me.lblDoneNext.Name = "lblDoneNext"
            Me.lblDoneNext.Padding = New System.Windows.Forms.Padding(0, 0, 0, 10)
            Me.lblDoneNext.Size = New System.Drawing.Size(174, 25)
            Me.lblDoneNext.TabIndex = 2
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
            Me.lblDoneTitle.Text = "Completing the Add Install Images Wizard"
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
            Me.pageRun.TabIndex = 6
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
            Me.lblRunNote.Size = New System.Drawing.Size(564, 27)
            Me.lblRunNote.TabIndex = 2
            Me.lblRunNote.Text = "You can close the wizard now. The server keeps adding the images, and the Jobs pa" & _
        "ge shows the progress."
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
            Me.pageReview.TabIndex = 5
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
            Me.lblReview.Size = New System.Drawing.Size(479, 25)
            Me.lblReview.TabIndex = 0
            Me.lblReview.Text = "Check the settings below. To add the images, click Add. To change something, clic" & _
        "k Back."
            '
            'pageSettings
            '
            Me.pageSettings.Controls.Add(Me.tblUnattendFile)
            Me.pageSettings.Controls.Add(Me.lblUnattend)
            Me.pageSettings.Controls.Add(Me.tblSettings)
            Me.pageSettings.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageSettings.Location = New System.Drawing.Point(16, 12)
            Me.pageSettings.Name = "pageSettings"
            Me.pageSettings.Size = New System.Drawing.Size(524, 362)
            Me.pageSettings.TabIndex = 4
            Me.pageSettings.Visible = False
            '
            'tblUnattendFile
            '
            Me.tblUnattendFile.AutoSize = True
            Me.tblUnattendFile.ColumnCount = 3
            Me.tblUnattendFile.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tblUnattendFile.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            Me.tblUnattendFile.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            Me.tblUnattendFile.Controls.Add(Me.txtUnattendFile, 0, 0)
            Me.tblUnattendFile.Controls.Add(Me.btnSelectFile, 1, 0)
            Me.tblUnattendFile.Controls.Add(Me.btnRemoveFile, 2, 0)
            Me.tblUnattendFile.Dock = System.Windows.Forms.DockStyle.Top
            Me.tblUnattendFile.Location = New System.Drawing.Point(0, 154)
            Me.tblUnattendFile.Name = "tblUnattendFile"
            Me.tblUnattendFile.RowCount = 1
            Me.tblUnattendFile.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
            Me.tblUnattendFile.Size = New System.Drawing.Size(524, 33)
            Me.tblUnattendFile.TabIndex = 2
            '
            'txtUnattendFile
            '
            Me.txtUnattendFile.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtUnattendFile.Location = New System.Drawing.Point(0, 5)
            Me.txtUnattendFile.Margin = New System.Windows.Forms.Padding(0, 4, 6, 4)
            Me.txtUnattendFile.Name = "txtUnattendFile"
            Me.txtUnattendFile.ReadOnly = True
            Me.txtUnattendFile.Size = New System.Drawing.Size(323, 23)
            Me.txtUnattendFile.TabIndex = 0
            '
            'btnSelectFile
            '
            Me.btnSelectFile.AutoSize = True
            Me.btnSelectFile.Location = New System.Drawing.Point(329, 4)
            Me.btnSelectFile.Margin = New System.Windows.Forms.Padding(0, 4, 6, 4)
            Me.btnSelectFile.MinimumSize = New System.Drawing.Size(85, 25)
            Me.btnSelectFile.Name = "btnSelectFile"
            Me.btnSelectFile.Size = New System.Drawing.Size(98, 25)
            Me.btnSelectFile.TabIndex = 1
            Me.btnSelectFile.Text = "Select File..."
            Me.btnSelectFile.UseVisualStyleBackColor = True
            '
            'btnRemoveFile
            '
            Me.btnRemoveFile.AutoSize = True
            Me.btnRemoveFile.Enabled = False
            Me.btnRemoveFile.Location = New System.Drawing.Point(433, 4)
            Me.btnRemoveFile.Margin = New System.Windows.Forms.Padding(0, 4, 0, 4)
            Me.btnRemoveFile.MinimumSize = New System.Drawing.Size(85, 25)
            Me.btnRemoveFile.Name = "btnRemoveFile"
            Me.btnRemoveFile.Size = New System.Drawing.Size(85, 25)
            Me.btnRemoveFile.TabIndex = 2
            Me.btnRemoveFile.Text = "Remove"
            Me.btnRemoveFile.UseVisualStyleBackColor = True
            '
            'lblUnattend
            '
            Me.lblUnattend.AutoSize = True
            Me.lblUnattend.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblUnattend.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblUnattend.Location = New System.Drawing.Point(0, 129)
            Me.lblUnattend.MaximumSize = New System.Drawing.Size(688, 0)
            Me.lblUnattend.Name = "lblUnattend"
            Me.lblUnattend.Padding = New System.Windows.Forms.Padding(0, 8, 0, 2)
            Me.lblUnattend.Size = New System.Drawing.Size(173, 25)
            Me.lblUnattend.TabIndex = 1
            Me.lblUnattend.Text = "Image unattend file (optional)"
            '
            'tblSettings
            '
            Me.tblSettings.AutoSize = True
            Me.tblSettings.ColumnCount = 2
            Me.tblSettings.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
            Me.tblSettings.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
            Me.tblSettings.Controls.Add(Me.lblImageName, 0, 0)
            Me.tblSettings.Controls.Add(Me.txtImageName, 0, 1)
            Me.tblSettings.Controls.Add(Me.lblDescription, 1, 0)
            Me.tblSettings.Controls.Add(Me.txtDescription, 1, 1)
            Me.tblSettings.Controls.Add(Me.lblFileName, 0, 2)
            Me.tblSettings.Controls.Add(Me.txtFileName, 0, 3)
            Me.tblSettings.Controls.Add(Me.lblPriority, 1, 2)
            Me.tblSettings.Controls.Add(Me.txtPriority, 1, 3)
            Me.tblSettings.Controls.Add(Me.chkEnabled, 0, 4)
            Me.tblSettings.Dock = System.Windows.Forms.DockStyle.Top
            Me.tblSettings.Location = New System.Drawing.Point(0, 0)
            Me.tblSettings.Margin = New System.Windows.Forms.Padding(0)
            Me.tblSettings.Name = "tblSettings"
            Me.tblSettings.RowCount = 5
            Me.tblSettings.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblSettings.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblSettings.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblSettings.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblSettings.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblSettings.Size = New System.Drawing.Size(524, 129)
            Me.tblSettings.TabIndex = 0
            '
            'lblImageName
            '
            Me.lblImageName.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblImageName.AutoSize = True
            Me.lblImageName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblImageName.Location = New System.Drawing.Point(3, 6)
            Me.lblImageName.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblImageName.Name = "lblImageName"
            Me.lblImageName.Size = New System.Drawing.Size(73, 15)
            Me.lblImageName.TabIndex = 0
            Me.lblImageName.Text = "Image name"
            '
            'txtImageName
            '
            Me.txtImageName.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtImageName.Location = New System.Drawing.Point(3, 23)
            Me.txtImageName.Margin = New System.Windows.Forms.Padding(3, 2, 9, 4)
            Me.txtImageName.Name = "txtImageName"
            Me.txtImageName.Size = New System.Drawing.Size(250, 23)
            Me.txtImageName.TabIndex = 1
            '
            'lblDescription
            '
            Me.lblDescription.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblDescription.AutoSize = True
            Me.lblDescription.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblDescription.Location = New System.Drawing.Point(265, 6)
            Me.lblDescription.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblDescription.Name = "lblDescription"
            Me.lblDescription.Size = New System.Drawing.Size(67, 15)
            Me.lblDescription.TabIndex = 2
            Me.lblDescription.Text = "Description"
            '
            'txtDescription
            '
            Me.txtDescription.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtDescription.Location = New System.Drawing.Point(265, 23)
            Me.txtDescription.Margin = New System.Windows.Forms.Padding(3, 2, 9, 4)
            Me.txtDescription.Name = "txtDescription"
            Me.txtDescription.Size = New System.Drawing.Size(250, 23)
            Me.txtDescription.TabIndex = 3
            '
            'lblFileName
            '
            Me.lblFileName.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblFileName.AutoSize = True
            Me.lblFileName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblFileName.Location = New System.Drawing.Point(3, 56)
            Me.lblFileName.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblFileName.Name = "lblFileName"
            Me.lblFileName.Size = New System.Drawing.Size(181, 15)
            Me.lblFileName.TabIndex = 4
            Me.lblFileName.Text = "File name in the group (optional)"
            '
            'txtFileName
            '
            Me.txtFileName.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtFileName.Location = New System.Drawing.Point(3, 73)
            Me.txtFileName.Margin = New System.Windows.Forms.Padding(3, 2, 9, 4)
            Me.txtFileName.Name = "txtFileName"
            Me.txtFileName.Size = New System.Drawing.Size(250, 23)
            Me.txtFileName.TabIndex = 5
            '
            'lblPriority
            '
            Me.lblPriority.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblPriority.AutoSize = True
            Me.lblPriority.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblPriority.Location = New System.Drawing.Point(265, 56)
            Me.lblPriority.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblPriority.Name = "lblPriority"
            Me.lblPriority.Size = New System.Drawing.Size(100, 15)
            Me.lblPriority.TabIndex = 6
            Me.lblPriority.Text = "Priority (optional)"
            '
            'txtPriority
            '
            Me.txtPriority.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtPriority.Location = New System.Drawing.Point(265, 73)
            Me.txtPriority.Margin = New System.Windows.Forms.Padding(3, 2, 9, 4)
            Me.txtPriority.Name = "txtPriority"
            Me.txtPriority.Size = New System.Drawing.Size(250, 23)
            Me.txtPriority.TabIndex = 7
            '
            'chkEnabled
            '
            Me.chkEnabled.AutoSize = True
            Me.chkEnabled.Checked = True
            Me.chkEnabled.CheckState = System.Windows.Forms.CheckState.Checked
            Me.tblSettings.SetColumnSpan(Me.chkEnabled, 2)
            Me.chkEnabled.Location = New System.Drawing.Point(3, 106)
            Me.chkEnabled.Margin = New System.Windows.Forms.Padding(3, 6, 3, 4)
            Me.chkEnabled.Name = "chkEnabled"
            Me.chkEnabled.Size = New System.Drawing.Size(246, 19)
            Me.chkEnabled.TabIndex = 8
            Me.chkEnabled.Text = "Offer the images to computers right away"
            Me.chkEnabled.UseVisualStyleBackColor = True
            '
            'pageImages
            '
            Me.pageImages.Controls.Add(Me.lvImages)
            Me.pageImages.Controls.Add(Me.pnlSelection)
            Me.pageImages.Controls.Add(Me.lblImagesIntro)
            Me.pageImages.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageImages.Location = New System.Drawing.Point(16, 12)
            Me.pageImages.Name = "pageImages"
            Me.pageImages.Size = New System.Drawing.Size(524, 362)
            Me.pageImages.TabIndex = 3
            Me.pageImages.Visible = False
            '
            'lvImages
            '
            Me.lvImages.CheckBoxes = True
            Me.lvImages.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.colName, Me.colArchitecture, Me.colVersion, Me.colLanguages, Me.colSize})
            Me.lvImages.Dock = System.Windows.Forms.DockStyle.Fill
            Me.lvImages.FullRowSelect = True
            Me.lvImages.HideSelection = False
            Me.lvImages.Location = New System.Drawing.Point(0, 62)
            Me.lvImages.Name = "lvImages"
            Me.lvImages.Size = New System.Drawing.Size(524, 300)
            Me.lvImages.TabIndex = 2
            Me.lvImages.UseCompatibleStateImageBehavior = False
            Me.lvImages.View = System.Windows.Forms.View.Details
            '
            'colName
            '
            Me.colName.Text = "Name"
            Me.colName.Width = 250
            '
            'colArchitecture
            '
            Me.colArchitecture.Text = "Architecture"
            Me.colArchitecture.Width = 85
            '
            'colVersion
            '
            Me.colVersion.Text = "Version"
            Me.colVersion.Width = 115
            '
            'colLanguages
            '
            Me.colLanguages.Text = "Languages"
            Me.colLanguages.Width = 100
            '
            'colSize
            '
            Me.colSize.Text = "Size"
            Me.colSize.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            Me.colSize.Width = 85
            '
            'pnlSelection
            '
            Me.pnlSelection.AutoSize = True
            Me.pnlSelection.Controls.Add(Me.btnSelectAll)
            Me.pnlSelection.Controls.Add(Me.btnSelectNone)
            Me.pnlSelection.Controls.Add(Me.lblSelection)
            Me.pnlSelection.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlSelection.Location = New System.Drawing.Point(0, 25)
            Me.pnlSelection.Name = "pnlSelection"
            Me.pnlSelection.Padding = New System.Windows.Forms.Padding(0, 0, 0, 6)
            Me.pnlSelection.Size = New System.Drawing.Size(524, 37)
            Me.pnlSelection.TabIndex = 1
            Me.pnlSelection.WrapContents = False
            '
            'btnSelectAll
            '
            Me.btnSelectAll.AutoSize = True
            Me.btnSelectAll.Location = New System.Drawing.Point(0, 3)
            Me.btnSelectAll.Margin = New System.Windows.Forms.Padding(0, 3, 6, 3)
            Me.btnSelectAll.MinimumSize = New System.Drawing.Size(85, 25)
            Me.btnSelectAll.Name = "btnSelectAll"
            Me.btnSelectAll.Size = New System.Drawing.Size(85, 25)
            Me.btnSelectAll.TabIndex = 0
            Me.btnSelectAll.Text = "Select all"
            Me.btnSelectAll.UseVisualStyleBackColor = True
            '
            'btnSelectNone
            '
            Me.btnSelectNone.AutoSize = True
            Me.btnSelectNone.Location = New System.Drawing.Point(94, 3)
            Me.btnSelectNone.MinimumSize = New System.Drawing.Size(85, 25)
            Me.btnSelectNone.Name = "btnSelectNone"
            Me.btnSelectNone.Size = New System.Drawing.Size(85, 25)
            Me.btnSelectNone.TabIndex = 1
            Me.btnSelectNone.Text = "Select none"
            Me.btnSelectNone.UseVisualStyleBackColor = True
            '
            'lblSelection
            '
            Me.lblSelection.AutoSize = True
            Me.lblSelection.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblSelection.Location = New System.Drawing.Point(191, 8)
            Me.lblSelection.Margin = New System.Windows.Forms.Padding(9, 8, 3, 0)
            Me.lblSelection.Name = "lblSelection"
            Me.lblSelection.Size = New System.Drawing.Size(0, 15)
            Me.lblSelection.TabIndex = 2
            '
            'lblImagesIntro
            '
            Me.lblImagesIntro.AutoSize = True
            Me.lblImagesIntro.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblImagesIntro.Location = New System.Drawing.Point(0, 0)
            Me.lblImagesIntro.MaximumSize = New System.Drawing.Size(688, 0)
            Me.lblImagesIntro.Name = "lblImagesIntro"
            Me.lblImagesIntro.Padding = New System.Windows.Forms.Padding(0, 0, 0, 10)
            Me.lblImagesIntro.Size = New System.Drawing.Size(377, 25)
            Me.lblImagesIntro.TabIndex = 0
            Me.lblImagesIntro.Text = "The file contains these images. Clear the ones you do not want to add."
            '
            'pageSource
            '
            Me.pageSource.Controls.Add(Me.lblSourceStatus)
            Me.pageSource.Controls.Add(Me.srcSource)
            Me.pageSource.Controls.Add(Me.lblSourceIntro)
            Me.pageSource.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageSource.Location = New System.Drawing.Point(16, 12)
            Me.pageSource.Name = "pageSource"
            Me.pageSource.Size = New System.Drawing.Size(524, 362)
            Me.pageSource.TabIndex = 2
            Me.pageSource.Visible = False
            '
            'lblSourceStatus
            '
            Me.lblSourceStatus.AutoSize = True
            Me.lblSourceStatus.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblSourceStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblSourceStatus.Location = New System.Drawing.Point(0, 110)
            Me.lblSourceStatus.MaximumSize = New System.Drawing.Size(688, 0)
            Me.lblSourceStatus.Name = "lblSourceStatus"
            Me.lblSourceStatus.Padding = New System.Windows.Forms.Padding(0, 8, 0, 0)
            Me.lblSourceStatus.Size = New System.Drawing.Size(0, 23)
            Me.lblSourceStatus.TabIndex = 2
            '
            'srcSource
            '
            Me.srcSource.AllowServerPath = False
            Me.srcSource.Dock = System.Windows.Forms.DockStyle.Top
            Me.srcSource.FileFilter = "Windows images (*.wim;*.esd)|*.wim;*.esd|All files|*.*"
            Me.srcSource.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.srcSource.LocalCaption = "WIM or ESD file on this computer"
            Me.srcSource.Location = New System.Drawing.Point(0, 25)
            Me.srcSource.Name = "srcSource"
            Me.srcSource.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
            Me.srcSource.ServerCaption = "Path on the server"
            Me.srcSource.ServerPlaceholder = Nothing
            Me.srcSource.Size = New System.Drawing.Size(524, 85)
            Me.srcSource.TabIndex = 1
            '
            'lblSourceIntro
            '
            Me.lblSourceIntro.AutoSize = True
            Me.lblSourceIntro.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblSourceIntro.Location = New System.Drawing.Point(0, 0)
            Me.lblSourceIntro.MaximumSize = New System.Drawing.Size(688, 0)
            Me.lblSourceIntro.Name = "lblSourceIntro"
            Me.lblSourceIntro.Padding = New System.Windows.Forms.Padding(0, 0, 0, 10)
            Me.lblSourceIntro.Size = New System.Drawing.Size(585, 25)
            Me.lblSourceIntro.TabIndex = 0
            Me.lblSourceIntro.Text = "Choose the file that holds the images. It is uploaded to the server when you clic" & _
        "k Next, which can take a while."
            '
            'pageGroup
            '
            Me.pageGroup.Controls.Add(Me.pnlNewGroup)
            Me.pageGroup.Controls.Add(Me.rbNewGroup)
            Me.pageGroup.Controls.Add(Me.pnlExistingGroup)
            Me.pageGroup.Controls.Add(Me.rbExistingGroup)
            Me.pageGroup.Controls.Add(Me.lblGroupIntro)
            Me.pageGroup.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageGroup.Location = New System.Drawing.Point(16, 12)
            Me.pageGroup.Name = "pageGroup"
            Me.pageGroup.Size = New System.Drawing.Size(524, 362)
            Me.pageGroup.TabIndex = 1
            Me.pageGroup.Visible = False
            '
            'pnlNewGroup
            '
            Me.pnlNewGroup.AutoSize = True
            Me.pnlNewGroup.Controls.Add(Me.tblNewGroup)
            Me.pnlNewGroup.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlNewGroup.Location = New System.Drawing.Point(0, 110)
            Me.pnlNewGroup.Name = "pnlNewGroup"
            Me.pnlNewGroup.Padding = New System.Windows.Forms.Padding(19, 0, 0, 0)
            Me.pnlNewGroup.Size = New System.Drawing.Size(524, 50)
            Me.pnlNewGroup.TabIndex = 4
            '
            'tblNewGroup
            '
            Me.tblNewGroup.AutoSize = True
            Me.tblNewGroup.ColumnCount = 2
            Me.tblNewGroup.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
            Me.tblNewGroup.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
            Me.tblNewGroup.Controls.Add(Me.lblGroupName, 0, 0)
            Me.tblNewGroup.Controls.Add(Me.txtGroupName, 0, 1)
            Me.tblNewGroup.Controls.Add(Me.lblGroupDescription, 1, 0)
            Me.tblNewGroup.Controls.Add(Me.txtGroupDescription, 1, 1)
            Me.tblNewGroup.Dock = System.Windows.Forms.DockStyle.Top
            Me.tblNewGroup.Location = New System.Drawing.Point(19, 0)
            Me.tblNewGroup.Margin = New System.Windows.Forms.Padding(0)
            Me.tblNewGroup.Name = "tblNewGroup"
            Me.tblNewGroup.RowCount = 2
            Me.tblNewGroup.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblNewGroup.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tblNewGroup.Size = New System.Drawing.Size(505, 50)
            Me.tblNewGroup.TabIndex = 0
            '
            'lblGroupName
            '
            Me.lblGroupName.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblGroupName.AutoSize = True
            Me.lblGroupName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblGroupName.Location = New System.Drawing.Point(3, 6)
            Me.lblGroupName.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblGroupName.Name = "lblGroupName"
            Me.lblGroupName.Size = New System.Drawing.Size(39, 15)
            Me.lblGroupName.TabIndex = 0
            Me.lblGroupName.Text = "Name"
            '
            'txtGroupName
            '
            Me.txtGroupName.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtGroupName.Location = New System.Drawing.Point(3, 23)
            Me.txtGroupName.Margin = New System.Windows.Forms.Padding(3, 2, 9, 4)
            Me.txtGroupName.Name = "txtGroupName"
            Me.txtGroupName.Size = New System.Drawing.Size(240, 23)
            Me.txtGroupName.TabIndex = 1
            '
            'lblGroupDescription
            '
            Me.lblGroupDescription.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblGroupDescription.AutoSize = True
            Me.lblGroupDescription.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblGroupDescription.Location = New System.Drawing.Point(255, 6)
            Me.lblGroupDescription.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
            Me.lblGroupDescription.Name = "lblGroupDescription"
            Me.lblGroupDescription.Size = New System.Drawing.Size(122, 15)
            Me.lblGroupDescription.TabIndex = 2
            Me.lblGroupDescription.Text = "Description (optional)"
            '
            'txtGroupDescription
            '
            Me.txtGroupDescription.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtGroupDescription.Location = New System.Drawing.Point(255, 23)
            Me.txtGroupDescription.Margin = New System.Windows.Forms.Padding(3, 2, 9, 4)
            Me.txtGroupDescription.Name = "txtGroupDescription"
            Me.txtGroupDescription.Size = New System.Drawing.Size(241, 23)
            Me.txtGroupDescription.TabIndex = 3
            '
            'rbNewGroup
            '
            Me.rbNewGroup.AutoSize = True
            Me.rbNewGroup.Dock = System.Windows.Forms.DockStyle.Top
            Me.rbNewGroup.Location = New System.Drawing.Point(0, 77)
            Me.rbNewGroup.Name = "rbNewGroup"
            Me.rbNewGroup.Padding = New System.Windows.Forms.Padding(3, 10, 0, 4)
            Me.rbNewGroup.Size = New System.Drawing.Size(524, 33)
            Me.rbNewGroup.TabIndex = 3
            Me.rbNewGroup.TabStop = True
            Me.rbNewGroup.Text = "Create a group for them:"
            Me.rbNewGroup.UseVisualStyleBackColor = True
            '
            'pnlExistingGroup
            '
            Me.pnlExistingGroup.Controls.Add(Me.cboGroup)
            Me.pnlExistingGroup.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlExistingGroup.Location = New System.Drawing.Point(0, 48)
            Me.pnlExistingGroup.Name = "pnlExistingGroup"
            Me.pnlExistingGroup.Padding = New System.Windows.Forms.Padding(22, 0, 9, 0)
            Me.pnlExistingGroup.Size = New System.Drawing.Size(524, 29)
            Me.pnlExistingGroup.TabIndex = 2
            '
            'cboGroup
            '
            Me.cboGroup.Dock = System.Windows.Forms.DockStyle.Top
            Me.cboGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboGroup.FormattingEnabled = True
            Me.cboGroup.Location = New System.Drawing.Point(22, 0)
            Me.cboGroup.Name = "cboGroup"
            Me.cboGroup.Size = New System.Drawing.Size(493, 23)
            Me.cboGroup.TabIndex = 0
            '
            'rbExistingGroup
            '
            Me.rbExistingGroup.AutoSize = True
            Me.rbExistingGroup.Checked = True
            Me.rbExistingGroup.Dock = System.Windows.Forms.DockStyle.Top
            Me.rbExistingGroup.Location = New System.Drawing.Point(0, 25)
            Me.rbExistingGroup.Name = "rbExistingGroup"
            Me.rbExistingGroup.Padding = New System.Windows.Forms.Padding(3, 0, 0, 4)
            Me.rbExistingGroup.Size = New System.Drawing.Size(524, 23)
            Me.rbExistingGroup.TabIndex = 1
            Me.rbExistingGroup.TabStop = True
            Me.rbExistingGroup.Text = "Add the images to an existing group:"
            Me.rbExistingGroup.UseVisualStyleBackColor = True
            '
            'lblGroupIntro
            '
            Me.lblGroupIntro.AutoSize = True
            Me.lblGroupIntro.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblGroupIntro.Location = New System.Drawing.Point(0, 0)
            Me.lblGroupIntro.MaximumSize = New System.Drawing.Size(688, 0)
            Me.lblGroupIntro.Name = "lblGroupIntro"
            Me.lblGroupIntro.Padding = New System.Windows.Forms.Padding(0, 0, 0, 10)
            Me.lblGroupIntro.Size = New System.Drawing.Size(633, 25)
            Me.lblGroupIntro.TabIndex = 0
            Me.lblGroupIntro.Text = "Images of one group share their files, so similar images take little extra space." & _
        " Permissions can be set for a whole group."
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
            Me.lblWelcome.Text = resources.GetString("lblWelcome.Text")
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
            Me.lblWelcomeTitle.Text = "Welcome to the Add Install Images Wizard"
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
            Me.lblError.TabIndex = 8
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
            Me.hdrPage.Glyph = SdsManager.Controls.WizardGlyph.Disc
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
            Me.wmkSide.Glyph = SdsManager.Controls.WizardGlyph.Disc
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
            'ImageAddWizard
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
            Me.Name = "ImageAddWizard"
            Me.ShowIcon = False
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
            Me.Text = "Add Install Images Wizard"
            Me.pnlPages.ResumeLayout(False)
            Me.pnlPages.PerformLayout()
            Me.pageDone.ResumeLayout(False)
            Me.pageDone.PerformLayout()
            Me.pageRun.ResumeLayout(False)
            Me.pageRun.PerformLayout()
            Me.pageReview.ResumeLayout(False)
            Me.pageReview.PerformLayout()
            Me.pageSettings.ResumeLayout(False)
            Me.pageSettings.PerformLayout()
            Me.tblUnattendFile.ResumeLayout(False)
            Me.tblUnattendFile.PerformLayout()
            Me.tblSettings.ResumeLayout(False)
            Me.tblSettings.PerformLayout()
            Me.pageImages.ResumeLayout(False)
            Me.pageImages.PerformLayout()
            Me.pnlSelection.ResumeLayout(False)
            Me.pnlSelection.PerformLayout()
            Me.pageSource.ResumeLayout(False)
            Me.pageSource.PerformLayout()
            Me.pageGroup.ResumeLayout(False)
            Me.pageGroup.PerformLayout()
            Me.pnlNewGroup.ResumeLayout(False)
            Me.pnlNewGroup.PerformLayout()
            Me.tblNewGroup.ResumeLayout(False)
            Me.tblNewGroup.PerformLayout()
            Me.pnlExistingGroup.ResumeLayout(False)
            Me.pageWelcome.ResumeLayout(False)
            Me.pageWelcome.PerformLayout()
            Me.pnlButtons.ResumeLayout(False)
            Me.pnlButtons.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents pnlPages As SdsManager.ThemedPanel
        Friend WithEvents pageWelcome As SdsManager.ThemedPanel
        Friend WithEvents lblWelcomeTitle As SdsManager.ThemedLabel
        Friend WithEvents lblWelcome As SdsManager.ThemedLabel
        Friend WithEvents lblWelcomeNext As SdsManager.ThemedLabel
        Friend WithEvents pageGroup As SdsManager.ThemedPanel
        Friend WithEvents lblGroupIntro As SdsManager.ThemedLabel
        Friend WithEvents rbExistingGroup As SdsManager.ThemedRadioButton
        Friend WithEvents pnlExistingGroup As SdsManager.ThemedPanel
        Friend WithEvents cboGroup As SdsManager.ThemedComboBox
        Friend WithEvents rbNewGroup As SdsManager.ThemedRadioButton
        Friend WithEvents pnlNewGroup As SdsManager.ThemedPanel
        Friend WithEvents tblNewGroup As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents lblGroupName As SdsManager.ThemedLabel
        Friend WithEvents txtGroupName As SdsManager.ThemedTextBox
        Friend WithEvents lblGroupDescription As SdsManager.ThemedLabel
        Friend WithEvents txtGroupDescription As SdsManager.ThemedTextBox
        Friend WithEvents pageSource As SdsManager.ThemedPanel
        Friend WithEvents lblSourceIntro As SdsManager.ThemedLabel
        Friend WithEvents srcSource As SdsManager.Controls.SourcePicker
        Friend WithEvents lblSourceStatus As SdsManager.ThemedLabel
        Friend WithEvents pageImages As SdsManager.ThemedPanel
        Friend WithEvents lblImagesIntro As SdsManager.ThemedLabel
        Friend WithEvents pnlSelection As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnSelectAll As SdsManager.ThemedButton
        Friend WithEvents btnSelectNone As SdsManager.ThemedButton
        Friend WithEvents lblSelection As SdsManager.ThemedLabel
        Friend WithEvents lvImages As SdsManager.ThemedListView
        Friend WithEvents colName As System.Windows.Forms.ColumnHeader
        Friend WithEvents colArchitecture As System.Windows.Forms.ColumnHeader
        Friend WithEvents colVersion As System.Windows.Forms.ColumnHeader
        Friend WithEvents colLanguages As System.Windows.Forms.ColumnHeader
        Friend WithEvents colSize As System.Windows.Forms.ColumnHeader
        Friend WithEvents pageSettings As SdsManager.ThemedPanel
        Friend WithEvents tblSettings As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents lblImageName As SdsManager.ThemedLabel
        Friend WithEvents txtImageName As SdsManager.ThemedTextBox
        Friend WithEvents lblDescription As SdsManager.ThemedLabel
        Friend WithEvents txtDescription As SdsManager.ThemedTextBox
        Friend WithEvents lblFileName As SdsManager.ThemedLabel
        Friend WithEvents txtFileName As SdsManager.ThemedTextBox
        Friend WithEvents lblPriority As SdsManager.ThemedLabel
        Friend WithEvents txtPriority As SdsManager.ThemedTextBox
        Friend WithEvents chkEnabled As SdsManager.ThemedCheckBox
        Friend WithEvents lblUnattend As SdsManager.ThemedLabel
        Friend WithEvents tblUnattendFile As SdsManager.ThemedTableLayoutPanel
        Friend WithEvents btnSelectFile As SdsManager.ThemedButton
        Friend WithEvents btnRemoveFile As SdsManager.ThemedButton
        Friend WithEvents txtUnattendFile As SdsManager.ThemedTextBox
        Friend WithEvents pageReview As SdsManager.ThemedPanel
        Friend WithEvents lblReview As SdsManager.ThemedLabel
        Friend WithEvents txtSummary As SdsManager.ThemedTextBox
        Friend WithEvents pageRun As SdsManager.ThemedPanel
        Friend WithEvents lblStage As SdsManager.ThemedLabel
        Friend WithEvents barProgress As SdsManager.ThemedProgressBar
        Friend WithEvents lblRunNote As SdsManager.ThemedLabel
        Friend WithEvents pageDone As SdsManager.ThemedPanel
        Friend WithEvents lblDoneTitle As SdsManager.ThemedLabel
        Friend WithEvents lblDone As SdsManager.ThemedLabel
        Friend WithEvents lblDoneNext As SdsManager.ThemedLabel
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
