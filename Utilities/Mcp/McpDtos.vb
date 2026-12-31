Option Strict On

Namespace Utilities.Mcp

    ''' <summary>
    ''' What a DISMTools window tells the MCP helper about itself. Property names are converted to camel case in JSON
    ''' </summary>
    Public Class McpWindowInfo

        ''' <summary>
        ''' The process ID of the window
        ''' </summary>
        Public Property Instance As String

        ''' <summary>
        ''' The version of the program
        ''' </summary>
        Public Property Version As String

        ''' <summary>
        ''' What the window is managing (see McpModes)
        ''' </summary>
        Public Property Mode As String

        ''' <summary>
        ''' The name of the project. Nothing when no project is loaded
        ''' </summary>
        Public Property ProjectName As String

    End Class

    ''' <summary>
    ''' The answer to the first message of a connection
    ''' </summary>
    Public Class McpHello

        Public Property Protocol As Integer

        Public Property Program As String

        Public Property Version As String

        Public Property Branch As String

    End Class

    ''' <summary>
    ''' What a DISMTools window can be managing. These names are part of the MCP format and are never translated
    ''' </summary>
    Public NotInheritable Class McpModes

        Public Const None As String = "none"
        Public Const Project As String = "project"
        Public Const OnlineInstallation As String = "online_installation"
        Public Const OfflineInstallation As String = "offline_installation"

        Private Sub New()
        End Sub

    End Class

    ''' <summary>
    ''' What the window is managing, and what it has loaded
    ''' </summary>
    Public Class McpSession

        ''' <summary>
        ''' The process ID of the window
        ''' </summary>
        Public Property Instance As String

        ''' <summary>
        ''' A number that changes when the information may have changed
        ''' </summary>
        Public Property Generation As Long

        ''' <summary>
        ''' What the window is managing (see McpModes)
        ''' </summary>
        Public Property Mode As String

        ''' <summary>
        ''' Whether MCP clients can propose changes to the image. The user has to accept them
        ''' </summary>
        Public Property ChangesAllowed As Boolean

        ''' <summary>
        ''' The project. Nothing when no project is loaded, and in installation modes
        ''' </summary>
        Public Property Project As McpProject

        ''' <summary>
        ''' The image or installation. Nothing when there is none
        ''' </summary>
        Public Property Image As McpImage

        ''' <summary>
        ''' The status of each kind of item, by kind (see McpItemKinds)
        ''' </summary>
        Public Property Items As Dictionary(Of String, McpItemStatus)

    End Class

    Public Class McpProject

        Public Property Name As String

        Public Property Path As String

    End Class

    ''' <summary>
    ''' The image or installation a window manages. Values that are not known are Nothing
    ''' </summary>
    Public Class McpImage

        Public Property File As String

        Public Property Index As Nullable(Of Integer)

        Public Property MountDir As String

        Public Property MountMode As String

        Public Property MountStatus As String

        Public Property Name As String

        Public Property Version As String

        Public Property Architecture As String

        Public Property Edition As String

        Public Property InstallationType As String

        Public Property Languages As List(Of String)

        Public Property DefaultLanguage As String

    End Class

    Public Class McpItemStatus

        ''' <summary>
        ''' Whether the items can be read (see McpItemStates)
        ''' </summary>
        Public Property Status As String

        ''' <summary>
        ''' The number of items. Nothing unless they are ready
        ''' </summary>
        Public Property Count As Nullable(Of Integer)

        ''' <summary>
        ''' How the items were read. Nothing unless they are ready
        ''' </summary>
        Public Property Source As String

        ''' <summary>
        ''' Why the items could not be read
        ''' </summary>
        Public Property [Error] As String

    End Class

    ''' <summary>
    ''' The images mounted on the computer
    ''' </summary>
    Public Class McpMountedImages

        Public Property Images As List(Of McpMountedImage)

        ''' <summary>
        ''' Whether the program has stopped looking for mounted images for now, so the list may be out of date
        ''' </summary>
        Public Property RefreshPaused As Boolean

    End Class

    Public Class McpMountedImage

        Public Property File As String

        Public Property Index As Integer

        Public Property MountDir As String

        Public Property MountStatus As String

        Public Property MountMode As String

        ''' <summary>
        ''' Whether this is the image of the project loaded in the window
        ''' </summary>
        Public Property IsCurrent As Boolean

    End Class

    ''' <summary>
    ''' The names of the kinds of items. They are part of the MCP format and are never translated
    ''' </summary>
    Public NotInheritable Class McpItemKinds

        Public Const Packages As String = "packages"
        Public Const Features As String = "features"
        Public Const AppxPackages As String = "appx_packages"
        Public Const Capabilities As String = "capabilities"
        Public Const Drivers As String = "drivers"

        Private Sub New()
        End Sub

    End Class

    ''' <summary>
    ''' A page of the items of an image
    ''' </summary>
    Public Class McpItemPage

        ''' <summary>
        ''' The kind of item (see McpItemKinds)
        ''' </summary>
        Public Property Kind As String

        Public Property Generation As Long

        Public Property Source As String

        ''' <summary>
        ''' The number of items of the kind
        ''' </summary>
        Public Property Total As Integer

        ''' <summary>
        ''' The number of items that match the filters, in all the pages
        ''' </summary>
        Public Property Matched As Integer

        ''' <summary>
        ''' Why some items may be missing (see McpItemNotes)
        ''' </summary>
        Public Property Notes As List(Of String)

        Public Property Items As List(Of Object)

        ''' <summary>
        ''' Gets the next page. Nothing in the last one
        ''' </summary>
        Public Property NextCursor As String

    End Class

    ''' <summary>
    ''' An operating system package
    ''' </summary>
    Public Class McpPackageItem

        Public Property Name As String

        Public Property State As String

        Public Property ReleaseType As String

        ''' <summary>
        ''' As DISM returns it, without a time zone
        ''' </summary>
        Public Property InstallTime As String

    End Class

    ''' <summary>
    ''' A feature or capability
    ''' </summary>
    Public Class McpNamedItem

        Public Property Name As String

        Public Property State As String

    End Class

    ''' <summary>
    ''' An AppX package
    ''' </summary>
    Public Class McpAppxItem

        Public Property FullName As String

        Public Property DisplayName As String

        Public Property Architecture As String

        Public Property ResourceId As String

        Public Property Version As String

    End Class

    ''' <summary>
    ''' A driver package
    ''' </summary>
    Public Class McpDriverItem

        Public Property PublishedName As String

        Public Property OriginalFileName As String

        ''' <summary>
        ''' Whether the driver comes with Windows
        ''' </summary>
        Public Property Inbox As Boolean

        Public Property ClassName As String

        Public Property ProviderName As String

        Public Property [Date] As String

        Public Property Version As String

        ''' <summary>
        ''' Whether the computer needs it to start. Nothing when it is not known
        ''' </summary>
        Public Property BootCritical As Nullable(Of Boolean)

    End Class

    ''' <summary>
    ''' Why some items may be missing from a list. They are part of the MCP format and are never translated
    ''' </summary>
    Public NotInheritable Class McpItemNotes

        ''' <summary>
        ''' The program is set to read only third-party drivers
        ''' </summary>
        Public Const ThirdPartyDriversOnly As String = "third_party_drivers_only"
        Public Const NonRemovableAppxSkipped As String = "non_removable_appx_skipped"
        Public Const FrameworkAppxSkipped As String = "framework_appx_skipped"

        Private Sub New()
        End Sub

    End Class

    ''' <summary>
    ''' A WIM, ESD or SWM file
    ''' </summary>
    Public Class McpImageFile

        Public Property Path As String

        Public Property Compression As String

        Public Property PartNumber As Integer

        ''' <summary>
        ''' More than 1 in split images (SWM)
        ''' </summary>
        Public Property TotalParts As Integer

        ''' <summary>
        ''' The index of the image that boots. 0 if there is none
        ''' </summary>
        Public Property BootIndex As Integer

        Public Property TotalBytes As Nullable(Of Long)

        Public Property Images As List(Of McpFileImage)

    End Class

    ''' <summary>
    ''' An image in a file. Values that are not known are Nothing
    ''' </summary>
    Public Class McpFileImage

        Public Property Index As Integer

        Public Property Name As String

        Public Property Description As String

        Public Property Edition As String

        Public Property InstallationType As String

        Public Property Architecture As String

        Public Property Version As String

        Public Property Languages As List(Of String)

        Public Property DefaultLanguage As String

        Public Property TotalBytes As Nullable(Of Long)

        Public Property FileCount As Nullable(Of Long)

        Public Property DirectoryCount As Nullable(Of Long)

        Public Property Created As Nullable(Of Date)

        Public Property Modified As Nullable(Of Date)

    End Class

    ''' <summary>
    ''' A page of the changes recorded for a project
    ''' </summary>
    Public Class McpChangePage

        ''' <summary>
        ''' Whose changes they are (see McpHistoryScopes)
        ''' </summary>
        Public Property Scope As String

        ''' <summary>
        ''' The number of changes in the scope, without filters
        ''' </summary>
        Public Property Total As Integer

        ''' <summary>
        ''' The number of changes that match the filters, in all the pages
        ''' </summary>
        Public Property Matched As Integer

        ''' <summary>
        ''' The number of changes that were recorded but could not be read, so they are missing
        ''' </summary>
        Public Property UnreadableChanges As Integer

        Public Property Changes As List(Of McpChange)

        ''' <summary>
        ''' Gets the next page. Nothing in the last one
        ''' </summary>
        Public Property NextCursor As String

    End Class

    ''' <summary>
    ''' A change made to an image of a project
    ''' </summary>
    Public Class McpChange

        ''' <summary>
        ''' The name of the change. Only unique for the image
        ''' </summary>
        Public Property Id As String

        ''' <summary>
        ''' The name of the class of the operation. Never translated
        ''' </summary>
        Public Property Operation As String

        Public Property OperationNumber As Integer

        Public Property Status As String

        Public Property ErrorCode As String

        Public Property [Error] As String

        Public Property Started As String

        Public Property Ended As String

        ''' <summary>
        ''' Changes made in the same run share it
        ''' </summary>
        Public Property RunId As String

        ''' <summary>
        ''' The identifier of the change that this one reverted, if any
        ''' </summary>
        Public Property Reverts As String

        ''' <summary>
        ''' When the change that this one reverted finished. Nothing if it reverted none, or if that change can't be found
        ''' </summary>
        Public Property RevertsEnded As String

        ''' <summary>
        ''' Whether an agent proposed the change and the user accepted it
        ''' </summary>
        Public Property ProposedByAgent As Boolean

        Public Property ImageFile As String

        Public Property ImageIndex As Integer

        Public Property ImageName As String

        ''' <summary>
        ''' Nothing when the operation does not process items
        ''' </summary>
        Public Property SuccessfulItems As Nullable(Of Integer)

        Public Property FailedItems As Nullable(Of Integer)

        Public Property SkippedItems As Nullable(Of Integer)

        Public Property CancelledItems As Nullable(Of Integer)

        ''' <summary>
        ''' Nothing when they were not requested
        ''' </summary>
        Public Property Items As List(Of McpChangeItem)

        ''' <summary>
        ''' Nothing when they were not requested
        ''' </summary>
        Public Property Options As List(Of McpChangeOption)

        ''' <summary>
        ''' Whether the items and options were requested but are too long to be sent
        ''' </summary>
        Public Property DetailsOmitted As Boolean

    End Class

    ''' <summary>
    ''' An item processed by an operation
    ''' </summary>
    Public Class McpChangeItem

        Public Property Name As String

        Public Property Status As String

        Public Property ErrorCode As String

    End Class

    ''' <summary>
    ''' An option of an operation. Simple values are in Value, lists in Values, and objects in Properties
    ''' </summary>
    Public Class McpChangeOption

        Public Property Name As String

        Public Property Value As String

        ''' <summary>
        ''' Texts, or dictionaries when the items of the list are objects
        ''' </summary>
        Public Property Values As List(Of Object)

        Public Property Properties As Dictionary(Of String, String)

    End Class

    ''' <summary>
    ''' Whose changes to return. They are part of the MCP format and are never translated
    ''' </summary>
    Public NotInheritable Class McpHistoryScopes

        Public Const CurrentImage As String = "current_image"
        Public Const Project As String = "project"

        Private Sub New()
        End Sub

    End Class

    ''' <summary>
    ''' A page of the services of an image or installation
    ''' </summary>
    Public Class McpServicePage

        ''' <summary>
        ''' When the services were read
        ''' </summary>
        Public Property ReadAt As String

        Public Property Total As Integer

        ''' <summary>
        ''' The number of services that match the filters, in all the pages
        ''' </summary>
        Public Property Matched As Integer

        Public Property Services As List(Of McpServiceItem)

        ''' <summary>
        ''' Gets the next page. Nothing in the last one
        ''' </summary>
        Public Property NextCursor As String

    End Class

    ''' <summary>
    ''' A service or driver
    ''' </summary>
    Public Class McpServiceItem

        Public Property Name As String

        Public Property DisplayName As String

        Public Property Type As String

        Public Property StartType As String

        Public Property DelayedStart As Boolean

        ''' <summary>
        ''' Whether it is available in Safe Mode. Nothing when it is not known
        ''' </summary>
        Public Property MinimalSafeBoot As Nullable(Of Boolean)

        ''' <summary>
        ''' Whether it is available in Safe Mode with Networking. Nothing when it is not known
        ''' </summary>
        Public Property NetworkSafeBoot As Nullable(Of Boolean)

        ''' <summary>
        ''' Whether Windows can't work without it, so it can't be changed
        ''' </summary>
        Public Property Critical As Boolean

        Public Property DependsOn As List(Of String)

    End Class

    ''' <summary>
    ''' A change of a plan
    ''' </summary>
    Public Class McpPlannedChangeInfo

        ''' <summary>
        ''' The kind of change (see McpChangeTypes)
        ''' </summary>
        Public Property Type As String

        ''' <summary>
        ''' The folder with the files that it uses
        ''' </summary>
        Public Property Source As String

        Public Property Items As List(Of McpPlannedItemInfo)

        Public Property Warnings As List(Of McpPlanWarningInfo)

    End Class

    ''' <summary>
    ''' Something that a plan changes (see McpPlanRow)
    ''' </summary>
    Public Class McpPlannedItemInfo

        Public Property Name As String

        Public Property DisplayName As String

        Public Property Setting As String

        ''' <summary>
        ''' The value when the plan was made
        ''' </summary>
        Public Property Current As String

        Public Property Proposed As String

        ''' <summary>
        ''' The result (see McpEnumNames.OperationStatuses), or not_run. Nothing until the plan finishes
        ''' </summary>
        Public Property Status As String

        Public Property ErrorCode As String

    End Class

    ''' <summary>
    ''' Something that the user is told about a change (see McpPlanWarning)
    ''' </summary>
    Public Class McpPlanWarningInfo

        Public Property Code As String

        Public Property Name As String

        Public Property Details As List(Of String)

    End Class

    ''' <summary>
    ''' A plan, as clients see it
    ''' </summary>
    Public Class McpPlanInfo

        Public Property PlanId As String

        ''' <summary>
        ''' See McpPlanStates
        ''' </summary>
        Public Property State As String

        Public Property Message As String

        Public Property Created As String

        ''' <summary>
        ''' When it expires, if the user has not decided yet
        ''' </summary>
        Public Property Expires As String

        Public Property ImageFile As String

        Public Property ImageIndex As Integer

        Public Property Changes As List(Of McpPlannedChangeInfo)

    End Class

End Namespace
