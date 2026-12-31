Imports SdsManager.Api.Models
Imports SdsManager.Controls
Imports SdsManager.Services

Namespace Dialogs

    ''' <summary>
    ''' Adds or edits one install image filter, like the Add Filter dialog of WDS: the filter type
    ''' (a value from the client's SMBIOS data), the operator (Equal to or Not equal to) and the
    ''' values that value is compared with. Nothing is sent to the server here: the Properties
    ''' dialog saves the filters together.
    ''' </summary>
    Public Class ImageFilterDialog

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("ImageFilterDialog")

        ''' <summary>A combo box entry: the API value and the text shown for it.</summary>
        Private NotInheritable Class Choice
            Public Property Value As String
            Public Property Text As String

            Public Overrides Function ToString() As String
                Return Text
            End Function
        End Class

        ''' <summary>
        ''' The chassis types of the WDS filter list. They name the Win32_SystemEnclosure
        ''' ChassisTypes codes (the SMBIOS system enclosure type); the client must report the
        ''' same names for a filter to match.
        ''' </summary>
        Private Shared ReadOnly ChassisTypes As String() = {
            "Advanced TCA", "All-in-One", "Bus Expansion Chassis", "Compact PCI", "Desktop",
            "Docking Station", "Expansion Chassis", "Handheld", "Laptop", "Low Profile Desktop",
            "Lunch Box", "Main System Chassis", "Mini Tower", "Multi System Chassis", "Notebook",
            "Other", "Peripheral Chassis", "Pizza Box", "Portable", "Rack Mount Chassis",
            "Sealed Case Computer", "Space Saving", "Storage Chassis", "Sub Chassis", "Sub-Notebook",
            "Tower", "Unknown Chassis"}

        Private ReadOnly m_canEdit As Boolean = True
        Private m_filter As ImageFilterDto

        ''' <summary>For the designer.</summary>
        Public Sub New()
            InitializeComponent()
            LocalizeControls()
            ThemeHelper.ApplyColors(Me)
            lblHint.ForeColor = Ui.Muted
            For Each type As String In SdsEnums.ImageFilterTypes
                cboType.Items.Add(New Choice With {.Value = type, .Text = DescribeFilterType(type)})
            Next
            For Each policy As String In SdsEnums.DriverFilterPolicies
                cboOperator.Items.Add(New Choice With {.Value = policy, .Text = DescribePolicy(policy)})
            Next
            cboValue.Items.AddRange(ChassisTypes.OrderBy(Function(chassis) chassis).ToArray())
            cboValue.SelectedIndex = 0
            cboType.SelectedIndex = 0
            cboOperator.SelectedIndex = 0
        End Sub

        ''' <param name="filter">The filter to edit, or Nothing to add one.</param>
        ''' <param name="canEdit">False for the Reader role: the filter is shown read-only.</param>
        Public Sub New(filter As ImageFilterDto, canEdit As Boolean)
            Me.New()
            m_canEdit = canEdit
            If filter IsNot Nothing Then
                Text = If(canEdit, Loc("EditFilter.Label"), Loc("Filter.Label"))
                SelectChoice(cboType, filter.Type)
                SelectChoice(cboOperator, filter.Policy)
                For Each value As String In If(filter.Values, New List(Of String))
                    lstValues.Items.Add(value)
                Next
            End If
            cboType.Enabled = canEdit
            cboOperator.Enabled = canEdit
            txtValue.Enabled = canEdit
            cboValue.Enabled = canEdit
            btnAddValue.Enabled = canEdit
            btnCancel.Visible = canEdit
            UpdateTexts()
            UpdateRemove()
        End Sub

        ''' <summary>The filter as entered, once the dialog closed with OK.</summary>
        Public ReadOnly Property Filter As ImageFilterDto
            Get
                Return m_filter
            End Get
        End Property

        Private ReadOnly Property SelectedType As String
            Get
                Return DirectCast(cboType.SelectedItem, Choice).Value
            End Get
        End Property

        Private ReadOnly Property SelectedPolicy As String
            Get
                Return DirectCast(cboOperator.SelectedItem, Choice).Value
            End Get
        End Property

        Private Sub cboType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboType.SelectedIndexChanged, cboOperator.SelectedIndexChanged
            UpdateTexts()
            UpdateValueInput()
        End Sub

        Private Sub cboType_TypeChanged(sender As Object, e As EventArgs) Handles cboType.SelectedIndexChanged
            UpdateValueInput()
        End Sub

        ''' <summary>Chassis types are picked from a list; the other types are typed in.</summary>
        Private ReadOnly Property UsesValueList As Boolean
            Get
                Return cboType.SelectedItem IsNot Nothing AndAlso SelectedType = "ChassisType"
            End Get
        End Property

        Private Sub UpdateValueInput()
            cboValue.Visible = UsesValueList
            txtValue.Visible = Not UsesValueList
            lblValue.Text = If(UsesValueList, Loc("ChassisType.Label"), Loc("lblValue.Text"))
            ShowError(Nothing)
        End Sub

        ''' <summary>Explains the selected type and operator.</summary>
        Private Sub UpdateTexts()
            If cboType.SelectedItem Is Nothing OrElse cboOperator.SelectedItem Is Nothing Then Exit Sub
            lblValues.Text = If(SelectedPolicy = "Exclude",
                                Loc("ClientsValueMustNoneThese.Message"),
                                Loc("lblValues.Text"))
            Dim example As String
            Select Case SelectedType
                Case "Manufacturer" : example = Loc("ManufacturerComputersSMBIOSDataExample.Message")
                Case "Model" : example = Loc("ModelComputersSMBIOSDataExample.Message")
                Case "ChassisType" : example = Loc("ChassisTypeComputerReportsPick.Message")
                Case "BiosVendor" : example = Loc("BIOSVendorExampleAmericanMegatrends.Message")
                Case "BiosVersion" : example = Loc("BIOSVersionComputerReports.Message")
                Case "Uuid" : example = Loc("ComputersSMBIOSUUIDAsGUID.Message")
                Case Else : example = String.Empty
            End Select
            lblHint.Text = Loc.Format("CaseIgnoredComputerDoesNot.Message", example)
        End Sub

        Private Sub btnAddValue_Click(sender As Object, e As EventArgs) Handles btnAddValue.Click
            AddValue()
            If UsesValueList Then cboValue.Focus() Else txtValue.Focus()
        End Sub

        ''' <summary>Adds the typed value to the list. False when it is not valid for the filter type.</summary>
        Private Function AddValue() As Boolean
            If UsesValueList Then
                ' OK adds the chosen chassis type only when the list is still empty.
                Return AddListValue(CStr(cboValue.SelectedItem))
            End If
            Dim value As String = txtValue.Text.Trim()
            If value.Length = 0 Then Return True
            If SelectedType = "Uuid" Then
                Dim uuid As Guid
                If Not Guid.TryParse(value, uuid) Then
                    ShowError(Loc.Format("NotUUIDEnterAsGUID.Message", value))
                    txtValue.Focus()
                    Return False
                End If
            End If
            AddListValue(value)
            txtValue.Clear()
            Return True
        End Function

        ''' <summary>Adds a value to the list, or selects it when it is there already.</summary>
        Private Function AddListValue(value As String) As Boolean
            ShowError(Nothing)
            If String.IsNullOrEmpty(value) Then Return True
            Dim index As Integer = -1
            For i As Integer = 0 To lstValues.Items.Count - 1
                If String.Equals(CStr(lstValues.Items(i)), value, StringComparison.OrdinalIgnoreCase) Then index = i
            Next
            If index < 0 Then index = lstValues.Items.Add(value)
            lstValues.SelectedIndex = index
            Return True
        End Function

        Private Sub btnRemoveValue_Click(sender As Object, e As EventArgs) Handles btnRemoveValue.Click
            Dim index As Integer = lstValues.SelectedIndex
            If index < 0 Then Exit Sub
            lstValues.Items.RemoveAt(index)
            If lstValues.Items.Count > 0 Then lstValues.SelectedIndex = Math.Min(index, lstValues.Items.Count - 1)
            UpdateRemove()
        End Sub

        Private Sub lstValues_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstValues.SelectedIndexChanged
            UpdateRemove()
        End Sub

        Private Sub UpdateRemove()
            btnRemoveValue.Enabled = m_canEdit AndAlso lstValues.SelectedIndex >= 0
        End Sub

        ''' <summary>Enter in the value box (or chassis type list) adds the value instead of pressing OK.</summary>
        Private Sub txtValue_Enter(sender As Object, e As EventArgs) Handles txtValue.Enter, cboValue.Enter
            AcceptButton = btnAddValue
        End Sub

        Private Sub txtValue_Leave(sender As Object, e As EventArgs) Handles txtValue.Leave, cboValue.Leave
            AcceptButton = btnOk
        End Sub

        ''' <summary>Builds the filter. A value still in the box is added first, as if Add was pressed.</summary>
        Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
            If Not m_canEdit Then
                DialogResult = DialogResult.Cancel
                Exit Sub
            End If
            If Not UsesValueList OrElse lstValues.Items.Count = 0 Then
                If Not AddValue() Then Exit Sub
            End If
            If lstValues.Items.Count = 0 Then
                ShowError(Loc("AddLeastOneValue.Message"))
                txtValue.Focus()
                Exit Sub
            End If
            If SelectedType = "Uuid" Then
                For Each value As String In lstValues.Items
                    Dim uuid As Guid
                    If Not Guid.TryParse(value, uuid) Then
                        ShowError(Loc.Format("NotUUIDRemoveChooseAnother.Message", value))
                        Exit Sub
                    End If
                Next
            End If
            m_filter = New ImageFilterDto With {
                .Type = SelectedType,
                .Policy = SelectedPolicy,
                .Values = lstValues.Items.Cast(Of String)().ToList()}
            DialogResult = DialogResult.OK
        End Sub

#Region "Dialog plumbing"

        ''' <summary>Shows a message in the error line; Nothing hides it.</summary>
        Private Sub ShowError(message As String)
            lblError.Text = message
            lblError.Visible = Not String.IsNullOrEmpty(message)
        End Sub

        Private Shared Sub SelectChoice(combo As ComboBox, value As String)
            For i As Integer = 0 To combo.Items.Count - 1
                If String.Equals(DirectCast(combo.Items(i), Choice).Value, value, StringComparison.OrdinalIgnoreCase) Then
                    combo.SelectedIndex = i
                    Exit Sub
                End If
            Next
            ' A value this version does not know is still shown, and kept when saved.
            combo.SelectedIndex = combo.Items.Add(New Choice With {.Value = value, .Text = value})
        End Sub

        ''' <summary>The filter type as WDS names it.</summary>
        Private Shared Function DescribeFilterType(type As String) As String
            Return Ui.DescribeValue("FilterType", type)
        End Function

        ''' <summary>The policy as the WDS operator: Include is "Equal to", Exclude is "Not equal to".</summary>
        Private Shared Function DescribePolicy(policy As String) As String
            Return Ui.DescribeValue("FilterOperator", policy)
        End Function

#End Region

        ''' <summary>Shows the texts of the designer in the language of the program (see the [ImageFilterDialog] section of the language files).</summary>
        Private Sub LocalizeControls()
            Text = Loc("Form.Text")
            lblType.Text = Loc("lblType.Text")
            lblOperator.Text = Loc("lblOperator.Text")
            lblValue.Text = Loc("lblValue.Text")
            btnAddValue.Text = Loc("btnAddValue.Text")
            lblValues.Text = Loc("lblValues.Text")
            btnRemoveValue.Text = Loc("btnRemoveValue.Text")
            btnCancel.Text = Loc("btnCancel.Text")
            btnOk.Text = Loc("btnOk.Text")
        End Sub

    End Class

End Namespace
