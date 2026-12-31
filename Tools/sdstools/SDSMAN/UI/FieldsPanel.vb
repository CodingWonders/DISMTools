Imports System.ComponentModel
Imports Newtonsoft.Json.Linq

Namespace Controls

    Public Enum FieldKind
        Text
        Multiline
        Number
        Check
        ''' <summary>Drop-down list of fixed values.</summary>
        Choice
        ''' <summary>Combo box that also accepts typed values.</summary>
        EditableChoice
        ''' <summary>Optional date and time (unchecked means none), sent as UTC.</summary>
        DateTime
    End Enum

    ''' <summary>One field of a form, the WinForms counterpart of the web console's form() specs.</summary>
    Public NotInheritable Class FieldSpec
        Public Property Name As String
        Public Property Label As String
        Public Property Kind As FieldKind = FieldKind.Text
        Public Property Value As Object
        Public Property Placeholder As String
        ''' <summary>Value/label pairs for choices. A value of "" means "nothing" (sent as null).</summary>
        Public Property Options As List(Of KeyValuePair(Of String, String))
        ''' <summary>Spans both columns.</summary>
        Public Property Wide As Boolean
        Public Property Rows As Integer = 5
        Public Property Mono As Boolean
        Public Property [ReadOnly] As Boolean

        Public Sub New(name As String, label As String, Optional kind As FieldKind = FieldKind.Text, Optional value As Object = Nothing)
            Me.Name = name
            Me.Label = label
            Me.Kind = kind
            Me.Value = value
        End Sub

        Public Shared Function Text(name As String, label As String, Optional value As Object = Nothing, Optional placeholder As String = Nothing, Optional wide As Boolean = False) As FieldSpec
            Return New FieldSpec(name, label, FieldKind.Text, value) With {.Placeholder = placeholder, .Wide = wide}
        End Function

        Public Shared Function Multiline(name As String, label As String, Optional value As Object = Nothing, Optional rows As Integer = 5, Optional mono As Boolean = True) As FieldSpec
            Return New FieldSpec(name, label, FieldKind.Multiline, value) With {.Wide = True, .Rows = rows, .Mono = mono}
        End Function

        Public Shared Function Number(name As String, label As String, Optional value As Object = Nothing, Optional placeholder As String = Nothing) As FieldSpec
            Return New FieldSpec(name, label, FieldKind.Number, value) With {.Placeholder = placeholder}
        End Function

        Public Shared Function Check(name As String, label As String, Optional value As Boolean = False) As FieldSpec
            Return New FieldSpec(name, label, FieldKind.Check, value)
        End Function

        ''' <summary>Drop-down of <paramref name="values"/>; with <paramref name="emptyLabel"/> an extra first entry means null.</summary>
        Public Shared Function Choice(name As String, label As String, values As IEnumerable(Of String), Optional value As Object = Nothing, Optional emptyLabel As String = Nothing) As FieldSpec
            Dim options As List(Of KeyValuePair(Of String, String)) = values.Select(Function(v) New KeyValuePair(Of String, String)(v, v)).ToList()
            If emptyLabel IsNot Nothing Then options.Insert(0, New KeyValuePair(Of String, String)(String.Empty, emptyLabel))
            Return New FieldSpec(name, label, FieldKind.Choice, value) With {.Options = options}
        End Function

        Public Shared Function Choice(name As String, label As String, options As List(Of KeyValuePair(Of String, String)), Optional value As Object = Nothing) As FieldSpec
            Return New FieldSpec(name, label, FieldKind.Choice, value) With {.Options = options}
        End Function

        Public Shared Function EditableChoice(name As String, label As String, values As IEnumerable(Of String), Optional value As Object = Nothing, Optional placeholder As String = Nothing) As FieldSpec
            Return New FieldSpec(name, label, FieldKind.EditableChoice, value) With {.Options = values.Select(Function(v) New KeyValuePair(Of String, String)(v, v)).ToList(), .Placeholder = placeholder}
        End Function

        Public Shared Function DateTime(name As String, label As String, Optional value As Date? = Nothing) As FieldSpec
            Return New FieldSpec(name, label, FieldKind.DateTime, value)
        End Function
    End Class

    ''' <summary>
    ''' Lays out <see cref="FieldSpec"/>s in two columns, label above control, and reads the
    ''' values back: empty text is Nothing, numbers are Integer, dates are UTC.
    '''
    ''' A page can place one in its designer: the fields are added in code (SetFields), and the
    ''' table that lays them out is internal, so the designer has nothing of it to serialize.
    ''' </summary>
    <DesignerCategory("Code"), Description("Two-column form whose fields are added in code with SetFields.")>
    Public Class FieldsPanel
        Inherits UserControl

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("FieldsPanel")

        Private ReadOnly m_table As New ThemedTableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .Margin = New Padding(0), .Padding = New Padding(0)}
        Private ReadOnly m_specs As New List(Of FieldSpec)
        Private ReadOnly m_controls As New Dictionary(Of String, Control)(StringComparer.OrdinalIgnoreCase)
        Private m_line As Integer
        Private m_column As Integer

        ''' <summary>For the designer: an empty form, filled later with SetFields.</summary>
        Public Sub New()
            m_table.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
            m_table.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
            Controls.Add(m_table)
        End Sub

        Public Sub New(specs As IEnumerable(Of FieldSpec))
            Me.New()
            If specs IsNot Nothing Then
                For Each spec As FieldSpec In specs
                    Add(spec)
                Next
            End If
        End Sub

        Protected Overrides ReadOnly Property DefaultMargin As Padding
            Get
                Return New Padding(0)
            End Get
        End Property

        ''' <summary>The size the fields need (their height for a given width).</summary>
        Public Overrides Function GetPreferredSize(proposedSize As Size) As Size
            Return m_table.GetPreferredSize(proposedSize)
        End Function

        <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public ReadOnly Property Specs As IReadOnlyList(Of FieldSpec)
            Get
                Return m_specs
            End Get
        End Property

        ''' <summary>The input control of a field, to adjust it or read it directly.</summary>
        Public Function GetControl(name As String) As Control
            Return m_controls(name)
        End Function

        ''' <summary>Replaces all the fields (a page filling a panel placed in its designer).</summary>
        Public Sub SetFields(specs As IEnumerable(Of FieldSpec))
            m_table.SuspendLayout()
            For Each c As Control In m_table.Controls.Cast(Of Control)().ToList()
                c.Dispose()
            Next
            m_table.Controls.Clear()
            m_specs.Clear()
            m_controls.Clear()
            m_table.RowStyles.Clear()
            m_table.RowCount = 0
            m_line = 0
            m_column = 0
            For Each spec As FieldSpec In specs
                Add(spec)
            Next
            m_table.ResumeLayout()
        End Sub

        ''' <summary>Sets the width, and the height the fields need at that width.</summary>
        Public Sub FitTo(width As Integer)
            Me.Width = width
            Height = GetPreferredSize(New Size(width, 0)).Height
        End Sub

        ''' <summary>
        ''' Adds a field: its label on one row and its input on the row below, two fields per
        ''' line. A wide field takes a whole line.
        ''' </summary>
        Public Sub Add(spec As FieldSpec)
            m_specs.Add(spec)
            Dim input As Control = CreateInput(spec)
            m_controls(spec.Name) = input

            If spec.Wide AndAlso m_column = 1 Then
                m_line += 1
                m_column = 0
            End If
            Dim labelRow As Integer = m_line * 2
            Dim inputRow As Integer = labelRow + 1
            While m_table.RowCount < inputRow + 1
                m_table.RowCount += 1
                m_table.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            End While

            m_table.SuspendLayout()
            If spec.Kind <> FieldKind.Check Then
                Dim caption As New ThemedLabel With {.Text = spec.Label, .AutoSize = True, .ForeColor = Ui.Muted, .Margin = WindowHelper.ScalePaddingLogical(3, 6, 12, 0), .Anchor = AnchorStyles.Left Or AnchorStyles.Bottom}
                m_table.Controls.Add(caption, m_column, labelRow)
                If spec.Wide Then m_table.SetColumnSpan(caption, 2)
            End If
            input.Anchor = AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Top
            ' Fields are added at run time, after the panel has been scaled for the DPI, so their margins are scaled here
            input.Margin = WindowHelper.ScalePaddingLogical(3, 2, 12, 4)
            m_table.Controls.Add(input, m_column, inputRow)
            If spec.Wide Then m_table.SetColumnSpan(input, 2)
            m_table.ResumeLayout()

            If spec.Wide OrElse m_column = 1 Then
                m_line += 1
                m_column = 0
            Else
                m_column = 1
            End If
        End Sub

        Private Shared Function CreateInput(spec As FieldSpec) As Control
            Select Case spec.Kind
                Case FieldKind.Check
                    Return New ThemedCheckBox With {.Text = spec.Label, .AutoSize = True, .Checked = spec.Value IsNot Nothing AndAlso CBool(spec.Value), .Enabled = Not spec.ReadOnly}

                Case FieldKind.Choice
                    Dim combo As New ThemedComboBox With {.DropDownStyle = ComboBoxStyle.DropDownList, .DisplayMember = "Value", .ValueMember = "Key", .Enabled = Not spec.ReadOnly}
                    Dim options As List(Of KeyValuePair(Of String, String)) = If(spec.Options, New List(Of KeyValuePair(Of String, String)))
                    Dim current As String = If(spec.Value Is Nothing, String.Empty, Convert.ToString(spec.Value))
                    ' Keep a value the server sent that this console does not know.
                    If current.Length > 0 AndAlso Not options.Any(Function(o) o.Key = current) Then
                        options = New List(Of KeyValuePair(Of String, String))(options) From {New KeyValuePair(Of String, String)(current, current)}
                    End If
                    For Each o As KeyValuePair(Of String, String) In options
                        combo.Items.Add(o)
                    Next
                    Dim index As Integer = options.FindIndex(Function(o) o.Key = current)
                    combo.SelectedIndex = If(index >= 0, index, If(options.Count > 0, 0, -1))
                    Return combo

                Case FieldKind.EditableChoice
                    Dim combo As New ThemedComboBox With {.DropDownStyle = ComboBoxStyle.DropDown, .Enabled = Not spec.ReadOnly}
                    For Each o As KeyValuePair(Of String, String) In If(spec.Options, New List(Of KeyValuePair(Of String, String)))
                        combo.Items.Add(o.Key)
                    Next
                    combo.Text = If(spec.Value Is Nothing, String.Empty, Convert.ToString(spec.Value))
                    Return combo

                Case FieldKind.DateTime
                    Dim picker As New ThemedDateTimePicker With {.Format = DateTimePickerFormat.Custom, .CustomFormat = "g", .ShowCheckBox = True, .Enabled = Not spec.ReadOnly}
                    picker.CustomFormat = Globalization.CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern & " " & Globalization.CultureInfo.CurrentCulture.DateTimeFormat.ShortTimePattern
                    If spec.Value IsNot Nothing Then
                        Dim d As Date = CDate(spec.Value)
                        picker.Value = If(d.Kind = DateTimeKind.Local, d, DateTime.SpecifyKind(d, DateTimeKind.Utc).ToLocalTime())
                        picker.Checked = True
                    Else
                        picker.Value = Date.Now
                        picker.Checked = False
                    End If
                    Return picker

                Case Else
                    Dim box As New ThemedTextBox With {.ReadOnly = spec.ReadOnly}
                    If spec.Value IsNot Nothing Then box.Text = Convert.ToString(spec.Value, Globalization.CultureInfo.CurrentCulture)
                    If spec.Kind = FieldKind.Multiline Then
                        box.Multiline = True
                        box.ScrollBars = ScrollBars.Both
                        box.WordWrap = False
                        box.AcceptsReturn = True
                        box.Height = Math.Max(2, spec.Rows) * WindowHelper.ScaleLogical(16) + WindowHelper.ScaleLogical(8)
                        box.Text = box.Text.Replace(vbCrLf, vbLf).Replace(vbLf, vbCrLf)
                    End If
                    If spec.Mono Then box.Font = Ui.MonoFont
                    Ui.SetPlaceholder(box, spec.Placeholder)
                    Return box
            End Select
        End Function

        ''' <summary>The value of one field: String (Nothing when empty), Integer?, Boolean or Date? (UTC).</summary>
        Public Function GetValue(name As String) As Object
            Dim spec As FieldSpec = m_specs.First(Function(s) String.Equals(s.Name, name, StringComparison.OrdinalIgnoreCase))
            Dim input As Control = m_controls(name)
            Select Case spec.Kind
                Case FieldKind.Check
                    Return DirectCast(input, CheckBox).Checked
                Case FieldKind.Choice
                    Dim combo As ComboBox = DirectCast(input, ComboBox)
                    If combo.SelectedItem Is Nothing Then Return Nothing
                    Dim key As String = DirectCast(combo.SelectedItem, KeyValuePair(Of String, String)).Key
                    Return If(String.IsNullOrEmpty(key), Nothing, key)
                Case FieldKind.EditableChoice
                    Dim text As String = input.Text.Trim()
                    Return If(text.Length = 0, Nothing, text)
                Case FieldKind.DateTime
                    Dim picker As DateTimePicker = DirectCast(input, DateTimePicker)
                    Return If(picker.Checked, CType(picker.Value.ToUniversalTime(), Date?), Nothing)
                Case FieldKind.Number
                    Dim text As String = input.Text.Trim()
                    If text.Length = 0 Then Return Nothing
                    Dim number As Integer
                    If Not Integer.TryParse(text, Globalization.NumberStyles.Integer, Globalization.CultureInfo.CurrentCulture, number) Then
                        Throw New FormatException(Loc.Format("EnterWholeNumber.Message", spec.Label))
                    End If
                    Return number
                Case FieldKind.Multiline
                    Dim text As String = input.Text
                    Return If(String.IsNullOrWhiteSpace(text), Nothing, text)
                Case Else
                    Dim text As String = input.Text.Trim()
                    Return If(text.Length = 0, Nothing, text)
            End Select
        End Function

        Public Function GetString(name As String) As String
            Return CStr(GetValue(name))
        End Function

        Public Sub SetValue(name As String, value As Object)
            Dim input As Control = m_controls(name)
            Dim check As CheckBox = TryCast(input, CheckBox)
            If check IsNot Nothing Then
                check.Checked = value IsNot Nothing AndAlso CBool(value)
            Else
                input.Text = If(value Is Nothing, String.Empty, Convert.ToString(value))
            End If
        End Sub

        ''' <summary>All values as a JSON object (camelCase keys = field names), the request body.</summary>
        Public Function ToJObject() As JObject
            Dim result As New JObject()
            For Each spec As FieldSpec In m_specs
                Dim value As Object = GetValue(spec.Name)
                result(spec.Name) = If(value Is Nothing, JValue.CreateNull(), JToken.FromObject(value))
            Next
            Return result
        End Function

    End Class

End Namespace
