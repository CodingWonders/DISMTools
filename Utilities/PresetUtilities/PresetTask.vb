Imports System.IO
Imports DISMTools.Utilities.ReportingUtilities
Imports DISMTools.Elements.Contemporaneus.ImageOperations

Namespace Utilities.PresetUtilities

    ''' <summary>
    ''' A task of a preset: the net effect of one recorded change, with the options it ran with narrowed to the items that succeeded
    ''' </summary>
    Public Class PresetTask

        Private ReadOnly _change As ChangeHistoryEntry
        Private ReadOnly _options As List(Of ChangeValue)
        Private ReadOnly _items As List(Of ChangeItem)

        Public Sub New(Change As ChangeHistoryEntry, OperationNumber As Integer, Options As List(Of ChangeValue), Items As List(Of ChangeItem))
            _change = Change
            Me.OperationNumber = OperationNumber
            _options = If(Options, New List(Of ChangeValue))
            _items = If(Items, New List(Of ChangeItem))
        End Sub

        ''' <summary>
        ''' The change the task comes from
        ''' </summary>
        Public ReadOnly Property Change As ChangeHistoryEntry
            Get
                Return _change
            End Get
        End Property

        ''' <summary>
        ''' The operation number (see ImageOperationRegistry). Service changes made in the service management window become operation 980
        ''' </summary>
        Public Property OperationNumber As Integer

        ''' <summary>
        ''' The name of the class of the operation
        ''' </summary>
        Public ReadOnly Property OperationName As String
            Get
                If _change.OperationNumber = OperationNumber Then Return _change.OperationName
                Dim operation As ImageOperation = ImageOperationRegistry.Create(OperationNumber)
                Return If(operation Is Nothing, _change.OperationName, operation.GetType().Name)
            End Get
        End Property

        ''' <summary>
        ''' The file name of the change, in the folder of its image
        ''' </summary>
        Public ReadOnly Property SourceChange As String
            Get
                Return Path.GetFileName(_change.FilePath)
            End Get
        End Property

        ''' <summary>
        ''' The options of the task. Copies of the recorded options, so they can be changed
        ''' </summary>
        Public ReadOnly Property Options As List(Of ChangeValue)
            Get
                Return _options
            End Get
        End Property

        ''' <summary>
        ''' The items the change processed successfully. Empty for operations that do not process items
        ''' </summary>
        Public ReadOnly Property Items As List(Of ChangeItem)
            Get
                Return _items
            End Get
        End Property

        Public Function GetOption(Key As String) As ChangeValue
            Return _options.FirstOrDefault(Function(changeOption) String.Equals(changeOption.Key, Key, StringComparison.OrdinalIgnoreCase))
        End Function

        Public Function GetOptionValue(Key As String, Optional DefaultValue As String = "") As String
            Dim changeOption As ChangeValue = GetOption(Key)
            If changeOption Is Nothing OrElse changeOption.Value Is Nothing Then Return DefaultValue
            Return changeOption.Value
        End Function

        Public Function GetOptionBoolean(Key As String) As Boolean
            Return String.Equals(GetOptionValue(Key, "False"), "True", StringComparison.OrdinalIgnoreCase)
        End Function

        Public Function GetOptionInteger(Key As String, Optional DefaultValue As Integer = 0) As Integer
            Dim value As Integer
            If Integer.TryParse(GetOptionValue(Key, ""), Globalization.NumberStyles.Integer, Globalization.CultureInfo.InvariantCulture, value) Then Return value
            Return DefaultValue
        End Function

        ''' <summary>
        ''' Gets the values of a list option of simple values
        ''' </summary>
        Public Function GetOptionItems(Key As String) As List(Of String)
            Dim changeOption As ChangeValue = GetOption(Key)
            If changeOption Is Nothing OrElse changeOption.Items Is Nothing Then Return New List(Of String)
            Return changeOption.Items.Where(Function(item) item.Value IsNot Nothing).Select(Function(item) item.Value).ToList()
        End Function

        ''' <summary>
        ''' Sets an option, replacing it if the task has it
        ''' </summary>
        Public Sub SetOption(Value As ChangeValue)
            Dim index As Integer = _options.FindIndex(Function(changeOption) String.Equals(changeOption.Key, Value.Key, StringComparison.OrdinalIgnoreCase))
            If index >= 0 Then
                _options(index) = Value
            Else
                _options.Add(Value)
            End If
        End Sub

        Public Sub SetOption(Key As String, Value As Object)
            SetOption(ChangeRecordBuilder.ToChangeValue(Key, Value))
        End Sub

        Public Sub RemoveOption(Key As String)
            _options.RemoveAll(Function(changeOption) String.Equals(changeOption.Key, Key, StringComparison.OrdinalIgnoreCase))
        End Sub

        ''' <summary>
        ''' Copies the task, with copies of its options, so a writer can change them without changing the task for other formats
        ''' </summary>
        Public Function Clone() As PresetTask
            Return New PresetTask(_change, OperationNumber, _options.Select(Function(changeOption) PresetTaskCollector.CloneValue(changeOption)).ToList(), New List(Of ChangeItem)(_items))
        End Function

        ''' <summary>
        ''' Gets the name of the task for display, in the language of the program
        ''' </summary>
        Public ReadOnly Property DisplayName As String
            Get
                Return ImageOperationNames.GetDisplayName(OperationName, OperationNumber)
            End Get
        End Property

        Public Overrides Function ToString() As String
            Return DisplayName & " (" & SourceChange & ")"
        End Function

    End Class

    ''' <summary>
    ''' Why a task, or part of it, could not be exported as it was recorded. Each value has a text in the PresetExport section of the
    ''' language files (Reason.Name)
    ''' </summary>
    Public Enum PresetExportIssueReason As Integer
        ''' <summary>
        ''' The format has nothing for the task, so it is left out
        ''' </summary>
        Unsupported
        ''' <summary>
        ''' An option of the task cannot be expressed in the format, so the task is exported without it
        ''' </summary>
        OptionNotSupported
        ''' <summary>
        ''' A file or folder the task used no longer exists, so it is not packed and the task keeps its original path
        ''' </summary>
        ResourceMissing
        ''' <summary>
        ''' The task uses a source (a folder or image) that is not packed, so it keeps its original path
        ''' </summary>
        ExternalSource
        ''' <summary>
        ''' Product keys are not recorded in full, so the task is exported without one
        ''' </summary>
        ProductKeyNotRecorded
        ''' <summary>
        ''' The change was recorded before AppX dependency files were, so dependencies of the package may be missing
        ''' </summary>
        DependenciesNotRecorded
        ''' <summary>
        ''' The service was deleted, which presets cannot express
        ''' </summary>
        ServiceDeleted
        ''' <summary>
        ''' The driver came from a driver pack, which the format cannot use
        ''' </summary>
        DriverPackNotSupported
    End Enum

    ''' <summary>
    ''' Something about a task that could not be exported as it was recorded
    ''' </summary>
    Public Class PresetExportIssue

        Private ReadOnly _task As PresetTask

        Public Sub New(Task As PresetTask, Reason As PresetExportIssueReason, Optional ItemName As String = "", Optional Detail As String = "", Optional ExcludesTask As Boolean = False)
            _task = Task
            Me.Reason = Reason
            Me.ItemName = If(ItemName, "")
            Me.Detail = If(Detail, "")
            Me.ExcludesTask = ExcludesTask
        End Sub

        ''' <summary>
        ''' The task the issue is about
        ''' </summary>
        Public ReadOnly Property Task As PresetTask
            Get
                Return _task
            End Get
        End Property

        Public Property Reason As PresetExportIssueReason

        ''' <summary>
        ''' The item the issue is about. Empty when it is about the whole task
        ''' </summary>
        Public Property ItemName As String

        ''' <summary>
        ''' More information: the option or path the issue is about
        ''' </summary>
        Public Property Detail As String

        ''' <summary>
        ''' Whether the whole task is left out of the preset
        ''' </summary>
        Public Property ExcludesTask As Boolean

    End Class

End Namespace
