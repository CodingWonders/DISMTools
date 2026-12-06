# Elements.Contemporaneus.ImageOperations.ImageOperationPipeline

Namespace: `Elements.Contemporaneus.ImageOperations`

Source: [Core\ImageOperationPipeline.vb](../Core/ImageOperationPipeline.vb)

Summary: Runs several image operations one after another, like a task list.

Remarks: The pipeline does not know how to run an operation. The host gives it an `OperationFactory`, used when planning, to get a configured operation for a step (or `Nothing` if the step is not modular), and a `StepRunner`, used when running, which runs a step and returns its result. Steps are planned (expanded with prerequisite and follow-up steps) before anything runs, so the total number of steps is known from the start.

## Constructors

- `New()`

## Methods

- `Expand`
  - Summary: Expands the requested steps with the prerequisite and follow-up steps that their operations declare.
  - Parameters:
    - `RequestedSteps` (`IEnumerable(Of ImageOperationStep)`): The steps requested by the caller, in order.
  - Returns: A flat `List(Of ImageOperationStep)`: for each requested step, its prerequisite steps, the step itself, and its follow-up steps. Each step's `GroupIndex` is set: a requested step starts a new group unless its `JoinsPreviousGroup` property is True, and declared steps join the group of the step that declared them.
  - Remarks: Expansion is recursive, up to `MaxExpansionDepth` levels. Steps whose operation is not modular are added as they are.

- `Run`
  - Summary: Runs the planned steps in order.
  - Parameters:
    - `PlannedSteps` (`List(Of ImageOperationStep)`): The steps to run, normally returned by `Expand`.
    - `Cancellation` (CancellationToken): A token that stops the run before the next step when cancelled.
  - Returns: A `PipelineResult` with the result of every step.
  - Remarks: Exceptions thrown by the step runner are turned into failed results. When the user requests cancellation, the remaining steps are not run and are marked as cancelled. When a step fails and its `ContinueOnFailure` property is False, the remaining steps are marked as skipped.

## Properties

- `OperationFactory` (`Func(Of ImageOperationStep, ImageOperation)`): Gets a configured operation for a step when planning, or `Nothing` if the step cannot declare additional steps.
- `StepRunner` (`Func(Of ImageOperationStep, ImageOperationResult)`): Runs a step and returns its result.

## Fields

- `StepStartedReporter` (`Action(Of Integer, Integer, ImageOperationStep)`): Reported before a step runs (index of the step, total number of steps, step).
- `StepFinishedReporter` (`Action(Of Integer, Integer, ImageOperationStep, ImageOperationResult)`): Reported after a step runs, or when it is not run because the pipeline stopped (index of the step, total number of steps, step, result).

## Constants

- `MaxExpansionDepth`
  - Summary: How deep prerequisite and follow-up steps can be nested before planning stops, to protect against cycles.
  - Type: `Integer` (value `8`)
