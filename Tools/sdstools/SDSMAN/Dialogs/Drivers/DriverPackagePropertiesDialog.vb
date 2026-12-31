Imports System.ComponentModel
Imports System.Runtime.InteropServices
Imports Newtonsoft.Json.Linq
Imports SdsManager.Api
Imports SdsManager.Api.Models
Imports SdsManager.Controls
Imports SdsManager.Services

Namespace Dialogs

    ''' <summary>
    ''' The Properties sheet of a driver package, laid out like the one of WDS: General (name,
    ''' enabled and what the INF declares), Drivers (the hardware IDs it serves), Driver Groups
    ''' (the groups it belongs to, which can be changed) and All settings (every property in a
    ''' property grid, and a button that copies the package as JSON). OK and Apply save; Cancel
    ''' discards what has not been applied.
    ''' </summary>
    Public Class DriverPackagePropertiesDialog

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("DriverPackagePropertiesDialog")

        Private ReadOnly m_api As SdsApi
        Private ReadOnly m_canEdit As Boolean
        Private m_package As DriverPackageDto

        ''' <summary>Every driver group on the server (descriptions and the Add list); empty until loaded.</summary>
        Private m_allGroups As New List(Of DriverGroupDto)
        ''' <summary>The groups as listed in the dialog, saved on Apply.</summary>
        Private m_groups As New List(Of String)

        Private m_filling As Boolean
        Private m_generalDirty As Boolean
        Private m_groupsDirty As Boolean
        Private m_saved As Boolean

        ''' <summary>The object as the API returns it, for Copy JSON.</summary>
        Private m_json As String

        ''' <summary>For the designer.</summary>
        Public Sub New()
            InitializeComponent()
            LocalizeControls()
            ThemeHelper.ApplyColors(Me)
            For Each separator As Control In New Control() {sepName, sepTraits, sepFiles}
                separator.BackColor = Ui.Hairline
            Next
        End Sub

        ''' <param name="package">The package with its hardware IDs (GET api/drivers/{id}).</param>
        ''' <param name="canEdit">False for the Reader role: everything is shown read-only.</param>
        Public Sub New(api As SdsApi, package As DriverPackageDto, canEdit As Boolean)
            Me.New()
            m_api = api
            m_canEdit = canEdit
            picPackage.Image = LoadPackageIcon()

            txtName.ReadOnly = Not canEdit
            chkEnabled.Enabled = canEdit
            btnApply.Visible = canEdit
            btnCancel.Visible = canEdit
            ShowPackage(package)
            EnableGroupEditing()
        End Sub

        ''' <summary>True once something was saved (OK or Apply), so the caller reloads its list.</summary>
        Public ReadOnly Property Saved As Boolean
            Get
                Return m_saved
            End Get
        End Property

        ''' <summary>Loads the driver groups for their descriptions and the Add list.</summary>
        Protected Overrides Async Sub OnShown(e As EventArgs)
            MyBase.OnShown(e)
            Try
                Dim groups As List(Of DriverGroupDto) = Await m_api.GetDriverGroupsAsync()
                If IsDisposed Then Exit Sub
                m_allGroups = groups
                ShowGroups()
            Catch ex As Exception
                If IsDisposed Then Exit Sub
                lblGroupsIntro.Text = Loc.Format("DriverGroupsCouldNotRead.Message", Ui.DescribeError(ex))
                lblGroupsIntro.ForeColor = Ui.Bad
            End Try
        End Sub

#Region "General and Drivers"

        ''' <summary>Shows the package on every tab and forgets the unsaved changes.</summary>
        Private Sub ShowPackage(package As DriverPackageDto)
            m_package = package
            m_filling = True
            Try
                Text = Loc.Format("Properties.Label", If(String.IsNullOrEmpty(package.DisplayName), package.InfName, package.DisplayName))

                ' General
                txtName.Text = package.DisplayName
                chkEnabled.Checked = package.Enabled
                lblProvider.Text = package.Provider
                lblClass.Text = package.ClassName
                lblClassGuid.Text = package.ClassGuid
                lblVersion.Text = package.Version
                lblDate.Text = package.DriverDate
                lblArchitecture.Text = package.Architecture
                lblSigned.Text = If(package.Signed, Loc("Yes.Label"), Loc("No.Label"))
                lblSigned.ForeColor = If(package.Signed, lblProvider.ForeColor, Ui.Warn)
                lblBootCritical.Text = If(package.BootCritical, Loc("Yes.Label"), Loc("No.Label"))
                lblSize.Text = Loc.Format("Bytes.Label", Ui.FormatBytes(package.SizeBytes), package.SizeBytes)
                lblImported.Text = FormatLongDate(package.ImportedUtc)
                lblId.Text = package.Id
                lblInf.Text = If(String.IsNullOrEmpty(package.FolderName), package.InfName, package.FolderName & "\" & package.InfName)
                lblCatalog.Text = package.CatalogFile
                lblLocation.Text = package.UncPath

                ' Drivers
                Dim ids As List(Of HardwareIdDto) = If(package.HardwareIds, New List(Of HardwareIdDto))
                lblDriversIntro.Text = Loc.Format("HardwareIDsPackageInstallsDrivers.Message", ids.Count)
                lvHardwareIds.BeginUpdate()
                lvHardwareIds.Items.Clear()
                For Each id As HardwareIdDto In ids
                    lvHardwareIds.Items.Add(New ListViewItem(New String() {id.HardwareId, id.Description}))
                Next
                lvHardwareIds.EndUpdate()

                ' Driver groups
                m_groups = If(package.Groups, New List(Of String)).ToList()
                ShowGroups()

                ShowSettings(package)
                m_json = SdsRestClient.ToJson(package).Replace(vbCrLf, vbLf).Replace(vbLf, vbCrLf)
            Finally
                m_filling = False
            End Try
            m_generalDirty = False
            m_groupsDirty = False
            UpdateApply()
        End Sub

        Private Sub General_Changed(sender As Object, e As EventArgs) Handles txtName.TextChanged, chkEnabled.CheckedChanged
            If m_filling Then Exit Sub
            m_generalDirty = True
            UpdateApply()
        End Sub

        Private Sub lvHardwareIds_Resize(sender As Object, e As EventArgs) Handles lvHardwareIds.Resize
            colHardwareDescription.Width = Math.Max(WindowHelper.ScaleLogical(80), lvHardwareIds.ClientSize.Width - colHardwareId.Width - WindowHelper.ScaleLogical(4))
        End Sub

#End Region

#Region "Driver groups"

        ''' <summary>Lists the groups of the package and offers the others in the Add list.</summary>
        Private Sub ShowGroups()
            lvGroups.BeginUpdate()
            lvGroups.Items.Clear()
            For Each name As String In m_groups
                Dim group As DriverGroupDto = FindGroup(name)
                lvGroups.Items.Add(New ListViewItem(New String() {name, If(group Is Nothing, String.Empty, group.Description)}))
            Next
            lvGroups.EndUpdate()

            cboAddGroup.Items.Clear()
            For Each group As DriverGroupDto In m_allGroups.OrderBy(Function(g) g.Name, StringComparer.CurrentCultureIgnoreCase)
                If Not m_groups.Contains(group.Name, StringComparer.OrdinalIgnoreCase) Then cboAddGroup.Items.Add(group.Name)
            Next
            If cboAddGroup.Items.Count > 0 Then cboAddGroup.SelectedIndex = 0
            EnableGroupEditing()
        End Sub

        Private Function FindGroup(name As String) As DriverGroupDto
            Return m_allGroups.FirstOrDefault(Function(g) String.Equals(g.Name, name, StringComparison.OrdinalIgnoreCase))
        End Function

        Private Sub EnableGroupEditing()
            cboAddGroup.Enabled = m_canEdit AndAlso cboAddGroup.Items.Count > 0
            btnAddGroup.Enabled = cboAddGroup.Enabled
            btnRemoveGroup.Enabled = m_canEdit AndAlso lvGroups.SelectedItems.Count > 0
        End Sub

        Private Sub lvGroups_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvGroups.SelectedIndexChanged
            EnableGroupEditing()
        End Sub

        Private Sub lvGroups_KeyDown(sender As Object, e As KeyEventArgs) Handles lvGroups.KeyDown
            If e.KeyData = Keys.Delete Then btnRemoveGroup.PerformClick()
        End Sub

        Private Sub lvGroups_Resize(sender As Object, e As EventArgs) Handles lvGroups.Resize
            colGroupDescription.Width = Math.Max(WindowHelper.ScaleLogical(80), lvGroups.ClientSize.Width - colGroup.Width - WindowHelper.ScaleLogical(4))
        End Sub

        Private Sub btnAddGroup_Click(sender As Object, e As EventArgs) Handles btnAddGroup.Click
            Dim name As String = TryCast(cboAddGroup.SelectedItem, String)
            If name Is Nothing Then Exit Sub
            m_groups.Add(name)
            m_groupsDirty = True
            ShowGroups()
            UpdateApply()
        End Sub

        Private Sub btnRemoveGroup_Click(sender As Object, e As EventArgs) Handles btnRemoveGroup.Click
            For Each item As ListViewItem In lvGroups.SelectedItems
                m_groups.RemoveAll(Function(g) String.Equals(g, item.Text, StringComparison.OrdinalIgnoreCase))
            Next
            m_groupsDirty = True
            ShowGroups()
            UpdateApply()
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
                Return m_generalDirty OrElse m_groupsDirty
            End Get
        End Property

        Private Sub UpdateApply()
            btnApply.Enabled = m_canEdit AndAlso IsDirty
        End Sub

        ''' <summary>
        ''' Saves the name and state (PATCH, only what changed), then adds the package to the new
        ''' groups and removes it from the dropped ones, then shows the package as the server has it.
        ''' </summary>
        Private Async Function SaveAsync() As Task
            If m_generalDirty Then
                Dim name As String = txtName.Text.Trim()
                If name.Length = 0 Then Throw New FormatException(Loc("EnterNameDriverPackage.Message"))
                Dim body As New JObject
                If name <> m_package.DisplayName Then body("displayName") = name
                If chkEnabled.Checked <> m_package.Enabled Then body("enabled") = chkEnabled.Checked
                If body.Count > 0 Then Await m_api.UpdateDriverAsync(m_package.Id, body)
            End If

            If m_groupsDirty Then
                Dim before As List(Of String) = If(m_package.Groups, New List(Of String))
                Dim ids As String() = New String() {m_package.Id}
                For Each name As String In m_groups.Where(Function(g) Not before.Contains(g, StringComparer.OrdinalIgnoreCase)).ToList()
                    Await m_api.AddDriverGroupPackagesAsync(name, ids)
                Next
                For Each name As String In before.Where(Function(g) Not m_groups.Contains(g, StringComparer.OrdinalIgnoreCase)).ToList()
                    Await m_api.RemoveDriverGroupPackagesAsync(name, ids)
                Next
            End If

            ShowPackage(Await m_api.GetDriverAsync(m_package.Id))
        End Function

        ''' <summary>Saves with the buttons disabled; on failure the reason is shown and the dialog stays open.</summary>
        Private Async Function ApplyAsync() As Task(Of Boolean)
            ShowError(Nothing)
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
                btnOk.Enabled = True
                btnCancel.Enabled = True
                UpdateApply()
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

        ''' <summary>The shell's large chip icon for the header (an application icon when it is not available).</summary>
        Private Shared Function LoadPackageIcon() As Image
            Const SIID_DRIVERAM As Integer = 12
            Const SHGSI_ICON As UInteger = &H100UI
            Dim info As New SHSTOCKICONINFO With {.cbSize = CUInt(Marshal.SizeOf(GetType(SHSTOCKICONINFO)))}
            If SHGetStockIconInfo(SIID_DRIVERAM, SHGSI_ICON, info) = 0 AndAlso info.hIcon <> IntPtr.Zero Then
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

        ''' <summary>Shows the texts of the designer in the language of the program (see the [DriverPackagePropertiesDialog] section of the language files).</summary>
        Private Sub LocalizeControls()
            Text = Loc("Form.Text")
            tpGeneral.Text = Loc("tpGeneral.Text")
            chkEnabled.Text = Loc("chkEnabled.Text")
            lblProviderCaption.Text = Loc("lblProviderCaption.Text")
            lblClassCaption.Text = Loc("lblClassCaption.Text")
            lblClassGuidCaption.Text = Loc("lblClassGuidCaption.Text")
            lblVersionCaption.Text = Loc("lblVersionCaption.Text")
            lblDateCaption.Text = Loc("lblDateCaption.Text")
            lblArchitectureCaption.Text = Loc("lblArchitectureCaption.Text")
            lblSignedCaption.Text = Loc("lblSignedCaption.Text")
            lblBootCriticalCaption.Text = Loc("lblBootCriticalCaption.Text")
            lblSizeCaption.Text = Loc("lblSizeCaption.Text")
            lblImportedCaption.Text = Loc("lblImportedCaption.Text")
            lblIdCaption.Text = Loc("lblIdCaption.Text")
            lblInfCaption.Text = Loc("lblInfCaption.Text")
            lblCatalogCaption.Text = Loc("lblCatalogCaption.Text")
            lblLocationCaption.Text = Loc("lblLocationCaption.Text")
            tpDrivers.Text = Loc("tpDrivers.Text")
            lblDriversIntro.Text = Loc("lblDriversIntro.Text")
            colHardwareId.Text = Loc("colHardwareId.Text")
            colHardwareDescription.Text = Loc("colHardwareDescription.Text")
            tpGroups.Text = Loc("tpGroups.Text")
            lblGroupsIntro.Text = Loc("lblGroupsIntro.Text")
            colGroup.Text = Loc("colGroup.Text")
            colGroupDescription.Text = Loc("colGroupDescription.Text")
            btnAddGroup.Text = Loc("btnAddGroup.Text")
            btnRemoveGroup.Text = Loc("btnRemoveGroup.Text")
            tpAllSettings.Text = Loc("tpAllSettings.Text")
            btnCopyJson.Text = Loc("btnCopyJson.Text")
            btnApply.Text = Loc("btnApply.Text")
            btnCancel.Text = Loc("btnCancel.Text")
            btnOk.Text = Loc("btnOk.Text")
            Ui.FitTabs(Me, tabProperties)
        End Sub

    End Class

End Namespace
