Option Strict On

Imports DISMTools.Elements.Contemporaneus.ImageOperations
Imports DISMTools.Elements.Contemporaneus
Imports Microsoft.Dism

Namespace Utilities.Mcp

    ''' <summary>
    ''' The names MCP clients get for enum values. They are part of the MCP format and are never translated
    ''' </summary>
    Public NotInheritable Class McpEnumNames

        Private Sub New()
        End Sub

        Public Shared Function GetMountStatus(Status As DismMountStatus) As String
            Select Case Status
                Case DismMountStatus.Ok : Return "ok"
                Case DismMountStatus.NeedsRemount : Return "needs_remount"
                Case DismMountStatus.Invalid : Return "invalid"
            End Select
            Return Nothing
        End Function

        Public Shared Function GetMountMode(Mode As DismMountMode) As String
            Select Case Mode
                Case DismMountMode.ReadWrite : Return "read_write"
                Case DismMountMode.ReadOnly : Return "read_only"
            End Select
            Return Nothing
        End Function

        Public Shared Function GetArchitecture(Architecture As DismProcessorArchitecture) As String
            Select Case Architecture
                Case DismProcessorArchitecture.Intel : Return "x86"
                Case DismProcessorArchitecture.AMD64 : Return "x64"
                Case DismProcessorArchitecture.ARM : Return "arm"
                Case DismProcessorArchitecture.ARM64 : Return "arm64"
                Case DismProcessorArchitecture.IA64 : Return "ia64"
                Case DismProcessorArchitecture.Neutral : Return "neutral"
            End Select
            Return "unknown"
        End Function

        ''' <summary>
        ''' The names GetPackageState can return
        ''' </summary>
        Public Shared ReadOnly PackageStates As String() = {"not_present", "uninstall_pending", "staged", "removed", "installed", "install_pending", "superseded", "partially_installed"}

        ''' <summary>
        ''' Gets the name of the state of a package, feature or capability
        ''' </summary>
        ''' <remarks>Removed and Resolved have the same value, so ToString can return either of them</remarks>
        Public Shared Function GetPackageState(State As DismPackageFeatureState) As String
            Select Case State
                Case DismPackageFeatureState.NotPresent : Return "not_present"
                Case DismPackageFeatureState.UninstallPending : Return "uninstall_pending"
                Case DismPackageFeatureState.Staged : Return "staged"
                Case DismPackageFeatureState.Removed : Return "removed"
                Case DismPackageFeatureState.Installed : Return "installed"
                Case DismPackageFeatureState.InstallPending : Return "install_pending"
                Case DismPackageFeatureState.Superseded : Return "superseded"
                Case DismPackageFeatureState.PartiallyInstalled : Return "partially_installed"
            End Select
            Return Nothing
        End Function

        Public Shared Function GetReleaseType(ReleaseType As DismReleaseType) As String
            Select Case ReleaseType
                Case DismReleaseType.CriticalUpdate : Return "critical_update"
                Case DismReleaseType.Driver : Return "driver"
                Case DismReleaseType.FeaturePack : Return "feature_pack"
                Case DismReleaseType.Hotfix : Return "hotfix"
                Case DismReleaseType.SecurityUpdate : Return "security_update"
                Case DismReleaseType.SoftwareUpdate : Return "software_update"
                Case DismReleaseType.Update : Return "update"
                Case DismReleaseType.UpdateRollup : Return "update_rollup"
                Case DismReleaseType.LanguagePack : Return "language_pack"
                Case DismReleaseType.Foundation : Return "foundation"
                Case DismReleaseType.ServicePack : Return "service_pack"
                Case DismReleaseType.Product : Return "product"
                Case DismReleaseType.LocalPack : Return "local_pack"
                Case DismReleaseType.Other : Return "other"
                Case DismReleaseType.OnDemandPack : Return "on_demand_pack"
            End Select
            Return Nothing
        End Function

        ''' <summary>
        ''' Gets the name of the status of a kind of item. When there is no image or it is being read, McpItemStates has the names to use
        ''' </summary>
        Public Shared Function GetItemState(State As ImageItemState) As String
            Select Case State
                Case ImageItemState.Ready : Return McpItemStates.Ready
                Case ImageItemState.Failed : Return McpItemStates.Failed
                Case ImageItemState.NotApplicable : Return McpItemStates.NotApplicable
            End Select
            Return McpItemStates.NotLoaded
        End Function

        ''' <summary>
        ''' The names GetOperationStatus can return
        ''' </summary>
        Public Shared ReadOnly OperationStatuses As String() = {"succeeded", "failed", "skipped", "cancelled"}

        ''' <summary>
        ''' Gets the name of the status of an operation or of one of its items
        ''' </summary>
        Public Shared Function GetOperationStatus(Status As ImageOperationStatus) As String
            Select Case Status
                Case ImageOperationStatus.Succeeded : Return "succeeded"
                Case ImageOperationStatus.Failed : Return "failed"
                Case ImageOperationStatus.Skipped : Return "skipped"
                Case ImageOperationStatus.Cancelled : Return "cancelled"
            End Select
            Return Nothing
        End Function

        ''' <summary>
        ''' The names GetServiceStartType can return
        ''' </summary>
        Public Shared ReadOnly ServiceStartTypes As String() = {"boot", "system", "automatic", "manual", "disabled", "unknown"}

        Public Shared Function GetServiceStartType(StartType As WindowsService.ServiceStartType) As String
            Select Case StartType
                Case WindowsService.ServiceStartType.BootLoader : Return "boot"
                Case WindowsService.ServiceStartType.IOSystem : Return "system"
                Case WindowsService.ServiceStartType.Automatic : Return "automatic"
                Case WindowsService.ServiceStartType.Manual : Return "manual"
                Case WindowsService.ServiceStartType.Disabled : Return "disabled"
            End Select
            Return "unknown"
        End Function

        ''' <summary>
        ''' Gets the name of the type of a service. The value can also have flags, such as those of user services
        ''' </summary>
        Public Shared Function GetServiceType(Type As WindowsService.ServiceType) As String
            Dim value As Integer = CInt(Type)
            If value <= 0 Then Return "unknown"
            If (value And 1) <> 0 Then Return "kernel_driver"
            If (value And 2) <> 0 Then Return "file_system_driver"
            If (value And 4) <> 0 Then Return "adapter"
            If (value And 16) <> 0 Then Return "own_process"
            If (value And 32) <> 0 Then Return "shared_process"
            Return "unknown"
        End Function

        Public Shared Function GetItemSource(Source As ImageItemSource) As String
            Select Case Source
                Case ImageItemSource.DismApi : Return "dism_api"
                Case ImageItemSource.DismExecutable : Return "dism_exe"
                Case ImageItemSource.PowerShell : Return "powershell"
            End Select
            Return Nothing
        End Function

    End Class

    ''' <summary>
    ''' Whether the items of a kind can be read. Only Ready means that the list of items is complete
    ''' </summary>
    Public NotInheritable Class McpItemStates

        Public Const NoImage As String = "no_image"
        Public Const Loading As String = "loading"
        Public Const NotLoaded As String = "not_loaded"
        Public Const Failed As String = "failed"
        Public Const NotApplicable As String = "not_applicable"
        Public Const Ready As String = "ready"

        Private Sub New()
        End Sub

    End Class

End Namespace
