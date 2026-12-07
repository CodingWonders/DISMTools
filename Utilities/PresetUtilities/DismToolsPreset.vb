Imports System.IO
Imports System.Xml.Serialization
Imports DISMTools.Utilities.ReportingUtilities

Namespace Utilities.PresetUtilities

    ''' <summary>
    ''' A DISMTools preset: the tasks to run on an image, made from recorded changes. A preset file (.dtpreset) is a ZIP archive with the tasks
    ''' in preset.xml, which is written first, and the files the tasks use under resources/. Options that point to those files start with
    ''' {PresetRoot}, the folder the preset is extracted to
    ''' </summary>
    <XmlRoot("DismToolsPreset")>
    Public Class DismToolsPreset

        ''' <summary>
        ''' The extension of preset files
        ''' </summary>
        Public Const FileExtension As String = ".dtpreset"

        ''' <summary>
        ''' The name of the entry of the archive that has the tasks
        ''' </summary>
        Public Const ManifestEntryName As String = "preset.xml"

        ''' <summary>
        ''' The folder of the archive that has the files the tasks use
        ''' </summary>
        Public Const ResourcesFolderName As String = "resources"

        ''' <summary>
        ''' Stands for the folder the preset is extracted to, at the start of paths in options
        ''' </summary>
        Public Const RootToken As String = "{PresetRoot}"

        ''' <summary>
        ''' Separates the path of a driver pack from the ID of a driver in it, in the paths of drivers that come from packs
        ''' </summary>
        Public Const DriverIdSeparator As String = "#"

        ''' <summary>
        ''' The version of the format of this file
        ''' </summary>
        <XmlAttribute("SchemaVersion")>
        Public Property SchemaVersion As Integer = 1

        ''' <summary>
        ''' The program that made the preset
        ''' </summary>
        Public Property Program As New ChangeProgramInfo

        ''' <summary>
        ''' When the preset was made (ISO 8601)
        ''' </summary>
        Public Property Created As String = ""

        ''' <summary>
        ''' The image the changes were made to. Presets can be applied to other images
        ''' </summary>
        Public Property SourceImage As New ChangeImageInfo

        ''' <summary>
        ''' The tasks, in the order they run
        ''' </summary>
        <XmlArray("Tasks"), XmlArrayItem("Task")>
        Public Property Tasks As New List(Of DismToolsPresetTask)

        ''' <summary>
        ''' The files and folders packed with the preset
        ''' </summary>
        <XmlArray("Resources"), XmlArrayItem("Resource")>
        Public Property Resources As New List(Of DismToolsPresetResource)

        ''' <summary>
        ''' Turns a path of an option into a path on disk, for a preset extracted to a folder
        ''' </summary>
        ''' <param name="Value">The value of the option</param>
        ''' <param name="ExtractedFolder">The folder the preset was extracted to</param>
        ''' <returns>The path on disk. Values that do not start with {PresetRoot} are returned as they are</returns>
        Public Shared Function ResolvePath(Value As String, ExtractedFolder As String) As String
            If String.IsNullOrEmpty(Value) OrElse Not Value.StartsWith(RootToken, StringComparison.OrdinalIgnoreCase) Then Return Value
            Return Path.Combine(ExtractedFolder, Value.Substring(RootToken.Length).TrimStart("\"c, "/"c))
        End Function

        ''' <summary>
        ''' Gets whether a value is a path inside the preset
        ''' </summary>
        Public Shared Function IsPresetPath(Value As String) As Boolean
            Return Value IsNot Nothing AndAlso Value.StartsWith(RootToken, StringComparison.OrdinalIgnoreCase)
        End Function

    End Class

    ''' <summary>
    ''' A task of a preset
    ''' </summary>
    Public Class DismToolsPresetTask

        ''' <summary>
        ''' The operation number (see ImageOperationRegistry)
        ''' </summary>
        <XmlAttribute("Number")>
        Public Property Number As Integer

        ''' <summary>
        ''' The name of the class of the operation
        ''' </summary>
        <XmlAttribute("Name")>
        Public Property Name As String = ""

        ''' <summary>
        ''' The file name of the change the task was made from
        ''' </summary>
        <XmlAttribute("SourceChange")>
        Public Property SourceChange As String = ""

        ''' <summary>
        ''' The options of the operation, as recorded, with paths to packed files changed to {PresetRoot} paths. AppX packages have a
        ''' DependencyFile property for each dependency
        ''' </summary>
        <XmlArray("Options"), XmlArrayItem("Option")>
        Public Property Options As New List(Of ChangeValue)

        ''' <summary>
        ''' The names of the items of the task (packages, features...), for display
        ''' </summary>
        <XmlArray("Items"), XmlArrayItem("Item")>
        Public Property Items As New List(Of String)

    End Class

    ''' <summary>
    ''' What a packed resource is for
    ''' </summary>
    Public Enum DismToolsPresetResourceKind As Integer
        Package
        PackageFolder
        AppxPackage
        AppxDependency
        AppxLicense
        AppxCustomData
        Driver
        DriverFolder
        DriverPack
        ProvisioningPackage
        ProvisioningCatalog
        UnattendFile
    End Enum

    ''' <summary>
    ''' A file or folder packed with a preset
    ''' </summary>
    Public Class DismToolsPresetResource

        ''' <summary>
        ''' The number of the resource
        ''' </summary>
        <XmlAttribute("Id")>
        Public Property Id As Integer

        <XmlAttribute("Kind")>
        Public Property Kind As DismToolsPresetResourceKind

        <XmlAttribute("IsFolder")>
        Public Property IsFolder As Boolean

        ''' <summary>
        ''' Where the resource is in the preset, as a {PresetRoot} path
        ''' </summary>
        <XmlAttribute("Path")>
        Public Property Path As String = ""

        ''' <summary>
        ''' Where the resource was when the preset was made
        ''' </summary>
        <XmlAttribute("OriginalPath")>
        Public Property OriginalPath As String = ""

        ''' <summary>
        ''' The size of the file, or of all the files of the folder, in bytes
        ''' </summary>
        <XmlAttribute("Size")>
        Public Property Size As Long

        ''' <summary>
        ''' The number of files of a folder. 1 for a file
        ''' </summary>
        <XmlAttribute("FileCount")>
        Public Property FileCount As Integer

        ''' <summary>
        ''' The SHA-256 hash of a file, in hexadecimal. Empty for folders
        ''' </summary>
        <XmlAttribute("Sha256")>
        Public Property Sha256 As String = ""

    End Class

End Namespace
