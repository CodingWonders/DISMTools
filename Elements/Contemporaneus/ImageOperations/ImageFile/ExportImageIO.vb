Imports System.IO
Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Exports an index of an image file to another image file (operation 10)
    ''' </summary>
    ''' <remarks>Not supported by DISM 6.1 (Windows 7). Uses the common options DismProgram, DismVersionChecker and BaseArgs</remarks>
    Public Class ExportImageIO
        Inherits ImageOperation

        ''' <summary>
        ''' The image file to export from (String)
        ''' </summary>
        Public Const OptionSourceImage As String = "SourceImage"
        ''' <summary>
        ''' The index to export (Integer)
        ''' </summary>
        Public Const OptionSourceIndex As String = "SourceIndex"
        ''' <summary>
        ''' The image file to export to (String)
        ''' </summary>
        Public Const OptionDestinationImage As String = "DestinationImage"
        ''' <summary>
        ''' Whether to give the exported index a custom name (Boolean)
        ''' </summary>
        Public Const OptionUseCustomName As String = "UseCustomName"
        ''' <summary>
        ''' The custom name of the exported index (String)
        ''' </summary>
        Public Const OptionDestinationName As String = "DestinationName"
        ''' <summary>
        ''' The compression type: 0 for none, 1 for fast, 2 for maximum, 3 for recovery (ESD) (Integer)
        ''' </summary>
        Public Const OptionCompressType As String = "CompressType"
        ''' <summary>
        ''' Whether to mark the exported index as bootable (Boolean)
        ''' </summary>
        Public Const OptionBootable As String = "Bootable"
        ''' <summary>
        ''' Whether to export the image with WIMBoot configuration (Boolean)
        ''' </summary>
        Public Const OptionUseWimBoot As String = "UseWimBoot"
        ''' <summary>
        ''' Whether to check the integrity of the image before exporting it (Boolean)
        ''' </summary>
        Public Const OptionCheckIntegrity As String = "CheckIntegrity"

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim sourceImage As String = GetOption(Of String)(OptionSourceImage, "")
            Dim sourceIndex As Integer = GetOption(Of Integer)(OptionSourceIndex, 1)
            Dim destinationImage As String = GetOption(Of String)(OptionDestinationImage, "")
            Dim useCustomName As Boolean = GetOption(Of Boolean)(OptionUseCustomName)
            Dim destinationName As String = GetOption(Of String)(OptionDestinationName, "")
            Dim compressType As Integer = GetOption(Of Integer)(OptionCompressType, 2)
            Dim bootable As Boolean = GetOption(Of Boolean)(OptionBootable)
            Dim useWimBoot As Boolean = GetOption(Of Boolean)(OptionUseWimBoot)
            Dim checkIntegrity As Boolean = GetOption(Of Boolean)(OptionCheckIntegrity)
            Dim dismVersion As FileVersionInfo = GetDismVersion()

            DynaLog.LogMessage("Exporting specified Windows image...")
            DynaLog.LogMessage("- Source image to export: " & Quote & sourceImage & Quote)
            DynaLog.LogMessage("- Source index to export: " & sourceIndex)
            DynaLog.LogMessage("- Destination image file: " & Quote & destinationImage & Quote)
            DynaLog.LogMessage("- Will a custom name be used? " & If(useCustomName, "Yes", "No"))
            If useCustomName Then
                DynaLog.LogMessage("  The custom name for the destination image file will be " & Quote & destinationName & Quote)
            Else
                DynaLog.LogMessage("  The name of the source index will be used by the destination image file")
            End If
            DynaLog.LogMessage("- Compression type: " & compressType)
            DynaLog.LogMessage("- Mark the image as bootable? " & If(bootable, "Yes", "No"))
            DynaLog.LogMessage("- Use WIMBoot configuration? " & If(useWimBoot, "Yes", "No"))
            DynaLog.LogMessage("- Check image integrity? " & If(checkIntegrity, "Yes", "No"))
            ReportLogAllTasks(UiText("Progress.ExportImage", "ExportingImage.Button"))
            ReportLogCurrTask(UiText("Progress.ExportImage", "Exporting.Image.Button"))
            ReportLogActivity(CrLf & LogText("Exporting.The.Specified.Image.To.A.Destination.Image") & CrLf & LogText("Options") & CrLf &
                              LogText("Source.Image.File") & sourceImage & CrLf &
                              LogText("Source.Image.Index") & sourceIndex & CrLf &
                              LogText("Destination.Image.File") & destinationImage & CrLf &
                              If(useCustomName, LogText("Destination.Image.Name") & destinationName, ""))
            Select Case compressType
                Case 0
                    ReportLogActivity(CrLf & LogText("Compression.Type.No.Compression"))
                Case 1
                    ReportLogActivity(CrLf & LogText("Compression.Type.Fast.Compression"))
                Case 2
                    ReportLogActivity(CrLf & LogText("Compression.Type.Maximum.Compression"))
                Case 3
                    ReportLogActivity(CrLf & LogText("Compression.Type.ESD.Conversion.Recovery"))
            End Select
            ReportLogActivity(CrLf & LogText("Mark.The.Image.As.Bootable") & If(bootable, LogText("Yes"), LogText("No")) & CrLf &
                              LogText("Append.Image.With.WIMBOOT.Configuration") & If(useWimBoot, LogText("Yes"), LogText("No")) & CrLf &
                              LogText("Check.Image.Integrity.Before.Exporting.The.Image") & If(checkIntegrity, LogText("Yes"), LogText("No")))
            ' Explain why all SWM files are marked for export
            DynaLog.LogMessage("Extension of source image file: " & Path.GetExtension(sourceImage))
            If Path.GetExtension(sourceImage).EndsWith("swm", StringComparison.OrdinalIgnoreCase) Then
                DynaLog.LogMessage("We are dealing with SWM files. Showing why we mark all of them for export...")
                ReportLogActivity(CrLf & CrLf & LogText("NOTE.The.Source.Image.Contains.An.Asterisk.Sign"))
            End If

            If dismVersion Is Nothing OrElse IsWindows7Dism(dismVersion) Then Return NotSupportedResult("export-image")

            CommandArgs = GetOption(Of String)(CommonOptionKeys.BaseArgs, "") & " /export-image /sourceimagefile=" & Quote & sourceImage & Quote & " /sourceindex=" & sourceIndex & " /destinationimagefile=" & Quote & destinationImage & Quote
            If useCustomName Then CommandArgs &= " /destinationname=" & Quote & destinationName & Quote
            Select Case compressType
                Case 0
                    CommandArgs &= " /compress:none"
                Case 1
                    CommandArgs &= " /compress:fast"
                Case 2
                    CommandArgs &= " /compress:max"
                Case 3
                    CommandArgs &= " /compress:recovery"
            End Select
            If bootable Then CommandArgs &= " /bootable"
            If useWimBoot Then CommandArgs &= " /wimboot"
            If checkIntegrity Then CommandArgs &= " /checkintegrity"
            Dim exitCode As Integer = RunProcess(GetOption(Of String)(CommonOptionKeys.DismProgram, ""), CommandArgs)
            ReportLogCurrTask(UiText("Progress.ExportImage", "Gathering.Error.Level.Item"))
            ReportLogActivity(CrLf & LogText("Gathering.Error.Level"))
            Return ImageOperationResult.FromExitCode(exitCode, IsCancellationRequested)
        End Function

    End Class

End Namespace
