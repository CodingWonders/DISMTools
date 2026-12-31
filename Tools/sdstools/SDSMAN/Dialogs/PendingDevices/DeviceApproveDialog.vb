Imports Newtonsoft.Json.Linq
Imports SdsManager.Api.Models
Imports SdsManager.Controls
Imports SdsManager.Services

Namespace Dialogs

    ''' <summary>
    ''' Approves one pending device, or every pending device (ApproveRequest); empty fields use
    ''' the server defaults. ResultMessage says what was approved.
    ''' </summary>
    Public Class DeviceApproveDialog

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("DeviceApproveDialog")

        Private ReadOnly m_api As SdsApi
        Private ReadOnly m_items As New List(Of PendingDeviceDto)()
        Private m_changed As Boolean
        Private m_all As Boolean
        Private m_resultMessage As String

        ''' <summary>For the designer.</summary>
        Public Sub New()
            InitializeComponent()
            LocalizeControls()
            ThemeHelper.ApplyColors(Me)
            Ui.SetPlaceholder(txtComputerName, Loc("NamedNamingPolicy.Label"))
            SetChoices(cboJoinRights, Ui.DescribeValues("JoinRights", SdsEnums.JoinRights, Loc("ServerDefault.Label")), Nothing)
            SetChoices(cboJoinDomain, {New KeyValuePair(Of String, String)("", Loc("ServerDefault.Label")), New KeyValuePair(Of String, String)("true", Loc("Yes.Label")), New KeyValuePair(Of String, String)("false", Loc("No.Label"))}, Nothing)
            Ui.SetPlaceholder(txtUser, Loc("ComputerNameJoinRights.Message"))
            ShowMoreFields(False)
        End Sub

        ''' <param name="devices">The devices to approve, or Nothing for every pending one.</param>
        Public Sub New(api As SdsApi, devices As IEnumerable(Of PendingDeviceDto))
            Me.New()
            m_api = api
            m_all = devices Is Nothing
            If m_all Then
                Text = Loc("ApproveEveryPendingDevice.Label")
            Else
                m_items.AddRange(devices)
                Text = If(m_items.Count = 1, Loc.Format("ApproveRequest.Label", m_items(0).RequestId), Loc.Format("ApproveRequests.Label", m_items.Count))
            End If
            ' One name does not fit several computers: the naming policy names them.
            lblComputerName.Enabled = m_items.Count = 1
            txtComputerName.Enabled = m_items.Count = 1
        End Sub

        ''' <summary>What was approved, for the status line.</summary>
        Public ReadOnly Property ResultMessage As String
            Get
                Return m_resultMessage
            End Get
        End Property

        ' The fields most uses leave alone. Once shown they stay, so nothing is sent from a field that is not seen.
        Private Function MoreFields() As Control()
            Return {lblJoinRights, cboJoinRights, lblJoinDomain, cboJoinDomain, lblDomain, txtDomain, lblOrganizationalUnit, txtOrganizationalUnit,
                    lblReferralServer, txtReferralServer, lblBootProgram, txtBootProgram, lblBootImagePath, txtBootImagePath, lblImageGroup, txtImageGroup}
        End Function

        Private Sub ShowMoreFields(show As Boolean)
            For Each field As Control In MoreFields()
                field.Visible = show
            Next
            lnkMore.Visible = Not show
        End Sub

        Private Sub lnkMore_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkMore.LinkClicked
            ShowMoreFields(True)
            FitToContent()
            MoreFields().First(Function(c As Control) c.CanSelect).Select()
        End Sub

        Private Async Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
            Await SubmitAsync(AddressOf ApproveAsync)
        End Sub

        Private Async Function ApproveAsync() As Task
            Dim join As String = ChoiceOrNull(cboJoinDomain)
            Dim body As New JObject From {
                {"name", TextOrNull(txtComputerName)},
                {"user", TextOrNull(txtUser)},
                {"joinRights", ChoiceOrNull(cboJoinRights)},
                {"joinDomain", If(join Is Nothing, JValue.CreateNull(), New JValue(join = "true"))},
                {"domain", TextOrNull(txtDomain)},
                {"organizationalUnit", TextOrNull(txtOrganizationalUnit)},
                {"referralServer", TextOrNull(txtReferralServer)},
                {"bootProgram", TextOrNull(txtBootProgram)},
                {"bootImagePath", TextOrNull(txtBootImagePath)},
                {"imageGroup", TextOrNull(txtImageGroup)},
                {"message", TextOrNull(txtMessage)}}
            If m_all Then
                Dim approved As List(Of PendingDeviceDto) = Await m_api.ApproveAllPendingAsync(body)
                m_resultMessage = Loc.Format("ApprovedDeviceS.Message", approved.Count)
            Else
                Dim count As Integer = m_items.Count
                Await RunAllAsync(Function(d As PendingDeviceDto) m_api.ApprovePendingAsync(d.RequestId, body))
                m_resultMessage = If(count = 1, Loc("RequestApproved.Message"), Loc.Format("RequestsApproved.Message", count))
            End If
        End Function

        ''' <summary>
        ''' Does the work for each item left. One that succeeds is taken off the list, so trying again
        ''' after a failure repeats only the failed ones.
        ''' </summary>
        Private Async Function RunAllAsync(work As Func(Of PendingDeviceDto, Task)) As Task
            Dim count As Integer = m_items.Count
            Dim failures As New List(Of String)()
            For Each item As PendingDeviceDto In m_items.ToList()
                Try
                    Await work(item)
                    m_items.Remove(item)
                    m_changed = True
                Catch ex As Exception
                    failures.Add(If(count = 1, "", Loc.Format("Request.Label", item.RequestId)) & Ui.DescribeError(ex))
                End Try
            Next
            If failures.Count > 0 Then Throw New InvalidOperationException(String.Join(Environment.NewLine, failures))
        End Function

        ''' <summary>True once an item was processed, even when the dialog was then cancelled.</summary>
        Public ReadOnly Property Changed As Boolean
            Get
                Return m_changed
            End Get
        End Property

#Region "Dialog plumbing"

        Protected Overrides Sub OnLoad(e As EventArgs)
            MyBase.OnLoad(e)
            FitToContent()
            ' It was centred at the size of the designer
            CenterToParent()
        End Sub

        ''' <summary>Sizes the dialog to its content, at most the height of the screen.</summary>
        Private Sub FitToContent()
            PerformLayout()
            Dim content As Integer = pnlBody.Controls.Cast(Of Control)().Where(Function(c) c.Visible).Sum(Function(c) c.Height) + pnlBody.Padding.Vertical + If(lblError.Visible, lblError.Height, 0)
            Dim maxHeight As Integer = Screen.FromControl(Me).WorkingArea.Height - WindowHelper.ScaleLogical(80) - (Height - ClientSize.Height)
            ClientSize = New Size(ClientSize.Width, Math.Max(WindowHelper.ScaleLogical(120), Math.Min(content + pnlButtons.Height + WindowHelper.ScaleLogical(8), maxHeight)))
            ' A dialog that grows near the bottom of the screen moves up instead of leaving it.
            Dim area As Rectangle = Screen.FromControl(Me).WorkingArea
            If Bottom > area.Bottom Then Top = Math.Max(area.Top, area.Bottom - Height)
        End Sub

        ''' <summary>
        ''' Runs the work of OK with the buttons disabled. When it succeeds the dialog closes with
        ''' DialogResult.OK; when it throws, the reason is shown in the dialog and it stays open.
        ''' </summary>
        Private Async Function SubmitAsync(work As Func(Of Task)) As Task
            ShowError(Nothing)
            btnOk.Enabled = False
            btnCancel.Enabled = False
            UseWaitCursor = True
            Try
                Await work()
                DialogResult = DialogResult.OK
            Catch ex As Exception
                ShowError(Ui.DescribeError(ex))
            Finally
                UseWaitCursor = False
                btnOk.Enabled = True
                btnCancel.Enabled = True
            End Try
        End Function

        ''' <summary>Shows a message in the error line; Nothing hides it.</summary>
        Private Sub ShowError(message As String)
            lblError.Text = message
            lblError.Visible = Not String.IsNullOrEmpty(message)
            If IsHandleCreated Then FitToContent()
        End Sub

        ''' <summary>The trimmed text, Nothing when empty.</summary>
        Private Shared Function TextOrNull(input As Control) As String
            Dim text As String = input.Text.Trim()
            Return If(text.Length = 0, Nothing, text)
        End Function

        ''' <summary>
        ''' Fills a drop-down list with value/label pairs and selects <paramref name="current"/>
        ''' (kept even when it is not one of the options), else the first entry.
        ''' </summary>
        Private Shared Sub SetChoices(combo As ComboBox, options As IEnumerable(Of KeyValuePair(Of String, String)), current As String)
            Dim list As List(Of KeyValuePair(Of String, String)) = options.ToList()
            Dim value As String = If(current, String.Empty)
            If value.Length > 0 AndAlso Not list.Any(Function(o) o.Key = value) Then list.Add(New KeyValuePair(Of String, String)(value, value))
            combo.DisplayMember = "Value"
            combo.ValueMember = "Key"
            combo.Items.Clear()
            For Each o As KeyValuePair(Of String, String) In list
                combo.Items.Add(o)
            Next
            Dim index As Integer = list.FindIndex(Function(o) o.Key = value)
            combo.SelectedIndex = If(index >= 0, index, If(list.Count > 0, 0, -1))
        End Sub

        ''' <summary>Fills a drop-down list with <paramref name="values"/>; <paramref name="emptyLabel"/> adds a first entry that means null.</summary>
        Private Shared Sub SetChoices(combo As ComboBox, values As IEnumerable(Of String), current As String, Optional emptyLabel As String = Nothing)
            Dim options As List(Of KeyValuePair(Of String, String)) = values.Select(Function(v) New KeyValuePair(Of String, String)(v, v)).ToList()
            If emptyLabel IsNot Nothing Then options.Insert(0, New KeyValuePair(Of String, String)(String.Empty, emptyLabel))
            SetChoices(combo, options, current)
        End Sub

        ''' <summary>The value of the selected entry, Nothing for none or the empty entry.</summary>
        Private Shared Function ChoiceOrNull(combo As ComboBox) As String
            If combo.SelectedItem Is Nothing Then Return Nothing
            Dim key As String = DirectCast(combo.SelectedItem, KeyValuePair(Of String, String)).Key
            Return If(String.IsNullOrEmpty(key), Nothing, key)
        End Function

#End Region

        ''' <summary>Shows the texts of the designer in the language of the program (see the [DeviceApproveDialog] section of the language files).</summary>
        Private Sub LocalizeControls()
            Text = Loc("Form.Text")
            lblComputerName.Text = Loc("lblComputerName.Text")
            lblUser.Text = Loc("lblUser.Text")
            lblJoinRights.Text = Loc("lblJoinRights.Text")
            lblJoinDomain.Text = Loc("lblJoinDomain.Text")
            lblDomain.Text = Loc("lblDomain.Text")
            lblOrganizationalUnit.Text = Loc("lblOrganizationalUnit.Text")
            lblReferralServer.Text = Loc("lblReferralServer.Text")
            lblBootProgram.Text = Loc("lblBootProgram.Text")
            lblBootImagePath.Text = Loc("lblBootImagePath.Text")
            lblImageGroup.Text = Loc("lblImageGroup.Text")
            lblMessage.Text = Loc("lblMessage.Text")
            lnkMore.Text = Loc("lnkMore.Text")
            btnCancel.Text = Loc("btnCancel.Text")
            btnOk.Text = Loc("btnOk.Text")
        End Sub

    End Class

End Namespace
