Imports Newtonsoft.Json.Linq
Imports SdsManager.Api.Models
Imports SdsManager.Controls

Namespace Pages

    ''' <summary>
    ''' Multicast transmissions and their clients: create, start (or retry after a sender error),
    ''' stop, delete, disconnect a client; shows the UDP session the server sends each one on.
    ''' Kept up to date while shown.
    ''' </summary>
    Public Class MulticastPage

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("MulticastPage")

        Public Sub New(context As PageContext)
            MyBase.New(context)
            InitializeComponent()
            LocalizeControls()

            gridTransmissions.SetKey(Of MulticastDto)(Function(t) t.Id)
            gridTransmissions.Bind(Of MulticastDto)(colName, Function(t) t.Name)
            gridTransmissions.Bind(Of MulticastDto)(colImage, Function(t) If(String.IsNullOrEmpty(t.ImageName), Loc("UnknownImage.Label"), t.ImageName))
            gridTransmissions.Bind(Of MulticastDto)(colType, Function(t) Ui.DescribeValue("MulticastType", t.Type))
            gridTransmissions.Bind(Of MulticastDto)(colState, Function(t) Ui.DescribeValue("MulticastState", t.State),
                color:=Function(t) If(HasError(t) OrElse t.State = "Stopped", Ui.Bad, If(t.State = "Active", Ui.Good, Ui.Warn)))
            gridTransmissions.Bind(Of MulticastDto)(colCriteria, AddressOf DescribeCriteria)
            gridTransmissions.Bind(Of MulticastDto)(colClients, Function(t) t.ConnectedClients)
            gridTransmissions.Bind(Of MulticastDto)(colSession, AddressOf DescribeSession, mono:=True)
            gridTransmissions.Bind(Of MulticastDto)(colActivated, Function(t) Ui.FormatDate(t.ActivatedUtc), sortBy:=Function(t) t.ActivatedUtc)
            gridTransmissions.Bind(Of MulticastDto)(colError, Function(t) t.LastError, color:=Function(t) Ui.Bad)

            gridClients.SetKey(Of MulticastClientDto)(Function(c) c.Id)
            gridClients.Bind(Of MulticastClientDto)(colClientMac, Function(c) c.MacAddress, mono:=True)
            gridClients.Bind(Of MulticastClientDto)(colClientIp, Function(c) c.IpAddress)
            gridClients.Bind(Of MulticastClientDto)(colComputer, Function(c) c.ComputerName)
            gridClients.Bind(Of MulticastClientDto)(colPercent, Function(c) c.PercentComplete & "%")
            gridClients.Bind(Of MulticastClientDto)(colStream, Function(c) c.Stream)
            gridClients.Bind(Of MulticastClientDto)(colJoined, Function(c) Ui.FormatDate(c.JoinedUtc), sortBy:=Function(c) c.JoinedUtc)
            gridClients.Bind(Of MulticastClientDto)(colLeft, Function(c) Ui.FormatDate(c.LeftUtc), sortBy:=Function(c) c.LeftUtc)
            gridClients.Bind(Of MulticastClientDto)(colReason, Function(c) c.DisconnectReason, color:=Function(c) Ui.Bad)

            tsActions.SetGlyph(btnNew, "add_glyph")
            tsActions.SetGlyph(btnRefresh, "refresh_glyph")
            tsActions.SetGlyph(btnStart, "start_glyph")
            tsActions.SetGlyph(btnStop, "stop_glyph")
            tsActions.SetGlyph(btnDelete, "delete_glyph")
            tsActions.SetGlyph(btnDisconnect, "cancel_glyph")
            tsActions.SetShortcut(btnNew, Keys.Control Or Keys.N)
            tsActions.SetShortcut(btnDelete, Keys.Delete, gridTransmissions)

            SetSelectionLabel(lblSelectedTransmissionActions, "Transmission")
            SetupActions({btnNew, btnStart, btnStop, btnDelete, btnDisconnect}, {btnStart, btnStop, btnDelete})
            UpdateClientActions()
        End Sub

        Private Shared Function DescribeCriteria(t As MulticastDto) As Object
            Dim parts As New List(Of String)
            If t.StartClientThreshold.HasValue Then parts.Add(Loc.Format("Clients.Label", t.StartClientThreshold.Value))
            If t.StartTimeUtc.HasValue Then parts.Add(Ui.FormatDate(t.StartTimeUtc))
            Return If(parts.Count = 2, Loc.Format("Or.Label", parts(0), parts(1)), String.Concat(parts))
        End Function

        Private Shared Function HasError(t As MulticastDto) As Boolean
            Return Not String.IsNullOrEmpty(t.LastError)
        End Function

        ''' <summary>Group and port of the fastest stream, with the count of slower ones.</summary>
        Private Shared Function DescribeSession(t As MulticastDto) As Object
            If t.Session Is Nothing OrElse t.Session.Streams Is Nothing OrElse t.Session.Streams.Count = 0 Then
                Return If(t.State = "Active" AndAlso Not HasError(t), Loc("Preparing.Message"), String.Empty)
            End If
            Dim first As MulticastStreamDto = t.Session.Streams(0)
            Dim text As String = first.Address & ":" & first.Port
            If t.Session.Streams.Count > 1 Then text &= String.Format(" +{0}", t.Session.Streams.Count - 1)
            Return text
        End Function

        Private Shared Function FormatRate(kbps As Integer) As String
            Return If(kbps <= 0, Loc("Unlimited.Label"), Loc.Format("KBps.Label", kbps))
        End Function

        ''' <summary>One line on what the server sends for the transmission, or why it does not.</summary>
        Private Shared Function DescribeSessionDetail(t As MulticastDto) As String
            If t Is Nothing Then Return String.Empty
            If HasError(t) Then Return Loc.Format("SenderErrorStartRetries.Message", t.LastError)
            Dim s As MulticastSessionDto = t.Session
            If s Is Nothing Then
                Return If(t.State = "Active", Loc("ExportingImageMulticastSessionStarts.Message"), Loc("NoSessionTransmissionNotSending.Message"))
            End If
            Dim streams As IEnumerable(Of String) = If(s.Streams, New List(Of MulticastStreamDto)()).Select(
                Function(x) Loc.Format("At.Label", x.Index, x.Address, x.Port, FormatRate(x.RateKBps)))
            Return Loc.Format("SessionBlocksBytesSHA256.Message", s.SessionId, Ui.FormatBytes(s.FileLength), s.TotalBlocks, s.BlockSize, s.Sha256, String.Join("; ", streams), If(s.FallbackToUnicast, Loc("On.Label"), Loc("Off.Label")))
        End Function

        ''' <summary>The selected item, Nothing when none or several are selected.</summary>
        Private ReadOnly Property Selected As MulticastDto
            Get
                Return TryCast(gridTransmissions.SelectedItem, MulticastDto)
            End Get
        End Property

        ''' <summary>The selected transmissions that can be started: stopped or waiting ones, and active ones whose sender failed.</summary>
        Private Function Startable() As List(Of MulticastDto)
            Return gridTransmissions.SelectedItems(Of MulticastDto)().Where(Function(t As MulticastDto) t.State <> "Active" OrElse HasError(t)).ToList()
        End Function

        Private Function Stoppable() As List(Of MulticastDto)
            Return gridTransmissions.SelectedItems(Of MulticastDto)().Where(Function(t As MulticastDto) t.State = "Active").ToList()
        End Function

        ''' <summary>The selected clients that are still connected.</summary>
        Private Function ConnectedClients() As List(Of MulticastClientDto)
            Return gridClients.SelectedItems(Of MulticastClientDto)().Where(Function(c As MulticastClientDto) Not c.LeftUtc.HasValue).ToList()
        End Function

        Protected Overrides ReadOnly Property SelectionCount As Integer
            Get
                Return gridTransmissions.SelectedRows.Count
            End Get
        End Property

        Protected Overrides Sub OnSelectionChanged()
            Dim t As MulticastDto = Selected
            Dim toStart As List(Of MulticastDto) = Startable()
            Dim retry As Boolean = toStart.Count > 0 AndAlso toStart.All(Function(x As MulticastDto) x.State = "Active")
            btnStart.Enabled = toStart.Count > 0
            btnStart.Text = If(retry, Loc("Retry.Label"), Loc("btnStart.Text"))
            tsActions.SetGlyph(btnStart, If(retry, "refresh_glyph", "start_glyph"))
            btnStop.Enabled = Stoppable().Count > 0
            gridClients.SetItems(If(t Is Nothing OrElse t.Clients Is Nothing, New List(Of MulticastClientDto), t.Clients))
            lblClients.Text = If(t IsNot Nothing, Loc.Format("Clients2.Label", t.Name), If(SelectionCount > 1, Loc("SelectSingleTransmissionSeeClients.Message"), Loc("lblClients.Text")))
            lblSession.Text = DescribeSessionDetail(t)
            lblSession.ForeColor = If(t IsNot Nothing AndAlso HasError(t), Ui.Bad, Ui.Muted)
        End Sub

        Private Sub UpdateClientActions()
            btnDisconnect.Enabled = ConnectedClients().Count > 0
            Dim count As Integer = gridClients.SelectedRows.Count
            lblSelectedClientActions.Text = If(count > 1, Loc.Format("SelectedClients.Label", count), Loc("lblSelectedClientActions.Text"))
        End Sub

        Public Overrides ReadOnly Property Topics As String()
            Get
                Return {"multicast"}
            End Get
        End Property

        Public Overrides ReadOnly Property PollSeconds As Integer
            Get
                Return 5
            End Get
        End Property

        ''' <summary>The sessions of the sender are not in the database of the server, which is what it reports changes of.</summary>
        Public Overrides ReadOnly Property AlwaysPoll As Boolean
            Get
                Return True
            End Get
        End Property

        ''' <summary>The list does not always carry the clients: they are read with the selected transmission.</summary>
        Protected Overrides Async Function LoadAsync() As Task
            Dim list As Generic.List(Of MulticastDto) = Await Api.GetMulticastAsync()
            Dim selectedId As Integer? = If(Selected Is Nothing, CType(Nothing, Integer?), Selected.Id)
            If selectedId.HasValue Then
                Dim index As Integer = list.FindIndex(Function(t) t.Id = selectedId.Value)
                If index >= 0 Then list(index) = Await Api.GetTransmissionAsync(selectedId.Value)
            End If
            gridTransmissions.SetItems(list)
        End Function

        Private Sub gridTransmissions_SelectionChanged(sender As Object, e As EventArgs) Handles gridTransmissions.SelectionChanged
            UpdateActions()
        End Sub

        Private Sub gridTransmissions_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles gridTransmissions.CellClick
            ' Read the clients of the transmission just picked.
            If e.RowIndex >= 0 AndAlso SelectionCount = 1 Then RunAction(AddressOf LoadAsync)
        End Sub

        Private Sub gridClients_SelectionChanged(sender As Object, e As EventArgs) Handles gridClients.SelectionChanged
            UpdateClientActions()
        End Sub

        Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
            RunAction(AddressOf LoadAsync)
        End Sub

        Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
            RunAction(AddressOf NewTransmissionAsync)
        End Sub

        Private Sub btnStart_Click(sender As Object, e As EventArgs) Handles btnStart.Click
            Dim list As List(Of MulticastDto) = Startable()
            RunAction(Function() RunBatchAsync(list, Function(t As MulticastDto) t.Name,
                Async Function(t As MulticastDto) As Task
                    Dim started As MulticastDto = Await Api.StartTransmissionAsync(t.Id)
                    If HasError(started) Then Throw New InvalidOperationException(started.LastError)
                End Function, CountText(list.Count, "Transmission.Started")))
        End Sub

        Private Sub btnStop_Click(sender As Object, e As EventArgs) Handles btnStop.Click
            Dim list As List(Of MulticastDto) = Stoppable()
            RunAction(Function() RunBatchAsync(list, Function(t As MulticastDto) t.Name, Function(t As MulticastDto) Api.StopTransmissionAsync(t.Id), CountText(list.Count, "Transmission.Stopped")))
        End Sub

        Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
            Dim list As List(Of MulticastDto) = gridTransmissions.SelectedItems(Of MulticastDto)()
            If Not Confirm(If(list.Count = 1, Loc("DeleteTransmission.Label"), Loc("DeleteTransmissions.Label")), AskAbout("Transmission.Delete", list.Select(Function(t As MulticastDto) t.Name).ToList())) Then Exit Sub
            RunAction(Function() RunBatchAsync(list, Function(t As MulticastDto) t.Name, Function(t As MulticastDto) Api.DeleteTransmissionAsync(t.Id), CountText(list.Count, "Transmission.Deleted")))
        End Sub

        Private Sub btnDisconnect_Click(sender As Object, e As EventArgs) Handles btnDisconnect.Click
            Dim owner As MulticastDto = Selected
            Dim list As List(Of MulticastClientDto) = ConnectedClients()
            If owner Is Nothing OrElse list.Count = 0 Then Exit Sub
            RunAction(Function() RunBatchAsync(list, Function(c As MulticastClientDto) If(c.ComputerName, c.MacAddress), Function(c As MulticastClientDto) Api.DisconnectMulticastClientAsync(owner.Id, c.Id), CountText(list.Count, "Client.Disconnected")))
        End Sub

        ''' <summary>Shows the texts of the designer in the language of the program (see the [MulticastPage] section of the language files).</summary>
        Private Sub LocalizeControls()
            lblLead.Text = Loc("lblLead.Text")
            lblTransmissionsActions.Text = Loc("lblTransmissionsActions.Text")
            lblSelectedTransmissionActions.Text = Loc("lblSelectedTransmissionActions.Text")
            lblSelectedClientActions.Text = Loc("lblSelectedClientActions.Text")
            btnNew.Text = Loc("btnNew.Text")
            btnRefresh.Text = Loc("btnRefresh.Text")
            btnStart.Text = Loc("btnStart.Text")
            btnStop.Text = Loc("btnStop.Text")
            btnDelete.Text = Loc("btnDelete.Text")
            gridTransmissions.EmptyText = Loc("gridTransmissions.EmptyText")
            colName.HeaderText = Loc("colName.HeaderText")
            colImage.HeaderText = Loc("colImage.HeaderText")
            colType.HeaderText = Loc("colType.HeaderText")
            colState.HeaderText = Loc("colState.HeaderText")
            colCriteria.HeaderText = Loc("colCriteria.HeaderText")
            colClients.HeaderText = Loc("colClients.HeaderText")
            colActivated.HeaderText = Loc("colActivated.HeaderText")
            colSession.HeaderText = Loc("colSession.HeaderText")
            colError.HeaderText = Loc("colError.HeaderText")
            lblClients.Text = Loc("lblClients.Text")
            btnDisconnect.Text = Loc("btnDisconnect.Text")
            gridClients.EmptyText = Loc("gridClients.EmptyText")
            colClientMac.HeaderText = Loc("colClientMac.HeaderText")
            colComputer.HeaderText = Loc("colComputer.HeaderText")
            colPercent.HeaderText = Loc("colPercent.HeaderText")
            colJoined.HeaderText = Loc("colJoined.HeaderText")
            colLeft.HeaderText = Loc("colLeft.HeaderText")
            colStream.HeaderText = Loc("colStream.HeaderText")
            colReason.HeaderText = Loc("colReason.HeaderText")
            Ui.FitActions(tsActions)
        End Sub

    End Class

End Namespace
