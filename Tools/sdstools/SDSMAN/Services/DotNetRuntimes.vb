Imports Microsoft.Win32
Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Security.Cryptography

Namespace Services

    ''' <summary>A .NET runtime installer, and the shared frameworks that must be present for it to count as installed.</summary>
    Public NotInheritable Class DotNetRuntimePackage
        Public Property DisplayName As String
        Public Property Frameworks As String()
        Public Property Url As String
        Public Property Sha512 As String
    End Class

    ''' <summary>
    ''' Finds the x64 .NET 10 runtimes the System Deployment Services need. SDS Server, SDS Web and the
    ''' SharpPXE GUI are framework-dependent win-x64 programs, so ARM64 systems need the x64 runtimes too.
    ''' </summary>
    Public NotInheritable Class DotNetRuntimes

        Private Const RequiredMajorVersion As Integer = 10

        ' When updating these, get the URLs and hashes from Microsoft's release metadata:
        ' https://builds.dotnet.microsoft.com/dotnet/release-metadata/10.0/releases.json
        Private Shared ReadOnly SdsRuntimes As DotNetRuntimePackage() = {
            New DotNetRuntimePackage() With {
                .DisplayName = ".NET Desktop Runtime 10.0.15 (x64)",
                .Frameworks = {"Microsoft.NETCore.App", "Microsoft.WindowsDesktop.App"},
                .Url = "https://builds.dotnet.microsoft.com/dotnet/WindowsDesktop/10.0.15/windowsdesktop-runtime-10.0.15-win-x64.exe",
                .Sha512 = "f838960962172f1a769c49fa600e6f60f56f8d08a28e3cb878890ffc2e3a7a2e1b65697588e23efa767b8b8e8523ec01f55e875120507dde16d9a0869102dab3"
            },
            New DotNetRuntimePackage() With {
                .DisplayName = "ASP.NET Core Runtime 10.0.15 (x64)",
                .Frameworks = {"Microsoft.AspNetCore.App"},
                .Url = "https://builds.dotnet.microsoft.com/dotnet/aspnetcore/Runtime/10.0.15/aspnetcore-runtime-10.0.15-win-x64.exe",
                .Sha512 = "716a82305a97b74fed21a982af4ca0f6d2c68489b6bfd1a88d565f8dbc73591873eb6c9e5289af6686e1b0a8090501ee920bb65e83dd506ff71f6ad932edc8d1"
            }
        }

        Private Sub New()
        End Sub

        ''' <summary>The runtimes SDS needs that are not installed on this computer.</summary>
        Public Shared Function GetMissing() As List(Of DotNetRuntimePackage)
            Return GetMissing(GetX64DotNetRoot())
        End Function

        ''' <summary>The runtimes SDS needs that are not in a .NET installation folder.</summary>
        Public Shared Function GetMissing(dotNetRoot As String) As List(Of DotNetRuntimePackage)
            Return SdsRuntimes.Where(Function(package As DotNetRuntimePackage) Not package.Frameworks.All(Function(framework As String) IsFrameworkInstalled(dotNetRoot, framework))).ToList()
        End Function

        ''' <summary>Finds the x64 .NET installation the way .NET programs do: the registered location, then the default one.</summary>
        Private Shared Function GetX64DotNetRoot() As String
            Try
                ' .NET always registers its location in the 32-bit view
                Using baseKey As RegistryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32),
                      versionKey As RegistryKey = baseKey.OpenSubKey("SOFTWARE\dotnet\Setup\InstalledVersions\x64", False)
                    If versionKey IsNot Nothing Then
                        Dim location As String = TryCast(versionKey.GetValue("InstallLocation"), String)
                        If Not String.IsNullOrWhiteSpace(location) Then Return location
                    End If
                End Using
            Catch ex As Exception
                Trace.WriteLine("Could not get the registered .NET location: " & ex.Message)
            End Try

            ' ProgramW6432 is the 64-bit Program Files, even in 32-bit processes
            Dim programFiles As String = Environment.GetEnvironmentVariable("ProgramW6432")
            If String.IsNullOrEmpty(programFiles) Then programFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles)
            Dim defaultRoot As String = Path.Combine(programFiles, "dotnet")

            ' On ARM64 systems the default location holds the ARM64 runtimes, and the x64 ones are in a sub folder
            Dim architecture As String = Environment.GetEnvironmentVariable("PROCESSOR_ARCHITECTURE", EnvironmentVariableTarget.Machine)
            If String.Equals(architecture, "ARM64", StringComparison.OrdinalIgnoreCase) Then Return Path.Combine(defaultRoot, "x64")
            Return defaultRoot
        End Function

        Private Shared Function IsFrameworkInstalled(dotNetRoot As String, framework As String) As Boolean
            Try
                Dim frameworkPath As String = Path.Combine(dotNetRoot, "shared", framework)
                If Not Directory.Exists(frameworkPath) Then Return False

                ' Preview versions (10.0.0-rc.1...) cannot be parsed and are left out, as release programs do not use them.
                ' Folders without a .deps.json file are leftovers of an uninstalled version.
                Return Directory.GetDirectories(frameworkPath).Any(
                    Function(versionPath As String)
                        Dim frameworkVersion As Version = Nothing
                        Return Version.TryParse(Path.GetFileName(versionPath), frameworkVersion) AndAlso
                            frameworkVersion.Major = RequiredMajorVersion AndAlso
                            File.Exists(Path.Combine(versionPath, framework & ".deps.json"))
                    End Function)
            Catch ex As Exception
                Trace.WriteLine("Could not check " & framework & ": " & ex.Message)
                Return False
            End Try
        End Function

        Public Shared Function MatchesSha512(content As Stream, expectedHash As String) As Boolean
            Using hasher As SHA512 = SHA512.Create()
                Dim actualHash As String = BitConverter.ToString(hasher.ComputeHash(content)).Replace("-", "")
                Return String.Equals(actualHash, expectedHash, StringComparison.OrdinalIgnoreCase)
            End Using
        End Function

#Region "Metered connections"

        ' NLM_CONNECTION_COST: Fixed, Variable, OverDataLimit and Roaming
        Private Const MeteredCosts As UInteger = &H2UI Or &H4UI Or &H10000UI Or &H40000UI

        <ComImport(), Guid("DCB00008-570F-4A9B-8D69-199FDBA5723B"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)>
        Private Interface INetworkCostManager
            Sub GetCost(ByRef cost As UInteger, destination As IntPtr)
        End Interface

        ''' <summary>True when Windows says the current connection is metered. Windows 7 has no metered connections.</summary>
        Public Shared Function IsConnectionMetered() As Boolean
            Dim manager As Object = Nothing
            Try
                ' CLSID_NetworkListManager
                manager = Activator.CreateInstance(Type.GetTypeFromCLSID(New Guid("DCB00C01-570F-4A9B-8D69-199FDBA5723B")))
                Dim cost As UInteger = 0
                DirectCast(manager, INetworkCostManager).GetCost(cost, IntPtr.Zero)
                Return (cost And MeteredCosts) <> 0
            Catch ex As Exception
                Trace.WriteLine("Could not get the cost of the connection: " & ex.Message)
                Return False
            Finally
                If manager IsNot Nothing Then Marshal.ReleaseComObject(manager)
            End Try
        End Function

#End Region

    End Class

End Namespace
