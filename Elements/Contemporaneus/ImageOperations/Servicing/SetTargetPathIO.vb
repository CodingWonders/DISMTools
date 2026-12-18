Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Sets the target path of a Windows PE image (operation 84)
    ''' </summary>
    ''' <remarks>Uses the common options DismProgram, BaseArgs and TargetImage</remarks>
    Public Class SetTargetPathIO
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
        ''' The target path to set (String)
        ''' </summary>
        Public Const OptionTargetPath As String = "TargetPath"

        Public Overrides ReadOnly Property WritesOwnErrorLevel As Boolean
            Get
                Return True
            End Get
        End Property

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim targetPath As String = GetOption(Of String)(OptionTargetPath, "")
            DynaLog.LogMessage("Preparing to set the target path of the Windows PE image...")
            DynaLog.LogMessage("Target path to set: " & Quote & targetPath & Quote)
            ReportLogAllTasks(UiText("Progress.SetTargetPath", "Setting.Target.Button"))
            ReportLogCurrTask(UiText("Progress.SetTargetPath", "Setting.Windows.Button"))
            ReportLogActivity(CrLf & LogText("Setting.The.Windows.PE.Target.Path") & CrLf &
                              LogText("New.Target.Path") & Quote & targetPath & Quote)
            CommandArgs = GetOption(Of String)(CommonOptionKeys.BaseArgs, "") & " /image=" & GetOption(Of String)(CommonOptionKeys.TargetImage, "") & " /set-targetpath=" & targetPath
            Dim exitCode As Integer = RunProcess(GetOption(Of String)(CommonOptionKeys.DismProgram, ""), CommandArgs)
            ReportInlineErrorLevel(exitCode)
            Return ImageOperationResult.FromExitCode(exitCode, IsCancellationRequested)
        End Function

    End Class

End Namespace
