Imports System.Threading.Tasks
Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Starts the rollback of the active installation to the previous version of Windows (operation 86)
    ''' </summary>
    ''' <remarks>This operation cannot be cancelled. When DISM requires a restart, the progress panel restarts the system</remarks>
    Public Class InitiateOSUninstallIO
        Inherits ImageOperation

        Public Overrides ReadOnly Property SupportsCancellation As Boolean
            Get
                Return False
            End Get
        End Property

        Public Overrides Function RunOperation() As ImageOperationResult
            DynaLog.LogMessage("Preparing to initiate the OS rollback...")
            ReportLogAllTasks(UiText("Progress.OSUninstall", "Uninstalling.Version.Button"))
            ReportLogCurrTask(UiText("Progress.StartRollback", "Preparing.OSRollback.Button"))
            ReportLogActivity(CrLf & LogText("Preparing.Operating.System.Rollback"))
            ' Like the legacy code, the log path and other switches are not passed here. /norestart is always passed, because
            ' the progress panel restarts the system itself when the rollback needs it (see ExplainFailure)
            CommandArgs = " /online /norestart /initiate-osuninstall"
            Dim exitCode As Integer = RunProcess(GetOption(Of String)(CommonOptionKeys.DismProgram, ""), CommandArgs)
            ReportLogActivity(CrLf & LogText("Gathering.Error.Level"))
            Return ImageOperationResult.FromExitCode(exitCode)
        End Function

        ''' <summary>
        ''' When the rollback requires a restart (BC2), restarts the system and explains it
        ''' </summary>
        Public Overrides Function ExplainFailure(ErrorCode As String, Host As IImageOperationCompletionHost) As String
            If ErrorCode <> "BC2" Then Return Nothing
            DynaLog.LogMessage("Rollback initiated. Restarting system automatically in 10 seconds...")
            Host.RestartSystem()
            Return LogText("The.Rollback.Process.Has.Started.Your.System.Needs")
        End Function

    End Class

End Namespace
