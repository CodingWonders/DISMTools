Imports System.Threading

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Runs several image operations one after another, like a task list
    ''' </summary>
    ''' <remarks>
    ''' The pipeline does not know how to run an operation. The host gives it:
    ''' - an OperationFactory, used when planning, to get a configured operation for a step (or Nothing if the step is not modular)
    ''' - a StepRunner, used when running, which runs a step and returns its result
    ''' Steps are planned (expanded with prerequisite and follow-up steps) before anything runs, so the total number of steps
    ''' is known from the start.
    ''' </remarks>
    Public Class ImageOperationPipeline

        ''' <summary>
        ''' How deep prerequisite and follow-up steps can be nested before planning stops, to protect against cycles
        ''' </summary>
        Public Const MaxExpansionDepth As Integer = 8

        ''' <summary>
        ''' Gets a configured operation for a step when planning, or Nothing if the step cannot declare additional steps
        ''' </summary>
        Public Property OperationFactory As Func(Of ImageOperationStep, ImageOperation)

        ''' <summary>
        ''' Runs a step and returns its result
        ''' </summary>
        Public Property StepRunner As Func(Of ImageOperationStep, ImageOperationResult)

        ''' <summary>
        ''' Reported before a step runs (index of the step, total number of steps, step)
        ''' </summary>
        Public StepStartedReporter As Action(Of Integer, Integer, ImageOperationStep) = Nothing

        ''' <summary>
        ''' Reported after a step runs, or when it is not run because the pipeline stopped (index of the step, total number of steps, step, result)
        ''' </summary>
        Public StepFinishedReporter As Action(Of Integer, Integer, ImageOperationStep, ImageOperationResult) = Nothing

        ''' <summary>
        ''' Expands the requested steps with the prerequisite and follow-up steps that their operations declare
        ''' </summary>
        ''' <param name="RequestedSteps">The steps requested by the caller, in order</param>
        ''' <returns>A flat list of steps: for each requested step, its prerequisite steps, the step itself, and its follow-up steps. Each step's GroupIndex is set to the group of the requested step it comes from: a requested step starts a new group unless its JoinsPreviousGroup property is True</returns>
        Public Function Expand(RequestedSteps As IEnumerable(Of ImageOperationStep)) As List(Of ImageOperationStep)
            Dim plannedSteps As New List(Of ImageOperationStep)
            Dim groupIndex As Integer = -1
            For Each requestedStep As ImageOperationStep In RequestedSteps
                If requestedStep Is Nothing Then Continue For
                ' Steps queued on behalf of the step before them share its group
                If Not requestedStep.JoinsPreviousGroup OrElse groupIndex < 0 Then groupIndex += 1
                ExpandStep(requestedStep, plannedSteps, 0, groupIndex)
            Next
            Return plannedSteps
        End Function

        Private Sub ExpandStep(StepToExpand As ImageOperationStep, PlannedSteps As List(Of ImageOperationStep), Depth As Integer, GroupIndex As Integer)
            If StepToExpand Is Nothing Then Exit Sub
            StepToExpand.GroupIndex = GroupIndex
            Dim operation As ImageOperation = Nothing
            If Depth < MaxExpansionDepth AndAlso OperationFactory IsNot Nothing Then
                Try
                    operation = OperationFactory.Invoke(StepToExpand)
                Catch ex As Exception
                    DynaLog.LogMessage("Could not get the additional steps of operation " & StepToExpand.OperationNumber & ". Error message: " & ex.Message)
                    operation = Nothing
                End Try
            ElseIf Depth >= MaxExpansionDepth Then
                DynaLog.LogMessage("Steps are nested too deeply. Operation " & StepToExpand.OperationNumber & " will not be expanded.")
            End If
            If operation Is Nothing Then
                PlannedSteps.Add(StepToExpand)
                Exit Sub
            End If
            Dim prerequisites As List(Of ImageOperationStep) = operation.GetPrerequisiteSteps()
            If prerequisites IsNot Nothing Then
                For Each prerequisite As ImageOperationStep In prerequisites
                    ExpandStep(prerequisite, PlannedSteps, Depth + 1, GroupIndex)
                Next
            End If
            PlannedSteps.Add(StepToExpand)
            Dim followUps As List(Of ImageOperationStep) = operation.GetFollowUpSteps()
            If followUps IsNot Nothing Then
                For Each followUp As ImageOperationStep In followUps
                    ExpandStep(followUp, PlannedSteps, Depth + 1, GroupIndex)
                Next
            End If
        End Sub

        ''' <summary>
        ''' Runs the planned steps in order
        ''' </summary>
        ''' <param name="PlannedSteps">The steps to run, normally returned by Expand</param>
        ''' <param name="Cancellation">A token that stops the run before the next step when cancelled</param>
        ''' <returns>A PipelineResult with the result of every step</returns>
        ''' <remarks>
        ''' Exceptions thrown by the step runner are turned into failed results. When the user requests cancellation, the
        ''' remaining steps are not run and are marked as cancelled. When a step fails and does not allow the pipeline to
        ''' continue, the remaining steps are marked as skipped.
        ''' </remarks>
        Public Function Run(PlannedSteps As List(Of ImageOperationStep), Cancellation As CancellationToken) As PipelineResult
            Dim result As New PipelineResult()
            If PlannedSteps Is Nothing Then Return result
            Dim total As Integer = PlannedSteps.Count
            DynaLog.LogMessage("Running " & total & " step(s)...")
            For idx As Integer = 0 To total - 1
                Dim currentStep As ImageOperationStep = PlannedSteps(idx)
                If Cancellation.IsCancellationRequested Then
                    DynaLog.LogMessage("Cancellation was requested. Steps from " & (idx + 1) & " onwards will not run.")
                    result.WasCancelled = True
                    MarkRemainingSteps(PlannedSteps, idx, result, ImageOperationStatus.Cancelled)
                    Exit For
                End If
                DynaLog.LogMessage("Running step " & (idx + 1) & " of " & total & ": " & currentStep.ToString())
                If StepStartedReporter IsNot Nothing Then StepStartedReporter.Invoke(idx, total, currentStep)
                Dim stepResult As ImageOperationResult
                Try
                    stepResult = StepRunner.Invoke(currentStep)
                Catch ex As OperationCanceledException
                    stepResult = ImageOperationResult.Cancelled()
                Catch ex As Exception
                    DynaLog.LogMessage("The step could not be run. Error message: " & ex.Message)
                    stepResult = ImageOperationResult.Failed(ex)
                End Try
                If stepResult Is Nothing Then stepResult = ImageOperationResult.Failed(New InvalidOperationException("The step did not return a result."))
                DynaLog.LogMessage("Step " & (idx + 1) & " finished with status " & stepResult.Status.ToString() & " (exit code " & Hex(stepResult.ExitCode) & ")")
                result.Add(currentStep, stepResult)
                If StepFinishedReporter IsNot Nothing Then StepFinishedReporter.Invoke(idx, total, currentStep, stepResult)
                If stepResult.Status = ImageOperationStatus.Cancelled Then
                    result.WasCancelled = True
                    MarkRemainingSteps(PlannedSteps, idx + 1, result, ImageOperationStatus.Cancelled)
                    Exit For
                End If
                If stepResult.Status = ImageOperationStatus.Failed AndAlso Not currentStep.ContinueOnFailure Then
                    DynaLog.LogMessage("The step failed and does not allow the remaining steps to run.")
                    MarkRemainingSteps(PlannedSteps, idx + 1, result, ImageOperationStatus.Skipped)
                    Exit For
                End If
                If currentStep.StopOnItemFailure AndAlso stepResult.ItemResults.Any(Function(item) item.Status = ImageOperationStatus.Failed OrElse item.Status = ImageOperationStatus.Cancelled) Then
                    DynaLog.LogMessage("Some items of the step failed, and it does not allow the remaining steps to run then.")
                    MarkRemainingSteps(PlannedSteps, idx + 1, result, ImageOperationStatus.Skipped)
                    Exit For
                End If
            Next
            DynaLog.LogMessage("Step summary: " & result.SucceededCount & " succeeded, " & result.FailedCount & " failed. Cancelled? " & If(result.WasCancelled, "Yes", "No"))
            Return result
        End Function

        Private Sub MarkRemainingSteps(PlannedSteps As List(Of ImageOperationStep), StartIndex As Integer, Result As PipelineResult, Status As ImageOperationStatus)
            For idx As Integer = StartIndex To PlannedSteps.Count - 1
                Dim notRunResult As ImageOperationResult
                If Status = ImageOperationStatus.Cancelled Then
                    notRunResult = ImageOperationResult.Cancelled()
                Else
                    notRunResult = ImageOperationResult.Skipped()
                End If
                Result.Add(PlannedSteps(idx), notRunResult)
                If StepFinishedReporter IsNot Nothing Then StepFinishedReporter.Invoke(idx, PlannedSteps.Count, PlannedSteps(idx), notRunResult)
            Next
        End Sub

    End Class

End Namespace
