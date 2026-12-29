Imports System.ComponentModel
Imports SdsManager.Api
Imports SdsManager.Api.Models
Imports SdsManager.Controls

Namespace Dialogs

    ''' <summary>
    ''' Shows the properties of a pending device request (the WDS pending device Properties sheet), read-only.
    ''' The first tabs hold the essential properties, "All settings" lists every property in a
    ''' property grid and copies the object as JSON.
    ''' </summary>
    Public Class PendingDevicePropertiesDialog

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("PendingDevicePropertiesDialog")

        ''' <summary>The object as the API returns it, for Copy JSON.</summary>
        Private m_json As String

        ''' <summary>For the designer.</summary>
        Public Sub New()
            InitializeComponent()
            LocalizeControls()
            ThemeHelper.ApplyColors(Me)
        End Sub

        Public Sub New(device As PendingDeviceDto)
            Me.New()
            Text = Loc.Format("RequestProperties.Label", device.RequestId)

            ' General
            txtRequestId.Text = device.RequestId.ToString(Globalization.CultureInfo.CurrentCulture)
            txtReportedName.Text = device.ReportedName
            txtMacAddress.Text = device.MacAddress
            txtSmbiosGuid.Text = device.SmbiosGuid
            txtArchitecture.Text = device.Architecture
            txtIpAddress.Text = device.IpAddress
            txtFirstSeen.Text = Ui.FormatDate(device.FirstSeenUtc)
            txtLastSeen.Text = Ui.FormatDate(device.LastSeenUtc)

            ' Approval
            txtStatus.Text = Ui.DescribeValue("PendingStatus", device.Status)
            txtDecided.Text = Ui.FormatDate(device.DecidedUtc)
            txtDecidedBy.Text = device.DecidedBy
            SetMultiline(txtMessage, device.Message)
            txtComputerId.Text = If(device.ComputerId.HasValue, device.ComputerId.Value.ToString(Globalization.CultureInfo.CurrentCulture), String.Empty)

            ShowSettings(device)
            m_json = SdsRestClient.ToJson(device).Replace(vbCrLf, vbLf).Replace(vbLf, vbCrLf)
        End Sub

        Private Sub btnCopyJson_Click(sender As Object, e As EventArgs) Handles btnCopyJson.Click
            If Not String.IsNullOrEmpty(m_json) Then Clipboard.SetText(m_json)
        End Sub

#Region "Dialog plumbing"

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

        ''' <summary>Puts text in a multiline box with Windows line ends.</summary>
        Private Shared Sub SetMultiline(box As TextBox, text As String)
            box.Text = If(text, String.Empty).Replace(vbCrLf, vbLf).Replace(vbLf, vbCrLf)
        End Sub

        Private Shared Function YesNo(value As Boolean) As String
            Return If(value, Loc("Yes.Label"), Loc("No.Label"))
        End Function

#End Region

        ''' <summary>Shows the texts of the designer in the language of the program (see the [PendingDevicePropertiesDialog] section of the language files).</summary>
        Private Sub LocalizeControls()
            Text = Loc("Form.Text")
            tpGeneral.Text = Loc("tpGeneral.Text")
            lblRequestId.Text = Loc("lblRequestId.Text")
            lblReportedName.Text = Loc("lblReportedName.Text")
            lblMacAddress.Text = Loc("lblMacAddress.Text")
            lblSmbiosGuid.Text = Loc("lblSmbiosGuid.Text")
            lblArchitecture.Text = Loc("lblArchitecture.Text")
            lblIpAddress.Text = Loc("lblIpAddress.Text")
            lblFirstSeen.Text = Loc("lblFirstSeen.Text")
            lblLastSeen.Text = Loc("lblLastSeen.Text")
            tpApproval.Text = Loc("tpApproval.Text")
            lblStatus.Text = Loc("lblStatus.Text")
            lblDecided.Text = Loc("lblDecided.Text")
            lblDecidedBy.Text = Loc("lblDecidedBy.Text")
            lblMessage.Text = Loc("lblMessage.Text")
            lblComputerId.Text = Loc("lblComputerId.Text")
            tpAllSettings.Text = Loc("tpAllSettings.Text")
            btnClose.Text = Loc("btnClose.Text")
            btnCopyJson.Text = Loc("btnCopyJson.Text")
            Ui.FitTabs(Me, tabProperties)
        End Sub

    End Class

End Namespace
