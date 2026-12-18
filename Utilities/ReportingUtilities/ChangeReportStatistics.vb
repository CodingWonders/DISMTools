Imports DISMTools.Elements.Contemporaneus.ImageOperations

Namespace Utilities.ReportingUtilities

    ''' <summary>
    ''' The statistics of the changes made by one kind of task
    ''' </summary>
    Public Class ChangeTaskStatistics

        ''' <summary>
        ''' The name the task is recorded with (the class name of the operation, or the name of the task)
        ''' </summary>
        Public Property OperationName As String = ""

        ''' <summary>
        ''' The name of the task in the language of the program
        ''' </summary>
        Public Property DisplayName As String = ""

        Public Property Changes As Integer
        Public Property Succeeded As Integer
        Public Property Failed As Integer
        Public Property Cancelled As Integer
        Public Property Items As Integer
        Public Property SucceededItems As Integer
        Public Property FailedItems As Integer
        Public Property SkippedItems As Integer
        Public Property TotalDuration As TimeSpan

        ''' <summary>
        ''' The average time a change of this task took
        ''' </summary>
        Public ReadOnly Property AverageDuration As TimeSpan
            Get
                If Changes = 0 Then Return TimeSpan.Zero
                Return TimeSpan.FromTicks(TotalDuration.Ticks \ Changes)
            End Get
        End Property

    End Class

    ''' <summary>
    ''' The statistics of the changes that finished on one day
    ''' </summary>
    Public Class ChangeDayStatistics
        Public Property Day As Date
        Public Property Changes As Integer
        Public Property Succeeded As Integer
        Public Property Failed As Integer
        Public Property Cancelled As Integer
        Public Property Items As Integer
        Public Property Duration As TimeSpan
    End Class

    ''' <summary>
    ''' The statistics of a set of changes of an image, for reports such as the Excel report (ChangeReportExcelExporter)
    ''' </summary>
    ''' <remarks>Has no dependencies on Excel, so it can be used and tested on its own</remarks>
    Public Class ChangeReportStatistics

        ''' <summary>
        ''' The changes, oldest first
        ''' </summary>
        Public Property Changes As New List(Of ChangeHistoryEntry)

        ''' <summary>
        ''' The image the changes were made to, from the image map. Can be Nothing
        ''' </summary>
        Public Property Image As ImageMapEntry

        ''' <summary>
        ''' The totals of the changes
        ''' </summary>
        Public Property Summary As ChangeHistorySummary

        ''' <summary>
        ''' The statistics of every kind of task, the most frequent first
        ''' </summary>
        Public Property Tasks As New List(Of ChangeTaskStatistics)

        ''' <summary>
        ''' The statistics of every day from the first change to the last, including days without changes (so charts show the gaps). Only
        ''' the days with changes are included when they span more than MaxContinuousDays days
        ''' </summary>
        Public Property Days As New List(Of ChangeDayStatistics)

        ''' <summary>
        ''' The longest period whose days without changes are still included in Days
        ''' </summary>
        Public Const MaxContinuousDays As Integer = 366

        ''' <summary>
        ''' The changes that succeeded
        ''' </summary>
        Public ReadOnly Property SucceededChanges As Integer
            Get
                Return Summary.GetCount(ImageOperationStatus.Succeeded)
            End Get
        End Property

        ''' <summary>
        ''' The changes that failed
        ''' </summary>
        Public ReadOnly Property FailedChanges As Integer
            Get
                Return Summary.GetCount(ImageOperationStatus.Failed)
            End Get
        End Property

        ''' <summary>
        ''' The changes that were cancelled
        ''' </summary>
        Public ReadOnly Property CancelledChanges As Integer
            Get
                Return Summary.GetCount(ImageOperationStatus.Cancelled)
            End Get
        End Property

        ''' <summary>
        ''' The share of changes that succeeded, from 0 to 1. 0 when there are no changes
        ''' </summary>
        Public ReadOnly Property SuccessRate As Double
            Get
                If Summary.TotalChanges = 0 Then Return 0
                Return SucceededChanges / CDbl(Summary.TotalChanges)
            End Get
        End Property

        ''' <summary>
        ''' Works out the statistics of a set of changes
        ''' </summary>
        ''' <param name="Changes">The changes. They should belong to the same image</param>
        ''' <param name="Image">The image the changes were made to. Can be Nothing</param>
        Public Shared Function Create(Changes As IEnumerable(Of ChangeHistoryEntry), Image As ImageMapEntry) As ChangeReportStatistics
            Dim statistics As New ChangeReportStatistics()
            statistics.Image = Image
            statistics.Changes = Changes.Where(Function(change) change IsNot Nothing).OrderBy(Function(change) change.Ended).ToList()
            statistics.Summary = ChangeHistoryReader.Summarize(statistics.Changes)

            ' Per task
            Dim tasks As New Dictionary(Of String, ChangeTaskStatistics)(StringComparer.OrdinalIgnoreCase)
            For Each change As ChangeHistoryEntry In statistics.Changes
                Dim task As ChangeTaskStatistics = Nothing
                If Not tasks.TryGetValue(change.OperationName, task) Then
                    task = New ChangeTaskStatistics() With {.OperationName = change.OperationName, .DisplayName = change.OperationDisplayName}
                    tasks.Add(change.OperationName, task)
                End If
                task.Changes += 1
                Select Case change.Status
                    Case ImageOperationStatus.Succeeded : task.Succeeded += 1
                    Case ImageOperationStatus.Cancelled : task.Cancelled += 1
                    Case ImageOperationStatus.Failed : task.Failed += 1
                End Select
                task.TotalDuration += change.Duration
                For Each item As ChangeItem In change.Items
                    task.Items += 1
                    Select Case ChangeReportBuilder.GetItemStatus(item)
                        Case ImageOperationStatus.Succeeded : task.SucceededItems += 1
                        Case ImageOperationStatus.Skipped : task.SkippedItems += 1
                        Case Else : task.FailedItems += 1
                    End Select
                Next
            Next
            statistics.Tasks = tasks.Values.OrderByDescending(Function(task) task.Changes).ThenBy(Function(task) task.DisplayName, StringComparer.CurrentCultureIgnoreCase).ToList()

            ' Per day, in local time
            Dim days As New SortedDictionary(Of Date, ChangeDayStatistics)
            For Each change As ChangeHistoryEntry In statistics.Changes
                If change.Ended = DateTimeOffset.MinValue Then Continue For
                Dim day As Date = change.Ended.LocalDateTime.Date
                Dim dayStatistics As ChangeDayStatistics = Nothing
                If Not days.TryGetValue(day, dayStatistics) Then
                    dayStatistics = New ChangeDayStatistics() With {.Day = day}
                    days.Add(day, dayStatistics)
                End If
                dayStatistics.Changes += 1
                Select Case change.Status
                    Case ImageOperationStatus.Succeeded : dayStatistics.Succeeded += 1
                    Case ImageOperationStatus.Cancelled : dayStatistics.Cancelled += 1
                    Case ImageOperationStatus.Failed : dayStatistics.Failed += 1
                End Select
                dayStatistics.Items += change.Items.Count
                dayStatistics.Duration += change.Duration
            Next
            If days.Count > 0 Then
                Dim firstDay As Date = days.Keys.First()
                Dim lastDay As Date = days.Keys.Last()
                If (lastDay - firstDay).TotalDays <= MaxContinuousDays Then
                    Dim day As Date = firstDay
                    Do While day <= lastDay
                        If Not days.ContainsKey(day) Then days.Add(day, New ChangeDayStatistics() With {.Day = day})
                        day = day.AddDays(1)
                    Loop
                End If
            End If
            statistics.Days = days.Values.ToList()
            Return statistics
        End Function

    End Class

End Namespace
