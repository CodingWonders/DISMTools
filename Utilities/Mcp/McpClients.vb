Option Strict On

Imports System.IO
Imports System.Text
Imports System.Text.Encodings.Web
Imports System.Text.Json
Imports System.Text.Json.Nodes
Imports System.Text.RegularExpressions

Namespace Utilities.Mcp

    ''' <summary>
    ''' The formats in which MCP clients keep their servers
    ''' </summary>
    Public Enum McpConfigurationFormat As Integer
        ''' <summary>
        ''' JSON with the servers in mcpServers. Most clients use this one
        ''' </summary>
        McpServersJson = 0
        ''' <summary>
        ''' JSON with the servers in servers (Visual Studio and Visual Studio Code)
        ''' </summary>
        ServersJson = 1
        ''' <summary>
        ''' TOML with a table for each server (Codex)
        ''' </summary>
        CodexToml = 2
        ''' <summary>
        ''' A command that adds the server (Claude Code)
        ''' </summary>
        ClaudeCodeCommand = 3
    End Enum

    ''' <summary>
    ''' Whether DISMTools is in the configuration of an MCP client
    ''' </summary>
    Public Enum McpClientState As Integer
        ''' <summary>
        ''' The client does not seem to be installed
        ''' </summary>
        NotFound = 0
        NotAdded = 1
        Added = 2
        ''' <summary>
        ''' The client starts another program with the name of the server, normally the helper of another copy of DISMTools
        ''' </summary>
        OtherProgram = 3
        ''' <summary>
        ''' The configuration can't be read, or can't be changed without losing something, such as comments
        ''' </summary>
        NotEditable = 4
    End Enum

    ''' <summary>
    ''' An MCP client (an AI app) and its configuration file
    ''' </summary>
    Public Class McpClient

        ''' <summary>
        ''' The name that the server has in the clients
        ''' </summary>
        Public Const ServerName As String = "dismtools"

        Private Const BackupExtension As String = ".dismtools.bak"

        Private Shared ReadOnly StrictUtf8 As New UTF8Encoding(True, True)
        ' The table of the server, and those inside it, such as its environment variables
        Private Shared ReadOnly TomlServerTable As New Regex("^\s*\[\s*(mcp_servers|""mcp_servers""|'mcp_servers')\s*\.\s*(dismtools|""dismtools""|'dismtools')\s*(\.[^\]]*)?\]\s*(#.*)?$")
        Private Shared ReadOnly TomlTable As New Regex("^\s*\[")
        Private Shared ReadOnly TomlValue As New Regex("^\s*[A-Za-z0-9_\-""'.]+\s*=\s*(""([^""\\]|\\.)*""|'[^']*'|\[[^\[\]]*\]|\{[^{}]*\}|[A-Za-z0-9_.+\-]+)\s*(#.*)?$")
        Private Shared ReadOnly TomlCommand As New Regex("^\s*command\s*=\s*(""(?<basic>([^""\\]|\\.)*)""|'(?<literal>[^']*)')")
        ' The other ways of writing the table: mcp_servers = {...}, mcp_servers.dismtools = ..., and dismtools = ... inside of [mcp_servers]
        Private Shared ReadOnly TomlInlineServer As New Regex("^\s*(mcp_servers|""mcp_servers""|'mcp_servers')\s*(=|\.\s*[""']?dismtools)|^\s*[""']?dismtools[""']?\s*[=.]")

        Private ReadOnly _name As String
        Private ReadOnly _format As McpConfigurationFormat
        Private ReadOnly _filePath As String
        Private ReadOnly _isInstalled As Boolean
        Private ReadOnly _commandPath As String

        Public Sub New(Name As String, Format As McpConfigurationFormat, FilePath As String, IsInstalled As Boolean, Optional CommandPath As String = Nothing)
            _name = Name
            _format = Format
            _filePath = FilePath
            _isInstalled = IsInstalled
            _commandPath = CommandPath
        End Sub

        ''' <summary>
        ''' The name of the program. Never translated
        ''' </summary>
        Public ReadOnly Property Name As String
            Get
                Return _name
            End Get
        End Property

        Public ReadOnly Property Format As McpConfigurationFormat
            Get
                Return _format
            End Get
        End Property

        Public ReadOnly Property FilePath As String
            Get
                Return _filePath
            End Get
        End Property

        ''' <summary>
        ''' Whether the client is changed with its own command, and not by writing to its file. Claude Code changes its file all the time, so only its command is safe
        ''' </summary>
        Public ReadOnly Property UsesCommand As Boolean
            Get
                Return _format = McpConfigurationFormat.ClaudeCodeCommand
            End Get
        End Property

        ''' <summary>
        ''' Whether Add and Remove can be used
        ''' </summary>
        Public ReadOnly Property CanEdit As Boolean
            Get
                Return Not UsesCommand OrElse _commandPath IsNot Nothing
            End Get
        End Property

        ''' <summary>
        ''' Gets the clients that DISMTools knows, in the folders of the current user
        ''' </summary>
        Public Shared Function GetAll() As List(Of McpClient)
            Return GetAll(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                          Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData))
        End Function

        Public Shared Function GetAll(UserProfile As String, AppData As String, LocalAppData As String) As List(Of McpClient)
            Dim clients As New List(Of McpClient)
            clients.Add(New McpClient("Claude Code", McpConfigurationFormat.ClaudeCodeCommand, Path.Combine(UserProfile, ".claude.json"), File.Exists(Path.Combine(UserProfile, ".claude.json")),
                                      McpClaudeCommand.Find(UserProfile, AppData)))

            ' The packaged version of Claude has its own copy of the AppData folder, and does not read the real one
            Dim claudeFolder As String = GetFolders(Path.Combine(LocalAppData, "Packages"), "Claude_*").Select(Function(package) Path.Combine(package, "LocalCache", "Roaming", "Claude")).FirstOrDefault(Function(folder) Directory.Exists(folder))
            If claudeFolder Is Nothing Then claudeFolder = Path.Combine(AppData, "Claude")
            clients.Add(CreateClient("Claude Desktop", McpConfigurationFormat.McpServersJson, claudeFolder, "claude_desktop_config.json"))

            clients.Add(CreateClient("Codex", McpConfigurationFormat.CodexToml, Path.Combine(UserProfile, ".codex"), "config.toml"))
            clients.Add(CreateClient("Cursor", McpConfigurationFormat.McpServersJson, Path.Combine(UserProfile, ".cursor"), "mcp.json"))
            clients.Add(CreateClient("Gemini CLI", McpConfigurationFormat.McpServersJson, Path.Combine(UserProfile, ".gemini"), "settings.json"))
            ' Versions from 17.14 have MCP
            clients.Add(New McpClient("Visual Studio", McpConfigurationFormat.ServersJson, Path.Combine(UserProfile, ".mcp.json"),
                                      GetFolders(Path.Combine(LocalAppData, "Microsoft", "VisualStudio"), "1*").Any(Function(folder) Regex.IsMatch(Path.GetFileName(folder), "^1[7-9]\."))))
            clients.Add(New McpClient("Visual Studio Code", McpConfigurationFormat.ServersJson, Path.Combine(AppData, "Code", "User", "mcp.json"), Directory.Exists(Path.Combine(AppData, "Code", "User"))))
            clients.Add(CreateClient("Windsurf", McpConfigurationFormat.McpServersJson, Path.Combine(UserProfile, ".codeium", "windsurf"), "mcp_config.json"))
            Return clients
        End Function

        Private Shared Function CreateClient(Name As String, Format As McpConfigurationFormat, Folder As String, FileName As String) As McpClient
            Return New McpClient(Name, Format, Path.Combine(Folder, FileName), Directory.Exists(Folder))
        End Function

        Private Shared Function GetFolders(Folder As String, Pattern As String) As String()
            Try
                If Directory.Exists(Folder) Then Return Directory.GetDirectories(Folder, Pattern)
            Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
                DynaLog.LogMessage("Could not look for MCP clients in " & Folder & ". Error message: " & ex.Message)
            End Try
            Return New String() {}
        End Function

        ''' <summary>
        ''' Gets the text that adds the server to the clients that use a format, to be copied to the clipboard
        ''' </summary>
        Public Shared Function GetConfiguration(Format As McpConfigurationFormat, HelperPath As String) As String
            Select Case Format
                Case McpConfigurationFormat.CodexToml
                    Return "[mcp_servers." & ServerName & "]" & Environment.NewLine & "command = """ & HelperPath.Replace("\", "\\").Replace("""", "\""") & """" & Environment.NewLine
                Case McpConfigurationFormat.ClaudeCodeCommand
                    Return "claude mcp add --scope user " & ServerName & " -- """ & HelperPath & """"
            End Select
            Dim servers As New JsonObject()
            servers.Add(ServerName, CreateServer(Format, HelperPath))
            Dim configuration As New JsonObject()
            configuration.Add(GetServersKey(Format), servers)
            Return ToText(configuration)
        End Function

        ''' <summary>
        ''' Gets whether the client starts a program as the DISMTools server
        ''' </summary>
        ''' <param name="HelperPath">The helper of this copy of DISMTools</param>
        ''' <remarks>This never throws exceptions</remarks>
        Public Function GetState(HelperPath As String) As McpClientState
            If Not _isInstalled Then Return McpClientState.NotFound
            Try
                If Not UsesCommand AndAlso IsRedirected() Then Return McpClientState.NotEditable
                Dim command As String = Nothing
                Dim text As String = ReadFile()
                If _format = McpConfigurationFormat.CodexToml Then
                    command = GetTomlCommand(text)
                Else
                    Dim servers As JsonObject = GetServers(ParseJson(text), False)
                    If servers IsNot Nothing AndAlso servers.ContainsKey(ServerName) Then
                        Dim server As JsonObject = TryCast(servers(ServerName), JsonObject)
                        command = ""
                        If server IsNot Nothing AndAlso server.ContainsKey("command") AndAlso server("command") IsNot Nothing Then command = server("command").ToString()
                    End If
                End If
                If command Is Nothing Then Return McpClientState.NotAdded
                Return If(IsSamePath(command, HelperPath), McpClientState.Added, McpClientState.OtherProgram)
            Catch ex As Exception
                DynaLog.LogMessage("Could not read the MCP configuration of " & _name & ". Error message: " & ex.Message)
                Return McpClientState.NotEditable
            End Try
        End Function

        ''' <summary>
        ''' Adds the server to the configuration of the client, or replaces the one it has. The rest of the configuration does not change
        ''' </summary>
        ''' <remarks>Throws an exception, and changes nothing, when it can't be done</remarks>
        Public Sub Add(HelperPath As String)
            If Not File.Exists(HelperPath) Then Throw New FileNotFoundException(Nothing, HelperPath)
            If UsesCommand Then
                ' The command does not replace servers
                Dim state As McpClientState = GetState(HelperPath)
                If state = McpClientState.Added Then Exit Sub
                If state = McpClientState.OtherProgram Then Remove()
                RunCommand("mcp add --scope user " & ServerName & " -- """ & HelperPath & """")
                If GetState(HelperPath) <> McpClientState.Added Then Throw New IOException("Claude Code did not add the server")
                Exit Sub
            End If
            Edit(Function(text)
                     If _format = McpConfigurationFormat.CodexToml Then
                         Dim others As String = RemoveTomlServer(text)
                         If others.Trim() <> "" Then others = others.TrimEnd() & Environment.NewLine & Environment.NewLine
                         Return others & GetConfiguration(_format, HelperPath)
                     End If
                     Dim root As JsonObject = ParseJson(text)
                     GetServers(root, True)(ServerName) = CreateServer(_format, HelperPath)
                     Return ToText(root)
                 End Function)
        End Sub

        ''' <summary>
        ''' Removes the server from the configuration of the client
        ''' </summary>
        ''' <remarks>Throws an exception, and changes nothing, when it can't be done</remarks>
        Public Sub Remove()
            If UsesCommand Then
                RunCommand("mcp remove --scope user " & ServerName)
                Exit Sub
            End If
            Edit(Function(text)
                     If _format = McpConfigurationFormat.CodexToml Then Return RemoveTomlServer(text)
                     Dim root As JsonObject = ParseJson(text)
                     Dim servers As JsonObject = GetServers(root, False)
                     If servers IsNot Nothing Then servers.Remove(ServerName)
                     Return ToText(root)
                 End Function)
        End Sub

        Private Sub RunCommand(Arguments As String)
            If Not CanEdit Then Throw New InvalidOperationException("The command of " & _name & " could not be found")
            Dim exitCode As Integer = McpClaudeCommand.Run(_commandPath, Arguments)
            If exitCode <> 0 Then Throw New IOException("The command of " & _name & " failed with exit code " & exitCode)
        End Sub

#Region "Files"

        ''' <summary>
        ''' Changes the file. The previous one is kept next to it, with another extension
        ''' </summary>
        Private Sub Edit(Change As Func(Of String, String))
            If UsesCommand Then Throw New InvalidOperationException("The configuration of " & _name & " can't be edited")
            ' DISMTools is elevated, so it must not follow links to files that the user could not write to
            If IsRedirected() Then Throw New IOException("The configuration file, or its folder, is a link: " & _filePath)
            Dim oldText As String = ReadFile()
            Dim newText As String = Change(oldText)
            If oldText.Contains(vbLf) AndAlso Not oldText.Contains(vbCrLf) Then newText = newText.Replace(vbCrLf, vbLf)
            Dim hasPreamble As Boolean = False
            If File.Exists(_filePath) Then hasPreamble = File.ReadAllBytes(_filePath).Take(3).SequenceEqual(New Byte() {&HEF, &HBB, &HBF})

            Directory.CreateDirectory(Path.GetDirectoryName(_filePath))
            ' Write everything to another file first, so the client never finds half of it
            Dim tempFile As String = _filePath & "." & Guid.NewGuid().ToString("N") & ".tmp"
            Try
                File.WriteAllText(tempFile, newText, New UTF8Encoding(hasPreamble))
                If File.Exists(_filePath) Then
                    File.Replace(tempFile, _filePath, _filePath & BackupExtension)
                Else
                    File.Move(tempFile, _filePath)
                End If
            Finally
                If File.Exists(tempFile) Then File.Delete(tempFile)
            End Try
            DynaLog.LogMessage("The MCP configuration of " & _name & " has been changed")
        End Sub

        ''' <summary>
        ''' Gets the contents of the file
        ''' </summary>
        ''' <returns>The contents, without the byte order mark. Empty when the file does not exist</returns>
        Private Function ReadFile() As String
            If Not File.Exists(_filePath) Then Return ""
            Using stream As New FileStream(_filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite Or FileShare.Delete)
                Using reader As New StreamReader(stream, StrictUtf8, False)
                    Return reader.ReadToEnd()
                End Using
            End Using
        End Function

        ''' <summary>
        ''' Determines whether the file, its folder or the one above are links to somewhere else
        ''' </summary>
        Private Function IsRedirected() As Boolean
            Dim parent As String = Path.GetDirectoryName(_filePath)
            For Each item As String In {_filePath, _filePath & BackupExtension, parent, Path.GetDirectoryName(parent)}
                If (File.Exists(item) OrElse Directory.Exists(item)) AndAlso (File.GetAttributes(item) And FileAttributes.ReparsePoint) <> 0 Then Return True
            Next
            Return False
        End Function

        Private Shared Function IsSamePath(FirstPath As String, SecondPath As String) As Boolean
            Try
                Return String.Equals(Path.GetFullPath(FirstPath), Path.GetFullPath(SecondPath), StringComparison.OrdinalIgnoreCase)
            Catch ex As Exception
                Return False
            End Try
        End Function

#End Region

#Region "JSON"

        Private Shared Function GetServersKey(Format As McpConfigurationFormat) As String
            Return If(Format = McpConfigurationFormat.ServersJson, "servers", "mcpServers")
        End Function

        Private Shared Function CreateServer(Format As McpConfigurationFormat, HelperPath As String) As JsonObject
            Dim server As New JsonObject()
            If Format = McpConfigurationFormat.ServersJson Then server.Add("type", JsonValue.Create("stdio"))
            server.Add("command", JsonValue.Create(HelperPath))
            Return server
        End Function

        ''' <summary>
        ''' Reads a configuration. Some clients allow comments, but they would be lost when saving, so files that have them are refused
        ''' </summary>
        Private Shared Function ParseJson(Text As String) As JsonObject
            If Text.Trim() = "" Then Return New JsonObject()
            Dim root As JsonObject = TryCast(JsonNode.Parse(Text), JsonObject)
            If root Is Nothing Then Throw New JsonException("The configuration is not a JSON object")
            Return root
        End Function

        Private Function GetServers(Root As JsonObject, CreatesThem As Boolean) As JsonObject
            Dim key As String = GetServersKey(_format)
            If Not Root.ContainsKey(key) Then
                If Not CreatesThem Then Return Nothing
                Root.Add(key, New JsonObject())
            End If
            Dim servers As JsonObject = TryCast(Root(key), JsonObject)
            If servers Is Nothing Then Throw New JsonException(key & " is not a JSON object")
            Return servers
        End Function

        Private Shared Function ToText(Root As JsonObject) As String
            ' The default encoder also escapes characters such as accents, which makes paths hard to read
            Return Root.ToJsonString(New JsonSerializerOptions() With {.WriteIndented = True, .Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping}) & Environment.NewLine
        End Function

#End Region

#Region "TOML"

        ' There is no TOML library, so only the table of the server is understood. The rest of the file is never touched, and anything that
        ' is not written in the usual way is refused

        Private Shared Function GetTomlCommand(Text As String) As String
            Dim serverLines As List(Of String) = Nothing
            SplitToml(Text, serverLines)
            If serverLines.Count = 0 Then Return Nothing
            For Each line As String In serverLines
                Dim command As Match = TomlCommand.Match(line)
                If command.Groups("literal").Success Then Return command.Groups("literal").Value
                If command.Groups("basic").Success Then Return Regex.Replace(command.Groups("basic").Value, "\\([\\""])", "$1")
            Next
            Return ""
        End Function

        Private Shared Function RemoveTomlServer(Text As String) As String
            Dim serverLines As List(Of String) = Nothing
            Dim others As String = SplitToml(Text, serverLines)
            Return If(serverLines.Count = 0, Text, others)
        End Function

        ''' <summary>
        ''' Separates the server from the rest of the file
        ''' </summary>
        ''' <param name="ServerLines">Gets the lines of the server. Empty when it is not there</param>
        ''' <returns>The rest of the file</returns>
        Private Shared Function SplitToml(Text As String, ByRef ServerLines As List(Of String)) As String
            Dim others As New List(Of String)
            Dim pendingLines As New List(Of String)
            Dim isServer As Boolean = False
            ServerLines = New List(Of String)
            For Each line As String In Text.Replace(vbCrLf, vbLf).Split(ControlChars.Lf)
                If TomlServerTable.IsMatch(line) Then
                    ' The empty lines and comments between two tables of the server go with it
                    ServerLines.AddRange(pendingLines)
                    pendingLines.Clear()
                    ServerLines.Add(line)
                    isServer = True
                ElseIf Not isServer OrElse TomlTable.IsMatch(line) Then
                    ' The comments before another table belong to it
                    others.AddRange(pendingLines)
                    pendingLines.Clear()
                    others.Add(line)
                    isServer = False
                    If TomlInlineServer.IsMatch(line) Then Throw New FormatException("The server is written in a way that is not supported")
                ElseIf line.Trim() = "" OrElse line.TrimStart().StartsWith("#", StringComparison.Ordinal) Then
                    pendingLines.Add(line)
                Else
                    If Not TomlValue.IsMatch(line) Then Throw New FormatException("The server has a value that is not supported")
                    ServerLines.AddRange(pendingLines)
                    pendingLines.Clear()
                    ServerLines.Add(line)
                End If
            Next
            others.AddRange(pendingLines)
            Return String.Join(Environment.NewLine, others)
        End Function

#End Region

    End Class

End Namespace
