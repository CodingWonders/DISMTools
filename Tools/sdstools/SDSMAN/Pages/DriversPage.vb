Imports Newtonsoft.Json.Linq
Imports SdsManager.Api.Models
Imports SdsManager.Controls

Namespace Pages

    ''' <summary>Driver packages: filter, import (server path or ZIP upload), properties (rename, groups), enable, add to a group, delete.</summary>
    Public Class DriversPage

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("DriversPage")

        Private m_groups As New List(Of DriverGroupDto)
        Private m_loadingFilters As Boolean

        Public Sub New(context As PageContext)
            MyBase.New(context)
            InitializeComponent()
            LocalizeControls()

            cboArchitecture.Items.Add(Loc("Any.Label"))
            cboArchitecture.Items.AddRange(SdsEnums.Architectures)
            cboArchitecture.SelectedIndex = 0
            cboDriverGroup.Items.Add(Loc("Any.Label"))
            cboDriverGroup.SelectedIndex = 0
            cboEnabled.Items.AddRange({Loc("Any.Label"), Loc("Enabled.Label"), Loc("Disabled.Label")})
            cboEnabled.SelectedIndex = 0
            Ui.SetPlaceholder(txtClass.TextBox, Loc("NetSCSIAdapter.Message"))
            Ui.SetPlaceholder(txtSearch.TextBox, Loc("NameProviderHardwareId.Label"))

            gridDrivers.SetKey(Of DriverPackageDto)(Function(p) p.Id)
            gridDrivers.Bind(Of DriverPackageDto)(colName, Function(p) p.DisplayName)
            gridDrivers.Bind(Of DriverPackageDto)(colFolder, Function(p) p.FolderName, mono:=True)
            gridDrivers.Bind(Of DriverPackageDto)(colInf, Function(p) p.InfName)
            gridDrivers.Bind(Of DriverPackageDto)(colClass, Function(p) p.ClassName)
            gridDrivers.Bind(Of DriverPackageDto)(colProvider, Function(p) p.Provider)
            gridDrivers.Bind(Of DriverPackageDto)(colVersion, Function(p) p.Version & If(String.IsNullOrEmpty(p.DriverDate), "", " (" & p.DriverDate & ")"))
            gridDrivers.Bind(Of DriverPackageDto)(colArch, Function(p) p.Architecture)
            gridDrivers.Bind(Of DriverPackageDto)(colHardwareIds, Function(p) p.HardwareIdCount)
            gridDrivers.Bind(Of DriverPackageDto)(colSize, Function(p) Ui.FormatBytes(p.SizeBytes), sortBy:=Function(p) p.SizeBytes)
            gridDrivers.Bind(Of DriverPackageDto)(colGroups, Function(p) Ui.JoinList(p.Groups))
            gridDrivers.Bind(Of DriverPackageDto)(colState,
                Function(p) String.Join(", ", {If(p.Enabled, Loc("Enabled.Label"), Loc("Disabled.Label")), If(p.Signed, Loc("Signed.Label"), Loc("Unsigned.Label")), If(p.BootCritical, Loc("BootCritical.Label"), Nothing)}.Where(Function(s) s IsNot Nothing)),
                color:=Function(p) If(Not p.Enabled OrElse Not p.Signed, Ui.Warn, CType(Nothing, Color?)))

            tsActions.SetGlyph(btnImport, "file_glyph")
            tsActions.SetGlyph(btnAddPack, "download_glyph")
            tsActions.SetGlyph(btnRefresh, "refresh_glyph")
            tsActions.SetGlyph(btnDetails, "properties_glyph")
            tsActions.SetGlyph(btnAddToGroup, "folder_glyph")
            tsActions.SetGlyph(btnDelete, "delete_glyph")
            tsActions.SetShortcut(btnImport, Keys.Control Or Keys.N)
            tsActions.SetShortcut(btnAddPack, Keys.Control Or Keys.Shift Or Keys.N)
            tsActions.SetShortcut(btnDetails, Keys.Alt Or Keys.Enter, gridDrivers)
            tsActions.SetShortcut(btnToggle, Keys.Control Or Keys.E, gridDrivers)
            tsActions.SetShortcut(btnAddToGroup, Keys.Control Or Keys.G, gridDrivers)
            tsActions.SetShortcut(btnDelete, Keys.Delete, gridDrivers)

            SetSelectionLabel(lblSelectedPackageActions, "Package")
            SetupActions({btnImport, btnAddPack, btnToggle, btnAddToGroup, btnDelete},
                         {btnToggle, btnAddToGroup, btnDelete}, {btnDetails})
            If IsAdmin Then
                gridDrivers.DragItems = True
                Dim fileTarget As New FileDropTarget(Me, {".zip", Services.DriverPackFiles.PackExtension},
                    Sub(file As String, location As Point) RunAction(Function() If(file.EndsWith(".zip", StringComparison.OrdinalIgnoreCase), AddDriversAsync(file), AddDriverPackAsync(file))))
            End If
        End Sub

        ''' <summary>The selected item, Nothing when none or several are selected.</summary>
        Private ReadOnly Property Selected As DriverPackageDto
            Get
                Return TryCast(gridDrivers.SelectedItem, DriverPackageDto)
            End Get
        End Property

        Protected Overrides ReadOnly Property SearchBox As ToolStripTextBox
            Get
                Return txtSearch
            End Get
        End Property

        Protected Overrides ReadOnly Property SelectionCount As Integer
            Get
                Return gridDrivers.SelectedRows.Count
            End Get
        End Property

        Protected Overrides Sub OnSelectionChanged()
            ' With enabled and disabled packages selected, the enabled ones are disabled.
            Dim list As List(Of DriverPackageDto) = gridDrivers.SelectedItems(Of DriverPackageDto)()
            Dim enable As Boolean = list.Count > 0 AndAlso list.All(Function(p As DriverPackageDto) Not p.Enabled)
            btnToggle.Text = If(enable, Loc("Enable.Label"), Loc("btnToggle.Text"))
            tsActions.SetGlyph(btnToggle, If(enable, "enable_glyph", "disable_glyph"))
        End Sub

        Public Overrides ReadOnly Property Topics As String()
            Get
                Return {"drivers", "driverGroups"}
            End Get
        End Property

        Public Overrides ReadOnly Property CanRefresh As Boolean
            Get
                Return MyBase.CanRefresh AndAlso Not cboArchitecture.DroppedDown AndAlso Not cboDriverGroup.DroppedDown AndAlso Not cboEnabled.DroppedDown
            End Get
        End Property

        ''' <summary>Reads the packages with the filters that the list shows, which can differ from what is being typed.</summary>
        Private m_query As Func(Of Task(Of List(Of DriverPackageDto)))

        Protected Overrides Async Function LoadLiveAsync() As Task
            Dim before As List(Of DriverGroupDto) = m_groups
            m_groups = Await Api.GetDriverGroupsAsync()
            If Not m_groups.Select(Function(g As DriverGroupDto) g.Name).SequenceEqual(before.Select(Function(g As DriverGroupDto) g.Name)) Then ShowGroupFilter()
            If m_query IsNot Nothing Then gridDrivers.SetItems(Await m_query())
        End Function

        Protected Overrides Async Function LoadAsync() As Task
            m_groups = Await Api.GetDriverGroupsAsync()
            ShowGroupFilter()
            Await LoadPackagesAsync()
        End Function

        ''' <summary>Lists the driver groups in their filter, which keeps its choice.</summary>
        Private Sub ShowGroupFilter()
            Dim current As String = If(cboDriverGroup.SelectedIndex > 0, CStr(cboDriverGroup.SelectedItem), Nothing)
            m_loadingFilters = True
            Try
                cboDriverGroup.Items.Clear()
                cboDriverGroup.Items.Add(Loc("Any.Label"))
                For Each g As DriverGroupDto In m_groups
                    cboDriverGroup.Items.Add(g.Name)
                Next
                cboDriverGroup.SelectedIndex = Math.Max(0, If(current Is Nothing, 0, cboDriverGroup.Items.IndexOf(current)))
            Finally
                m_loadingFilters = False
            End Try
        End Sub

        Private Async Function LoadPackagesAsync() As Task
            Dim enabled As Boolean? = Nothing
            If cboEnabled.SelectedIndex = 1 Then enabled = True
            If cboEnabled.SelectedIndex = 2 Then enabled = False
            Dim architecture As String = If(cboArchitecture.SelectedIndex > 0, CStr(cboArchitecture.SelectedItem), Nothing)
            Dim driverClass As String = NullIfEmpty(txtClass.Text)
            Dim group As String = If(cboDriverGroup.SelectedIndex > 0, CStr(cboDriverGroup.SelectedItem), Nothing)
            Dim search As String = NullIfEmpty(txtSearch.Text)
            m_query = Function() Api.GetDriversAsync(architecture, driverClass, group, search, enabled)
            gridDrivers.SetItems(Await m_query())
        End Function

        Private Shared Function NullIfEmpty(text As String) As String
            Return If(String.IsNullOrWhiteSpace(text), Nothing, text.Trim())
        End Function

#Region "Event handlers"

        Private Sub Filter_Changed(sender As Object, e As EventArgs) Handles cboArchitecture.SelectedIndexChanged, cboDriverGroup.SelectedIndexChanged, cboEnabled.SelectedIndexChanged
            If Not m_loadingFilters AndAlso Api IsNot Nothing AndAlso Parent IsNot Nothing Then RunAction(AddressOf LoadPackagesAsync)
        End Sub

        Private Sub FilterText_KeyDown(sender As Object, e As KeyEventArgs) Handles txtClass.KeyDown, txtSearch.KeyDown
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                RunAction(AddressOf LoadPackagesAsync)
            End If
        End Sub

        Private Sub btnApplyFilters_Click(sender As Object, e As EventArgs) Handles btnApplyFilters.Click
            RunAction(AddressOf LoadPackagesAsync)
        End Sub

        Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
            RunAction(AddressOf LoadAsync)
        End Sub

        Private Sub gridDrivers_SelectionChanged(sender As Object, e As EventArgs) Handles gridDrivers.SelectionChanged
            UpdateActions()
        End Sub

        Private Sub gridDrivers_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles gridDrivers.CellDoubleClick
            If e.RowIndex >= 0 Then RunAction(AddressOf DetailsAsync)
        End Sub

        Private Sub gridDrivers_ItemsDragged(sender As Object, e As EventArgs) Handles gridDrivers.ItemsDragged
            DragPackages(gridDrivers, Nothing)
        End Sub

        Private Sub btnImport_Click(sender As Object, e As EventArgs) Handles btnImport.Click
            RunAction(Function() AddDriversAsync(Nothing))
        End Sub

        Private Sub btnAddPack_Click(sender As Object, e As EventArgs) Handles btnAddPack.Click
            RunAction(Function() AddDriverPackAsync(Nothing))
        End Sub

        Private Sub btnDetails_Click(sender As Object, e As EventArgs) Handles btnDetails.Click
            RunAction(AddressOf DetailsAsync)
        End Sub

        Private Sub btnToggle_Click(sender As Object, e As EventArgs) Handles btnToggle.Click
            RunAction(AddressOf ToggleAsync)
        End Sub

        Private Sub btnAddToGroup_Click(sender As Object, e As EventArgs) Handles btnAddToGroup.Click
            RunAction(AddressOf AddToGroupAsync)
        End Sub

        Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
            RunAction(AddressOf DeleteAsync)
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

        Private Async Function ToggleAsync() As Task
            Dim list As List(Of DriverPackageDto) = gridDrivers.SelectedItems(Of DriverPackageDto)()
            Dim enable As Boolean = list.All(Function(p As DriverPackageDto) Not p.Enabled)
            list = list.Where(Function(p As DriverPackageDto) p.Enabled <> enable).ToList()
            Await RunBatchAsync(list, Function(p As DriverPackageDto) p.DisplayName,
                Function(p As DriverPackageDto) Api.UpdateDriverAsync(p.Id, New JObject From {{"enabled", enable}}),
                CountText(list.Count, If(enable, "Package.Enabled", "Package.Disabled")))
        End Function

        Private Async Function AddToGroupAsync() As Task
            Dim list As List(Of DriverPackageDto) = gridDrivers.SelectedItems(Of DriverPackageDto)()
            ' The groups that lack at least one of the packages.
            Dim candidates As List(Of String) = m_groups.Select(Function(g) g.Name).Where(Function(n) list.Any(Function(p As DriverPackageDto) p.Groups Is Nothing OrElse Not p.Groups.Contains(n))).ToList()
            If candidates.Count = 0 Then Throw New InvalidOperationException(If(m_groups.Count = 0, Loc("CreateDriverGroupFirst.Message"), If(list.Count = 1, Loc("PackageAlreadyEveryDriverGroup.Message"), Loc("PackagesAreAlreadyEveryDriver.Message"))))
            Using dialog As New Dialogs.DriverAddToGroupDialog(Api, list, candidates)
                If Not RunDialog(dialog) Then Return
            End Using
            Notify(CountText(list.Count, "Package.Added"))
            Await LoadPackagesAsync()
        End Function

        Private Async Function DeleteAsync() As Task
            Dim list As List(Of DriverPackageDto) = gridDrivers.SelectedItems(Of DriverPackageDto)()
            If Not Confirm(If(list.Count = 1, Loc("DeleteDriverPackage.Label"), Loc("DeleteDriverPackages.Label")), AskAbout("Package.Delete", list.Select(Function(p As DriverPackageDto) p.FolderName).ToList(),
                           If(list.Count = 1, Loc("FolderDeletedToo.Message"), Loc("TheirFoldersAreDeletedToo.Message")))) Then Return
            Await RunBatchAsync(list, Function(p As DriverPackageDto) p.DisplayName, Function(p As DriverPackageDto) Api.DeleteDriverAsync(p.Id), CountText(list.Count, "Package.Deleted"))
        End Function

        ''' <summary>Shows the texts of the designer in the language of the program (see the [DriversPage] section of the language files).</summary>
        Private Sub LocalizeControls()
            lblDriverPackagesActions.Text = Loc("lblDriverPackagesActions.Text")
            lblSelectedPackageActions.Text = Loc("lblSelectedPackageActions.Text")
            btnImport.Text = Loc("btnImport.Text")
            btnAddPack.Text = Loc("btnAddPack.Text")
            btnRefresh.Text = Loc("btnRefresh.Text")
            btnDetails.Text = Loc("btnDetails.Text")
            btnToggle.Text = Loc("btnToggle.Text")
            btnAddToGroup.Text = Loc("btnAddToGroup.Text")
            btnDelete.Text = Loc("btnDelete.Text")
            lblArchitecture.Text = Loc("lblArchitecture.Text")
            lblClass.Text = Loc("lblClass.Text")
            lblDriverGroup.Text = Loc("lblDriverGroup.Text")
            lblEnabled.Text = Loc("lblEnabled.Text")
            btnApplyFilters.Text = Loc("btnApplyFilters.Text")
            gridDrivers.EmptyText = Loc("gridDrivers.EmptyText")
            colName.HeaderText = Loc("colName.HeaderText")
            colFolder.HeaderText = Loc("colFolder.HeaderText")
            colClass.HeaderText = Loc("colClass.HeaderText")
            colProvider.HeaderText = Loc("colProvider.HeaderText")
            colVersion.HeaderText = Loc("colVersion.HeaderText")
            colArch.HeaderText = Loc("colArch.HeaderText")
            colHardwareIds.HeaderText = Loc("colHardwareIds.HeaderText")
            colSize.HeaderText = Loc("colSize.HeaderText")
            colGroups.HeaderText = Loc("colGroups.HeaderText")
            colState.HeaderText = Loc("colState.HeaderText")
            Ui.FitActions(tsActions)
        End Sub

    End Class

End Namespace
