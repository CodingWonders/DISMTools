# Elements.Contemporaneus.ImageOperations.PipelineResult

Namespace: `Elements.Contemporaneus.ImageOperations`

Source: [Core\PipelineResult.vb](../Core/PipelineResult.vb)

Summary: The result of running several image operations with `ImageOperationPipeline`.

## Constructors

- `New()`

## Methods

- `Add`
  - Summary: Adds the result of a step.
  - Parameters:
    - `StepToAdd` (ImageOperationStep): The step.
    - `Result` (ImageOperationResult): Its result.

## Properties

- `Steps` (`List(Of ImageOperationStep)`): The steps that were planned, in order.
- `Results` (`List(Of ImageOperationResult)`): The result of each step. Results have the same index as their steps.
- `WasCancelled` (Boolean): Whether the run was stopped because the user requested cancellation.
- `SucceededCount` (Integer, ReadOnly): The number of steps that succeeded.
- `FailedCount` (Integer, ReadOnly): The number of steps that failed.
- `IsSuccessful` (Boolean, ReadOnly): Whether the run is considered successful. Steps are grouped by the requested step they come from (`ImageOperationStep.GroupIndex`). A group fails when any of its steps fails, and succeeds when none fails and at least one succeeds. Like the legacy task list, a run is successful when at least as many groups succeeded as failed. A cancelled run is never successful.
- `SucceededGroupCount` (Integer, ReadOnly): The number of groups that succeeded.
- `FailedGroupCount` (Integer, ReadOnly): The number of groups that failed.
- `LastFailedResult` (ImageOperationResult, ReadOnly): The result of the last step that failed, or `Nothing`. The progress panel explains its error when the run fails.
- `LastResult` (ImageOperationResult, ReadOnly): The result of the last step that was not skipped, or `Nothing`.
