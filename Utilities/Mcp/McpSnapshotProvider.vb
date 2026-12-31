Option Strict On

Imports System.Globalization
Imports System.Runtime.InteropServices
Imports System.Threading
Imports DISMTools.Elements
Imports DISMTools.Elements.Contemporaneus
Imports DISMTools.Elements.Contemporaneus.ImageOperations
Imports DISMTools.Utilities.ReportingUtilities

Namespace Utilities.Mcp

    ''' <summary>
    ''' Copies the state of the main form for MCP clients
    ''' </summary>
    Public Class McpSnapshotProvider
        Implements IMcpStateProvider

        ''' <summary>
        ''' How long to wait for the UI thread, in milliseconds
        ''' </summary>
        Private Const UiTimeoutMs As Integer = 5000

        <DllImport("user32.dll")>
        Private Shared Function IsWindowEnabled(hWnd As IntPtr) As <MarshalAs(UnmanagedType.Bool)> Boolean
        End Function

        Public Function GetHello() As McpHello Implements IMcpStateProvider.GetHello
            Return New McpHello() With {
                .Protocol = McpRequestRouter.ProtocolVersion,
                .Program = "DISMTools",
                .Version = GetProgramVersion(),
                .Branch = MainForm.dtBranch
            }
        End Function

        Public Function GetWindowInfo() As McpWindowInfo Implements IMcpStateProvider.GetWindowInfo
            Dim info As New McpWindowInfo() With {
                .Instance = GetInstance(),
                .Version = GetProgramVersion()
            }
            CopyFromUi(Sub(uiForm As MainForm)
                           info.Mode = GetMode(uiForm)
                           If info.Mode = McpModes.Project Then info.ProjectName = uiForm.prjName
                       End Sub)
            Return info
        End Function

        Public Function GetSession() As McpSession Implements IMcpStateProvider.GetSession
            Dim session As New McpSession() With {
                .Instance = GetInstance(),
                .ChangesAllowed = False,
                .Items = New Dictionary(Of String, McpItemStatus)
            }
            CopyFromUi(Sub(uiForm As MainForm)
                           session.Mode = GetMode(uiForm)
                           session.Generation = uiForm.ItemStatus.Generation
                           session.ChangesAllowed = uiForm.McpOptions.AllowChanges AndAlso (GetImageOfProject(uiForm) IsNot Nothing OrElse GetProjectWithoutImage(uiForm) IsNot Nothing)
                           If session.Mode = McpModes.Project Then session.Project = New McpProject() With {.Name = uiForm.prjName, .Path = uiForm.projPath}
                           session.Image = GetImage(uiForm, session.Mode)
                           session.Items.Add(McpItemKinds.Packages, GetItemStatus(uiForm, ImageItemKind.Packages))
                           session.Items.Add(McpItemKinds.Features, GetItemStatus(uiForm, ImageItemKind.Features))
                           session.Items.Add(McpItemKinds.AppxPackages, GetItemStatus(uiForm, ImageItemKind.AppxPackages))
                           session.Items.Add(McpItemKinds.Capabilities, GetItemStatus(uiForm, ImageItemKind.Capabilities))
                           session.Items.Add(McpItemKinds.Drivers, GetItemStatus(uiForm, ImageItemKind.Drivers))
                       End Sub)
            CheckMode(session.Mode)
            Return session
        End Function

        Public Function GetMountedImages() As McpMountedImages Implements IMcpStateProvider.GetMountedImages
            Dim mountedImages As New McpMountedImages() With {.Images = New List(Of McpMountedImage)}
            Dim lastDetection As Nullable(Of Boolean) = Nothing
            CopyFromUi(Sub(uiForm As MainForm)
                           lastDetection = ImageUtils.LastDetectionSucceeded
                           mountedImages.RefreshPaused = uiForm.IsMountedImageDetectorPaused
                           Dim currentMountDir As String = If(GetMode(uiForm) = McpModes.Project AndAlso uiForm.IsImageMounted, uiForm.MountDir, Nothing)
                           For Each mountedImage As WindowsImage In uiForm.MountedImageList
                               mountedImages.Images.Add(New McpMountedImage() With {
                                   .File = mountedImage.ImageFile,
                                   .Index = mountedImage.ImageIndex,
                                   .MountDir = mountedImage.ImageMountDirectory,
                                   .MountStatus = McpEnumNames.GetMountStatus(mountedImage.ImageMountStatus),
                                   .MountMode = McpEnumNames.GetMountMode(mountedImage.ImageMountMode),
                                   .IsCurrent = IsSameFolder(mountedImage.ImageMountDirectory, currentMountDir)
                               })
                           Next
                       End Sub)
            ' In both cases the list is empty, but that does not mean that there are no mounted images
            If Not lastDetection.HasValue Then Throw New McpException(McpErrorCodes.StillLoading, "DISMTools has not looked for mounted images yet.", True)
            If Not lastDetection.Value Then Throw New McpException(McpErrorCodes.LoadFailed, "DISMTools could not get the mounted images.")
            Return mountedImages
        End Function

        Public Function GetOptions() As McpServerOptions Implements IMcpStateProvider.GetOptions
            Dim uiForm As MainForm = MainForm.Current
            If uiForm Is Nothing Then Throw UiBusy()
            Return uiForm.McpOptions
        End Function

        Public Function GetInstanceId() As String Implements IMcpStateProvider.GetInstanceId
            Return GetInstance()
        End Function

        Public Function GetItems(Kind As String) As McpItemSnapshot Implements IMcpStateProvider.GetItems
            Dim itemKind As ImageItemKind = GetItemKind(Kind)
            Dim snapshot As New McpItemSnapshot() With {.Notes = New List(Of String)}
            Dim status As McpItemStatus = Nothing
            ' Only the lists are copied on the UI thread. Their objects do not change
            Dim objects As List(Of Object) = Nothing
            Dim mode As String = Nothing
            CopyFromUi(Sub(uiForm As MainForm)
                           mode = GetMode(uiForm)
                           status = GetItemStatus(uiForm, itemKind)
                           If status.Status <> McpItemStates.Ready Then Exit Sub
                           snapshot.Generation = uiForm.ItemStatus.Generation
                           snapshot.Source = status.Source
                           Dim source As ImageItemSource = uiForm.ItemStatus.GetStatus(itemKind, uiForm.CurrentImage).Source
                           objects = CopyItems(uiForm.CurrentImage, itemKind, source <> ImageItemSource.DismApi)
                           If itemKind = ImageItemKind.Drivers AndAlso Not uiForm.AllDrivers Then snapshot.Notes.Add(McpItemNotes.ThirdPartyDriversOnly)
                           If source = ImageItemSource.PowerShell Then
                               If uiForm.SkipNonRemovable Then snapshot.Notes.Add(McpItemNotes.NonRemovableAppxSkipped)
                               If uiForm.SkipFrameworks Then snapshot.Notes.Add(McpItemNotes.FrameworkAppxSkipped)
                           End If
                       End Sub)
            CheckMode(mode)
            Select Case status.Status
                Case McpItemStates.NoImage : Throw New McpException(McpErrorCodes.NoImage, "No image or installation is open in DISMTools.")
                Case McpItemStates.Loading : Throw New McpException(McpErrorCodes.StillLoading, "DISMTools is still loading the information of the image.", True)
                Case McpItemStates.NotLoaded : Throw New McpException(McpErrorCodes.NotLoaded, "This information is not loaded. The user has to reload it in DISMTools.")
                Case McpItemStates.NotApplicable : Throw New McpException(McpErrorCodes.NotApplicable, "The image does not support this kind of item.")
                Case McpItemStates.Failed : Throw New McpException(McpErrorCodes.LoadFailed, "DISMTools could not read this information: " & status.Error)
            End Select
            snapshot.Items = objects.Select(Function(item) McpItemFactory.Create(item)).ToList()
            Return snapshot
        End Function

        Public Function GetChangeHistory(Scope As String) As McpHistorySource Implements IMcpStateProvider.GetChangeHistory
            Dim mode As String = Nothing
            Dim projectFolder As String = Nothing
            Dim imageFile As String = Nothing
            Dim imageIndex As Integer = 0
            CopyFromUi(Sub(uiForm As MainForm)
                           mode = GetMode(uiForm)
                           projectFolder = uiForm.projPath
                           If Not uiForm.IsImageMounted Then Exit Sub
                           imageFile = uiForm.SourceImg
                           imageIndex = uiForm.ImgIndex
                       End Sub)
            If mode = McpModes.None Then Throw New McpException(McpErrorCodes.NoImage, "No project is open in DISMTools.")
            If mode <> McpModes.Project Then Throw New McpException(McpErrorCodes.NotAvailableInMode, "DISMTools only records the changes of projects, not those of installations.")
            Dim source As New McpHistorySource() With {.Reader = ReportingServices.GetChangeHistory()}
            ' The reader can also be the one of another project, if it was opened in the meantime
            If source.Reader Is Nothing OrElse Not IsSameFolder(source.Reader.ReportsPath, System.IO.Path.Combine(projectFolder, "reports")) Then
                Throw New McpException(McpErrorCodes.LoadFailed, "The change history of the project is not available.")
            End If
            If Scope = McpHistoryScopes.Project Then
                source.ImageGuids = source.Reader.GetImageGuidsWithChanges()
                Return source
            End If
            If Not ReportingServices.IsValidImageFile(imageFile) Then Throw New McpException(McpErrorCodes.NoImage, "The project has no mounted image. Use the project scope to get the changes of all its images.")
            source.ImageGuids = New List(Of Guid)
            Dim entry As ImageMapEntry = ReportingServices.GetImageEntry(imageFile, imageIndex)
            Dim imageGuid As Guid
            If entry IsNot Nothing AndAlso Guid.TryParse(entry.Guid, imageGuid) Then source.ImageGuids.Add(imageGuid)
            Return source
        End Function

        ''' <summary>
        ''' Makes sure that the user allows reading what the window is managing
        ''' </summary>
        ''' <param name="Mode">The mode that was copied along with the information, as it can change between two copies</param>
        Private Sub CheckMode(Mode As String)
            If (Mode = McpModes.OnlineInstallation OrElse Mode = McpModes.OfflineInstallation) AndAlso Not GetOptions().AllowInstallations Then Throw McpServerOptions.NotAllowed("reading installations")
        End Sub

        Public Function GetServices() As McpServiceSnapshot Implements IMcpStateProvider.GetServices
            Dim mode As String = Nothing
            Dim mountDir As String = Nothing
            Dim problem As McpException = Nothing
            CopyFromUi(Sub(uiForm As MainForm)
                           mode = GetMode(uiForm)
                           mountDir = uiForm.MountDir
                           problem = GetServiceProblem(uiForm, True)
                       End Sub)
            CheckMode(mode)
            If problem IsNot Nothing Then Throw problem
            Return McpServiceReader.Read(mode, mountDir, True)
        End Function

        Public Function ProposeChanges(Requests As List(Of McpChangeRequest), Reason As String) As McpPlanInfo Implements IMcpStateProvider.ProposeChanges
            Dim context As McpPlanContext = ReadPlanContext(Requests)
            If McpPlanStore.HasActivePlan() Then Throw AnotherPlan()
            Dim plannedChanges As List(Of McpPlannedChange) = McpPlanBuilder.Build(Requests, ReadPlanData(Requests, context))
            ' Reading the image takes a moment. Do not show a plan for one that is no longer there
            If Not context.IsSameAs(ReadPlanContext(Requests)) Then Throw New McpException(McpErrorCodes.Busy, "The user changed the image while the changes were being checked.", True)
            Dim plan As New McpPlan(context, Reason, Requests, plannedChanges)
            If Not McpPlanStore.TryAdd(plan) Then Throw AnotherPlan()
            Try
                CopyFromUi(Sub(uiForm As MainForm) uiForm.ShowMcpPlan(plan))
            Catch ex As Exception
                McpPlanStore.Decide(plan, McpPlanStates.Cancelled, "It could not be shown to the user.")
                Throw
            End Try
            Return McpPlanStore.Describe(plan.Id)
        End Function

        ''' <summary>
        ''' Reads what is needed to check some changes. Must not run on the UI thread
        ''' </summary>
        Public Function ReadPlanData(Requests As List(Of McpChangeRequest), Context As McpPlanContext) As McpPlanData
            Dim data As New McpPlanData() With {.Context = Context}
            If Requests.Any(Function(request) request.Type = McpChangeTypes.MountImage) Then
                If Not GetOptions().AllowImageFiles Then Throw McpServerOptions.NotAllowed("reading image files")
                CopyFromUi(Sub(uiForm As MainForm) data.MountedFiles = uiForm.MountedImageList.Select(Function(image) image.ImageFile).Where(Function(imageFile) Not String.IsNullOrEmpty(imageFile)).ToList())
                data.IsMountFolderInUse = System.IO.Directory.Exists(Context.MountDir) AndAlso System.IO.Directory.EnumerateFileSystemEntries(Context.MountDir).Any()
            End If
            Dim needsServices As Boolean = Requests.Any(Function(request) request.IsServiceChange)
            Dim needsFeatures As Boolean = Requests.Any(Function(request) request.IsFeatureChange)
            Dim needsCapabilities As Boolean = Requests.Any(Function(request) request.IsCapabilityChange)
            Dim needsAppx As Boolean = Requests.Any(Function(request) request.IsAppxChange)
            Dim addedAppx As New List(Of ChangeHistoryEntry)

            Dim needsHistory As List(Of McpChangeRequest) = Requests.Where(Function(request) request.Type = McpChangeTypes.RevertChanges OrElse request.Type = McpChangeTypes.RestoreService).ToList()
            If needsHistory.Count > 0 Then
                If Not GetOptions().AllowChangeHistory Then Throw McpServerOptions.NotAllowed("reading the change history")
                Dim source As McpHistorySource = GetChangeHistory(McpHistoryScopes.CurrentImage)
                data.History = New List(Of ChangeHistoryEntry)
                If source.ImageGuids.Count > 0 Then data.History = source.Reader.Query(New ChangeQuery() With {.ImageGuids = source.ImageGuids})
                For Each request As McpChangeRequest In needsHistory.Where(Function(otherRequest) otherRequest.Type = McpChangeTypes.RevertChanges)
                    For Each changeId As String In request.Names
                        Dim entry As ChangeHistoryEntry = McpPlanBuilder.FindChange(data.History, changeId, request.Position)
                        If ChangeReverter.IsServiceChange(entry) Then needsServices = True
                        If entry.OperationNumber = 30 OrElse entry.OperationNumber = 31 Then needsFeatures = True
                        If entry.OperationNumber = 64 Then needsCapabilities = True
                        If entry.OperationNumber = 37 Then addedAppx.Add(entry)
                    Next
                Next
            End If

            If needsFeatures Then data.Features = ReadStates(McpItemKinds.Features)
            If needsCapabilities Then data.Capabilities = ReadStates(McpItemKinds.Capabilities)
            If Requests.Any(Function(request) request.Type = McpChangeTypes.RemovePackages) Then data.Packages = ReadStates(McpItemKinds.Packages)
            If Requests.Any(Function(request) request.IsDriverChange) Then
                data.Drivers = ReadContents(Of McpDriverItem)(McpItemKinds.Drivers)
                CopyFromUi(Sub(uiForm As MainForm) data.IsWindows7 = uiForm.CurrentImage IsNot Nothing AndAlso uiForm.CurrentImage.ImageVersion IsNot Nothing AndAlso
                                                                     uiForm.CurrentImage.ImageVersion.Major = 6 AndAlso uiForm.CurrentImage.ImageVersion.Minor = 1)
            End If
            If needsAppx OrElse addedAppx.Count > 0 Then
                data.AppxPackages = ReadContents(Of McpAppxItem)(McpItemKinds.AppxPackages)
                ReadIdentities(Requests)
                If addedAppx.Count > 0 Then data.AddedAppxPackages = AppxRevertMatcher.Prepare(addedAppx, data.AppxPackages.Keys, GetWorkFolder())
            End If
            If needsServices Then data.Services = McpServiceReader.Read(McpModes.Project, Context.MountDir, False).Services
            Return data
        End Function

        Private Function ReadStates(Kind As String) As Dictionary(Of String, String)
            Dim states As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
            For Each item As McpItem In GetItems(Kind).Items
                states(item.SortKey) = item.State
            Next
            Return states
        End Function

        Private Function ReadContents(Of T)(Kind As String) As Dictionary(Of String, T)
            Dim contents As New Dictionary(Of String, T)(StringComparer.OrdinalIgnoreCase)
            For Each item As McpItem In GetItems(Kind).Items
                contents(item.SortKey) = DirectCast(item.Content, T)
            Next
            Return contents
        End Function

        ''' <summary>
        ''' Reads the identity of the AppX packages to add. It can't change later, as their files stay open
        ''' </summary>
        Private Shared Sub ReadIdentities(Requests As List(Of McpChangeRequest))
            For Each packageFile As McpPlanFile In Requests.Where(Function(request) request.Type = McpChangeTypes.AddAppx).SelectMany(Function(request) request.Files).Where(Function(file) file.Identity Is Nothing)
                Dim workFolder As String = GetWorkFolder()
                Try
                    packageFile.Identity = AppxManifestScanner.Scan(packageFile.Path, workFolder, False)
                Finally
                    Try
                        If System.IO.Directory.Exists(workFolder) Then System.IO.Directory.Delete(workFolder, True)
                    Catch ex As Exception
                        DynaLog.LogMessage("Could not delete a temporary folder. Error message: " & ex.Message)
                    End Try
                End Try
            Next
        End Sub

        ''' <summary>
        ''' Gets a folder to extract manifests to. It is not in the temporary folder of the user, as other programs could change them there
        ''' </summary>
        Private Shared Function GetWorkFolder() As String
            Return System.IO.Path.Combine(Application.StartupPath, "tempinfo", "mcp_" & Guid.NewGuid().ToString("N"))
        End Function

        Private Shared Function AnotherPlan() As McpException
            Return New McpException(McpErrorCodes.Busy, "Another plan is waiting for the user or running.", True)
        End Function

        Private Shared Function ReadPlanContext(Requests As List(Of McpChangeRequest)) As McpPlanContext
            Dim context As McpPlanContext = Nothing
            Dim problem As McpException = Nothing
            CopyFromUi(Sub(uiForm As MainForm)
                           Try
                               context = GetPlanContext(uiForm, Requests)
                           Catch ex As McpException
                               problem = ex
                           End Try
                       End Sub)
            If problem IsNot Nothing Then Throw problem
            Return context
        End Function

        ''' <summary>
        ''' Gets the image that a plan can change. Call it on the UI thread
        ''' </summary>
        ''' <remarks>Throws an McpException when the image can't be changed now, or at all: read_only_mode, no_image, read_only_image, path_not_allowed, still_loading or busy</remarks>
        Public Shared Function GetPlanContext(UiForm As MainForm, Requests As List(Of McpChangeRequest)) As McpPlanContext
            Dim mode As String = GetMode(UiForm)
            If mode = McpModes.OnlineInstallation OrElse mode = McpModes.OfflineInstallation Then Throw New McpException(McpErrorCodes.ReadOnlyMode, "Installations are read-only. Only the mounted image of a project can be changed.")
            If Requests.Any(Function(request) request.Type = McpChangeTypes.MountImage) Then Return GetMountContext(UiForm, mode)
            Dim context As McpPlanContext = GetImageOfProject(UiForm)
            If context Is Nothing Then Throw New McpException(McpErrorCodes.NoImage, "There is no project with a mounted image open in DISMTools.")
            If IsSystemFolder(context.MountDir) Then Throw New McpException(McpErrorCodes.PathNotAllowed, "The folder of the image belongs to an installation.")
            Dim mountedImage As WindowsImage = UiForm.MountedImageList.FirstOrDefault(Function(image) IsSameFolder(image.ImageMountDirectory, context.MountDir))
            If mountedImage Is Nothing Then Throw New McpException(McpErrorCodes.NoImage, "The image of the project is not mounted.")
            If McpEnumNames.GetMountMode(mountedImage.ImageMountMode) <> "read_write" AndAlso Not Requests.All(Function(request) request.Type = McpChangeTypes.UnmountImage AndAlso Not request.SavesImage) Then Throw New McpException(McpErrorCodes.ReadOnlyImage, "The image is mounted as read-only.")
            If McpEnumNames.GetMountStatus(mountedImage.ImageMountStatus) <> "ok" Then Throw New McpException(McpErrorCodes.ReadOnlyImage, "The image needs attention before it can be changed. The user has to reload or repair it.")
            Dim problem As McpException = GetServiceProblem(UiForm, True)
            If problem IsNot Nothing Then Throw problem
            Return context
        End Function

        Private Shared Function GetMountContext(UiForm As MainForm, Mode As String) As McpPlanContext
            If Mode <> McpModes.Project Then Throw New McpException(McpErrorCodes.NoImage, "There is no project open in DISMTools.")
            Dim context As McpPlanContext = GetProjectWithoutImage(UiForm)
            If context Is Nothing Then Throw New McpException(McpErrorCodes.InvalidChange, "The project already has a mounted image. It has to be unmounted first.")
            If IsSystemFolder(context.MountDir) Then Throw New McpException(McpErrorCodes.PathNotAllowed, "The folder of the project belongs to an installation.")
            Dim problem As McpException = GetServiceProblem(UiForm, False)
            If problem IsNot Nothing Then Throw problem
            Return context
        End Function

        ''' <summary>
        ''' Gets the project when it has no mounted image. Call it on the UI thread
        ''' </summary>
        ''' <returns>The project, with the folder where its image is mounted, or Nothing when there is no project, or it has an image</returns>
        Public Shared Function GetProjectWithoutImage(UiForm As MainForm) As McpPlanContext
            If GetMode(UiForm) <> McpModes.Project OrElse UiForm.IsImageMounted OrElse String.IsNullOrEmpty(UiForm.projPath) Then Return Nothing
            Return New McpPlanContext() With {.ProjectPath = UiForm.projPath, .ImageFile = "", .MountDir = System.IO.Path.Combine(UiForm.projPath, "mount")}
        End Function

        ''' <summary>
        ''' Determines whether what a plan changes is still open. Call it on the UI thread
        ''' </summary>
        Public Shared Function IsStillOpen(UiForm As MainForm, Context As McpPlanContext) As Boolean
            Return Context.IsSameAs(If(Context.ImageFile = "", GetProjectWithoutImage(UiForm), GetImageOfProject(UiForm)))
        End Function

        ''' <summary>
        ''' Gets the mounted image of the project. Call it on the UI thread
        ''' </summary>
        ''' <returns>The image, or Nothing when there is no project, or it has no image</returns>
        Public Shared Function GetImageOfProject(UiForm As MainForm) As McpPlanContext
            If GetMode(UiForm) <> McpModes.Project OrElse Not UiForm.IsImageMounted OrElse Not ReportingServices.IsValidImageFile(UiForm.SourceImg) OrElse String.IsNullOrEmpty(UiForm.MountDir) Then Return Nothing
            Return New McpPlanContext() With {.ProjectPath = UiForm.projPath, .ImageFile = UiForm.SourceImg, .ImageIndex = UiForm.ImgIndex, .MountDir = UiForm.MountDir}
        End Function

        ''' <summary>
        ''' Gets why the services can't be read or changed now. Call it on the UI thread
        ''' </summary>
        ''' <returns>The reason, or Nothing when they can</returns>
        Private Shared Function GetServiceProblem(UiForm As MainForm, NeedsImage As Boolean) As McpException
            If NeedsImage AndAlso (GetMode(UiForm) = McpModes.None OrElse Not UiForm.IsImageMounted) Then Return New McpException(McpErrorCodes.NoImage, "No image or installation is open in DISMTools.")
            If UiForm.ImgBW.IsBusy Then Return New McpException(McpErrorCodes.StillLoading, "DISMTools is still loading the information of the image.", True)
            ' A dialog disables the window. The other windows work with the registry of the image without disabling it
            If Not IsWindowEnabled(UiForm.Handle) OrElse Application.OpenForms.Cast(Of Form)().Any(Function(openForm) openForm.Visible AndAlso
                    (TypeOf openForm Is ProgressPanel OrElse TypeOf openForm Is ServiceManagementForm OrElse TypeOf openForm Is RegistryControlPanel)) Then
                Return New McpException(McpErrorCodes.Busy, "The user has a dialog open in DISMTools, or an operation is running. Ask them to finish first.", True)
            End If
            Return Nothing
        End Function

        ''' <summary>
        ''' Determines whether a folder is the root of a drive, or part of the running system
        ''' </summary>
        Private Shared Function IsSystemFolder(Folder As String) As Boolean
            Dim fullPath As String = System.IO.Path.GetFullPath(Folder).TrimEnd("\"c)
            If fullPath.Length <= 2 OrElse IsSameFolder(fullPath, System.IO.Path.GetPathRoot(fullPath)) Then Return True
            Dim windowsFolder As String = Environment.GetFolderPath(Environment.SpecialFolder.Windows).TrimEnd("\"c)
            Return IsSameFolder(fullPath, windowsFolder) OrElse fullPath.StartsWith(windowsFolder & "\", StringComparison.OrdinalIgnoreCase)
        End Function

        Private Shared Function GetItemKind(Kind As String) As ImageItemKind
            Select Case Kind
                Case McpItemKinds.Packages : Return ImageItemKind.Packages
                Case McpItemKinds.Features : Return ImageItemKind.Features
                Case McpItemKinds.AppxPackages : Return ImageItemKind.AppxPackages
                Case McpItemKinds.Capabilities : Return ImageItemKind.Capabilities
                Case McpItemKinds.Drivers : Return ImageItemKind.Drivers
            End Select
            Throw New ArgumentOutOfRangeException("Kind")
        End Function

        Private Shared Function CopyItems(Image As WindowsImage, Kind As ImageItemKind, IsBackup As Boolean) As List(Of Object)
            Dim items As System.Collections.IEnumerable = Nothing
            Select Case Kind
                Case ImageItemKind.Packages : items = If(IsBackup, DirectCast(Image.ImagePackages_Backup, System.Collections.IEnumerable), Image.ImagePackages)
                Case ImageItemKind.Features : items = If(IsBackup, DirectCast(Image.ImageFeatures_Backup, System.Collections.IEnumerable), Image.ImageFeatures)
                Case ImageItemKind.AppxPackages : items = If(IsBackup, DirectCast(Image.ImageAppxPackages_Backup, System.Collections.IEnumerable), Image.ImageAppxPackages)
                Case ImageItemKind.Capabilities : items = If(IsBackup, DirectCast(Image.ImageCapabilities_Backup, System.Collections.IEnumerable), Image.ImageCapabilities)
                Case ImageItemKind.Drivers : items = If(IsBackup, DirectCast(Image.ImageDrivers_Backup, System.Collections.IEnumerable), Image.ImageDrivers)
            End Select
            Return items.Cast(Of Object)().ToList()
        End Function

        ''' <summary>
        ''' Copies the information of the image or installation. Call it on the UI thread
        ''' </summary>
        ''' <returns>The information, or Nothing when there is no image</returns>
        Private Shared Function GetImage(UiForm As MainForm, Mode As String) As McpImage
            If Mode = McpModes.None OrElse Not UiForm.IsImageMounted Then Return Nothing
            Dim info As New McpImage() With {.MountDir = UiForm.MountDir}
            Dim isProject As Boolean = (Mode = McpModes.Project)
            If isProject Then
                info.File = UiForm.SourceImg
                info.Index = UiForm.ImgIndex
                ' This list is refreshed all the time, while the current image keeps the values it had when it was read
                Dim mountedImage As WindowsImage = UiForm.MountedImageList.FirstOrDefault(Function(image) IsSameFolder(image.ImageMountDirectory, UiForm.MountDir))
                If mountedImage IsNot Nothing Then
                    info.MountMode = McpEnumNames.GetMountMode(mountedImage.ImageMountMode)
                    info.MountStatus = McpEnumNames.GetMountStatus(mountedImage.ImageMountStatus)
                End If
            End If

            ' The rest is being replaced while the background processes run
            Dim currentImage As WindowsImage = UiForm.CurrentImage
            If UiForm.ImgBW.IsBusy OrElse currentImage Is Nothing Then Return info
            ' The program finds the current image by its file. If the same file is mounted more than once, it can be the wrong one
            If isProject AndAlso Not IsSameFolder(currentImage.ImageMountDirectory, UiForm.MountDir) Then Return info

            info.Name = NullIfEmpty(currentImage.ImageName)
            info.Edition = NullIfEmpty(currentImage.ImageEditionId)
            info.InstallationType = NullIfEmpty(currentImage.ImageInstallationType)
            Dim imageVersion As Version = currentImage.ImageVersion
            ' In installation modes, only the label has the complete version
            Dim labelVersion As Version = Nothing
            If Not isProject AndAlso Version.TryParse(UiForm.Label48.Text, labelVersion) Then imageVersion = labelVersion
            If imageVersion IsNot Nothing AndAlso imageVersion.Major > 0 Then info.Version = imageVersion.ToString()
            ' The program does not read these in installation modes. The default architecture is x86, so it can't be told from one that was not read
            If isProject AndAlso info.Edition IsNot Nothing Then
                info.Architecture = McpEnumNames.GetArchitecture(currentImage.ImageArchitecture)
                If currentImage.ImageLanguages IsNot Nothing Then
                    info.Languages = currentImage.ImageLanguages.Where(Function(language) language IsNot Nothing).Select(Function(language) language.Name).ToList()
                End If
                If currentImage.ImageDefaultLanguage IsNot Nothing Then info.DefaultLanguage = NullIfEmpty(currentImage.ImageDefaultLanguage.Name)
            End If
            Return info
        End Function

        ''' <summary>
        ''' Gets whether a kind of item is loaded. Call it on the UI thread
        ''' </summary>
        Private Shared Function GetItemStatus(UiForm As MainForm, Kind As ImageItemKind) As McpItemStatus
            If GetMode(UiForm) = McpModes.None OrElse Not UiForm.IsImageMounted Then Return New McpItemStatus() With {.Status = McpItemStates.NoImage}
            If UiForm.ImgBW.IsBusy Then Return New McpItemStatus() With {.Status = McpItemStates.Loading}
            Dim itemStatus As ImageItemStatus = UiForm.ItemStatus.GetStatus(Kind, UiForm.CurrentImage)
            Dim info As New McpItemStatus() With {.Status = McpEnumNames.GetItemState(itemStatus.State), .Error = itemStatus.ErrorMessage}
            If itemStatus.State = ImageItemState.Ready Then
                info.Count = GetItemCount(itemStatus.Image, Kind, itemStatus.Source)
                info.Source = McpEnumNames.GetItemSource(itemStatus.Source)
            End If
            Return info
        End Function

        Private Shared Function GetItemCount(Image As WindowsImage, Kind As ImageItemKind, Source As ImageItemSource) As Integer
            Dim isBackup As Boolean = (Source <> ImageItemSource.DismApi)
            Select Case Kind
                Case ImageItemKind.Packages : Return If(isBackup, Image.ImagePackages_Backup.Count, Image.ImagePackages.Count)
                Case ImageItemKind.Features : Return If(isBackup, Image.ImageFeatures_Backup.Count, Image.ImageFeatures.Count)
                Case ImageItemKind.AppxPackages : Return If(isBackup, Image.ImageAppxPackages_Backup.Count, Image.ImageAppxPackages.Count)
                Case ImageItemKind.Capabilities : Return If(isBackup, Image.ImageCapabilities_Backup.Count, Image.ImageCapabilities.Count)
                Case ImageItemKind.Drivers : Return If(isBackup, Image.ImageDrivers_Backup.Count, Image.ImageDrivers.Count)
            End Select
            Throw New ArgumentOutOfRangeException("Kind")
        End Function

        Private Shared Function IsSameFolder(Folder As String, OtherFolder As String) As Boolean
            If String.IsNullOrEmpty(Folder) OrElse String.IsNullOrEmpty(OtherFolder) Then Return False
            Return String.Equals(Folder.TrimEnd("\"c), OtherFolder.TrimEnd("\"c), StringComparison.OrdinalIgnoreCase)
        End Function

        Private Shared Function NullIfEmpty(Text As String) As String
            Return If(String.IsNullOrEmpty(Text), Nothing, Text)
        End Function

        Private Shared Function GetInstance() As String
            Using current As Process = Process.GetCurrentProcess()
                Return current.Id.ToString(CultureInfo.InvariantCulture)
            End Using
        End Function

        ''' <summary>
        ''' Gets the version of the program
        ''' </summary>
        ''' <remarks>
        ''' Do not use My.Application here: its objects are per-thread, and creating one installs a Windows Forms synchronization context on
        ''' the background thread. Whatever is awaited on that thread afterwards never continues, as nothing pumps its messages
        ''' </remarks>
        Private Shared Function GetProgramVersion() As String
            Return GetType(McpSnapshotProvider).Assembly.GetName().Version.ToString()
        End Function

        ''' <summary>
        ''' Gets what the form is managing. Installation modes also set isProjectLoaded, so they must be checked first
        ''' </summary>
        Private Shared Function GetMode(UiForm As MainForm) As String
            If UiForm.OnlineManagement Then Return McpModes.OnlineInstallation
            If UiForm.OfflineManagement Then Return McpModes.OfflineInstallation
            If UiForm.isProjectLoaded Then Return McpModes.Project
            Return McpModes.None
        End Function

        ''' <summary>
        ''' Runs an action on the UI thread, without waiting for longer than UiTimeoutMs
        ''' </summary>
        ''' <param name="CopyState">Copies what is needed from the form. It must be quick and must not change anything</param>
        ''' <remarks>UiThread.RunOnUi is not used here because it waits without a limit, and returns nothing when the form goes away</remarks>
        Private Shared Sub CopyFromUi(CopyState As Action(Of MainForm))
            Dim uiForm As MainForm = MainForm.Current
            If uiForm Is Nothing OrElse uiForm.IsDisposed OrElse Not uiForm.IsHandleCreated Then Throw UiBusy()
            Dim failure As Exception = Nothing
            Dim pendingCopy As IAsyncResult
            Try
                pendingCopy = uiForm.BeginInvoke(New MethodInvoker(Sub()
                                                                       Try
                                                                           CopyState(uiForm)
                                                                       Catch ex As Exception
                                                                           failure = ex
                                                                       End Try
                                                                   End Sub))
            Catch ex As InvalidOperationException
                ' The window handle was destroyed in the meantime (the program is closing)
                Throw UiBusy()
            End Try
            If Not pendingCopy.AsyncWaitHandle.WaitOne(UiTimeoutMs) Then Throw UiBusy()
            If failure IsNot Nothing Then Throw New InvalidOperationException("Could not copy the state of the program", failure)
        End Sub

        Private Shared Function UiBusy() As McpException
            Return New McpException(McpErrorCodes.UiBusy, "DISMTools is busy and did not answer in time.", True)
        End Function

    End Class

End Namespace
