Imports System.IO
Imports System.Net
Imports System.Threading
Imports Newtonsoft.Json.Linq
Imports SdsManager.Api
Imports SdsManager.Api.Models
Imports SdsManager.Controls

Namespace Services

    ''' <summary>What the migration carries over; built from the choices made in the wizard.</summary>
    Public NotInheritable Class WdsMigrationOptions
        Public Property Settings As Boolean
        Public Property ClientUnattend As Boolean
        Public Property ImageGroups As New HashSet(Of WdsImageGroup)()
        Public Property Images As New HashSet(Of WdsInstallImage)()
        ''' <summary>The boot image that becomes the SDS boot image; Nothing keeps the current one.</summary>
        Public Property BootImage As WdsBootImage
        Public Property DriverGroups As New HashSet(Of WdsDriverGroup)()
        Public Property DriverPackages As New HashSet(Of WdsDriverPackage)()
        Public Property Clients As New HashSet(Of WdsClient)()
        Public Property Transmissions As New HashSet(Of WdsTransmission)()
        ''' <summary>Stop the WDS service and set it to Disabled at the end, so it stops answering PXE clients.</summary>
        Public Property StopWds As Boolean
    End Class

    Public Enum WdsMigrationLevel
        Info
        Success
        Warning
        [Error]
    End Enum

    ''' <summary>A progress report: a log line, a new stage, or both. Percent is overall, -1 when unchanged.</summary>
    Public NotInheritable Class WdsMigrationEvent
        Public Property Stage As String
        Public Property Message As String
        Public Property Level As WdsMigrationLevel
        Public Property Percent As Integer = -1
    End Class

    Public NotInheritable Class WdsMigrationSummary
        Public Property Migrated As Integer
        Public Property Skipped As Integer
        Public Property Failed As Integer
        Public Property Cancelled As Boolean
    End Class

    ''' <summary>
    ''' Carries the WDS server of the SDS server machine over to SDS, in dependency order: settings, client
    ''' unattend, image groups and install images, the boot image, driver groups, driver packages,
    ''' prestaged devices and multicast transmissions. Everything goes through the SDS API: the
    ''' server copies image groups and the boot image on its own disks, as jobs, so this can run
    ''' on any computer. WDS itself is only
    ''' read, unless <see cref="WdsMigrationOptions.StopWds"/> is set. One failing item is logged
    ''' and the migration goes on with the next.
    ''' </summary>
    Public NotInheritable Class WdsMigrator

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("WdsMigrator")

        Private ReadOnly m_api As SdsApi
        Private ReadOnly m_inventory As WdsInventory
        Private ReadOnly m_options As WdsMigrationOptions
        Private ReadOnly m_progress As IProgress(Of WdsMigrationEvent)
        Private ReadOnly m_summary As New WdsMigrationSummary()
        Private m_stage As Integer
        Private m_stageCount As Integer
        ' Driver groups that exist in SDS once the driver group stage ran.
        Private ReadOnly m_sdsDriverGroups As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

        Public Sub New(api As SdsApi, inventory As WdsInventory, options As WdsMigrationOptions, progress As IProgress(Of WdsMigrationEvent))
            m_api = api
            m_inventory = inventory
            m_options = options
            m_progress = progress
        End Sub

        Public Async Function RunAsync(cancellationToken As CancellationToken) As Task(Of WdsMigrationSummary)
            Dim stages As New List(Of KeyValuePair(Of String, Func(Of CancellationToken, Task)))()
            If m_options.Settings Then stages.Add(Stage(Loc("ServerSettings.Label"), AddressOf MigrateSettingsAsync))
            If m_options.ClientUnattend AndAlso m_inventory.ClientUnattend.Count > 0 Then stages.Add(Stage(Loc("ClientUnattendFiles.Label"), AddressOf MigrateClientUnattendAsync))
            If m_options.ImageGroups.Count > 0 Then stages.Add(Stage(Loc("ImageGroupsInstallImages.Label"), AddressOf MigrateImagesAsync))
            If m_options.BootImage IsNot Nothing Then stages.Add(Stage(Loc("BootImage.Label"), AddressOf MigrateBootImageAsync))
            If m_options.DriverGroups.Count > 0 Then stages.Add(Stage(Loc("DriverGroups.Label"), AddressOf MigrateDriverGroupsAsync))
            If m_options.DriverPackages.Count > 0 Then stages.Add(Stage(Loc("DriverPackages.Label"), AddressOf MigrateDriverPackagesAsync))
            If m_options.Clients.Count > 0 Then stages.Add(Stage(Loc("PrestagedDevices.Label"), AddressOf MigrateClientsAsync))
            If m_options.Transmissions.Count > 0 Then stages.Add(Stage(Loc("MulticastTransmissions.Label"), AddressOf MigrateTransmissionsAsync))
            If m_options.StopWds Then stages.Add(Stage(Loc("WDSService.Label"), AddressOf StopWdsAsync))
            m_stageCount = Math.Max(1, stages.Count)

            Dim cancelled As Boolean = False
            Try
                For index As Integer = 0 To stages.Count - 1
                    m_stage = index
                    cancellationToken.ThrowIfCancellationRequested()
                    m_progress.Report(New WdsMigrationEvent With {.Stage = stages(m_stage).Key, .Message = stages(m_stage).Key, .Percent = m_stage * 100 \ m_stageCount})
                    Await stages(m_stage).Value(cancellationToken)
                Next
            Catch ex As OperationCanceledException
                cancelled = True
            End Try

            m_summary.Cancelled = cancelled
            If cancelled Then
                Log(WdsMigrationLevel.Warning, Loc("MigrationStoppedWhatWasMigrated.Message"))
            Else
                m_progress.Report(New WdsMigrationEvent With {.Stage = Loc("Done.Label"), .Percent = 100})
            End If
            Return m_summary
        End Function

        Private Shared Function Stage(name As String, work As Func(Of CancellationToken, Task)) As KeyValuePair(Of String, Func(Of CancellationToken, Task))
            Return New KeyValuePair(Of String, Func(Of CancellationToken, Task))(name, work)
        End Function

#Region "Settings"

        Private Async Function MigrateSettingsAsync(cancellationToken As CancellationToken) As Task
            Dim s As WdsServerSettings = m_inventory.Settings
            Try
                Dim settings As JObject = Await m_api.GetSettingsAsync()
                settings("responsePolicy") = If(Not s.AnswerClients, "RespondToNone", If(s.AnswerOnlyKnownClients, "KnownOnly", "All"))
                settings("requireApprovalForUnknown") = s.RequireApproval
                settings("pendingPollIntervalSeconds") = s.PollIntervalSeconds
                settings("pendingMaxRetries") = s.PollMaxRetry
                If Not String.IsNullOrWhiteSpace(s.PendingMessage) Then settings("pendingMessage") = s.PendingMessage
                settings("pendingRecordRetentionDays") = s.ApprovedRetentionDays
                If Not String.IsNullOrWhiteSpace(s.NamingPolicy) Then settings("namingPolicy") = s.NamingPolicy

                Select Case If(s.OuType, "").ToLowerInvariant()
                    Case "userdomain"
                        settings("accountLocation") = "UserDomain"
                    Case "userou"
                        settings("accountLocation") = "UserOrganizationalUnit"
                    Case "custom"
                        If String.IsNullOrWhiteSpace(s.NewMachineOU) Then
                            settings("accountLocation") = "ServerDomain"
                            Log(WdsMigrationLevel.Warning, Loc("WDSUsesCustomComputerAccount.Message"))
                        Else
                            settings("accountLocation") = "Specific"
                            settings("organizationalUnit") = s.NewMachineOU
                        End If
                    Case "serverdomain"
                        settings("accountLocation") = "ServerDomain"
                    Case Else
                        ' The OU type could not be read; an OU that is set can only be the custom one.
                        If String.IsNullOrWhiteSpace(s.NewMachineOU) Then
                            settings("accountLocation") = "ServerDomain"
                        Else
                            settings("accountLocation") = "Specific"
                            settings("organizationalUnit") = s.NewMachineOU
                        End If
                End Select
                settings("joinDomain") = s.JoinDomain
                settings("defaultJoinRights") = s.DefaultJoinRights
                If Not String.IsNullOrWhiteSpace(s.DefaultJoinUser) Then settings("defaultJoinUser") = s.DefaultJoinUser

                settings("clientLoggingEnabled") = s.ClientLoggingEnabled
                settings("clientLoggingLevel") = SdsEnums.ClientLogLevels(Math.Max(0, Math.Min(3, s.ClientLogLevel)))
                If Not String.IsNullOrWhiteSpace(s.DefaultBootProgram) Then settings("defaultBootProgram") = s.DefaultBootProgram

                If Not String.IsNullOrWhiteSpace(s.MulticastStart) AndAlso Not String.IsNullOrWhiteSpace(s.MulticastEnd) Then
                    settings("multicastAddressStart") = s.MulticastStart
                    settings("multicastAddressEnd") = s.MulticastEnd
                End If
                If s.UdpStartPort > 0 AndAlso s.UdpEndPort >= s.UdpStartPort Then
                    settings("multicastPortStart") = s.UdpStartPort
                    settings("multicastPortEnd") = s.UdpEndPort
                End If
                Dim policy As String = If(s.SlowClientPolicy, "")
                If policy.IndexOf("Multistream", StringComparison.OrdinalIgnoreCase) >= 0 Then
                    settings("multicastTransferMode") = If(s.MultistreamCount >= 3, "ThreeStreams", "TwoStreams")
                Else
                    settings("multicastTransferMode") = "SingleSession"
                End If
                settings("multicastSlowClientThresholdKbps") = If(policy.IndexOf("AutoDisconnect", StringComparison.OrdinalIgnoreCase) >= 0, s.AutoDisconnectKbps, 0)
                settings("multicastFallbackToUnicast") = s.SlowClientFallback
                If s.MulticastTtl > 0 Then settings("multicastTimeToLive") = Math.Min(255, s.MulticastTtl)

                Await m_api.SaveSettingsAsync(settings)
                Done(Loc("ServerSettingsMigratedAnswerPolicy.Message"))
                Log(WdsMigrationLevel.Info, Loc("WDSSettingsWithoutSDSCounterpart.Message"))
            Catch ex As Exception When Not TypeOf ex Is OperationCanceledException
                Failed(Loc("ServerSettings.Label"), ex)
            End Try
        End Function

        Private Async Function MigrateClientUnattendAsync(cancellationToken As CancellationToken) As Task
            ' SDS has one client unattend per architecture; the UEFI variants of WDS share it.
            Dim targets As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
            For Each pair As KeyValuePair(Of String, String) In m_inventory.ClientUnattend.OrderBy(Function(p As KeyValuePair(Of String, String)) p.Key.EndsWith("uefi", StringComparison.OrdinalIgnoreCase))
                Dim arch As String = SdsArchitecture(pair.Key.Replace("uefi", ""))
                If arch Is Nothing Then
                    Skipped(Loc.Format("ClientUnattendSDSHasNo.Message", pair.Key))
                ElseIf targets.ContainsKey(arch) Then
                    Skipped(Loc.Format("ClientUnattendSDSAlreadyGets.Message", pair.Key, targets(arch), arch))
                Else
                    targets(arch) = pair.Key
                    Try
                        cancellationToken.ThrowIfCancellationRequested()
                        Await m_api.SetServerClientUnattendAsync(arch, pair.Value)
                        Done(Loc.Format("ClientUnattendSetFile.Message", arch, pair.Key))
                    Catch ex As Exception When Not TypeOf ex Is OperationCanceledException
                        Failed(Loc.Format("ClientUnattend.Label", pair.Key), ex)
                    End Try
                End If
            Next
        End Function

#End Region

#Region "Images"

        Private Async Function MigrateImagesAsync(cancellationToken As CancellationToken) As Task
            Dim existing As List(Of ImageGroupDto) = Await m_api.GetImageGroupsAsync()
            Dim groups As List(Of WdsImageGroup) = m_inventory.ImageGroups.Where(Function(g As WdsImageGroup) m_options.ImageGroups.Contains(g)).ToList()
            Dim total As Long = groups.Sum(Function(g As WdsImageGroup) g.Bytes)
            Dim before As Long = 0
            For Each group As WdsImageGroup In groups
                cancellationToken.ThrowIfCancellationRequested()
                Dim name As String = group.Name
                If existing.Any(Function(e As ImageGroupDto) String.Equals(e.Name, name, StringComparison.OrdinalIgnoreCase)) Then
                    SkipExistingGroup(name)
                ElseIf Await CopyGroupAsync(group, before, total) Then
                    Await FinishGroupAsync(group)
                End If
                before += group.Bytes
                ReportStagePercent(If(total = 0, 100, CInt(before * 100 \ total)))
            Next
        End Function

        Private Sub SkipExistingGroup(name As String)
            Skipped(Loc.Format("ImageGroupAlreadyExistsSDS.Message", name))
        End Sub

        ''' <summary>
        ''' Has the server copy and register a group. The job cannot be stopped halfway, so a
        ''' cancelled migration ends after it, with the group complete.
        ''' </summary>
        Private Async Function CopyGroupAsync(group As WdsImageGroup, before As Long, total As Long) As Task(Of Boolean)
            Dim label As String = Loc.Format("ImageGroup.Label", group.Name)
            Try
                Dim files As List(Of String) = group.Images.Where(Function(i As WdsInstallImage) m_options.Images.Contains(i)).Select(Function(i As WdsInstallImage) i.FileName).ToList()
                Log(WdsMigrationLevel.Info, Loc.Format("ServerCopyingImageGroup.Message", group.Name, Ui.FormatBytes(group.Bytes)))
                Dim job As Job = Await WaitForJobAsync(Await m_api.CopyWdsImageGroupAsync(group.Name, files), CancellationToken.None,
                    Sub(percent As Integer) ReportStagePercent(If(total = 0, percent, CInt((before + group.Bytes * percent \ 100) * 100 \ total))))
                If job.Status <> "Succeeded" Then Throw New InvalidOperationException(If(job.Error, Loc.Format("CopyJobEndedStatus.Message", Ui.DescribeValue("JobStatus", job.Status))))
                Dim result As WdsCopyGroupResult = If(String.IsNullOrEmpty(job.ResultJson), Nothing, SdsRestClient.FromJson(Of WdsCopyGroupResult)(job.ResultJson))
                If result IsNot Nothing Then
                    For Each warning As String In result.Warnings
                        Log(WdsMigrationLevel.Warning, warning)
                    Next
                End If
                Return True
            Catch ex As SdsApiException When ex.StatusCode = HttpStatusCode.Conflict
                ' The folder exists, or WDS stopped meanwhile: the server says which.
                Skipped(label & ": " & Ui.DescribeError(ex))
            Catch ex As Exception
                Failed(label, ex)
            End Try
            Return False
        End Function

        ''' <summary>Gives the registered images their WDS name, description, state, priority and permissions.</summary>
        Private Async Function FinishGroupAsync(group As WdsImageGroup) As Task
            Try
                If group.Acl IsNot Nothing Then Await m_api.SetImageGroupAclAsync(group.Name, group.Acl)
            Catch ex As Exception
                Failed(Loc.Format("PermissionsImageGroup.Label", group.Name), ex)
            End Try

            Dim registered As List(Of ImageDto) = Await m_api.GetImagesAsync(group.Name)
            Dim selected As List(Of WdsInstallImage) = group.Images.Where(Function(i As WdsInstallImage) m_options.Images.Contains(i)).ToList()
            For Each image As WdsInstallImage In selected
                Dim sds As ImageDto = registered.FirstOrDefault(Function(r As ImageDto) String.Equals(r.FileName, image.FileName, StringComparison.OrdinalIgnoreCase))
                Dim label As String = String.Format("{0}\{1}", group.Name, image.FileName)
                If sds Is Nothing Then
                    Failed(label, New InvalidOperationException(Loc("SDSDidNotRegisterCopied.Message")))
                    Continue For
                End If
                Try
                    Dim body As New JObject From {
                        {"name", image.Name},
                        {"description", If(image.Description, "")},
                        {"enabled", image.Enabled}}
                    If Not image.PriorityDefaulted Then body("priority") = CInt(Math.Min(Integer.MaxValue, image.Priority))
                    Await m_api.UpdateImageAsync(sds.Id, body)
                    If image.Acl IsNot Nothing Then Await m_api.SetImageAclAsync(sds.Id, image.Acl)
                    Dim filters As List(Of ImageFilterDto) = ImageFilters(image, label)
                    If filters.Count > 0 Then Await m_api.SetImageFiltersAsync(sds.Id, filters)
                    Dim extras As New List(Of String)()
                    If image.HasUnattend Then extras.Add(Loc("UnattendFile.Label"))
                    If filters.Count > 0 Then extras.Add(Loc.Format("ImageFilterS.Label", filters.Count))
                    Done(Loc.Format("InstallImage.Message", image.Name, label, If(extras.Count = 0, "", Loc.Format("With.Label", If(extras.Count = 2, Loc.Format("And.Label", extras(0), extras(1)), extras(0))))))
                Catch ex As Exception
                    Failed(label, ex)
                End Try
            Next

            If selected.Count > 0 AndAlso selected.Count < group.Images.Count Then
                ' Res.RWM still holds the files of the images left out; compaction drops them.
                Try
                    Dim job As Job = Await WaitForJobAsync(Await m_api.CompactImageGroupAsync(group.Name), CancellationToken.None)
                    Log(If(job.Status = "Succeeded", WdsMigrationLevel.Info, WdsMigrationLevel.Warning), Loc.Format("ResRWMCompacted.Message", group.Name, Ui.DescribeValue("JobStatus", job.Status)))
                Catch ex As Exception
                    Log(WdsMigrationLevel.Warning, Loc.Format("ResRWMCouldNotCompacted.Message", group.Name, Ui.DescribeError(ex)))
                End Try
            End If
            If selected.Count = 0 Then Done(Loc.Format("ImageGroupEmpty.Message", group.Name))
        End Function

        ''' <summary>The WDS image filters of an image as SDS ones; types SDS does not know are logged and left out.</summary>
        Private Function ImageFilters(image As WdsInstallImage, label As String) As List(Of ImageFilterDto)
            Dim filters As New List(Of ImageFilterDto)()
            For Each f As WdsFilter In image.Filters
                Dim type As String = SdsEnums.ImageFilterTypes.FirstOrDefault(Function(t As String) String.Equals(t, f.Type, StringComparison.OrdinalIgnoreCase))
                If type Is Nothing Then
                    Log(WdsMigrationLevel.Warning, Loc.Format("SDSHasNoImageFilter.Message", label, f.Type))
                ElseIf f.Values.Count = 0 Then
                    Log(WdsMigrationLevel.Warning, Loc.Format("ImageFilterHasNoValues.Message", label, f.Type))
                Else
                    filters.Add(New ImageFilterDto With {.Type = type, .Policy = f.Policy, .Values = New List(Of String)(f.Values)})
                End If
            Next
            Return filters
        End Function

        Private Async Function MigrateBootImageAsync(cancellationToken As CancellationToken) As Task
            Dim boot As WdsBootImage = m_options.BootImage
            Try
                Log(WdsMigrationLevel.Info, Loc.Format("ServerCopyingBootImage.Message", boot.FileName, boot.Architecture))
                Dim job As Job = Await WaitForJobAsync(Await m_api.UseWdsBootImageAsync(boot.Architecture, boot.FileName), CancellationToken.None, AddressOf ReportStagePercent)
                If job.Status <> "Succeeded" Then Throw New InvalidOperationException(If(job.Error, Loc.Format("CopyJobEndedStatus.Message", Ui.DescribeValue("JobStatus", job.Status))))
                Done(Loc.Format("BootImageNowSDSBoot.Message", boot.Name))
            Catch ex As Exception When Not TypeOf ex Is OperationCanceledException
                Failed(Loc("BootImage.Label"), ex)
            End Try
        End Function

#End Region

#Region "Drivers"

        Private Async Function MigrateDriverGroupsAsync(cancellationToken As CancellationToken) As Task
            For Each g As DriverGroupDto In Await m_api.GetDriverGroupsAsync()
                m_sdsDriverGroups.Add(g.Name)
            Next
            For Each group As WdsDriverGroup In m_inventory.DriverGroups.Where(Function(g As WdsDriverGroup) m_options.DriverGroups.Contains(g))
                cancellationToken.ThrowIfCancellationRequested()
                If m_sdsDriverGroups.Contains(group.Name) Then
                    Skipped(Loc.Format("DriverGroupAlreadyExistsSDS.Message", group.Name))
                    Continue For
                End If
                Try
                    Dim filters As New List(Of DriverFilterDto)()
                    For Each f As WdsFilter In group.Filters
                        Dim filter As DriverFilterDto = DriverFilter(group.Name, f)
                        If filter IsNot Nothing Then filters.Add(filter)
                    Next
                    Await m_api.CreateDriverGroupAsync(New DriverGroupRequest With {
                        .Name = group.Name,
                        .Enabled = group.Enabled,
                        .Applicability = If(String.Equals(group.Applicability, "All", StringComparison.OrdinalIgnoreCase), "All", "Matching"),
                        .Filters = filters})
                    m_sdsDriverGroups.Add(group.Name)
                    Done(Loc.Format("DriverGroupFilterS.Message", group.Name, filters.Count))
                Catch ex As Exception When Not TypeOf ex Is OperationCanceledException
                    Failed(Loc.Format("DriverGroup.Label", group.Name), ex)
                End Try
            Next
        End Function

        ''' <summary>
        ''' A WDS driver group filter as an SDS one, or Nothing (logged) when SDS has no such type
        ''' or operator. WDS names install images by id; SDS takes image names too, so the ids
        ''' become the names of the images they stand for.
        ''' </summary>
        Private Function DriverFilter(groupName As String, f As WdsFilter) As DriverFilterDto
            Dim type As String = SdsEnums.DriverFilterTypes.FirstOrDefault(Function(t As String) String.Equals(t, f.Type, StringComparison.OrdinalIgnoreCase))
            If type Is Nothing Then
                Log(WdsMigrationLevel.Warning, Loc.Format("DriverGroupSDSHasNo.Message", groupName, f.Type))
                Return Nothing
            End If
            If f.Policy <> "Include" AndAlso f.Policy <> "Exclude" Then
                Log(WdsMigrationLevel.Warning, Loc.Format("DriverGroupFilterUsesWDS.Message", groupName, f.Type, f.Policy))
                Return Nothing
            End If
            Dim values As New List(Of String)()
            For Each value As String In f.Values
                If type = "InstallImage" Then
                    Dim id As String = value
                    Dim image As WdsInstallImage = m_inventory.InstallImages.FirstOrDefault(Function(i As WdsInstallImage) String.Equals(i.Id, id, StringComparison.OrdinalIgnoreCase))
                    If image Is Nothing Then
                        Log(WdsMigrationLevel.Warning, Loc.Format("DriverGroupInstallImageFilter.Message", groupName, id))
                    ElseIf Not values.Contains(image.Name) Then
                        values.Add(image.Name)
                    End If
                Else
                    values.Add(value)
                End If
            Next
            If values.Count = 0 Then
                Log(WdsMigrationLevel.Warning, Loc.Format("DriverGroupFilterHasNo.Message", groupName, f.Type))
                Return Nothing
            End If
            Return New DriverFilterDto With {.Type = type, .Policy = f.Policy, .Values = values}
        End Function

        Private Async Function MigrateDriverPackagesAsync(cancellationToken As CancellationToken) As Task
            If m_sdsDriverGroups.Count = 0 Then
                For Each g As DriverGroupDto In Await m_api.GetDriverGroupsAsync()
                    m_sdsDriverGroups.Add(g.Name)
                Next
            End If
            Dim existing As List(Of DriverPackageDto) = Await m_api.GetDriversAsync()
            Dim packages As List(Of WdsDriverPackage) = m_inventory.DriverPackages.Where(Function(p As WdsDriverPackage) m_options.DriverPackages.Contains(p)).ToList()
            For index As Integer = 0 To packages.Count - 1
                cancellationToken.ThrowIfCancellationRequested()
                ReportStagePercent(index * 100 \ packages.Count)
                Dim package As WdsDriverPackage = packages(index)
                Dim arch As String = SdsArchitecture(package.Architecture)
                Dim groups As List(Of String) = package.Groups.Where(Function(g As String) m_sdsDriverGroups.Contains(g)).ToList()
                Try
                    Dim same As DriverPackageDto = existing.FirstOrDefault(Function(d As DriverPackageDto)
                                                                              Return String.Equals(d.InfName, Path.GetFileName(package.InfPath), StringComparison.OrdinalIgnoreCase) AndAlso
                                                                                     String.Equals(d.Version, package.Version, StringComparison.OrdinalIgnoreCase) AndAlso
                                                                                     String.Equals(d.Architecture, arch, StringComparison.OrdinalIgnoreCase)
                                                                          End Function)
                    If same IsNot Nothing Then
                        For Each g As String In groups
                            Await m_api.AddDriverGroupPackagesAsync(g, {same.Id})
                        Next
                        Skipped(Loc.Format("DriverPackageAlreadySDS.Message", package.Name, If(groups.Count > 0, Loc.Format("Added.Label", String.Join(", ", groups)), "")))
                        Continue For
                    End If

                    Dim body As New JObject From {
                        {"sourcePath", package.InfPath},
                        {"architectures", If(arch Is Nothing, DirectCast(JValue.CreateNull(), JToken), New JArray(arch))},
                        {"driverGroups", New JArray(groups)},
                        {"enabled", package.Enabled}}
                    Dim job As Job = Await WaitForJobAsync(Await m_api.ImportDriversAsync(body, Nothing), cancellationToken)
                    If job.Status <> "Succeeded" Then Throw New InvalidOperationException(If(job.Error, Loc.Format("ImportJobEndedStatus.Message", Ui.DescribeValue("JobStatus", job.Status))))
                    Done(Loc.Format("DriverPackage.Message", package.Name, If(groups.Count > 0, Loc.Format("In.Label", String.Join(", ", groups)), "")))
                Catch ex As Exception When Not TypeOf ex Is OperationCanceledException
                    Failed(Loc.Format("DriverPackage.Label", package.Name), ex)
                End Try
            Next
        End Function

#End Region

#Region "Devices and multicast"

        Private Async Function MigrateClientsAsync(cancellationToken As CancellationToken) As Task
            Dim existing As List(Of ComputerDto) = Await m_api.GetComputersAsync()
            For Each client As WdsClient In m_inventory.Clients.Where(Function(c As WdsClient) m_options.Clients.Contains(c))
                cancellationToken.ThrowIfCancellationRequested()
                Dim label As String = Loc.Format("Device.Label", client.Name, client.DeviceId)
                Dim id As String = If(client.DeviceId, "").Replace("{", "").Replace("}", "").Replace("-", "").Replace(":", "").Trim()
                Dim mac As String = If(id.Length = 12, id, Nothing)
                Dim smbiosGuid As String = Nothing
                Dim parsed As Guid
                If id.Length = 32 AndAlso Guid.TryParse(id, parsed) Then smbiosGuid = parsed.ToString("D")
                If String.IsNullOrWhiteSpace(client.Name) OrElse (mac Is Nothing AndAlso smbiosGuid Is Nothing) Then
                    Skipped(Loc.Format("NoNameNoMACAddress.Message", label))
                    Continue For
                End If
                If existing.Any(Function(c As ComputerDto) String.Equals(c.Name, client.Name, StringComparison.OrdinalIgnoreCase) OrElse
                                                         (mac IsNot Nothing AndAlso String.Equals(Hex(c.MacAddress), mac, StringComparison.OrdinalIgnoreCase)) OrElse
                                                         (smbiosGuid IsNot Nothing AndAlso String.Equals(Hex(c.SmbiosGuid), Hex(smbiosGuid), StringComparison.OrdinalIgnoreCase))) Then
                    Skipped(Loc.Format("AlreadyKnownComputerSDS.Message", label))
                    Continue For
                End If
                Try
                    If client.UnattendXml Is Nothing AndAlso Not String.IsNullOrWhiteSpace(client.UnattendFile) Then
                        Log(WdsMigrationLevel.Warning, Loc.Format("ClientUnattendFileCouldNot.Message", label, client.UnattendFile))
                    End If
                    Dim body As New JObject From {
                        {"name", client.Name},
                        {"macAddress", mac},
                        {"smbiosGuid", smbiosGuid},
                        {"description", "Migrated from WDS"},
                        {"joinDomain", client.JoinDomain},
                        {"domain", client.Domain},
                        {"organizationalUnit", client.OrganizationalUnit},
                        {"user", client.User},
                        {"joinRights", client.JoinRights},
                        {"referralServer", client.ReferralServer},
                        {"bootProgram", client.BootProgram},
                        {"bootImagePath", client.BootImagePath},
                        {"imageGroup", client.Group},
                        {"clientUnattend", client.UnattendXml}}
                    Await m_api.CreateComputerAsync(body)
                    Done(label & ".")
                Catch ex As Exception When Not TypeOf ex Is OperationCanceledException
                    Failed(label, ex)
                End Try
            Next
        End Function

        Private Async Function MigrateTransmissionsAsync(cancellationToken As CancellationToken) As Task
            Dim images As List(Of ImageDto) = Await m_api.GetImagesAsync()
            For Each t As WdsTransmission In m_inventory.Transmissions.Where(Function(x As WdsTransmission) m_options.Transmissions.Contains(x))
                cancellationToken.ThrowIfCancellationRequested()
                Dim label As String = Loc.Format("Transmission.Label", t.Name)
                Dim image As ImageDto = images.FirstOrDefault(Function(i As ImageDto) String.Equals(i.GroupName, t.ImageGroup, StringComparison.OrdinalIgnoreCase) AndAlso String.Equals(i.FileName, t.FileName, StringComparison.OrdinalIgnoreCase))
                If image Is Nothing Then
                    Skipped(Loc.Format("ImageNotSDS.Message", label, t.ImageGroup, t.FileName))
                    Continue For
                End If
                Try
                    Dim body As New JObject From {
                        {"name", t.Name},
                        {"installImageId", image.Id},
                        {"type", t.Type},
                        {"startClientThreshold", If(t.ClientThreshold.HasValue, CType(t.ClientThreshold.Value, JToken), JValue.CreateNull())},
                        {"startTimeUtc", If(t.StartTime.HasValue, CType(t.StartTime.Value.ToUniversalTime(), JToken), JValue.CreateNull())}}
                    Await m_api.CreateTransmissionAsync(body)
                    Done(label & ".")
                Catch ex As Exception When Not TypeOf ex Is OperationCanceledException
                    Failed(label, ex)
                End Try
            Next
        End Function

        Private Async Function StopWdsAsync(cancellationToken As CancellationToken) As Task
            Try
                Dim result As WdsStopResult = Await m_api.StopWdsAsync()
                Done(Loc("WDSServiceStoppedDisabledWDS.Message"))
                ' SharpPXE could not bind UDP 67, 69 and 4011 while WDS held them.
                If result IsNot Nothing AndAlso result.PxeServerRestarted Then Done(Loc("SharpPXEServiceWasRestartedCan.Message"))
                If result IsNot Nothing AndAlso Not String.IsNullOrEmpty(result.Warning) Then
                    Failed(Loc("RestartingSharpPXEServiceRestartHand.Message"), New InvalidOperationException(result.Warning))
                End If
            Catch ex As Exception
                Failed(Loc("StoppingWDSService.Label"), ex)
            End Try
        End Function

#End Region

#Region "Helpers"

        Private Async Function WaitForJobAsync(job As Job, cancellationToken As CancellationToken, Optional progress As Action(Of Integer) = Nothing) As Task(Of Job)
            Do While job IsNot Nothing AndAlso Not job.IsFinished
                Await Task.Delay(1000, cancellationToken)
                job = Await m_api.GetJobAsync(job.Id)
                If progress IsNot Nothing Then progress(job.Progress)
            Loop
            Return job
        End Function

        ''' <summary>SDS architecture of a WDS one; Nothing when SDS has no such clients.</summary>
        Private Shared Function SdsArchitecture(wds As String) As String
            Select Case If(wds, "").ToLowerInvariant()
                Case "x86" : Return "x86"
                Case "x64", "amd64" : Return "amd64"
                Case "arm64" : Return "arm64"
                Case Else : Return Nothing
            End Select
        End Function

        Private Shared Function Hex(value As String) As String
            Return New String(If(value, "").Where(Function(c As Char) Uri.IsHexDigit(c)).ToArray())
        End Function

        Private Sub ReportStagePercent(percent As Integer)
            Dim overall As Integer = (m_stage * 100 + Math.Max(0, Math.Min(100, percent))) \ m_stageCount
            m_progress.Report(New WdsMigrationEvent With {.Percent = overall})
        End Sub

        Private Sub Log(level As WdsMigrationLevel, message As String)
            m_progress.Report(New WdsMigrationEvent With {.Level = level, .Message = message})
        End Sub

        Private Sub Done(message As String)
            m_summary.Migrated += 1
            Log(WdsMigrationLevel.Success, message)
        End Sub

        Private Sub Skipped(message As String)
            m_summary.Skipped += 1
            Log(WdsMigrationLevel.Warning, message)
        End Sub

        Private Sub Failed(what As String, ex As Exception)
            m_summary.Failed += 1
            Log(WdsMigrationLevel.Error, what & ": " & Ui.DescribeError(ex))
        End Sub

#End Region

    End Class

End Namespace
