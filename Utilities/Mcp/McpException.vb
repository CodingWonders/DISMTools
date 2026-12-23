Option Strict On

Namespace Utilities.Mcp

    ''' <summary>
    ''' An error that is safe to send to an MCP client. Other exceptions are only logged, and are sent as internal_error
    ''' </summary>
    Public Class McpException
        Inherits Exception

        Private ReadOnly _code As String
        Private ReadOnly _retryable As Boolean

        Public Sub New(Code As String, Message As String, Optional Retryable As Boolean = False)
            MyBase.New(Message)
            _code = Code
            _retryable = Retryable
        End Sub

        ''' <summary>
        ''' The error code (see McpErrorCodes)
        ''' </summary>
        Public ReadOnly Property Code As String
            Get
                Return _code
            End Get
        End Property

        ''' <summary>
        ''' Whether the same request can work if it is sent again later
        ''' </summary>
        Public ReadOnly Property Retryable As Boolean
            Get
                Return _retryable
            End Get
        End Property

    End Class

    ''' <summary>
    ''' Error codes. They are part of the MCP format and are never translated
    ''' </summary>
    Public NotInheritable Class McpErrorCodes

        Public Const Busy As String = "busy"
        Public Const FileUnreadable As String = "file_unreadable"
        Public Const IncompatibleVersion As String = "incompatible_version"
        Public Const InternalError As String = "internal_error"
        Public Const InvalidArgument As String = "invalid_argument"
        Public Const InvalidChange As String = "invalid_change"
        Public Const InvalidRequest As String = "invalid_request"
        Public Const LoadFailed As String = "load_failed"
        Public Const NoImage As String = "no_image"
        Public Const NotAllowed As String = "not_allowed"
        Public Const NotApplicable As String = "not_applicable"
        Public Const NotAvailableInMode As String = "not_available_in_mode"
        Public Const NotLoaded As String = "not_loaded"
        Public Const PathNotAllowed As String = "path_not_allowed"
        Public Const PlanNotFound As String = "plan_not_found"
        Public Const ReadOnlyImage As String = "read_only_image"
        Public Const ReadOnlyMode As String = "read_only_mode"
        Public Const StaleCursor As String = "stale_cursor"
        Public Const StillLoading As String = "still_loading"
        Public Const UiBusy As String = "ui_busy"
        Public Const UnknownMethod As String = "unknown_method"

        Private Sub New()
        End Sub

    End Class

End Namespace
