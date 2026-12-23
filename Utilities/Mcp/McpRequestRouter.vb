Option Strict On

Imports System.Text.Json

Namespace Utilities.Mcp

    ''' <summary>
    ''' What a method can do. Methods that are not classified are refused
    ''' </summary>
    Public Enum McpAccess As Integer
        Unclassified = 0
        ''' <summary>
        ''' The method changes nothing, so it is available in every mode
        ''' </summary>
        ReadOnlyAccess = 1
        ''' <summary>
        ''' The method proposes changes, which the user has to accept. It needs the AllowChanges option
        ''' </summary>
        ProposeAccess = 2
    End Enum

    ''' <summary>
    ''' The answer to a request
    ''' </summary>
    Public Class McpResponse

        ''' <summary>
        ''' The answer, as a line of JSON without the line break
        ''' </summary>
        Public Property Json As String

        ''' <summary>
        ''' Whether the connection must be closed after sending the answer
        ''' </summary>
        Public Property ClosesConnection As Boolean

    End Class

    ''' <summary>
    ''' Answers the requests of a connection. Create one for each connection, as it remembers whether the client has said hello
    ''' </summary>
    Public Class McpRequestRouter

        ''' <summary>
        ''' The version of the protocol between DISMTools and its MCP helper. Increase it when a change is not compatible
        ''' </summary>
        Public Const ProtocolVersion As Integer = 1

        Private Class MethodEntry
            Public Access As McpAccess
            Public Handler As Func(Of JsonElement, Object)
        End Class

        Private Shared ReadOnly ResponseOptions As New JsonSerializerOptions() With {.PropertyNamingPolicy = JsonNamingPolicy.CamelCase}

        Private ReadOnly State As IMcpStateProvider
        Private ReadOnly Methods As New Dictionary(Of String, MethodEntry)(StringComparer.Ordinal)
        Private ReadOnly RunAsClient As Action(Of Action)
        Private HasSaidHello As Boolean

        ''' <param name="StateProvider">Gets the state of the program</param>
        ''' <param name="ClientRunner">Runs an action with the permissions of the client of the connection</param>
        Public Sub New(StateProvider As IMcpStateProvider, ClientRunner As Action(Of Action))
            If StateProvider Is Nothing Then Throw New ArgumentNullException("StateProvider")
            If ClientRunner Is Nothing Then Throw New ArgumentNullException("ClientRunner")
            State = StateProvider
            RunAsClient = ClientRunner
            Methods.Add("get_window_info", New MethodEntry() With {.Access = McpAccess.ReadOnlyAccess, .Handler = Function(parameters) State.GetWindowInfo()})
            Methods.Add("get_session", New MethodEntry() With {.Access = McpAccess.ReadOnlyAccess, .Handler = Function(parameters) State.GetSession()})
            Methods.Add("list_mounted_images", New MethodEntry() With {.Access = McpAccess.ReadOnlyAccess, .Handler = Function(parameters) State.GetMountedImages()})
            Methods.Add("list_image_items", New MethodEntry() With {.Access = McpAccess.ReadOnlyAccess, .Handler = AddressOf ListImageItems})
            Methods.Add("get_image_file_info", New MethodEntry() With {.Access = McpAccess.ReadOnlyAccess, .Handler = AddressOf GetImageFileInfo})
            Methods.Add("get_change_history", New MethodEntry() With {.Access = McpAccess.ReadOnlyAccess, .Handler = AddressOf GetChangeHistory})
            Methods.Add("list_services", New MethodEntry() With {.Access = McpAccess.ReadOnlyAccess, .Handler = AddressOf ListServices})
            Methods.Add("propose_changes", New MethodEntry() With {.Access = McpAccess.ProposeAccess, .Handler = AddressOf ProposeChanges})
            Methods.Add("get_plan", New MethodEntry() With {.Access = McpAccess.ReadOnlyAccess, .Handler = Function(parameters) McpPlanStore.Describe(GetPlanId(parameters))})
            Methods.Add("cancel_plan", New MethodEntry() With {.Access = McpAccess.ReadOnlyAccess, .Handler = Function(parameters) McpPlanStore.Withdraw(GetPlanId(parameters))})
        End Sub

        ''' <summary>
        ''' Answers a request
        ''' </summary>
        ''' <param name="Line">The request, as a line of JSON</param>
        ''' <returns>The answer. This never throws exceptions</returns>
        Public Function Handle(Line As String) As McpResponse
            Dim response As McpResponse = Answer(Line)
            Try
                If State.GetOptions().HideUserName Then response.Json = McpServerOptions.HideUserProfile(response.Json)
            Catch ex As Exception
                ' Do not send an answer that may have what the user wants to hide
                DynaLog.LogMessage("Could not apply the MCP options to an answer. Error message: " & ex.Message)
                Return Fail(Nothing, New McpException(McpErrorCodes.InternalError, "DISMTools could not answer the request."), True)
            End Try
            Return response
        End Function

        Private Function Answer(Line As String) As McpResponse
            Dim requestId As Nullable(Of Integer) = Nothing
            Dim methodName As String = ""
            Dim timer As Stopwatch = Stopwatch.StartNew()
            Try
                Using request As JsonDocument = ParseRequest(Line)
                    Dim root As JsonElement = request.RootElement
                    requestId = GetInteger(root, "id")
                    methodName = GetText(root, "method")
                    If Not requestId.HasValue OrElse String.IsNullOrEmpty(methodName) Then Throw InvalidRequest("The request needs an id and a method.")

                    If Not HasSaidHello Then
                        If methodName <> "hello" Then Throw InvalidRequest("The first request must be hello.")
                        CheckProtocol(root)
                        HasSaidHello = True
                        Return Succeed(requestId.Value, State.GetHello())
                    End If

                    If Not Methods.ContainsKey(methodName) OrElse Methods(methodName).Access = McpAccess.Unclassified Then
                        Throw New McpException(McpErrorCodes.UnknownMethod, "This version of DISMTools does not have that method.")
                    End If
                    If Methods(methodName).Access = McpAccess.ProposeAccess AndAlso Not State.GetOptions().AllowChanges Then Throw McpServerOptions.NotAllowed("proposing changes")
                    Dim result As Object = Methods(methodName).Handler.Invoke(GetParameters(root))
                    DynaLog.LogMessage("MCP request " & methodName & " finished in " & timer.ElapsedMilliseconds & " ms.")
                    Return Succeed(requestId.Value, result)
                End Using
            Catch ex As McpException
                DynaLog.LogMessage("MCP request failed: " & ex.Code)
                ' A connection that starts with a wrong message is closed
                Return Fail(requestId, ex, Not HasSaidHello)
            Catch ex As Exception
                DynaLog.LogMessage("MCP request failed. Error message: " & ex.ToString())
                Return Fail(requestId, New McpException(McpErrorCodes.InternalError, "DISMTools could not answer the request."), Not HasSaidHello)
            End Try
        End Function

        Private Function ListImageItems(Parameters As JsonElement) As Object
            Dim query As New McpItemQuery() With {
                .Kind = GetTextArgument(Parameters, "kind"),
                .NameContains = GetTextArgument(Parameters, "nameContains"),
                .States = GetListArgument(Parameters, "states"),
                .Limit = GetIntegerArgument(Parameters, "limit"),
                .Cursor = GetTextArgument(Parameters, "cursor")
            }
            query.Validate()
            Return query.Run(State.GetItems(query.Kind), State.GetInstanceId())
        End Function

        Private Function GetImageFileInfo(Parameters As JsonElement) As Object
            If Not State.GetOptions().AllowImageFiles Then Throw McpServerOptions.NotAllowed("reading image files")
            Return McpImageFileReader.Read(McpServerOptions.ExpandUserProfile(GetTextArgument(Parameters, "path")), RunAsClient)
        End Function

        Private Function GetChangeHistory(Parameters As JsonElement) As Object
            If Not State.GetOptions().AllowChangeHistory Then Throw McpServerOptions.NotAllowed("reading the change history")
            Dim query As New McpHistoryQuery() With {
                .Scope = GetTextArgument(Parameters, "scope"),
                .Statuses = GetListArgument(Parameters, "statuses"),
                .ItemContains = GetTextArgument(Parameters, "itemContains"),
                .After = GetTextArgument(Parameters, "after"),
                .Before = GetTextArgument(Parameters, "before"),
                .IncludeItems = GetBooleanArgument(Parameters, "includeItems"),
                .IncludeOptions = GetBooleanArgument(Parameters, "includeOptions"),
                .Limit = GetIntegerArgument(Parameters, "limit"),
                .Cursor = GetTextArgument(Parameters, "cursor")
            }
            query.Validate()
            Return query.Run(State.GetChangeHistory(query.Scope), State.GetInstanceId())
        End Function

        Private Function ListServices(Parameters As JsonElement) As Object
            Dim query As New McpServiceQuery() With {
                .NameContains = GetTextArgument(Parameters, "nameContains"),
                .StartTypes = GetListArgument(Parameters, "startTypes"),
                .Limit = GetIntegerArgument(Parameters, "limit"),
                .Cursor = GetTextArgument(Parameters, "cursor")
            }
            query.Validate()
            Return query.Run(State.GetServices(), State.GetInstanceId())
        End Function

        Private Function ProposeChanges(Parameters As JsonElement) As Object
            Dim changes As JsonElement = Nothing
            If Not TryGetArgument(Parameters, "changes", changes) Then Throw New McpException(McpErrorCodes.InvalidArgument, "changes is needed.")
            Dim reason As String = McpPlanBuilder.ReadReason(GetTextArgument(Parameters, "reason"))
            Dim requests As List(Of McpChangeRequest) = McpPlanBuilder.ReadChanges(changes, RunAsClient)
            Try
                Return State.ProposeChanges(requests, reason)
            Catch ex As Exception
                ' There is no plan that needs the files
                McpChangeRequest.CloseFiles(requests)
                Throw
            End Try
        End Function

        Private Shared Function GetPlanId(Parameters As JsonElement) As String
            Dim planId As String = GetTextArgument(Parameters, "planId")
            If String.IsNullOrEmpty(planId) Then Throw New McpException(McpErrorCodes.InvalidArgument, "planId is needed.")
            Return planId
        End Function

        ''' <summary>
        ''' Gets the answer to a message that is too long to be read
        ''' </summary>
        Public Function HandleTooLong() As McpResponse
            Return Fail(Nothing, InvalidRequest("The request is too long."), True)
        End Function

        Private Shared Function ParseRequest(Line As String) As JsonDocument
            Dim request As JsonDocument
            Try
                request = JsonDocument.Parse(Line)
            Catch ex As JsonException
                Throw InvalidRequest("The request is not valid JSON.")
            End Try
            If request.RootElement.ValueKind <> JsonValueKind.Object Then
                request.Dispose()
                Throw InvalidRequest("The request is not a JSON object.")
            End If
            Return request
        End Function

        Private Shared Sub CheckProtocol(Root As JsonElement)
            Dim parameters As JsonElement = Nothing
            Dim protocol As Nullable(Of Integer) = Nothing
            If Root.TryGetProperty("params", parameters) AndAlso parameters.ValueKind = JsonValueKind.Object Then protocol = GetInteger(parameters, "protocol")
            If Not protocol.HasValue OrElse protocol.Value <> ProtocolVersion Then
                Throw New McpException(McpErrorCodes.IncompatibleVersion, "This version of DISMTools uses version " & ProtocolVersion & " of the protocol.")
            End If
        End Sub

        ''' <summary>
        ''' Gets the parameters of a request. Requests without them get an undefined element, in which no argument is found
        ''' </summary>
        Private Shared Function GetParameters(Root As JsonElement) As JsonElement
            Dim parameters As JsonElement = Nothing
            If Not Root.TryGetProperty("params", parameters) OrElse parameters.ValueKind = JsonValueKind.Null Then Return Nothing
            If parameters.ValueKind <> JsonValueKind.Object Then Throw InvalidRequest("The parameters are not a JSON object.")
            Return parameters
        End Function

        ''' <summary>
        ''' Gets an argument
        ''' </summary>
        ''' <returns>False when it is missing or null</returns>
        Private Shared Function TryGetArgument(Parameters As JsonElement, Name As String, ByRef Value As JsonElement) As Boolean
            If Parameters.ValueKind <> JsonValueKind.Object Then Return False
            Return Parameters.TryGetProperty(Name, Value) AndAlso Value.ValueKind <> JsonValueKind.Null
        End Function

        Private Shared Function GetTextArgument(Parameters As JsonElement, Name As String) As String
            Dim value As JsonElement = Nothing
            If Not TryGetArgument(Parameters, Name, value) Then Return Nothing
            If value.ValueKind <> JsonValueKind.String Then Throw New McpException(McpErrorCodes.InvalidArgument, Name & " must be text.")
            Return value.GetString()
        End Function

        Private Shared Function GetIntegerArgument(Parameters As JsonElement, Name As String) As Nullable(Of Integer)
            Dim value As JsonElement = Nothing
            Dim number As Integer = 0
            If Not TryGetArgument(Parameters, Name, value) Then Return Nothing
            If value.ValueKind <> JsonValueKind.Number OrElse Not value.TryGetInt32(number) Then Throw New McpException(McpErrorCodes.InvalidArgument, Name & " must be a whole number.")
            Return number
        End Function

        ''' <returns>False when it is missing</returns>
        Private Shared Function GetBooleanArgument(Parameters As JsonElement, Name As String) As Boolean
            Dim value As JsonElement = Nothing
            If Not TryGetArgument(Parameters, Name, value) Then Return False
            If value.ValueKind <> JsonValueKind.True AndAlso value.ValueKind <> JsonValueKind.False Then Throw New McpException(McpErrorCodes.InvalidArgument, Name & " must be true or false.")
            Return value.GetBoolean()
        End Function

        Private Shared Function GetListArgument(Parameters As JsonElement, Name As String) As List(Of String)
            Dim value As JsonElement = Nothing
            If Not TryGetArgument(Parameters, Name, value) Then Return Nothing
            If value.ValueKind <> JsonValueKind.Array OrElse value.EnumerateArray().Any(Function(item) item.ValueKind <> JsonValueKind.String) Then
                Throw New McpException(McpErrorCodes.InvalidArgument, Name & " must be a list of texts.")
            End If
            Return value.EnumerateArray().Select(Function(item) item.GetString()).ToList()
        End Function

        Private Shared Function GetInteger(Element As JsonElement, Name As String) As Nullable(Of Integer)
            Dim value As JsonElement = Nothing
            Dim number As Integer = 0
            If Element.TryGetProperty(Name, value) AndAlso value.ValueKind = JsonValueKind.Number AndAlso value.TryGetInt32(number) Then Return number
            Return Nothing
        End Function

        Private Shared Function GetText(Element As JsonElement, Name As String) As String
            Dim value As JsonElement = Nothing
            If Element.TryGetProperty(Name, value) AndAlso value.ValueKind = JsonValueKind.String Then Return value.GetString()
            Return Nothing
        End Function

        Private Shared Function InvalidRequest(Message As String) As McpException
            Return New McpException(McpErrorCodes.InvalidRequest, Message)
        End Function

        Private Shared Function Succeed(RequestId As Integer, Result As Object) As McpResponse
            Dim content As New Dictionary(Of String, Object) From {{"id", RequestId}, {"result", Result}}
            Return New McpResponse() With {.Json = JsonSerializer.Serialize(content, ResponseOptions)}
        End Function

        Private Shared Function Fail(RequestId As Nullable(Of Integer), Reason As McpException, ClosesConnection As Boolean) As McpResponse
            Dim details As New Dictionary(Of String, Object) From {
                {"code", Reason.Code},
                {"message", Reason.Message},
                {"retryable", Reason.Retryable}
            }
            Dim content As New Dictionary(Of String, Object) From {{"id", Nothing}, {"error", details}}
            If RequestId.HasValue Then content("id") = RequestId.Value
            Return New McpResponse() With {.Json = JsonSerializer.Serialize(content, ResponseOptions), .ClosesConnection = ClosesConnection}
        End Function

    End Class

End Namespace
