Namespace Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class ServerUpdateDialog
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
            Me.lblIntro = New SdsManager.ThemedLabel()
            Me.lvComponents = New SdsManager.ThemedListView()
            Me.colComponent = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
            Me.colInstalled = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
            Me.colNew = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
            Me.lblNote = New SdsManager.ThemedLabel()
            Me.barProgress = New SdsManager.ThemedProgressBar()
            Me.lblStatus = New SdsManager.ThemedLabel()
            Me.btnUpdate = New SdsManager.ThemedButton()
            Me.btnClose = New SdsManager.ThemedButton()
            Me.SuspendLayout()
            '
            'lblIntro
            '
            Me.lblIntro.Location = New System.Drawing.Point(13, 13)
            Me.lblIntro.Name = "lblIntro"
            Me.lblIntro.Size = New System.Drawing.Size(558, 36)
            Me.lblIntro.TabIndex = 0
            Me.lblIntro.Text = "This version of DISMTools comes with newer versions of these System Deployment Services components of this computer:"
            '
            'lvComponents
            '
            Me.lvComponents.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.colComponent, Me.colInstalled, Me.colNew})
            Me.lvComponents.FullRowSelect = True
            Me.lvComponents.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable
            Me.lvComponents.HideSelection = False
            Me.lvComponents.Location = New System.Drawing.Point(16, 54)
            Me.lvComponents.MultiSelect = False
            Me.lvComponents.Name = "lvComponents"
            Me.lvComponents.Size = New System.Drawing.Size(552, 124)
            Me.lvComponents.TabIndex = 1
            Me.lvComponents.UseCompatibleStateImageBehavior = False
            Me.lvComponents.View = System.Windows.Forms.View.Details
            '
            'colComponent
            '
            Me.colComponent.Text = "Component"
            Me.colComponent.Width = 240
            '
            'colInstalled
            '
            Me.colInstalled.Text = "Installed"
            Me.colInstalled.Width = 150
            '
            'colNew
            '
            Me.colNew.Text = "New"
            Me.colNew.Width = 150
            '
            'lblNote
            '
            Me.lblNote.Location = New System.Drawing.Point(13, 188)
            Me.lblNote.Name = "lblNote"
            Me.lblNote.Size = New System.Drawing.Size(558, 68)
            Me.lblNote.TabIndex = 2
            Me.lblNote.Text = "Your settings, images, drivers and computers are kept. The server stops for a short time, so wait until no computer is being deployed. If the update fails, the previous version is put back."
            '
            'barProgress
            '
            Me.barProgress.Location = New System.Drawing.Point(16, 262)
            Me.barProgress.Name = "barProgress"
            Me.barProgress.Size = New System.Drawing.Size(552, 20)
            Me.barProgress.TabIndex = 3
            Me.barProgress.Visible = False
            '
            'lblStatus
            '
            Me.lblStatus.AutoEllipsis = True
            Me.lblStatus.Location = New System.Drawing.Point(13, 288)
            Me.lblStatus.Name = "lblStatus"
            Me.lblStatus.Size = New System.Drawing.Size(558, 18)
            Me.lblStatus.TabIndex = 4
            '
            'btnUpdate
            '
            Me.btnUpdate.Location = New System.Drawing.Point(342, 316)
            Me.btnUpdate.Name = "btnUpdate"
            Me.btnUpdate.Size = New System.Drawing.Size(110, 25)
            Me.btnUpdate.TabIndex = 5
            Me.btnUpdate.Text = "Update"
            Me.btnUpdate.UseVisualStyleBackColor = True
            '
            'btnClose
            '
            Me.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel
            Me.btnClose.Location = New System.Drawing.Point(458, 316)
            Me.btnClose.Name = "btnClose"
            Me.btnClose.Size = New System.Drawing.Size(110, 25)
            Me.btnClose.TabIndex = 6
            Me.btnClose.Text = "Not now"
            Me.btnClose.UseVisualStyleBackColor = True
            '
            'ServerUpdateDialog
            '
            Me.AcceptButton = Me.btnUpdate
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.CancelButton = Me.btnClose
            Me.ClientSize = New System.Drawing.Size(584, 353)
            Me.Controls.Add(Me.btnClose)
            Me.Controls.Add(Me.btnUpdate)
            Me.Controls.Add(Me.lblStatus)
            Me.Controls.Add(Me.barProgress)
            Me.Controls.Add(Me.lblNote)
            Me.Controls.Add(Me.lvComponents)
            Me.Controls.Add(Me.lblIntro)
            Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "ServerUpdateDialog"
            Me.ShowIcon = False
            Me.ShowInTaskbar = True
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Update the System Deployment Services"
            Me.ResumeLayout(False)

        End Sub

        Friend WithEvents lblIntro As SdsManager.ThemedLabel
        Friend WithEvents lvComponents As SdsManager.ThemedListView
        Friend WithEvents colComponent As System.Windows.Forms.ColumnHeader
        Friend WithEvents colInstalled As System.Windows.Forms.ColumnHeader
        Friend WithEvents colNew As System.Windows.Forms.ColumnHeader
        Friend WithEvents lblNote As SdsManager.ThemedLabel
        Friend WithEvents barProgress As SdsManager.ThemedProgressBar
        Friend WithEvents lblStatus As SdsManager.ThemedLabel
        Friend WithEvents btnUpdate As SdsManager.ThemedButton
        Friend WithEvents btnClose As SdsManager.ThemedButton

    End Class

End Namespace
