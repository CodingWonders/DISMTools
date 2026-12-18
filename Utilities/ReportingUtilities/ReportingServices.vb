Imports System.Globalization
Imports System.IO
Imports System.Xml.Serialization
Imports Microsoft.VisualBasic.ControlChars
Imports DISMTools.Elements.Contemporaneus

Namespace Utilities.ReportingUtilities

    ''' <summary>
    ''' Records the image change history of a project: the changes made to its images (shown as "Image changes" in the project tree)
    ''' </summary>
    ''' <remarks>
    ''' The services start when a project is loaded and stop when it is unloaded. Data is stored in the reports folder of the
    ''' project:
    ''' - ImageMap.xml maps every image (image file and index) to a GUID that DISMTools generates, and keeps its details
    ''' - Every image has a folder named after its GUID, with one XML file per change, named after its date and time
    ''' Changes are recorded from the background worker of the progress panel, so all members are thread-safe. Errors are
    ''' logged and never thrown: reporting must never make an image operation fail.
    ''' </remarks>
    Public NotInheritable Class ReportingServices

        ''' <summary>
        ''' The name of the image map file
        ''' </summary>
        Public Const ImageMapFileName As String = "ImageMap.xml"

        ''' <summary>
        ''' The format of the names of change files
        ''' </summary>
        Public Const ChangeFileNameFormat As String = "yyyyMMdd-HHmmss-fff"

        Private Shared ReadOnly SyncRoot As New Object()
        Private Shared _reportsPath As String = ""
        Private Shared _imageMap As ImageMap = Nothing
        Private Shared _changeHistory As ChangeHistoryReader = Nothing

        Private Sub New()
        End Sub

        ''' <summary>
        ''' Gets a reader that queries the image change history of the loaded project
        ''' </summary>
        ''' <returns>The reader, or Nothing when the services are not running</returns>
        ''' <remarks>The same reader is returned until the project is unloaded, so the changes it has read are not read again</remarks>
        Public Shared Function GetChangeHistory() As ChangeHistoryReader
            SyncLock SyncRoot
                If _imageMap Is Nothing OrElse _reportsPath = "" Then Return Nothing
                If _changeHistory Is Nothing OrElse Not String.Equals(_changeHistory.ReportsPath, _reportsPath, StringComparison.OrdinalIgnoreCase) Then
                    _changeHistory = New ChangeHistoryReader(_reportsPath)
                End If
                Return _changeHistory
            End SyncLock
        End Function

        ''' <summary>
        ''' Determines whether the reporting services are running (a project is loaded)
        ''' </summary>
        Public Shared ReadOnly Property IsRunning As Boolean
            Get
                SyncLock SyncRoot
                    Return _imageMap IsNot Nothing
                End SyncLock
            End Get
        End Property

        ''' <summary>
        ''' The reports folder of the loaded project. Empty when the services are not running
        ''' </summary>
        Public Shared ReadOnly Property ReportsPath As String
            Get
                SyncLock SyncRoot
                    Return _reportsPath
                End SyncLock
            End Get
        End Property

#Region "Lifecycle"

        ''' <summary>
        ''' Starts the reporting services for a project. Creates the reports folder and the image map when they do not exist
        ''' </summary>
        ''' <param name="ProjectPath">The folder of the project</param>
        Public Shared Sub Start(ProjectPath As String)
            SyncLock SyncRoot
                Try
                    DynaLog.LogMessage("Starting reporting services for project " & Quote & ProjectPath & Quote & "...")
                    Dim reportsFolder As String = Path.Combine(ProjectPath, "reports")
                    If Not Directory.Exists(reportsFolder) Then Directory.CreateDirectory(reportsFolder)
                    _reportsPath = reportsFolder
                    _imageMap = LoadImageMap(Path.Combine(reportsFolder, ImageMapFileName))
                    DynaLog.LogMessage("Reporting services have started. Images in the image map: " & _imageMap.Images.Count)
                Catch ex As Exception
                    DynaLog.LogMessage("Could not start reporting services. Error message: " & ex.Message)
                    _reportsPath = ""
                    _imageMap = Nothing
                End Try
            End SyncLock
        End Sub

        ''' <summary>
        ''' Stops the reporting services
        ''' </summary>
        Public Shared Sub [Stop]()
            SyncLock SyncRoot
                If _imageMap IsNot Nothing Then DynaLog.LogMessage("Stopping reporting services...")
                _reportsPath = ""
                _imageMap = Nothing
                _changeHistory = Nothing
            End SyncLock
        End Sub

#End Region

#Region "Image map"

        Private Shared Function LoadImageMap(MapFile As String) As ImageMap
            If File.Exists(MapFile) Then
                Try
                    Dim deserializer As New XmlSerializer(GetType(ImageMap))
                    Using fs As New FileStream(MapFile, FileMode.Open, FileAccess.Read, FileShare.Read)
                        Dim loadedMap As ImageMap = TryCast(deserializer.Deserialize(fs), ImageMap)
                        If loadedMap IsNot Nothing Then Return loadedMap
                    End Using
                Catch ex As Exception
                    DynaLog.LogMessage("Could not read the image map. A new one will be created, and the current one will be kept as a backup. Error message: " & ex.Message)
                    Try
                        File.Copy(MapFile, MapFile & "." & DateTime.Now.ToString(ChangeFileNameFormat, CultureInfo.InvariantCulture) & ".bak", True)
                    Catch ex2 As Exception
                        DynaLog.LogMessage("Could not back up the image map. Error message: " & ex2.Message)
                    End Try
                End Try
            End If
            Dim newMap As New ImageMap()
            SaveXml(MapFile, newMap)
            Return newMap
        End Function

        ''' <summary>
        ''' Saves the image map. Must be called within SyncLock SyncRoot
        ''' </summary>
        Private Shared Sub SaveImageMap()
            If _imageMap Is Nothing OrElse _reportsPath = "" Then Exit Sub
            SaveXml(Path.Combine(_reportsPath, ImageMapFileName), _imageMap)
        End Sub

        ''' <summary>
        ''' Finds the entry of an image in the image map. Must be called within SyncLock SyncRoot
        ''' </summary>
        Private Shared Function FindEntry(ImageFile As String, Index As Integer) As ImageMapEntry
            If _imageMap Is Nothing Then Return Nothing
            Dim normalizedFile As String = NormalizePath(ImageFile)
            For Each entry As ImageMapEntry In _imageMap.Images
                If entry.Index = Index AndAlso String.Equals(NormalizePath(entry.ImageFile), normalizedFile, StringComparison.OrdinalIgnoreCase) Then Return entry
            Next
            Return Nothing
        End Function

        ''' <summary>
        ''' Finds the entry of an image in the image map, adding it when it does not exist. Must be called within SyncLock SyncRoot
        ''' </summary>
        Private Shared Function FindOrAddEntry(ImageFile As String, Index As Integer) As ImageMapEntry
            Dim entry As ImageMapEntry = FindEntry(ImageFile, Index)
            If entry IsNot Nothing Then Return entry
            entry = New ImageMapEntry()
            entry.Guid = Guid.NewGuid().ToString()
            entry.ImageFile = NormalizePath(ImageFile)
            entry.Index = Index
            entry.Format = Path.GetExtension(ImageFile).TrimStart("."c).ToUpperInvariant()
            entry.FirstSeen = ChangeRecordBuilder.FormatTime(DateTimeOffset.Now)
            entry.LastSeen = entry.FirstSeen
            _imageMap.Images.Add(entry)
            DynaLog.LogMessage("Image " & Quote & ImageFile & Quote & " (index " & Index & ") has been added to the image map with GUID " & entry.Guid)
            Return entry
        End Function

        ''' <summary>
        ''' Determines whether an image file is a real image file and not a placeholder (empty or N/A)
        ''' </summary>
        Public Shared Function IsValidImageFile(ImageFile As String) As Boolean
            Return Not String.IsNullOrWhiteSpace(ImageFile) AndAlso Not ImageFile.Trim().Equals("N/A", StringComparison.OrdinalIgnoreCase)
        End Function

        Private Shared Function NormalizePath(FilePath As String) As String
            If String.IsNullOrEmpty(FilePath) Then Return ""
            Try
                Return Path.GetFullPath(FilePath.Trim())
            Catch ex As Exception
                Return FilePath.Trim()
            End Try
        End Function

        ''' <summary>
        ''' Gets the GUID of an image, adding the image to the image map when it is not there
        ''' </summary>
        ''' <param name="ImageFile">The image file</param>
        ''' <param name="Index">The index of the image</param>
        ''' <returns>The GUID of the image, or Guid.Empty when the services are not running or the image file is not valid</returns>
        Public Shared Function GetOrCreateImageId(ImageFile As String, Index As Integer) As Guid
            If Not IsValidImageFile(ImageFile) Then Return Guid.Empty
            SyncLock SyncRoot
                If _imageMap Is Nothing Then Return Guid.Empty
                Try
                    Dim isNew As Boolean = FindEntry(ImageFile, Index) Is Nothing
                    Dim entry As ImageMapEntry = FindOrAddEntry(ImageFile, Index)
                    If isNew Then SaveImageMap()
                    Return New Guid(entry.Guid)
                Catch ex As Exception
                    DynaLog.LogMessage("Could not get the GUID of the image. Error message: " & ex.Message)
                    Return Guid.Empty
                End Try
            End SyncLock
        End Function

        ''' <summary>
        ''' Adds a mounted image to the image map, or updates its mount information when it is already there. Records no change
        ''' </summary>
        ''' <param name="ImageFile">The image file</param>
        ''' <param name="Index">The index of the image</param>
        ''' <param name="MountDir">The directory the image is mounted to</param>
        ''' <returns>The GUID of the image, or Guid.Empty when the services are not running or the image file is not valid</returns>
        Public Shared Function RegisterImage(ImageFile As String, Index As Integer, MountDir As String) As Guid
            If Not IsValidImageFile(ImageFile) Then Return Guid.Empty
            ' Read the mount point GUID outside the lock: it reads the registry
            Dim mountGuid As Guid = GetMountGuid(MountDir)
            SyncLock SyncRoot
                If _imageMap Is Nothing Then Return Guid.Empty
                Try
                    Dim entry As ImageMapEntry = FindOrAddEntry(ImageFile, Index)
                    If Not String.IsNullOrEmpty(MountDir) Then entry.LastMountDir = MountDir
                    If mountGuid <> Guid.Empty Then entry.LastMountGuid = mountGuid.ToString()
                    entry.LastSeen = ChangeRecordBuilder.FormatTime(DateTimeOffset.Now)
                    SaveImageMap()
                    Return New Guid(entry.Guid)
                Catch ex As Exception
                    DynaLog.LogMessage("Could not register the image in the image map. Error message: " & ex.Message)
                    Return Guid.Empty
                End Try
            End SyncLock
        End Function

        ''' <summary>
        ''' Updates the details of an image in the image map (name, version, edition...), when it is there
        ''' </summary>
        ''' <param name="Image">The image, with its information</param>
        Public Shared Sub UpdateImageDetails(Image As WindowsImage)
            If Image Is Nothing OrElse Not IsValidImageFile(Image.ImageFile) Then Exit Sub
            SyncLock SyncRoot
                If _imageMap Is Nothing Then Exit Sub
                Try
                    Dim entry As ImageMapEntry = FindOrAddEntry(Image.ImageFile, Image.ImageIndex)
                    entry.Name = If(Image.ImageName, "")
                    entry.Description = If(Image.ImageDescription, "")
                    If Image.ImageVersion IsNot Nothing Then entry.Version = Image.ImageVersion.ToString()
                    entry.Architecture = Image.ImageArchitecture.ToString()
                    entry.Edition = If(Image.ImageEditionId, "")
                    If Not String.IsNullOrEmpty(Image.ImageMountDirectory) Then entry.LastMountDir = Image.ImageMountDirectory
                    If Image.ImageMountGuid <> Guid.Empty Then entry.LastMountGuid = Image.ImageMountGuid.ToString()
                    entry.LastSeen = ChangeRecordBuilder.FormatTime(DateTimeOffset.Now)
                    SaveImageMap()
                Catch ex As Exception
                    DynaLog.LogMessage("Could not update the details of the image in the image map. Error message: " & ex.Message)
                End Try
            End SyncLock
        End Sub

        ''' <summary>
        ''' Gets a copy of the entry of an image in the image map
        ''' </summary>
        ''' <returns>A copy of the entry, or Nothing when the image is not in the map</returns>
        Public Shared Function GetImageEntry(ImageFile As String, Index As Integer) As ImageMapEntry
            SyncLock SyncRoot
                Dim entry As ImageMapEntry = FindEntry(ImageFile, Index)
                If entry Is Nothing Then Return Nothing
                Return entry.Clone()
            End SyncLock
        End Function

        ''' <summary>
        ''' Gets all image map entries in an image map
        ''' </summary>
        ''' <returns>A list of all entries in the image map</returns>
        Public Shared Function GetImageEntries() As List(Of ImageMapEntry)
            SyncLock SyncRoot
                Return GetChangeHistory().GetImages()
            End SyncLock
        End Function

        ''' <summary>
        ''' Gets the mount point GUID that Windows has given to the image mounted to a directory
        ''' </summary>
        Private Shared Function GetMountGuid(MountDir As String) As Guid
            If String.IsNullOrEmpty(MountDir) Then Return Guid.Empty
            Try
                Dim mountedImage As New WindowsImage()
                mountedImage.ImageMountDirectory = MountDir
                Return mountedImage.GetImageMountGuid()
            Catch ex As Exception
                Return Guid.Empty
            End Try
        End Function

#End Region

#Region "Changes"

        ''' <summary>
        ''' Records a change in the folder of its image
        ''' </summary>
        ''' <param name="Change">The change. Its image GUID says which folder it goes to</param>
        ''' <returns>The path of the change file, or an empty string when the change could not be recorded</returns>
        Public Shared Function RecordChange(Change As ImageChangeRecord) As String
            If Change Is Nothing OrElse Change.Image Is Nothing OrElse String.IsNullOrEmpty(Change.Image.Guid) Then Return ""
            SyncLock SyncRoot
                If _imageMap Is Nothing Then Return ""
                Try
                    Dim imageFolder As String = Path.Combine(_reportsPath, Change.Image.Guid)
                    If Not Directory.Exists(imageFolder) Then Directory.CreateDirectory(imageFolder)
                    Dim changeTime As DateTimeOffset
                    If Not DateTimeOffset.TryParse(Change.Operation.Ended, CultureInfo.InvariantCulture, DateTimeStyles.None, changeTime) Then changeTime = DateTimeOffset.Now
                    Dim baseName As String = changeTime.ToString(ChangeFileNameFormat, CultureInfo.InvariantCulture)
                    Dim changeFile As String = Path.Combine(imageFolder, baseName & ".xml")
                    Dim suffix As Integer = 1
                    While File.Exists(changeFile)
                        changeFile = Path.Combine(imageFolder, baseName & "-" & suffix & ".xml")
                        suffix += 1
                    End While
                    SaveXml(changeFile, Change)
                    DynaLog.LogMessage("The change has been recorded in " & Quote & changeFile & Quote)
                    Return changeFile
                Catch ex As Exception
                    DynaLog.LogMessage("Could not record the change. Error message: " & ex.Message)
                    Return ""
                End Try
            End SyncLock
        End Function

#End Region

        ''' <summary>
        ''' Serializes an object to an XML file. It is written to a temporary file first, so the file is never left half-written
        ''' </summary>
        Private Shared Sub SaveXml(Of T)(FilePath As String, Value As T)
            Dim tempFile As String = FilePath & ".tmp"
            Dim serializer As New XmlSerializer(GetType(T))
            Using fs As New FileStream(tempFile, FileMode.Create, FileAccess.Write, FileShare.None)
                serializer.Serialize(fs, Value)
            End Using
            If File.Exists(FilePath) Then
                File.Replace(tempFile, FilePath, Nothing)
            Else
                File.Move(tempFile, FilePath)
            End If
        End Sub

    End Class

End Namespace
