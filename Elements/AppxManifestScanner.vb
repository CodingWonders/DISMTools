Imports System.IO
Imports System.Xml.Linq
Imports Microsoft.VisualBasic.ControlChars

Namespace Elements

    ''' <summary>
    ''' What the manifest of an AppX package (APPX, MSIX, APPXBUNDLE, MSIXBUNDLE, or one of their encrypted forms) says about it
    ''' </summary>
    Public Class AppxManifestInfo

        ''' <summary>
        ''' The package or folder that was scanned
        ''' </summary>
        Public Property PackageFile As String = ""

        ''' <summary>
        ''' Whether the package is an unpacked package (a folder)
        ''' </summary>
        Public Property IsFolder As Boolean

        ''' <summary>
        ''' Whether the package is a bundle (APPXBUNDLE or MSIXBUNDLE)
        ''' </summary>
        Public Property IsBundle As Boolean

        ''' <summary>
        ''' Whether the package is encrypted (EAPPX, EMSIX, EAPPXBUNDLE, EMSIXBUNDLE)
        ''' </summary>
        Public Property IsEncrypted As Boolean

        ''' <summary>
        ''' Whether the identity of the package could be read. False for encrypted bundles, whose manifest cannot be extracted
        ''' </summary>
        Public Property HasIdentity As Boolean

        ''' <summary>
        ''' The name of the package (the Name attribute of its identity), such as Microsoft.WindowsCalculator
        ''' </summary>
        Public Property Name As String = ""

        ''' <summary>
        ''' The publisher of the package
        ''' </summary>
        Public Property Publisher As String = ""

        ''' <summary>
        ''' The version of the package. For bundles, this is the version of the bundle, which can be different from the version of its packages
        ''' </summary>
        Public Property Version As String = ""

        ''' <summary>
        ''' The processor architecture of the package (x86, x64, arm, arm64 or neutral). Empty for bundles
        ''' </summary>
        Public Property Architecture As String = ""

        ''' <summary>
        ''' Whether the bundle contains stub packages
        ''' </summary>
        Public Property SupportsStub As Boolean

        ''' <summary>
        ''' For bundles, the file name of the main application package inside the bundle, as stored in the archive (spaces as %20)
        ''' </summary>
        Public Property MainPackageFileName As String = ""

        ''' <summary>
        ''' For bundles, the version of the main application package
        ''' </summary>
        Public Property MainPackageVersion As String = ""

        ''' <summary>
        ''' For bundles, the processor architecture of the main application package
        ''' </summary>
        Public Property MainPackageArchitecture As String = ""

        ''' <summary>
        ''' Creates the AppX package used by the AppX addition dialog and operation
        ''' </summary>
        Public Function ToAppxPackage() As AppxPackage
            Dim package As New AppxPackage()
            package.PackageFile = PackageFile
            package.PackageName = Name
            package.PackagePublisher = Publisher
            package.PackageVersion = Version
            package.PackageArchitecture = Architecture
            package.SupportsStub = SupportsStub
            package.StubPackageOption = StubPreference.NoPreference
            Return package
        End Function

        Public Overrides Function ToString() As String
            Return String.Format("{0} {1} ({2}) by {3}{4}", Name, Version, If(IsBundle, "bundle", Architecture), Publisher,
                                 If(IsBundle, String.Format(", main package {0} {1} ({2})", MainPackageFileName, MainPackageVersion, MainPackageArchitecture), ""))
        End Function

    End Class

    ''' <summary>
    ''' Reads the manifests of AppX packages: extracts them from packed packages with 7-Zip (or UnpEax for encrypted packages) and parses their identity
    ''' </summary>
    Public NotInheritable Class AppxManifestScanner

        Private Sub New()
        End Sub

        Public Const ManifestFileName As String = "AppxManifest.xml"
        Public Const BundleManifestPath As String = "AppxMetadata\AppxBundleManifest.xml"

        ''' <summary>
        ''' The path of the 7-Zip executable that extracts files from packages
        ''' </summary>
        Public Shared ReadOnly Property SevenZipPath As String
            Get
                Return Path.Combine(Application.StartupPath, "bin", "utils", If(Environment.Is64BitOperatingSystem, "x64", "x86"), "7z.exe")
            End Get
        End Property

        ''' <summary>
        ''' Determines whether a package file is encrypted, from its extension (EAPPX, EMSIX, EAPPXBUNDLE, EMSIXBUNDLE)
        ''' </summary>
        Public Shared Function IsEncryptedPackage(Package As String) As Boolean
            Return Path.GetExtension(Package).Replace(".", "").Trim().StartsWith("e", StringComparison.OrdinalIgnoreCase)
        End Function

        ''' <summary>
        ''' Determines whether a package file is a bundle, from its extension
        ''' </summary>
        Public Shared Function IsBundlePackage(Package As String) As Boolean
            Return Path.GetExtension(Package).EndsWith("bundle", StringComparison.OrdinalIgnoreCase)
        End Function

        ''' <summary>
        ''' Gets the manifest of an unpacked package (a folder): the bundle manifest if there is one, otherwise the package manifest
        ''' </summary>
        ''' <returns>The path of the manifest, or Nothing when the folder has none</returns>
        Public Shared Function FindFolderManifest(PackageFolder As String) As String
            Dim bundleManifest As String = Path.Combine(PackageFolder, BundleManifestPath)
            If File.Exists(bundleManifest) Then Return bundleManifest
            Dim packageManifest As String = Path.Combine(PackageFolder, ManifestFileName)
            If File.Exists(packageManifest) Then Return packageManifest
            Return Nothing
        End Function

        ''' <summary>
        ''' Scans a package or unpacked package folder
        ''' </summary>
        ''' <param name="Package">The package file or folder</param>
        ''' <param name="WorkDirectory">
        ''' A directory manifests are extracted to. It is created when needed and its contents are replaced. For encrypted packages, the
        ''' Assets folder is also copied there. The caller deletes it when done
        ''' </param>
        ''' <param name="AllowEncrypted">
        ''' Whether encrypted packages can be unpacked with UnpEax. Encrypted packages can only be added to the active installation, so callers
        ''' that service other images pass False and get an AppxManifestInfo with IsEncrypted set and no identity
        ''' </param>
        ''' <returns>The information of the package, or Nothing when its manifest could not be found or read</returns>
        Public Shared Function Scan(Package As String, WorkDirectory As String, Optional AllowEncrypted As Boolean = True) As AppxManifestInfo
            DynaLog.LogMessage("Scanning AppX package " & Quote & Package & Quote & "...")
            Try
                If Directory.Exists(Package) Then Return ScanFolder(Package)
                If Not File.Exists(Package) Then
                    DynaLog.LogMessage("The package does not exist.")
                    Return Nothing
                End If
                If IsEncryptedPackage(Package) Then Return ScanEncryptedPackage(Package, WorkDirectory, AllowEncrypted)
                Return ScanPackedPackage(Package, WorkDirectory)
            Catch ex As Exception
                DynaLog.LogMessage("Could not scan the AppX package. Error message: " & ex.Message)
                Return Nothing
            End Try
        End Function

        Private Shared Function ScanFolder(PackageFolder As String) As AppxManifestInfo
            Dim manifest As String = FindFolderManifest(PackageFolder)
            If manifest Is Nothing Then
                DynaLog.LogMessage("The folder has no manifest.")
                Return Nothing
            End If
            Dim info As AppxManifestInfo = ParseManifest(manifest, manifest.EndsWith(BundleManifestPath, StringComparison.OrdinalIgnoreCase))
            If info Is Nothing Then Return Nothing
            info.PackageFile = PackageFolder
            info.IsFolder = True
            Return info
        End Function

        Private Shared Function ScanPackedPackage(Package As String, WorkDirectory As String) As AppxManifestInfo
            Dim isBundle As Boolean = IsBundlePackage(Package)
            ResetDirectory(WorkDirectory)
            Dim entry As String = If(isBundle, BundleManifestPath, ManifestFileName)
            Dim exitCode As Integer = RunSevenZip("e " & Quote & Package & Quote & " " & Quote & entry & Quote & " -o" & Quote & WorkDirectory & Quote)
            DynaLog.LogMessage("7-Zip process finished with exit code " & Hex(exitCode))
            Dim manifest As String = Path.Combine(WorkDirectory, Path.GetFileName(entry))
            If exitCode <> 0 OrElse Not File.Exists(manifest) Then Return Nothing
            Dim info As AppxManifestInfo = ParseManifest(manifest, isBundle)
            If info IsNot Nothing Then info.PackageFile = Package
            Return info
        End Function

        Private Shared Function ScanEncryptedPackage(Package As String, WorkDirectory As String, AllowEncrypted As Boolean) As AppxManifestInfo
            Dim info As New AppxManifestInfo() With {.PackageFile = Package, .IsEncrypted = True, .IsBundle = IsBundlePackage(Package)}
            ' UnpEax only unpacks encrypted packages, not encrypted bundles
            If Not AllowEncrypted OrElse info.IsBundle Then Return info

            DynaLog.LogMessage("Running UnpEax to extract the manifest and Store logo assets...")
            Dim unpackProcess As New Process()
            unpackProcess.StartInfo.FileName = Path.Combine(Application.StartupPath, "Tools", "UnpEax", "UnpEax.exe")
            unpackProcess.StartInfo.Arguments = Quote & Package & Quote
            If Not Debugger.IsAttached Then
                unpackProcess.StartInfo.CreateNoWindow = True
                unpackProcess.StartInfo.WindowStyle = ProcessWindowStyle.Hidden
            End If
            unpackProcess.Start()
            unpackProcess.WaitForExit()
            DynaLog.LogMessage("UnpEax process finished with exit code " & Hex(unpackProcess.ExitCode))
            If unpackProcess.ExitCode <> 0 Then Return info

            ' UnpEax unpacks the package next to it, into a folder named after it
            Dim unpackedFolder As String = Path.Combine(Path.GetDirectoryName(Package), Path.GetFileNameWithoutExtension(Package))
            Try
                ResetDirectory(WorkDirectory)
                Dim assetsFolder As String = Path.Combine(unpackedFolder, "Assets")
                If Directory.Exists(assetsFolder) Then
                    Directory.CreateDirectory(Path.Combine(WorkDirectory, "Assets"))
                    For Each asset As String In Directory.GetFiles(assetsFolder)
                        File.Copy(asset, Path.Combine(WorkDirectory, "Assets", Path.GetFileName(asset)), True)
                    Next
                End If
                Dim manifest As String = Path.Combine(WorkDirectory, ManifestFileName)
                File.Copy(Path.Combine(unpackedFolder, ManifestFileName), manifest, True)
                Dim parsed As AppxManifestInfo = ParseManifest(manifest, False)
                If parsed Is Nothing Then Return info
                parsed.PackageFile = Package
                parsed.IsEncrypted = True
                Return parsed
            Finally
                If Directory.Exists(unpackedFolder) Then Directory.Delete(unpackedFolder, True)
            End Try
        End Function

        ''' <summary>
        ''' Reads the identity of a package or bundle from its manifest
        ''' </summary>
        ''' <param name="ManifestFile">The AppxManifest.xml or AppxBundleManifest.xml file</param>
        ''' <param name="IsBundle">Whether the manifest is a bundle manifest</param>
        ''' <returns>The information of the package, or Nothing when the manifest has no identity</returns>
        Public Shared Function ParseManifest(ManifestFile As String, IsBundle As Boolean) As AppxManifestInfo
            Dim document As XDocument = XDocument.Load(ManifestFile)
            ' The identity is a child of the root (Package or Bundle). Namespaces change between schema versions, so only local names are compared
            Dim identity As XElement = document.Root.Elements().FirstOrDefault(Function(element) element.Name.LocalName = "Identity")
            If identity Is Nothing Then
                DynaLog.LogMessage("The manifest has no identity.")
                Return Nothing
            End If

            Dim info As New AppxManifestInfo()
            info.IsBundle = IsBundle
            info.HasIdentity = True
            info.Name = AttributeValue(identity, "Name")
            info.Publisher = AttributeValue(identity, "Publisher")
            info.Version = AttributeValue(identity, "Version")
            info.Architecture = AttributeValue(identity, "ProcessorArchitecture")

            If IsBundle Then
                info.SupportsStub = document.Descendants().Any(Function(element) String.Equals(AttributeValue(element, "IsStub"), "true", StringComparison.OrdinalIgnoreCase))
                ' The main package is the first application package of the bundle
                Dim mainPackage As XElement = document.Descendants().FirstOrDefault(Function(element) element.Name.LocalName = "Package" AndAlso
                                                                                                   String.Equals(AttributeValue(element, "Type"), "application", StringComparison.OrdinalIgnoreCase))
                If mainPackage IsNot Nothing Then
                    info.MainPackageFileName = AttributeValue(mainPackage, "FileName").Replace(" ", "%20").Trim()
                    info.MainPackageVersion = AttributeValue(mainPackage, "Version")
                    info.MainPackageArchitecture = AttributeValue(mainPackage, "Architecture")
                End If
            End If
            DynaLog.LogMessage("Manifest identity: " & info.ToString())
            Return info
        End Function

        Private Shared Function AttributeValue(Element As XElement, AttributeName As String) As String
            Dim attribute As XAttribute = Element.Attributes().FirstOrDefault(Function(elementAttribute) elementAttribute.Name.LocalName = AttributeName)
            If attribute Is Nothing Then Return ""
            Return attribute.Value
        End Function

        Private Shared Sub ResetDirectory(DirectoryPath As String)
            If Directory.Exists(DirectoryPath) Then Directory.Delete(DirectoryPath, True)
            Directory.CreateDirectory(DirectoryPath)
        End Sub

        Private Shared Function RunSevenZip(Arguments As String) As Integer
            Using sevenZip As New Process()
                sevenZip.StartInfo.FileName = SevenZipPath
                sevenZip.StartInfo.Arguments = Arguments & String.Format(" -mmt{0}", Environment.GetEnvironmentVariable("NUMBER_OF_PROCESSORS"))
                sevenZip.StartInfo.CreateNoWindow = True
                sevenZip.StartInfo.WindowStyle = ProcessWindowStyle.Hidden
                sevenZip.StartInfo.UseShellExecute = False
                sevenZip.Start()
                sevenZip.WaitForExit()
                Return sevenZip.ExitCode
            End Using
        End Function

    End Class

End Namespace
