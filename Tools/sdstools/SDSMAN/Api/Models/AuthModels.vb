Imports Newtonsoft.Json

Namespace Api.Models

    ''' <summary>Body of <c>POST /api/auth/login</c>.</summary>
    Public NotInheritable Class LoginRequest
        <JsonProperty("userName")>
        Public Property UserName As String

        <JsonProperty("password")>
        Public Property Password As String
    End Class

    ''' <summary>
    ''' Answer of <c>GET /api/auth/me</c>, <c>GET /api/auth/session</c> and
    ''' <c>POST /api/auth/login</c>: the signed in account, its SDS role and sign-in method.
    ''' </summary>
    Public NotInheritable Class AuthInfo
        <JsonProperty("signedIn")>
        Public Property SignedIn As Boolean

        ''' <summary>Windows account name, for example CONTOSO\alice.</summary>
        <JsonProperty("name")>
        Public Property Name As String

        ''' <summary>Admin, Reader or None.</summary>
        <JsonProperty("role")>
        Public Property Role As String

        <JsonProperty("isAdmin")>
        Public Property IsAdmin As Boolean

        ''' <summary>True for Readers and Admins: the minimum needed to use a management console.</summary>
        <JsonProperty("isReader")>
        Public Property IsReader As Boolean

        ''' <summary>Windows or Password.</summary>
        <JsonProperty("method")>
        Public Property Method As String
    End Class

    ''' <summary>RFC 7807 problem details returned by SDS on errors.</summary>
    Public NotInheritable Class ProblemDetails
        <JsonProperty("type")>
        Public Property Type As String

        <JsonProperty("title")>
        Public Property Title As String

        <JsonProperty("status")>
        Public Property Status As Integer?

        <JsonProperty("detail")>
        Public Property Detail As String

        ''' <summary>Model binding errors (400), field name to messages.</summary>
        <JsonProperty("errors")>
        Public Property Errors As Dictionary(Of String, String())
    End Class

End Namespace
