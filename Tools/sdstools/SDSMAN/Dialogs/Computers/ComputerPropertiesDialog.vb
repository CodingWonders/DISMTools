Imports System.ComponentModel
Imports System.Runtime.InteropServices
Imports Newtonsoft.Json.Linq
Imports SdsManager.Api
Imports SdsManager.Api.Models
Imports SdsManager.Controls
Imports SdsManager.Services

Namespace Dialogs

    ''' <summary>
    ''' The Properties sheet of a known computer, laid out like the one of a WDS prestaged device:
    ''' General (name, device IDs, architecture, description), Boot (referral server, boot program
    ''' and image, install image), Unattend (the device-specific client unattend file), Join Domain
    ''' (domain, OU, user and join rights) and All settings (every property in a property grid, and
    ''' a button that copies the computer as JSON). OK and Apply save; Cancel discards what has not
    ''' been applied.
    ''' </summary>
    Public Class ComputerPropertiesDialog

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("ComputerPropertiesDialog")

        Private Shared ReadOnly Property AnyArchitecture As String
            Get
                Return Loc("Any.Label")
            End Get
        End Property

        Private ReadOnly m_api As SdsApi
        Private ReadOnly m_canEdit As Boolean
        Private m_computer As ComputerDto

        ''' <summary>Unattend XML chosen with Select File; Nothing while the server's file is kept.</summary>
        Private m_unattendXml As String
        Private m_images As List(Of ImageDto)
        Private m_filling As Boolean
        Private m_dirty As Boolean
        Private m_saved As Boolean

        ''' <summary>The object as the API returns it, for Copy JSON.</summary>
        Private m_json As String

        ''' <summary>For the designer.</summary>
        Public Sub New()
            InitializeComponent()
            LocalizeControls()
            ThemeHelper.ApplyColors(Me)
            For Each separator As Control In New Control() {sepName, sepOrigin, sepDates, sepInstall, sepDirectory}
                separator.BackColor = Ui.Hairline
            Next
            Ui.SetPlaceholder(txtMac, "00-11-22-33-44-55")
        End Sub

        ''' <param name="canEdit">False for the Reader role: everything is shown read-only.</param>
        Public Sub New(api As SdsApi, computer As ComputerDto, canEdit As Boolean)
            Me.New()
            m_api = api
            m_canEdit = canEdit
            picComputer.Image = LoadComputerIcon()

            For Each box As TextBox In New TextBox() {txtName, txtMac, txtGuid, txtDescription, txtReferralServer, txtBootProgram, txtBootImage, txtImageGroup, txtDomain, txtOrganizationalUnit, txtUser}
                box.ReadOnly = Not canEdit
                AddHandler box.TextChanged, AddressOf Field_Changed
            Next
            AddHandler cboArchitecture.SelectedIndexChanged, AddressOf Field_Changed
            AddHandler cboInstallImage.SelectedIndexChanged, AddressOf Field_Changed
            AddHandler rbJoinOnly.CheckedChanged, AddressOf Field_Changed
            AddHandler rbFullRights.CheckedChanged, AddressOf Field_Changed
            cboArchitecture.Enabled = canEdit
            cboInstallImage.Enabled = canEdit
            chkUnattend.Enabled = canEdit
            chkJoinDomain.Enabled = canEdit
            btnApply.Visible = canEdit
            btnCancel.Visible = canEdit
            ShowComputer(computer)
            Dim unattendTarget As New Controls.FileDropTarget(tpUnattend, {".xml"}, Sub(file As String, location As Point) LoadUnattend(file), Function() m_canEdit)
        End Sub

        ''' <summary>Opens the dialog on the Unattend tab instead of General.</summary>
        Public Sub SelectUnattendTab()
            tabProperties.SelectedTab = tpUnattend
        End Sub

        ''' <summary>True once something was saved (OK or Apply), so the caller reloads its list.</summary>
        Public ReadOnly Property Saved As Boolean
            Get
                Return m_saved
            End Get
        End Property

#Region "Fields"

        ''' <summary>Shows the computer on every tab and forgets the unsaved changes.</summary>
        Private Sub ShowComputer(computer As ComputerDto)
            m_computer = computer
            m_filling = True
            Try
                Text = Loc.Format("Properties.Label", computer.Name)

                ' General
                txtName.Text = computer.Name
                txtMac.Text = computer.MacAddress
                txtGuid.Text = computer.SmbiosGuid
                SetArchitecture(computer.Architecture)
                txtDescription.Text = computer.Description
                lblOrigin.Text = DescribeOrigin(computer.Origin)
                lblLastSeen.Text = If(computer.LastSeenUtc.HasValue, FormatLongDate(computer.LastSeenUtc.Value), Loc("Never.Label"))
                lblCreated.Text = FormatLongDate(computer.CreatedUtc)
                lblModified.Text = FormatLongDate(computer.ModifiedUtc)

                ' Boot
                txtReferralServer.Text = computer.ReferralServer
                txtBootProgram.Text = computer.BootProgram
                txtBootImage.Text = computer.BootImagePath
                txtImageGroup.Text = computer.ImageGroup
                FillInstallImages(computer.InstallImageId)

                ' Unattend
                chkUnattend.Checked = computer.HasClientUnattend
                txtUnattendFile.Text = If(computer.HasClientUnattend, Loc("StoredServer.Label"), String.Empty)
                m_unattendXml = Nothing

                ' Join domain
                chkJoinDomain.Checked = computer.JoinDomain
                txtDomain.Text = computer.Domain
                txtOrganizationalUnit.Text = computer.OrganizationalUnit
                txtUser.Text = computer.User
                rbFullRights.Checked = String.Equals(computer.JoinRights, "Full", StringComparison.OrdinalIgnoreCase)
                rbJoinOnly.Checked = Not rbFullRights.Checked
                lblSync.Text = DescribeSync(computer.DirectorySync)
                lblSync.ForeColor = If(computer.DirectorySync = "Failed", Ui.Bad, lblOrigin.ForeColor)
                lblDn.Text = computer.DistinguishedName
                lblDirectoryError.Text = computer.DirectoryError
                ' Not read back from Visible: it is False while the tab has not been shown.
                Dim hasError As Boolean = Not String.IsNullOrEmpty(computer.DirectoryError)
                lblDirectoryErrorCaption.Visible = hasError
                lblDirectoryError.Visible = hasError

                ShowSettings(computer)
                m_json = SdsRestClient.ToJson(computer).Replace(vbCrLf, vbLf).Replace(vbLf, vbCrLf)
            Finally
                m_filling = False
            End Try
            UpdateUnattendControls()
            UpdateDomainControls()
            m_dirty = False
            UpdateApply()
        End Sub

        Private Sub Field_Changed(sender As Object, e As EventArgs)
            If m_filling Then Exit Sub
            m_dirty = True
            UpdateApply()
        End Sub

        Private Sub chkUnattend_CheckedChanged(sender As Object, e As EventArgs) Handles chkUnattend.CheckedChanged
            UpdateUnattendControls()
            Field_Changed(sender, e)
        End Sub

        Private Sub chkJoinDomain_CheckedChanged(sender As Object, e As EventArgs) Handles chkJoinDomain.CheckedChanged
            UpdateDomainControls()
            Field_Changed(sender, e)
        End Sub

        Private Sub btnSelectFile_Click(sender As Object, e As EventArgs) Handles btnSelectFile.Click
            Using picker As New OpenFileDialog With {.Title = Loc("SelectClientUnattendFile.Label"), .Filter = Loc("UnattendFilesXmlXmlAll.Message")}
                If picker.ShowDialog(Me) = DialogResult.OK Then LoadUnattend(picker.FileName)
            End Using
        End Sub

        ''' <summary>Takes the unattend from a file that was chosen or dropped, and turns it on.</summary>
        Private Sub LoadUnattend(fileName As String)
            Try
                m_unattendXml = IO.File.ReadAllText(fileName)
            Catch ex As Exception
                ShowError(Ui.DescribeError(ex))
                Exit Sub
            End Try
            chkUnattend.Checked = True
            txtUnattendFile.Text = fileName
            m_dirty = True
            UpdateApply()
        End Sub

        Private Sub UpdateUnattendControls()
            lblUnattendFileCaption.Enabled = chkUnattend.Checked
            txtUnattendFile.Enabled = chkUnattend.Checked
            btnSelectFile.Enabled = m_canEdit AndAlso chkUnattend.Checked
        End Sub

        Private Sub UpdateDomainControls()
            Dim join As Boolean = chkJoinDomain.Checked
            For Each c As Control In New Control() {lblDomainCaption, txtDomain, lblOuCaption, txtOrganizationalUnit, lblUserCaption, txtUser, lblJoinRightsCaption, flpJoinRights}
                c.Enabled = join
            Next
            flpJoinRights.Enabled = join AndAlso m_canEdit
        End Sub

        ''' <summary>Fills the architecture list and selects <paramref name="current"/> (kept when this console does not know it).</summary>
        Private Sub SetArchitecture(current As String)
            cboArchitecture.Items.Clear()
            cboArchitecture.Items.Add(AnyArchitecture)
            For Each architecture As String In SdsEnums.Architectures
                cboArchitecture.Items.Add(architecture)
            Next
            If String.IsNullOrEmpty(current) Then
                cboArchitecture.SelectedIndex = 0
                Exit Sub
            End If
            If Not cboArchitecture.Items.Contains(current) Then cboArchitecture.Items.Add(current)
            cboArchitecture.SelectedItem = current
        End Sub

        ''' <summary>An entry of the install image list: an image, or none.</summary>
        Private NotInheritable Class ImageChoice
            Public Property Id As Integer?
            Public Property Caption As String
            Public Overrides Function ToString() As String
                Return Caption
            End Function
        End Class

        ''' <summary>
        ''' Lists the install images and selects <paramref name="current"/>. Until the images are
        ''' read, or when the image is gone, it is kept as an entry of its own, so saving does not lose it.
        ''' </summary>
        Private Sub FillInstallImages(current As Integer?)
            Dim choices As New List(Of ImageChoice) From {New ImageChoice With {.Caption = Loc("None.Label")}}
            If m_images IsNot Nothing Then
                choices.AddRange(m_images.OrderBy(Function(i As ImageDto) i.GroupName, StringComparer.CurrentCultureIgnoreCase).
                    ThenBy(Function(i As ImageDto) i.Name, StringComparer.CurrentCultureIgnoreCase).
                    Select(Function(i As ImageDto) New ImageChoice With {.Id = i.Id, .Caption = i.GroupName & ": " & i.Name}))
            End If
            Dim selected As ImageChoice = choices.FirstOrDefault(Function(c As ImageChoice) Nullable.Equals(c.Id, current))
            If selected Is Nothing Then
                selected = New ImageChoice With {.Id = current, .Caption = If(m_images Is Nothing, Loc("Loading.Message"), Loc("ImageNoLongerExists.Message"))}
                choices.Add(selected)
            End If
            cboInstallImage.Items.Clear()
            cboInstallImage.Items.AddRange(choices.ToArray())
            cboInstallImage.SelectedItem = selected
        End Sub

        Protected Overrides Async Sub OnShown(e As EventArgs)
            MyBase.OnShown(e)
            If m_api Is Nothing Then Exit Sub
            Try
                m_images = Await m_api.GetImagesAsync()
            Catch ex As Exception
                If Not IsDisposed Then ShowError(Loc.Format("InstallImagesCouldNotRead.Message", Ui.DescribeError(ex)))
                Exit Sub
            End Try
            If IsDisposed Then Exit Sub
            m_filling = True
            FillInstallImages(DirectCast(cboInstallImage.SelectedItem, ImageChoice).Id)
            m_filling = False
        End Sub

        ''' <summary>
        ''' Saves the whole computer: the server replaces it (PUT), so the unattend file is sent
        ''' too, read back from the server when it is kept.
        ''' </summary>
        Private Async Function SaveAsync() As Task
            Dim name As String = TextOrNull(txtName)
            If name Is Nothing Then Throw New FormatException(Loc("EnterNameComputer.Message"))
            Dim installImageId As Integer? = DirectCast(cboInstallImage.SelectedItem, ImageChoice).Id

            Dim unattend As String = Nothing
            If chkUnattend.Checked Then
                If m_unattendXml IsNot Nothing Then
                    unattend = m_unattendXml
                ElseIf m_computer.HasClientUnattend Then
                    unattend = Await m_api.GetComputerUnattendAsync(m_computer.Id)
                Else
                    Throw New InvalidOperationException(Loc("SelectClientUnattendFileComputer.Message"))
                End If
            End If

            Dim architecture As String = If(cboArchitecture.SelectedIndex <= 0, Nothing, CStr(cboArchitecture.SelectedItem))
            Dim body As New JObject From {
                {"name", name},
                {"macAddress", TextOrNull(txtMac)},
                {"smbiosGuid", TextOrNull(txtGuid)},
                {"architecture", Json(architecture)},
                {"description", TextOrNull(txtDescription)},
                {"joinDomain", chkJoinDomain.Checked},
                {"domain", TextOrNull(txtDomain)},
                {"organizationalUnit", TextOrNull(txtOrganizationalUnit)},
                {"user", TextOrNull(txtUser)},
                {"joinRights", If(rbFullRights.Checked, "Full", "JoinOnly")},
                {"referralServer", TextOrNull(txtReferralServer)},
                {"bootProgram", TextOrNull(txtBootProgram)},
                {"bootImagePath", TextOrNull(txtBootImage)},
                {"imageGroup", TextOrNull(txtImageGroup)},
                {"installImageId", Json(installImageId)},
                {"clientUnattend", Json(unattend)}}
            ShowComputer(Await m_api.UpdateComputerAsync(m_computer.Id, body))
        End Function

#End Region

#Region "OK, Cancel, Apply"

        Private Async Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
            If Not m_canEdit OrElse Not m_dirty Then
                DialogResult = If(m_saved, DialogResult.OK, DialogResult.Cancel)
                Exit Sub
            End If
            If Await ApplyAsync() Then DialogResult = DialogResult.OK
        End Sub

        Private Async Sub btnApply_Click(sender As Object, e As EventArgs) Handles btnApply.Click
            Await ApplyAsync()
        End Sub

        Private Sub UpdateApply()
            btnApply.Enabled = m_canEdit AndAlso m_dirty
        End Sub

        ''' <summary>Saves with the buttons disabled; on failure the reason is shown and the dialog stays open.</summary>
        Private Async Function ApplyAsync() As Task(Of Boolean)
            ShowError(Nothing)
            btnOk.Enabled = False
            btnCancel.Enabled = False
            btnApply.Enabled = False
            UseWaitCursor = True
            Try
                Await SaveAsync()
                m_saved = True
                Return True
            Catch ex As Exception
                ShowError(Ui.DescribeError(ex))
                Return False
            Finally
                UseWaitCursor = False
                btnOk.Enabled = True
                btnCancel.Enabled = True
                UpdateApply()
            End Try
        End Function

        ''' <summary>Cancel after Apply still reports the applied changes to the caller.</summary>
        Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
            If DialogResult = DialogResult.Cancel AndAlso m_saved Then DialogResult = DialogResult.OK
            MyBase.OnFormClosing(e)
        End Sub

#End Region

#Region "Dialog plumbing"

        ''' <summary>Shows a message in the error line; Nothing hides it.</summary>
        Private Sub ShowError(message As String)
            lblError.Text = message
            lblError.Visible = Not String.IsNullOrEmpty(message)
        End Sub

        Private Sub btnCopyJson_Click(sender As Object, e As EventArgs) Handles btnCopyJson.Click
            If Not String.IsNullOrEmpty(m_json) Then Clipboard.SetText(m_json)
        End Sub

        ''' <summary>
        ''' Shows every property of <paramref name="value"/> in the property grid, read-only
        ''' (the grid would otherwise let the user change the object), in the theme's colors.
        ''' </summary>
        Private Sub ShowSettings(value As Object)
            TypeDescriptor.AddAttributes(value, New ReadOnlyAttribute(True))
            pgSettings.ViewBackColor = Ui.Window
            pgSettings.ViewForeColor = Ui.Foreground
            pgSettings.ViewBorderColor = Ui.Hairline
            pgSettings.LineColor = Ui.Surface
            pgSettings.CategoryForeColor = Ui.Foreground
            pgSettings.CategorySplitterColor = Ui.Surface
            pgSettings.DisabledItemForeColor = Ui.Foreground
            pgSettings.BackColor = Ui.Window
            pgSettings.SelectedObject = value
        End Sub

        Private Shared Function DescribeOrigin(origin As String) As String
            Select Case origin
                Case "Prestaged" : Return Loc("Prestaged.Label")
                Case "Approved" : Return Loc("ApprovedPendingDevice.Label")
                Case "ActiveDirectory" : Return Loc("ActiveDirectory.Label")
                Case Else : Return origin
            End Select
        End Function

        Private Shared Function DescribeSync(state As String) As String
            Select Case state
                Case "InSync" : Return Loc("Sync.Label")
                Case "Failed" : Return Loc("Failed.Label")
                Case Else : Return Loc("NotApplicable.Label")
            End Select
        End Function

        ''' <summary>The trimmed text, Nothing when empty.</summary>
        Private Shared Function TextOrNull(input As Control) As String
            Dim text As String = input.Text.Trim()
            Return If(text.Length = 0, Nothing, text)
        End Function

        ''' <summary>A value for a request body: Nothing becomes JSON null.</summary>
        Private Shared Function Json(value As Object) As JToken
            Return If(value Is Nothing, JValue.CreateNull(), JToken.FromObject(value))
        End Function

        ''' <summary>A date as WDS shows it: long date and time, local.</summary>
        Private Shared Function FormatLongDate(value As DateTime) As String
            If value = DateTime.MinValue Then Return String.Empty
            Dim utc As DateTime = If(value.Kind = DateTimeKind.Unspecified, DateTime.SpecifyKind(value, DateTimeKind.Utc), value)
            Return utc.ToLocalTime().ToString("F", Globalization.CultureInfo.CurrentCulture)
        End Function

        <StructLayout(LayoutKind.Sequential, CharSet:=CharSet.Unicode)>
        Private Structure SHSTOCKICONINFO
            Public cbSize As UInteger
            Public hIcon As IntPtr
            Public iSysImageIndex As Integer
            Public iIcon As Integer
            <MarshalAs(UnmanagedType.ByValTStr, SizeConst:=260)>
            Public szPath As String
        End Structure

        <DllImport("shell32.dll", CharSet:=CharSet.Unicode)>
        Private Shared Function SHGetStockIconInfo(siid As Integer, uFlags As UInteger, ByRef psii As SHSTOCKICONINFO) As Integer
        End Function

        <DllImport("user32.dll")>
        Private Shared Function DestroyIcon(hIcon As IntPtr) As Boolean
        End Function

        ''' <summary>The shell's large desktop PC icon for the header (an application icon when it is not available).</summary>
        Private Shared Function LoadComputerIcon() As Image
            Const SIID_DESKTOPPC As Integer = 94
            Const SHGSI_ICON As UInteger = &H100UI
            Dim info As New SHSTOCKICONINFO With {.cbSize = CUInt(Marshal.SizeOf(GetType(SHSTOCKICONINFO)))}
            If SHGetStockIconInfo(SIID_DESKTOPPC, SHGSI_ICON, info) = 0 AndAlso info.hIcon <> IntPtr.Zero Then
                Try
                    Using icon As Icon = Icon.FromHandle(info.hIcon)
                        Return icon.ToBitmap()
                    End Using
                Finally
                    DestroyIcon(info.hIcon)
                End Try
            End If
            Return SystemIcons.Application.ToBitmap()
        End Function

#End Region

        ''' <summary>Shows the texts of the designer in the language of the program (see the [ComputerPropertiesDialog] section of the language files).</summary>
        Private Sub LocalizeControls()
            Text = Loc("Form.Text")
            tpGeneral.Text = Loc("tpGeneral.Text")
            lblMacCaption.Text = Loc("lblMacCaption.Text")
            lblGuidCaption.Text = Loc("lblGuidCaption.Text")
            lblArchitectureCaption.Text = Loc("lblArchitectureCaption.Text")
            lblDescriptionCaption.Text = Loc("lblDescriptionCaption.Text")
            lblOriginCaption.Text = Loc("lblOriginCaption.Text")
            lblLastSeenCaption.Text = Loc("lblLastSeenCaption.Text")
            lblCreatedCaption.Text = Loc("lblCreatedCaption.Text")
            lblModifiedCaption.Text = Loc("lblModifiedCaption.Text")
            tpBoot.Text = Loc("tpBoot.Text")
            lblBootIntro.Text = Loc("lblBootIntro.Text")
            lblReferralCaption.Text = Loc("lblReferralCaption.Text")
            lblBootProgramCaption.Text = Loc("lblBootProgramCaption.Text")
            lblBootImageCaption.Text = Loc("lblBootImageCaption.Text")
            lblImageGroupCaption.Text = Loc("lblImageGroupCaption.Text")
            lblInstallImageCaption.Text = Loc("lblInstallImageCaption.Text")
            tpUnattend.Text = Loc("tpUnattend.Text")
            lblUnattendIntro.Text = Loc("lblUnattendIntro.Text")
            chkUnattend.Text = Loc("chkUnattend.Text")
            lblUnattendFileCaption.Text = Loc("lblUnattendFileCaption.Text")
            btnSelectFile.Text = Loc("btnSelectFile.Text")
            tpDomain.Text = Loc("tpDomain.Text")
            chkJoinDomain.Text = Loc("chkJoinDomain.Text")
            lblDomainCaption.Text = Loc("lblDomainCaption.Text")
            lblOuCaption.Text = Loc("lblOuCaption.Text")
            lblUserCaption.Text = Loc("lblUserCaption.Text")
            lblJoinRightsCaption.Text = Loc("lblJoinRightsCaption.Text")
            rbJoinOnly.Text = Loc("rbJoinOnly.Text")
            rbFullRights.Text = Loc("rbFullRights.Text")
            lblSyncCaption.Text = Loc("lblSyncCaption.Text")
            lblDnCaption.Text = Loc("lblDnCaption.Text")
            lblDirectoryErrorCaption.Text = Loc("lblDirectoryErrorCaption.Text")
            tpAllSettings.Text = Loc("tpAllSettings.Text")
            btnCopyJson.Text = Loc("btnCopyJson.Text")
            btnApply.Text = Loc("btnApply.Text")
            btnCancel.Text = Loc("btnCancel.Text")
            btnOk.Text = Loc("btnOk.Text")
            Ui.FitTabs(Me, tabProperties)
        End Sub

    End Class

End Namespace
