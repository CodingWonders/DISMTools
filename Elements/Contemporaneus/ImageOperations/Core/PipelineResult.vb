Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' The result of running several image operations with ImageOperationPipeline
    ''' </summary>
    Public Class PipelineResult

        ''' <summary>
        ''' The steps that were planned, in order
        ''' </summary>
        Public Property Steps As New List(Of ImageOperationStep)

        ''' <summary>
        ''' The result of each step. Results have the same index as their steps
        ''' </summary>
        Public Property Results As New List(Of ImageOperationResult)

        ''' <summary>
        ''' Whether the run was stopped because the user requested cancellation
        ''' </summary>
        Public Property WasCancelled As Boolean

        ''' <summary>
        ''' The number of steps that succeeded or were skipped by the operation itself
        ''' </summary>
        Public ReadOnly Property SucceededCount As Integer
            Get
                Return Results.Where(Function(r) r.Status = ImageOperationStatus.Succeeded).Count()
            End Get
        End Property

        ''' <summary>
        ''' The number of steps that failed
        ''' </summary>
        Public ReadOnly Property FailedCount As Integer
            Get
                Return Results.Where(Function(r) r.Status = ImageOperationStatus.Failed).Count()
            End Get
        End Property

        ''' <summary>
        ''' Whether the run is considered successful
        ''' </summary>
        ''' <remarks>
        ''' Steps are grouped by the requested step they come from (see ImageOperationStep.GroupIndex). A group fails when any
        ''' of its steps fails, and succeeds when none fails and at least one succeeds. Like the legacy task list, a run is
        ''' successful when at least as many groups succeeded as failed. A cancelled run is never successful
        ''' </remarks>
        Public ReadOnly Property IsSuccessful As Boolean
            Get
                If WasCancelled Then Return False
                Return SucceededGroupCount >= FailedGroupCount
            End Get
        End Property

        ''' <summary>
        ''' The number of groups (requested steps with their declared steps) that succeeded
        ''' </summary>
        Public ReadOnly Property SucceededGroupCount As Integer
            Get
                Dim count As Integer = 0
                For Each groupStatus As ImageOperationStatus In GetGroupStatuses().Values
                    If groupStatus = ImageOperationStatus.Succeeded Then count += 1
                Next
                Return count
            End Get
        End Property

        ''' <summary>
        ''' The number of groups (requested steps with their declared steps) that failed
        ''' </summary>
        Public ReadOnly Property FailedGroupCount As Integer
            Get
                Dim count As Integer = 0
                For Each groupStatus As ImageOperationStatus In GetGroupStatuses().Values
                    If groupStatus = ImageOperationStatus.Failed Then count += 1
                Next
                Return count
            End Get
        End Property

        ''' <summary>
        ''' Gets the status of each group: Failed if any step failed, Succeeded if none failed and one succeeded, Skipped otherwise
        ''' </summary>
        Private Function GetGroupStatuses() As Dictionary(Of Integer, ImageOperationStatus)
            Dim groupStatuses As New Dictionary(Of Integer, ImageOperationStatus)
            For idx As Integer = 0 To Results.Count - 1
                ' Steps that have not been planned form a group of their own
                Dim groupKey As Integer = If(Steps(idx).GroupIndex >= 0, Steps(idx).GroupIndex, -1 - idx)
                Dim stepStatus As ImageOperationStatus = Results(idx).Status
                If Not groupStatuses.ContainsKey(groupKey) Then groupStatuses(groupKey) = ImageOperationStatus.Skipped
                If stepStatus = ImageOperationStatus.Failed Then
                    groupStatuses(groupKey) = ImageOperationStatus.Failed
                ElseIf stepStatus = ImageOperationStatus.Succeeded AndAlso groupStatuses(groupKey) = ImageOperationStatus.Skipped Then
                    groupStatuses(groupKey) = ImageOperationStatus.Succeeded
                End If
            Next
            Return groupStatuses
        End Function

        ''' <summary>
        ''' The result of the last step that failed, or Nothing if no step failed
        ''' </summary>
        Public ReadOnly Property LastFailedResult As ImageOperationResult
            Get
                For i As Integer = Results.Count - 1 To 0 Step -1
                    If Results(i).Status = ImageOperationStatus.Failed Then Return Results(i)
                Next
                Return Nothing
            End Get
        End Property

        ''' <summary>
        ''' The result of the last step that ran, or Nothing if no step ran
        ''' </summary>
        Public ReadOnly Property LastResult As ImageOperationResult
            Get
                For i As Integer = Results.Count - 1 To 0 Step -1
                    If Results(i).Status <> ImageOperationStatus.Skipped Then Return Results(i)
                Next
                Return Nothing
            End Get
        End Property

        ''' <summary>
        ''' Adds the result of a step
        ''' </summary>
        Public Sub Add(StepToAdd As ImageOperationStep, Result As ImageOperationResult)
            Steps.Add(StepToAdd)
            Results.Add(Result)
        End Sub

    End Class

End Namespace
