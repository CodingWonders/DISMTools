Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Optimizes an FFU image so it can be applied to drives of different sizes (operation 16)
    ''' </summary>
    ''' <remarks>Requires DISM 10. Uses the common options DismProgram, DismVersionChecker and BaseArgs</remarks>
    Public Class OptimizeFfuImageIO
        Inherits ImageOperation

        ''' <summary>
        ''' The FFU image file to optimize (String)
        ''' </summary>
        Public Const OptionSource As String = "Source"
        ''' <summary>
        ''' The number of the partition to optimize. 0 optimizes the default partition (Integer)
        ''' </summary>
        Public Const OptionPartitionNumber As String = "PartitionNumber"

        Public Overrides ReadOnly Property WritesOwnErrorLevel As Boolean
            Get
                Return True
            End Get
        End Property

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim source As String = GetOption(Of String)(OptionSource, "")
            Dim partitionNumber As Integer = GetOption(Of Integer)(OptionPartitionNumber, 0)
            Dim dismVersion As FileVersionInfo = GetDismVersion()

            DynaLog.LogMessage("Optimizing the Windows FFU image...")
            DynaLog.LogMessage("- Source image to optimize: " & Quote & source & Quote)
            DynaLog.LogMessage("- Partition to optimize: " & partitionNumber & If(partitionNumber = 0, " (Default partition in the FFU will be optimized)", ""))
            ReportLogAllTasks(UiText("Progress.Operation", "OptimizingImage.Label"))
            ReportLogCurrTask(UiText("Progress.Operation", "Optimizing.Windows.Label"))
            ReportLogActivity(CrLf & LogText("Optimizing.Windows.Image") & CrLf &
                              LogText("Source.Image.To.Optimize") & Quote & source & Quote & CrLf &
                              LogText("Partition.To.Optimize") & partitionNumber & If(partitionNumber = 0, LogText("Default.Partition.In.The.FFU.Will.Be.Optimized"), "") & CrLf)

            ' The Windows 7-8.1 versions of DISM don't allow this action
            If dismVersion Is Nothing OrElse dismVersion.ProductMajorPart < 10 Then Return NotSupportedResult("optimize-ffu")

            CommandArgs = GetOption(Of String)(CommonOptionKeys.BaseArgs, "") & " /optimize-ffu /imagefile=" & Quote & source & Quote
            If partitionNumber > 0 Then CommandArgs &= " /partitionnumber=" & partitionNumber
            Dim exitCode As Integer = RunProcess(GetOption(Of String)(CommonOptionKeys.DismProgram, ""), CommandArgs)
            ReportInlineErrorLevel(exitCode)
            Return ImageOperationResult.FromExitCode(exitCode, IsCancellationRequested)
        End Function

    End Class

End Namespace
