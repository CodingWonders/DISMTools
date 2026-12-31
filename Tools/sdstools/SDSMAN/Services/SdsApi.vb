Imports System.Net
Imports System.Net.Http
Imports System.Threading
Imports Newtonsoft.Json.Linq
Imports SdsManager.Api
Imports SdsManager.Api.Models

Namespace Services

    ''' <summary>
    ''' Typed calls of the SDS management API, one method per endpoint, over the session's
    ''' <see cref="SdsRestClient"/>. Request bodies the pages build from their forms are passed
    ''' as <see cref="JObject"/> with camelCase keys, the same shape the web console sends.
    ''' </summary>
    Public NotInheritable Class SdsApi

        Private ReadOnly m_client As SdsRestClient

        Public Sub New(client As SdsRestClient)
            If client Is Nothing Then Throw New ArgumentNullException("client")
            m_client = client
        End Sub

        Public ReadOnly Property Client As SdsRestClient
            Get
                Return m_client
            End Get
        End Property

#Region "Helpers"

        ''' <summary>Escapes one path segment (group names may contain spaces).</summary>
        Public Shared Function Seg(value As Object) As String
            Return Uri.EscapeDataString(Convert.ToString(value, Globalization.CultureInfo.InvariantCulture))
        End Function

        ''' <summary>Builds "?a=1&amp;b=2" from name/value pairs, leaving out empty values.</summary>
        Public Shared Function Query(ParamArray pairs As Object()) As String
            Dim parts As New List(Of String)
            For i As Integer = 0 To pairs.Length - 2 Step 2
                Dim value As Object = pairs(i + 1)
                If value Is Nothing Then Continue For
                Dim text As String
                If TypeOf value Is Boolean Then
                    text = If(CBool(value), "true", "false")
                ElseIf TypeOf value Is DateTime Then
                    text = CDate(value).ToUniversalTime().ToString("o", Globalization.CultureInfo.InvariantCulture)
                Else
                    text = Convert.ToString(value, Globalization.CultureInfo.InvariantCulture)
                End If
                If String.IsNullOrEmpty(text) Then Continue For
                parts.Add(Uri.EscapeDataString(CStr(pairs(i))) & "=" & Uri.EscapeDataString(text))
            Next
            Return If(parts.Count = 0, String.Empty, "?" & String.Join("&", parts))
        End Function

        ''' <summary>GET that answers Nothing on 404 (optional resources such as unattend files).</summary>
        Private Async Function GetOptionalTextAsync(path As String) As Task(Of String)
            Try
                Return Await m_client.GetAsync(Of String)(path)
            Catch ex As SdsApiException When ex.StatusCode = HttpStatusCode.NotFound
                Return Nothing
            End Try
        End Function

        ''' <summary>DELETE that ignores 404 (removing something already gone).</summary>
        Private Async Function DeleteOptionalAsync(path As String) As Task
            Try
                Await m_client.DeleteAsync(path)
            Catch ex As SdsApiException When ex.StatusCode = HttpStatusCode.NotFound
            End Try
        End Function

        ''' <summary>Saves an unattend file, or removes it when <paramref name="xml"/> is empty.</summary>
        Private Function SetOptionalXmlAsync(path As String, xml As String) As Task
            If String.IsNullOrWhiteSpace(xml) Then Return DeleteOptionalAsync(path)
            Return m_client.PutAsync(Of String)(path, xml.Trim())
        End Function

#End Region

#Region "Server"

        Public Function GetServerAsync() As Task(Of ServerStatus)
            Return m_client.GetAsync(Of ServerStatus)("api/server")
        End Function

        Public Function GetSettingsAsync() As Task(Of JObject)
            Return m_client.GetAsync(Of JObject)("api/server/settings")
        End Function

        Public Function SaveSettingsAsync(settings As JObject) As Task(Of JObject)
            Return m_client.PutAsync(Of JObject)("api/server/settings", settings)
        End Function

        Public Function ReconcileAsync() As Task(Of ReconcileReport)
            Return m_client.PostAsync(Of ReconcileReport)("api/server/reconcile")
        End Function

        Public Function GetServerClientUnattendAsync(architecture As String) As Task(Of String)
            Return GetOptionalTextAsync("api/server/client-unattend/" & Seg(architecture))
        End Function

        Public Function SetServerClientUnattendAsync(architecture As String, xml As String) As Task
            Return SetOptionalXmlAsync("api/server/client-unattend/" & Seg(architecture), xml)
        End Function

#End Region

#Region "Migration from WDS"

        ''' <summary>Reading or stopping WDS can take minutes.</summary>
        Private Shared ReadOnly WdsTimeout As TimeSpan = TimeSpan.FromMinutes(5)

        ''' <summary>The WDS role of the SDS server machine; Nothing when the SDS server is too old to tell.</summary>
        Public Async Function GetWdsStatusAsync() As Task(Of WdsStatus)
            Try
                Return Await m_client.GetAsync(Of WdsStatus)("api/server/wds")
            Catch ex As SdsApiException When ex.StatusCode = HttpStatusCode.NotFound
                Return Nothing
            End Try
        End Function

        Public Function GetWdsInventoryAsync() As Task(Of WdsInventory)
            Return m_client.SendAsync(Of WdsInventory)(HttpMethod.Get, "api/server/wds/inventory", Nothing, Nothing, WdsTimeout)
        End Function

        ''' <summary>Copies a WDS image group, with the named metadata WIMs, to SDS and registers it.</summary>
        Public Function CopyWdsImageGroupAsync(group As String, fileNames As IEnumerable(Of String)) As Task(Of Job)
            Return m_client.PostAsync(Of Job)("api/server/wds/image-groups/" & Seg(group) & "/copy", New JObject From {{"images", New JArray(fileNames.ToArray())}})
        End Function

        Public Function UseWdsBootImageAsync(architecture As String, fileName As String) As Task(Of Job)
            Return m_client.PostAsync(Of Job)("api/server/wds/boot-image", New JObject From {{"architecture", architecture}, {"fileName", fileName}})
        End Function

        Public Function StopWdsAsync() As Task(Of WdsStopResult)
            Return m_client.SendAsync(Of WdsStopResult)(HttpMethod.Post, "api/server/wds/stop", Nothing, Nothing, WdsTimeout)
        End Function

#End Region

#Region "Jobs and uploads"

        Public Function GetJobsAsync(Optional take As Integer = 100) As Task(Of List(Of Job))
            Return m_client.GetAsync(Of List(Of Job))("api/jobs" & Query("take", take))
        End Function

        Public Function GetJobAsync(id As String) As Task(Of Job)
            Return m_client.GetAsync(Of Job)("api/jobs/" & Seg(id))
        End Function

        Public Function DownloadJobFileAsync(id As String, destinationFile As String, progress As IProgress(Of Integer), cancellationToken As CancellationToken) As Task
            Return m_client.DownloadAsync("api/jobs/" & Seg(id) & "/file", destinationFile, progress, cancellationToken)
        End Function

        ''' <summary>Sends a local file to the server's upload area; the id goes to add, replace or import.</summary>
        Public Async Function UploadAsync(localFile As String, progress As IProgress(Of Integer), cancellationToken As CancellationToken) As Task(Of UploadResult)
            Using stream As New IO.FileStream(localFile, IO.FileMode.Open, IO.FileAccess.Read, IO.FileShare.Read, 81920, useAsync:=True)
                Return Await m_client.UploadAsync(Of UploadResult)("api/uploads" & Query("fileName", IO.Path.GetFileName(localFile)), stream, progress, cancellationToken)
            End Using
        End Function

        Public Function DeleteUploadAsync(uploadId As String) As Task
            Return DeleteOptionalAsync("api/uploads/" & Seg(uploadId))
        End Function

#End Region

#Region "Image groups and images"

        Public Function GetImageGroupsAsync() As Task(Of List(Of ImageGroupDto))
            Return m_client.GetAsync(Of List(Of ImageGroupDto))("api/image-groups")
        End Function

        Public Function CreateImageGroupAsync(body As JObject) As Task(Of ImageGroupDto)
            Return m_client.PostAsync(Of ImageGroupDto)("api/image-groups", body)
        End Function

        Public Function UpdateImageGroupAsync(name As String, body As JObject) As Task(Of ImageGroupDto)
            Return m_client.PatchAsync(Of ImageGroupDto)("api/image-groups/" & Seg(name), body)
        End Function

        Public Function DeleteImageGroupAsync(name As String, force As Boolean) As Task
            Return m_client.DeleteAsync("api/image-groups/" & Seg(name) & Query("force", If(force, CObj(True), Nothing)))
        End Function

        Public Function CompactImageGroupAsync(name As String) As Task(Of Job)
            Return m_client.PostAsync(Of Job)("api/image-groups/" & Seg(name) & "/compact")
        End Function

        Public Function GetImageGroupAclAsync(name As String) As Task(Of AclDto)
            Return m_client.GetAsync(Of AclDto)("api/image-groups/" & Seg(name) & "/acl")
        End Function

        Public Function SetImageGroupAclAsync(name As String, acl As AclDto) As Task(Of AclDto)
            Return m_client.PutAsync(Of AclDto)("api/image-groups/" & Seg(name) & "/acl", acl)
        End Function

        Public Function GetImagesAsync(Optional group As String = Nothing) As Task(Of List(Of ImageDto))
            Return m_client.GetAsync(Of List(Of ImageDto))("api/images" & Query("group", group))
        End Function

        Public Function InspectAsync(sourcePath As String, uploadId As String) As Task(Of List(Of WimImageInfo))
            Return m_client.PostAsync(Of List(Of WimImageInfo))("api/images/inspect" & Query("uploadId", uploadId), New JObject From {{"sourcePath", sourcePath}})
        End Function

        Public Function AddImagesAsync(group As String, body As JObject, uploadId As String) As Task(Of Job)
            Return m_client.PostAsync(Of Job)("api/image-groups/" & Seg(group) & "/images" & Query("uploadId", uploadId), body)
        End Function

        Public Function UpdateImageAsync(id As Integer, body As JObject) As Task(Of ImageDto)
            Return m_client.PatchAsync(Of ImageDto)("api/images/" & id, body)
        End Function

        Public Function DeleteImageAsync(id As Integer) As Task
            Return m_client.DeleteAsync("api/images/" & id)
        End Function

        Public Function ExportImageAsync(id As Integer, body As JObject) As Task(Of Job)
            Return m_client.PostAsync(Of Job)("api/images/" & id & "/export", body)
        End Function

        ''' <summary>Copies (or with <paramref name="move"/>, moves) an image to another group.</summary>
        Public Function CopyImageAsync(id As Integer, move As Boolean, body As JObject) As Task(Of Job)
            Return m_client.PostAsync(Of Job)("api/images/" & id & If(move, "/move", "/copy"), body)
        End Function

        Public Function ReplaceImageAsync(id As Integer, body As JObject, uploadId As String) As Task(Of Job)
            Return m_client.PostAsync(Of Job)("api/images/" & id & "/replace" & Query("uploadId", uploadId), body)
        End Function

        Public Function GetImageUnattendAsync(id As Integer) As Task(Of String)
            Return GetOptionalTextAsync("api/images/" & id & "/unattend")
        End Function

        Public Function SetImageUnattendAsync(id As Integer, xml As String) As Task
            Return SetOptionalXmlAsync("api/images/" & id & "/unattend", xml)
        End Function

        Public Function GetImageAclAsync(id As Integer) As Task(Of AclDto)
            Return m_client.GetAsync(Of AclDto)("api/images/" & id & "/acl")
        End Function

        Public Function SetImageAclAsync(id As Integer, acl As AclDto) As Task(Of AclDto)
            Return m_client.PutAsync(Of AclDto)("api/images/" & id & "/acl", acl)
        End Function

        Public Function GetImageFiltersAsync(id As Integer) As Task(Of List(Of ImageFilterDto))
            Return m_client.GetAsync(Of List(Of ImageFilterDto))("api/images/" & id & "/filters")
        End Function

        ''' <summary>Replaces the image filters; an empty list removes them.</summary>
        Public Function SetImageFiltersAsync(id As Integer, filters As List(Of ImageFilterDto)) As Task(Of List(Of ImageFilterDto))
            Return m_client.PutAsync(Of List(Of ImageFilterDto))("api/images/" & id & "/filters", filters)
        End Function

#End Region

#Region "Drivers"

        Public Function GetDriversAsync(Optional architecture As String = Nothing, Optional driverClass As String = Nothing, Optional group As String = Nothing, Optional search As String = Nothing, Optional enabled As Boolean? = Nothing) As Task(Of List(Of DriverPackageDto))
            Return m_client.GetAsync(Of List(Of DriverPackageDto))("api/drivers" & Query("architecture", architecture, "class", driverClass, "group", group, "search", search, "enabled", If(enabled.HasValue, CObj(enabled.Value), Nothing)))
        End Function

        Public Function GetDriverAsync(id As String) As Task(Of DriverPackageDto)
            Return m_client.GetAsync(Of DriverPackageDto)("api/drivers/" & Seg(id))
        End Function

        Public Function UpdateDriverAsync(id As String, body As JObject) As Task(Of DriverPackageDto)
            Return m_client.PatchAsync(Of DriverPackageDto)("api/drivers/" & Seg(id), body)
        End Function

        Public Function DeleteDriverAsync(id As String) As Task
            Return m_client.DeleteAsync("api/drivers/" & Seg(id))
        End Function

        Public Function ImportDriversAsync(body As JObject, uploadId As String) As Task(Of Job)
            Return m_client.PostAsync(Of Job)("api/drivers/import" & Query("uploadId", uploadId), body)
        End Function

        Public Function GetDriverGroupsAsync() As Task(Of List(Of DriverGroupDto))
            Return m_client.GetAsync(Of List(Of DriverGroupDto))("api/driver-groups")
        End Function

        Public Function CreateDriverGroupAsync(body As DriverGroupRequest) As Task(Of DriverGroupDto)
            Return m_client.PostAsync(Of DriverGroupDto)("api/driver-groups", body)
        End Function

        Public Function UpdateDriverGroupAsync(name As String, body As DriverGroupRequest) As Task(Of DriverGroupDto)
            Return m_client.PutAsync(Of DriverGroupDto)("api/driver-groups/" & Seg(name), body)
        End Function

        Public Function DeleteDriverGroupAsync(name As String) As Task
            Return m_client.DeleteAsync("api/driver-groups/" & Seg(name))
        End Function

        Public Function GetDriverGroupPackagesAsync(name As String) As Task(Of List(Of DriverPackageDto))
            Return m_client.GetAsync(Of List(Of DriverPackageDto))("api/driver-groups/" & Seg(name) & "/packages")
        End Function

        Public Function AddDriverGroupPackagesAsync(name As String, packageIds As IEnumerable(Of String)) As Task(Of DriverGroupDto)
            Return m_client.PostAsync(Of DriverGroupDto)("api/driver-groups/" & Seg(name) & "/packages", New DriverGroupMembershipRequest With {.PackageIds = packageIds.ToList()})
        End Function

        Public Function RemoveDriverGroupPackagesAsync(name As String, packageIds As IEnumerable(Of String)) As Task(Of DriverGroupDto)
            Return m_client.PostAsync(Of DriverGroupDto)("api/driver-groups/" & Seg(name) & "/packages/remove", New DriverGroupMembershipRequest With {.PackageIds = packageIds.ToList()})
        End Function

#End Region

#Region "Computers and pending devices"

        Public Function GetComputersAsync(Optional search As String = Nothing) As Task(Of List(Of ComputerDto))
            Return m_client.GetAsync(Of List(Of ComputerDto))("api/computers" & Query("search", search))
        End Function

        Public Function CreateComputerAsync(body As JObject) As Task(Of ComputerDto)
            Return m_client.PostAsync(Of ComputerDto)("api/computers", body)
        End Function

        Public Function UpdateComputerAsync(id As Integer, body As JObject) As Task(Of ComputerDto)
            Return m_client.PutAsync(Of ComputerDto)("api/computers/" & id, body)
        End Function

        Public Function DeleteComputerAsync(id As Integer, deleteFromDirectory As Boolean) As Task
            Return m_client.DeleteAsync("api/computers/" & id & Query("deleteFromDirectory", If(deleteFromDirectory, CObj(True), Nothing)))
        End Function

        Public Function SyncComputerAsync(id As Integer) As Task(Of ComputerDto)
            Return m_client.PostAsync(Of ComputerDto)("api/computers/" & id & "/sync")
        End Function

        Public Function GetComputerUnattendAsync(id As Integer) As Task(Of String)
            Return GetOptionalTextAsync("api/computers/" & id & "/unattend")
        End Function

        Public Function GetPendingDevicesAsync(Optional status As String = Nothing) As Task(Of List(Of PendingDeviceDto))
            Return m_client.GetAsync(Of List(Of PendingDeviceDto))("api/pending-devices" & Query("status", status))
        End Function

        Public Function ApprovePendingAsync(requestId As Long, body As JObject) As Task(Of PendingDeviceDto)
            Return m_client.PostAsync(Of PendingDeviceDto)("api/pending-devices/" & requestId & "/approve", body)
        End Function

        Public Function ApproveAllPendingAsync(body As JObject) As Task(Of List(Of PendingDeviceDto))
            Return m_client.PostAsync(Of List(Of PendingDeviceDto))("api/pending-devices/approve-all", body)
        End Function

        Public Function RejectPendingAsync(requestId As Long, message As String) As Task(Of PendingDeviceDto)
            Return m_client.PostAsync(Of PendingDeviceDto)("api/pending-devices/" & requestId & "/reject", New JObject From {{"message", message}})
        End Function

        Public Function DeletePendingAsync(requestId As Long) As Task
            Return m_client.DeleteAsync("api/pending-devices/" & requestId)
        End Function

        ''' <summary>Deletes every record, or those with <paramref name="status"/>. Returns the number deleted when the server says.</summary>
        Public Async Function DeletePendingRecordsAsync(status As String) As Task(Of Integer?)
            Dim answer As JObject = Await m_client.SendAsync(Of JObject)(HttpMethod.Delete, "api/pending-devices" & Query("status", status), Nothing)
            If answer IsNot Nothing AndAlso answer("deleted") IsNot Nothing Then Return answer.Value(Of Integer)("deleted")
            Return Nothing
        End Function

        Public Function GetClientLogsAsync(fromUtc As DateTime?, toUtc As DateTime?, mac As String, computer As String, level As String, take As Integer) As Task(Of List(Of ClientLogEntry))
            Return m_client.GetAsync(Of List(Of ClientLogEntry))("api/client-logs" & Query(
                "from", If(fromUtc.HasValue, CObj(fromUtc.Value), Nothing),
                "to", If(toUtc.HasValue, CObj(toUtc.Value), Nothing),
                "mac", mac, "computer", computer, "level", level, "take", take))
        End Function

#End Region

#Region "Multicast"

        Public Function GetMulticastAsync() As Task(Of List(Of MulticastDto))
            Return m_client.GetAsync(Of List(Of MulticastDto))("api/multicast")
        End Function

        Public Function GetTransmissionAsync(id As Integer) As Task(Of MulticastDto)
            Return m_client.GetAsync(Of MulticastDto)("api/multicast/" & id)
        End Function

        Public Function CreateTransmissionAsync(body As JObject) As Task(Of MulticastDto)
            Return m_client.PostAsync(Of MulticastDto)("api/multicast", body)
        End Function

        Public Function StartTransmissionAsync(id As Integer) As Task(Of MulticastDto)
            Return m_client.PostAsync(Of MulticastDto)("api/multicast/" & id & "/start")
        End Function

        Public Function StopTransmissionAsync(id As Integer) As Task(Of MulticastDto)
            Return m_client.PostAsync(Of MulticastDto)("api/multicast/" & id & "/stop")
        End Function

        Public Function DeleteTransmissionAsync(id As Integer) As Task
            Return m_client.DeleteAsync("api/multicast/" & id)
        End Function

        Public Function DisconnectMulticastClientAsync(id As Integer, clientId As Integer) As Task
            Return m_client.DeleteAsync("api/multicast/" & id & "/clients/" & clientId)
        End Function

#End Region

    End Class

End Namespace
