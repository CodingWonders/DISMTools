Imports System.Globalization
Imports System.IO
Imports System.Xml.Serialization
Imports DISMTools.Elements.Contemporaneus.ImageOperations

Namespace Utilities.ReportingUtilities

    ''' <summary>
    ''' The order in which changes are returned
    ''' </summary>
    Public Enum ChangeSortOrder As Integer
        ''' <summary>
        ''' Oldest change first
        ''' </summary>
        OldestFirst = 0
        ''' <summary>
        ''' Newest change first
        ''' </summary>
        NewestFirst = 1
    End Enum

    ''' <summary>
    ''' A change read from the change history, with the information that is most often queried already parsed
    ''' </summary>
    Public Class ChangeHistoryEntry

        ''' <summary>
        ''' The path of the change file
        ''' </summary>
        Public Property FilePath As String = ""

        ''' <summary>
        ''' The GUID of the image that was changed (the name of the folder of the change file)
        ''' </summary>
        Public Property ImageGuid As Guid

        ''' <summary>
        ''' The change, as it was recorded
        ''' </summary>
        Public Property Record As ImageChangeRecord

        ''' <summary>
        ''' When the operation started. DateTimeOffset.MinValue when it could not be read
        ''' </summary>
        Public Property Started As DateTimeOffset

        ''' <summary>
        ''' When the operation finished. DateTimeOffset.MinValue when it could not be read
        ''' </summary>
        Public Property Ended As DateTimeOffset

        ''' <summary>
        ''' The status of the operation
        ''' </summary>
        Public Property Status As ImageOperationStatus

        ''' <summary>
        ''' The GUID of the run of the progress panel. Guid.Empty when it could not be read
        ''' </summary>
        Public Property RunId As Guid

        ''' <summary>
        ''' The operation number
        ''' </summary>
        Public ReadOnly Property OperationNumber As Integer
            Get
                Return Record.Operation.Number
            End Get
        End Property

        ''' <summary>
        ''' The name of the class of the operation
        ''' </summary>
        Public ReadOnly Property OperationName As String
            Get
                Return Record.Operation.Name
            End Get
        End Property

        ''' <summary>
        ''' The name of the operation in the language of the program, for display (see ImageOperationNames)
        ''' </summary>
        Public ReadOnly Property OperationDisplayName As String
            Get
                Return ImageOperationNames.GetDisplayName(Record.Operation.Name, Record.Operation.Number)
            End Get
        End Property

        ''' <summary>
        ''' How long the operation took
        ''' </summary>
        Public ReadOnly Property Duration As TimeSpan
            Get
                If Started = DateTimeOffset.MinValue OrElse Ended = DateTimeOffset.MinValue Then Return TimeSpan.Zero
                Return Ended - Started
            End Get
        End Property

        ''' <summary>
        ''' Whether the operation processed items (packages, features...)
        ''' </summary>
        Public ReadOnly Property HasItems As Boolean
            Get
                Return Record.Items IsNot Nothing AndAlso Record.Items.Items.Count > 0
            End Get
        End Property

        ''' <summary>
        ''' The items processed by the operation. Empty for operations that do not process items
        ''' </summary>
        Public ReadOnly Property Items As List(Of ChangeItem)
            Get
                If Record.Items Is Nothing Then Return New List(Of ChangeItem)
                Return Record.Items.Items
            End Get
        End Property

        ''' <summary>
        ''' Gets an option of the operation
        ''' </summary>
        ''' <param name="Key">The option key (see the option constants of the operation class)</param>
        ''' <returns>The option, or Nothing when the operation did not have it</returns>
        Public Function GetOption(Key As String) As ChangeValue
            If Record.Options Is Nothing Then Return Nothing
            Return Record.Options.FirstOrDefault(Function(changeOption) String.Equals(changeOption.Key, Key, StringComparison.OrdinalIgnoreCase))
        End Function

        ''' <summary>
        ''' Gets the value of a simple option of the operation (a string, number, Boolean...)
        ''' </summary>
        ''' <param name="Key">The option key</param>
        ''' <param name="DefaultValue">The value to return when the operation did not have the option, or it is not a simple value</param>
        Public Function GetOptionValue(Key As String, Optional DefaultValue As String = "") As String
            Dim changeOption As ChangeValue = GetOption(Key)
            If changeOption Is Nothing OrElse changeOption.Value Is Nothing Then Return DefaultValue
            Return changeOption.Value
        End Function

        ''' <summary>
        ''' Gets the values of the items of a list option of the operation
        ''' </summary>
        ''' <param name="Key">The option key</param>
        ''' <returns>The values of the items. Empty when the operation did not have the option, or it is not a list of simple values</returns>
        Public Function GetOptionItems(Key As String) As List(Of String)
            Dim changeOption As ChangeValue = GetOption(Key)
            If changeOption Is Nothing OrElse changeOption.Items Is Nothing Then Return New List(Of String)
            Return changeOption.Items.Where(Function(item) item.Value IsNot Nothing).Select(Function(item) item.Value).ToList()
        End Function

        Public Overrides Function ToString() As String
            Return String.Format("{0} ({1}) on {2:o}: {3}", OperationName, OperationNumber, Ended, Status)
        End Function

    End Class

    ''' <summary>
    ''' The conditions a change must meet to be returned by ChangeHistoryReader.Query. Conditions that are not set do not filter anything
    ''' </summary>
    Public Class ChangeQuery

        ''' <summary>
        ''' Only changes to these images (GUIDs from the image map)
        ''' </summary>
        Public Property ImageGuids As New List(Of Guid)

        ''' <summary>
        ''' Only changes made by these operations (operation numbers)
        ''' </summary>
        Public Property OperationNumbers As New List(Of Integer)

        ''' <summary>
        ''' Only changes with these statuses
        ''' </summary>
        Public Property Statuses As New List(Of ImageOperationStatus)

        ''' <summary>
        ''' Only changes made in this run of the progress panel
        ''' </summary>
        Public Property RunId As Nullable(Of Guid)

        ''' <summary>
        ''' Only changes that finished at or after this time
        ''' </summary>
        Public Property EndedAfter As Nullable(Of DateTimeOffset)

        ''' <summary>
        ''' Only changes that finished at or before this time
        ''' </summary>
        Public Property EndedBefore As Nullable(Of DateTimeOffset)

        ''' <summary>
        ''' Only changes with an item whose name contains this text (case-insensitive). For example, a package file name or a feature name
        ''' </summary>
        Public Property ItemNameContains As String

        ''' <summary>
        ''' Only changes with an item whose status is one of these. Combined with ItemNameContains, both conditions apply to the same item
        ''' </summary>
        Public Property ItemStatuses As New List(Of ImageOperationStatus)

        ''' <summary>
        ''' Only changes made with this version of DISMTools (for example, 0.9.0.26122)
        ''' </summary>
        Public Property ProgramVersion As String

        ''' <summary>
        ''' Any other condition. Called last, for changes that meet all the other conditions
        ''' </summary>
        Public Property Predicate As Func(Of ChangeHistoryEntry, Boolean)

        ''' <summary>
        ''' The order of the results. Oldest first by default
        ''' </summary>
        Public Property SortOrder As ChangeSortOrder = ChangeSortOrder.OldestFirst

        ''' <summary>
        ''' The maximum number of results. 0 for no limit
        ''' </summary>
        Public Property MaxResults As Integer

        ''' <summary>
        ''' Determines whether a change meets the conditions of this query (all but SortOrder and MaxResults)
        ''' </summary>
        Public Function Matches(Entry As ChangeHistoryEntry) As Boolean
            If Entry Is Nothing OrElse Entry.Record Is Nothing Then Return False
            If ImageGuids IsNot Nothing AndAlso ImageGuids.Count > 0 AndAlso Not ImageGuids.Contains(Entry.ImageGuid) Then Return False
            If OperationNumbers IsNot Nothing AndAlso OperationNumbers.Count > 0 AndAlso Not OperationNumbers.Contains(Entry.OperationNumber) Then Return False
            If Statuses IsNot Nothing AndAlso Statuses.Count > 0 AndAlso Not Statuses.Contains(Entry.Status) Then Return False
            If RunId.HasValue AndAlso Entry.RunId <> RunId.Value Then Return False
            If EndedAfter.HasValue AndAlso Entry.Ended < EndedAfter.Value Then Return False
            If EndedBefore.HasValue AndAlso Entry.Ended > EndedBefore.Value Then Return False
            If Not String.IsNullOrEmpty(ProgramVersion) AndAlso Not String.Equals(Entry.Record.Program.Version, ProgramVersion, StringComparison.OrdinalIgnoreCase) Then Return False
            Dim filtersItems As Boolean = Not String.IsNullOrEmpty(ItemNameContains) OrElse (ItemStatuses IsNot Nothing AndAlso ItemStatuses.Count > 0)
            If filtersItems AndAlso Not Entry.Items.Any(AddressOf ItemMatches) Then Return False
            If Predicate IsNot Nothing AndAlso Not Predicate(Entry) Then Return False
            Return True
        End Function

        Private Function ItemMatches(Item As ChangeItem) As Boolean
            If Not String.IsNullOrEmpty(ItemNameContains) AndAlso
               (Item.Name Is Nothing OrElse Item.Name.IndexOf(ItemNameContains, StringComparison.OrdinalIgnoreCase) < 0) Then Return False
            If ItemStatuses IsNot Nothing AndAlso ItemStatuses.Count > 0 Then
                Dim itemStatus As ImageOperationStatus
                If Not [Enum].TryParse(Item.Status, True, itemStatus) OrElse Not ItemStatuses.Contains(itemStatus) Then Return False
            End If
            Return True
        End Function

    End Class

    ''' <summary>
    ''' Totals of a set of changes
    ''' </summary>
    Public Class ChangeHistorySummary

        ''' <summary>
        ''' The number of changes
        ''' </summary>
        Public Property TotalChanges As Integer

        ''' <summary>
        ''' The number of changes per status
        ''' </summary>
        Public Property ChangesByStatus As New Dictionary(Of ImageOperationStatus, Integer)

        ''' <summary>
        ''' The number of changes per operation number
        ''' </summary>
        Public Property ChangesByOperation As New Dictionary(Of Integer, Integer)

        ''' <summary>
        ''' The number of changes per image GUID
        ''' </summary>
        Public Property ChangesByImage As New Dictionary(Of Guid, Integer)

        ''' <summary>
        ''' The number of runs of the progress panel the changes were made in
        ''' </summary>
        Public Property Runs As Integer

        ''' <summary>
        ''' The number of items processed, and how many of them succeeded, failed, were skipped or cancelled
        ''' </summary>
        Public Property TotalItems As Integer
        Public Property SuccessfulItems As Integer
        Public Property FailedItems As Integer
        Public Property SkippedItems As Integer
        Public Property CancelledItems As Integer

        ''' <summary>
        ''' When the first and the last change finished. Nothing when there are no changes
        ''' </summary>
        Public Property FirstChange As Nullable(Of DateTimeOffset)
        Public Property LastChange As Nullable(Of DateTimeOffset)

        ''' <summary>
        ''' The time all operations took
        ''' </summary>
        Public Property TotalDuration As TimeSpan

        ''' <summary>
        ''' Gets the number of changes with a status
        ''' </summary>
        Public Function GetCount(Status As ImageOperationStatus) As Integer
            If ChangesByStatus.ContainsKey(Status) Then Return ChangesByStatus(Status)
            Return 0
        End Function

    End Class

    ''' <summary>
    ''' Reads and queries the image change history of a project
    ''' </summary>
    ''' <remarks>
    ''' Get a reader for the loaded project with ReportingServices.GetChangeHistory, or create one for any project with its reports
    ''' folder. Change files never change once they are written, so the reader keeps the ones it has read and only reads new
    ''' files on later queries. Files that cannot be read are skipped and logged. All members are thread-safe.
    ''' </remarks>
    Public Class ChangeHistoryReader

        Private ReadOnly SyncRoot As New Object()
        Private ReadOnly Cache As New Dictionary(Of String, ChangeHistoryEntry)(StringComparer.OrdinalIgnoreCase)
        Private Shared ReadOnly RecordSerializer As New XmlSerializer(GetType(ImageChangeRecord))
        Private Shared ReadOnly MapSerializer As New XmlSerializer(GetType(ImageMap))

        ''' <summary>
        ''' The reports folder this reader reads from
        ''' </summary>
        Public ReadOnly Property ReportsPath As String
            Get
                Return _reportsPath
            End Get
        End Property

        Private ReadOnly _reportsPath As String

        ''' <summary>
        ''' Creates a reader for a reports folder
        ''' </summary>
        ''' <param name="ReportsFolder">The reports folder of a project (&lt;project&gt;\reports)</param>
        Public Sub New(ReportsFolder As String)
            If String.IsNullOrEmpty(ReportsFolder) Then Throw New ArgumentNullException("ReportsFolder")
            _reportsPath = ReportsFolder
        End Sub

        ''' <summary>
        ''' Creates a reader for the reports folder of a project
        ''' </summary>
        ''' <param name="ProjectPath">The folder of the project</param>
        Public Shared Function ForProject(ProjectPath As String) As ChangeHistoryReader
            Return New ChangeHistoryReader(Path.Combine(ProjectPath, "reports"))
        End Function

#Region "Images"

        ''' <summary>
        ''' Gets the images of the image map, as they are stored on disk
        ''' </summary>
        ''' <returns>The images, in the order of the map. Empty when there is no map or it cannot be read</returns>
        Public Function GetImages() As List(Of ImageMapEntry)
            Dim mapFile As String = Path.Combine(ReportsPath, ReportingServices.ImageMapFileName)
            If Not File.Exists(mapFile) Then Return New List(Of ImageMapEntry)
            Try
                Using fs As New FileStream(mapFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite Or FileShare.Delete)
                    Dim map As ImageMap = TryCast(MapSerializer.Deserialize(fs), ImageMap)
                    If map Is Nothing Then Return New List(Of ImageMapEntry)
                    Return map.Images
                End Using
            Catch ex As Exception
                DynaLog.LogMessage("Could not read the image map. Error message: " & ex.Message)
                Return New List(Of ImageMapEntry)
            End Try
        End Function

        ''' <summary>
        ''' Gets an image of the image map by its GUID
        ''' </summary>
        ''' <returns>The image, or Nothing when it is not in the map</returns>
        Public Function GetImage(ImageGuid As Guid) As ImageMapEntry
            Dim imageId As String = ImageGuid.ToString()
            Return GetImages().FirstOrDefault(Function(image) String.Equals(image.Guid, imageId, StringComparison.OrdinalIgnoreCase))
        End Function

        ''' <summary>
        ''' Gets the GUIDs of the images that have changes: the folders of the reports folder named after a GUID
        ''' </summary>
        ''' <remarks>This includes images that are no longer in the image map</remarks>
        Public Function GetImageGuidsWithChanges() As List(Of Guid)
            Dim guids As New List(Of Guid)
            If Not Directory.Exists(ReportsPath) Then Return guids
            For Each imageFolder As String In Directory.GetDirectories(ReportsPath)
                Dim imageGuid As Guid
                If Guid.TryParse(Path.GetFileName(imageFolder), imageGuid) Then guids.Add(imageGuid)
            Next
            Return guids
        End Function

#End Region

#Region "Changes"

        ''' <summary>
        ''' Gets every change of every image, oldest first
        ''' </summary>
        Public Function GetAllChanges() As List(Of ChangeHistoryEntry)
            Return Query(New ChangeQuery())
        End Function

        ''' <summary>
        ''' Gets the changes of an image, oldest first
        ''' </summary>
        ''' <param name="ImageGuid">The GUID of the image (ImageMapEntry.Guid)</param>
        Public Function GetChanges(ImageGuid As Guid) As List(Of ChangeHistoryEntry)
            Dim imageQuery As New ChangeQuery()
            imageQuery.ImageGuids.Add(ImageGuid)
            Return Query(imageQuery)
        End Function

        ''' <summary>
        ''' Gets the changes of an image, oldest first
        ''' </summary>
        ''' <param name="ImageFile">The image file</param>
        ''' <param name="Index">The index of the image</param>
        ''' <returns>The changes, or an empty list when the image is not in the image map</returns>
        Public Function GetChanges(ImageFile As String, Index As Integer) As List(Of ChangeHistoryEntry)
            Dim normalizedFile As String = NormalizePath(ImageFile)
            Dim image As ImageMapEntry = GetImages().FirstOrDefault(Function(entry) entry.Index = Index AndAlso
                                                                        String.Equals(NormalizePath(entry.ImageFile), normalizedFile, StringComparison.OrdinalIgnoreCase))
            If image Is Nothing Then Return New List(Of ChangeHistoryEntry)
            Dim imageGuid As Guid
            If Not Guid.TryParse(image.Guid, imageGuid) Then Return New List(Of ChangeHistoryEntry)
            Return GetChanges(imageGuid)
        End Function

        ''' <summary>
        ''' Gets the changes made in a run of the progress panel, in the order they were made
        ''' </summary>
        ''' <param name="RunId">The GUID of the run (ChangeHistoryEntry.RunId)</param>
        Public Function GetRun(RunId As Guid) As List(Of ChangeHistoryEntry)
            Dim runQuery As New ChangeQuery()
            runQuery.RunId = RunId
            Return Query(runQuery)
        End Function

        ''' <summary>
        ''' Gets the last change of an image
        ''' </summary>
        ''' <returns>The last change, or Nothing when the image has no changes</returns>
        Public Function GetLastChange(ImageGuid As Guid) As ChangeHistoryEntry
            Dim lastQuery As New ChangeQuery()
            lastQuery.ImageGuids.Add(ImageGuid)
            lastQuery.SortOrder = ChangeSortOrder.NewestFirst
            lastQuery.MaxResults = 1
            Return Query(lastQuery).FirstOrDefault()
        End Function

        ''' <summary>
        ''' Gets the changes that meet the conditions of a query
        ''' </summary>
        ''' <param name="Conditions">The conditions. Nothing returns every change</param>
        ''' <returns>The changes, in the order the query asks for</returns>
        Public Function Query(Conditions As ChangeQuery) As List(Of ChangeHistoryEntry)
            If Conditions Is Nothing Then Conditions = New ChangeQuery()
            Dim imageGuids As IEnumerable(Of Guid) = GetImageGuidsWithChanges()
            ' Only read the folders of the images the query asks for
            If Conditions.ImageGuids IsNot Nothing AndAlso Conditions.ImageGuids.Count > 0 Then imageGuids = imageGuids.Where(Function(imageGuid) Conditions.ImageGuids.Contains(imageGuid))

            Dim results As New List(Of ChangeHistoryEntry)
            For Each imageGuid As Guid In imageGuids
                results.AddRange(ReadImageFolder(imageGuid).Where(Function(entry) Conditions.Matches(entry)))
            Next

            ' File names break ties, so changes made in the same millisecond keep the order they were recorded in
            Dim ordered As IOrderedEnumerable(Of ChangeHistoryEntry)
            If Conditions.SortOrder = ChangeSortOrder.NewestFirst Then
                ordered = results.OrderByDescending(Function(entry) entry.Ended).ThenByDescending(Function(entry) entry.FilePath, StringComparer.OrdinalIgnoreCase)
            Else
                ordered = results.OrderBy(Function(entry) entry.Ended).ThenBy(Function(entry) entry.FilePath, StringComparer.OrdinalIgnoreCase)
            End If
            If Conditions.MaxResults > 0 Then Return ordered.Take(Conditions.MaxResults).ToList()
            Return ordered.ToList()
        End Function

        ''' <summary>
        ''' Gets the totals of the changes that meet the conditions of a query
        ''' </summary>
        ''' <param name="Conditions">The conditions. Nothing summarizes every change</param>
        Public Function GetSummary(Optional Conditions As ChangeQuery = Nothing) As ChangeHistorySummary
            Return Summarize(Query(Conditions))
        End Function

        ''' <summary>
        ''' Gets the totals of a set of changes
        ''' </summary>
        Public Shared Function Summarize(Changes As IEnumerable(Of ChangeHistoryEntry)) As ChangeHistorySummary
            Dim summary As New ChangeHistorySummary()
            If Changes Is Nothing Then Return summary
            Dim runs As New HashSet(Of Guid)
            For Each entry As ChangeHistoryEntry In Changes
                summary.TotalChanges += 1
                Increment(summary.ChangesByStatus, entry.Status)
                Increment(summary.ChangesByOperation, entry.OperationNumber)
                Increment(summary.ChangesByImage, entry.ImageGuid)
                If entry.RunId <> Guid.Empty Then runs.Add(entry.RunId)
                summary.TotalDuration += entry.Duration
                If entry.Ended <> DateTimeOffset.MinValue Then
                    If Not summary.FirstChange.HasValue OrElse entry.Ended < summary.FirstChange.Value Then summary.FirstChange = entry.Ended
                    If Not summary.LastChange.HasValue OrElse entry.Ended > summary.LastChange.Value Then summary.LastChange = entry.Ended
                End If
                For Each item As ChangeItem In entry.Items
                    summary.TotalItems += 1
                    Dim itemStatus As ImageOperationStatus
                    If Not [Enum].TryParse(item.Status, True, itemStatus) Then itemStatus = If(item.Succeeded, ImageOperationStatus.Succeeded, ImageOperationStatus.Failed)
                    Select Case itemStatus
                        Case ImageOperationStatus.Succeeded : summary.SuccessfulItems += 1
                        Case ImageOperationStatus.Skipped : summary.SkippedItems += 1
                        Case ImageOperationStatus.Cancelled : summary.CancelledItems += 1
                        Case Else : summary.FailedItems += 1
                    End Select
                Next
            Next
            summary.Runs = runs.Count
            Return summary
        End Function

        Private Shared Sub Increment(Of TKey)(Counts As Dictionary(Of TKey, Integer), Key As TKey)
            If Counts.ContainsKey(Key) Then
                Counts(Key) += 1
            Else
                Counts.Add(Key, 1)
            End If
        End Sub

        ''' <summary>
        ''' Forgets the changes that have been read, so the next query reads every file again
        ''' </summary>
        Public Sub ClearCache()
            SyncLock SyncRoot
                Cache.Clear()
            End SyncLock
        End Sub

#End Region

#Region "Reading"

        ''' <summary>
        ''' Reads the changes of an image folder, using the ones already read
        ''' </summary>
        Private Function ReadImageFolder(ImageGuid As Guid) As List(Of ChangeHistoryEntry)
            Dim entries As New List(Of ChangeHistoryEntry)
            Dim imageFolder As String = Path.Combine(ReportsPath, ImageGuid.ToString())
            If Not Directory.Exists(imageFolder) Then Return entries
            Dim changeFiles As String()
            Try
                changeFiles = Directory.GetFiles(imageFolder, "*.xml", SearchOption.TopDirectoryOnly)
            Catch ex As Exception
                DynaLog.LogMessage("Could not list the changes of image " & ImageGuid.ToString() & ". Error message: " & ex.Message)
                Return entries
            End Try
            For Each changeFile As String In changeFiles
                ' Skip files that are being written (*.xml.tmp may match *.xml)
                If Not Path.GetExtension(changeFile).Equals(".xml", StringComparison.OrdinalIgnoreCase) Then Continue For
                Dim entry As ChangeHistoryEntry = Nothing
                SyncLock SyncRoot
                    If Cache.ContainsKey(changeFile) Then entry = Cache(changeFile)
                End SyncLock
                If entry Is Nothing Then
                    entry = ReadChangeFile(changeFile, ImageGuid)
                    If entry Is Nothing Then Continue For
                    SyncLock SyncRoot
                        Cache(changeFile) = entry
                    End SyncLock
                End If
                entries.Add(entry)
            Next
            Return entries
        End Function

        ''' <summary>
        ''' Reads a change file
        ''' </summary>
        ''' <returns>The change, or Nothing when the file cannot be read</returns>
        Public Shared Function ReadChangeFile(ChangeFile As String, Optional ImageGuid As Nullable(Of Guid) = Nothing) As ChangeHistoryEntry
            Try
                Dim record As ImageChangeRecord
                Using fs As New FileStream(ChangeFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite Or FileShare.Delete)
                    record = TryCast(RecordSerializer.Deserialize(fs), ImageChangeRecord)
                End Using
                If record Is Nothing Then Return Nothing
                If record.Operation Is Nothing Then record.Operation = New ChangeOperationInfo()
                If record.Program Is Nothing Then record.Program = New ChangeProgramInfo()
                If record.Image Is Nothing Then record.Image = New ChangeImageInfo()
                If record.Result Is Nothing Then record.Result = New ChangeResult()
                If record.Options Is Nothing Then record.Options = New List(Of ChangeValue)
                If record.Outputs Is Nothing Then record.Outputs = New List(Of ChangeValue)

                Dim entry As New ChangeHistoryEntry()
                entry.FilePath = ChangeFile
                entry.Record = record
                If ImageGuid.HasValue Then
                    entry.ImageGuid = ImageGuid.Value
                Else
                    Dim parsedGuid As Guid
                    If Guid.TryParse(record.Image.Guid, parsedGuid) Then entry.ImageGuid = parsedGuid
                End If
                entry.Started = ParseTime(record.Operation.Started)
                entry.Ended = ParseTime(record.Operation.Ended)
                Dim status As ImageOperationStatus
                If Not [Enum].TryParse(record.Result.Status, True, status) Then status = If(record.Result.Succeeded, ImageOperationStatus.Succeeded, ImageOperationStatus.Failed)
                entry.Status = status
                Dim runId As Guid
                If Guid.TryParse(record.Operation.RunId, runId) Then entry.RunId = runId
                Return entry
            Catch ex As Exception
                DynaLog.LogMessage("Could not read change file " & ChangeFile & ". Error message: " & ex.Message)
                Return Nothing
            End Try
        End Function

        Private Shared Function ParseTime(Value As String) As DateTimeOffset
            Dim time As DateTimeOffset
            If Not String.IsNullOrEmpty(Value) AndAlso DateTimeOffset.TryParse(Value, CultureInfo.InvariantCulture, DateTimeStyles.None, time) Then Return time
            Return DateTimeOffset.MinValue
        End Function

        Private Shared Function NormalizePath(FilePath As String) As String
            If String.IsNullOrEmpty(FilePath) Then Return ""
            Try
                Return Path.GetFullPath(FilePath.Trim())
            Catch ex As Exception
                Return FilePath.Trim()
            End Try
        End Function

#End Region

    End Class

End Namespace
