Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Removes the ability to roll back the active installation to the previous version of Windows (operation 87)
    ''' </summary>
    ''' <remarks>This operation cannot be cancelled. Uses the common options DismProgram and BaseArgs</remarks>
    Public Class RemoveOSUninstallIO
        Inherits ImageOperation

        Public Overrides ReadOnly Property SupportsCancellation As Boolean
            Get
                Return False
            End Get
        End Property

        Public Overrides Function RunOperation() As ImageOperationResult
            DynaLog.LogMessage("Preparing to remove the OS rollback...")
            ReportLogAllTasks(UiText("Progress.RemoveRollback", "RemoveRollback.Button"))
            ReportLogCurrTask(UiText("Progress.RemoveRollback", "RemoveRevert.Button"))
            ReportLogActivity(CrLf & LogText("Removing.The.Ability.To.Revert.To.An.Old"))
            CommandArgs = GetOption(Of String)(CommonOptionKeys.BaseArgs, "") & " /online /remove-osuninstall"
            Dim exitCode As Integer = RunProcess(GetOption(Of String)(CommonOptionKeys.DismProgram, ""), CommandArgs)
            ReportLogActivity(CrLf & LogText("Gathering.Error.Level"))
            Return ImageOperationResult.FromExitCode(exitCode)
        End Function

    End Class

End Namespace
