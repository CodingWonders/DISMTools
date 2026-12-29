Imports System.ComponentModel
Imports System.Runtime.InteropServices
Imports Newtonsoft.Json.Linq
Imports SdsManager.Api
Imports SdsManager.Api.Models
Imports SdsManager.Controls
Imports SdsManager.Services

Namespace Dialogs

    ''' <summary>
    ''' The Properties sheet of an install image, laid out like the one of WDS: General (name,
    ''' description, priority and unattend file), Filters (which client computers see the image,
    ''' from their SMBIOS data), User Permissions (the NTFS permissions of the image file) and All
    ''' settings (every property in a property grid, and a button that copies the image as JSON).
    ''' OK and Apply save what changed; Cancel discards what has not been applied.
    ''' </summary>
    Public Class ImagePropertiesDialog

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("ImagePropertiesDialog")

        ''' <summary>Access levels of the permission list, top row first (Full control implies Modify and Read).</summary>
        Private Shared ReadOnly PermissionRows As String() = {"FullControl", "Modify", "Read"}

        Private ReadOnly m_api As SdsApi
        Private ReadOnly m_canEdit As Boolean
        Private m_image As ImageDto

        ''' <summary>Unattend XML chosen with Select File; Nothing while the server's file is kept.</summary>
        Private m_unattendXml As String
        Private m_identities As New List(Of IdentityPermissions)
        ''' <summary>
        ''' The name whose permissions are shown. Kept here rather than read from the list: the
        ''' list has no window while its tab has not been shown, and then reports no selection.
        ''' </summary>
        Private m_selected As IdentityPermissions
        Private m_aclLoaded As Boolean
        ''' <summary>The filters as edited; saved with one PUT that replaces them all.</summary>
        Private m_filters As New List(Of ImageFilterDto)
        Private m_filtersLoaded As Boolean

        Private m_saved As Boolean
        Private m_filling As Boolean
        Private m_generalDirty As Boolean
        Private m_unattendDirty As Boolean
        Private m_aclDirty As Boolean
        Private m_filtersDirty As Boolean

        ''' <summary>The object as the API returns it, for Copy JSON.</summary>
        Private m_json As String

        ''' <summary>For the designer.</summary>
        Public Sub New()
            InitializeComponent()
            LocalizeControls()
            ThemeHelper.ApplyColors(Me)
            For Each separator As Control In {sepIdentity, sepFile, sepDates, sepHal, sepUnattend}
                separator.BackColor = Ui.Hairline
            Next
            Ui.SetPlaceholder(txtNewIdentity, Loc("DOMAINUserGroup.Label"))
            ' DataGridView keeps its 96 DPI row height and column widths when the dialog scales: make the rows fit the font at any DPI
            grdPermissions.RowTemplate.Height = Math.Max(grdPermissions.RowTemplate.Height, grdPermissions.Font.Height + WindowHelper.ScaleLogical(7))
            colAllow.Width = WindowHelper.ScaleLogical(colAllow.Width)
            colDeny.Width = WindowHelper.ScaleLogical(colDeny.Width)
            For Each row As String In PermissionRows
                grdPermissions.Rows.Add(DescribeAccess(row), False, False)
            Next
        End Sub

        ''' <param name="canEdit">False for the Reader role: everything is shown read-only.</param>
        Public Sub New(api As SdsApi, image As ImageDto, canEdit As Boolean)
            Me.New()
            m_api = api
            m_canEdit = canEdit
            picImage.Image = LoadImageIcon()

            txtName.ReadOnly = Not canEdit
            txtDescription.ReadOnly = Not canEdit
            txtPriority.ReadOnly = Not canEdit
            chkUnattend.Enabled = canEdit
            btnApply.Visible = canEdit
            btnCancel.Visible = canEdit
            If Not canEdit Then btnEditFilter.Text = Loc("View.Message")
            ShowImage(image)
            ' Servers that predate image filters leave Filters out; OnShown asks for them.
            If image.Filters IsNot Nothing Then FillFilters(image.Filters)
            EnableFilterEditing()
            EnablePermissionEditing(False)
            Dim unattendTarget As New Controls.FileDropTarget(tpGeneral, {".xml"}, Sub(file As String, location As Point) LoadUnattend(file), Function() m_canEdit)
        End Sub

        ''' <summary>True once something was saved (OK or Apply), so the caller reloads its list.</summary>
        Public ReadOnly Property Saved As Boolean
            Get
                Return m_saved
            End Get
        End Property

        Protected Overrides Async Sub OnShown(e As EventArgs)
            MyBase.OnShown(e)
            If Not m_filtersLoaded Then
                Try
                    Dim filters As List(Of ImageFilterDto) = Await m_api.GetImageFiltersAsync(m_image.Id)
                    If IsDisposed Then Exit Sub
                    FillFilters(filters)
                Catch ex As Exception
                    If IsDisposed Then Exit Sub
                    lblFiltersStatus.Text = Loc.Format("FiltersCouldNotRead.Message", Ui.DescribeError(ex))
                    lblFiltersStatus.ForeColor = Ui.Bad
                    lblFiltersStatus.Visible = True
                End Try
            End If
            Try
                Dim acl As AclDto = Await m_api.GetImageAclAsync(m_image.Id)
                If IsDisposed Then Exit Sub
                FillPermissions(acl)
                m_aclLoaded = True
                lblPermissionsStatus.Visible = False
                EnablePermissionEditing(m_canEdit)
            Catch ex As Exception
                If IsDisposed Then Exit Sub
                lblPermissionsStatus.Text = Loc.Format("PermissionsCouldNotRead.Message", Ui.DescribeError(ex))
                lblPermissionsStatus.ForeColor = Ui.Bad
            End Try
        End Sub

#Region "General"

        ''' <summary>Shows the image on every tab and forgets the unsaved changes of General.</summary>
        Private Sub ShowImage(image As ImageDto)
            m_image = image
            m_filling = True
            Try
                Text = Loc.Format("Properties.Label", image.Name)
                txtName.Text = image.Name
                lblState.Text = If(image.Enabled, Loc("Online.Label"), Loc("Offline.Label")) & If(image.Status = "Ready" OrElse String.IsNullOrEmpty(image.Status), String.Empty, String.Format(" ({0})", Ui.DescribeValue("ImageStatus", image.Status)))
                lblState.ForeColor = If(image.Status = "Ready", lblImageType.ForeColor, Ui.Bad)
                lblArchitecture.Text = image.Architecture
                txtDescription.Text = image.Description
                txtPriority.Text = image.Priority.ToString(Globalization.CultureInfo.CurrentCulture)
                lblGroup.Text = image.GroupName
                lblFileName.Text = image.FileName
                lblSize.Text = Loc.Format("MBBytes.Label", image.TotalBytes \ 1048576L, image.TotalBytes)
                lblCreated.Text = FormatLongDate(image.CreatedUtc)
                lblModified.Text = FormatLongDate(image.ModifiedUtc)
                lblHal.Text = image.Hal
                chkUnattend.Checked = image.HasUnattend
                txtUnattendFile.Text = If(image.HasUnattend, image.UnattendUnc, String.Empty)
                m_unattendXml = Nothing
                UpdateUnattendControls()

                ShowSettings(image)
                m_json = SdsRestClient.ToJson(image).Replace(vbCrLf, vbLf).Replace(vbLf, vbCrLf)
            Finally
                m_filling = False
            End Try
            m_generalDirty = False
            m_unattendDirty = False
            UpdateApply()
        End Sub

        Private Sub General_TextChanged(sender As Object, e As EventArgs) Handles txtName.TextChanged, txtDescription.TextChanged, txtPriority.TextChanged
            If m_filling Then Exit Sub
            m_generalDirty = True
            UpdateApply()
        End Sub

        Private Sub chkUnattend_CheckedChanged(sender As Object, e As EventArgs) Handles chkUnattend.CheckedChanged
            UpdateUnattendControls()
            If m_filling Then Exit Sub
            m_unattendDirty = True
            UpdateApply()
        End Sub

        Private Sub btnSelectFile_Click(sender As Object, e As EventArgs) Handles btnSelectFile.Click
            Using picker As New OpenFileDialog With {.Title = Loc("SelectUnattendFile.Label"), .Filter = Loc("UnattendFilesXmlXmlAll.Message")}
                If picker.ShowDialog(Me) = DialogResult.OK Then LoadUnattend(picker.FileName)
            End Using
        End Sub

        ''' <summary>Takes the unattend from a file that was chosen or dropped, and turns it on.</summary>
        Private Sub LoadUnattend(fileName As String)
            Try
                m_unattendXml = IO.File.ReadAllText(fileName)
            Catch ex As Exception
                ShowError(Ui.DescribeError(ex))
                Exit Sub
            End Try
            chkUnattend.Checked = True
            txtUnattendFile.Text = fileName
            m_unattendDirty = True
            UpdateApply()
        End Sub

        Private Sub UpdateUnattendControls()
            Dim enabled As Boolean = m_canEdit AndAlso chkUnattend.Checked
            lblUnattendFileCaption.Enabled = chkUnattend.Checked
            txtUnattendFile.Enabled = chkUnattend.Checked
            btnSelectFile.Enabled = enabled
        End Sub

        ''' <summary>Saves name, description and priority (PATCH), then the unattend file.</summary>
        Private Async Function SaveGeneralAsync() As Task
            If m_generalDirty Then
                Dim name As String = txtName.Text.Trim()
                If name.Length = 0 Then Throw New FormatException(Loc("EnterNameImage.Message"))
                Dim priority As Integer
                If Not Integer.TryParse(txtPriority.Text.Trim(), Globalization.NumberStyles.Integer, Globalization.CultureInfo.CurrentCulture, priority) Then
                    Throw New FormatException(Loc("PriorityEnterWholeNumber.Message"))
                End If
                Await m_api.UpdateImageAsync(m_image.Id, New JObject From {
                    {"name", name},
                    {"description", txtDescription.Text.Trim()},
                    {"priority", priority}})
                m_generalDirty = False
            End If

            If m_unattendDirty Then
                If Not chkUnattend.Checked Then
                    If m_image.HasUnattend Then Await m_api.SetImageUnattendAsync(m_image.Id, Nothing)
                ElseIf m_unattendXml IsNot Nothing Then
                    Await m_api.SetImageUnattendAsync(m_image.Id, m_unattendXml)
                ElseIf Not m_image.HasUnattend Then
                    Throw New InvalidOperationException(Loc("SelectUnattendFileImageInstalls.Message"))
                End If
                m_unattendDirty = False
            End If
        End Function

#End Region

#Region "Filters"

        ''' <summary>Shows the filters the server has and forgets the unsaved changes of Filters.</summary>
        Private Sub FillFilters(filters As List(Of ImageFilterDto))
            m_filters = New List(Of ImageFilterDto)
            For Each f As ImageFilterDto In If(filters, New List(Of ImageFilterDto))
                m_filters.Add(New ImageFilterDto With {.Type = f.Type, .Policy = f.Policy, .Values = New List(Of String)(If(f.Values, New List(Of String)))})
            Next
            m_filtersLoaded = True
            m_filtersDirty = False
            lblFiltersStatus.Visible = False
            ShowFilters(Nothing)
            UpdateApply()
        End Sub

        ''' <summary>Lists the filters and selects <paramref name="selected"/>, if given.</summary>
        Private Sub ShowFilters(selected As ImageFilterDto)
            lvFilters.BeginUpdate()
            lvFilters.Items.Clear()
            For Each f As ImageFilterDto In m_filters
                Dim item As New ListViewItem(DescribeFilterType(f.Type)) With {.Tag = f}
                item.SubItems.Add(DescribePolicy(f.Policy))
                item.SubItems.Add(String.Join("; ", If(f.Values, New List(Of String))))
                lvFilters.Items.Add(item)
            Next
            lvFilters.EndUpdate()
            If selected IsNot Nothing Then
                Dim item As ListViewItem = lvFilters.Items.Cast(Of ListViewItem)().FirstOrDefault(Function(i) i.Tag Is selected)
                If item IsNot Nothing Then
                    item.Selected = True
                    item.Focused = True
                    item.EnsureVisible()
                End If
            End If
            EnableFilterEditing()
        End Sub

        Private ReadOnly Property SelectedFilter As ImageFilterDto
            Get
                If lvFilters.SelectedItems.Count = 0 Then Return Nothing
                Return DirectCast(lvFilters.SelectedItems(0).Tag, ImageFilterDto)
            End Get
        End Property

        Private Sub btnAddFilter_Click(sender As Object, e As EventArgs) Handles btnAddFilter.Click
            Using dialog As New ImageFilterDialog(Nothing, True)
                If dialog.ShowDialog(Me) <> DialogResult.OK Then Exit Sub
                m_filters.Add(dialog.Filter)
                MarkFiltersDirty()
                ShowFilters(dialog.Filter)
            End Using
        End Sub

        Private Sub btnEditFilter_Click(sender As Object, e As EventArgs) Handles btnEditFilter.Click
            EditSelectedFilter()
        End Sub

        Private Sub lvFilters_DoubleClick(sender As Object, e As EventArgs) Handles lvFilters.DoubleClick
            EditSelectedFilter()
        End Sub

        ''' <summary>Opens the selected filter; Readers see it read-only.</summary>
        Private Sub EditSelectedFilter()
            Dim current As ImageFilterDto = SelectedFilter
            If current Is Nothing OrElse Not m_filtersLoaded Then Exit Sub
            Using dialog As New ImageFilterDialog(current, m_canEdit)
                If dialog.ShowDialog(Me) <> DialogResult.OK OrElse Not m_canEdit Then Exit Sub
                m_filters(m_filters.IndexOf(current)) = dialog.Filter
                MarkFiltersDirty()
                ShowFilters(dialog.Filter)
            End Using
        End Sub

        Private Sub btnRemoveFilter_Click(sender As Object, e As EventArgs) Handles btnRemoveFilter.Click
            Dim current As ImageFilterDto = SelectedFilter
            If current Is Nothing Then Exit Sub
            Dim index As Integer = m_filters.IndexOf(current)
            m_filters.Remove(current)
            MarkFiltersDirty()
            ' Keeps a selection where the removed filter was, so several can be removed in a row.
            ShowFilters(If(m_filters.Count = 0, Nothing, m_filters(Math.Min(index, m_filters.Count - 1))))
        End Sub

        Private Sub lvFilters_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvFilters.SelectedIndexChanged
            EnableFilterEditing()
        End Sub

        Private Sub lvFilters_Resize(sender As Object, e As EventArgs) Handles lvFilters.Resize
            colFilterValue.Width = Math.Max(WindowHelper.ScaleLogical(80), lvFilters.ClientSize.Width - colFilterType.Width - colFilterOperator.Width - WindowHelper.ScaleLogical(4))
        End Sub

        Private Sub MarkFiltersDirty()
            m_filtersDirty = True
            UpdateApply()
        End Sub

        Private Sub EnableFilterEditing()
            Dim hasSelection As Boolean = lvFilters.SelectedItems.Count > 0
            btnAddFilter.Enabled = m_canEdit AndAlso m_filtersLoaded
            btnEditFilter.Enabled = m_filtersLoaded AndAlso hasSelection
            btnRemoveFilter.Enabled = m_canEdit AndAlso m_filtersLoaded AndAlso hasSelection
        End Sub

        ''' <summary>The filter type as WDS names it.</summary>
        Private Shared Function DescribeFilterType(type As String) As String
            Return Ui.DescribeValue("FilterType", type)
        End Function

        ''' <summary>The policy as the WDS operator: Include is "Equal to", Exclude is "Not equal to".</summary>
        Private Shared Function DescribePolicy(policy As String) As String
            Return Ui.DescribeValue("FilterOperator", policy)
        End Function

#End Region

#Region "User permissions"

        ''' <summary>What one identity is allowed and denied, as access ranks (0 none, 1 Read, 2 Modify, 3 Full control).</summary>
        Private NotInheritable Class IdentityPermissions
            Public Property Identity As String
            Public Property Allow As Integer
            Public Property Deny As Integer
            Public Property InheritedAllow As Integer
            Public Property InheritedDeny As Integer

            Public ReadOnly Property HasInherited As Boolean
                Get
                    Return InheritedAllow > 0 OrElse InheritedDeny > 0
                End Get
            End Property
        End Class

        Private Sub FillPermissions(acl As AclDto)
            m_identities = New List(Of IdentityPermissions)
            For Each entry As AclEntryDto In If(acl.Entries, New List(Of AclEntryDto))
                Dim p As IdentityPermissions = m_identities.FirstOrDefault(Function(x) String.Equals(x.Identity, entry.Identity, StringComparison.OrdinalIgnoreCase))
                If p Is Nothing Then
                    p = New IdentityPermissions With {.Identity = entry.Identity}
                    m_identities.Add(p)
                End If
                Dim rank As Integer = AccessRank(entry.Access)
                If entry.Inherited AndAlso entry.Allow Then p.InheritedAllow = Math.Max(p.InheritedAllow, rank)
                If entry.Inherited AndAlso Not entry.Allow Then p.InheritedDeny = Math.Max(p.InheritedDeny, rank)
                If Not entry.Inherited AndAlso entry.Allow Then p.Allow = Math.Max(p.Allow, rank)
                If Not entry.Inherited AndAlso Not entry.Allow Then p.Deny = Math.Max(p.Deny, rank)
            Next

            m_filling = True
            Try
                chkInherit.Checked = acl.InheritFromParent
                lvIdentities.BeginUpdate()
                lvIdentities.Items.Clear()
                For Each p As IdentityPermissions In m_identities
                    lvIdentities.Items.Add(New ListViewItem(p.Identity) With {.Tag = p})
                Next
                lvIdentities.EndUpdate()
                SelectIdentity(If(lvIdentities.Items.Count > 0, lvIdentities.Items(0), Nothing))
            Finally
                m_filling = False
            End Try
            m_aclDirty = False
            ShowPermissions()
            UpdateApply()
        End Sub

        Private ReadOnly Property SelectedIdentity As IdentityPermissions
            Get
                Return m_selected
            End Get
        End Property

        ''' <summary>Selects a name in the list (Nothing for none) and shows its permissions.</summary>
        Private Sub SelectIdentity(item As ListViewItem)
            m_selected = If(item Is Nothing, Nothing, DirectCast(item.Tag, IdentityPermissions))
            If item IsNot Nothing Then
                item.Selected = True
                item.Focused = True
            End If
            ShowPermissions()
        End Sub

        ''' <summary>Ticks the Allow and Deny boxes of the selected identity.</summary>
        Private Sub ShowPermissions()
            Dim p As IdentityPermissions = SelectedIdentity
            lblPermissionsFor.Text = If(p Is Nothing, Loc("lblPermissionsFor.Text"), Loc.Format("Permissions.Label", p.Identity))
            For i As Integer = 0 To PermissionRows.Length - 1
                Dim rank As Integer = AccessRank(PermissionRows(i))
                grdPermissions.Rows(i).Cells(colAllow.Index).Value = p IsNot Nothing AndAlso (p.Allow >= rank OrElse p.InheritedAllow >= rank)
                grdPermissions.Rows(i).Cells(colDeny.Index).Value = p IsNot Nothing AndAlso (p.Deny >= rank OrElse p.InheritedDeny >= rank)
            Next
            btnRemoveIdentity.Enabled = m_canEdit AndAlso m_aclLoaded AndAlso p IsNot Nothing
            grdPermissions.ClearSelection()
        End Sub

        Private Sub lvIdentities_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvIdentities.SelectedIndexChanged
            ' Clicking empty space clears the selection; the last name stays shown, as in Windows.
            If lvIdentities.SelectedItems.Count = 0 Then Exit Sub
            m_selected = DirectCast(lvIdentities.SelectedItems(0).Tag, IdentityPermissions)
            ShowPermissions()
        End Sub

        Private Sub lvIdentities_Resize(sender As Object, e As EventArgs) Handles lvIdentities.Resize
            colIdentity.Width = Math.Max(WindowHelper.ScaleLogical(80), lvIdentities.ClientSize.Width - WindowHelper.ScaleLogical(4))
        End Sub

        ''' <summary>
        ''' A click on an Allow or Deny box: ticking grants (or denies) that level and the ones
        ''' below it and clears the other column; clearing drops to the level below.
        ''' Inherited ticks cannot be cleared here.
        ''' </summary>
        Private Sub grdPermissions_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles grdPermissions.CellClick
            If e.RowIndex < 0 OrElse Not m_canEdit OrElse Not m_aclLoaded Then Exit Sub
            If e.ColumnIndex <> colAllow.Index AndAlso e.ColumnIndex <> colDeny.Index Then Exit Sub
            Dim p As IdentityPermissions = SelectedIdentity
            If p Is Nothing Then Exit Sub

            Dim rank As Integer = AccessRank(PermissionRows(e.RowIndex))
            Dim allow As Boolean = (e.ColumnIndex = colAllow.Index)
            Dim explicitRank As Integer = If(allow, p.Allow, p.Deny)
            Dim inheritedRank As Integer = If(allow, p.InheritedAllow, p.InheritedDeny)

            If explicitRank >= rank Then
                explicitRank = rank - 1
            ElseIf inheritedRank >= rank Then
                lblPermissionsStatus.Text = Loc("PermissionInheritedImageGroupClear.Message")
                lblPermissionsStatus.ForeColor = Ui.Muted
                lblPermissionsStatus.Visible = True
                Exit Sub
            Else
                ' Each level includes the ones below it (Modify includes Read), so an Allow and a
                ' Deny always overlap: ticking one clears the other.
                explicitRank = rank
                If allow Then p.Deny = 0 Else p.Allow = 0
            End If
            If allow Then p.Allow = explicitRank Else p.Deny = explicitRank

            lblPermissionsStatus.Visible = False
            MarkAclDirty()
            ShowPermissions()
        End Sub

        Private Sub btnAddIdentity_Click(sender As Object, e As EventArgs) Handles btnAddIdentity.Click
            Dim identity As String = txtNewIdentity.Text.Trim()
            If identity.Length = 0 Then
                txtNewIdentity.Focus()
                Exit Sub
            End If
            Dim item As ListViewItem = lvIdentities.Items.Cast(Of ListViewItem)().FirstOrDefault(Function(i) String.Equals(i.Text, identity, StringComparison.OrdinalIgnoreCase))
            If item Is Nothing Then
                ' Like Windows, a new name starts with Read.
                Dim p As New IdentityPermissions With {.Identity = identity, .Allow = AccessRank("Read")}
                m_identities.Add(p)
                item = lvIdentities.Items.Add(New ListViewItem(identity) With {.Tag = p})
                MarkAclDirty()
            End If
            SelectIdentity(item)
            item.EnsureVisible()
            txtNewIdentity.Clear()
        End Sub

        Private Sub txtNewIdentity_KeyDown(sender As Object, e As KeyEventArgs) Handles txtNewIdentity.KeyDown
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                btnAddIdentity.PerformClick()
            End If
        End Sub

        ''' <summary>Removes the explicit permissions of the selected name; one with inherited permissions stays listed.</summary>
        Private Sub btnRemoveIdentity_Click(sender As Object, e As EventArgs) Handles btnRemoveIdentity.Click
            Dim p As IdentityPermissions = SelectedIdentity
            If p Is Nothing Then Exit Sub
            p.Allow = 0
            p.Deny = 0
            If p.HasInherited Then
                lblPermissionsStatus.Text = Loc.Format("KeepsPermissionsInheritsImageGroup.Message", p.Identity)
                lblPermissionsStatus.ForeColor = Ui.Muted
                lblPermissionsStatus.Visible = True
            Else
                m_identities.Remove(p)
                lvIdentities.Items.Remove(lvIdentities.Items.Cast(Of ListViewItem)().First(Function(i) i.Tag Is p))
                SelectIdentity(If(lvIdentities.Items.Count > 0, lvIdentities.Items(0), Nothing))
            End If
            MarkAclDirty()
            ShowPermissions()
        End Sub

        Private Sub chkInherit_CheckedChanged(sender As Object, e As EventArgs) Handles chkInherit.CheckedChanged
            If Not m_filling Then MarkAclDirty()
        End Sub

        Private Sub MarkAclDirty()
            m_aclDirty = True
            UpdateApply()
        End Sub

        Private Sub EnablePermissionEditing(enabled As Boolean)
            txtNewIdentity.Enabled = enabled
            btnAddIdentity.Enabled = enabled
            btnRemoveIdentity.Enabled = enabled AndAlso SelectedIdentity IsNot Nothing
            chkInherit.Enabled = enabled
        End Sub

        ''' <summary>The explicit entries of every name (inherited ones come from the folder).</summary>
        Private Function BuildAcl() As AclDto
            Dim entries As New List(Of AclEntryDto)
            For Each p As IdentityPermissions In m_identities
                If p.Allow > 0 Then entries.Add(New AclEntryDto With {.Identity = p.Identity, .Access = PermissionRows(PermissionRows.Length - p.Allow), .Allow = True})
                If p.Deny > 0 Then entries.Add(New AclEntryDto With {.Identity = p.Identity, .Access = PermissionRows(PermissionRows.Length - p.Deny), .Allow = False})
            Next
            Return New AclDto With {.InheritFromParent = chkInherit.Checked, .Entries = entries}
        End Function

        ''' <summary>1 for Read, 2 for Modify, 3 for FullControl, 0 for anything else.</summary>
        Private Shared Function AccessRank(access As String) As Integer
            Dim index As Integer = Array.FindIndex(PermissionRows, Function(r) String.Equals(r, access, StringComparison.OrdinalIgnoreCase))
            Return If(index < 0, 0, PermissionRows.Length - index)
        End Function

        Private Shared Function DescribeAccess(access As String) As String
            Return Ui.DescribeValue("Access", access)
        End Function

#End Region

#Region "OK, Cancel, Apply"

        Private Async Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
            If Not m_canEdit OrElse Not IsDirty Then
                DialogResult = If(Saved, DialogResult.OK, DialogResult.Cancel)
                Exit Sub
            End If
            If Await ApplyAsync() Then DialogResult = DialogResult.OK
        End Sub

        Private Async Sub btnApply_Click(sender As Object, e As EventArgs) Handles btnApply.Click
            Await ApplyAsync()
        End Sub

        Private ReadOnly Property IsDirty As Boolean
            Get
                Return m_generalDirty OrElse m_unattendDirty OrElse m_filtersDirty OrElse m_aclDirty
            End Get
        End Property

        Private Sub UpdateApply()
            btnApply.Enabled = m_canEdit AndAlso IsDirty
        End Sub

        ''' <summary>
        ''' Saves what changed with the buttons disabled, then shows the image as the server has it
        ''' now. On failure the reason is shown in the dialog, which stays open.
        ''' </summary>
        Private Async Function ApplyAsync() As Task(Of Boolean)
            ShowError(Nothing)
            btnOk.Enabled = False
            btnCancel.Enabled = False
            btnApply.Enabled = False
            UseWaitCursor = True
            Try
                Dim imageChanged As Boolean = m_generalDirty OrElse m_unattendDirty OrElse m_filtersDirty
                Await SaveGeneralAsync()
                If m_filtersDirty Then
                    FillFilters(Await m_api.SetImageFiltersAsync(m_image.Id, m_filters))
                End If
                If m_aclDirty Then
                    FillPermissions(Await m_api.SetImageAclAsync(m_image.Id, BuildAcl()))
                End If
                m_saved = True
                If imageChanged Then
                    Dim images As List(Of ImageDto) = Await m_api.GetImagesAsync(m_image.GroupName)
                    Dim current As ImageDto = images.FirstOrDefault(Function(i) i.Id = m_image.Id)
                    If current IsNot Nothing Then ShowImage(current)
                End If
                Return True
            Catch ex As Exception
                ShowError(Ui.DescribeError(ex))
                Return False
            Finally
                UseWaitCursor = False
                btnOk.Enabled = True
                btnCancel.Enabled = True
                UpdateApply()
            End Try
        End Function

        ''' <summary>Cancel after Apply still reports the applied changes to the caller.</summary>
        Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
            If DialogResult = DialogResult.Cancel AndAlso Saved Then DialogResult = DialogResult.OK
            MyBase.OnFormClosing(e)
        End Sub

#End Region

#Region "Dialog plumbing"

        ''' <summary>Shows a message in the error line; Nothing hides it.</summary>
        Private Sub ShowError(message As String)
            lblError.Text = message
            lblError.Visible = Not String.IsNullOrEmpty(message)
        End Sub

        Private Sub btnCopyJson_Click(sender As Object, e As EventArgs) Handles btnCopyJson.Click
            If Not String.IsNullOrEmpty(m_json) Then Clipboard.SetText(m_json)
        End Sub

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

        ''' <summary>A date as WDS shows it: long date and time, local.</summary>
        Private Shared Function FormatLongDate(value As DateTime) As String
            If value = DateTime.MinValue Then Return String.Empty
            Dim utc As DateTime = If(value.Kind = DateTimeKind.Unspecified, DateTime.SpecifyKind(value, DateTimeKind.Utc), value)
            Return utc.ToLocalTime().ToString("F", Globalization.CultureInfo.CurrentCulture)
        End Function

        <StructLayout(LayoutKind.Sequential, CharSet:=CharSet.Unicode)>
        Private Structure SHSTOCKICONINFO
            Public cbSize As UInteger
            Public hIcon As IntPtr
            Public iSysImageIndex As Integer
            Public iIcon As Integer
            <MarshalAs(UnmanagedType.ByValTStr, SizeConst:=260)>
            Public szPath As String
        End Structure

        <DllImport("shell32.dll", CharSet:=CharSet.Unicode)>
        Private Shared Function SHGetStockIconInfo(siid As Integer, uFlags As UInteger, ByRef psii As SHSTOCKICONINFO) As Integer
        End Function

        <DllImport("user32.dll")>
        Private Shared Function DestroyIcon(hIcon As IntPtr) As Boolean
        End Function

        ''' <summary>The shell's large "software" icon for the header (an application icon when it is not available).</summary>
        Private Shared Function LoadImageIcon() As Image
            Const SIID_SOFTWARE As Integer = 82
            Const SHGSI_ICON As UInteger = &H100UI
            Dim info As New SHSTOCKICONINFO With {.cbSize = CUInt(Marshal.SizeOf(GetType(SHSTOCKICONINFO)))}
            If SHGetStockIconInfo(SIID_SOFTWARE, SHGSI_ICON, info) = 0 AndAlso info.hIcon <> IntPtr.Zero Then
                Try
                    Using icon As Icon = Icon.FromHandle(info.hIcon)
                        Return icon.ToBitmap()
                    End Using
                Finally
                    DestroyIcon(info.hIcon)
                End Try
            End If
            Return SystemIcons.Application.ToBitmap()
        End Function

#End Region

        ''' <summary>Shows the texts of the designer in the language of the program (see the [ImagePropertiesDialog] section of the language files).</summary>
        Private Sub LocalizeControls()
            Text = Loc("Form.Text")
            tpGeneral.Text = Loc("tpGeneral.Text")
            lblImageTypeCaption.Text = Loc("lblImageTypeCaption.Text")
            lblImageType.Text = Loc("lblImageType.Text")
            lblStateCaption.Text = Loc("lblStateCaption.Text")
            lblArchitectureCaption.Text = Loc("lblArchitectureCaption.Text")
            lblDescriptionCaption.Text = Loc("lblDescriptionCaption.Text")
            lblPriorityCaption.Text = Loc("lblPriorityCaption.Text")
            lblGroupCaption.Text = Loc("lblGroupCaption.Text")
            lblFormatCaption.Text = Loc("lblFormatCaption.Text")
            lblFileNameCaption.Text = Loc("lblFileNameCaption.Text")
            lblSizeCaption.Text = Loc("lblSizeCaption.Text")
            lblCreatedCaption.Text = Loc("lblCreatedCaption.Text")
            lblModifiedCaption.Text = Loc("lblModifiedCaption.Text")
            lblHalCaption.Text = Loc("lblHalCaption.Text")
            chkUnattend.Text = Loc("chkUnattend.Text")
            lblUnattendFileCaption.Text = Loc("lblUnattendFileCaption.Text")
            btnSelectFile.Text = Loc("btnSelectFile.Text")
            tpFilters.Text = Loc("tpFilters.Text")
            lblFiltersIntro.Text = Loc("lblFiltersIntro.Text")
            colFilterType.Text = Loc("colFilterType.Text")
            colFilterOperator.Text = Loc("colFilterOperator.Text")
            colFilterValue.Text = Loc("colFilterValue.Text")
            btnRemoveFilter.Text = Loc("btnRemoveFilter.Text")
            btnEditFilter.Text = Loc("btnEditFilter.Text")
            btnAddFilter.Text = Loc("btnAddFilter.Text")
            tpPermissions.Text = Loc("tpPermissions.Text")
            lblIdentities.Text = Loc("lblIdentities.Text")
            colIdentity.Text = Loc("colIdentity.Text")
            btnRemoveIdentity.Text = Loc("btnRemoveIdentity.Text")
            btnAddIdentity.Text = Loc("btnAddIdentity.Text")
            lblPermissionsFor.Text = Loc("lblPermissionsFor.Text")
            colPermission.HeaderText = Loc("colPermission.HeaderText")
            colAllow.HeaderText = Loc("colAllow.HeaderText")
            colDeny.HeaderText = Loc("colDeny.HeaderText")
            chkInherit.Text = Loc("chkInherit.Text")
            lblPermissionsStatus.Text = Loc("lblPermissionsStatus.Text")
            tpAllSettings.Text = Loc("tpAllSettings.Text")
            btnCopyJson.Text = Loc("btnCopyJson.Text")
            btnApply.Text = Loc("btnApply.Text")
            btnCancel.Text = Loc("btnCancel.Text")
            btnOk.Text = Loc("btnOk.Text")
            Ui.FitTabs(Me, tabProperties)
        End Sub

    End Class

End Namespace
