Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Sets the scratch space of a Windows PE image (operation 83)
    ''' </summary>
    ''' <remarks>Uses the common options DismProgram, BaseArgs and TargetImage</remarks>
    Public Class SetScratchSpaceIO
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
        ''' The scratch space to set, in MB (Integer)
        ''' </summary>
        Public Const OptionScratchSpace As String = "ScratchSpace"

        Public Overrides ReadOnly Property WritesOwnErrorLevel As Boolean
            Get
                Return True
            End Get
        End Property

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim scratchSpace As Integer = GetOption(Of Integer)(OptionScratchSpace, 32)
            DynaLog.LogMessage("Preparing to set the scratch space of the Windows PE image...")
            DynaLog.LogMessage("Scratch space to set: " & scratchSpace & " MB")
            ReportLogAllTasks(UiText("Progress.ScratchSpace", "Setting.ScratchSpace.Button"))
            ReportLogCurrTask(UiText("Progress.ScratchSpace", "SetScratchSpace.Button"))
            ReportLogActivity(CrLf & LogText("Setting.The.Windows.PE.Scratch.Space") & CrLf &
                              LogText("New.Scratch.Space.Amount") & scratchSpace & " MB")
            CommandArgs = GetOption(Of String)(CommonOptionKeys.BaseArgs, "") & " /image=" & GetOption(Of String)(CommonOptionKeys.TargetImage, "") & " /set-scratchspace=" & scratchSpace
            Dim exitCode As Integer = RunProcess(GetOption(Of String)(CommonOptionKeys.DismProgram, ""), CommandArgs)
            ReportInlineErrorLevel(exitCode)
            Return ImageOperationResult.FromExitCode(exitCode, IsCancellationRequested)
        End Function

    End Class

End Namespace
