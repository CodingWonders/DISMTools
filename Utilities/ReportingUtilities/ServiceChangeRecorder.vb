Imports DISMTools.Elements.Contemporaneus.ImageOperations

Namespace Utilities.ReportingUtilities

    ''' <summary>
    ''' The settings of a service that the service management window can change, as they were before the user changed them
    ''' </summary>
    Public Class ServiceSnapshot

        Public Property Name As String = ""
        Public Property DisplayName As String = ""
        Public Property StartType As WindowsService.ServiceStartType = WindowsService.ServiceStartType.Unknown
        Public Property DelayedStart As Boolean
        Public Property MinimalSafeBoot As Boolean
        Public Property NetworkSafeBoot As Boolean

        ''' <summary>
        ''' Takes a snapshot of the settings of a service
        ''' </summary>
        Public Shared Function FromService(Service As WindowsService) As ServiceSnapshot
            Dim snapshot As New ServiceSnapshot()
            snapshot.Name = Service.Name
            snapshot.DisplayName = Service.DisplayName
            snapshot.StartType = Service.StartType
            snapshot.DelayedStart = Service.DelayedStart
            If Service.SafeModeOptions IsNot Nothing Then
                snapshot.MinimalSafeBoot = Service.SafeModeOptions.AvailableInMinimalSafeBoot
                snapshot.NetworkSafeBoot = Service.SafeModeOptions.AvailableInNetworkSafeBoot
            End If
            Return snapshot
        End Function

    End Class

    ''' <summary>
    ''' Records the changes the service management window saves to the image of the project in its change history
    ''' </summary>
    ''' <remarks>
    ''' Service changes are written to the registry of the image directly, not through an image operation, so they are recorded here. The
    ''' window takes a snapshot of the services when it loads them (TakeSnapshot), and records a change after saving them (Record). The
    ''' change has an item per service whose settings changed, with the settings before and after the change, and is recorded with the
    ''' name ServiceManagement and no operation number
    ''' </remarks>
    Public NotInheritable Class ServiceChangeRecorder

        Private Sub New()
        End Sub

        ''' <summary>
        ''' The name service changes are recorded with. Its display name is in the ImageOperations.Names section of the language files
        ''' </summary>
        Public Const OperationName As String = "ServiceManagement"

        ''' <summary>
        ''' The operation number of service changes: they are not image operations
        ''' </summary>
        Public Const OperationNumber As Integer = -1

        ''' <summary>
        ''' Takes a snapshot of the settings of the services, so the changes made to them can be recorded later
        ''' </summary>
        Public Shared Function TakeSnapshot(Services As IEnumerable(Of WindowsService)) As Dictionary(Of String, ServiceSnapshot)
            Dim snapshots As New Dictionary(Of String, ServiceSnapshot)(StringComparer.OrdinalIgnoreCase)
            If Services Is Nothing Then Return snapshots
            For Each service As WindowsService In Services
                If service Is Nothing OrElse String.IsNullOrEmpty(service.Name) Then Continue For
                snapshots(service.Name) = ServiceSnapshot.FromService(service)
            Next
            Return snapshots
        End Function

        ''' <summary>
        ''' Determines whether service changes made to the image mounted at a directory are recorded: a project is loaded, the reporting
        ''' services are running, the image is the image of the project, and neither the active installation nor an offline installation is being serviced
        ''' </summary>
        Public Shared Function IsRecorded(MountDir As String) As Boolean
            If Not ReportingServices.IsRunning OrElse Not MainForm.isProjectLoaded Then Return False
            If MainForm.OnlineManagement OrElse MainForm.OfflineManagement OrElse Not MainForm.IsImageMounted Then Return False
            If Not ReportingServices.IsValidImageFile(MainForm.SourceImg) Then Return False
            Return IsSameDirectory(MountDir, MainForm.MountDir)
        End Function

        ''' <summary>
        ''' Records the changes that were saved to the services. Never throws
        ''' </summary>
        ''' <param name="Snapshots">The settings of the services before they were changed (see TakeSnapshot)</param>
        ''' <param name="SavedServices">The services that were saved, with their new settings</param>
        ''' <param name="Results">The exit code of saving each service, by service name. Services without a result were not saved</param>
        ''' <param name="Started">When saving started</param>
        ''' <param name="Ended">When saving finished</param>
        ''' <param name="MountDir">The directory the image is mounted to</param>
        ''' <param name="BackupFile">The backup made before saving (see WindowsServiceHelper.SaveServiceInformation), so deleted services can be restored</param>
        ''' <returns>The path of the change file, or Nothing when nothing was recorded</returns>
        Public Shared Function Record(Snapshots As Dictionary(Of String, ServiceSnapshot), SavedServices As IEnumerable(Of WindowsService),
                                      Results As Dictionary(Of String, Integer), Started As DateTimeOffset, Ended As DateTimeOffset, MountDir As String,
                                      Optional BackupFile As String = Nothing) As String
            Try
                If Not IsRecorded(MountDir) Then Return Nothing
                Dim changeRecord As ImageChangeRecord = BuildRecord(Snapshots, SavedServices, Results, Started, Ended,
                                                              ReportingServices.GetImageEntry(MainForm.SourceImg, MainForm.ImgIndex), MountDir, BackupFile)
                If changeRecord Is Nothing Then
                    DynaLog.LogMessage("No service settings changed. Nothing to record.")
                    Return Nothing
                End If
                Return ReportingServices.RecordChange(changeRecord)
            Catch ex As Exception
                DynaLog.LogMessage("Could not record the service changes. Error message: " & ex.Message)
                Return Nothing
            End Try
        End Function

        ''' <summary>
        ''' Creates the change record of the services that were saved
        ''' </summary>
        ''' <returns>The record, or Nothing when no service that was saved changed</returns>
        ''' <remarks>Before the record is built, the image must be in the image map (RecordChange needs its GUID). This method adds it</remarks>
        Public Shared Function BuildRecord(Snapshots As Dictionary(Of String, ServiceSnapshot), SavedServices As IEnumerable(Of WindowsService),
                                           Results As Dictionary(Of String, Integer), Started As DateTimeOffset, Ended As DateTimeOffset,
                                           Image As ImageMapEntry, MountDir As String, Optional BackupFile As String = Nothing) As ImageChangeRecord
            If Image Is Nothing AndAlso ReportingServices.IsRunning Then
                ReportingServices.GetOrCreateImageId(MainForm.SourceImg, MainForm.ImgIndex)
                Image = ReportingServices.GetImageEntry(MainForm.SourceImg, MainForm.ImgIndex)
            End If

            Dim items As New List(Of ChangeItem)
            Dim lastFailureCode As Integer = 0
            For Each service As WindowsService In SavedServices
                If service Is Nothing OrElse Results Is Nothing OrElse Not Results.ContainsKey(service.Name) Then Continue For
                Dim item As ChangeItem = BuildItem(service, If(Snapshots IsNot Nothing AndAlso Snapshots.ContainsKey(service.Name), Snapshots(service.Name), Nothing), BackupFile)
                If item Is Nothing Then Continue For
                Dim exitCode As Integer = Results(service.Name)
                item.Succeeded = (exitCode = 0)
                item.Status = If(item.Succeeded, ImageOperationStatus.Succeeded, ImageOperationStatus.Failed).ToString()
                item.ErrorCode = ChangeRecordBuilder.FormatErrorCode(exitCode)
                If Not item.Succeeded Then lastFailureCode = exitCode
                items.Add(item)
            Next
            If items.Count = 0 Then Return Nothing

            Dim changeRecord As ImageChangeRecord = ChangeRecordBuilder.CreateRecord(OperationName, OperationNumber, Started, Ended, Image, MountDir)
            changeRecord.Operation.RunId = Guid.NewGuid().ToString()
            changeRecord.Items = New ChangeItemList()
            changeRecord.Items.Items.AddRange(items)
            changeRecord.Items.SuccessfulItems = items.Where(Function(item) item.Succeeded).Count()
            changeRecord.Items.FailedItems = items.Count - changeRecord.Items.SuccessfulItems
            changeRecord.Result.Succeeded = (changeRecord.Items.FailedItems = 0)
            changeRecord.Result.Status = If(changeRecord.Result.Succeeded, ImageOperationStatus.Succeeded, ImageOperationStatus.Failed).ToString()
            changeRecord.Result.ErrorCode = ChangeRecordBuilder.FormatErrorCode(lastFailureCode)
            Return changeRecord
        End Function

        ''' <summary>
        ''' Creates the item of a service: what changed, with the settings before and after
        ''' </summary>
        ''' <returns>The item, or Nothing when nothing changed</returns>
        ''' <remarks>
        ''' Detail keys: DisplayName, Deleted and BackupFile, PreviousStartType and StartType, PreviousDelayedStart and DelayedStart, PreviousMinimalSafeBoot
        ''' and MinimalSafeBoot, PreviousNetworkSafeBoot and NetworkSafeBoot. Only the settings that changed are recorded. Without a snapshot,
        ''' only the new settings are recorded
        ''' </remarks>
        Private Shared Function BuildItem(Service As WindowsService, Before As ServiceSnapshot, BackupFile As String) As ChangeItem
            Dim details As List(Of KeyValuePair(Of String, Object)) = GetChangeDetails(Before, Service, BackupFile)
            If details.Count = 0 Then Return Nothing

            Dim item As New ChangeItem()
            item.Name = Service.Name
            If Not String.IsNullOrEmpty(Service.DisplayName) Then item.Details.Add(ChangeRecordBuilder.ToChangeValue("DisplayName", Service.DisplayName))
            For Each detail As KeyValuePair(Of String, Object) In details
                item.Details.Add(ChangeRecordBuilder.ToChangeValue(detail.Key, detail.Value))
            Next
            Return item
        End Function

        ''' <summary>
        ''' Gets what changed in a service, as item details: the settings before (as Previous followed by the key) and after the change
        ''' </summary>
        ''' <param name="Before">The settings before the change. Without them, only the new settings are returned</param>
        ''' <param name="Service">The service, with its new settings</param>
        ''' <param name="BackupFile">The backup made before saving, recorded for deleted services so they can be restored from it</param>
        ''' <returns>The details, empty when nothing changed</returns>
        ''' <remarks>
        ''' Keys: Deleted, BackupFile, StartType, DelayedStart, MinimalSafeBoot and NetworkSafeBoot. Delayed start only means something for services that start
        ''' automatically, so it is recorded on the side (before or after) where the service starts automatically, whenever the start type or
        ''' delayed start changes. Deleted services also get their previous settings, and the backup that has them. Used by the service management
        ''' window and by SetServiceSettingsIO, so reverting a change has the settings to go back to
        ''' </remarks>
        Public Shared Function GetChangeDetails(Before As ServiceSnapshot, Service As WindowsService, Optional BackupFile As String = Nothing) As List(Of KeyValuePair(Of String, Object))
            Dim after As ServiceSnapshot = ServiceSnapshot.FromService(Service)
            Dim details As New List(Of KeyValuePair(Of String, Object))
            Const automatic As WindowsService.ServiceStartType = WindowsService.ServiceStartType.Automatic
            If Service.MarkedForDeletion Then
                details.Add(New KeyValuePair(Of String, Object)("Deleted", True))
                If Not String.IsNullOrEmpty(BackupFile) Then details.Add(New KeyValuePair(Of String, Object)("BackupFile", BackupFile))
                If Before IsNot Nothing Then
                    details.Add(New KeyValuePair(Of String, Object)("PreviousStartType", Before.StartType))
                    If Before.StartType = automatic Then details.Add(New KeyValuePair(Of String, Object)("PreviousDelayedStart", Before.DelayedStart))
                    details.Add(New KeyValuePair(Of String, Object)("PreviousMinimalSafeBoot", Before.MinimalSafeBoot))
                    details.Add(New KeyValuePair(Of String, Object)("PreviousNetworkSafeBoot", Before.NetworkSafeBoot))
                End If
                Return details
            End If

            If Before Is Nothing Then
                details.Add(New KeyValuePair(Of String, Object)("StartType", after.StartType))
                If after.StartType = automatic Then details.Add(New KeyValuePair(Of String, Object)("DelayedStart", after.DelayedStart))
                details.Add(New KeyValuePair(Of String, Object)("MinimalSafeBoot", after.MinimalSafeBoot))
                details.Add(New KeyValuePair(Of String, Object)("NetworkSafeBoot", after.NetworkSafeBoot))
                Return details
            End If

            Dim startTypeChanged As Boolean = Before.StartType <> after.StartType
            AddSetting(details, "StartType", Before.StartType, after.StartType)
            If startTypeChanged OrElse (after.StartType = automatic AndAlso Before.DelayedStart <> after.DelayedStart) Then
                If Before.StartType = automatic Then details.Add(New KeyValuePair(Of String, Object)("PreviousDelayedStart", Before.DelayedStart))
                If after.StartType = automatic Then details.Add(New KeyValuePair(Of String, Object)("DelayedStart", after.DelayedStart))
            End If
            AddSetting(details, "MinimalSafeBoot", Before.MinimalSafeBoot, after.MinimalSafeBoot)
            AddSetting(details, "NetworkSafeBoot", Before.NetworkSafeBoot, after.NetworkSafeBoot)
            Return details
        End Function

        ''' <summary>
        ''' Reads the settings of a service from the details of a recorded item: the settings it had before the change (Previous is True) or the
        ''' ones it was given. Only settings that were recorded are set
        ''' </summary>
        ''' <returns>The settings, or Nothing when the item is a deleted service (Previous is False) or has no settings</returns>
        Public Shared Function ReadSettings(Item As ChangeItem, Previous As Boolean) As ServiceSettingChange
            If Item Is Nothing Then Return Nothing
            If Not Previous AndAlso IsDeleted(Item) Then Return Nothing
            Dim prefix As String = If(Previous, "Previous", "")
            Dim setting As New ServiceSettingChange() With {.Name = Item.Name}
            Dim startType As WindowsService.ServiceStartType
            If [Enum].TryParse(GetDetail(Item, prefix & "StartType"), startType) AndAlso startType <> WindowsService.ServiceStartType.Unknown Then setting.StartType = startType
            Dim flag As Boolean
            If Boolean.TryParse(GetDetail(Item, prefix & "DelayedStart"), flag) Then setting.DelayedStart = flag
            If Boolean.TryParse(GetDetail(Item, prefix & "MinimalSafeBoot"), flag) Then setting.MinimalSafeBoot = flag
            If Boolean.TryParse(GetDetail(Item, prefix & "NetworkSafeBoot"), flag) Then setting.NetworkSafeBoot = flag
            Return If(setting.HasSettings, setting, Nothing)
        End Function

        ''' <summary>
        ''' Gets whether a recorded item is a service that was deleted
        ''' </summary>
        Public Shared Function IsDeleted(Item As ChangeItem) As Boolean
            Return String.Equals(GetDetail(Item, "Deleted"), "True", StringComparison.OrdinalIgnoreCase)
        End Function

        ''' <summary>
        ''' Gets whether a recorded item is a service that was restored from a backup (by SetServiceSettingsIO, when reverting its deletion)
        ''' </summary>
        Public Shared Function IsRestored(Item As ChangeItem) As Boolean
            Return String.Equals(GetDetail(Item, "Restored"), "True", StringComparison.OrdinalIgnoreCase)
        End Function

        ''' <summary>
        ''' Gets the backup a recorded item refers to: the one made before a service was deleted, or the one it was restored from. Empty when there is none
        ''' </summary>
        Public Shared Function GetBackupFile(Item As ChangeItem) As String
            Return GetDetail(Item, "BackupFile")
        End Function

        Private Shared Function GetDetail(Item As ChangeItem, Key As String) As String
            If Item Is Nothing OrElse Item.Details Is Nothing Then Return ""
            Dim detail As ChangeValue = Item.Details.FirstOrDefault(Function(itemDetail) String.Equals(itemDetail.Key, Key, StringComparison.OrdinalIgnoreCase))
            If detail Is Nothing OrElse detail.Value Is Nothing Then Return ""
            Return detail.Value
        End Function

        ''' <summary>
        ''' Adds a setting to the details when it changed: its previous value (as PreviousKey) and its new value. Without a previous value, only the new value is added
        ''' </summary>
        Private Shared Sub AddSetting(Details As List(Of KeyValuePair(Of String, Object)), Key As String, Before As Object, After As Object)
            If Before IsNot Nothing AndAlso Before.Equals(After) Then Exit Sub
            If Before IsNot Nothing Then Details.Add(New KeyValuePair(Of String, Object)("Previous" & Key, Before))
            Details.Add(New KeyValuePair(Of String, Object)(Key, After))
        End Sub

        Private Shared Function IsSameDirectory(FirstPath As String, SecondPath As String) As Boolean
            If String.IsNullOrWhiteSpace(FirstPath) OrElse String.IsNullOrWhiteSpace(SecondPath) Then Return False
            Return String.Equals(NormalizeDirectory(FirstPath), NormalizeDirectory(SecondPath), StringComparison.OrdinalIgnoreCase)
        End Function

        Private Shared Function NormalizeDirectory(DirectoryPath As String) As String
            Dim normalized As String = DirectoryPath.Trim().Trim(""""c)
            Try
                normalized = IO.Path.GetFullPath(normalized)
            Catch ex As Exception
            End Try
            Return normalized.TrimEnd(IO.Path.DirectorySeparatorChar, IO.Path.AltDirectorySeparatorChar)
        End Function

    End Class

End Namespace
