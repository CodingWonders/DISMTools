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
            CheckIsZip(PresetFile)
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
            CheckIsZip(PresetFile)
            Directory.CreateDirectory(DestinationFolder)
            Try
                Dim extractor As New ZipExtractor()
                extractor.ExtractAll(PresetFile, DestinationFolder)
            Catch ex As Exception
                Throw New InvalidDataException("The preset could not be extracted. " & ex.Message, ex)
            End Try
            Return ReadManifest(Path.Combine(DestinationFolder, DismToolsPreset.ManifestEntryName))
        End Function

        ''' <summary>
        ''' Checks that a file starts like a ZIP archive. Without this, the extractor treats any other file as an archive for 7-Zip and fails
        ''' with an error about 7-Zip instead of saying the file is not a preset
        ''' </summary>
        ''' <exception cref="InvalidDataException">The file is not a ZIP archive</exception>
        Private Shared Sub CheckIsZip(PresetFile As String)
            Dim signature(3) As Byte
            Dim count As Integer
            Using stream As FileStream = File.OpenRead(PresetFile)
                count = stream.Read(signature, 0, 4)
            End Using
            ' Local file header (PK 3 4), or the end of central directory of an empty archive (PK 5 6)
            If count < 4 OrElse signature(0) <> &H50 OrElse signature(1) <> &H4B OrElse
               Not ((signature(2) = 3 AndAlso signature(3) = 4) OrElse (signature(2) = 5 AndAlso signature(3) = 6)) Then
                Throw New InvalidDataException("The file is not a DISMTools preset.")
            End If
        End Sub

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
