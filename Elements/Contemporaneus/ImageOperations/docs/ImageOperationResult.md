# Elements.Contemporaneus.ImageOperations.ImageOperationResult

Namespace: `Elements.Contemporaneus.ImageOperations`

Source: [Core\ImageOperationResult.vb](../Core/ImageOperationResult.vb)

Summary: The result of an image operation.

Remarks: Image operations return this object from `RunOperation`. Use the shared factory methods to create one.

## Constructors

- `New()`
  - Summary: Creates an empty result (exit code 0, status `Succeeded`). Prefer the factory methods.

## Methods (Shared)

- `FromExitCode`
  - Summary: Creates a result from the exit code of a process.
  - Parameters:
    - `ExitCode` (Integer): The exit code of the process. 0 means success.
    - `CancellationRequested` (Boolean, optional): Whether the user requested cancellation while the process ran. When True, a non-zero exit code is treated as a cancellation.
  - Returns: A result with the `Succeeded`, `Failed`, or `Cancelled` status.

- `Succeeded`
  - Summary: Creates a successful result.

- `Failed`
  - Summary: Creates a failed result from an exception.
  - Parameters:
    - `ex` (Exception): The exception that caused the failure.
  - Returns: A failed result whose exit code is the HRESULT of the exception (never 0).

- `Cancelled`
  - Summary: Creates a cancelled result.
  - Parameters:
    - `ExitCode` (Integer, optional): The exit code to report. Defaults to `HRESULT_ERROR_CANCELLED`.

- `Skipped`
  - Summary: Creates a result for an operation that did not run.

## Properties

- `ExitCode` (Integer): The exit code of the operation. This is normally the exit code of DISM, or the HRESULT of an exception.
- `Status` (ImageOperationStatus): The final status of the operation.
- `ItemErrorCodes` (`List(Of String)`): The error codes of every item processed by operations that work with many items. Error codes use the same format as ProgressPanel's error codes (hexadecimal string).
- `SuccessfulItems` (Integer): The number of items that were processed successfully.
- `FailedItems` (Integer): The number of items that could not be processed.
- `Outputs` (`Dictionary(Of String, Object)`): Additional data that the operation gives back to its host.
- `Exception` (Exception): The exception that caused the operation to fail, if any.
- `IsSuccessful` (Boolean, ReadOnly): Whether the operation succeeded or was skipped.

## Constants

- `HRESULT_ERROR_CANCELLED`
  - Summary: The HRESULT that DISM returns when an operation has been cancelled.
  - Type: `Integer` (value `&H800704C7`)

## Enums

- `ImageOperationStatus`
  - Summary: The final status of an image operation.
  - Values:
    - `Succeeded` (0) - The operation completed successfully.
    - `Failed` (1) - The operation failed.
    - `Skipped` (2) - The operation did not run.
    - `Cancelled` (3) - The operation was cancelled by the user before it could finish.
