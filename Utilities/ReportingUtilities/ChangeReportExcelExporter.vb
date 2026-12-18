Imports System.Runtime.InteropServices
Imports DISMTools.Elements.Contemporaneus.ImageOperations
Imports DISMTools.Utilities.OfficeUtilities
Imports Excel = Microsoft.Office.Interop.Excel

Namespace Utilities.ReportingUtilities

    ''' <summary>
    ''' Thrown when the Excel report was created but could not be saved to the specified file (because it is in use, or there are no permissions)
    ''' </summary>
    Public Class ChangeReportSaveException
        Inherits Exception

        Public Sub New(Message As String, InnerException As Exception)
            MyBase.New(Message, InnerException)
        End Sub

    End Class

    ''' <summary>
    ''' Exports the change history of an image to an Excel (or OpenDocument) spreadsheet, with charts
    ''' </summary>
    ''' <remarks>
    ''' The workbook has these sheets:
    ''' <list type="bullet">
    ''' <item>Summary: the image, the totals, and charts of the changes and items by result</item>
    ''' <item>Tasks: the statistics of every kind of task, with a chart of their results and of the average time they took</item>
    ''' <item>Timeline: the changes of every day, with charts of the changes and the time spent per day</item>
    ''' <item>Changes: every change, as a table with filters, results highlighted and data bars for durations</item>
    ''' <item>Items: every item of every change, with the details recorded about it</item>
    ''' </list>
    ''' Needs Microsoft Excel (see ExcelHelper.IsExcelAvailable). All text comes from the ChangeExport section of the language files, and
    ''' statuses and item details are translated like in the HTML report (ChangeReportBuilder)
    ''' </remarks>
    Public NotInheritable Class ChangeReportExcelExporter

        Private Sub New()
        End Sub

        Private Const SectionName As String = "ChangeExport"

        Private Const DateTimeFormat As String = "yyyy-mm-dd hh:mm:ss"
        Private Const DateFormat As String = "yyyy-mm-dd"
        Private Const DurationFormat As String = "[h]:mm:ss"

        Private Shared ReadOnly SucceededColor As Color = Color.FromArgb(67, 160, 71)
        Private Shared ReadOnly FailedColor As Color = Color.FromArgb(229, 57, 53)
        Private Shared ReadOnly CancelledColor As Color = Color.FromArgb(144, 144, 144)
        Private Shared ReadOnly SkippedColor As Color = Color.FromArgb(251, 192, 45)
        Private Shared ReadOnly AccentColor As Color = Color.FromArgb(30, 136, 229)

        Private Shared Function Text(Key As String) As String
            Return LocalizationService.ForSection(SectionName)(Key)
        End Function

        ''' <summary>
        ''' Creates the spreadsheet and saves it
        ''' </summary>
        ''' <param name="Statistics">The changes and their statistics</param>
        ''' <param name="SpreadsheetPath">The file to save the spreadsheet to</param>
        ''' <param name="SpreadsheetFormat">The format of the file (xlOpenXMLWorkbook or xlOpenDocumentSpreadsheet)</param>
        ''' <exception cref="ChangeReportSaveException">The spreadsheet could not be saved to the file. Ask for another file and try again</exception>
        ''' <exception cref="COMException">Excel could not create the spreadsheet</exception>
        Public Shared Sub Export(Statistics As ChangeReportStatistics, SpreadsheetPath As String, SpreadsheetFormat As Excel.XlFileFormat)
            If Statistics Is Nothing Then Throw New ArgumentNullException("Statistics")
            Dim xlApplication As Excel.Application = Nothing,
                xlWorkbooks As Excel.Workbooks = Nothing,
                xlWorkbook As Excel.Workbook = Nothing,
                xlSheets As Excel.Sheets = Nothing
            Dim ownedSheets As New List(Of Excel.Worksheet)
            Try
                xlApplication = New Excel.Application()
                xlApplication.Visible = False
                xlApplication.DisplayAlerts = False
                xlApplication.ScreenUpdating = False

                xlWorkbooks = xlApplication.Workbooks
                xlWorkbook = xlWorkbooks.Add(Excel.XlWBATemplate.xlWBATWorksheet)
                ' Excel uses the name of the user as the author by default
                xlWorkbook.Author = "CodingWonders Software"
                xlWorkbook.Title = LocalizationService.ForSection("ChangeReport")("Title")
                xlSheets = xlWorkbook.Worksheets

                Dim usedNames As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
                Dim summarySheet As Excel.Worksheet = DirectCast(xlSheets(1), Excel.Worksheet)
                ownedSheets.Add(summarySheet)
                summarySheet.Name = GetSheetName(Text("Sheet.Summary"), usedNames)
                Dim tasksSheet As Excel.Worksheet = AddSheet(xlSheets, ownedSheets, Text("Sheet.Tasks"), usedNames)
                Dim timelineSheet As Excel.Worksheet = AddSheet(xlSheets, ownedSheets, Text("Sheet.Timeline"), usedNames)
                Dim changesSheet As Excel.Worksheet = AddSheet(xlSheets, ownedSheets, Text("Sheet.Changes"), usedNames)
                Dim itemsSheet As Excel.Worksheet = Nothing
                If Statistics.Summary.TotalItems > 0 Then itemsSheet = AddSheet(xlSheets, ownedSheets, Text("Sheet.Items"), usedNames)

                WriteSummarySheet(summarySheet, Statistics)
                WriteTasksSheet(tasksSheet, Statistics)
                WriteTimelineSheet(timelineSheet, Statistics)
                WriteChangesSheet(changesSheet, Statistics)
                FreezeRows(xlWorkbook, changesSheet, ChangesHeaderRow)
                If itemsSheet IsNot Nothing Then
                    WriteItemsSheet(itemsSheet, Statistics)
                    FreezeRows(xlWorkbook, itemsSheet, ItemsHeaderRow)
                End If

                ' Open on the summary
                summarySheet.Activate()
                xlApplication.ScreenUpdating = True

                Try
                    xlWorkbook.SaveAs(Filename:=SpreadsheetPath, FileFormat:=SpreadsheetFormat)
                Catch ex As COMException
                    DynaLog.LogMessage("Could not save the change report to " & SpreadsheetPath & ". Error code: " & Hex(ex.ErrorCode))
                    Throw New ChangeReportSaveException(ex.Message, ex)
                End Try
                xlWorkbook.Close(False)
            Finally
                If xlApplication IsNot Nothing Then
                    Try
                        If xlWorkbook IsNot Nothing Then xlWorkbook.Close(False)
                    Catch ex As Exception
                        ' Already closed
                    End Try
                    xlApplication.DisplayAlerts = True
                    xlApplication.Quit()
                End If
                For Each sheet As Excel.Worksheet In ownedSheets
                    ReleaseCom(sheet)
                Next
                ReleaseCom(xlSheets)
                ReleaseCom(xlWorkbook)
                ReleaseCom(xlWorkbooks)
                ReleaseCom(xlApplication)
            End Try
        End Sub

#Region "Sheets"

        Private Shared Sub WriteSummarySheet(Sheet As Excel.Worksheet, Statistics As ChangeReportStatistics)
            WriteSheetTitle(Sheet, Text("Summary.Description"), 12)
            StyleRange(Sheet, "A:A", New CellStyle() With {.ColumnWidth = 3})
            StyleRange(Sheet, "B:B", New CellStyle() With {.ColumnWidth = 34})
            StyleRange(Sheet, "C:C", New CellStyle() With {.ColumnWidth = 48, .HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft})

            ' The image
            Dim row As Integer = 4
            SetCellValue(Sheet, row, 2, Text("Image.Heading"), SectionHeadingStyle())
            row += 1
            Dim image As ImageMapEntry = Statistics.Image
            Dim imageRows As New List(Of KeyValuePair(Of String, Object))
            If image IsNot Nothing Then
                imageRows.Add(New KeyValuePair(Of String, Object)(Text("Image.File"), image.ImageFile))
                imageRows.Add(New KeyValuePair(Of String, Object)(Text("Image.Index"), image.Index))
                imageRows.Add(New KeyValuePair(Of String, Object)(Text("Image.Name"), image.Name))
                imageRows.Add(New KeyValuePair(Of String, Object)(Text("Image.Version"), image.Version))
                imageRows.Add(New KeyValuePair(Of String, Object)(Text("Image.Edition"), image.Edition))
                imageRows.Add(New KeyValuePair(Of String, Object)(Text("Image.Architecture"), image.Architecture))
            End If
            row = WriteLabelValues(Sheet, row, imageRows)

            ' Totals
            row += 1
            SetCellValue(Sheet, row, 2, Text("Totals.Heading"), SectionHeadingStyle())
            row += 1
            Dim summary As ChangeHistorySummary = Statistics.Summary
            Dim totalsRows As New List(Of KeyValuePair(Of String, Object)) From {
                New KeyValuePair(Of String, Object)(Text("Totals.Changes"), summary.TotalChanges),
                New KeyValuePair(Of String, Object)(Text("Totals.Succeeded"), Statistics.SucceededChanges),
                New KeyValuePair(Of String, Object)(Text("Totals.Failed"), Statistics.FailedChanges),
                New KeyValuePair(Of String, Object)(Text("Totals.Cancelled"), Statistics.CancelledChanges),
                New KeyValuePair(Of String, Object)(Text("Totals.Items"), summary.TotalItems),
                New KeyValuePair(Of String, Object)(Text("Totals.ItemsSucceeded"), summary.SuccessfulItems),
                New KeyValuePair(Of String, Object)(Text("Totals.ItemsFailed"), summary.FailedItems + summary.CancelledItems),
                New KeyValuePair(Of String, Object)(Text("Totals.ItemsSkipped"), summary.SkippedItems)
            }
            Dim firstTotalsRow As Integer = row
            row = WriteLabelValues(Sheet, row, totalsRows)
            Dim rateRow As Integer = row
            row = WriteLabelValues(Sheet, row, New List(Of KeyValuePair(Of String, Object)) From {New KeyValuePair(Of String, Object)(Text("Totals.SuccessRate"), Statistics.SuccessRate)})
            StyleRange(Sheet, "C" & rateRow, New CellStyle() With {.NumberFormat = "0.0%", .HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft})
            Dim timeRows As New List(Of KeyValuePair(Of String, Object))
            If summary.FirstChange.HasValue Then timeRows.Add(New KeyValuePair(Of String, Object)(Text("Totals.First"), summary.FirstChange.Value.LocalDateTime.ToOADate()))
            If summary.LastChange.HasValue Then timeRows.Add(New KeyValuePair(Of String, Object)(Text("Totals.Last"), summary.LastChange.Value.LocalDateTime.ToOADate()))
            Dim firstTimeRow As Integer = row
            row = WriteLabelValues(Sheet, row, timeRows)
            If timeRows.Count > 0 Then StyleRange(Sheet, String.Format("C{0}:C{1}", firstTimeRow, row - 1), New CellStyle() With {.NumberFormat = DateTimeFormat, .HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft})
            Dim durationRow As Integer = row
            row = WriteLabelValues(Sheet, row, New List(Of KeyValuePair(Of String, Object)) From {New KeyValuePair(Of String, Object)(Text("Totals.Time"), summary.TotalDuration.TotalDays)})
            StyleRange(Sheet, "C" & durationRow, New CellStyle() With {.NumberFormat = DurationFormat, .HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft})
            StyleRange(Sheet, String.Format("C{0}:C{1}", firstTotalsRow, rateRow - 1), New CellStyle() With {.HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft})

            ' Program
            row += 1
            SetSpannedCell(Sheet, row, 2, 1, 2, String.Format(Text("Footer.Program"), My.Application.Info.Version.ToString(), MainForm.dt_codeName),
                           style:=New CellStyle() With {.Italic = True})
            SetSpannedCell(Sheet, row + 1, 2, 1, 2, My.Application.Info.Copyright, style:=New CellStyle() With {.Italic = True})

            ' Charts of the changes and the items by result, with their data next to them
            StyleRange(Sheet, "E:E", New CellStyle() With {.ColumnWidth = 3})
            StyleRange(Sheet, "F:F", New CellStyle() With {.ColumnWidth = 22})
            StyleRange(Sheet, "G:G", New CellStyle() With {.ColumnWidth = 12})
            Dim changeResults As New List(Of Tuple(Of String, Integer, Color)) From {
                Tuple.Create(ChangeReportBuilder.GetStatusName(ImageOperationStatus.Succeeded), Statistics.SucceededChanges, SucceededColor),
                Tuple.Create(ChangeReportBuilder.GetStatusName(ImageOperationStatus.Failed), Statistics.FailedChanges, FailedColor),
                Tuple.Create(ChangeReportBuilder.GetStatusName(ImageOperationStatus.Cancelled), Statistics.CancelledChanges, CancelledColor)
            }
            Dim nextRow As Integer = WriteResultChart(Sheet, 4, Text("Chart.ChangesByResult"), Text("Column.Changes"), changeResults, Excel.XlChartType.xlDoughnut)
            If summary.TotalItems > 0 Then
                Dim itemResults As New List(Of Tuple(Of String, Integer, Color)) From {
                    Tuple.Create(ChangeReportBuilder.GetStatusName(ImageOperationStatus.Succeeded), summary.SuccessfulItems, SucceededColor),
                    Tuple.Create(ChangeReportBuilder.GetStatusName(ImageOperationStatus.Failed), summary.FailedItems, FailedColor),
                    Tuple.Create(ChangeReportBuilder.GetStatusName(ImageOperationStatus.Skipped), summary.SkippedItems, SkippedColor),
                    Tuple.Create(ChangeReportBuilder.GetStatusName(ImageOperationStatus.Cancelled), summary.CancelledItems, CancelledColor)
                }
                WriteResultChart(Sheet, nextRow + 2, Text("Chart.ItemsByResult"), Text("Column.Items"), itemResults, Excel.XlChartType.xlPie)
            End If
        End Sub

        ''' <summary>
        ''' Writes a small table of results and a pie or doughnut chart of it, beside the table. Results that did not happen are left out
        ''' </summary>
        ''' <returns>The first row below the chart</returns>
        Private Shared Function WriteResultChart(Sheet As Excel.Worksheet, TopRow As Integer, Title As String, CountHeader As String,
                                                 Results As List(Of Tuple(Of String, Integer, Color)), ChartType As Excel.XlChartType) As Integer
            Dim shown As List(Of Tuple(Of String, Integer, Color)) = Results.Where(Function(result) result.Item2 > 0).ToList()
            SetCellValue(Sheet, TopRow, 6, Title, SectionHeadingStyle())
            Dim headerRow As Integer = TopRow + 1
            Dim values(shown.Count, 1) As Object
            values(0, 0) = Text("Column.Result")
            values(0, 1) = CountHeader
            For idx As Integer = 0 To shown.Count - 1
                values(idx + 1, 0) = shown(idx).Item1
                values(idx + 1, 1) = shown(idx).Item2
            Next
            WriteTable(Sheet, headerRow, 6, values)
            Dim chartBottom As Integer = headerRow + 16
            If shown.Count > 0 Then
                Dim chartObject As Excel.ChartObject = AddSeriesChart(Sheet, String.Format("F{0}:F{1}", headerRow + 1, headerRow + shown.Count),
                                                                      New List(Of KeyValuePair(Of String, String)) From {New KeyValuePair(Of String, String)(CountHeader, String.Format("G{0}:G{1}", headerRow + 1, headerRow + shown.Count))},
                                                                      String.Format("I{0}:O{1}", TopRow, chartBottom),
                                                                      New ChartOptions() With {.ChartType = ChartType, .Title = Title, .ShowLegend = True, .LegendPosition = Excel.XlLegendPosition.xlLegendPositionRight})
                Try
                    ColorPoints(chartObject, shown.Select(Function(result) result.Item3).ToList())
                    ShowDataLabels(chartObject, Excel.XlDataLabelsType.xlDataLabelsShowPercent)
                Finally
                    ReleaseCom(chartObject)
                End Try
            End If
            Return Math.Max(chartBottom, headerRow + shown.Count) + 1
        End Function

        Private Shared Sub WriteTasksSheet(Sheet As Excel.Worksheet, Statistics As ChangeReportStatistics)
            WriteSheetTitle(Sheet, Text("Tasks.Description"), 12)
            Dim headerRow As Integer = 4
            Dim tasks As List(Of ChangeTaskStatistics) = Statistics.Tasks
            Dim values(tasks.Count, 10) As Object
            Dim headers As String() = {Text("Column.Task"), Text("Column.Changes"), ChangeReportBuilder.GetStatusName(ImageOperationStatus.Succeeded),
                                       ChangeReportBuilder.GetStatusName(ImageOperationStatus.Failed), ChangeReportBuilder.GetStatusName(ImageOperationStatus.Cancelled),
                                       Text("Column.Items"), Text("Column.ItemsSucceeded"), Text("Column.ItemsFailed"), Text("Column.ItemsSkipped"),
                                       Text("Column.TotalTime"), Text("Column.AverageSeconds")}
            For column As Integer = 0 To headers.Length - 1
                values(0, column) = headers(column)
            Next
            For idx As Integer = 0 To tasks.Count - 1
                Dim task As ChangeTaskStatistics = tasks(idx)
                values(idx + 1, 0) = task.DisplayName
                values(idx + 1, 1) = task.Changes
                values(idx + 1, 2) = task.Succeeded
                values(idx + 1, 3) = task.Failed
                values(idx + 1, 4) = task.Cancelled
                values(idx + 1, 5) = task.Items
                values(idx + 1, 6) = task.SucceededItems
                values(idx + 1, 7) = task.FailedItems
                values(idx + 1, 8) = task.SkippedItems
                values(idx + 1, 9) = task.TotalDuration.TotalDays
                values(idx + 1, 10) = Math.Round(task.AverageDuration.TotalSeconds, 1)
            Next
            WriteTable(Sheet, headerRow, 1, values)
            Dim lastRow As Integer = headerRow + tasks.Count
            StyleRange(Sheet, "A:A", New CellStyle() With {.ColumnWidth = 36})
            StyleRange(Sheet, "B:K", New CellStyle() With {.ColumnWidth = 13, .HorizontalAlignment = Excel.XlHAlign.xlHAlignRight})
            If tasks.Count = 0 Then Exit Sub
            StyleRange(Sheet, String.Format("J{0}:J{1}", headerRow + 1, lastRow), New CellStyle() With {.NumberFormat = DurationFormat})
            StyleRange(Sheet, String.Format("K{0}:K{1}", headerRow + 1, lastRow), New CellStyle() With {.NumberFormat = "0.0"})
            AddDataBars(Sheet, String.Format("B{0}:B{1}", headerRow + 1, lastRow), AccentColor)

            ' Results of every task, stacked, and the average time of every task
            Dim chartTop As Integer = lastRow + 3
            Dim chartHeight As Integer = Math.Max(16, tasks.Count * 2 + 6)
            Dim categories As String = String.Format("A{0}:A{1}", headerRow + 1, lastRow)
            Dim resultsChart As Excel.ChartObject = AddSeriesChart(Sheet, categories, ResultSeries(headers, "C", "D", "E", headerRow + 1, lastRow), String.Format("A{0}:F{1}", chartTop, chartTop + chartHeight),
                                                              New ChartOptions() With {.ChartType = Excel.XlChartType.xlBarStacked, .Title = Text("Chart.ChangesByTask"), .ValueAxisTitle = Text("Column.Changes")})
            Try
                ColorSeries(resultsChart, New List(Of Color) From {SucceededColor, FailedColor, CancelledColor})
                ReverseCategories(resultsChart)
                UseWholeNumbers(resultsChart, tasks.Max(Function(task) task.Succeeded + task.Failed + task.Cancelled))
            Finally
                ReleaseCom(resultsChart)
            End Try
            Dim timeChart As Excel.ChartObject = AddSeriesChart(Sheet, categories, New List(Of KeyValuePair(Of String, String)) From {New KeyValuePair(Of String, String)(headers(10), String.Format("K{0}:K{1}", headerRow + 1, lastRow))},
                                                                String.Format("G{0}:N{1}", chartTop, chartTop + chartHeight),
                                                           New ChartOptions() With {.ChartType = Excel.XlChartType.xlBarClustered, .Title = Text("Chart.AverageTime"), .ShowLegend = False,
                                                                                    .ValueAxisTitle = Text("Column.AverageSeconds")})
            Try
                ColorSeries(timeChart, New List(Of Color) From {AccentColor})
                ShowDataLabels(timeChart, Excel.XlDataLabelsType.xlDataLabelsShowValue)
                ReverseCategories(timeChart)
                UseWholeNumbers(timeChart, CInt(Math.Ceiling(tasks.Max(Function(task) task.AverageDuration.TotalSeconds))))
            Finally
                ReleaseCom(timeChart)
            End Try
        End Sub

        Private Shared Sub WriteTimelineSheet(Sheet As Excel.Worksheet, Statistics As ChangeReportStatistics)
            WriteSheetTitle(Sheet, Text("Timeline.Description"), 12)
            Dim headerRow As Integer = 4
            Dim days As List(Of ChangeDayStatistics) = Statistics.Days
            Dim values(days.Count, 6) As Object
            Dim headers As String() = {Text("Column.Date"), Text("Column.Changes"), ChangeReportBuilder.GetStatusName(ImageOperationStatus.Succeeded),
                                       ChangeReportBuilder.GetStatusName(ImageOperationStatus.Failed), ChangeReportBuilder.GetStatusName(ImageOperationStatus.Cancelled),
                                       Text("Column.Items"), Text("Column.TimeMinutes")}
            For column As Integer = 0 To headers.Length - 1
                values(0, column) = headers(column)
            Next
            For idx As Integer = 0 To days.Count - 1
                Dim day As ChangeDayStatistics = days(idx)
                values(idx + 1, 0) = day.Day.ToOADate()
                values(idx + 1, 1) = day.Changes
                values(idx + 1, 2) = day.Succeeded
                values(idx + 1, 3) = day.Failed
                values(idx + 1, 4) = day.Cancelled
                values(idx + 1, 5) = day.Items
                values(idx + 1, 6) = Math.Round(day.Duration.TotalMinutes, 2)
            Next
            WriteTable(Sheet, headerRow, 1, values)
            Dim lastRow As Integer = headerRow + days.Count
            StyleRange(Sheet, "A:A", New CellStyle() With {.ColumnWidth = 14})
            StyleRange(Sheet, "B:G", New CellStyle() With {.ColumnWidth = 13, .HorizontalAlignment = Excel.XlHAlign.xlHAlignRight})
            If days.Count = 0 Then Exit Sub
            StyleRange(Sheet, String.Format("A{0}:A{1}", headerRow + 1, lastRow), New CellStyle() With {.NumberFormat = DateFormat, .HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft})
            StyleRange(Sheet, String.Format("G{0}:G{1}", headerRow + 1, lastRow), New CellStyle() With {.NumberFormat = "0.00"})

            Dim categories As String = String.Format("A{0}:A{1}", headerRow + 1, lastRow)
            Dim changesChart As Excel.ChartObject = AddSeriesChart(Sheet, categories, ResultSeries(headers, "C", "D", "E", headerRow + 1, lastRow), String.Format("I{0}:R{1}", headerRow, headerRow + 18),
                                                              New ChartOptions() With {.ChartType = Excel.XlChartType.xlColumnStacked, .Title = Text("Chart.ChangesPerDay"), .ValueAxisTitle = Text("Column.Changes")})
            Try
                ColorSeries(changesChart, New List(Of Color) From {SucceededColor, FailedColor, CancelledColor})
                UseWholeNumbers(changesChart, days.Max(Function(day) day.Succeeded + day.Failed + day.Cancelled))
            Finally
                ReleaseCom(changesChart)
            End Try
            Dim timeChart As Excel.ChartObject = AddSeriesChart(Sheet, categories, New List(Of KeyValuePair(Of String, String)) From {New KeyValuePair(Of String, String)(headers(6), String.Format("G{0}:G{1}", headerRow + 1, lastRow))},
                                                                String.Format("I{0}:R{1}", headerRow + 20, headerRow + 38),
                                                           New ChartOptions() With {.ChartType = Excel.XlChartType.xlLineMarkers, .Title = Text("Chart.TimePerDay"), .ShowLegend = False,
                                                                                    .ValueAxisTitle = Text("Column.TimeMinutes")})
            Try
                ColorSeries(timeChart, New List(Of Color) From {AccentColor}, True)
            Finally
                ReleaseCom(timeChart)
            End Try
        End Sub

        Private Const ChangesHeaderRow As Integer = 4

        Private Shared Sub WriteChangesSheet(Sheet As Excel.Worksheet, Statistics As ChangeReportStatistics)
            WriteSheetTitle(Sheet, Text("Changes.Description"), 14)
            Dim changes As List(Of ChangeHistoryEntry) = Statistics.Changes
            Dim values(changes.Count, 13) As Object
            Dim headers As String() = {Text("Column.Number"), Text("Column.Task"), Text("Column.Started"), Text("Column.Ended"), Text("Column.Duration"),
                                       Text("Column.Result"), Text("Column.ErrorCode"), Text("Column.Items"), Text("Column.ItemsSucceeded"), Text("Column.ItemsFailed"),
                                       Text("Column.ItemsSkipped"), Text("Column.Reverts"), Text("Column.Version"), Text("Column.RunId")}
            For column As Integer = 0 To headers.Length - 1
                values(0, column) = headers(column)
            Next
            Dim changeNumbers As Dictionary(Of String, Integer) = GetChangeNumbers(changes)
            For idx As Integer = 0 To changes.Count - 1
                Dim change As ChangeHistoryEntry = changes(idx)
                Dim itemStatuses As List(Of ImageOperationStatus) = change.Items.Select(Function(item) ChangeReportBuilder.GetItemStatus(item)).ToList()
                values(idx + 1, 0) = idx + 1
                values(idx + 1, 1) = change.OperationDisplayName
                values(idx + 1, 2) = ToOADate(change.Started)
                values(idx + 1, 3) = ToOADate(change.Ended)
                values(idx + 1, 4) = change.Duration.TotalDays
                values(idx + 1, 5) = ChangeReportBuilder.GetStatusName(change.Status)
                values(idx + 1, 6) = change.Record.Result.ErrorCode
                values(idx + 1, 7) = itemStatuses.Count
                values(idx + 1, 8) = itemStatuses.Where(Function(status) status = ImageOperationStatus.Succeeded).Count()
                values(idx + 1, 9) = itemStatuses.Where(Function(status) status = ImageOperationStatus.Failed OrElse status = ImageOperationStatus.Cancelled).Count()
                values(idx + 1, 10) = itemStatuses.Where(Function(status) status = ImageOperationStatus.Skipped).Count()
                values(idx + 1, 11) = DescribeRevertedChange(change, changes, changeNumbers)
                values(idx + 1, 12) = change.Record.Program.Version
                values(idx + 1, 13) = change.Record.Operation.RunId
            Next
            ' Error codes and versions are text
            StyleRange(Sheet, "G:G", New CellStyle() With {.NumberFormat = "@"})
            StyleRange(Sheet, "M:N", New CellStyle() With {.NumberFormat = "@"})
            WriteTable(Sheet, ChangesHeaderRow, 1, values)
            Dim lastRow As Integer = ChangesHeaderRow + changes.Count
            Dim tableAddress As String = String.Format("A{0}:N{1}", ChangesHeaderRow, lastRow)
            StyleRange(Sheet, "A:A", New CellStyle() With {.ColumnWidth = 6})
            StyleRange(Sheet, "B:B", New CellStyle() With {.ColumnWidth = 34})
            StyleRange(Sheet, "C:D", New CellStyle() With {.ColumnWidth = 20, .NumberFormat = DateTimeFormat})
            StyleRange(Sheet, "E:E", New CellStyle() With {.ColumnWidth = 12, .NumberFormat = DurationFormat})
            StyleRange(Sheet, "F:G", New CellStyle() With {.ColumnWidth = 14})
            StyleRange(Sheet, "H:K", New CellStyle() With {.ColumnWidth = 12})
            StyleRange(Sheet, "L:L", New CellStyle() With {.ColumnWidth = 40})
            StyleRange(Sheet, "M:M", New CellStyle() With {.ColumnWidth = 16})
            StyleRange(Sheet, "N:N", New CellStyle() With {.ColumnWidth = 38})
            If changes.Count = 0 Then Exit Sub
            MakeTable(Sheet, tableAddress, "Changes")
            HighlightResults(Sheet, String.Format("F{0}:F{1}", ChangesHeaderRow + 1, lastRow))
            AddDataBars(Sheet, String.Format("E{0}:E{1}", ChangesHeaderRow + 1, lastRow), AccentColor)
            AddDataBars(Sheet, String.Format("H{0}:H{1}", ChangesHeaderRow + 1, lastRow), SkippedColor)
        End Sub

        Private Const ItemsHeaderRow As Integer = 4

        Private Shared Sub WriteItemsSheet(Sheet As Excel.Worksheet, Statistics As ChangeReportStatistics)
            WriteSheetTitle(Sheet, Text("Items.Description"), 10)
            Dim rows As New List(Of Object())
            For changeIndex As Integer = 0 To Statistics.Changes.Count - 1
                Dim change As ChangeHistoryEntry = Statistics.Changes(changeIndex)
                Dim columnTitle As String = ChangeReportBuilder.GetItemColumnTitle(change.OperationName)
                For Each item As ChangeItem In change.Items
                    Dim started As DateTimeOffset = ParseTime(item.Started)
                    Dim ended As DateTimeOffset = ParseTime(item.Ended)
                    Dim processingTime As Object = Nothing
                    If started <> DateTimeOffset.MinValue AndAlso ended <> DateTimeOffset.MinValue AndAlso ended >= started Then processingTime = (ended - started).TotalDays
                    rows.Add(New Object() {changeIndex + 1, change.OperationDisplayName, columnTitle, item.Name,
                                           ChangeReportBuilder.GetStatusName(ChangeReportBuilder.GetItemStatus(item)), item.ErrorCode,
                                           ToOADate(started), ToOADate(ended), processingTime, ChangeReportBuilder.DescribeItemDetails(item)})
                Next
            Next
            Dim values(rows.Count, 9) As Object
            Dim headers As String() = {Text("Column.Change"), Text("Column.Task"), Text("Column.ItemType"), Text("Column.Item"), Text("Column.Result"),
                                       Text("Column.ErrorCode"), Text("Column.Started"), Text("Column.Ended"), Text("Column.ProcessingTime"), Text("Column.Details")}
            For column As Integer = 0 To headers.Length - 1
                values(0, column) = headers(column)
            Next
            For rowIndex As Integer = 0 To rows.Count - 1
                For column As Integer = 0 To 9
                    values(rowIndex + 1, column) = rows(rowIndex)(column)
                Next
            Next
            StyleRange(Sheet, "D:D", New CellStyle() With {.NumberFormat = "@"})
            StyleRange(Sheet, "F:F", New CellStyle() With {.NumberFormat = "@"})
            WriteTable(Sheet, ItemsHeaderRow, 1, values)
            Dim lastRow As Integer = ItemsHeaderRow + rows.Count
            StyleRange(Sheet, "A:A", New CellStyle() With {.ColumnWidth = 9})
            StyleRange(Sheet, "B:B", New CellStyle() With {.ColumnWidth = 30})
            StyleRange(Sheet, "C:C", New CellStyle() With {.ColumnWidth = 16})
            StyleRange(Sheet, "D:D", New CellStyle() With {.ColumnWidth = 56})
            StyleRange(Sheet, "E:F", New CellStyle() With {.ColumnWidth = 14})
            StyleRange(Sheet, "G:H", New CellStyle() With {.ColumnWidth = 20, .NumberFormat = DateTimeFormat})
            StyleRange(Sheet, "I:I", New CellStyle() With {.ColumnWidth = 14, .NumberFormat = DurationFormat})
            StyleRange(Sheet, "J:J", New CellStyle() With {.ColumnWidth = 90})
            If rows.Count = 0 Then Exit Sub
            MakeTable(Sheet, String.Format("A{0}:J{1}", ItemsHeaderRow, lastRow), "Items")
            HighlightResults(Sheet, String.Format("E{0}:E{1}", ItemsHeaderRow + 1, lastRow))
            AddDataBars(Sheet, String.Format("I{0}:I{1}", ItemsHeaderRow + 1, lastRow), AccentColor)
        End Sub

#End Region

#Region "Helpers"

        ''' <summary>
        ''' Adds a chart whose categories and series are given explicitly, so Excel does not have to guess which column holds what (it can take a
        ''' column of dates for a series)
        ''' </summary>
        ''' <param name="CategoriesAddress">The cells of the categories, without the header</param>
        ''' <param name="Series">The name and the values (without the header) of every series</param>
        Private Shared Function AddSeriesChart(Sheet As Excel.Worksheet, CategoriesAddress As String, Series As List(Of KeyValuePair(Of String, String)),
                                               PlacementAddress As String, Options As ChartOptions) As Excel.ChartObject
            Dim chartObject As Excel.ChartObject = AddChart(Sheet, Series(0).Value, PlacementAddress, Options)
            Dim chart As Excel.Chart = Nothing
            Dim firstSeries As Excel.Series = Nothing
            Dim categoriesRange As Excel.Range = Nothing
            Try
                chart = chartObject.Chart
                firstSeries = DirectCast(chart.SeriesCollection(1), Excel.Series)
                firstSeries.Name = Series(0).Key
                categoriesRange = Sheet.Range(CategoriesAddress)
                firstSeries.XValues = categoriesRange
            Finally
                ReleaseCom(categoriesRange)
                ReleaseCom(firstSeries)
                ReleaseCom(chart)
            End Try
            For idx As Integer = 1 To Series.Count - 1
                AddSeriesToChart(chartObject, Sheet, Series(idx).Key, Series(idx).Value, CategoriesAddress)
            Next
            Return chartObject
        End Function

        ''' <summary>
        ''' Gets the series of the succeeded, failed and cancelled columns of a table, named after their headers
        ''' </summary>
        Private Shared Function ResultSeries(Headers As String(), SucceededColumn As String, FailedColumn As String, CancelledColumn As String,
                                             FirstRow As Integer, LastRow As Integer) As List(Of KeyValuePair(Of String, String))
            Dim result As New List(Of KeyValuePair(Of String, String))
            For Each column As String In New String() {SucceededColumn, FailedColumn, CancelledColumn}
                Dim headerIndex As Integer = 0
                For idx As Integer = 0 To column.Length - 1
                    headerIndex = headerIndex * 26 + (Asc(column(idx)) - Asc("A"c) + 1)
                Next
                result.Add(New KeyValuePair(Of String, String)(Headers(headerIndex - 1), String.Format("{0}{1}:{0}{2}", column, FirstRow, LastRow)))
            Next
            Return result
        End Function

        Private Shared Function AddSheet(Sheets As Excel.Sheets, OwnedSheets As List(Of Excel.Worksheet), Name As String, UsedNames As HashSet(Of String)) As Excel.Worksheet
            Dim sheet As Excel.Worksheet = DirectCast(Sheets.Add(After:=OwnedSheets.Last()), Excel.Worksheet)
            OwnedSheets.Add(sheet)
            sheet.Name = GetSheetName(Name, UsedNames)
            Return sheet
        End Function

        ''' <summary>
        ''' Makes a valid sheet name: at most 31 characters, without the characters Excel does not allow, and not used by another sheet
        ''' </summary>
        Public Shared Function GetSheetName(Name As String, UsedNames As HashSet(Of String)) As String
            Dim cleaned As String = If(Name, "")
            For Each invalidChar As Char In New Char() {":"c, "\"c, "/"c, "?"c, "*"c, "["c, "]"c}
                cleaned = cleaned.Replace(invalidChar, " "c)
            Next
            cleaned = cleaned.Trim().Trim("'"c)
            If cleaned = "" Then cleaned = "Sheet"
            If cleaned.Length > 31 Then cleaned = cleaned.Substring(0, 31).Trim()
            Dim candidate As String = cleaned
            Dim suffix As Integer = 2
            Do While UsedNames.Contains(candidate)
                Dim suffixText As String = " (" & suffix & ")"
                candidate = cleaned.Substring(0, Math.Min(cleaned.Length, 31 - suffixText.Length)) & suffixText
                suffix += 1
            Loop
            UsedNames.Add(candidate)
            Return candidate
        End Function

        Private Shared Sub WriteSheetTitle(Sheet As Excel.Worksheet, Description As String, Columns As Integer)
            SetSpannedCell(Sheet, 1, 1, 2, 4, LocalizationService.ForSection("ChangeReport")("Title"), CellStyle.Title())
            SetSpannedCell(Sheet, 1, 5, 2, Math.Max(1, Columns - 4), Description, wrapText:=True, verticalAlignment:=Excel.XlVAlign.xlVAlignCenter,
                           style:=New CellStyle() With {.BackColor = Color.Gray, .FontColor = Color.White, .RowHeight = 22})
        End Sub

        Private Shared Function SectionHeadingStyle() As CellStyle
            Return New CellStyle() With {.Bold = True, .FontSize = 12}
        End Function

        ''' <summary>
        ''' Writes label and value pairs in columns B and C
        ''' </summary>
        ''' <returns>The first row after them</returns>
        Private Shared Function WriteLabelValues(Sheet As Excel.Worksheet, Row As Integer, Values As List(Of KeyValuePair(Of String, Object))) As Integer
            If Values.Count = 0 Then Return Row
            Dim cells(Values.Count - 1, 1) As Object
            For idx As Integer = 0 To Values.Count - 1
                cells(idx, 0) = Values(idx).Key
                cells(idx, 1) = If(Values(idx).Value, "")
            Next
            SetRangeValues(Sheet, "B" & Row, cells, style:=CellStyle.Bordered())
            StyleRange(Sheet, String.Format("B{0}:B{1}", Row, Row + Values.Count - 1), New CellStyle() With {.Bold = True, .BackColor = Color.FromArgb(242, 242, 242)})
            Return Row + Values.Count
        End Function

        ''' <summary>
        ''' Writes a table whose first row is the header
        ''' </summary>
        Private Shared Sub WriteTable(Sheet As Excel.Worksheet, TopRow As Integer, LeftColumn As Integer, Values As Object(,))
            SetRangeValues(Sheet, ToAddress(TopRow, LeftColumn), Values, style:=CellStyle.Bordered())
            Dim columns As Integer = Values.GetLength(1)
            StyleRange(Sheet, ToAddress(TopRow, LeftColumn) & ":" & ToAddress(TopRow, LeftColumn + columns - 1),
                       New CellStyle() With {.Bold = True, .BackColor = Color.Black, .FontColor = Color.White, .WrapText = True, .RowHeight = 30,
                                             .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter, .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter,
                                             .BorderStyle = Excel.XlLineStyle.xlContinuous})
        End Sub

        ''' <summary>
        ''' Turns a range into an Excel table, with filters and banded rows
        ''' </summary>
        Private Shared Sub MakeTable(Sheet As Excel.Worksheet, Address As String, Name As String)
            Dim target As Excel.Range = Nothing
            Dim listObjects As Excel.ListObjects = Nothing
            Dim table As Excel.ListObject = Nothing
            Try
                target = Sheet.Range(Address)
                listObjects = Sheet.ListObjects
                table = listObjects.Add(Excel.XlListObjectSourceType.xlSrcRange, target, Type.Missing, Excel.XlYesNoGuess.xlYes)
                table.Name = Name
                table.TableStyle = "TableStyleMedium2"
            Catch ex As COMException
                ' OpenDocument and old versions of Excel may not support every table feature. The data is still there
                DynaLog.LogMessage("Could not turn " & Address & " into a table. Error code: " & Hex(ex.ErrorCode))
            Finally
                ReleaseCom(table)
                ReleaseCom(listObjects)
                ReleaseCom(target)
            End Try
        End Sub

        ''' <summary>
        ''' Colors the cells of a result column: failed and cancelled results stand out
        ''' </summary>
        Private Shared Sub HighlightResults(Sheet As Excel.Worksheet, Address As String)
            AddTextHighlight(Sheet, Address, ChangeReportBuilder.GetStatusName(ImageOperationStatus.Failed), Color.FromArgb(255, 205, 210), Color.FromArgb(183, 28, 28))
            AddTextHighlight(Sheet, Address, ChangeReportBuilder.GetStatusName(ImageOperationStatus.Cancelled), Color.FromArgb(224, 224, 224), Color.FromArgb(66, 66, 66))
            AddTextHighlight(Sheet, Address, ChangeReportBuilder.GetStatusName(ImageOperationStatus.Skipped), Color.FromArgb(255, 243, 196), Color.FromArgb(130, 100, 0))
            AddTextHighlight(Sheet, Address, ChangeReportBuilder.GetStatusName(ImageOperationStatus.Succeeded), Color.FromArgb(200, 230, 201), Color.FromArgb(27, 94, 32))
        End Sub

        Private Shared Sub AddTextHighlight(Sheet As Excel.Worksheet, Address As String, Value As String, BackColor As Color, ForeColor As Color)
            Dim target As Excel.Range = Nothing
            Dim conditions As Excel.FormatConditions = Nothing
            Dim condition As Excel.FormatCondition = Nothing
            Dim interior As Excel.Interior = Nothing
            Dim font As Excel.Font = Nothing
            Try
                target = Sheet.Range(Address)
                conditions = target.FormatConditions
                condition = DirectCast(conditions.Add(Excel.XlFormatConditionType.xlCellValue, Excel.XlFormatConditionOperator.xlEqual,
                                                      "=""" & Value.Replace("""", """""") & """"), Excel.FormatCondition)
                interior = condition.Interior
                interior.Color = ColorTranslator.ToOle(BackColor)
                font = condition.Font
                font.Color = ColorTranslator.ToOle(ForeColor)
                font.Bold = True
            Catch ex As COMException
                DynaLog.LogMessage("Could not highlight " & Address & ". Error code: " & Hex(ex.ErrorCode))
            Finally
                ReleaseCom(font)
                ReleaseCom(interior)
                ReleaseCom(condition)
                ReleaseCom(conditions)
                ReleaseCom(target)
            End Try
        End Sub

        ''' <summary>
        ''' Adds data bars to a range of numbers
        ''' </summary>
        Private Shared Sub AddDataBars(Sheet As Excel.Worksheet, Address As String, BarColor As Color)
            Dim target As Excel.Range = Nothing
            Dim conditions As Excel.FormatConditions = Nothing
            Dim dataBar As Excel.Databar = Nothing
            Dim barFormat As Excel.FormatColor = Nothing
            Try
                target = Sheet.Range(Address)
                conditions = target.FormatConditions
                dataBar = DirectCast(conditions.AddDatabar(), Excel.Databar)
                barFormat = DirectCast(dataBar.BarColor, Excel.FormatColor)
                barFormat.Color = ColorTranslator.ToOle(BarColor)
            Catch ex As COMException
                DynaLog.LogMessage("Could not add data bars to " & Address & ". Error code: " & Hex(ex.ErrorCode))
            Finally
                ReleaseCom(barFormat)
                ReleaseCom(dataBar)
                ReleaseCom(conditions)
                ReleaseCom(target)
            End Try
        End Sub

        ''' <summary>
        ''' Gives the series of a chart the specified colors, in order
        ''' </summary>
        ''' <param name="LineChart">Whether the chart draws lines, whose line (not fill) is colored</param>
        Private Shared Sub ColorSeries(ChartObject As Excel.ChartObject, Colors As List(Of Color), Optional LineChart As Boolean = False)
            If ChartObject Is Nothing Then Exit Sub
            Dim chart As Excel.Chart = Nothing
            Try
                chart = ChartObject.Chart
                Dim seriesCollection As Excel.SeriesCollection = DirectCast(chart.SeriesCollection(), Excel.SeriesCollection)
                Try
                    For idx As Integer = 1 To Math.Min(seriesCollection.Count, Colors.Count)
                        Dim series As Excel.Series = seriesCollection.Item(idx)
                        Try
                            ' Interior and Border are used rather than Format, which needs the Office core assembly
                            If LineChart Then
                                Dim border As Excel.Border = series.Border
                                Try
                                    border.Color = ColorTranslator.ToOle(Colors(idx - 1))
                                Finally
                                    ReleaseCom(border)
                                End Try
                                series.MarkerBackgroundColor = ColorTranslator.ToOle(Colors(idx - 1))
                                series.MarkerForegroundColor = ColorTranslator.ToOle(Colors(idx - 1))
                            Else
                                Dim interior As Excel.Interior = series.Interior
                                Try
                                    interior.Color = ColorTranslator.ToOle(Colors(idx - 1))
                                Finally
                                    ReleaseCom(interior)
                                End Try
                            End If
                        Finally
                            ReleaseCom(series)
                        End Try
                    Next
                Finally
                    ReleaseCom(seriesCollection)
                End Try
            Catch ex As COMException
                DynaLog.LogMessage("Could not color the chart. Error code: " & Hex(ex.ErrorCode))
            Finally
                ReleaseCom(chart)
            End Try
        End Sub

        ''' <summary>
        ''' Gives the points of the first series of a chart (the slices of a pie) the specified colors, in order
        ''' </summary>
        Private Shared Sub ColorPoints(ChartObject As Excel.ChartObject, Colors As List(Of Color))
            If ChartObject Is Nothing Then Exit Sub
            Dim chart As Excel.Chart = Nothing
            Dim series As Excel.Series = Nothing
            Try
                chart = ChartObject.Chart
                series = DirectCast(chart.SeriesCollection(1), Excel.Series)
                For idx As Integer = 1 To Colors.Count
                    Dim point As Excel.Point = DirectCast(series.Points(idx), Excel.Point)
                    Dim interior As Excel.Interior = Nothing
                    Try
                        interior = point.Interior
                        interior.Color = ColorTranslator.ToOle(Colors(idx - 1))
                    Finally
                        ReleaseCom(interior)
                        ReleaseCom(point)
                    End Try
                Next
            Catch ex As COMException
                DynaLog.LogMessage("Could not color the chart. Error code: " & Hex(ex.ErrorCode))
            Finally
                ReleaseCom(series)
                ReleaseCom(chart)
            End Try
        End Sub

        Private Shared Sub ShowDataLabels(ChartObject As Excel.ChartObject, LabelType As Excel.XlDataLabelsType)
            If ChartObject Is Nothing Then Exit Sub
            Dim chart As Excel.Chart = Nothing
            Try
                chart = ChartObject.Chart
                chart.ApplyDataLabels(LabelType)
            Catch ex As COMException
                DynaLog.LogMessage("Could not add data labels to the chart. Error code: " & Hex(ex.ErrorCode))
            Finally
                ReleaseCom(chart)
            End Try
        End Sub

        ''' <summary>
        ''' Shows the categories of a bar chart from top to bottom, in the order of the table
        ''' </summary>
        Private Shared Sub ReverseCategories(ChartObject As Excel.ChartObject)
            If ChartObject Is Nothing Then Exit Sub
            Dim chart As Excel.Chart = Nothing
            Dim axis As Excel.Axis = Nothing
            Try
                chart = ChartObject.Chart
                axis = DirectCast(chart.Axes(Excel.XlAxisType.xlCategory), Excel.Axis)
                axis.ReversePlotOrder = True
                ' Keep the value axis at the bottom, where it is without reversing
                axis.Crosses = Excel.XlAxisCrosses.xlAxisCrossesMaximum
            Catch ex As COMException
                DynaLog.LogMessage("Could not reverse the categories of the chart. Error code: " & Hex(ex.ErrorCode))
            Finally
                ReleaseCom(axis)
                ReleaseCom(chart)
            End Try
        End Sub

        ''' <summary>
        ''' Makes the value axis of a chart of counts show whole numbers only
        ''' </summary>
        ''' <param name="MaxValue">The largest value the chart shows (for stacked charts, the largest total)</param>
        Private Shared Sub UseWholeNumbers(ChartObject As Excel.ChartObject, MaxValue As Integer)
            If ChartObject Is Nothing Then Exit Sub
            Dim chart As Excel.Chart = Nothing
            Dim axis As Excel.Axis = Nothing
            Dim tickLabels As Excel.TickLabels = Nothing
            Try
                chart = ChartObject.Chart
                axis = DirectCast(chart.Axes(Excel.XlAxisType.xlValue), Excel.Axis)
                axis.MinimumScale = 0
                ' About ten gridlines at most
                axis.MajorUnit = Math.Max(1, CInt(Math.Ceiling(MaxValue / 10.0)))
                tickLabels = axis.TickLabels
                tickLabels.NumberFormat = "0"
            Catch ex As COMException
                DynaLog.LogMessage("Could not set the scale of the chart. Error code: " & Hex(ex.ErrorCode))
            Finally
                ReleaseCom(tickLabels)
                ReleaseCom(axis)
                ReleaseCom(chart)
            End Try
        End Sub

        ''' <summary>
        ''' Keeps the rows above and including the header row visible when scrolling
        ''' </summary>
        Private Shared Sub FreezeRows(Workbook As Excel.Workbook, Sheet As Excel.Worksheet, HeaderRow As Integer)
            Dim windows As Excel.Windows = Nothing
            Dim window As Excel.Window = Nothing
            Try
                Sheet.Activate()
                windows = Workbook.Windows
                window = windows.Item(1)
                window.FreezePanes = False
                window.SplitColumn = 0
                window.SplitRow = HeaderRow
                window.FreezePanes = True
            Catch ex As COMException
                DynaLog.LogMessage("Could not freeze the header of the sheet. Error code: " & Hex(ex.ErrorCode))
            Finally
                ReleaseCom(window)
                ReleaseCom(windows)
            End Try
        End Sub

        ''' <summary>
        ''' Numbers the changes by file, so a change that reverted another one can refer to it by number
        ''' </summary>
        Private Shared Function GetChangeNumbers(Changes As List(Of ChangeHistoryEntry)) As Dictionary(Of String, Integer)
            Dim numbers As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
            For idx As Integer = 0 To Changes.Count - 1
                Dim fileName As String = IO.Path.GetFileName(Changes(idx).FilePath)
                If Not String.IsNullOrEmpty(fileName) AndAlso Not numbers.ContainsKey(fileName) Then numbers.Add(fileName, idx + 1)
            Next
            Return numbers
        End Function

        ''' <summary>
        ''' Describes the change a change reverted: its number and name when it is in the report, or its file name otherwise
        ''' </summary>
        Private Shared Function DescribeRevertedChange(Change As ChangeHistoryEntry, Changes As List(Of ChangeHistoryEntry), ChangeNumbers As Dictionary(Of String, Integer)) As String
            Dim reverted As String = Change.Record.Operation.Reverts
            If String.IsNullOrEmpty(reverted) Then Return ""
            Dim number As Integer
            If ChangeNumbers.TryGetValue(IO.Path.GetFileName(reverted), number) Then
                Return String.Format(Text("Reverts.Number"), number, Changes(number - 1).OperationDisplayName)
            End If
            Return reverted
        End Function

        Private Shared Function ToOADate(Time As DateTimeOffset) As Object
            If Time = DateTimeOffset.MinValue Then Return Nothing
            Return Time.LocalDateTime.ToOADate()
        End Function

        Private Shared Function ParseTime(Value As String) As DateTimeOffset
            Dim time As DateTimeOffset
            If Not String.IsNullOrEmpty(Value) AndAlso DateTimeOffset.TryParse(Value, Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, time) Then Return time
            Return DateTimeOffset.MinValue
        End Function

#End Region

    End Class

End Namespace
