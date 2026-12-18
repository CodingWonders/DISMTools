Imports Microsoft.Dism
Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Deletes the resources of old or corrupted mounted images with the DISM API (operation 7)
    ''' </summary>
    ''' <remarks>
    ''' Uses the common options LogLevel, AutoLogs and LogPath. The DISM API call cannot be interrupted, so this operation does not support cancellation.
    ''' </remarks>
    Public Class CleanupMountpointsIO
        Inherits ImageOperation

        Public Overrides ReadOnly Property SupportsCancellation As Boolean
            Get
                Return False
            End Get
        End Property

        Public Overrides Function RunOperation() As ImageOperationResult
            DynaLog.LogMessage("Cleaning up mount points by deleting resources from old or corrupted images...")
            DynaLog.LogMessage("This does not require any additional options and invokes an API call. This will take some time depending on your system performance.")
            ReportLogAllTasks(UiText("Progress.CleanupMounts", "Cleaning.Up.Mount.Button"))
            ReportLogCurrTask(UiText("Progress.CleanupMounts", "Deleting.Corrupted.Button"))
            ReportLogActivity(CrLf & LogText("Cleaning.Up.Mount.Points") & CrLf & CrLf &
                              LogText("This.Can.Take.Some.Time.Depending.On.The"))
            ReportIndeterminate(True)

            Dim result As ImageOperationResult
            Try
                InitializeDismApiWithLogging()
                DynaLog.LogMessage("Cleaning up mount points...")
                DismApi.CleanupMountpoints()
                result = ImageOperationResult.Succeeded()
            Catch ex As DismException
                DynaLog.LogMessage("Could not clean up mount points. Error message: " & ex.Message)
                result = ImageOperationResult.FromExitCode(ex.ErrorCode)
                result.Exception = ex
            Finally
                ShutdownDismApi()
                ReportIndeterminate(False)
            End Try

            ReportProgress(50, 100)
            ReportLogCurrTask(UiText("Progress.CleanupMounts", "Gathering.Error.Level.Item"))
            ReportLogActivity(CrLf & LogText("Gathering.Error.Level"))
            Return result
        End Function

    End Class

End Namespace
