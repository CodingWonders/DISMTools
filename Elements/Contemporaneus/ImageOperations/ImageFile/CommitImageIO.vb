Imports System.Threading.Tasks
Imports System.IO
Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Saves the changes of a mounted image (operation 8)
    ''' </summary>
    ''' <remarks>
    ''' FFU images cannot be committed directly. For them, this operation declares four prerequisite steps instead: capture
    ''' the mounted disk to a temporary FFU file (5), unmount the image discarding changes (21), replace the original FFU file
    ''' with the captured one (998), and mount it again (15). The first three stop the run if they fail, so the changes are
    ''' never discarded unless they have been captured. The commit step itself is then skipped.
    ''' This operation cannot be cancelled.
    ''' </remarks>
    Public Class CommitImageIO
        Inherits ImageOperation

        ''' <summary>
        ''' This operation changes the image mounted at its mount directory, so it is recorded in the change history of the project
        ''' </summary>
        Public Overrides ReadOnly Property ChangeTarget As ImageChangeTarget
            Get
                Return ImageChangeTarget.ServicedImage
            End Get
        End Property

        ''' <summary>
        ''' The image file of the mounted image (String). Used to detect FFU images
        ''' </summary>
        Public Const OptionImageFile As String = "ImageFile"
        ''' <summary>
        ''' The path of the disk on which an FFU image is mounted (String)
        ''' </summary>
        Public Const OptionFfuMountDiskPath As String = "FfuMountDiskPath"
        ''' <summary>
        ''' The name of the mounted image (String). Used when capturing FFU images
        ''' </summary>
        Public Const OptionImageName As String = "ImageName"
        ''' <summary>
        ''' The description of the mounted image (String). Used when capturing FFU images
        ''' </summary>
        Public Const OptionImageDescription As String = "ImageDescription"

        Public Overrides ReadOnly Property SupportsCancellation As Boolean
            Get
                Return False
            End Get
        End Property

        Public Overrides ReadOnly Property WritesOwnErrorLevel As Boolean
            Get
                ' Nothing is run for FFU images, so there is no error level to write
                Return IsFfuImage()
            End Get
        End Property

        ''' <summary>
        ''' Determines whether the mounted image is an FFU image
        ''' </summary>
        Private Function IsFfuImage() As Boolean
            Dim imageFile As String = GetOption(Of String)(OptionImageFile, "")
            If String.IsNullOrEmpty(imageFile) Then Return False
            Return Path.GetExtension(imageFile).Equals(".ffu", StringComparison.OrdinalIgnoreCase)
        End Function

        Public Overrides Function GetPrerequisiteSteps() As List(Of ImageOperationStep)
            Dim steps As New List(Of ImageOperationStep)
            If Not IsFfuImage() Then Return steps

            Dim imageFile As String = GetOption(Of String)(OptionImageFile, "")
            Dim mountDir As String = GetOption(Of String)(CommonOptionKeys.MountDir, "")
            Dim tempFfuPath As String = Path.Combine(Path.GetTempPath(), String.Format("capturedFFU_{0}.ffu", New Random().Next(Integer.MaxValue)))
            DynaLog.LogMessage("The mounted image is an FFU image. It will be captured to " & Quote & tempFfuPath & Quote & ", unmounted, replaced, and mounted again.")

            ' Capture the mounted disk to a temporary FFU file
            steps.Add(New ImageOperationStep(5, New Dictionary(Of String, Object) From {
                                                    {CaptureFfuImageIO.OptionSourceDrive, GetOption(Of String)(OptionFfuMountDiskPath, "")},
                                                    {CaptureFfuImageIO.OptionDestinationImage, tempFfuPath},
                                                    {CaptureFfuImageIO.OptionName, GetOption(Of String)(OptionImageName, "")},
                                                    {CaptureFfuImageIO.OptionDescription, GetOption(Of String)(OptionImageDescription, "")},
                                                    {CaptureFfuImageIO.OptionCompressType, 1}
                                                }, False))
            ' Unmount the image, discarding changes (they are in the captured file now)
            steps.Add(New ImageOperationStep(21, New Dictionary(Of String, Object) From {
                                                     {UnmountImageIO.OptionUnmountDir, mountDir},
                                                     {UnmountImageIO.OptionUnmountOperation, UnmountImageIO.UnmountOperationDiscard},
                                                     {UnmountImageIO.OptionCheckIntegrity, False},
                                                     {UnmountImageIO.OptionAppend, False},
                                                     {UnmountImageIO.OptionImgIndex, 1}
                                                 }, False))
            ' Replace the original FFU file with the captured one
            steps.Add(New ImageOperationStep(998, New Dictionary(Of String, Object) From {
                                                      {ReplaceFfuFileIO.OptionSourceFfu, tempFfuPath},
                                                      {ReplaceFfuFileIO.OptionDestinationFfu, imageFile}
                                                  }, False))
            ' Mount the image again
            steps.Add(New ImageOperationStep(15, New Dictionary(Of String, Object) From {
                                                     {MountImageIO.OptionSourceImg, imageFile},
                                                     {MountImageIO.OptionImgIndex, 1},
                                                     {MountImageIO.OptionIsReadOnly, False},
                                                     {MountImageIO.OptionIsOptimized, False},
                                                     {MountImageIO.OptionIsIntegrityTested, False},
                                                     {CommonOptionKeys.MountDir, mountDir}
                                                 }))
            Return steps
        End Function

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim mountDir As String = GetOption(Of String)(CommonOptionKeys.MountDir, "")
            Dim dismVersion As FileVersionInfo = GetDismVersion()

            DynaLog.LogMessage("Saving changes to the Windows image...")
            ReportLogAllTasks(UiText("Progress.CommitImage", "CommittingImage.Button"))
            ReportLogCurrTask(UiText("Progress.CommitImage", "Saving.Changes.Image.Button"))

            If IsFfuImage() Then
                ' The prerequisite steps have already saved the changes
                DynaLog.LogMessage("The changes of the FFU image have been saved by the previous steps.")
                Return ImageOperationResult.Skipped()
            End If

            ReportLogActivity(CrLf & LogText("Saving.Changes") & CrLf & LogText("Options") & CrLf &
                              LogText("Mount.Directory") & mountDir)

            If dismVersion Is Nothing Then Return NotSupportedResult("commit-image")

            ' Windows 7 (DISM 6.1) uses /commit-wim. Newer versions use /commit-image
            CommandArgs = "/logpath=" & Quote & Application.StartupPath & "\logs\" & GetCurrentDateAndTime(Now) & Quote & If(IsWindows7Dism(dismVersion), " /english /commit-wim", " /english /commit-image") & " /mountdir=" & Quote & mountDir & Quote
            Dim exitCode As Integer = RunProcess(GetOption(Of String)(CommonOptionKeys.DismProgram, ""), CommandArgs)
            ReportLogCurrTask(UiText("Progress.CommitImage", "Gathering.Error.Level.Item"))
            ReportLogActivity(CrLf & LogText("Gathering.Error.Level"))
            Return ImageOperationResult.FromExitCode(exitCode)
        End Function

        ''' <summary>
        ''' Saves the project
        ''' </summary>
        Public Overrides Function OnCompletedAsync(Result As ImageOperationResult, Host As IImageOperationCompletionHost) As Task
            DynaLog.LogMessage("Changes have been successfully saved to the Windows image. Saving project...")
            Host.SaveProject()
            Return CompletedTask()
        End Function

    End Class

End Namespace
