Option Strict On

Imports System.Globalization
Imports System.IO
Imports System.Text.Json
Imports System.Text.RegularExpressions
Imports DISMTools.Elements.Contemporaneus.ImageOperations
Imports DISMTools.Utilities.ReportingUtilities

Namespace Utilities.Mcp

    ''' <summary>
    ''' Where to read the changes from
    ''' </summary>
    Public Class McpHistorySource

        Public Property Reader As ChangeHistoryReader

        ''' <summary>
        ''' The images whose changes are returned. Empty when none has been recorded, which is not the same as all of them
        ''' </summary>
        Public Property ImageGuids As List(Of Guid)

    End Class

    ''' <summary>
    ''' Filters, sorts and splits in pages the change history of a project. Reads files, so it must not run on the UI thread
    ''' </summary>
    Public Class McpHistoryQuery

        Public Const DefaultLimit As Integer = 20
        Public Const MaxLimit As Integer = 100

        ''' <summary>
        ''' The size of the changes of a page, in characters. Answers can have up to 1 MB
        ''' </summary>
        Private Const MaxPageLength As Integer = 512 * 1024

        Private Shared ReadOnly DateFormats As String() = {"yyyy-MM-dd", "yyyy-MM-ddTHH:mmK", "yyyy-MM-ddTHH:mm:ss.FFFFFFFK"}
        Private Shared ReadOnly ProductKeyPattern As New Regex("\b[A-Z0-9]{5}(-[A-Z0-9]{5}){4}\b", RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant)

        ''' <summary>
        ''' Whose changes to return (see McpHistoryScopes). Nothing for the current image
        ''' </summary>
        Public Property Scope As String

        ''' <summary>
        ''' The statuses the changes can have (see McpEnumNames.OperationStatuses). Nothing for any
        ''' </summary>
        Public Property Statuses As List(Of String)

        ''' <summary>
        ''' The text that the name of an item of the change must have. Nothing for any
        ''' </summary>
        Public Property ItemContains As String

        ''' <summary>
        ''' Only changes that finished at or after this time (ISO 8601)
        ''' </summary>
        Public Property After As String

        ''' <summary>
        ''' Only changes that finished at or before this time (ISO 8601)
        ''' </summary>
        Public Property Before As String

        Public Property IncludeItems As Boolean

        Public Property IncludeOptions As Boolean

        ''' <summary>
        ''' The most changes to return. Nothing for DefaultLimit
        ''' </summary>
        Public Property Limit As Nullable(Of Integer)

        ''' <summary>
        ''' Where the page starts, from the page before it. Nothing for the first page
        ''' </summary>
        Public Property Cursor As String

        Private Conditions As ChangeQuery

        ''' <summary>
        ''' Makes sure that the values are valid
        ''' </summary>
        ''' <remarks>Throws an McpException with invalid_argument when they are not</remarks>
        Public Sub Validate()
            If Scope Is Nothing Then Scope = McpHistoryScopes.CurrentImage
            If Scope <> McpHistoryScopes.CurrentImage AndAlso Scope <> McpHistoryScopes.Project Then
                Throw InvalidArgument("scope must be " & McpHistoryScopes.CurrentImage & " or " & McpHistoryScopes.Project & ".")
            End If
            If Limit.HasValue AndAlso (Limit.Value < 1 OrElse Limit.Value > MaxLimit) Then Throw InvalidArgument("limit must be between 1 and " & MaxLimit & ".")
            Dim newConditions As New ChangeQuery() With {.ItemNameContains = ItemContains}
            If Statuses IsNot Nothing Then
                For Each statusName As String In Statuses
                    newConditions.Statuses.Add(GetStatus(statusName))
                Next
            End If
            newConditions.EndedAfter = GetTime(After, "after")
            newConditions.EndedBefore = GetTime(Before, "before")
            Conditions = newConditions
        End Sub

        ''' <summary>
        ''' Gets a page of changes, newest first. Call Validate before
        ''' </summary>
        ''' <param name="Source">Where to read the changes from</param>
        ''' <param name="Instance">The window they come from, as a cursor of one window does not work in another</param>
        Public Function Run(Source As McpHistorySource, Instance As String) As McpChangePage
            Dim allChanges As New List(Of ChangeHistoryEntry)
            Dim recordedChanges As Integer = 0
            If Source.ImageGuids.Count > 0 Then
                Dim imageQuery As New ChangeQuery() With {.ImageGuids = Source.ImageGuids, .SortOrder = ChangeSortOrder.NewestFirst}
                Try
                    ' The reader skips the files it can't read. Count them first, so changes recorded in the meantime are not taken for unreadable ones
                    recordedChanges = Source.ImageGuids.Sum(Function(imageGuid) CountChangeFiles(Source.Reader.ReportsPath, imageGuid))
                    allChanges = Source.Reader.Query(imageQuery)
                Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
                    DynaLog.LogMessage("Could not read the change history. Error message: " & ex.Message)
                    Throw New McpException(McpErrorCodes.LoadFailed, "DISMTools could not read the change history of the project.")
                End Try
            End If

            ' Changes are only added, so their number tells whether there are new ones
            Dim queryText As String = GetQueryText(Source, Instance)
            Dim firstChange As Integer = McpCursor.Read(Cursor, allChanges.Count, queryText)
            Dim matches As List(Of ChangeHistoryEntry) = allChanges.Where(Function(entry) Conditions.Matches(entry)).ToList()
            Dim page As New McpChangePage() With {
                .Scope = Scope,
                .Total = allChanges.Count,
                .Matched = matches.Count,
                .UnreadableChanges = Math.Max(0, recordedChanges - allChanges.Count),
                .Changes = New List(Of McpChange)
            }
            Dim pageLength As Integer = 0
            For Each entry As ChangeHistoryEntry In matches.Skip(firstChange).Take(If(Limit, DefaultLimit))
                Dim change As McpChange = CreateChange(entry, allChanges)
                Dim changeLength As Integer = JsonSerializer.Serialize(change).Length
                If changeLength > MaxPageLength Then
                    change.Items = Nothing
                    change.Options = Nothing
                    change.DetailsOmitted = True
                    changeLength = JsonSerializer.Serialize(change).Length
                End If
                If page.Changes.Count > 0 AndAlso pageLength + changeLength > MaxPageLength Then Exit For
                pageLength += changeLength
                page.Changes.Add(change)
            Next
            If firstChange + page.Changes.Count < matches.Count Then page.NextCursor = McpCursor.Create(allChanges.Count, queryText, firstChange + page.Changes.Count)
            Return page
        End Function

        Private Shared Function CountChangeFiles(ReportsPath As String, ImageGuid As Guid) As Integer
            Dim imageFolder As String = Path.Combine(ReportsPath, ImageGuid.ToString())
            If Not Directory.Exists(imageFolder) Then Return 0
            Return Directory.GetFiles(imageFolder, "*.xml").Where(Function(changeFile) Path.GetExtension(changeFile).Equals(".xml", StringComparison.OrdinalIgnoreCase)).Count()
        End Function

        Private Function CreateChange(Entry As ChangeHistoryEntry, AllChanges As List(Of ChangeHistoryEntry)) As McpChange
            Dim record As ImageChangeRecord = Entry.Record
            Dim change As New McpChange() With {
                .Id = Path.GetFileName(Entry.FilePath),
                .Operation = NullIfEmpty(record.Operation.Name),
                .OperationNumber = record.Operation.Number,
                .Status = McpEnumNames.GetOperationStatus(Entry.Status),
                .ErrorCode = NullIfEmpty(record.Result.ErrorCode),
                .Error = HideProductKeys(NullIfEmpty(record.Exception)),
                .Started = GetTimeText(Entry.Started),
                .Ended = GetTimeText(Entry.Ended),
                .RunId = If(Entry.RunId = Guid.Empty, Nothing, Entry.RunId.ToString()),
                .Reverts = NullIfEmpty(record.Operation.Reverts),
                .ProposedByAgent = (record.Operation.ProposedBy = ChangeOperationInfo.ProposedByAgent),
                .ImageFile = NullIfEmpty(record.Image.ImageFile),
                .ImageIndex = record.Image.Index,
                .ImageName = NullIfEmpty(record.Image.Name)
            }
            If change.Reverts IsNot Nothing Then
                ' Both changes are always of the same image. The other one may not match the filters, or be in another page
                Dim reverted As ChangeHistoryEntry = AllChanges.FirstOrDefault(Function(other) other.ImageGuid = Entry.ImageGuid AndAlso
                                                                                   String.Equals(Path.GetFileName(other.FilePath), change.Reverts, StringComparison.OrdinalIgnoreCase))
                If reverted IsNot Nothing Then change.RevertsEnded = GetTimeText(reverted.Ended)
            End If
            If Entry.HasItems Then
                Dim summary As ChangeHistorySummary = ChangeHistoryReader.Summarize({Entry})
                change.SuccessfulItems = summary.SuccessfulItems
                change.FailedItems = summary.FailedItems
                change.SkippedItems = summary.SkippedItems
                change.CancelledItems = summary.CancelledItems
            End If
            If IncludeItems Then change.Items = Entry.Items.Select(Function(item) CreateItem(item)).ToList()
            If IncludeOptions Then change.Options = record.Options.Select(Function(changeOption) CreateOption(changeOption)).ToList()
            Return change
        End Function

        Private Shared Function CreateItem(Item As ChangeItem) As McpChangeItem
            Dim status As ImageOperationStatus
            If Not [Enum].TryParse(Item.Status, True, status) Then status = If(Item.Succeeded, ImageOperationStatus.Succeeded, ImageOperationStatus.Failed)
            Return New McpChangeItem() With {
                .Name = HideProductKeys(Item.Name),
                .Status = McpEnumNames.GetOperationStatus(status),
                .ErrorCode = NullIfEmpty(Item.ErrorCode)
            }
        End Function

        Private Shared Function CreateOption(Value As ChangeValue) As McpChangeOption
            Dim changeOption As New McpChangeOption() With {.Name = Value.Key, .Value = HideProductKeys(Value.Value)}
            ' The lists are also created when the option has no items or properties
            If Value.Items IsNot Nothing AndAlso (Value.Items.Count > 0 OrElse Value.Type.Contains("(Of ")) Then
                changeOption.Values = Value.Items.Select(Function(item) If(item.Value IsNot Nothing, DirectCast(HideProductKeys(item.Value), Object), GetProperties(item.Properties))).ToList()
            End If
            If Value.Properties IsNot Nothing AndAlso Value.Properties.Count > 0 Then changeOption.Properties = GetProperties(Value.Properties)
            Return changeOption
        End Function

        Private Shared Function GetProperties(Properties As List(Of ChangeProperty)) As Dictionary(Of String, String)
            Dim values As New Dictionary(Of String, String)
            If Properties Is Nothing Then Return values
            For Each changeProperty As ChangeProperty In Properties
                values(changeProperty.Name) = HideProductKeys(changeProperty.Value)
            Next
            Return values
        End Function

        ''' <summary>
        ''' Masks product keys. They are already masked when a change is recorded, but nothing must leave the program if one is missed
        ''' </summary>
        Private Shared Function HideProductKeys(Text As String) As String
            If String.IsNullOrEmpty(Text) Then Return Text
            Return ProductKeyPattern.Replace(Text, Function(key) SetProductKeyIO.MaskProductKey(key.Value))
        End Function

        Private Shared Function GetStatus(Name As String) As ImageOperationStatus
            For Each status As ImageOperationStatus In {ImageOperationStatus.Succeeded, ImageOperationStatus.Failed, ImageOperationStatus.Skipped, ImageOperationStatus.Cancelled}
                If McpEnumNames.GetOperationStatus(status) = Name Then Return status
            Next
            Throw InvalidArgument("statuses can only have: " & String.Join(", ", McpEnumNames.OperationStatuses) & ".")
        End Function

        Private Shared Function GetTime(Text As String, ArgumentName As String) As Nullable(Of DateTimeOffset)
            If String.IsNullOrEmpty(Text) Then Return Nothing
            Dim time As DateTimeOffset
            If Not DateTimeOffset.TryParseExact(Text, DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, time) Then
                Throw InvalidArgument(ArgumentName & " must be an ISO 8601 date or time, such as 2026-12-20 or 2026-12-20T09:30:00+01:00.")
            End If
            Return time
        End Function

        Private Shared Function GetTimeText(Time As DateTimeOffset) As String
            If Time = DateTimeOffset.MinValue Then Return Nothing
            Return Time.ToString("yyyy-MM-ddTHH:mm:sszzz", CultureInfo.InvariantCulture)
        End Function

        Private Function GetQueryText(Source As McpHistorySource, Instance As String) As String
            Dim sortedStatuses As String = If(Statuses Is Nothing, "", String.Join(",", Statuses.Distinct().OrderBy(Function(status) status, StringComparer.Ordinal)))
            Dim images As String = If(Scope = McpHistoryScopes.CurrentImage, String.Join(",", Source.ImageGuids), "")
            Return String.Join(vbLf, Instance, Source.Reader.ReportsPath, Scope, images, sortedStatuses, ItemContains, After, Before)
        End Function

        Private Shared Function NullIfEmpty(Text As String) As String
            Return If(String.IsNullOrEmpty(Text), Nothing, Text)
        End Function

        Private Shared Function InvalidArgument(Message As String) As McpException
            Return New McpException(McpErrorCodes.InvalidArgument, Message)
        End Function

    End Class

End Namespace
