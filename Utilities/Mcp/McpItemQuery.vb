Option Strict On

Namespace Utilities.Mcp

    ''' <summary>
    ''' Filters, sorts and splits in pages the items of an image. Does not need the UI thread
    ''' </summary>
    Public Class McpItemQuery

        Public Const DefaultLimit As Integer = 50
        Public Const MaxLimit As Integer = 200

        Private Shared ReadOnly KindNames As String() = {McpItemKinds.Packages, McpItemKinds.Features, McpItemKinds.AppxPackages, McpItemKinds.Capabilities, McpItemKinds.Drivers}
        Private Shared ReadOnly KindsWithState As String() = {McpItemKinds.Packages, McpItemKinds.Features, McpItemKinds.Capabilities}

        ''' <summary>
        ''' The kind of item (see McpItemKinds)
        ''' </summary>
        Public Property Kind As String

        ''' <summary>
        ''' The text that a name of the item must have. Nothing for any
        ''' </summary>
        Public Property NameContains As String

        ''' <summary>
        ''' The states the items can have (see McpEnumNames.PackageStates). Nothing for any
        ''' </summary>
        Public Property States As List(Of String)

        ''' <summary>
        ''' The most items to return. Nothing for DefaultLimit
        ''' </summary>
        Public Property Limit As Nullable(Of Integer)

        ''' <summary>
        ''' Where the page starts, from the page before it. Nothing for the first page
        ''' </summary>
        Public Property Cursor As String

        ''' <summary>
        ''' Makes sure that the values are valid
        ''' </summary>
        ''' <remarks>Throws an McpException with invalid_argument when they are not</remarks>
        Public Sub Validate()
            If Not KindNames.Contains(Kind) Then Throw InvalidArgument("kind must be one of: " & String.Join(", ", KindNames) & ".")
            If Limit.HasValue AndAlso (Limit.Value < 1 OrElse Limit.Value > MaxLimit) Then Throw InvalidArgument("limit must be between 1 and " & MaxLimit & ".")
            If States IsNot Nothing AndAlso States.Count > 0 Then
                If Not KindsWithState.Contains(Kind) Then Throw InvalidArgument("states can't be used with " & Kind & ", as they do not have a state.")
                For Each state As String In States
                    If Not McpEnumNames.PackageStates.Contains(state) Then Throw InvalidArgument("states can only have: " & String.Join(", ", McpEnumNames.PackageStates) & ".")
                Next
            End If
        End Sub

        ''' <summary>
        ''' Gets a page of items
        ''' </summary>
        ''' <param name="Snapshot">The items of the kind</param>
        ''' <param name="Instance">The window they come from, as a cursor of one window does not work in another</param>
        Public Function Run(Snapshot As McpItemSnapshot, Instance As String) As McpItemPage
            Dim firstItem As Integer = McpCursor.Read(Cursor, Snapshot.Generation, GetQueryText(Instance))
            Dim matches As List(Of McpItem) = Snapshot.Items.Where(AddressOf IsMatch).OrderBy(Function(item) item.SortKey, StringComparer.OrdinalIgnoreCase).ToList()
            Dim pageSize As Integer = If(Limit, DefaultLimit)
            Dim page As New McpItemPage() With {
                .Kind = Kind,
                .Generation = Snapshot.Generation,
                .Source = Snapshot.Source,
                .Total = Snapshot.Items.Count,
                .Matched = matches.Count,
                .Notes = Snapshot.Notes,
                .Items = matches.Skip(firstItem).Take(pageSize).Select(Function(item) item.Content).ToList()
            }
            If firstItem + page.Items.Count < matches.Count Then page.NextCursor = McpCursor.Create(Snapshot.Generation, GetQueryText(Instance), firstItem + page.Items.Count)
            Return page
        End Function

        Private Function IsMatch(Item As McpItem) As Boolean
            If States IsNot Nothing AndAlso States.Count > 0 AndAlso Not States.Contains(Item.State) Then Return False
            If String.IsNullOrEmpty(NameContains) Then Return True
            Return Item.Names.Any(Function(name) name IsNot Nothing AndAlso name.IndexOf(NameContains, StringComparison.OrdinalIgnoreCase) >= 0)
        End Function

        Private Function GetQueryText(Instance As String) As String
            Dim sortedStates As String = If(States Is Nothing, "", String.Join(",", States.Distinct().OrderBy(Function(state) state, StringComparer.Ordinal)))
            Return Instance & vbLf & Kind & vbLf & sortedStates & vbLf & NameContains
        End Function

        Private Shared Function InvalidArgument(Message As String) As McpException
            Return New McpException(McpErrorCodes.InvalidArgument, Message)
        End Function

    End Class

    ''' <summary>
    ''' An item of an image, with what is needed to filter and sort it
    ''' </summary>
    Public Class McpItem

        Public Property SortKey As String

        ''' <summary>
        ''' The names to search in
        ''' </summary>
        Public Property Names As String()

        ''' <summary>
        ''' The state of the item (see McpEnumNames.PackageStates). Nothing if this kind of item has none
        ''' </summary>
        Public Property State As String

        ''' <summary>
        ''' What the client gets
        ''' </summary>
        Public Property Content As Object

    End Class

    ''' <summary>
    ''' All the items of a kind at a given moment
    ''' </summary>
    Public Class McpItemSnapshot

        Public Property Generation As Long

        ''' <summary>
        ''' How the items were read (see McpEnumNames.GetItemSource)
        ''' </summary>
        Public Property Source As String

        ''' <summary>
        ''' Why some items may be missing (see McpItemNotes)
        ''' </summary>
        Public Property Notes As List(Of String)

        Public Property Items As List(Of McpItem)

    End Class

End Namespace
