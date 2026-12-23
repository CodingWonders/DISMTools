Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' A single step of a multi-operation run (an entry of a task list)
    ''' </summary>
    ''' <remarks>
    ''' Steps are used both for task lists (several operations requested by the caller) and for the prerequisite
    ''' and follow-up steps that an operation declares. Both kinds are the same type, so a declared step can be
    ''' moved into the caller's task list without changing its meaning.
    ''' </remarks>
    Public Class ImageOperationStep

        ''' <summary>
        ''' The operation number of the step, as used by ProgressPanel (for example, 15 to mount an image)
        ''' </summary>
        Public Property OperationNumber As Integer

        ''' <summary>
        ''' Options that replace the ones the host builds for this operation. Can be Nothing
        ''' </summary>
        ''' <remarks>A step must not depend on state left behind by another step. Pass everything it needs here.</remarks>
        Public Property OptionOverrides As Dictionary(Of String, Object)

        ''' <summary>
        ''' Determines whether the pipeline keeps running the next steps when this step fails. True by default, like the legacy task list
        ''' </summary>
        Public Property ContinueOnFailure As Boolean = True

        ''' <summary>
        ''' Whether the remaining steps do not run when an item of this step fails, even if the step succeeds with the other ones
        ''' </summary>
        Public Property StopOnItemFailure As Boolean

        ''' <summary>
        ''' The position of the requested step this step belongs to, set by ImageOperationPipeline.Expand. -1 if the step has not been planned
        ''' </summary>
        ''' <remarks>
        ''' A requested step and the prerequisite and follow-up steps it declares share the same group. The result of a run is
        ''' worked out per group: a group fails when any of its steps fails, so a successful follow-up step (such as saving
        ''' changes) never hides the failure of the step that declared it.
        ''' </remarks>
        Public Property GroupIndex As Integer = -1

        ''' <summary>
        ''' Whether this step belongs to the same group as the requested step before it. False by default
        ''' </summary>
        ''' <remarks>
        ''' Set this on steps that a caller queues in the task list on behalf of the step before them (for example, saving
        ''' changes after adding packages), so they count as one unit, exactly like steps declared by an operation
        ''' </remarks>
        Public Property JoinsPreviousGroup As Boolean

        ''' <summary>
        ''' The file name of the change this step reverts, when it was queued to revert a change of the change history. Nothing otherwise
        ''' </summary>
        ''' <remarks>Written to the change the step records, so the change history knows which change was reverted</remarks>
        Public Property RevertsChange As String

        ''' <summary>
        ''' Whether an MCP client (an AI agent) proposed this step, and the user accepted it. Written to the change the step records
        ''' </summary>
        Public Property ProposedByAgent As Boolean

        ''' <summary>
        ''' Creates a step for the specified operation
        ''' </summary>
        ''' <param name="OperationNumber">The operation number of the step</param>
        Public Sub New(OperationNumber As Integer)
            Me.OperationNumber = OperationNumber
        End Sub

        ''' <summary>
        ''' Creates a step for the specified operation with option overrides
        ''' </summary>
        ''' <param name="OperationNumber">The operation number of the step</param>
        ''' <param name="OptionOverrides">Options that replace the ones the host builds for this operation</param>
        ''' <param name="ContinueOnFailure">Whether the pipeline keeps running the next steps when this step fails</param>
        Public Sub New(OperationNumber As Integer, OptionOverrides As Dictionary(Of String, Object), Optional ContinueOnFailure As Boolean = True)
            Me.OperationNumber = OperationNumber
            Me.OptionOverrides = OptionOverrides
            Me.ContinueOnFailure = ContinueOnFailure
        End Sub

        ''' <summary>
        ''' Creates a step that saves changes to the image (operation 8), joined to the group of the step before it
        ''' </summary>
        ''' <returns>A commit step whose JoinsPreviousGroup property is True</returns>
        ''' <remarks>Queue it right after the step whose changes must be saved</remarks>
        Public Shared Function CreateSaveChangesStep() As ImageOperationStep
            Dim saveChangesStep As New ImageOperationStep(8)
            saveChangesStep.JoinsPreviousGroup = True
            Return saveChangesStep
        End Function

        Public Overrides Function ToString() As String
            Return "Operation " & OperationNumber & If(OptionOverrides IsNot Nothing AndAlso OptionOverrides.Count > 0, " (" & OptionOverrides.Count & " option overrides)", "")
        End Function

    End Class

End Namespace
