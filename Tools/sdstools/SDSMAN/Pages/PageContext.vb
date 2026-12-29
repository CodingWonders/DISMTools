Imports SdsManager.Api.Models
Imports SdsManager.Services

Namespace Pages

    ''' <summary>What a page needs from the shell: the API of the session, the role, and navigation.</summary>
    Public NotInheritable Class PageContext
        Public Property Api As SdsApi
        Public Property IsAdmin As Boolean
        ''' <summary>Host name or address of the SDS server the session is connected to.</summary>
        Public Property ServerHost As String
        ''' <summary>Opens another page by its key (tree node name), for links between pages.</summary>
        Public Property Navigate As Action(Of String)
        ''' <summary>Tells the shell the current list of image groups, so it can show one tree node per group.</summary>
        Public Property ImageGroupsChanged As Action(Of IList(Of ImageGroupDto))
        ''' <summary>Tells the shell the current list of driver groups, so it can show one tree node per group.</summary>
        Public Property DriverGroupsChanged As Action(Of IList(Of DriverGroupDto))
        ''' <summary>Tells the shell that a request of a page did not reach the server, so it can check the connection.</summary>
        Public Property ConnectionFailed As Action
        ''' <summary>The items a page is dragging now, for the tree to take; Nothing when nothing is dragged.</summary>
        Public Property Dragged As ItemDrag

        ''' <summary>Start of the page key (tree node name) of an image group's images page.</summary>
        Public Const ImageGroupKeyPrefix As String = "ImageGroup:"

        ''' <summary>The page key of the images page of an image group.</summary>
        Public Shared Function ImageGroupKey(groupName As String) As String
            Return ImageGroupKeyPrefix & groupName
        End Function

        ''' <summary>Start of the page key (tree node name) of a driver group's packages page.</summary>
        Public Const DriverGroupKeyPrefix As String = "DriverGroup:"

        ''' <summary>The page key of the packages page of a driver group.</summary>
        Public Shared Function DriverGroupKey(groupName As String) As String
            Return DriverGroupKeyPrefix & groupName
        End Function
    End Class

End Namespace
