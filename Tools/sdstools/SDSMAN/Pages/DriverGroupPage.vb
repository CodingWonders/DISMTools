Imports SdsManager.Api.Models
Imports SdsManager.Controls

Namespace Pages

    ''' <summary>
    ''' The driver packages of one driver group (a tree node of its own): add packages to the
    ''' group, remove them from it, details, and the properties of the group itself.
    ''' </summary>
    Public Class DriverGroupPage

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("DriverGroupPage")

        Private ReadOnly m_groupName As String

        Public Sub New(context As PageContext, groupName As String)
            MyBase.New(context)
            InitializeComponent()
            LocalizeControls()
            m_groupName = groupName

            gridPackages.SetKey(Of DriverPackageDto)(Function(p) p.Id)
            gridPackages.Bind(Of DriverPackageDto)(colName, Function(p) p.DisplayName)
            gridPackages.Bind(Of DriverPackageDto)(colFolder, Function(p) p.FolderName, mono:=True)
            gridPackages.Bind(Of DriverPackageDto)(colInf, Function(p) p.InfName)
            gridPackages.Bind(Of DriverPackageDto)(colClass, Function(p) p.ClassName)
            gridPackages.Bind(Of DriverPackageDto)(colProvider, Function(p) p.Provider)
            gridPackages.Bind(Of DriverPackageDto)(colVersion, Function(p) p.Version & If(String.IsNullOrEmpty(p.DriverDate), "", " (" & p.DriverDate & ")"))
            gridPackages.Bind(Of DriverPackageDto)(colArch, Function(p) p.Architecture)
            gridPackages.Bind(Of DriverPackageDto)(colSize, Function(p) Ui.FormatBytes(p.SizeBytes), sortBy:=Function(p) p.SizeBytes)
            gridPackages.Bind(Of DriverPackageDto)(colState,
                Function(p) String.Join(", ", {If(p.Enabled, Loc("Enabled.Label"), Loc("Disabled.Label")), If(p.Signed, Loc("Signed.Label"), Loc("Unsigned.Label")), If(p.BootCritical, Loc("BootCritical.Label"), Nothing)}.Where(Function(s) s IsNot Nothing)),
                color:=Function(p) If(Not p.Enabled OrElse Not p.Signed, Ui.Warn, CType(Nothing, Color?)))

            tsActions.SetGlyph(btnAddPackages, "add_glyph")
            tsActions.SetGlyph(btnRefresh, "refresh_glyph")
            tsActions.SetGlyph(btnGroupProperties, "properties_glyph")
            tsActions.SetGlyph(btnDetails, "properties_glyph")
            tsActions.SetGlyph(btnRemove, "cancel_glyph")
            tsActions.SetShortcut(btnAddPackages, Keys.Control Or Keys.N)
            tsActions.SetShortcut(btnGroupProperties, Keys.Control Or Keys.P)
            tsActions.SetShortcut(btnDetails, Keys.Alt Or Keys.Enter, gridPackages)
            tsActions.SetShortcut(btnRemove, Keys.Delete, gridPackages)

            SetSelectionLabel(lblSelectedPackageActions, "Package")
            SetupActions({btnAddPackages, btnRemove}, {btnRemove}, {btnDetails})
            gridPackages.DragItems = IsAdmin
        End Sub

        ''' <summary>The driver group whose packages this page shows.</summary>
        Public ReadOnly Property GroupName As String
            Get
                Return m_groupName
            End Get
        End Property

        ''' <summary>The selected item, Nothing when none or several are selected.</summary>
        Private ReadOnly Property Selected As DriverPackageDto
            Get
                Return TryCast(gridPackages.SelectedItem, DriverPackageDto)
            End Get
        End Property

        Protected Overrides ReadOnly Property SelectionCount As Integer
            Get
                Return gridPackages.SelectedRows.Count
            End Get
        End Property

        Private Function FindGroup(groups As List(Of DriverGroupDto)) As DriverGroupDto
            Return groups.FirstOrDefault(Function(g As DriverGroupDto) String.Equals(g.Name, m_groupName, StringComparison.OrdinalIgnoreCase))
        End Function

        Public Overrides ReadOnly Property Topics As String()
            Get
                Return {"driverGroups", "drivers"}
            End Get
        End Property

        Protected Overrides Async Function LoadAsync() As Task
            Dim groups As List(Of DriverGroupDto) = Await Api.GetDriverGroupsAsync()
            Dim group As DriverGroupDto = FindGroup(groups)
            btnGroupProperties.Enabled = group IsNot Nothing
            If group Is Nothing Then
                lblLead.Text = Loc.Format("DriverGroupNoLongerExists.Message", m_groupName)
                gridPackages.SetItems(New DriverPackageDto() {})
                Return
            End If
            lblLead.Text = Loc.Format("Filters.Label", group.Name, If(String.IsNullOrEmpty(group.Description), "", " - " & group.Description), If(group.Enabled, Loc("Enabled.Label"), Loc("Disabled.Label")), If(group.Applicability = "All", Loc("AllPackages.Label"), Loc("MatchingPackages.Label")), DriverGroupsPage.DescribeFilters(group.Filters))
            gridPackages.SetItems(Await Api.GetDriverGroupPackagesAsync(m_groupName))
            ' Package counts in the tree's tooltips follow membership changes.
            If Context.DriverGroupsChanged IsNot Nothing Then Context.DriverGroupsChanged.Invoke(groups)
        End Function

#Region "Event handlers"

        Private Sub gridPackages_SelectionChanged(sender As Object, e As EventArgs) Handles gridPackages.SelectionChanged
            UpdateActions()
        End Sub

        Private Sub gridPackages_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles gridPackages.CellDoubleClick
            If e.RowIndex >= 0 Then RunAction(AddressOf DetailsAsync)
        End Sub

        Private Sub gridPackages_ItemsDragged(sender As Object, e As EventArgs) Handles gridPackages.ItemsDragged
            DragPackages(gridPackages, m_groupName)
        End Sub

        Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
            RunAction(AddressOf LoadAsync)
        End Sub

        Private Sub btnAddPackages_Click(sender As Object, e As EventArgs) Handles btnAddPackages.Click
            RunAction(AddressOf AddPackagesAsync)
        End Sub

        Private Sub btnGroupProperties_Click(sender As Object, e As EventArgs) Handles btnGroupProperties.Click
            RunAction(AddressOf GroupPropertiesAsync)
        End Sub

        Private Sub btnDetails_Click(sender As Object, e As EventArgs) Handles btnDetails.Click
            RunAction(AddressOf DetailsAsync)
        End Sub

        Private Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
            RunAction(AddressOf RemoveAsync)
        End Sub

#End Region

        ''' <summary>The WDS-style Properties sheet of the package, with its hardware ids (the list does not carry them).</summary>
        Private Async Function DetailsAsync() As Task
            Dim p As DriverPackageDto = Selected
            If p Is Nothing Then Return
            Dim full As DriverPackageDto = Await Api.GetDriverAsync(p.Id)
            Using dialog As New Dialogs.DriverPackagePropertiesDialog(Api, full, IsAdmin)
                If Not RunDialog(dialog) Then Return
            End Using
            Notify(Loc("DriverPackageSaved.Message"))
            Await LoadAsync()
        End Function

        ''' <summary>The Properties sheet of the group. When it gets another name, the page of the new name is opened.</summary>
        Private Async Function GroupPropertiesAsync() As Task
            Dim group As DriverGroupDto = FindGroup(Await Api.GetDriverGroupsAsync())
            If group Is Nothing Then Throw New InvalidOperationException(Loc.Format("DriverGroupNoLongerExists.Message", m_groupName))
            Dim name As String
            Using dialog As New Dialogs.DriverGroupPropertiesDialog(Api, group, IsAdmin)
                If Not RunDialog(dialog) Then Return
                name = dialog.GroupName
            End Using
            If String.Equals(name, m_groupName, StringComparison.Ordinal) Then
                Notify(Loc("DriverGroupSaved.Message"))
                Await LoadAsync()
                Return
            End If
            ' The tree closes this page, whose group is gone, and gets a node for the new name.
            Dim groups As List(Of DriverGroupDto) = Await Api.GetDriverGroupsAsync()
            If Context.DriverGroupsChanged IsNot Nothing Then Context.DriverGroupsChanged.Invoke(groups)
            Navigate(PageContext.DriverGroupKey(name))
        End Function

        ''' <summary>Lists the packages that are not in the group yet; the ticked ones are added.</summary>
        Private Async Function AddPackagesAsync() As Task
            Dim membersTask As Task(Of List(Of DriverPackageDto)) = Api.GetDriverGroupPackagesAsync(m_groupName)
            Dim allTask As Task(Of List(Of DriverPackageDto)) = Api.GetDriversAsync()
            Dim members As Generic.List(Of DriverPackageDto) = Await membersTask
            Dim all As Generic.List(Of DriverPackageDto) = Await allTask
            Dim memberIds As HashSet(Of String) = New HashSet(Of String)(members.Select(Function(p) p.Id))
            Dim others As Generic.List(Of DriverPackageDto) = all.Where(Function(p) Not memberIds.Contains(p.Id)).ToList()
            If others.Count = 0 Then
                Throw New InvalidOperationException(If(all.Count = 0, Loc("ThereAreNoDriverPackages.Message"), Loc("EveryDriverPackageAlreadyGroup.Message")))
            End If

            Using dialog As New Dialogs.DriverGroupAddPackagesDialog(Api, m_groupName, others)
                If Not RunDialog(dialog) Then Return
            End Using
            Notify(Loc("PackagesAddedGroup.Message"))
            Await LoadAsync()
        End Function

        Private Async Function RemoveAsync() As Task
            Dim list As List(Of DriverPackageDto) = gridPackages.SelectedItems(Of DriverPackageDto)()
            If list.Count = 0 Then Return
            If Not Confirm(Loc("btnRemove.Text"), AskAbout("Package.Remove", list.Select(Function(p As DriverPackageDto) p.DisplayName).ToList(),
                           Loc.Format(If(list.Count = 1, "LeavesGroupPackageItselfKept.Message", "TheyLeaveGroupPackagesThemselves.Message"), m_groupName))) Then Return
            Await Api.RemoveDriverGroupPackagesAsync(m_groupName, list.Select(Function(p As DriverPackageDto) p.Id))
            Notify(CountText(list.Count, "Package.Removed"))
            Await LoadAsync()
        End Function

        ''' <summary>Shows the texts of the designer in the language of the program (see the [DriverGroupPage] section of the language files).</summary>
        Private Sub LocalizeControls()
            lblLead.Text = Loc("lblLead.Text")
            lblDriverGroupActions.Text = Loc("lblDriverGroupActions.Text")
            lblSelectedPackageActions.Text = Loc("lblSelectedPackageActions.Text")
            btnAddPackages.Text = Loc("btnAddPackages.Text")
            btnRefresh.Text = Loc("btnRefresh.Text")
            btnGroupProperties.Text = Loc("btnGroupProperties.Text")
            btnDetails.Text = Loc("btnDetails.Text")
            btnRemove.Text = Loc("btnRemove.Text")
            gridPackages.EmptyText = Loc("gridPackages.EmptyText")
            colName.HeaderText = Loc("colName.HeaderText")
            colFolder.HeaderText = Loc("colFolder.HeaderText")
            colClass.HeaderText = Loc("colClass.HeaderText")
            colProvider.HeaderText = Loc("colProvider.HeaderText")
            colVersion.HeaderText = Loc("colVersion.HeaderText")
            colArch.HeaderText = Loc("colArch.HeaderText")
            colSize.HeaderText = Loc("colSize.HeaderText")
            colState.HeaderText = Loc("colState.HeaderText")
            Ui.FitActions(tsActions)
        End Sub

    End Class

End Namespace
