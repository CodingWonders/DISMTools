Imports System.ComponentModel
Imports System.Runtime.InteropServices
Imports SdsManager.Api
Imports SdsManager.Api.Models
Imports SdsManager.Controls
Imports SdsManager.Services

Namespace Dialogs

    ''' <summary>
    ''' The Properties sheet of a driver group, laid out like the one of a driver package: General (name,
    ''' description, enabled and which packages are installed), Filters (the computers the group applies to),
    ''' Driver Packages (its members, which can be changed) and All settings (every property in a property
    ''' grid, and a button that copies the group as JSON). OK and Apply save; Cancel discards what has not
    ''' been applied.
    ''' </summary>
    Public Class DriverGroupPropertiesDialog

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("DriverGroupPropertiesDialog")

        Private ReadOnly m_api As SdsApi
        Private ReadOnly m_canEdit As Boolean
        Private m_group As DriverGroupDto

        ''' <summary>The packages on the server, by the last time they were read; Nothing until then.</summary>
        Private m_savedPackages As List(Of DriverPackageDto)
        ''' <summary>The packages as listed in the dialog, saved on Apply.</summary>
        Private m_packages As New List(Of DriverPackageDto)

        Private m_filling As Boolean
        Private m_groupDirty As Boolean
        Private m_packagesDirty As Boolean
        Private m_saved As Boolean

        ''' <summary>The object as the API returns it, for Copy JSON.</summary>
        Private m_json As String

        ''' <summary>For the designer.</summary>
        Public Sub New()
            InitializeComponent()
            LocalizeControls()
            ThemeHelper.ApplyColors(Me)
            sepName.BackColor = Ui.Hairline
            sepDetails.BackColor = Ui.Hairline
            ' DataGridView keeps its 96 DPI row height when the dialog scales: make the rows fit the font at any DPI
            grdFilters.RowTemplate.Height = Math.Max(grdFilters.RowTemplate.Height, grdFilters.Font.Height + WindowHelper.ScaleLogical(7))
            SetColumnValues(colType, Ui.DescribeValues("FilterType", SdsEnums.DriverFilterTypes))
            SetColumnValues(colPolicy, Ui.DescribeValues("FilterPolicy", SdsEnums.DriverFilterPolicies))
        End Sub

        ''' <param name="canEdit">False for the Reader role: everything is shown read-only.</param>
        Public Sub New(api As SdsApi, group As DriverGroupDto, canEdit As Boolean)
            Me.New()
            m_api = api
            m_canEdit = canEdit
            picGroup.Image = LoadGroupIcon()

            txtName.ReadOnly = Not canEdit
            txtDescription.ReadOnly = Not canEdit
            chkEnabled.Enabled = canEdit
            cboApplicability.Enabled = canEdit
            grdFilters.ReadOnly = Not canEdit
            grdFilters.AllowUserToDeleteRows = canEdit
            btnAddFilter.Enabled = canEdit
            btnApply.Visible = canEdit
            btnCancel.Visible = canEdit
            ShowGroup(group)
            EnableEditing()
        End Sub

        ''' <summary>The name of the group on the server, which Apply can change.</summary>
        Public ReadOnly Property GroupName As String
            Get
                Return m_group.Name
            End Get
        End Property

        ''' <summary>Loads the packages of the group.</summary>
        Protected Overrides Async Sub OnShown(e As EventArgs)
            MyBase.OnShown(e)
            Try
                Dim packages As List(Of DriverPackageDto) = Await m_api.GetDriverGroupPackagesAsync(m_group.Name)
                If IsDisposed Then Exit Sub
                SetSavedPackages(packages)
            Catch ex As Exception
                If IsDisposed Then Exit Sub
                lblPackagesIntro.Text = Loc.Format("PackagesCouldNotRead.Message", Ui.DescribeError(ex))
                lblPackagesIntro.ForeColor = Ui.Bad
            End Try
        End Sub

#Region "General and Filters"

        ''' <summary>Shows the settings of the group on every tab and forgets their unsaved changes.</summary>
        Private Sub ShowGroup(group As DriverGroupDto)
            m_group = group
            m_filling = True
            Try
                Text = Loc.Format("Properties.Label", group.Name)

                ' General
                txtName.Text = group.Name
                txtDescription.Text = group.Description
                chkEnabled.Checked = group.Enabled
                SetApplicability(group.Applicability)
                Dim filters As List(Of DriverFilterDto) = If(group.Filters, New List(Of DriverFilterDto))
                lblPackages.Text = group.PackageCount.ToString("N0")
                lblFilters.Text = filters.Count.ToString("N0")
                lblCreated.Text = FormatLongDate(group.CreatedUtc)
                lblId.Text = group.Id.ToString(Globalization.CultureInfo.InvariantCulture)

                ' Filters
                grdFilters.Rows.Clear()
                For Each f As DriverFilterDto In filters
                    AddGridRow(grdFilters, f.Type, f.Policy, Ui.JoinList(f.Values))
                Next

                ShowSettings(group)
                m_json = SdsRestClient.ToJson(group).Replace(vbCrLf, vbLf).Replace(vbLf, vbCrLf)
            Finally
                m_filling = False
            End Try
            m_groupDirty = False
            EnableEditing()
        End Sub

        ''' <summary>Fills the list of what the group installs. A value that this console does not know is kept.</summary>
        Private Sub SetApplicability(current As String)
            Dim values As List(Of KeyValuePair(Of String, String)) = SdsEnums.DriverApplicability.Select(Function(a As String) New KeyValuePair(Of String, String)(a, Loc("Applicability." & a & ".Label"))).ToList()
            If Not values.Any(Function(v As KeyValuePair(Of String, String)) v.Key = current) Then values.Add(New KeyValuePair(Of String, String)(current, current))
            cboApplicability.DisplayMember = "Value"
            cboApplicability.ValueMember = "Key"
            cboApplicability.Items.Clear()
            For Each v As KeyValuePair(Of String, String) In values
                cboApplicability.Items.Add(v)
            Next
            cboApplicability.SelectedIndex = values.FindIndex(Function(v As KeyValuePair(Of String, String)) v.Key = current)
        End Sub

        Private Sub Group_Changed(sender As Object, e As EventArgs) Handles txtName.TextChanged, txtDescription.TextChanged, chkEnabled.CheckedChanged, cboApplicability.SelectedIndexChanged
            SetGroupDirty()
        End Sub

        Private Sub grdFilters_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles grdFilters.CellValueChanged
            SetGroupDirty()
        End Sub

        ''' <summary>Enables Apply as soon as a cell is edited, not when it is left.</summary>
        Private Sub grdFilters_CurrentCellDirtyStateChanged(sender As Object, e As EventArgs) Handles grdFilters.CurrentCellDirtyStateChanged
            If grdFilters.IsCurrentCellDirty Then SetGroupDirty()
        End Sub

        Private Sub grdFilters_RowsRemoved(sender As Object, e As DataGridViewRowsRemovedEventArgs) Handles grdFilters.RowsRemoved
            SetGroupDirty()
        End Sub

        Private Sub grdFilters_SelectionChanged(sender As Object, e As EventArgs) Handles grdFilters.SelectionChanged
            btnRemoveFilter.Enabled = m_canEdit AndAlso grdFilters.SelectedRows.Count > 0
        End Sub

        Private Sub btnAddFilter_Click(sender As Object, e As EventArgs) Handles btnAddFilter.Click
            AddGridRow(grdFilters)
            SetGroupDirty()
            ' Ready to type the values of the new filter.
            grdFilters.Focus()
            grdFilters.CurrentCell = grdFilters.Rows(grdFilters.Rows.Count - 1).Cells(colValues.Index)
        End Sub

        Private Sub btnRemoveFilter_Click(sender As Object, e As EventArgs) Handles btnRemoveFilter.Click
            RemoveSelectedRows(grdFilters)
        End Sub

        Private Sub SetGroupDirty()
            If m_filling Then Exit Sub
            m_groupDirty = True
            UpdateApply()
        End Sub

#End Region

#Region "Driver packages"

        ''' <summary>Shows the packages that the server has in the group and forgets the unsaved changes to them.</summary>
        Private Sub SetSavedPackages(packages As List(Of DriverPackageDto))
            m_savedPackages = packages
            m_packages = packages.ToList()
            m_packagesDirty = False
            ShowPackages()
        End Sub

        Private Sub ShowPackages()
            lblPackagesIntro.Text = Loc.Format("PackagesInGroup.Message", m_packages.Count)
            lvPackages.BeginUpdate()
            lvPackages.Items.Clear()
            For Each p As DriverPackageDto In m_packages.OrderBy(Function(x As DriverPackageDto) x.DisplayName, StringComparer.CurrentCultureIgnoreCase)
                lvPackages.Items.Add(New ListViewItem(New String() {If(String.IsNullOrEmpty(p.DisplayName), p.InfName, p.DisplayName), p.ClassName, p.Version, p.Architecture}) With {.Tag = p})
            Next
            lvPackages.EndUpdate()
            EnableEditing()
        End Sub

        Private Sub lvPackages_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvPackages.SelectedIndexChanged
            EnableEditing()
        End Sub

        Private Sub lvPackages_KeyDown(sender As Object, e As KeyEventArgs) Handles lvPackages.KeyDown
            If e.KeyData = Keys.Delete Then btnRemovePackage.PerformClick()
        End Sub

        Private Sub lvPackages_Resize(sender As Object, e As EventArgs) Handles lvPackages.Resize
            colPackage.Width = Math.Max(WindowHelper.ScaleLogical(120), lvPackages.ClientSize.Width - colClass.Width - colVersion.Width - colArchitecture.Width - WindowHelper.ScaleLogical(4))
        End Sub

        ''' <summary>Offers the packages that are not in the list; the ticked ones are added to it, and to the group on Apply.</summary>
        Private Async Sub btnAddPackage_Click(sender As Object, e As EventArgs) Handles btnAddPackage.Click
            ShowError(Nothing)
            btnAddPackage.Enabled = False
            Try
                Dim all As List(Of DriverPackageDto) = Await m_api.GetDriversAsync()
                If IsDisposed OrElse Not Visible Then Exit Sub
                Dim listed As New HashSet(Of String)(m_packages.Select(Function(p As DriverPackageDto) p.Id))
                Dim others As List(Of DriverPackageDto) = all.Where(Function(p As DriverPackageDto) Not listed.Contains(p.Id)).ToList()
                If others.Count = 0 Then
                    ShowError(If(all.Count = 0, Loc("NoDriverPackages.Message"), Loc("EveryPackageInGroup.Message")))
                    Exit Sub
                End If
                Using dialog As New DriverGroupAddPackagesDialog(m_group.Name, others)
                    If dialog.ShowDialog(Me) <> DialogResult.OK Then Exit Sub
                    Dim picked As New HashSet(Of String)(dialog.PickedPackages)
                    m_packages.AddRange(others.Where(Function(p As DriverPackageDto) picked.Contains(p.Id)))
                End Using
                m_packagesDirty = True
                ShowPackages()
            Catch ex As Exception
                If Not IsDisposed Then ShowError(Ui.DescribeError(ex))
            Finally
                If Not IsDisposed Then EnableEditing()
            End Try
        End Sub

        Private Sub btnRemovePackage_Click(sender As Object, e As EventArgs) Handles btnRemovePackage.Click
            For Each item As ListViewItem In lvPackages.SelectedItems
                m_packages.Remove(DirectCast(item.Tag, DriverPackageDto))
            Next
            m_packagesDirty = True
            ShowPackages()
        End Sub

#End Region

#Region "OK, Cancel, Apply"

        Private Async Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
            If Not m_canEdit OrElse Not IsDirty Then
                DialogResult = If(m_saved, DialogResult.OK, DialogResult.Cancel)
                Exit Sub
            End If
            If Await ApplyAsync() Then DialogResult = DialogResult.OK
        End Sub

        Private Async Sub btnApply_Click(sender As Object, e As EventArgs) Handles btnApply.Click
            Await ApplyAsync()
        End Sub

        Private ReadOnly Property IsDirty As Boolean
            Get
                Return m_groupDirty OrElse m_packagesDirty
            End Get
        End Property

        Private Sub UpdateApply()
            btnApply.Enabled = m_canEdit AndAlso IsDirty
        End Sub

        ''' <summary>Enables the buttons that fit the role, what was read and the selection.</summary>
        Private Sub EnableEditing()
            btnRemoveFilter.Enabled = m_canEdit AndAlso grdFilters.SelectedRows.Count > 0
            btnAddPackage.Enabled = m_canEdit AndAlso m_savedPackages IsNot Nothing
            btnRemovePackage.Enabled = btnAddPackage.Enabled AndAlso lvPackages.SelectedItems.Count > 0
            UpdateApply()
        End Sub

        ''' <summary>
        ''' Saves the settings and filters of the group, then adds the new packages and removes the dropped
        ''' ones, then shows the group as the server has it.
        ''' </summary>
        Private Async Function SaveAsync() As Task
            If m_groupDirty Then
                Dim name As String = txtName.Text.Trim()
                If name.Length = 0 Then Throw New FormatException(Loc("EnterNameDriverGroup.Message"))
                Dim description As String = txtDescription.Text.Trim()
                Dim request As New DriverGroupRequest With {
                    .Name = name,
                    .Description = If(description.Length = 0, Nothing, description),
                    .Enabled = chkEnabled.Checked,
                    .Applicability = DirectCast(cboApplicability.SelectedItem, KeyValuePair(Of String, String)).Key,
                    .Filters = ReadGridRows(grdFilters).Select(Function(r As String()) New DriverFilterDto With {.Type = r(0), .Policy = r(1), .Values = If(Ui.SplitList(r(2)), New List(Of String))}).ToList()}
                ' The packages are saved under the new name.
                ShowGroup(Await m_api.UpdateDriverGroupAsync(m_group.Name, request))
            End If

            If m_packagesDirty Then
                Dim before As List(Of String) = m_savedPackages.Select(Function(p As DriverPackageDto) p.Id).ToList()
                Dim after As List(Of String) = m_packages.Select(Function(p As DriverPackageDto) p.Id).ToList()
                Dim added As List(Of String) = after.Except(before).ToList()
                Dim removed As List(Of String) = before.Except(after).ToList()
                Dim group As DriverGroupDto = m_group
                If added.Count > 0 Then group = Await m_api.AddDriverGroupPackagesAsync(m_group.Name, added)
                If removed.Count > 0 Then group = Await m_api.RemoveDriverGroupPackagesAsync(m_group.Name, removed)
                ShowGroup(group)
                SetSavedPackages(Await m_api.GetDriverGroupPackagesAsync(m_group.Name))
            End If
        End Function

        ''' <summary>Saves with the dialog disabled; on failure the reason is shown and the dialog stays open.</summary>
        Private Async Function ApplyAsync() As Task(Of Boolean)
            ShowError(Nothing)
            pnlBody.Enabled = False
            btnOk.Enabled = False
            btnCancel.Enabled = False
            btnApply.Enabled = False
            UseWaitCursor = True
            Try
                Await SaveAsync()
                m_saved = True
                Return True
            Catch ex As Exception
                ' Part of the changes may be saved already; the list reloads when the dialog closes.
                m_saved = True
                ShowError(Ui.DescribeError(ex))
                Return False
            Finally
                UseWaitCursor = False
                pnlBody.Enabled = True
                btnOk.Enabled = True
                btnCancel.Enabled = True
                EnableEditing()
            End Try
        End Function

        ''' <summary>Cancel after Apply still reports the applied changes to the caller.</summary>
        Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
            If DialogResult = DialogResult.Cancel AndAlso m_saved Then DialogResult = DialogResult.OK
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

        ''' <summary>Fills a drop-down column of the grid with its values.</summary>
        Private Shared Sub SetColumnValues(column As DataGridViewComboBoxColumn, values As IEnumerable(Of KeyValuePair(Of String, String)))
            column.DisplayMember = "Value"
            column.ValueMember = "Key"
            column.Items.Clear()
            column.Items.AddRange(values.Cast(Of Object)().ToArray())
        End Sub

        ''' <summary>Adds a row; with no values, each drop-down starts on its first entry.</summary>
        Private Shared Sub AddGridRow(grid As DataGridView, ParamArray values As Object())
            Dim cells(grid.Columns.Count - 1) As Object
            For i As Integer = 0 To cells.Length - 1
                Dim combo As DataGridViewComboBoxColumn = TryCast(grid.Columns(i), DataGridViewComboBoxColumn)
                Dim value As Object = If(values IsNot Nothing AndAlso i < values.Length, values(i), Nothing)
                If combo IsNot Nothing AndAlso (value Is Nothing OrElse Not combo.Items.Cast(Of KeyValuePair(Of String, String))().Any(Function(o) o.Key = CStr(value))) Then
                    ' Keep a value the server sent that this console does not know.
                    If value IsNot Nothing Then
                        combo.Items.Add(New KeyValuePair(Of String, String)(CStr(value), CStr(value)))
                    Else
                        value = DirectCast(combo.Items(0), KeyValuePair(Of String, String)).Key
                    End If
                End If
                cells(i) = value
            Next
            grid.Rows.Add(cells)
        End Sub

        Private Shared Sub RemoveSelectedRows(grid As DataGridView)
            For Each row As DataGridViewRow In grid.SelectedRows.Cast(Of DataGridViewRow)().ToList()
                grid.Rows.Remove(row)
            Next
        End Sub

        ''' <summary>The rows as trimmed text arrays, finishing a pending edit first.</summary>
        Private Shared Function ReadGridRows(grid As DataGridView) As List(Of String())
            grid.EndEdit()
            Return grid.Rows.Cast(Of DataGridViewRow)().Select(Function(r) r.Cells.Cast(Of DataGridViewCell)().Select(Function(c) If(c.Value Is Nothing, String.Empty, Convert.ToString(c.Value).Trim())).ToArray()).ToList()
        End Function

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

        ''' <summary>The shell's large folder icon for the header (an application icon when it is not available).</summary>
        Private Shared Function LoadGroupIcon() As Image
            Const SIID_FOLDER As Integer = 3
            Const SHGSI_ICON As UInteger = &H100UI
            Dim info As New SHSTOCKICONINFO With {.cbSize = CUInt(Marshal.SizeOf(GetType(SHSTOCKICONINFO)))}
            If SHGetStockIconInfo(SIID_FOLDER, SHGSI_ICON, info) = 0 AndAlso info.hIcon <> IntPtr.Zero Then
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

        ''' <summary>Shows the texts of the designer in the language of the program (see the [DriverGroupPropertiesDialog] section of the language files).</summary>
        Private Sub LocalizeControls()
            Text = Loc("Form.Text")
            tpGeneral.Text = Loc("tpGeneral.Text")
            chkEnabled.Text = Loc("chkEnabled.Text")
            lblDescriptionCaption.Text = Loc("lblDescriptionCaption.Text")
            lblApplicabilityCaption.Text = Loc("lblApplicabilityCaption.Text")
            lblPackagesCaption.Text = Loc("lblPackagesCaption.Text")
            lblFiltersCaption.Text = Loc("lblFiltersCaption.Text")
            lblCreatedCaption.Text = Loc("lblCreatedCaption.Text")
            lblIdCaption.Text = Loc("lblIdCaption.Text")
            tpFilters.Text = Loc("tpFilters.Text")
            lblFiltersIntro.Text = Loc("lblFiltersIntro.Text")
            colType.HeaderText = Loc("colType.HeaderText")
            colPolicy.HeaderText = Loc("colPolicy.HeaderText")
            colValues.HeaderText = Loc("colValues.HeaderText")
            btnAddFilter.Text = Loc("btnAddFilter.Text")
            btnRemoveFilter.Text = Loc("btnRemoveFilter.Text")
            tpPackages.Text = Loc("tpPackages.Text")
            lblPackagesIntro.Text = Loc("lblPackagesIntro.Text")
            colPackage.Text = Loc("colPackage.Text")
            colClass.Text = Loc("colClass.Text")
            colVersion.Text = Loc("colVersion.Text")
            colArchitecture.Text = Loc("colArchitecture.Text")
            btnAddPackage.Text = Loc("btnAddPackage.Text")
            btnRemovePackage.Text = Loc("btnRemovePackage.Text")
            tpAllSettings.Text = Loc("tpAllSettings.Text")
            btnCopyJson.Text = Loc("btnCopyJson.Text")
            btnApply.Text = Loc("btnApply.Text")
            btnCancel.Text = Loc("btnCancel.Text")
            btnOk.Text = Loc("btnOk.Text")
            Ui.FitTabs(Me, tabProperties)
        End Sub

    End Class

End Namespace
