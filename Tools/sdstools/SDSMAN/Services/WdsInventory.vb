Imports SdsManager.Api.Models

Namespace Services

    ' What a WDS server holds, as the SDS server read it (GET /api/server/wds/inventory). Values keep the
    ' meaning they have in WDS; WdsMigrator maps them to SDS.

    ''' <summary>Whether the SDS server machine is a WDS server.</summary>
    Public NotInheritable Class WdsStatus
        Public Property Installed As Boolean
        Public Property Running As Boolean
    End Class

    ''' <summary>Result of stopping WDS on the server.</summary>
    Public NotInheritable Class WdsStopResult
        ''' <summary>SharpPXE was restarted, so it could take over the PXE ports.</summary>
        Public Property PxeServerRestarted As Boolean
        ''' <summary>Why SharpPXE could not be restarted.</summary>
        Public Property Warning As String
    End Class

    ''' <summary>Result of the job that copies an image group.</summary>
    Public NotInheritable Class WdsCopyGroupResult
        Public Property Group As String
        Public Property Images As Integer
        Public Property Bytes As Long
        Public Property Warnings As New List(Of String)()
    End Class

    ''' <summary>Everything read from the WDS server.</summary>
    Public NotInheritable Class WdsInventory
        ''' <summary>The RemoteInstall folder (WDSTFTP RootFolder).</summary>
        Public Property RemoteInstall As String
        Public Property Settings As New WdsServerSettings()
        ''' <summary>Content of the WDS client unattend files, by WDS architecture (x86, x64, arm64, arm, x86uefi, x64uefi).</summary>
        Public Property ClientUnattend As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
        Public Property ImageGroups As New List(Of WdsImageGroup)()
        Public Property BootImages As New List(Of WdsBootImage)()
        Public Property DriverGroups As New List(Of WdsDriverGroup)()
        Public Property DriverPackages As New List(Of WdsDriverPackage)()
        Public Property Clients As New List(Of WdsClient)()
        Public Property Transmissions As New List(Of WdsTransmission)()
        ''' <summary>Things that could not be read, or will not carry over as they are.</summary>
        Public Property Warnings As New List(Of String)()

        Public ReadOnly Property InstallImages As IEnumerable(Of WdsInstallImage)
            Get
                Return ImageGroups.SelectMany(Function(g As WdsImageGroup) g.Images)
            End Get
        End Property
    End Class

    ''' <summary>Server policies (WDS server properties) that have an SDS counterpart.</summary>
    Public NotInheritable Class WdsServerSettings
        ''' <summary>False: the server answers no client.</summary>
        Public Property AnswerClients As Boolean = True
        Public Property AnswerOnlyKnownClients As Boolean
        ''' <summary>Pending devices policy: unknown clients wait for approval.</summary>
        Public Property RequireApproval As Boolean
        Public Property PollIntervalSeconds As Integer = 10
        Public Property PollMaxRetry As Integer = 2160
        Public Property PendingMessage As String
        Public Property ApprovedRetentionDays As Integer = 30
        Public Property NamingPolicy As String
        ''' <summary>ServerDomain, UserDomain, UserOU or Custom (WDS_MACHINE_OU_TYPE).</summary>
        Public Property OuType As String
        Public Property NewMachineOU As String
        Public Property JoinDomain As Boolean = True
        ''' <summary>Pending device defaults (x64): Full or JoinOnly.</summary>
        Public Property DefaultJoinRights As String
        Public Property DefaultJoinUser As String
        Public Property ClientLoggingEnabled As Boolean
        ''' <summary>0 off, 1 errors, 2 warnings, 3 info.</summary>
        Public Property ClientLogLevel As Integer = 3
        Public Property DefaultBootProgram As String
        Public Property MulticastStart As String
        Public Property MulticastEnd As String
        Public Property UdpStartPort As Integer
        Public Property UdpEndPort As Integer
        ''' <summary>None, AutoDisconnect or Multistream (WDSTRANSPORT_SLOW_CLIENT_HANDLING_TYPE).</summary>
        Public Property SlowClientPolicy As String
        Public Property AutoDisconnectKbps As Integer
        Public Property MultistreamCount As Integer = 2
        Public Property SlowClientFallback As Boolean = True
        Public Property MulticastTtl As Integer
    End Class

    Public NotInheritable Class WdsImageGroup
        Public Property Name As String
        ''' <summary>What copying the group takes: Res.RWM plus the metadata WIMs.</summary>
        Public Property Bytes As Long
        ''' <summary>Permissions set on the group itself; Nothing when it only inherits.</summary>
        Public Property Acl As AclDto
        Public Property Images As New List(Of WdsInstallImage)()
    End Class

    Public NotInheritable Class WdsInstallImage
        ''' <summary>The WDS image id, {GUID}; driver group InstallImage filters name images by it.</summary>
        Public Property Id As String
        Public Property Group As String
        Public Property FileName As String
        Public Property Name As String
        Public Property Description As String
        ''' <summary>WDS display order; lower is listed first.</summary>
        Public Property Priority As Long
        ''' <summary>True when the priority was never set (the WDS default).</summary>
        Public Property PriorityDefaulted As Boolean
        Public Property Enabled As Boolean
        Public Property Architecture As String
        Public Property Size As Long
        Public Property HasUnattend As Boolean
        ''' <summary>Permissions set on the image itself; Nothing when it only inherits.</summary>
        Public Property Acl As AclDto
        ''' <summary>Image filters (SMBIOS): which clients see the image.</summary>
        Public Property Filters As New List(Of WdsFilter)()
    End Class

    Public NotInheritable Class WdsBootImage
        Public Property Name As String
        Public Property Description As String
        Public Property FileName As String
        ''' <summary>WDS architecture: x86, x64, arm64...</summary>
        Public Property Architecture As String
        Public Property Priority As Long
        Public Property Enabled As Boolean
        Public Property Size As Long
    End Class

    Public NotInheritable Class WdsDriverPackage
        Public Property Id As String
        Public Property Name As String
        ''' <summary>The INF of the package, a path on the server.</summary>
        Public Property InfPath As String
        Public Property Enabled As Boolean
        Public Property Architecture As String
        Public Property ClassName As String
        Public Property Provider As String
        Public Property Version As String
        ''' <summary>Driver groups the package belongs to.</summary>
        Public Property Groups As New List(Of String)()
    End Class

    Public NotInheritable Class WdsDriverGroup
        Public Property Name As String
        Public Property Enabled As Boolean = True
        ''' <summary>Matched or All.</summary>
        Public Property Applicability As String
        Public Property Filters As New List(Of WdsFilter)()
        Public Property PackageIds As New List(Of String)()
    End Class

    Public NotInheritable Class WdsFilter
        ''' <summary>The SDS filter type when SDS has one (Manufacturer, BiosVendor...), else the WDS key (Uuid, DeviceGroup...).</summary>
        Public Property Type As String
        ''' <summary>Include or Exclude; a WDS operator SDS lacks (GreaterOrEqual, LessOrEqual, Contains) stays as it is.</summary>
        Public Property Policy As String
        Public Property Values As New List(Of String)()
    End Class

    ''' <summary>A prestaged device (WDS client).</summary>
    Public NotInheritable Class WdsClient
        ''' <summary>MAC address or SMBIOS GUID.</summary>
        Public Property DeviceId As String
        Public Property Name As String
        Public Property Group As String
        Public Property BootImagePath As String
        Public Property BootProgram As String
        Public Property ReferralServer As String
        Public Property User As String
        Public Property JoinRights As String
        Public Property JoinDomain As Boolean = True
        Public Property Domain As String
        Public Property OrganizationalUnit As String
        ''' <summary>The WDS client unattend file of the device, and its content (Nothing when it could not be read).</summary>
        Public Property UnattendFile As String
        Public Property UnattendXml As String
    End Class

    ''' <summary>A multicast transmission of an install image.</summary>
    Public NotInheritable Class WdsTransmission
        Public Property Name As String
        Public Property ImageGroup As String
        Public Property FileName As String
        Public Property ImageName As String
        ''' <summary>AutoCast or ScheduledCast.</summary>
        Public Property Type As String
        Public Property ClientThreshold As Integer?
        Public Property StartTime As DateTime?
    End Class

End Namespace
