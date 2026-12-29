Imports SdsManager.Api.Models
Imports SdsManager.Controls
Imports SdsManager.Services

Namespace Dialogs

    ''' <summary>Creates a driver group, filters included. DriverGroupPropertiesDialog changes the ones that exist.</summary>
    Public Class DriverGroupEditDialog

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("DriverGroupEditDialog")

        Private ReadOnly m_api As SdsApi

        ''' <summary>For the designer.</summary>
        Public Sub New()
            InitializeComponent()
            LocalizeControls()
            ThemeHelper.ApplyColors(Me)
            ' DataGridView keeps its 96 DPI row height when the dialog scales: make the rows fit the font at any DPI
            grdFilters.RowTemplate.Height = Math.Max(grdFilters.RowTemplate.Height, grdFilters.Font.Height + WindowHelper.ScaleLogical(7))
            SetColumnValues(colType, Ui.DescribeValues("FilterType", SdsEnums.DriverFilterTypes))
            SetColumnValues(colPolicy, Ui.DescribeValues("FilterPolicy", SdsEnums.DriverFilterPolicies))
        End Sub

        Public Sub New(api As SdsApi)
            Me.New()
            m_api = api
            SetChoices(cboApplicability, SdsEnums.DriverApplicability.Select(Function(a As String) New KeyValuePair(Of String, String)(a, Loc("Applicability." & a & ".Label"))), "Matching")
            chkEnabled.Checked = True
        End Sub

        Private Sub btnAddFilter_Click(sender As Object, e As EventArgs) Handles btnAddFilter.Click
            AddGridRow(grdFilters)
        End Sub

        Private Sub btnRemoveFilter_Click(sender As Object, e As EventArgs) Handles btnRemoveFilter.Click
            RemoveSelectedRows(grdFilters)
        End Sub

        Private Async Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
            Await SubmitAsync(AddressOf SaveAsync)
        End Sub

        Private Function SaveAsync() As Task
            Dim request As New DriverGroupRequest With {
                .Name = TextOrNull(txtName),
                .Description = TextOrNull(txtDescription),
                .Applicability = ChoiceOrNull(cboApplicability),
                .Enabled = chkEnabled.Checked,
                .Filters = ReadGridRows(grdFilters).Select(Function(r) New DriverFilterDto With {.Type = r(0), .Policy = r(1), .Values = If(Ui.SplitList(r(2)), New List(Of String))}).ToList()}
            Return m_api.CreateDriverGroupAsync(request)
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
            ' A dialog that grows near the bottom of the screen moves up instead of leaving it.
            Dim area As Rectangle = Screen.FromControl(Me).WorkingArea
            If Bottom > area.Bottom Then Top = Math.Max(area.Top, area.Bottom - Height)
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

        ''' <summary>The trimmed text, Nothing when empty.</summary>
        Private Shared Function TextOrNull(input As Control) As String
            Dim text As String = input.Text.Trim()
            Return If(text.Length = 0, Nothing, text)
        End Function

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

#End Region

        ''' <summary>Shows the texts of the designer in the language of the program (see the [DriverGroupEditDialog] section of the language files).</summary>
        Private Sub LocalizeControls()
            Text = Loc("Form.Text")
            lblName.Text = Loc("lblName.Text")
            lblDescription.Text = Loc("lblDescription.Text")
            lblApplicability.Text = Loc("lblApplicability.Text")
            chkEnabled.Text = Loc("chkEnabled.Text")
            lblFilters.Text = Loc("lblFilters.Text")
            colType.HeaderText = Loc("colType.HeaderText")
            colPolicy.HeaderText = Loc("colPolicy.HeaderText")
            colValues.HeaderText = Loc("colValues.HeaderText")
            btnAddFilter.Text = Loc("btnAddFilter.Text")
            btnRemoveFilter.Text = Loc("btnRemoveFilter.Text")
            btnCancel.Text = Loc("btnCancel.Text")
            btnOk.Text = Loc("btnOk.Text")
        End Sub

    End Class

End Namespace
