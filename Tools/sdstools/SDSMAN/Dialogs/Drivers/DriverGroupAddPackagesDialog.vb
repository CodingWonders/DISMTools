Imports SdsManager.Api.Models
Imports SdsManager.Controls
Imports SdsManager.Services

Namespace Dialogs

    ''' <summary>
    ''' Lists the packages that are not in a driver group yet; the ticked ones are added, or only returned for
    ''' the Properties sheet of the group, which adds them itself.
    ''' </summary>
    Public Class DriverGroupAddPackagesDialog

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("DriverGroupAddPackagesDialog")

        Private ReadOnly m_api As SdsApi
        Private ReadOnly m_groupName As String
        Private m_picked As New List(Of String)

        ''' <summary>For the designer.</summary>
        Public Sub New()
            InitializeComponent()
            LocalizeControls()
            ThemeHelper.ApplyColors(Me)
        End Sub

        ''' <param name="candidates">The packages that can be added (not in the group yet).</param>
        Public Sub New(api As SdsApi, groupName As String, candidates As IEnumerable(Of DriverPackageDto))
            Me.New()
            m_api = api
            m_groupName = groupName
            Text = Loc.Format("AddPackages.Label", groupName)
            For Each p As DriverPackageDto In candidates
                lvPackages.Items.Add(New ListViewItem(New String() {If(String.IsNullOrEmpty(p.DisplayName), p.InfName, p.DisplayName), p.ClassName, p.Version, p.Architecture, p.InfName}) With {.Tag = p.Id})
            Next
        End Sub

        ''' <summary>Only picks packages: nothing is sent to the server.</summary>
        ''' <param name="candidates">The packages that can be picked.</param>
        Public Sub New(groupName As String, candidates As IEnumerable(Of DriverPackageDto))
            Me.New(Nothing, groupName, candidates)
        End Sub

        ''' <summary>The ids of the packages that were ticked when the dialog was accepted.</summary>
        Public ReadOnly Property PickedPackages As IList(Of String)
            Get
                Return m_picked
            End Get
        End Property

        Private Async Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
            Await SubmitAsync(AddressOf AddAsync)
        End Sub

        Private Async Function AddAsync() As Task
            m_picked = lvPackages.CheckedItems.Cast(Of ListViewItem)().Select(Function(i As ListViewItem) CStr(i.Tag)).ToList()
            If m_picked.Count = 0 Then Throw New InvalidOperationException(Loc("TickPackagesAdd.Message"))
            If m_api IsNot Nothing Then Await m_api.AddDriverGroupPackagesAsync(m_groupName, m_picked)
        End Function

#Region "Dialog plumbing"

        Protected Overrides Sub OnLoad(e As EventArgs)
            MyBase.OnLoad(e)
            FitToContent()
            ' It was centred at the size of the designer
            CenterToParent()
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

        ''' <summary>Shows the texts of the designer in the language of the program (see the [DriverGroupAddPackagesDialog] section of the language files).</summary>
        Private Sub LocalizeControls()
            Text = Loc("Form.Text")
            lblPackages.Text = Loc("lblPackages.Text")
            colPackage.Text = Loc("colPackage.Text")
            colClass.Text = Loc("colClass.Text")
            colVersion.Text = Loc("colVersion.Text")
            colArchitecture.Text = Loc("colArchitecture.Text")
            btnCancel.Text = Loc("btnCancel.Text")
            btnOk.Text = Loc("btnOk.Text")
        End Sub

    End Class

End Namespace
