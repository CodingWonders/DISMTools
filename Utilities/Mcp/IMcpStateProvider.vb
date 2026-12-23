Option Strict On

Namespace Utilities.Mcp

    ''' <summary>
    ''' Gets the state of the program for MCP clients. The pipe server only knows this interface, so it can be tested without the main form
    ''' </summary>
    Public Interface IMcpStateProvider

        ''' <summary>
        ''' Gets the version and branch of the program. Does not need the UI thread
        ''' </summary>
        Function GetHello() As McpHello

        ''' <summary>
        ''' Gets what the window is managing
        ''' </summary>
        ''' <remarks>Throws an McpException with ui_busy when the UI thread does not answer in time</remarks>
        Function GetWindowInfo() As McpWindowInfo

        ''' <summary>
        ''' Gets the project and image of the window, and which items of the image are loaded
        ''' </summary>
        ''' <remarks>Throws an McpException with ui_busy when the UI thread does not answer in time</remarks>
        Function GetSession() As McpSession

        ''' <summary>
        ''' Gets the images mounted on the computer
        ''' </summary>
        ''' <remarks>
        ''' Throws an McpException with ui_busy when the UI thread does not answer in time, still_loading when the program has not looked for
        ''' mounted images yet, and load_failed when it could not get them
        ''' </remarks>
        Function GetMountedImages() As McpMountedImages

        ''' <summary>
        ''' Gets all the items of a kind
        ''' </summary>
        ''' <param name="Kind">The kind of item (see McpItemKinds)</param>
        ''' <remarks>
        ''' Throws an McpException when the items are not ready: no_image, still_loading, not_loaded, load_failed or not_applicable. It never
        ''' returns an empty list in their place
        ''' </remarks>
        Function GetItems(Kind As String) As McpItemSnapshot

        ''' <summary>
        ''' Gets where to read the change history of the project from
        ''' </summary>
        ''' <param name="Scope">Whose changes to get (see McpHistoryScopes)</param>
        ''' <remarks>
        ''' Throws an McpException when there is none: not_available_in_mode in installation modes, no_image when nothing is open, and
        ''' load_failed when the program could not start recording
        ''' </remarks>
        Function GetChangeHistory(Scope As String) As McpHistorySource

        ''' <summary>
        ''' Gets the services of the image or installation
        ''' </summary>
        ''' <remarks>Throws an McpException when they can't be read: no_image, still_loading, busy, not_allowed or load_failed</remarks>
        Function GetServices() As McpServiceSnapshot

        ''' <summary>
        ''' Checks some changes and, if all of them can be done, shows them to the user, who has to accept them
        ''' </summary>
        ''' <param name="Requests">The changes that the client proposes</param>
        ''' <param name="Reason">Why, in the words of the client</param>
        ''' <returns>The plan, waiting for the user</returns>
        Function ProposeChanges(Requests As List(Of McpChangeRequest), Reason As String) As McpPlanInfo

        ''' <summary>
        ''' Gets what clients can read. Does not need the UI thread
        ''' </summary>
        Function GetOptions() As McpServerOptions

        ''' <summary>
        ''' Gets the identifier of the window
        ''' </summary>
        Function GetInstanceId() As String

    End Interface

End Namespace
