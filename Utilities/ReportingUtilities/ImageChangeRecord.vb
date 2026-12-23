Imports System.Xml.Serialization

Namespace Utilities.ReportingUtilities

    ''' <summary>
    ''' A change made to an image of a project: one image operation that has finished. It is stored as an XML file named after
    ''' the date and time of the change, in the folder of the image (see ImageMap)
    ''' </summary>
    <XmlRoot("ImageChange")>
    Public Class ImageChangeRecord

        ''' <summary>
        ''' The version of the format of this file
        ''' </summary>
        <XmlAttribute("SchemaVersion")>
        Public Property SchemaVersion As Integer = 1

        ''' <summary>
        ''' The program that made the change
        ''' </summary>
        Public Property Program As New ChangeProgramInfo

        ''' <summary>
        ''' The operation that made the change, and when it ran
        ''' </summary>
        Public Property Operation As New ChangeOperationInfo

        ''' <summary>
        ''' The image that was changed, as described by the image map when the change was recorded
        ''' </summary>
        Public Property Image As New ChangeImageInfo

        ''' <summary>
        ''' The options of the operation, without the common options
        ''' </summary>
        <XmlArray("Options"), XmlArrayItem("Option")>
        Public Property Options As New List(Of ChangeValue)

        ''' <summary>
        ''' The overall result of the operation
        ''' </summary>
        Public Property Result As New ChangeResult

        ''' <summary>
        ''' The result of every item, for operations that work with many items (packages, features...). Nothing for operations that do not
        ''' </summary>
        Public Property Items As ChangeItemList

        ''' <summary>
        ''' Additional data that the operation gave back
        ''' </summary>
        <XmlArray("Outputs"), XmlArrayItem("Output")>
        Public Property Outputs As New List(Of ChangeValue)

        ''' <summary>
        ''' The message of the exception that made the operation fail, if any
        ''' </summary>
        Public Property Exception As String

    End Class

    ''' <summary>
    ''' The program that made a change
    ''' </summary>
    Public Class ChangeProgramInfo

        <XmlAttribute("Name")>
        Public Property Name As String = "DISMTools"

        <XmlAttribute("Version")>
        Public Property Version As String = ""

        <XmlAttribute("CodeName")>
        Public Property CodeName As String = ""

        <XmlAttribute("Branch")>
        Public Property Branch As String = ""

        ''' <summary>
        ''' The version of the DISM executable that was used
        ''' </summary>
        <XmlAttribute("DismVersion")>
        Public Property DismVersion As String = ""

    End Class

    ''' <summary>
    ''' The operation that made a change
    ''' </summary>
    Public Class ChangeOperationInfo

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
        ''' When the operation started (ISO 8601)
        ''' </summary>
        <XmlAttribute("Started")>
        Public Property Started As String = ""

        ''' <summary>
        ''' When the operation finished (ISO 8601)
        ''' </summary>
        <XmlAttribute("Ended")>
        Public Property Ended As String = ""

        ''' <summary>
        ''' The GUID of the run of the progress panel. Changes made in the same run share it
        ''' </summary>
        <XmlAttribute("RunId")>
        Public Property RunId As String = ""

        ''' <summary>
        ''' The index of the step in the run (0-based)
        ''' </summary>
        <XmlAttribute("StepIndex")>
        Public Property StepIndex As Integer

        ''' <summary>
        ''' The index of the group of the step in the run (see ImageOperationStep.GroupIndex)
        ''' </summary>
        <XmlAttribute("GroupIndex")>
        Public Property GroupIndex As Integer

        ''' <summary>
        ''' Whether image operations ran quietly
        ''' </summary>
        <XmlAttribute("Quiet")>
        Public Property Quiet As Boolean

        ''' <summary>
        ''' Whether the computer was never to restart automatically
        ''' </summary>
        <XmlAttribute("NoRestart")>
        Public Property NoRestart As Boolean

        ''' <summary>
        ''' The file name of the change this operation reverted, in the same image folder. Nothing when the operation did not revert a change
        ''' </summary>
        <XmlAttribute("Reverts")>
        Public Property Reverts As String

        ''' <summary>
        ''' The value of ProposedBy for changes that an MCP client proposed and the user accepted
        ''' </summary>
        Public Const ProposedByAgent As String = "Agent"

        ''' <summary>
        ''' Who proposed the change, when it was not the user (see ProposedByAgent). Nothing otherwise
        ''' </summary>
        <XmlAttribute("ProposedBy")>
        Public Property ProposedBy As String

    End Class

    ''' <summary>
    ''' The image that was changed
    ''' </summary>
    Public Class ChangeImageInfo

        <XmlAttribute("Guid")>
        Public Property Guid As String = ""

        <XmlAttribute("ImageFile")>
        Public Property ImageFile As String = ""

        <XmlAttribute("Index")>
        Public Property Index As Integer

        Public Property Name As String = ""
        Public Property Description As String = ""
        Public Property Version As String = ""
        Public Property Architecture As String = ""
        Public Property Edition As String = ""
        Public Property Format As String = ""

        ''' <summary>
        ''' The directory the image was mounted to when it was changed
        ''' </summary>
        Public Property MountDir As String = ""

        ''' <summary>
        ''' The mount point GUID that Windows gave to the image (WIMMount), when it is known
        ''' </summary>
        Public Property MountGuid As String = ""

        ''' <summary>
        ''' Creates the image information of a change from an entry of the image map
        ''' </summary>
        Public Shared Function FromMapEntry(Entry As ImageMapEntry) As ChangeImageInfo
            Dim info As New ChangeImageInfo()
            If Entry Is Nothing Then Return info
            info.Guid = Entry.Guid
            info.ImageFile = Entry.ImageFile
            info.Index = Entry.Index
            info.Name = Entry.Name
            info.Description = Entry.Description
            info.Version = Entry.Version
            info.Architecture = Entry.Architecture
            info.Edition = Entry.Edition
            info.Format = Entry.Format
            info.MountDir = Entry.LastMountDir
            info.MountGuid = Entry.LastMountGuid
            Return info
        End Function

    End Class

    ''' <summary>
    ''' A named value: an option or an output of an operation
    ''' </summary>
    ''' <remarks>Simple values are stored in Value. Lists are stored in Items, and objects in Properties</remarks>
    Public Class ChangeValue

        <XmlAttribute("Key")>
        Public Property Key As String = ""

        ''' <summary>
        ''' The type of the value (for example, String, Boolean, or List(Of String))
        ''' </summary>
        <XmlAttribute("Type")>
        Public Property Type As String = ""

        ''' <summary>
        ''' The value, for simple values. Nothing for lists, objects, and values that are not set
        ''' </summary>
        <XmlAttribute("Value")>
        Public Property Value As String

        ''' <summary>
        ''' The items of a list
        ''' </summary>
        <XmlElement("Item")>
        Public Property Items As List(Of ChangeValueItem)

        ''' <summary>
        ''' The properties of an object
        ''' </summary>
        <XmlElement("Property")>
        Public Property Properties As List(Of ChangeProperty)

    End Class

    ''' <summary>
    ''' An item of a list stored in a ChangeValue
    ''' </summary>
    Public Class ChangeValueItem

        ''' <summary>
        ''' The value of the item, for simple values
        ''' </summary>
        <XmlAttribute("Value")>
        Public Property Value As String

        ''' <summary>
        ''' The properties of the item, for objects
        ''' </summary>
        <XmlElement("Property")>
        Public Property Properties As List(Of ChangeProperty)

    End Class

    ''' <summary>
    ''' A property of an object stored in a ChangeValue
    ''' </summary>
    Public Class ChangeProperty

        <XmlAttribute("Name")>
        Public Property Name As String = ""

        <XmlAttribute("Value")>
        Public Property Value As String = ""

    End Class

    ''' <summary>
    ''' The overall result of an operation
    ''' </summary>
    Public Class ChangeResult

        ''' <summary>
        ''' The status of the operation: Succeeded, Failed, Skipped or Cancelled
        ''' </summary>
        <XmlAttribute("Status")>
        Public Property Status As String = ""

        ''' <summary>
        ''' Whether the operation succeeded
        ''' </summary>
        <XmlAttribute("Succeeded")>
        Public Property Succeeded As Boolean

        ''' <summary>
        ''' The error code of the operation (0x followed by 8 hexadecimal digits)
        ''' </summary>
        <XmlAttribute("ErrorCode")>
        Public Property ErrorCode As String = ""

    End Class

    ''' <summary>
    ''' The results of the items of an operation that works with many items
    ''' </summary>
    Public Class ChangeItemList

        <XmlAttribute("SuccessfulItems")>
        Public Property SuccessfulItems As Integer

        <XmlAttribute("FailedItems")>
        Public Property FailedItems As Integer

        <XmlElement("Item")>
        Public Property Items As New List(Of ChangeItem)

    End Class

    ''' <summary>
    ''' The result of an item of an operation
    ''' </summary>
    Public Class ChangeItem

        ''' <summary>
        ''' The name or path of the item: the property used to run the task for it
        ''' </summary>
        <XmlAttribute("Name")>
        Public Property Name As String = ""

        <XmlAttribute("Succeeded")>
        Public Property Succeeded As Boolean

        ''' <summary>
        ''' The status of the item: Succeeded, Failed, Skipped or Cancelled
        ''' </summary>
        <XmlAttribute("Status")>
        Public Property Status As String = ""

        ''' <summary>
        ''' The error code of the item (0x followed by 8 hexadecimal digits)
        ''' </summary>
        <XmlAttribute("ErrorCode")>
        Public Property ErrorCode As String = ""

        ''' <summary>
        ''' When the operation started processing the item (ISO 8601). Nothing when it is not known
        ''' </summary>
        <XmlAttribute("Started")>
        Public Property Started As String

        ''' <summary>
        ''' When the item finished processing (ISO 8601). Nothing when it is not known
        ''' </summary>
        <XmlAttribute("Ended")>
        Public Property Ended As String

        ''' <summary>
        ''' Information about the item (for example, the description and state of a package), in the order it was gathered
        ''' </summary>
        <XmlElement("Detail")>
        Public Property Details As New List(Of ChangeValue)

    End Class

End Namespace
