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
        ''' Whether the change sets any setting
        ''' </summary>
        Public ReadOnly Property HasSettings As Boolean
            Get
                Return StartType.HasValue OrElse DelayedStart.HasValue OrElse MinimalSafeBoot.HasValue OrElse NetworkSafeBoot.HasValue
            End Get
        End Property

        Public Overrides Function ToString() As String
            Return Name
        End Function

    End Class

    ''' <summary>
    ''' Sets the start type, delayed start and Safe Mode settings of services in the image being serviced (operation 980)
    ''' </summary>
    ''' <remarks>
    ''' Used to revert service changes from the change history. The services are read from the image, the settings given for each one are
    ''' applied, and they are saved like the service management window saves them (WindowsServiceHelper.SaveServiceInformation, which also
    ''' backs up the current settings). Every service is an item, with the same details as the changes of the service management window.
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
        ''' The error code of services that do not exist in the image (ERROR_SERVICE_DOES_NOT_EXIST)
        ''' </summary>
        Public Const ServiceNotFoundCode As Integer = &H80070424

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim changes As List(Of ServiceSettingChange) = GetOption(Of List(Of ServiceSettingChange))(OptionServices, New List(Of ServiceSettingChange))
            Dim mountDir As String = GetOption(Of String)(CommonOptionKeys.MountDir, "")

            DynaLog.LogMessage("Preparing to set the settings of " & changes.Count & " service(s)...")
            ReportLogAllTasks(UiText("Progress.ServiceSettings", "Setting.Button"))
            ReportLogCurrTask(UiText("Progress.ServiceSettings", "Reading.Button"))
            ReportLogActivity(CrLf & UiTextFormat("Progress.ServiceSettings", "Services.Log", changes.Count))
            ReportIndeterminate(True)

            ' Read the services as they are now
            Dim services As List(Of WindowsService) = WindowsServiceHelper.GetServiceList(mountDir)
            ThrowIfCancelled()
            ReportIndeterminate(False)

            Dim result As ImageOperationResult = ImageOperationResult.Succeeded()
            Dim lastFailureCode As Integer = 0
            Dim servicesToSave As New List(Of WindowsService)
            Dim snapshots As New Dictionary(Of String, ServiceSnapshot)(StringComparer.OrdinalIgnoreCase)
            For Each change As ServiceSettingChange In changes.Where(Function(serviceChange) serviceChange IsNot Nothing AndAlso serviceChange.HasSettings)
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
                servicesToSave.Add(service)
            Next
            ThrowIfCancelled()

            If servicesToSave.Count > 0 Then
                ReportLogCurrTask(UiText("Progress.ServiceSettings", "Saving.Button"))
                Dim saved As Boolean = WindowsServiceHelper.SaveServiceInformation(mountDir, servicesToSave,
                    Sub(current, count) ReportProgress(current, count),
                    Sub(savedService, exitCode)
                        ' Every service is an item, with what changed in it
                        ReportItemStarted(0, 0)
                        Dim before As ServiceSnapshot = Nothing
                        snapshots.TryGetValue(savedService.Name, before)
                        If Not String.IsNullOrEmpty(savedService.DisplayName) Then AddItemDetail("DisplayName", savedService.DisplayName)
                        For Each detail As KeyValuePair(Of String, Object) In ServiceChangeRecorder.GetChangeDetails(before, savedService)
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
                    End Sub)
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

    End Class

End Namespace
