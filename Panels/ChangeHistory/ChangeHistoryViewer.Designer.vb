<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ChangeHistoryViewer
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ChangeHistoryViewer))
        Me.sfdHtmlReport = New System.Windows.Forms.SaveFileDialog()
        Me.sfdExcelReport = New System.Windows.Forms.SaveFileDialog()
        Me.ThemedSplitContainer1 = New DISMTools.ThemedSplitContainer()
        Me.lvChanges = New DISMTools.ThemedListView()
        Me.chOperationName = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.chOperationTime = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.wbChangeReport = New System.Windows.Forms.WebBrowser()
        Me.ThemedPanel3 = New DISMTools.ThemedPanel()
        Me.ThemedTableLayoutPanel1 = New DISMTools.ThemedTableLayoutPanel()
        Me.btnExportChangesToPreset = New DISMTools.ThemedButton()
        Me.btnRevertOperation = New DISMTools.ThemedButton()
        Me.btnGenerateChangeReport = New DISMTools.ThemedButton()
        Me.ThemedPanel2 = New DISMTools.ThemedPanel()
        Me.btnRefreshImageFileList = New DISMTools.ThemedButton()
        Me.btnUseCurrentImage = New DISMTools.ThemedButton()
        Me.cbImageFileList = New DISMTools.ThemedComboBox()
        Me.ThemedLabel2 = New DISMTools.ThemedLabel()
        Me.ThemedPanel1 = New DISMTools.ThemedPanel()
        Me.ThemedLabel1 = New DISMTools.ThemedLabel()
        Me.sfdDtPreset = New System.Windows.Forms.SaveFileDialog()
        Me.sfdNTLitePreset = New System.Windows.Forms.SaveFileDialog()
        Me.HtmlReportTSMI = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExcelReportTSMI = New System.Windows.Forms.ToolStripMenuItem()
        Me.cmsReportTargets = New System.Windows.Forms.ContextMenuStrip(Me.components)
        CType(Me.ThemedSplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ThemedSplitContainer1.Panel1.SuspendLayout()
        Me.ThemedSplitContainer1.Panel2.SuspendLayout()
        Me.ThemedSplitContainer1.SuspendLayout()
        Me.ThemedPanel3.SuspendLayout()
        Me.ThemedTableLayoutPanel1.SuspendLayout()
        Me.ThemedPanel2.SuspendLayout()
        Me.ThemedPanel1.SuspendLayout()
        Me.cmsReportTargets.SuspendLayout()
        Me.SuspendLayout()
        '
        'sfdHtmlReport
        '
        Me.sfdHtmlReport.DefaultExt = "html"
        Me.sfdHtmlReport.Filter = "HTML Reports|*.html"
        '
        'sfdExcelReport
        '
        Me.sfdExcelReport.DefaultExt = "xlsx"
        Me.sfdExcelReport.Filter = "Excel Spreadsheets|*.xlsx|Open Document Spreadsheets|*.ods"
        '
        'ThemedSplitContainer1
        '
        Me.ThemedSplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ThemedSplitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1
        Me.ThemedSplitContainer1.Location = New System.Drawing.Point(0, 92)
        Me.ThemedSplitContainer1.Name = "ThemedSplitContainer1"
        '
        'ThemedSplitContainer1.Panel1
        '
        Me.ThemedSplitContainer1.Panel1.Controls.Add(Me.lvChanges)
        Me.ThemedSplitContainer1.Panel1MinSize = 440
        '
        'ThemedSplitContainer1.Panel2
        '
        Me.ThemedSplitContainer1.Panel2.Controls.Add(Me.wbChangeReport)
        Me.ThemedSplitContainer1.Size = New System.Drawing.Size(1264, 541)
        Me.ThemedSplitContainer1.SplitterDistance = 440
        Me.ThemedSplitContainer1.TabIndex = 4
        '
        'lvChanges
        '
        Me.lvChanges.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.chOperationName, Me.chOperationTime})
        Me.lvChanges.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lvChanges.FullRowSelect = True
        Me.lvChanges.HideSelection = False
        Me.lvChanges.Location = New System.Drawing.Point(0, 0)
        Me.lvChanges.Name = "lvChanges"
        Me.lvChanges.Size = New System.Drawing.Size(440, 541)
        Me.lvChanges.TabIndex = 0
        Me.lvChanges.UseCompatibleStateImageBehavior = False
        Me.lvChanges.View = System.Windows.Forms.View.Details
        '
        'chOperationName
        '
        Me.chOperationName.Text = "Operation Performed"
        Me.chOperationName.Width = 256
        '
        'chOperationTime
        '
        Me.chOperationTime.Text = "Time"
        Me.chOperationTime.Width = 144
        '
        'wbChangeReport
        '
        Me.wbChangeReport.Dock = System.Windows.Forms.DockStyle.Fill
        Me.wbChangeReport.IsWebBrowserContextMenuEnabled = False
        Me.wbChangeReport.Location = New System.Drawing.Point(0, 0)
        Me.wbChangeReport.MinimumSize = New System.Drawing.Size(20, 20)
        Me.wbChangeReport.Name = "wbChangeReport"
        Me.wbChangeReport.ScriptErrorsSuppressed = True
        Me.wbChangeReport.Size = New System.Drawing.Size(820, 541)
        Me.wbChangeReport.TabIndex = 1
        Me.wbChangeReport.WebBrowserShortcutsEnabled = False
        '
        'ThemedPanel3
        '
        Me.ThemedPanel3.Controls.Add(Me.ThemedTableLayoutPanel1)
        Me.ThemedPanel3.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.ThemedPanel3.Location = New System.Drawing.Point(0, 633)
        Me.ThemedPanel3.Name = "ThemedPanel3"
        Me.ThemedPanel3.Size = New System.Drawing.Size(1264, 48)
        Me.ThemedPanel3.TabIndex = 3
        '
        'ThemedTableLayoutPanel1
        '
        Me.ThemedTableLayoutPanel1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ThemedTableLayoutPanel1.ColumnCount = 3
        Me.ThemedTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.3333282!))
        Me.ThemedTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.3333282!))
        Me.ThemedTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.3333282!))
        Me.ThemedTableLayoutPanel1.Controls.Add(Me.btnExportChangesToPreset, 0, 0)
        Me.ThemedTableLayoutPanel1.Controls.Add(Me.btnRevertOperation, 0, 0)
        Me.ThemedTableLayoutPanel1.Controls.Add(Me.btnGenerateChangeReport, 0, 0)
        Me.ThemedTableLayoutPanel1.Location = New System.Drawing.Point(838, 8)
        Me.ThemedTableLayoutPanel1.Name = "ThemedTableLayoutPanel1"
        Me.ThemedTableLayoutPanel1.RowCount = 1
        Me.ThemedTableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.ThemedTableLayoutPanel1.Size = New System.Drawing.Size(414, 29)
        Me.ThemedTableLayoutPanel1.TabIndex = 0
        '
        'btnExportChangesToPreset
        '
        Me.btnExportChangesToPreset.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnExportChangesToPreset.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.btnExportChangesToPreset.Location = New System.Drawing.Point(279, 3)
        Me.btnExportChangesToPreset.Name = "btnExportChangesToPreset"
        Me.btnExportChangesToPreset.Size = New System.Drawing.Size(132, 23)
        Me.btnExportChangesToPreset.TabIndex = 4
        Me.btnExportChangesToPreset.Text = "Export to preset..."
        Me.btnExportChangesToPreset.UseVisualStyleBackColor = True
        '
        'btnRevertOperation
        '
        Me.btnRevertOperation.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnRevertOperation.Enabled = False
        Me.btnRevertOperation.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.btnRevertOperation.Location = New System.Drawing.Point(141, 3)
        Me.btnRevertOperation.Name = "btnRevertOperation"
        Me.btnRevertOperation.Size = New System.Drawing.Size(132, 23)
        Me.btnRevertOperation.TabIndex = 3
        Me.btnRevertOperation.Text = "Revert operation..."
        Me.btnRevertOperation.UseVisualStyleBackColor = True
        '
        'btnGenerateChangeReport
        '
        Me.btnGenerateChangeReport.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnGenerateChangeReport.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.btnGenerateChangeReport.Location = New System.Drawing.Point(3, 3)
        Me.btnGenerateChangeReport.Name = "btnGenerateChangeReport"
        Me.btnGenerateChangeReport.Size = New System.Drawing.Size(132, 23)
        Me.btnGenerateChangeReport.TabIndex = 2
        Me.btnGenerateChangeReport.Text = "Generate Report..."
        Me.btnGenerateChangeReport.UseVisualStyleBackColor = True
        '
        'ThemedPanel2
        '
        Me.ThemedPanel2.Controls.Add(Me.btnRefreshImageFileList)
        Me.ThemedPanel2.Controls.Add(Me.btnUseCurrentImage)
        Me.ThemedPanel2.Controls.Add(Me.cbImageFileList)
        Me.ThemedPanel2.Controls.Add(Me.ThemedLabel2)
        Me.ThemedPanel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.ThemedPanel2.Location = New System.Drawing.Point(0, 56)
        Me.ThemedPanel2.Name = "ThemedPanel2"
        Me.ThemedPanel2.Size = New System.Drawing.Size(1264, 36)
        Me.ThemedPanel2.TabIndex = 2
        '
        'btnRefreshImageFileList
        '
        Me.btnRefreshImageFileList.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnRefreshImageFileList.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.btnRefreshImageFileList.Location = New System.Drawing.Point(1124, 6)
        Me.btnRefreshImageFileList.Name = "btnRefreshImageFileList"
        Me.btnRefreshImageFileList.Size = New System.Drawing.Size(128, 23)
        Me.btnRefreshImageFileList.TabIndex = 2
        Me.btnRefreshImageFileList.Text = "Refresh Image List"
        Me.btnRefreshImageFileList.UseVisualStyleBackColor = True
        '
        'btnUseCurrentImage
        '
        Me.btnUseCurrentImage.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnUseCurrentImage.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.btnUseCurrentImage.Location = New System.Drawing.Point(990, 6)
        Me.btnUseCurrentImage.Name = "btnUseCurrentImage"
        Me.btnUseCurrentImage.Size = New System.Drawing.Size(128, 23)
        Me.btnUseCurrentImage.TabIndex = 2
        Me.btnUseCurrentImage.Text = "Use Current Image"
        Me.btnUseCurrentImage.UseVisualStyleBackColor = True
        '
        'cbImageFileList
        '
        Me.cbImageFileList.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cbImageFileList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbImageFileList.FormattingEnabled = True
        Me.cbImageFileList.Location = New System.Drawing.Point(78, 7)
        Me.cbImageFileList.Name = "cbImageFileList"
        Me.cbImageFileList.Size = New System.Drawing.Size(906, 21)
        Me.cbImageFileList.TabIndex = 1
        '
        'ThemedLabel2
        '
        Me.ThemedLabel2.AutoSize = True
        Me.ThemedLabel2.Location = New System.Drawing.Point(12, 10)
        Me.ThemedLabel2.Name = "ThemedLabel2"
        Me.ThemedLabel2.Size = New System.Drawing.Size(60, 13)
        Me.ThemedLabel2.TabIndex = 0
        Me.ThemedLabel2.Text = "Image File:"
        '
        'ThemedPanel1
        '
        Me.ThemedPanel1.Controls.Add(Me.ThemedLabel1)
        Me.ThemedPanel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.ThemedPanel1.Location = New System.Drawing.Point(0, 0)
        Me.ThemedPanel1.Name = "ThemedPanel1"
        Me.ThemedPanel1.Size = New System.Drawing.Size(1264, 56)
        Me.ThemedPanel1.TabIndex = 1
        '
        'ThemedLabel1
        '
        Me.ThemedLabel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ThemedLabel1.Location = New System.Drawing.Point(12, 12)
        Me.ThemedLabel1.Name = "ThemedLabel1"
        Me.ThemedLabel1.Size = New System.Drawing.Size(1240, 32)
        Me.ThemedLabel1.TabIndex = 0
        Me.ThemedLabel1.Text = resources.GetString("ThemedLabel1.Text")
        '
        'sfdDtPreset
        '
        Me.sfdDtPreset.DefaultExt = "dtpreset"
        Me.sfdDtPreset.Filter = "DISMTools Presets|*.dtpreset"
        '
        'sfdNTLitePreset
        '
        Me.sfdNTLitePreset.DefaultExt = "xml"
        Me.sfdNTLitePreset.Filter = "NTLite Presets|*.xml"
        '
        'HtmlReportTSMI
        '
        Me.HtmlReportTSMI.Name = "HtmlReportTSMI"
        Me.HtmlReportTSMI.Size = New System.Drawing.Size(167, 22)
        Me.HtmlReportTSMI.Text = "HTML File"
        '
        'ExcelReportTSMI
        '
        Me.ExcelReportTSMI.Name = "ExcelReportTSMI"
        Me.ExcelReportTSMI.Size = New System.Drawing.Size(167, 22)
        Me.ExcelReportTSMI.Text = "Excel Spreadsheet"
        '
        'cmsReportTargets
        '
        Me.cmsReportTargets.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.HtmlReportTSMI, Me.ExcelReportTSMI})
        Me.cmsReportTargets.Name = "cmsReportTargets"
        Me.cmsReportTargets.Size = New System.Drawing.Size(168, 48)
        '
        'ChangeHistoryViewer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.ClientSize = New System.Drawing.Size(1264, 681)
        Me.Controls.Add(Me.ThemedSplitContainer1)
        Me.Controls.Add(Me.ThemedPanel3)
        Me.Controls.Add(Me.ThemedPanel2)
        Me.Controls.Add(Me.ThemedPanel1)
        Me.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MinimumSize = New System.Drawing.Size(1024, 600)
        Me.Name = "ChangeHistoryViewer"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Image Change History"
        Me.ThemedSplitContainer1.Panel1.ResumeLayout(False)
        Me.ThemedSplitContainer1.Panel2.ResumeLayout(False)
        CType(Me.ThemedSplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ThemedSplitContainer1.ResumeLayout(False)
        Me.ThemedPanel3.ResumeLayout(False)
        Me.ThemedTableLayoutPanel1.ResumeLayout(False)
        Me.ThemedPanel2.ResumeLayout(False)
        Me.ThemedPanel2.PerformLayout()
        Me.ThemedPanel1.ResumeLayout(False)
        Me.cmsReportTargets.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ThemedLabel1 As DISMTools.ThemedLabel
    Friend WithEvents ThemedPanel1 As DISMTools.ThemedPanel
    Friend WithEvents ThemedPanel2 As DISMTools.ThemedPanel
    Friend WithEvents btnRefreshImageFileList As DISMTools.ThemedButton
    Friend WithEvents btnUseCurrentImage As DISMTools.ThemedButton
    Friend WithEvents cbImageFileList As DISMTools.ThemedComboBox
    Friend WithEvents ThemedLabel2 As DISMTools.ThemedLabel
    Friend WithEvents ThemedPanel3 As DISMTools.ThemedPanel
    Friend WithEvents ThemedTableLayoutPanel1 As DISMTools.ThemedTableLayoutPanel
    Friend WithEvents btnGenerateChangeReport As DISMTools.ThemedButton
    Friend WithEvents ThemedSplitContainer1 As DISMTools.ThemedSplitContainer
    Friend WithEvents lvChanges As DISMTools.ThemedListView
    Friend WithEvents wbChangeReport As System.Windows.Forms.WebBrowser
    Friend WithEvents chOperationName As System.Windows.Forms.ColumnHeader
    Friend WithEvents chOperationTime As System.Windows.Forms.ColumnHeader
    Friend WithEvents btnExportChangesToPreset As DISMTools.ThemedButton
    Friend WithEvents btnRevertOperation As DISMTools.ThemedButton
    Friend WithEvents sfdHtmlReport As System.Windows.Forms.SaveFileDialog
    Friend WithEvents sfdExcelReport As System.Windows.Forms.SaveFileDialog
    Friend WithEvents sfdDtPreset As System.Windows.Forms.SaveFileDialog
    Friend WithEvents sfdNTLitePreset As System.Windows.Forms.SaveFileDialog
    Friend WithEvents HtmlReportTSMI As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ExcelReportTSMI As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents cmsReportTargets As System.Windows.Forms.ContextMenuStrip
End Class
