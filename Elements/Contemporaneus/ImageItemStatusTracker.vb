Option Strict On

Namespace Elements.Contemporaneus

    ''' <summary>
    ''' The kinds of items the background processes get. The values are the positions used by MainForm.CompletedTasks and MainForm.PendingTasks
    ''' </summary>
    Public Enum ImageItemKind As Integer
        Packages = 0
        Features = 1
        AppxPackages = 2
        Capabilities = 3
        Drivers = 4
    End Enum

    ''' <summary>
    ''' What happened the last time the background processes got a kind of item
    ''' </summary>
    Public Enum ImageItemState As Integer
        ''' <summary>
        ''' The items have not been read, or reading them was interrupted
        ''' </summary>
        NotLoaded = 0
        Ready = 1
        Failed = 2
        ''' <summary>
        ''' The image does not support this kind of item
        ''' </summary>
        NotApplicable = 3
    End Enum

    ''' <summary>
    ''' Where the items come from, which also tells the list of WindowsImage they are in
    ''' </summary>
    Public Enum ImageItemSource As Integer
        None = 0
        ''' <summary>
        ''' The main collection of the image
        ''' </summary>
        DismApi = 1
        ''' <summary>
        ''' The backup list of the image, filled from the output of the DISM executable
        ''' </summary>
        DismExecutable = 2
        ''' <summary>
        ''' The backup list of the image, filled by the PowerShell helper (AppX packages only)
        ''' </summary>
        PowerShell = 3
    End Enum

    ''' <summary>
    ''' The status of a kind of item. Objects of this class do not change
    ''' </summary>
    Public Class ImageItemStatus

        Private ReadOnly _state As ImageItemState
        Private ReadOnly _source As ImageItemSource
        Private ReadOnly _errorMessage As String
        Private ReadOnly _image As WindowsImage

        Public Sub New(State As ImageItemState, Optional Source As ImageItemSource = ImageItemSource.None, Optional ErrorMessage As String = Nothing,
                       Optional Image As WindowsImage = Nothing)
            _state = State
            _source = Source
            _errorMessage = ErrorMessage
            _image = Image
        End Sub

        Public ReadOnly Property State As ImageItemState
            Get
                Return _state
            End Get
        End Property

        Public ReadOnly Property Source As ImageItemSource
            Get
                Return _source
            End Get
        End Property

        ''' <summary>
        ''' Why the items could not be read. Nothing unless the state is Failed
        ''' </summary>
        Public ReadOnly Property ErrorMessage As String
            Get
                Return _errorMessage
            End Get
        End Property

        ''' <summary>
        ''' The image the items were read from
        ''' </summary>
        Public ReadOnly Property Image As WindowsImage
            Get
                Return _image
            End Get
        End Property

    End Class

    ''' <summary>
    ''' Records what happened with each kind of item the background processes get
    ''' </summary>
    ''' <remarks>
    ''' MainForm.CompletedTasks only tells that a task is over: it is also True for tasks that failed or were skipped. This class tells those
    ''' cases apart. It can be used from any thread
    ''' </remarks>
    Public Class ImageItemStatusTracker

        Private Shared ReadOnly NotLoadedStatus As New ImageItemStatus(ImageItemState.NotLoaded)

        Private ReadOnly SyncRoot As New Object()
        Private ReadOnly Statuses(4) As ImageItemStatus
        Private _generation As Long

        Public Sub New()
            ClearStatuses()
        End Sub

        ''' <summary>
        ''' A number that goes up every time the information may have changed
        ''' </summary>
        Public ReadOnly Property Generation As Long
            Get
                SyncLock SyncRoot
                    Return _generation
                End SyncLock
            End Get
        End Property

        ''' <summary>
        ''' Call this when the background processes start
        ''' </summary>
        ''' <param name="ProcessAction">The background process action: 0 for every kind of item, or the position of a kind plus 1</param>
        Public Sub BeginLoad(ProcessAction As Integer)
            SyncLock SyncRoot
                _generation += 1
                If ProcessAction >= 1 AndAlso ProcessAction <= Statuses.Length Then
                    ' The other kinds are not read again, so what is known about them is still valid
                    Statuses(ProcessAction - 1) = NotLoadedStatus
                Else
                    ClearStatuses()
                End If
            End SyncLock
        End Sub

        ''' <summary>
        ''' Call this when the background processes end, whichever way they do
        ''' </summary>
        Public Sub EndLoad()
            SyncLock SyncRoot
                _generation += 1
            End SyncLock
        End Sub

        ''' <summary>
        ''' Forgets everything. Call this when the image, installation or project is closed
        ''' </summary>
        Public Sub Reset()
            SyncLock SyncRoot
                _generation += 1
                ClearStatuses()
            End SyncLock
        End Sub

        Public Sub SetNotLoaded(Kind As ImageItemKind)
            SetStatus(Kind, NotLoadedStatus)
        End Sub

        Public Sub SetReady(Kind As ImageItemKind, Image As WindowsImage, Source As ImageItemSource)
            SetStatus(Kind, New ImageItemStatus(ImageItemState.Ready, Source, Nothing, Image))
        End Sub

        Public Sub SetFailed(Kind As ImageItemKind, Image As WindowsImage, ErrorMessage As String)
            SetStatus(Kind, New ImageItemStatus(ImageItemState.Failed, ImageItemSource.None, ErrorMessage, Image))
        End Sub

        Public Sub SetNotApplicable(Kind As ImageItemKind, Image As WindowsImage)
            SetStatus(Kind, New ImageItemStatus(ImageItemState.NotApplicable, ImageItemSource.None, Nothing, Image))
        End Sub

        ''' <summary>
        ''' Gets the status of a kind of item
        ''' </summary>
        ''' <param name="Kind">The kind of item</param>
        ''' <param name="CurrentImage">The image that is managed now. What was read from any other image does not count</param>
        ''' <remarks>MainForm.CurrentImage can be replaced by a new object without lists, and nothing else tells when that happens</remarks>
        Public Function GetStatus(Kind As ImageItemKind, CurrentImage As WindowsImage) As ImageItemStatus
            SyncLock SyncRoot
                Dim status As ImageItemStatus = Statuses(Kind)
                If CurrentImage Is Nothing OrElse status.Image IsNot CurrentImage Then Return NotLoadedStatus
                Return status
            End SyncLock
        End Function

        Private Sub SetStatus(Kind As ImageItemKind, Status As ImageItemStatus)
            SyncLock SyncRoot
                Statuses(Kind) = Status
            End SyncLock
        End Sub

        Private Sub ClearStatuses()
            For index As Integer = 0 To Statuses.Length - 1
                Statuses(index) = NotLoadedStatus
            Next
        End Sub

    End Class

End Namespace
