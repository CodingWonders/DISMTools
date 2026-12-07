Imports System.Threading.Tasks
Imports Microsoft.Dism
Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Reloads the servicing session of a mounted image with the DISM API (operation 18)
    ''' </summary>
    ''' <remarks>
    ''' Uses the common options MountDir, LogLevel, AutoLogs and LogPath. The DISM API call cannot be interrupted, so this operation does not support cancellation.
    ''' </remarks>
    Public Class RemountImageIO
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
        ''' Whether the image is mounted with read-only permissions. Used to update the project after the remount (Boolean)
        ''' </summary>
        Public Const OptionIsReadOnly As String = "IsReadOnly"

        Public Overrides ReadOnly Property SupportsCancellation As Boolean
            Get
                Return False
            End Get
        End Property

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim mountDir As String = GetOption(Of String)(CommonOptionKeys.MountDir, "")

            DynaLog.LogMessage("Reloading the servicing session of the mounted image...")
            DynaLog.LogMessage("- Mount location of the image file we are interested in reloading: " & Quote & mountDir & Quote)
            DynaLog.LogMessage("This invokes an API call. This process will take some time depending on your system performance and how big the Windows image is.")
            ReportLogAllTasks(UiText("Progress.RemountImage", "RemountingImage.Button"))
            ReportLogCurrTask(UiText("Progress.RemountImage", "ReloadSession.Button"))
            ReportLogActivity(CrLf & LogText("Reloading.Servicing.Session") & CrLf &
                              LogText("Mount.Directory") & mountDir)
            ReportIndeterminate(True)

            Dim result As ImageOperationResult
            Try
                InitializeDismApiWithLogging()
                DynaLog.LogMessage("Remounting image...")
                DismApi.RemountImage(mountDir)
                result = ImageOperationResult.Succeeded()
            Catch ex As DismException
                DynaLog.LogMessage("Could not remount Windows image. Error message: " & ex.Message)
                result = ImageOperationResult.FromExitCode(ex.ErrorCode)
                result.Exception = ex
            Finally
                ShutdownDismApi()
                ReportIndeterminate(False)
            End Try

            ReportProgress(50, 100)
            ReportLogCurrTask(UiText("Progress.RemountImage", "Gathering.Error.Level.Item"))
            ReportLogActivity(CrLf & LogText("Gathering.Error.Level"))
            Return result
        End Function

        ''' <summary>
        ''' Refreshes the mounted images and, if the image is the image of the project, reads its information again
        ''' </summary>
        Public Overrides Async Function OnCompletedAsync(Result As ImageOperationResult, Host As IImageOperationCompletionHost) As Task
            DynaLog.LogMessage("Refreshing mounted image lists and updating project configuration...")
            Await Host.RefreshMountedImagesAsync()
            If Host.IsProjectLoaded AndAlso String.Equals(GetOption(Of String)(CommonOptionKeys.MountDir, ""), Host.ProjectMountDir, StringComparison.OrdinalIgnoreCase) Then
                Host.SetBackgroundProcesses(0, True, True)
                Host.UpdateProjectProperties(True, GetOption(Of Boolean)(OptionIsReadOnly))
                Host.IsModified = False
            End If
        End Function

    End Class

End Namespace
