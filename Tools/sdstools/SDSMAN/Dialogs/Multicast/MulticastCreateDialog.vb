Imports Newtonsoft.Json.Linq
Imports SdsManager.Api.Models
Imports SdsManager.Controls
Imports SdsManager.Services

Namespace Dialogs

    ''' <summary>Creates a multicast transmission of an install image (AutoCast or ScheduledCast).</summary>
    Public Class MulticastCreateDialog

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("MulticastCreateDialog")

        Private ReadOnly m_api As SdsApi
        Private ReadOnly m_images As New List(Of ImageDto)()
        Private m_suggestedName As String = ""

        ''' <summary>For the designer.</summary>
        Public Sub New()
            InitializeComponent()
            LocalizeControls()
            ThemeHelper.ApplyColors(Me)
            SetChoices(cboTransmissionType, SdsEnums.MulticastTypes.Select(Function(t As String) New KeyValuePair(Of String, String)(t, DescribeType(t))), "AutoCast")
            SetDate(dtpStartTime, Nothing)
        End Sub

        ''' <param name="images">The install images a transmission can send.</param>
        Public Sub New(api As SdsApi, images As IEnumerable(Of ImageDto))
            Me.New()
            m_api = api
            m_images.AddRange(images)
            SetChoices(cboInstallImage,
                images.Select(Function(i) New KeyValuePair(Of String, String)(i.Id.ToString(), String.Format("{0} / {1} ({2})", i.GroupName, i.Name, i.Architecture))),
                Nothing)
            SuggestName()
        End Sub

        Private Shared Function DescribeType(type As String) As String
            Select Case type
                Case "AutoCast" : Return Loc("WhenFirstClientAsksImage.Message")
                Case "ScheduledCast" : Return Loc("NumberClientsTimeScheduledCast.Message")
                Case Else : Return type
            End Select
        End Function

        ''' <summary>Names the transmission after its image, until the user types another name.</summary>
        Private Sub SuggestName()
            Dim image As ImageDto = If(cboInstallImage.SelectedIndex < 0 OrElse cboInstallImage.SelectedIndex >= m_images.Count, Nothing, m_images(cboInstallImage.SelectedIndex))
            If image Is Nothing OrElse txtTransmissionName.Text <> m_suggestedName Then Exit Sub
            m_suggestedName = image.Name
            txtTransmissionName.Text = m_suggestedName
        End Sub

        Private Sub cboInstallImage_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboInstallImage.SelectedIndexChanged
            SuggestName()
        End Sub

        Private Sub cboTransmissionType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboTransmissionType.SelectedIndexChanged
            For Each field As Control In New Control() {lblStartClientThreshold, txtStartClientThreshold, lblStartTime, dtpStartTime}
                field.Visible = IsScheduled
            Next
            If IsHandleCreated Then FitToContent()
        End Sub

        Private ReadOnly Property IsScheduled As Boolean
            Get
                Return ChoiceOrNull(cboTransmissionType) = "ScheduledCast"
            End Get
        End Property

        Private Async Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
            Await SubmitAsync(AddressOf CreateAsync)
        End Sub

        Private Function CreateAsync() As Task
            Dim body As New JObject From {
                {"name", TextOrNull(txtTransmissionName)},
                {"installImageId", Integer.Parse(ChoiceOrNull(cboInstallImage))},
                {"type", ChoiceOrNull(cboTransmissionType)},
                {"startClientThreshold", Json(If(IsScheduled, NumberOrNull(txtStartClientThreshold, Loc("NumberClients.Label")), Nothing))},
                {"startTimeUtc", Json(If(IsScheduled, DateOrNull(dtpStartTime), Nothing))}}
            Return m_api.CreateTransmissionAsync(body)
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

        ''' <summary>A whole number typed in <paramref name="box"/>, Nothing when empty.</summary>
        Private Shared Function NumberOrNull(box As TextBox, caption As String) As Integer?
            Dim text As String = box.Text.Trim()
            If text.Length = 0 Then Return Nothing
            Dim number As Integer
            If Not Integer.TryParse(text, Globalization.NumberStyles.Integer, Globalization.CultureInfo.CurrentCulture, number) Then
                Throw New FormatException(Loc.Format("EnterWholeNumber.Message", caption))
            End If
            Return number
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

        ''' <summary>Shows a UTC instant (or none, unchecked) in a picker with a check box.</summary>
        Private Shared Sub SetDate(picker As DateTimePicker, value As Date?)
            Dim culture As Globalization.DateTimeFormatInfo = Globalization.CultureInfo.CurrentCulture.DateTimeFormat
            picker.CustomFormat = culture.ShortDatePattern & " " & culture.ShortTimePattern
            If value.HasValue Then
                Dim d As Date = value.Value
                picker.Value = If(d.Kind = DateTimeKind.Local, d, DateTime.SpecifyKind(d, DateTimeKind.Utc).ToLocalTime())
                picker.Checked = True
            Else
                picker.Value = Date.Now
                picker.Checked = False
            End If
        End Sub

        ''' <summary>The picked instant in UTC, Nothing when unchecked.</summary>
        Private Shared Function DateOrNull(picker As DateTimePicker) As Date?
            Return If(picker.Checked, CType(picker.Value.ToUniversalTime(), Date?), Nothing)
        End Function

        ''' <summary>A value for a request body: Nothing becomes JSON null.</summary>
        Private Shared Function Json(value As Object) As Newtonsoft.Json.Linq.JToken
            Return If(value Is Nothing, Newtonsoft.Json.Linq.JValue.CreateNull(), Newtonsoft.Json.Linq.JToken.FromObject(value))
        End Function

#End Region

        ''' <summary>Shows the texts of the designer in the language of the program (see the [MulticastCreateDialog] section of the language files).</summary>
        Private Sub LocalizeControls()
            Text = Loc("Form.Text")
            lblTransmissionName.Text = Loc("lblTransmissionName.Text")
            lblInstallImage.Text = Loc("lblInstallImage.Text")
            lblTransmissionType.Text = Loc("lblTransmissionType.Text")
            lblStartClientThreshold.Text = Loc("lblStartClientThreshold.Text")
            lblStartTime.Text = Loc("lblStartTime.Text")
            btnCancel.Text = Loc("btnCancel.Text")
            btnOk.Text = Loc("btnOk.Text")
        End Sub

    End Class

End Namespace
