Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Sets the number of days during which the active installation can be rolled back (operation 88)
    ''' </summary>
    ''' <remarks>Uses the common options DismProgram and BaseArgs</remarks>
    Public Class SetOSUninstallWindowIO
        Inherits ImageOperation

        ''' <summary>
        ''' The number of days (Integer)
        ''' </summary>
        Public Const OptionDays As String = "Days"

        Public Overrides ReadOnly Property SupportsCancellation As Boolean
            Get
                Return False
            End Get
        End Property

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim days As Integer = GetOption(Of Integer)(OptionDays, 10)
            DynaLog.LogMessage("Preparing to set the OS rollback window...")
            DynaLog.LogMessage("New window: " & days & " day(s)")
            ReportLogAllTasks(UiText("Progress.RollbackWindow", "SetWindow.Button"))
            ReportLogCurrTask(UiText("Progress.RollbackWindow", "SetDays.Button"))
            ReportLogActivity(CrLf & LogText("Setting.The.Amount.Of.Days.An.Uninstall.Can") & CrLf &
                              LogText("Number.Of.Days") & days)
            CommandArgs = GetOption(Of String)(CommonOptionKeys.BaseArgs, "") & " /online /set-osuninstallwindow /value:" & days
            Dim exitCode As Integer = RunProcess(GetOption(Of String)(CommonOptionKeys.DismProgram, ""), CommandArgs)
            ReportLogActivity(CrLf & LogText("Gathering.Error.Level"))
            Return ImageOperationResult.FromExitCode(exitCode)
        End Function

    End Class

End Namespace
