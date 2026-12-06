# Elements.Contemporaneus.ImageOperations.ImageOperationStep

Namespace: `Elements.Contemporaneus.ImageOperations`

Source: [Core\ImageOperationStep.vb](../Core/ImageOperationStep.vb)

Summary: A single step of a multi-operation run (an entry of a task list).

Remarks: Steps are used both for task lists (several operations requested by the caller) and for the prerequisite and follow-up steps that an operation declares. Both kinds are the same type, so a declared step can be moved into the caller's task list without changing its meaning.

## Constructors

- `New(OperationNumber As Integer)`
  - Summary: Creates a step for the specified operation.

- `New(OperationNumber As Integer, OptionOverrides As Dictionary(Of String, Object), Optional ContinueOnFailure As Boolean = True)`
  - Summary: Creates a step for the specified operation with option overrides.
  - Parameters:
    - `OperationNumber` (Integer): The operation number of the step.
    - `OptionOverrides` (`Dictionary(Of String, Object)`): Options that replace the ones the host builds for this operation.
    - `ContinueOnFailure` (Boolean, optional): Whether the pipeline keeps running the next steps when this step fails.

## Properties

- `OperationNumber` (Integer): The operation number of the step, as used by ProgressPanel (for example, 15 to mount an image).
- `OptionOverrides` (`Dictionary(Of String, Object)`): Options that replace the ones the host builds for this operation. Can be `Nothing`. A step must not depend on state left behind by another step: pass everything it needs here.
- `ContinueOnFailure` (Boolean): Whether the pipeline keeps running the next steps when this step fails. True by default, like the legacy task list.
- `GroupIndex` (Integer): The group this step belongs to, set by `ImageOperationPipeline.Expand`. -1 if the step has not been planned. A requested step, the requested steps after it that join its group, and the prerequisite and follow-up steps they declare share the same group, and the result of a run is worked out per group.
- `JoinsPreviousGroup` (Boolean): Whether this step belongs to the same group as the requested step before it. False by default. Set it on steps that a caller queues on behalf of the step before them (for example, saving changes after adding packages), so they count as one unit, exactly like steps declared by an operation.

## Methods

- `CreateSaveChangesStep` (Shared)
  - Summary: Creates a step that saves changes to the image (operation 8), joined to the group of the step before it.
  - Returns: A commit step whose `JoinsPreviousGroup` property is True. Queue it right after the step whose changes must be saved.

- `ToString`
  - Summary: Returns a description of the step for logging.
