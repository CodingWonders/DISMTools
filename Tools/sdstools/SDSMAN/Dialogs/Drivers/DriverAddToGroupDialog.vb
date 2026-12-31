Imports SdsManager.Api.Models
Imports SdsManager.Controls
Imports SdsManager.Services

Namespace Dialogs

    ''' <summary>Adds one driver package to a driver group it is not in yet.</summary>
    Public Class DriverAddToGroupDialog

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("DriverAddToGroupDialog")

        Private ReadOnly m_api As SdsApi
        Private ReadOnly m_packages As List(Of DriverPackageDto)

        ''' <summary>For the designer.</summary>
        Public Sub New()
            InitializeComponent()
            LocalizeControls()
            ThemeHelper.ApplyColors(Me)
        End Sub

        ''' <param name="candidates">The names of the groups the package is not in.</param>
        Public Sub New(api As SdsApi, packages As IEnumerable(Of DriverPackageDto), candidates As IEnumerable(Of String))
            Me.New()
            m_api = api
            m_packages = packages.ToList()
            Text = If(m_packages.Count = 1, Loc.Format("AddGroup.Label", m_packages(0).DisplayName), Loc.Format("AddPackagesGroup.Label", m_packages.Count))
            SetChoices(cboGroup, candidates, Nothing)
        End Sub

        Private Async Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
            Await SubmitAsync(Function() m_api.AddDriverGroupPackagesAsync(ChoiceOrNull(cboGroup), m_packages.Select(Function(p As DriverPackageDto) p.Id)))
        End Sub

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

        ''' <summary>
        ''' Fills a drop-down list with value/label pairs and selects <paramref name="current"/>
        ''' (kept even when it is not one of the options), else the first entry.
        ''' </summary>
        Private Shared Sub SetChoices(combo As ComboBox, options As IEnumerable(Of KeyValuePair(Of String, String)), current As String)
            Dim list As List(Of KeyValuePair(Of String, String)) = options.ToList()
            Dim value As String = If(current, String.Empty)
            If value.Length > 0 AndAlso Not list.Any(Function(o) o.Key = value) Then list.Add(New KeyValuePair(Of String, String)(value, value))
            combo.DisplayMember = "Value"
            combo.ValueMember = "Key"
            combo.Items.Clear()
            For Each o As KeyValuePair(Of String, String) In list
                combo.Items.Add(o)
            Next
            Dim index As Integer = list.FindIndex(Function(o) o.Key = value)
            combo.SelectedIndex = If(index >= 0, index, If(list.Count > 0, 0, -1))
        End Sub

        ''' <summary>Fills a drop-down list with <paramref name="values"/>; <paramref name="emptyLabel"/> adds a first entry that means null.</summary>
        Private Shared Sub SetChoices(combo As ComboBox, values As IEnumerable(Of String), current As String, Optional emptyLabel As String = Nothing)
            Dim options As List(Of KeyValuePair(Of String, String)) = values.Select(Function(v) New KeyValuePair(Of String, String)(v, v)).ToList()
            If emptyLabel IsNot Nothing Then options.Insert(0, New KeyValuePair(Of String, String)(String.Empty, emptyLabel))
            SetChoices(combo, options, current)
        End Sub

        ''' <summary>The value of the selected entry, Nothing for none or the empty entry.</summary>
        Private Shared Function ChoiceOrNull(combo As ComboBox) As String
            If combo.SelectedItem Is Nothing Then Return Nothing
            Dim key As String = DirectCast(combo.SelectedItem, KeyValuePair(Of String, String)).Key
            Return If(String.IsNullOrEmpty(key), Nothing, key)
        End Function

#End Region

        ''' <summary>Shows the texts of the designer in the language of the program (see the [DriverAddToGroupDialog] section of the language files).</summary>
        Private Sub LocalizeControls()
            Text = Loc("Form.Text")
            lblGroup.Text = Loc("lblGroup.Text")
            btnCancel.Text = Loc("btnCancel.Text")
            btnOk.Text = Loc("btnOk.Text")
        End Sub

    End Class

End Namespace
