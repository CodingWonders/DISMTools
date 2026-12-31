Imports SdsManager.Api.Models
Imports SdsManager.Controls

Namespace Pages

    ''' <summary>Driver groups: filters and applicability decide which packages a client receives; membership editing.</summary>
    Public Class DriverGroupsPage

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("DriverGroupsPage")

        Public Sub New(context As PageContext)
            MyBase.New(context)
            InitializeComponent()
            LocalizeControls()

            gridGroups.SetKey(Of DriverGroupDto)(Function(g) g.Id)
            gridGroups.Bind(Of DriverGroupDto)(colName, Function(g) g.Name)
            gridGroups.Bind(Of DriverGroupDto)(colDescription, Function(g) g.Description)
            gridGroups.Bind(Of DriverGroupDto)(colEnabled, Function(g) If(g.Enabled, Loc("colEnabled.HeaderText"), Loc("Disabled.Label")), color:=Function(g) If(g.Enabled, Ui.Good, Ui.Warn))
            gridGroups.Bind(Of DriverGroupDto)(colApplicability, Function(g) Ui.DescribeValue("DriverApplicability", g.Applicability))
            gridGroups.Bind(Of DriverGroupDto)(colFilters, Function(g) DescribeFilters(g.Filters))
            gridGroups.Bind(Of DriverGroupDto)(colPackages, Function(g) g.PackageCount)
            gridGroups.Bind(Of DriverGroupDto)(colCreated, Function(g) Ui.FormatDate(g.CreatedUtc), sortBy:=Function(g) g.CreatedUtc)

            tsActions.SetGlyph(btnNewGroup, "add_glyph")
            tsActions.SetGlyph(btnRefresh, "refresh_glyph")
            tsActions.SetGlyph(btnPackages, "open_folder_glyph")
            tsActions.SetGlyph(btnDetails, "properties_glyph")
            tsActions.SetGlyph(btnDelete, "delete_glyph")
            tsActions.SetShortcut(btnNewGroup, Keys.Control Or Keys.N)
            tsActions.SetShortcut(btnDetails, Keys.Alt Or Keys.Enter, gridGroups)
            tsActions.SetShortcut(btnDelete, Keys.Delete, gridGroups)

            SetSelectionLabel(lblSelectedGroupActions, "Group")
            SetupActions({btnNewGroup, btnDelete}, {btnDelete}, {btnPackages, btnDetails})
        End Sub

        Friend Shared Function DescribeFilters(filters As List(Of DriverFilterDto)) As String
            If filters Is Nothing OrElse filters.Count = 0 Then Return Loc("None.Label")
            Return String.Join("; ", filters.Select(Function(f) String.Format("{0} {1}: {2}", Ui.DescribeValue("FilterType", f.Type), Ui.DescribeValue("FilterPolicy", f.Policy), Ui.JoinList(f.Values))))
        End Function

        ''' <summary>The selected item, Nothing when none or several are selected.</summary>
        Private ReadOnly Property Selected As DriverGroupDto
            Get
                Return TryCast(gridGroups.SelectedItem, DriverGroupDto)
            End Get
        End Property

        Protected Overrides ReadOnly Property SelectionCount As Integer
            Get
                Return gridGroups.SelectedRows.Count
            End Get
        End Property

        Public Overrides ReadOnly Property Topics As String()
            Get
                Return {"driverGroups"}
            End Get
        End Property

        Protected Overrides Async Function LoadAsync() As Task
            Dim groups As List(Of DriverGroupDto) = Await Api.GetDriverGroupsAsync()
            gridGroups.SetItems(groups)
            ' Keep the group nodes of the tree in step with creates, renames and deletes.
            If Context.DriverGroupsChanged IsNot Nothing Then Context.DriverGroupsChanged.Invoke(groups)
        End Function

        Private Sub gridGroups_SelectionChanged(sender As Object, e As EventArgs) Handles gridGroups.SelectionChanged
            UpdateActions()
        End Sub

        Private Sub gridGroups_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles gridGroups.CellDoubleClick
            If e.RowIndex >= 0 Then ShowPackages()
        End Sub

        Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
            RunAction(AddressOf LoadAsync)
        End Sub

        Private Sub btnNewGroup_Click(sender As Object, e As EventArgs) Handles btnNewGroup.Click
            RunAction(AddressOf CreateAsync)
        End Sub

        Private Sub btnDetails_Click(sender As Object, e As EventArgs) Handles btnDetails.Click
            RunAction(AddressOf DetailsAsync)
        End Sub

        Private Sub btnPackages_Click(sender As Object, e As EventArgs) Handles btnPackages.Click
            ShowPackages()
        End Sub

        ''' <summary>Opens the selected group's own page (its node in the tree).</summary>
        Private Sub ShowPackages()
            Dim g As DriverGroupDto = Selected
            If g IsNot Nothing Then Navigate(PageContext.DriverGroupKey(g.Name))
        End Sub

        Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
            RunAction(AddressOf DeleteAsync)
        End Sub

        Private Async Function CreateAsync() As Task
            Using dialog As New Dialogs.DriverGroupEditDialog(Api)
                If Not RunDialog(dialog) Then Return
            End Using
            Notify(Loc("DriverGroupSaved.Message"))
            Await LoadAsync()
        End Function

        ''' <summary>The Properties sheet of the group, with its filters and packages.</summary>
        Private Async Function DetailsAsync() As Task
            Dim g As DriverGroupDto = Selected
            If g Is Nothing Then Return
            Using dialog As New Dialogs.DriverGroupPropertiesDialog(Api, g, IsAdmin)
                If Not RunDialog(dialog) Then Return
            End Using
            Notify(Loc("DriverGroupSaved.Message"))
            Await LoadAsync()
        End Function

        Private Async Function DeleteAsync() As Task
            Dim list As List(Of DriverGroupDto) = gridGroups.SelectedItems(Of DriverGroupDto)()
            Dim packages As New List(Of DriverPackageDto)()
            For Each g As DriverGroupDto In list
                packages.AddRange(Await Api.GetDriverGroupPackagesAsync(g.Name))
            Next
            Using dialog As New Dialogs.DriverGroupDeleteDialog(Api, AskAbout("Group.Delete", list.Select(Function(g As DriverGroupDto) g.Name).ToList()), list, packages)
                If RunDialog(dialog) Then
                    Notify(CountText(list.Count, "Group.Deleted"))
                ElseIf Not dialog.Changed Then
                    Return
                End If
            End Using
            Await LoadAsync()
        End Function

        ''' <summary>Shows the texts of the designer in the language of the program (see the [DriverGroupsPage] section of the language files).</summary>
        Private Sub LocalizeControls()
            lblDriverGroupsActions.Text = Loc("lblDriverGroupsActions.Text")
            lblSelectedGroupActions.Text = Loc("lblSelectedGroupActions.Text")
            btnNewGroup.Text = Loc("btnNewGroup.Text")
            btnRefresh.Text = Loc("btnRefresh.Text")
            btnDetails.Text = Loc("btnDetails.Text")
            btnPackages.Text = Loc("btnPackages.Text")
            btnDelete.Text = Loc("btnDelete.Text")
            gridGroups.EmptyText = Loc("gridGroups.EmptyText")
            colName.HeaderText = Loc("colName.HeaderText")
            colDescription.HeaderText = Loc("colDescription.HeaderText")
            colEnabled.HeaderText = Loc("colEnabled.HeaderText")
            colApplicability.HeaderText = Loc("colApplicability.HeaderText")
            colFilters.HeaderText = Loc("colFilters.HeaderText")
            colPackages.HeaderText = Loc("colPackages.HeaderText")
            colCreated.HeaderText = Loc("colCreated.HeaderText")
            Ui.FitActions(tsActions)
        End Sub

    End Class

End Namespace
