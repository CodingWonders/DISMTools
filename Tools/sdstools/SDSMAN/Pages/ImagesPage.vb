Imports Newtonsoft.Json.Linq
Imports SdsManager.Api.Models
Imports SdsManager.Controls

Namespace Pages

    ''' <summary>
    ''' The install images of one image group (a tree node of its own): add from a WIM (server
    ''' path or upload), edit, enable, export, copy, move, replace, properties (with the permissions), delete.
    ''' </summary>
    Public Class ImagesPage

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("ImagesPage")

        Private ReadOnly m_groupName As String
        Private m_groups As New List(Of ImageGroupDto)

        Public Sub New(context As PageContext, groupName As String)
            MyBase.New(context)
            InitializeComponent()
            LocalizeControls()
            m_groupName = groupName

            gridImages.SetKey(Of ImageDto)(Function(i) i.Id)
            gridImages.Bind(Of ImageDto)(colName, Function(i) i.Name)
            gridImages.Bind(Of ImageDto)(colFile, Function(i) i.FileName, mono:=True)
            gridImages.Bind(Of ImageDto)(colArch, Function(i) i.Architecture)
            gridImages.Bind(Of ImageDto)(colVersion, Function(i) i.Version & If(String.IsNullOrEmpty(i.EditionId), "", " " & i.EditionId))
            gridImages.Bind(Of ImageDto)(colLanguages, Function(i) Ui.JoinList(i.Languages))
            gridImages.Bind(Of ImageDto)(colSize, Function(i) Ui.FormatBytes(i.TotalBytes), sortBy:=Function(i) i.TotalBytes)
            gridImages.Bind(Of ImageDto)(colPriority, Function(i) i.Priority)
            gridImages.Bind(Of ImageDto)(colState,
                Function(i) String.Join(", ", {If(i.Enabled, Loc("Enabled.Label"), Loc("Disabled.Label")), Ui.DescribeValue("ImageStatus", i.Status), If(i.HasUnattend, Loc("Unattend.Label"), Nothing)}.Where(Function(s) Not String.IsNullOrEmpty(s))),
                color:=Function(i) If(i.Status <> "Ready", Ui.Bad, If(i.Enabled, CType(Nothing, Color?), Ui.Warn)))

            tsActions.SetGlyph(btnAddImages, "file_glyph")
            tsActions.SetGlyph(btnRefresh, "refresh_glyph")
            tsActions.SetGlyph(btnDetails, "properties_glyph")
            tsActions.SetGlyph(btnReplace, "sync_glyph")
            tsActions.SetGlyph(btnExport, "export_glyph")
            tsActions.SetGlyph(btnCopy, "copy_glyph")
            tsActions.SetGlyph(btnMove, "folder_glyph")
            tsActions.SetGlyph(btnDelete, "delete_glyph")
            tsActions.SetShortcut(btnAddImages, Keys.Control Or Keys.N)
            tsActions.SetShortcut(btnDetails, Keys.Alt Or Keys.Enter, gridImages)
            tsActions.SetShortcut(btnToggle, Keys.Control Or Keys.E, gridImages)
            tsActions.SetShortcut(btnExport, Keys.Control Or Keys.Shift Or Keys.E, gridImages)
            tsActions.SetShortcut(btnCopy, Keys.Control Or Keys.Shift Or Keys.C, gridImages)
            tsActions.SetShortcut(btnMove, Keys.Control Or Keys.Shift Or Keys.M, gridImages)
            tsActions.SetShortcut(btnDelete, Keys.Delete, gridImages)

            SetSelectionLabel(lblImageActions, "Image")
            SetupActions({btnAddImages, btnToggle, btnReplace, btnExport, btnCopy, btnMove, btnDelete},
                         {btnToggle, btnCopy, btnMove, btnDelete}, {btnDetails, btnReplace, btnExport})
            If IsAdmin Then
                gridImages.DragItems = True
                Dim fileTarget As New FileDropTarget(Me, {".wim", ".esd"}, Sub(file As String, location As Point) RunAction(Function() AddImagesAsync(m_groupName, file)))
            End If
        End Sub

        ''' <summary>The selected item, Nothing when none or several are selected.</summary>
        Private ReadOnly Property Selected As ImageDto
            Get
                Return TryCast(gridImages.SelectedItem, ImageDto)
            End Get
        End Property

        Protected Overrides ReadOnly Property SelectionCount As Integer
            Get
                Return gridImages.SelectedRows.Count
            End Get
        End Property

        Protected Overrides Sub OnSelectionChanged()
            ' With enabled and disabled images selected, the enabled ones are disabled.
            Dim list As List(Of ImageDto) = gridImages.SelectedItems(Of ImageDto)()
            Dim enable As Boolean = list.Count > 0 AndAlso list.All(Function(i As ImageDto) Not i.Enabled)
            btnToggle.Text = If(enable, Loc("Enable.Label"), Loc("btnToggle.Text"))
            tsActions.SetGlyph(btnToggle, If(enable, "enable_glyph", "disable_glyph"))
        End Sub

        ''' <summary>The image group whose images this page shows.</summary>
        Public ReadOnly Property GroupName As String
            Get
                Return m_groupName
            End Get
        End Property

        Public Overrides ReadOnly Property Topics As String()
            Get
                Return {"images", "imageGroups"}
            End Get
        End Property

        ''' <summary>Without the message of LoadAsync when the group is gone: the tree then closes this page.</summary>
        Protected Overrides Async Function LoadLiveAsync() As Task
            m_groups = Await Api.GetImageGroupsAsync()
            If m_groups.Any(Function(g As ImageGroupDto) String.Equals(g.Name, m_groupName, StringComparison.OrdinalIgnoreCase)) Then Await LoadImagesAsync()
            If Context.ImageGroupsChanged IsNot Nothing Then Context.ImageGroupsChanged.Invoke(m_groups)
        End Function

        Protected Overrides Async Function LoadAsync() As Task
            ' The other groups are the targets of Copy and Move.
            m_groups = Await Api.GetImageGroupsAsync()
            Dim group As ImageGroupDto = m_groups.FirstOrDefault(Function(g) String.Equals(g.Name, m_groupName, StringComparison.OrdinalIgnoreCase))
            If group Is Nothing Then
                gridImages.SetItems(New ImageDto() {})
                ThemedMessageBox.Show(OwnerWindow, Loc.Format("ImageGroupNoLongerExists.Message", m_groupName),
                                      Loc("ImageGroupNotFound.Label"), MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            Await LoadImagesAsync()
            ' Image counts in the tree's tooltips follow adds, copies and moves.
            If Context.ImageGroupsChanged IsNot Nothing Then Context.ImageGroupsChanged.Invoke(m_groups)
        End Function

        Private Async Function LoadImagesAsync() As Task
            gridImages.SetItems(Await Api.GetImagesAsync(m_groupName))
        End Function

#Region "Event handlers"

        Private Sub gridImages_SelectionChanged(sender As Object, e As EventArgs) Handles gridImages.SelectionChanged
            UpdateActions()
        End Sub

        Private Sub gridImages_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles gridImages.CellDoubleClick
            If e.RowIndex >= 0 Then ShowDetails()
        End Sub

        ''' <summary>Images dragged to another group in the tree are moved there, or copied with Ctrl.</summary>
        Private Sub gridImages_ItemsDragged(sender As Object, e As EventArgs) Handles gridImages.ItemsDragged
            DragItems(gridImages, New ItemDrag(
                Function(key As String, ctrl As Boolean) If(GroupOfKey(key, PageContext.ImageGroupKeyPrefix, m_groupName) Is Nothing, DragDropEffects.None, If(ctrl, DragDropEffects.Copy, DragDropEffects.Move)),
                Sub(key As String, effect As DragDropEffects) RunAction(Function() CopyAsync(effect = DragDropEffects.Move, key.Substring(PageContext.ImageGroupKeyPrefix.Length)))))
        End Sub

        Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
            RunAction(AddressOf LoadAsync)
        End Sub

        Private Sub btnAddImages_Click(sender As Object, e As EventArgs) Handles btnAddImages.Click
            RunAction(Function() AddImagesAsync(m_groupName))
        End Sub

        Private Sub btnDetails_Click(sender As Object, e As EventArgs) Handles btnDetails.Click
            ShowDetails()
        End Sub

        Private Sub btnToggle_Click(sender As Object, e As EventArgs) Handles btnToggle.Click
            RunAction(AddressOf ToggleAsync)
        End Sub

        Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
            RunAction(AddressOf ExportAsync)
        End Sub

        Private Sub btnCopy_Click(sender As Object, e As EventArgs) Handles btnCopy.Click
            RunAction(Function() CopyAsync(False))
        End Sub

        Private Sub btnMove_Click(sender As Object, e As EventArgs) Handles btnMove.Click
            RunAction(Function() CopyAsync(True))
        End Sub

        Private Sub btnReplace_Click(sender As Object, e As EventArgs) Handles btnReplace.Click
            RunAction(AddressOf ReplaceAsync)
        End Sub

        Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
            RunAction(AddressOf DeleteAsync)
        End Sub

#End Region

        Private Sub ShowDetails()
            Dim i As ImageDto = Selected
            If i IsNot Nothing Then RunAction(Function() PropertiesAsync(i))
        End Sub

        ''' <summary>The WDS-style Properties sheet; the list reloads when something was saved.</summary>
        Private Async Function PropertiesAsync(i As ImageDto) As Task
            Using dialog As New Dialogs.ImagePropertiesDialog(Api, i, IsAdmin)
                If Not RunDialog(dialog) Then Return
            End Using
            Notify(Loc("ImageSaved.Message"))
            Await LoadImagesAsync()
        End Function

        Private Async Function ToggleAsync() As Task
            Dim list As List(Of ImageDto) = gridImages.SelectedItems(Of ImageDto)()
            Dim enable As Boolean = list.All(Function(i As ImageDto) Not i.Enabled)
            list = list.Where(Function(i As ImageDto) i.Enabled <> enable).ToList()
            Await RunBatchAsync(list, Function(i As ImageDto) i.Name,
                Function(i As ImageDto) Api.UpdateImageAsync(i.Id, New JObject From {{"enabled", enable}}),
                CountText(list.Count, If(enable, "Image.Enabled", "Image.Disabled")))
        End Function

        ''' <summary>Export to a path on the server, or to the staging area and then download it here.</summary>
        Private Async Function ExportAsync() As Task
            Dim i As ImageDto = Selected
            Dim job As Job = Nothing
            Using dialog As New Dialogs.ImageExportDialog(Api, i)
                If RunDialog(dialog) Then job = dialog.Job
            End Using
            If job Is Nothing Then Return

            Dim finished As Job = TrackJob(job, "Export " & i.Name)
            If finished Is Nothing OrElse finished.Status <> "Succeeded" Then Return
            If JobsPage.ResultValue(Of Boolean)(finished, "staged") Then
                Await DownloadJobFileAsync(finished, If(JobsPage.ResultValue(Of String)(finished, "name"), i.FileName))
            Else
                Notify(If(JobsPage.ResultValue(Of String)(finished, "path") Is Nothing, Loc("ExportedDestinationPath.Message"), Loc.Format("Exported.Message", JobsPage.ResultValue(Of String)(finished, "path"))))
            End If
        End Function

        ''' <param name="target">The group to select first, or Nothing.</param>
        Private Async Function CopyAsync(move As Boolean, Optional target As String = Nothing) As Task
            Dim list As List(Of ImageDto) = gridImages.SelectedItems(Of ImageDto)()
            Dim targets As List(Of String) = m_groups.Select(Function(g) g.Name).Where(Function(n) Not String.Equals(n, m_groupName, StringComparison.OrdinalIgnoreCase)).ToList()
            If targets.Count = 0 Then Throw New InvalidOperationException(Loc("AnotherImageGroupNeeded.Message"))
            Dim jobs As List(Of Job)
            Using dialog As New Dialogs.ImageCopyDialog(Api, list, move, targets, target)
                ' Cancelled after some were queued: those are followed all the same.
                RunDialog(dialog)
                jobs = dialog.Jobs
            End Using
            If jobs.Count = 0 Then Return
            Dim finished As List(Of Job) = TrackJobs(jobs, If(list.Count = 1, Loc.Format(If(move, "Move.Label", "Copy.Label"), list(0).Name), If(move, Loc("MoveImages.Label"), Loc("CopyImages.Label"))))
            Dim succeeded As Integer = finished.Where(Function(j As Job) j.Status = "Succeeded").Count()
            If succeeded = jobs.Count Then Notify(CountText(succeeded, If(move, "Image.Moved", "Image.Copied")))
            Await LoadAsync()
        End Function

        Private Async Function ReplaceAsync() As Task
            Dim i As ImageDto = Selected
            Dim job As Job = Nothing
            Using dialog As New Dialogs.ImageReplaceDialog(Api, i)
                If RunDialog(dialog) Then job = dialog.Job
            End Using
            If job Is Nothing Then Return
            Dim finished As Job = TrackJob(job, "Replace " & i.Name)
            If finished IsNot Nothing AndAlso finished.Status = "Succeeded" Then Notify(Loc("ImageReplaced.Message"))
            Await LoadImagesAsync()
        End Function

        Private Async Function DeleteAsync() As Task
            Dim list As List(Of ImageDto) = gridImages.SelectedItems(Of ImageDto)()
            If Not Confirm(If(list.Count = 1, Loc("DeleteImage.Label"), Loc("DeleteImages.Label")), AskAbout("Image.Delete", list.Select(Function(i As ImageDto) String.Format("{0} ({1})", i.Name, i.FileName)).ToList(),
                           Loc.Format("DataStaysResRWMUntil.Message", m_groupName))) Then Return
            Await RunBatchAsync(list, Function(i As ImageDto) i.Name, Function(i As ImageDto) Api.DeleteImageAsync(i.Id), CountText(list.Count, "Image.Deleted"))
        End Function

        ''' <summary>Shows the texts of the designer in the language of the program (see the [ImagesPage] section of the language files).</summary>
        Private Sub LocalizeControls()
            btnAddImages.Text = Loc("btnAddImages.Text")
            btnRefresh.Text = Loc("btnRefresh.Text")
            lblGroupActions.Text = Loc("lblGroupActions.Text")
            lblImageActions.Text = Loc("lblImageActions.Text")
            btnDetails.Text = Loc("btnDetails.Text")
            btnToggle.Text = Loc("btnToggle.Text")
            btnExport.Text = Loc("btnExport.Text")
            btnCopy.Text = Loc("btnCopy.Text")
            btnMove.Text = Loc("btnMove.Text")
            btnReplace.Text = Loc("btnReplace.Text")
            btnDelete.Text = Loc("btnDelete.Text")
            gridImages.EmptyText = Loc("gridImages.EmptyText")
            colName.HeaderText = Loc("colName.HeaderText")
            colFile.HeaderText = Loc("colFile.HeaderText")
            colArch.HeaderText = Loc("colArch.HeaderText")
            colVersion.HeaderText = Loc("colVersion.HeaderText")
            colLanguages.HeaderText = Loc("colLanguages.HeaderText")
            colSize.HeaderText = Loc("colSize.HeaderText")
            colPriority.HeaderText = Loc("colPriority.HeaderText")
            colState.HeaderText = Loc("colState.HeaderText")
            Ui.FitActions(tsActions)
        End Sub

    End Class

End Namespace
