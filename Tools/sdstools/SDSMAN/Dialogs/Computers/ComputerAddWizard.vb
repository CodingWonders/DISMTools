Imports System.Text
Imports System.Xml
Imports Newtonsoft.Json.Linq
Imports SdsManager.Api.Models
Imports SdsManager.Controls
Imports SdsManager.Services

Namespace Dialogs

    ''' <summary>
    ''' Wizard that adds a known computer (WDS "Add Prestaged Device"): how SDS recognizes it, the
    ''' domain, what it boots and installs, and its client unattend. It can add several computers in
    ''' a row. DialogResult is OK when at least one was added, however the wizard is closed.
    ''' </summary>
    Public Class ComputerAddWizard

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("ComputerAddWizard")

        Private Enum WizardPage
            Welcome
            Identity
            Domain
            Deployment
            Unattend
            Review
            Done
        End Enum

        Private Shared ReadOnly Property PageTitles As String()
            Get
                Return {
            "", Loc("IdentifyComputer.Label"), Loc("lblDomain.Text"), Loc("BootInstallImages.Label"), Loc("ClientUnattend.Label"), Loc("ReadyAddComputer.Label"), ""}
            End Get
        End Property

        Private Shared ReadOnly Property PageSubtitles As String()
            Get
                Return {
            "",
            Loc("ChooseNameHowSDSRecognizes.Message"),
            Loc("ChooseWhetherComputerJoinsDomain.Message"),
            Loc("ChooseWhatComputerBootsWhich.Message"),
            Loc("AutomateWindowsSetupComputer.Message"),
            Loc("ReviewYourChoices.Message"),
            ""}
            End Get
        End Property

        Private ReadOnly m_api As SdsApi
        Private m_page As WizardPage
        Private m_busy As Boolean
        Private m_addedCount As Integer
        Private m_groups As List(Of ImageGroupDto)
        Private m_images As List(Of ImageDto)
        Private m_fillingChoices As Boolean

        ''' <summary>For the designer.</summary>
        Public Sub New()
            InitializeComponent()
            LocalizeControls()
            ThemeHelper.ApplyColors(Me)
            Ui.SetPlaceholder(txtMacAddress, "00-11-22-33-44-55")
            Ui.SetPlaceholder(txtSmbiosGuid, "00000000-0000-0000-0000-000000000000")
            Ui.SetPlaceholder(txtDomain, Loc("ExampleContosoCom.Label"))
            Ui.SetPlaceholder(txtOrganizationalUnit, Loc("ExampleOUComputersDCContoso.Message"))
        End Sub

        Public Sub New(api As SdsApi)
            Me.New()
            m_api = api
            SetChoices(cboArchitecture, SdsEnums.Architectures.Select(Function(a As String) New KeyValuePair(Of String, String)(a, a)), Nothing, Loc("Any.Label"))
            SetChoices(cboJoinRights, Ui.DescribeValues("JoinRights", SdsEnums.JoinRights), "JoinOnly", Nothing)
            SetChoices(cboImageGroup, New KeyValuePair(Of String, String)() {}, Nothing, Loc("AllGroups.Label"))
            SetChoices(cboInstallImage, New KeyValuePair(Of String, String)() {}, Nothing, Loc("None.Label"))
            Dim unattendTarget As New FileDropTarget(pageUnattend, {".xml"}, Sub(file As String, location As Point) LoadUnattend(file))
            ShowPage(WizardPage.Welcome)
        End Sub

#Region "Navigation"

        Private Sub ShowPage(page As WizardPage)
            m_page = page
            ShowError(Nothing)
            Dim exterior As Boolean = page = WizardPage.Welcome OrElse page = WizardPage.Done
            Dim pages As Control() = {pageWelcome, pageIdentity, pageDomain, pageDeployment, pageUnattend, pageReview, pageDone}

            SuspendLayout()
            For Each panel As Control In pages
                panel.Visible = False
            Next
            wmkSide.Visible = exterior
            hdrPage.Visible = Not exterior
            sepHeader.Visible = Not exterior
            pnlPages.BackColor = If(exterior, Ui.Window, Ui.FormBack)
            hdrPage.Title = PageTitles(page)
            hdrPage.Subtitle = PageSubtitles(page)
            pages(page).Visible = True
            ResumeLayout(True)

            UpdateButtons()
            Select Case page
                Case WizardPage.Identity : txtName.Select()
                Case WizardPage.Domain : chkJoinDomain.Select()
                Case WizardPage.Deployment : txtReferralServer.Select()
                Case WizardPage.Unattend : btnSelectFile.Select()
                Case Else : btnNext.Select()
            End Select
        End Sub

        Private Sub UpdateButtons()
            btnBack.Enabled = Not m_busy AndAlso m_page > WizardPage.Welcome AndAlso m_page < WizardPage.Done
            btnNext.Enabled = Not m_busy
            btnCancel.Enabled = Not m_busy AndAlso m_page <> WizardPage.Done
            Select Case m_page
                Case WizardPage.Review : btnNext.Text = Loc("Add.Label")
                Case WizardPage.Done : btnNext.Text = If(chkAddAnother.Checked, Loc("btnNext.Text"), Loc("Finish.Label"))
                Case Else : btnNext.Text = Loc("btnNext.Text")
            End Select
            AcceptButton = btnNext
        End Sub

        Private Sub SetBusy(busy As Boolean)
            m_busy = busy
            UseWaitCursor = busy
            pnlPages.Enabled = Not busy
            UpdateButtons()
        End Sub

        Private Async Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
            If m_busy Then Exit Sub
            ShowError(Nothing)
            Select Case m_page
                Case WizardPage.Welcome
                    ShowPage(WizardPage.Identity)
                Case WizardPage.Identity
                    If Await CheckIdentityAsync() Then ShowPage(WizardPage.Domain)
                Case WizardPage.Domain
                    ShowPage(WizardPage.Deployment)
                    Await LoadImagesAsync()
                Case WizardPage.Deployment
                    ShowPage(WizardPage.Unattend)
                Case WizardPage.Unattend
                    txtSummary.Text = DescribeComputer()
                    ShowPage(WizardPage.Review)
                Case WizardPage.Review
                    Await AddAsync()
                Case WizardPage.Done
                    If chkAddAnother.Checked Then
                        StartAnother()
                    Else
                        DialogResult = DialogResult.OK
                    End If
            End Select
        End Sub

        Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
            If m_page > WizardPage.Welcome AndAlso m_page < WizardPage.Done Then ShowPage(CType(m_page - 1, WizardPage))
        End Sub

        Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
            If m_busy Then
                e.Cancel = True
            ElseIf m_addedCount > 0 Then
                ' Cancel on a later computer keeps the ones added before it.
                DialogResult = DialogResult.OK
            End If
            MyBase.OnFormClosing(e)
        End Sub

        ''' <summary>Shows a message under the page; Nothing hides it.</summary>
        Private Sub ShowError(message As String)
            lblError.Text = message
            lblError.Visible = Not String.IsNullOrEmpty(message)
        End Sub

        Private Function Refuse(message As String, field As Control) As Boolean
            ShowError(message)
            field.Select()
            Return False
        End Function

#End Region

#Region "Identity"

        ''' <summary>Checks the page with the rules of the server, then that no other computer uses the same values.</summary>
        Private Async Function CheckIdentityAsync() As Task(Of Boolean)
            Dim name As String = txtName.Text.Trim()
            If name.Length = 0 Then Return Refuse(Loc("EnterComputerName.Message"), txtName)
            If name.Length > 15 OrElse Not name.All(AddressOf IsNameCharacter) OrElse name.All(Function(c As Char) c >= "0"c AndAlso c <= "9"c) Then
                Return Refuse(Loc("ComputerNameCanHaveUp.Message"), txtName)
            End If

            Dim mac As String = Nothing
            If txtMacAddress.Text.Trim().Length > 0 Then
                mac = NormalizeMac(txtMacAddress.Text)
                If mac Is Nothing Then Return Refuse(Loc("MACAddressMustHave12.Message"), txtMacAddress)
            End If

            Dim smbios As Guid = Guid.Empty
            If txtSmbiosGuid.Text.Trim().Length > 0 Then
                If Not Guid.TryParse(txtSmbiosGuid.Text.Trim(), smbios) Then Return Refuse(Loc("SMBIOSGUIDMustLookLike.Message"), txtSmbiosGuid)
                ' Firmware reports these when it has no GUID; the server ignores them.
                If smbios = Guid.Empty OrElse smbios = New Guid("FFFFFFFF-FFFF-FFFF-FFFF-FFFFFFFFFFFF") Then
                    Return Refuse(Loc("SMBIOSGUIDDoesNotIdentify.Message"), txtSmbiosGuid)
                End If
            End If
            If mac Is Nothing AndAlso smbios = Guid.Empty Then Return Refuse(Loc("EnterMACAddressSMBIOSGUID.Message"), txtMacAddress)

            Dim others As List(Of ComputerDto) = Nothing
            Dim failure As String = Nothing
            SetBusy(True)
            Try
                others = Await m_api.GetComputersAsync()
            Catch ex As Exception
                failure = Ui.DescribeError(ex)
            Finally
                SetBusy(False)
            End Try
            If failure IsNot Nothing Then Return Refuse(failure, txtName)

            For Each other As ComputerDto In others
                If String.Equals(other.Name, name, StringComparison.OrdinalIgnoreCase) Then Return Refuse(Loc.Format("SDSAlreadyHasComputerNamed.Message", other.Name), txtName)
                If mac IsNot Nothing AndAlso NormalizeMac(other.MacAddress) = mac Then Return Refuse(Loc.Format("AlreadyUsesMACAddress.Message", other.Name), txtMacAddress)
                Dim otherGuid As Guid = Guid.Empty
                If smbios <> Guid.Empty AndAlso Guid.TryParse(If(other.SmbiosGuid, String.Empty), otherGuid) AndAlso otherGuid = smbios Then
                    Return Refuse(Loc.Format("AlreadyUsesSMBIOSGUID.Message", other.Name), txtSmbiosGuid)
                End If
            Next
            Return True
        End Function

        Private Shared Function IsNameCharacter(c As Char) As Boolean
            Return (c >= "A"c AndAlso c <= "Z"c) OrElse (c >= "a"c AndAlso c <= "z"c) OrElse (c >= "0"c AndAlso c <= "9"c) OrElse c = "-"c
        End Function

        ''' <summary>The 12 digits of a MAC address in any common notation, Nothing when it is not one.</summary>
        Private Shared Function NormalizeMac(text As String) As String
            If String.IsNullOrWhiteSpace(text) Then Return Nothing
            Dim digits As New StringBuilder()
            For Each c As Char In text.Trim()
                If Uri.IsHexDigit(c) Then
                    digits.Append(Char.ToUpperInvariant(c))
                ElseIf ":-. ".IndexOf(c) < 0 Then
                    Return Nothing
                End If
            Next
            Return If(digits.Length = 12, digits.ToString(), Nothing)
        End Function

#End Region

#Region "Domain, boot and install images"

        Private Sub chkJoinDomain_CheckedChanged(sender As Object, e As EventArgs) Handles chkJoinDomain.CheckedChanged
            lblDomain.Enabled = chkJoinDomain.Checked
            txtDomain.Enabled = chkJoinDomain.Checked
        End Sub

        ''' <summary>Fills the group and image lists the first time. The page also works without them.</summary>
        Private Async Function LoadImagesAsync() As Task
            If m_images IsNot Nothing Then Return
            Dim failure As String = Nothing
            SetBusy(True)
            Try
                Dim groups As List(Of ImageGroupDto) = Await m_api.GetImageGroupsAsync()
                Dim images As List(Of ImageDto) = Await m_api.GetImagesAsync()
                m_groups = groups
                m_images = images
                m_fillingChoices = True
                SetChoices(cboImageGroup, m_groups.Select(Function(g As ImageGroupDto) New KeyValuePair(Of String, String)(g.Name, g.Name)), Nothing, Loc("AllGroups.Label"))
                m_fillingChoices = False
                FillInstallImages()
            Catch ex As Exception
                failure = Ui.DescribeError(ex)
            Finally
                m_fillingChoices = False
                SetBusy(False)
            End Try
            If failure IsNot Nothing Then ShowError(Loc.Format("ImageGroupsCouldNotRead.Message", failure))
            txtReferralServer.Select()
        End Function

        Private Sub cboImageGroup_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboImageGroup.SelectedIndexChanged
            If Not m_fillingChoices AndAlso m_images IsNot Nothing Then FillInstallImages()
        End Sub

        ''' <summary>Lists the images of the chosen group, keeping the selected one when it is among them.</summary>
        Private Sub FillInstallImages()
            Dim group As String = ChoiceOrNull(cboImageGroup)
            Dim options As IEnumerable(Of KeyValuePair(Of String, String)) =
                m_images.Where(Function(i As ImageDto) group Is Nothing OrElse String.Equals(i.GroupName, group, StringComparison.OrdinalIgnoreCase)).
                Select(Function(i As ImageDto) New KeyValuePair(Of String, String)(i.Id.ToString(Globalization.CultureInfo.InvariantCulture), If(group Is Nothing, i.GroupName & ": " & i.Name, i.Name)))
            SetChoices(cboInstallImage, options, ChoiceOrNull(cboInstallImage), Loc("None.Label"))
        End Sub

#End Region

#Region "Unattend"

        ''' <summary>Content of the client unattend file that was selected, Nothing without one.</summary>
        Private m_unattendXml As String

        Private Sub btnSelectFile_Click(sender As Object, e As EventArgs) Handles btnSelectFile.Click
            Using picker As New OpenFileDialog With {.Title = Loc("SelectClientUnattend.Label"), .Filter = Loc("UnattendFilesXmlXmlAll.Message")}
                If picker.ShowDialog(Me) = DialogResult.OK Then LoadUnattend(picker.FileName)
            End Using
        End Sub

        Private Sub btnRemoveFile_Click(sender As Object, e As EventArgs) Handles btnRemoveFile.Click
            SetUnattend(Nothing, String.Empty)
            btnSelectFile.Select()
        End Sub

        ''' <summary>Takes the unattend from a file that was chosen or dropped. One that is not XML is refused, and the previous one stays.</summary>
        Private Sub LoadUnattend(fileName As String)
            Try
                Dim xml As String = IO.File.ReadAllText(fileName).Trim()
                Dim document As New XmlDocument() With {.XmlResolver = Nothing}
                Using reader As XmlReader = XmlReader.Create(New IO.StringReader(xml), New XmlReaderSettings() With {.DtdProcessing = DtdProcessing.Prohibit})
                    document.Load(reader)
                End Using
                SetUnattend(xml, fileName)
            Catch ex As XmlException
                ShowError(Loc.Format("UnattendNotValidXML.Message", ex.Message))
            Catch ex As Exception When TypeOf ex Is IO.IOException OrElse TypeOf ex Is UnauthorizedAccessException
                ShowError(ex.Message)
            End Try
        End Sub

        Private Sub SetUnattend(xml As String, fileName As String)
            m_unattendXml = xml
            txtUnattendFile.Text = fileName
            btnRemoveFile.Enabled = xml IsNot Nothing
            ShowError(Nothing)
        End Sub

#End Region

#Region "Review and add"

        Private Function DescribeComputer() As String
            Dim text As New StringBuilder()
            AddLine(text, Loc("Name.Label"), txtName.Text.Trim().ToUpperInvariant())
            AddLine(text, Loc("lblMacAddress.Text"), TextOrNull(txtMacAddress))
            AddLine(text, Loc("SMBIOSGUID.Label"), TextOrNull(txtSmbiosGuid))
            AddLine(text, Loc("lblArchitecture.Text"), If(ChoiceOrNull(cboArchitecture), Loc("Any2.Label")))
            AddLine(text, Loc("Description.Label"), TextOrNull(txtDescription))
            text.AppendLine()
            AddLine(text, Loc("JoinDomain.Label"), If(chkJoinDomain.Checked, If(TextOrNull(txtDomain), Loc("YesDefaultDomainServer.Message")), Loc("No.Label")))
            AddLine(text, Loc("OrganizationalUnit.Label"), TextOrNull(txtOrganizationalUnit))
            If TextOrNull(txtUser) IsNot Nothing Then AddLine(text, Loc("MayDeployed.Label"), String.Format("{0} ({1})", TextOrNull(txtUser), Ui.DescribeValue("JoinRights", ChoiceOrNull(cboJoinRights))))
            text.AppendLine()
            AddLine(text, Loc("lblReferralServer.Text"), TextOrNull(txtReferralServer))
            AddLine(text, Loc("lblBootProgram.Text"), TextOrNull(txtBootProgram))
            AddLine(text, Loc("BootImage.Label"), TextOrNull(txtBootImagePath))
            AddLine(text, Loc("ImageGroup.Label"), If(ChoiceOrNull(cboImageGroup), Loc("AllGroups2.Label")))
            If ChoiceOrNull(cboInstallImage) IsNot Nothing Then AddLine(text, Loc("PreselectedImage.Label"), DirectCast(cboInstallImage.SelectedItem, KeyValuePair(Of String, String)).Value)
            AddLine(text, Loc("ClientUnattend.Label"), If(m_unattendXml Is Nothing, Loc("OneServer.Label"), Loc("SpecificComputer.Label")))
            Return text.ToString()
        End Function

        ''' <summary>Adds "caption: value" to the summary, nothing for an empty value.</summary>
        Private Shared Sub AddLine(text As StringBuilder, caption As String, value As String)
            If Not String.IsNullOrEmpty(value) Then text.AppendFormat("{0}: {1}", caption, value).AppendLine()
        End Sub

        Private Async Function AddAsync() As Task
            Dim body As New JObject From {
                {"name", TextOrNull(txtName)},
                {"macAddress", TextOrNull(txtMacAddress)},
                {"smbiosGuid", TextOrNull(txtSmbiosGuid)},
                {"architecture", ChoiceOrNull(cboArchitecture)},
                {"description", TextOrNull(txtDescription)},
                {"joinDomain", chkJoinDomain.Checked},
                {"domain", If(chkJoinDomain.Checked, TextOrNull(txtDomain), Nothing)},
                {"organizationalUnit", TextOrNull(txtOrganizationalUnit)},
                {"user", TextOrNull(txtUser)},
                {"joinRights", ChoiceOrNull(cboJoinRights)},
                {"referralServer", TextOrNull(txtReferralServer)},
                {"bootProgram", TextOrNull(txtBootProgram)},
                {"bootImagePath", TextOrNull(txtBootImagePath)},
                {"imageGroup", ChoiceOrNull(cboImageGroup)},
                {"installImageId", NumberToken(ChoiceOrNull(cboInstallImage))},
                {"clientUnattend", m_unattendXml}}

            Dim added As ComputerDto = Nothing
            Dim failure As String = Nothing
            SetBusy(True)
            Try
                added = Await m_api.CreateComputerAsync(body)
                m_addedCount += 1
            Catch ex As Exception
                failure = Ui.DescribeError(ex)
            Finally
                SetBusy(False)
            End Try
            If failure IsNot Nothing Then
                ShowError(failure)
                Return
            End If
            ShowResult(added)
            ShowPage(WizardPage.Done)
        End Function

        ''' <summary>The computer is in SDS either way; a failed copy to Active Directory is a warning.</summary>
        Private Sub ShowResult(added As ComputerDto)
            Dim name As String = If(added IsNot Nothing AndAlso Not String.IsNullOrEmpty(added.Name), added.Name, txtName.Text.Trim().ToUpperInvariant())
            If added IsNot Nothing AndAlso added.DirectorySync = "Failed" Then
                lblDone.ForeColor = Ui.Warn
                lblDone.Text = Loc.Format("WasAddedSDSButNot.Message", name, added.DirectoryError, Environment.NewLine)
            Else
                lblDone.ForeColor = Ui.Foreground
                lblDone.Text = Loc.Format("WasAddedSDSWillRecognize.Message", name, If(added IsNot Nothing AndAlso added.DirectorySync = "InSync", Loc("SDSActiveDirectory.Label"), ""))
            End If
            chkAddAnother.Checked = False
            lblDoneNext.Text = Loc("lblDoneNext.Text")
        End Sub

        Private Sub chkAddAnother_CheckedChanged(sender As Object, e As EventArgs) Handles chkAddAnother.CheckedChanged
            lblDoneNext.Text = If(chkAddAnother.Checked, Loc("EnterNextComputerClickNext.Message"), Loc("lblDoneNext.Text"))
            If m_page = WizardPage.Done Then UpdateButtons()
        End Sub

        ''' <summary>Goes back to the first page for the next computer, clearing only what identifies the last one.</summary>
        Private Sub StartAnother()
            txtName.Clear()
            txtMacAddress.Clear()
            txtSmbiosGuid.Clear()
            txtDescription.Clear()
            ShowPage(WizardPage.Identity)
        End Sub

#End Region

#Region "Inputs"

        ''' <summary>The trimmed text, Nothing when empty.</summary>
        Private Shared Function TextOrNull(input As Control) As String
            Dim text As String = input.Text.Trim()
            Return If(text.Length = 0, Nothing, text)
        End Function

        ''' <summary>
        ''' Fills a drop-down list with value/label pairs and selects <paramref name="current"/>, else
        ''' the first entry. <paramref name="emptyLabel"/> adds a first entry that means null.
        ''' </summary>
        Private Shared Sub SetChoices(combo As ComboBox, options As IEnumerable(Of KeyValuePair(Of String, String)), current As String, emptyLabel As String)
            Dim list As List(Of KeyValuePair(Of String, String)) = options.ToList()
            If emptyLabel IsNot Nothing Then list.Insert(0, New KeyValuePair(Of String, String)(String.Empty, emptyLabel))
            combo.DisplayMember = "Value"
            combo.ValueMember = "Key"
            combo.Items.Clear()
            For Each o As KeyValuePair(Of String, String) In list
                combo.Items.Add(o)
            Next
            Dim index As Integer = list.FindIndex(Function(o As KeyValuePair(Of String, String)) o.Key = If(current, String.Empty))
            combo.SelectedIndex = If(index >= 0, index, If(list.Count > 0, 0, -1))
        End Sub

        ''' <summary>The value of the selected entry, Nothing for none or the empty entry.</summary>
        Private Shared Function ChoiceOrNull(combo As ComboBox) As String
            If combo.SelectedItem Is Nothing Then Return Nothing
            Dim key As String = DirectCast(combo.SelectedItem, KeyValuePair(Of String, String)).Key
            Return If(String.IsNullOrEmpty(key), Nothing, key)
        End Function

        ''' <summary>An id for a request body: Nothing becomes JSON null.</summary>
        Private Shared Function NumberToken(value As String) As JToken
            If value Is Nothing Then Return JValue.CreateNull()
            Return New JValue(Integer.Parse(value, Globalization.CultureInfo.InvariantCulture))
        End Function

#End Region

        ''' <summary>Shows the texts of the designer in the language of the program (see the [ComputerAddWizard] section of the language files).</summary>
        Private Sub LocalizeControls()
            Text = Loc("Form.Text")
            lblWelcomeTitle.Text = Loc("lblWelcomeTitle.Text")
            lblWelcome.Text = Loc("lblWelcome.Text")
            lblWelcomeNext.Text = Loc("lblWelcomeNext.Text")
            lblIdentityIntro.Text = Loc("lblIdentityIntro.Text")
            lblName.Text = Loc("lblName.Text")
            lblArchitecture.Text = Loc("lblArchitecture.Text")
            lblMacAddress.Text = Loc("lblMacAddress.Text")
            lblDescription.Text = Loc("lblDescription.Text")
            chkJoinDomain.Text = Loc("chkJoinDomain.Text")
            lblDomain.Text = Loc("lblDomain.Text")
            lblOrganizationalUnit.Text = Loc("lblOrganizationalUnit.Text")
            lblUser.Text = Loc("lblUser.Text")
            lblJoinRights.Text = Loc("lblJoinRights.Text")
            lblDomainNote.Text = Loc("lblDomainNote.Text")
            lblReferralServer.Text = Loc("lblReferralServer.Text")
            lblBootProgram.Text = Loc("lblBootProgram.Text")
            lblBootImagePath.Text = Loc("lblBootImagePath.Text")
            lblImageGroup.Text = Loc("lblImageGroup.Text")
            lblInstallImage.Text = Loc("lblInstallImage.Text")
            lblDeploymentNote.Text = Loc("lblDeploymentNote.Text")
            lblUnattendIntro.Text = Loc("lblUnattendIntro.Text")
            btnSelectFile.Text = Loc("btnSelectFile.Text")
            btnRemoveFile.Text = Loc("btnRemoveFile.Text")
            lblReview.Text = Loc("lblReview.Text")
            lblDoneTitle.Text = Loc("lblDoneTitle.Text")
            chkAddAnother.Text = Loc("chkAddAnother.Text")
            lblDoneNext.Text = Loc("lblDoneNext.Text")
            btnCancel.Text = Loc("btnCancel.Text")
            btnNext.Text = Loc("btnNext.Text")
            btnBack.Text = Loc("btnBack.Text")
        End Sub

    End Class

End Namespace
