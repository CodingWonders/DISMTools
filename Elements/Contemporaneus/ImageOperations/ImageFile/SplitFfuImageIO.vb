Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Splits an FFU file into SFU files (operation 19)
    ''' </summary>
    ''' <remarks>
    ''' Not supported by DISM 6.1 (Windows 7). DISM 6.2 and 6.3 use /split-ffu; DISM 10 uses /split-image, like the legacy code.
    ''' Uses the common options DismProgram, DismVersionChecker and BaseArgs
    ''' </remarks>
    Public Class SplitFfuImageIO
        Inherits ImageOperation

        ''' <summary>
        ''' The FFU file to split (String)
        ''' </summary>
        Public Const OptionSourceFile As String = "SourceFile"
        ''' <summary>
        ''' The maximum size of each SFU file, in MB (Integer)
        ''' </summary>
        Public Const OptionFileSize As String = "FileSize"
        ''' <summary>
        ''' The name and path of the first SFU file (String)
        ''' </summary>
        Public Const OptionTargetFile As String = "TargetFile"
        ''' <summary>
        ''' Whether to check the integrity of the image before splitting it (Boolean)
        ''' </summary>
        Public Const OptionCheckIntegrity As String = "CheckIntegrity"

        Public Overrides ReadOnly Property WritesOwnErrorLevel As Boolean
            Get
                Return True
            End Get
        End Property

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim sourceFile As String = GetOption(Of String)(OptionSourceFile, "")
            Dim fileSize As Integer = GetOption(Of Integer)(OptionFileSize, 0)
            Dim targetFile As String = GetOption(Of String)(OptionTargetFile, "")
            Dim checkIntegrity As Boolean = GetOption(Of Boolean)(OptionCheckIntegrity)
            Dim dismVersion As FileVersionInfo = GetDismVersion()

            DynaLog.LogMessage("Splitting the Windows FFU image...")
            DynaLog.LogMessage("- Source image file to split: " & Quote & sourceFile & Quote)
            DynaLog.LogMessage("- Maximum size of split images: " & fileSize & " MB")
            DynaLog.LogMessage("- Destination of SFU files: " & Quote & targetFile & Quote)
            DynaLog.LogMessage("- Check image integrity? " & If(checkIntegrity, "Yes", "No"))
            ReportLogAllTasks(UiText("Progress.SplitFfuImage", "SplittingImage.Button"))
            ReportLogCurrTask(UiText("Progress.SplitFfuImage", "Splitting.File.Button"))
            ReportLogActivity(CrLf & LogText("Splitting.FFU.File.Into.SFU.Files") & CrLf &
                              LogText("Source.Image.File.To.Split") & Quote & sourceFile & Quote & CrLf &
                              LogText("Maximum.Size.Of.The.Split.Images.In.MB") & fileSize & " MB" & CrLf &
                              LogText("Name.And.Path.Of.The.Target.SFU.File") & Quote & targetFile & Quote & CrLf &
                              LogText("Check.Integrity.Before.Splitting.This.Image") & If(checkIntegrity, LogText("Yes"), LogText("No")) & CrLf & CrLf &
                              LogText("Do.Note.That.If.The.Image.Contains.A") & CrLf)

            ' The Windows 7 version of DISM doesn't allow this action
            If dismVersion Is Nothing OrElse IsWindows7Dism(dismVersion) Then Return NotSupportedResult("split-ffu")

            Dim splitCommand As String = If(dismVersion.ProductMajorPart = 6, " /split-ffu", " /split-image")
            CommandArgs = GetOption(Of String)(CommonOptionKeys.BaseArgs, "") & splitCommand & " /imagefile=" & Quote & sourceFile & Quote & " /sfufile=" & Quote & targetFile & Quote & " /filesize=" & fileSize & If(checkIntegrity, " /checkintegrity", "")
            Dim exitCode As Integer = RunProcess(GetOption(Of String)(CommonOptionKeys.DismProgram, ""), CommandArgs)
            ReportInlineErrorLevel(exitCode)
            Return ImageOperationResult.FromExitCode(exitCode, IsCancellationRequested)
        End Function

    End Class

End Namespace
