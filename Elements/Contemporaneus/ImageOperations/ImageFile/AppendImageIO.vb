Imports System.IO
Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Captures a directory or drive and appends it to an existing image file as a new index (operation 1)
    ''' </summary>
    ''' <remarks>Not supported by DISM 6.1 (Windows 7). Uses the common options DismProgram and DismVersionChecker</remarks>
    Public Class AppendImageIO
        Inherits ImageOperation

        ''' <summary>
        ''' The directory or drive to capture (String)
        ''' </summary>
        Public Const OptionSourceDir As String = "SourceDir"
        ''' <summary>
        ''' The image file to append the new index to (String)
        ''' </summary>
        Public Const OptionDestinationImage As String = "DestinationImage"
        ''' <summary>
        ''' The name of the new index (String)
        ''' </summary>
        Public Const OptionName As String = "Name"
        ''' <summary>
        ''' The description of the new index. Can be empty (String)
        ''' </summary>
        Public Const OptionDescription As String = "Description"
        ''' <summary>
        ''' A WIMScript configuration list file with exclusions. Can be empty (String)
        ''' </summary>
        Public Const OptionWimScriptConfig As String = "WimScriptConfig"
        ''' <summary>
        ''' Whether to append the image with WIMBoot configuration (Boolean)
        ''' </summary>
        Public Const OptionUseWimBoot As String = "UseWimBoot"
        ''' <summary>
        ''' Whether to mark the new index as bootable (Boolean)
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
        ''' Whether to capture extended attributes (Boolean)
        ''' </summary>
        Public Const OptionExtendedAttributes As String = "ExtendedAttributes"

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim sourceDir As String = GetOption(Of String)(OptionSourceDir, "")
            Dim destinationImage As String = GetOption(Of String)(OptionDestinationImage, "")
            Dim imageName As String = GetOption(Of String)(OptionName, "")
            Dim imageDescription As String = GetOption(Of String)(OptionDescription, "")
            Dim wimScriptConfig As String = GetOption(Of String)(OptionWimScriptConfig, "")
            Dim useWimBoot As Boolean = GetOption(Of Boolean)(OptionUseWimBoot)
            Dim bootable As Boolean = GetOption(Of Boolean)(OptionBootable)
            Dim checkIntegrity As Boolean = GetOption(Of Boolean)(OptionCheckIntegrity)
            Dim verify As Boolean = GetOption(Of Boolean)(OptionVerify)
            Dim reparsePointFix As Boolean = GetOption(Of Boolean)(OptionReparsePointFix)
            Dim extendedAttributes As Boolean = GetOption(Of Boolean)(OptionExtendedAttributes)
            Dim dismVersion As FileVersionInfo = GetDismVersion()

            DynaLog.LogMessage("Appending mount directory to the target image...")
            ' Quotes are not used when appending an entire drive
            Dim useQuotes As Boolean = Not Path.GetPathRoot(sourceDir) = sourceDir
            DynaLog.LogMessage("Should quotes be used? " & If(useQuotes, "Yes", "No"))
            If Not useQuotes Then DynaLog.LogMessage("An entire drive will be appended to the target image.")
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
            ReportLogAllTasks(UiText("Progress.AppendImage", "AppendingImage.Button"))
            ReportLogCurrTask(UiText("Progress.AppendImage", "Appending.Mount.Dir.Button"))
            ReportLogActivity(CrLf & LogText("Appending.Mount.Directory.To.Specified.Target.Image") & CrLf & LogText("Options") & CrLf &
                              LogText("Source.Image.Directory") & sourceDir & CrLf &
                              LogText("Destination.Image.File") & destinationImage & CrLf &
                              LogText("Destination.Image.Name") & imageName & CrLf &
                              LogText("Destination.Image.Description") & If(imageDescription = "", LogText("None.Specified"), imageDescription) & CrLf)
            Dim useWimScriptConfig As Boolean = False
            If wimScriptConfig = "" Then
                DynaLog.LogMessage("No configuration list file has been specified.")
                ReportLogActivity(LogText("Configuration.List.File.Not.Specified") & CrLf)
            Else
                DynaLog.LogMessage("A configuration list file has been specified. Checking if it exists...")
                ReportLogActivity(LogText("Configuration.List.File") & Quote & wimScriptConfig & Quote & CrLf)
                ' The file may have been deleted after being specified
                useWimScriptConfig = File.Exists(wimScriptConfig)
                If Not useWimScriptConfig Then
                    DynaLog.LogMessage("The configuration list file does not exist in the file system and will be skipped.")
                    ReportLogActivity(LogText("WARNING.The.Configuration.List.File.Does.Not.Exist") & CrLf)
                End If
            End If
            ReportLogActivity(LogText("Append.Image.With.WIMBOOT.Configuration") & If(useWimBoot, LogText("Yes"), LogText("No")) & CrLf &
                              LogText("Make.Image.Bootable") & If(bootable, LogText("Yes"), LogText("No")) & CrLf &
                              LogText("Verify.Image.Integrity") & If(checkIntegrity, LogText("Yes"), LogText("No")) & CrLf &
                              LogText("Check.For.File.Errors") & If(verify, LogText("Yes"), LogText("No")) & CrLf &
                              LogText("Use.The.Reparse.Point.Tag.Fix") & If(reparsePointFix, LogText("Yes"), LogText("No")) & CrLf &
                              LogText("Capture.Extended.Attributes") & If(extendedAttributes, LogText("Yes"), LogText("No")))

            If dismVersion Is Nothing OrElse IsWindows7Dism(dismVersion) Then Return NotSupportedResult("append-image")

            CommandArgs = "/logpath=" & Quote & Application.StartupPath & "\logs\" & GetCurrentDateAndTime(Now) & Quote & " /english /append-image /imagefile=" & Quote & destinationImage & Quote & " /capturedir=" & If(useQuotes, Quote, "") & sourceDir & If(useQuotes, Quote, "") & " /name=" & Quote & imageName & Quote
            If imageDescription <> "" Then
                DynaLog.LogMessage("A description has been provided.")
                CommandArgs &= " /description=" & Quote & imageDescription & Quote
            End If
            If useWimScriptConfig Then
                DynaLog.LogMessage("A configuration list file has been specified and exists in the file system.")
                CommandArgs &= " /configfile=" & Quote & wimScriptConfig & Quote
            End If
            If bootable Then CommandArgs &= " /bootable"
            If useWimBoot Then CommandArgs &= " /wimboot"
            If checkIntegrity Then CommandArgs &= " /checkintegrity"
            If verify Then CommandArgs &= " /verify"
            If Not reparsePointFix Then CommandArgs &= " /norpfix"
            If extendedAttributes Then CommandArgs &= " /EA"
            Dim exitCode As Integer = RunProcess(GetOption(Of String)(CommonOptionKeys.DismProgram, ""), CommandArgs)
            ReportLogCurrTask(UiText("Progress.AppendImage", "Gathering.Error.Level.Item"))
            ReportLogActivity(CrLf & LogText("Gathering.Error.Level"))
            Return ImageOperationResult.FromExitCode(exitCode, IsCancellationRequested)
        End Function

    End Class

End Namespace
