Imports System.IO
Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Captures a directory or drive to a new image file (operation 6)
    ''' </summary>
    ''' <remarks>
    ''' Not supported by DISM 6.1 (Windows 7). Uses the common options DismProgram and DismVersionChecker.
    ''' Mounting the captured image afterwards is queued by the caller in the task list ({6, 21, 15}), so this operation declares no steps.
    ''' </remarks>
    Public Class CaptureImageIO
        Inherits ImageOperation

        ''' <summary>
        ''' The directory or drive to capture (String)
        ''' </summary>
        Public Const OptionSourceDir As String = "SourceDir"
        ''' <summary>
        ''' The image file to create (String)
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
        ''' A WIMScript configuration list file with exclusions. Can be empty (String)
        ''' </summary>
        Public Const OptionWimScriptConfig As String = "WimScriptConfig"
        ''' <summary>
        ''' The compression type: 0 for none, 1 for fast, 2 for maximum (Integer)
        ''' </summary>
        Public Const OptionCompressType As String = "CompressType"
        ''' <summary>
        ''' Whether to mark the image as bootable (Boolean)
        ''' </summary>
        Public Const OptionBootable As String = "Bootable"
        ''' <summary>
        ''' Whether to check the integrity of the image (Boolean)
        ''' </summary>
        Public Const OptionCheckIntegrity As String = "CheckIntegrity"
        ''' <summary>
        ''' Whether to check for file errors (Boolean)
        ''' </summary>
        Public Const OptionVerify As String = "Verify"
        ''' <summary>
        ''' Whether to use the reparse point tag fix (Boolean)
        ''' </summary>
        Public Const OptionReparsePointFix As String = "ReparsePointFix"
        ''' <summary>
        ''' Whether to capture the image with WIMBoot configuration (Boolean)
        ''' </summary>
        Public Const OptionUseWimBoot As String = "UseWimBoot"
        ''' <summary>
        ''' Whether to capture extended attributes (Boolean)
        ''' </summary>
        Public Const OptionExtendedAttributes As String = "ExtendedAttributes"

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim sourceDir As String = GetOption(Of String)(OptionSourceDir, "")
            Dim destinationImage As String = GetOption(Of String)(OptionDestinationImage, "")
            Dim imageName As String = GetOption(Of String)(OptionName, "")
            Dim imageDescription As String = GetOption(Of String)(OptionDescription, "")
            Dim wimScriptConfig As String = GetOption(Of String)(OptionWimScriptConfig, "")
            Dim compressType As Integer = GetOption(Of Integer)(OptionCompressType, 2)
            Dim bootable As Boolean = GetOption(Of Boolean)(OptionBootable)
            Dim checkIntegrity As Boolean = GetOption(Of Boolean)(OptionCheckIntegrity)
            Dim verify As Boolean = GetOption(Of Boolean)(OptionVerify)
            Dim reparsePointFix As Boolean = GetOption(Of Boolean)(OptionReparsePointFix)
            Dim useWimBoot As Boolean = GetOption(Of Boolean)(OptionUseWimBoot)
            Dim extendedAttributes As Boolean = GetOption(Of Boolean)(OptionExtendedAttributes)
            Dim dismVersion As FileVersionInfo = GetDismVersion()

            DynaLog.LogMessage("Capturing mount directory to the target image...")
            ' Quotes are not used when capturing an entire drive
            Dim useQuotes As Boolean = Not Path.GetPathRoot(sourceDir) = sourceDir
            DynaLog.LogMessage("Should quotes be used? " & If(useQuotes, "Yes", "No"))
            If Not useQuotes Then DynaLog.LogMessage("An entire drive will be captured to the target image.")
            DynaLog.LogMessage("- Source directory: " & Quote & sourceDir & Quote)
            DynaLog.LogMessage("- Destination image: " & Quote & destinationImage & Quote)
            DynaLog.LogMessage("- Destination image name: " & Quote & imageName & Quote)
            DynaLog.LogMessage("- Destination image description: " & Quote & imageDescription & Quote)
            DynaLog.LogMessage("- WIMScript configuration list file: " & Quote & wimScriptConfig & Quote)
            DynaLog.LogMessage("- Append with WIMBoot configuration? " & If(useWimBoot, "Yes", "No"))
            DynaLog.LogMessage("- Make image bootable? " & If(bootable, "Yes", "No"))
            DynaLog.LogMessage("- Verify image integrity? " & If(verify, "Yes", "No"))
            DynaLog.LogMessage("- Check for file errors? " & If(checkIntegrity, "Yes", "No"))
            DynaLog.LogMessage("- Use reparse point tag fix? " & If(reparsePointFix, "Yes", "No"))
            DynaLog.LogMessage("- Capture extended attributes (EAs)? " & If(extendedAttributes, "Yes", "No"))
            DynaLog.LogMessage("- Capture compression level type: " & compressType)
            ReportLogAllTasks(UiText("Progress.CaptureImage", "CapturingImage.Button"))
            ReportLogCurrTask(UiText("Progress.CaptureImage", "CaptureDir.Button"))
            ReportLogActivity(CrLf & LogText("Capturing.Directory") & CrLf & LogText("Options") & CrLf &
                              LogText("Source.Directory") & sourceDir & CrLf &
                              LogText("Destination.Image") & destinationImage & CrLf &
                              LogText("Captured.Image.Name") & imageName & CrLf)

            If dismVersion Is Nothing OrElse IsWindows7Dism(dismVersion) Then Return NotSupportedResult("capture-image")

            CommandArgs = "/logpath=" & Quote & Application.StartupPath & "\logs\" & GetCurrentDateAndTime(Now) & Quote & " /english /capture-image /imagefile=" & Quote & destinationImage & Quote & " /capturedir=" & If(useQuotes, Quote, "") & sourceDir & If(useQuotes, Quote, "") & " /name=" & Quote & imageName & Quote
            If imageDescription = "" Then
                ReportLogActivity(LogText("Captured.Image.Description.None.Specified") & CrLf)
            Else
                DynaLog.LogMessage("A description has been provided.")
                ReportLogActivity(LogText("Captured.Image.Description") & Quote & imageDescription & Quote & CrLf)
                CommandArgs &= " /description=" & Quote & imageDescription & Quote
            End If
            If wimScriptConfig = "" Then
                DynaLog.LogMessage("No configuration list file has been specified.")
                ReportLogActivity(LogText("Configuration.List.File.Not.Specified") & CrLf)
            Else
                DynaLog.LogMessage("A configuration list file has been specified. Checking if it exists...")
                ReportLogActivity(LogText("Configuration.List.File") & wimScriptConfig & CrLf)
                ' The file may have been deleted after being specified
                If File.Exists(wimScriptConfig) Then
                    CommandArgs &= " /configfile=" & Quote & wimScriptConfig & Quote
                Else
                    DynaLog.LogMessage("The configuration list file does not exist in the file system and will be skipped.")
                    ReportLogActivity(LogText("WARNING.The.Configuration.List.File.Does.Not.Exist") & CrLf)
                End If
            End If
            If compressType = 0 Then
                ReportLogActivity(LogText("Compression.Type.None") & CrLf)
                CommandArgs &= " /compress=none"
            ElseIf compressType = 1 Then
                ReportLogActivity(LogText("Compression.Type.Fast") & CrLf)
                CommandArgs &= " /compress=fast"
            ElseIf compressType = 2 Then
                ReportLogActivity(LogText("Compression.Type.Maximum") & CrLf)
                CommandArgs &= " /compress=max"
            End If
            If bootable Then
                ReportLogActivity(LogText("Mark.Image.As.Bootable.Yes") & CrLf)
                CommandArgs &= " /bootable"
            Else
                ReportLogActivity(LogText("Mark.Image.As.Bootable.No") & CrLf)
            End If
            If checkIntegrity Then
                ReportLogActivity(LogText("Check.Image.Integrity.Yes") & CrLf)
                CommandArgs &= " /checkintegrity"
            Else
                ReportLogActivity(LogText("Check.Image.Integrity.No") & CrLf)
            End If
            If verify Then
                ReportLogActivity(LogText("Verify.File.Errors.Yes") & CrLf)
                CommandArgs &= " /verify"
            Else
                ReportLogActivity(LogText("Verify.File.Errors.No") & CrLf)
            End If
            If reparsePointFix Then
                ReportLogActivity(LogText("Use.The.Reparse.Point.Tag.Fix.Yes") & CrLf)
            Else
                ReportLogActivity(LogText("Use.The.Reparse.Point.Tag.Fix.No") & CrLf)
                CommandArgs &= " /norpfix"
            End If
            If useWimBoot Then
                ReportLogActivity(LogText("Append.With.WIMBOOT.Configuration.Yes") & CrLf)
                CommandArgs &= " /wimboot"
            Else
                ReportLogActivity(LogText("Append.With.WIMBOOT.Configuration.No") & CrLf)
            End If
            If extendedAttributes Then
                ReportLogActivity(LogText("Capture.Extended.Attributes.Yes") & CrLf)
                CommandArgs &= " /ea"
            Else
                ReportLogActivity(LogText("Capture.Extended.Attributes.No") & CrLf)
            End If
            ReportLogActivity(CrLf & LogText("Capturing.Image"))
            Dim exitCode As Integer = RunProcess(GetOption(Of String)(CommonOptionKeys.DismProgram, ""), CommandArgs)
            ReportLogCurrTask(UiText("Progress.CaptureImage", "Gathering.Error.Level.Item"))
            ReportLogActivity(CrLf & LogText("Gathering.Error.Level"))
            Return ImageOperationResult.FromExitCode(exitCode, IsCancellationRequested)
        End Function

    End Class

End Namespace
