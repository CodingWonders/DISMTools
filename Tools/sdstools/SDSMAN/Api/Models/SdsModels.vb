Namespace Api.Models

    ''' <summary>Answer of <c>GET /api/changes</c>: what changed since the token that was sent.</summary>
    Public NotInheritable Class ChangeSet
        Public Property Token As String

        ''' <summary>True when the server cannot tell what changed: it can be anything.</summary>
        Public Property All As Boolean

        Public Property Changed As List(Of String)
    End Class

    ' Data shapes of the SDS REST API, one class per schema of /openapi/v1.json (client protocol
    ' schemas left out). JSON names are the camelCase of the property names (SdsRestClient's
    ' resolver). Server enums travel as strings and are kept as String here, so a value added on
    ' the server does not break the console; SdsEnums lists the known values for the editors.

#Region "Server"

    ''' <summary>Answer of <c>GET /api/server</c>: identity, storage locations and object counts.</summary>
    Public NotInheritable Class ServerStatus
        Public Property Server As String
        Public Property Version As String
        Public Property Root As String
        Public Property Shares As ServerShares
        Public Property Folders As ServerFolders
        Public Property DataDirectory As String
        Public Property ActiveDirectory As Boolean
        Public Property Counts As ServerCounts
    End Class

    Public NotInheritable Class ServerShares
        Public Property Images As String
        Public Property Drivers As String
    End Class

    Public NotInheritable Class ServerFolders
        Public Property PxeCore As String
        Public Property Images As String
        Public Property Drivers As String
    End Class

    Public NotInheritable Class ServerCounts
        Public Property ImageGroups As Integer
        Public Property Images As Integer
        Public Property DriverPackages As Integer
        Public Property DriverGroups As Integer
        Public Property Computers As Integer
        Public Property PendingDevices As Integer
        Public Property MulticastTransmissions As Integer
    End Class

    Public NotInheritable Class ServerSettings
        Public Property ResponsePolicy As String
        Public Property RequireApprovalForUnknown As Boolean
        Public Property PendingPollIntervalSeconds As Integer
        Public Property PendingMaxRetries As Integer
        Public Property PendingMessage As String
        Public Property PendingRecordRetentionDays As Integer
        Public Property NamingPolicy As String
        Public Property AccountLocation As String
        Public Property Domain As String
        Public Property OrganizationalUnit As String
        Public Property JoinDomain As Boolean
        Public Property DefaultJoinRights As String
        Public Property DefaultJoinUser As String
        Public Property ClientLoggingEnabled As Boolean
        Public Property ClientLoggingLevel As String
        Public Property ClientLogRetentionDays As Integer
        Public Property DefaultBootProgram As String
        Public Property MulticastAddressStart As String
        Public Property MulticastAddressEnd As String
        Public Property MulticastPortStart As Integer
        Public Property MulticastPortEnd As Integer
        Public Property MulticastTransferMode As String
        Public Property MulticastSlowClientThresholdKbps As Integer
        Public Property MulticastFallbackToUnicast As Boolean
        ''' <summary>Send rate of the fastest stream in KBps; 0 = unlimited.</summary>
        Public Property MulticastMaxRateKbps As Integer
        ''' <summary>IP TTL of multicast packets, 1 to 255.</summary>
        Public Property MulticastTimeToLive As Integer
    End Class

    Public NotInheritable Class ReconcileReport
        Public Property GroupsImported As List(Of String)
        Public Property GroupsRecreated As List(Of String)
        Public Property ImagesImported As List(Of String)
        Public Property ImagesMissing As List(Of String)
        Public Property ImagesRestored As List(Of String)
        Public Property DriversImported As List(Of String)
        Public Property DriversMissing As List(Of String)
        Public Property DriverFoldersIgnored As List(Of String)
        Public Property Errors As List(Of String)
    End Class

    ''' <summary>A background job (add, export, copy, move, replace, compact, driver import).</summary>
    Public NotInheritable Class Job
        Public Property Id As String
        Public Property Type As String
        Public Property Description As String
        ''' <summary>Queued, Running, Succeeded or Failed.</summary>
        Public Property Status As String
        Public Property Progress As Integer
        ''' <summary>What the job is doing, or where it stopped when it failed. Nothing on servers that do not report it.</summary>
        Public Property Stage As String
        Public Property ResultJson As String
        Public Property [Error] As String
        Public Property RequestedBy As String
        Public Property CreatedUtc As DateTime
        Public Property StartedUtc As DateTime?
        ''' <summary>When the progress was saved. Nothing on servers that do not report it.</summary>
        Public Property ProgressUtc As DateTime?
        Public Property CompletedUtc As DateTime?

        Public ReadOnly Property IsFinished As Boolean
            Get
                Return Status = "Succeeded" OrElse Status = "Failed"
            End Get
        End Property
    End Class

    ''' <summary>Answer of <c>POST /api/uploads</c>.</summary>
    Public NotInheritable Class UploadResult
        Public Property UploadId As String
        Public Property FileName As String
        Public Property Size As Long
    End Class

#End Region

#Region "Images"

    Public NotInheritable Class ImageGroupDto
        Public Property Id As Integer
        Public Property Name As String
        Public Property Description As String
        Public Property ImageCount As Integer
        Public Property ResourceFileBytes As Long
        Public Property UncPath As String
        Public Property CreatedUtc As DateTime
        Public Property ModifiedUtc As DateTime
    End Class

    Public NotInheritable Class ImageDto
        Public Property Id As Integer
        Public Property GroupId As Integer
        Public Property GroupName As String
        Public Property FileName As String
        Public Property Name As String
        Public Property Description As String
        Public Property Architecture As String
        Public Property ProductName As String
        Public Property EditionId As String
        Public Property InstallationType As String
        Public Property ProductType As String
        Public Property Flags As String
        Public Property Version As String
        Public Property ServicePackLevel As Integer
        Public Property Hal As String
        Public Property Languages As List(Of String)
        Public Property DefaultLanguage As String
        Public Property TotalBytes As Long
        Public Property FileCount As Long
        Public Property Priority As Integer
        Public Property Enabled As Boolean
        ''' <summary>Image filters; empty when every client sees the image.</summary>
        Public Property Filters As List(Of ImageFilterDto)
        Public Property HasUnattend As Boolean
        ''' <summary>Importing, Ready, Missing or Error.</summary>
        Public Property Status As String
        Public Property StatusMessage As String
        Public Property MetadataUnc As String
        Public Property ResourceUnc As String
        Public Property UnattendUnc As String
        Public Property CreatedUtc As DateTime
        Public Property ModifiedUtc As DateTime
    End Class

    ''' <summary>
    ''' Install image filter (WDS image filter): which clients see the image, from the SMBIOS
    ''' data they report. A client sees the image only when all of its filters are satisfied.
    ''' </summary>
    Public NotInheritable Class ImageFilterDto
        ''' <summary>One of SdsEnums.ImageFilterTypes.</summary>
        Public Property Type As String
        ''' <summary>Include (the client value equals one of the values) or Exclude (it equals none).</summary>
        Public Property Policy As String
        Public Property Values As List(Of String)
    End Class

    ''' <summary>One image inside a source WIM (<c>POST /api/images/inspect</c>).</summary>
    Public NotInheritable Class WimImageInfo
        Public Property Index As Integer
        Public Property Name As String
        Public Property Description As String
        Public Property DisplayName As String
        Public Property DisplayDescription As String
        Public Property Flags As String
        Public Property Architecture As String
        Public Property ProductName As String
        Public Property EditionId As String
        Public Property InstallationType As String
        Public Property ProductType As String
        Public Property Hal As String
        Public Property Languages As List(Of String)
        Public Property DefaultLanguage As String
        Public Property Version As String
        Public Property ServicePackLevel As Integer
        Public Property TotalBytes As Long
        Public Property DirectoryCount As Long
        Public Property FileCount As Long
        Public Property CreationTimeUtc As DateTime?
        Public Property LastModificationTimeUtc As DateTime?
    End Class

    ''' <summary>NTFS permissions of an image group folder or image file (WDS user filter).</summary>
    Public NotInheritable Class AclDto
        Public Property InheritFromParent As Boolean
        Public Property Entries As List(Of AclEntryDto)
    End Class

    Public NotInheritable Class AclEntryDto
        Public Property Identity As String
        ''' <summary>Read, Modify or FullControl.</summary>
        Public Property Access As String
        Public Property Allow As Boolean
        Public Property Inherited As Boolean
        Public Property Rights As String
    End Class

#End Region

#Region "Drivers"

    Public NotInheritable Class DriverPackageDto
        Public Property Id As String
        Public Property FolderName As String
        Public Property InfName As String
        Public Property DisplayName As String
        Public Property ClassName As String
        Public Property ClassGuid As String
        Public Property Provider As String
        Public Property Version As String
        Public Property DriverDate As String
        Public Property Architecture As String
        Public Property CatalogFile As String
        Public Property Signed As Boolean
        Public Property BootCritical As Boolean
        Public Property Enabled As Boolean
        Public Property SizeBytes As Long
        Public Property ImportedUtc As DateTime
        Public Property HardwareIdCount As Integer
        Public Property Groups As List(Of String)
        Public Property UncPath As String
        Public Property HardwareIds As List(Of HardwareIdDto)
    End Class

    Public NotInheritable Class HardwareIdDto
        Public Property HardwareId As String
        Public Property Description As String
    End Class

    Public NotInheritable Class DriverGroupDto
        Public Property Id As Integer
        Public Property Name As String
        Public Property Description As String
        Public Property Enabled As Boolean
        ''' <summary>Matching or All.</summary>
        Public Property Applicability As String
        Public Property Filters As List(Of DriverFilterDto)
        Public Property PackageCount As Integer
        Public Property CreatedUtc As DateTime
    End Class

    Public NotInheritable Class DriverFilterDto
        Public Property Type As String
        ''' <summary>Include or Exclude.</summary>
        Public Property Policy As String
        Public Property Values As List(Of String)
    End Class

    Public NotInheritable Class DriverGroupRequest
        Public Property Name As String
        Public Property Description As String
        Public Property Enabled As Boolean
        Public Property Applicability As String
        Public Property Filters As List(Of DriverFilterDto)
    End Class

    Public NotInheritable Class DriverGroupMembershipRequest
        Public Property PackageIds As List(Of String)
    End Class

#End Region

#Region "Computers"

    Public NotInheritable Class ComputerDto
        Public Property Id As Integer
        Public Property Name As String
        Public Property MacAddress As String
        Public Property SmbiosGuid As String
        Public Property Description As String
        Public Property Architecture As String
        Public Property JoinDomain As Boolean
        Public Property Domain As String
        Public Property OrganizationalUnit As String
        Public Property User As String
        Public Property JoinRights As String
        Public Property ReferralServer As String
        Public Property BootProgram As String
        Public Property BootImagePath As String
        Public Property HasClientUnattend As Boolean
        Public Property ImageGroup As String
        Public Property InstallImageId As Integer?
        ''' <summary>Prestaged, Approved or ActiveDirectory.</summary>
        Public Property Origin As String
        ''' <summary>NotApplicable, InSync or Failed.</summary>
        Public Property DirectorySync As String
        Public Property DistinguishedName As String
        Public Property DirectoryError As String
        Public Property LastSeenUtc As DateTime?
        Public Property CreatedUtc As DateTime
        Public Property ModifiedUtc As DateTime
    End Class

    Public NotInheritable Class PendingDeviceDto
        Public Property RequestId As Long
        Public Property MacAddress As String
        Public Property SmbiosGuid As String
        Public Property Architecture As String
        Public Property IpAddress As String
        Public Property ReportedName As String
        ''' <summary>Pending, Approved or Rejected.</summary>
        Public Property Status As String
        Public Property FirstSeenUtc As DateTime
        Public Property LastSeenUtc As DateTime
        Public Property DecidedUtc As DateTime?
        Public Property DecidedBy As String
        Public Property Message As String
        Public Property ComputerId As Integer?
    End Class

    Public NotInheritable Class ClientLogEntry
        Public Property Id As Long
        Public Property TimestampUtc As DateTime
        ''' <summary>Errors, Warnings or Info.</summary>
        Public Property Level As String
        Public Property MacAddress As String
        Public Property IpAddress As String
        Public Property ComputerName As String
        Public Property Phase As String
        Public Property ImageName As String
        Public Property Message As String
    End Class

#End Region

#Region "Multicast"

    Public NotInheritable Class MulticastDto
        Public Property Id As Integer
        Public Property Name As String
        Public Property InstallImageId As Integer
        Public Property ImageName As String
        ''' <summary>AutoCast or ScheduledCast.</summary>
        Public Property Type As String
        ''' <summary>Waiting, Active or Stopped.</summary>
        Public Property State As String
        Public Property StartClientThreshold As Integer?
        Public Property StartTimeUtc As DateTime?
        Public Property CreatedUtc As DateTime
        Public Property ActivatedUtc As DateTime?
        Public Property ConnectedClients As Integer
        Public Property Clients As List(Of MulticastClientDto)
        ''' <summary>Where and what the server sends; Nothing until active and the payload is ready.</summary>
        Public Property Session As MulticastSessionDto
        ''' <summary>Why the sender failed; POST .../start retries.</summary>
        Public Property LastError As String
    End Class

    Public NotInheritable Class MulticastSessionDto
        Public Property SessionId As Long
        Public Property BlockSize As Integer
        Public Property FileLength As Long
        Public Property TotalBlocks As Integer
        Public Property Sha256 As String
        Public Property FallbackToUnicast As Boolean
        ''' <summary>One per stream of the transfer mode, fastest first.</summary>
        Public Property Streams As List(Of MulticastStreamDto)
    End Class

    Public NotInheritable Class MulticastStreamDto
        Public Property Index As Integer
        Public Property Address As String
        Public Property Port As Integer
        ''' <summary>Send rate; 0 = unlimited.</summary>
        Public Property RateKBps As Integer
    End Class

    Public NotInheritable Class MulticastClientDto
        Public Property Id As Integer
        Public Property MacAddress As String
        Public Property IpAddress As String
        Public Property ComputerName As String
        Public Property PercentComplete As Integer
        Public Property JoinedUtc As DateTime
        Public Property LeftUtc As DateTime?
        ''' <summary>Stream the client listens to; 0 is the fastest.</summary>
        Public Property Stream As Integer
        ''' <summary>Set when the server or an administrator disconnected the client.</summary>
        Public Property DisconnectReason As String
    End Class

#End Region

    ''' <summary>Known values of the server enums, for the editors (from Sds.Data / Sds.Core).</summary>
    Public NotInheritable Class SdsEnums
        Private Sub New()
        End Sub

        Public Shared ReadOnly Architectures As String() = {"x86", "amd64", "arm64"}
        Public Shared ReadOnly ResponsePolicies As String() = {"RespondToNone", "KnownOnly", "All"}
        Public Shared ReadOnly AccountLocations As String() = {"ServerDomain", "UserDomain", "UserOrganizationalUnit", "Specific"}
        Public Shared ReadOnly JoinRights As String() = {"JoinOnly", "Full"}
        Public Shared ReadOnly ClientLogLevels As String() = {"None", "Errors", "Warnings", "Info"}
        Public Shared ReadOnly MulticastTransferModes As String() = {"SingleSession", "TwoStreams", "ThreeStreams"}
        Public Shared ReadOnly MulticastTypes As String() = {"AutoCast", "ScheduledCast"}
        Public Shared ReadOnly PendingStatuses As String() = {"Pending", "Approved", "Rejected"}
        Public Shared ReadOnly AclAccess As String() = {"Read", "Modify", "FullControl"}
        Public Shared ReadOnly DriverApplicability As String() = {"Matching", "All"}
        Public Shared ReadOnly DriverFilterPolicies As String() = {"Include", "Exclude"}
        Public Shared ReadOnly ImageFilterTypes As String() = {"Manufacturer", "Model", "ChassisType", "BiosVendor", "BiosVersion", "Uuid"}
        Public Shared ReadOnly DriverFilterTypes As String() = {"Manufacturer", "Model", "ChassisType", "BiosVendor", "BiosVersion", "InstallImage", "OsVersion", "OsEdition", "OsLanguage"}
    End Class

End Namespace
