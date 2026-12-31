Imports System.Security.Cryptography.X509Certificates
Imports SdsManager.Api
Imports SdsManager.Api.Models
Imports SdsManager.Controls
Imports SdsManager.Pages
Imports SdsManager.Services
Imports System.ComponentModel

''' <summary>
''' Shell of the manager. Shows the sign-in screen until a session is open, then the main
''' panel. Sign-in logic lives in <see cref="AuthService"/>; HTTP lives in <see cref="SdsRestClient"/>.
''' </summary>
Public Class MainForm
    Implements IMessageFilter

    Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("MainForm")

    Private ReadOnly m_preferences As LogonPreferences = LogonPreferences.Load()
    Private ReadOnly m_trustStore As New CertificateTrustStore(m_preferences.TrustedCertificates)
    Private ReadOnly m_auth As New AuthService(m_trustStore)

    Private m_session As SdsSession
    Private m_busy As Boolean
    Private m_closingAfterSignOut As Boolean

    ' Idle lock: time since the last keyboard or mouse input in any window of the program.
    Private ReadOnly m_idle As Stopwatch = Stopwatch.StartNew()
    Private m_lastMousePosition As Point
    Private m_locked As Boolean
    Private ReadOnly m_random As New Random()
    ''' <summary>Password sign-in: the session is unlocked with the password of <see cref="m_unlockUserName"/>.</summary>
    Private m_unlockWithPassword As Boolean
    ''' <summary>The user name the unlock asks for: typed at password sign-in, else filled in the Windows Security dialog.</summary>
    Private m_unlockUserName As String = String.Empty

    ' Management pages of the open session, created on first use, by tree node name.
    Private ReadOnly m_pages As New Dictionary(Of String, SdsPage)
    Private m_pageContext As PageContext
    Private m_currentPage As SdsPage

    ''' <summary>The open session, for the management modules. Nothing while signed out.</summary>
    Public ReadOnly Property Session As SdsSession
        Get
            Return m_session
        End Get
    End Property

    ''' <summary>Set by /localserver: the SDS programs of this computer to start before the startup sign-in.</summary>
    Friend Property StartupLocalServer As LocalServer

    ''' <summary>Set by /preparesrv after a successful setup, and by /localserver: sign in to this computer with Windows sign-in when shown.</summary>
    Friend Property StartupSignInToLocalServer As Boolean

    ''' <summary>Set by /localserver: the startup sign-in only uses HTTPS, and fails when the server does not offer it.</summary>
    Friend Property StartupRequireHttps As Boolean

    ''' <summary>Set by /preparesrv: after the startup sign-in, start the WDS migration wizard.</summary>
    Friend Property StartupMigrateFromWds As Boolean

#Region "Sign-in screen"

    ''' <summary>Starts the SDS programs of this computer that are not running, and waits until the server answers.</summary>
    Private Async Function StartLocalServerAsync(server As LocalServer, port As Integer) As Task
        StartupLocalServer = Nothing
        SetStatus(Loc("StartingSDSServerComputer.Message"))
        Dim problems As String = Await Task.Run(Function() server.StartPrograms())
        If problems IsNot Nothing Then
            ThemedMessageBox.Show(Me, Loc.Format("SDSServerComputerDidNotStart.Message", problems), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
        If server.IsServerRunning Then Await LocalServer.WaitForPortAsync(port, TimeSpan.FromSeconds(30))
    End Function

    ''' <summary>The tasks handed over at startup: start the server of this computer, sign in to it, then migrate from WDS.</summary>
    Private Async Sub MainForm_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        If Not StartupSignInToLocalServer OrElse m_busy OrElse m_session IsNot Nothing Then Exit Sub
        StartupSignInToLocalServer = False

        ' HTTPS, unless the server was just set up here without it (0 is HTTPS turned off).
        Dim installed As LocalServer = LocalServer.Find()
        Dim httpsPort As Integer = If(installed Is Nothing, SdsServerEndpoint.DefaultHttpsPort, installed.HttpsPort())
        Dim useHttps As Boolean = StartupRequireHttps OrElse httpsPort > 0
        Dim endpoint As New SdsServerEndpoint("localhost", useHttps, If(useHttps, httpsPort, SdsServerEndpoint.DefaultHttpPort))
        tbServerAddress.Text = endpoint.Host
        cbHttps.Checked = useHttps
        tbServerPort.Text = endpoint.Port.ToString()
        rbWindowsSignIn.Checked = True

        Dim session As SdsSession = Nothing
        m_busy = True
        UpdateSignInControls()
        Try
            If StartupLocalServer IsNot Nothing Then Await StartLocalServerAsync(StartupLocalServer, SdsServerEndpoint.DefaultHttpPort)
            SetStatus(Loc("SigningSDSServerComputer.Message"))
            If useHttps AndAlso (httpsPort = 0 OrElse Not Await LocalServer.WaitForPortAsync(endpoint.Port, TimeSpan.FromSeconds(5))) Then
                ' Never HTTP instead: that would hide that the connection is not protected.
                SetStatus(Loc("ServerComputerNoHttps.Message"))
                Exit Sub
            End If
            session = Await SignInAsync(endpoint, False)
        Finally
            m_busy = False
            UpdateSignInControls()
        End Try
        ' A failed sign-in already shows why; the sign-in screen stays for another try.
        If session Is Nothing Then Exit Sub
        SetStatus(String.Empty)
        SaveLogonPreferences(endpoint, False)
        OnSignedIn(session)

        If StartupMigrateFromWds AndAlso WdsReader.IsWdsServerRunning() Then
            StartupMigrateFromWds = False
            MigrateDataFromWDSServerToolStripMenuItem_Click(MigrateDataFromWDSServerToolStripMenuItem, EventArgs.Empty)
        End If
    End Sub

    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LocalizeControls()
        BuildNavigation()
        Dim pictureTarget As New FileDropTarget(btnAccount, {".png", ".jpg", ".jpeg", ".bmp", ".gif"}, Sub(file As String, location As Point) UseAccountPicture(file), Function() m_session IsNot Nothing)
        ShowWdsMigration()
        UpdateColorModeChecks()
        FillLanguageMenu()
        ScaleAccountMenu()
        ApplyTheme()
        AddHandler Microsoft.Win32.SystemEvents.UserPreferenceChanged, AddressOf SystemEvents_UserPreferenceChanged
        Application.AddMessageFilter(Me)
        IdleTimer.Start()

        tbServerAddress.Text = m_preferences.ServerAddress
        cbHttps.Checked = m_preferences.UseHttps
        tbServerPort.Text = If(cbHttps.Checked, SdsServerEndpoint.DefaultHttpsPort, SdsServerEndpoint.DefaultHttpPort).ToString()
        rbWindowsSignIn.Checked = m_preferences.UseWindowsSignIn AndAlso Not m_preferences.UseOtherWindowsUser
        rbOtherUserSignIn.Checked = m_preferences.UseWindowsSignIn AndAlso m_preferences.UseOtherWindowsUser
        rbPasswordSignIn.Checked = Not m_preferences.UseWindowsSignIn
        cbRememberWithHello.Visible = HelloCredentialStore.IsAvailable
        cbRememberWithHello.Checked = m_preferences.RememberWithHello AndAlso HelloCredentialStore.IsAvailable
        tbUserName.Text = m_preferences.UserName

        ShowSignIn()
    End Sub

    Private Sub cbHttps_CheckedChanged(sender As Object, e As EventArgs) Handles cbHttps.CheckedChanged
        tbServerPort.Text = If(cbHttps.Checked, SdsServerEndpoint.DefaultHttpsPort, SdsServerEndpoint.DefaultHttpPort).ToString()
    End Sub

    Private Sub SignInMethod_CheckedChanged(sender As Object, e As EventArgs) Handles rbWindowsSignIn.CheckedChanged, rbOtherUserSignIn.CheckedChanged, rbPasswordSignIn.CheckedChanged
        UpdateSignInControls()
    End Sub

    Private Sub UpdateSignInControls()
        Dim usePassword As Boolean = rbPasswordSignIn.Checked
        Dim enabled As Boolean = Not m_busy

        tbServerAddress.Enabled = enabled
        cbHttps.Enabled = enabled
        rbWindowsSignIn.Enabled = enabled
        rbOtherUserSignIn.Enabled = enabled
        rbPasswordSignIn.Enabled = enabled
        lblUserName.Enabled = usePassword AndAlso enabled
        tbUserName.Enabled = usePassword AndAlso enabled
        lblPassword.Enabled = usePassword AndAlso enabled
        tbPassword.Enabled = usePassword AndAlso enabled
        cbRememberWithHello.Enabled = usePassword AndAlso enabled
        btnSignIn.Enabled = enabled
        btnSignIn.Text = If(m_busy, Loc("Signing.Message"), Loc("btnSignIn.Text"))
        Ui.FitButton(btnSignIn, True)
        UseWaitCursor = m_busy
    End Sub

    Private Async Sub btnSignIn_Click(sender As Object, e As EventArgs) Handles btnSignIn.Click
        If m_busy Then Exit Sub
        SetStatus(String.Empty)

        Dim endpoint As SdsServerEndpoint
        Try
            endpoint = New SdsServerEndpoint(tbServerAddress.Text, cbHttps.Checked, Integer.Parse(tbServerPort.Text))
        Catch ex As ArgumentException
            SetStatus(ex.Message)
            tbServerAddress.Focus()
            Exit Sub
        End Try

        Dim usePassword As Boolean = rbPasswordSignIn.Checked
        If usePassword Then
            If String.IsNullOrWhiteSpace(tbUserName.Text) Then
                SetStatus(Loc("EnterUserNameDOMAINUser.Message"))
                tbUserName.Focus()
                Exit Sub
            End If
            ' An empty password is fine when one is saved with Windows Hello for this account.
            If tbPassword.TextLength = 0 AndAlso Not HasSavedPassword(endpoint) Then
                SetStatus(Loc("EnterPassword.Message"))
                tbPassword.Focus()
                Exit Sub
            End If
        End If

        m_busy = True
        UpdateSignInControls()
        Try
            Dim session As SdsSession = Await SignInAsync(endpoint, usePassword, rbOtherUserSignIn.Checked)
            If session IsNot Nothing Then
                If usePassword Then RememberPassword(endpoint)
                SaveLogonPreferences(endpoint, usePassword, session.Client.SignInCredential)
                OnSignedIn(session)
            End If
        Finally
            m_busy = False
            UpdateSignInControls()
        End Try
    End Sub

    ''' <summary>
    ''' Signs in, offering to trust an untrusted server certificate once. Returns Nothing and
    ''' shows the reason when the sign-in fails. With <paramref name="usePassword"/> and the password
    ''' box left empty, the password saved with Windows Hello is used. With <paramref name="asOtherUser"/>
    ''' the Windows Security dialog asks for the account, and asks again while the server refuses it.
    ''' </summary>
    Private Async Function SignInAsync(endpoint As SdsServerEndpoint, usePassword As Boolean, Optional asOtherUser As Boolean = False) As Task(Of SdsSession)
        Dim certificatePrompted As Boolean = False
        Dim credential As Net.NetworkCredential = Nothing
        Dim credentialRejected As Boolean = False
        Dim otherUserName As String = m_preferences.OtherWindowsUserName
        Dim savedPassword As Net.NetworkCredential = Nothing
        Do
            Try
                If usePassword Then
                    If tbPassword.TextLength > 0 Then
                        Return Await m_auth.SignInWithPasswordAsync(endpoint, tbUserName.Text, tbPassword.Text)
                    End If
                    ' Kept across the certificate retry, so Windows Hello is not asked twice.
                    If savedPassword Is Nothing Then
                        savedPassword = UnlockSavedPassword(endpoint)
                        If savedPassword Is Nothing Then
                            tbPassword.Focus()
                            Return Nothing
                        End If
                    End If
                    Return Await m_auth.SignInWithPasswordAsync(endpoint, tbUserName.Text, savedPassword.Password)
                ElseIf asOtherUser Then
                    ' Kept across the certificate retry, so the dialog is not shown twice.
                    If credential Is Nothing Then
                        credential = PromptForWindowsCredential(endpoint, otherUserName, credentialRejected)
                        If credential Is Nothing Then Return Nothing
                    End If
                    Return Await m_auth.SignInAsWindowsUserAsync(endpoint, credential)
                Else
                    Return Await m_auth.SignInWithWindowsAsync(endpoint)
                End If

            Catch ex As SdsUntrustedCertificateException When Not certificatePrompted
                certificatePrompted = True
                If Not AskToTrustCertificate(endpoint, ex) Then
                    SetStatus(Loc("SignCancelledServersCertificateNot.Message"))
                    Return Nothing
                End If
                m_trustStore.Trust(ex.Certificate)
                ' Loop and try again with the certificate trusted.

            Catch ex As SdsApiException When asOtherUser AndAlso ex.StatusCode = Net.HttpStatusCode.Unauthorized
                ' Ask again, as Windows does: the account filled in and "incorrect" shown.
                otherUserName = FormatAccountName(credential)
                credential = Nothing
                credentialRejected = True

            Catch ex As SdsApiException When savedPassword IsNot Nothing AndAlso ex.StatusCode = Net.HttpStatusCode.Unauthorized
                ' The password changed on the server since it was saved.
                HelloCredentialStore.Forget(endpoint)
                SetStatus(Loc("PasswordSavedWindowsHelloNo.Message"))
                tbPassword.Focus()
                Return Nothing

            Catch ex As SdsApiException
                SetStatus(DescribeSignInFailure(ex, usePassword))
                If usePassword AndAlso (ex.StatusCode = Net.HttpStatusCode.Unauthorized) Then
                    tbPassword.SelectAll()
                    tbPassword.Focus()
                End If
                Return Nothing
            End Try
        Loop
    End Function

    ''' <summary>
    ''' Shows the Windows Security dialog. Returns Nothing, with the reason in the status line,
    ''' when the user cancels or picks a credential that cannot be used.
    ''' </summary>
    Private Function PromptForWindowsCredential(endpoint As SdsServerEndpoint, userName As String, previousAttemptFailed As Boolean) As Net.NetworkCredential
        Try
            Dim credential As Net.NetworkCredential = WindowsCredentialPrompt.Prompt(Me, endpoint.Host, userName, previousAttemptFailed)
            If credential Is Nothing Then SetStatus(Loc("SignCancelled.Message"))
            Return credential
        Catch ex As NotSupportedException
            SetStatus(ex.Message)
        Catch ex As Win32Exception
            SetStatus(Loc.Format("WindowsSecurityDialogCouldNot.Message", ex.Message))
        End Try
        Return Nothing
    End Function

    ''' <summary>
    ''' True when Windows Hello holds a password for this server and the user name typed in, and
    ''' the box to use it is ticked.
    ''' </summary>
    Private Function HasSavedPassword(endpoint As SdsServerEndpoint) As Boolean
        If endpoint Is Nothing OrElse Not cbRememberWithHello.Visible OrElse Not cbRememberWithHello.Checked Then Return False
        If String.IsNullOrWhiteSpace(tbUserName.Text) Then Return False
        Return String.Equals(HelloCredentialStore.GetSavedAccount(endpoint), tbUserName.Text.Trim(), StringComparison.OrdinalIgnoreCase)
    End Function

    ''' <summary>The server typed on the sign-in screen, or Nothing while the address is not valid.</summary>
    Private Function TryGetTypedEndpoint() As SdsServerEndpoint
        Dim port As Integer
        If String.IsNullOrWhiteSpace(tbServerAddress.Text) OrElse Not Integer.TryParse(tbServerPort.Text, port) Then Return Nothing
        Try
            Return New SdsServerEndpoint(tbServerAddress.Text, cbHttps.Checked, port)
        Catch ex As ArgumentException
            Return Nothing
        End Try
    End Function

    Private Const EM_SETCUEBANNER As Integer = &H1501

    ''' <summary>Tells, in the empty password box, that the saved password will be used.</summary>
    Private Sub UpdatePasswordCue() Handles tbServerAddress.TextChanged, tbServerPort.TextChanged, tbUserName.TextChanged, cbRememberWithHello.CheckedChanged
        SetCueBanner(tbPassword, If(HasSavedPassword(TryGetTypedEndpoint()), Loc("SavedLeaveEmptyUseWindows.Message"), String.Empty))
    End Sub

    Private Shared Sub SetCueBanner(box As TextBox, cue As String)
        If Not box.IsHandleCreated Then Exit Sub
        Dim text As IntPtr = Runtime.InteropServices.Marshal.StringToHGlobalUni(cue)
        Try
            ThemedNativeHelper.SendMessage(box.Handle, EM_SETCUEBANNER, New IntPtr(1), text)
        Finally
            Runtime.InteropServices.Marshal.FreeHGlobal(text)
        End Try
    End Sub

    ''' <summary>
    ''' Reads the password saved for this server with a Windows Hello prompt. Returns Nothing,
    ''' with the reason in the status line, when the user cancels or it cannot be read (then it
    ''' is forgotten).
    ''' </summary>
    Private Function UnlockSavedPassword(endpoint As SdsServerEndpoint) As Net.NetworkCredential
        Try
            Dim credential As Net.NetworkCredential = HelloCredentialStore.Unlock(Me, endpoint)
            If credential Is Nothing Then SetStatus(Loc("EnterPassword.Message"))
            Return credential
        Catch ex As OperationCanceledException
            SetStatus(Loc("WindowsHelloWasCancelledTry.Message"))
        Catch ex As WindowsHelloException
            Trace.TraceWarning("Saved password for {0} not usable: {1}", endpoint.Host, ex.Message)
            HelloCredentialStore.Forget(endpoint)
            SetStatus(Loc("PasswordSavedWindowsHelloCould.Message"))
        End Try
        Return Nothing
    End Function

    ''' <summary>
    ''' After a password sign-in: saves the typed password with Windows Hello when the box is
    ''' ticked (the first time this creates the Windows Hello key, with a prompt), or forgets what
    ''' was saved for this server when it is not. A failure only costs the convenience.
    ''' </summary>
    Private Sub RememberPassword(endpoint As SdsServerEndpoint)
        If Not HelloCredentialStore.IsAvailable Then Exit Sub
        Try
            If Not cbRememberWithHello.Checked Then
                HelloCredentialStore.Forget(endpoint)
            ElseIf tbPassword.TextLength > 0 Then
                ' Signed in with the saved password otherwise: nothing new to save.
                Using password As Security.SecureString = ToSecureString(tbPassword.Text)
                    HelloCredentialStore.Save(Me, endpoint, New Net.NetworkCredential(tbUserName.Text.Trim(), password))
                End Using
            End If
        Catch ex As OperationCanceledException
            ThemedMessageBox.Show(Me, Loc("WindowsHelloWasCancelledPassword.Message"), Loc("WindowsHello.Label"), MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception When TypeOf ex Is WindowsHelloException OrElse TypeOf ex Is IO.IOException OrElse TypeOf ex Is UnauthorizedAccessException OrElse TypeOf ex Is Security.Cryptography.CryptographicException
            ThemedMessageBox.Show(Me, Loc.Format("PasswordCouldNotSavedWindows.Message", ex.Message), Loc("WindowsHello.Label"), MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Shared Function ToSecureString(text As String) As Security.SecureString
        Dim result As New Security.SecureString()
        For Each c As Char In text
            result.AppendChar(c)
        Next
        result.MakeReadOnly()
        Return result
    End Function

    ''' <summary>DOMAIN\user, or the name as entered (user@domain) when it has no domain part.</summary>
    Private Shared Function FormatAccountName(credential As Net.NetworkCredential) As String
        If credential Is Nothing Then Return String.Empty
        If String.IsNullOrEmpty(credential.Domain) Then Return credential.UserName
        Return credential.Domain & "\" & credential.UserName
    End Function

    Private Shared Function DescribeSignInFailure(ex As SdsApiException, usePassword As Boolean) As String
        Select Case CInt(ex.StatusCode)
            Case 401
                Return If(usePassword,
                    Loc("WrongUserNamePasswordAccount.Message"),
                    Loc("ServerDidNotAcceptYour.Message"))
            Case 404
                If usePassword AndAlso ex.Problem IsNot Nothing Then Return ex.Message
                Return Loc("ServerDoesNotOfferSDS.Message")
            Case Else
                Return ex.Message
        End Select
    End Function

    Private Function AskToTrustCertificate(endpoint As SdsServerEndpoint, ex As SdsUntrustedCertificateException) As Boolean
        Dim cert As X509Certificate2 = ex.Certificate
        Dim text As String = Loc.Format("CertificateNotTrustedComputerIssued.Message", endpoint.Host, Environment.NewLine, cert.GetNameInfo(X509NameType.SimpleName, False), cert.GetNameInfo(X509NameType.SimpleName, True), cert.NotBefore, cert.NotAfter, cert.Thumbprint, ex.PolicyErrors)

        If ThemedMessageBox.Show(Me, text, Loc("UntrustedCertificate.Label"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then
            Return False
        End If

        m_preferences.TrustedCertificates = m_trustStore.ToList()
        m_preferences.TrustedCertificates.Add(cert.Thumbprint)
        m_preferences.Save()
        Return True
    End Function

    Private Sub SaveLogonPreferences(endpoint As SdsServerEndpoint, usePassword As Boolean, Optional otherUser As Net.NetworkCredential = Nothing)
        m_preferences.ServerAddress = endpoint.Host
        m_preferences.UseHttps = endpoint.UseHttps
        m_preferences.UseWindowsSignIn = Not usePassword
        m_preferences.UseOtherWindowsUser = (otherUser IsNot Nothing)
        If usePassword Then m_preferences.UserName = tbUserName.Text.Trim()
        If otherUser IsNot Nothing Then m_preferences.OtherWindowsUserName = FormatAccountName(otherUser)
        If usePassword Then m_preferences.RememberWithHello = cbRememberWithHello.Checked
        m_preferences.TrustedCertificates = m_trustStore.ToList()
        m_preferences.Save()
    End Sub

    Private Sub SetStatus(message As String)
        lblStatus.Text = message
    End Sub

#End Region

#Region "Session"

    Private Sub OnSignedIn(session As SdsSession)
        m_session = session
        m_pageContext = New PageContext With {
            .Api = New SdsApi(session.Client),
            .IsAdmin = session.IsAdmin,
            .ServerHost = session.Endpoint.Host,
            .Navigate = AddressOf NavigateTo,
            .ImageGroupsChanged = AddressOf SetImageGroupNodes,
            .DriverGroupsChanged = AddressOf SetDriverGroupNodes,
            .ConnectionFailed = AddressOf CheckConnection
        }
        tbPassword.Clear()

        ' Who may unlock the connection when it locks: the same account, the same way.
        m_unlockWithPassword = (session.AuthMode = SdsAuthMode.Password)
        If m_unlockWithPassword Then
            m_unlockUserName = tbUserName.Text.Trim()
        ElseIf session.Client.SignInCredential IsNot Nothing Then
            m_unlockUserName = FormatAccountName(session.Client.SignInCredential)
        Else
            m_unlockUserName = session.Account.Name
        End If
        m_idle.Restart()

        If tvServerLinks.SelectedNode Is Nothing Then
            tvServerLinks.SelectedNode = tvServerLinks.Nodes("ServerNode").Nodes("OverviewNode")
        End If
        UpdateBreadcrumb(tvServerLinks.SelectedNode)
        btnAccount.SetAccount(session.Account.Name)
        ShowAccountPicture()
        AccountNameToolStripLabel.Text = session.Account.Name
        ShowSessionTexts(session)

        AcceptButton = Nothing
        LoginPanel.Visible = False
        MainPanel.Visible = True
        MainPanel.BringToFront()
        RemeasureNodeText(tvServerLinks.Nodes)
        ShowPage(tvServerLinks.SelectedNode)
        LoadGroupNodes()
        ShowWdsMigration()
        StartWatching()
    End Sub

    ''' <summary>The title of the window and what the account menu says about the session.</summary>
    Private Sub ShowSessionTexts(session As SdsSession)
        Dim how As String
        If session.AuthMode = SdsAuthMode.Password Then
            how = Loc("PasswordSign.Label")
        ElseIf session.Client.SignInCredential IsNot Nothing Then
            how = Loc("WindowsSignOtherAccount.Label")
        Else
            how = Loc("WindowsSign.Label")
        End If
        AccountRoleToolStripLabel.Text = String.Format("{0}  -  {1}", Ui.DescribeValue("Role", session.Role.ToString()), how)
        AccountServerToolStripLabel.Text = Loc.Format("Server.Label", session.Endpoint.Host)
        Text = Loc.Format("DISMToolsSystemDeploymentServicesManager.Label", session.Endpoint.Host)
    End Sub

    ''' <summary>
    ''' Works around a TreeView bug: the native control sizes each item's text with the
    ''' TreeView's font, so a node with a bolder NodeFont gets its text clipped. Setting Text
    ''' again once the tree has a window handle makes it measure the text with the node's font.
    ''' </summary>
    Private Shared Sub RemeasureNodeText(nodes As TreeNodeCollection)
        For Each node As TreeNode In nodes
            If node.NodeFont IsNot Nothing Then
                Dim nodeText As String = node.Text
                node.Text = String.Empty
                node.Text = nodeText
            End If
            RemeasureNodeText(node.Nodes)
        Next
    End Sub

    ''' <summary>
    ''' Sizes the account menu behind the header's account button (built in the designer: who is
    ''' signed in, their role and sign-in method, the server, then Sign out - the same layout as a
    ''' website's account menu) for the window's DPI.
    ''' </summary>
    Private Sub ScaleAccountMenu()
        ' A drop-down menu is not part of the form, so the form's DPI scaling does not reach these sizes
        AccountContextMenuStrip.Padding = WindowHelper.ScalePaddingLogical(0, 6, 0, 6)
        AccountContextMenuStrip.Font = Font

        AccountNameToolStripLabel.Font = New Font(Font, FontStyle.Bold)
        AccountPictureToolStripLabel.Margin = WindowHelper.ScalePaddingLogical(0, 10, 0, 4)
        AccountNameToolStripLabel.Margin = WindowHelper.ScalePaddingLogical(12, 6, 24, 0)
        AccountRoleToolStripLabel.Margin = WindowHelper.ScalePaddingLogical(12, 2, 24, 0)
        AccountServerToolStripLabel.Margin = WindowHelper.ScalePaddingLogical(12, 2, 24, 6)
        For Each item As ToolStripMenuItem In {ChangePictureToolStripMenuItem, RemovePictureToolStripMenuItem, AccountSignOutToolStripMenuItem}
            item.Padding = WindowHelper.ScalePaddingLogical(4, 4, 4, 4)
        Next
    End Sub

    Private Sub AccountMenu_Opening(sender As Object, e As CancelEventArgs) Handles AccountContextMenuStrip.Opening
        Dim account As String = If(m_session Is Nothing, String.Empty, m_session.Account.Name)
        ChangePictureToolStripMenuItem.Enabled = m_session IsNot Nothing
        RemovePictureToolStripMenuItem.Enabled = AccountPictureStore.HasPicture(account)

        ' Large avatar at the top of the menu, as on a website; rendered each time so it
        ' follows a changed picture and the window's DPI.
        Dim size As Integer = CInt(Math.Round(96 * btnAccount.DeviceDpi / 96.0R))
        Dim old As Image = AccountPictureToolStripLabel.Image
        AccountPictureToolStripLabel.Image = btnAccount.RenderAvatar(size)
        If old IsNot Nothing Then old.Dispose()
        CenterAccountPicture()
    End Sub

    ''' <summary>Puts the avatar in the middle of the account menu, which is as wide as its longest text.</summary>
    Private Sub CenterAccountPicture()
        Dim label As ToolStripLabel = AccountPictureToolStripLabel
        Dim above As Integer = label.Margin.Top
        Dim below As Integer = label.Margin.Bottom
        label.Margin = New Padding(0, above, 0, below)
        AccountContextMenuStrip.PerformLayout()
        Dim left As Integer = (AccountContextMenuStrip.Width - label.Width) \ 2 - label.Bounds.X
        label.Margin = New Padding(Math.Max(0, left), above, 0, below)
    End Sub

    ''' <summary>Shows the signed-in account's own picture in the header, or its initials.</summary>
    Private Sub ShowAccountPicture()
        If m_session Is Nothing Then
            btnAccount.Picture = Nothing
            Exit Sub
        End If
        Using picture As Bitmap = AccountPictureStore.Load(m_session.Account.Name)
            btnAccount.Picture = picture
        End Using
    End Sub

    Private Sub ChangePictureItem_Click(sender As Object, e As EventArgs) Handles ChangePictureToolStripMenuItem.Click
        If m_session Is Nothing Then Exit Sub
        Using dialog As New OpenFileDialog()
            dialog.Title = Loc.Format("ChoosePicture.Label", m_session.Account.Name)
            dialog.Filter = AccountPictureStore.FileFilter
            dialog.CheckFileExists = True
            If dialog.ShowDialog(Me) = DialogResult.OK Then UseAccountPicture(dialog.FileName)
        End Using
    End Sub

    ''' <summary>Lets the user place a picture that was chosen, or dropped on the account button, then uses it.</summary>
    Private Sub UseAccountPicture(fileName As String)
        Try
            Dim upright As RotateFlipType = RotateFlipType.RotateNoneFlipNone
            Using picture As Bitmap = AccountPictureStore.OpenPicture(fileName, upright)
                Using dialog As New Dialogs.AccountPictureDialog(picture, upright)
                    If dialog.ShowDialog(Me) <> DialogResult.OK OrElse m_session Is Nothing Then Exit Sub
                    AccountPictureStore.Save(m_session.Account.Name, picture, dialog.CropArea)
                End Using
            End Using
        Catch ex As Exception When TypeOf ex Is IO.IOException OrElse TypeOf ex Is IO.InvalidDataException OrElse TypeOf ex Is UnauthorizedAccessException OrElse
                                   TypeOf ex Is Runtime.InteropServices.ExternalException
            MessageBox.Show(Me, Loc.Format("PictureCouldNotUsed.Message", ex.Message),
                            Loc("ChangePicture.Label"), MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End Try
        ShowAccountPicture()
    End Sub

    Private Sub RemovePictureItem_Click(sender As Object, e As EventArgs) Handles RemovePictureToolStripMenuItem.Click
        If m_session Is Nothing Then Exit Sub
        AccountPictureStore.Remove(m_session.Account.Name)
        ShowAccountPicture()
    End Sub

    ''' <summary>The header shows where the user is in the tree, like the Settings app title.</summary>
    Private Sub tvServerLinks_AfterSelect(sender As Object, e As TreeViewEventArgs) Handles tvServerLinks.AfterSelect
        ' A section (Drivers, Clients...) has no page of its own: open its first page.
        If IsSection(e.Node) AndAlso e.Node.Nodes.Count > 0 Then
            e.Node.Expand()
            tvServerLinks.SelectedNode = e.Node.Nodes(0)
            Exit Sub
        End If
        UpdateBreadcrumb(e.Node)
        If m_session IsNot Nothing Then ShowPage(e.Node)
    End Sub

#Region "Dropping items on the tree"

    ' The node under the dragged items and since when, to open a closed one after a moment.
    Private m_dragNode As TreeNode
    Private m_dragSince As Integer
    Private m_dragScrolled As Integer
    Private Const DragExpandMs As Integer = 700
    Private Const DragScrollMs As Integer = 120

    ''' <summary>The page the items come from says which nodes take them (see ItemDrag).</summary>
    Private Sub tvServerLinks_DragOver(sender As Object, e As DragEventArgs) Handles tvServerLinks.DragEnter, tvServerLinks.DragOver
        e.Effect = DragDropEffects.None
        If m_pageContext Is Nothing OrElse m_pageContext.Dragged Is Nothing Then Exit Sub
        Dim pt As Point = tvServerLinks.PointToClient(New Point(e.X, e.Y))
        ScrollTreeWhileDragging(pt)
        Dim node As TreeNode = tvServerLinks.GetNodeAt(pt)
        If node IsNot m_dragNode Then
            m_dragNode = node
            m_dragSince = Environment.TickCount
        ElseIf node IsNot Nothing AndAlso node.Nodes.Count > 0 AndAlso Not node.IsExpanded AndAlso Environment.TickCount - m_dragSince > DragExpandMs Then
            node.Expand()
        End If
        Const CtrlKey As Integer = 8
        If node IsNot Nothing Then e.Effect = e.AllowedEffect And m_pageContext.Dragged.EffectOn(node.Name, (e.KeyState And CtrlKey) <> 0)
        tvServerLinks.DropNode = If(e.Effect = DragDropEffects.None, Nothing, node)
    End Sub

    Private Sub ScrollTreeWhileDragging(pt As Point)
        Const WM_VSCROLL As Integer = &H115
        Dim edge As Integer = tvServerLinks.ItemHeight
        Dim direction As Integer = If(pt.Y < edge, 0, If(pt.Y > tvServerLinks.ClientSize.Height - edge, 1, -1))
        If direction < 0 OrElse Environment.TickCount - m_dragScrolled < DragScrollMs Then Exit Sub
        m_dragScrolled = Environment.TickCount
        SendMessage(tvServerLinks.Handle, WM_VSCROLL, New IntPtr(direction), IntPtr.Zero)
    End Sub

    Private Sub tvServerLinks_DragLeave(sender As Object, e As EventArgs) Handles tvServerLinks.DragLeave
        tvServerLinks.DropNode = Nothing
        m_dragNode = Nothing
    End Sub

    Private Sub tvServerLinks_DragDrop(sender As Object, e As DragEventArgs) Handles tvServerLinks.DragDrop
        Dim node As TreeNode = tvServerLinks.DropNode
        tvServerLinks.DropNode = Nothing
        m_dragNode = Nothing
        If node Is Nothing OrElse m_pageContext Is Nothing OrElse m_pageContext.Dragged Is Nothing Then Exit Sub
        ' Once the drag has ended: dropping can open a dialog.
        Dim items As ItemDrag = m_pageContext.Dragged
        Dim key As String = node.Name
        Dim effect As DragDropEffects = e.Effect
        BeginInvoke(New Action(Sub() items.Drop(key, effect)))
    End Sub

#End Region

    ''' <summary>
    ''' The Overview page is the server's home page, so like a Settings section home it shows
    ''' a single "My Server" title instead of a path.
    ''' </summary>
    Private Sub UpdateBreadcrumb(node As TreeNode)
        If node IsNot Nothing AndAlso {"ServerNode", "OverviewNode"}.Contains(node.Name) Then
            ' The overview is the page of the server itself.
            bcPath.SetPath(tvServerLinks.Nodes("ServerNode"))
        Else
            bcPath.SetPath(node)
        End If
    End Sub

    ''' <summary>Clicking a parent in the path, or a page in the menu of a separator, goes to that node.</summary>
    Private Sub bcPath_NodeClicked(sender As Object, e As TreeViewEventArgs) Handles bcPath.NodeClicked
        tvServerLinks.SelectedNode = e.Node
        tvServerLinks.Focus()
    End Sub

    Private Sub SessionHeaderPanel_Paint(sender As Object, e As PaintEventArgs) Handles SessionHeaderPanel.Paint
        ' Hairline under the header bar, like a website's top navigation.
        Using pen As New Pen(Ui.Hairline)
            e.Graphics.DrawLine(pen, 0, SessionHeaderPanel.Height - 1, SessionHeaderPanel.Width, SessionHeaderPanel.Height - 1)
        End Using
    End Sub

    Private Async Sub SignOutItem_Click(sender As Object, e As EventArgs) Handles SignOutToolStripMenuItem.Click, AccountSignOutToolStripMenuItem.Click
        btnAccount.Enabled = False
        Try
            Await SignOutAsync()
        Finally
            btnAccount.Enabled = True
        End Try
        ShowSignIn()
    End Sub

    Private Async Function SignOutAsync() As Task
        Dim session As SdsSession = m_session
        m_session = Nothing
        StopWatching()
        ShowWdsMigration()
        ClosePages()
        SetImageGroupNodes(New ImageGroupDto() {})
        SetDriverGroupNodes(New DriverGroupDto() {})
        If session Is Nothing Then Return
        Await EndSessionAsync(session)
    End Function

    ''' <summary>Ends a session on the server and disposes it, without waiting long on a server that went away.</summary>
    Private Async Function EndSessionAsync(session As SdsSession) As Task
        Using timeout As New Threading.CancellationTokenSource(TimeSpan.FromSeconds(5))
            Try
                Await m_auth.SignOutAsync(session, timeout.Token)
            Catch ex As OperationCanceledException
                Trace.TraceWarning("SDS sign-out timed out.")
            End Try
        End Using
    End Function

    Private Sub ShowSignIn()
        HideLock()
        Text = Loc("Form.Text")
        bcPath.SetPath(Nothing)
        btnAccount.SetAccount(String.Empty)
        btnAccount.Picture = Nothing
        SetStatus(String.Empty)
        MainPanel.Visible = False
        LoginPanel.Visible = True
        LoginPanel.BringToFront()
        AcceptButton = btnSignIn
        UpdateSignInControls()

        UpdatePasswordCue()
        If String.IsNullOrWhiteSpace(tbServerAddress.Text) Then
            ActiveControl = tbServerAddress
        ElseIf rbPasswordSignIn.Checked AndAlso HasSavedPassword(TryGetTypedEndpoint()) Then
            ActiveControl = btnSignIn
        ElseIf rbPasswordSignIn.Checked Then
            ActiveControl = If(String.IsNullOrWhiteSpace(tbUserName.Text), CType(tbUserName, Control), tbPassword)
        Else
            ActiveControl = btnSignIn
        End If
    End Sub

    Private Async Sub MainForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        ' End a password session on the server before closing, so the cookie session does not
        ' linger until Sds:SessionMinutes runs out.
        If m_closingAfterSignOut OrElse m_session Is Nothing Then Exit Sub
        e.Cancel = True
        m_closingAfterSignOut = True
        Enabled = False
        Await SignOutAsync()
        Close()
    End Sub

#End Region

#Region "Live updates and connection"

    ' While a session is open, m_watcher says what changes on the server and whether it can be reached. The open page
    ' and the groups of the tree are then read again, but only if they show what changed, not while the user is in the
    ' middle of something, and never more than a tenth of the time.

    Private m_watcher As ServerWatcher
    Private m_pageStale As Boolean
    Private m_treeStale As Boolean
    Private m_refreshing As Boolean
    Private ReadOnly m_sinceRefresh As Stopwatch = Stopwatch.StartNew()
    Private m_refreshPause As TimeSpan = TimeSpan.Zero
    Private Const MinRefreshPauseMs As Double = 1000
    Private Const MaxRefreshPauseMs As Double = 30000

    Private Enum ConnectionState
        Fine
        Lost
        Restored
        Ended
    End Enum

    Private m_connection As ConnectionState = ConnectionState.Fine

    Private Sub StartWatching()
        StopWatching()
        m_watcher = New ServerWatcher(m_session.Client)
        AddHandler m_watcher.Changed, AddressOf Watcher_Changed
        AddHandler m_watcher.Polled, AddressOf Watcher_Polled
        AddHandler m_watcher.ConnectionLost, AddressOf Watcher_ConnectionLost
        AddHandler m_watcher.ConnectionRestored, AddressOf Watcher_ConnectionRestored
        AddHandler m_watcher.SessionEnded, AddressOf Watcher_SessionEnded
        If m_currentPage IsNot Nothing Then m_watcher.SetPolling(m_currentPage.PollSeconds, m_currentPage.AlwaysPoll)
        m_watcher.Start()
    End Sub

    Private Sub StopWatching()
        If m_watcher IsNot Nothing Then m_watcher.Dispose()
        m_watcher = Nothing
        m_pageStale = False
        m_treeStale = False
        RefreshTimer.Stop()
        ShowConnection(ConnectionState.Fine)
    End Sub

    ''' <summary>A request of a page did not reach the server.</summary>
    Private Sub CheckConnection()
        If m_watcher IsNot Nothing AndAlso Not m_watcher.IsLost Then m_watcher.CheckNow()
    End Sub

    Private Sub Watcher_Changed(topics As ICollection(Of String))
        If m_currentPage IsNot Nothing Then
            Dim shown As String() = m_currentPage.Topics
            If shown.Length > 0 AndAlso (topics Is Nothing OrElse shown.Any(Function(t As String) topics.Contains(t))) Then m_pageStale = True
        End If
        If topics Is Nothing OrElse topics.Contains("imageGroups") OrElse topics.Contains("driverGroups") Then m_treeStale = True
        RefreshWhenPossible()
    End Sub

    Private Sub Watcher_Polled()
        If m_currentPage IsNot Nothing AndAlso m_currentPage.Topics.Length > 0 Then m_pageStale = True
        RefreshWhenPossible()
    End Sub

    Private Sub RefreshWhenPossible()
        If Not m_pageStale AndAlso Not m_treeStale Then Exit Sub
        ' Nobody sees a minimized window: MainForm_Resize goes on when it is opened again.
        If WindowState = FormWindowState.Minimized Then
            RefreshTimer.Stop()
            Exit Sub
        End If
        RefreshTimer.Start()
        RefreshNow()
    End Sub

    Private Sub RefreshTimer_Tick(sender As Object, e As EventArgs) Handles RefreshTimer.Tick
        RefreshWhenPossible()
    End Sub

    Private Sub MainForm_Resize(sender As Object, e As EventArgs) Handles Me.Resize
        If m_watcher IsNot Nothing Then RefreshWhenPossible()
    End Sub

    Private Async Sub RefreshNow()
        If m_refreshing OrElse m_watcher Is Nothing OrElse m_watcher.IsLost OrElse m_sinceRefresh.Elapsed < m_refreshPause Then Exit Sub
        If Not IsMainScreenIdle() OrElse Control.MouseButtons <> MouseButtons.None Then Exit Sub
        Dim page As SdsPage = m_currentPage
        If page IsNot Nothing AndAlso Not page.CanRefresh Then Exit Sub

        m_refreshing = True
        RefreshTimer.Stop()
        Dim took As Stopwatch = Stopwatch.StartNew()
        Try
            If m_pageStale AndAlso page IsNot Nothing Then
                m_pageStale = False
                Await page.RefreshAsync()
            End If
            If m_treeStale Then
                m_treeStale = False
                Await LoadGroupNodesAsync()
            End If
        Finally
            m_refreshing = False
            m_refreshPause = TimeSpan.FromMilliseconds(Math.Min(MaxRefreshPauseMs, Math.Max(MinRefreshPauseMs, took.Elapsed.TotalMilliseconds * 10)))
            m_sinceRefresh.Restart()
            If m_watcher IsNot Nothing AndAlso (m_pageStale OrElse m_treeStale) Then RefreshTimer.Start()
        End Try
    End Sub

    Private Sub Watcher_ConnectionLost()
        If m_connection <> ConnectionState.Lost Then ShowConnection(ConnectionState.Lost)
        btnConnection.Enabled = True
    End Sub

    Private Sub Watcher_ConnectionRestored()
        ShowConnection(ConnectionState.Restored)
        Watcher_Changed(Nothing)
    End Sub

    Private Sub Watcher_SessionEnded()
        ShowConnection(ConnectionState.Ended)
    End Sub

    ''' <summary>The bar over the page that says that the connection was lost. That it is back shows for a moment only.</summary>
    Private Sub ShowConnection(state As ConnectionState)
        m_connection = state
        ConnectionBarTimer.Stop()
        Dim host As String = If(m_session Is Nothing, String.Empty, m_session.Endpoint.Host)
        Select Case state
            Case ConnectionState.Lost
                lblConnection.Text = Loc.Format("ConnectionLost.Message", host, DateTime.Now.ToShortTimeString())
                btnConnection.Text = Loc("TryNow.Label")
            Case ConnectionState.Restored
                lblConnection.Text = Loc.Format("ConnectionRestored.Message", host)
                ConnectionBarTimer.Start()
            Case ConnectionState.Ended
                lblConnection.Text = Loc.Format("SessionEnded.Message", host)
                btnConnection.Text = Loc("SignInAgain.Label")
        End Select
        btnConnection.Enabled = True
        btnConnection.Visible = state = ConnectionState.Lost OrElse state = ConnectionState.Ended
        ColorConnectionBar()
        pnlConnection.Visible = state <> ConnectionState.Fine
    End Sub

    Private Sub ColorConnectionBar()
        pnlConnection.BackColor = ThemedControlHelper.BlendColors(Ui.Window, If(m_connection = ConnectionState.Restored, Ui.Good, Ui.Warn), 0.2)
        lblConnection.BackColor = pnlConnection.BackColor
        lblConnection.ForeColor = Ui.Foreground
    End Sub

    Private Sub ConnectionBarTimer_Tick(sender As Object, e As EventArgs) Handles ConnectionBarTimer.Tick
        ShowConnection(ConnectionState.Fine)
    End Sub

    Private Sub btnConnection_Click(sender As Object, e As EventArgs) Handles btnConnection.Click
        If m_connection = ConnectionState.Ended Then
            SignOutItem_Click(sender, e)
        ElseIf m_watcher IsNot Nothing Then
            ' On again when the attempt fails
            btnConnection.Enabled = False
            m_watcher.CheckNow()
        End If
    End Sub

#End Region

#Region "Idle lock"

    ' Like a locked workstation: after IdleLockMinutes without input while the main screen sits
    ' idle, the connection is hidden behind a lock screen until the same account signs in again.
    ' The session and its pages stay open; the unlock replaces the session with the new one.

    Private Const WM_KEYDOWN As Integer = &H100
    Private Const WM_SYSKEYDOWN As Integer = &H104
    Private Const WM_MOUSEMOVE As Integer = &H200
    Private Const WM_LBUTTONDOWN As Integer = &H201
    Private Const WM_RBUTTONDOWN As Integer = &H204
    Private Const WM_MBUTTONDOWN As Integer = &H207
    Private Const WM_MOUSEWHEEL As Integer = &H20A
    Private Const WM_XBUTTONDOWN As Integer = &H20B
    Private Const WM_MOUSEHWHEEL As Integer = &H20E
    Private Const WM_NCMOUSEMOVE As Integer = &HA0
    Private Const WM_NCLBUTTONDOWN As Integer = &HA1

    <Runtime.InteropServices.DllImport("user32.dll")>
    Private Shared Function IsWindowEnabled(hWnd As IntPtr) As Boolean
    End Function

    ''' <summary>Notes keyboard and mouse input in any window of the program. Never consumes the message.</summary>
    Private Function PreFilterMessage(ByRef m As Message) As Boolean Implements IMessageFilter.PreFilterMessage
        Select Case m.Msg
            Case WM_MOUSEMOVE, WM_NCMOUSEMOVE
                ' Windows also sends a mouse move when a window appears under a still pointer.
                Dim position As Point = Cursor.Position
                If position <> m_lastMousePosition Then
                    m_lastMousePosition = position
                    m_idle.Restart()
                End If
            Case WM_KEYDOWN, WM_SYSKEYDOWN, WM_LBUTTONDOWN, WM_RBUTTONDOWN, WM_MBUTTONDOWN,
                 WM_MOUSEWHEEL, WM_MOUSEHWHEEL, WM_XBUTTONDOWN, WM_NCLBUTTONDOWN
                m_idle.Restart()
        End Select
        Return False
    End Function

    Private Sub IdleTimer_Tick(sender As Object, e As EventArgs) Handles IdleTimer.Tick
        Dim minutes As Integer = m_preferences.IdleLockMinutes
        If minutes <= 0 OrElse m_idle.Elapsed < TimeSpan.FromMinutes(minutes) Then Exit Sub
        If Not IsMainScreenIdle() Then
            ' A dialog is open (an import, a job in progress...): that is not sitting idle.
            m_idle.Restart()
            Exit Sub
        End If
        LockSession()
    End Sub

    ''' <summary>The keyboard shortcuts of the page that is open, wherever the focus is.</summary>
    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        If m_currentPage IsNot Nothing AndAlso IsMainScreenIdle() AndAlso m_currentPage.RunShortcut(keyData) Then Return True
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    ''' <summary>True while a session is open on the main screen and no dialog or sign-in work is under way.</summary>
    Private Function IsMainScreenIdle() As Boolean
        If m_session Is Nothing OrElse m_locked OrElse m_busy OrElse m_closingAfterSignOut Then Return False
        If Not MainPanel.Visible OrElse Not IsHandleCreated Then Return False
        ' A modal dialog, ours or a Windows one (file picker, Windows Security), disables the window.
        If Not IsWindowEnabled(Handle) Then Return False
        For Each form As Form In Application.OpenForms
            If form IsNot Me AndAlso form.Visible AndAlso form.Modal Then Return False
        Next
        Return True
    End Function

    Private Sub LockSession()
        m_locked = True
        AccountContextMenuStrip.Close()
        For Each item As ToolStripItem In MenuStrip1.Items
            Dim menuItem As ToolStripMenuItem = TryCast(item, ToolStripMenuItem)
            If menuItem IsNot Nothing Then menuItem.HideDropDown()
        Next
        ' No refreshing behind the lock screen; the page reloads when it is unlocked.
        If m_currentPage IsNot Nothing Then m_currentPage.OnDeactivated()
        StopWatching()

        Dim oldAvatar As Image = pbLockAvatar.Image
        pbLockAvatar.Image = btnAccount.RenderAvatar(pbLockAvatar.Width)
        If oldAvatar IsNot Nothing Then oldAvatar.Dispose()
        lblLockAccount.Text = m_session.Account.Name
        lblLockDetails.Text = Loc.Format("Server2.Label", Ui.DescribeValue("Role", m_session.Role.ToString()), m_session.Endpoint.Host)
        lblLockHint.Text = Loc("YourCurrentSessionHasBeen.Message")
        lblLockPassword.Visible = m_unlockWithPassword
        tbLockPassword.Visible = m_unlockWithPassword
        tbLockPassword.Clear()
        SetLockStatus(String.Empty)
        SetCueBanner(tbLockPassword, If(CanUnlockWithHello(), Loc("SavedLeaveEmptyUseWindows.Message"), String.Empty))

        MenuStrip1.Enabled = False
        MainPanel.Visible = False
        LockPanel.Visible = True

        LockCardPanel.Visible = False
        ScreensaverHintsPanel.Visible = True

        LockPanel.BringToFront()
        AcceptButton = btnUnlock
        Text = Loc.Format("DISMToolsSystemDeploymentServicesManager.Message", m_session.Endpoint.Host)
        UpdateLockControls()
        ActiveControl = If(m_unlockWithPassword, CType(tbLockPassword, Control), btnUnlock)
        LockCardTimer.Start()
    End Sub

    ''' <summary>Every 15 seconds while locked, like a screensaver: puts the card somewhere else on the lock screen, fully inside it.</summary>
    Private Sub LockCardTimer_Tick(sender As Object, e As EventArgs) Handles LockCardTimer.Tick
        If Not m_locked OrElse m_busy Then Exit Sub
        Dim area As Rectangle = LockPanel.ClientRectangle
        Dim maxX As Integer = Math.Max(0, area.Width - ScreensaverHintsPanel.Width)
        Dim maxY As Integer = Math.Max(0, area.Height - ScreensaverHintsPanel.Height)
        ScreensaverHintsPanel.Location = New Point(m_random.Next(maxX + 1), m_random.Next(maxY + 1))
    End Sub

    ''' <summary>Takes the lock screen away. The caller shows the main or the sign-in screen.</summary>
    Private Sub HideLock()
        If Not m_locked Then Exit Sub
        m_locked = False
        LockCardTimer.Stop()
        LockPanel.Visible = False
        MenuStrip1.Enabled = True
        tbLockPassword.Clear()
        AcceptButton = Nothing
        Dim avatar As Image = pbLockAvatar.Image
        pbLockAvatar.Image = Nothing
        If avatar IsNot Nothing Then avatar.Dispose()
        m_idle.Restart()
    End Sub

    Private Sub SetLockStatus(message As String)
        lblLockStatus.Text = message
    End Sub

    Private Sub UpdateLockControls()
        tbLockPassword.Enabled = Not m_busy
        btnUnlock.Enabled = Not m_busy
        btnLockSignOut.Enabled = Not m_busy
        btnUnlock.Text = If(m_busy, Loc("Unlocking.Message"), Loc("btnUnlock.Text"))
        UseWaitCursor = m_busy
    End Sub

    ''' <summary>Password sign-in with the password of the locked account saved with Windows Hello.</summary>
    Private Function CanUnlockWithHello() As Boolean
        If Not m_unlockWithPassword OrElse m_session Is Nothing OrElse Not m_preferences.RememberWithHello OrElse Not HelloCredentialStore.IsAvailable Then Return False
        Return String.Equals(HelloCredentialStore.GetSavedAccount(m_session.Endpoint), m_unlockUserName, StringComparison.OrdinalIgnoreCase)
    End Function

    Private Async Sub btnUnlock_Click(sender As Object, e As EventArgs) Handles btnUnlock.Click
        If m_busy OrElse Not m_locked OrElse m_session Is Nothing Then Exit Sub
        SetLockStatus(String.Empty)
        If m_unlockWithPassword AndAlso tbLockPassword.TextLength = 0 AndAlso Not CanUnlockWithHello() Then
            SetLockStatus(Loc("EnterPassword.Message"))
            tbLockPassword.Focus()
            Exit Sub
        End If

        Dim session As SdsSession = Nothing
        m_busy = True
        UpdateLockControls()
        Try
            session = Await ReauthenticateAsync()
        Finally
            m_busy = False
            UpdateLockControls()
        End Try
        If session Is Nothing OrElse Not m_locked OrElse m_session Is Nothing Then
            If session IsNot Nothing Then Await EndSessionAsync(session)
            Exit Sub
        End If

        ' The server signed in whoever's credentials were given: only the locked account may go on.
        If Not String.Equals(session.Account.Name, m_session.Account.Name, StringComparison.OrdinalIgnoreCase) Then
            Dim other As String = session.Account.Name
            Await EndSessionAsync(session)
            SetLockStatus(Loc.Format("CannotUnlockConnectionSignedAs.Message", other, m_session.Account.Name))
            If m_unlockWithPassword Then
                tbLockPassword.SelectAll()
                tbLockPassword.Focus()
            End If
            Exit Sub
        End If

        Dim oldSession As SdsSession = m_session
        HideLock()
        If session.IsAdmin <> oldSession.IsAdmin Then
            ' The role changed while locked: the pages show other actions, so open them again.
            ClosePages()
            OnSignedIn(session)
        Else
            m_session = session
            m_pageContext.Api = New SdsApi(session.Client)
            Text = Loc.Format("DISMToolsSystemDeploymentServicesManager.Label", session.Endpoint.Host)
            MainPanel.Visible = True
            MainPanel.BringToFront()
            StartWatching()
            If m_currentPage IsNot Nothing Then
                m_currentPage.OnActivated()
                ActiveControl = m_currentPage
                Await m_currentPage.ReloadAsync()
            End If
        End If
        ' The old session may have expired while locked; ending it is best effort.
        Await EndSessionAsync(oldSession)
    End Sub

    ''' <summary>
    ''' Signs in again the way the locked session was signed in: with the password (typed, or saved
    ''' with Windows Hello), or for Windows sign-in with the account's credentials in the Windows
    ''' Security dialog, which asks again while the server refuses them. Returns Nothing, with the
    ''' reason on the lock screen, when it fails or is cancelled.
    ''' </summary>
    Private Async Function ReauthenticateAsync() As Task(Of SdsSession)
        Dim endpoint As SdsServerEndpoint = m_session.Endpoint
        If m_unlockWithPassword Then
            Dim password As String = tbLockPassword.Text
            Dim usedSavedPassword As Boolean = False
            If password.Length = 0 Then
                Try
                    Dim saved As Net.NetworkCredential = HelloCredentialStore.Unlock(Me, endpoint)
                    If saved Is Nothing Then
                        SetLockStatus(Loc("EnterPassword.Message"))
                        Return Nothing
                    End If
                    password = saved.Password
                    usedSavedPassword = True
                Catch ex As OperationCanceledException
                    SetLockStatus(Loc("WindowsHelloWasCancelledTry.Message"))
                    Return Nothing
                Catch ex As WindowsHelloException
                    Trace.TraceWarning("Saved password for {0} not usable: {1}", endpoint.Host, ex.Message)
                    HelloCredentialStore.Forget(endpoint)
                    SetCueBanner(tbLockPassword, String.Empty)
                    SetLockStatus(Loc("PasswordSavedWindowsHelloCould.Message"))
                    Return Nothing
                End Try
            End If
            Try
                Return Await m_auth.SignInWithPasswordAsync(endpoint, m_unlockUserName, password)
            Catch ex As SdsApiException When ex.StatusCode = Net.HttpStatusCode.Unauthorized
                If usedSavedPassword Then
                    HelloCredentialStore.Forget(endpoint)
                    SetCueBanner(tbLockPassword, String.Empty)
                    SetLockStatus(Loc("PasswordSavedWindowsHelloNo.Message"))
                Else
                    SetLockStatus(Loc("WrongPasswordAccountCannotSign.Message"))
                End If
                tbLockPassword.SelectAll()
                tbLockPassword.Focus()
            Catch ex As SdsApiException
                SetLockStatus(ex.Message)
            End Try
            Return Nothing
        End If

        Dim rejected As Boolean = False
        Do
            Dim credential As Net.NetworkCredential
            Try
                credential = WindowsCredentialPrompt.Prompt(Me, endpoint.Host, m_unlockUserName, rejected)
            Catch ex As NotSupportedException
                SetLockStatus(ex.Message)
                Return Nothing
            Catch ex As Win32Exception
                SetLockStatus(Loc.Format("WindowsSecurityDialogCouldNot.Message", ex.Message))
                Return Nothing
            End Try
            If credential Is Nothing Then
                SetLockStatus(Loc("UnlockCancelled.Message"))
                Return Nothing
            End If
            Try
                Return Await m_auth.SignInAsWindowsUserAsync(endpoint, credential)
            Catch ex As SdsApiException When ex.StatusCode = Net.HttpStatusCode.Unauthorized
                ' Ask again, as Windows does: the account filled in and "incorrect" shown.
                rejected = True
            Catch ex As SdsApiException
                SetLockStatus(ex.Message)
                Return Nothing
            End Try
        Loop
    End Function

    Private Sub btnBeginUnlock_Click(sender As Object, e As EventArgs) Handles btnBeginUnlock.Click
        ScreensaverHintsPanel.Visible = False
        LockCardPanel.Visible = True

        tbLockPassword.Text = ""
    End Sub

    Private Sub btnCancelUnlock_Click(sender As Object, e As EventArgs) Handles btnCancelUnlock.Click
        ScreensaverHintsPanel.Visible = True
        LockCardPanel.Visible = False

        tbLockPassword.Text = ""
    End Sub

    Private Async Sub btnLockSignOut_Click(sender As Object, e As EventArgs) Handles btnLockSignOut.Click
        If m_busy Then Exit Sub
        m_busy = True
        UpdateLockControls()
        Try
            Await SignOutAsync()
        Finally
            m_busy = False
            UpdateLockControls()
        End Try
        ShowSignIn()
    End Sub

#End Region

#Region "Pages"

    ' The tree mirrors the web console menu (Server, Images, Drivers, Clients, Tools). Each leaf
    ' is a page; its node name is the page key.
    ' A section without a key puts its pages directly under the server node. Page entries are
    ' {key, text} pairs. "Image groups" is a page of its own whose children are the groups, one
    ' node and page per group (see SetGroupNodes). "Driver groups" has a node per driver group
    ' the same way.
    Private NotInheritable Class NavigationSection
        Public Key As String
        Public Text As String
        Public Pages As String()()
    End Class

    Private Shared Function GetNavigationSections() As NavigationSection()
        Return {
            New NavigationSection With {.Pages = {New String() {"OverviewNode", Loc("OverviewToolStripMenuItem.Text")}, New String() {"SettingsNode", Loc("Settings.Label")}, New String() {"JobsNode", Loc("JobsToolStripMenuItem.Text")}, New String() {"MulticastNode", Loc("Multicast.Label")}}},
            New NavigationSection With {.Key = "DriversNode", .Text = Loc("Drivers.Label"), .Pages = {New String() {"DriverPackagesNode", Loc("DriverPackagesToolStripMenuItem.Text")}, New String() {"DriverGroupsNode", Loc("DriverGroupsToolStripMenuItem.Text")}}},
            New NavigationSection With {.Key = "ClientsNode", .Text = Loc("Clients.Label"), .Pages = {New String() {"ComputersNode", Loc("ComputersToolStripMenuItem.Text")}, New String() {"PendingNode", Loc("PendingDevicesToolStripMenuItem.Text")}, New String() {"ClientLogsNode", Loc("ClientLogsToolStripMenuItem.Text")}}}
        }
    End Function

    Private Const SectionTag As String = "Section"

    Private Shared Function IsSection(node As TreeNode) As Boolean
        Return SectionTag.Equals(node.Tag)
    End Function

    Private Shared Function CreatePage(key As String, context As PageContext) As SdsPage
        If key.StartsWith(PageContext.ImageGroupKeyPrefix, StringComparison.Ordinal) Then
            Return New ImagesPage(context, key.Substring(PageContext.ImageGroupKeyPrefix.Length))
        End If
        If key.StartsWith(PageContext.DriverGroupKeyPrefix, StringComparison.Ordinal) Then
            Return New DriverGroupPage(context, key.Substring(PageContext.DriverGroupKeyPrefix.Length))
        End If
        Select Case key
            Case "OverviewNode" : Return New OverviewPage(context)
            Case "SettingsNode" : Return New SettingsPage(context)
            Case "JobsNode" : Return New JobsPage(context)
            Case "MulticastNode" : Return New MulticastPage(context)
            Case "ImageGroupsNode" : Return New ImageGroupsPage(context)
            Case "DriverPackagesNode" : Return New DriversPage(context)
            Case "DriverGroupsNode" : Return New DriverGroupsPage(context)
            Case "ComputersNode" : Return New ComputersPage(context)
            Case "PendingNode" : Return New PendingDevicesPage(context)
            Case "ClientLogsNode" : Return New ClientLogsPage(context)
            Case Else : Return Nothing
        End Select
    End Function

    ''' <summary>Fills the tree under "SDS Server" with the sections and pages.</summary>
    Private Sub BuildNavigation()
        Dim server As TreeNode = tvServerLinks.Nodes("ServerNode")
        server.Nodes.Clear()
        tvServerLinks.ShowNodeToolTips = True
        Dim sectionFont As New Font(tvServerLinks.Font, FontStyle.Bold)
        For Each section As NavigationSection In GetNavigationSections()
            Dim parent As TreeNode = server
            If section.Key IsNot Nothing Then
                parent = server.Nodes.Add(section.Key, section.Text)
                parent.NodeFont = sectionFont
                parent.Tag = SectionTag
            End If
            For Each page As String() In section.Pages
                parent.Nodes.Add(page(0), page(1))
            Next
            ' The image groups follow the server pages, before the Drivers section.
            If section.Key Is Nothing Then
                server.Nodes.Add("ImageGroupsNode", Loc("InstallImages.Label")).NodeFont = sectionFont
            End If
        Next
        server.ExpandAll()
    End Sub

    ''' <summary>Fills the image group and driver group nodes in the background after sign-in.</summary>
    Private Async Sub LoadGroupNodes()
        Await LoadGroupNodesAsync()
    End Sub

    Private Async Function LoadGroupNodesAsync() As Task
        Dim context As PageContext = m_pageContext
        If context Is Nothing Then Return
        Try
            Dim imageGroups As Task(Of List(Of ImageGroupDto)) = context.Api.GetImageGroupsAsync()
            Dim driverGroups As Task(Of List(Of DriverGroupDto)) = context.Api.GetDriverGroupsAsync()
            Dim images As List(Of ImageGroupDto) = Await imageGroups
            Dim drivers As List(Of DriverGroupDto) = Await driverGroups
            If context IsNot m_pageContext Then Return
            SetImageGroupNodes(images)
            SetDriverGroupNodes(drivers)
        Catch ex As Exception
            Trace.TraceWarning("Could not list the image and driver groups: {0}", ex.Message)
        End Try
    End Function

    ''' <summary>One node under "Image groups" per image group, each opening that group's images.</summary>
    Private Sub SetImageGroupNodes(groups As IList(Of ImageGroupDto))
        SetGroupNodes("ImageGroupsNode",
                      groups.Select(Function(g) g.Name).ToList(),
                      groups.Select(Function(g) PageContext.ImageGroupKey(g.Name)).ToList(),
                      groups.Select(Function(g) Loc.Format("ImageS.Label", g.ImageCount, If(String.IsNullOrEmpty(g.Description), "", ". " & g.Description))).ToList())
    End Sub

    ''' <summary>One node under "Driver groups" per driver group, each opening that group's packages.</summary>
    Private Sub SetDriverGroupNodes(groups As IList(Of DriverGroupDto))
        SetGroupNodes("DriverGroupsNode",
                      groups.Select(Function(g) g.Name).ToList(),
                      groups.Select(Function(g) PageContext.DriverGroupKey(g.Name)).ToList(),
                      groups.Select(Function(g) Loc.Format("PackageS.Label", g.PackageCount, If(g.Enabled, Loc("Enabled.Label"), Loc("Disabled.Label")), If(String.IsNullOrEmpty(g.Description), "", ". " & g.Description))).ToList())
    End Sub

    ''' <summary>
    ''' Makes the children of a group list node match the groups, in the server's order. The
    ''' page of a group that went away (deleted or renamed) is closed; if it was open, the
    ''' group list is shown instead.
    ''' </summary>
    Private Sub SetGroupNodes(parentKey As String, texts As IList(Of String), keys As IList(Of String), toolTips As IList(Of String))
        Dim found As TreeNode() = tvServerLinks.Nodes.Find(parentKey, True)
        If found.Length = 0 Then Exit Sub
        Dim parent As TreeNode = found(0)
        ' The list is set again each time a group changes on the server: what the user closed stays closed, and
        ' the path is left alone while no name changes.
        Dim wasEmpty As Boolean = parent.Nodes.Count = 0
        Dim renamed As Boolean = False

        For Each node As TreeNode In parent.Nodes.Cast(Of TreeNode)().ToList()
            If Not keys.Contains(node.Name, StringComparer.Ordinal) Then
                Dim wasSelected As Boolean = node Is tvServerLinks.SelectedNode
                ClosePage(node.Name)
                node.Remove()
                renamed = True
                If wasSelected Then tvServerLinks.SelectedNode = parent
            End If
        Next

        For i As Integer = 0 To keys.Count - 1
            Dim key As String = keys(i)
            Dim node As TreeNode = parent.Nodes.Cast(Of TreeNode)().FirstOrDefault(Function(n) n.Name = key)
            If node Is Nothing Then
                node = New TreeNode(texts(i)) With {.Name = key}
                parent.Nodes.Insert(i, node)
                renamed = True
            ElseIf node.Index <> i Then
                node.Remove()
                parent.Nodes.Insert(i, node)
            End If
            If node.Text <> texts(i) Then node.Text = texts(i)
            If node.ToolTipText <> toolTips(i) Then node.ToolTipText = toolTips(i)
        Next
        If wasEmpty Then parent.Expand()
        ' A renamed group, or the first group under the selected node, changes the path shown.
        If renamed AndAlso tvServerLinks.SelectedNode IsNot Nothing Then UpdateBreadcrumb(tvServerLinks.SelectedNode)
    End Sub

    ''' <summary>
    ''' Commands that need a session are disabled while signed out. Exit, About, the color mode and the language stay enabled.
    ''' </summary>
    Private Sub MainMenuItem_DropDownOpening(sender As Object, e As EventArgs) Handles SessionToolStripMenuItem.DropDownOpening,
            ImagesToolStripMenuItem.DropDownOpening, ComputersToolStripMenuItem.DropDownOpening,
            ToolsToolStripMenuItem.DropDownOpening, HelpToolStripMenuItem.DropDownOpening
        For Each child As ToolStripMenuItem In DirectCast(sender, ToolStripMenuItem).DropDownItems.OfType(Of ToolStripMenuItem)()
            If child IsNot ExitToolStripMenuItem AndAlso child IsNot AboutToolStripMenuItem AndAlso child IsNot ColorModeToolStripMenuItem AndAlso child IsNot LanguageToolStripMenuItem Then
                child.Enabled = m_session IsNot Nothing
            End If
        Next
        If sender Is ToolsToolStripMenuItem Then ShowWdsMigration()
    End Sub

    ''' <summary>
    ''' The WDS migration is only offered while WDS runs on the SDS server machine, wherever SDS
    ''' Manager runs. The menu shows the last known answer and is corrected when the new one comes.
    ''' </summary>
    Private Async Sub ShowWdsMigration()
        Dim session As SdsSession = m_session
        If session Is Nothing Then
            SetWdsMigrationVisible(False)
            Exit Sub
        End If
        Dim running As Boolean = False
        Try
            Dim status As WdsStatus = Await New SdsApi(session.Client).GetWdsStatusAsync()
            running = status IsNot Nothing AndAlso status.Running
        Catch ex As Exception
            ' Not worth a message: the command stays hidden until the server answers.
            Trace.TraceWarning("The WDS status could not be read: " & ex.Message)
        End Try
        If session Is m_session AndAlso Not IsDisposed Then SetWdsMigrationVisible(running)
    End Sub

    Private Sub SetWdsMigrationVisible(value As Boolean)
        MigrateDataFromWDSServerToolStripMenuItem.Visible = value
        ToolStripSeparator6.Visible = value
    End Sub

    Private Async Sub MigrateDataFromWDSServerToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MigrateDataFromWDSServerToolStripMenuItem.Click
        If m_session Is Nothing Then Exit Sub
        Dim migrated As Boolean
        Using wizard As New Dialogs.WdsMigrationWizard(m_pageContext.Api, m_session.Endpoint.Host, m_session.IsAdmin)
            migrated = wizard.ShowDialog(Me) = DialogResult.OK
        End Using
        If Not migrated Then Exit Sub
        LoadGroupNodes()
        If m_currentPage IsNot Nothing Then Await m_currentPage.ReloadAsync()
    End Sub

    ''' <summary>Menu items that open a page carry the tree node name of that page in their Tag.</summary>
    Private Sub NavigationMenuItem_Click(sender As Object, e As EventArgs) Handles OverviewToolStripMenuItem.Click,
            ImageGroupsToolStripMenuItem.Click, DriverPackagesToolStripMenuItem.Click, DriverGroupsToolStripMenuItem.Click,
            MulticastTransmissionsToolStripMenuItem.Click, JobsToolStripMenuItem.Click,
            KnownComputersToolStripMenuItem.Click, PendingDevicesToolStripMenuItem.Click, ClientLogsToolStripMenuItem.Click,
            ServerSettingsToolStripMenuItem.Click
        NavigateTo(CStr(DirectCast(sender, ToolStripMenuItem).Tag))
        ' So the keyboard works on the list right away.
        If m_currentPage IsNot Nothing Then m_currentPage.FocusList()
    End Sub

    Private Async Sub RefreshToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RefreshToolStripMenuItem.Click
        If m_currentPage IsNot Nothing Then Await m_currentPage.ReloadAsync()
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Close()
    End Sub

    Private Sub ColorModeMenuItem_Click(sender As Object, e As EventArgs) Handles UseSystemSettingToolStripMenuItem.Click,
            LightToolStripMenuItem.Click, DarkToolStripMenuItem.Click
        m_preferences.ColorMode = ColorModeOf(DirectCast(sender, ToolStripMenuItem))
        m_preferences.Save()
        UpdateColorModeChecks()
        ApplyTheme()
    End Sub

    Private Function ColorModeOf(item As ToolStripMenuItem) As ThemeHelper.ColorMode
        If item Is LightToolStripMenuItem Then Return ThemeHelper.ColorMode.Light
        If item Is DarkToolStripMenuItem Then Return ThemeHelper.ColorMode.Dark
        Return ThemeHelper.ColorMode.System
    End Function

    Private Sub UpdateColorModeChecks()
        For Each item As ToolStripMenuItem In ColorModeToolStripMenuItem.DropDownItems.OfType(Of ToolStripMenuItem)()
            item.Checked = ColorModeOf(item) = m_preferences.ColorMode
        Next
    End Sub

    ''' <summary>One entry per file in the language folder, by the name the file gives its language. The first entry follows Windows.</summary>
    Private Sub FillLanguageMenu()
        For Each old As ToolStripItem In LanguageToolStripMenuItem.DropDownItems.Cast(Of ToolStripItem)().ToList()
            old.Dispose()
        Next
        LanguageToolStripMenuItem.DropDownItems.Clear()
        LanguageToolStripMenuItem.DropDownItems.Add(New ToolStripMenuItem(Loc("UseSystemSettingToolStripMenuItem.Text"), Nothing, AddressOf LanguageMenuItem_Click) With {.Tag = String.Empty})
        LanguageToolStripMenuItem.DropDownItems.Add(New ToolStripSeparator())
        For Each language As LocalizationLanguageInfo In LocalizationService.GetAvailableLanguages()
            LanguageToolStripMenuItem.DropDownItems.Add(New ToolStripMenuItem(language.Name, Nothing, AddressOf LanguageMenuItem_Click) With {.Tag = language.Code})
        Next
        UpdateLanguageChecks()
    End Sub

    Private Sub UpdateLanguageChecks()
        For Each item As ToolStripMenuItem In LanguageToolStripMenuItem.DropDownItems.OfType(Of ToolStripMenuItem)()
            item.Checked = String.Equals(CStr(item.Tag), m_preferences.LanguageCode, StringComparison.OrdinalIgnoreCase)
        Next
    End Sub

    Private Sub LanguageMenuItem_Click(sender As Object, e As EventArgs)
        Dim code As String = CStr(DirectCast(sender, ToolStripMenuItem).Tag)
        Dim problem As String = String.Empty
        If code.Length > 0 AndAlso Not LocalizationService.ValidateLanguage(code, problem) Then
            ThemedMessageBox.Show(Me, problem, LanguageToolStripMenuItem.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        m_preferences.LanguageCode = code
        m_preferences.Save()
        If code.Length > 0 Then
            LocalizationService.SetLanguageByCultureCode(code)
        Else
            LocalizationService.SetLanguageToWindows()
        End If
        ' The menu that was clicked is filled again: let it close first
        BeginInvoke(New Action(AddressOf ApplyLanguage))
    End Sub

    ''' <summary>
    ''' Shows the window in the language that was just chosen. The pages take their texts when they are created, so the open ones
    ''' are closed and the current one is opened again.
    ''' </summary>
    Private Sub ApplyLanguage()
        LocalizeControls()
        FillLanguageMenu()
        UpdateSignInControls()
        UpdatePasswordCue()
        SetStatus(String.Empty)

        For Each key As String In m_pages.Keys.ToList()
            ClosePage(key)
        Next
        tvServerLinks.Nodes.Find("ImageGroupsNode", True)(0).Text = Loc("InstallImages.Label")
        For Each section As NavigationSection In GetNavigationSections()
            If section.Key IsNot Nothing Then tvServerLinks.Nodes.Find(section.Key, True)(0).Text = section.Text
            For Each page As String() In section.Pages
                tvServerLinks.Nodes.Find(page(0), True)(0).Text = page(1)
            Next
        Next
        RemeasureNodeText(tvServerLinks.Nodes)
        If tvServerLinks.SelectedNode IsNot Nothing Then UpdateBreadcrumb(tvServerLinks.SelectedNode)

        If m_session Is Nothing Then Exit Sub
        ShowSessionTexts(m_session)
        ShowPage(tvServerLinks.SelectedNode)
        LoadGroupNodes()
    End Sub

    Private Sub OpenApiDocumentToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles OpenApiDocumentToolStripMenuItem.Click
        If m_session IsNot Nothing Then Process.Start(New Uri(m_session.Endpoint.BaseUri, "openapi/v1.json").ToString())
    End Sub

    Private Sub AboutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AboutToolStripMenuItem.Click
        Using dialog As New Dialogs.AboutDialog()
            dialog.ShowDialog(Me)
        End Using
    End Sub

    ''' <summary>Selects a page in the tree, which shows it.</summary>
    Private Sub NavigateTo(key As String)
        Dim found As TreeNode() = tvServerLinks.Nodes.Find(key, True)
        If found.Length > 0 Then tvServerLinks.SelectedNode = found(0)
    End Sub

    ''' <summary>
    ''' Sets the theme from the saved color mode and colors the window, its menus and every open page, as DISMTools
    ''' does in ChangePrgColors. Dialogs color themselves when they are created
    ''' </summary>
    Private Sub ApplyTheme()
        ThemeHelper.ApplyColorMode(m_preferences.ColorMode)
        ThemeHelper.ApplyColors(Me)
        ThemeHelper.ApplyToolStripColors(AccountContextMenuStrip)
        AccountRoleToolStripLabel.ForeColor = Ui.Muted
        AccountServerToolStripLabel.ForeColor = Ui.Muted
        lblLockHint.ForeColor = Ui.Muted
        lblLockDetails.ForeColor = Ui.Muted
        ColorConnectionBar()
        ' Pages that are open but not shown are not in the window
        For Each page As SdsPage In m_pages.Values
            If page IsNot m_currentPage Then ThemeHelper.ApplyColors(page)
        Next
        SessionHeaderPanel.Invalidate()
    End Sub

    ''' <summary>
    ''' Follows the accent color of Windows and, while the color mode is "Use system setting", its app color mode.
    ''' </summary>
    Private Sub SystemEvents_UserPreferenceChanged(sender As Object, e As Microsoft.Win32.UserPreferenceChangedEventArgs)
        If e.Category <> Microsoft.Win32.UserPreferenceCategory.General AndAlso e.Category <> Microsoft.Win32.UserPreferenceCategory.Color Then Exit Sub
        Dim modeChanged As Boolean = m_preferences.ColorMode = ThemeHelper.ColorMode.System AndAlso
                                     (ThemeHelper.CurrentTheme Is Nothing OrElse ThemeHelper.CurrentTheme.IsDark <> ThemeHelper.IsSystemDark())
        If Not modeChanged AndAlso Not ThemeHelper.HasSystemAccentChanged() Then Exit Sub
        If InvokeRequired Then
            BeginInvoke(New Action(AddressOf ApplyTheme))
        Else
            ApplyTheme()
        End If
    End Sub

    Private Sub MainForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        RemoveHandler Microsoft.Win32.SystemEvents.UserPreferenceChanged, AddressOf SystemEvents_UserPreferenceChanged
        Application.RemoveMessageFilter(Me)
    End Sub

    ''' <summary>Shows the page of a tree node (Overview for the server node), loading its data.</summary>
    Private Async Sub ShowPage(node As TreeNode)
        If node Is Nothing OrElse m_pageContext Is Nothing Then Exit Sub
        Dim key As String = If(node.Name = "ServerNode", "OverviewNode", node.Name)

        Dim page As SdsPage = Nothing
        If Not m_pages.TryGetValue(key, page) Then
            Try
                page = CreatePage(key, m_pageContext)
            Catch ex As Exception
                Trace.TraceError("Could not open page {0}: {1}", key, ex)
                ThemedMessageBox.Show(Me, Loc.Format("PageCouldNotOpened.Message", node.Text, Environment.NewLine, ex.Message),
                                Loc("PageError.Label"), MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End Try
            If page Is Nothing Then Exit Sub
            ' Color the page before it is shown: added with its designer (light) colors, it would flash white
            ThemeHelper.ApplyColors(page)
            m_pages(key) = page
        End If
        If page Is m_currentPage Then Exit Sub

        ' Swap the pages with drawing suspended, so no half-laid-out (or uncolored) frame reaches the screen
        SetRedraw(pnlServerDashboard, False)
        Try
            If m_currentPage IsNot Nothing Then
                m_currentPage.OnDeactivated()
                pnlServerDashboard.Controls.Remove(m_currentPage)
            End If
            m_currentPage = page
            page.Dock = DockStyle.Fill
            pnlServerDashboard.Controls.Add(page)
            page.OnActivated()
        Finally
            SetRedraw(pnlServerDashboard, True)
        End Try
        ' It is read now
        m_pageStale = False
        If m_watcher IsNot Nothing Then m_watcher.SetPolling(page.PollSeconds, page.AlwaysPoll)
        Await page.ReloadAsync()
    End Sub

    <Runtime.InteropServices.DllImport("user32.dll")>
    Private Shared Function SendMessage(hWnd As IntPtr, msg As Integer, wParam As IntPtr, lParam As IntPtr) As IntPtr
    End Function

    <Runtime.InteropServices.DllImport("user32.dll")>
    Private Shared Function RedrawWindow(hWnd As IntPtr, lprcUpdate As IntPtr, hrgnUpdate As IntPtr, flags As Integer) As Boolean
    End Function

    Private Const WM_SETREDRAW As Integer = &HB
    Private Const RDW_INVALIDATE As Integer = &H1
    Private Const RDW_ERASE As Integer = &H4
    Private Const RDW_ALLCHILDREN As Integer = &H80
    Private Const RDW_FRAME As Integer = &H400

    ''' <summary>Turns drawing of a control on or off; turning it on repaints the control and its children at once.</summary>
    Private Shared Sub SetRedraw(ctrl As Control, redraw As Boolean)
        If Not ctrl.IsHandleCreated Then Exit Sub
        SendMessage(ctrl.Handle, WM_SETREDRAW, New IntPtr(If(redraw, 1, 0)), IntPtr.Zero)
        If redraw Then RedrawWindow(ctrl.Handle, IntPtr.Zero, IntPtr.Zero, RDW_INVALIDATE Or RDW_ERASE Or RDW_ALLCHILDREN Or RDW_FRAME)
    End Sub

    ''' <summary>Closes and disposes one page, if it is open.</summary>
    Private Sub ClosePage(key As String)
        Dim page As SdsPage = Nothing
        If Not m_pages.TryGetValue(key, page) Then Exit Sub
        If page Is m_currentPage Then
            page.OnDeactivated()
            pnlServerDashboard.Controls.Remove(page)
            m_currentPage = Nothing
        End If
        m_pages.Remove(key)
        page.Dispose()
    End Sub

    ''' <summary>Disposes the pages of the session that ends.</summary>
    Private Sub ClosePages()
        If m_currentPage IsNot Nothing Then m_currentPage.OnDeactivated()
        m_currentPage = Nothing
        pnlServerDashboard.Controls.Clear()
        For Each page As SdsPage In m_pages.Values
            page.Dispose()
        Next
        m_pages.Clear()
        m_pageContext = Nothing
    End Sub

#End Region

    ''' <summary>Shows the texts of the designer in the language of the program (see the [MainForm] section of the language files).</summary>
    Private Sub LocalizeControls()
        Text = Loc("Form.Text")
        btnSignIn.Text = Loc("btnSignIn.Text")
        lblPassword.Text = Loc("lblPassword.Text")
        lblUserName.Text = Loc("lblUserName.Text")
        rbPasswordSignIn.Text = Loc("rbPasswordSignIn.Text")
        cbRememberWithHello.Text = Loc("cbRememberWithHello.Text")
        rbOtherUserSignIn.Text = Loc("rbOtherUserSignIn.Text")
        rbWindowsSignIn.Text = Loc("rbWindowsSignIn.Text")
        cbHttps.Text = Loc("cbHttps.Text")
        Label4.Text = Loc("Label4.Text")
        Label3.Text = Loc("Label3.Text")
        Label2.Text = Loc("Label2.Text")
        Label1.Text = Loc("Label1.Text")
        AccountPictureToolStripLabel.AccessibleName = Loc("AccountPictureToolStripLabel.AccessibleName")
        ChangePictureToolStripMenuItem.Text = Loc("ChangePictureToolStripMenuItem.Text")
        RemovePictureToolStripMenuItem.Text = Loc("RemovePictureToolStripMenuItem.Text")
        AccountSignOutToolStripMenuItem.Text = Loc("AccountSignOutToolStripMenuItem.Text")
        btnBeginUnlock.Text = Loc("btnBeginUnlock.Text")
        Ui.FitButton(btnBeginUnlock, True)
        lblLockMessage.Text = Loc("lblLockMessage.Text")
        btnCancelUnlock.Text = Loc("btnCancelUnlock.Text")
        Ui.FitButton(btnCancelUnlock, False)
        btnUnlock.Text = Loc("btnUnlock.Text")
        btnLockSignOut.Text = Loc("btnLockSignOut.Text")
        lblLockPassword.Text = Loc("lblLockPassword.Text")
        lblLockTitle.Text = Loc("lblLockTitle.Text")
        bcPath.RootText = Loc("bcPath.RootText")
        tvServerLinks.Nodes("ServerNode").Text = Loc("ServerNode.Text")
        SessionToolStripMenuItem.Text = Loc("SessionToolStripMenuItem.Text")
        OverviewToolStripMenuItem.Text = Loc("OverviewToolStripMenuItem.Text")
        RefreshToolStripMenuItem.Text = Loc("RefreshToolStripMenuItem.Text")
        SignOutToolStripMenuItem.Text = Loc("SignOutToolStripMenuItem.Text")
        ExitToolStripMenuItem.Text = Loc("ExitToolStripMenuItem.Text")
        ImagesToolStripMenuItem.Text = Loc("ImagesToolStripMenuItem.Text")
        ImageGroupsToolStripMenuItem.Text = Loc("ImageGroupsToolStripMenuItem.Text")
        DriverPackagesToolStripMenuItem.Text = Loc("DriverPackagesToolStripMenuItem.Text")
        DriverGroupsToolStripMenuItem.Text = Loc("DriverGroupsToolStripMenuItem.Text")
        MulticastTransmissionsToolStripMenuItem.Text = Loc("MulticastTransmissionsToolStripMenuItem.Text")
        JobsToolStripMenuItem.Text = Loc("JobsToolStripMenuItem.Text")
        ComputersToolStripMenuItem.Text = Loc("ComputersToolStripMenuItem.Text")
        KnownComputersToolStripMenuItem.Text = Loc("KnownComputersToolStripMenuItem.Text")
        PendingDevicesToolStripMenuItem.Text = Loc("PendingDevicesToolStripMenuItem.Text")
        ClientLogsToolStripMenuItem.Text = Loc("ClientLogsToolStripMenuItem.Text")
        ToolsToolStripMenuItem.Text = Loc("ToolsToolStripMenuItem.Text")
        ServerSettingsToolStripMenuItem.Text = Loc("ServerSettingsToolStripMenuItem.Text")
        MigrateDataFromWDSServerToolStripMenuItem.Text = Loc("MigrateDataFromWDSServerToolStripMenuItem.Text")
        ColorModeToolStripMenuItem.Text = Loc("ColorModeToolStripMenuItem.Text")
        UseSystemSettingToolStripMenuItem.Text = Loc("UseSystemSettingToolStripMenuItem.Text")
        LightToolStripMenuItem.Text = Loc("LightToolStripMenuItem.Text")
        DarkToolStripMenuItem.Text = Loc("DarkToolStripMenuItem.Text")
        LanguageToolStripMenuItem.Text = Loc("LanguageToolStripMenuItem.Text")
        HelpToolStripMenuItem.Text = Loc("HelpToolStripMenuItem.Text")
        OpenApiDocumentToolStripMenuItem.Text = Loc("OpenApiDocumentToolStripMenuItem.Text")
        AboutToolStripMenuItem.Text = Loc("AboutToolStripMenuItem.Text")
    End Sub
End Class
