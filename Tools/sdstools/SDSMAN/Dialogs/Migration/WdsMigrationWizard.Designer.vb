Namespace Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class WdsMigrationWizard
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
            Me.hdrPage = New SdsManager.Controls.WizardHeader()
            Me.sepHeader = New SdsManager.Controls.WizardSeparator()
            Me.sepButtons = New SdsManager.Controls.WizardSeparator()
            Me.wmkSide = New SdsManager.Controls.WizardWatermark()
            Me.pnlButtons = New SdsManager.ThemedFlowLayoutPanel()
            Me.btnCancel = New SdsManager.ThemedButton()
            Me.btnNext = New SdsManager.ThemedButton()
            Me.btnBack = New SdsManager.ThemedButton()
            Me.btnSaveLog = New SdsManager.ThemedButton()
            Me.pnlPages = New SdsManager.ThemedPanel()
            Me.pageRun = New SdsManager.ThemedPanel()
            Me.txtLog = New SdsManager.ThemedTextBox()
            Me.lblResult = New SdsManager.ThemedLabel()
            Me.barProgress = New SdsManager.ThemedProgressBar()
            Me.lblStage = New SdsManager.ThemedLabel()
            Me.pageConfirm = New SdsManager.ThemedPanel()
            Me.txtSummary = New SdsManager.ThemedTextBox()
            Me.lblConfirm = New SdsManager.ThemedLabel()
            Me.pageOptions = New SdsManager.ThemedPanel()
            Me.lblStopWdsNote = New SdsManager.ThemedLabel()
            Me.chkStopWds = New SdsManager.ThemedCheckBox()
            Me.lblBootNote = New SdsManager.ThemedLabel()
            Me.cboBootImage = New SdsManager.ThemedComboBox()
            Me.lblBootImage = New SdsManager.ThemedLabel()
            Me.pageInventory = New SdsManager.ThemedPanel()
            Me.lvInventory = New SdsManager.ThemedListView()
            Me.colItem = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
            Me.colDetails = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
            Me.lblInventoryNotes = New SdsManager.ThemedLabel()
            Me.lblInventory = New SdsManager.ThemedLabel()
            Me.pageWelcome = New SdsManager.ThemedPanel()
            Me.lblChecks = New SdsManager.ThemedLabel()
            Me.lblWelcome = New SdsManager.ThemedLabel()
            Me.lblWelcomeTitle = New SdsManager.ThemedLabel()
            Me.pageDone = New SdsManager.ThemedPanel()
            Me.lblDoneNext = New SdsManager.ThemedLabel()
            Me.lblDone = New SdsManager.ThemedLabel()
            Me.lblDoneTitle = New SdsManager.ThemedLabel()
            Me.pnlButtons.SuspendLayout()
            Me.pnlPages.SuspendLayout()
            Me.pageRun.SuspendLayout()
            Me.pageConfirm.SuspendLayout()
            Me.pageOptions.SuspendLayout()
            Me.pageInventory.SuspendLayout()
            Me.pageWelcome.SuspendLayout()
            Me.pageDone.SuspendLayout()
            Me.SuspendLayout()
            '
            'hdrPage
            '
            Me.hdrPage.BackColor = System.Drawing.Color.White
            Me.hdrPage.Dock = System.Windows.Forms.DockStyle.Top
            Me.hdrPage.Glyph = SdsManager.Controls.WizardGlyph.Migration
            Me.hdrPage.Location = New System.Drawing.Point(0, 0)
            Me.hdrPage.Name = "hdrPage"
            Me.hdrPage.Size = New System.Drawing.Size(760, 60)
            Me.hdrPage.TabIndex = 2
            '
            'sepHeader
            '
            Me.sepHeader.Dock = System.Windows.Forms.DockStyle.Top
            Me.sepHeader.Location = New System.Drawing.Point(0, 60)
            Me.sepHeader.Name = "sepHeader"
            Me.sepHeader.Size = New System.Drawing.Size(760, 1)
            Me.sepHeader.TabIndex = 3
            '
            'sepButtons
            '
            Me.sepButtons.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.sepButtons.Location = New System.Drawing.Point(0, 508)
            Me.sepButtons.Name = "sepButtons"
            Me.sepButtons.Size = New System.Drawing.Size(760, 1)
            Me.sepButtons.TabIndex = 5
            '
            'wmkSide
            '
            Me.wmkSide.Dock = System.Windows.Forms.DockStyle.Left
            Me.wmkSide.Glyph = SdsManager.Controls.WizardGlyph.Migration
            Me.wmkSide.Location = New System.Drawing.Point(0, 0)
            Me.wmkSide.Name = "wmkSide"
            Me.wmkSide.Size = New System.Drawing.Size(164, 508)
            Me.wmkSide.TabIndex = 4
            '
            'pnlButtons
            '
            Me.pnlButtons.AutoSize = True
            Me.pnlButtons.Controls.Add(Me.btnCancel)
            Me.pnlButtons.Controls.Add(Me.btnNext)
            Me.pnlButtons.Controls.Add(Me.btnBack)
            Me.pnlButtons.Controls.Add(Me.btnSaveLog)
            Me.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.pnlButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
            Me.pnlButtons.Location = New System.Drawing.Point(0, 489)
            Me.pnlButtons.Name = "pnlButtons"
            Me.pnlButtons.Padding = New System.Windows.Forms.Padding(12, 8, 12, 12)
            Me.pnlButtons.Size = New System.Drawing.Size(760, 51)
            Me.pnlButtons.TabIndex = 1
            '
            'btnCancel
            '
            Me.btnCancel.AutoSize = True
            Me.btnCancel.Margin = New System.Windows.Forms.Padding(8, 3, 3, 3)
            Me.btnCancel.Name = "btnCancel"
            Me.btnCancel.Size = New System.Drawing.Size(85, 25)
            Me.btnCancel.TabIndex = 0
            Me.btnCancel.Text = "Cancel"
            Me.btnCancel.UseVisualStyleBackColor = True
            '
            'btnNext
            '
            Me.btnNext.AutoSize = True
            Me.btnNext.Margin = New System.Windows.Forms.Padding(0, 3, 3, 3)
            Me.btnNext.Name = "btnNext"
            Me.btnNext.Size = New System.Drawing.Size(85, 25)
            Me.btnNext.TabIndex = 1
            Me.btnNext.Text = "Next >"
            Me.btnNext.UseVisualStyleBackColor = True
            '
            'btnBack
            '
            Me.btnBack.AutoSize = True
            Me.btnBack.Margin = New System.Windows.Forms.Padding(3, 3, 0, 3)
            Me.btnBack.Name = "btnBack"
            Me.btnBack.Size = New System.Drawing.Size(85, 25)
            Me.btnBack.TabIndex = 2
            Me.btnBack.Text = "< Back"
            Me.btnBack.UseVisualStyleBackColor = True
            '
            'btnSaveLog
            '
            Me.btnSaveLog.AutoSize = True
            Me.btnSaveLog.Name = "btnSaveLog"
            Me.btnSaveLog.Size = New System.Drawing.Size(85, 25)
            Me.btnSaveLog.TabIndex = 3
            Me.btnSaveLog.Text = "Save log..."
            Me.btnSaveLog.UseVisualStyleBackColor = True
            Me.btnSaveLog.Visible = False
            '
            'pnlPages
            '
            Me.pnlPages.Controls.Add(Me.pageDone)
            Me.pnlPages.Controls.Add(Me.pageRun)
            Me.pnlPages.Controls.Add(Me.pageConfirm)
            Me.pnlPages.Controls.Add(Me.pageOptions)
            Me.pnlPages.Controls.Add(Me.pageInventory)
            Me.pnlPages.Controls.Add(Me.pageWelcome)
            Me.pnlPages.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlPages.Location = New System.Drawing.Point(0, 60)
            Me.pnlPages.Name = "pnlPages"
            Me.pnlPages.Padding = New System.Windows.Forms.Padding(16, 8, 16, 8)
            Me.pnlPages.Size = New System.Drawing.Size(760, 429)
            Me.pnlPages.TabIndex = 0
            '
            'pageRun
            '
            Me.pageRun.Controls.Add(Me.txtLog)
            Me.pageRun.Controls.Add(Me.lblResult)
            Me.pageRun.Controls.Add(Me.barProgress)
            Me.pageRun.Controls.Add(Me.lblStage)
            Me.pageRun.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageRun.Location = New System.Drawing.Point(16, 8)
            Me.pageRun.Name = "pageRun"
            Me.pageRun.Size = New System.Drawing.Size(728, 413)
            Me.pageRun.TabIndex = 4
            Me.pageRun.Visible = False
            '
            'txtLog
            '
            Me.txtLog.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtLog.Font = New System.Drawing.Font("Consolas", 9.0!)
            Me.txtLog.Location = New System.Drawing.Point(0, 64)
            Me.txtLog.Multiline = True
            Me.txtLog.Name = "txtLog"
            Me.txtLog.ReadOnly = True
            Me.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Both
            Me.txtLog.Size = New System.Drawing.Size(728, 349)
            Me.txtLog.TabIndex = 3
            Me.txtLog.WordWrap = False
            '
            'lblResult
            '
            Me.lblResult.AutoSize = True
            Me.lblResult.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblResult.Location = New System.Drawing.Point(0, 41)
            Me.lblResult.MaximumSize = New System.Drawing.Size(728, 0)
            Me.lblResult.Name = "lblResult"
            Me.lblResult.Padding = New System.Windows.Forms.Padding(0, 0, 0, 8)
            Me.lblResult.Size = New System.Drawing.Size(0, 23)
            Me.lblResult.TabIndex = 2
            '
            'barProgress
            '
            Me.barProgress.Dock = System.Windows.Forms.DockStyle.Top
            Me.barProgress.Location = New System.Drawing.Point(0, 23)
            Me.barProgress.Name = "barProgress"
            Me.barProgress.Size = New System.Drawing.Size(728, 18)
            Me.barProgress.TabIndex = 1
            '
            'lblStage
            '
            Me.lblStage.AutoSize = True
            Me.lblStage.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblStage.Location = New System.Drawing.Point(0, 0)
            Me.lblStage.Name = "lblStage"
            Me.lblStage.Padding = New System.Windows.Forms.Padding(0, 0, 0, 8)
            Me.lblStage.Size = New System.Drawing.Size(0, 23)
            Me.lblStage.TabIndex = 0
            '
            'pageConfirm
            '
            Me.pageConfirm.Controls.Add(Me.txtSummary)
            Me.pageConfirm.Controls.Add(Me.lblConfirm)
            Me.pageConfirm.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageConfirm.Location = New System.Drawing.Point(16, 8)
            Me.pageConfirm.Name = "pageConfirm"
            Me.pageConfirm.Size = New System.Drawing.Size(728, 413)
            Me.pageConfirm.TabIndex = 3
            Me.pageConfirm.Visible = False
            '
            'txtSummary
            '
            Me.txtSummary.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtSummary.Location = New System.Drawing.Point(0, 38)
            Me.txtSummary.Multiline = True
            Me.txtSummary.Name = "txtSummary"
            Me.txtSummary.ReadOnly = True
            Me.txtSummary.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
            Me.txtSummary.Size = New System.Drawing.Size(728, 375)
            Me.txtSummary.TabIndex = 1
            '
            'lblConfirm
            '
            Me.lblConfirm.AutoSize = True
            Me.lblConfirm.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblConfirm.Location = New System.Drawing.Point(0, 0)
            Me.lblConfirm.MaximumSize = New System.Drawing.Size(728, 0)
            Me.lblConfirm.Name = "lblConfirm"
            Me.lblConfirm.Padding = New System.Windows.Forms.Padding(0, 0, 0, 8)
            Me.lblConfirm.Size = New System.Drawing.Size(720, 38)
            Me.lblConfirm.TabIndex = 0
            Me.lblConfirm.Text = "SDS Manager is about to make these changes in SDS. WDS is only read (unless you chose to stop it), so you can run the wizard again; whatever is already in SDS is skipped."
            '
            'pageOptions
            '
            Me.pageOptions.Controls.Add(Me.lblStopWdsNote)
            Me.pageOptions.Controls.Add(Me.chkStopWds)
            Me.pageOptions.Controls.Add(Me.lblBootNote)
            Me.pageOptions.Controls.Add(Me.cboBootImage)
            Me.pageOptions.Controls.Add(Me.lblBootImage)
            Me.pageOptions.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageOptions.Location = New System.Drawing.Point(16, 8)
            Me.pageOptions.Name = "pageOptions"
            Me.pageOptions.Size = New System.Drawing.Size(728, 413)
            Me.pageOptions.TabIndex = 2
            Me.pageOptions.Visible = False
            '
            'lblStopWdsNote
            '
            Me.lblStopWdsNote.AutoSize = True
            Me.lblStopWdsNote.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblStopWdsNote.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblStopWdsNote.Location = New System.Drawing.Point(0, 133)
            Me.lblStopWdsNote.MaximumSize = New System.Drawing.Size(728, 0)
            Me.lblStopWdsNote.Name = "lblStopWdsNote"
            Me.lblStopWdsNote.Padding = New System.Windows.Forms.Padding(20, 0, 0, 8)
            Me.lblStopWdsNote.Size = New System.Drawing.Size(724, 38)
            Me.lblStopWdsNote.TabIndex = 4
            Me.lblStopWdsNote.Text = "WDS and SDS both answer PXE requests, so clients may boot from either while both run. Leave WDS running if you want to check SDS first. WDS images, drivers and settings are never deleted."
            '
            'chkStopWds
            '
            Me.chkStopWds.AutoSize = True
            Me.chkStopWds.Dock = System.Windows.Forms.DockStyle.Top
            Me.chkStopWds.Location = New System.Drawing.Point(0, 108)
            Me.chkStopWds.Name = "chkStopWds"
            Me.chkStopWds.Padding = New System.Windows.Forms.Padding(0, 6, 0, 0)
            Me.chkStopWds.Size = New System.Drawing.Size(728, 25)
            Me.chkStopWds.TabIndex = 3
            Me.chkStopWds.Text = "Stop and disable the WDS service when the migration is done"
            Me.chkStopWds.UseVisualStyleBackColor = True
            '
            'lblBootNote
            '
            Me.lblBootNote.AutoSize = True
            Me.lblBootNote.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblBootNote.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblBootNote.Location = New System.Drawing.Point(0, 46)
            Me.lblBootNote.MaximumSize = New System.Drawing.Size(728, 0)
            Me.lblBootNote.Name = "lblBootNote"
            Me.lblBootNote.Padding = New System.Windows.Forms.Padding(0, 6, 0, 16)
            Me.lblBootNote.Size = New System.Drawing.Size(0, 37)
            Me.lblBootNote.TabIndex = 2
            '
            'cboBootImage
            '
            Me.cboBootImage.Dock = System.Windows.Forms.DockStyle.Top
            Me.cboBootImage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboBootImage.FormattingEnabled = True
            Me.cboBootImage.Location = New System.Drawing.Point(0, 23)
            Me.cboBootImage.Name = "cboBootImage"
            Me.cboBootImage.Size = New System.Drawing.Size(728, 23)
            Me.cboBootImage.TabIndex = 1
            '
            'lblBootImage
            '
            Me.lblBootImage.AutoSize = True
            Me.lblBootImage.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblBootImage.Location = New System.Drawing.Point(0, 0)
            Me.lblBootImage.Name = "lblBootImage"
            Me.lblBootImage.Padding = New System.Windows.Forms.Padding(0, 0, 0, 8)
            Me.lblBootImage.Size = New System.Drawing.Size(232, 23)
            Me.lblBootImage.TabIndex = 0
            Me.lblBootImage.Text = "Boot image that SDS serves to PXE clients:"
            '
            'pageInventory
            '
            Me.pageInventory.Controls.Add(Me.lvInventory)
            Me.pageInventory.Controls.Add(Me.lblInventoryNotes)
            Me.pageInventory.Controls.Add(Me.lblInventory)
            Me.pageInventory.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageInventory.Location = New System.Drawing.Point(16, 8)
            Me.pageInventory.Name = "pageInventory"
            Me.pageInventory.Size = New System.Drawing.Size(728, 413)
            Me.pageInventory.TabIndex = 1
            Me.pageInventory.Visible = False
            '
            'lvInventory
            '
            Me.lvInventory.CheckBoxes = True
            Me.lvInventory.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.colItem, Me.colDetails})
            Me.lvInventory.Dock = System.Windows.Forms.DockStyle.Fill
            Me.lvInventory.FullRowSelect = True
            Me.lvInventory.HideSelection = False
            Me.lvInventory.Location = New System.Drawing.Point(0, 23)
            Me.lvInventory.Name = "lvInventory"
            Me.lvInventory.SortOnColumnClick = False
            Me.lvInventory.Size = New System.Drawing.Size(728, 367)
            Me.lvInventory.TabIndex = 1
            Me.lvInventory.UseCompatibleStateImageBehavior = False
            Me.lvInventory.View = System.Windows.Forms.View.Details
            '
            'colItem
            '
            Me.colItem.Text = "Item"
            Me.colItem.Width = 320
            '
            'colDetails
            '
            Me.colDetails.Text = "Details"
            Me.colDetails.Width = 380
            '
            'lblInventoryNotes
            '
            Me.lblInventoryNotes.AutoSize = True
            Me.lblInventoryNotes.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.lblInventoryNotes.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
            Me.lblInventoryNotes.Location = New System.Drawing.Point(0, 390)
            Me.lblInventoryNotes.MaximumSize = New System.Drawing.Size(728, 0)
            Me.lblInventoryNotes.Name = "lblInventoryNotes"
            Me.lblInventoryNotes.Padding = New System.Windows.Forms.Padding(0, 8, 0, 0)
            Me.lblInventoryNotes.Size = New System.Drawing.Size(0, 23)
            Me.lblInventoryNotes.TabIndex = 2
            '
            'lblInventory
            '
            Me.lblInventory.AutoSize = True
            Me.lblInventory.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblInventory.Location = New System.Drawing.Point(0, 0)
            Me.lblInventory.MaximumSize = New System.Drawing.Size(728, 0)
            Me.lblInventory.Name = "lblInventory"
            Me.lblInventory.Padding = New System.Windows.Forms.Padding(0, 0, 0, 8)
            Me.lblInventory.Size = New System.Drawing.Size(434, 23)
            Me.lblInventory.TabIndex = 0
            Me.lblInventory.Text = "This is what the WDS server holds. Clear what you do not want to bring to SDS."
            '
            'pageWelcome
            '
            Me.pageWelcome.Controls.Add(Me.lblChecks)
            Me.pageWelcome.Controls.Add(Me.lblWelcome)
            Me.pageWelcome.Controls.Add(Me.lblWelcomeTitle)
            Me.pageWelcome.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageWelcome.Location = New System.Drawing.Point(16, 8)
            Me.pageWelcome.Name = "pageWelcome"
            Me.pageWelcome.Size = New System.Drawing.Size(728, 413)
            Me.pageWelcome.TabIndex = 0
            '
            'lblChecks
            '
            Me.lblChecks.AutoSize = True
            Me.lblChecks.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblChecks.Location = New System.Drawing.Point(0, 98)
            Me.lblChecks.MaximumSize = New System.Drawing.Size(564, 0)
            Me.lblChecks.Name = "lblChecks"
            Me.lblChecks.Size = New System.Drawing.Size(0, 15)
            Me.lblChecks.TabIndex = 2
            '
            'lblWelcome
            '
            Me.lblWelcome.AutoSize = True
            Me.lblWelcome.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblWelcome.Location = New System.Drawing.Point(0, 0)
            Me.lblWelcome.MaximumSize = New System.Drawing.Size(564, 0)
            Me.lblWelcome.Name = "lblWelcome"
            Me.lblWelcome.Padding = New System.Windows.Forms.Padding(0, 0, 0, 16)
            Me.lblWelcome.Size = New System.Drawing.Size(725, 98)
            Me.lblWelcome.TabIndex = 1
            Me.lblWelcome.Text = "This wizard brings the Windows Deployment Services server that runs next to the SDS server over to SDS: server settings, client unattend files, image groups with their install images, unattend files and permissions, a boot image, driver groups and driver packages, prestaged devices and multicast transmissions." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "WDS is only read. You choose what to migrate in the next steps; nothing changes until you confirm."
            '
            'lblWelcomeTitle
            '
            Me.lblWelcomeTitle.AutoSize = True
            Me.lblWelcomeTitle.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblWelcomeTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblWelcomeTitle.Location = New System.Drawing.Point(0, 0)
            Me.lblWelcomeTitle.MaximumSize = New System.Drawing.Size(564, 0)
            Me.lblWelcomeTitle.Name = "lblWelcomeTitle"
            Me.lblWelcomeTitle.Padding = New System.Windows.Forms.Padding(0, 4, 0, 14)
            Me.lblWelcomeTitle.Size = New System.Drawing.Size(564, 43)
            Me.lblWelcomeTitle.TabIndex = 0
            Me.lblWelcomeTitle.Text = "Welcome to the WDS Migration Wizard"
            '
            'pageDone
            '
            Me.pageDone.Controls.Add(Me.lblDoneNext)
            Me.pageDone.Controls.Add(Me.lblDone)
            Me.pageDone.Controls.Add(Me.lblDoneTitle)
            Me.pageDone.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pageDone.Name = "pageDone"
            Me.pageDone.Size = New System.Drawing.Size(728, 413)
            Me.pageDone.TabIndex = 5
            Me.pageDone.Visible = False
            '
            'lblDoneNext
            '
            Me.lblDoneNext.AutoSize = True
            Me.lblDoneNext.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblDoneNext.MaximumSize = New System.Drawing.Size(564, 0)
            Me.lblDoneNext.Name = "lblDoneNext"
            Me.lblDoneNext.Padding = New System.Windows.Forms.Padding(0, 0, 0, 0)
            Me.lblDoneNext.Size = New System.Drawing.Size(564, 15)
            Me.lblDoneNext.TabIndex = 2
            Me.lblDoneNext.Text = "To close the wizard, click Finish."
            '
            'lblDone
            '
            Me.lblDone.AutoSize = True
            Me.lblDone.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblDone.MaximumSize = New System.Drawing.Size(564, 0)
            Me.lblDone.Name = "lblDone"
            Me.lblDone.Padding = New System.Windows.Forms.Padding(0, 0, 0, 16)
            Me.lblDone.Size = New System.Drawing.Size(564, 31)
            Me.lblDone.TabIndex = 1
            '
            'lblDoneTitle
            '
            Me.lblDoneTitle.AutoSize = True
            Me.lblDoneTitle.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblDoneTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblDoneTitle.Location = New System.Drawing.Point(0, 0)
            Me.lblDoneTitle.MaximumSize = New System.Drawing.Size(564, 0)
            Me.lblDoneTitle.Name = "lblDoneTitle"
            Me.lblDoneTitle.Padding = New System.Windows.Forms.Padding(0, 4, 0, 14)
            Me.lblDoneTitle.Size = New System.Drawing.Size(564, 43)
            Me.lblDoneTitle.TabIndex = 0
            Me.lblDoneTitle.Text = "Completing the WDS Migration Wizard"
            '
            'WdsMigrationWizard
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.ClientSize = New System.Drawing.Size(760, 560)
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
            Me.Name = "WdsMigrationWizard"
            Me.ShowIcon = False
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
            Me.Text = "Migrate data from WDS server"
            Me.pnlButtons.ResumeLayout(False)
            Me.pnlButtons.PerformLayout()
            Me.pnlPages.ResumeLayout(False)
            Me.pageRun.ResumeLayout(False)
            Me.pageRun.PerformLayout()
            Me.pageConfirm.ResumeLayout(False)
            Me.pageConfirm.PerformLayout()
            Me.pageOptions.ResumeLayout(False)
            Me.pageOptions.PerformLayout()
            Me.pageInventory.ResumeLayout(False)
            Me.pageInventory.PerformLayout()
            Me.pageWelcome.ResumeLayout(False)
            Me.pageWelcome.PerformLayout()
            Me.pageDone.ResumeLayout(False)
            Me.pageDone.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents hdrPage As SdsManager.Controls.WizardHeader
        Friend WithEvents sepHeader As SdsManager.Controls.WizardSeparator
        Friend WithEvents sepButtons As SdsManager.Controls.WizardSeparator
        Friend WithEvents wmkSide As SdsManager.Controls.WizardWatermark
        Friend WithEvents pnlButtons As SdsManager.ThemedFlowLayoutPanel
        Friend WithEvents btnCancel As SdsManager.ThemedButton
        Friend WithEvents btnNext As SdsManager.ThemedButton
        Friend WithEvents btnBack As SdsManager.ThemedButton
        Friend WithEvents btnSaveLog As SdsManager.ThemedButton
        Friend WithEvents pnlPages As SdsManager.ThemedPanel
        Friend WithEvents pageWelcome As SdsManager.ThemedPanel
        Friend WithEvents lblWelcomeTitle As SdsManager.ThemedLabel
        Friend WithEvents lblWelcome As SdsManager.ThemedLabel
        Friend WithEvents pageDone As SdsManager.ThemedPanel
        Friend WithEvents lblDoneTitle As SdsManager.ThemedLabel
        Friend WithEvents lblDone As SdsManager.ThemedLabel
        Friend WithEvents lblDoneNext As SdsManager.ThemedLabel
        Friend WithEvents lblChecks As SdsManager.ThemedLabel
        Friend WithEvents pageInventory As SdsManager.ThemedPanel
        Friend WithEvents lblInventory As SdsManager.ThemedLabel
        Friend WithEvents lvInventory As SdsManager.ThemedListView
        Friend WithEvents colItem As System.Windows.Forms.ColumnHeader
        Friend WithEvents colDetails As System.Windows.Forms.ColumnHeader
        Friend WithEvents lblInventoryNotes As SdsManager.ThemedLabel
        Friend WithEvents pageOptions As SdsManager.ThemedPanel
        Friend WithEvents lblBootImage As SdsManager.ThemedLabel
        Friend WithEvents cboBootImage As SdsManager.ThemedComboBox
        Friend WithEvents lblBootNote As SdsManager.ThemedLabel
        Friend WithEvents chkStopWds As SdsManager.ThemedCheckBox
        Friend WithEvents lblStopWdsNote As SdsManager.ThemedLabel
        Friend WithEvents pageConfirm As SdsManager.ThemedPanel
        Friend WithEvents lblConfirm As SdsManager.ThemedLabel
        Friend WithEvents txtSummary As SdsManager.ThemedTextBox
        Friend WithEvents pageRun As SdsManager.ThemedPanel
        Friend WithEvents lblStage As SdsManager.ThemedLabel
        Friend WithEvents barProgress As SdsManager.ThemedProgressBar
        Friend WithEvents lblResult As SdsManager.ThemedLabel
        Friend WithEvents txtLog As SdsManager.ThemedTextBox

    End Class

End Namespace
