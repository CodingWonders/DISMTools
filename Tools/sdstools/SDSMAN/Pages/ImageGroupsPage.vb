Imports Newtonsoft.Json.Linq
Imports SdsManager.Api.Models
Imports SdsManager.Controls

Namespace Pages

    ''' <summary>Image groups (folders under IMAGES, each with one Res.RWM): create, edit, permissions, compact, delete.</summary>
    Public Class ImageGroupsPage

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("ImageGroupsPage")

        Public Sub New(context As PageContext)
            MyBase.New(context)
            InitializeComponent()
            LocalizeControls()

            gridGroups.SetKey(Of ImageGroupDto)(Function(g) g.Id)
            gridGroups.Bind(Of ImageGroupDto)(colName, Function(g) g.Name)
            gridGroups.Bind(Of ImageGroupDto)(colDescription, Function(g) g.Description)
            gridGroups.Bind(Of ImageGroupDto)(colImages, Function(g) g.ImageCount)
            gridGroups.Bind(Of ImageGroupDto)(colResource, Function(g) Ui.FormatBytes(g.ResourceFileBytes), sortBy:=Function(g) g.ResourceFileBytes)
            gridGroups.Bind(Of ImageGroupDto)(colUncPath, Function(g) g.UncPath, mono:=True)
            gridGroups.Bind(Of ImageGroupDto)(colModified, Function(g) Ui.FormatDate(g.ModifiedUtc), sortBy:=Function(g) g.ModifiedUtc)

            tsActions.SetGlyph(btnNewGroup, "add_glyph")
            tsActions.SetGlyph(btnAddImages, "file_glyph")
            tsActions.SetGlyph(btnRefresh, "refresh_glyph")
            tsActions.SetGlyph(btnShowImages, "open_folder_glyph")
            tsActions.SetGlyph(btnEdit, "edit_glyph")
            tsActions.SetGlyph(btnPermissions, "permissions_glyph")
            tsActions.SetGlyph(btnCompact, "compact_glyph")
            tsActions.SetGlyph(btnDelete, "delete_glyph")
            tsActions.SetShortcut(btnNewGroup, Keys.Control Or Keys.N)
            tsActions.SetShortcut(btnAddImages, Keys.Control Or Keys.Shift Or Keys.N)
            tsActions.SetShortcut(btnEdit, Keys.Alt Or Keys.Enter, gridGroups)
            tsActions.SetShortcut(btnDelete, Keys.Delete, gridGroups)

            SetSelectionLabel(lblSelectedGroupActions, "Group")
            SetupActions({btnNewGroup, btnAddImages, btnEdit, btnPermissions, btnCompact, btnDelete},
                         {btnCompact, btnDelete}, {btnShowImages, btnEdit, btnPermissions})
            If IsAdmin Then
                Dim fileTarget As New FileDropTarget(Me, {".wim", ".esd"}, Sub(file As String, location As Point) RunAction(Function() AddImagesAsync(GroupAt(location), file)))
            End If
        End Sub

        ''' <summary>The name of the group at a point of the screen, Nothing outside the rows.</summary>
        Private Function GroupAt(location As Point) As String
            Dim pt As Point = gridGroups.PointToClient(location)
            Dim row As Integer = gridGroups.HitTest(pt.X, pt.Y).RowIndex
            Return If(row < 0, Nothing, DirectCast(gridGroups.Rows(row).Tag, ImageGroupDto).Name)
        End Function

        ''' <summary>The selected item, Nothing when none or several are selected.</summary>
        Private ReadOnly Property Selected As ImageGroupDto
            Get
                Return TryCast(gridGroups.SelectedItem, ImageGroupDto)
            End Get
        End Property

        Protected Overrides ReadOnly Property SelectionCount As Integer
            Get
                Return gridGroups.SelectedRows.Count
            End Get
        End Property

        Public Overrides ReadOnly Property Topics As String()
            Get
                Return {"imageGroups"}
            End Get
        End Property

        Protected Overrides Async Function LoadAsync() As Task
            Dim groups As List(Of ImageGroupDto) = Await Api.GetImageGroupsAsync()
            gridGroups.SetItems(groups)
            ' Keep the group nodes of the tree in step with creates, renames and deletes.
            If Context.ImageGroupsChanged IsNot Nothing Then Context.ImageGroupsChanged.Invoke(groups)
        End Function

        Private Sub gridGroups_SelectionChanged(sender As Object, e As EventArgs) Handles gridGroups.SelectionChanged
            UpdateActions()
        End Sub

        Private Sub gridGroups_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles gridGroups.CellDoubleClick
            If e.RowIndex >= 0 Then ShowImages()
        End Sub

        Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
            RunAction(AddressOf LoadAsync)
        End Sub

        Private Sub btnNewGroup_Click(sender As Object, e As EventArgs) Handles btnNewGroup.Click
            RunAction(AddressOf CreateAsync)
        End Sub

        ''' <summary>Adds images to the selected group; the wizard can also pick or create another one.</summary>
        Private Sub btnAddImages_Click(sender As Object, e As EventArgs) Handles btnAddImages.Click
            Dim g As ImageGroupDto = Selected
            RunAction(Function() AddImagesAsync(If(g Is Nothing, Nothing, g.Name)))
        End Sub

        Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
            RunAction(AddressOf EditAsync)
        End Sub

        Private Sub btnPermissions_Click(sender As Object, e As EventArgs) Handles btnPermissions.Click
            Dim g As ImageGroupDto = Selected
            RunAction(Function() EditAclAsync(Loc.Format("Permissions.Label", g.Name), Function() Api.GetImageGroupAclAsync(g.Name), Function(acl) Api.SetImageGroupAclAsync(g.Name, acl)))
        End Sub

        Private Sub btnCompact_Click(sender As Object, e As EventArgs) Handles btnCompact.Click
            RunAction(AddressOf CompactAsync)
        End Sub

        Private Sub btnShowImages_Click(sender As Object, e As EventArgs) Handles btnShowImages.Click
            ShowImages()
        End Sub

        ''' <summary>Opens the selected group's own page (its node in the tree).</summary>
        Private Sub ShowImages()
            Dim g As ImageGroupDto = Selected
            If g IsNot Nothing Then Navigate(PageContext.ImageGroupKey(g.Name))
        End Sub

        Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
            RunAction(AddressOf DeleteAsync)
        End Sub

        Private Async Function CreateAsync() As Task
            Using dialog As New Dialogs.ImageGroupEditDialog(Api, Nothing)
                If Not RunDialog(dialog) Then Return
            End Using
            Notify(Loc("GroupCreated.Message"))
            Await LoadAsync()
        End Function

        Private Async Function EditAsync() As Task
            Dim g As ImageGroupDto = Selected
            If g Is Nothing Then Return
            Using dialog As New Dialogs.ImageGroupEditDialog(Api, g)
                If Not RunDialog(dialog) Then Return
            End Using
            Notify(Loc("GroupSaved.Message"))
            Await LoadAsync()
        End Function

        Private Async Function CompactAsync() As Task
            Dim list As List(Of ImageGroupDto) = gridGroups.SelectedItems(Of ImageGroupDto)()
            If Not Confirm(If(list.Count = 1, Loc("CompactGroup.Label"), Loc("CompactGroups.Label")), AskAbout("Group.Compact", list.Select(Function(g As ImageGroupDto) g.Name).ToList(),
                           Loc("RebuildsResRWMReclaimSpace.Message"))) Then Return
            Dim jobs As New List(Of Job)()
            Dim failures As New List(Of String)()
            For Each g As ImageGroupDto In list
                Try
                    jobs.Add(Await Api.CompactImageGroupAsync(g.Name))
                Catch ex As Exception
                    failures.Add(g.Name & ": " & Ui.DescribeError(ex))
                End Try
            Next
            Dim finished As List(Of Job) = TrackJobs(jobs, If(list.Count = 1, Loc.Format("Compact.Label", list(0).Name), Loc("CompactGroups.Label")))
            Dim succeeded As List(Of Job) = finished.Where(Function(j As Job) j.Status = "Succeeded").ToList()
            If succeeded.Count = list.Count Then
                Notify(CountText(list.Count, "Group.Compacted", Ui.FormatBytes(succeeded.Sum(Function(j As Job) JobsPage.ResultValue(Of Long)(j, "bytesReclaimed")))))
            End If
            Await LoadAsync()
            If failures.Count > 0 Then Throw New InvalidOperationException(String.Join(Environment.NewLine, failures))
        End Function

        Private Async Function DeleteAsync() As Task
            Dim list As List(Of ImageGroupDto) = gridGroups.SelectedItems(Of ImageGroupDto)()
            Using dialog As New Dialogs.ImageGroupDeleteDialog(Api, list)
                If RunDialog(dialog) Then
                    Notify(CountText(list.Count, "Group.Deleted"))
                ElseIf dialog.Changed Then
                    ShowStatus(Loc("OnlySomeGroupsWereDeleted.Message"), Ui.Warn)
                Else
                    Return
                End If
            End Using
            Await LoadAsync()
        End Function

        ''' <summary>Shows the texts of the designer in the language of the program (see the [ImageGroupsPage] section of the language files).</summary>
        Private Sub LocalizeControls()
            lblImageGroupsActions.Text = Loc("lblImageGroupsActions.Text")
            lblSelectedGroupActions.Text = Loc("lblSelectedGroupActions.Text")
            btnNewGroup.Text = Loc("btnNewGroup.Text")
            btnAddImages.Text = Loc("btnAddImages.Text")
            btnRefresh.Text = Loc("btnRefresh.Text")
            btnEdit.Text = Loc("btnEdit.Text")
            btnPermissions.Text = Loc("btnPermissions.Text")
            btnCompact.Text = Loc("btnCompact.Text")
            btnShowImages.Text = Loc("btnShowImages.Text")
            btnDelete.Text = Loc("btnDelete.Text")
            gridGroups.EmptyText = Loc("gridGroups.EmptyText")
            colName.HeaderText = Loc("colName.HeaderText")
            colDescription.HeaderText = Loc("colDescription.HeaderText")
            colImages.HeaderText = Loc("colImages.HeaderText")
            colUncPath.HeaderText = Loc("colUncPath.HeaderText")
            colModified.HeaderText = Loc("colModified.HeaderText")
            Ui.FitActions(tsActions)
        End Sub

    End Class

End Namespace
