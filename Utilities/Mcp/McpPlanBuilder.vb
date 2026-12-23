Option Strict On

Imports System.Globalization
Imports System.IO
Imports System.Text.Json
Imports DISMTools.Elements
Imports DISMTools.Elements.Contemporaneus.ImageOperations
Imports DISMTools.Elements.DriverPacks
Imports DISMTools.Utilities.ReportingUtilities

Namespace Utilities.Mcp

    ''' <summary>
    ''' The kinds of change that a client can propose. They are part of the MCP format and are never translated
    ''' </summary>
    Public NotInheritable Class McpChangeTypes

        Public Const SetService As String = "set_service"
        Public Const DeleteService As String = "delete_service"
        Public Const RestoreService As String = "restore_service"
        Public Const EnableFeatures As String = "enable_features"
        Public Const DisableFeatures As String = "disable_features"
        Public Const AddCapabilities As String = "add_capabilities"
        Public Const RemoveCapabilities As String = "remove_capabilities"
        Public Const AddPackages As String = "add_packages"
        Public Const RemovePackages As String = "remove_packages"
        Public Const AddAppx As String = "add_appx"
        Public Const RemoveAppx As String = "remove_appx"
        Public Const AddDrivers As String = "add_drivers"
        Public Const RemoveDrivers As String = "remove_drivers"
        Public Const ExportDrivers As String = "export_drivers"
        Public Const RevertChanges As String = "revert_changes"
        Public Const SaveImage As String = "save_image"
        Public Const MountImage As String = "mount_image"
        Public Const UnmountImage As String = "unmount_image"

        ''' <summary>
        ''' The fields that each kind can have, besides type
        ''' </summary>
        Public Shared ReadOnly Fields As New Dictionary(Of String, String())(StringComparer.Ordinal) From {
            {SetService, New String() {"name", "startType", "delayedStart", "minimalSafeBoot", "networkSafeBoot"}},
            {DeleteService, New String() {"name"}},
            {RestoreService, New String() {"name", "changeId"}},
            {EnableFeatures, New String() {"names", "source", "includeParents"}},
            {DisableFeatures, New String() {"names", "removeFiles"}},
            {AddCapabilities, New String() {"names", "source"}},
            {RemoveCapabilities, New String() {"names"}},
            {AddPackages, New String() {"paths"}},
            {RemovePackages, New String() {"names"}},
            {AddAppx, New String() {"paths", "dependencies", "license"}},
            {RemoveAppx, New String() {"names"}},
            {AddDrivers, New String() {"paths"}},
            {RemoveDrivers, New String() {"names"}},
            {ExportDrivers, New String() {}},
            {RevertChanges, New String() {"changeIds"}},
            {SaveImage, New String() {}},
            {MountImage, New String() {"path", "index", "readOnly"}},
            {UnmountImage, New String() {"save"}}
        }

        Private Sub New()
        End Sub

    End Class

    ''' <summary>
    ''' A change as the client asked for it, before comparing it with the image
    ''' </summary>
    Public Class McpChangeRequest

        ''' <summary>
        ''' The position in the list of the client, from 1
        ''' </summary>
        Public Property Position As Integer

        ''' <summary>
        ''' The kind of change (see McpChangeTypes)
        ''' </summary>
        Public Property Type As String

        ''' <summary>
        ''' The new settings of the service, in changes of services
        ''' </summary>
        Public Property Service As ServiceSettingChange

        ''' <summary>
        ''' The items of the image that change, or the changes to revert
        ''' </summary>
        Public Property Names As New List(Of String)

        ''' <summary>
        ''' The folder with the files of features or capabilities. Nothing if there is none
        ''' </summary>
        Public Property Source As String

        Public Property IncludeParents As Boolean

        Public Property RemoveFiles As Boolean

        ''' <summary>
        ''' The change that made the backup to restore a service from
        ''' </summary>
        Public Property ChangeId As String

        ''' <summary>
        ''' The files to add
        ''' </summary>
        Public Property Files As New List(Of McpPlanFile)

        ''' <summary>
        ''' The packages that the AppX packages need
        ''' </summary>
        Public Property Dependencies As New List(Of McpPlanFile)

        ''' <summary>
        ''' The license of an AppX package. Nothing if there is none
        ''' </summary>
        Public Property License As McpPlanFile

        ''' <summary>
        ''' The index of the image to mount
        ''' </summary>
        Public Property ImageIndex As Integer

        ''' <summary>
        ''' The name of the image to mount. Nothing if it has none
        ''' </summary>
        Public Property ImageName As String

        Public Property IsReadOnly As Boolean

        ''' <summary>
        ''' Whether the changes are saved when the image is unmounted. Nothing when the client did not say it
        ''' </summary>
        Public Property Save As Nullable(Of Boolean)

        ''' <summary>
        ''' Whether the image is saved, so its changes can't be discarded afterwards
        ''' </summary>
        Public ReadOnly Property SavesImage As Boolean
            Get
                Return Type = McpChangeTypes.SaveImage OrElse (Type = McpChangeTypes.UnmountImage AndAlso Save.HasValue AndAlso Save.Value)
            End Get
        End Property

        ''' <summary>
        ''' Keeps the files of all the requests open. All of them have the same one
        ''' </summary>
        Public Property OpenFiles As McpPlanFiles

        Public ReadOnly Property IsServiceChange As Boolean
            Get
                Return Type = McpChangeTypes.SetService OrElse Type = McpChangeTypes.DeleteService OrElse Type = McpChangeTypes.RestoreService
            End Get
        End Property

        Public ReadOnly Property IsFeatureChange As Boolean
            Get
                Return Type = McpChangeTypes.EnableFeatures OrElse Type = McpChangeTypes.DisableFeatures
            End Get
        End Property

        Public ReadOnly Property IsCapabilityChange As Boolean
            Get
                Return Type = McpChangeTypes.AddCapabilities OrElse Type = McpChangeTypes.RemoveCapabilities
            End Get
        End Property

        Public ReadOnly Property IsAppxChange As Boolean
            Get
                Return Type = McpChangeTypes.AddAppx OrElse Type = McpChangeTypes.RemoveAppx
            End Get
        End Property

        Public ReadOnly Property IsDriverChange As Boolean
            Get
                Return Type = McpChangeTypes.AddDrivers OrElse Type = McpChangeTypes.RemoveDrivers OrElse Type = McpChangeTypes.ExportDrivers
            End Get
        End Property

        ''' <summary>
        ''' Closes the files of some requests
        ''' </summary>
        Public Shared Sub CloseFiles(Requests As IEnumerable(Of McpChangeRequest))
            For Each request As McpChangeRequest In Requests.Where(Function(otherRequest) otherRequest.OpenFiles IsNot Nothing)
                request.OpenFiles.Dispose()
            Next
        End Sub

    End Class

    ''' <summary>
    ''' What is needed to know from the image to check the changes. Only what they need is read
    ''' </summary>
    Public Class McpPlanData

        ''' <summary>
        ''' The image that changes, or the project where one is mounted
        ''' </summary>
        Public Property Context As McpPlanContext

        ''' <summary>
        ''' The files of the images that are mounted on this computer
        ''' </summary>
        Public Property MountedFiles As New List(Of String)

        ''' <summary>
        ''' Whether the folder where the image is going to be mounted has something
        ''' </summary>
        Public Property IsMountFolderInUse As Boolean

        Public Property Services As List(Of WindowsService)

        ''' <summary>
        ''' The state of each feature, by name (see McpEnumNames.PackageStates)
        ''' </summary>
        Public Property Features As Dictionary(Of String, String)

        ''' <summary>
        ''' The state of each capability, by name (see McpEnumNames.PackageStates)
        ''' </summary>
        Public Property Capabilities As Dictionary(Of String, String)

        ''' <summary>
        ''' The state of each package, by name (see McpEnumNames.PackageStates)
        ''' </summary>
        Public Property Packages As Dictionary(Of String, String)

        ''' <summary>
        ''' The provisioned AppX packages, by full name
        ''' </summary>
        Public Property AppxPackages As Dictionary(Of String, McpAppxItem)

        ''' <summary>
        ''' The drivers, by published name
        ''' </summary>
        Public Property Drivers As Dictionary(Of String, McpDriverItem)

        ''' <summary>
        ''' Whether the image is of Windows 7, whose drivers are exported in another way
        ''' </summary>
        Public Property IsWindows7 As Boolean

        ''' <summary>
        ''' The provisioned packages that the AppX packages of the changes to revert became
        ''' </summary>
        Public Property AddedAppxPackages As New List(Of AppxRevertCandidate)

        ''' <summary>
        ''' The changes made to the image
        ''' </summary>
        Public Property History As List(Of ChangeHistoryEntry)

    End Class

    ''' <summary>
    ''' Turns what a client proposes into a plan, making sure that it can be done
    ''' </summary>
    ''' <remarks>
    ''' The same requests with the same image always give the same plan. It is made again when the user accepts it, and it only runs if nothing is
    ''' different from what the user saw
    ''' </remarks>
    Public NotInheritable Class McpPlanBuilder

        Private Const MaxChanges As Integer = 100
        Private Const MaxNames As Integer = 100
        Private Const MaxReasonLength As Integer = 500

        Private Shared ReadOnly PackageExtensions As String() = {".cab", ".msu"}
        Private Shared ReadOnly AppxExtensions As String() = {".appx", ".msix", ".appxbundle", ".msixbundle"}
        Private Shared ReadOnly LicenseExtensions As String() = {".xml"}

        Private ReadOnly Data As McpPlanData
        Private ReadOnly Requests As List(Of McpChangeRequest)
        Private ReadOnly UsedItems As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        ''' <summary>
        ''' The settings that services have after the changes seen so far, as several changes to the same service can be reverted together
        ''' </summary>
        Private ReadOnly Snapshots As New Dictionary(Of String, ServiceSnapshot)(StringComparer.OrdinalIgnoreCase)

        Private Sub New(Requests As List(Of McpChangeRequest), Data As McpPlanData)
            Me.Requests = Requests
            Me.Data = Data
        End Sub

#Region "Reading what the client sends"

        ''' <summary>
        ''' Checks the reason of the client
        ''' </summary>
        ''' <returns>The reason in a single line, without characters that could change how it is shown</returns>
        Public Shared Function ReadReason(Text As String) As String
            If String.IsNullOrWhiteSpace(Text) Then Throw New McpException(McpErrorCodes.InvalidArgument, "reason is needed, as the user sees it before deciding.")
            If Text.Length > MaxReasonLength Then Throw New McpException(McpErrorCodes.InvalidArgument, "reason can have up to " & MaxReasonLength & " characters.")
            Dim visibleText As Char() = Text.Select(Function(character) If(IsHidden(character), " "c, character)).ToArray()
            Return String.Join(" ", New String(visibleText).Split(New Char() {" "c}, StringSplitOptions.RemoveEmptyEntries))
        End Function

        Private Shared Function IsHidden(Character As Char) As Boolean
            Select Case Char.GetUnicodeCategory(Character)
                Case UnicodeCategory.Control, UnicodeCategory.Format, UnicodeCategory.LineSeparator, UnicodeCategory.ParagraphSeparator, UnicodeCategory.PrivateUse, UnicodeCategory.OtherNotAssigned
                    Return True
            End Select
            Return False
        End Function

        ''' <summary>
        ''' Reads the changes that a client proposes
        ''' </summary>
        ''' <param name="Value">The list of changes</param>
        ''' <param name="RunAsClient">Runs an action with the permissions of the MCP client</param>
        ''' <remarks>
        ''' Throws an McpException with invalid_change when one of them is not valid. The files that they add stay open: whoever calls this must
        ''' close them with McpChangeRequest.CloseFiles, unless they become part of a plan
        ''' </remarks>
        Public Shared Function ReadChanges(Value As JsonElement, RunAsClient As Action(Of Action)) As List(Of McpChangeRequest)
            If Value.ValueKind <> JsonValueKind.Array Then Throw New McpException(McpErrorCodes.InvalidArgument, "changes must be a list.")
            Dim files As New McpPlanFiles()
            Try
                Return ReadChanges(Value, RunAsClient, files)
            Catch ex As Exception
                files.Dispose()
                Throw
            End Try
        End Function

        Private Shared Function ReadChanges(Value As JsonElement, RunAsClient As Action(Of Action), OpenFiles As McpPlanFiles) As List(Of McpChangeRequest)
            Dim changes As New List(Of McpChangeRequest)
            For Each item As JsonElement In Value.EnumerateArray()
                If changes.Count = MaxChanges Then Throw New McpException(McpErrorCodes.InvalidArgument, "A plan can have up to " & MaxChanges & " changes.")
                changes.Add(ReadChange(item, changes.Count + 1, RunAsClient, OpenFiles))
            Next
            If changes.Count = 0 Then Throw New McpException(McpErrorCodes.InvalidArgument, "changes is empty.")
            Dim revert As McpChangeRequest = changes.FirstOrDefault(Function(change) change.Type = McpChangeTypes.RevertChanges)
            If revert IsNot Nothing AndAlso changes.Count > 1 Then Throw InvalidChange(revert.Position, "changes have to be reverted in a plan of their own. List all of them in changeIds.")
            Dim mount As McpChangeRequest = changes.FirstOrDefault(Function(change) change.Type = McpChangeTypes.MountImage)
            If mount IsNot Nothing AndAlso changes.Count > 1 Then Throw InvalidChange(mount.Position, "mounting an image needs a plan of its own. Propose the changes to it once it is mounted.")
            Dim ending As McpChangeRequest = changes.FirstOrDefault(Function(change) change.Type = McpChangeTypes.SaveImage OrElse change.Type = McpChangeTypes.UnmountImage)
            If ending IsNot Nothing AndAlso ending.Position < changes.Count Then Throw InvalidChange(ending.Position, ending.Type & " must be the last change. To save the image and unmount it, use unmount_image with save.")
            If ending IsNot Nothing AndAlso Not ending.SavesImage AndAlso changes.Count > 1 Then Throw InvalidChange(ending.Position, "the other changes would be lost. Unmount the image without saving it in a plan of its own.")
            Return changes
        End Function

        Private Shared Function ReadChange(Item As JsonElement, Position As Integer, RunAsClient As Action(Of Action), OpenFiles As McpPlanFiles) As McpChangeRequest
            If Item.ValueKind <> JsonValueKind.Object Then Throw InvalidChange(Position, "it is not an object.")
            Dim fields As List(Of JsonProperty) = Item.EnumerateObject().Where(Function(field) field.Value.ValueKind <> JsonValueKind.Null).ToList()
            If fields.Select(Function(field) field.Name).Distinct().Count() <> fields.Count Then Throw InvalidChange(Position, "it has the same field more than once.")
            Dim typeField As List(Of JsonProperty) = fields.Where(Function(field) field.Name = "type").ToList()
            Dim request As New McpChangeRequest() With {.Position = Position, .Service = New ServiceSettingChange(), .OpenFiles = OpenFiles}
            If typeField.Count = 1 Then request.Type = ReadText(typeField(0), Position)
            If request.Type Is Nothing OrElse Not McpChangeTypes.Fields.ContainsKey(request.Type) Then Throw InvalidChange(Position, "type must be one of: " & String.Join(", ", McpChangeTypes.Fields.Keys) & ".")

            For Each field As JsonProperty In fields.Where(Function(otherField) otherField.Name <> "type")
                ' Do not ignore anything: the user has to see all that the client asks for
                If Not McpChangeTypes.Fields(request.Type).Contains(field.Name) Then Throw InvalidChange(Position, request.Type & " does not have the field " & field.Name & ".")
                Select Case field.Name
                    Case "name" : request.Service.Name = ReadText(field, Position)
                    Case "startType" : request.Service.StartType = ReadStartType(field, Position)
                    Case "delayedStart" : request.Service.DelayedStart = ReadBoolean(field, Position)
                    Case "minimalSafeBoot" : request.Service.MinimalSafeBoot = ReadBoolean(field, Position)
                    Case "networkSafeBoot" : request.Service.NetworkSafeBoot = ReadBoolean(field, Position)
                    Case "names", "changeIds" : request.Names = ReadNames(field, Position)
                    Case "source" : request.Source = McpImageFileReader.GetLocalFolder(McpServerOptions.ExpandUserProfile(ReadText(field, Position)), RunAsClient)
                    Case "includeParents" : request.IncludeParents = ReadBoolean(field, Position)
                    Case "removeFiles" : request.RemoveFiles = ReadBoolean(field, Position)
                    Case "changeId" : request.ChangeId = ReadText(field, Position)
                    Case "paths"
                        For Each filePath As String In ReadNames(field, Position)
                            If request.Type = McpChangeTypes.AddDrivers Then
                                request.Files.Add(OpenFiles.OpenDriver(filePath, field.Name, RunAsClient))
                            Else
                                request.Files.Add(OpenFiles.Open(filePath, field.Name, If(request.Type = McpChangeTypes.AddAppx, AppxExtensions, PackageExtensions), RunAsClient))
                            End If
                        Next
                    Case "dependencies" : request.Dependencies.AddRange(ReadNames(field, Position).Select(Function(filePath) OpenFiles.Open(filePath, "dependencies", AppxExtensions, RunAsClient)))
                    Case "path" : request.Files.Add(OpenFiles.Open(ReadText(field, Position), field.Name, New String() {".wim"}, RunAsClient))
                    Case "index"
                        Dim index As Integer
                        If field.Value.ValueKind <> JsonValueKind.Number OrElse Not field.Value.TryGetInt32(index) OrElse index < 1 Then Throw InvalidChange(Position, "index must be a number from 1.")
                        request.ImageIndex = index
                    Case "readOnly" : request.IsReadOnly = ReadBoolean(field, Position)
                    Case "save" : request.Save = ReadBoolean(field, Position)
                    Case "license" : request.License = OpenFiles.Open(ReadText(field, Position), field.Name, LicenseExtensions, RunAsClient)
                End Select
            Next

            If request.IsServiceChange Then
                If String.IsNullOrEmpty(request.Service.Name) Then Throw InvalidChange(Position, "it needs the name of the service.")
                If request.Type = McpChangeTypes.SetService AndAlso Not request.Service.HasSettings Then Throw InvalidChange(Position, "it has no settings to change.")
                If request.Type = McpChangeTypes.RestoreService AndAlso String.IsNullOrEmpty(request.ChangeId) Then Throw InvalidChange(Position, "it needs changeId, the change of the history that deleted the service.")
            ElseIf McpChangeTypes.Fields(request.Type).Contains("paths") Then
                If request.Files.Count = 0 Then Throw InvalidChange(Position, "it needs paths.")
                If request.License IsNot Nothing AndAlso request.Files.Count > 1 Then Throw InvalidChange(Position, "a license is for a single application. Use a change for each one.")
            ElseIf request.Type = McpChangeTypes.MountImage Then
                If request.Files.Count = 0 OrElse request.ImageIndex = 0 Then Throw InvalidChange(Position, "it needs path and index.")
                Dim image As McpFileImage = McpImageFileReader.Read(request.Files(0).Path, RunAsClient).Images.FirstOrDefault(Function(fileImage) fileImage.Index = request.ImageIndex)
                If image Is Nothing Then Throw InvalidChange(Position, "the file does not have the index " & request.ImageIndex & ".")
                request.ImageName = image.Name
            ElseIf request.Type = McpChangeTypes.UnmountImage Then
                If Not request.Save.HasValue Then Throw InvalidChange(Position, "it needs save: true to save the changes of the image, or false to lose them. Ask the user if you don't know.")
            ElseIf request.Type <> McpChangeTypes.ExportDrivers AndAlso request.Type <> McpChangeTypes.SaveImage AndAlso request.Names.Count = 0 Then
                Throw InvalidChange(Position, "it needs " & If(request.Type = McpChangeTypes.RevertChanges, "changeIds", "names") & ".")
            End If
            Return request
        End Function

        Private Shared Function ReadText(Field As JsonProperty, Position As Integer) As String
            If Field.Value.ValueKind <> JsonValueKind.String Then Throw InvalidChange(Position, Field.Name & " must be text.")
            Return Field.Value.GetString()
        End Function

        Private Shared Function ReadBoolean(Field As JsonProperty, Position As Integer) As Boolean
            If Field.Value.ValueKind <> JsonValueKind.True AndAlso Field.Value.ValueKind <> JsonValueKind.False Then Throw InvalidChange(Position, Field.Name & " must be true or false.")
            Return Field.Value.GetBoolean()
        End Function

        Private Shared Function ReadNames(Field As JsonProperty, Position As Integer) As List(Of String)
            If Field.Value.ValueKind <> JsonValueKind.Array OrElse Field.Value.EnumerateArray().Any(Function(item) item.ValueKind <> JsonValueKind.String) Then Throw InvalidChange(Position, Field.Name & " must be a list of texts.")
            Dim names As List(Of String) = Field.Value.EnumerateArray().Select(Function(item) item.GetString()).ToList()
            If names.Count > MaxNames Then Throw InvalidChange(Position, Field.Name & " can have up to " & MaxNames & " items.")
            Return names
        End Function

        Private Shared Function ReadStartType(Field As JsonProperty, Position As Integer) As WindowsService.ServiceStartType
            Dim name As String = ReadText(Field, Position)
            For Each startType As WindowsService.ServiceStartType In {WindowsService.ServiceStartType.BootLoader, WindowsService.ServiceStartType.IOSystem, WindowsService.ServiceStartType.Automatic,
                                                                      WindowsService.ServiceStartType.Manual, WindowsService.ServiceStartType.Disabled}
                If McpEnumNames.GetServiceStartType(startType) = name Then Return startType
            Next
            Throw InvalidChange(Position, "startType must be boot, system, automatic, manual or disabled.")
        End Function

#End Region

#Region "Checking the changes"

        ''' <summary>
        ''' Checks the changes against the image, and works out what they do
        ''' </summary>
        ''' <remarks>Throws an McpException with invalid_change when one of them can't be done, so a plan is never made in part</remarks>
        Public Shared Function Build(Requests As List(Of McpChangeRequest), Data As McpPlanData) As List(Of McpPlannedChange)
            Dim builder As New McpPlanBuilder(Requests, Data)
            Return Requests.Select(Function(request) builder.BuildChange(request)).ToList()
        End Function

        ''' <summary>
        ''' Gets the changes of the history that some requests need
        ''' </summary>
        Public Shared Function FindChange(History As List(Of ChangeHistoryEntry), ChangeId As String, Position As Integer) As ChangeHistoryEntry
            Dim change As ChangeHistoryEntry = History.FirstOrDefault(Function(entry) String.Equals(Path.GetFileName(entry.FilePath), ChangeId, StringComparison.OrdinalIgnoreCase))
            If change Is Nothing Then Throw InvalidChange(Position, "the history of the current image does not have the change " & ChangeId & ".")
            Return change
        End Function

        Private Function BuildChange(Request As McpChangeRequest) As McpPlannedChange
            Dim change As New McpPlannedChange() With {.Type = Request.Type, .Source = Request.Source}
            Select Case Request.Type
                Case McpChangeTypes.SetService : SetService(Request, change)
                Case McpChangeTypes.DeleteService : DeleteService(Request, change)
                Case McpChangeTypes.RestoreService : RestoreService(Request, change)
                Case McpChangeTypes.EnableFeatures : EnableFeatures(Request, change)
                Case McpChangeTypes.DisableFeatures : DisableFeatures(Request, change)
                Case McpChangeTypes.AddCapabilities : AddCapabilities(Request, change)
                Case McpChangeTypes.RemoveCapabilities : RemoveCapabilities(Request, change)
                Case McpChangeTypes.AddPackages : AddPackages(Request, change)
                Case McpChangeTypes.RemovePackages : RemovePackages(Request, change)
                Case McpChangeTypes.AddAppx : AddAppx(Request, change)
                Case McpChangeTypes.RemoveAppx : RemoveAppx(Request, change)
                Case McpChangeTypes.AddDrivers : AddDrivers(Request, change)
                Case McpChangeTypes.RemoveDrivers : RemoveDrivers(Request, change)
                Case McpChangeTypes.ExportDrivers : ExportDrivers(Request, change)
                Case McpChangeTypes.RevertChanges : RevertChanges(Request, change)
                Case McpChangeTypes.SaveImage : SaveImage(Request, change)
                Case McpChangeTypes.MountImage : MountImage(Request, change)
                Case McpChangeTypes.UnmountImage : UnmountImage(Request, change)
            End Select
            Return change
        End Function

        ''' <summary>
        ''' Makes sure that two changes are not about the same thing, as the result would depend on their order
        ''' </summary>
        Private Sub UseItem(Kind As String, Name As String, Position As Integer)
            If Not UsedItems.Add(Kind & vbLf & Name) Then Throw InvalidChange(Position, Name & " is in the plan more than once.")
        End Sub

        Private Function FindService(Request As McpChangeRequest) As WindowsService
            Dim service As WindowsService = GetService(Request.Service.Name)
            If service Is Nothing Then Throw InvalidChange(Request.Position, "the image does not have a service with the name " & Request.Service.Name & ". Use the name, not the display name.")
            If WindowsServiceHelper.IsCriticalService(service.Name) Then Throw InvalidChange(Request.Position, service.Name & " is a critical service, which can't be changed.")
            UseItem("service", service.Name, Request.Position)
            Return service
        End Function

        Private Function GetService(Name As String) As WindowsService
            Return Data.Services.FirstOrDefault(Function(imageService) String.Equals(imageService.Name, Name, StringComparison.OrdinalIgnoreCase))
        End Function

        Private Sub SetService(Request As McpChangeRequest, Change As McpPlannedChange)
            Dim service As WindowsService = FindService(Request)
            If service.StartType = WindowsService.ServiceStartType.Unknown Then Throw InvalidChange(Request.Position, "the start type of " & service.Name & " is not known, so it can't be changed safely.")
            Dim isDriver As Boolean = McpServiceReader.IsDriver(service)
            Dim newStartType As WindowsService.ServiceStartType = If(Request.Service.StartType, service.StartType)
            If Not isDriver AndAlso LoadsAtBoot(newStartType) Then Throw InvalidChange(Request.Position, "only drivers can start with boot or system, and " & service.Name & " is not one.")
            If Request.Service.DelayedStart.HasValue AndAlso Request.Service.DelayedStart.Value AndAlso (isDriver OrElse newStartType <> WindowsService.ServiceStartType.Automatic) Then
                Throw InvalidChange(Request.Position, "only services that start automatically can have a delayed start.")
            End If
            Dim setting As ServiceSettingChange = AddServiceRows(Change, service, Request.Service)
            If setting Is Nothing Then Throw InvalidChange(Request.Position, service.Name & " already has those settings.")
            Change.ServiceSettings.Add(setting)
        End Sub

        ''' <summary>
        ''' Adds the rows and warnings of the settings of a service that are different from the ones it has
        ''' </summary>
        ''' <returns>Only those settings, or Nothing when there are none</returns>
        Private Function AddServiceRows(Change As McpPlannedChange, Service As WindowsService, Wanted As ServiceSettingChange) As ServiceSettingChange
            Dim before As ServiceSnapshot = Nothing
            If Not Snapshots.TryGetValue(Service.Name, before) Then before = ServiceSnapshot.FromService(Service)
            Dim setting As New ServiceSettingChange() With {.Name = Service.Name}
            If Wanted.StartType.HasValue AndAlso Wanted.StartType.Value <> before.StartType Then
                setting.StartType = Wanted.StartType
                AddRow(Change, Service, McpPlanRow.StartType, McpEnumNames.GetServiceStartType(before.StartType), McpEnumNames.GetServiceStartType(Wanted.StartType.Value))
            End If
            If Wanted.DelayedStart.HasValue AndAlso Wanted.DelayedStart.Value <> before.DelayedStart Then
                setting.DelayedStart = Wanted.DelayedStart
                AddRow(Change, Service, McpPlanRow.DelayedStart, GetText(before.DelayedStart), GetText(Wanted.DelayedStart.Value))
            End If
            If Wanted.MinimalSafeBoot.HasValue AndAlso Wanted.MinimalSafeBoot.Value <> before.MinimalSafeBoot Then
                setting.MinimalSafeBoot = Wanted.MinimalSafeBoot
                AddRow(Change, Service, McpPlanRow.MinimalSafeBoot, GetText(before.MinimalSafeBoot), GetText(Wanted.MinimalSafeBoot.Value))
            End If
            If Wanted.NetworkSafeBoot.HasValue AndAlso Wanted.NetworkSafeBoot.Value <> before.NetworkSafeBoot Then
                setting.NetworkSafeBoot = Wanted.NetworkSafeBoot
                AddRow(Change, Service, McpPlanRow.NetworkSafeBoot, GetText(before.NetworkSafeBoot), GetText(Wanted.NetworkSafeBoot.Value))
            End If
            If Not setting.HasSettings Then Return Nothing

            Dim isDisabled As Boolean = setting.StartType.HasValue AndAlso setting.StartType.Value = WindowsService.ServiceStartType.Disabled
            If LoadsAtBoot(before.StartType) OrElse (setting.StartType.HasValue AndAlso LoadsAtBoot(setting.StartType.Value)) Then
                Change.AddWarning(McpPlanWarning.LoadsAtBoot, Service.Name)
            ElseIf isDisabled AndAlso McpServiceReader.IsDriver(Service) Then
                Change.AddWarning(McpPlanWarning.DriverDisabled, Service.Name)
            End If
            If isDisabled Then AddDependentsWarning(Change, Service)
            Snapshots(Service.Name) = New ServiceSnapshot() With {
                .Name = before.Name,
                .DisplayName = before.DisplayName,
                .StartType = If(setting.StartType, before.StartType),
                .DelayedStart = If(setting.DelayedStart, before.DelayedStart),
                .MinimalSafeBoot = If(setting.MinimalSafeBoot, before.MinimalSafeBoot),
                .NetworkSafeBoot = If(setting.NetworkSafeBoot, before.NetworkSafeBoot)
            }
            Return setting
        End Function

        Private Sub DeleteService(Request As McpChangeRequest, Change As McpPlannedChange)
            Dim service As WindowsService = FindService(Request)
            AddRow(Change, service, McpPlanRow.Service, McpPlanRow.Present, McpPlanRow.Deleted)
            Change.AddWarning(McpPlanWarning.ServiceDeleted, service.Name)
            If LoadsAtBoot(service.StartType) Then Change.AddWarning(McpPlanWarning.LoadsAtBoot, service.Name)
            AddDependentsWarning(Change, service)
            Change.ServiceSettings.Add(New ServiceSettingChange() With {.Name = service.Name, .Delete = True})
        End Sub

        Private Sub RestoreService(Request As McpChangeRequest, Change As McpPlannedChange)
            Dim source As ChangeHistoryEntry = FindChange(Data.History, Request.ChangeId, Request.Position)
            Dim item As ChangeItem = source.Items.FirstOrDefault(Function(changedItem) changedItem.Succeeded AndAlso ServiceChangeRecorder.IsDeleted(changedItem) AndAlso
                                                                     String.Equals(changedItem.Name, Request.Service.Name, StringComparison.OrdinalIgnoreCase))
            If Not ChangeReverter.IsServiceChange(source) OrElse item Is Nothing Then Throw InvalidChange(Request.Position, "that change did not delete " & Request.Service.Name & ".")
            If GetService(item.Name) IsNot Nothing Then Throw InvalidChange(Request.Position, "the image already has " & item.Name & ". Use set_service to change it.")
            UseItem("service", item.Name, Request.Position)
            Dim backupFile As String = ServiceChangeRecorder.GetBackupFile(item)
            If Not BackupHasService(backupFile, item.Name) Then Throw InvalidChange(Request.Position, "the backup with " & item.Name & " no longer exists, or can't be read.")
            Change.Rows.Add(New McpPlanRow() With {.Name = item.Name, .Setting = McpPlanRow.Service, .Current = McpPlanRow.Deleted, .Proposed = McpPlanRow.Present})
            Change.AddWarning(McpPlanWarning.RestoredFrom, item.Name, backupFile)
            Change.ServiceSettings.Add(New ServiceSettingChange() With {.Name = item.Name, .RestoreFromBackup = backupFile})
        End Sub

        Private Shared Function BackupHasService(BackupFile As String, ServiceName As String) As Boolean
            Try
                Return Not String.IsNullOrEmpty(BackupFile) AndAlso File.Exists(BackupFile) AndAlso ServiceInformationBackup.GetServiceNames(BackupFile).Contains(ServiceName, StringComparer.OrdinalIgnoreCase)
            Catch ex As Exception
                DynaLog.LogMessage("Could not read a service backup. Error message: " & ex.Message)
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Warns about the services that need another one and are not disabled or deleted, now or by the same plan
        ''' </summary>
        Private Sub AddDependentsWarning(Change As McpPlannedChange, Service As WindowsService)
            Dim dependents As String() = Data.Services.Where(Function(other) other.Dependencies IsNot Nothing AndAlso other.StartType <> WindowsService.ServiceStartType.Disabled AndAlso
                                                                 other.Dependencies.Any(Function(dependency) String.Equals(dependency, Service.Name, StringComparison.OrdinalIgnoreCase)) AndAlso
                                                                 Not Requests.Any(Function(request) String.Equals(request.Service.Name, other.Name, StringComparison.OrdinalIgnoreCase) AndAlso StopsService(request))).
                                                       Select(Function(other) other.Name).OrderBy(Function(name) name, StringComparer.OrdinalIgnoreCase).ToArray()
            If dependents.Length > 0 Then Change.AddWarning(McpPlanWarning.HasDependents, Service.Name, dependents)
        End Sub

        Private Shared Function StopsService(Request As McpChangeRequest) As Boolean
            Return Request.Type = McpChangeTypes.DeleteService OrElse
                (Request.Type = McpChangeTypes.SetService AndAlso Request.Service.StartType.HasValue AndAlso Request.Service.StartType.Value = WindowsService.ServiceStartType.Disabled)
        End Function

        Private Shared Function LoadsAtBoot(StartType As WindowsService.ServiceStartType) As Boolean
            Return StartType = WindowsService.ServiceStartType.BootLoader OrElse StartType = WindowsService.ServiceStartType.IOSystem
        End Function

        ''' <summary>
        ''' Gets the name of an item as it is in the image. Only names that the image has are ever given to DISM
        ''' </summary>
        Private Function FindName(ImageNames As IEnumerable(Of String), Kind As String, Name As String, Position As Integer) As String
            Dim imageName As String = ImageNames.FirstOrDefault(Function(knownName) String.Equals(knownName, Name, StringComparison.OrdinalIgnoreCase))
            If imageName Is Nothing Then Throw InvalidChange(Position, "the image does not have the " & Kind & " " & Name & ". Use the names of list_image_items.")
            UseItem(Kind, imageName, Position)
            Return imageName
        End Function

        Private Shared Function IsInstalled(State As String) As Boolean
            Return State = "installed" OrElse State = "install_pending"
        End Function

        Private Sub EnableFeatures(Request As McpChangeRequest, Change As McpPlannedChange)
            Dim names As New List(Of String)
            For Each requestedName As String In Request.Names
                Dim name As String = FindName(Data.Features.Keys, "feature", requestedName, Request.Position)
                Dim featureState As String = Data.Features(name)
                If IsInstalled(featureState) Then Throw InvalidChange(Request.Position, name & " is already enabled.")
                If featureState <> "staged" AndAlso Request.Source Is Nothing Then Change.AddWarning(McpPlanWarning.SourceNeeded, name)
                Change.Rows.Add(New McpPlanRow() With {.Name = name, .Setting = McpPlanRow.Feature, .Current = featureState, .Proposed = "installed"})
                names.Add(name)
            Next
            If Request.IncludeParents Then Change.AddWarning(McpPlanWarning.IncludesParents, names(0))
            Change.Steps.Add(New ImageOperationStep(30, New Dictionary(Of String, Object) From {
                {EnableFeaturesIO.OptionFeatureNames, names},
                {EnableFeaturesIO.OptionUseParentPackage, False},
                {EnableFeaturesIO.OptionParentPackageName, ""},
                {EnableFeaturesIO.OptionUseSource, Request.Source IsNot Nothing},
                {EnableFeaturesIO.OptionSource, If(Request.Source, "")},
                {EnableFeaturesIO.OptionOnlyUseSourceWhenNeeded, False},
                {EnableFeaturesIO.OptionFeaturesRequiringSource, New List(Of String)},
                {EnableFeaturesIO.OptionEnableAllParents, Request.IncludeParents},
                {EnableFeaturesIO.OptionContactWindowsUpdate, False},
                {EnableFeaturesIO.OptionCommit, False}
            }))
        End Sub

        Private Sub DisableFeatures(Request As McpChangeRequest, Change As McpPlannedChange)
            Dim names As New List(Of String)
            For Each requestedName As String In Request.Names
                Dim name As String = FindName(Data.Features.Keys, "feature", requestedName, Request.Position)
                Dim featureState As String = Data.Features(name)
                If Not IsInstalled(featureState) AndAlso Not (Request.RemoveFiles AndAlso featureState = "staged") Then Throw InvalidChange(Request.Position, name & " is already disabled.")
                Change.Rows.Add(New McpPlanRow() With {.Name = name, .Setting = McpPlanRow.Feature, .Current = featureState, .Proposed = If(Request.RemoveFiles, "removed", "staged")})
                If Request.RemoveFiles Then Change.AddWarning(McpPlanWarning.FilesRemoved, name)
                names.Add(name)
            Next
            Change.Steps.Add(New ImageOperationStep(31, New Dictionary(Of String, Object) From {
                {DisableFeaturesIO.OptionFeatureNames, names},
                {DisableFeaturesIO.OptionUseParentPackage, False},
                {DisableFeaturesIO.OptionParentPackageName, ""},
                {DisableFeaturesIO.OptionRemovePayload, Request.RemoveFiles}
            }))
        End Sub

        Private Sub AddCapabilities(Request As McpChangeRequest, Change As McpPlannedChange)
            Dim names As New List(Of String)
            For Each requestedName As String In Request.Names
                Dim name As String = FindName(Data.Capabilities.Keys, "capability", requestedName, Request.Position)
                Dim capabilityState As String = Data.Capabilities(name)
                If IsInstalled(capabilityState) Then Throw InvalidChange(Request.Position, name & " is already installed.")
                If capabilityState <> "staged" AndAlso Request.Source Is Nothing Then Change.AddWarning(McpPlanWarning.SourceNeeded, name)
                Change.Rows.Add(New McpPlanRow() With {.Name = name, .Setting = McpPlanRow.Capability, .Current = capabilityState, .Proposed = "installed"})
                names.Add(name)
            Next
            Change.Steps.Add(New ImageOperationStep(64, New Dictionary(Of String, Object) From {
                {AddCapabilitiesIO.OptionCapabilityIds, names},
                {AddCapabilitiesIO.OptionUseSource, Request.Source IsNot Nothing},
                {AddCapabilitiesIO.OptionSource, If(Request.Source, "")},
                {AddCapabilitiesIO.OptionLimitWindowsUpdateAccess, True},
                {AddCapabilitiesIO.OptionCommit, False}
            }))
        End Sub

        Private Sub RemoveCapabilities(Request As McpChangeRequest, Change As McpPlannedChange)
            Dim names As New List(Of String)
            For Each requestedName As String In Request.Names
                Dim name As String = FindName(Data.Capabilities.Keys, "capability", requestedName, Request.Position)
                If Not IsInstalled(Data.Capabilities(name)) Then Throw InvalidChange(Request.Position, name & " is not installed.")
                Change.Rows.Add(New McpPlanRow() With {.Name = name, .Setting = McpPlanRow.Capability, .Current = Data.Capabilities(name), .Proposed = "not_present"})
                names.Add(name)
            Next
            Change.Steps.Add(New ImageOperationStep(68, New Dictionary(Of String, Object) From {{RemoveCapabilitiesIO.OptionCapabilityIds, names}}))
        End Sub

        ''' <summary>
        ''' Makes sure that a file is only once in the plan
        ''' </summary>
        Private Sub UseFile(File As McpPlanFile, Position As Integer)
            UseItem("file", File.Path, Position)
        End Sub

        Private Sub AddPackages(Request As McpChangeRequest, Change As McpPlannedChange)
            For Each packageFile As McpPlanFile In Request.Files
                UseFile(packageFile, Request.Position)
                ' DISM only knows whether the image has it, or can have it, when it is added. It is skipped then
                Change.Rows.Add(New McpPlanRow() With {.Name = packageFile.Path, .IsFile = True, .Setting = McpPlanRow.Package, .Current = McpPlanRow.NotChecked, .Proposed = "installed"})
            Next
            Change.Steps.Add(New ImageOperationStep(26, New Dictionary(Of String, Object) From {
                {AddPackagesIO.OptionSource, Path.GetDirectoryName(Request.Files(0).Path)},
                {AddPackagesIO.OptionAdditionMode, AddPackagesIO.AdditionModeSelective},
                {AddPackagesIO.OptionPackages, Request.Files.Select(Function(packageFile) packageFile.Path).ToList()},
                {AddPackagesIO.OptionIgnoreApplicabilityChecks, False},
                {AddPackagesIO.OptionPreventIfPendingOnline, False},
                {AddPackagesIO.OptionCommit, False}
            }))
        End Sub

        Private Sub RemovePackages(Request As McpChangeRequest, Change As McpPlannedChange)
            Dim names As New List(Of String)
            For Each requestedName As String In Request.Names
                Dim name As String = FindName(Data.Packages.Keys, "package", requestedName, Request.Position)
                If Not IsInstalled(Data.Packages(name)) Then Throw InvalidChange(Request.Position, name & " is not installed.")
                Change.Rows.Add(New McpPlanRow() With {.Name = name, .Setting = McpPlanRow.Package, .Current = Data.Packages(name), .Proposed = "not_present"})
                names.Add(name)
            Next
            Change.AddWarning(McpPlanWarning.FilesToUndo, "", names.ToArray())
            Change.Steps.Add(New ImageOperationStep(27, New Dictionary(Of String, Object) From {
                {RemovePackagesIO.OptionRemovalMode, RemovePackagesIO.RemovalModeNames},
                {RemovePackagesIO.OptionPackageNames, names},
                {RemovePackagesIO.OptionPackageFiles, New List(Of String)}
            }))
        End Sub

        Private Sub AddAppx(Request As McpChangeRequest, Change As McpPlannedChange)
            Dim packages As New List(Of AppxPackage)
            Dim dependencies As List(Of String) = Request.Dependencies.Select(Function(dependency) dependency.Path).ToList()
            For Each packageFile As McpPlanFile In Request.Files
                UseFile(packageFile, Request.Position)
                Dim identity As AppxManifestInfo = packageFile.Identity
                If identity Is Nothing OrElse Not identity.HasIdentity Then Throw InvalidChange(Request.Position, Path.GetFileName(packageFile.Path) & " can't be read as an AppX package.")
                UseItem("application", identity.Name & " " & identity.Architecture, Request.Position)
                ' Bundles are provisioned with the version of the bundle or of its main package
                Dim existing As McpAppxItem = Data.AppxPackages.Values.FirstOrDefault(Function(provisioned) String.Equals(AppxRevertMatcher.GetNamePart(provisioned.FullName, 0), identity.Name, StringComparison.OrdinalIgnoreCase) AndAlso
                                                                                          (identity.IsBundle OrElse String.Equals(AppxRevertMatcher.GetNamePart(provisioned.FullName, 2), identity.Architecture, StringComparison.OrdinalIgnoreCase)))
                If existing IsNot Nothing AndAlso (existing.Version = identity.Version OrElse (identity.IsBundle AndAlso existing.Version = identity.MainPackageVersion)) Then
                    Throw InvalidChange(Request.Position, "the image already has " & identity.Name & " " & existing.Version & ".")
                End If
                Change.Rows.Add(New McpPlanRow() With {
                    .Name = packageFile.Path,
                    .DisplayName = identity.Name,
                    .IsFile = True,
                    .Setting = McpPlanRow.Appx,
                    .Current = If(existing Is Nothing, "not_present", If(existing.Version, "installed")),
                    .Proposed = identity.Version
                })
                Dim otherFiles As New List(Of String)(dependencies)
                If Request.License Is Nothing Then Change.AddWarning(McpPlanWarning.NoLicense, identity.Name) Else otherFiles.Add(Request.License.Path)
                If otherFiles.Count > 0 Then Change.AddWarning(McpPlanWarning.OtherFiles, identity.Name, otherFiles.ToArray())

                Dim package As AppxPackage = identity.ToAppxPackage()
                package.PackageFile = packageFile.Path
                package.PackageLicenseFile = If(Request.License Is Nothing, "", Request.License.Path)
                package.PackageCustomDataFile = ""
                package.PackageRegions = ""
                package.PackageSpecifiedDependencies = dependencies.Select(Function(dependency) New AppxDependency() With {.DependencyFile = dependency}).ToList()
                packages.Add(package)
            Next
            Change.Steps.Add(New ImageOperationStep(37, New Dictionary(Of String, Object) From {
                {AddProvisionedAppxPackagesIO.OptionPackages, packages},
                {AddProvisionedAppxPackagesIO.OptionUseLicenseFile, Request.License IsNot Nothing},
                {AddProvisionedAppxPackagesIO.OptionLicenseFile, If(Request.License Is Nothing, "", Request.License.Path)},
                {AddProvisionedAppxPackagesIO.OptionUseCustomDataFile, False},
                {AddProvisionedAppxPackagesIO.OptionCustomDataFile, ""},
                {AddProvisionedAppxPackagesIO.OptionUseAllRegions, True},
                {AddProvisionedAppxPackagesIO.OptionRegions, ""},
                {AddProvisionedAppxPackagesIO.OptionCommit, False}
            }))
        End Sub

        Private Sub RemoveAppx(Request As McpChangeRequest, Change As McpPlannedChange)
            Dim names As New List(Of String)
            For Each requestedName As String In Request.Names
                Dim name As String = FindName(Data.AppxPackages.Keys, "AppX package", requestedName, Request.Position)
                Change.Rows.Add(New McpPlanRow() With {.Name = name, .Setting = McpPlanRow.Appx, .Current = "installed", .Proposed = "not_present"})
                names.Add(name)
            Next
            Change.AddWarning(McpPlanWarning.FilesToUndo, "", names.ToArray())
            Change.Steps.Add(New ImageOperationStep(38, New Dictionary(Of String, Object) From {
                {RemoveProvisionedAppxPackagesIO.OptionPackageNames, names},
                {RemoveProvisionedAppxPackagesIO.OptionDisplayNames, names.Select(Function(name) If(Data.AppxPackages(name).DisplayName, name)).ToList()}
            }))
        End Sub

        Private Sub AddDrivers(Request As McpChangeRequest, Change As McpPlannedChange)
            For Each driverFile As McpPlanFile In Request.Files
                UseFile(driverFile, Request.Position)
                Dim fileName As String = Path.GetFileName(driverFile.Path)
                Dim existing As McpDriverItem = Data.Drivers.Values.FirstOrDefault(Function(driver) Not driver.Inbox AndAlso String.Equals(driver.OriginalFileName, fileName, StringComparison.OrdinalIgnoreCase))
                Change.Rows.Add(New McpPlanRow() With {
                    .Name = driverFile.Path,
                    .IsFile = True,
                    .Setting = McpPlanRow.Driver,
                    .Current = If(existing Is Nothing, "not_present", If(existing.Version, "installed")),
                    .Proposed = If(driverFile.DriverVersion, "installed")
                })
                If Not driverFile.IsSigned Then Change.AddWarning(McpPlanWarning.UnsignedDriver, fileName)
            Next
            Change.Steps.Add(New ImageOperationStep(75, New Dictionary(Of String, Object) From {
                {AddDriversIO.OptionDriverPackages, Request.Files.Select(Function(driverFile) driverFile.Path).ToList()},
                {AddDriversIO.OptionRecursiveFolders, New List(Of String)},
                {AddDriversIO.OptionDriverPackSources, New List(Of DriverPackSource)},
                {AddDriversIO.OptionForceUnsigned, False},
                {AddDriversIO.OptionCommit, False}
            }))
        End Sub

        Private Sub RemoveDrivers(Request As McpChangeRequest, Change As McpPlannedChange)
            Dim names As New List(Of String)
            For Each requestedName As String In Request.Names
                Dim name As String = FindName(Data.Drivers.Keys, "driver", requestedName, Request.Position)
                Dim driver As McpDriverItem = Data.Drivers(name)
                If driver.Inbox Then Throw InvalidChange(Request.Position, name & " is part of Windows, so it can't be removed.")
                Change.Rows.Add(New McpPlanRow() With {.Name = name, .DisplayName = driver.OriginalFileName, .Setting = McpPlanRow.Driver, .Current = If(driver.Version, "installed"), .Proposed = "not_present"})
                If driver.BootCritical.HasValue AndAlso driver.BootCritical.Value Then Change.AddWarning(McpPlanWarning.BootCritical, If(driver.OriginalFileName, name))
                names.Add(name)
            Next
            Change.AddWarning(McpPlanWarning.FilesToUndo, "", names.ToArray())
            Change.Steps.Add(New ImageOperationStep(76, New Dictionary(Of String, Object) From {
                {RemoveDriversIO.OptionDriverPackages, names},
                {RemoveDriversIO.OptionAllDrivers, False}
            }))
        End Sub

        ''' <summary>
        ''' Exports the drivers that are not part of Windows. The user chooses the folder when they accept the plan
        ''' </summary>
        Private Sub ExportDrivers(Request As McpChangeRequest, Change As McpPlannedChange)
            UseItem("export", "export_drivers", Request.Position)
            Dim driverCount As Integer = Data.Drivers.Values.Where(Function(driver) Not driver.Inbox).Count()
            If driverCount = 0 Then Throw InvalidChange(Request.Position, "all the drivers of the image are part of Windows, so there is nothing to export.")
            Change.Rows.Add(New McpPlanRow() With {.Name = "", .Setting = McpPlanRow.DriverExport, .Current = driverCount.ToString(CultureInfo.InvariantCulture), .Proposed = McpPlanRow.Exported})
            Change.Steps.Add(New ImageOperationStep(77, New Dictionary(Of String, Object) From {
                {ExportDriversIO.OptionTarget, ""},
                {ExportDriversIO.OptionExportAll, True},
                {ExportDriversIO.OptionClassNames, New List(Of String)},
                {ExportDriversIO.OptionOrganizeByClass, False},
                {ExportDriversIO.OptionWindows7Mode, Data.IsWindows7},
                {ExportDriversIO.OptionAllDrivers, False}
            }))
        End Sub

        Private Sub SaveImage(Request As McpChangeRequest, Change As McpPlannedChange)
            CheckImageFormat(Request)
            Change.Rows.Add(New McpPlanRow() With {.Name = Data.Context.ImageFile, .Setting = McpPlanRow.Image, .Current = McpPlanRow.Mounted, .Proposed = McpPlanRow.Saved})
            Change.AddWarning(McpPlanWarning.ImageSaved, Data.Context.ImageFile)
            Change.Steps.Add(New ImageOperationStep(8, New Dictionary(Of String, Object) From {
                {CommitImageIO.OptionImageFile, Data.Context.ImageFile},
                {CommitImageIO.OptionFfuMountDiskPath, ""},
                {CommitImageIO.OptionImageName, ""},
                {CommitImageIO.OptionImageDescription, ""}
            }))
        End Sub

        Private Sub UnmountImage(Request As McpChangeRequest, Change As McpPlannedChange)
            CheckImageFormat(Request)
            Change.Rows.Add(New McpPlanRow() With {
                .Name = Data.Context.ImageFile,
                .Setting = McpPlanRow.Image,
                .Current = McpPlanRow.Mounted,
                .Proposed = If(Request.SavesImage, McpPlanRow.UnmountedSaved, McpPlanRow.UnmountedDiscarded)
            })
            Change.AddWarning(If(Request.SavesImage, McpPlanWarning.ImageSaved, McpPlanWarning.ChangesDiscarded), Data.Context.ImageFile)
            Change.Steps.Add(New ImageOperationStep(21, New Dictionary(Of String, Object) From {
                {UnmountImageIO.OptionUnmountDir, Data.Context.MountDir},
                {UnmountImageIO.OptionUnmountOperation, If(Request.SavesImage, UnmountImageIO.UnmountOperationCommit, UnmountImageIO.UnmountOperationDiscard)},
                {UnmountImageIO.OptionCheckIntegrity, False},
                {UnmountImageIO.OptionAppend, False},
                {UnmountImageIO.OptionImgIndex, Data.Context.ImageIndex},
                {UnmountImageIO.OptionDiscardOnCommitFailure, False}
            }))
        End Sub

        ''' <summary>
        ''' Saving an FFU file replaces it with a new one that has to be captured first, which is left to the user
        ''' </summary>
        Private Sub CheckImageFormat(Request As McpChangeRequest)
            If Path.GetExtension(Data.Context.ImageFile).Equals(".ffu", StringComparison.OrdinalIgnoreCase) Then Throw InvalidChange(Request.Position, "FFU files can only be saved or unmounted by the user.")
        End Sub

        Private Sub MountImage(Request As McpChangeRequest, Change As McpPlannedChange)
            Dim imageFile As String = Request.Files(0).Path
            If Data.MountedFiles.Contains(imageFile, StringComparer.OrdinalIgnoreCase) Then Throw InvalidChange(Request.Position, "an image of that file is already mounted. See list_mounted_images.")
            If Data.IsMountFolderInUse Then Throw InvalidChange(Request.Position, "the mount folder of the project is not empty. The user has to check it.")
            If Not Request.IsReadOnly AndAlso New DriveInfo(imageFile.Substring(0, 1)).DriveType = DriveType.CDRom Then Throw InvalidChange(Request.Position, "images in discs can only be mounted with readOnly.")
            Change.Rows.Add(New McpPlanRow() With {
                .Name = imageFile,
                .DisplayName = If(Request.ImageName Is Nothing, Request.ImageIndex.ToString(CultureInfo.InvariantCulture), Request.ImageIndex.ToString(CultureInfo.InvariantCulture) & ": " & Request.ImageName),
                .IsFile = True,
                .Setting = McpPlanRow.Image,
                .Current = McpPlanRow.NotMounted,
                .Proposed = If(Request.IsReadOnly, McpPlanRow.MountedReadOnly, McpPlanRow.Mounted)
            })
            If Not Request.IsReadOnly AndAlso (File.GetAttributes(imageFile) And FileAttributes.ReadOnly) <> 0 Then Change.AddWarning(McpPlanWarning.ReadOnlyFile, Path.GetFileName(imageFile))
            Change.Steps.Add(New ImageOperationStep(15, New Dictionary(Of String, Object) From {
                {MountImageIO.OptionSourceImg, imageFile},
                {MountImageIO.OptionImgIndex, Request.ImageIndex},
                {MountImageIO.OptionIsReadOnly, Request.IsReadOnly},
                {MountImageIO.OptionIsOptimized, False},
                {MountImageIO.OptionIsIntegrityTested, False}
            }))
        End Sub

        Private Sub RevertChanges(Request As McpChangeRequest, Change As McpPlannedChange)
            Dim selected As New List(Of ChangeHistoryEntry)
            For Each changeId As String In Request.Names
                UseItem("change", changeId, Request.Position)
                Dim entry As ChangeHistoryEntry = FindChange(Data.History, changeId, Request.Position)
                ' Packages are added again from files that may have changed since then
                If entry.OperationNumber = 27 Then Throw InvalidChange(Request.Position, changeId & " can only be reverted by the user, in the change history of DISMTools.")
                selected.Add(entry)
            Next
            For Each revertPlan As ChangeRevertPlan In ChangeReverter.Plan(selected, Data.History, AddressOf GetAppxFullName)
                Dim changeId As String = Path.GetFileName(revertPlan.Change.FilePath)
                If revertPlan.Blocker <> ChangeRevertBlocker.None Then Throw InvalidChange(Request.Position, changeId & " can't be reverted: " & GetBlockerText(revertPlan.Blocker))
                If revertPlan.Dependents.Count > 0 Then
                    Throw InvalidChange(Request.Position, changeId & " can't be reverted by itself, as these later changes depend on it: " &
                                        String.Join(", ", revertPlan.Dependents.Select(Function(dependent) Path.GetFileName(dependent.FilePath))) & ". Revert them too, in the same plan.")
                End If
                If Not revertPlan.CanRevert Then Throw InvalidChange(Request.Position, changeId & " can't be reverted.")
                Dim reverted As McpPlanWarning = Change.AddWarning(McpPlanWarning.Reverts, changeId)
                reverted.OperationName = revertPlan.Change.OperationName
                reverted.OperationNumber = revertPlan.Change.OperationNumber
                reverted.Time = revertPlan.Change.Ended
                If revertPlan.KeptItems.Count > 0 Then Change.AddWarning(McpPlanWarning.NotReverted, changeId, revertPlan.KeptItems.ToArray())
                For Each revertStep As ImageOperationStep In revertPlan.Steps
                    AddRevertRows(Request, Change, revertStep)
                    Change.Steps.Add(revertStep)
                Next
            Next
        End Sub

        ''' <summary>
        ''' Gets the provisioned package that an added AppX package became
        ''' </summary>
        ''' <returns>Its full name, or Nothing when it is not certain. Then it is not removed</returns>
        Private Function GetAppxFullName(Entry As ChangeHistoryEntry, Item As ChangeItem) As String
            Dim added As AppxRevertCandidate = Data.AddedAppxPackages.FirstOrDefault(Function(candidate) candidate.Item Is Item)
            If added Is Nothing OrElse Not added.IsConclusive Then Return Nothing
            Return added.FullName
        End Function

        ''' <summary>
        ''' Adds the rows of a step that reverts a change
        ''' </summary>
        ''' <remarks>When several changes to the same item are reverted together, each row starts from the result of the one before</remarks>
        Private Sub AddRevertRows(Request As McpChangeRequest, Change As McpPlannedChange, RevertStep As ImageOperationStep)
            Dim rowsBefore As Integer = Change.Rows.Count
            Select Case RevertStep.OperationNumber
                Case 980
                    For Each setting As ServiceSettingChange In DirectCast(RevertStep.OptionOverrides(SetServiceSettingsIO.OptionServices), List(Of ServiceSettingChange))
                        Dim service As WindowsService = GetService(setting.Name)
                        If WindowsServiceHelper.IsCriticalService(setting.Name) Then Throw InvalidChange(Request.Position, setting.Name & " is a critical service, which can't be changed.")
                        If setting.IsRestore Then
                            Change.Rows.Add(New McpPlanRow() With {.Name = setting.Name, .Setting = McpPlanRow.Service, .Current = If(service Is Nothing, McpPlanRow.Deleted, McpPlanRow.Present), .Proposed = McpPlanRow.Present})
                            Change.AddWarning(McpPlanWarning.RestoredFrom, setting.Name, setting.RestoreFromBackup)
                        ElseIf service Is Nothing Then
                            Throw InvalidChange(Request.Position, "the image no longer has the service " & setting.Name & ".")
                        Else
                            AddServiceRows(Change, service, setting)
                        End If
                    Next
                    RevertStep.OptionOverrides(SetServiceSettingsIO.OptionRequireBackup) = True
                Case 30, 31
                    AddNamedRows(Change, RevertStep, EnableFeaturesIO.OptionFeatureNames, McpPlanRow.Feature, Data.Features, If(RevertStep.OperationNumber = 30, "installed", "staged"))
                Case 68
                    AddNamedRows(Change, RevertStep, RemoveCapabilitiesIO.OptionCapabilityIds, McpPlanRow.Capability, Data.Capabilities, "not_present")
                Case 27
                    AddNamedRows(Change, RevertStep, RemovePackagesIO.OptionPackageNames, McpPlanRow.Package, Nothing, "not_present")
                Case 38
                    AddNamedRows(Change, RevertStep, RemoveProvisionedAppxPackagesIO.OptionPackageNames, McpPlanRow.Appx, Nothing, "not_present")
                Case 60
                    Change.Rows.Add(New McpPlanRow() With {
                        .Name = "",
                        .Setting = McpPlanRow.KeyboardDriver,
                        .Current = CInt(RevertStep.OptionOverrides(SetKeyboardLayeredDriverIO.OptionCurrentDriverType)).ToString(CultureInfo.InvariantCulture),
                        .Proposed = CInt(RevertStep.OptionOverrides(SetKeyboardLayeredDriverIO.OptionNewDriverType)).ToString(CultureInfo.InvariantCulture)
                    })
                Case Else
                    Throw InvalidChange(Request.Position, "this kind of change can only be reverted by the user, in the change history of DISMTools.")
            End Select
            If Change.Rows.Count = rowsBefore Then Throw InvalidChange(Request.Position, "the image is already as it was before " & RevertStep.RevertsChange & ".")
            For Each row As McpPlanRow In Change.Rows.Skip(rowsBefore)
                row.RunStep = RevertStep
            Next
        End Sub

        Private Shared Sub AddNamedRows(Change As McpPlannedChange, RevertStep As ImageOperationStep, OptionName As String, Setting As String, States As Dictionary(Of String, String), Proposed As String)
            For Each name As String In DirectCast(RevertStep.OptionOverrides(OptionName), List(Of String))
                Dim itemName As String = name
                Dim current As String = "installed"
                Dim earlierRow As McpPlanRow = Change.Rows.LastOrDefault(Function(row) row.Setting = Setting AndAlso String.Equals(row.Name, itemName, StringComparison.OrdinalIgnoreCase))
                If earlierRow IsNot Nothing Then
                    current = earlierRow.Proposed
                ElseIf States IsNot Nothing AndAlso Not States.TryGetValue(name, current) Then
                    current = "not_present"
                End If
                Change.Rows.Add(New McpPlanRow() With {.Name = name, .Setting = Setting, .Current = current, .Proposed = Proposed})
            Next
        End Sub

        Private Shared Function GetBlockerText(Blocker As ChangeRevertBlocker) As String
            Select Case Blocker
                Case ChangeRevertBlocker.NothingToRevert : Return "nothing was changed."
                Case ChangeRevertBlocker.PayloadRemoved : Return "the files of the features were removed. Enable them with enable_features and a source."
                Case ChangeRevertBlocker.NoPackageNames : Return "the names of the packages were not recorded."
                Case ChangeRevertBlocker.AppxNotFound : Return "its AppX packages were not found in the image, or more than one could be them. The user can choose them in the change history of DISMTools."
                Case ChangeRevertBlocker.NoPreviousDriver : Return "there was no keyboard layered driver before."
                Case ChangeRevertBlocker.EditionChanged : Return "the edition of the image was changed afterwards."
                Case ChangeRevertBlocker.ComponentsCleaned : Return "the component store was cleaned up afterwards."
                Case ChangeRevertBlocker.Discarded : Return "it was discarded when the image was unmounted."
                Case ChangeRevertBlocker.AlreadyReverted : Return "it is already reverted."
                Case ChangeRevertBlocker.ServicesNotRevertible : Return "the backup of the services no longer exists, or their previous settings are not known."
            End Select
            Return "this kind of change has no opposite."
        End Function

        Private Shared Sub AddRow(Change As McpPlannedChange, Service As WindowsService, Setting As String, Current As String, Proposed As String)
            Change.Rows.Add(New McpPlanRow() With {.Name = Service.Name, .DisplayName = If(String.IsNullOrEmpty(Service.DisplayName), Nothing, Service.DisplayName), .Setting = Setting, .Current = Current, .Proposed = Proposed})
        End Sub

        Private Shared Function GetText(Value As Boolean) As String
            Return If(Value, "true", "false")
        End Function

        Private Shared Function InvalidChange(Position As Integer, Problem As String) As McpException
            Return New McpException(McpErrorCodes.InvalidChange, "Change " & Position & ": " & Problem & " Nothing was proposed to the user.")
        End Function

#End Region

    End Class

End Namespace
