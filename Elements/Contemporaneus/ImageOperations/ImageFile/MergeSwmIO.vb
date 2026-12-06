Imports System.IO
Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Merges a set of SWM files into a WIM file by exporting one of its indexes (operation 992)
    ''' </summary>
    ''' <remarks>Not supported by DISM 6.1 (Windows 7). Uses the common options DismProgram and DismVersionChecker</remarks>
    Public Class MergeSwmIO
        Inherits ImageOperation

        ''' <summary>
        ''' The first SWM file of the set (String). The other files must be in the same folder and follow the same name pattern
        ''' </summary>
        Public Const OptionSourceImage As String = "SourceImage"
        ''' <summary>
        ''' The index to export (Integer)
        ''' </summary>
        Public Const OptionIndex As String = "Index"
        ''' <summary>
        ''' The WIM file to create (String)
        ''' </summary>
        Public Const OptionDestinationImage As String = "DestinationImage"

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim sourceImage As String = GetOption(Of String)(OptionSourceImage, "")
            Dim index As Integer = GetOption(Of Integer)(OptionIndex, 1)
            Dim destinationImage As String = GetOption(Of String)(OptionDestinationImage, "")
            Dim dismVersion As FileVersionInfo = GetDismVersion()

            DynaLog.LogMessage("Preparing to merge SWM files...")
            DynaLog.LogMessage("- Source image file: " & Quote & sourceImage & Quote)
            DynaLog.LogMessage("- Source image index: " & index)
            DynaLog.LogMessage("- Destination image file: " & Quote & destinationImage & Quote)
            ReportLogAllTasks(UiText("Progress.MergeSWM", "MergingSwmfiles.Button"))
            ReportLogCurrTask(UiText("Progress.MergeSWM", "Merging.Swmfiles.WIM.Button"))
            ReportLogActivity(CrLf & LogText("Merging.SWM.Files.Into.A.WIM.File") & CrLf &
                              LogText("Options") & CrLf)
            ReportLogActivity(LogText("Source.Image.File") & sourceImage & CrLf &
                              LogText("Target.Index") & index & CrLf &
                              LogText("Destination.Image.File") & destinationImage & CrLf)

            If dismVersion Is Nothing OrElse IsWindows7Dism(dismVersion) Then Return NotSupportedResult("export-image")

            Dim swmPattern As String = Path.GetDirectoryName(sourceImage) & "\" & Path.GetFileNameWithoutExtension(sourceImage) & "*.swm"
            CommandArgs = "/logpath=" & Quote & Application.StartupPath & "\logs\" & GetCurrentDateAndTime(Now) & Quote & " /english /export-image /sourceimagefile=" & Quote & sourceImage & Quote & " /swmfile=" & Quote & swmPattern & Quote & " /sourceindex=" & index & " /destinationimagefile=" & Quote & destinationImage & Quote & " /compress=max /checkintegrity"
            Dim exitCode As Integer = RunProcess(GetOption(Of String)(CommonOptionKeys.DismProgram, ""), CommandArgs)
            ReportLogCurrTask(UiText("Progress.MergeSWM", "Gathering.Error.Level.Item"))
            ReportLogActivity(CrLf & LogText("Gathering.Error.Level"))
            Return ImageOperationResult.FromExitCode(exitCode, IsCancellationRequested)
        End Function

    End Class

End Namespace
