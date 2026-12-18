Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Captures a physical drive to an FFU image (operation 5)
    ''' </summary>
    ''' <remarks>Not supported by DISM 6.1 (Windows 7). Uses the common options DismProgram and DismVersionChecker</remarks>
    Public Class CaptureFfuImageIO
        Inherits ImageOperation

        ''' <summary>
        ''' The physical drive to capture, such as \\.\PhysicalDrive1 (String)
        ''' </summary>
        Public Const OptionSourceDrive As String = "SourceDrive"
        ''' <summary>
        ''' The FFU image file to create (String)
        ''' </summary>
        Public Const OptionDestinationImage As String = "DestinationImage"
        ''' <summary>
        ''' The name of the captured image (String)
        ''' </summary>
        Public Const OptionName As String = "Name"
        ''' <summary>
        ''' The description of the captured image. Can be empty (String)
        ''' </summary>
        Public Const OptionDescription As String = "Description"
        ''' <summary>
        ''' The compression type: 0 for none, 1 for default (Integer)
        ''' </summary>
        Public Const OptionCompressType As String = "CompressType"

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim sourceDrive As String = GetOption(Of String)(OptionSourceDrive, "")
            Dim destinationImage As String = GetOption(Of String)(OptionDestinationImage, "")
            Dim imageName As String = GetOption(Of String)(OptionName, "")
            Dim imageDescription As String = GetOption(Of String)(OptionDescription, "")
            Dim compressType As Integer = GetOption(Of Integer)(OptionCompressType, 1)
            Dim dismVersion As FileVersionInfo = GetDismVersion()

            DynaLog.LogMessage("Capturing physical drive to the target image...")
            DynaLog.LogMessage("- Source drive: " & sourceDrive)
            DynaLog.LogMessage("- Destination image: " & Quote & destinationImage & Quote)
            DynaLog.LogMessage("- Destination image name: " & Quote & imageName & Quote)
            DynaLog.LogMessage("- Destination image description: " & Quote & imageDescription & Quote)
            ReportLogAllTasks(UiText("Progress.CaptureFfuImage", "CapturingImage.Button"))
            ReportLogCurrTask(UiText("Progress.CaptureFfuImage", "CaptureDir.Button"))
            ReportLogActivity(CrLf & LogText("Capturing.Directory") & CrLf & LogText("Options") & CrLf &
                              LogText("Source.Directory") & sourceDrive & CrLf &
                              LogText("Destination.Image") & destinationImage & CrLf &
                              LogText("Captured.Image.Name") & imageName & CrLf)

            If dismVersion Is Nothing OrElse IsWindows7Dism(dismVersion) Then Return NotSupportedResult("capture-ffu")

            CommandArgs = "/logpath=" & Quote & Application.StartupPath & "\logs\" & GetCurrentDateAndTime(Now) & Quote & " /english /capture-ffu /imagefile=" & Quote & destinationImage & Quote & " /capturedrive=" & sourceDrive & " /name=" & Quote & imageName & Quote
            If imageDescription = "" Then
                ReportLogActivity(LogText("Captured.Image.Description.None.Specified") & CrLf)
            Else
                DynaLog.LogMessage("A description has been provided.")
                ReportLogActivity(LogText("Captured.Image.Description") & Quote & imageDescription & Quote & CrLf)
                CommandArgs &= " /description=" & Quote & imageDescription & Quote
            End If
            If compressType = 0 Then
                ReportLogActivity(LogText("Compression.Type.None") & CrLf)
                CommandArgs &= " /compress=none"
            ElseIf compressType = 1 Then
                ReportLogActivity(LogText("Compression.Type.Default") & CrLf)
                CommandArgs &= " /compress=default"
            End If
            ReportLogActivity(CrLf & LogText("Capturing.Image"))
            Dim exitCode As Integer = RunProcess(GetOption(Of String)(CommonOptionKeys.DismProgram, ""), CommandArgs)
            ReportLogCurrTask(UiText("Progress.CaptureFfuImage", "Gathering.Error.Level.Item"))
            ReportLogActivity(CrLf & LogText("Gathering.Error.Level"))
            Return ImageOperationResult.FromExitCode(exitCode, IsCancellationRequested)
        End Function

    End Class

End Namespace
