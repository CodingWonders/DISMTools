Imports System.Windows.Forms
Imports System.IO
Imports Microsoft.VisualBasic.ControlChars
Imports System.Text.Encoding
Imports Microsoft.Dism
Imports System.Threading
Imports DISMTools.Utilities
Imports Microsoft.Win32
Imports System.Threading.Tasks
Imports DISMTools.Elements.Contemporaneus.ImageEXProperties

Public Class ImgInfoSaveDlg

    ' Like ProgressPanel, this dialog is task-based. This integer represents the task that will be run. It can be:
    ' - 0, to save every information possible (image, packages, features, and so on)
    ' - 1, to save image information (only in offline image mode)
    ' - 2, to save installed package information
    ' - 3, to save information of the package files specified
    ' - 4, to save feature information
    ' - 5, to save installed AppX package information
    ' - 6, to save capability information
    ' - 7, to save installed driver information
    '   Do note that, if background processes have been configured to not detect all drivers, this dialog will ask you
    ' - 8, to save information of the driver files specified
    ' - 9, to save Windows PE configuration (only for WinPE images)
    ' - 10, to save service information from the default control set
    Public SaveTask As Integer

    Public ImageToGetInfoFrom As WindowsImage

    ' The source image to get the information from
    Public SourceImage As String

    Public ImgMountDir As String

    Public OnlineMode As Boolean
    Public OfflineMode As Boolean

    Public AllDrivers As Boolean

    ' The file to save the information to
    Public SaveTarget As String

    ' The contents the target file will have. A StringBuilder is used because full reports can reach several megabytes,
    ' and appending to a plain String copies the entire report on every append
    Private ReadOnly Contents As New System.Text.StringBuilder()

    ' List of package files
    Public PackageFiles As New List(Of String)

    ' List of driver packages
    Public DriverPkgs As New List(Of String)

    Public SkipQuestions As Boolean
    Public AutoCompleteInfo(4) As Boolean

    Public DoNotAskOnNonComplete As Boolean

    Public ForceAppxApi As Boolean

    Const CodeBlockChar As String = " ` "       ' It is " ` " to prevent Markdig problem "Markdown elements in the input are too deeply nested - depth limit exceeded. Input is most likely not sensible or is a very large table."

    Dim OSVer As Version

    Private IsBusy As Boolean = False

    Private ReportedInformation As New ObtainedImageInformation()

    ' Latest progress reported by the background thread, waiting to be shown on the UI thread
    Private ReadOnly ProgressLock As New Object()
    Private PendingProgressMessage As String = ""
    Private PendingProgressPercentage As Double = 0
    Private ProgressUpdateQueued As Integer = 0
    Private LastTaskbarPercentage As Integer = -1

    Private Sub ReportChanges(Message As String, ProgressPercentage As Double)
        SyncLock ProgressLock
            PendingProgressMessage = Message
            PendingProgressPercentage = ProgressPercentage
        End SyncLock
        If Not InvokeRequired Then
            ApplyPendingProgress()
            Exit Sub
        End If
        ' This is called from background threads, once per item. Keep at most one UI update queued: while it waits, later
        ' reports only replace the pending values, so the UI shows the latest progress without one callback per item
        If Interlocked.Exchange(ProgressUpdateQueued, 1) = 1 Then Exit Sub
        UiThread.PostToUi(Me, AddressOf ApplyPendingProgress)
    End Sub

    Private Sub ApplyPendingProgress()
        Interlocked.Exchange(ProgressUpdateQueued, 0)
        Dim message As String
        Dim percentage As Double
        SyncLock ProgressLock
            message = PendingProgressMessage
            percentage = PendingProgressPercentage
        End SyncLock
        Label2.Text = message
        ProgressBar1.Value = percentage
        ' The taskbar indicator only shows whole percentages, so skip the call when that hasn't changed
        Dim wholePercentage As Integer = CInt(Math.Floor(percentage))
        If wholePercentage <> LastTaskbarPercentage AndAlso MainForm.Current IsNot Nothing Then
            LastTaskbarPercentage = wholePercentage
            TaskbarHelper.SetIndicatorState(percentage, System.Windows.Shell.TaskbarItemProgressState.Normal, MainForm.Current.Handle)
        End If
    End Sub

    ' When a task runs several sections (task 0), they share one DISM API initialization and one image session instead of
    ' each initializing the API and opening its own session, which is slow for offline images
    Private SharedDismScopeActive As Boolean = False
    Private SharedSession As DismSession = Nothing

    Private NotInheritable Class DismSessionLease
        Implements IDisposable

        Public ReadOnly Session As DismSession
        Private ReadOnly OwnsSession As Boolean

        Public Sub New(session As DismSession, ownsSession As Boolean)
            Me.Session = session
            Me.OwnsSession = ownsSession
        End Sub

        Public Sub Dispose() Implements IDisposable.Dispose
            If OwnsSession Then Session.Dispose()
        End Sub
    End Class

    Private Function OpenImageSession() As DismSession
        Return If(OnlineMode, DismApi.OpenOnlineSession(), DismApi.OpenOfflineSession(ImgMountDir))
    End Function

    ''' <summary>
    ''' Gets an image session. Inside a shared DISM scope, this is the shared session (opened on first use), and disposing the
    ''' lease leaves it open. Otherwise, a new session is opened and disposing the lease closes it
    ''' </summary>
    Private Function AcquireSession() As DismSessionLease
        If Not SharedDismScopeActive Then Return New DismSessionLease(OpenImageSession(), True)
        If SharedSession Is Nothing Then SharedSession = OpenImageSession()
        Return New DismSessionLease(SharedSession, False)
    End Function

    Private Sub BeginDismApi()
        If Not SharedDismScopeActive Then DismApi.Initialize(DismLogLevel.LogErrors)
    End Sub

    Private Sub EndDismApi()
        If Not SharedDismScopeActive Then DismApi.Shutdown()
    End Sub

    Private Sub BeginSharedDismScope()
        Try
            DismApi.Initialize(DismLogLevel.LogErrors)
            SharedDismScopeActive = True
        Catch ex As Exception
            ' Let every section initialize the API on its own, as it did before, so each one reports its own error
            Debug.WriteLine("[BeginSharedDismScope] Could not initialize the DISM API: " & ex.Message)
            SharedDismScopeActive = False
        End Try
    End Sub

    Private Sub EndSharedDismScope()
        If Not SharedDismScopeActive Then Exit Sub
        DiscardSharedSession()
        SharedDismScopeActive = False
        Try
            DismApi.Shutdown()
        Catch ex As Exception
            Debug.WriteLine("[EndSharedDismScope] Could not shut down the DISM API: " & ex.Message)
        End Try
    End Sub

    Private Sub DiscardSharedSession()
        If SharedSession Is Nothing Then Exit Sub
        Try
            SharedSession.Dispose()
        Catch ex As Exception
            Debug.WriteLine("[DiscardSharedSession] Could not close the shared session: " & ex.Message)
        End Try
        SharedSession = Nothing
    End Sub

    Private Sub WriteExceptionInfo(ex As Exception)
        ' A section failed. Don't hand a session that may be in a bad state to the next section; it will open a new one
        DiscardSharedSession()
        Contents.Append(GetParagraph(LocalizationService.ForSection("ImageInfoSave.Report")("Get.Message")) & CrLf &
            GetListItems(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("Exception.Label") & ex.ToString(),
                                       LocalizationService.ForSection("ImageInfoSave.Report")("ExceptionMessage") & ex.Message,
                                       LocalizationService.ForSection("ImageInfoSave.Report")("ErrorCode.Label") & Hex(ex.HResult) & CrLf & CrLf}.
                                   ToList()))
    End Sub

    Private Sub GetImageInformation()
        Dim ImageInfoCollection As DismImageInfoCollection = Nothing
        Dim ImageInfoList As New List(Of DismImageInfo)
        If ImageInfoList.Count <> 0 Then ImageInfoList.Clear()
        Contents.Append(GetHeader(LocalizationService.ForSection("ImageInfoSave.Report")("ImageInfo.Label"), HeaderSize.Header2) & CrLf)
        If OnlineMode Then
            ReportedInformation.Mode = ImageInformationMode.OnlineInstallation

            Dim revisionNumber As Integer
            Try
                Using ubrRk As RegistryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\Microsoft\Windows NT\CurrentVersion", False)
                    revisionNumber = ubrRk.GetValue("UBR")
                End Using
            Catch ex As Exception
                revisionNumber = FileVersionInfo.GetVersionInfo(Environment.GetFolderPath(Environment.SpecialFolder.Windows) & "\system32\ntoskrnl.exe").ProductPrivatePart
            End Try

            Contents.Append(GetHeader(LocalizationService.ForSection("ImageInfoSave.Report")("Active.Install.Label"), HeaderSize.Header3) & CrLf &
                GetListItems(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("Name.Label") & My.Computer.Info.OSFullName,
                                           LocalizationService.ForSection("ImageInfoSave.Report")("Boot.Point.Mount.Label") & Environment.GetEnvironmentVariable("SYSTEMDRIVE"),
                                           LocalizationService.ForSection("ImageInfoSave.Report")("Version.Label") & Environment.OSVersion.Version.Major & "." & Environment.OSVersion.Version.Minor & "." & Environment.OSVersion.Version.Build & "." & revisionNumber}.
                                       ToList()) & CrLf)
            Exit Sub
        ElseIf OfflineMode Then
            ReportedInformation.Mode = ImageInformationMode.OfflineInstallation

            Contents.Append(GetHeader(LocalizationService.ForSection("ImageInfoSave.Report")("Offline.Install.Label"), HeaderSize.Header3) & CrLf &
                GetListItems(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("Boot.Point.Mount.Label") & ImgMountDir,
                                           LocalizationService.ForSection("ImageInfoSave.Report")("OfflineVersion.Label") & FileVersionInfo.GetVersionInfo(ImgMountDir & "\Windows\system32\ntoskrnl.exe").ProductVersion.ToString()}.
                                       ToList()) & CrLf)
            Exit Sub
        End If

        ReportedInformation.Mode = ImageInformationMode.WindowsImage

        Contents.Append(GetListItems(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("ImageFile.Get.Label") & " " & If(SourceImage <> "" And Not OnlineMode, Quote & SourceImage & Quote, "")}.ToList()))
        Debug.WriteLine("[GetImageInformation] Starting task...")
        Try
            Debug.WriteLine("[GetImageInformation] Starting API...")
            BeginDismApi()
            Debug.WriteLine("[GetImageInformation] Populating info collection...")
            ImageInfoCollection = DismApi.GetImageInfo(SourceImage)
            Debug.WriteLine("[GetImageInformation] Information processes completed for the image. Obtained images: " & ImageInfoCollection.Count)
            Contents.Append(CrLf & GetParagraph(LocalizationService.ForSection("ImageInfoSave.Report")("InfoSummary.Label") & " " & ImageInfoCollection.Count & " " & LocalizationService.ForSection("ImageInfoSave.Report")("ImageS.Label"), ParagraphStyle.Bold) & CrLf &
                GetTableHeader(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("Version.Column"),
                                             LocalizationService.ForSection("ImageInfoSave.Report")("ImageName.Label"),
                                             LocalizationService.ForSection("ImageInfoSave.Report")("ImageDescription"),
                                             LocalizationService.ForSection("ImageInfoSave.Report")("ImageSize.Label"),
                                             LocalizationService.ForSection("ImageInfoSave.Report")("Architecture.Label"),
                                             LocalizationService.ForSection("ImageInfoSave.Report")("HAL.Label"),
                                             LocalizationService.ForSection("ImageInfoSave.Report")("ServicePackBuild.Label"),
                                             LocalizationService.ForSection("ImageInfoSave.Report")("ServicePackLevel.Label"),
                                             LocalizationService.ForSection("ImageInfoSave.Report")("InstallationType.Label"),
                                             LocalizationService.ForSection("ImageInfoSave.Report")("Edition.Label"),
                                             LocalizationService.ForSection("ImageInfoSave.Report")("ProductType.Label"),
                                             LocalizationService.ForSection("ImageInfoSave.Report")("ProductSuite.Label"),
                                             LocalizationService.ForSection("ImageInfoSave.Report")("System.Root.Dir.Label"),
                                             LocalizationService.ForSection("ImageInfoSave.Report")("Languages.Label"),
                                             LocalizationService.ForSection("ImageInfoSave.Report")("DateCreation.Label"),
                                             LocalizationService.ForSection("ImageInfoSave.Report")("DateModification.Label")}.ToList()))
            Debug.WriteLine("[GetImageInformation] Exporting information to contents...")
            ReportedInformation.ImageList = ImageInfoCollection.ToList()
            For Each ImageInfo As DismImageInfo In ImageInfoCollection
                Dim msg As String = ""
                msg = LocalizationService.ForSection("ImageInfoSave.Image").Format("Getting.Image.Message", ImageInfoCollection.IndexOf(ImageInfo) + 1, ImageInfoCollection.Count)
                Dim languages As String = "<ul>"
                For Each language In ImageInfo.Languages
                    languages &= "<li>" & language.DisplayName & If(ImageInfo.DefaultLanguage.Name = language.Name, LocalizationService.ForSection("ImageInfoSave.Report")("Default.Label"), "") & "</li>"
                Next
                languages &= "</ul>"
                ReportChanges(msg, (ImageInfoCollection.IndexOf(ImageInfo) / ImageInfoCollection.Count) * 100)
                Contents.Append(GetTableRow(New String() {ImageInfo.ProductVersion.ToString(),
                                                      ImageInfo.ImageName,
                                                      ImageInfo.ImageDescription,
                                                      ImageInfo.ImageSize.ToString("N0") & " " & LocalizationService.ForSection("ImageInfoSave.Report")("Bytes.Label") & Converters.BytesToReadableSize(ImageInfo.ImageSize) & ")",
                                                      Casters.CastDismArchitecture(ImageInfo.Architecture),
                                                      If(ImageInfo.Hal <> "", ImageInfo.Hal, LocalizationService.ForSection("ImageInfoSave.Report")("UndefinedImage.Label")),
                                                      ImageInfo.ProductVersion.Revision,
                                                      ImageInfo.SpLevel,
                                                      ImageInfo.InstallationType,
                                                      ImageInfo.EditionId,
                                                      ImageInfo.ProductType,
                                                      ImageInfo.ProductSuite,
                                                      ImageInfo.SystemRoot,
                                                      languages,
                                                      ImageInfo.CustomizedInfo.CreatedTime,
                                                      ImageInfo.CustomizedInfo.ModifiedTime}.
                                                  ToList()))
            Next
        Catch ex As Exception
            Debug.WriteLine("[GetImageInformation] An error occurred while getting image information: " & ex.ToString() & " - " & ex.Message)
            WriteExceptionInfo(ex)
        Finally
            EndDismApi()
        End Try
    End Sub

    Private Sub GetPackageInformation(GetEverything As Boolean)
        Dim InstalledPkgInfo As DismPackageCollection = Nothing
        Dim msg As String() = New String(2) {"", "", ""}
        msg(0) = LocalizationService.ForSection("ImgInfo.Packages")("Preparing.Package.Message")
        msg(1) = LocalizationService.ForSection("ImageInfoSave.Packages")("Basic.Ready.Message") & LocalizationService.ForSection("ImageInfoSave.Packages")("May.Take.Long.Message") & CrLf & CrLf & LocalizationService.ForSection("ImageInfoSave.Packages")("Prompt.Label")
        msg(2) = LocalizationService.ForSection("ImageInfoSave.Packages")("PackageInfo.Message")
        Contents.Append(GetHeader(LocalizationService.ForSection("ImageInfoSave.Report")("PackageInfo.Label"), HeaderSize.Header2) & CrLf &
                    GetListItems(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("ImageFile.Get.Label") & " " & If(SourceImage <> "" And Not OnlineMode, Quote & SourceImage & Quote, LocalizationService.ForSection("ImageInfoSave.Report")("Active.Install.Label.Label"))}.ToList()) & CrLf)
        Debug.WriteLine("[GetPackageInformation] Starting task...")
        Try
            Debug.WriteLine("[GetPackageInformation] Starting API...")
            BeginDismApi()
            Debug.WriteLine("[GetPackageInformation] Creating image session...")
            ReportChanges(msg(0), 0)
            Using sessionLease As DismSessionLease = AcquireSession()
                Dim imgSession As DismSession = sessionLease.Session
                Debug.WriteLine("[GetPackageInformation] Getting basic package information...")
                ReportChanges(msg(0), 5)
                InstalledPkgInfo = DismApi.GetPackages(imgSession)
                Contents.Append(GetParagraph(LocalizationService.ForSection("ImageInfoSave.Report")("InfoSummary.Label") & " " & InstalledPkgInfo.Count & " " & LocalizationService.ForSection("ImageInfoSave.Report")("PackageS.Label"), ParagraphStyle.Bold) & CrLf)
                msg(0) = LocalizationService.ForSection("ImageInfoSave.Packages")("PackagesObtained.Message")
                ReportChanges(msg(0), 10)
                Dim pkgCustomPropsList As String = "<ul>"
                Dim pkgFeaturesList As String = "<ul>"
                If GetEverything Then
                    Contents.Append(CrLf & GetTableHeader(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("PackageName.Label"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("Applicable.Label"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("Copyright.Label"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("Company.Label"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("CreationTime.Label"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("Description"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("InstallClient.Label"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("Install.Package.Name.Label"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("InstallTime.Label"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("Last.Update.Time.Label"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("DisplayName.Label"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("ProductName.Label"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("ProductVersion.Label"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("ReleaseType.Label"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("RestartRequired.Label"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("SupportInfo.Label"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("PackageState.Label"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("Boot.Up.Required.Label"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("Capability.Identity.Label"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("CustomProps.Label"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("Features.Label")}.
                                                                ToList()))
                    Debug.WriteLine("[GetPackageInformation] Getting complete package information...")
                    For Each installedPackage As DismPackage In InstalledPkgInfo
                        msg(0) = LocalizationService.ForSection("ImgInfo.Packages").Format("Loading.Package.Message", InstalledPkgInfo.IndexOf(installedPackage) + 1, InstalledPkgInfo.Count)
                        ReportChanges(msg(0), (InstalledPkgInfo.IndexOf(installedPackage) / InstalledPkgInfo.Count) * 100)
                        Dim pkgInfoEx As DismPackageInfoEx = Nothing
                        Dim pkgInfo As DismPackageInfo = Nothing
                        Dim cProps As DismCustomPropertyCollection = Nothing

                        ' Determine Windows version, as capability identity information can't be obtained in Windows versions older than 10
                        If OSVer.Major >= 10 Then
                            pkgInfoEx = DismApi.GetPackageInfoExByName(imgSession, installedPackage.PackageName)
                        Else
                            pkgInfo = DismApi.GetPackageInfoByName(imgSession, installedPackage.PackageName)
                        End If
                        If pkgInfoEx IsNot Nothing Then
                            pkgCustomPropsList = "<ul>"
                            pkgFeaturesList = "<ul>"
                            cProps = pkgInfoEx.CustomProperties
                            If cProps.Count > 0 Then
                                For Each cProp As DismCustomProperty In cProps
                                    pkgCustomPropsList &= "<li>" & If(cProp.Path <> "", cProp.Path & "\", "") & cProp.Name & ": " & cProp.Value.Replace(CrLf, " ").Replace(Lf, " ").Replace(Cr, " ").Trim() & "</li>"
                                Next
                                pkgCustomPropsList &= "</ul>"
                            Else
                                pkgCustomPropsList = LocalizationService.ForSection("ImageInfoSave.Report")("None.Label")
                            End If
                            If pkgInfoEx.Features.Count > 0 Then
                                Dim pkgFeats As DismFeatureCollection = pkgInfoEx.Features
                                For Each pkgFeat As DismFeature In pkgFeats
                                    pkgFeaturesList &= "<li>" & pkgFeat.FeatureName & " (" & Casters.CastDismFeatureState(pkgFeat.State) & ")" & "</li>"
                                Next
                                pkgFeaturesList &= "</ul>"
                            Else
                                pkgFeaturesList = LocalizationService.ForSection("ImageInfoSave.Report")("None.Label")
                            End If

                            Dim reportedPackage As New ImagePackageEX(pkgInfoEx.PackageName, pkgInfoEx.PackageState, pkgInfoEx.InstallTime, pkgInfoEx.ReleaseType) With {
                                .PackageApplicable = pkgInfoEx.Applicable,
                                .PackageCopyright = pkgInfoEx.Copyright,
                                .PackageCompany = pkgInfoEx.Company,
                                .PackageCreationTime = pkgInfoEx.CreationTime,
                                .PackageDescription = pkgInfoEx.Description,
                                .PackageInstallClient = pkgInfoEx.InstallClient,
                                .PackageInstallPackageName = pkgInfoEx.InstallPackageName,
                                .PackageLastUpdateTime = pkgInfoEx.LastUpdateTime,
                                .PackageDisplayName = pkgInfoEx.DisplayName,
                                .PackageProductName = pkgInfoEx.ProductName,
                                .PackageProductVersion = pkgInfoEx.ProductVersion,
                                .PackageRestartRequired = pkgInfoEx.RestartRequired,
                                .PackageSupportInformation = pkgInfoEx.SupportInformation,
                                .PackageFullyOffline = pkgInfoEx.FullyOffline,
                                .PackageCapabilityId = pkgInfoEx.CapabilityId,
                                .PackageCustomProperties = pkgInfoEx.CustomProperties,
                                .PackageFeatures = pkgInfoEx.Features
                            }
                            ReportedInformation.PackageList.Add(reportedPackage)
                            Contents.Append(GetTableRow(New String() {CodeBlockChar & pkgInfoEx.PackageName & CodeBlockChar,
                                                                  Casters.CastDismApplicabilityStatus(pkgInfoEx.Applicable),
                                                                  pkgInfoEx.Copyright,
                                                                  pkgInfoEx.Company,
                                                                  pkgInfoEx.CreationTime & If(pkgInfoEx.CreationTime.Year < 1900, LocalizationService.ForSection("ImageInfoSave.Report")("Preposterous.Time.Date.Label"), ""),
                                                                  pkgInfoEx.Description,
                                                                  pkgInfoEx.InstallClient,
                                                                  CodeBlockChar & pkgInfoEx.InstallPackageName & CodeBlockChar,
                                                                  pkgInfoEx.InstallTime,
                                                                  pkgInfoEx.LastUpdateTime & If(pkgInfoEx.LastUpdateTime.Year < 1900, LocalizationService.ForSection("ImageInfoSave.Report")("Preposterous.Time.Date.Label"), ""),
                                                                  pkgInfoEx.DisplayName,
                                                                  pkgInfoEx.ProductName,
                                                                  pkgInfoEx.ProductVersion.ToString(),
                                                                  Casters.CastDismReleaseType(pkgInfoEx.ReleaseType),
                                                                  Casters.CastDismRestartType(pkgInfoEx.RestartRequired),
                                                                  pkgInfoEx.SupportInformation,
                                                                  Casters.CastDismPackageState(pkgInfoEx.PackageState),
                                                                  Casters.CastDismFullyOfflineInstallationType(pkgInfoEx.FullyOffline),
                                                                  CodeBlockChar & pkgInfoEx.CapabilityId & CodeBlockChar,
                                                                  pkgCustomPropsList,
                                                                  pkgFeaturesList}.
                                                              ToList()))
                        ElseIf pkgInfo IsNot Nothing Then
                            pkgCustomPropsList = "<ul>"
                            pkgFeaturesList = "<ul>"
                            cProps = pkgInfo.CustomProperties
                            If cProps.Count > 0 Then
                                For Each cProp As DismCustomProperty In cProps
                                    pkgCustomPropsList &= "<li>" & If(cProp.Path <> "", cProp.Path & "\", "") & cProp.Name & ": " & cProp.Value.Replace(CrLf, " ").Replace(Lf, " ").Replace(Cr, " ").Trim() & "</li>"
                                Next
                                pkgCustomPropsList &= "</ul>"
                            Else
                                pkgCustomPropsList = LocalizationService.ForSection("ImageInfoSave.Report")("None.Label")
                            End If
                            If pkgInfo.Features.Count > 0 Then
                                Dim pkgFeats As DismFeatureCollection = pkgInfo.Features
                                For Each pkgFeat As DismFeature In pkgFeats
                                    pkgFeaturesList &= "<li>" & pkgFeat.FeatureName & " (" & Casters.CastDismFeatureState(pkgFeat.State) & ")" & "</li>"
                                Next
                                pkgFeaturesList &= "</ul>"
                            Else
                                pkgFeaturesList = LocalizationService.ForSection("ImageInfoSave.Report")("None.Label")
                            End If

                            Dim reportedPackage As New ImagePackageEX(pkgInfo.PackageName, pkgInfo.PackageState, pkgInfo.InstallTime, pkgInfo.ReleaseType) With {
                                .PackageApplicable = pkgInfo.Applicable,
                                .PackageCopyright = pkgInfo.Copyright,
                                .PackageCompany = pkgInfo.Company,
                                .PackageCreationTime = pkgInfo.CreationTime,
                                .PackageDescription = pkgInfo.Description,
                                .PackageInstallClient = pkgInfo.InstallClient,
                                .PackageInstallPackageName = pkgInfo.InstallPackageName,
                                .PackageLastUpdateTime = pkgInfo.LastUpdateTime,
                                .PackageDisplayName = pkgInfo.DisplayName,
                                .PackageProductName = pkgInfo.ProductName,
                                .PackageProductVersion = pkgInfo.ProductVersion,
                                .PackageRestartRequired = pkgInfo.RestartRequired,
                                .PackageSupportInformation = pkgInfo.SupportInformation,
                                .PackageFullyOffline = pkgInfo.FullyOffline,
                                .PackageCustomProperties = pkgInfo.CustomProperties,
                                .PackageFeatures = pkgInfo.Features
                            }
                            ReportedInformation.PackageList.Add(reportedPackage)
                            Contents.Append(GetTableRow(New String() {CodeBlockChar & pkgInfo.PackageName & CodeBlockChar,
                                                                  Casters.CastDismApplicabilityStatus(pkgInfo.Applicable),
                                                                  pkgInfo.Copyright,
                                                                  pkgInfo.Company,
                                                                  pkgInfo.CreationTime & If(pkgInfo.CreationTime.Year < 1900, LocalizationService.ForSection("ImageInfoSave.Report")("Preposterous.Time.Date.Label"), ""),
                                                                  pkgInfo.Description,
                                                                  pkgInfo.InstallClient,
                                                                  CodeBlockChar & pkgInfo.InstallPackageName & CodeBlockChar,
                                                                  pkgInfo.InstallTime,
                                                                  pkgInfo.LastUpdateTime & If(pkgInfo.LastUpdateTime.Year < 1900, LocalizationService.ForSection("ImageInfoSave.Report")("Preposterous.Time.Date.Label"), ""),
                                                                  pkgInfo.DisplayName,
                                                                  pkgInfo.ProductName,
                                                                  pkgInfo.ProductVersion.ToString(),
                                                                  Casters.CastDismReleaseType(pkgInfo.ReleaseType),
                                                                  Casters.CastDismRestartType(pkgInfo.RestartRequired),
                                                                  pkgInfo.SupportInformation,
                                                                  Casters.CastDismPackageState(pkgInfo.PackageState),
                                                                  Casters.CastDismFullyOfflineInstallationType(pkgInfo.FullyOffline),
                                                                  LocalizationService.ForSection("ImageInfoSave.Report")("None.Label"),
                                                                  pkgCustomPropsList,
                                                                  pkgFeaturesList}.
                                                              ToList()))
                        End If
                    Next
                    Contents.Append(CrLf & GetParagraph(LocalizationService.ForSection("ImageInfoSave.Report")("PackageInfo.Ready.Label")) & CrLf)
                Else
                    msg(0) = LocalizationService.ForSection("ImageInfoSave.Packages")("SavePackages.Message")
                    ReportChanges(msg(0), 50)
                    Contents.Append(GetTableHeader(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("PackageName.Label"),
                                                             LocalizationService.ForSection("ImageInfoSave.Report")("PackageState.Label"),
                                                             LocalizationService.ForSection("ImageInfoSave.Report")("Package.Release.Type.Label"),
                                                             LocalizationService.ForSection("ImageInfoSave.Report")("Package.Install.Time.Label")}.
                                                         ToList()))
                    For Each installedPackage As DismPackage In InstalledPkgInfo
                        Contents.Append(GetTableRow(New String() {CodeBlockChar & installedPackage.PackageName & CodeBlockChar,
                                                               Casters.CastDismPackageState(installedPackage.PackageState),
                                                               Casters.CastDismReleaseType(installedPackage.ReleaseType),
                                                               installedPackage.InstallTime}.
                                                           ToList()))
                        ReportedInformation.PackageList.Add(New ImagePackageEX(installedPackage.PackageName, installedPackage.PackageState, installedPackage.InstallTime, installedPackage.ReleaseType))
                    Next
                    Contents.Append(CrLf & GetParagraph(LocalizationService.ForSection("ImageInfoSave.Report")("PackageInfo.Missing.Label")) & CrLf)
                End If
            End Using
        Catch ex As Exception
            Debug.WriteLine("[GetPackageInformation] An error occurred while getting package information: " & ex.ToString() & " - " & ex.Message)
            WriteExceptionInfo(ex)
        Finally
            EndDismApi()
        End Try
    End Sub

    Private Sub GetPackageFileInformation()
        Dim msg As String = ""
        msg = LocalizationService.ForSection("ImgInfo.PkgFiles")("Preparing.Package.Message")
        Contents.Append(GetHeader(LocalizationService.ForSection("ImageInfoSave.Report")("Package.File.Label"), HeaderSize.Header2) & CrLf &
                    GetListItems(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("ImageFile.Get.Label") & " " & If(SourceImage <> "" And Not OnlineMode, Quote & SourceImage & Quote, LocalizationService.ForSection("ImageInfoSave.Report")("Active.Install.Label.Label"))}.ToList()) & CrLf)
        Debug.WriteLine("[GetPackageFileInformation] Starting task...")
        Try
            Debug.WriteLine("[GetPackageFileInformation] Starting API...")
            BeginDismApi()
            Debug.WriteLine("[GetPackageFileInformation] Creating image session...")
            ReportChanges(msg, 0)
            Contents.Append(GetParagraph(LocalizationService.ForSection("ImageInfoSave.Report")("Amount.Package.Files.Label") & " " & PackageFiles.Count, ParagraphStyle.Bold))
            Contents.Append(CrLf & GetTableHeader(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("PackageName.Label"),
                                                            LocalizationService.ForSection("ImageInfoSave.Report")("Applicable.Label"),
                                                            LocalizationService.ForSection("ImageInfoSave.Report")("Copyright.Label"),
                                                            LocalizationService.ForSection("ImageInfoSave.Report")("Company.Label"),
                                                            LocalizationService.ForSection("ImageInfoSave.Report")("CreationTime.Label"),
                                                            LocalizationService.ForSection("ImageInfoSave.Report")("Description"),
                                                            LocalizationService.ForSection("ImageInfoSave.Report")("InstallClient.Label"),
                                                            LocalizationService.ForSection("ImageInfoSave.Report")("Install.Package.Name.Label"),
                                                            LocalizationService.ForSection("ImageInfoSave.Report")("InstallTime.Label"),
                                                            LocalizationService.ForSection("ImageInfoSave.Report")("Last.Update.Time.Label"),
                                                            LocalizationService.ForSection("ImageInfoSave.Report")("DisplayName.Label"),
                                                            LocalizationService.ForSection("ImageInfoSave.Report")("ProductName.Label"),
                                                            LocalizationService.ForSection("ImageInfoSave.Report")("ProductVersion.Label"),
                                                            LocalizationService.ForSection("ImageInfoSave.Report")("ReleaseType.Label"),
                                                            LocalizationService.ForSection("ImageInfoSave.Report")("RestartRequired.Label"),
                                                            LocalizationService.ForSection("ImageInfoSave.Report")("SupportInfo.Label"),
                                                            LocalizationService.ForSection("ImageInfoSave.Report")("PackageState.Label"),
                                                            LocalizationService.ForSection("ImageInfoSave.Report")("Boot.Up.Required.Label"),
                                                            LocalizationService.ForSection("ImageInfoSave.Report")("Capability.Identity.Label"),
                                                            LocalizationService.ForSection("ImageInfoSave.Report")("CustomProps.Label"),
                                                            LocalizationService.ForSection("ImageInfoSave.Report")("Features.Label")}.
                                                        ToList()))
            Dim pkgCustomPropsList As String = "<ul>"
            Dim pkgFeaturesList As String = "<ul>"
            Using sessionLease As DismSessionLease = AcquireSession()
                Dim imgSession As DismSession = sessionLease.Session
                For Each pkgFile In PackageFiles
                    Try
                        msg = LocalizationService.ForSection("ImgInfo.PackageFiles").Format("Loading.Package.Message", PackageFiles.IndexOf(pkgFile) + 1, PackageFiles.Count)
                        ReportChanges(msg, (PackageFiles.IndexOf(pkgFile) / PackageFiles.Count) * 100)
                        If File.Exists(pkgFile) Then
                            Dim pkgInfoEx As DismPackageInfoEx = Nothing
                            Dim pkgInfo As DismPackageInfo = Nothing
                            Dim cProps As DismCustomPropertyCollection = Nothing

                            ' Determine Windows version
                            If OSVer.Major >= 10 Then
                                pkgInfoEx = DismApi.GetPackageInfoExByPath(imgSession, pkgFile)
                            Else
                                pkgInfo = DismApi.GetPackageInfoByPath(imgSession, pkgFile)
                            End If
                            If pkgInfoEx IsNot Nothing Then
                                pkgCustomPropsList = "<ul>"
                                pkgFeaturesList = "<ul>"
                                cProps = pkgInfoEx.CustomProperties
                                If cProps.Count > 0 Then
                                    For Each cProp As DismCustomProperty In cProps
                                        pkgCustomPropsList &= "<li>" & If(cProp.Path <> "", cProp.Path & "\", "") & cProp.Name & ": " & cProp.Value.Replace(CrLf, " ").Replace(Lf, " ").Replace(Cr, " ").Trim() & "</li>"
                                    Next
                                    pkgCustomPropsList &= "</ul>"
                                Else
                                    pkgCustomPropsList = LocalizationService.ForSection("ImageInfoSave.Report")("None.Label")
                                End If
                                If pkgInfoEx.Features.Count > 0 Then
                                    Dim pkgFeats As DismFeatureCollection = pkgInfoEx.Features
                                    For Each pkgFeat As DismFeature In pkgFeats
                                        pkgFeaturesList &= "<li>" & pkgFeat.FeatureName & " (" & Casters.CastDismFeatureState(pkgFeat.State) & ")" & "</li>"
                                    Next
                                    pkgFeaturesList &= "</ul>"
                                Else
                                    pkgFeaturesList = LocalizationService.ForSection("ImageInfoSave.Report")("None.Label")
                                End If

                                Dim reportedPackageFile As New ImagePackageFile(pkgFile) With {
                                    .PackageName = pkgInfoEx.PackageName,
                                    .PackageApplicable = pkgInfoEx.Applicable,
                                    .PackageCopyright = pkgInfoEx.Copyright,
                                    .PackageCompany = pkgInfoEx.Company,
                                    .PackageCreationTime = pkgInfoEx.CreationTime,
                                    .PackageDescription = pkgInfoEx.Description,
                                    .PackageInstallClient = pkgInfoEx.InstallClient,
                                    .PackageInstallPackageName = pkgInfoEx.InstallPackageName,
                                    .PackageInstallTime = pkgInfoEx.InstallTime,
                                    .PackageLastUpdateTime = pkgInfoEx.LastUpdateTime,
                                    .PackageDisplayName = pkgInfoEx.DisplayName,
                                    .PackageProductName = pkgInfoEx.ProductName,
                                    .PackageProductVersion = pkgInfoEx.ProductVersion,
                                    .PackageReleaseType = pkgInfoEx.ReleaseType,
                                    .PackageRestartRequired = pkgInfoEx.RestartRequired,
                                    .PackageSupportInformation = pkgInfoEx.SupportInformation,
                                    .PackageState = pkgInfoEx.PackageState,
                                    .PackageFullyOffline = pkgInfoEx.FullyOffline,
                                    .PackageCapabilityId = pkgInfoEx.CapabilityId,
                                    .PackageCustomProperties = pkgInfoEx.CustomProperties,
                                    .PackageFeatures = pkgInfoEx.Features
                                }
                                ReportedInformation.PackageFileList.Add(reportedPackageFile)
                                Contents.Append(GetTableRow(New String() {CodeBlockChar & pkgInfoEx.PackageName & CodeBlockChar,
                                                                      Casters.CastDismApplicabilityStatus(pkgInfoEx.Applicable),
                                                                      pkgInfoEx.Copyright,
                                                                      pkgInfoEx.Company,
                                                                      pkgInfoEx.CreationTime,
                                                                      pkgInfoEx.Description,
                                                                      If(pkgInfoEx.InstallClient = "", LocalizationService.ForSection("ImageInfoSave.Report")("None.Label"), pkgInfoEx.InstallClient),
                                                                      If(pkgInfoEx.InstallPackageName = "", LocalizationService.ForSection("ImageInfoSave.Report")("None.Label"), CodeBlockChar & pkgInfoEx.InstallPackageName & CodeBlockChar),
                                                                      pkgInfoEx.InstallTime,
                                                                      pkgInfoEx.LastUpdateTime,
                                                                      pkgInfoEx.DisplayName,
                                                                      pkgInfoEx.ProductName,
                                                                      pkgInfoEx.ProductVersion.ToString(),
                                                                      Casters.CastDismReleaseType(pkgInfoEx.ReleaseType),
                                                                      Casters.CastDismRestartType(pkgInfoEx.RestartRequired),
                                                                      pkgInfoEx.SupportInformation,
                                                                      Casters.CastDismPackageState(pkgInfoEx.PackageState),
                                                                      Casters.CastDismFullyOfflineInstallationType(pkgInfoEx.FullyOffline),
                                                                      If(pkgInfoEx.CapabilityId = "", LocalizationService.ForSection("ImageInfoSave.Report")("None.Label"), CodeBlockChar & pkgInfoEx.CapabilityId & CodeBlockChar),
                                                                      pkgCustomPropsList,
                                                                      pkgFeaturesList}.ToList()))
                            ElseIf pkgInfo IsNot Nothing Then
                                pkgCustomPropsList = "<ul>"
                                pkgFeaturesList = "<ul>"
                                cProps = pkgInfo.CustomProperties
                                If cProps.Count > 0 Then
                                    For Each cProp As DismCustomProperty In cProps
                                        pkgCustomPropsList &= "<li>" & If(cProp.Path <> "", cProp.Path & "\", "") & cProp.Name & ": " & cProp.Value.Replace(CrLf, " ").Replace(Lf, " ").Replace(Cr, " ").Trim() & "</li>"
                                    Next
                                    pkgCustomPropsList &= "</ul>"
                                Else
                                    pkgCustomPropsList = LocalizationService.ForSection("ImageInfoSave.Report")("None.Label")
                                End If
                                If pkgInfo.Features.Count > 0 Then
                                    Dim pkgFeats As DismFeatureCollection = pkgInfo.Features
                                    For Each pkgFeat As DismFeature In pkgFeats
                                        pkgFeaturesList &= "<li>" & pkgFeat.FeatureName & " (" & Casters.CastDismFeatureState(pkgFeat.State) & ")" & "</li>"
                                    Next
                                    pkgFeaturesList &= "</ul>"
                                Else
                                    pkgFeaturesList = LocalizationService.ForSection("ImageInfoSave.Report")("None.Label")
                                End If

                                Dim reportedPackageFile As New ImagePackageFile(pkgFile) With {
                                    .PackageName = pkgInfo.PackageName,
                                    .PackageApplicable = pkgInfo.Applicable,
                                    .PackageCopyright = pkgInfo.Copyright,
                                    .PackageCompany = pkgInfo.Company,
                                    .PackageCreationTime = pkgInfo.CreationTime,
                                    .PackageDescription = pkgInfo.Description,
                                    .PackageInstallClient = pkgInfo.InstallClient,
                                    .PackageInstallPackageName = pkgInfo.InstallPackageName,
                                    .PackageInstallTime = pkgInfo.InstallTime,
                                    .PackageLastUpdateTime = pkgInfo.LastUpdateTime,
                                    .PackageDisplayName = pkgInfo.DisplayName,
                                    .PackageProductName = pkgInfo.ProductName,
                                    .PackageProductVersion = pkgInfo.ProductVersion,
                                    .PackageReleaseType = pkgInfo.ReleaseType,
                                    .PackageRestartRequired = pkgInfo.RestartRequired,
                                    .PackageSupportInformation = pkgInfo.SupportInformation,
                                    .PackageState = pkgInfo.PackageState,
                                    .PackageFullyOffline = pkgInfo.FullyOffline,
                                    .PackageCustomProperties = pkgInfo.CustomProperties,
                                    .PackageFeatures = pkgInfo.Features
                                }
                                ReportedInformation.PackageFileList.Add(reportedPackageFile)
                                Contents.Append(GetTableRow(New String() {CodeBlockChar & pkgInfo.PackageName & CodeBlockChar,
                                                                      Casters.CastDismApplicabilityStatus(pkgInfo.Applicable),
                                                                      pkgInfo.Copyright,
                                                                      pkgInfo.Company,
                                                                      pkgInfo.CreationTime,
                                                                      pkgInfo.Description,
                                                                      If(pkgInfo.InstallClient = "", LocalizationService.ForSection("ImageInfoSave.Report")("None.Label"), pkgInfo.InstallClient),
                                                                      If(pkgInfo.InstallPackageName = "", LocalizationService.ForSection("ImageInfoSave.Report")("None.Label"), CodeBlockChar & pkgInfo.InstallPackageName & CodeBlockChar),
                                                                      pkgInfo.InstallTime,
                                                                      pkgInfo.LastUpdateTime,
                                                                      pkgInfo.DisplayName,
                                                                      pkgInfo.ProductName,
                                                                      pkgInfo.ProductVersion.ToString(),
                                                                      Casters.CastDismReleaseType(pkgInfo.ReleaseType),
                                                                      Casters.CastDismRestartType(pkgInfo.RestartRequired),
                                                                      pkgInfo.SupportInformation,
                                                                      Casters.CastDismPackageState(pkgInfo.PackageState),
                                                                      Casters.CastDismFullyOfflineInstallationType(pkgInfo.FullyOffline),
                                                                      LocalizationService.ForSection("ImageInfoSave.Report")("None.Label"),
                                                                      pkgCustomPropsList,
                                                                      pkgFeaturesList}.ToList()))
                            End If
                        End If
                    Catch PkgInfoEx As DismException
                        Debug.WriteLine("[GetPackageFileInformation] An error occurred while getting package information: " & PkgInfoEx.ToString() & " - " & PkgInfoEx.Message)
                    End Try
                Next
            End Using
        Catch ex As Exception
            Debug.WriteLine("[GetPackageFileInformation] An error occurred while getting package information: " & ex.ToString() & " - " & ex.Message)
            WriteExceptionInfo(ex)
        Finally
            EndDismApi()
        End Try

    End Sub

    Private Sub GetFeatureInformation(GetEverything As Boolean)
        Dim InstalledFeatInfo As DismFeatureCollection = Nothing
        Dim msg As String() = New String(2) {"", "", ""}
        msg(0) = LocalizationService.ForSection("ImgInfo.Features")("Preparing.Feature.Message")
        msg(1) = LocalizationService.ForSection("ImageInfoSave.Features")("Basic.Ready.Message") & LocalizationService.ForSection("ImageInfoSave.Features")("May.Take.Long.Message") & CrLf & CrLf & LocalizationService.ForSection("ImageInfoSave.Features")("Prompt.Label")
        msg(2) = LocalizationService.ForSection("ImageInfoSave.Features")("FeatureInfo.Message")
        Contents.Append(GetHeader(LocalizationService.ForSection("ImageInfoSave.Report")("FeatureInfo.Label"), HeaderSize.Header2) & CrLf &
                    GetListItems(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("ImageFile.Get.Label") & " " & If(SourceImage <> "" And Not OnlineMode, Quote & SourceImage & Quote, LocalizationService.ForSection("ImageInfoSave.Report")("Active.Install.Label.Label"))}.ToList()) & CrLf)
        Debug.WriteLine("[GetFeatureInformation] Starting task...")
        Try
            Debug.WriteLine("[GetFeatureInformation] Starting API...")
            BeginDismApi()
            Debug.WriteLine("[GetFeatureInformation] Creating image session...")
            ReportChanges(msg(0), 0)
            Using sessionLease As DismSessionLease = AcquireSession()
                Dim imgSession As DismSession = sessionLease.Session
                Debug.WriteLine("[GetFeatureInformation] Getting basic feature information...")
                ReportChanges(msg(0), 5)
                InstalledFeatInfo = DismApi.GetFeatures(imgSession)
                Contents.Append(GetParagraph(LocalizationService.ForSection("ImageInfoSave.Report")("InfoSummary.Label") & " " & InstalledFeatInfo.Count & " " & LocalizationService.ForSection("ImageInfoSave.Report")("FeatureCount.Suffix"), ParagraphStyle.Bold) & CrLf)
                msg(0) = LocalizationService.ForSection("ImageInfoSave.Features")("FeaturesObtained.Message")
                ReportChanges(msg(0), 10)
                Dim featCustomPropsList As String = "<ul>"
                If GetEverything Then
                    Contents.Append(CrLf & GetTableHeader(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("FeatureName.Label"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("DisplayName.Label"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("Description"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("RestartRequired.Label"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("FeatureState.Label"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("CustomProps.Label"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("Web.Label")}.ToList()))
                    Debug.WriteLine("[GetFeatureInformation] Getting complete feature information...")
                    For Each feature As DismFeature In InstalledFeatInfo
                        featCustomPropsList = "<ul>"
                        msg(0) = LocalizationService.ForSection("ImgInfo.Features").Format("Loading.Feature.Message", InstalledFeatInfo.IndexOf(feature) + 1, InstalledFeatInfo.Count)
                        ReportChanges(msg(0), (InstalledFeatInfo.IndexOf(feature) / InstalledFeatInfo.Count) * 100)
                        Dim featInfo As DismFeatureInfo = DismApi.GetFeatureInfo(imgSession, feature.FeatureName)
                        Dim reportedFeature As New ImageFeatureEX(featInfo.FeatureName, featInfo.FeatureState) With {
                            .FeatureDisplayName = featInfo.DisplayName,
                            .FeatureDescription = featInfo.Description,
                            .FeatureRestartRequired = featInfo.RestartRequired,
                            .FeatureCustomProperties = featInfo.CustomProperties
                        }
                        ReportedInformation.FeatureList.Add(reportedFeature)
                        Dim cProps As DismCustomPropertyCollection = featInfo.CustomProperties
                        If cProps.Count > 0 Then
                            For Each cProp As DismCustomProperty In cProps
                                featCustomPropsList &= "<li>" & If(cProp.Path <> "", cProp.Path & "\", "") & cProp.Name & ": " & cProp.Value.Replace(CrLf, " ").Replace(Lf, " ").Replace(Cr, " ").Trim() & "</li>"
                            Next
                            featCustomPropsList &= "</ul>"
                        Else
                            featCustomPropsList = LocalizationService.ForSection("ImageInfoSave.Report")("None.Label")
                        End If
                        Contents.Append(GetTableRow(New String() {featInfo.FeatureName,
                                                              featInfo.DisplayName,
                                                              featInfo.Description,
                                                              Casters.CastDismRestartType(featInfo.RestartRequired),
                                                              Casters.CastDismFeatureState(featInfo.FeatureState),
                                                              featCustomPropsList,
                                                              MarkdownHelper.GetLink(SearchEngineHelper.GetSearchQueryUri(String.Format("microsoft windows {0}{1}{0}", Quote, featInfo.FeatureName)), LocalizationService.ForSection("ImageInfoSave.Report")("Look.Item.Online.Label"))}.ToList()))
                    Next
                    Contents.Append(CrLf & GetParagraph(LocalizationService.ForSection("ImageInfoSave.Report")("FeatureInfo.Ready.Label")) & CrLf)
                Else
                    msg(0) = LocalizationService.ForSection("ImageInfoSave.Features")("SaveFeatures.Message")
                    ReportChanges(msg(0), 50)
                    Contents.Append(GetTableHeader(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("FeatureName.Label"),
                                                             LocalizationService.ForSection("ImageInfoSave.Report")("FeatureState.Label"),
                                                             LocalizationService.ForSection("ImageInfoSave.Report")("Web.Label")}.ToList()))
                    For Each installedFeature As DismFeature In InstalledFeatInfo
                        ReportedInformation.FeatureList.Add(New ImageFeatureEX(installedFeature.FeatureName, installedFeature.State))
                        Contents.Append(GetTableRow(New String() {installedFeature.FeatureName,
                                                              Casters.CastDismFeatureState(installedFeature.State),
                                                              MarkdownHelper.GetLink(SearchEngineHelper.GetSearchQueryUri(String.Format("microsoft windows {0}{1}{0}", Quote, installedFeature.FeatureName)), LocalizationService.ForSection("ImageInfoSave.Report")("Look.Item.Online.Label"))}.ToList()) & CrLf)
                    Next
                    Contents.Append(CrLf & GetParagraph(LocalizationService.ForSection("ImageInfoSave.Report")("FeatureInfo.Missing.Label")) & CrLf)
                End If
            End Using
        Catch ex As Exception
            Debug.WriteLine("[GetFeatureInformation] An error occurred while getting feature information: " & ex.ToString() & " - " & ex.Message)
            WriteExceptionInfo(ex)
        Finally
            EndDismApi()
        End Try
    End Sub

    Private Sub GetAppxInformation(GetEverything As Boolean)
        Dim InstalledAppxPackageInfo As DismAppxPackageCollection = Nothing
        Dim msg As String() = New String(2) {"", "", ""}
        msg(0) = LocalizationService.ForSection("ImageInfoSave.AppxInfo")("Preparing.Package.Message")
        msg(1) = LocalizationService.ForSection("ImageInfoSave.AppxInfo")("Basic.Ready.Message") & LocalizationService.ForSection("ImageInfoSave.AppxInfo")("May.Take.Long.Message") & CrLf & CrLf & LocalizationService.ForSection("ImageInfoSave.AppxInfo")("Prompt.Label")
        msg(2) = LocalizationService.ForSection("ImageInfoSave.AppxInfo")("Package.Message")
        Contents.Append(GetHeader(LocalizationService.ForSection("ImageInfoSave.Report")("AppX.Package.Label"), HeaderSize.Header2) & CrLf &
                    GetListItems(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("ImageFile.Get.Label") & " " & If(SourceImage <> "" And Not OnlineMode, Quote & SourceImage & Quote, LocalizationService.ForSection("ImageInfoSave.Report")("Active.Install.Label.Label"))}.ToList()) & CrLf)
        If ImageToGetInfoFrom.ImageEditionId Is Nothing Then
            ImageToGetInfoFrom.ImageEditionId = " "
        End If
        ' Detect if the image is Windows 8 or later. If not, skip this task
        If (Not OnlineMode And (Not MainForm.Current.IsWindows8OrHigher(ImgMountDir & "\Windows\system32\ntoskrnl.exe") Or ImageToGetInfoFrom.ImageEditionId.Equals("WindowsPE", StringComparison.OrdinalIgnoreCase))) Or (OnlineMode And Not MainForm.Current.IsWindows8OrHigher(Environment.GetFolderPath(Environment.SpecialFolder.Windows) & "\system32\ntoskrnl.exe")) Then
            Contents.Append(GetParagraph(LocalizationService.ForSection("ImageInfoSave.Report")("Task.Supported.Win.Message"), ParagraphStyle.Bold) & CrLf)
            Exit Sub
        Else
            Debug.WriteLine("[GetAppxInformation] Starting task...")
            ' Do note that, when using the MainForm arrays, an empty entry appears at the end, so don't take it into account
            Try
                ' Windows 8 can't get this information with the API. Use the MainForm arrays
                If Environment.OSVersion.Version.Major < 10 Then
                    Contents.Append(GetParagraph(LocalizationService.ForSection("ImageInfoSave.Report")("InfoSummary.Label") & " " & ImageToGetInfoFrom.ImageAppxPackages_Backup.Count() & " " & LocalizationService.ForSection("ImageInfoSave.Report")("AppXPackages.Label"), ParagraphStyle.Bold) & CrLf &
                        GetTableHeader(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("PackageName.Label"),
                                                     LocalizationService.ForSection("ImageInfoSave.Report")("App.Display.Name.Label"),
                                                     LocalizationService.ForSection("ImageInfoSave.Report")("Architecture.Label"),
                                                     LocalizationService.ForSection("ImageInfoSave.Report")("ResourceID.Label"),
                                                     LocalizationService.ForSection("ImageInfoSave.Report")("Version.Column"),
                                                     LocalizationService.ForSection("ImageInfoSave.Report")("RegisteredUser.Label"),
                                                     LocalizationService.ForSection("ImageInfoSave.Report")("Install.Location.Label"),
                                                     LocalizationService.ForSection("ImageInfoSave.Report")("Package.Manifest.Label"),
                                                     LocalizationService.ForSection("ImageInfoSave.Report")("StoreLogo.Asset.Dir.Label"),
                                                     LocalizationService.ForSection("ImageInfoSave.Report")("Main.StoreLogo.Asset.Label")}.
                                                 ToList()))
                    Dim idx As Integer = 0
                    For Each AppxPackage In ImageToGetInfoFrom.ImageAppxPackages_Backup
                        msg(0) = LocalizationService.ForSection("ImageInfoSave.AppxInfo").Format("Getting.Message", idx + 1, ImageToGetInfoFrom.ImageAppxPackages_Backup.Count)
                        ReportChanges(msg(0), ((idx + 1) / ImageToGetInfoFrom.ImageAppxPackages_Backup.Count) * 100)
                        Dim registrationStatus As String = ""                         ' Use to pass final result to Markdown report
                        ' Detect if *.pckgdep files are present in the AppRepository folder, as that's how this program gets the registration status of an AppX package
                        If Directory.Exists(If(OnlineMode, Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.Windows)) & "\ProgramData\Microsoft\Windows\AppRepository\Packages\" & AppxPackage.PackageFullName,
                                               ImgMountDir & "\ProgramData\Microsoft\Windows\AppRepository\Packages\" & AppxPackage.PackageFullName)) Then
                            ' Get the number of pckgdep files
                            If My.Computer.FileSystem.GetFiles(If(OnlineMode, Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.Windows)) & "\ProgramData\Microsoft\Windows\AppRepository\Packages\" & AppxPackage.PackageFullName,
                                                                  ImgMountDir & "\ProgramData\Microsoft\Windows\AppRepository\Packages\" & AppxPackage.PackageFullName), FileIO.SearchOption.SearchTopLevelOnly, "*.pckgdep").Count > 0 Then
                                registrationStatus = LocalizationService.ForSection("ImageInfoSave.Report")("Yes.Button")
                            Else
                                registrationStatus = LocalizationService.ForSection("ImageInfoSave.Report")("No.Button")
                            End If
                        Else
                            registrationStatus = LocalizationService.ForSection("ImageInfoSave.Report")("No.Button")
                        End If
                        Dim installationLocation As String = (If(OnlineMode, Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.Windows)), MainForm.Current.MountDir) & "\Program Files\WindowsApps\" & AppxPackage.PackageFullName).Replace("\\", "\").Trim()
                        Dim pkgDirs() As String = Directory.GetDirectories(If(OnlineMode, Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.Windows)), MainForm.Current.MountDir) & "\Program Files\WindowsApps", AppxPackage.PackageFullName & "*", SearchOption.TopDirectoryOnly)
                        Dim instDir As String = ""
                        For Each folder In pkgDirs
                            If Not folder.Contains("neutral") Then
                                instDir = (folder & "\AppxManifest.xml").Replace("\\", "\").Trim()
                            End If
                        Next
                        Try
                            If pkgDirs.Count <= 1 And Not instDir.Contains(AppxPackage.PackageFullName) Then
                                If File.Exists(pkgDirs(0).Replace("\\", "\").Trim() & "\AppxMetadata\AppxBundleManifest.xml") Then
                                    instDir = pkgDirs(0).Replace("\\", "\").Trim() & "\AppxMetadata\AppxBundleManifest.xml"
                                ElseIf File.Exists(pkgDirs(0).Replace("\\", "\").Trim() & "\AppxManifest.xml") Then
                                    instDir = pkgDirs(0).Replace("\\", "\").Trim() & "\AppxManifest.xml"
                                Else
                                    instDir = LocalizationService.ForSection("ImageInfoSave.Report")("Unknown.Label")
                                End If
                            End If
                        Catch ex As Exception
                            instDir = LocalizationService.ForSection("ImageInfoSave.Report")("Unknown.Label")
                        End Try
                        ' Get store logo asset directory
                        Dim logoAssetDir As String = ""                         ' Use to pass final result to Markdown report
                        Dim assetDir As String = ""
                        Try
                            assetDir = MainForm.Current.GetSuitablePackageFolder(AppxPackage.PackageName)
                        Catch ex As Exception
                            ' Continue
                        End Try
                        If assetDir <> "" Then
                            If File.Exists(assetDir & "\AppxManifest.xml") Then
                                Dim ManFileLines As String() = File.ReadAllLines(assetDir & "\AppxManifest.xml")
                                For Each line In ManFileLines
                                    If line.Contains("<Logo>") Then
                                        Dim SplitPaths As New List(Of String)
                                        SplitPaths = line.Replace(" ", "").Trim().Replace("/", "").Trim().Replace("<Logo>", "").Trim().Split("\").ToList()
                                        SplitPaths.RemoveAt(SplitPaths.Count - 1)
                                        Dim newPath As String = String.Join("\", SplitPaths)
                                        logoAssetDir = (assetDir & "\" & newPath).Replace("\\", "\").Trim()
                                        Exit For
                                    End If
                                Next
                            End If
                        Else
                            If File.Exists(If(OnlineMode, Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.Windows)), MainForm.Current.MountDir) & "\Program Files\WindowsApps\" & AppxPackage.PackageFullName & "\AppxManifest.xml") Then
                                Dim ManFileLines As String() = File.ReadAllLines(If(OnlineMode, Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.Windows)), MainForm.Current.MountDir) & "\Program Files\WindowsApps\" & AppxPackage.PackageFullName & "\AppxManifest.xml")
                                For Each line In ManFileLines
                                    If line.Contains("<Logo>") Then
                                        Dim SplitPaths As New List(Of String)
                                        SplitPaths = line.Replace(" ", "").Trim().Replace("/", "").Trim().Replace("<Logo>", "").Trim().Split("\").ToList()
                                        SplitPaths.RemoveAt(SplitPaths.Count - 1)
                                        Dim newPath As String = String.Join("\", SplitPaths)
                                        logoAssetDir = (If(OnlineMode, Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.Windows)), MainForm.Current.MountDir) & "\Program Files\WindowsApps\" & AppxPackage.PackageFullName & "\" & newPath).Replace("\\", "\").Trim()
                                        Exit For
                                    End If
                                Next
                            End If
                        End If
                        ' Since store logo assets can't be saved on plain text files, output their locations
                        Dim mainLogo As String = ""                         ' Use to pass final result to Markdown report
                        Dim mainAsset As String = MainForm.Current.GetStoreAppMainLogo(AppxPackage.PackageFullName)
                        If mainAsset <> "" And File.Exists(mainAsset) Then
                            mainLogo = mainAsset.Replace("\\", "\").Trim()
                        Else
                            mainLogo = LocalizationService.ForSection("ImageInfoSave.Report")("Unknown.Label")
                        End If

                        Dim reportedAppxPackage As New ImageAppxPackageEX(AppxPackage.PackageName, AppxPackage.PackageFullName, AppxPackage.PackageArchitecture, AppxPackage.PackageResourceId, AppxPackage.PackageVersion) With {
                            .PackageInstallLocation = installationLocation,
                            .PackageRegistrationStatus = registrationStatus,
                            .PackageManifestLocation = instDir,
                            .PackageStoreLogoAssetDirectory = logoAssetDir.TrimEnd("\"),
                            .PackageMainStoreLogoAsset = mainLogo.TrimEnd(Quote)
                        }
                        ReportedInformation.AppxList.Add(reportedAppxPackage)
                        Contents.Append(GetTableRow(New String() {AppxPackage.PackageFullName,
                                                              AppxPackage.PackageName,
                                                              Casters.CastDismArchitecture(AppxPackage.PackageArchitecture),
                                                              AppxPackage.PackageResourceId,
                                                              AppxPackage.PackageVersion.ToString(),
                                                              registrationStatus,
                                                              installationLocation,
                                                              instDir,
                                                              logoAssetDir.TrimEnd("\"),
                                                              mainLogo.TrimEnd(Quote)}.ToList()))
                        idx += 1
                    Next
                    Contents.Append(CrLf & GetParagraph(LocalizationService.ForSection("ImageInfoSave.Report")("Notemain.StoreLogo.Message") & Quote & LocalizationService.ForSection("ImageInfoSave.Report")("StoreLogo.Asset.Label") & Quote & LocalizationService.ForSection("ImageInfoSave.Report")("Template.Provide.Message"), ParagraphStyle.Italic) & CrLf)
                Else
                    Debug.WriteLine("[GetAppxInformation] Starting API...")
                    BeginDismApi()
                    Debug.WriteLine("[GetAppxInformation] Creating image session...")
                    Using sessionLease As DismSessionLease = AcquireSession()
                        Dim imgSession As DismSession = sessionLease.Session
                        Debug.WriteLine("[GetAppxInformation] Getting basic AppX package information...")
                        ReportChanges(msg(0), 5)
                        InstalledAppxPackageInfo = DismApi.GetProvisionedAppxPackages(imgSession)
                        ' Determine if MainForm arrays contain more stuff
                        Dim pkgNames As New List(Of String)
                        pkgNames.AddRange(InstalledAppxPackageInfo.Select(Function(appx) appx.PackageName))
                        Contents.Append(CrLf & GetParagraph(LocalizationService.ForSection("ImageInfoSave.Report")("InfoSummary.Label") & " " & If(ImageToGetInfoFrom.ImageAppxPackages_Backup.Count() > pkgNames.Count,
                                                                                        ImageToGetInfoFrom.ImageAppxPackages_Backup.Count(), pkgNames.Count) & " " & LocalizationService.ForSection("ImageInfoSave.Report")("AppXPackages.Label"), ParagraphStyle.Bold) & CrLf &
                            GetTableHeader(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("PackageName.Label"),
                                                         LocalizationService.ForSection("ImageInfoSave.Report")("App.Display.Name.Label"),
                                                         LocalizationService.ForSection("ImageInfoSave.Report")("Architecture.Label"),
                                                         LocalizationService.ForSection("ImageInfoSave.Report")("ResourceID.Label"),
                                                         LocalizationService.ForSection("ImageInfoSave.Report")("Version.Column"),
                                                         LocalizationService.ForSection("ImageInfoSave.Report")("RegisteredUser.Label"),
                                                         LocalizationService.ForSection("ImageInfoSave.Report")("Install.Location.Label"),
                                                         LocalizationService.ForSection("ImageInfoSave.Report")("Package.Manifest.Label"),
                                                         LocalizationService.ForSection("ImageInfoSave.Report")("StoreLogo.Asset.Dir.Label"),
                                                         LocalizationService.ForSection("ImageInfoSave.Report")("Main.StoreLogo.Asset.Label")}.
                                                     ToList()))
                        msg(0) = LocalizationService.ForSection("ImageInfoSave.AppxInfo")("Packages.Obtained.Message")
                        ReportChanges(msg(0), 10)
                        If GetEverything Then
                            Debug.WriteLine("[GetAppxInformation] Getting complete AppX package information...")
                            If Not ForceAppxApi AndAlso ImageToGetInfoFrom.ImageAppxPackages_Backup.Count - 1 > pkgNames.Count Then
                                Dim idx As Integer = 0
                                For Each AppxPackage In ImageToGetInfoFrom.ImageAppxPackages_Backup
                                    msg(0) = LocalizationService.ForSection("ImageInfoSave.AppxInfo").Format("Getting.Message", idx + 1, ImageToGetInfoFrom.ImageAppxPackages_Backup.Count)
                                    ReportChanges(msg(0), ((idx + 1) / ImageToGetInfoFrom.ImageAppxPackages_Backup.Count) * 100)
                                    Dim registrationStatus As String = ""                         ' Use to pass final result to Markdown report
                                    ' Detect if *.pckgdep files are present in the AppRepository folder, as that's how this program gets the registration status of an AppX package
                                    If Directory.Exists(If(OnlineMode, Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.Windows)) & "\ProgramData\Microsoft\Windows\AppRepository\Packages\" & AppxPackage.PackageFullName,
                                                           ImgMountDir & "\ProgramData\Microsoft\Windows\AppRepository\Packages\" & AppxPackage.PackageFullName)) Then
                                        ' Get the number of pckgdep files
                                        If My.Computer.FileSystem.GetFiles(If(OnlineMode, Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.Windows)) & "\ProgramData\Microsoft\Windows\AppRepository\Packages\" & AppxPackage.PackageFullName,
                                                                              ImgMountDir & "\ProgramData\Microsoft\Windows\AppRepository\Packages\" & AppxPackage.PackageFullName), FileIO.SearchOption.SearchTopLevelOnly, "*.pckgdep").Count > 0 Then
                                            registrationStatus = LocalizationService.ForSection("ImageInfoSave.Report")("Yes.Button")
                                        Else
                                            registrationStatus = LocalizationService.ForSection("ImageInfoSave.Report")("No.Button")
                                        End If
                                    Else
                                        registrationStatus = LocalizationService.ForSection("ImageInfoSave.Report")("No.Button")
                                    End If
                                    Dim installationLocation As String = (If(OnlineMode, Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.Windows)), MainForm.Current.MountDir) & "\Program Files\WindowsApps\" & AppxPackage.PackageFullName).Replace("\\", "\").Trim()
                                    Dim pkgDirs() As String = Directory.GetDirectories(If(OnlineMode, Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.Windows)), MainForm.Current.MountDir) & "\Program Files\WindowsApps", AppxPackage.PackageFullName & "*", SearchOption.TopDirectoryOnly)
                                    Dim instDir As String = ""
                                    For Each folder In pkgDirs
                                        If Not folder.Contains("neutral") Then
                                            instDir = (folder & "\AppxManifest.xml").Replace("\\", "\").Trim()
                                        End If
                                    Next
                                    Try
                                        If pkgDirs.Count <= 1 And Not instDir.Contains(AppxPackage.PackageFullName) Then
                                            If File.Exists(pkgDirs(0).Replace("\\", "\").Trim() & "\AppxMetadata\AppxBundleManifest.xml") Then
                                                instDir = pkgDirs(0).Replace("\\", "\").Trim() & "\AppxMetadata\AppxBundleManifest.xml"
                                            ElseIf File.Exists(pkgDirs(0).Replace("\\", "\").Trim() & "\AppxManifest.xml") Then
                                                instDir = pkgDirs(0).Replace("\\", "\").Trim() & "\AppxManifest.xml"
                                            Else
                                                instDir = LocalizationService.ForSection("ImageInfoSave.Report")("Unknown.Label")
                                            End If
                                        End If
                                    Catch ex As Exception
                                        instDir = LocalizationService.ForSection("ImageInfoSave.Report")("Unknown.Label")
                                    End Try
                                    ' Get store logo asset directory
                                    Dim logoAssetDir As String = ""                         ' Use to pass final result to Markdown report
                                    Dim assetDir As String = ""
                                    Try
                                        assetDir = MainForm.Current.GetSuitablePackageFolder(AppxPackage.PackageName)
                                    Catch ex As Exception
                                        ' Continue
                                    End Try
                                    If assetDir <> "" Then
                                        If File.Exists(assetDir & "\AppxManifest.xml") Then
                                            Dim ManFileLines As String() = File.ReadAllLines(assetDir & "\AppxManifest.xml")
                                            For Each line In ManFileLines
                                                If line.Contains("<Logo>") Then
                                                    Dim SplitPaths As New List(Of String)
                                                    SplitPaths = line.Replace(" ", "").Trim().Replace("/", "").Trim().Replace("<Logo>", "").Trim().Split("\").ToList()
                                                    SplitPaths.RemoveAt(SplitPaths.Count - 1)
                                                    Dim newPath As String = String.Join("\", SplitPaths)
                                                    logoAssetDir = (assetDir & "\" & newPath).Replace("\\", "\").Trim()
                                                    Exit For
                                                End If
                                            Next
                                        End If
                                    Else
                                        If File.Exists(If(OnlineMode, Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.Windows)), MainForm.Current.MountDir) & "\Program Files\WindowsApps\" & AppxPackage.PackageFullName & "\AppxManifest.xml") Then
                                            Dim ManFileLines As String() = File.ReadAllLines(If(OnlineMode, Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.Windows)), MainForm.Current.MountDir) & "\Program Files\WindowsApps\" & AppxPackage.PackageFullName & "\AppxManifest.xml")
                                            For Each line In ManFileLines
                                                If line.Contains("<Logo>") Then
                                                    Dim SplitPaths As New List(Of String)
                                                    SplitPaths = line.Replace(" ", "").Trim().Replace("/", "").Trim().Replace("<Logo>", "").Trim().Split("\").ToList()
                                                    SplitPaths.RemoveAt(SplitPaths.Count - 1)
                                                    Dim newPath As String = String.Join("\", SplitPaths)
                                                    logoAssetDir = (If(OnlineMode, Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.Windows)), MainForm.Current.MountDir) & "\Program Files\WindowsApps\" & AppxPackage.PackageFullName & "\" & newPath).Replace("\\", "\").Trim()
                                                    Exit For
                                                End If
                                            Next
                                        End If
                                    End If
                                    ' Since store logo assets can't be saved on plain text files, output their locations
                                    Dim mainLogo As String = ""                         ' Use to pass final result to Markdown report
                                    Dim mainAsset As String = MainForm.Current.GetStoreAppMainLogo(AppxPackage.PackageFullName)
                                    If mainAsset <> "" And File.Exists(mainAsset) Then
                                        mainLogo = mainAsset.Replace("\\", "\").Trim()
                                    Else
                                        mainLogo = LocalizationService.ForSection("ImageInfoSave.Report")("Unknown.Label")
                                    End If

                                    Dim reportedAppxPackage As New ImageAppxPackageEX(AppxPackage.PackageName, AppxPackage.PackageFullName, AppxPackage.PackageArchitecture, AppxPackage.PackageResourceId, AppxPackage.PackageVersion) With {
                                        .PackageInstallLocation = installationLocation,
                                        .PackageRegistrationStatus = registrationStatus,
                                        .PackageManifestLocation = instDir,
                                        .PackageStoreLogoAssetDirectory = logoAssetDir.TrimEnd("\"),
                                        .PackageMainStoreLogoAsset = mainLogo.TrimEnd(Quote)
                                    }
                                    ReportedInformation.AppxList.Add(reportedAppxPackage)
                                    Contents.Append(GetTableRow(New String() {AppxPackage.PackageFullName,
                                                                          AppxPackage.PackageName,
                                                                          Casters.CastDismArchitecture(AppxPackage.PackageArchitecture),
                                                                          AppxPackage.PackageResourceId,
                                                                          AppxPackage.PackageVersion.ToString(),
                                                                          registrationStatus,
                                                                          installationLocation,
                                                                          instDir,
                                                                          logoAssetDir.TrimEnd("\"),
                                                                          mainLogo.TrimEnd(Quote)}.ToList()))
                                    idx += 1
                                Next
                                Contents.Append(CrLf & GetParagraph(LocalizationService.ForSection("ImageInfoSave.Report")("Notemain.StoreLogo.Message") & Quote & LocalizationService.ForSection("ImageInfoSave.Report")("StoreLogo.Asset.Label") & Quote & LocalizationService.ForSection("ImageInfoSave.Report")("Template.Provide.Message"), ParagraphStyle.Italic) & CrLf)
                            Else
                                For Each appxPkg As DismAppxPackage In InstalledAppxPackageInfo
                                    msg(0) = LocalizationService.ForSection("ImageInfoSave.AppxInfo").Format("Getting.Message", InstalledAppxPackageInfo.IndexOf(appxPkg) + 1, InstalledAppxPackageInfo.Count)
                                    ReportChanges(msg(0), (InstalledAppxPackageInfo.IndexOf(appxPkg) / InstalledAppxPackageInfo.Count) * 100)
                                    Dim registrationStatus As String = ""                         ' Use to pass final result to Markdown report
                                    ' Detect if *.pckgdep files are present in the AppRepository folder, as that's how this program gets the registration status of an AppX package
                                    If Directory.Exists(If(OnlineMode, Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.Windows)) & "\ProgramData\Microsoft\Windows\AppRepository\Packages\" & appxPkg.PackageName,
                                                           ImgMountDir & "\ProgramData\Microsoft\Windows\AppRepository\Packages\" & appxPkg.PackageName)) Then
                                        ' Get the number of pckgdep files
                                        If My.Computer.FileSystem.GetFiles(If(OnlineMode, Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.Windows)) & "\ProgramData\Microsoft\Windows\AppRepository\Packages\" & appxPkg.PackageName,
                                                                              ImgMountDir & "\ProgramData\Microsoft\Windows\AppRepository\Packages\" & appxPkg.PackageName), FileIO.SearchOption.SearchTopLevelOnly, "*.pckgdep").Count > 0 Then
                                            registrationStatus = LocalizationService.ForSection("ImageInfoSave.Report")("Yes.Button")
                                        Else
                                            registrationStatus = LocalizationService.ForSection("ImageInfoSave.Report")("No.Button")
                                        End If
                                    Else
                                        registrationStatus = LocalizationService.ForSection("ImageInfoSave.Report")("No.Button")
                                    End If
                                    ' Use the InstallLocation property of the AppxPackage class.
                                    ' TODO: if this works, implement InstallLocation on all other cases
                                    Dim installationLocation As String = appxPkg.InstallLocation.Replace("%SYSTEMDRIVE%", Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.Windows)).Replace("\", "").Trim()).Trim().Replace("\" & Path.GetFileName(appxPkg.InstallLocation), "").Trim()
                                    Dim pkgManifestLocation As String = ""                         ' Use to pass final result to Markdown report
                                    ' Detect if the source is an appx or appxbundle package by the manifest file
                                    If File.Exists(installationLocation & "\AppxManifest.xml") Then
                                        ' APPX/MSIX file
                                        pkgManifestLocation = installationLocation & "\AppxManifest.xml"
                                    ElseIf File.Exists(installationLocation & "\AppxBundleManifest.xml") Then
                                        ' APPXBUNDLE/MSIXBUNDLE file
                                        pkgManifestLocation = installationLocation & "\AppxBundleManifest.xml"
                                    Else
                                        ' Unrecognized type of file
                                        pkgManifestLocation = LocalizationService.ForSection("ImageInfoSave.Report")("Unknown.Label")
                                    End If
                                    ' Get store logo asset directory
                                    Dim logoAssetDir As String = ""                         ' Use to pass final result to Markdown report
                                    Dim assetDir As String = ""
                                    Try
                                        assetDir = MainForm.Current.GetSuitablePackageFolder(appxPkg.DisplayName)
                                    Catch ex As Exception
                                        ' Continue
                                    End Try
                                    If assetDir <> "" Then
                                        If File.Exists(assetDir & "\AppxManifest.xml") Then
                                            Dim ManFileLines As String() = File.ReadAllLines(assetDir & "\AppxManifest.xml")
                                            For Each line In ManFileLines
                                                If line.Contains("<Logo>") Then
                                                    Dim SplitPaths As New List(Of String)
                                                    SplitPaths = line.Replace(" ", "").Trim().Replace("/", "").Trim().Replace("<Logo>", "").Trim().Split("\").ToList()
                                                    SplitPaths.RemoveAt(SplitPaths.Count - 1)
                                                    Dim newPath As String = String.Join("\", SplitPaths)
                                                    logoAssetDir = (assetDir & "\" & newPath).Replace("\\", "\").Trim()
                                                    Exit For
                                                End If
                                            Next
                                        End If
                                    Else
                                        If File.Exists(If(OnlineMode, Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.Windows)), MainForm.Current.MountDir) & "\Program Files\WindowsApps\" & appxPkg.PackageName & "\AppxManifest.xml") Then
                                            Dim ManFileLines As String() = File.ReadAllLines(If(OnlineMode, Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.Windows)), MainForm.Current.MountDir) & "\Program Files\WindowsApps\" & appxPkg.PackageName & "\AppxManifest.xml")
                                            For Each line In ManFileLines
                                                If line.Contains("<Logo>") Then
                                                    Dim SplitPaths As New List(Of String)
                                                    SplitPaths = line.Replace(" ", "").Trim().Replace("/", "").Trim().Replace("<Logo>", "").Trim().Split("\").ToList()
                                                    SplitPaths.RemoveAt(SplitPaths.Count - 1)
                                                    Dim newPath As String = String.Join("\", SplitPaths)
                                                    logoAssetDir = (If(OnlineMode, Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.Windows)), MainForm.Current.MountDir) & "\Program Files\WindowsApps\" & appxPkg.PackageName & "\" & newPath).Replace("\\", "\").Trim()
                                                    Exit For
                                                End If
                                            Next
                                        End If
                                    End If
                                    ' Since store logo assets can't be saved on plain text files, output their locations
                                    Dim mainLogo As String = ""                         ' Use to pass final result to Markdown report
                                    Dim mainAsset As String = MainForm.Current.GetStoreAppMainLogo(appxPkg.PackageName)
                                    If mainAsset <> "" And File.Exists(mainAsset) Then
                                        mainLogo = mainAsset.Replace("\\", "\").Trim()
                                    Else
                                        mainLogo = LocalizationService.ForSection("ImageInfoSave.Report")("Unknown.Label")
                                    End If

                                    Dim reportedAppxPackage As New ImageAppxPackageEX(appxPkg.PackageName, "", appxPkg.Architecture, appxPkg.ResourceId, appxPkg.Version) With {
                                        .PackageDisplayName = appxPkg.DisplayName,
                                        .PackageInstallLocation = installationLocation,
                                        .PackageRegistrationStatus = registrationStatus,
                                        .PackageManifestLocation = pkgManifestLocation,
                                        .PackageStoreLogoAssetDirectory = logoAssetDir.TrimEnd("\"),
                                        .PackageMainStoreLogoAsset = mainLogo
                                    }
                                    ReportedInformation.AppxList.Add(reportedAppxPackage)
                                    Contents.Append(GetTableRow(New String() {appxPkg.PackageName,
                                                                          appxPkg.DisplayName,
                                                                          Casters.CastDismArchitecture(appxPkg.Architecture),
                                                                          appxPkg.ResourceId,
                                                                          appxPkg.Version.ToString(),
                                                                          registrationStatus,
                                                                          installationLocation,
                                                                          pkgManifestLocation,
                                                                          logoAssetDir.TrimEnd("\"),
                                                                          mainLogo}.ToList()))
                                Next
                                Contents.Append(CrLf & GetParagraph(LocalizationService.ForSection("ImageInfoSave.Report")("Notemain.StoreLogo.Message") & Quote & LocalizationService.ForSection("ImageInfoSave.Report")("StoreLogo.Asset.Label") & Quote & LocalizationService.ForSection("ImageInfoSave.Report")("Template.Provide.Message"), ParagraphStyle.Italic) & CrLf)
                            End If
                            Contents.Append(CrLf & GetParagraph(LocalizationService.ForSection("ImageInfoSave.Report")("Complete.AppX.Label")) & CrLf)
                        Else
                            msg(0) = LocalizationService.ForSection("ImageInfoSave.AppxInfo")("Saving.Installed.Message")
                            ReportChanges(msg(0), 50)
                            Contents.Append(GetTableHeader(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("PackageName.Label"),
                                                                     LocalizationService.ForSection("ImageInfoSave.Report")("App.Display.Name.Label"),
                                                                     LocalizationService.ForSection("ImageInfoSave.Report")("Architecture.Label"),
                                                                     LocalizationService.ForSection("ImageInfoSave.Report")("ResourceID.Label"),
                                                                     LocalizationService.ForSection("ImageInfoSave.Report")("Version.Column")}.ToList()))
                            For Each installedAppxPkg As DismAppxPackage In InstalledAppxPackageInfo
                                ReportedInformation.AppxList.Add(New ImageAppxPackageEX(installedAppxPkg.PackageName, "", installedAppxPkg.Architecture, installedAppxPkg.ResourceId, installedAppxPkg.Version) With {
                                    .PackageDisplayName = installedAppxPkg.DisplayName,
                                    .PackageInstallLocation = installedAppxPkg.InstallLocation
                                })
                                Contents.Append(GetTableRow(New String() {installedAppxPkg.PackageName,
                                                                      installedAppxPkg.DisplayName,
                                                                      Casters.CastDismArchitecture(installedAppxPkg.Architecture),
                                                                      installedAppxPkg.ResourceId,
                                                                      installedAppxPkg.Version.ToString()}.ToList()))
                            Next
                            Contents.Append(CrLf & GetParagraph(LocalizationService.ForSection("ImageInfoSave.Report")("AppxInfo.Ready2.Label")) & CrLf)
                        End If
                    End Using
                End If
            Catch ex As Exception
                Debug.WriteLine("[GetAppxInformation] An error occurred while getting AppX package information: " & ex.ToString() & " - " & ex.Message)
                WriteExceptionInfo(ex)
            Finally
                EndDismApi()
            End Try
        End If
    End Sub

    Private Sub GetCapabilityInformation(GetEverything As Boolean)
        Dim InstalledCapInfo As DismCapabilityCollection = Nothing
        Dim msg As String() = New String(2) {"", "", ""}
        msg(0) = LocalizationService.ForSection("ImgInfo.Capabilities")("Preparing.Message")
        msg(1) = LocalizationService.ForSection("ImgInfo.Capabilities")("Basic.Ready.Message") & LocalizationService.ForSection("ImgInfo.Capabilities")("May.Take.Long.Message") & CrLf & CrLf & LocalizationService.ForSection("ImgInfo.Capabilities")("Save.Prompt.Label")
        msg(2) = LocalizationService.ForSection("ImgInfo.Capabilities")("CapabilityInfo.Message")
        Contents.Append(GetHeader(LocalizationService.ForSection("ImageInfoSave.Report")("CapabilityInfo.Label"), HeaderSize.Header2) & CrLf &
                    GetListItems(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("ImageFile.Get.Label") & " " & If(SourceImage <> "" And Not OnlineMode, Quote & SourceImage & Quote, LocalizationService.ForSection("ImageInfoSave.Report")("Active.Install.Label.Label"))}.ToList()) & CrLf)
        If ImageToGetInfoFrom.ImageEditionId Is Nothing Then
            ImageToGetInfoFrom.ImageEditionId = " "
        End If
        If (Not OnlineMode And (Not MainForm.Current.IsWindows10OrHigher(ImgMountDir & "\Windows\system32\ntoskrnl.exe") Or ImageToGetInfoFrom.ImageEditionId.Equals("WindowsPE", StringComparison.OrdinalIgnoreCase))) Or (OnlineMode And Not MainForm.Current.IsWindows10OrHigher(Environment.GetFolderPath(Environment.SpecialFolder.Windows) & "\system32\ntoskrnl.exe")) Then
            Contents.Append(GetParagraph(LocalizationService.ForSection("ImageInfoSave.Report")("Task.Supported.Message"), ParagraphStyle.Bold) & CrLf)
            Exit Sub
        Else
            Debug.WriteLine("[GetCapabilityInformation] Starting task...")
            Try
                Debug.WriteLine("[GetCapabilityInformation] Starting API...")
                BeginDismApi()
                Debug.WriteLine("[GetCapabilityInformation] Creating image session...")
                Using sessionLease As DismSessionLease = AcquireSession()
                    Dim imgSession As DismSession = sessionLease.Session
                    Debug.WriteLine("[GetCapabilityInformation] Getting basic capability information...")
                    ReportChanges(msg(0), 5)
                    InstalledCapInfo = DismApi.GetCapabilities(imgSession)
                    Contents.Append(GetParagraph(LocalizationService.ForSection("ImageInfoSave.Report")("InfoSummary.Label") & " " & InstalledCapInfo.Count & " " & LocalizationService.ForSection("ImageInfoSave.Report")("CapabilityIes.Label"), ParagraphStyle.Bold) & CrLf)
                    msg(0) = LocalizationService.ForSection("ImgInfo.Capabilities")("Loaded.Message")
                    ReportChanges(msg(0), 10)
                    If GetEverything Then
                        Contents.Append(CrLf & GetTableHeader(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("Capability.Identity.Label"),
                                                                        LocalizationService.ForSection("ImageInfoSave.Report")("CapabilityName.Label"),
                                                                        LocalizationService.ForSection("ImageInfoSave.Report")("CapabilityState.Label"),
                                                                        LocalizationService.ForSection("ImageInfoSave.Report")("DisplayName.Label"),
                                                                        LocalizationService.ForSection("ImageInfoSave.Report")("DownloadSize.Label"),
                                                                        LocalizationService.ForSection("ImageInfoSave.Report")("InstallationSize.Label"),
                                                                        LocalizationService.ForSection("ImageInfoSave.Report")("Web.Label")}.ToList()))
                        Debug.WriteLine("[GetCapabilityInformation] Getting complete capability information...")
                        For Each capability As DismCapability In InstalledCapInfo
                            msg(0) = LocalizationService.ForSection("ImgInfo.Capabilities").Format("Loading.Capability.Message", InstalledCapInfo.IndexOf(capability) + 1, InstalledCapInfo.Count)
                            ReportChanges(msg(0), (InstalledCapInfo.IndexOf(capability) / InstalledCapInfo.Count) * 100)
                            Dim capInfo As DismCapabilityInfo = DismApi.GetCapabilityInfo(imgSession, capability.Name)
                            Dim reportedCapability As New ImageCapabilityEX(capInfo.Name, capInfo.State) With {
                                .CapabilityDisplayName = capInfo.DisplayName,
                                .CapabilityDescription = capInfo.Description,
                                .CapabilityDownloadSize = capInfo.DownloadSize,
                                .CapabilityInstallSize = capInfo.InstallSize
                            }
                            ReportedInformation.CapabilityList.Add(reportedCapability)
                            Contents.Append(GetTableRow(New String() {CodeBlockChar & capInfo.Name & CodeBlockChar,
                                                                  CodeBlockChar & capInfo.Name.Remove(InStr(capInfo.Name, "~") - 1) & CodeBlockChar,
                                                                  Casters.CastDismPackageState(capInfo.State),
                                                                  capInfo.Description,
                                                                  capInfo.DownloadSize & " " & LocalizationService.ForSection("ImageInfoSave.Report")("BytesSuffix.Label") & If(capInfo.DownloadSize >= 1024, " (~" & Converters.BytesToReadableSize(capInfo.DownloadSize) & ")", ""),
                                                                  capInfo.InstallSize & " " & LocalizationService.ForSection("ImageInfoSave.Report")("BytesSuffix.Label") & If(capInfo.InstallSize >= 1024, " (~" & Converters.BytesToReadableSize(capInfo.InstallSize) & ")", ""),
                                                                  MarkdownHelper.GetLink(SearchEngineHelper.GetSearchQueryUri(String.Format("microsoft windows {0}{1}{0}", Quote, capInfo.Name)), LocalizationService.ForSection("ImageInfoSave.Report")("Look.Item.Online.Label"))}.ToList()))
                        Next
                        Contents.Append(CrLf & GetParagraph(LocalizationService.ForSection("ImageInfoSave.Report")("CapabilityInfo.Ready.Label")) & CrLf)
                    Else
                        msg(0) = LocalizationService.ForSection("ImgInfo.Capabilities")("Saving.Message")
                        ReportChanges(msg(0), 50)
                        Contents.Append(GetTableHeader(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("Capability.Identity.Label"),
                                                                 LocalizationService.ForSection("ImageInfoSave.Report")("CapabilityState.Label"),
                                                                 LocalizationService.ForSection("ImageInfoSave.Report")("Web.Label")}.ToList()))
                        For Each installedCapability As DismCapability In InstalledCapInfo
                            ReportedInformation.CapabilityList.Add(New ImageCapabilityEX(installedCapability.Name, installedCapability.State))
                            Contents.Append(GetTableRow(New String() {CodeBlockChar & installedCapability.Name & CodeBlockChar,
                                                                  Casters.CastDismPackageState(installedCapability.State),
                                                                  MarkdownHelper.GetLink(SearchEngineHelper.GetSearchQueryUri(String.Format("microsoft windows {0}{1}{0}", Quote, installedCapability.Name)), LocalizationService.ForSection("ImageInfoSave.Report")("Look.Item.Online.Label"))}.ToList()))
                        Next
                        Contents.Append(CrLf & GetParagraph(LocalizationService.ForSection("ImageInfoSave.Report")("CapabilityInfo.Missing.Label")) & CrLf)
                    End If
                End Using
            Catch ex As Exception
                Debug.WriteLine("[GetCapabilityInformation] An error occurred while getting capability information: " & ex.ToString() & " - " & ex.Message)
                WriteExceptionInfo(ex)
            Finally
                EndDismApi()
            End Try
        End If
    End Sub

    Private Sub GetDriverInformation(GetEverything As Boolean, GetInboxDrivers As Boolean)
        Dim InstalledDrvInfo As DismDriverPackageCollection = Nothing
        Dim msg As String() = New String(3) {"", "", "", ""}
        msg(0) = LocalizationService.ForSection("ImageInfoSave.Drivers")("Preparing.Message")
        msg(1) = LocalizationService.ForSection("ImageInfoSave.Drivers")("Basic.Ready.Message") & LocalizationService.ForSection("ImageInfoSave.Drivers")("May.Take.Long.Message") & CrLf & CrLf & LocalizationService.ForSection("ImageInfoSave.Drivers")("Prompt.Label")
        msg(2) = LocalizationService.ForSection("ImageInfoSave.Drivers")("DriverInfo.Message")
        msg(3) = LocalizationService.ForSection("ImageInfoSave.GetDriverInfo")("BgProcessDetect.Message") & LocalizationService.ForSection("ImageInfoSave.Drivers")("Setting.Applied.Task.Message") & CrLf & CrLf & LocalizationService.ForSection("ImageInfoSave.Drivers")("Get.Message")
        Contents.Append(GetHeader(LocalizationService.ForSection("ImageInfoSave.Report")("DriverInfo.Label"), HeaderSize.Header2) & CrLf &
                    GetListItems(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("ImageFile.Get.Label") & " " & If(SourceImage <> "" And Not OnlineMode, Quote & SourceImage & Quote, LocalizationService.ForSection("ImageInfoSave.Report")("Active.Install.Label.Label")),
                                               LocalizationService.ForSection("ImageInfoSave.Report")("Box.Driver.Label") & " " & If(AllDrivers, LocalizationService.ForSection("ImageInfoSave.Report")("WasSaved.Label"), LocalizationService.ForSection("ImageInfoSave.Report")("Saved.Label"))}.ToList()) & CrLf)
        Debug.WriteLine("[GetDriverInformation] Starting task...")
        Try
            Debug.WriteLine("[GetDriverInformation] Starting API...")
            BeginDismApi()
            Debug.WriteLine("[GetDriverInformation] Creating image session...")
            Using sessionLease As DismSessionLease = AcquireSession()
                Dim imgSession As DismSession = sessionLease.Session
                Debug.WriteLine("[GetDriverInformation] Getting basic driver information...")
                ReportChanges(msg(0), 5)
                InstalledDrvInfo = DismApi.GetDrivers(imgSession, GetInboxDrivers)
                Contents.Append(GetParagraph(LocalizationService.ForSection("ImageInfoSave.Report")("InfoSummary.Label") & " " & InstalledDrvInfo.Count & " " & LocalizationService.ForSection("ImageInfoSave.Report")("DriverS.Label"), ParagraphStyle.Bold) & CrLf)
                msg(0) = LocalizationService.ForSection("ImageInfoSave.Drivers")("DriversObtained.Message")
                ReportChanges(msg(0), 10)
                If GetEverything Then
                    Contents.Append(CrLf & GetTableHeader(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("PublishedName.Label"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("Original.File.Name.Label"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("ProviderName.Label"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("ClassName.Label"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("ClassDescription"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("ClassGUID.Label"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("Catalog.File.Path.Label"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("Part.Windows.Label"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("Critical.Boot.Process.Label"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("Version.Column"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("Date.Label"),
                                                                    LocalizationService.ForSection("ImageInfoSave.Report")("SignatureStatus.Label")}.ToList()))
                    Debug.WriteLine("[GetDriverInformation] Getting complete driver information...")
                    For Each driver As DismDriverPackage In InstalledDrvInfo
                        msg(0) = LocalizationService.ForSection("ImageInfoSave.Drivers").Format("Get.Driver.Message", InstalledDrvInfo.IndexOf(driver) + 1, InstalledDrvInfo.Count)
                        ReportChanges(msg(0), (InstalledDrvInfo.IndexOf(driver) / InstalledDrvInfo.Count) * 100)
                        Dim signer As String = DriverSignerViewer.GetSignerInfo(driver.OriginalFileName)
                        Dim reportedDriver As New ImageDriverEX(driver.PublishedName, driver.OriginalFileName, driver.InBox, driver.ClassName, driver.ProviderName, driver.Date.ToString(), driver.Version) With {
                            .DriverClassDescription = driver.ClassDescription,
                            .DriverClassGuid = driver.ClassGuid,
                            .DriverCatalogFile = driver.CatalogFile,
                            .DriverBootCritical = driver.BootCritical,
                            .DriverSignature = driver.DriverSignature
                        }
                        ReportedInformation.DriverList.Add(reportedDriver)
                        Contents.Append(GetTableRow(New String() {CodeBlockChar & driver.PublishedName & CodeBlockChar,
                                                              Path.GetFileName(driver.OriginalFileName) & " (" & Path.GetDirectoryName(driver.OriginalFileName) & ")",
                                                              driver.ProviderName,
                                                              driver.ClassName,
                                                              driver.ClassDescription,
                                                              driver.ClassGuid,
                                                              driver.CatalogFile,
                                                              If(driver.InBox, LocalizationService.ForSection("ImageInfoSave.Report")("Yes.Button"), LocalizationService.ForSection("ImageInfoSave.Report")("No.Button")),
                                                              If(driver.BootCritical, LocalizationService.ForSection("ImageInfoSave.Report")("Yes.Button"), LocalizationService.ForSection("ImageInfoSave.Report")("No.Button")),
                                                              driver.Version.ToString(),
                                                              driver.Date,
                                                              Casters.CastSignatureStatus(driver.DriverSignature) & If(Not (signer Is Nothing OrElse signer = ""), " by " & signer, "")}.ToList()))
                    Next
                    Contents.Append(CrLf & GetParagraph(LocalizationService.ForSection("ImageInfoSave.Report")("DriverInfo.Ready.Label")) & CrLf)
                Else
                    msg(0) = LocalizationService.ForSection("ImageInfoSave.Drivers")("SaveDrivers.Message")
                    ReportChanges(msg(0), 50)
                    Contents.Append(GetTableHeader(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("PublishedName.Label"),
                                                             LocalizationService.ForSection("ImageInfoSave.Report")("Original.File.Name.Label"),
                                                             LocalizationService.ForSection("ImageInfoSave.Report")("Part.Windows.Label"),
                                                             LocalizationService.ForSection("ImageInfoSave.Report")("ClassName.Label"),
                                                             LocalizationService.ForSection("ImageInfoSave.Report")("ProviderName.Label"),
                                                             LocalizationService.ForSection("ImageInfoSave.Report")("Date.Label"),
                                                             LocalizationService.ForSection("ImageInfoSave.Report")("Version.Column")}.ToList()))
                    For Each installedDriver As DismDriverPackage In InstalledDrvInfo
                        ReportedInformation.DriverList.Add(New ImageDriverEX(installedDriver.PublishedName, installedDriver.OriginalFileName, installedDriver.InBox, installedDriver.ClassName, installedDriver.ProviderName, installedDriver.Date.ToString(), installedDriver.Version))
                        Contents.Append(GetTableRow(New String() {CodeBlockChar & installedDriver.PublishedName & CodeBlockChar,
                                                              Path.GetFileName(installedDriver.OriginalFileName) & " (" & Path.GetDirectoryName(installedDriver.OriginalFileName) & ")",
                                                              If(installedDriver.InBox, LocalizationService.ForSection("ImageInfoSave.Report")("Yes.Button"), LocalizationService.ForSection("ImageInfoSave.Report")("No.Button")),
                                                              installedDriver.ClassName,
                                                              installedDriver.ProviderName,
                                                              installedDriver.Date,
                                                              installedDriver.Version.ToString()}.ToList()))
                    Next
                    Contents.Append(CrLf & GetParagraph(LocalizationService.ForSection("ImageInfoSave.Report")("DriverInfo.Missing.Label")) & CrLf)
                End If
            End Using
        Catch ex As Exception
            Debug.WriteLine("[GetDriverInformation] An error occurred while getting driver information: " & ex.ToString() & " - " & ex.Message)
            WriteExceptionInfo(ex)
        Finally
            EndDismApi()
        End Try
    End Sub

    Private Sub GetDriverFileInformation()
        Dim msg As String = ""
        msg = LocalizationService.ForSection("ImgInfo.DriverFiles")("Preparing.Message")
        Contents.Append(GetHeader(LocalizationService.ForSection("ImageInfoSave.Report")("DriverPackage.Label"), HeaderSize.Header2) & CrLf & CrLf &
                    GetListItems(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("ImageFile.Get.Label") & If(SourceImage <> "" And Not OnlineMode, Quote & SourceImage & Quote, LocalizationService.ForSection("ImageInfoSave.Report")("Active.Install.Label.Label"))}.ToList()) & CrLf)
        Debug.WriteLine("[GetDriverFileInformation] Starting task...")
        Try
            Debug.WriteLine("[GetDriverFileInformation] Starting API...")
            BeginDismApi()
            Debug.WriteLine("[GetDriverFileInformation] Creating image session...")
            ReportChanges(msg, 0)
            Using sessionLease As DismSessionLease = AcquireSession()
                Dim imgSession As DismSession = sessionLease.Session
                Contents.Append(GetHeader("Information summary for " & DriverPkgs.Count & " driver package(s):", HeaderSize.Header3) & CrLf)
                Dim driverFileLocalizer As SectionLocalizer = LocalizationService.ForSection("ImgInfo.DriverFiles")
                For drvPkgIndex As Integer = 0 To DriverPkgs.Count - 1
                    Dim drvPkg As String = DriverPkgs(drvPkgIndex)
                    msg = driverFileLocalizer.Format("Loading.Driver.Message", drvPkgIndex + 1, DriverPkgs.Count)
                    ReportChanges(msg, (drvPkgIndex / DriverPkgs.Count) * 100)
                    If File.Exists(drvPkg) Then
                        Dim reportedDriverFile As New ImageDriverFile(drvPkg)
                        ReportedInformation.DriverFileList.Add(reportedDriverFile)
                        Try
                            Contents.Append(GetHeader("Driver package " & drvPkgIndex + 1 & " of " & DriverPkgs.Count & " (" & Path.GetFileName(drvPkg) & ")", HeaderSize.Header4) & CrLf)
                            Dim drvInfoCollection As DismDriverCollection = DismApi.GetDriverInfo(imgSession, drvPkg)
                            reportedDriverFile.HardwareTargets = drvInfoCollection.Distinct().ToList()
                            Dim hwCount As Integer = reportedDriverFile.HardwareTargets.Count
                            If hwCount > 0 Then
                                Contents.Append(GetParagraph("Information summary for " & hwCount & " hardware target(s):", ParagraphStyle.Bold) & CrLf &
                                    GetTableHeader(New String() {"Hardware description",
                                                                 "Hardware ID",
                                                                 "Compatible IDs",
                                                                 "Exclude IDs",
                                                                 "Hardware manufacturer",
                                                                 "Architecture",
                                                                 "Service"}.ToList()))
                                For hwIndex As Integer = 0 To hwCount - 1
                                    Dim hwTarget As DismDriver = reportedDriverFile.HardwareTargets(hwIndex)
                                    ' Driver files can declare thousands of hardware targets. Move the progress bar within this
                                    ' driver file's share of the total, so it doesn't look stuck on large files
                                    ReportChanges(driverFileLocalizer.Format("Loading.HardwareTarget.Message", drvPkgIndex + 1, DriverPkgs.Count, hwIndex + 1, hwCount),
                                                  ((drvPkgIndex + ((hwIndex + 1) / hwCount)) / DriverPkgs.Count) * 100)
                                    Contents.Append(GetTableRow(New String() {hwTarget.HardwareDescription,
                                                                          String.Format("{0} ({1})", hwTarget.HardwareId, MarkdownHelper.GetLink(SearchEngineHelper.GetSearchQueryUri(hwTarget.HardwareId), "Look up")),
                                                                          If(hwTarget.CompatibleIds = "", "None declared by the manufacturer", hwTarget.CompatibleIds),
                                                                          If(hwTarget.ExcludeIds = "", "None declared by the manufacturer", hwTarget.ExcludeIds),
                                                                          hwTarget.ManufacturerName,
                                                                          Casters.CastDismArchitecture(hwTarget.Architecture),
                                                                          hwTarget.ServerName}.ToList()))
                                Next
                                Contents.Append(CrLf)
                            Else
                                Contents.Append(GetParagraph("This file contains no hardware targets. It could be invalid.", ParagraphStyle.Bold) & CrLf)
                            End If
                        Catch ex As Exception
                            Contents.Append(GetParagraph("This driver file could not be processed."))
                        End Try
                    End If
                Next
            End Using
        Catch ex As Exception
            Debug.WriteLine("[GetDriverFileInformation] An error occurred while getting driver information: " & ex.ToString() & " - " & ex.Message)
            WriteExceptionInfo(ex)
        Finally
            EndDismApi()
        End Try
    End Sub

    Private Sub GetWinPEConfiguration()
        Dim msg As String = ""
        msg = LocalizationService.ForSection("ImageInfoSave.WinPE")("Prepare.Message")
        Contents.Append(GetHeader(LocalizationService.ForSection("ImageInfoSave.Report")("Windows.Label"), HeaderSize.Header2) & CrLf & CrLf)
        If Not ImageToGetInfoFrom.ImageEditionId.Equals("WindowsPE", StringComparison.OrdinalIgnoreCase) Then
            Contents.Append(GetParagraph(LocalizationService.ForSection("ImageInfoSave.Report")("UnsupportedWin.Message"), ParagraphStyle.Bold) & CrLf)
            Exit Sub
        Else
            Contents.Append(GetListItems(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("ImageFile.Get.Label") & " " & If(SourceImage <> "" And Not OnlineMode, Quote & SourceImage & Quote, LocalizationService.ForSection("ImageInfoSave.Report")("Active.Install.Label.Label"))}.ToList()) & CrLf)
            Debug.WriteLine("[GetWinPEConfiguration] Starting task...")
            Debug.WriteLine("[GetWinPEConfiguration] Detecting target path...")
            ReportChanges(msg, 0)
            Dim softwareHiveLoaded As Boolean = False,
                systemHiveLoaded As Boolean = False
            Try
                softwareHiveLoaded = RegistryHelper.LoadRegistryHive(Path.Combine(ImgMountDir, "Windows", "system32", "config", "SOFTWARE"), "HKLM\PE_SOFT") = 0
                If Not softwareHiveLoaded Then
                    Contents.Append(GetListItems(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("Target.Path.Get.Label")}.ToList()) & CrLf)
                End If
                systemHiveLoaded = RegistryHelper.LoadRegistryHive(Path.Combine(ImgMountDir, "Windows", "system32", "config", "SYSTEM"), "HKLM\PE_SYS") = 0
                If Not systemHiveLoaded Then
                    Contents.Append(GetListItems(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("ScratchSpace.Get.Value.Label")}.ToList()) & CrLf & CrLf)
                    Exit Sub
                End If
                msg = LocalizationService.ForSection("ImageInfoSave.WinPE")("Get.Target.Message")
                ReportChanges(msg, 50)
                ' Get target path first. Keys are closed before the hives are unloaded: an open key keeps its hive loaded
                Using regKey As RegistryKey = Registry.LocalMachine.OpenSubKey("PE_SOFT\Microsoft\Windows NT\CurrentVersion\WinPE", False)
                    Contents.Append(GetListItems(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("TargetPath.Label") & regKey.GetValue("InstRoot", LocalizationService.ForSection("ImageInfoSave.Report")("GetValue.Label")).ToString()}.ToList()) & CrLf)
                End Using
                msg = LocalizationService.ForSection("ImageInfoSave.WinPE")("Get.Scratch.Message")
                ReportChanges(msg, 75)
                Using regKey As RegistryKey = Registry.LocalMachine.OpenSubKey("PE_SYS\ControlSet001\Services\FBWF", False)
                    Dim scSize As String = regKey.GetValue("WinPECacheThreshold", "").ToString()
                    Contents.Append(GetListItems(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("ScratchSpace.Label") & If(Not scSize = "", scSize & " MB", LocalizationService.ForSection("ImageInfoSave.Report")("GetValue.Label"))}.ToList()) & CrLf & CrLf)
                End Using
            Catch ex As Exception
                Debug.WriteLine("[GetWinPEConfiguration] Could not get Windows PE configuration: " & ex.Message)
            Finally
                ' Unload the registry hives that were loaded, even if getting the configuration failed
                If softwareHiveLoaded Then RegistryHelper.UnloadRegistryHive("HKLM\PE_SOFT")
                If systemHiveLoaded Then RegistryHelper.UnloadRegistryHive("HKLM\PE_SYS")
            End Try
        End If
    End Sub

    Private Sub GetDefaultCSServiceInformation()
        Contents.Append(GetHeader(LocalizationService.ForSection("ImageInfoSave.Report")("ServiceInfo.Label"), HeaderSize.Header2) & CrLf &
                    GetListItems(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("ImageFile.Get.Label") & " " & If(SourceImage <> "" And Not OnlineMode, Quote & SourceImage & Quote, LocalizationService.ForSection("ImageInfoSave.Report")("Active.Install.Label.Label"))}.ToList()) & CrLf)
        ReportChanges(LocalizationService.ForSection("ImageInfoSave.Report")("Getting.Service.Label"), 0.0)
        Dim serviceList As List(Of WindowsService) = WindowsServiceHelper.GetServiceList(ImgMountDir, OnlineMode)
        ReportedInformation.ServiceList.AddRange(serviceList)
        If serviceList.Any() Then
            Contents.Append(GetParagraph(LocalizationService.ForSection("ImageInfoSave.Report")("InfoSummary.Label") & " " & serviceList.Count & " " & LocalizationService.ForSection("ImageInfoSave.Report")("Service.Default.Label"), ParagraphStyle.Bold) & CrLf &
                GetTableHeader({LocalizationService.ForSection("ImageInfoSave.Report")("ServiceName.Label"), LocalizationService.ForSection("ImageInfoSave.Report")("DisplayName.Column"), LocalizationService.ForSection("ImageInfoSave.Report")("Description"), LocalizationService.ForSection("ImageInfoSave.Report")("StartType.Label"), LocalizationService.ForSection("ImageInfoSave.Report")("ServiceType.Label"), LocalizationService.ForSection("ImageInfoSave.Report")("Web.Label")}.ToList()))
            ' Do the service listing overview first; then do a loop again for each service.
            Dim serviceIndex As Integer = 0
            For Each service In serviceList
                ReportChanges(String.Format(LocalizationService.ForSection("ImageInfoSave.Report")("Overview.Svc.Label"), serviceIndex + 1, serviceList.Count),
                              (serviceIndex / serviceList.Count) * 100)
                serviceIndex += 1
                Contents.Append(GetTableRow({service.Name, service.DisplayName, service.Description, service.StartTypeToString(), service.TypeToString(),
                                         MarkdownHelper.GetLink(SearchEngineHelper.GetSearchQueryUri(String.Format("microsoft windows {0}{1}{0}", Quote, service.Name)),
                                                                LocalizationService.ForSection("ImageInfoSave.Report")("Look.Item.Online.Label"))}.ToList()))
            Next
            Contents.Append(CrLf)

            ' Build the dependency lookups once. Looking dependencies and dependents up by scanning the whole service list
            ' for every service is quadratic, and it lowercased every dependency name on every pass.
            Dim servicesByName As New Dictionary(Of String, List(Of WindowsService))(StringComparer.OrdinalIgnoreCase)
            Dim dependentsByName As New Dictionary(Of String, List(Of WindowsService))(StringComparer.OrdinalIgnoreCase)
            For Each srv In serviceList
                Dim sameName As List(Of WindowsService) = Nothing
                If Not servicesByName.TryGetValue(srv.Name, sameName) Then
                    sameName = New List(Of WindowsService)()
                    servicesByName.Add(srv.Name, sameName)
                End If
                sameName.Add(srv)
                If srv.Dependencies Is Nothing Then Continue For
                For Each dependencyName In srv.Dependencies.Distinct(StringComparer.OrdinalIgnoreCase)
                    Dim dependents As List(Of WindowsService) = Nothing
                    If Not dependentsByName.TryGetValue(dependencyName, dependents) Then
                        dependents = New List(Of WindowsService)()
                        dependentsByName.Add(dependencyName, dependents)
                    End If
                    dependents.Add(srv)
                Next
            Next

            serviceIndex = 0
            For Each service In serviceList
                ReportChanges(String.Format(LocalizationService.ForSection("ImageInfoSave.Report")("Detailed.Svc.Label"), serviceIndex + 1, serviceList.Count),
                              (serviceIndex / serviceList.Count) * 100)
                serviceIndex += 1

                Dim serviceDependencies As New List(Of WindowsService)()
                If service.Dependencies IsNot Nothing Then
                    For Each dependencyName In service.Dependencies.Distinct(StringComparer.OrdinalIgnoreCase)
                        Dim matches As List(Of WindowsService) = Nothing
                        If servicesByName.TryGetValue(dependencyName, matches) Then serviceDependencies.AddRange(matches)
                    Next
                End If
                Dim serviceDependents As List(Of WindowsService) = Nothing
                If Not dependentsByName.TryGetValue(service.Name, serviceDependents) Then serviceDependents = New List(Of WindowsService)()

                Dim peruserServiceStatus As String = ""
                If {80, 96}.Contains(service.Type) Then
                    peruserServiceStatus = If(service.UserServiceFlags = Integer.MinValue, "Undefined", service.UserServiceFlags)
                Else
                    peruserServiceStatus = LocalizationService.ForSection("ImageInfoSave.Report")("Per.User.Service.Label")
                End If

                Contents.Append(GetHeader(String.Format("Service: {0}", service.Name), HeaderSize.Header4) & CrLf &
                    GetListItems({String.Format("Service Display Name: {0}", service.DisplayName),
                                  String.Format("Service Description: {0}", service.Description),
                                  String.Format("Image Path: {0}", service.ImagePath),
                                  String.Format("Object Name: {0}", service.ObjectName),
                                  String.Format("Start Type: {0}", service.StartTypeToString()),
                                  String.Format("Delayed Start? {0}", If(service.StartType = WindowsService.ServiceStartType.Automatic AndAlso service.DelayedStart, "Yes", "No")),
                                  String.Format("Service Type: {0}", service.TypeToString()),
                                  String.Format("Per-user Service Flags: {0}", peruserServiceStatus),
                                  String.Format("Group: {0}", service.Group)}.ToList()) & CrLf &
                          GetParagraph("Windows NT&trade; privileges:", ParagraphStyle.Italic) & CrLf &
                          GetTableHeader({"Privilege Name", "Privilege Display Name", "Privilege Description"}.ToList()) &
                          String.Join("", service.RequiredPrivileges.Select(Function(privilege) GetTableRow({privilege.ConstantNameText, privilege.ConstantUserRight, privilege.ConstantDescription}.ToList()))) & CrLf &
                          GetParagraph("Error Control:", ParagraphStyle.Italic) & CrLf &
                          GetListItems({String.Format("On service error: {0}", service.ErrorControlToString()),
                                        String.Format("Failure action on first error: {0}", service.FailureActionToString(service.FailureActions.FirstFailure)),
                                        String.Format("Failure action on second error: {0}", service.FailureActionToString(service.FailureActions.SecondFailure)),
                                        String.Format("Failure action on subsequent errors: {0}", service.FailureActionToString(service.FailureActions.SubsequentFailure)),
                                        String.Format("Reset error count after the following minutes: {0} minute(s)", service.FailureActions.ResetDelayInSeconds / 60),
                                        String.Format("Restart service after the following minutes: {0} minute(s) ({1} seconds) after first failure, {2} minute(s) ({3} seconds) after second failure, {4} minute(s) ({5} seconds) after subsequent failures",
                                                      Math.Round((service.FailureActions.FirstDelayInMillis / 60000), 2),
                                                      Math.Round((service.FailureActions.FirstDelayInMillis / 1000), 2),
                                                      Math.Round((service.FailureActions.SecondDelayInMillis / 60000), 2),
                                                      Math.Round((service.FailureActions.SecondDelayInMillis / 1000), 2),
                                                      Math.Round((service.FailureActions.SubsequentDelaysInMillis / 60000), 2),
                                                      Math.Round((service.FailureActions.SubsequentDelaysInMillis / 1000), 2))}.ToList()) & CrLf &
                          GetParagraph("Dependencies:", ParagraphStyle.Italic) & CrLf &
                          GetTableHeader({"Name", "Display Name", "Type"}.ToList()) &
                          String.Join("", serviceDependencies.OrderBy(Function(srv) srv.DisplayName).Select(Function(srv) GetTableRow({srv.Name, srv.DisplayName, srv.TypeToString()}.ToList()))) & CrLf &
                          GetParagraph("Dependents:", ParagraphStyle.Italic) & CrLf &
                          GetTableHeader({"Name", "Display Name", "Type"}.ToList()) &
                          String.Join("", serviceDependents.OrderBy(Function(srv) srv.DisplayName).Select(Function(srv) GetTableRow({srv.Name, srv.DisplayName, srv.TypeToString()}.ToList()))) & CrLf &
                          GetParagraph("Safe Mode Parameters:", ParagraphStyle.Italic) & CrLf &
                          GetListItems({String.Format("On Safe Mode and Safe Mode with Command Prompt: {0}", If(service.SafeModeOptions.AvailableInMinimalSafeBoot, "This service is available", "This service is not available")),
                                        String.Format("On Safe Mode and Safe Mode with Networking: {0}", If(service.SafeModeOptions.AvailableInNetworkSafeBoot, "This service is available", "This service is not available"))}.ToList()) & CrLf)
            Next
        Else
            Contents.Append(GetParagraph(LocalizationService.ForSection("ImageInfoSave.Report")("ServicesFound.Label"), ParagraphStyle.Bold) & CrLf)
        End If
    End Sub

    Private Async Sub ImgInfoSaveDlg_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not InfoSaveResults.IsDisposed Then
            ' Closing a report disposes the default instance of this dialog, which is the one being loaded now
            InfoSaveResults.ClosedByInfoSaver = True
            InfoSaveResults.Close()
            InfoSaveResults.Dispose()
        End If
        OSVer = Environment.OSVersion.Version
        LastTaskbarPercentage = -1
        BackColor = CurrentTheme.SectionBackgroundColor
        ForeColor = CurrentTheme.ForegroundColor
        Dim handle As IntPtr = WindowHelper.GetWindowHandle(Me)
        WindowHelper.DisableCloseCapability(handle)
        WindowHelper.ToggleDarkTitleBar(handle, CurrentTheme.IsDark)
        ThemeHelper.UpdateLinkLabelColors(Me, Color.DodgerBlue, CurrentTheme.AccentColors(0))
        Height = WindowHelper.ScaleLogical(200)     ' tweak the height manually because Windows ain't doin' it!
        ProgressBar1.Width = WindowHelper.ScaleLogical(637)
        Visible = True
        Text = LocalizationService.ForSection("ImageInfoSave")("Saving.Image.Button")
        Label1.Text = LocalizationService.ForSection("ImageInfoSave")("Wait.Message")
        Label2.Text = LocalizationService.ForSection("ImageInfoSave")("Wait.Label")
        If MainForm.ImgBW.IsBusy Then
            Dim msg As String = ""
            msg = LocalizationService.ForSection("ImageInfoSave")("Wait.Background.Message")
            ThemedMessageBox.MsgBox(msg, vbOKOnly + vbInformation, Text)
            Label2.Text = LocalizationService.ForSection("ImageInfoSave")("Waiting.Bg.Procs.Item")
            TaskbarHelper.SetIndicatorState(0, System.Windows.Shell.TaskbarItemProgressState.Indeterminate, MainForm.Handle)
            While MainForm.ImgBW.IsBusy
                Await Task.Delay(500)
            End While
        End If

        ' Stop the mounted image detector, as it makes the program crash when performing DISM API operations
        MainForm.StopMountedImageDetector()

        ' Close the image registry control panel before continuing. Operations with the DISM API open the image registry hives, something
        ' the control panel already loads. This causes the program to freeze for around a minute and then create a report with an
        ' exception thrown
        If RegistryControlPanel.Visible Then
            RegistryControlPanel.Close()
            If RegistryControlPanel.Visible Then
                Close()
                Exit Sub
            End If
        End If

        ' Create the target if it doesn't exist
        If Not File.Exists(SaveTarget) Then
            Try
                File.WriteAllText(SaveTarget, String.Empty)
            Catch ex As Exception
                Dim msg As String() = New String(1) {"", ""}
                msg(0) = LocalizationService.ForSection("ImageInfoSave")("Create.Target.Reason.Message")
                msg(1) = LocalizationService.ForSection("ImageInfoSave")("OperationFailed.Message")
                ThemedMessageBox.MsgBox(msg(0) & ex.ToString() & ": " & ex.Message, vbOKOnly + vbCritical, msg(1))
                Exit Sub
            End Try
        End If

        ReportedInformation = New ObtainedImageInformation() With {
            .InformationSnapshotTime = Date.Now,
            .Mode = If(OnlineMode, ImageInformationMode.OnlineInstallation, If(OfflineMode, ImageInformationMode.OfflineInstallation, ImageInformationMode.WindowsImage))
        }

        ' Set the beginning of the contents
        Contents.Clear()
        Contents.Append(GetHeader(LocalizationService.ForSection("ImageInfoSave.Report")("DISM.Tools.Image.Title"), HeaderSize.Header1) &
                   GetParagraph(LocalizationService.ForSection("ImageInfoSave.Report")("Automatically.Message") & CrLf & CrLf &
                                LocalizationService.ForSection("ImageInfoSave.Report")("Report.Contains.Message") & CrLf & CrLf &
                                LocalizationService.ForSection("ImageInfoSave.Report")("Process.Primarily.Message") & " " & Quote & Environment.GetFolderPath(Environment.SpecialFolder.Windows) & "\logs\DISM\DISM.log" & Quote & CrLf, ParagraphStyle.Normal) & CrLf &
                   GetHeader(LocalizationService.ForSection("ImageInfoSave.Report")("TaskDetails.Label"), HeaderSize.Header2) & CrLf &
                   GetListItems(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("ProcessesStarted.Label") & " " & Date.Now,
                                              LocalizationService.ForSection("ImageInfoSave.Report")("Report.File.Target.Label") & " " & Quote & SaveTarget & Quote}.ToList()))

        If OfflineMode Then SourceImage = ImgMountDir
        ReportedInformation.InformationSourcePath = If(OnlineMode, Environment.GetFolderPath(Environment.SpecialFolder.Windows), SourceImage)

        ' Disable logger to avoid degraded performance
        DynaLog.DisableLogging()

        Dim TaskMessages As New List(Of String),
            TaskTitles As New List(Of String)

        TaskTitles.AddRange({LocalizationService.ForSection("ImageInfoSave")("PackageInfo.Label"), LocalizationService.ForSection("ImageInfoSave")("FeatureInfo.Label"), LocalizationService.ForSection("ImageInfoSave")("AppX.Package.Label"), LocalizationService.ForSection("ImageInfoSave")("CapabilityInfo.Label"), LocalizationService.ForSection("ImageInfoSave")("DriverInfo.Label")})
        TaskMessages.AddRange({LocalizationService.ForSection("ImageInfoSave")("Desea.Obtener.Message"),
                               LocalizationService.ForSection("ImageInfoSave")("Statement3.Message"),
                               LocalizationService.ForSection("ImageInfoSave")("Statement4.Message"),
                               LocalizationService.ForSection("ImageInfoSave")("Statement5.Message"),
                               LocalizationService.ForSection("ImageInfoSave")("Statement6.Message")})

        Dim GetEveryPackage As Boolean = True,
            GetEveryFeature As Boolean = True,
            GetEveryAppxPackage As Boolean = True,
            GetEveryCapability As Boolean = True,
            GetEveryDriver As Boolean = True
        Select Case SaveTask
            Case 0
                If Not SkipQuestions Or Not AutoCompleteInfo(0) Then
                    If DoNotAskOnNonComplete Then
                        GetEveryPackage = False
                    Else
                        GetEveryPackage = ThemedMessageBox.Show(TaskMessages(0), TaskTitles(0), MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes
                    End If
                End If
                If Not SkipQuestions Or Not AutoCompleteInfo(1) Then
                    If DoNotAskOnNonComplete Then
                        GetEveryFeature = False
                    Else
                        GetEveryFeature = ThemedMessageBox.Show(TaskMessages(1), TaskTitles(1), MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes
                    End If
                End If
                If Environment.OSVersion.Version.Major = 10 AndAlso (Not SkipQuestions Or Not AutoCompleteInfo(2)) Then
                    If DoNotAskOnNonComplete Then
                        GetEveryAppxPackage = False
                    Else
                        GetEveryAppxPackage = ThemedMessageBox.Show(TaskMessages(2), TaskTitles(2), MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes
                    End If
                End If
                If Not SkipQuestions Or Not AutoCompleteInfo(3) Then
                    If DoNotAskOnNonComplete Then
                        GetEveryCapability = False
                    Else
                        GetEveryCapability = ThemedMessageBox.Show(TaskMessages(3), TaskTitles(3), MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes
                    End If
                End If
                If Not SkipQuestions Or Not AutoCompleteInfo(4) Then
                    If DoNotAskOnNonComplete Then
                        GetEveryDriver = False
                    Else
                        GetEveryDriver = ThemedMessageBox.Show(TaskMessages(4), TaskTitles(4), MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes
                    End If
                End If
            Case 2
                If Not SkipQuestions Or Not AutoCompleteInfo(0) Then
                    If DoNotAskOnNonComplete Then
                        GetEveryPackage = False
                    Else
                        GetEveryPackage = ThemedMessageBox.Show(TaskMessages(0), TaskTitles(0), MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes
                    End If
                End If
            Case 4
                If Not SkipQuestions Or Not AutoCompleteInfo(1) Then
                    If DoNotAskOnNonComplete Then
                        GetEveryFeature = False
                    Else
                        GetEveryFeature = ThemedMessageBox.Show(TaskMessages(1), TaskTitles(1), MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes
                    End If
                End If
            Case 5
                If Environment.OSVersion.Version.Major = 10 AndAlso (Not SkipQuestions Or Not AutoCompleteInfo(2)) Then
                    If DoNotAskOnNonComplete Then
                        GetEveryAppxPackage = False
                    Else
                        GetEveryAppxPackage = ThemedMessageBox.Show(TaskMessages(2), TaskTitles(2), MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes
                    End If
                End If
            Case 6
                If Not SkipQuestions Or Not AutoCompleteInfo(3) Then
                    If DoNotAskOnNonComplete Then
                        GetEveryCapability = False
                    Else
                        GetEveryCapability = ThemedMessageBox.Show(TaskMessages(3), TaskTitles(3), MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes
                    End If
                End If
            Case 7
                If Not SkipQuestions Or Not AutoCompleteInfo(4) Then
                    If DoNotAskOnNonComplete Then
                        GetEveryDriver = False
                    Else
                        GetEveryDriver = ThemedMessageBox.Show(TaskMessages(4), TaskTitles(4), MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes
                    End If
                End If
        End Select

        ReportedInformation.EveryPackageObtained = GetEveryPackage
        ReportedInformation.EveryFeatureObtained = GetEveryFeature
        ReportedInformation.EveryAppxPackageObtained = GetEveryAppxPackage
        ReportedInformation.EveryCapabilityObtained = GetEveryCapability
        ReportedInformation.EveryDriverObtained = GetEveryDriver

        ' Begin performing operations
        IsBusy = True
        Select Case SaveTask
            Case 0
                Contents.Append(GetListItems(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("Tasks.Get.Complete.Label")}.ToList()) & CrLf & CrLf)

                Await Task.Run(Sub()
                                   BeginSharedDismScope()
                                   Try
                                       GetImageInformation()
                                       GetPackageInformation((SkipQuestions And AutoCompleteInfo(0)) OrElse ((Not SkipQuestions Or Not AutoCompleteInfo(0)) And GetEveryPackage))
                                       GetFeatureInformation((SkipQuestions And AutoCompleteInfo(1)) OrElse ((Not SkipQuestions Or Not AutoCompleteInfo(1)) And GetEveryFeature))
                                       GetAppxInformation((SkipQuestions And AutoCompleteInfo(2)) OrElse ((Not SkipQuestions Or Not AutoCompleteInfo(2)) And GetEveryAppxPackage))
                                       GetCapabilityInformation((SkipQuestions And AutoCompleteInfo(3)) OrElse ((Not SkipQuestions Or Not AutoCompleteInfo(3)) And GetEveryCapability))
                                       GetDriverInformation((SkipQuestions And AutoCompleteInfo(4)) OrElse ((Not SkipQuestions Or Not AutoCompleteInfo(4)) And GetEveryDriver), False)
                                   Finally
                                       ' Close the session before the next sections: they load the image's registry hives, which an open
                                       ' DISM session keeps busy
                                       EndSharedDismScope()
                                   End Try
                                   GetWinPEConfiguration()
                                   GetDefaultCSServiceInformation()
                               End Sub)
            Case 1
                Contents.Append(GetListItems(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("Tasks.Get.Image.Label")}.ToList()) & CrLf & CrLf)
                Await Task.Run(Sub()
                                   GetImageInformation()
                               End Sub)
            Case 2
                Contents.Append(GetListItems(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("Tasks.Get.Installed.Label")}.ToList()) & CrLf & CrLf)
                Await Task.Run(Sub()
                                   GetPackageInformation((SkipQuestions And AutoCompleteInfo(0)) OrElse ((Not SkipQuestions Or Not AutoCompleteInfo(0)) And GetEveryPackage))
                               End Sub)
            Case 3
                Contents.Append(GetListItems(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("Tasks.Get.Package.Label")}.ToList()) & CrLf & CrLf)
                Await Task.Run(Sub()
                                   GetPackageFileInformation()
                               End Sub)
            Case 4
                Contents.Append(GetListItems(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("Tasks.Get.Feature.Label")}.ToList()) & CrLf & CrLf)
                Await Task.Run(Sub()
                                   GetFeatureInformation((SkipQuestions And AutoCompleteInfo(1)) OrElse ((Not SkipQuestions Or Not AutoCompleteInfo(1)) And GetEveryFeature))
                               End Sub)
            Case 5
                Contents.Append(GetListItems(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("TaskInstalled.Label")}.ToList()) & CrLf & CrLf)
                Await Task.Run(Sub()
                                   GetAppxInformation((SkipQuestions And AutoCompleteInfo(2)) OrElse ((Not SkipQuestions Or Not AutoCompleteInfo(2)) And GetEveryAppxPackage))
                               End Sub)
            Case 6
                Contents.Append(GetListItems(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("Tasks.Get.Capability.Label")}.ToList()) & CrLf & CrLf)
                Await Task.Run(Sub()
                                   GetCapabilityInformation((SkipQuestions And AutoCompleteInfo(3)) OrElse ((Not SkipQuestions Or Not AutoCompleteInfo(3)) And GetEveryCapability))
                               End Sub)
            Case 7
                Contents.Append(GetListItems(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("Tasks.Get.Driver.Label")}.ToList()) & CrLf & CrLf)

                Dim InboxDriverMessage As String = ""
                InboxDriverMessage = LocalizationService.ForSection("ImageInfoSave")("BgProcessDetect.Message") & LocalizationService.ForSection("ImageInfoSave")("Setting.Applied.Task.Message") & CrLf & CrLf & LocalizationService.ForSection("ImageInfoSave")("Get.Message")

                Dim GetInboxDrivers As Boolean = True
                If Not AllDrivers Then GetInboxDrivers = ThemedMessageBox.Show(InboxDriverMessage, TaskTitles(4), MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes

                Await Task.Run(Sub()
                                   GetDriverInformation((SkipQuestions And AutoCompleteInfo(4)) OrElse ((Not SkipQuestions Or Not AutoCompleteInfo(4)) And GetEveryDriver), GetInboxDrivers)
                               End Sub)
            Case 8
                Contents.Append(GetListItems(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("Tasks.Get.Label.Label")}.ToList()) & CrLf & CrLf)
                Await Task.Run(Sub()
                                   GetDriverFileInformation()
                               End Sub)
            Case 9
                Contents.Append(GetListItems(New String() {LocalizationService.ForSection("ImageInfoSave.Report")("Tasks.Get.Windows.Label")}.ToList()) & CrLf & CrLf)
                Await Task.Run(Sub()
                                   GetWinPEConfiguration()
                               End Sub)
            Case 10
                Contents.Append(GetListItems({LocalizationService.ForSection("ImageInfoSave.Report")("Tasks.Get.Services.Label")}.ToList()) & CrLf & CrLf)
                Await Task.Run(Sub()
                                   GetDefaultCSServiceInformation()
                               End Sub)
        End Select

        ' Put an ending to the contents
        ReportedInformation.InformationEndTime = Now
        Contents.Append(CrLf & CrLf & GetHeader(LocalizationService.ForSection("ImageInfoSave.Report")("WeEnded.Label") & " " & Date.Now & LocalizationService.ForSection("ImageInfoSave.Report")("NiceDay.Label"), HeaderSize.Header2))

        ' Inform user that we are saving the file
        Dim saveMsg As String = ""
        saveMsg = LocalizationService.ForSection("ImageInfoSave")("SavingContents.Message")
        ReportChanges(saveMsg, ProgressBar1.Maximum)
        TaskbarHelper.SetIndicatorState(ProgressBar1.Maximum, System.Windows.Shell.TaskbarItemProgressState.None, MainForm.Handle)

        IsBusy = False

        ' Enable the logger again
        DynaLog.EnableLogging()

        ' Save the file
        If Contents.Length > 0 Then File.WriteAllText(SaveTarget, Contents.ToString(), UTF8)
        Contents.Clear()
        If Debugger.IsAttached Then
            Using reportProcess As Process = Process.Start(SaveTarget)
            End Using
        End If
        InfoSaveResults.FilePath = SaveTarget
        InfoSaveResults.StoredInformation = ReportedInformation
        ' The results form owns the information from now on. Don't keep it alive through this dialog's default instance
        ReportedInformation = New ObtainedImageInformation()
        MainForm.StartMountedImageDetector()
        WindowHelper.EnableCloseCapability(handle)
        Close()
    End Sub

    Private Sub ImgInfoSaveDlg_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If IsBusy Then
            e.Cancel = True
            Exit Sub
        End If
    End Sub
End Class
