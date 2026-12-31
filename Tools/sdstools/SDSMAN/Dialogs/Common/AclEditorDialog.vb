Imports SdsManager.Api.Models
Imports SdsManager.Controls

Namespace Dialogs

    ''' <summary>
    ''' Permission editor of a group folder or image file (the WDS user filter). Inherited
    ''' entries are listed read only; explicit entries can be edited and are saved together.
    ''' </summary>
    Public Class AclEditorDialog

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("AclEditorDialog")

        Private ReadOnly m_save As Func(Of AclDto, Task)

        ''' <summary>For the designer.</summary>
        Public Sub New()
            InitializeComponent()
            LocalizeControls()
            ThemeHelper.ApplyColors(Me)
            ' DataGridView keeps its 96 DPI row height when the dialog scales: make the rows fit the font at any DPI
            grdEntries.RowTemplate.Height = Math.Max(grdEntries.RowTemplate.Height, grdEntries.Font.Height + WindowHelper.ScaleLogical(7))
            SetColumnValues(colAccess, Ui.DescribeValues("Access", SdsEnums.AclAccess))
            SetColumnValues(colType, Ui.DescribeValues("EntryType", {"Allow", "Deny"}))
        End Sub

        ''' <param name="save">Sends the edited permissions; its errors stay in the dialog.</param>
        Public Sub New(title As String, acl As AclDto, save As Func(Of AclDto, Task))
            Me.New()
            Text = title
            m_save = save

            Dim entries As List(Of AclEntryDto) = If(acl.Entries, New List(Of AclEntryDto))
            Dim inherited As List(Of AclEntryDto) = entries.Where(Function(e) e.Inherited).ToList()
            chkInheritFromParent.Checked = acl.InheritFromParent
            SetMultiline(txtInherited, If(inherited.Count = 0, Loc("None.Message"),
                String.Join(Environment.NewLine, inherited.Select(Function(e) String.Format("{0,-12} {1,-18} {2}", Ui.DescribeValue("EntryType", If(e.Allow, "Allow", "Deny")), Ui.DescribeValue("Access", e.Access), e.Identity)))))
            For Each e As AclEntryDto In entries.Where(Function(x) Not x.Inherited)
                AddGridRow(grdEntries, e.Identity, e.Access, If(e.Allow, "Allow", "Deny"))
            Next
        End Sub

        Private Sub btnAddEntry_Click(sender As Object, e As EventArgs) Handles btnAddEntry.Click
            AddGridRow(grdEntries)
        End Sub

        Private Sub btnRemoveEntry_Click(sender As Object, e As EventArgs) Handles btnRemoveEntry.Click
            RemoveSelectedRows(grdEntries)
        End Sub

        Private Async Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
            Await SubmitAsync(AddressOf SaveAsync)
        End Sub

        Private Function SaveAsync() As Task
            Dim explicitEntries As List(Of AclEntryDto) = ReadGridRows(grdEntries).
                Where(Function(r) r(0).Length > 0).
                Select(Function(r) New AclEntryDto With {.Identity = r(0), .Access = r(1), .Allow = (r(2) <> "Deny")}).ToList()
            Return m_save(New AclDto With {.InheritFromParent = chkInheritFromParent.Checked, .Entries = explicitEntries})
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

        ''' <summary>Puts text in a multiline box with Windows line ends.</summary>
        Private Shared Sub SetMultiline(box As TextBox, text As String)
            box.Text = If(text, String.Empty).Replace(vbCrLf, vbLf).Replace(vbLf, vbCrLf)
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

#End Region

        ''' <summary>Shows the texts of the designer in the language of the program (see the [AclEditorDialog] section of the language files).</summary>
        Private Sub LocalizeControls()
            Text = Loc("Form.Text")
            btnAddEntry.Text = Loc("btnAddEntry.Text")
            btnRemoveEntry.Text = Loc("btnRemoveEntry.Text")
            colIdentity.HeaderText = Loc("colIdentity.HeaderText")
            colAccess.HeaderText = Loc("colAccess.HeaderText")
            colType.HeaderText = Loc("colType.HeaderText")
            lblEntries.Text = Loc("lblEntries.Text")
            chkInheritFromParent.Text = Loc("chkInheritFromParent.Text")
            lblInherited.Text = Loc("lblInherited.Text")
            btnCancel.Text = Loc("btnCancel.Text")
            btnOk.Text = Loc("btnOk.Text")
        End Sub

    End Class

End Namespace
