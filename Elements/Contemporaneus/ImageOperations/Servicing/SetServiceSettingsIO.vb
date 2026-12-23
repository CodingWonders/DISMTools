Imports Microsoft.VisualBasic.ControlChars
Imports DISMTools.Utilities.ReportingUtilities

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' The settings to give a service with SetServiceSettingsIO. Settings left as Nothing are not changed
    ''' </summary>
    Public Class ServiceSettingChange

        ''' <summary>
        ''' The name of the service
        ''' </summary>
        Public Property Name As String = ""

        ''' <summary>
        ''' The start type to set
        ''' </summary>
        Public Property StartType As Nullable(Of WindowsService.ServiceStartType)

        ''' <summary>
        ''' Whether the service starts after a delay, for services that start automatically
        ''' </summary>
        Public Property DelayedStart As Nullable(Of Boolean)

        ''' <summary>
        ''' Whether the service is available in Safe Mode
        ''' </summary>
        Public Property MinimalSafeBoot As Nullable(Of Boolean)

        ''' <summary>
        ''' Whether the service is available in Safe Mode with Networking
        ''' </summary>
        Public Property NetworkSafeBoot As Nullable(Of Boolean)

        ''' <summary>
        ''' The XML backup to restore the service from (see ServiceInformationBackup), with all its values, subkeys and Safe Mode settings.
        ''' Used to create deleted services again. The service is restored before the other settings are applied
        ''' </summary>
        Public Property RestoreFromBackup As String

        ''' <summary>
        ''' Whether to delete the service. The other settings are ignored. It can be restored from the backup made before saving
        ''' </summary>
        Public Property Delete As Boolean

        ''' <summary>
        ''' Whether the change sets any setting
        ''' </summary>
        Public ReadOnly Property HasSettings As Boolean
            Get
                Return Delete OrElse StartType.HasValue OrElse DelayedStart.HasValue OrElse MinimalSafeBoot.HasValue OrElse NetworkSafeBoot.HasValue OrElse IsRestore
            End Get
        End Property

        ''' <summary>
        ''' Whether the service is restored from a backup
        ''' </summary>
        Public ReadOnly Property IsRestore As Boolean
            Get
                Return Not String.IsNullOrEmpty(RestoreFromBackup)
            End Get
        End Property

        Public Overrides Function ToString() As String
            Return Name
        End Function

    End Class

    ''' <summary>
    ''' Sets the start type, delayed start and Safe Mode settings of services in the image, or deletes them, being serviced (operation 980)
    ''' </summary>
    ''' <remarks>
    ''' Used to revert service changes from the change history. The services are read from the image, the settings given for each one are
    ''' applied, and they are saved like the service management window saves them (WindowsServiceHelper.SaveServiceInformation, which also
    ''' backs up the current settings). Every service is an item, with the same details as the changes of the service management window.
    ''' Services with a backup to restore from (RestoreFromBackup, used to revert deletions) are restored first, with all their values,
    ''' subkeys and Safe Mode settings (WindowsServiceHelper.RestoreServiceInformation); their items have the details Restored and BackupFile.
    ''' Uses the common option MountDir. Cannot be cancelled once saving starts
    ''' </remarks>
    Public Class SetServiceSettingsIO
        Inherits ImageOperation

        ''' <summary>
        ''' This operation changes the image mounted at its mount directory, so it is recorded in the change history of the project
        ''' </summary>
        Public Overrides ReadOnly Property ChangeTarget As ImageChangeTarget
            Get
                Return ImageChangeTarget.ServicedImage
            End Get
        End Property

        ''' <summary>
        ''' The settings to give the services (List(Of ServiceSettingChange))
        ''' </summary>
        Public Const OptionServices As String = "Services"

        ''' <summary>
        ''' Whether to stop when the backup of the services can't be made, instead of asking the user (Boolean). It is not recorded in the change history
        ''' </summary>
        Public Const OptionRequireBackup As String = "RequireBackup"

        Public Overrides Function GetChangeOptions() As Dictionary(Of String, Object)
            Dim changeOptions As Dictionary(Of String, Object) = MyBase.GetChangeOptions()
            changeOptions.Remove(OptionRequireBackup)
            Return changeOptions
        End Function

        ''' <summary>
        ''' The error code of services that do not exist in the image (ERROR_SERVICE_DOES_NOT_EXIST)
        ''' </summary>
        Public Const ServiceNotFoundCode As Integer = &H80070424

        ''' <summary>
        ''' The error code of backups that no longer exist (ERROR_FILE_NOT_FOUND)
        ''' </summary>
        Public Const BackupNotFoundCode As Integer = &H80070002

        ''' <summary>
        ''' The error code of backups that could not be restored (E_FAIL)
        ''' </summary>
        Public Const RestoreFailedCode As Integer = &H80004005

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim changes As List(Of ServiceSettingChange) = GetOption(Of List(Of ServiceSettingChange))(OptionServices, New List(Of ServiceSettingChange))
            Dim mountDir As String = GetOption(Of String)(CommonOptionKeys.MountDir, "")

            DynaLog.LogMessage("Preparing to set the settings of " & changes.Count & " service(s)...")
            ReportLogAllTasks(UiText("Progress.ServiceSettings", "Setting.Button"))
            ReportLogActivity(CrLf & UiTextFormat("Progress.ServiceSettings", "Services.Log", changes.Count))

            Dim result As ImageOperationResult = ImageOperationResult.Succeeded()
            Dim lastFailureCode As Integer = 0

            ' Deleted services are created again from their backups first, so their settings come back with them
            Dim restores As List(Of ServiceSettingChange) = changes.Where(Function(serviceChange) serviceChange IsNot Nothing AndAlso serviceChange.IsRestore).ToList()
            If restores.Count > 0 Then
                ReportLogCurrTask(UiText("Progress.ServiceSettings", "Restoring.Button"))
                ReportIndeterminate(True)
                For Each backupGroup In restores.GroupBy(Function(serviceChange) serviceChange.RestoreFromBackup, StringComparer.OrdinalIgnoreCase)
                    ThrowIfCancelled()
                    Dim exitCode As Integer = RestoreServices(mountDir, backupGroup.Key, backupGroup.Select(Function(serviceChange) serviceChange.Name).ToList(), result)
                    If exitCode <> 0 Then lastFailureCode = exitCode
                Next
                ReportIndeterminate(False)
            End If

            ReportLogCurrTask(UiText("Progress.ServiceSettings", "Reading.Button"))
            ReportIndeterminate(True)

            ' Read the services as they are now
            Dim services As List(Of WindowsService) = WindowsServiceHelper.GetServiceList(mountDir)
            ThrowIfCancelled()
            ReportIndeterminate(False)

            Dim servicesToSave As New List(Of WindowsService)
            Dim snapshots As New Dictionary(Of String, ServiceSnapshot)(StringComparer.OrdinalIgnoreCase)
            For Each change As ServiceSettingChange In changes.Where(Function(serviceChange) serviceChange IsNot Nothing AndAlso serviceChange.HasSettings AndAlso Not serviceChange.IsRestore)
                Dim serviceName As String = change.Name
                Dim service As WindowsService = services.FirstOrDefault(Function(imageService) String.Equals(imageService.Name, serviceName, StringComparison.OrdinalIgnoreCase))
                If service Is Nothing Then
                    DynaLog.LogMessage("Service " & serviceName & " does not exist in the image.")
                    ReportLogActivity(CrLf & UiTextFormat("Progress.ServiceSettings", "NotFound.Log", serviceName))
                    ReportItemStarted(0, 0)
                    result.ItemErrorCodes.Add(FormatItemErrorCode(ServiceNotFoundCode))
                    RecordItemResult(result, serviceName, ServiceNotFoundCode, ImageOperationStatus.Failed)
                    result.FailedItems += 1
                    lastFailureCode = ServiceNotFoundCode
                    Continue For
                End If

                snapshots(service.Name) = ServiceSnapshot.FromService(service)
                If change.StartType.HasValue Then service.StartType = change.StartType.Value
                If change.DelayedStart.HasValue Then service.DelayedStart = change.DelayedStart.Value
                If change.MinimalSafeBoot.HasValue Then service.SafeModeOptions.AvailableInMinimalSafeBoot = change.MinimalSafeBoot.Value
                If change.NetworkSafeBoot.HasValue Then service.SafeModeOptions.AvailableInNetworkSafeBoot = change.NetworkSafeBoot.Value
                service.MarkedForDeletion = change.Delete
                servicesToSave.Add(service)
            Next
            ThrowIfCancelled()

            If servicesToSave.Count > 0 Then
                ReportLogCurrTask(UiText("Progress.ServiceSettings", "Saving.Button"))
                ' Recorded with deleted services, so they can be restored from it
                Dim backupFile As String = Nothing
                Dim saved As Boolean = WindowsServiceHelper.SaveServiceInformation(mountDir, servicesToSave,
                    Sub(current, count) ReportProgress(current, count),
                    Sub(savedService, exitCode)
                        ' Every service is an item, with what changed in it
                        ReportItemStarted(0, 0)
                        Dim before As ServiceSnapshot = Nothing
                        snapshots.TryGetValue(savedService.Name, before)
                        If Not String.IsNullOrEmpty(savedService.DisplayName) Then AddItemDetail("DisplayName", savedService.DisplayName)
                        For Each detail As KeyValuePair(Of String, Object) In ServiceChangeRecorder.GetChangeDetails(before, savedService, backupFile)
                            AddItemDetail(detail.Key, detail.Value)
                        Next
                        ReportLogActivity(CrLf & UiTextFormat("Progress.ServiceSettings", "Service.Log", savedService.Name, FormatItemErrorCode(exitCode)))
                        result.ItemErrorCodes.Add(FormatItemErrorCode(exitCode))
                        RecordItemResult(result, savedService.Name, exitCode)
                        If exitCode = 0 Then
                            result.SuccessfulItems += 1
                        Else
                            result.FailedItems += 1
                            lastFailureCode = exitCode
                        End If
                    End Sub, Sub(file) backupFile = file, GetOption(Of Boolean)(OptionRequireBackup, False))
                If Not saved AndAlso result.SuccessfulItems = 0 AndAlso lastFailureCode = 0 Then
                    ' The registry of the image could not be loaded, or the user chose not to continue without a backup
                    DynaLog.LogMessage("The service settings could not be saved.")
                    ReportLogActivity(CrLf & UiText("Progress.ServiceSettings", "NotSaved.Log"))
                    lastFailureCode = 1
                End If
            End If

            If lastFailureCode <> 0 Then
                result.ExitCode = lastFailureCode
                result.Status = ImageOperationStatus.Failed
            End If
            Return result
        End Function

        ''' <summary>
        ''' Restores services from a backup, recording an item for each one
        ''' </summary>
        ''' <returns>The error code of the last service that could not be restored, or 0</returns>
        Private Function RestoreServices(MountDir As String, BackupFile As String, ServiceNames As List(Of String), Result As ImageOperationResult) As Integer
            DynaLog.LogMessage("Restoring " & ServiceNames.Count & " service(s) from backup " & BackupFile & "...")
            ReportLogActivity(CrLf & UiTextFormat("Progress.ServiceSettings", "Restoring.Log", ServiceNames.Count, BackupFile))

            ' Every service gets the result of the restore, unless it is not in the backup
            Dim exitCodes As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
            If Not System.IO.File.Exists(BackupFile) Then
                DynaLog.LogMessage("The backup no longer exists.")
                For Each serviceName As String In ServiceNames
                    exitCodes(serviceName) = BackupNotFoundCode
                Next
            Else
                Dim backedUpNames As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
                Try
                    backedUpNames.UnionWith(ServiceInformationBackup.GetServiceNames(BackupFile))
                Catch ex As Exception
                    DynaLog.LogMessage("Could not read the backup. Error message: " & ex.Message)
                End Try
                Dim namesToRestore As List(Of String) = ServiceNames.Where(Function(serviceName) backedUpNames.Contains(serviceName)).ToList()
                Dim restoreCode As Integer = 0
                If namesToRestore.Count > 0 Then
                    restoreCode = If(WindowsServiceHelper.RestoreServiceInformation(MountDir, BackupFile, namesToRestore), 0, RestoreFailedCode)
                End If
                For Each serviceName As String In ServiceNames
                    exitCodes(serviceName) = If(backedUpNames.Contains(serviceName), restoreCode, ServiceNotFoundCode)
                Next
            End If

            Dim lastFailureCode As Integer = 0
            For Each serviceName As String In ServiceNames
                Dim exitCode As Integer = exitCodes(serviceName)
                ReportItemStarted(0, 0)
                AddItemDetail("Restored", True)
                AddItemDetail("BackupFile", BackupFile)
                ReportLogActivity(CrLf & UiTextFormat("Progress.ServiceSettings", "Service.Log", serviceName, FormatItemErrorCode(exitCode)))
                Result.ItemErrorCodes.Add(FormatItemErrorCode(exitCode))
                RecordItemResult(Result, serviceName, exitCode)
                If exitCode = 0 Then
                    Result.SuccessfulItems += 1
                Else
                    Result.FailedItems += 1
                    lastFailureCode = exitCode
                End If
            Next
            Return lastFailureCode
        End Function

    End Class

End Namespace
