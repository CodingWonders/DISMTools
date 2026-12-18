Imports System.Threading.Tasks
Imports System.IO
Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Adds provisioned AppX packages to the image being serviced (operation 37)
    ''' </summary>
    ''' <remarks>
    ''' Encrypted applications are added with PowerShell when the active installation is serviced, and skipped otherwise.
    ''' Saving changes afterwards is a separate step (8) that the caller queues in the task list. Uses the common options
    ''' DismProgram, DismVersionChecker, BaseArgs, TargetImage, OnlineMgmt and ImageVersion. Cancellation is checked before each package.
    ''' </remarks>
    Public Class AddProvisionedAppxPackagesIO
        Inherits ImageOperation

        ''' <summary>
        ''' This operation changes the image mounted at its mount directory, so it is recorded in the change history of the project
        ''' </summary>
        Public Overrides ReadOnly Property ChangeTarget As ImageChangeTarget
            Get
                Return ImageChangeTarget.ServicedImage
            End Get
        End Property

        ''' <summary>
        ''' The packages to add (List(Of AppxPackage))
        ''' </summary>
        Public Const OptionPackages As String = "Packages"
        ''' <summary>
        ''' Whether a license file is used. Only used for logging; each package carries its own license file (Boolean)
        ''' </summary>
        Public Const OptionUseLicenseFile As String = "UseLicenseFile"
        ''' <summary>
        ''' The license file. Only used for logging (String)
        ''' </summary>
        Public Const OptionLicenseFile As String = "LicenseFile"
        ''' <summary>
        ''' Whether a custom data file is used. Only used for logging; each package carries its own custom data file (Boolean)
        ''' </summary>
        Public Const OptionUseCustomDataFile As String = "UseCustomDataFile"
        ''' <summary>
        ''' The custom data file. Only used for logging (String)
        ''' </summary>
        Public Const OptionCustomDataFile As String = "CustomDataFile"
        ''' <summary>
        ''' Whether all regions are used. Only used for logging; each package carries its own regions (Boolean)
        ''' </summary>
        Public Const OptionUseAllRegions As String = "UseAllRegions"
        ''' <summary>
        ''' The regions. Only used for logging (String)
        ''' </summary>
        Public Const OptionRegions As String = "Regions"
        ''' <summary>
        ''' Whether the caller has queued a step that saves changes to the image afterwards. Only used for logging (Boolean)
        ''' </summary>
        Public Const OptionCommit As String = "Commit"

        Public Overrides ReadOnly Property WritesOwnErrorLevel As Boolean
            Get
                ' The error level of each package is written as it is added
                Return True
            End Get
        End Property

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim packages As List(Of AppxPackage) = GetOption(Of List(Of AppxPackage))(OptionPackages, New List(Of AppxPackage))
            Dim useLicenseFile As Boolean = GetOption(Of Boolean)(OptionUseLicenseFile)
            Dim licenseFile As String = GetOption(Of String)(OptionLicenseFile, "")
            Dim useCustomDataFile As Boolean = GetOption(Of Boolean)(OptionUseCustomDataFile)
            Dim customDataFile As String = GetOption(Of String)(OptionCustomDataFile, "")
            Dim useAllRegions As Boolean = GetOption(Of Boolean)(OptionUseAllRegions)
            Dim regions As String = GetOption(Of String)(OptionRegions, "")
            Dim commit As Boolean = GetOption(Of Boolean)(OptionCommit)
            Dim onlineMgmt As Boolean = GetOption(Of Boolean)(CommonOptionKeys.OnlineMgmt)

            DynaLog.LogMessage("Preparing to add provisioned AppX packages...")
            ReportLogAllTasks(UiText("Progress.ProvAppx.Add", "AddingPackages.Button"))
            ReportLogCurrTask(UiText("Progress.ProvAppx.Add", "Preparing.Button"))
            ReportLogActivity(CrLf & LogText("Adding.Provisioned.APPX.Packages") & CrLf &
                              LogText("Options") & CrLf)
            If useLicenseFile Then
                ReportLogActivity(LogText("Use.A.License.File.For.APPX.Packages.Yes") & CrLf & LogText("License.File") & licenseFile & CrLf)
            Else
                ReportLogActivity(LogText("Use.A.License.File.For.APPX.Packages.No") & CrLf & LogText("License.File.Not.Using") & CrLf)
            End If
            If useCustomDataFile Then
                ReportLogActivity(LogText("Use.A.Custom.Data.File.For.APPX.Packages") & CrLf & LogText("Custom.Data.File") & customDataFile & CrLf)
            Else
                ReportLogActivity(LogText("Use.A.Custom.Data.File.For.APPX.Packages.2") & CrLf & LogText("Custom.Data.File.Not.Using") & CrLf)
            End If
            If useAllRegions Then
                ReportLogActivity(LogText("Use.All.Regions.For.APPX.Packages.Yes") & CrLf & LogText("Package.Regions.All") & CrLf)
            Else
                ReportLogActivity(LogText("Use.All.Regions.For.APPX.Packages.No") & CrLf & LogText("Package.Regions") & Quote & regions & Quote & CrLf)
            End If
            ReportLogActivity(If(commit, LogText("Commit.Image.After.Adding.APPX.Packages.Yes"), LogText("Commit.Image.After.Adding.APPX.Packages.No")))
            ReportLogActivity(CrLf & CrLf & LogText("Enumerating.APPX.Packages.To.Add"))
            ReportLogActivity(CrLf & LogText("Total.Number.Of.Packages.To.Add") & packages.Count)
            ReportLogCurrTask(UiText("Progress.ProvAppx.Add", "AddingPackages.Item"))

            Dim result As ImageOperationResult = ImageOperationResult.Succeeded()
            Dim lastFailureCode As Integer = 0
            For idx As Integer = 0 To packages.Count - 1
                ThrowIfCancelled()
                Dim package As AppxPackage = packages(idx)
                ReportLogCurrTask(UiTextFormat("Progress.ProvAppx.Add", "AddingPackage.Item", idx + 1, packages.Count))
                ReportLogActivity(CrLf & LogText("Package") & (idx + 1) & LogText("Of.Word") & packages.Count)
                ReportItemStarted(idx + 1, packages.Count)
                DynaLog.LogMessage("Information about the AppX package:")
                DynaLog.LogMessage(package.ToString())
                AddItemDetail("PackageName", package.PackageName)
                AddItemDetail("Publisher", package.PackagePublisher)
                AddItemDetail("Version", package.PackageVersion)
                AddItemDetail("Architecture", package.PackageArchitecture)
                AddItemDetail("LicenseFile", package.PackageLicenseFile)
                AddItemDetail("CustomDataFile", package.PackageCustomDataFile)
                AddItemDetail("Regions", package.PackageRegions)
                ' Recorded even when empty, so presets can tell a package without dependencies from a change recorded before dependencies were
                AddItemDetail("DependencyFiles", If(package.PackageSpecifiedDependencies, New List(Of AppxDependency)).Select(Function(dependency) dependency.DependencyFile).ToList())
                ReportLogActivity(CrLf &
                                  LogText("APPX.Package.File") & package.PackageFile & CrLf &
                                  LogText("Application.Name") & package.PackageName & CrLf &
                                  LogText("Application.Publisher") & package.PackagePublisher & CrLf &
                                  LogText("Application.Version") & package.PackageVersion & CrLf)

                Dim exitCode As Integer
                DynaLog.LogMessage("Extension of AppX package: " & Path.GetExtension(package.PackageFile))
                Dim isEncrypted As Boolean = Path.GetExtension(package.PackageFile).Replace(".", "").Trim().StartsWith("e", StringComparison.OrdinalIgnoreCase)
                If isEncrypted AndAlso Not onlineMgmt Then
                    DynaLog.LogMessage("The application is encrypted but the active installation is not being managed.")
                    ReportLogActivity(CrLf & LogText("The.Application.About.To.Be.Added.Is.An.2") & CrLf)
                    RecordItemResult(result, package.PackageFile, 0, ImageOperationStatus.Skipped)
                    Continue For
                ElseIf isEncrypted Then
                    DynaLog.LogMessage("The application is encrypted and the active installation is being managed. Adding package using PowerShell...")
                    ReportLogActivity(CrLf & LogText("The.Application.About.To.Be.Added.Is.An") & CrLf)
                    exitCode = RunProcess(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "system32", "WindowsPowerShell", "v1.0", "powershell.exe"),
                                          "-Command Add-AppxPackage -Path '" & package.PackageFile & "'", "", True)
                Else
                    DynaLog.LogMessage("The application is not encrypted. Continuing addition...")
                    CommandArgs = BuildAddArgs(package)
                    exitCode = RunProcess(GetOption(Of String)(CommonOptionKeys.DismProgram, ""), CommandArgs)
                End If

                ReportInlineErrorLevel(exitCode)
                result.ItemErrorCodes.Add(FormatItemErrorCode(exitCode))
                RecordItemResult(result, package.PackageFile, exitCode)
                If exitCode = 0 Then
                    result.SuccessfulItems += 1
                Else
                    result.FailedItems += 1
                    lastFailureCode = exitCode
                    If IsCancellationRequested Then
                        result.Status = ImageOperationStatus.Cancelled
                        result.ExitCode = exitCode
                        Return result
                    End If
                End If
            Next

            Return FinishItemResult(result, lastFailureCode, "Gathering.Error.Level.For.Selected.APPX.Packages", "Package.No", "")
        End Function

        ''' <summary>
        ''' Builds the DISM arguments to add a provisioned AppX package
        ''' </summary>
        Private Function BuildAddArgs(Package As AppxPackage) As String
            Dim args As String = GetOption(Of String)(CommonOptionKeys.BaseArgs, "") &
                                 If(GetOption(Of Boolean)(CommonOptionKeys.OnlineMgmt), " /online", " /image=" & GetOption(Of String)(CommonOptionKeys.TargetImage, "")) &
                                 " /add-provisionedappxpackage "
            If (File.GetAttributes(Package.PackageFile) And FileAttributes.Directory) = FileAttributes.Directory Then
                args &= "/folderpath=" & Quote & Package.PackageFile & Quote
            Else
                args &= "/packagepath=" & Quote & Package.PackageFile & Quote
            End If
            If Package.PackageLicenseFile <> "" And File.Exists(Package.PackageLicenseFile) Then
                DynaLog.LogMessage("A license file has been specified and it exists in the file system.")
                args &= " /licensepath=" & Quote & Package.PackageLicenseFile & Quote
            Else
                DynaLog.LogMessage("Either no license file has been specified or it does not exist in the file system.")
                If Package.PackageLicenseFile <> "" Then
                    ReportLogActivity(CrLf &
                                      LogText("Warning.The.License.File.Does.Not.Exist.Continuing") & CrLf &
                                      LogText("Do.Note.That.If.This.App.Requires.A") & CrLf &
                                      LogText("Also.This.May.Compromise.The.Image"))
                End If
                args &= " /skiplicense"
            End If
            DynaLog.LogMessage("Count of dependencies: " & Package.PackageSpecifiedDependencies.Count)
            If Package.PackageSpecifiedDependencies.Count > 0 Then
                ReportLogActivity(LogText("The.Following.Dependency.Packages.Will.Be.Installed.Alongside") & CrLf)
            End If
            For Each dependency As AppxDependency In Package.PackageSpecifiedDependencies
                DynaLog.LogMessage("Verifying if dependency " & Quote & Path.GetFileName(dependency.DependencyFile) & Quote & " exists...")
                If File.Exists(dependency.DependencyFile) Then
                    ReportLogActivity(LogText("Dependency") & Quote & Path.GetFileName(dependency.DependencyFile) & Quote & CrLf)
                    args &= " /dependencypackagepath=" & Quote & dependency.DependencyFile & Quote
                Else
                    DynaLog.LogMessage("The dependency does not exist in the file system.")
                    ReportLogActivity(CrLf &
                                      LogText("Warning.The.Dependency") & CrLf &
                                      Quote & dependency.DependencyFile & Quote & CrLf &
                                      LogText("Does.Not.Exist.In.The.File.System.Skipping"))
                End If
            Next
            If Package.PackageCustomDataFile <> "" And File.Exists(Package.PackageCustomDataFile) Then
                DynaLog.LogMessage("A custom data file has been specified and it exists in the file system.")
                ' The legacy code passed the custom data file of the dialog here, not the one of the package it had just checked
                args &= " /customdatapath=" & Quote & Package.PackageCustomDataFile & Quote
            ElseIf Package.PackageCustomDataFile <> "" Then
                DynaLog.LogMessage("A custom data file has been specified but it does not exist in the file system.")
                ReportLogActivity(CrLf & LogText("Warning.The.Custom.Data.File.Does.Not.Exist"))
            End If
            Dim dismVersion As FileVersionInfo = GetDismVersion()
            Dim imageVersion As Version = GetOption(Of Version)(CommonOptionKeys.ImageVersion)
            If dismVersion IsNot Nothing AndAlso imageVersion IsNot Nothing Then
                If (dismVersion.ProductMajorPart = 10 And dismVersion.ProductBuildPart >= 17134) And (imageVersion.Major = 10 And imageVersion.Build >= 17134) Then
                    DynaLog.LogMessage("All conditions are met for region configuration (DISM version >= 10.0.17134 ; Image version >= 10.0.17134). Configuring regions...")
                    If Package.PackageRegions = "" Then
                        args &= " /region:all"
                    Else
                        args &= " /region:" & Quote & Package.PackageRegions & Quote
                    End If
                End If
                If (dismVersion.ProductMajorPart >= 10 And imageVersion.Major >= 10) And Package.SupportsStub Then
                    DynaLog.LogMessage("All conditions are met for stub package configuration (DISM version >= 10.0 ; Image version >= 10.0). Configuring stub package preferences...")
                    Select Case Package.StubPackageOption
                        Case StubPreference.StubOnly
                            args &= " /stubpackageoption:installstub"
                        Case StubPreference.FullPackage
                            args &= " /stubpackageoption:installfull"
                    End Select
                End If
            End If
            Return args
        End Function

        ''' <summary>
        ''' Updates the project after the image has been serviced
        ''' </summary>
        Public Overrides Function OnCompletedAsync(Result As ImageOperationResult, Host As IImageOperationCompletionHost) As Task
            UpdateServicedProject(Host, 3, True)
            Return CompletedTask()
        End Function

    End Class

End Namespace
