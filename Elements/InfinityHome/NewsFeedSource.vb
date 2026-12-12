Imports System.IO
Imports System.Text
Imports System.Xml
Imports System.Xml.Serialization

Namespace Elements.InfinityHome

    ''' <summary>
    ''' The list of RSS/Atom feeds the news feed of the home screen pulls items from (newsfeeds.xml)
    ''' </summary>
    ''' <remarks>
    ''' Format:
    ''' <code>
    ''' &lt;NewsFeeds version="1.0"&gt;
    '''   &lt;sources&gt;
    '''     &lt;source name="CodingWonders Software" enabled="true"&gt;https://codingwonders.github.io/feed.xml&lt;/source&gt;
    '''   &lt;/sources&gt;
    ''' &lt;/NewsFeeds&gt;
    ''' </code>
    ''' </remarks>
    <XmlRoot("NewsFeeds")>
    Public Class NewsFeedSourcesDocument

        Public Const DefaultFeedUrl As String = "https://codingwonders.github.io/feed.xml"

        Private Const SourcesFileName As String = "newsfeeds.xml"

        ''' <summary>
        ''' The sources file that ships with the program. It holds the default sources, and it is replaced by updates
        ''' </summary>
        Public Shared ReadOnly Property DefaultSourcesFile As String
            Get
                Return Path.Combine(Application.StartupPath, "bin", SourcesFileName)
            End Get
        End Property

        ''' <summary>
        ''' The user data folder (see UserDataManagerModule) that holds the sources the user customized
        ''' </summary>
        Public Const UserDataFolderName As String = "news_sources"

        ''' <summary>
        ''' The sources file that holds the sources the user customized. It is kept in the user data folder, which updates
        ''' do not replace, so that the custom sources persist across them
        ''' </summary>
        ''' <remarks>
        ''' UserDataManagerModule copies it over the default sources file when the program starts, like other user data
        ''' </remarks>
        Public Shared ReadOnly Property UserSourcesFile As String
            Get
                Return Path.Combine(Application.StartupPath, "userdata", UserDataFolderName, SourcesFileName)
            End Get
        End Property

        ''' <summary>
        ''' Gets the sources file to read sources from: the user's sources file if the user customized the sources,
        ''' and the default sources file otherwise
        ''' </summary>
        Public Shared Function GetActiveSourcesFile() As String
            Dim userFile As String = UserSourcesFile
            If File.Exists(userFile) Then Return userFile
            Return DefaultSourcesFile
        End Function

        ''' <summary>
        ''' Gets the news sources: the custom sources of the user if there are any, and the default sources otherwise
        ''' </summary>
        Public Shared Function GetSources() As List(Of NewsFeedSource)
            Return GetSources(GetActiveSourcesFile())
        End Function

        ''' <summary>
        ''' Gets the enabled news sources: the custom sources of the user if there are any, and the default sources otherwise
        ''' </summary>
        Public Shared Function GetEnabledSources() As List(Of NewsFeedSource)
            Return GetEnabledSources(GetActiveSourcesFile())
        End Function

        ''' <summary>
        ''' Saves the custom news sources of the user to the user's sources file (see UserSourcesFile), and copies it to
        ''' the program files like other user data
        ''' </summary>
        Public Shared Sub SaveSources(Sources As IEnumerable(Of NewsFeedSource))
            SaveSources(UserSourcesFile, Sources)
            ' The sources are read from the user data folder first, so a failed copy only leaves the program copy out of date
            If Not UserDataManagerModule.CopyUserDataToProgramFiles(UserDataFolderName) Then
                DynaLog.LogMessage("Could not copy the custom news sources to the program files.")
            End If
        End Sub

        <XmlAttribute("version")>
        Public Property Version As String = "1.0"

        <XmlArray("sources")>
        <XmlArrayItem("source")>
        Public Property Sources As New List(Of NewsFeedSource)

        Public Shared Function GetSources(SourcesFile As String) As List(Of NewsFeedSource)
            Dim allSources As New List(Of NewsFeedSource)
            If File.Exists(SourcesFile) Then
                Try
                    Dim deserializer As New XmlSerializer(GetType(NewsFeedSourcesDocument))
                    Using fs As FileStream = File.OpenRead(SourcesFile)
                        Dim document As NewsFeedSourcesDocument = CType(deserializer.Deserialize(fs), NewsFeedSourcesDocument)
                        If document IsNot Nothing AndAlso document.Sources IsNot Nothing Then
                            For Each source As NewsFeedSource In document.Sources
                                If source Is Nothing Then Continue For
                                Dim feedUri As Uri = Nothing
                                If Uri.TryCreate(If(source.Url, "").Trim(), UriKind.Absolute, feedUri) AndAlso
                                    (feedUri.Scheme = Uri.UriSchemeHttp OrElse feedUri.Scheme = Uri.UriSchemeHttps) Then
                                    source.Url = feedUri.AbsoluteUri
                                    If Not allSources.Any(Function(s) s.Url.Equals(source.Url, StringComparison.OrdinalIgnoreCase)) Then
                                        allSources.Add(source)
                                    End If
                                Else
                                    DynaLog.LogMessage("Skipping news feed source with invalid address: " & source.Url)
                                    RunOnUi(MainUi, Sub() ThemedMessageBox.Show(String.Format(LocalizationService.ForSection("NewsSources")("FileInvalidUrl.Message"), source.Name), "DISMTools", MessageBoxButtons.OK, MessageBoxIcon.Warning))
                                End If
                            Next
                        End If
                    End Using
                Catch ex As Exception
                    DynaLog.LogMessage("Could not load news feed sources: " & ex.Message)
                End Try
            Else
                DynaLog.LogMessage("News feed sources file does not exist. Using default feed...")
            End If

            If Not allSources.Any() Then
                allSources.Add(New NewsFeedSource() With {.Name = "CodingWonders Software", .Url = DefaultFeedUrl, .Enabled = True})
            End If
            Return allSources
        End Function

        ''' <summary>
        ''' Gets the enabled sources with valid HTTP(S) addresses from a sources file. If the file does not exist or cannot be read,
        ''' or it has no usable sources, the default feed is returned
        ''' </summary>
        Public Shared Function GetEnabledSources(SourcesFile As String) As List(Of NewsFeedSource)
            Return GetSources(SourcesFile).Where(Function(source) source.Enabled).ToList()
        End Function

        ''' <summary>
        ''' Saves news sources to a sources file, replacing its contents
        ''' </summary>
        ''' <param name="SourcesFile">The sources file to save to. Its folder is created if it does not exist</param>
        ''' <param name="Sources">The sources to save, enabled or not</param>
        ''' <remarks>
        ''' The file is written to a temporary file first and then moved over the sources file, so a failed save does not leave
        ''' a broken sources file behind. Errors are thrown to the caller
        ''' </remarks>
        Public Shared Sub SaveSources(SourcesFile As String, Sources As IEnumerable(Of NewsFeedSource))
            Dim document As New NewsFeedSourcesDocument()
            If Sources IsNot Nothing Then
                For Each source As NewsFeedSource In Sources
                    If source Is Nothing Then Continue For
                    document.Sources.Add(New NewsFeedSource() With {
                        .Name = If(source.Name, "").Trim(),
                        .Url = If(source.Url, "").Trim(),
                        .Enabled = source.Enabled
                    })
                Next
            End If

            Dim sourcesFolder As String = Path.GetDirectoryName(Path.GetFullPath(SourcesFile))
            If Not Directory.Exists(sourcesFolder) Then Directory.CreateDirectory(sourcesFolder)

            Dim tempFile As String = SourcesFile & ".tmp"
            Dim settings As New XmlWriterSettings() With {
                .Indent = True,
                .IndentChars = "  ",
                .Encoding = New UTF8Encoding(True)
            }
            ' Do not write the xsi and xsd namespace declarations the serializer adds by default
            Dim namespaces As New XmlSerializerNamespaces()
            namespaces.Add("", "")
            Using writer As XmlWriter = XmlWriter.Create(tempFile, settings)
                writer.WriteStartDocument()
                writer.WriteComment(" News feed sources for the home screen. Edit them in DISMTools, or here: each source is an RSS or Atom feed address (http or https). Set enabled=""false"" to stop pulling from a source without removing it. ")
                Dim serializer As New XmlSerializer(GetType(NewsFeedSourcesDocument))
                serializer.Serialize(writer, document, namespaces)
            End Using

            If File.Exists(SourcesFile) Then
                File.Replace(tempFile, SourcesFile, Nothing)
            Else
                File.Move(tempFile, SourcesFile)
            End If
            DynaLog.LogMessage("Saved " & document.Sources.Count & " news feed source(s) to " & SourcesFile)
        End Sub

    End Class

    Public Class NewsFeedSource

        <XmlAttribute("name")>
        Public Property Name As String

        <XmlAttribute("enabled")>
        Public Property Enabled As Boolean = True

        <XmlText>
        Public Property Url As String

    End Class

End Namespace
