Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Applies an FFU image to a physical drive (operation 2)
    ''' </summary>
    ''' <remarks>Not supported by DISM 6.1 (Windows 7). Uses the common options DismProgram and DismVersionChecker</remarks>
    Public Class ApplyFfuImageIO
        Inherits ImageOperation

        ''' <summary>
        ''' The FFU image file to apply (String)
        ''' </summary>
        Public Const OptionSourceImg As String = "SourceImg"
        ''' <summary>
        ''' The physical drive to apply the image to, such as \\.\PhysicalDrive1 (String)
        ''' </summary>
        Public Const OptionDestinationDrive As String = "DestinationDrive"
        ''' <summary>
        ''' The pattern of the split FFU (SFU) files, such as install*.sfu. Empty if the image is not split (String)
        ''' </summary>
        Public Const OptionSfuPattern As String = "SfuPattern"

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim sourceImg As String = GetOption(Of String)(OptionSourceImg, "")
            Dim destinationDrive As String = GetOption(Of String)(OptionDestinationDrive, "")
            Dim sfuPattern As String = GetOption(Of String)(OptionSfuPattern, "")
            Dim dismVersion As FileVersionInfo = GetDismVersion()

            DynaLog.LogMessage("Applying specified FFU image to the specified application drive...")
            DynaLog.LogMessage("- Image to apply: " & Quote & sourceImg & Quote)
            DynaLog.LogMessage("- Application drive: " & Quote & destinationDrive & Quote)
            DynaLog.LogMessage("- SFU name pattern: " & Quote & sfuPattern & Quote)
            ReportLogAllTasks(UiText("Progress.ApplyFfuImage", "ApplyingImage.Button"))
            ReportLogCurrTask(UiText("Progress.ApplyFfuImage", "Applying.Image.Dest.Button"))
            ' The legacy code showed the options of the WIM application operation here. Show the FFU options instead
            ReportLogActivity(CrLf & LogText("Applying.Image") & CrLf & LogText("Options") & CrLf &
                              LogText("Source.Image.File") & sourceImg & CrLf &
                              LogText("Target.Directory") & destinationDrive & CrLf)

            If dismVersion Is Nothing OrElse IsWindows7Dism(dismVersion) Then Return NotSupportedResult("apply-ffu")

            CommandArgs = "/logpath=" & Quote & Application.StartupPath & "\logs\" & GetCurrentDateAndTime(Now) & Quote & " /english /apply-ffu /imagefile=" & Quote & sourceImg & Quote
            CommandArgs &= " /applydrive=" & Quote & destinationDrive & Quote
            If sfuPattern = "" Then
                ReportLogActivity(LogText("Split.FFU.SFU.File.Pattern.Not.Specified.Not") & CrLf)
            Else
                ReportLogActivity(LogText("Split.FFU.SFU.File.Pattern") & sfuPattern & CrLf)
                CommandArgs &= " /sfufile=" & sfuPattern
            End If
            Dim exitCode As Integer = RunProcess(GetOption(Of String)(CommonOptionKeys.DismProgram, ""), CommandArgs)
            ReportLogCurrTask(UiText("Progress.ApplyFfuImage", "Gathering.Error.Level.Item"))
            ReportLogActivity(CrLf & LogText("Gathering.Error.Level"))
            Return ImageOperationResult.FromExitCode(exitCode, IsCancellationRequested)
        End Function

    End Class

End Namespace
