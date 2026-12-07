Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' The result of one item processed by an operation that works with many items (packages, features...)
    ''' </summary>
    ''' <remarks>Operations add these with RecordItemExitCode (passing an item name) or RecordItemResult. The change history uses them</remarks>
    Public Class ImageOperationItemResult

        ''' <summary>
        ''' The name or path of the item: the property used to run the task for it (the package file for package additions, the feature name for feature enablement...)
        ''' </summary>
        Public Property Name As String = ""

        ''' <summary>
        ''' The exit code of the item. This is normally the exit code of DISM, or the HRESULT of an exception
        ''' </summary>
        Public Property ExitCode As Integer

        ''' <summary>
        ''' The status of the item
        ''' </summary>
        Public Property Status As ImageOperationStatus

        ''' <summary>
        ''' Determines whether the item was processed successfully
        ''' </summary>
        Public ReadOnly Property IsSuccessful As Boolean
            Get
                Return Status = ImageOperationStatus.Succeeded
            End Get
        End Property

        Public Sub New()
        End Sub

        Public Sub New(ItemName As String, ItemExitCode As Integer, ItemStatus As ImageOperationStatus)
            Name = If(ItemName, "")
            ExitCode = ItemExitCode
            Status = ItemStatus
        End Sub

    End Class

End Namespace
