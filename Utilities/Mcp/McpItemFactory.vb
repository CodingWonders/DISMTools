Option Strict On

Imports System.Globalization
Imports System.IO
Imports DISMTools.Elements.Contemporaneus
Imports Microsoft.Dism

Namespace Utilities.Mcp

    ''' <summary>
    ''' Converts the items of an image, which come from the DISM API or from the backup lists, to what MCP clients get
    ''' </summary>
    Public NotInheritable Class McpItemFactory

        Private Sub New()
        End Sub

        Public Shared Function Create(Item As Object) As McpItem
            If TypeOf Item Is DismPackage Then
                Dim package As DismPackage = DirectCast(Item, DismPackage)
                Return CreatePackage(package.PackageName, package.PackageState, package.ReleaseType, package.InstallTime)
            ElseIf TypeOf Item Is ImagePackage Then
                Dim package As ImagePackage = DirectCast(Item, ImagePackage)
                Return CreatePackage(package.PackageName, package.PackageState, package.PackageReleaseType, package.PackageInstallTime)
            ElseIf TypeOf Item Is DismFeature Then
                Dim feature As DismFeature = DirectCast(Item, DismFeature)
                Return CreateNamedItem(feature.FeatureName, feature.State)
            ElseIf TypeOf Item Is ImageFeature Then
                Dim feature As ImageFeature = DirectCast(Item, ImageFeature)
                Return CreateNamedItem(feature.FeatureName, feature.FeatureState)
            ElseIf TypeOf Item Is DismCapability Then
                Dim capability As DismCapability = DirectCast(Item, DismCapability)
                Return CreateNamedItem(capability.Name, capability.State)
            ElseIf TypeOf Item Is ImageCapability Then
                Dim capability As ImageCapability = DirectCast(Item, ImageCapability)
                Return CreateNamedItem(capability.CapabilityName, capability.CapabilityState)
            ElseIf TypeOf Item Is DismAppxPackage Then
                ' The full name is PackageName here, but PackageFullName in the backup list
                Dim package As DismAppxPackage = DirectCast(Item, DismAppxPackage)
                Return CreateAppxPackage(package.PackageName, package.DisplayName, package.Architecture, package.ResourceId, package.Version)
            ElseIf TypeOf Item Is ImageAppxPackage Then
                Dim package As ImageAppxPackage = DirectCast(Item, ImageAppxPackage)
                Return CreateAppxPackage(package.PackageFullName, package.PackageName, package.PackageArchitecture, package.PackageResourceId, package.PackageVersion)
            ElseIf TypeOf Item Is DismDriverPackage Then
                Dim driver As DismDriverPackage = DirectCast(Item, DismDriverPackage)
                Return CreateDriver(driver.PublishedName, driver.OriginalFileName, driver.InBox, driver.ClassName, driver.ProviderName, driver.Date, driver.Version, driver.BootCritical)
            ElseIf TypeOf Item Is ImageDriver Then
                Dim driver As ImageDriver = DirectCast(Item, ImageDriver)
                Dim driverDate As Date
                ' This is the text of the DISM executable, which is always run in English
                If Not Date.TryParse(driver.DriverDate, CultureInfo.InvariantCulture, DateTimeStyles.None, driverDate) Then driverDate = Date.MinValue
                Return CreateDriver(driver.DriverPublishedName, driver.DriverOriginalFileName, driver.DriverInbox, driver.DriverClassName, driver.DriverProviderName,
                                    driverDate, driver.DriverVersion, Nothing)
            End If
            Throw New ArgumentException("This type of item is not supported.", "Item")
        End Function

        Private Shared Function CreatePackage(Name As String, State As DismPackageFeatureState, ReleaseType As DismReleaseType, InstallTime As Date) As McpItem
            Dim stateName As String = McpEnumNames.GetPackageState(State)
            Return New McpItem() With {
                .SortKey = Name,
                .Names = New String() {Name},
                .State = stateName,
                .Content = New McpPackageItem() With {
                    .Name = Name,
                    .State = stateName,
                    .ReleaseType = McpEnumNames.GetReleaseType(ReleaseType),
                    .InstallTime = FormatDate(InstallTime, "yyyy-MM-ddTHH:mm:ss")
                }
            }
        End Function

        Private Shared Function CreateNamedItem(Name As String, State As DismPackageFeatureState) As McpItem
            Dim stateName As String = McpEnumNames.GetPackageState(State)
            Return New McpItem() With {
                .SortKey = Name,
                .Names = New String() {Name},
                .State = stateName,
                .Content = New McpNamedItem() With {.Name = Name, .State = stateName}
            }
        End Function

        Private Shared Function CreateAppxPackage(FullName As String, DisplayName As String, Architecture As DismProcessorArchitecture, ResourceId As String, Version As Version) As McpItem
            Return New McpItem() With {
                .SortKey = FullName,
                .Names = New String() {FullName, DisplayName},
                .Content = New McpAppxItem() With {
                    .FullName = FullName,
                    .DisplayName = NullIfEmpty(DisplayName),
                    .Architecture = McpEnumNames.GetArchitecture(Architecture),
                    .ResourceId = NullIfEmpty(ResourceId),
                    .Version = If(Version Is Nothing, Nothing, Version.ToString())
                }
            }
        End Function

        Private Shared Function CreateDriver(PublishedName As String, OriginalFileName As String, Inbox As Boolean, ClassName As String, ProviderName As String,
                                             DriverDate As Date, Version As Version, BootCritical As Nullable(Of Boolean)) As McpItem
            ' DISM returns the full path of this file in the driver store
            Dim fileName As String = NullIfEmpty(OriginalFileName)
            If fileName IsNot Nothing Then fileName = fileName.Substring(fileName.LastIndexOf("\"c) + 1)
            Return New McpItem() With {
                .SortKey = PublishedName,
                .Names = New String() {PublishedName, fileName, ClassName, ProviderName},
                .Content = New McpDriverItem() With {
                    .PublishedName = PublishedName,
                    .OriginalFileName = fileName,
                    .Inbox = Inbox,
                    .ClassName = NullIfEmpty(ClassName),
                    .ProviderName = NullIfEmpty(ProviderName),
                    .Date = FormatDate(DriverDate, "yyyy-MM-dd"),
                    .Version = If(Version Is Nothing, Nothing, Version.ToString()),
                    .BootCritical = BootCritical
                }
            }
        End Function

        ''' <summary>
        ''' Formats a date. DISM uses dates from 1601 or earlier when it does not know them
        ''' </summary>
        Private Shared Function FormatDate(Value As Date, Format As String) As String
            If Value.Year <= 1601 Then Return Nothing
            Return Value.ToString(Format, CultureInfo.InvariantCulture)
        End Function

        Private Shared Function NullIfEmpty(Text As String) As String
            Return If(String.IsNullOrEmpty(Text), Nothing, Text)
        End Function

    End Class

End Namespace
