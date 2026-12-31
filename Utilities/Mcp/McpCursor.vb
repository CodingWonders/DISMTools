Option Strict On

Imports System.Globalization
Imports System.Security.Cryptography
Imports System.Text

Namespace Utilities.Mcp

    ''' <summary>
    ''' Creates and reads cursors: the version of the information, a code for the rest of the parameters, and the position of the first item
    ''' </summary>
    Public NotInheritable Class McpCursor

        Private Sub New()
        End Sub

        ''' <param name="Version">A number that is different when the information has changed</param>
        ''' <param name="Query">The rest of the parameters, as a cursor only works with the same ones</param>
        ''' <param name="FirstItem">The position of the first item of the page</param>
        Public Shared Function Create(Version As Long, Query As String, FirstItem As Integer) As String
            Return Version.ToString(CultureInfo.InvariantCulture) & "-" & GetQueryCode(Query) & "-" & FirstItem.ToString(CultureInfo.InvariantCulture)
        End Function

        ''' <summary>
        ''' Gets the position of the first item of the page
        ''' </summary>
        ''' <remarks>Throws an McpException with invalid_argument or stale_cursor when the cursor can't be used</remarks>
        Public Shared Function Read(Cursor As String, Version As Long, Query As String) As Integer
            If String.IsNullOrEmpty(Cursor) Then Return 0
            Dim parts As String() = Cursor.Split("-"c)
            Dim cursorVersion As Long
            Dim firstItem As Integer
            If parts.Length <> 3 OrElse
                Not Long.TryParse(parts(0), NumberStyles.None, CultureInfo.InvariantCulture, cursorVersion) OrElse
                Not Integer.TryParse(parts(2), NumberStyles.None, CultureInfo.InvariantCulture, firstItem) Then
                Throw New McpException(McpErrorCodes.InvalidArgument, "cursor is not valid. Use the nextCursor of the previous page.")
            End If
            If parts(1) <> GetQueryCode(Query) Then Throw New McpException(McpErrorCodes.InvalidArgument, "cursor belongs to a request with other parameters, or to another window.")
            If cursorVersion <> Version Then Throw New McpException(McpErrorCodes.StaleCursor, "The information has changed. Start again without a cursor.")
            Return firstItem
        End Function

        Private Shared Function GetQueryCode(Query As String) As String
            Using hash As SHA256 = SHA256.Create()
                Return BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(Query)), 0, 6).Replace("-", "").ToLowerInvariant()
            End Using
        End Function

    End Class

End Namespace
