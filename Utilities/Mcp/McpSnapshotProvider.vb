Option Strict On

Imports System.Globalization
Imports System.Threading
Imports DISMTools.Elements.Contemporaneus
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
            If (Mode = McpModes.OnlineInstallation OrElse Mode = McpModes.OfflineInstallation) AndAlso Not GetOptions().AllowInstallations Then Throw McpServerOptions.NotAllowed("installations")
        End Sub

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
