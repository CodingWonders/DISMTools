Imports System.IO
Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Applies an index of an image file to a directory or drive (operation 3)
    ''' </summary>
    ''' <remarks>Not supported by DISM 6.1 (Windows 7). Uses the common options DismProgram and DismVersionChecker</remarks>
    Public Class ApplyImageIO
        Inherits ImageOperation

        ''' <summary>
        ''' The image file to apply (String)
        ''' </summary>
        Public Const OptionSourceImg As String = "SourceImg"
        ''' <summary>
        ''' The index to apply (Integer)
        ''' </summary>
        Public Const OptionIndex As String = "Index"
        ''' <summary>
        ''' The directory or drive to apply the image to (String)
        ''' </summary>
        Public Const OptionDestinationDir As String = "DestinationDir"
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
        ''' The pattern of the split WIM (SWM) files. Empty if the image is not split (String)
        ''' </summary>
        Public Const OptionSwmPattern As String = "SwmPattern"
        ''' <summary>
        ''' Whether to validate the image for Trusted Desktop (Boolean)
        ''' </summary>
        Public Const OptionValidateForTrustedDesktop As String = "ValidateForTrustedDesktop"
        ''' <summary>
        ''' Whether to apply the image with WIMBoot configuration (Boolean)
        ''' </summary>
        Public Const OptionUseWimBoot As String = "UseWimBoot"
        ''' <summary>
        ''' Whether to apply the image in compact mode (Boolean)
        ''' </summary>
        Public Const OptionCompactMode As String = "CompactMode"
        ''' <summary>
        ''' Whether to apply extended attributes (Boolean)
        ''' </summary>
        Public Const OptionExtendedAttributes As String = "ExtendedAttributes"

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim sourceImg As String = GetOption(Of String)(OptionSourceImg, "")
            Dim index As Integer = GetOption(Of Integer)(OptionIndex, 1)
            Dim destinationDir As String = GetOption(Of String)(OptionDestinationDir, "")
            Dim checkIntegrity As Boolean = GetOption(Of Boolean)(OptionCheckIntegrity)
            Dim verify As Boolean = GetOption(Of Boolean)(OptionVerify)
            Dim reparsePointFix As Boolean = GetOption(Of Boolean)(OptionReparsePointFix)
            Dim swmPattern As String = GetOption(Of String)(OptionSwmPattern, "")
            Dim validateForTrustedDesktop As Boolean = GetOption(Of Boolean)(OptionValidateForTrustedDesktop)
            Dim useWimBoot As Boolean = GetOption(Of Boolean)(OptionUseWimBoot)
            Dim compactMode As Boolean = GetOption(Of Boolean)(OptionCompactMode)
            Dim extendedAttributes As Boolean = GetOption(Of Boolean)(OptionExtendedAttributes)
            Dim dismVersion As FileVersionInfo = GetDismVersion()

            DynaLog.LogMessage("Applying specified Windows image to the specified application directory...")
            DynaLog.LogMessage("- Image to apply: " & Quote & sourceImg & Quote)
            DynaLog.LogMessage("- Image index: " & index)
            DynaLog.LogMessage("- Application directory: " & Quote & destinationDir & Quote)
            DynaLog.LogMessage("- Verify image integrity? " & If(checkIntegrity, "Yes", "No"))
            DynaLog.LogMessage("- Check for file errors? " & If(verify, "Yes", "No"))
            DynaLog.LogMessage("- Use reparse point tag fix? " & If(reparsePointFix, "Yes", "No"))
            DynaLog.LogMessage("- SWM name pattern: " & Quote & swmPattern & Quote)
            DynaLog.LogMessage("- Validate image for Trusted Desktop? " & If(validateForTrustedDesktop, "Yes", "No (it may not be supported)"))
            DynaLog.LogMessage("- Apply with WIMBoot configuration? " & If(useWimBoot, "Yes", "No"))
            DynaLog.LogMessage("- Apply in compact mode? " & If(compactMode, "Yes", "No"))
            DynaLog.LogMessage("- Apply extended attributes (EAs)? " & If(extendedAttributes, "Yes", "No"))
            ReportLogAllTasks(UiText("Progress.ApplyImage", "ApplyingImage.Button"))
            ReportLogCurrTask(UiText("Progress.ApplyImage", "Applying.Image.Dest.Button"))
            ReportLogActivity(CrLf & LogText("Applying.Image") & CrLf & LogText("Options") & CrLf &
                              LogText("Source.Image.File") & sourceImg & CrLf &
                              LogText("Index.To.Apply") & index & CrLf &
                              LogText("Target.Directory") & destinationDir & CrLf)

            If dismVersion Is Nothing OrElse IsWindows7Dism(dismVersion) Then Return NotSupportedResult("apply-image")

            CommandArgs = "/logpath=" & Quote & Application.StartupPath & "\logs\" & GetCurrentDateAndTime(Now) & Quote & " /english /apply-image /imagefile=" & Quote & sourceImg & Quote & " /index=" & index
            ' Quotes are not used when applying to the root of a drive
            Dim destinationIsRooted As Boolean = Path.GetPathRoot(destinationDir) = destinationDir
            CommandArgs &= " /applydir=" & If(destinationIsRooted, destinationDir, Quote & destinationDir & Quote)
            If checkIntegrity Then
                ReportLogActivity(LogText("Verify.Image.Integrity.Yes") & CrLf)
                CommandArgs &= " /checkintegrity"
            Else
                ReportLogActivity(LogText("Verify.Image.Integrity.No") & CrLf)
            End If
            If verify Then
                ReportLogActivity(LogText("Check.For.File.Errors.Yes") & CrLf)
                CommandArgs &= " /verify"
            Else
                ReportLogActivity(LogText("Check.For.File.Errors.No") & CrLf)
            End If
            If reparsePointFix Then
                ReportLogActivity(LogText("Use.Reparse.Point.Tag.Fix.Yes") & CrLf)
            Else
                ReportLogActivity(LogText("Use.Reparse.Point.Tag.Fix.No") & CrLf)
                CommandArgs &= " /norpfix"
            End If
            If swmPattern = "" Then
                ReportLogActivity(LogText("Split.WIM.SWM.File.Pattern.Not.Specified.Not") & CrLf)
            Else
                ReportLogActivity(LogText("Split.WIM.SWM.File.Pattern") & swmPattern & CrLf)
                CommandArgs &= " /swmfile=" & swmPattern
            End If
            If validateForTrustedDesktop Then
                ReportLogActivity(LogText("Validate.For.Trusted.Desktop.Yes") & CrLf)
                CommandArgs &= " /confirmtrustedfile"
            Else
                ReportLogActivity(LogText("Validate.For.Trusted.Desktop.No.Not.Supported") & CrLf)
            End If
            If useWimBoot Then
                ReportLogActivity(LogText("Apply.Using.WIMBOOT.Configuration.Yes") & CrLf)
                CommandArgs &= " /wimboot"
            Else
                ReportLogActivity(LogText("Apply.Using.WIMBOOT.Configuration.No") & CrLf)
            End If
            If compactMode Then
                ReportLogActivity(LogText("Use.Compact.Mode.Yes") & CrLf)
                CommandArgs &= " /compact"
            Else
                ReportLogActivity(LogText("Use.Compact.Mode.No") & CrLf)
            End If
            If extendedAttributes Then
                ReportLogActivity(LogText("Apply.Using.Extended.Attributes.Yes") & CrLf)
                CommandArgs &= " /ea"
            Else
                ReportLogActivity(LogText("Apply.Using.Extended.Attributes.No") & CrLf)
            End If
            Dim exitCode As Integer = RunProcess(GetOption(Of String)(CommonOptionKeys.DismProgram, ""), CommandArgs)
            ReportLogCurrTask(UiText("Progress.ApplyImage", "Gathering.Error.Level.Item"))
            ReportLogActivity(CrLf & LogText("Gathering.Error.Level"))
            Return ImageOperationResult.FromExitCode(exitCode, IsCancellationRequested)
        End Function

    End Class

End Namespace
