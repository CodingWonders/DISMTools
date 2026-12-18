Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' The final status of an image operation
    ''' </summary>
    Public Enum ImageOperationStatus As Integer
        ''' <summary>
        ''' The operation completed successfully
        ''' </summary>
        Succeeded = 0
        ''' <summary>
        ''' The operation failed
        ''' </summary>
        Failed = 1
        ''' <summary>
        ''' The operation did not run
        ''' </summary>
        Skipped = 2
        ''' <summary>
        ''' The operation was cancelled by the user before it could finish
        ''' </summary>
        Cancelled = 3
    End Enum

    ''' <summary>
    ''' The result of an image operation
    ''' </summary>
    ''' <remarks>Image operations return this object from RunOperation. Use the shared factory methods to create one.</remarks>
    Public Class ImageOperationResult

        ''' <summary>
        ''' The HRESULT that DISM returns when an operation has been cancelled (ERROR_CANCELLED as an HRESULT)
        ''' </summary>
        Public Const HRESULT_ERROR_CANCELLED As Integer = &H800704C7

        ''' <summary>
        ''' The exit code of the operation. This is normally the exit code of DISM, or the HRESULT of an exception
        ''' </summary>
        Public Property ExitCode As Integer

        ''' <summary>
        ''' The final status of the operation
        ''' </summary>
        Public Property Status As ImageOperationStatus

        ''' <summary>
        ''' The error codes of every item processed by operations that work with many items (packages, features...)
        ''' </summary>
        ''' <remarks>Error codes are stored in the same format as ProgressPanel's error codes (hexadecimal string)</remarks>
        Public Property ItemErrorCodes As New List(Of String)

        ''' <summary>
        ''' The name, status and exit code of every item processed by operations that work with many items, including the items that were skipped
        ''' </summary>
        ''' <remarks>Unlike ItemErrorCodes, every entry names its item. The change history uses this list</remarks>
        Public Property ItemResults As New List(Of ImageOperationItemResult)

        ''' <summary>
        ''' The number of items that were processed successfully
        ''' </summary>
        Public Property SuccessfulItems As Integer

        ''' <summary>
        ''' The number of items that could not be processed
        ''' </summary>
        Public Property FailedItems As Integer

        ''' <summary>
        ''' Additional data that the operation wants to give back to its host (for example, the path of a converted image)
        ''' </summary>
        Public Property Outputs As New Dictionary(Of String, Object)

        ''' <summary>
        ''' The exception that caused the operation to fail, if any
        ''' </summary>
        Public Property Exception As Exception

        ''' <summary>
        ''' Determines whether the operation succeeded or was skipped (that is, it did not fail and it was not cancelled)
        ''' </summary>
        Public ReadOnly Property IsSuccessful As Boolean
            Get
                Return Status = ImageOperationStatus.Succeeded Or Status = ImageOperationStatus.Skipped
            End Get
        End Property

        ''' <summary>
        ''' Creates a result from the exit code of a process
        ''' </summary>
        ''' <param name="ExitCode">The exit code of the process. 0 means success</param>
        ''' <param name="CancellationRequested">Whether the user requested cancellation while the process ran. When True, a non-zero exit code is treated as a cancellation</param>
        ''' <returns>A result with the Succeeded, Failed, or Cancelled status</returns>
        Public Shared Function FromExitCode(ExitCode As Integer, Optional CancellationRequested As Boolean = False) As ImageOperationResult
            Dim result As New ImageOperationResult()
            result.ExitCode = ExitCode
            If ExitCode = 0 Then
                result.Status = ImageOperationStatus.Succeeded
            ElseIf CancellationRequested Then
                result.Status = ImageOperationStatus.Cancelled
            Else
                result.Status = ImageOperationStatus.Failed
            End If
            Return result
        End Function

        ''' <summary>
        ''' Creates a successful result
        ''' </summary>
        Public Shared Function Succeeded() As ImageOperationResult
            Return FromExitCode(0)
        End Function

        ''' <summary>
        ''' Creates a failed result from an exception
        ''' </summary>
        ''' <param name="ex">The exception that caused the failure</param>
        ''' <returns>A failed result whose exit code is the HRESULT of the exception</returns>
        Public Shared Function Failed(ex As Exception) As ImageOperationResult
            Dim result As New ImageOperationResult()
            result.Status = ImageOperationStatus.Failed
            result.Exception = ex
            If ex IsNot Nothing Then
                result.ExitCode = ex.HResult
            Else
                result.ExitCode = -1
            End If
            ' An exit code of 0 would be reported as a success later on
            If result.ExitCode = 0 Then result.ExitCode = -1
            Return result
        End Function

        ''' <summary>
        ''' Creates a cancelled result
        ''' </summary>
        ''' <param name="ExitCode">The exit code to report. Defaults to the HRESULT for ERROR_CANCELLED</param>
        Public Shared Function Cancelled(Optional ExitCode As Integer = HRESULT_ERROR_CANCELLED) As ImageOperationResult
            Dim result As New ImageOperationResult()
            result.Status = ImageOperationStatus.Cancelled
            result.ExitCode = ExitCode
            Return result
        End Function

        ''' <summary>
        ''' Creates a result for an operation that did not run
        ''' </summary>
        Public Shared Function Skipped() As ImageOperationResult
            Dim result As New ImageOperationResult()
            result.Status = ImageOperationStatus.Skipped
            result.ExitCode = 0
            Return result
        End Function

    End Class

End Namespace
