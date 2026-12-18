Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Switches the index of a mounted image: unmounts it and mounts another index of the same image file (operation 996)
    ''' </summary>
    ''' <remarks>
    ''' This operation only shows the options. The work is done by two follow-up steps:
    ''' - Unmount (21), saving or discarding changes. If saving changes fails, the image is unmounted discarding them. This step stops the run if it fails
    ''' - Mount (15) the target index in the same mount directory
    ''' </remarks>
    Public Class SwitchIndexesIO
        Inherits ImageOperation

        ''' <summary>
        ''' The image file whose index is switched (String)
        ''' </summary>
        Public Const OptionSourceImg As String = "SourceImg"
        ''' <summary>
        ''' The mount directory of the image (String)
        ''' </summary>
        Public Const OptionTargetMountDir As String = "TargetMountDir"
        ''' <summary>
        ''' The index that is mounted now (Integer)
        ''' </summary>
        Public Const OptionSourceIndex As String = "SourceIndex"
        ''' <summary>
        ''' The index to mount (Integer)
        ''' </summary>
        Public Const OptionTargetIndex As String = "TargetIndex"
        ''' <summary>
        ''' The name of the index to mount. Only used for logging (String)
        ''' </summary>
        Public Const OptionTargetIndexName As String = "TargetIndexName"
        ''' <summary>
        ''' Whether to save the changes of the index that is mounted now (Boolean)
        ''' </summary>
        Public Const OptionCommitSourceIndex As String = "CommitSourceIndex"
        ''' <summary>
        ''' Whether to mount the target index with read-only permissions (Boolean)
        ''' </summary>
        Public Const OptionMountAsReadOnly As String = "MountAsReadOnly"

        Public Overrides ReadOnly Property WritesOwnErrorLevel As Boolean
            Get
                ' This step does not run DISM. The follow-up steps write their error levels
                Return True
            End Get
        End Property

        Public Overrides Function GetFollowUpSteps() As List(Of ImageOperationStep)
            Dim targetMountDir As String = GetOption(Of String)(OptionTargetMountDir, "")
            Dim commitSourceIndex As Boolean = GetOption(Of Boolean)(OptionCommitSourceIndex)
            Dim steps As New List(Of ImageOperationStep)
            steps.Add(New ImageOperationStep(21, New Dictionary(Of String, Object) From {
                                                     {UnmountImageIO.OptionUnmountDir, targetMountDir},
                                                     {UnmountImageIO.OptionUnmountOperation, If(commitSourceIndex, UnmountImageIO.UnmountOperationCommit, UnmountImageIO.UnmountOperationDiscard)},
                                                     {UnmountImageIO.OptionCheckIntegrity, False},
                                                     {UnmountImageIO.OptionAppend, False},
                                                     {UnmountImageIO.OptionImgIndex, GetOption(Of Integer)(OptionSourceIndex, 1)},
                                                     {UnmountImageIO.OptionDiscardOnCommitFailure, True}
                                                 }, False))
            steps.Add(New ImageOperationStep(15, New Dictionary(Of String, Object) From {
                                                     {MountImageIO.OptionSourceImg, GetOption(Of String)(OptionSourceImg, "")},
                                                     {MountImageIO.OptionImgIndex, GetOption(Of Integer)(OptionTargetIndex, 1)},
                                                     {MountImageIO.OptionIsReadOnly, GetOption(Of Boolean)(OptionMountAsReadOnly)},
                                                     {MountImageIO.OptionIsOptimized, False},
                                                     {MountImageIO.OptionIsIntegrityTested, False},
                                                     {CommonOptionKeys.MountDir, targetMountDir}
                                                 }))
            Return steps
        End Function

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim sourceImg As String = GetOption(Of String)(OptionSourceImg, "")
            Dim targetMountDir As String = GetOption(Of String)(OptionTargetMountDir, "")
            Dim sourceIndex As Integer = GetOption(Of Integer)(OptionSourceIndex, 1)
            Dim targetIndex As Integer = GetOption(Of Integer)(OptionTargetIndex, 1)
            Dim targetIndexName As String = GetOption(Of String)(OptionTargetIndexName, "")
            Dim commitSourceIndex As Boolean = GetOption(Of Boolean)(OptionCommitSourceIndex)

            DynaLog.LogMessage("Preparing to switch image indexes...")
            DynaLog.LogMessage("- Source image file: " & Quote & sourceImg & Quote)
            DynaLog.LogMessage("- Source image index: " & sourceIndex)
            DynaLog.LogMessage("- Target image index: " & targetIndex)
            ReportLogAllTasks(UiText("Progress.SwitchIndexes", "Switching.Image.Button"))
            ReportLogCurrTask(UiText("Progress.SwitchIndexes", "Unmounting.Source.Button"))
            ReportLogActivity(CrLf & LogText("Switching.Image.Indexes") & CrLf &
                              LogText("Options") & CrLf)
            ReportLogActivity(LogText("Target.Mount.Directory") & targetMountDir & CrLf &
                              LogText("Source.Image.Index") & sourceIndex & CrLf &
                              LogText("Target.Image.Index") & targetIndex & " (" & targetIndexName & ")")
            If commitSourceIndex Then
                ReportLogActivity(CrLf & LogText("Commit.Source.Index.Yes"))
            Else
                ReportLogActivity(CrLf & LogText("Commit.Source.Index.No"))
            End If
            ReportLogActivity(CrLf)
            Return ImageOperationResult.Succeeded()
        End Function

    End Class

End Namespace
