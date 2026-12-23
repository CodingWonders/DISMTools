Option Strict On

Imports DISMTools.Elements
Imports DISMTools.Elements.Contemporaneus.ImageOperations
Imports DISMTools.Utilities.PresetUtilities
Imports DISMTools.Utilities.ReportingUtilities

Namespace Utilities.Mcp

    ''' <summary>
    ''' Converts plans of MCP clients to the tasks of a preset
    ''' </summary>
    ''' <remarks>Presets are made from the change history, so a plan is described as if it had already been made</remarks>
    Public NotInheritable Class McpPlanPreset

        Private Sub New()
        End Sub

        ''' <summary>
        ''' The option with the names of the items of each operation
        ''' </summary>
        Private Shared ReadOnly NameOptions As New Dictionary(Of Integer, String) From {
            {26, AddPackagesIO.OptionPackages},
            {27, RemovePackagesIO.OptionPackageNames},
            {30, EnableFeaturesIO.OptionFeatureNames},
            {31, DisableFeaturesIO.OptionFeatureNames},
            {38, RemoveProvisionedAppxPackagesIO.OptionPackageNames},
            {64, AddCapabilitiesIO.OptionCapabilityIds},
            {68, RemoveCapabilitiesIO.OptionCapabilityIds},
            {75, AddDriversIO.OptionDriverPackages},
            {76, RemoveDriversIO.OptionDriverPackages}
        }

        ''' <summary>
        ''' Determines whether something of a plan can go in a preset. Exporting drivers, and mounting, saving and unmounting images can't
        ''' </summary>
        Public Shared Function CanExport(Plan As McpPlan) As Boolean
            Return Plan.Steps.Any(Function(planStep) IsExportable(planStep))
        End Function

        Private Shared Function IsExportable(PlanStep As ImageOperationStep) As Boolean
            Return PlanStep.OperationNumber <> 77 AndAlso Not PresetTaskCollector.LifecycleOperations.Contains(PlanStep.OperationNumber)
        End Function

        ''' <summary>
        ''' Gets the tasks of a plan. Call it on the UI thread
        ''' </summary>
        ''' <param name="Image">The image that the plan changes</param>
        Public Shared Function GetTasks(Plan As McpPlan, Image As ImageMapEntry) As List(Of PresetTask)
            Dim changes As New List(Of ChangeHistoryEntry)
            For Each planStep As ImageOperationStep In Plan.Steps.Where(Function(otherStep) IsExportable(otherStep))
                ' They are sorted by time
                changes.Add(CreateChange(planStep, Plan.Created.AddSeconds(changes.Count), Image))
            Next
            Return PresetTaskCollector.Collect(changes, changes)
        End Function

        Private Shared Function CreateChange(PlanStep As ImageOperationStep, Time As DateTimeOffset, Image As ImageMapEntry) As ChangeHistoryEntry
            Dim operationName As String = ImageOperationRegistry.Create(PlanStep.OperationNumber).GetType().Name
            Dim record As ImageChangeRecord = ChangeRecordBuilder.CreateRecord(operationName, PlanStep.OperationNumber, Time, Time, Image, "")
            For Each stepOption As KeyValuePair(Of String, Object) In PlanStep.OptionOverrides
                If Not CommonOptionKeys.IsCommonOption(stepOption.Key) AndAlso stepOption.Key <> SetServiceSettingsIO.OptionRequireBackup Then record.Options.Add(ChangeRecordBuilder.ToChangeValue(stepOption.Key, stepOption.Value))
            Next
            Dim items As List(Of ChangeItem) = CreateItems(PlanStep)
            If items.Count > 0 Then
                record.Items = New ChangeItemList()
                record.Items.Items.AddRange(items)
                record.Items.SuccessfulItems = items.Count
            End If
            Return New ChangeHistoryEntry() With {.Record = record, .Started = Time, .Ended = Time, .Status = ImageOperationStatus.Succeeded}
        End Function

        Private Shared Function CreateItems(PlanStep As ImageOperationStep) As List(Of ChangeItem)
            Dim optionName As String = Nothing
            If NameOptions.TryGetValue(PlanStep.OperationNumber, optionName) Then
                Return DirectCast(PlanStep.OptionOverrides(optionName), List(Of String)).Select(Function(name) CreateItem(name)).ToList()
            End If
            Dim items As New List(Of ChangeItem)
            Select Case PlanStep.OperationNumber
                Case 37
                    For Each package As AppxPackage In DirectCast(PlanStep.OptionOverrides(AddProvisionedAppxPackagesIO.OptionPackages), List(Of AppxPackage))
                        Dim item As ChangeItem = CreateItem(package.PackageFile)
                        item.Details.Add(ChangeRecordBuilder.ToChangeValue("DependencyFiles", package.PackageSpecifiedDependencies.Select(Function(dependency) dependency.DependencyFile).ToList()))
                        items.Add(item)
                    Next
                Case 980
                    For Each setting As ServiceSettingChange In DirectCast(PlanStep.OptionOverrides(SetServiceSettingsIO.OptionServices), List(Of ServiceSettingChange))
                        Dim item As ChangeItem = CreateItem(setting.Name)
                        If setting.Delete Then AddDetail(item, "Deleted", True)
                        If setting.IsRestore Then AddDetail(item, "Restored", True)
                        If setting.StartType.HasValue Then AddDetail(item, "StartType", setting.StartType.Value)
                        If setting.DelayedStart.HasValue Then AddDetail(item, "DelayedStart", setting.DelayedStart.Value)
                        If setting.MinimalSafeBoot.HasValue Then AddDetail(item, "MinimalSafeBoot", setting.MinimalSafeBoot.Value)
                        If setting.NetworkSafeBoot.HasValue Then AddDetail(item, "NetworkSafeBoot", setting.NetworkSafeBoot.Value)
                        items.Add(item)
                    Next
            End Select
            Return items
        End Function

        Private Shared Function CreateItem(Name As String) As ChangeItem
            Return New ChangeItem() With {.Name = Name, .Succeeded = True, .Status = ImageOperationStatus.Succeeded.ToString()}
        End Function

        Private Shared Sub AddDetail(Item As ChangeItem, Key As String, Value As Object)
            Item.Details.Add(ChangeRecordBuilder.ToChangeValue(Key, Value))
        End Sub

    End Class

End Namespace
