Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Optimizes a Windows image to reduce online configuration time or for WIMBoot (operation 17)
    ''' </summary>
    ''' <remarks>Requires DISM 10. Uses the common options DismProgram, DismVersionChecker and BaseArgs</remarks>
    Public Class OptimizeImageIO
        Inherits ImageOperation

        ''' <summary>
        ''' The image (mount directory) to optimize (String)
        ''' </summary>
        Public Const OptionSource As String = "Source"
        ''' <summary>
        ''' The optimization mode: 0 to reduce online configuration time (/boot), 1 to prepare the image for WIMBoot (/wimboot) (Integer)
        ''' </summary>
        Public Const OptionMode As String = "Mode"

        Public Overrides ReadOnly Property WritesOwnErrorLevel As Boolean
            Get
                Return True
            End Get
        End Property

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim source As String = GetOption(Of String)(OptionSource, "")
            Dim mode As Integer = GetOption(Of Integer)(OptionMode, 0)
            Dim dismVersion As FileVersionInfo = GetDismVersion()

            DynaLog.LogMessage("Optimizing the Windows image...")
            DynaLog.LogMessage("- Source image to optimize: " & Quote & source & Quote)
            DynaLog.LogMessage("- Optimization mode: " & mode)
            ReportLogAllTasks(UiText("Progress.Operation", "OptimizingImage.Label"))
            ReportLogCurrTask(UiText("Progress.Operation", "Optimizing.Windows.Label"))
            ReportLogActivity(CrLf & LogText("Optimizing.Windows.Image") & CrLf &
                              LogText("Source.Image.To.Optimize") & Quote & source & Quote & CrLf &
                              LogText("Optimization.Mode") & If(mode = 0, LogText("Reduce.Online.Configuration.Time"), LogText("Prepare.Image.For.WIMBOOT.System")) & CrLf)

            ' The Windows 7-8.1 versions of DISM don't allow this action
            If dismVersion Is Nothing OrElse dismVersion.ProductMajorPart < 10 Then Return NotSupportedResult("optimize-image")

            CommandArgs = GetOption(Of String)(CommonOptionKeys.BaseArgs, "") & " /image=" & Quote & source & Quote & " /optimize-image " & If(mode = 0, "/boot", "/wimboot")
            Dim exitCode As Integer = RunProcess(GetOption(Of String)(CommonOptionKeys.DismProgram, ""), CommandArgs)
            ReportInlineErrorLevel(exitCode)
            Return ImageOperationResult.FromExitCode(exitCode, IsCancellationRequested)
        End Function

    End Class

End Namespace
