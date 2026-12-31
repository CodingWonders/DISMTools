<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MainForm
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
        Dim TreeNode1 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("SDS Server")
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MainForm))
        Me.LoginPanel = New SdsManager.LoginBackdropPanel()
        Me.UserLogonPanel = New SdsManager.ThemedPanel()
        Me.btnSignIn = New SdsManager.ThemedButton()
        Me.lblStatus = New SdsManager.ThemedLabel()
        Me.tbPassword = New SdsManager.ThemedTextBox()
        Me.tbUserName = New SdsManager.ThemedTextBox()
        Me.lblPassword = New SdsManager.ThemedLabel()
        Me.lblUserName = New SdsManager.ThemedLabel()
        Me.rbPasswordSignIn = New SdsManager.ThemedRadioButton()
        Me.cbRememberWithHello = New SdsManager.ThemedCheckBox()
        Me.rbOtherUserSignIn = New SdsManager.ThemedRadioButton()
        Me.rbWindowsSignIn = New SdsManager.ThemedRadioButton()
        Me.cbHttps = New SdsManager.ThemedCheckBox()
        Me.tbServerPort = New SdsManager.ThemedTextBox()
        Me.tbServerAddress = New SdsManager.ThemedTextBox()
        Me.Label4 = New SdsManager.ThemedLabel()
        Me.Label3 = New SdsManager.ThemedLabel()
        Me.Label2 = New SdsManager.ThemedLabel()
        Me.Label1 = New SdsManager.ThemedLabel()
        Me.AccountContextMenuStrip = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.AccountPictureToolStripLabel = New System.Windows.Forms.ToolStripLabel()
        Me.AccountNameToolStripLabel = New System.Windows.Forms.ToolStripLabel()
        Me.AccountRoleToolStripLabel = New System.Windows.Forms.ToolStripLabel()
        Me.AccountServerToolStripLabel = New System.Windows.Forms.ToolStripLabel()
        Me.ToolStripSeparator7 = New System.Windows.Forms.ToolStripSeparator()
        Me.ChangePictureToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RemovePictureToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator8 = New System.Windows.Forms.ToolStripSeparator()
        Me.AccountSignOutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.IdleTimer = New System.Windows.Forms.Timer(Me.components)
        Me.RefreshTimer = New System.Windows.Forms.Timer(Me.components)
        Me.ConnectionBarTimer = New System.Windows.Forms.Timer(Me.components)
        Me.LockCardTimer = New System.Windows.Forms.Timer(Me.components)
        Me.LockPanel = New SdsManager.LoginBackdropPanel()
        Me.ScreensaverHintsPanel = New System.Windows.Forms.Panel()
        Me.btnBeginUnlock = New SdsManager.ThemedButton()
        Me.lblLockMessage = New SdsManager.ThemedLabel()
        Me.LockCardPanel = New SdsManager.ThemedPanel()
        Me.btnCancelUnlock = New SdsManager.ThemedButton()
        Me.btnUnlock = New SdsManager.ThemedButton()
        Me.btnLockSignOut = New SdsManager.ThemedButton()
        Me.lblLockStatus = New SdsManager.ThemedLabel()
        Me.tbLockPassword = New SdsManager.ThemedTextBox()
        Me.lblLockPassword = New SdsManager.ThemedLabel()
        Me.lblLockDetails = New SdsManager.ThemedLabel()
        Me.lblLockAccount = New SdsManager.ThemedLabel()
        Me.pbLockAvatar = New System.Windows.Forms.PictureBox()
        Me.lblLockHint = New SdsManager.ThemedLabel()
        Me.lblLockTitle = New SdsManager.ThemedLabel()
        Me.MainPanel = New SdsManager.ThemedPanel()
        Me.pnlServerDashboard = New SdsManager.ThemedPanel()
        Me.SessionHeaderPanel = New SdsManager.ThemedPanel()
        Me.pnlConnection = New SdsManager.ThemedPanel()
        Me.lblConnection = New SdsManager.ThemedLabel()
        Me.btnConnection = New SdsManager.ThemedButton()
        Me.btnAccount = New SdsManager.Controls.AccountMenuButton()
        Me.bcPath = New SdsManager.Controls.BreadcrumbBar()
        Me.tvServerLinks = New SdsManager.ThemedTreeView()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.SessionToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.OverviewToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RefreshToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.SignOutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExitToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ImagesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ImageGroupsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.DriverPackagesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DriverGroupsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.MulticastTransmissionsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.JobsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ComputersToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.KnownComputersToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PendingDevicesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ClientLogsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ServerSettingsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator6 = New System.Windows.Forms.ToolStripSeparator()
        Me.MigrateDataFromWDSServerToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator()
        Me.ColorModeToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.UseSystemSettingToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.LightToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DarkToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.LanguageToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.HelpToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.OpenApiDocumentToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator5 = New System.Windows.Forms.ToolStripSeparator()
        Me.AboutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.LoginPanel.SuspendLayout()
        Me.UserLogonPanel.SuspendLayout()
        Me.AccountContextMenuStrip.SuspendLayout()
        Me.LockPanel.SuspendLayout()
        Me.ScreensaverHintsPanel.SuspendLayout()
        Me.LockCardPanel.SuspendLayout()
        CType(Me.pbLockAvatar, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.MainPanel.SuspendLayout()
        Me.SessionHeaderPanel.SuspendLayout()
        Me.pnlConnection.SuspendLayout()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'LoginPanel
        '
        Me.LoginPanel.Controls.Add(Me.UserLogonPanel)
        Me.LoginPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LoginPanel.Location = New System.Drawing.Point(0, 0)
        Me.LoginPanel.Name = "LoginPanel"
        Me.LoginPanel.Size = New System.Drawing.Size(1264, 681)
        Me.LoginPanel.TabIndex = 0
        '
        'UserLogonPanel
        '
        Me.UserLogonPanel.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.UserLogonPanel.BackColor = System.Drawing.Color.White
        Me.UserLogonPanel.Controls.Add(Me.btnSignIn)
        Me.UserLogonPanel.Controls.Add(Me.lblStatus)
        Me.UserLogonPanel.Controls.Add(Me.tbPassword)
        Me.UserLogonPanel.Controls.Add(Me.tbUserName)
        Me.UserLogonPanel.Controls.Add(Me.lblPassword)
        Me.UserLogonPanel.Controls.Add(Me.lblUserName)
        Me.UserLogonPanel.Controls.Add(Me.rbPasswordSignIn)
        Me.UserLogonPanel.Controls.Add(Me.cbRememberWithHello)
        Me.UserLogonPanel.Controls.Add(Me.rbOtherUserSignIn)
        Me.UserLogonPanel.Controls.Add(Me.rbWindowsSignIn)
        Me.UserLogonPanel.Controls.Add(Me.cbHttps)
        Me.UserLogonPanel.Controls.Add(Me.tbServerPort)
        Me.UserLogonPanel.Controls.Add(Me.tbServerAddress)
        Me.UserLogonPanel.Controls.Add(Me.Label4)
        Me.UserLogonPanel.Controls.Add(Me.Label3)
        Me.UserLogonPanel.Controls.Add(Me.Label2)
        Me.UserLogonPanel.Controls.Add(Me.Label1)
        Me.UserLogonPanel.Location = New System.Drawing.Point(80, 130)
        Me.UserLogonPanel.Name = "UserLogonPanel"
        Me.UserLogonPanel.Size = New System.Drawing.Size(512, 444)
        Me.UserLogonPanel.TabIndex = 0
        '
        'btnSignIn
        '
        Me.btnSignIn.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.btnSignIn.Location = New System.Drawing.Point(338, 410)
        Me.btnSignIn.Name = "btnSignIn"
        Me.btnSignIn.Size = New System.Drawing.Size(100, 28)
        Me.btnSignIn.TabIndex = 14
        Me.btnSignIn.Text = "Sign in"
        Me.btnSignIn.UseVisualStyleBackColor = True
        '
        'lblStatus
        '
        Me.lblStatus.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblStatus.AutoEllipsis = True
        Me.lblStatus.ForeColor = System.Drawing.Color.Firebrick
        Me.lblStatus.Location = New System.Drawing.Point(75, 368)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(363, 40)
        Me.lblStatus.TabIndex = 13
        '
        'tbPassword
        '
        Me.tbPassword.Location = New System.Drawing.Point(98, 314)
        Me.tbPassword.Name = "tbPassword"
        Me.tbPassword.Size = New System.Drawing.Size(340, 23)
        Me.tbPassword.TabIndex = 11
        Me.tbPassword.UseSystemPasswordChar = True
        '
        'tbUserName
        '
        Me.tbUserName.Location = New System.Drawing.Point(98, 268)
        Me.tbUserName.Name = "tbUserName"
        Me.tbUserName.Size = New System.Drawing.Size(340, 23)
        Me.tbUserName.TabIndex = 9
        '
        'lblPassword
        '
        Me.lblPassword.AutoSize = True
        Me.lblPassword.Location = New System.Drawing.Point(95, 296)
        Me.lblPassword.Name = "lblPassword"
        Me.lblPassword.Size = New System.Drawing.Size(60, 15)
        Me.lblPassword.TabIndex = 10
        Me.lblPassword.Text = "Password:"
        '
        'lblUserName
        '
        Me.lblUserName.AutoSize = True
        Me.lblUserName.Location = New System.Drawing.Point(95, 250)
        Me.lblUserName.Name = "lblUserName"
        Me.lblUserName.Size = New System.Drawing.Size(66, 15)
        Me.lblUserName.TabIndex = 8
        Me.lblUserName.Text = "User name:"
        '
        'rbPasswordSignIn
        '
        Me.rbPasswordSignIn.AutoSize = True
        Me.rbPasswordSignIn.Location = New System.Drawing.Point(78, 224)
        Me.rbPasswordSignIn.Name = "rbPasswordSignIn"
        Me.rbPasswordSignIn.Size = New System.Drawing.Size(230, 19)
        Me.rbPasswordSignIn.TabIndex = 7
        Me.rbPasswordSignIn.Text = "Sign in with a user name and password"
        Me.rbPasswordSignIn.UseVisualStyleBackColor = True
        '
        'cbRememberWithHello
        '
        Me.cbRememberWithHello.AutoSize = True
        Me.cbRememberWithHello.Location = New System.Drawing.Point(98, 343)
        Me.cbRememberWithHello.Name = "cbRememberWithHello"
        Me.cbRememberWithHello.Size = New System.Drawing.Size(266, 19)
        Me.cbRememberWithHello.TabIndex = 12
        Me.cbRememberWithHello.Text = "Remember the password with Windows Hello"
        Me.cbRememberWithHello.UseVisualStyleBackColor = True
        '
        'rbOtherUserSignIn
        '
        Me.rbOtherUserSignIn.AutoSize = True
        Me.rbOtherUserSignIn.Location = New System.Drawing.Point(78, 200)
        Me.rbOtherUserSignIn.Name = "rbOtherUserSignIn"
        Me.rbOtherUserSignIn.Size = New System.Drawing.Size(196, 19)
        Me.rbOtherUserSignIn.TabIndex = 6
        Me.rbOtherUserSignIn.Text = "Sign in as another Windows user"
        Me.rbOtherUserSignIn.UseVisualStyleBackColor = True
        '
        'rbWindowsSignIn
        '
        Me.rbWindowsSignIn.AutoSize = True
        Me.rbWindowsSignIn.Checked = True
        Me.rbWindowsSignIn.Location = New System.Drawing.Point(78, 176)
        Me.rbWindowsSignIn.Name = "rbWindowsSignIn"
        Me.rbWindowsSignIn.Size = New System.Drawing.Size(205, 19)
        Me.rbWindowsSignIn.TabIndex = 5
        Me.rbWindowsSignIn.TabStop = True
        Me.rbWindowsSignIn.Text = "Sign in with my Windows account"
        Me.rbWindowsSignIn.UseVisualStyleBackColor = True
        '
        'cbHttps
        '
        Me.cbHttps.AutoSize = True
        Me.cbHttps.Checked = True
        Me.cbHttps.CheckState = System.Windows.Forms.CheckState.Checked
        Me.cbHttps.Location = New System.Drawing.Point(78, 140)
        Me.cbHttps.Name = "cbHttps"
        Me.cbHttps.Size = New System.Drawing.Size(84, 19)
        Me.cbHttps.TabIndex = 3
        Me.cbHttps.Text = "Use HTTPS"
        Me.cbHttps.UseVisualStyleBackColor = True
        '
        'tbServerPort
        '
        Me.tbServerPort.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tbServerPort.Location = New System.Drawing.Point(374, 138)
        Me.tbServerPort.Name = "tbServerPort"
        Me.tbServerPort.ReadOnly = True
        Me.tbServerPort.Size = New System.Drawing.Size(64, 23)
        Me.tbServerPort.TabIndex = 4
        Me.tbServerPort.TabStop = False
        Me.tbServerPort.Text = "8352"
        '
        'tbServerAddress
        '
        Me.tbServerAddress.Location = New System.Drawing.Point(78, 109)
        Me.tbServerAddress.Name = "tbServerAddress"
        Me.tbServerAddress.Size = New System.Drawing.Size(360, 23)
        Me.tbServerAddress.TabIndex = 2
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(336, 141)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(32, 15)
        Me.Label4.TabIndex = 1
        Me.Label4.Text = "Port:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(75, 91)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(87, 15)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "Server Address:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 15.75!)
        Me.Label2.Location = New System.Drawing.Point(12, 32)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(381, 30)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "DISMTools System Deployment Services"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(16, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(78, 15)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Log on to the"
        '
        'AccountContextMenuStrip
        '
        Me.AccountContextMenuStrip.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AccountPictureToolStripLabel, Me.AccountNameToolStripLabel, Me.AccountRoleToolStripLabel, Me.AccountServerToolStripLabel, Me.ToolStripSeparator7, Me.ChangePictureToolStripMenuItem, Me.RemovePictureToolStripMenuItem, Me.ToolStripSeparator8, Me.AccountSignOutToolStripMenuItem})
        Me.AccountContextMenuStrip.Name = "AccountContextMenuStrip"
        Me.AccountContextMenuStrip.ShowImageMargin = False
        Me.AccountContextMenuStrip.Size = New System.Drawing.Size(140, 94)
        '
        'AccountPictureToolStripLabel
        '
        Me.AccountPictureToolStripLabel.AccessibleName = "Account picture"
        Me.AccountPictureToolStripLabel.AccessibleRole = System.Windows.Forms.AccessibleRole.Graphic
        Me.AccountPictureToolStripLabel.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.AccountPictureToolStripLabel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.AccountPictureToolStripLabel.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.AccountPictureToolStripLabel.Name = "AccountPictureToolStripLabel"
        Me.AccountPictureToolStripLabel.Size = New System.Drawing.Size(0, 0)
        '
        'AccountNameToolStripLabel
        '
        Me.AccountNameToolStripLabel.Name = "AccountNameToolStripLabel"
        Me.AccountNameToolStripLabel.Size = New System.Drawing.Size(0, 0)
        Me.AccountNameToolStripLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'AccountRoleToolStripLabel
        '
        Me.AccountRoleToolStripLabel.Name = "AccountRoleToolStripLabel"
        Me.AccountRoleToolStripLabel.Size = New System.Drawing.Size(0, 0)
        Me.AccountRoleToolStripLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'AccountServerToolStripLabel
        '
        Me.AccountServerToolStripLabel.Name = "AccountServerToolStripLabel"
        Me.AccountServerToolStripLabel.Size = New System.Drawing.Size(0, 0)
        Me.AccountServerToolStripLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ToolStripSeparator7
        '
        Me.ToolStripSeparator7.Name = "ToolStripSeparator7"
        Me.ToolStripSeparator7.Size = New System.Drawing.Size(136, 6)
        '
        'ChangePictureToolStripMenuItem
        '
        Me.ChangePictureToolStripMenuItem.Name = "ChangePictureToolStripMenuItem"
        Me.ChangePictureToolStripMenuItem.Size = New System.Drawing.Size(139, 22)
        Me.ChangePictureToolStripMenuItem.Text = "Change picture..."
        '
        'RemovePictureToolStripMenuItem
        '
        Me.RemovePictureToolStripMenuItem.Name = "RemovePictureToolStripMenuItem"
        Me.RemovePictureToolStripMenuItem.Size = New System.Drawing.Size(139, 22)
        Me.RemovePictureToolStripMenuItem.Text = "Remove picture"
        '
        'ToolStripSeparator8
        '
        Me.ToolStripSeparator8.Name = "ToolStripSeparator8"
        Me.ToolStripSeparator8.Size = New System.Drawing.Size(136, 6)
        '
        'AccountSignOutToolStripMenuItem
        '
        Me.AccountSignOutToolStripMenuItem.Name = "AccountSignOutToolStripMenuItem"
        Me.AccountSignOutToolStripMenuItem.Size = New System.Drawing.Size(139, 22)
        Me.AccountSignOutToolStripMenuItem.Text = "Sign out"
        '
        'IdleTimer
        '
        Me.IdleTimer.Interval = 5000
        '
        'RefreshTimer
        '
        Me.RefreshTimer.Interval = 500
        '
        'ConnectionBarTimer
        '
        Me.ConnectionBarTimer.Interval = 5000
        '
        'LockCardTimer
        '
        Me.LockCardTimer.Interval = 15000
        '
        'LockPanel
        '
        Me.LockPanel.Controls.Add(Me.ScreensaverHintsPanel)
        Me.LockPanel.Controls.Add(Me.LockCardPanel)
        Me.LockPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LockPanel.Location = New System.Drawing.Point(0, 0)
        Me.LockPanel.Name = "LockPanel"
        Me.LockPanel.Size = New System.Drawing.Size(1264, 681)
        Me.LockPanel.TabIndex = 2
        Me.LockPanel.Visible = False
        '
        'ScreensaverHintsPanel
        '
        Me.ScreensaverHintsPanel.BackColor = System.Drawing.Color.White
        Me.ScreensaverHintsPanel.Controls.Add(Me.btnBeginUnlock)
        Me.ScreensaverHintsPanel.Controls.Add(Me.lblLockMessage)
        Me.ScreensaverHintsPanel.Location = New System.Drawing.Point(13, 13)
        Me.ScreensaverHintsPanel.Name = "ScreensaverHintsPanel"
        Me.ScreensaverHintsPanel.Size = New System.Drawing.Size(512, 72)
        Me.ScreensaverHintsPanel.TabIndex = 1
        '
        'btnBeginUnlock
        '
        Me.btnBeginUnlock.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnBeginUnlock.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.btnBeginUnlock.Location = New System.Drawing.Point(401, 32)
        Me.btnBeginUnlock.Name = "btnBeginUnlock"
        Me.btnBeginUnlock.Size = New System.Drawing.Size(100, 28)
        Me.btnBeginUnlock.TabIndex = 3
        Me.btnBeginUnlock.Text = "Resume Session"
        Me.btnBeginUnlock.UseVisualStyleBackColor = True
        '
        'lblLockMessage
        '
        Me.lblLockMessage.AutoSize = True
        Me.lblLockMessage.Location = New System.Drawing.Point(12, 12)
        Me.lblLockMessage.Name = "lblLockMessage"
        Me.lblLockMessage.Size = New System.Drawing.Size(249, 15)
        Me.lblLockMessage.TabIndex = 5
        Me.lblLockMessage.Text = "This session has been locked due to inactivity."
        '
        'LockCardPanel
        '
        Me.LockCardPanel.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LockCardPanel.BackColor = System.Drawing.Color.White
        Me.LockCardPanel.Controls.Add(Me.btnCancelUnlock)
        Me.LockCardPanel.Controls.Add(Me.btnUnlock)
        Me.LockCardPanel.Controls.Add(Me.btnLockSignOut)
        Me.LockCardPanel.Controls.Add(Me.lblLockStatus)
        Me.LockCardPanel.Controls.Add(Me.tbLockPassword)
        Me.LockCardPanel.Controls.Add(Me.lblLockPassword)
        Me.LockCardPanel.Controls.Add(Me.lblLockDetails)
        Me.LockCardPanel.Controls.Add(Me.lblLockAccount)
        Me.LockCardPanel.Controls.Add(Me.pbLockAvatar)
        Me.LockCardPanel.Controls.Add(Me.lblLockHint)
        Me.LockCardPanel.Controls.Add(Me.lblLockTitle)
        Me.LockCardPanel.Location = New System.Drawing.Point(80, 160)
        Me.LockCardPanel.Name = "LockCardPanel"
        Me.LockCardPanel.Size = New System.Drawing.Size(512, 364)
        Me.LockCardPanel.TabIndex = 0
        Me.LockCardPanel.Visible = False
        '
        'btnCancelUnlock
        '
        Me.btnCancelUnlock.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCancelUnlock.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.btnCancelUnlock.Location = New System.Drawing.Point(78, 326)
        Me.btnCancelUnlock.Name = "btnCancelUnlock"
        Me.btnCancelUnlock.Size = New System.Drawing.Size(100, 28)
        Me.btnCancelUnlock.TabIndex = 3
        Me.btnCancelUnlock.Text = "Cancel Unlock"
        Me.btnCancelUnlock.UseVisualStyleBackColor = True
        '
        'btnUnlock
        '
        Me.btnUnlock.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.btnUnlock.Location = New System.Drawing.Point(338, 326)
        Me.btnUnlock.Name = "btnUnlock"
        Me.btnUnlock.Size = New System.Drawing.Size(100, 28)
        Me.btnUnlock.TabIndex = 2
        Me.btnUnlock.Text = "Unlock"
        Me.btnUnlock.UseVisualStyleBackColor = True
        '
        'btnLockSignOut
        '
        Me.btnLockSignOut.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.btnLockSignOut.Location = New System.Drawing.Point(232, 326)
        Me.btnLockSignOut.Name = "btnLockSignOut"
        Me.btnLockSignOut.Size = New System.Drawing.Size(100, 28)
        Me.btnLockSignOut.TabIndex = 3
        Me.btnLockSignOut.Text = "Sign out"
        Me.btnLockSignOut.UseVisualStyleBackColor = True
        '
        'lblLockStatus
        '
        Me.lblLockStatus.AutoEllipsis = True
        Me.lblLockStatus.ForeColor = System.Drawing.Color.Firebrick
        Me.lblLockStatus.Location = New System.Drawing.Point(75, 270)
        Me.lblLockStatus.Name = "lblLockStatus"
        Me.lblLockStatus.Size = New System.Drawing.Size(363, 48)
        Me.lblLockStatus.TabIndex = 9
        '
        'tbLockPassword
        '
        Me.tbLockPassword.Location = New System.Drawing.Point(78, 238)
        Me.tbLockPassword.Name = "tbLockPassword"
        Me.tbLockPassword.Size = New System.Drawing.Size(360, 23)
        Me.tbLockPassword.TabIndex = 1
        Me.tbLockPassword.UseSystemPasswordChar = True
        '
        'lblLockPassword
        '
        Me.lblLockPassword.AutoSize = True
        Me.lblLockPassword.Location = New System.Drawing.Point(75, 220)
        Me.lblLockPassword.Name = "lblLockPassword"
        Me.lblLockPassword.Size = New System.Drawing.Size(60, 15)
        Me.lblLockPassword.TabIndex = 0
        Me.lblLockPassword.Text = "Password:"
        '
        'lblLockDetails
        '
        Me.lblLockDetails.AutoEllipsis = True
        Me.lblLockDetails.Location = New System.Drawing.Point(163, 150)
        Me.lblLockDetails.Name = "lblLockDetails"
        Me.lblLockDetails.Size = New System.Drawing.Size(275, 40)
        Me.lblLockDetails.TabIndex = 8
        '
        'lblLockAccount
        '
        Me.lblLockAccount.AutoEllipsis = True
        Me.lblLockAccount.Font = New System.Drawing.Font("Segoe UI Semibold", 11.25!)
        Me.lblLockAccount.Location = New System.Drawing.Point(162, 126)
        Me.lblLockAccount.Name = "lblLockAccount"
        Me.lblLockAccount.Size = New System.Drawing.Size(276, 22)
        Me.lblLockAccount.TabIndex = 7
        '
        'pbLockAvatar
        '
        Me.pbLockAvatar.Location = New System.Drawing.Point(78, 120)
        Me.pbLockAvatar.Name = "pbLockAvatar"
        Me.pbLockAvatar.Size = New System.Drawing.Size(72, 72)
        Me.pbLockAvatar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pbLockAvatar.TabIndex = 6
        Me.pbLockAvatar.TabStop = False
        '
        'lblLockHint
        '
        Me.lblLockHint.Location = New System.Drawing.Point(26, 66)
        Me.lblLockHint.Name = "lblLockHint"
        Me.lblLockHint.Size = New System.Drawing.Size(460, 40)
        Me.lblLockHint.TabIndex = 5
        '
        'lblLockTitle
        '
        Me.lblLockTitle.AutoSize = True
        Me.lblLockTitle.Font = New System.Drawing.Font("Segoe UI", 15.75!)
        Me.lblLockTitle.Location = New System.Drawing.Point(24, 24)
        Me.lblLockTitle.Name = "lblLockTitle"
        Me.lblLockTitle.Size = New System.Drawing.Size(245, 30)
        Me.lblLockTitle.TabIndex = 4
        Me.lblLockTitle.Text = "This connection is locked"
        '
        'MainPanel
        '
        Me.MainPanel.Controls.Add(Me.pnlServerDashboard)
        Me.MainPanel.Controls.Add(Me.pnlConnection)
        Me.MainPanel.Controls.Add(Me.SessionHeaderPanel)
        Me.MainPanel.Controls.Add(Me.tvServerLinks)
        Me.MainPanel.Controls.Add(Me.MenuStrip1)
        Me.MainPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MainPanel.Location = New System.Drawing.Point(0, 0)
        Me.MainPanel.Name = "MainPanel"
        Me.MainPanel.Size = New System.Drawing.Size(1264, 681)
        Me.MainPanel.TabIndex = 1
        Me.MainPanel.Visible = False
        '
        'pnlServerDashboard
        '
        Me.pnlServerDashboard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlServerDashboard.Location = New System.Drawing.Point(320, 76)
        Me.pnlServerDashboard.Name = "pnlServerDashboard"
        Me.pnlServerDashboard.Size = New System.Drawing.Size(944, 605)
        Me.pnlServerDashboard.TabIndex = 3
        '
        'pnlConnection
        '
        Me.pnlConnection.Controls.Add(Me.lblConnection)
        Me.pnlConnection.Controls.Add(Me.btnConnection)
        Me.pnlConnection.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlConnection.Location = New System.Drawing.Point(320, 76)
        Me.pnlConnection.Name = "pnlConnection"
        Me.pnlConnection.Padding = New System.Windows.Forms.Padding(12, 7, 12, 7)
        Me.pnlConnection.Size = New System.Drawing.Size(944, 44)
        Me.pnlConnection.TabIndex = 1
        Me.pnlConnection.Visible = False
        '
        'lblConnection
        '
        Me.lblConnection.AutoEllipsis = True
        Me.lblConnection.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblConnection.Location = New System.Drawing.Point(12, 7)
        Me.lblConnection.Name = "lblConnection"
        Me.lblConnection.Size = New System.Drawing.Size(790, 30)
        Me.lblConnection.TabIndex = 0
        Me.lblConnection.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnConnection
        '
        Me.btnConnection.Dock = System.Windows.Forms.DockStyle.Right
        Me.btnConnection.Location = New System.Drawing.Point(802, 7)
        Me.btnConnection.Name = "btnConnection"
        Me.btnConnection.Size = New System.Drawing.Size(130, 30)
        Me.btnConnection.TabIndex = 1
        Me.btnConnection.Text = "Try now"
        Me.btnConnection.UseVisualStyleBackColor = True
        '
        'SessionHeaderPanel
        '
        Me.SessionHeaderPanel.BackColor = System.Drawing.Color.White
        Me.SessionHeaderPanel.Controls.Add(Me.btnAccount)
        Me.SessionHeaderPanel.Controls.Add(Me.bcPath)
        Me.SessionHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top
        Me.SessionHeaderPanel.Location = New System.Drawing.Point(320, 24)
        Me.SessionHeaderPanel.Name = "SessionHeaderPanel"
        Me.SessionHeaderPanel.Size = New System.Drawing.Size(944, 52)
        Me.SessionHeaderPanel.TabIndex = 0
        '
        'btnAccount
        '
        Me.btnAccount.AccessibleRole = System.Windows.Forms.AccessibleRole.ButtonDropDown
        Me.btnAccount.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnAccount.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAccount.DropDownMenu = Me.AccountContextMenuStrip
        Me.btnAccount.Location = New System.Drawing.Point(784, 7)
        Me.btnAccount.Name = "btnAccount"
        Me.btnAccount.Size = New System.Drawing.Size(148, 38)
        Me.btnAccount.TabIndex = 1
        '
        'bcPath
        '
        Me.bcPath.AccessibleRole = System.Windows.Forms.AccessibleRole.StaticText
        Me.bcPath.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.bcPath.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.bcPath.Location = New System.Drawing.Point(16, 8)
        Me.bcPath.Name = "bcPath"
        Me.bcPath.ParentForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.bcPath.RootText = "My Server"
        Me.bcPath.Size = New System.Drawing.Size(752, 36)
        Me.bcPath.TabIndex = 0
        Me.bcPath.TabStop = False
        '
        'tvServerLinks
        '
        Me.tvServerLinks.AllowDrop = True
        Me.tvServerLinks.Dock = System.Windows.Forms.DockStyle.Left
        Me.tvServerLinks.FullRowSelect = True
        Me.tvServerLinks.Location = New System.Drawing.Point(0, 24)
        Me.tvServerLinks.Name = "tvServerLinks"
        TreeNode1.Name = "ServerNode"
        TreeNode1.NodeFont = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        TreeNode1.Text = "SDS Server"
        Me.tvServerLinks.Nodes.AddRange(New System.Windows.Forms.TreeNode() {TreeNode1})
        Me.tvServerLinks.Size = New System.Drawing.Size(320, 657)
        Me.tvServerLinks.TabIndex = 2
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.SessionToolStripMenuItem, Me.ImagesToolStripMenuItem, Me.ComputersToolStripMenuItem, Me.ToolsToolStripMenuItem, Me.HelpToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(1264, 24)
        Me.MenuStrip1.TabIndex = 1
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'SessionToolStripMenuItem
        '
        Me.SessionToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.OverviewToolStripMenuItem, Me.RefreshToolStripMenuItem, Me.ToolStripSeparator1, Me.SignOutToolStripMenuItem, Me.ExitToolStripMenuItem})
        Me.SessionToolStripMenuItem.Name = "SessionToolStripMenuItem"
        Me.SessionToolStripMenuItem.Size = New System.Drawing.Size(58, 20)
        Me.SessionToolStripMenuItem.Text = "Session"
        '
        'OverviewToolStripMenuItem
        '
        Me.OverviewToolStripMenuItem.Name = "OverviewToolStripMenuItem"
        Me.OverviewToolStripMenuItem.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.D1), System.Windows.Forms.Keys)
        Me.OverviewToolStripMenuItem.Size = New System.Drawing.Size(163, 22)
        Me.OverviewToolStripMenuItem.Tag = "OverviewNode"
        Me.OverviewToolStripMenuItem.Text = "Overview"
        '
        'RefreshToolStripMenuItem
        '
        Me.RefreshToolStripMenuItem.Name = "RefreshToolStripMenuItem"
        Me.RefreshToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F5
        Me.RefreshToolStripMenuItem.Size = New System.Drawing.Size(163, 22)
        Me.RefreshToolStripMenuItem.Text = "Refresh"
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(160, 6)
        '
        'SignOutToolStripMenuItem
        '
        Me.SignOutToolStripMenuItem.Name = "SignOutToolStripMenuItem"
        Me.SignOutToolStripMenuItem.Size = New System.Drawing.Size(163, 22)
        Me.SignOutToolStripMenuItem.Text = "Sign out"
        '
        'ExitToolStripMenuItem
        '
        Me.ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        Me.ExitToolStripMenuItem.Size = New System.Drawing.Size(163, 22)
        Me.ExitToolStripMenuItem.Text = "Exit"
        '
        'ImagesToolStripMenuItem
        '
        Me.ImagesToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ImageGroupsToolStripMenuItem, Me.ToolStripSeparator2, Me.DriverPackagesToolStripMenuItem, Me.DriverGroupsToolStripMenuItem, Me.ToolStripSeparator3, Me.MulticastTransmissionsToolStripMenuItem, Me.JobsToolStripMenuItem})
        Me.ImagesToolStripMenuItem.Name = "ImagesToolStripMenuItem"
        Me.ImagesToolStripMenuItem.Size = New System.Drawing.Size(57, 20)
        Me.ImagesToolStripMenuItem.Text = "Images"
        '
        'ImageGroupsToolStripMenuItem
        '
        Me.ImageGroupsToolStripMenuItem.Name = "ImageGroupsToolStripMenuItem"
        Me.ImageGroupsToolStripMenuItem.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.D2), System.Windows.Forms.Keys)
        Me.ImageGroupsToolStripMenuItem.Size = New System.Drawing.Size(198, 22)
        Me.ImageGroupsToolStripMenuItem.Tag = "ImageGroupsNode"
        Me.ImageGroupsToolStripMenuItem.Text = "Image groups"
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(195, 6)
        '
        'DriverPackagesToolStripMenuItem
        '
        Me.DriverPackagesToolStripMenuItem.Name = "DriverPackagesToolStripMenuItem"
        Me.DriverPackagesToolStripMenuItem.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.D3), System.Windows.Forms.Keys)
        Me.DriverPackagesToolStripMenuItem.Size = New System.Drawing.Size(198, 22)
        Me.DriverPackagesToolStripMenuItem.Tag = "DriverPackagesNode"
        Me.DriverPackagesToolStripMenuItem.Text = "Driver packages"
        '
        'DriverGroupsToolStripMenuItem
        '
        Me.DriverGroupsToolStripMenuItem.Name = "DriverGroupsToolStripMenuItem"
        Me.DriverGroupsToolStripMenuItem.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.D4), System.Windows.Forms.Keys)
        Me.DriverGroupsToolStripMenuItem.Size = New System.Drawing.Size(198, 22)
        Me.DriverGroupsToolStripMenuItem.Tag = "DriverGroupsNode"
        Me.DriverGroupsToolStripMenuItem.Text = "Driver groups"
        '
        'ToolStripSeparator3
        '
        Me.ToolStripSeparator3.Name = "ToolStripSeparator3"
        Me.ToolStripSeparator3.Size = New System.Drawing.Size(195, 6)
        '
        'MulticastTransmissionsToolStripMenuItem
        '
        Me.MulticastTransmissionsToolStripMenuItem.Name = "MulticastTransmissionsToolStripMenuItem"
        Me.MulticastTransmissionsToolStripMenuItem.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.D5), System.Windows.Forms.Keys)
        Me.MulticastTransmissionsToolStripMenuItem.Size = New System.Drawing.Size(198, 22)
        Me.MulticastTransmissionsToolStripMenuItem.Tag = "MulticastNode"
        Me.MulticastTransmissionsToolStripMenuItem.Text = "Multicast transmissions"
        '
        'JobsToolStripMenuItem
        '
        Me.JobsToolStripMenuItem.Name = "JobsToolStripMenuItem"
        Me.JobsToolStripMenuItem.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.D6), System.Windows.Forms.Keys)
        Me.JobsToolStripMenuItem.Size = New System.Drawing.Size(198, 22)
        Me.JobsToolStripMenuItem.Tag = "JobsNode"
        Me.JobsToolStripMenuItem.Text = "Jobs"
        '
        'ComputersToolStripMenuItem
        '
        Me.ComputersToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.KnownComputersToolStripMenuItem, Me.PendingDevicesToolStripMenuItem, Me.ClientLogsToolStripMenuItem})
        Me.ComputersToolStripMenuItem.Name = "ComputersToolStripMenuItem"
        Me.ComputersToolStripMenuItem.Size = New System.Drawing.Size(78, 20)
        Me.ComputersToolStripMenuItem.Text = "Computers"
        '
        'KnownComputersToolStripMenuItem
        '
        Me.KnownComputersToolStripMenuItem.Name = "KnownComputersToolStripMenuItem"
        Me.KnownComputersToolStripMenuItem.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.D7), System.Windows.Forms.Keys)
        Me.KnownComputersToolStripMenuItem.Size = New System.Drawing.Size(171, 22)
        Me.KnownComputersToolStripMenuItem.Tag = "ComputersNode"
        Me.KnownComputersToolStripMenuItem.Text = "Known computers"
        '
        'PendingDevicesToolStripMenuItem
        '
        Me.PendingDevicesToolStripMenuItem.Name = "PendingDevicesToolStripMenuItem"
        Me.PendingDevicesToolStripMenuItem.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.D8), System.Windows.Forms.Keys)
        Me.PendingDevicesToolStripMenuItem.Size = New System.Drawing.Size(171, 22)
        Me.PendingDevicesToolStripMenuItem.Tag = "PendingNode"
        Me.PendingDevicesToolStripMenuItem.Text = "Pending devices"
        '
        'ClientLogsToolStripMenuItem
        '
        Me.ClientLogsToolStripMenuItem.Name = "ClientLogsToolStripMenuItem"
        Me.ClientLogsToolStripMenuItem.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.D9), System.Windows.Forms.Keys)
        Me.ClientLogsToolStripMenuItem.Size = New System.Drawing.Size(171, 22)
        Me.ClientLogsToolStripMenuItem.Tag = "ClientLogsNode"
        Me.ClientLogsToolStripMenuItem.Text = "Client logs"
        '
        'ToolsToolStripMenuItem
        '
        Me.ToolsToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ServerSettingsToolStripMenuItem, Me.ToolStripSeparator6, Me.MigrateDataFromWDSServerToolStripMenuItem, Me.ToolStripSeparator4, Me.ColorModeToolStripMenuItem, Me.LanguageToolStripMenuItem})
        Me.ToolsToolStripMenuItem.Name = "ToolsToolStripMenuItem"
        Me.ToolsToolStripMenuItem.Size = New System.Drawing.Size(47, 20)
        Me.ToolsToolStripMenuItem.Text = "Tools"
        '
        'ServerSettingsToolStripMenuItem
        '
        Me.ServerSettingsToolStripMenuItem.Name = "ServerSettingsToolStripMenuItem"
        Me.ServerSettingsToolStripMenuItem.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.D0), System.Windows.Forms.Keys)
        Me.ServerSettingsToolStripMenuItem.Size = New System.Drawing.Size(241, 22)
        Me.ServerSettingsToolStripMenuItem.Tag = "SettingsNode"
        Me.ServerSettingsToolStripMenuItem.Text = "Server settings"
        '
        'ToolStripSeparator6
        '
        Me.ToolStripSeparator6.Name = "ToolStripSeparator6"
        Me.ToolStripSeparator6.Size = New System.Drawing.Size(238, 6)
        '
        'MigrateDataFromWDSServerToolStripMenuItem
        '
        Me.MigrateDataFromWDSServerToolStripMenuItem.Enabled = False
        Me.MigrateDataFromWDSServerToolStripMenuItem.Name = "MigrateDataFromWDSServerToolStripMenuItem"
        Me.MigrateDataFromWDSServerToolStripMenuItem.Size = New System.Drawing.Size(241, 22)
        Me.MigrateDataFromWDSServerToolStripMenuItem.Text = "Migrate data from WDS server..."
        '
        'ToolStripSeparator4
        '
        Me.ToolStripSeparator4.Name = "ToolStripSeparator4"
        Me.ToolStripSeparator4.Size = New System.Drawing.Size(238, 6)
        '
        'ColorModeToolStripMenuItem
        '
        Me.ColorModeToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.UseSystemSettingToolStripMenuItem, Me.LightToolStripMenuItem, Me.DarkToolStripMenuItem})
        Me.ColorModeToolStripMenuItem.Name = "ColorModeToolStripMenuItem"
        Me.ColorModeToolStripMenuItem.Size = New System.Drawing.Size(241, 22)
        Me.ColorModeToolStripMenuItem.Text = "Color mode"
        '
        'UseSystemSettingToolStripMenuItem
        '
        Me.UseSystemSettingToolStripMenuItem.Name = "UseSystemSettingToolStripMenuItem"
        Me.UseSystemSettingToolStripMenuItem.Size = New System.Drawing.Size(172, 22)
        Me.UseSystemSettingToolStripMenuItem.Text = "Use system setting"
        '
        'LightToolStripMenuItem
        '
        Me.LightToolStripMenuItem.Name = "LightToolStripMenuItem"
        Me.LightToolStripMenuItem.Size = New System.Drawing.Size(172, 22)
        Me.LightToolStripMenuItem.Text = "Light"
        '
        'DarkToolStripMenuItem
        '
        Me.DarkToolStripMenuItem.Name = "DarkToolStripMenuItem"
        Me.DarkToolStripMenuItem.Size = New System.Drawing.Size(172, 22)
        Me.DarkToolStripMenuItem.Text = "Dark"
        '
        'LanguageToolStripMenuItem
        '
        Me.LanguageToolStripMenuItem.Name = "LanguageToolStripMenuItem"
        Me.LanguageToolStripMenuItem.Size = New System.Drawing.Size(241, 22)
        Me.LanguageToolStripMenuItem.Text = "Language"
        '
        'HelpToolStripMenuItem
        '
        Me.HelpToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.OpenApiDocumentToolStripMenuItem, Me.ToolStripSeparator5, Me.AboutToolStripMenuItem})
        Me.HelpToolStripMenuItem.Name = "HelpToolStripMenuItem"
        Me.HelpToolStripMenuItem.Size = New System.Drawing.Size(44, 20)
        Me.HelpToolStripMenuItem.Text = "Help"
        '
        'OpenApiDocumentToolStripMenuItem
        '
        Me.OpenApiDocumentToolStripMenuItem.Name = "OpenApiDocumentToolStripMenuItem"
        Me.OpenApiDocumentToolStripMenuItem.Size = New System.Drawing.Size(179, 22)
        Me.OpenApiDocumentToolStripMenuItem.Text = "OpenAPI document"
        '
        'ToolStripSeparator5
        '
        Me.ToolStripSeparator5.Name = "ToolStripSeparator5"
        Me.ToolStripSeparator5.Size = New System.Drawing.Size(176, 6)
        '
        'AboutToolStripMenuItem
        '
        Me.AboutToolStripMenuItem.Name = "AboutToolStripMenuItem"
        Me.AboutToolStripMenuItem.Size = New System.Drawing.Size(179, 22)
        Me.AboutToolStripMenuItem.Text = "About"
        '
        'MainForm
        '
        Me.AcceptButton = Me.btnSignIn
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.ClientSize = New System.Drawing.Size(1264, 681)
        Me.Controls.Add(Me.LockPanel)
        Me.Controls.Add(Me.MainPanel)
        Me.Controls.Add(Me.LoginPanel)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.MinimumSize = New System.Drawing.Size(1024, 600)
        Me.Name = "MainForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "DISMTools System Deployment Services Manager"
        Me.LoginPanel.ResumeLayout(False)
        Me.UserLogonPanel.ResumeLayout(False)
        Me.UserLogonPanel.PerformLayout()
        Me.AccountContextMenuStrip.ResumeLayout(False)
        Me.LockPanel.ResumeLayout(False)
        Me.ScreensaverHintsPanel.ResumeLayout(False)
        Me.ScreensaverHintsPanel.PerformLayout()
        Me.LockCardPanel.ResumeLayout(False)
        Me.LockCardPanel.PerformLayout()
        CType(Me.pbLockAvatar, System.ComponentModel.ISupportInitialize).EndInit()
        Me.MainPanel.ResumeLayout(False)
        Me.MainPanel.PerformLayout()
        Me.SessionHeaderPanel.ResumeLayout(False)
        Me.pnlConnection.ResumeLayout(False)
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents bcPath As SdsManager.Controls.BreadcrumbBar
    Friend WithEvents btnAccount As SdsManager.Controls.AccountMenuButton
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents SessionToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ImagesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ComputersToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToolsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents HelpToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents OverviewToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RefreshToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents SignOutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ImageGroupsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents DriverPackagesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DriverGroupsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator3 As ToolStripSeparator
    Friend WithEvents MulticastTransmissionsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents JobsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents KnownComputersToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PendingDevicesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ClientLogsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ServerSettingsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator4 As ToolStripSeparator
    Friend WithEvents ColorModeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents UseSystemSettingToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LightToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DarkToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LanguageToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents OpenApiDocumentToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator5 As ToolStripSeparator
    Friend WithEvents AboutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents pnlServerDashboard As SdsManager.ThemedPanel
    Friend WithEvents ToolStripSeparator6 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents MigrateDataFromWDSServerToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents LoginPanel As SdsManager.LoginBackdropPanel
    Friend WithEvents MainPanel As SdsManager.ThemedPanel
    Friend WithEvents UserLogonPanel As SdsManager.ThemedPanel
    Friend WithEvents cbHttps As SdsManager.ThemedCheckBox
    Friend WithEvents tbServerPort As SdsManager.ThemedTextBox
    Friend WithEvents tbServerAddress As SdsManager.ThemedTextBox
    Friend WithEvents Label3 As SdsManager.ThemedLabel
    Friend WithEvents Label2 As SdsManager.ThemedLabel
    Friend WithEvents Label1 As SdsManager.ThemedLabel
    Friend WithEvents Label4 As SdsManager.ThemedLabel
    Friend WithEvents rbWindowsSignIn As SdsManager.ThemedRadioButton
    Friend WithEvents rbPasswordSignIn As SdsManager.ThemedRadioButton
    Friend WithEvents rbOtherUserSignIn As SdsManager.ThemedRadioButton
    Friend WithEvents cbRememberWithHello As SdsManager.ThemedCheckBox
    Friend WithEvents lblUserName As SdsManager.ThemedLabel
    Friend WithEvents tbUserName As SdsManager.ThemedTextBox
    Friend WithEvents lblPassword As SdsManager.ThemedLabel
    Friend WithEvents tbPassword As SdsManager.ThemedTextBox
    Friend WithEvents lblStatus As SdsManager.ThemedLabel
    Friend WithEvents btnSignIn As SdsManager.ThemedButton
    Friend WithEvents SessionHeaderPanel As SdsManager.ThemedPanel
    Friend WithEvents tvServerLinks As SdsManager.ThemedTreeView
    Friend WithEvents LockPanel As SdsManager.LoginBackdropPanel
    Friend WithEvents LockCardPanel As SdsManager.ThemedPanel
    Friend WithEvents lblLockTitle As SdsManager.ThemedLabel
    Friend WithEvents lblLockHint As SdsManager.ThemedLabel
    Friend WithEvents pbLockAvatar As System.Windows.Forms.PictureBox
    Friend WithEvents lblLockAccount As SdsManager.ThemedLabel
    Friend WithEvents lblLockDetails As SdsManager.ThemedLabel
    Friend WithEvents lblLockPassword As SdsManager.ThemedLabel
    Friend WithEvents tbLockPassword As SdsManager.ThemedTextBox
    Friend WithEvents lblLockStatus As SdsManager.ThemedLabel
    Friend WithEvents btnLockSignOut As SdsManager.ThemedButton
    Friend WithEvents btnUnlock As SdsManager.ThemedButton
    Friend WithEvents AccountContextMenuStrip As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents AccountPictureToolStripLabel As System.Windows.Forms.ToolStripLabel
    Friend WithEvents AccountNameToolStripLabel As System.Windows.Forms.ToolStripLabel
    Friend WithEvents AccountRoleToolStripLabel As System.Windows.Forms.ToolStripLabel
    Friend WithEvents AccountServerToolStripLabel As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStripSeparator7 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents ChangePictureToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents RemovePictureToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ToolStripSeparator8 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents AccountSignOutToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents IdleTimer As System.Windows.Forms.Timer
    Friend WithEvents RefreshTimer As System.Windows.Forms.Timer
    Friend WithEvents ConnectionBarTimer As System.Windows.Forms.Timer
    Friend WithEvents pnlConnection As SdsManager.ThemedPanel
    Friend WithEvents lblConnection As SdsManager.ThemedLabel
    Friend WithEvents btnConnection As SdsManager.ThemedButton
    Friend WithEvents LockCardTimer As System.Windows.Forms.Timer
    Friend WithEvents btnBeginUnlock As SdsManager.ThemedButton
    Friend WithEvents lblLockMessage As SdsManager.ThemedLabel
    Friend WithEvents btnCancelUnlock As SdsManager.ThemedButton
    Friend WithEvents ScreensaverHintsPanel As System.Windows.Forms.Panel
End Class
