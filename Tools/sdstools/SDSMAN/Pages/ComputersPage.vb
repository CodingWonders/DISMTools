Imports SdsManager.Api.Models
Imports SdsManager.Controls
Imports SdsManager.Dialogs

Namespace Pages

    ''' <summary>Known computers (prestaged and approved devices): search, add, properties (edit), unattend, AD sync, delete.</summary>
    Public Class ComputersPage

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("ComputersPage")

        Public Sub New(context As PageContext)
            MyBase.New(context)
            InitializeComponent()
            LocalizeControls()
            Ui.SetPlaceholder(txtSearch.TextBox, Loc("NameMAC.Label"))

            gridComputers.SetKey(Of ComputerDto)(Function(c) c.Id)
            gridComputers.Bind(Of ComputerDto)(colName, Function(c) c.Name)
            gridComputers.Bind(Of ComputerDto)(colDescription, Function(c) c.Description)
            gridComputers.Bind(Of ComputerDto)(colMac, Function(c) c.MacAddress, mono:=True)
            gridComputers.Bind(Of ComputerDto)(colGuid, Function(c) c.SmbiosGuid, mono:=True)
            gridComputers.Bind(Of ComputerDto)(colArch, Function(c) c.Architecture)
            gridComputers.Bind(Of ComputerDto)(colDomain, Function(c) If(c.JoinDomain, If(c.Domain, Loc("Default.Label")), Loc("NoJoin.Label")) & If(String.IsNullOrEmpty(c.OrganizationalUnit), "", " / " & c.OrganizationalUnit))
            gridComputers.Bind(Of ComputerDto)(colOrigin, Function(c) Ui.DescribeValue("ComputerOrigin", c.Origin))
            gridComputers.Bind(Of ComputerDto)(colDirectory, Function(c) DescribeSync(c.DirectorySync),
                color:=Function(c) If(c.DirectorySync = "Failed", Ui.Bad, If(c.DirectorySync = "InSync", Ui.Good, CType(Nothing, Color?))))
            gridComputers.Bind(Of ComputerDto)(colLastSeen, Function(c) Ui.FormatDate(c.LastSeenUtc), sortBy:=Function(c) c.LastSeenUtc)

            tsActions.SetGlyph(btnAdd, "add_glyph")
            tsActions.SetGlyph(btnDetails, "properties_glyph")
            tsActions.SetGlyph(btnUnattend, "document_glyph")
            tsActions.SetGlyph(btnSync, "sync_glyph")
            tsActions.SetGlyph(btnDelete, "delete_glyph")
            tsActions.SetShortcut(btnAdd, Keys.Control Or Keys.N)
            tsActions.SetShortcut(btnDetails, Keys.Alt Or Keys.Enter, gridComputers)
            tsActions.SetShortcut(btnUnattend, Keys.Control Or Keys.U, gridComputers)
            tsActions.SetShortcut(btnDelete, Keys.Delete, gridComputers)

            SetSelectionLabel(lblSelectedComputerActions, "Computer")
            SetupActions({btnAdd, btnSync, btnDelete}, {btnSync, btnDelete}, {btnDetails, btnUnattend})
        End Sub

        Private Shared Function DescribeSync(state As String) As String
            Select Case state
                Case "InSync" : Return Loc("Sync.Label")
                Case "Failed" : Return Loc("Failed.Label")
                Case Else : Return Loc("N.Label")
            End Select
        End Function

        ''' <summary>The selected item, Nothing when none or several are selected.</summary>
        Private ReadOnly Property Selected As ComputerDto
            Get
                Return TryCast(gridComputers.SelectedItem, ComputerDto)
            End Get
        End Property

        Protected Overrides ReadOnly Property SearchBox As ToolStripTextBox
            Get
                Return txtSearch
            End Get
        End Property

        Protected Overrides ReadOnly Property SelectionCount As Integer
            Get
                Return gridComputers.SelectedRows.Count
            End Get
        End Property

        Public Overrides ReadOnly Property Topics As String()
            Get
                Return {"computers"}
            End Get
        End Property

        ''' <summary>The search that the list shows, which can differ from what is being typed.</summary>
        Private m_search As String

        Protected Overrides Async Function LoadAsync() As Task
            m_search = txtSearch.Text.Trim()
            Await LoadLiveAsync()
        End Function

        Protected Overrides Async Function LoadLiveAsync() As Task
            gridComputers.SetItems(Await Api.GetComputersAsync(If(String.IsNullOrEmpty(m_search), Nothing, m_search)))
        End Function

        Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                RunAction(AddressOf LoadAsync)
            End If
        End Sub

        Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
            RunAction(AddressOf LoadAsync)
        End Sub

        Private Sub gridComputers_SelectionChanged(sender As Object, e As EventArgs) Handles gridComputers.SelectionChanged
            UpdateActions()
        End Sub

        Private Sub gridComputers_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles gridComputers.CellDoubleClick
            If e.RowIndex >= 0 Then ShowDetails()
        End Sub

        Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
            RunAction(AddressOf AddComputerAsync)
        End Sub

        Private Sub btnDetails_Click(sender As Object, e As EventArgs) Handles btnDetails.Click
            ShowDetails()
        End Sub

        Private Sub btnUnattend_Click(sender As Object, e As EventArgs) Handles btnUnattend.Click
            Dim c As ComputerDto = Selected
            If c IsNot Nothing Then RunAction(Function() PropertiesAsync(c, True))
        End Sub

        Private Sub btnSync_Click(sender As Object, e As EventArgs) Handles btnSync.Click
            RunAction(AddressOf SyncAsync)
        End Sub

        Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
            RunAction(AddressOf DeleteAsync)
        End Sub

        Private Sub ShowDetails()
            Dim c As ComputerDto = Selected
            If c IsNot Nothing Then RunAction(Function() PropertiesAsync(c))
        End Sub

        ''' <summary>The WDS-style Properties sheet; the list reloads when something was saved.</summary>
        Private Async Function PropertiesAsync(c As ComputerDto, Optional unattend As Boolean = False) As Task
            Using dialog As New ComputerPropertiesDialog(Api, c, IsAdmin)
                If unattend Then dialog.SelectUnattendTab()
                If Not RunDialog(dialog) Then Return
            End Using
            Notify(Loc("ComputerSaved.Message"))
            Await LoadAsync()
        End Function

        Private Async Function SyncAsync() As Task
            Dim list As List(Of ComputerDto) = gridComputers.SelectedItems(Of ComputerDto)()
            Await RunBatchAsync(list, Function(c As ComputerDto) c.Name,
                Async Function(c As ComputerDto) As Task
                    Dim result As ComputerDto = Await Api.SyncComputerAsync(c.Id)
                    If result IsNot Nothing AndAlso result.DirectorySync = "Failed" Then Throw New InvalidOperationException(Loc.Format("ActiveDirectorySynchronizationFailed.Label", result.DirectoryError))
                End Function, CountText(list.Count, "Computer.Synchronized"))
        End Function

        Private Async Function DeleteAsync() As Task
            Dim list As List(Of ComputerDto) = gridComputers.SelectedItems(Of ComputerDto)()
            Using dialog As New ComputerDeleteDialog(Api, list)
                If RunDialog(dialog) Then
                    Notify(CountText(list.Count, "Computer.Deleted"))
                ElseIf dialog.Changed Then
                    ShowStatus(Loc("OnlySomeComputersWereDeleted.Message"), Ui.Warn)
                Else
                    Return
                End If
            End Using
            Await LoadAsync()
        End Function

        ''' <summary>Shows the texts of the designer in the language of the program (see the [ComputersPage] section of the language files).</summary>
        Private Sub LocalizeControls()
            lblKnownComputersActions.Text = Loc("lblKnownComputersActions.Text")
            lblSelectedComputerActions.Text = Loc("lblSelectedComputerActions.Text")
            btnSearch.Text = Loc("btnSearch.Text")
            btnAdd.Text = Loc("btnAdd.Text")
            btnDetails.Text = Loc("btnDetails.Text")
            btnUnattend.Text = Loc("btnUnattend.Text")
            btnSync.Text = Loc("btnSync.Text")
            btnDelete.Text = Loc("btnDelete.Text")
            gridComputers.EmptyText = Loc("gridComputers.EmptyText")
            colName.HeaderText = Loc("colName.HeaderText")
            colDescription.HeaderText = Loc("colDescription.HeaderText")
            colMac.HeaderText = Loc("colMac.HeaderText")
            colArch.HeaderText = Loc("colArch.HeaderText")
            colDomain.HeaderText = Loc("colDomain.HeaderText")
            colOrigin.HeaderText = Loc("colOrigin.HeaderText")
            colDirectory.HeaderText = Loc("colDirectory.HeaderText")
            colLastSeen.HeaderText = Loc("colLastSeen.HeaderText")
            Ui.FitActions(tsActions)
        End Sub

    End Class

End Namespace
