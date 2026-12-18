Imports System.Xml.Serialization

Namespace Utilities.ReportingUtilities

    ''' <summary>
    ''' The map of the images of a project and the GUIDs of their change history folders. It is stored as ImageMap.xml in the reports folder of the project
    ''' </summary>
    <XmlRoot("ImageMap")>
    Public Class ImageMap

        ''' <summary>
        ''' The version of the format of this file
        ''' </summary>
        <XmlAttribute("SchemaVersion")>
        Public Property SchemaVersion As Integer = 1

        ''' <summary>
        ''' The images of the project
        ''' </summary>
        <XmlElement("Image")>
        Public Property Images As New List(Of ImageMapEntry)

    End Class

    ''' <summary>
    ''' An image of a project: an image file and an index, the GUID of its change history folder, and its details
    ''' </summary>
    Public Class ImageMapEntry

        ''' <summary>
        ''' The GUID that DISMTools has given to this image. Its changes are stored in a folder of the reports folder named after it
        ''' </summary>
        <XmlAttribute("Guid")>
        Public Property Guid As String = ""

        ''' <summary>
        ''' The full path of the image file
        ''' </summary>
        <XmlAttribute("ImageFile")>
        Public Property ImageFile As String = ""

        ''' <summary>
        ''' The index of the image in the image file
        ''' </summary>
        <XmlAttribute("Index")>
        Public Property Index As Integer

        ''' <summary>
        ''' The name of the image
        ''' </summary>
        Public Property Name As String = ""

        ''' <summary>
        ''' The description of the image
        ''' </summary>
        Public Property Description As String = ""

        ''' <summary>
        ''' The version of the image
        ''' </summary>
        Public Property Version As String = ""

        ''' <summary>
        ''' The architecture of the image
        ''' </summary>
        Public Property Architecture As String = ""

        ''' <summary>
        ''' The edition ID of the image
        ''' </summary>
        Public Property Edition As String = ""

        ''' <summary>
        ''' The format of the image file (WIM, ESD, VHDX, FFU...)
        ''' </summary>
        Public Property Format As String = ""

        ''' <summary>
        ''' The last directory the image was mounted to
        ''' </summary>
        Public Property LastMountDir As String = ""

        ''' <summary>
        ''' The last mount point GUID that Windows gave to the image (WIMMount). It changes every time the image is mounted
        ''' </summary>
        Public Property LastMountGuid As String = ""

        ''' <summary>
        ''' When the image was added to the map (ISO 8601)
        ''' </summary>
        Public Property FirstSeen As String = ""

        ''' <summary>
        ''' When the image was last seen mounted in the project (ISO 8601)
        ''' </summary>
        Public Property LastSeen As String = ""

        ''' <summary>
        ''' Creates a copy of this entry
        ''' </summary>
        Public Function Clone() As ImageMapEntry
            Return DirectCast(MemberwiseClone(), ImageMapEntry)
        End Function

    End Class

End Namespace
