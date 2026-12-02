Imports System.Reflection
Imports System.Text
Imports System.Text.RegularExpressions

''' <summary>
''' Builds links to the "Program exception" issue form with the information of an exception already filled in
''' </summary>
''' <remarks>The names of the query parameters must match the field IDs in .github/ISSUE_TEMPLATE/program-exception.yml</remarks>
Public Module ExceptionReportLink

    ''' <summary>
    ''' The issue form, without any information filled in
    ''' </summary>
    Public Const EmptyFormUrl As String = "https://github.com/CodingWonders/DISMTools/issues/new?template=program-exception.yml"

    ' ShellExecute can reject URLs longer than 2083 characters, so we need to stay below that
    Private Const MaxUrlLength As Integer = 2000
    ' These limits apply to escaped text, in which a single character can take up to 12
    Private Const MaxTitleLength As Integer = 250
    Private Const MaxEnvironmentLength As Integer = 500
    ' Long messages must leave room for the stack trace
    Private Const MaxMessageLength As Integer = 500

    Private Const ShortenedNotice As String = "[Shortened. The full report is on the clipboard and in logs\errors]"

    ''' <summary>
    ''' Builds a link to the issue form that contains information about an exception
    ''' </summary>
    ''' <param name="ex">The exception to report</param>
    ''' <param name="version">The version of the program</param>
    ''' <param name="environmentInfo">Information about the program and the operating system</param>
    Public Function Build(ex As Exception, version As String, environmentInfo As String) As String
        Dim url As String = EmptyFormUrl &
            "&title=" & Uri.EscapeDataString(Truncate(GetTitle(ex, version), MaxTitleLength)) &
            "&environment=" & Uri.EscapeDataString(Truncate(environmentInfo, MaxEnvironmentLength)) &
            "&exception="
        Return url & Uri.EscapeDataString(Summarize(ex.ToString(), MaxUrlLength - url.Length))
    End Function

    ''' <summary>
    ''' Gets a title that tells exceptions apart, such as "NullReferenceException in MainForm.LoadProject (0.8.2)"
    ''' </summary>
    Private Function GetTitle(ex As Exception, version As String) As String
        Dim rootCause As Exception = ex.GetBaseException()
        Dim location As String = ""
        For Each frame As StackFrame In If(New StackTrace(rootCause).GetFrames(), New StackFrame() {})
            Dim method As MethodBase = frame.GetMethod()
            If method IsNot Nothing AndAlso method.DeclaringType IsNot Nothing AndAlso
                method.DeclaringType.Assembly Is Assembly.GetExecutingAssembly() Then
                location = " in " & method.DeclaringType.Name & "." & method.Name
                Exit For
            End If
        Next
        Return rootCause.GetType().Name & location & " (" & version & ")"
    End Function

    ''' <summary>
    ''' Shortens the text of an exception, keeping its messages and as many of the first stack frames as possible
    ''' </summary>
    Private Function Summarize(exceptionText As String, maxLength As Integer) As String
        Dim result As New StringBuilder()
        Dim remaining As Integer = maxLength - EscapedLength(ShortenedNotice)
        Dim messageRemaining As Integer = MaxMessageLength
        Dim shortened As Boolean = False

        For Each line As String In RemoveUserNames(exceptionText).Replace(vbCrLf, vbLf).Split(CChar(vbLf))
            Dim text As String = line.TrimEnd()
            If text = "" Then Continue For
            If Regex.IsMatch(text, "^   \S.*\(.*\)") Then
                ' Stack frame. Parameter types and source directories take up most of the space
                text = Regex.Replace(text, "\([^()]*\)", "()")
                text = Regex.Replace(text, "[A-Za-z]:\\.*\\", "")
            Else
                Dim message As String = Truncate(text, messageRemaining)
                If message <> text Then shortened = True
                If message = "" Then Continue For
                text = message
                messageRemaining -= EscapedLength(text)
            End If
            Dim lineLength As Integer = EscapedLength(text & vbLf)
            If lineLength > remaining Then
                shortened = True
                Exit For
            End If
            result.Append(text).Append(vbLf)
            remaining -= lineLength
        Next

        If shortened Then result.Append(ShortenedNotice)
        Return result.ToString().TrimEnd()
    End Function

    Private Function RemoveUserNames(text As String) As String
        Return Regex.Replace(text, "([A-Za-z]:\\Users\\)[^\\/:*?""<>|'\r\n]+", "$1(user)", RegexOptions.IgnoreCase)
    End Function

    Private Function EscapedLength(text As String) As Integer
        Return Uri.EscapeDataString(text).Length
    End Function

    ''' <summary>
    ''' Cuts text so that it does not exceed the given length once escaped
    ''' </summary>
    Private Function Truncate(text As String, maxEscapedLength As Integer) As String
        If EscapedLength(text) <= maxEscapedLength Then Return text
        Dim result As New StringBuilder()
        Dim length As Integer = 3
        Dim index As Integer = 0
        While index < text.Length
            ' Don't split surrogate pairs, as they can't be escaped separately
            Dim character As String = text.Substring(index, If(Char.IsSurrogatePair(text, index), 2, 1))
            length += EscapedLength(character)
            If length > maxEscapedLength Then Exit While
            result.Append(character)
            index += character.Length
        End While
        Return If(result.Length = 0, "", result.ToString() & "...")
    End Function

End Module
