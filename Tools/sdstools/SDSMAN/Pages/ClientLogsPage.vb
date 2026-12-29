Imports SdsManager.Api.Models
Imports SdsManager.Controls

Namespace Pages

    ''' <summary>Client log entries sent by deployment clients, filtered by time, MAC, computer and level.</summary>
    Public Class ClientLogsPage

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("ClientLogsPage")

        Public Sub New(context As PageContext)
            MyBase.New(context)
            InitializeComponent()
            LocalizeControls()

            fieldsFilter.SetFields({
                FieldSpec.DateTime("from", Loc("From.Label")),
                FieldSpec.DateTime("to", Loc("To.Label")),
                FieldSpec.Text("mac", Loc("MACAddress.Label")),
                FieldSpec.Text("computer", Loc("colComputer.HeaderText")),
                FieldSpec.Choice("level", Loc("colLevel.HeaderText"), Ui.DescribeValues("LogLevel", {"Errors", "Warnings", "Info"}, Loc("Any.Label"))),
                FieldSpec.Number("take", Loc("MaxEntries.Label"), 200)})

            gridLogs.SetKey(Of ClientLogEntry)(Function(e) e.Id)
            gridLogs.Bind(Of ClientLogEntry)(colTime, Function(e) Ui.FormatDate(e.TimestampUtc), sortBy:=Function(e) e.TimestampUtc)
            gridLogs.Bind(Of ClientLogEntry)(colLevel, Function(e) Ui.DescribeValue("LogLevel", e.Level),
                color:=Function(e) If(e.Level = "Errors", Ui.Bad, If(e.Level = "Warnings", Ui.Warn, CType(Nothing, Color?))))
            gridLogs.Bind(Of ClientLogEntry)(colMac, Function(e) e.MacAddress, mono:=True)
            gridLogs.Bind(Of ClientLogEntry)(colIp, Function(e) e.IpAddress)
            gridLogs.Bind(Of ClientLogEntry)(colComputer, Function(e) e.ComputerName)
            gridLogs.Bind(Of ClientLogEntry)(colPhase, Function(e) e.Phase)
            gridLogs.Bind(Of ClientLogEntry)(colImage, Function(e) e.ImageName)
            gridLogs.Bind(Of ClientLogEntry)(colMessage, Function(e) e.Message)

            tsActions.SetGlyph(btnQuery, "search_glyph")
            tsActions.SetGlyph(btnDetails, "info_glyph")
            tsActions.SetShortcut(btnDetails, Keys.Alt Or Keys.Enter, gridLogs)

            SetSelectionLabel(lblSelectedEntryActions, "Entry")
            SetupActions(Nothing, {btnDetails})
            IsInitialized = True
        End Sub

        Protected Overrides ReadOnly Property SelectionCount As Integer
            Get
                Return gridLogs.SelectedRows.Count
            End Get
        End Property

        Public Overrides ReadOnly Property Topics As String()
            Get
                Return {"clientLogs"}
            End Get
        End Property

        ''' <summary>Reads the entries with the filter that the list shows, which can differ from what is being typed.</summary>
        Private m_query As Func(Of Task(Of List(Of ClientLogEntry)))

        Protected Overrides Async Function LoadAsync() As Task
            Dim take As Integer? = CType(fieldsFilter.GetValue("take"), Integer?)
            Dim fromUtc As Date? = CType(fieldsFilter.GetValue("from"), Date?)
            Dim toUtc As Date? = CType(fieldsFilter.GetValue("to"), Date?)
            Dim mac As String = fieldsFilter.GetString("mac")
            Dim computer As String = fieldsFilter.GetString("computer")
            Dim level As String = fieldsFilter.GetString("level")
            m_query = Function() Api.GetClientLogsAsync(fromUtc, toUtc, mac, computer, level, If(take, 200))
            Await LoadLiveAsync()
        End Function

        Protected Overrides Async Function LoadLiveAsync() As Task
            If m_query IsNot Nothing Then gridLogs.SetItems(Await m_query())
        End Function

        Private Sub fieldsFilter_Resize(sender As Object, e As EventArgs) Handles fieldsFilter.Resize
            If Not IsInitialized Then Exit Sub
            Dim wanted As Integer = fieldsFilter.GetPreferredSize(New Size(fieldsFilter.Width, 0)).Height
            If fieldsFilter.Height <> wanted Then fieldsFilter.Height = wanted
        End Sub

        Private Sub btnQuery_Click(sender As Object, e As EventArgs) Handles btnQuery.Click
            RunAction(AddressOf LoadAsync)
        End Sub

        Private Sub gridLogs_SelectionChanged(sender As Object, e As EventArgs) Handles gridLogs.SelectionChanged
            UpdateActions()
        End Sub

        Private Sub gridLogs_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles gridLogs.CellDoubleClick
            If e.RowIndex >= 0 Then ShowDetails()
        End Sub

        Private Sub btnDetails_Click(sender As Object, e As EventArgs) Handles btnDetails.Click
            ShowDetails()
        End Sub

        Private Sub ShowDetails()
            Dim list As List(Of ClientLogEntry) = gridLogs.SelectedItems(Of ClientLogEntry)()
            If list.Count = 1 Then Ui.ShowObject(OwnerWindow, Loc.Format("LogEntry.Label", list(0).Id), list(0))
            If list.Count > 1 Then Ui.ShowObject(OwnerWindow, Loc.Format("LogEntries.Label", list.Count), list)
        End Sub

        ''' <summary>Shows the texts of the designer in the language of the program (see the [ClientLogsPage] section of the language files).</summary>
        Private Sub LocalizeControls()
            lblLogEntriesActions.Text = Loc("lblLogEntriesActions.Text")
            lblSelectedEntryActions.Text = Loc("lblSelectedEntryActions.Text")
            btnQuery.Text = Loc("btnQuery.Text")
            btnDetails.Text = Loc("btnDetails.Text")
            gridLogs.EmptyText = Loc("gridLogs.EmptyText")
            colTime.HeaderText = Loc("colTime.HeaderText")
            colLevel.HeaderText = Loc("colLevel.HeaderText")
            colMac.HeaderText = Loc("colMac.HeaderText")
            colComputer.HeaderText = Loc("colComputer.HeaderText")
            colPhase.HeaderText = Loc("colPhase.HeaderText")
            colImage.HeaderText = Loc("colImage.HeaderText")
            colMessage.HeaderText = Loc("colMessage.HeaderText")
            Ui.FitActions(tsActions)
        End Sub

    End Class

End Namespace
