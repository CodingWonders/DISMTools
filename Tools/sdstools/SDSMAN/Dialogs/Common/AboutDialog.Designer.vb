Namespace Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class AboutDialog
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
            Me.components = New System.ComponentModel.Container()
            Me.picDismTools = New System.Windows.Forms.PictureBox()
            Me.picLogo = New System.Windows.Forms.PictureBox()
            Me.lblName = New System.Windows.Forms.Label()
            Me.lblNameEnd = New System.Windows.Forms.Label()
            Me.lblVersion = New System.Windows.Forms.Label()
            Me.lblCopyright = New System.Windows.Forms.Label()
            Me.lblBuildDate = New System.Windows.Forms.Label()
            Me.btnGitHub = New System.Windows.Forms.Button()
            Me.btnWebsite = New System.Windows.Forms.Button()
            Me.btnForum = New System.Windows.Forms.Button()
            Me.btnDiscord = New System.Windows.Forms.Button()
            Me.lnkCredits = New System.Windows.Forms.LinkLabel()
            Me.lnkLicenses = New System.Windows.Forms.LinkLabel()
            Me.lblIntro = New System.Windows.Forms.Label()
            Me.lblResources = New System.Windows.Forms.Label()
            Me.lblIcons = New System.Windows.Forms.Label()
            Me.lnkIcons8 = New System.Windows.Forms.LinkLabel()
            Me.lblComponents = New System.Windows.Forms.Label()
            Me.lblManagedDism = New System.Windows.Forms.Label()
            Me.lnkManagedDism = New System.Windows.Forms.LinkLabel()
            Me.lblJson = New System.Windows.Forms.Label()
            Me.lnkJson = New System.Windows.Forms.LinkLabel()
            Me.tlpCredits = New System.Windows.Forms.TableLayoutPanel()
            Me.txtLicenses = New System.Windows.Forms.RichTextBox()
            Me.btnOK = New System.Windows.Forms.Button()
            Me.tipLinks = New System.Windows.Forms.ToolTip(Me.components)
            CType(Me.picDismTools, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.picLogo, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tlpCredits.SuspendLayout()
            Me.SuspendLayout()
            '
            'picDismTools
            '
            Me.picDismTools.BackColor = System.Drawing.Color.Transparent
            Me.picDismTools.Image = Global.SdsManager.My.Resources.Resources.logo_aboutdlg_dark
            Me.picDismTools.Location = New System.Drawing.Point(14, 14)
            Me.picDismTools.Name = "picDismTools"
            Me.picDismTools.Size = New System.Drawing.Size(120, 24)
            Me.picDismTools.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
            Me.picDismTools.TabIndex = 14
            Me.picDismTools.TabStop = False
            '
            'picLogo
            '
            Me.picLogo.BackColor = System.Drawing.Color.Transparent
            Me.picLogo.Image = Global.SdsManager.My.Resources.Resources.startup_logo
            Me.picLogo.Location = New System.Drawing.Point(26, 54)
            Me.picLogo.Name = "picLogo"
            Me.picLogo.Size = New System.Drawing.Size(56, 56)
            Me.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
            Me.picLogo.TabIndex = 13
            Me.picLogo.TabStop = False
            '
            'lblName
            '
            Me.lblName.AutoSize = True
            Me.lblName.BackColor = System.Drawing.Color.Transparent
            Me.lblName.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblName.Location = New System.Drawing.Point(88, 50)
            Me.lblName.Margin = New System.Windows.Forms.Padding(0)
            Me.lblName.Name = "lblName"
            Me.lblName.Size = New System.Drawing.Size(292, 30)
            Me.lblName.TabIndex = 12
            Me.lblName.Text = "System Deployment Services"
            Me.lblName.UseMnemonic = False
            '
            'lblNameEnd
            '
            Me.lblNameEnd.AutoSize = True
            Me.lblNameEnd.BackColor = System.Drawing.Color.Transparent
            Me.lblNameEnd.Font = New System.Drawing.Font("Segoe UI Light", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblNameEnd.Location = New System.Drawing.Point(88, 78)
            Me.lblNameEnd.Margin = New System.Windows.Forms.Padding(0)
            Me.lblNameEnd.Name = "lblNameEnd"
            Me.lblNameEnd.Size = New System.Drawing.Size(95, 30)
            Me.lblNameEnd.TabIndex = 11
            Me.lblNameEnd.Text = "Manager"
            Me.lblNameEnd.UseMnemonic = False
            '
            'lblVersion
            '
            Me.lblVersion.AutoSize = True
            Me.lblVersion.BackColor = System.Drawing.Color.Transparent
            Me.lblVersion.Location = New System.Drawing.Point(26, 122)
            Me.lblVersion.Name = "lblVersion"
            Me.lblVersion.Size = New System.Drawing.Size(45, 15)
            Me.lblVersion.TabIndex = 10
            Me.lblVersion.Text = "Version"
            Me.lblVersion.UseMnemonic = False
            '
            'lblCopyright
            '
            Me.lblCopyright.AutoSize = True
            Me.lblCopyright.BackColor = System.Drawing.Color.Transparent
            Me.lblCopyright.Location = New System.Drawing.Point(26, 140)
            Me.lblCopyright.Name = "lblCopyright"
            Me.lblCopyright.Size = New System.Drawing.Size(60, 15)
            Me.lblCopyright.TabIndex = 9
            Me.lblCopyright.Text = "Copyright"
            Me.lblCopyright.UseMnemonic = False
            '
            'lblBuildDate
            '
            Me.lblBuildDate.AutoSize = True
            Me.lblBuildDate.BackColor = System.Drawing.Color.Transparent
            Me.lblBuildDate.Location = New System.Drawing.Point(26, 408)
            Me.lblBuildDate.Name = "lblBuildDate"
            Me.lblBuildDate.Size = New System.Drawing.Size(116, 15)
            Me.lblBuildDate.TabIndex = 10
            Me.lblBuildDate.Text = "Build date goes here"
            Me.lblBuildDate.UseMnemonic = False
            '
            'btnGitHub
            '
            Me.btnGitHub.AccessibleName = "Source code on GitHub"
            Me.btnGitHub.BackColor = System.Drawing.Color.Transparent
            Me.btnGitHub.BackgroundImage = Global.SdsManager.My.Resources.Resources.gh_repo
            Me.btnGitHub.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
            Me.btnGitHub.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnGitHub.FlatAppearance.BorderSize = 0
            Me.btnGitHub.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(70, Byte), Integer))
            Me.btnGitHub.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer))
            Me.btnGitHub.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnGitHub.Location = New System.Drawing.Point(26, 370)
            Me.btnGitHub.Name = "btnGitHub"
            Me.btnGitHub.Size = New System.Drawing.Size(24, 24)
            Me.btnGitHub.TabIndex = 4
            Me.tipLinks.SetToolTip(Me.btnGitHub, "Source code on GitHub")
            Me.btnGitHub.UseVisualStyleBackColor = False
            '
            'btnWebsite
            '
            Me.btnWebsite.AccessibleName = "CodingWonders website"
            Me.btnWebsite.BackColor = System.Drawing.Color.Transparent
            Me.btnWebsite.BackgroundImage = Global.SdsManager.My.Resources.Resources.website
            Me.btnWebsite.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
            Me.btnWebsite.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnWebsite.FlatAppearance.BorderSize = 0
            Me.btnWebsite.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(70, Byte), Integer))
            Me.btnWebsite.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer))
            Me.btnWebsite.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnWebsite.Location = New System.Drawing.Point(56, 370)
            Me.btnWebsite.Name = "btnWebsite"
            Me.btnWebsite.Size = New System.Drawing.Size(24, 24)
            Me.btnWebsite.TabIndex = 5
            Me.tipLinks.SetToolTip(Me.btnWebsite, "CodingWonders website")
            Me.btnWebsite.UseVisualStyleBackColor = False
            '
            'btnForum
            '
            Me.btnForum.AccessibleName = "DISMTools discussion on My Digital Life"
            Me.btnForum.BackColor = System.Drawing.Color.Transparent
            Me.btnForum.BackgroundImage = Global.SdsManager.My.Resources.Resources.mdl_discussion
            Me.btnForum.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
            Me.btnForum.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnForum.FlatAppearance.BorderSize = 0
            Me.btnForum.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(70, Byte), Integer))
            Me.btnForum.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer))
            Me.btnForum.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnForum.Location = New System.Drawing.Point(86, 370)
            Me.btnForum.Name = "btnForum"
            Me.btnForum.Size = New System.Drawing.Size(24, 24)
            Me.btnForum.TabIndex = 6
            Me.tipLinks.SetToolTip(Me.btnForum, "DISMTools discussion on My Digital Life")
            Me.btnForum.UseVisualStyleBackColor = False
            '
            'btnDiscord
            '
            Me.btnDiscord.AccessibleName = "CodingWonders on Discord"
            Me.btnDiscord.BackColor = System.Drawing.Color.Transparent
            Me.btnDiscord.BackgroundImage = Global.SdsManager.My.Resources.Resources.cws_discord
            Me.btnDiscord.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
            Me.btnDiscord.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnDiscord.FlatAppearance.BorderSize = 0
            Me.btnDiscord.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(70, Byte), Integer))
            Me.btnDiscord.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer))
            Me.btnDiscord.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnDiscord.Location = New System.Drawing.Point(116, 370)
            Me.btnDiscord.Name = "btnDiscord"
            Me.btnDiscord.Size = New System.Drawing.Size(24, 24)
            Me.btnDiscord.TabIndex = 7
            Me.tipLinks.SetToolTip(Me.btnDiscord, "CodingWonders on Discord")
            Me.btnDiscord.UseVisualStyleBackColor = False
            '
            'lnkCredits
            '
            Me.lnkCredits.ActiveLinkColor = System.Drawing.Color.White
            Me.lnkCredits.BackColor = System.Drawing.Color.FromArgb(CType(CType(8, Byte), Integer), CType(CType(8, Byte), Integer), CType(CType(8, Byte), Integer))
            Me.lnkCredits.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lnkCredits.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline
            Me.lnkCredits.LinkColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
            Me.lnkCredits.Location = New System.Drawing.Point(412, 12)
            Me.lnkCredits.Name = "lnkCredits"
            Me.lnkCredits.Size = New System.Drawing.Size(210, 28)
            Me.lnkCredits.TabIndex = 0
            Me.lnkCredits.TabStop = True
            Me.lnkCredits.Text = "CREDITS"
            Me.lnkCredits.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            '
            'lnkLicenses
            '
            Me.lnkLicenses.ActiveLinkColor = System.Drawing.Color.White
            Me.lnkLicenses.BackColor = System.Drawing.Color.FromArgb(CType(CType(8, Byte), Integer), CType(CType(8, Byte), Integer), CType(CType(8, Byte), Integer))
            Me.lnkLicenses.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lnkLicenses.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline
            Me.lnkLicenses.LinkColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(153, Byte), Integer))
            Me.lnkLicenses.Location = New System.Drawing.Point(622, 12)
            Me.lnkLicenses.Name = "lnkLicenses"
            Me.lnkLicenses.Size = New System.Drawing.Size(210, 28)
            Me.lnkLicenses.TabIndex = 1
            Me.lnkLicenses.TabStop = True
            Me.lnkLicenses.Text = "LICENSES"
            Me.lnkLicenses.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            '
            'lblIntro
            '
            Me.lblIntro.AutoSize = True
            Me.tlpCredits.SetColumnSpan(Me.lblIntro, 2)
            Me.lblIntro.Location = New System.Drawing.Point(3, 0)
            Me.lblIntro.Name = "lblIntro"
            Me.lblIntro.Size = New System.Drawing.Size(407, 15)
            Me.lblIntro.TabIndex = 0
            Me.lblIntro.Text = "These resources and components were used in the creation of this program:"
            '
            'lblResources
            '
            Me.lblResources.AutoSize = True
            Me.tlpCredits.SetColumnSpan(Me.lblResources, 2)
            Me.lblResources.Font = New System.Drawing.Font("Segoe UI Semibold", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblResources.Location = New System.Drawing.Point(3, 29)
            Me.lblResources.Margin = New System.Windows.Forms.Padding(3, 14, 3, 4)
            Me.lblResources.Name = "lblResources"
            Me.lblResources.Size = New System.Drawing.Size(77, 20)
            Me.lblResources.TabIndex = 1
            Me.lblResources.Text = "Resources"
            '
            'lblIcons
            '
            Me.lblIcons.AutoSize = True
            Me.lblIcons.Location = New System.Drawing.Point(3, 56)
            Me.lblIcons.Margin = New System.Windows.Forms.Padding(3)
            Me.lblIcons.Name = "lblIcons"
            Me.lblIcons.Size = New System.Drawing.Size(35, 15)
            Me.lblIcons.TabIndex = 2
            Me.lblIcons.Text = "Icons"
            '
            'lnkIcons8
            '
            Me.lnkIcons8.ActiveLinkColor = System.Drawing.Color.White
            Me.lnkIcons8.Anchor = System.Windows.Forms.AnchorStyles.Right
            Me.lnkIcons8.AutoSize = True
            Me.lnkIcons8.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline
            Me.lnkIcons8.LinkColor = System.Drawing.Color.FromArgb(CType(CType(77, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(255, Byte), Integer))
            Me.lnkIcons8.Location = New System.Drawing.Point(376, 56)
            Me.lnkIcons8.Margin = New System.Windows.Forms.Padding(3)
            Me.lnkIcons8.Name = "lnkIcons8"
            Me.lnkIcons8.Size = New System.Drawing.Size(41, 15)
            Me.lnkIcons8.TabIndex = 2
            Me.lnkIcons8.TabStop = True
            Me.lnkIcons8.Text = "Icons8"
            '
            'lblComponents
            '
            Me.lblComponents.AutoSize = True
            Me.tlpCredits.SetColumnSpan(Me.lblComponents, 2)
            Me.lblComponents.Font = New System.Drawing.Font("Segoe UI Semibold", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblComponents.Location = New System.Drawing.Point(3, 88)
            Me.lblComponents.Margin = New System.Windows.Forms.Padding(3, 14, 3, 4)
            Me.lblComponents.Name = "lblComponents"
            Me.lblComponents.Size = New System.Drawing.Size(95, 20)
            Me.lblComponents.TabIndex = 3
            Me.lblComponents.Text = "Components"
            '
            'lblManagedDism
            '
            Me.lblManagedDism.AutoSize = True
            Me.lblManagedDism.Location = New System.Drawing.Point(3, 115)
            Me.lblManagedDism.Margin = New System.Windows.Forms.Padding(3)
            Me.lblManagedDism.Name = "lblManagedDism"
            Me.lblManagedDism.Size = New System.Drawing.Size(176, 15)
            Me.lblManagedDism.TabIndex = 4
            Me.lblManagedDism.Text = "ManagedDism (NuGet package)"
            '
            'lnkManagedDism
            '
            Me.lnkManagedDism.ActiveLinkColor = System.Drawing.Color.White
            Me.lnkManagedDism.Anchor = System.Windows.Forms.AnchorStyles.Right
            Me.lnkManagedDism.AutoSize = True
            Me.lnkManagedDism.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline
            Me.lnkManagedDism.LinkColor = System.Drawing.Color.FromArgb(CType(CType(77, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(255, Byte), Integer))
            Me.lnkManagedDism.Location = New System.Drawing.Point(345, 115)
            Me.lnkManagedDism.Margin = New System.Windows.Forms.Padding(3)
            Me.lnkManagedDism.Name = "lnkManagedDism"
            Me.lnkManagedDism.Size = New System.Drawing.Size(72, 15)
            Me.lnkManagedDism.TabIndex = 4
            Me.lnkManagedDism.TabStop = True
            Me.lnkManagedDism.Text = "Visit website"
            '
            'lblJson
            '
            Me.lblJson.AutoSize = True
            Me.lblJson.Location = New System.Drawing.Point(3, 136)
            Me.lblJson.Margin = New System.Windows.Forms.Padding(3)
            Me.lblJson.Name = "lblJson"
            Me.lblJson.Size = New System.Drawing.Size(187, 15)
            Me.lblJson.TabIndex = 5
            Me.lblJson.Text = "Newtonsoft.Json (NuGet package)"
            '
            'lnkJson
            '
            Me.lnkJson.ActiveLinkColor = System.Drawing.Color.White
            Me.lnkJson.Anchor = System.Windows.Forms.AnchorStyles.Right
            Me.lnkJson.AutoSize = True
            Me.lnkJson.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline
            Me.lnkJson.LinkColor = System.Drawing.Color.FromArgb(CType(CType(77, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(255, Byte), Integer))
            Me.lnkJson.Location = New System.Drawing.Point(345, 136)
            Me.lnkJson.Margin = New System.Windows.Forms.Padding(3)
            Me.lnkJson.Name = "lnkJson"
            Me.lnkJson.Size = New System.Drawing.Size(72, 15)
            Me.lnkJson.TabIndex = 5
            Me.lnkJson.TabStop = True
            Me.lnkJson.Text = "Visit website"
            '
            'tlpCredits
            '
            Me.tlpCredits.BackColor = System.Drawing.Color.FromArgb(CType(CType(8, Byte), Integer), CType(CType(8, Byte), Integer), CType(CType(8, Byte), Integer))
            Me.tlpCredits.ColumnCount = 2
            Me.tlpCredits.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tlpCredits.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
            Me.tlpCredits.Controls.Add(Me.lblIntro, 0, 0)
            Me.tlpCredits.Controls.Add(Me.lblResources, 0, 1)
            Me.tlpCredits.Controls.Add(Me.lblIcons, 0, 2)
            Me.tlpCredits.Controls.Add(Me.lnkIcons8, 1, 2)
            Me.tlpCredits.Controls.Add(Me.lblComponents, 0, 3)
            Me.tlpCredits.Controls.Add(Me.lblManagedDism, 0, 4)
            Me.tlpCredits.Controls.Add(Me.lnkManagedDism, 1, 4)
            Me.tlpCredits.Controls.Add(Me.lblJson, 0, 5)
            Me.tlpCredits.Controls.Add(Me.lnkJson, 1, 5)
            Me.tlpCredits.Location = New System.Drawing.Point(412, 50)
            Me.tlpCredits.Name = "tlpCredits"
            Me.tlpCredits.RowCount = 7
            Me.tlpCredits.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpCredits.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpCredits.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpCredits.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpCredits.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpCredits.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpCredits.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tlpCredits.Size = New System.Drawing.Size(420, 344)
            Me.tlpCredits.TabIndex = 2
            '
            'txtLicenses
            '
            Me.txtLicenses.BackColor = System.Drawing.Color.FromArgb(CType(CType(8, Byte), Integer), CType(CType(8, Byte), Integer), CType(CType(8, Byte), Integer))
            Me.txtLicenses.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtLicenses.ForeColor = System.Drawing.Color.White
            Me.txtLicenses.Location = New System.Drawing.Point(412, 50)
            Me.txtLicenses.Name = "txtLicenses"
            Me.txtLicenses.ReadOnly = True
            Me.txtLicenses.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical
            Me.txtLicenses.Size = New System.Drawing.Size(420, 344)
            Me.txtLicenses.TabIndex = 3
            Me.txtLicenses.Text = ""
            Me.txtLicenses.Visible = False
            '
            'btnOK
            '
            Me.btnOK.BackColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer))
            Me.btnOK.DialogResult = System.Windows.Forms.DialogResult.OK
            Me.btnOK.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(100, Byte), Integer))
            Me.btnOK.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer))
            Me.btnOK.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(62, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(62, Byte), Integer))
            Me.btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnOK.Location = New System.Drawing.Point(757, 403)
            Me.btnOK.Name = "btnOK"
            Me.btnOK.Size = New System.Drawing.Size(75, 25)
            Me.btnOK.TabIndex = 8
            Me.btnOK.Text = "OK"
            Me.btnOK.UseVisualStyleBackColor = False
            '
            'AboutDialog
            '
            Me.AcceptButton = Me.btnOK
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(8, Byte), Integer), CType(CType(8, Byte), Integer), CType(CType(8, Byte), Integer))
            Me.BackgroundImage = Global.SdsManager.My.Resources.Resources.about_bg
            Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
            Me.CancelButton = Me.btnOK
            Me.ClientSize = New System.Drawing.Size(844, 441)
            Me.Controls.Add(Me.btnOK)
            Me.Controls.Add(Me.txtLicenses)
            Me.Controls.Add(Me.tlpCredits)
            Me.Controls.Add(Me.lnkLicenses)
            Me.Controls.Add(Me.lnkCredits)
            Me.Controls.Add(Me.btnDiscord)
            Me.Controls.Add(Me.btnForum)
            Me.Controls.Add(Me.btnWebsite)
            Me.Controls.Add(Me.btnGitHub)
            Me.Controls.Add(Me.lblBuildDate)
            Me.Controls.Add(Me.lblCopyright)
            Me.Controls.Add(Me.lblVersion)
            Me.Controls.Add(Me.lblNameEnd)
            Me.Controls.Add(Me.lblName)
            Me.Controls.Add(Me.picLogo)
            Me.Controls.Add(Me.picDismTools)
            Me.DoubleBuffered = True
            Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.ForeColor = System.Drawing.Color.White
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "AboutDialog"
            Me.ShowIcon = False
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
            Me.Text = "About this program"
            CType(Me.picDismTools, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.picLogo, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tlpCredits.ResumeLayout(False)
            Me.tlpCredits.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents picDismTools As System.Windows.Forms.PictureBox
        Friend WithEvents picLogo As System.Windows.Forms.PictureBox
        Friend WithEvents lblName As System.Windows.Forms.Label
        Friend WithEvents lblNameEnd As System.Windows.Forms.Label
        Friend WithEvents lblVersion As System.Windows.Forms.Label
        Friend WithEvents lblCopyright As System.Windows.Forms.Label
        Friend WithEvents lblBuildDate As System.Windows.Forms.Label
        Friend WithEvents btnGitHub As System.Windows.Forms.Button
        Friend WithEvents btnWebsite As System.Windows.Forms.Button
        Friend WithEvents btnForum As System.Windows.Forms.Button
        Friend WithEvents btnDiscord As System.Windows.Forms.Button
        Friend WithEvents lnkCredits As System.Windows.Forms.LinkLabel
        Friend WithEvents lnkLicenses As System.Windows.Forms.LinkLabel
        Friend WithEvents lblIntro As System.Windows.Forms.Label
        Friend WithEvents lblResources As System.Windows.Forms.Label
        Friend WithEvents lblIcons As System.Windows.Forms.Label
        Friend WithEvents lnkIcons8 As System.Windows.Forms.LinkLabel
        Friend WithEvents lblComponents As System.Windows.Forms.Label
        Friend WithEvents lblManagedDism As System.Windows.Forms.Label
        Friend WithEvents lnkManagedDism As System.Windows.Forms.LinkLabel
        Friend WithEvents lblJson As System.Windows.Forms.Label
        Friend WithEvents lnkJson As System.Windows.Forms.LinkLabel
        Friend WithEvents tlpCredits As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents txtLicenses As System.Windows.Forms.RichTextBox
        Friend WithEvents btnOK As System.Windows.Forms.Button
        Friend WithEvents tipLinks As System.Windows.Forms.ToolTip

    End Class

End Namespace
