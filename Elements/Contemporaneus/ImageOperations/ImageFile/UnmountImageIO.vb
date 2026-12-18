Imports System.Threading.Tasks
Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Unmounts a Windows image, saving or discarding its changes (operation 21)
    ''' </summary>
    ''' <remarks>
    ''' This operation cannot be cancelled: interrupting an unmount can leave the image in an inconsistent state, so it always runs to the end.
    ''' </remarks>
    Public Class UnmountImageIO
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
        ''' The mount directory of the image to unmount (String). The host sets it to the project mount directory or to another mount directory
        ''' </summary>
        Public Const OptionUnmountDir As String = "UnmountDir"
        ''' <summary>
        ''' What to do with the changes: 0 to save them, 1 to discard them (Integer)
        ''' </summary>
        Public Const OptionUnmountOperation As String = "UnmountOperation"
        ''' <summary>
        ''' Whether to check the integrity of the image before saving changes (Boolean)
        ''' </summary>
        Public Const OptionCheckIntegrity As String = "CheckIntegrity"
        ''' <summary>
        ''' Whether to save the changes to a new index (Boolean)
        ''' </summary>
        Public Const OptionAppend As String = "Append"
        ''' <summary>
        ''' The index of the mounted image. Only used for logging (Integer)
        ''' </summary>
        Public Const OptionImgIndex As String = "ImgIndex"
        ''' <summary>
        ''' Whether to unmount the image discarding changes when they cannot be saved (Boolean). Only used when saving changes
        ''' </summary>
        ''' <remarks>Without this, an image whose changes cannot be saved stays mounted</remarks>
        Public Const OptionDiscardOnCommitFailure As String = "DiscardOnCommitFailure"

        ''' <summary>
        ''' The value of the UnmountOperation option that saves changes
        ''' </summary>
        Public Const UnmountOperationCommit As Integer = 0
        ''' <summary>
        ''' The value of the UnmountOperation option that discards changes
        ''' </summary>
        Public Const UnmountOperationDiscard As Integer = 1

        Public Overrides ReadOnly Property SupportsCancellation As Boolean
            Get
                Return False
            End Get
        End Property

        Public Overrides Function GetChangeMountDirectory() As String
            Return GetOption(Of String)(OptionUnmountDir, GetOption(Of String)(CommonOptionKeys.MountDir, ""))
        End Function

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim unmountDir As String = GetOption(Of String)(OptionUnmountDir, GetOption(Of String)(CommonOptionKeys.MountDir, ""))
            Dim unmountOperation As Integer = GetOption(Of Integer)(OptionUnmountOperation, UnmountOperationDiscard)
            Dim checkIntegrity As Boolean = GetOption(Of Boolean)(OptionCheckIntegrity)
            Dim saveToNewIndex As Boolean = GetOption(Of Boolean)(OptionAppend)
            Dim imgIndex As Integer = GetOption(Of Integer)(OptionImgIndex, 1)
            Dim discardOnCommitFailure As Boolean = GetOption(Of Boolean)(OptionDiscardOnCommitFailure)
            Dim dismVersion As FileVersionInfo = GetDismVersion()

            DynaLog.LogMessage("Unmounting the Windows image...")
            DynaLog.LogMessage("- Mount directory of image to unmount: " & Quote & unmountDir & Quote)
            DynaLog.LogMessage("- Image index: " & imgIndex)
            DynaLog.LogMessage("- Unmount operation: " & unmountOperation)
            DynaLog.LogMessage("  - Check image integrity before committing changes? " & If(checkIntegrity, "Yes", "No"))
            DynaLog.LogMessage("  - Append changes to new index? " & If(saveToNewIndex, "Yes", "No"))
            ReportLogAllTasks(UiText("Progress.UnmountImage", "UnmountingImage.Button"))
            ReportLogCurrTask(UiText("Progress.UnmountImage", "Unmounting.ImageFile.Button"))
            ReportLogActivity(CrLf & LogText("Unmounting.Image.File.From.Mount.Point") & CrLf &
                              LogText("Mount.Directory") & unmountDir & CrLf &
                              LogText("Image.Index") & imgIndex)

            If dismVersion Is Nothing Then Return NotSupportedResult("unmount-image")

            ' Windows 7 (DISM 6.1) uses /unmount-wim. Newer versions use /unmount-image
            CommandArgs = "/logpath=" & Quote & Application.StartupPath & "\logs\" & GetCurrentDateAndTime(Now) & Quote & If(IsWindows7Dism(dismVersion), " /english /unmount-wim", " /english /unmount-image") & " /mountdir=" & Quote & unmountDir & Quote
            If unmountOperation = UnmountOperationCommit Then
                ReportLogActivity(CrLf & LogText("Unmount.Operation.Commit"))
                CommandArgs &= " /commit"
                If checkIntegrity Then
                    ReportLogActivity(CrLf & LogText("Check.Image.Integrity.Yes"))
                    CommandArgs &= " /checkintegrity"
                Else
                    ReportLogActivity(CrLf & LogText("Check.Image.Integrity.No"))
                End If
                If saveToNewIndex Then
                    ReportLogActivity(CrLf & LogText("Append.Changes.To.New.Index.Yes"))
                    CommandArgs &= " /append"
                Else
                    ReportLogActivity(CrLf & LogText("Append.Changes.To.New.Index.No"))
                End If
            Else
                ReportLogActivity(CrLf & LogText("Unmount.Operation.Discard"))
                CommandArgs &= " /discard"
            End If

            Dim dismProgram As String = GetOption(Of String)(CommonOptionKeys.DismProgram, "")
            Dim exitCode As Integer = RunProcess(dismProgram, CommandArgs)
            ReportLogCurrTask(UiText("Progress.UnmountImage", "Gathering.Error.Level.Item"))
            ReportLogActivity(CrLf & LogText("Gathering.Error.Level"))

            If exitCode <> 0 AndAlso unmountOperation = UnmountOperationCommit AndAlso discardOnCommitFailure Then
                ' Write the error level of the first attempt. The host writes the one of the second attempt
                ReportErrorLevel(exitCode)
                DynaLog.LogMessage("Could not save changes to the image. Unmounting image whilst discarding changes...")
                ReportLogActivity(CrLf & CrLf & LogText("Could.Not.Commit.Changes.To.The.Image.Discarding"))
                ReportLogCurrTask(UiText("Progress.UnmountImage", "Unmounting.ImageFile.Button"))
                CommandArgs = "/logpath=" & Quote & Application.StartupPath & "\logs\" & GetCurrentDateAndTime(Now) & Quote & If(IsWindows7Dism(dismVersion), " /english /unmount-wim", " /english /unmount-image") & " /mountdir=" & Quote & unmountDir & Quote & " /discard"
                exitCode = RunProcess(dismProgram, CommandArgs)
                ReportLogCurrTask(UiText("Progress.UnmountImage", "Gathering.Error.Level.Item"))
                ReportLogActivity(CrLf & LogText("Gathering.Error.Level"))
                If exitCode <> 0 Then DynaLog.LogMessage("Could not unmount the image.")
            End If
            Return ImageOperationResult.FromExitCode(exitCode)
        End Function

        ''' <summary>
        ''' Removes the image from the project, if it was the image of the project, and refreshes the mounted images
        ''' </summary>
        Public Overrides Async Function OnCompletedAsync(Result As ImageOperationResult, Host As IImageOperationCompletionHost) As Task
            Dim unmountDir As String = GetOption(Of String)(OptionUnmountDir, GetOption(Of String)(CommonOptionKeys.MountDir, ""))
            If Host.IsProjectLoaded AndAlso String.Equals(unmountDir, Host.ProjectMountDir, StringComparison.OrdinalIgnoreCase) Then
                DynaLog.LogMessage("Updating project configuration and saving project...")
                Host.SetBackgroundProcesses(0, True, True)
                Host.UpdateProjectProperties(False, False)
                Host.ProjectMountDir = "N/A"
                ' This is a crucial change, so save things immediately
                Host.SaveProject()
                Host.ResetMountedImageState()
            End If
            DynaLog.LogMessage("Refreshing mounted image lists...")
            Await Host.RefreshMountedImagesAsync()
        End Function

    End Class

End Namespace
