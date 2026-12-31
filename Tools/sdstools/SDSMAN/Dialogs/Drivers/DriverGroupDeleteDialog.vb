Imports System.Net
Imports SdsManager.Api
Imports SdsManager.Api.Models
Imports SdsManager.Controls
Imports SdsManager.Services

Namespace Dialogs

    ''' <summary>Deletes driver groups, optionally with the driver packages in them.</summary>
    Public Class DriverGroupDeleteDialog

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("DriverGroupDeleteDialog")
        Private Shared ReadOnly GroupsLoc As SectionLocalizer = LocalizationService.ForSection("DriverGroupsPage")
        Private Shared ReadOnly PackagesLoc As SectionLocalizer = LocalizationService.ForSection("DriversPage")

        Private ReadOnly m_api As SdsApi
        Private ReadOnly m_groups As New List(Of DriverGroupDto)()
        Private ReadOnly m_packages As New List(Of DriverPackageDto)()
        ''' <summary>The names of all the groups to delete, also once they are gone.</summary>
        Private ReadOnly m_names As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Private m_changed As Boolean

        ''' <summary>For the designer.</summary>
        Public Sub New()
            InitializeComponent()
            LocalizeControls()
            ThemeHelper.ApplyColors(Me)
        End Sub

        ''' <param name="question">Asks about the groups by name.</param>
        ''' <param name="packages">The packages in the groups. One that is in several of them counts once.</param>
        Public Sub New(api As SdsApi, question As String, groups As IEnumerable(Of DriverGroupDto), packages As IEnumerable(Of DriverPackageDto))
            Me.New()
            m_api = api
            m_groups.AddRange(groups)
            m_names.UnionWith(m_groups.Select(Function(g As DriverGroupDto) g.Name))
            m_packages.AddRange(packages.GroupBy(Function(p As DriverPackageDto) p.Id).Select(Function(same) same.First()))
            Text = If(m_groups.Count = 1, GroupsLoc("DeleteDriverGroup.Label"), GroupsLoc("DeleteDriverGroups.Label"))
            lblLead.Text = question
            ShowPackages()
        End Sub

        ''' <summary>Shows how many packages there are, and what happens to them.</summary>
        Private Sub ShowPackages()
            Dim one As Boolean = m_names.Count = 1
            chkDeletePackages.Text = If(one, Loc.Format("AlsoDeletePackagesContains.Message", m_packages.Count), Loc.Format("AlsoDeletePackagesThey.Message", m_packages.Count))
            chkDeletePackages.Enabled = m_packages.Count > 0
            If chkDeletePackages.Checked AndAlso m_packages.Count > 0 Then
                lblNote.Text = DescribeLoss()
                lblNote.ForeColor = Ui.Warn
            Else
                lblNote.Text = If(one, GroupsLoc("PackagesAreKept.Message"), GroupsLoc("TheirPackagesAreKept.Message"))
                lblNote.ForeColor = Ui.Muted
            End If
            lblNote.Visible = m_packages.Count > 0
            If IsHandleCreated Then FitToContent()
        End Sub

        ''' <summary>What is lost with the packages: their folders, or their place in groups that stay.</summary>
        Private Function DescribeLoss() As String
            Dim others As New List(Of String)()
            Dim sharedCount As Integer = 0
            For Each package As DriverPackageDto In m_packages
                If package.Groups Is Nothing Then Continue For
                Dim staying As List(Of String) = package.Groups.Where(Function(name) Not m_names.Contains(name)).ToList()
                If staying.Count > 0 Then sharedCount += 1
                others = others.Union(staying, StringComparer.OrdinalIgnoreCase).ToList()
            Next
            If sharedCount = 0 Then Return If(m_packages.Count = 1, PackagesLoc("FolderDeletedToo.Message"), PackagesLoc("TheirFoldersAreDeletedToo.Message"))
            Const Shown As Integer = 4
            Dim names As String = String.Join(", ", others.Take(Shown)) & If(others.Count > Shown, ", " & ChrW(&H2026), "")
            Return Loc.Format("SharedPackages.Message", sharedCount, names)
        End Function

        Private Sub chkDeletePackages_CheckedChanged(sender As Object, e As EventArgs) Handles chkDeletePackages.CheckedChanged
            ShowPackages()
        End Sub

        Private Async Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
            Dim withPackages As Boolean = chkDeletePackages.Checked
            chkDeletePackages.Enabled = False
            Await SubmitAsync(Function() DeleteAsync(withPackages))
            If DialogResult <> DialogResult.OK Then ShowPackages()
        End Sub

        ''' <summary>The packages go first: when one of them stays, so do the groups, and this can be tried again.</summary>
        Private Async Function DeleteAsync(withPackages As Boolean) As Task
            If withPackages Then Await RunAllAsync(m_packages, Function(p As DriverPackageDto) p.DisplayName, Function(p As DriverPackageDto) DeletePackageAsync(p.Id))
            Await RunAllAsync(m_groups, Function(g As DriverGroupDto) g.Name, Function(g As DriverGroupDto) m_api.DeleteDriverGroupAsync(g.Name))
        End Function

        ''' <summary>Deletes a package. One that is already gone is no problem.</summary>
        Private Async Function DeletePackageAsync(id As String) As Task
            Try
                Await m_api.DeleteDriverAsync(id)
            Catch ex As SdsApiException When ex.StatusCode = HttpStatusCode.NotFound
            End Try
        End Function

        ''' <summary>
        ''' Does the work for each item left. One that succeeds is taken off the list, so trying again
        ''' after a failure repeats only the failed ones.
        ''' </summary>
        Private Async Function RunAllAsync(Of T)(items As List(Of T), describe As Func(Of T, String), work As Func(Of T, Task)) As Task
            Dim count As Integer = items.Count
            Dim failures As New List(Of String)()
            For Each item As T In items.ToList()
                Try
                    Await work(item)
                    items.Remove(item)
                    m_changed = True
                Catch ex As Exception
                    failures.Add(If(count = 1, "", describe(item) & ": ") & Ui.DescribeError(ex))
                End Try
            Next
            If failures.Count > 0 Then Throw New InvalidOperationException(String.Join(Environment.NewLine, failures))
        End Function

        ''' <summary>True once something was deleted, even when the dialog was then cancelled.</summary>
        Public ReadOnly Property Changed As Boolean
            Get
                Return m_changed
            End Get
        End Property

#Region "Dialog plumbing"

        Protected Overrides Sub OnLoad(e As EventArgs)
            MyBase.OnLoad(e)
            FitToContent()
            ' It was centred at the size of the designer
            CenterToParent()
        End Sub

        ''' <summary>The dialog stays until the server is done, so that the page then shows what is left.</summary>
        Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
            If e.CloseReason = CloseReason.UserClosing AndAlso Not btnCancel.Enabled Then e.Cancel = True
            MyBase.OnFormClosing(e)
        End Sub

        ''' <summary>Sizes the dialog to its content, at most the height of the screen.</summary>
        Private Sub FitToContent()
            PerformLayout()
            Dim content As Integer = pnlBody.Controls.Cast(Of Control)().Sum(Function(c) c.Height) + pnlBody.Padding.Vertical + If(lblError.Visible, lblError.Height, 0)
            Dim maxHeight As Integer = Screen.FromControl(Me).WorkingArea.Height - WindowHelper.ScaleLogical(80) - (Height - ClientSize.Height)
            ClientSize = New Size(ClientSize.Width, Math.Max(WindowHelper.ScaleLogical(120), Math.Min(content + pnlButtons.Height + WindowHelper.ScaleLogical(8), maxHeight)))
        End Sub

        ''' <summary>
        ''' Runs the work of OK with the buttons disabled. When it succeeds the dialog closes with
        ''' DialogResult.OK; when it throws, the reason is shown in the dialog and it stays open.
        ''' </summary>
        Private Async Function SubmitAsync(work As Func(Of Task)) As Task
            ShowError(Nothing)
            btnOk.Enabled = False
            btnCancel.Enabled = False
            UseWaitCursor = True
            Try
                Await work()
                DialogResult = DialogResult.OK
            Catch ex As Exception
                ShowError(Ui.DescribeError(ex))
            Finally
                UseWaitCursor = False
                btnOk.Enabled = True
                btnCancel.Enabled = True
            End Try
        End Function

        ''' <summary>Shows a message in the error line; Nothing hides it.</summary>
        Private Sub ShowError(message As String)
            lblError.Text = message
            lblError.Visible = Not String.IsNullOrEmpty(message)
            If IsHandleCreated Then FitToContent()
        End Sub

#End Region

        ''' <summary>Shows the texts of the designer in the language of the program (see the [DriverGroupDeleteDialog] section of the language files).</summary>
        Private Sub LocalizeControls()
            Text = GroupsLoc("DeleteDriverGroup.Label")
            lblLead.Text = Loc("lblLead.Text")
            chkDeletePackages.Text = Loc("chkDeletePackages.Text")
            lblNote.Text = GroupsLoc("PackagesAreKept.Message")
            btnCancel.Text = Loc("btnCancel.Text")
            btnOk.Text = Loc("btnOk.Text")
        End Sub

    End Class

End Namespace
