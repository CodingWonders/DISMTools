Imports Newtonsoft.Json.Linq
Imports SdsManager.Api.Models
Imports SdsManager.Controls

Namespace Pages

    ''' <summary>Pending devices: approve (one or all), reject, delete records.</summary>
    Public Class PendingDevicesPage

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("PendingDevicesPage")

        Private m_ready As Boolean

        Public Sub New(context As PageContext)
            MyBase.New(context)
            InitializeComponent()
            LocalizeControls()

            cboStatus.Items.Add(Loc("All.Label"))
            cboStatus.Items.AddRange(SdsEnums.PendingStatuses.Select(Function(s As String) Ui.DescribeValue("PendingStatus", s)).ToArray())
            cboStatus.SelectedIndex = 1 + Array.IndexOf(SdsEnums.PendingStatuses, "Pending")

            gridDevices.SetKey(Of PendingDeviceDto)(Function(d) d.RequestId)
            gridDevices.Bind(Of PendingDeviceDto)(colRequest, Function(d) d.RequestId)
            gridDevices.Bind(Of PendingDeviceDto)(colMac, Function(d) d.MacAddress, mono:=True)
            gridDevices.Bind(Of PendingDeviceDto)(colGuid, Function(d) d.SmbiosGuid, mono:=True)
            gridDevices.Bind(Of PendingDeviceDto)(colArch, Function(d) d.Architecture)
            gridDevices.Bind(Of PendingDeviceDto)(colIp, Function(d) d.IpAddress)
            gridDevices.Bind(Of PendingDeviceDto)(colReportedName, Function(d) d.ReportedName)
            gridDevices.Bind(Of PendingDeviceDto)(colStatus, Function(d) Ui.DescribeValue("PendingStatus", d.Status),
                color:=Function(d) If(d.Status = "Approved", Ui.Good, If(d.Status = "Rejected", Ui.Bad, Ui.Warn)))
            gridDevices.Bind(Of PendingDeviceDto)(colFirstSeen, Function(d) Ui.FormatDate(d.FirstSeenUtc), sortBy:=Function(d) d.FirstSeenUtc)
            gridDevices.Bind(Of PendingDeviceDto)(colLastSeen, Function(d) Ui.FormatDate(d.LastSeenUtc), sortBy:=Function(d) d.LastSeenUtc)
            gridDevices.Bind(Of PendingDeviceDto)(colDecided, Function(d) If(d.DecidedUtc.HasValue, Loc.Format("By.Label", Ui.FormatDate(d.DecidedUtc), d.DecidedBy, If(String.IsNullOrEmpty(d.Message), "", " - " & d.Message)), String.Empty), sortBy:=Function(d) d.DecidedUtc)

            tsActions.SetGlyph(btnRefresh, "refresh_glyph")
            tsActions.SetGlyph(btnApproveAll, "checkmark_glyph")
            tsActions.SetGlyph(btnDeleteRecords, "delete_glyph")
            tsActions.SetGlyph(btnApprove, "enable_glyph")
            tsActions.SetGlyph(btnReject, "cancel_glyph")
            tsActions.SetGlyph(btnDelete, "delete_glyph")
            tsActions.SetShortcut(btnApprove, Keys.Control Or Keys.Enter, gridDevices)
            tsActions.SetShortcut(btnDelete, Keys.Delete, gridDevices)

            SetSelectionLabel(lblSelectedDeviceActions, "Device")
            SetupActions({btnApprove, btnReject, btnDelete, btnApproveAll, btnDeleteRecords}, {btnApprove, btnReject, btnDelete})
            m_ready = True
        End Sub

        ''' <summary>The selected item, Nothing when none or several are selected.</summary>
        Private ReadOnly Property Selected As PendingDeviceDto
            Get
                Return TryCast(gridDevices.SelectedItem, PendingDeviceDto)
            End Get
        End Property

        Protected Overrides ReadOnly Property SelectionCount As Integer
            Get
                Return gridDevices.SelectedRows.Count
            End Get
        End Property

        Protected Overrides Sub OnSelectionChanged()
            ' Only pending requests can be approved or rejected; decided ones in the selection are left alone.
            Dim pending As Boolean = SelectedPending().Count > 0
            btnApprove.Enabled = pending
            btnReject.Enabled = pending
        End Sub

        Private Function SelectedPending() As List(Of PendingDeviceDto)
            Return gridDevices.SelectedItems(Of PendingDeviceDto)().Where(Function(d As PendingDeviceDto) d.Status = "Pending").ToList()
        End Function

        Private ReadOnly Property StatusFilter As String
            Get
                Return If(cboStatus.SelectedIndex > 0, SdsEnums.PendingStatuses(cboStatus.SelectedIndex - 1), Nothing)
            End Get
        End Property

        Public Overrides ReadOnly Property Topics As String()
            Get
                Return {"pendingDevices"}
            End Get
        End Property

        Public Overrides ReadOnly Property PollSeconds As Integer
            Get
                Return 5
            End Get
        End Property

        Public Overrides ReadOnly Property CanRefresh As Boolean
            Get
                Return MyBase.CanRefresh AndAlso Not cboStatus.DroppedDown
            End Get
        End Property

        Protected Overrides Async Function LoadAsync() As Task
            gridDevices.SetItems(Await Api.GetPendingDevicesAsync(StatusFilter))
        End Function

        Private Sub cboStatus_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboStatus.SelectedIndexChanged
            If m_ready AndAlso Parent IsNot Nothing Then RunAction(AddressOf LoadAsync)
        End Sub

        Private Sub gridDevices_SelectionChanged(sender As Object, e As EventArgs) Handles gridDevices.SelectionChanged
            UpdateActions()
        End Sub

        Private Sub gridDevices_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles gridDevices.CellDoubleClick
            Dim d As PendingDeviceDto = Selected
            If e.RowIndex < 0 OrElse d Is Nothing Then Exit Sub
            Using dialog As New Dialogs.PendingDevicePropertiesDialog(d)
                dialog.ShowDialog(OwnerWindow)
            End Using
        End Sub

        Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
            RunAction(AddressOf LoadAsync)
        End Sub

        Private Sub btnApprove_Click(sender As Object, e As EventArgs) Handles btnApprove.Click
            RunAction(Function() ApproveAsync(SelectedPending()))
        End Sub

        Private Sub btnApproveAll_Click(sender As Object, e As EventArgs) Handles btnApproveAll.Click
            RunAction(Function() ApproveAsync(Nothing))
        End Sub

        Private Sub btnReject_Click(sender As Object, e As EventArgs) Handles btnReject.Click
            RunAction(AddressOf RejectAsync)
        End Sub

        Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
            RunAction(AddressOf DeleteAsync)
        End Sub

        Private Sub btnDeleteRecords_Click(sender As Object, e As EventArgs) Handles btnDeleteRecords.Click
            RunAction(AddressOf DeleteRecordsAsync)
        End Sub

        ''' <summary>Approves some devices, or every pending device when <paramref name="devices"/> is Nothing.</summary>
        Private Async Function ApproveAsync(devices As List(Of PendingDeviceDto)) As Task
            Using dialog As New Dialogs.DeviceApproveDialog(Api, devices)
                If RunDialog(dialog) Then
                    Notify(dialog.ResultMessage)
                ElseIf dialog.Changed Then
                    ShowStatus(Loc("OnlySomeRequestsWereApproved.Message"), Ui.Warn)
                Else
                    Return
                End If
            End Using
            Await LoadAsync()
        End Function

        Private Async Function RejectAsync() As Task
            Dim list As List(Of PendingDeviceDto) = SelectedPending()
            Using dialog As New Dialogs.DeviceRejectDialog(Api, list)
                If RunDialog(dialog) Then
                    Notify(CountText(list.Count, "Request.Rejected"))
                ElseIf dialog.Changed Then
                    ShowStatus(Loc("OnlySomeRequestsWereRejected.Message"), Ui.Warn)
                Else
                    Return
                End If
            End Using
            Await LoadAsync()
        End Function

        Private Async Function DeleteAsync() As Task
            Dim list As List(Of PendingDeviceDto) = gridDevices.SelectedItems(Of PendingDeviceDto)()
            If Not Confirm(If(list.Count = 1, Loc("DeleteRecord.Label"), Loc("btnDeleteRecords.Text")), AskAbout("Record.Delete", list.Select(Function(d As PendingDeviceDto) If(list.Count = 1, String.Format("{0} ({1})", d.RequestId, If(d.MacAddress, d.SmbiosGuid)), Loc.Format("Request.Label", d.RequestId, If(d.MacAddress, d.SmbiosGuid)))).ToList())) Then Return
            Await RunBatchAsync(list, Function(d As PendingDeviceDto) Loc.Format("Request2.Label", d.RequestId), Function(d As PendingDeviceDto) Api.DeletePendingAsync(d.RequestId), CountText(list.Count, "Record.Deleted"))
        End Function

        Private Async Function DeleteRecordsAsync() As Task
            Dim status As String = StatusFilter
            Dim question As String = Loc("DeleteEveryRecord.Message")
            Select Case status
                Case "Pending" : question = Loc("DeleteEveryPendingRecord.Message")
                Case "Approved" : question = Loc("DeleteEveryApprovedRecord.Message")
                Case "Rejected" : question = Loc("DeleteEveryRejectedRecord.Message")
            End Select
            If Not Confirm(Loc("DeleteDeviceRecords.Label"), question) Then Return
            Dim deleted As Integer? = Await Api.DeletePendingRecordsAsync(status)
            Notify(If(deleted.HasValue, Loc.Format("DeletedRecordS.Message", deleted.Value), Loc("RecordsDeleted.Message")))
            Await LoadAsync()
        End Function

        ''' <summary>Shows the texts of the designer in the language of the program (see the [PendingDevicesPage] section of the language files).</summary>
        Private Sub LocalizeControls()
            lblPendingDevicesActions.Text = Loc("lblPendingDevicesActions.Text")
            lblSelectedDeviceActions.Text = Loc("lblSelectedDeviceActions.Text")
            lblStatus.Text = Loc("lblStatus.Text")
            btnRefresh.Text = Loc("btnRefresh.Text")
            btnApprove.Text = Loc("btnApprove.Text")
            btnReject.Text = Loc("btnReject.Text")
            btnDelete.Text = Loc("btnDelete.Text")
            btnApproveAll.Text = Loc("btnApproveAll.Text")
            btnDeleteRecords.Text = Loc("btnDeleteRecords.Text")
            gridDevices.EmptyText = Loc("gridDevices.EmptyText")
            colRequest.HeaderText = Loc("colRequest.HeaderText")
            colMac.HeaderText = Loc("colMac.HeaderText")
            colArch.HeaderText = Loc("colArch.HeaderText")
            colReportedName.HeaderText = Loc("colReportedName.HeaderText")
            colStatus.HeaderText = Loc("colStatus.HeaderText")
            colFirstSeen.HeaderText = Loc("colFirstSeen.HeaderText")
            colLastSeen.HeaderText = Loc("colLastSeen.HeaderText")
            colDecided.HeaderText = Loc("colDecided.HeaderText")
            Ui.FitActions(tsActions)
        End Sub

    End Class

End Namespace
