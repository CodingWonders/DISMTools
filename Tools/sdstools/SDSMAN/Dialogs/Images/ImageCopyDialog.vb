Imports Newtonsoft.Json.Linq
Imports SdsManager.Api.Models
Imports SdsManager.Controls
Imports SdsManager.Services

Namespace Dialogs

    ''' <summary>
    ''' Copies or moves an install image to another image group. On OK the job is queued;
    ''' <see cref="Job"/> is the job to follow.
    ''' </summary>
    Public Class ImageCopyDialog

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("ImageCopyDialog")

        Private ReadOnly m_api As SdsApi
        Private ReadOnly m_items As New List(Of ImageDto)()
        Private m_changed As Boolean
        Private ReadOnly m_move As Boolean
        Private ReadOnly m_jobs As New List(Of Job)()

        ''' <summary>For the designer.</summary>
        Public Sub New()
            InitializeComponent()
            LocalizeControls()
            ThemeHelper.ApplyColors(Me)
            Ui.SetPlaceholder(txtFileName, Loc("DefaultsCurrentName.Label"))
        End Sub

        ''' <param name="move">True to move the image, False to copy it.</param>
        ''' <param name="targets">The names of the other image groups.</param>
        ''' <param name="target">The group to select first, or Nothing.</param>
        Public Sub New(api As SdsApi, images As IEnumerable(Of ImageDto), move As Boolean, targets As IEnumerable(Of String), Optional target As String = Nothing)
            Me.New()
            m_api = api
            m_items.AddRange(images)
            m_move = move
            Dim verb As String = If(move, Loc("Move.Label"), Loc("btnOk.Text"))
            Text = If(m_items.Count = 1, Loc.Format(If(move, "Move2.Label", "Copy.Label"), m_items(0).Name), Loc.Format(If(move, "MoveImages.Label", "CopyImages.Label"), m_items.Count))
            btnOk.Text = verb
            SetChoices(cboTargetGroup, targets, target)
            If m_items.Count = 1 Then
                txtImageName.Text = m_items(0).Name
                txtDescription.Text = m_items(0).Description
            End If
            ' Several images keep their file names, names and descriptions.
            ShowMoreFields(False)
            lnkMore.Visible = m_items.Count = 1
        End Sub

        ''' <summary>The queued job, Nothing until OK succeeded.</summary>
        Public ReadOnly Property Jobs As List(Of Job)
            Get
                Return m_jobs
            End Get
        End Property

        ' The fields most uses leave alone. Once shown they stay, so nothing is sent from a field that is not seen.
        Private Function MoreFields() As Control()
            Return {lblImageName, txtImageName, lblFileName, txtFileName, lblDescription, txtDescription}
        End Function

        Private Sub ShowMoreFields(show As Boolean)
            For Each field As Control In MoreFields()
                field.Visible = show
            Next
            lnkMore.Visible = Not show
        End Sub

        Private Sub lnkMore_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkMore.LinkClicked
            ShowMoreFields(True)
            FitToContent()
            MoreFields().First(Function(c As Control) c.CanSelect).Select()
        End Sub

        Private Async Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
            Await SubmitAsync(AddressOf CopyAsync)
        End Sub

        Private Async Function CopyAsync() As Task
            Dim body As New JObject From {
                {"targetGroup", ChoiceOrNull(cboTargetGroup)},
                {"fileName", TextOrNull(txtFileName)},
                {"name", TextOrNull(txtImageName)},
                {"description", TextOrNull(txtDescription)}}
            Await RunAllAsync(Async Function(i As ImageDto) As Task
                                  m_jobs.Add(Await m_api.CopyImageAsync(i.Id, m_move, body))
                              End Function)
        End Function

        ''' <summary>
        ''' Does the work for each item left. One that succeeds is taken off the list, so trying again
        ''' after a failure repeats only the failed ones.
        ''' </summary>
        Private Async Function RunAllAsync(work As Func(Of ImageDto, Task)) As Task
            Dim count As Integer = m_items.Count
            Dim failures As New List(Of String)()
            For Each item As ImageDto In m_items.ToList()
                Try
                    Await work(item)
                    m_items.Remove(item)
                    m_changed = True
                Catch ex As Exception
                    failures.Add(If(count = 1, "", item.Name & ": ") & Ui.DescribeError(ex))
                End Try
            Next
            If failures.Count > 0 Then Throw New InvalidOperationException(String.Join(Environment.NewLine, failures))
        End Function

        ''' <summary>True once an item was processed, even when the dialog was then cancelled.</summary>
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

        ''' <summary>Sizes the dialog to its content, at most the height of the screen.</summary>
        Private Sub FitToContent()
            PerformLayout()
            Dim content As Integer = pnlBody.Controls.Cast(Of Control)().Where(Function(c) c.Visible).Sum(Function(c) c.Height) + pnlBody.Padding.Vertical + If(lblError.Visible, lblError.Height, 0)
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

#End Region

        ''' <summary>Shows the texts of the designer in the language of the program (see the [ImageCopyDialog] section of the language files).</summary>
        Private Sub LocalizeControls()
            Text = Loc("Form.Text")
            lblTargetGroup.Text = Loc("lblTargetGroup.Text")
            lblFileName.Text = Loc("lblFileName.Text")
            lblImageName.Text = Loc("lblImageName.Text")
            lblDescription.Text = Loc("lblDescription.Text")
            lnkMore.Text = Loc("lnkMore.Text")
            btnCancel.Text = Loc("btnCancel.Text")
            btnOk.Text = Loc("btnOk.Text")
        End Sub

    End Class

End Namespace
