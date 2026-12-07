Imports System.IO
Imports System.Xml
Imports System.Xml.Serialization

Namespace Utilities.PresetUtilities

    ''' <summary>
    ''' Reads DISMTools presets (.dtpreset)
    ''' </summary>
    Public NotInheritable Class DismToolsPresetReader

        Private Sub New()
        End Sub

        ''' <summary>
        ''' Reads the tasks of a preset, without extracting its resources
        ''' </summary>
        ''' <param name="PresetFile">The preset file</param>
        ''' <exception cref="InvalidDataException">The file is not a DISMTools preset</exception>
        Public Shared Function Read(PresetFile As String) As DismToolsPreset
            Dim folder As String = Path.Combine(Path.GetTempPath(), "dtpreset_" & Guid.NewGuid().ToString("N"))
            Try
                Directory.CreateDirectory(folder)
                Try
                    Dim extractor As New ZipExtractor()
                    extractor.ExtractFiles(PresetFile, folder, New String() {DismToolsPreset.ManifestEntryName})
                Catch ex As Exception
                    Throw New InvalidDataException("The preset could not be opened. " & ex.Message, ex)
                End Try
                Return ReadManifest(Path.Combine(folder, DismToolsPreset.ManifestEntryName))
            Finally
                Try
                    Directory.Delete(folder, True)
                Catch ex As Exception
                End Try
            End Try
        End Function

        ''' <summary>
        ''' Extracts a preset to a folder, with its resources
        ''' </summary>
        ''' <param name="PresetFile">The preset file</param>
        ''' <param name="DestinationFolder">The folder to extract the preset to. Paths in options resolve against it (see DismToolsPreset.ResolvePath)</param>
        ''' <exception cref="InvalidDataException">The file is not a DISMTools preset</exception>
        Public Shared Function Extract(PresetFile As String, DestinationFolder As String) As DismToolsPreset
            Directory.CreateDirectory(DestinationFolder)
            Try
                Dim extractor As New ZipExtractor()
                extractor.ExtractAll(PresetFile, DestinationFolder)
            Catch ex As Exception
                Throw New InvalidDataException("The preset could not be extracted. " & ex.Message, ex)
            End Try
            Return ReadManifest(Path.Combine(DestinationFolder, DismToolsPreset.ManifestEntryName))
        End Function

        Private Shared Function ReadManifest(ManifestFile As String) As DismToolsPreset
            If Not File.Exists(ManifestFile) Then Throw New InvalidDataException("The file is not a DISMTools preset: it has no " & DismToolsPreset.ManifestEntryName & ".")
            Dim settings As New XmlReaderSettings() With {.DtdProcessing = DtdProcessing.Prohibit, .XmlResolver = Nothing}
            Try
                Using reader As XmlReader = XmlReader.Create(ManifestFile, settings)
                    Return CType(New XmlSerializer(GetType(DismToolsPreset)).Deserialize(reader), DismToolsPreset)
                End Using
            Catch ex As InvalidOperationException
                Throw New InvalidDataException("The tasks of the preset could not be read. " & ex.Message, ex)
            End Try
        End Function

    End Class

End Namespace
