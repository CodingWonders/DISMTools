Imports System.Collections
Imports System.Globalization
Imports System.Reflection
Imports DISMTools.Elements.Contemporaneus.ImageOperations

Namespace Utilities.ReportingUtilities

    ''' <summary>
    ''' Creates the change records of image operations that have finished
    ''' </summary>
    Public NotInheritable Class ChangeRecordBuilder

        Private Sub New()
        End Sub

        ''' <summary>
        ''' Creates the change record of an image operation that has finished
        ''' </summary>
        ''' <param name="Operation">The operation that ran</param>
        ''' <param name="StepToRun">The step that ran the operation</param>
        ''' <param name="StepIndex">The index of the step in the run</param>
        ''' <param name="RunId">The GUID of the run</param>
        ''' <param name="Result">The result of the operation</param>
        ''' <param name="Started">When the operation started</param>
        ''' <param name="Ended">When the operation finished</param>
        ''' <param name="Image">The entry of the image map of the image that was changed</param>
        ''' <param name="MountDir">The directory the image was mounted to</param>
        Public Shared Function Build(Operation As ImageOperation, StepToRun As ImageOperationStep, StepIndex As Integer, RunId As Guid,
                                     Result As ImageOperationResult, Started As DateTimeOffset, Ended As DateTimeOffset,
                                     Image As ImageMapEntry, MountDir As String) As ImageChangeRecord
            Dim record As ImageChangeRecord = CreateRecord(Operation.GetType().Name, StepToRun.OperationNumber, Started, Ended, Image, MountDir)
            Dim dismVersion As FileVersionInfo = TryCast(Operation.GetCommonOption(CommonOptionKeys.DismVersionChecker), FileVersionInfo)
            If dismVersion IsNot Nothing Then record.Program.DismVersion = dismVersion.ProductVersion

            ' Operation
            record.Operation.RunId = RunId.ToString()
            record.Operation.StepIndex = StepIndex
            record.Operation.GroupIndex = StepToRun.GroupIndex
            record.Operation.Quiet = ToBoolean(Operation.GetCommonOption(CommonOptionKeys.QuietOperations))
            record.Operation.NoRestart = ToBoolean(Operation.GetCommonOption(CommonOptionKeys.NoRestart))
            If Not String.IsNullOrEmpty(StepToRun.RevertsChange) Then record.Operation.Reverts = StepToRun.RevertsChange
            If StepToRun.ProposedByAgent Then record.Operation.ProposedBy = ChangeOperationInfo.ProposedByAgent

            ' Options
            For Each operationOption As KeyValuePair(Of String, Object) In Operation.GetChangeOptions()
                record.Options.Add(ToChangeValue(operationOption.Key, operationOption.Value))
            Next

            ' Result
            record.Result.Status = Result.Status.ToString()
            record.Result.Succeeded = Result.IsSuccessful
            record.Result.ErrorCode = FormatErrorCode(Result.ExitCode)
            If Result.ItemResults.Count > 0 Then
                record.Items = New ChangeItemList()
                For Each itemResult As ImageOperationItemResult In Result.ItemResults
                    Dim item As New ChangeItem()
                    item.Name = itemResult.Name
                    item.Succeeded = itemResult.IsSuccessful
                    item.Status = itemResult.Status.ToString()
                    item.ErrorCode = FormatErrorCode(itemResult.ExitCode)
                    If itemResult.Started <> DateTimeOffset.MinValue Then item.Started = FormatTime(itemResult.Started)
                    If itemResult.Ended <> DateTimeOffset.MinValue Then item.Ended = FormatTime(itemResult.Ended)
                    If itemResult.Details IsNot Nothing Then
                        For Each detail As KeyValuePair(Of String, Object) In itemResult.Details
                            item.Details.Add(ToChangeValue(detail.Key, detail.Value))
                        Next
                    End If
                    record.Items.Items.Add(item)
                    If itemResult.Status = ImageOperationStatus.Succeeded Then
                        record.Items.SuccessfulItems += 1
                    Else
                        record.Items.FailedItems += 1
                    End If
                Next
            End If
            For Each output As KeyValuePair(Of String, Object) In Result.Outputs
                record.Outputs.Add(ToChangeValue(output.Key, output.Value))
            Next
            If Result.Exception IsNot Nothing Then record.Exception = Result.Exception.Message

            Return record
        End Function

        ''' <summary>
        ''' Creates a change record with the program, the operation and when it ran, and the image filled in. Used for image
        ''' operations and for changes made outside of them (such as service changes, see ServiceChangeRecorder)
        ''' </summary>
        ''' <param name="OperationName">The name the change is recorded with: the class name of the operation, or the name of the task. It is translated with ImageOperationNames</param>
        ''' <param name="OperationNumber">The operation number, or -1 for tasks that are not image operations</param>
        ''' <param name="Started">When the operation started</param>
        ''' <param name="Ended">When the operation finished</param>
        ''' <param name="Image">The entry of the image map of the image that was changed</param>
        ''' <param name="MountDir">The directory the image was mounted to</param>
        Public Shared Function CreateRecord(OperationName As String, OperationNumber As Integer, Started As DateTimeOffset, Ended As DateTimeOffset,
                                            Image As ImageMapEntry, MountDir As String) As ImageChangeRecord
            Dim record As New ImageChangeRecord()
            record.Program.Version = My.Application.Info.Version.ToString()
            record.Program.CodeName = MainForm.dt_codeName
            record.Program.Branch = MainForm.dtBranch
            record.Operation.Number = OperationNumber
            record.Operation.Name = OperationName
            record.Operation.Started = FormatTime(Started)
            record.Operation.Ended = FormatTime(Ended)
            record.Image = ChangeImageInfo.FromMapEntry(Image)
            If Not String.IsNullOrEmpty(MountDir) Then record.Image.MountDir = MountDir
            Return record
        End Function

        ''' <summary>
        ''' Formats a date and time for change records (ISO 8601, with the offset from UTC)
        ''' </summary>
        Public Shared Function FormatTime(Time As DateTimeOffset) As String
            Return Time.ToString("o", CultureInfo.InvariantCulture)
        End Function

        ''' <summary>
        ''' Formats an error code for change records: 0x followed by 8 hexadecimal digits
        ''' </summary>
        Public Shared Function FormatErrorCode(ExitCode As Integer) As String
            Return "0x" & Hex(ExitCode).PadLeft(8, "0"c)
        End Function

        Private Shared Function ToBoolean(Value As Object) As Boolean
            If Value Is Nothing Then Return False
            Try
                Return CBool(Value)
            Catch ex As Exception
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Converts a value to a ChangeValue: simple values are stored as text, lists as items, and objects as their properties
        ''' </summary>
        Public Shared Function ToChangeValue(Key As String, Value As Object) As ChangeValue
            Dim changeValue As New ChangeValue()
            changeValue.Key = Key
            If Value Is Nothing Then
                changeValue.Type = "Nothing"
                Return changeValue
            End If
            changeValue.Type = GetFriendlyTypeName(Value.GetType())
            If IsSimpleValue(Value) Then
                changeValue.Value = FormatSimpleValue(Value)
            ElseIf TypeOf Value Is IEnumerable Then
                changeValue.Items = New List(Of ChangeValueItem)
                For Each element As Object In DirectCast(Value, IEnumerable)
                    Dim item As New ChangeValueItem()
                    If element Is Nothing Then
                        item.Value = ""
                    ElseIf IsSimpleValue(element) Then
                        item.Value = FormatSimpleValue(element)
                    Else
                        item.Properties = GetProperties(element)
                    End If
                    changeValue.Items.Add(item)
                Next
            Else
                changeValue.Properties = GetProperties(Value)
            End If
            Return changeValue
        End Function

        ''' <summary>
        ''' Determines whether a value is stored as text
        ''' </summary>
        Private Shared Function IsSimpleValue(Value As Object) As Boolean
            If Value Is Nothing Then Return True
            Dim valueType As Type = Value.GetType()
            Return valueType.IsPrimitive OrElse valueType.IsEnum OrElse TypeOf Value Is String OrElse TypeOf Value Is Decimal OrElse
                   TypeOf Value Is DateTime OrElse TypeOf Value Is DateTimeOffset OrElse TypeOf Value Is Guid OrElse
                   TypeOf Value Is Version OrElse TypeOf Value Is FileVersionInfo
        End Function

        Private Shared Function FormatSimpleValue(Value As Object) As String
            If Value Is Nothing Then Return ""
            If TypeOf Value Is FileVersionInfo Then Return DirectCast(Value, FileVersionInfo).ProductVersion
            If TypeOf Value Is DateTime Then Return DirectCast(Value, DateTime).ToString("o", CultureInfo.InvariantCulture)
            If TypeOf Value Is DateTimeOffset Then Return FormatTime(DirectCast(Value, DateTimeOffset))
            If Value.GetType().IsEnum Then Return Value.ToString()
            Dim formattable As IFormattable = TryCast(Value, IFormattable)
            If formattable IsNot Nothing Then Return formattable.ToString(Nothing, CultureInfo.InvariantCulture)
            Return Value.ToString()
        End Function

        ''' <summary>
        ''' Gets the readable public properties of an object that hold simple values
        ''' </summary>
        Private Shared Function GetProperties(Value As Object) As List(Of ChangeProperty)
            Dim properties As New List(Of ChangeProperty)
            For Each propertyInfo As PropertyInfo In Value.GetType().GetProperties(BindingFlags.Public Or BindingFlags.Instance)
                If Not propertyInfo.CanRead OrElse propertyInfo.GetIndexParameters().Length > 0 Then Continue For
                Try
                    Dim propertyValue As Object = propertyInfo.GetValue(Value, Nothing)
                    If propertyValue Is Nothing OrElse Not IsSimpleValue(propertyValue) Then Continue For
                    Dim changeProperty As New ChangeProperty()
                    changeProperty.Name = propertyInfo.Name
                    changeProperty.Value = FormatSimpleValue(propertyValue)
                    properties.Add(changeProperty)
                Catch ex As Exception
                    ' Skip properties that cannot be read
                End Try
            Next
            Return properties
        End Function

        ''' <summary>
        ''' Gets the name of a type the way Visual Basic writes it, without namespaces: List(Of String), Dictionary(Of String, Integer)...
        ''' </summary>
        Private Shared Function GetFriendlyTypeName(ValueType As Type) As String
            If Not ValueType.IsGenericType Then Return ValueType.Name
            Dim baseName As String = ValueType.Name
            If baseName.Contains("`") Then baseName = baseName.Substring(0, baseName.IndexOf("`"c))
            Return baseName & "(Of " & String.Join(", ", ValueType.GetGenericArguments().Select(Function(argument) GetFriendlyTypeName(argument)).ToArray()) & ")"
        End Function

    End Class

End Namespace
