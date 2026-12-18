Imports System.Threading.Tasks
Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Removes volume images (indexes) from an image file, by name (operation 9)
    ''' </summary>
    ''' <remarks>
    ''' When the image file is mounted, the caller queues an unmount step (21) before this one. Uses the common options
    ''' DismProgram and DismVersionChecker. Cancellation is checked before each volume image.
    ''' </remarks>
    Public Class RemoveVolumeImagesIO
        Inherits ImageOperation

        ''' <summary>
        ''' The image file to remove volume images from (String)
        ''' </summary>
        Public Const OptionSourceImg As String = "SourceImg"
        ''' <summary>
        ''' The names of the volume images to remove (List(Of String))
        ''' </summary>
        Public Const OptionImageNames As String = "ImageNames"
        ''' <summary>
        ''' Whether to check the integrity of the image (Boolean)
        ''' </summary>
        Public Const OptionCheckIntegrity As String = "CheckIntegrity"
        Public Overrides ReadOnly Property WritesOwnErrorLevel As Boolean
            Get
                ' The error level of each volume image is written as it is removed
                Return True
            End Get
        End Property

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim sourceImg As String = GetOption(Of String)(OptionSourceImg, "")
            Dim imageNames As List(Of String) = GetOption(Of List(Of String))(OptionImageNames, New List(Of String))
            Dim checkIntegrity As Boolean = GetOption(Of Boolean)(OptionCheckIntegrity)
            Dim dismProgram As String = GetOption(Of String)(CommonOptionKeys.DismProgram, "")

            DynaLog.LogMessage("Preparing to remove volume images from the specified Windows image file...")
            ReportLogAllTasks(UiText("Progress.RemoveVolumes", "DeletingImages.Button"))
            ReportLogCurrTask(UiText("Progress.RemoveVolumes", "Prepare.Remove.Button"))
            DynaLog.LogMessage("Source image to remove indexes from: " & Quote & sourceImg & Quote)
            ReportLogActivity(CrLf & LogText("Removing.Volume.Images.From.File") & CrLf &
                              LogText("Options") & CrLf &
                              LogText("Source.Image") & sourceImg & CrLf)
            If checkIntegrity Then
                ReportLogActivity(LogText("Check.Image.Integrity.Yes"))
            Else
                ReportLogActivity(LogText("Check.Image.Integrity.No"))
            End If
            ReportLogActivity(CrLf & LogText("Removing.Volume.Images") & CrLf)

            Dim result As ImageOperationResult = ImageOperationResult.Succeeded()
            For idx As Integer = 0 To imageNames.Count - 1
                ThrowIfCancelled()
                Dim imageName As String = imageNames(idx)
                DynaLog.LogMessage("Volume image to remove: " & Quote & imageName & Quote)
                ReportItemStarted(idx + 1, imageNames.Count)
                ReportLogCurrTask(UiTextFormat("Progress.RemoveVolumes", "Volume.Image.Item", imageName))
                ReportLogActivity(CrLf & "- " & imageName & "...")
                CommandArgs = "/logpath=" & Quote & Application.StartupPath & "\logs\" & GetCurrentDateAndTime(Now) & Quote & " /english /delete-image /imagefile=" & Quote & sourceImg & Quote & " /name=" & Quote & imageName & Quote
                If checkIntegrity Then CommandArgs &= " /checkintegrity"
                Dim exitCode As Integer = RunProcess(dismProgram, CommandArgs)
                ReportInlineErrorLevel(exitCode, False)
                result.ItemErrorCodes.Add(FormatErrorCode(exitCode))
                RecordItemResult(result, imageName, exitCode)
                If exitCode = 0 Then
                    result.SuccessfulItems += 1
                Else
                    result.FailedItems += 1
                    ' Report the last error, so a failure of any volume image is reported (the legacy code only reported the last one)
                    result.ExitCode = exitCode
                    result.Status = If(IsCancellationRequested, ImageOperationStatus.Cancelled, ImageOperationStatus.Failed)
                    If result.Status = ImageOperationStatus.Cancelled Then Exit For
                End If
            Next
            DynaLog.LogMessage("Volume images removed: " & result.SuccessfulItems & ". Volume images that could not be removed: " & result.FailedItems)
            ReportProgress(1, 1)
            Return result
        End Function

        ''' <summary>
        ''' Explains how to mount the remaining volume images
        ''' </summary>
        Public Overrides Function OnCompletedAsync(Result As ImageOperationResult, Host As IImageOperationCompletionHost) As Task
            If Host.RunSucceeded Then
                Host.AppendLog(CrLf & LogText("The.Volume.Images.Have.Been.Deleted.If.You") & Quote & LogText("Mount.Image") & Quote & LogText("Option.Or.Use.This.Command.If.You.Want") & CrLf &
                               LogText("DISM.Mount.Image.Imagefile") & Quote & GetOption(Of String)(OptionSourceImg, "") & Quote & LogText("Index.Preferred.Index.Mountdir.Preferred.Mountpoint"))
            End If
            Return CompletedTask()
        End Function

    End Class

End Namespace
