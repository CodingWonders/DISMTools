Imports DISMTools.Utilities.ReportingUtilities

''' <summary>
''' Lets the user say which provisioned AppX package each added package became, when AppxRevertMatcher could not tell
''' </summary>
''' <remarks>
''' Every row is a package that was added. Choosing an application sets the FullName of its candidate; choosing to keep it leaves
''' FullName empty, so reverting the change does not remove that package
''' </remarks>
Public Class AppxRevertMappingDialog

    Private ReadOnly Candidates As New List(Of AppxRevertCandidate)
    Private ReadOnly ProvisionedFullNames As New List(Of String)

    ''' <summary>
    ''' Whether the combo box is being filled, so its selection does not change a mapping
    ''' </summary>
    Private updatingSelection As Boolean

    ''' <summary>
    ''' Creates the dialog
    ''' </summary>
    ''' <param name="Candidates">The packages to map. Their FullName is set as the user maps them</param>
    ''' <param name="ProvisionedFullNames">The full names of the AppX packages provisioned in the image</param>
    Public Sub New(Candidates As List(Of AppxRevertCandidate), ProvisionedFullNames As IEnumerable(Of String))
        InitializeComponent()
        Me.Candidates.AddRange(Candidates)
        Me.ProvisionedFullNames.AddRange(ProvisionedFullNames.Where(Function(fullName) Not String.IsNullOrEmpty(fullName)).
                                                              Distinct(StringComparer.OrdinalIgnoreCase).
                                                              OrderBy(Function(fullName) fullName, StringComparer.OrdinalIgnoreCase))
        ' Start from the suggestions
        For Each candidate As AppxRevertCandidate In Me.Candidates
            If String.IsNullOrEmpty(candidate.FullName) Then candidate.FullName = candidate.Suggestion
        Next
    End Sub

    Private Shared Function RevertText(Key As String) As String
        Return LocalizationService.ForSection("ChangeRevert")(Key)
    End Function

    Private Sub AppxRevertMappingDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Text = RevertText("Appx.Mapping.Title")
        lblDescription.Text = RevertText("Appx.Mapping.Description")
        chPackageFile.Text = RevertText("Appx.Mapping.FileColumn")
        chIdentity.Text = RevertText("Appx.Mapping.IdentityColumn")
        chApplication.Text = RevertText("Appx.Mapping.ApplicationColumn")
        lblApplication.Text = RevertText("Appx.Mapping.ApplicationLabel")
        OK_Button.Text = RevertText("Appx.Mapping.Ok")
        Cancel_Button.Text = RevertText("Appx.Mapping.Cancel")
        ' Leave room for the label, whatever its length in the language
        cbApplication.Left = lblApplication.Right + 8
        cbApplication.Width = pnlApplication.ClientSize.Width - cbApplication.Left

        BackColor = CurrentTheme.SectionBackgroundColor
        ForeColor = CurrentTheme.ForegroundColor
        lvPackages.BackColor = CurrentTheme.SectionBackgroundColor
        lvPackages.ForeColor = ForeColor
        cbApplication.BackColor = CurrentTheme.SectionBackgroundColor
        cbApplication.ForeColor = ForeColor
        WindowHelper.ToggleDarkTitleBar(WindowHelper.GetWindowHandle(Me), CurrentTheme.IsDark)

        lvPackages.Items.Clear()
        For Each candidate As AppxRevertCandidate In Candidates
            Dim identityText As String = candidate.DescribeIdentity()
            If Not candidate.SourceFound Then identityText = String.Format(RevertText("Appx.Mapping.Recorded"), identityText)
            lvPackages.Items.Add(New ListViewItem(New String() {candidate.PackageFile, identityText, DescribeMapping(candidate)}))
        Next
        If lvPackages.Items.Count > 0 Then lvPackages.Items(0).Selected = True
    End Sub

    ''' <summary>
    ''' Describes what will happen to a package: the application it is mapped to, or that it is kept
    ''' </summary>
    Private Shared Function DescribeMapping(Candidate As AppxRevertCandidate) As String
        If String.IsNullOrEmpty(Candidate.FullName) Then Return RevertText("Appx.Mapping.Keep")
        Return Candidate.FullName
    End Function

    Private Sub lvPackages_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvPackages.SelectedIndexChanged
        updatingSelection = True
        Try
            cbApplication.Items.Clear()
            If lvPackages.SelectedIndices.Count = 0 Then
                cbApplication.Enabled = False
                Exit Sub
            End If
            Dim candidate As AppxRevertCandidate = Candidates(lvPackages.SelectedIndices(0))
            ' Keeping the application comes first, then the packages with the same name, then everything else
            cbApplication.Items.Add(RevertText("Appx.Mapping.Keep"))
            Dim matching As List(Of String) = candidate.Candidates.OrderBy(Function(fullName) fullName, StringComparer.OrdinalIgnoreCase).ToList()
            cbApplication.Items.AddRange(matching.ToArray())
            cbApplication.Items.AddRange(ProvisionedFullNames.Where(Function(fullName) Not matching.Contains(fullName, StringComparer.OrdinalIgnoreCase)).ToArray())
            Dim selectedIndex As Integer = 0
            If Not String.IsNullOrEmpty(candidate.FullName) Then
                For idx As Integer = 1 To cbApplication.Items.Count - 1
                    If String.Equals(CStr(cbApplication.Items(idx)), candidate.FullName, StringComparison.OrdinalIgnoreCase) Then
                        selectedIndex = idx
                        Exit For
                    End If
                Next
            End If
            cbApplication.SelectedIndex = selectedIndex
            cbApplication.Enabled = True
        Finally
            updatingSelection = False
        End Try
    End Sub

    Private Sub cbApplication_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbApplication.SelectedIndexChanged
        If updatingSelection OrElse lvPackages.SelectedIndices.Count = 0 OrElse cbApplication.SelectedIndex < 0 Then Exit Sub
        Dim rowIndex As Integer = lvPackages.SelectedIndices(0)
        Dim candidate As AppxRevertCandidate = Candidates(rowIndex)
        candidate.FullName = If(cbApplication.SelectedIndex = 0, Nothing, CStr(cbApplication.SelectedItem))
        lvPackages.Items(rowIndex).SubItems(2).Text = DescribeMapping(candidate)
    End Sub

End Class
