Imports System.IO
Imports DISMTools.Elements.Contemporaneus.ImageOperations
Imports DISMTools.Utilities.ReportingUtilities

Namespace Utilities.PresetUtilities

    ''' <summary>
    ''' Turns recorded changes into the tasks of a preset. Presets hold the net effect of the changes: only what succeeded, and nothing
    ''' that was reverted later
    ''' </summary>
    ''' <remarks>
    ''' What the collector does:
    ''' - Changes that only open, save or close the image (mounting, saving, remounting, unmounting, scratch space and target path) are left
    '''   out: presets apply to an image that is already mounted.
    ''' - Failed and cancelled changes are left out. Changes with items keep only the items that succeeded, and their list options are
    '''   narrowed to those items.
    ''' - A change reverted by a later change loses the items the revert undid, and the revert is left out when the change it reverts is
    '''   exported too.
    ''' - Service changes made in the service management window become tasks of operation 980 (SetServiceSettingsIO).
    ''' Whether a format can express each task is up to the writer of the format.
    ''' </remarks>
    Public NotInheritable Class PresetTaskCollector

        Private Sub New()
        End Sub

        ''' <summary>
        ''' The operations that only open, save or close the image: saving (8), mounting (15), remounting (18), unmounting (21), and setting
        ''' the scratch space (83) and target path (84) of Windows PE
        ''' </summary>
        Public Shared ReadOnly Property LifecycleOperations As Integer()
            Get
                Return New Integer() {8, 15, 18, 21, 83, 84}
            End Get
        End Property

        ''' <summary>
        ''' Collects the tasks of a preset
        ''' </summary>
        ''' <param name="Changes">The changes to export</param>
        ''' <param name="History">All the changes of the image, to find the ones that were reverted later. Nothing to only look at Changes</param>
        ''' <returns>The tasks, oldest first</returns>
        Public Shared Function Collect(Changes As IEnumerable(Of ChangeHistoryEntry), History As IEnumerable(Of ChangeHistoryEntry)) As List(Of PresetTask)
            Dim tasks As New List(Of PresetTask)
            If Changes Is Nothing Then Return tasks
            Dim ordered As List(Of ChangeHistoryEntry) = Changes.Where(Function(change) change IsNot Nothing AndAlso change.Record IsNot Nothing) _
                                                                .OrderBy(Function(change) change.Started) _
                                                                .ThenBy(Function(change) change.FilePath, StringComparer.OrdinalIgnoreCase) _
                                                                .ToList()
            Dim exportedFiles As New HashSet(Of String)(ordered.Select(Function(change) GetFileName(change)), StringComparer.OrdinalIgnoreCase)
            Dim revertsByTarget As Dictionary(Of String, List(Of ChangeHistoryEntry)) = GetRevertsByTarget(If(History, ordered))

            For Each change As ChangeHistoryEntry In ordered
                If LifecycleOperations.Contains(change.OperationNumber) Then Continue For
                ' The change this one reverts is exported without what was reverted, so exporting the revert would undo it twice
                Dim revertedFile As String = change.Record.Operation.Reverts
                If Not String.IsNullOrEmpty(revertedFile) AndAlso exportedFiles.Contains(revertedFile) Then Continue For

                Dim items As List(Of ChangeItem) = change.Items.Where(Function(item) item.Succeeded).ToList()
                If change.HasItems Then
                    If items.Count = 0 Then Continue For
                ElseIf change.Status <> ImageOperationStatus.Succeeded Then
                    Continue For
                End If

                Dim reverts As List(Of ChangeHistoryEntry) = Nothing
                If revertsByTarget.TryGetValue(GetFileName(change), reverts) Then
                    items = RemoveRevertedItems(change, items, reverts)
                    If items Is Nothing OrElse (change.HasItems AndAlso items.Count = 0) Then Continue For
                End If

                tasks.Add(CreateTask(change, items))
            Next
            Return tasks
        End Function

        ''' <summary>
        ''' Gets the changes that revert others, by the file name of the change they revert. Only reverts that succeeded at least in part count
        ''' </summary>
        Private Shared Function GetRevertsByTarget(History As IEnumerable(Of ChangeHistoryEntry)) As Dictionary(Of String, List(Of ChangeHistoryEntry))
            Dim reverts As New Dictionary(Of String, List(Of ChangeHistoryEntry))(StringComparer.OrdinalIgnoreCase)
            For Each change As ChangeHistoryEntry In History
                If change Is Nothing OrElse change.Record Is Nothing Then Continue For
                Dim target As String = change.Record.Operation.Reverts
                If String.IsNullOrEmpty(target) Then Continue For
                Dim succeeded As Boolean = If(change.HasItems, change.Items.Any(Function(item) item.Succeeded), change.Status = ImageOperationStatus.Succeeded)
                If Not succeeded Then Continue For
                If Not reverts.ContainsKey(target) Then reverts(target) = New List(Of ChangeHistoryEntry)
                reverts(target).Add(change)
            Next
            Return reverts
        End Function

        ''' <summary>
        ''' Removes the items that later changes reverted
        ''' </summary>
        ''' <returns>The items that are left, or Nothing when the whole change was reverted</returns>
        Private Shared Function RemoveRevertedItems(Change As ChangeHistoryEntry, Items As List(Of ChangeItem), Reverts As List(Of ChangeHistoryEntry)) As List(Of ChangeItem)
            ' A revert without items (such as the keyboard driver) undoes the whole change
            If Not Change.HasItems OrElse Reverts.Any(Function(revert) Not revert.HasItems) Then Return Nothing
            Dim revertedKeys As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            For Each revert As ChangeHistoryEntry In Reverts
                For Each item As ChangeItem In revert.Items.Where(Function(revertItem) revertItem.Succeeded)
                    revertedKeys.UnionWith(GetItemKeys(revert.OperationNumber, item))
                Next
            Next
            Return Items.Where(Function(item) Not GetItemKeys(Change.OperationNumber, item).Overlaps(revertedKeys)).ToList()
        End Function

        ''' <summary>
        ''' Gets the names an item is known by, so an item and the item that reverted it can be matched
        ''' </summary>
        ''' <remarks>Packages are added by file and removed by name, and AppX packages are added by file and removed by full name</remarks>
        Private Shared Function GetItemKeys(OperationNumber As Integer, Item As ChangeItem) As HashSet(Of String)
            Dim keys As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            Dim names As New List(Of String) From {Item.Name, GetDetail(Item, "PackageName")}
            For Each name As String In names.Where(Function(itemName) Not String.IsNullOrEmpty(itemName))
                If OperationNumber = 37 OrElse OperationNumber = 38 Then
                    ' The full name of an AppX package starts with its name: Name_Version_Architecture_ResourceId_PublisherId
                    keys.Add(AppxRevertMatcher.GetNamePart(name, 0))
                Else
                    keys.Add(name)
                End If
            Next
            Return keys
        End Function

        Private Shared Function CreateTask(Change As ChangeHistoryEntry, Items As List(Of ChangeItem)) As PresetTask
            Dim options As List(Of ChangeValue) = If(Change.Record.Options, New List(Of ChangeValue)).Select(Function(changeOption) CloneValue(changeOption)).ToList()
            Dim operationNumber As Integer = Change.OperationNumber
            If ChangeReverter.IsServiceChange(Change) Then operationNumber = 980
            Dim task As New PresetTask(Change, operationNumber, options, Items)
            NarrowOptions(task)
            Return task
        End Function

        ''' <summary>
        ''' Narrows the list options of a task to the items that are exported
        ''' </summary>
        Private Shared Sub NarrowOptions(Task As PresetTask)
            If Not Task.Change.HasItems Then Exit Sub
            Dim names As New HashSet(Of String)(Task.Items.Select(Function(item) item.Name), StringComparer.OrdinalIgnoreCase)
            Select Case Task.OperationNumber
                Case 30
                    NarrowList(Task, EnableFeaturesIO.OptionFeatureNames, names)
                    NarrowList(Task, EnableFeaturesIO.OptionFeaturesRequiringSource, names)
                Case 31
                    NarrowList(Task, DisableFeaturesIO.OptionFeatureNames, names)
                Case 64
                    NarrowList(Task, AddCapabilitiesIO.OptionCapabilityIds, names)
                Case 68
                    NarrowList(Task, RemoveCapabilitiesIO.OptionCapabilityIds, names)
                Case 26
                    NarrowList(Task, AddPackagesIO.OptionPackages, names)
                Case 27
                    NarrowList(Task, RemovePackagesIO.OptionPackageNames, names)
                    NarrowList(Task, RemovePackagesIO.OptionPackageFiles, names)
                Case 37
                    NarrowObjectList(Task, AddProvisionedAppxPackagesIO.OptionPackages, "PackageFile", names)
                Case 38
                    NarrowParallelLists(Task, RemoveProvisionedAppxPackagesIO.OptionPackageNames, RemoveProvisionedAppxPackagesIO.OptionDisplayNames, names)
                Case 75
                    NarrowList(Task, AddDriversIO.OptionDriverPackages, names)
                    NarrowList(Task, AddDriversIO.OptionRecursiveFolders, names)
                    NarrowObjectList(Task, AddDriversIO.OptionDriverPackSources, "Folder", names)
                Case 76
                    NarrowList(Task, RemoveDriversIO.OptionDriverPackages, names)
                Case 980
                    ' Service changes from the service management window have no options, so they are made from the items
                    Dim settings As List(Of ServiceSettingChange) = Task.Items.Select(Function(item) ServiceChangeRecorder.ReadSettings(item, False)) _
                                                                              .Where(Function(setting) setting IsNot Nothing) _
                                                                              .ToList()
                    Task.SetOption(SetServiceSettingsIO.OptionServices, settings)
            End Select
        End Sub

        Private Shared Sub NarrowList(Task As PresetTask, Key As String, Names As HashSet(Of String))
            Dim changeOption As ChangeValue = Task.GetOption(Key)
            If changeOption Is Nothing OrElse changeOption.Items Is Nothing Then Exit Sub
            changeOption.Items.RemoveAll(Function(item) item.Value Is Nothing OrElse Not Names.Contains(item.Value))
        End Sub

        Private Shared Sub NarrowObjectList(Task As PresetTask, Key As String, PropertyName As String, Names As HashSet(Of String))
            Dim changeOption As ChangeValue = Task.GetOption(Key)
            If changeOption Is Nothing OrElse changeOption.Items Is Nothing Then Exit Sub
            changeOption.Items.RemoveAll(Function(item) Not Names.Contains(GetProperty(item, PropertyName)))
        End Sub

        ''' <summary>
        ''' Narrows a list and another list whose items go with the items of the first one, position by position
        ''' </summary>
        Private Shared Sub NarrowParallelLists(Task As PresetTask, Key As String, ParallelKey As String, Names As HashSet(Of String))
            Dim changeOption As ChangeValue = Task.GetOption(Key)
            If changeOption Is Nothing OrElse changeOption.Items Is Nothing Then Exit Sub
            Dim parallelOption As ChangeValue = Task.GetOption(ParallelKey)
            For index As Integer = changeOption.Items.Count - 1 To 0 Step -1
                Dim value As String = changeOption.Items(index).Value
                If value IsNot Nothing AndAlso Names.Contains(value) Then Continue For
                changeOption.Items.RemoveAt(index)
                If parallelOption IsNot Nothing AndAlso parallelOption.Items IsNot Nothing AndAlso index < parallelOption.Items.Count Then
                    parallelOption.Items.RemoveAt(index)
                End If
            Next
        End Sub

        ''' <summary>
        ''' Gets a property of an item of a list option of objects
        ''' </summary>
        Public Shared Function GetProperty(Item As ChangeValueItem, PropertyName As String) As String
            If Item Is Nothing OrElse Item.Properties Is Nothing Then Return ""
            Dim itemProperty As ChangeProperty = Item.Properties.FirstOrDefault(Function(candidate) String.Equals(candidate.Name, PropertyName, StringComparison.OrdinalIgnoreCase))
            Return If(itemProperty Is Nothing, "", If(itemProperty.Value, ""))
        End Function

        ''' <summary>
        ''' Gets a detail of an item as text
        ''' </summary>
        Public Shared Function GetDetail(Item As ChangeItem, Key As String) As String
            Dim detail As ChangeValue = GetDetailValue(Item, Key)
            If detail Is Nothing OrElse detail.Value Is Nothing Then Return ""
            Return detail.Value
        End Function

        ''' <summary>
        ''' Gets a detail of an item
        ''' </summary>
        ''' <returns>The detail, or Nothing when the item does not have it</returns>
        Public Shared Function GetDetailValue(Item As ChangeItem, Key As String) As ChangeValue
            If Item Is Nothing OrElse Item.Details Is Nothing Then Return Nothing
            Return Item.Details.FirstOrDefault(Function(itemDetail) String.Equals(itemDetail.Key, Key, StringComparison.OrdinalIgnoreCase))
        End Function

        Private Shared Function GetFileName(Change As ChangeHistoryEntry) As String
            Return Path.GetFileName(If(Change.FilePath, ""))
        End Function

        ''' <summary>
        ''' Copies a recorded value, so tasks can change their options without changing the history
        ''' </summary>
        Public Shared Function CloneValue(Value As ChangeValue) As ChangeValue
            If Value Is Nothing Then Return Nothing
            Dim copy As New ChangeValue() With {.Key = Value.Key, .Type = Value.Type, .Value = Value.Value}
            If Value.Items IsNot Nothing Then
                copy.Items = Value.Items.Select(Function(item) New ChangeValueItem() With {.Value = item.Value, .Properties = CloneProperties(item.Properties)}).ToList()
            End If
            copy.Properties = CloneProperties(Value.Properties)
            Return copy
        End Function

        Private Shared Function CloneProperties(Properties As List(Of ChangeProperty)) As List(Of ChangeProperty)
            If Properties Is Nothing Then Return Nothing
            Return Properties.Select(Function(itemProperty) New ChangeProperty() With {.Name = itemProperty.Name, .Value = itemProperty.Value}).ToList()
        End Function

    End Class

End Namespace
