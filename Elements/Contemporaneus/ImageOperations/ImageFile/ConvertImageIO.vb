Imports System.Threading.Tasks
Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Converts an image between the WIM and ESD formats by exporting one of its indexes (operation 991)
    ''' </summary>
    ''' <remarks>Not supported by DISM 6.1 (Windows 7). Uses the common options DismProgram and DismVersionChecker</remarks>
    Public Class ConvertImageIO
        Inherits ImageOperation

        ''' <summary>
        ''' The image file to convert (String)
        ''' </summary>
        Public Const OptionSourceImage As String = "SourceImage"
        ''' <summary>
        ''' The index to convert (Integer)
        ''' </summary>
        Public Const OptionIndex As String = "Index"
        ''' <summary>
        ''' The image file to create (String)
        ''' </summary>
        Public Const OptionDestinationImage As String = "DestinationImage"
        ''' <summary>
        ''' The conversion mode: 0 to convert a WIM file to ESD, 1 to convert an ESD file to WIM (Integer)
        ''' </summary>
        Public Const OptionMode As String = "Mode"

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim sourceImage As String = GetOption(Of String)(OptionSourceImage, "")
            Dim index As Integer = GetOption(Of Integer)(OptionIndex, 1)
            Dim destinationImage As String = GetOption(Of String)(OptionDestinationImage, "")
            Dim mode As Integer = GetOption(Of Integer)(OptionMode, 0)
            Dim dismVersion As FileVersionInfo = GetDismVersion()

            DynaLog.LogMessage("Preparing to convert the Windows image...")
            DynaLog.LogMessage("- Source image file: " & Quote & sourceImage & Quote)
            DynaLog.LogMessage("- Source image index: " & index)
            DynaLog.LogMessage("- Destination image file: " & Quote & destinationImage & Quote)
            DynaLog.LogMessage("- Conversion mode: " & mode)
            ReportLogAllTasks(UiText("Progress.ConvertImage", "ConvertingImage.Button"))
            ReportLogCurrTask(UiText("Progress.ConvertImage", "Converting.Image.Button"))
            ReportLogActivity(CrLf & LogText("Converting.Image") & CrLf &
                              LogText("Options") & CrLf)
            ReportLogActivity(LogText("Source.Image.File") & sourceImage & CrLf &
                              LogText("Index.To.Convert") & index & CrLf &
                              LogText("Destination.Image.File") & destinationImage & CrLf)
            If mode = 0 Then
                ReportLogActivity(LogText("Image.Conversion.Mode.Windows.Imaging.WIM.Electronic.Software"))
            ElseIf mode = 1 Then
                ReportLogActivity(LogText("Image.Conversion.Mode.Electronic.Software.Distribution.ESD.Windows"))
            End If

            If dismVersion Is Nothing OrElse IsWindows7Dism(dismVersion) Then Return NotSupportedResult("export-image")

            CommandArgs = "/logpath=" & Quote & Application.StartupPath & "\logs\" & GetCurrentDateAndTime(Now) & Quote & " /english /export-image /sourceimagefile=" & Quote & sourceImage & Quote & " /sourceindex=" & index & " /destinationimagefile=" & Quote & destinationImage & Quote
            If mode = 0 Then
                CommandArgs &= " /compress:recovery"
            ElseIf mode = 1 Then
                CommandArgs &= " /compress:max"
            End If
            Dim exitCode As Integer = RunProcess(GetOption(Of String)(CommonOptionKeys.DismProgram, ""), CommandArgs)
            ReportLogCurrTask(UiText("Progress.ConvertImage", "Gathering.Error.Level.Item"))
            ReportLogActivity(CrLf & LogText("Gathering.Error.Level"))
            Return ImageOperationResult.FromExitCode(exitCode, IsCancellationRequested)
        End Function

        ''' <summary>
        ''' Tells the user the image has been converted, and offers to show it in File Explorer
        ''' </summary>
        Public Overrides Function OnCompletedAsync(Result As ImageOperationResult, Host As IImageOperationCompletionHost) As Task
            ' The dialog replaces the progress panel, so it is only shown when everything went well
            If Not Host.RunSucceeded Then Return CompletedTask()
            DynaLog.LogMessage("Conversion succeeded.")
            Host.HideProgressPanel()
            If Host.ShowConversionSuccessDialog() Then
                DynaLog.LogMessage("Opening image file location in File Explorer...")
                Process.Start(Environment.GetEnvironmentVariable("SYSTEMROOT") & "\explorer.exe", "/select," & Quote & GetOption(Of String)(OptionDestinationImage, "") & Quote)
            End If
            Return CompletedTask()
        End Function

    End Class

End Namespace
