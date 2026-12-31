Option Strict On

Imports System.Threading
Imports System.Globalization

Namespace Utilities.Mcp

    ''' <summary>
    ''' The services of an image or installation at a given moment
    ''' </summary>
    Public Class McpServiceSnapshot

        ''' <summary>
        ''' A number that is different every time the services are read
        ''' </summary>
        Public Property Version As Long

        Public Property Mode As String

        Public Property MountDir As String

        Public Property ReadAt As DateTimeOffset

        Public Property Services As List(Of WindowsService)

    End Class

    ''' <summary>
    ''' Reads the services of images and installations for MCP clients. Must not run on the UI thread, as it can take some seconds
    ''' </summary>
    Public NotInheritable Class McpServiceReader

        ''' <summary>
        ''' How long the services that were read can be used again to get more pages, in seconds
        ''' </summary>
        Private Const CacheSeconds As Integer = 120

        ''' <summary>
        ''' How many times the services may have changed, and how many there were when they were read
        ''' </summary>
        Private Shared Changes As Integer
        Private Shared SnapshotChanges As Integer

        Private Shared ReadOnly SyncRoot As New Object()
        Private Shared LastSnapshot As McpServiceSnapshot
        Private Shared LastVersion As Long

        Private Sub New()
        End Sub

        ''' <summary>
        ''' Gets the services
        ''' </summary>
        ''' <param name="Mode">What the window is managing (see McpModes)</param>
        ''' <param name="MountDir">The mount directory of the image, or the drive of the installation</param>
        ''' <param name="AllowsRecent">Whether services read a moment ago are good enough. Plans need them as they are now</param>
        ''' <remarks>Throws an McpException with load_failed when any of them could not be read, as an incomplete list looks like a complete one</remarks>
        Public Shared Function Read(Mode As String, MountDir As String, AllowsRecent As Boolean) As McpServiceSnapshot
            ' One at a time: the helper keeps shared data, and the registry of the image is loaded while reading
            SyncLock SyncRoot
                If AllowsRecent AndAlso LastSnapshot IsNot Nothing AndAlso SnapshotChanges = Thread.VolatileRead(Changes) AndAlso LastSnapshot.Mode = Mode AndAlso LastSnapshot.MountDir = MountDir AndAlso
                    (DateTimeOffset.Now - LastSnapshot.ReadAt).Duration().TotalSeconds < CacheSeconds Then Return LastSnapshot
                LastSnapshot = Nothing
                Dim changesBefore As Integer = Thread.VolatileRead(Changes)
                Dim problem As String = Nothing
                Dim services As List(Of WindowsService)
                ' It logs several lines for each service, which takes far longer than reading them
                If Not Debugger.IsAttached Then DynaLog.DisableLogging()
                Try
                    services = WindowsServiceHelper.GetServiceList(MountDir, Mode = McpModes.OnlineInstallation, Sub(reason) problem = reason)
                Finally
                    If Not Debugger.IsAttached Then DynaLog.EnableLogging()
                End Try
                If problem Is Nothing AndAlso services.Count = 0 Then problem = "No services were found."
                If problem IsNot Nothing Then Throw New McpException(McpErrorCodes.LoadFailed, "DISMTools could not read the services: " & problem)
                LastVersion += 1
                LastSnapshot = New McpServiceSnapshot() With {.Version = LastVersion, .Mode = Mode, .MountDir = MountDir, .ReadAt = DateTimeOffset.Now, .Services = services}
                SnapshotChanges = changesBefore
                Return LastSnapshot
            End SyncLock
        End Function

        ''' <summary>
        ''' Forgets the services that were read, after changing them
        ''' </summary>
        Public Shared Sub Forget()
            ' This does not wait for a read in progress, as it is called on the UI thread. What that read gets is not reused
            Interlocked.Increment(Changes)
        End Sub

        ''' <summary>
        ''' Determines whether a service is a driver
        ''' </summary>
        Public Shared Function IsDriver(Service As WindowsService) As Boolean
            Return CInt(Service.Type) > 0 AndAlso (CInt(Service.Type) And 7) <> 0
        End Function

    End Class

    ''' <summary>
    ''' Filters, sorts and splits in pages the services. Does not need the UI thread
    ''' </summary>
    Public Class McpServiceQuery

        Public Const DefaultLimit As Integer = 50
        Public Const MaxLimit As Integer = 200

        ''' <summary>
        ''' The text that the name or display name must have. Nothing for any
        ''' </summary>
        Public Property NameContains As String

        ''' <summary>
        ''' The start types the services can have (see McpEnumNames.ServiceStartTypes). Nothing for any
        ''' </summary>
        Public Property StartTypes As List(Of String)

        Public Property Limit As Nullable(Of Integer)

        Public Property Cursor As String

        ''' <summary>
        ''' Makes sure that the values are valid
        ''' </summary>
        ''' <remarks>Throws an McpException with invalid_argument when they are not</remarks>
        Public Sub Validate()
            If Limit.HasValue AndAlso (Limit.Value < 1 OrElse Limit.Value > MaxLimit) Then Throw New McpException(McpErrorCodes.InvalidArgument, "limit must be between 1 and " & MaxLimit & ".")
            If StartTypes Is Nothing Then Exit Sub
            For Each startType As String In StartTypes
                If Not McpEnumNames.ServiceStartTypes.Contains(startType) Then
                    Throw New McpException(McpErrorCodes.InvalidArgument, "startTypes can only have: " & String.Join(", ", McpEnumNames.ServiceStartTypes) & ".")
                End If
            Next
        End Sub

        Public Function Run(Snapshot As McpServiceSnapshot, Instance As String) As McpServicePage
            Dim sortedTypes As String = If(StartTypes Is Nothing, "", String.Join(",", StartTypes.Distinct().OrderBy(Function(startType) startType, StringComparer.Ordinal)))
            Dim queryText As String = String.Join(vbLf, Instance, "services", sortedTypes, NameContains)
            Dim firstService As Integer = McpCursor.Read(Cursor, Snapshot.Version, queryText)
            Dim matches As List(Of WindowsService) = Snapshot.Services.Where(AddressOf IsMatch).OrderBy(Function(service) service.Name, StringComparer.OrdinalIgnoreCase).ToList()
            Dim page As New McpServicePage() With {
                .ReadAt = Snapshot.ReadAt.ToString("yyyy-MM-ddTHH:mm:sszzz", CultureInfo.InvariantCulture),
                .Total = Snapshot.Services.Count,
                .Matched = matches.Count,
                .Services = matches.Skip(firstService).Take(If(Limit, DefaultLimit)).Select(Function(service) CreateItem(service, Snapshot.Mode)).ToList()
            }
            If firstService + page.Services.Count < matches.Count Then page.NextCursor = McpCursor.Create(Snapshot.Version, queryText, firstService + page.Services.Count)
            Return page
        End Function

        Private Function IsMatch(Service As WindowsService) As Boolean
            If StartTypes IsNot Nothing AndAlso StartTypes.Count > 0 AndAlso Not StartTypes.Contains(McpEnumNames.GetServiceStartType(Service.StartType)) Then Return False
            If String.IsNullOrEmpty(NameContains) Then Return True
            Return {Service.Name, Service.DisplayName}.Any(Function(name) name IsNot Nothing AndAlso name.IndexOf(NameContains, StringComparison.OrdinalIgnoreCase) >= 0)
        End Function

        Private Shared Function CreateItem(Service As WindowsService, Mode As String) As McpServiceItem
            Dim item As New McpServiceItem() With {
                .Name = Service.Name,
                .DisplayName = If(String.IsNullOrEmpty(Service.DisplayName), Nothing, Service.DisplayName),
                .Type = McpEnumNames.GetServiceType(Service.Type),
                .StartType = McpEnumNames.GetServiceStartType(Service.StartType),
                .DelayedStart = Service.DelayedStart,
                .Critical = WindowsServiceHelper.IsCriticalService(Service.Name),
                .DependsOn = If(Service.Dependencies Is Nothing, New List(Of String), Service.Dependencies.Where(Function(dependency) Not String.IsNullOrEmpty(dependency)).ToList())
            }
            ' The program does not read these from the active installation
            If Mode <> McpModes.OnlineInstallation AndAlso Service.SafeModeOptions IsNot Nothing Then
                item.MinimalSafeBoot = Service.SafeModeOptions.AvailableInMinimalSafeBoot
                item.NetworkSafeBoot = Service.SafeModeOptions.AvailableInNetworkSafeBoot
            End If
            Return item
        End Function

    End Class

End Namespace
