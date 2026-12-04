Imports Microsoft.Win32
Imports System.Security.Cryptography

Namespace Utilities.DotNet

    ''' <summary>
    ''' A .NET runtime installer, and the shared frameworks that need to be present for it to be considered installed
    ''' </summary>
    Public Class DotNetRuntimePackage

        Public Property DisplayName As String
        Public Property Frameworks As String()
        Public Property Url As String
        Public Property Sha512 As String

    End Class

    ''' <summary>
    ''' Detects the x64 .NET 10 runtimes required by the System Deployment Services
    ''' </summary>
    ''' <remarks>
    ''' SDS Server, SDS Web and the SharpPXE GUI are framework-dependent win-x64 programs, so the x64 runtimes
    ''' are needed on ARM64 systems as well.
    ''' </remarks>
    Public Class DotNetRuntimeHelper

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

        ''' <summary>
        ''' Gets the runtimes required by SDS that are not installed on this system
        ''' </summary>
        Public Shared Function GetMissingSdsRuntimes() As List(Of DotNetRuntimePackage)
            Return GetMissingSdsRuntimes(GetX64DotNetRoot())
        End Function

        ''' <summary>
        ''' Gets the runtimes required by SDS that are not present in a .NET installation directory
        ''' </summary>
        Public Shared Function GetMissingSdsRuntimes(dotNetRoot As String) As List(Of DotNetRuntimePackage)
            DynaLog.LogMessage("Detecting .NET runtimes required by SDS in " & Quote & dotNetRoot & Quote & "...")
            Dim missing As List(Of DotNetRuntimePackage) = SdsRuntimes.Where(
                Function(package) Not package.Frameworks.All(Function(framework) IsFrameworkInstalled(dotNetRoot, framework))).ToList()
            DynaLog.LogMessage("Missing runtimes: " & If(missing.Any(), String.Join(", ", missing.Select(Function(package) package.DisplayName)), "none"))
            Return missing
        End Function

        ''' <summary>
        ''' Finds the x64 .NET installation the same way .NET programs do: registered location, then default location
        ''' </summary>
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
                DynaLog.LogMessage("Could not get the registered .NET location. Error message: " & ex.Message)
            End Try

            ' ProgramW6432 is the 64-bit Program Files, even in 32-bit processes
            Dim programFiles As String = Environment.GetEnvironmentVariable("ProgramW6432")
            If String.IsNullOrEmpty(programFiles) Then programFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles)
            Dim defaultRoot As String = Path.Combine(programFiles, "dotnet")

            ' On ARM64 systems, the default location is for the ARM64 runtimes, and the x64 ones are in a subdirectory
            Dim architecture As String = Environment.GetEnvironmentVariable("PROCESSOR_ARCHITECTURE", EnvironmentVariableTarget.Machine)
            If String.Equals(architecture, "ARM64", StringComparison.OrdinalIgnoreCase) Then Return Path.Combine(defaultRoot, "x64")
            Return defaultRoot
        End Function

        Private Shared Function IsFrameworkInstalled(dotNetRoot As String, framework As String) As Boolean
            Try
                Dim frameworkPath As String = Path.Combine(dotNetRoot, "shared", framework)
                If Not Directory.Exists(frameworkPath) Then Return False

                ' Preview versions (10.0.0-rc.1...) can't be parsed and are left out, as release programs don't use them.
                ' Directories without a .deps.json file are leftovers from an uninstalled version.
                Return Directory.GetDirectories(frameworkPath).Any(
                    Function(versionPath)
                        Dim frameworkVersion As Version = Nothing
                        Return Version.TryParse(Path.GetFileName(versionPath), frameworkVersion) AndAlso
                            frameworkVersion.Major = RequiredMajorVersion AndAlso
                            File.Exists(Path.Combine(versionPath, framework & ".deps.json"))
                    End Function)
            Catch ex As Exception
                DynaLog.LogMessage("Could not check " & framework & ". Error message: " & ex.Message)
                Return False
            End Try
        End Function

        Public Shared Function MatchesSha512(content As Stream, expectedHash As String) As Boolean
            Using hasher As SHA512 = SHA512.Create()
                Dim actualHash As String = BitConverter.ToString(hasher.ComputeHash(content)).Replace("-", "")
                Return String.Equals(actualHash, expectedHash, StringComparison.OrdinalIgnoreCase)
            End Using
        End Function

    End Class

End Namespace
