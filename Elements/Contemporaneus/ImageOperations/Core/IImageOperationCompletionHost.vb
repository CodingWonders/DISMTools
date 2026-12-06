Imports System.Threading.Tasks

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' What image operations can do with the program after they have run: update the project, refresh the mounted images, and so on
    ''' </summary>
    ''' <remarks>
    ''' The progress panel implements this interface and passes it to ImageOperation.OnCompletedAsync and
    ''' ImageOperation.ExplainFailure. Both are called on the UI thread, after all steps have run. Operations never touch
    ''' MainForm directly: everything they need goes through this interface.
    ''' </remarks>
    Public Interface IImageOperationCompletionHost

        ''' <summary>
        ''' Whether the whole run succeeded. Completion hooks also run for the steps that succeeded in a run that failed or was cancelled
        ''' </summary>
        ReadOnly Property RunSucceeded As Boolean

        ''' <summary>
        ''' Whether a project is loaded
        ''' </summary>
        ReadOnly Property IsProjectLoaded As Boolean

        ''' <summary>
        ''' Whether the active installation is being serviced
        ''' </summary>
        ReadOnly Property IsOnlineManagement As Boolean

        ''' <summary>
        ''' Whether an offline installation is being serviced
        ''' </summary>
        ReadOnly Property IsOfflineManagement As Boolean

        ''' <summary>
        ''' Whether the program gets all the information of the image in the background (RunAllProcs)
        ''' </summary>
        ReadOnly Property RunsAllBackgroundProcesses As Boolean

        ''' <summary>
        ''' The image file of the project
        ''' </summary>
        Property ProjectSourceImage As String

        ''' <summary>
        ''' The index of the image of the project
        ''' </summary>
        Property ProjectImageIndex As Integer

        ''' <summary>
        ''' The mount directory of the project. "N/A" when no image is mounted
        ''' </summary>
        Property ProjectMountDir As String

        ''' <summary>
        ''' Whether the information of the current image must be read again (ReinitializeCurImage)
        ''' </summary>
        Property ReinitializeCurrentImage As Boolean

        ''' <summary>
        ''' Whether the project has unsaved changes
        ''' </summary>
        Property IsModified As Boolean

        ''' <summary>
        ''' Sets what the background processes read next
        ''' </summary>
        ''' <param name="Action">The background process action (bwBackgroundProcessAction): 0 for everything, 1 for packages, 2 for features, 3 for AppX packages, 4 for capabilities, 5 for drivers</param>
        ''' <param name="GetImageInfo">Whether to read the basic information of the image</param>
        ''' <param name="GetAdvancedImageInfo">Whether to read the advanced information of the image</param>
        Sub SetBackgroundProcesses(Action As Integer, GetImageInfo As Boolean, GetAdvancedImageInfo As Boolean)

        ''' <summary>
        ''' Sets what the background processes read next, without changing whether image information is read
        ''' </summary>
        ''' <param name="Action">The background process action (bwBackgroundProcessAction)</param>
        Sub SetBackgroundProcessAction(Action As Integer)

        ''' <summary>
        ''' Updates the project properties shown by the program (UpdateProjProperties)
        ''' </summary>
        ''' <param name="IsMounted">Whether an image is mounted in the project</param>
        ''' <param name="IsReadOnly">Whether the image is mounted with read-only permissions</param>
        Sub UpdateProjectProperties(IsMounted As Boolean, IsReadOnly As Boolean)

        ''' <summary>
        ''' Saves the project (SaveDTProj)
        ''' </summary>
        Sub SaveProject()

        ''' <summary>
        ''' Loads a project (LoadDTProj)
        ''' </summary>
        ''' <param name="ProjectFile">The .dtproj file</param>
        ''' <param name="ProjectName">The name of the project</param>
        Sub LoadProject(ProjectFile As String, ProjectName As String)

        ''' <summary>
        ''' Reads the list of mounted images again
        ''' </summary>
        Function RefreshMountedImagesAsync() As Task

        ''' <summary>
        ''' Forgets the image that was mounted in the project: clears the image of the mount dialog and the pending commit operation
        ''' </summary>
        Sub ResetMountedImageState()

        ''' <summary>
        ''' Appends text to the log view of the progress panel
        ''' </summary>
        Sub AppendLog(Text As String)

        ''' <summary>
        ''' Hides the progress panel, so a dialog can be shown in its place
        ''' </summary>
        Sub HideProgressPanel()

        ''' <summary>
        ''' Shows the dialog that tells the user an image has been converted
        ''' </summary>
        ''' <returns>Whether the user wants to see the converted image in File Explorer</returns>
        Function ShowConversionSuccessDialog() As Boolean

        ''' <summary>
        ''' Restarts the system in 10 seconds
        ''' </summary>
        Sub RestartSystem()

    End Interface

End Namespace
