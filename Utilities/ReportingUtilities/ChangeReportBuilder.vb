Imports System.Globalization
Imports System.Text
Imports Markdig
Imports Microsoft.Dism
Imports Microsoft.VisualBasic.ControlChars
Imports DISMTools.Elements.Contemporaneus.ImageOperations

Namespace Utilities.ReportingUtilities

    ''' <summary>
    ''' Creates operation reports from the image change history: Markdown that Markdig turns into an HTML page
    ''' </summary>
    ''' <remarks>
    ''' Every text comes from the language files:
    ''' - [ChangeReport]: the texts of the report
    ''' - [ChangeReport.Options]: the labels of the options, with ClassName.OptionKey as the key. Options without a label get one made from their key
    ''' - [ChangeReport.Values]: the names of the values of options that are numbers, with ClassName.OptionKey.Value as the key
    ''' - [ChangeReport.ItemColumns]: the title of the item column of operations that process items, with the class name as the key
    ''' - [ChangeReport.ItemDetails]: the labels of the details recorded about each item, with the detail key as the key (see ImageOperation.AddItemDetail)
    ''' Reports describe one or more changes of the same image. This class does not touch any form, so it can run in the background.
    ''' </remarks>
    Public NotInheritable Class ChangeReportBuilder

        Private Const ReportSection As String = "ChangeReport"
        Private Const OptionsSection As String = "ChangeReport.Options"
        Private Const ValuesSection As String = "ChangeReport.Values"
        Private Const ItemColumnsSection As String = "ChangeReport.ItemColumns"
        Private Const ItemDetailsSection As String = "ChangeReport.ItemDetails"

        ''' <summary>
        ''' Options that are only used internally or for logging, and say nothing useful in a report (ClassName.OptionKey)
        ''' </summary>
        Private Shared ReadOnly HiddenOptions As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
            "CommitImageIO.ImageFile", "CommitImageIO.FfuMountDiskPath", "CommitImageIO.ImageName", "CommitImageIO.ImageDescription",
            "RemoveDriversIO.AllDrivers", "RemoveProvisionedAppxPackagesIO.DisplayNames", "SetKeyboardLayeredDriverIO.CurrentDriverType"
        }

        ''' <summary>
        ''' List options that are shown even when the change lists its items. Other list options repeat the items, so they are only shown when the change has no items
        ''' </summary>
        Private Shared ReadOnly ListOptionsAlwaysShown As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
            "EnableFeaturesIO.FeaturesRequiringSource", "AddDriversIO.RecursiveFolders"
        }

        Private Sub New()
        End Sub

#Region "HTML"

        ''' <summary>
        ''' Creates the HTML report of a change
        ''' </summary>
        Public Shared Function BuildHtml(Change As ChangeHistoryEntry) As String
            Return BuildHtml(New ChangeHistoryEntry() {Change})
        End Function

        ''' <summary>
        ''' Creates the HTML report of changes made to an image
        ''' </summary>
        ''' <param name="Changes">The changes, in the order they are shown. They should belong to the same image</param>
        ''' <returns>A complete HTML page</returns>
        Public Shared Function BuildHtml(Changes As IEnumerable(Of ChangeHistoryEntry)) As String
            Dim pipeline As MarkdownPipeline = New MarkdownPipelineBuilder().UseAdvancedExtensions().Build()
            Dim body As String = Markdown.ToHtml(BuildMarkdown(Changes), pipeline)
            Return "<!DOCTYPE html>" & CrLf &
                   "<html>" & CrLf &
                   "    <head>" & CrLf &
                   "        <meta charset=" & Quote & "utf-8" & Quote & ">" & CrLf &
                   "        <meta http-equiv=" & Quote & "X-UA-Compatible" & Quote & " content=" & Quote & "IE=edge" & Quote & ">" & CrLf &
                   "        <title>" & System.Net.WebUtility.HtmlEncode(Text("Title")) & "</title>" & CrLf &
                   "        <style>" & CrLf &
                   Stylesheet &
                   "        </style>" & CrLf &
                   "    </head>" & CrLf &
                   "    <body>" & CrLf &
                   body & CrLf &
                   "    </body>" & CrLf &
                   "</html>" & CrLf
        End Function

        Private Const Stylesheet As String =
            "            body { font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; background-color: #FCFBFF; color: black; margin: 0 24px 24px 24px; }" & CrLf &
            "            table { border-collapse: collapse; margin: 0 auto 12px auto; width: 90%; }" & CrLf &
            "            table th { padding: 4px 8px; border-bottom: 1px solid #222; text-align: left; }" & CrLf &
            "            table td { padding: 4px 8px; border-bottom: 1px solid #CCC; word-break: break-all; }" & CrLf &
            "            code { font-family: Inconsolata, 'Cascadia Code', Consolas, 'Courier New'; }" & CrLf &
            "            .success_rate_container { background-color: lightgreen; margin: 8px; padding: 1px 12px 12px 12px; }" & CrLf &
            "            .success_rate_container.partial { background-color: khaki; }" & CrLf &
            "            .success_rate_container.none { background-color: lightcoral; }" & CrLf &
            "            .success_rate_container progress { width: 100%; }" & CrLf &
            "            .status_failed, .status_cancelled { color: #B00020; font-weight: bold; }" & CrLf

#End Region

#Region "Markdown"

        ''' <summary>
        ''' Creates the Markdown report of changes made to an image
        ''' </summary>
        ''' <param name="Changes">The changes, in the order they are shown. They should belong to the same image</param>
        ''' <remarks>Blocks (headers, paragraphs, lists, tables, links) are made with MarkdownHelper. The text in them is escaped first</remarks>
        Public Shared Function BuildMarkdown(Changes As IEnumerable(Of ChangeHistoryEntry)) As String
            Dim changeList As List(Of ChangeHistoryEntry) = If(Changes, New ChangeHistoryEntry() {}).Where(Function(change) change IsNot Nothing AndAlso change.Record IsNot Nothing).ToList()
            Dim md As New StringBuilder()
            ' Anchor for the "Go to top" links (raw HTML, which Markdig keeps)
            md.AppendLine("<a name=" & Quote & "top" & Quote & "></a>")
            md.AppendLine()
            md.Append(MarkdownHelper.GetHeader(Escape(Text("Title")), MarkdownHelper.HeaderSize.Header1))
            md.Append(MarkdownHelper.GetParagraph(Escape(Text("Introduction"))))
            If changeList.Count = 0 Then
                md.Append(MarkdownHelper.GetParagraph(Escape(Text("NoChanges"))))
                Return md.ToString()
            End If

            AppendDetails(md, changeList)

            md.AppendLine()
            md.Append(MarkdownHelper.GetHeader(Escape(Text("TasksPerformed.Heading")), MarkdownHelper.HeaderSize.Header2))
            md.Append(MarkdownHelper.GetParagraph(Escape(Text("TasksPerformed.Description"))))
            For Each change As ChangeHistoryEntry In changeList
                AppendTask(md, change)
                If changeList.Count > 1 Then md.Append(MarkdownHelper.GetParagraph(MarkdownHelper.GetLink("#top", Escape(Text("GoToTop")))))
            Next
            Return md.ToString()
        End Function

        ''' <summary>
        ''' Writes the details of the operation: when it ran, the image, and the program
        ''' </summary>
        Private Shared Sub AppendDetails(md As StringBuilder, Changes As List(Of ChangeHistoryEntry))
            Dim first As ChangeHistoryEntry = Changes.First()
            Dim started As DateTimeOffset = Changes.Select(Function(change) change.Started).Where(Function(time) time <> DateTimeOffset.MinValue).DefaultIfEmpty(first.Started).Min()
            Dim ended As DateTimeOffset = Changes.Select(Function(change) change.Ended).Where(Function(time) time <> DateTimeOffset.MinValue).DefaultIfEmpty(first.Ended).Max()
            Dim image As ChangeImageInfo = first.Record.Image

            Dim imageDetails As New List(Of String) From {
                Format("Image.File", Emphasis(image.ImageFile)),
                Format("Image.MountDir", Emphasis(image.MountDir), Strong(image.Index.ToString(GetLanguageCulture()))),
                Format("Image.Version", Strong(image.Version)),
                Format("Image.Name", Emphasis(image.Name)),
                Format("Image.Description", Emphasis(image.Description)),
                Format("Image.Edition", Emphasis(image.Edition)),
                Format("Image.Architecture", Emphasis(image.Architecture))
            }
            Dim details As New List(Of String) From {
                Format("Details.Time", Strong(FormatTime(started)), Strong(FormatTime(ended)), Strong(FormatDuration(ended - started))),
                NestedList(Escape(Text("Details.Image")), imageDetails)
            }
            ' Changes made with different versions of the program list every version
            Dim programs As List(Of ChangeProgramInfo) = Changes.Select(Function(change) change.Record.Program).
                                                             GroupBy(Function(program) program.Version & "|" & program.CodeName).
                                                             Select(Function(group) group.First()).ToList()
            For Each program As ChangeProgramInfo In programs
                details.Add(Format("Details.Program", Strong(program.Version), Escape(program.CodeName)))
            Next
            For Each dismVersion As String In Changes.Select(Function(change) change.Record.Program.DismVersion).Where(Function(version) Not String.IsNullOrEmpty(version)).Distinct()
                details.Add(Format("Details.Dism", Strong(dismVersion)))
            Next

            md.AppendLine()
            md.Append(MarkdownHelper.GetHeader(Escape(Text("Details.Heading")), MarkdownHelper.HeaderSize.Header2))
            md.AppendLine()
            md.Append(MarkdownHelper.GetListItems(details))
        End Sub

        ''' <summary>
        ''' Writes a task: its options, its result and its items
        ''' </summary>
        Private Shared Sub AppendTask(md As StringBuilder, Change As ChangeHistoryEntry)
            Dim className As String = Change.OperationName
            md.AppendLine()
            md.Append(MarkdownHelper.GetHeader(Escape(Change.OperationDisplayName), MarkdownHelper.HeaderSize.Header3))
            md.Append(MarkdownHelper.GetParagraph(Format("Task.Time", Strong(FormatTime(Change.Started)), Strong(FormatTime(Change.Ended)))))
            AppendRevertedChange(md, Change)

            ' Options
            md.Append(MarkdownHelper.GetParagraph(Escape(Text("Task.Options"))))
            Dim optionItems As List(Of String) = GetOptionItems(Change)
            If optionItems.Count = 0 Then
                md.Append(MarkdownHelper.GetParagraph(Escape(Text("Task.NoOptions"))))
            Else
                md.AppendLine()
                md.Append(MarkdownHelper.GetListItems(optionItems))
            End If

            ' Result
            md.Append(MarkdownHelper.GetParagraph(Escape(Text("Task.Result"))))
            Dim resultItems As New List(Of String) From {
                Format("Result.Status", StatusText(Change.Status)),
                Format("Result.ErrorCode", Code(Change.Record.Result.ErrorCode))
            }
            If Not String.IsNullOrEmpty(Change.Record.Exception) Then resultItems.Add(Format("Result.Exception", Emphasis(Change.Record.Exception)))

            If Not Change.HasItems Then
                md.AppendLine()
                md.Append(MarkdownHelper.GetListItems(resultItems))
                Exit Sub
            End If

            Dim items As List(Of ChangeItem) = Change.Items
            Dim succeeded As Integer = items.Where(Function(item) item.Succeeded).Count()
            Dim skipped As Integer = items.Where(Function(item) ParseStatus(item) = ImageOperationStatus.Skipped).Count()
            Dim failed As Integer = items.Count - succeeded - skipped
            resultItems.Add(Format("Items.Total", Strong(items.Count.ToString(GetLanguageCulture()))))
            resultItems.Add(Format("Items.Succeeded", Strong(succeeded.ToString(GetLanguageCulture()))))
            resultItems.Add(Format("Items.Failed", Strong(failed.ToString(GetLanguageCulture()))))
            If skipped > 0 Then resultItems.Add(Format("Items.Skipped", Strong(skipped.ToString(GetLanguageCulture()))))
            md.AppendLine()
            md.Append(MarkdownHelper.GetListItems(resultItems))
            md.AppendLine()

            ' Success rate, as raw HTML (Markdig keeps it). MarkdownHelper has no equivalent
            Dim rate As Integer = CInt(Math.Round(succeeded * 100.0 / items.Count))
            Dim rateClass As String = If(succeeded = items.Count, "", If(succeeded = 0, " none", " partial"))
            md.AppendLine("<div class=" & Quote & "success_rate_container" & rateClass & Quote & ">")
            md.AppendLine("<p>" & System.Net.WebUtility.HtmlEncode(Text("Items.SuccessRate")) & " <strong>" & rate.ToString(GetLanguageCulture()) & "%</strong></p>")
            md.AppendLine("<progress value=" & Quote & succeeded & Quote & " max=" & Quote & items.Count & Quote & ">" & rate & "%</progress>")
            md.AppendLine("</div>")

            ' Items
            md.Append(MarkdownHelper.GetParagraph(Escape(Text("Items.Heading"))))
            md.Append(MarkdownHelper.GetTableHeader(New List(Of String) From {Escape(ItemColumnTitle(className)), Escape(Text("Items.ResultColumn")), Escape(Text("Items.ErrorCodeColumn"))}))
            For Each item As ChangeItem In items
                md.Append(MarkdownHelper.GetTableRow(New List(Of String) From {Emphasis(item.Name), StatusText(ParseStatus(item)), Code(item.ErrorCode)}))
            Next

            ' A section per item, with everything that was recorded about it
            ' Only items with extended properties get a section; the table already shows their result and error code
            Dim itemSections As New StringBuilder()
            For itemIndex As Integer = 0 To items.Count - 1
                AppendItemDetails(itemSections, items(itemIndex), itemIndex + 1)
            Next
            If itemSections.Length > 0 Then
                md.Append(MarkdownHelper.GetParagraph(Escape(Text("Items.DetailsHeading"))))
                md.Append(itemSections.ToString())
            End If
        End Sub

        ''' <summary>
        ''' Says which change a task reverted, when it reverted one
        ''' </summary>
        Private Shared Sub AppendRevertedChange(md As StringBuilder, Change As ChangeHistoryEntry)
            Dim revertedFile As String = Change.Record.Operation.Reverts
            If String.IsNullOrEmpty(revertedFile) Then Exit Sub
            Dim revertedChange As ChangeHistoryEntry = Nothing
            Try
                Dim revertedPath As String = IO.Path.Combine(IO.Path.GetDirectoryName(Change.FilePath), IO.Path.GetFileName(revertedFile))
                If IO.File.Exists(revertedPath) Then revertedChange = ChangeHistoryReader.ReadChangeFile(revertedPath, Change.ImageGuid)
            Catch ex As Exception
                revertedChange = Nothing
            End Try
            If revertedChange Is Nothing Then
                md.Append(MarkdownHelper.GetParagraph(Format("Task.RevertsUnknown", Code(revertedFile))))
            Else
                md.Append(MarkdownHelper.GetParagraph(Format("Task.Reverts", Strong(Escape(revertedChange.OperationDisplayName)), Strong(FormatTime(revertedChange.Ended)))))
            End If
        End Sub

        ''' <summary>
        ''' Writes the section of an item with its extended properties: when it was processed, and the details the operation
        ''' recorded about it. The result and error code are not repeated, as the item table shows them
        ''' </summary>
        ''' <remarks>Writes nothing when the item has no extended properties</remarks>
        Private Shared Sub AppendItemDetails(md As StringBuilder, Item As ChangeItem, ItemNumber As Integer)
            Dim itemTitle As String = ItemNumber.ToString(GetLanguageCulture()) & "\. " & Escape(If(String.IsNullOrEmpty(Item.Name), Text("Value.None"), Item.Name))
            Dim lines As New List(Of String)
            Dim started As DateTimeOffset = ParseTime(Item.Started)
            Dim ended As DateTimeOffset = ParseTime(Item.Ended)
            If started <> DateTimeOffset.MinValue AndAlso ended <> DateTimeOffset.MinValue Then
                lines.Add(Format("Item.Time", Strong(FormatTime(started)), Strong(FormatTime(ended)), Strong(FormatDuration(ended - started))))
            End If
            If Item.Details IsNot Nothing Then
                For Each detail As ChangeValue In Item.Details
                    Dim label As String = Escape(DetailLabel(detail.Key))
                    If detail.Value IsNot Nothing Then
                        lines.Add(label & " " & Strong(DetailValue(detail)))
                    ElseIf detail.Items IsNot Nothing AndAlso detail.Items.Count > 0 Then
                        lines.Add(NestedList(label, detail.Items.Select(Function(listItem) Emphasis(DescribeItem(listItem))).ToList()))
                    ElseIf detail.Properties IsNot Nothing AndAlso detail.Properties.Count > 0 Then
                        lines.Add(NestedList(label, detail.Properties.Select(Function(detailProperty) Escape(detailProperty.Name) & ": " & Emphasis(detailProperty.Value)).ToList()))
                    End If
                Next
            End If
            ' The processing time alone is not worth a section
            If Item.Details Is Nothing OrElse Item.Details.Count = 0 Then Exit Sub
            md.AppendLine()
            md.Append(MarkdownHelper.GetHeader(itemTitle, MarkdownHelper.HeaderSize.Header4))
            md.AppendLine()
            md.Append(MarkdownHelper.GetListItems(lines))
        End Sub

        ''' <summary>
        ''' Makes a list item with a list inside it, for MarkdownHelper.GetListItems: the label, then the items indented under it
        ''' </summary>
        Private Shared Function NestedList(Label As String, Items As List(Of String)) As String
            Dim innerList As String = MarkdownHelper.GetListItems(Items).TrimEnd(CR, LF)
            If innerList = "" Then Return Label
            Return Label & CrLf & "    " & innerList.Replace(CrLf, CrLf & "    ")
        End Function

        ''' <summary>
        ''' Gets the name of a status in the language of the program, as plain text
        ''' </summary>
        Public Shared Function GetStatusName(Status As ImageOperationStatus) As String
            Return Text("Status." & Status.ToString())
        End Function

        ''' <summary>
        ''' Gets the title of the item column of an operation in the language of the program, such as Package file or Feature
        ''' </summary>
        Public Shared Function GetItemColumnTitle(ClassName As String) As String
            Return ItemColumnTitle(ClassName)
        End Function

        ''' <summary>
        ''' Gets the status of an item of a change
        ''' </summary>
        Public Shared Function GetItemStatus(Item As ChangeItem) As ImageOperationStatus
            Return ParseStatus(Item)
        End Function

        ''' <summary>
        ''' Describes the details recorded about an item as plain text, translated like in the report: one "label value" per detail, separated by the separator
        ''' </summary>
        Public Shared Function DescribeItemDetails(Item As ChangeItem, Optional Separator As String = "; ") As String
            If Item Is Nothing OrElse Item.Details Is Nothing Then Return ""
            Dim parts As New List(Of String)
            For Each detail As ChangeValue In Item.Details
                Dim label As String = DetailLabel(detail.Key)
                If detail.Value IsNot Nothing Then
                    parts.Add(label & " " & DetailValue(detail))
                ElseIf detail.Items IsNot Nothing AndAlso detail.Items.Count > 0 Then
                    parts.Add(label & " " & String.Join(", ", detail.Items.Select(Function(listItem) DescribeItem(listItem)).ToArray()))
                ElseIf detail.Properties IsNot Nothing AndAlso detail.Properties.Count > 0 Then
                    parts.Add(label & " " & String.Join(", ", detail.Properties.Select(Function(detailProperty) detailProperty.Name & ": " & detailProperty.Value).ToArray()))
                End If
            Next
            Return String.Join(Separator, parts.ToArray())
        End Function

        Private Shared Function DetailLabel(Key As String) As String
            If LocalizationService.HasItem(ItemDetailsSection, Key) Then Return LocalizationService.ForSection(ItemDetailsSection)(Key)
            Return ImageOperationNames.Humanize(Key) & ":"
        End Function

        ''' <summary>
        ''' Gets the text of an item detail. Details are recorded without translating them (DISM states are recorded by name), so they are translated here
        ''' </summary>
        Private Shared Function DetailValue(Detail As ChangeValue) As String
            Dim value As String = Detail.Value
            If String.IsNullOrEmpty(value) Then Return Text("Value.None")
            Dim translated As String = Nothing
            Try
                Select Case Detail.Type
                    Case "Boolean"
                        Dim booleanValue As Boolean
                        If Boolean.TryParse(value, booleanValue) Then Return If(booleanValue, Text("Value.Yes"), Text("Value.No"))
                    Case "DismPackageFeatureState"
                        Dim state As DismPackageFeatureState
                        If [Enum].TryParse(value, state) Then
                            ' Features and capabilities have their own wording for states
                            If String.Equals(Detail.Key, "PackageState", StringComparison.OrdinalIgnoreCase) Then
                                translated = Casters.CastDismPackageState(state, True)
                            Else
                                translated = Casters.CastDismFeatureState(state, True)
                            End If
                        End If
                    Case "DismReleaseType"
                        Dim releaseType As DismReleaseType
                        If [Enum].TryParse(value, releaseType) Then translated = Casters.CastDismReleaseType(releaseType, True)
                    Case "DismRestartType"
                        Dim restartType As DismRestartType
                        If [Enum].TryParse(value, restartType) Then translated = Casters.CastDismRestartType(restartType, True)
                    Case "DismProcessorArchitecture"
                        Dim architecture As DismProcessorArchitecture
                        If [Enum].TryParse(value, architecture) Then translated = Casters.CastDismArchitecture(architecture, True)
                    Case "ServiceStartType"
                        ' Service start types use the names of the service management window
                        Dim startType As WindowsService.ServiceStartType
                        If [Enum].TryParse(value, startType) Then translated = GetServiceStartTypeName(startType)
                    Case "DateTime"
                        Dim time As DateTime
                        If DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, time) Then translated = time.ToString("G", GetLanguageCulture())
                    Case "Int32", "Int64", "UInt32", "UInt64"
                        Dim number As Long
                        If Long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, number) Then
                            If Detail.Key.EndsWith("Size", StringComparison.OrdinalIgnoreCase) Then
                                translated = Converters.BytesToReadableSize(number) & " (" & number.ToString("N0", GetLanguageCulture()) & " B)"
                            Else
                                translated = number.ToString("N0", GetLanguageCulture())
                            End If
                        End If
                End Select
            Catch ex As Exception
                ' A value that cannot be translated is shown as it was recorded
                translated = Nothing
            End Try
            If Not String.IsNullOrEmpty(translated) Then Return translated
            Return value
        End Function

        Private Shared Function ParseTime(Value As String) As DateTimeOffset
            Dim time As DateTimeOffset
            If Not String.IsNullOrEmpty(Value) AndAlso DateTimeOffset.TryParse(Value, CultureInfo.InvariantCulture, DateTimeStyles.None, time) Then Return time
            Return DateTimeOffset.MinValue
        End Function

        ''' <summary>
        ''' Gets the name of a service start type, from the ServiceManagement.StartTypes section of the language files
        ''' </summary>
        Private Shared Function GetServiceStartTypeName(StartType As WindowsService.ServiceStartType) As String
            Dim key As String
            Select Case StartType
                Case WindowsService.ServiceStartType.BootLoader : key = "BootLoader.Label"
                Case WindowsService.ServiceStartType.IOSystem : key = "Iosystem.Label"
                Case WindowsService.ServiceStartType.Automatic : key = "Automatic.Label"
                Case WindowsService.ServiceStartType.Manual : key = "Manual.Label"
                Case WindowsService.ServiceStartType.Disabled : key = "Disabled.Label"
                Case Else : Return Text("Value.None")
            End Select
            Return LocalizationService.ForSection("ServiceManagement.StartTypes")(key)
        End Function

        ''' <summary>
        ''' Gets the list items (for MarkdownHelper.GetListItems) of the options of a change
        ''' </summary>
        Private Shared Function GetOptionItems(Change As ChangeHistoryEntry) As List(Of String)
            Dim items As New List(Of String)
            Dim className As String = Change.OperationName
            For Each changeOption As ChangeValue In Change.Record.Options
                Dim optionId As String = className & "." & changeOption.Key
                If HiddenOptions.Contains(optionId) Then Continue For
                Dim label As String = Escape(OptionLabel(className, changeOption.Key))

                ' XmlSerializer creates empty Items and Properties lists when it reads a change, so look at what they hold
                Dim hasListItems As Boolean = changeOption.Items IsNot Nothing AndAlso changeOption.Items.Count > 0
                Dim hasProperties As Boolean = changeOption.Properties IsNot Nothing AndAlso changeOption.Properties.Count > 0
                Dim isList As Boolean = hasListItems OrElse (changeOption.Value Is Nothing AndAlso changeOption.Type IsNot Nothing AndAlso
                                                             (changeOption.Type.StartsWith("List(", StringComparison.OrdinalIgnoreCase) OrElse changeOption.Type.EndsWith("[]", StringComparison.Ordinal)))

                If changeOption.Value IsNot Nothing Then
                    items.Add(label & " " & Strong(OptionValue(className, changeOption)))
                ElseIf isList Then
                    ' Lists repeat the items of the change, unless the change could not record them. Empty lists say nothing
                    If Change.HasItems AndAlso Not ListOptionsAlwaysShown.Contains(optionId) Then Continue For
                    If Not hasListItems Then Continue For
                    items.Add(NestedList(label, changeOption.Items.Select(Function(item) Emphasis(DescribeItem(item))).ToList()))
                ElseIf hasProperties Then
                    items.Add(NestedList(label, changeOption.Properties.Select(Function(changeProperty) Escape(changeProperty.Name) & ": " & Emphasis(changeProperty.Value)).ToList()))
                Else
                    items.Add(label & " " & Strong(OptionValue(className, changeOption)))
                End If
            Next
            Return items
        End Function

        Private Shared Function DescribeItem(Item As ChangeValueItem) As String
            If Item.Value IsNot Nothing Then Return Item.Value
            If Item.Properties Is Nothing OrElse Item.Properties.Count = 0 Then Return ""
            ' Objects (such as AppX packages) are described by their first property, normally their file or name
            Return Item.Properties(0).Value
        End Function

        ''' <summary>
        ''' Gets the text of a simple option value: Yes or No for Booleans, the name of the value for numbers that have one, the value otherwise
        ''' </summary>
        Private Shared Function OptionValue(ClassName As String, ChangeOption As ChangeValue) As String
            Dim value As String = ChangeOption.Value
            If value Is Nothing OrElse value = "" Then Return Text("Value.None")
            If String.Equals(ChangeOption.Type, "Boolean", StringComparison.OrdinalIgnoreCase) Then
                Dim booleanValue As Boolean
                If Boolean.TryParse(value, booleanValue) Then Return If(booleanValue, Text("Value.Yes"), Text("Value.No"))
            End If
            Dim valueKey As String = ClassName & "." & ChangeOption.Key & "." & value
            If LocalizationService.HasItem(ValuesSection, valueKey) Then Return LocalizationService.ForSection(ValuesSection)(valueKey)
            Return value
        End Function

        ''' <summary>
        ''' Gets the label of an option of an operation, in the language of the program, without the punctuation around it
        ''' </summary>
        Public Shared Function GetOptionName(ClassName As String, OptionKey As String) As String
            Return TrimLabel(OptionLabel(ClassName, OptionKey))
        End Function

        ''' <summary>
        ''' Gets the label of an item detail, in the language of the program, without the punctuation around it
        ''' </summary>
        Public Shared Function GetDetailName(Key As String) As String
            Return TrimLabel(DetailLabel(Key))
        End Function

        ''' <summary>
        ''' Removes the punctuation around a label (colons, and question marks, including the opening ones of Spanish), so it fits in a sentence
        ''' </summary>
        Private Shared Function TrimLabel(Label As String) As String
            Return Label.Trim(":"c, "?"c, ChrW(&HBF), ChrW(&HFF1A), ChrW(&HFF1F), " "c, ChrW(&HA0))
        End Function

        Private Shared Function OptionLabel(ClassName As String, OptionKey As String) As String
            Dim labelKey As String = ClassName & "." & OptionKey
            If LocalizationService.HasItem(OptionsSection, labelKey) Then Return LocalizationService.ForSection(OptionsSection)(labelKey)
            Return ImageOperationNames.Humanize(OptionKey) & ":"
        End Function

        Private Shared Function ItemColumnTitle(ClassName As String) As String
            If LocalizationService.HasItem(ItemColumnsSection, ClassName) Then Return LocalizationService.ForSection(ItemColumnsSection)(ClassName)
            Return Text("Items.DefaultColumn")
        End Function

        Private Shared Function ParseStatus(Item As ChangeItem) As ImageOperationStatus
            Dim status As ImageOperationStatus
            If [Enum].TryParse(Item.Status, True, status) Then Return status
            Return If(Item.Succeeded, ImageOperationStatus.Succeeded, ImageOperationStatus.Failed)
        End Function

        Private Shared Function StatusText(Status As ImageOperationStatus) As String
            Dim statusName As String = Escape(Text("Status." & Status.ToString()))
            Select Case Status
                Case ImageOperationStatus.Failed : Return "<span class=" & Quote & "status_failed" & Quote & ">" & statusName & "</span>"
                Case ImageOperationStatus.Cancelled : Return "<span class=" & Quote & "status_cancelled" & Quote & ">" & statusName & "</span>"
            End Select
            Return statusName
        End Function

#End Region

#Region "Formatting"

        Private Shared Function Text(Key As String) As String
            Return LocalizationService.ForSection(ReportSection)(Key)
        End Function

        ''' <summary>
        ''' Gets a text of the report with values put in. Values must already be Markdown; the text itself is escaped
        ''' </summary>
        Private Shared Function Format(Key As String, ParamArray Values As String()) As String
            ' Escape the text around the placeholders only, so the Markdown of the values stays intact
            Dim template As String = Text(Key)
            Dim result As New StringBuilder()
            Dim position As Integer = 0
            For Each placeholder As System.Text.RegularExpressions.Match In System.Text.RegularExpressions.Regex.Matches(template, "\{(\d+)\}")
                result.Append(Escape(template.Substring(position, placeholder.Index - position)))
                Dim valueIndex As Integer = Integer.Parse(placeholder.Groups(1).Value, CultureInfo.InvariantCulture)
                If valueIndex < Values.Length Then result.Append(Values(valueIndex))
                position = placeholder.Index + placeholder.Length
            Next
            result.Append(Escape(template.Substring(position)))
            Return result.ToString()
        End Function

        ''' <summary>
        ''' Escapes text so Markdown shows it as it is: every ASCII punctuation character is escaped, and line breaks become spaces
        ''' </summary>
        Public Shared Function Escape(Value As String) As String
            If String.IsNullOrEmpty(Value) Then Return ""
            Dim result As New StringBuilder(Value.Length + 16)
            For Each character As Char In Value
                If character = CR OrElse character = LF Then
                    result.Append(" "c)
                ElseIf AscW(character) < 128 AndAlso Char.IsPunctuation(character) OrElse "$+<=>^`|~".IndexOf(character) >= 0 Then
                    result.Append("\"c).Append(character)
                Else
                    result.Append(character)
                End If
            Next
            Return result.ToString()
        End Function

        Private Shared Function Strong(Value As String) As String
            If String.IsNullOrEmpty(Value) Then Return Escape(Text("Value.None"))
            Return "**" & Escape(Value) & "**"
        End Function

        Private Shared Function Emphasis(Value As String) As String
            If String.IsNullOrEmpty(Value) Then Return Escape(Text("Value.None"))
            Return "*" & Escape(Value) & "*"
        End Function

        Private Shared Function Code(Value As String) As String
            If String.IsNullOrEmpty(Value) Then Return Escape(Text("Value.None"))
            Return "`" & Value.Replace("`", "'") & "`"
        End Function

        ''' <summary>
        ''' Formats the time of a change for display: local time, in the date and time format of the language of the program
        ''' </summary>
        ''' <returns>The formatted time, or an empty string when the time is not known</returns>
        Public Shared Function FormatTime(Time As DateTimeOffset) As String
            If Time = DateTimeOffset.MinValue Then Return ""
            Return Time.LocalDateTime.ToString("G", GetLanguageCulture())
        End Function

        ''' <summary>
        ''' Gets the culture of the language of the program, so dates and numbers follow it even on threads whose culture was not set
        ''' </summary>
        Public Shared Function GetLanguageCulture() As CultureInfo
            Try
                Return CultureInfo.GetCultureInfo(LocalizationService.CurrentCultureCode)
            Catch ex As CultureNotFoundException
                Return CultureInfo.CurrentCulture
            End Try
        End Function

        Private Shared Function FormatDuration(Duration As TimeSpan) As String
            If Duration < TimeSpan.Zero Then Duration = TimeSpan.Zero
            Return CInt(Math.Floor(Duration.TotalHours)).ToString("00", CultureInfo.InvariantCulture) & ":" & Duration.ToString("mm\:ss", CultureInfo.InvariantCulture)
        End Function

#End Region

    End Class

End Namespace
