Imports System.Threading.Tasks
Imports System.IO
Imports Microsoft.Dism
Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Adds packages to the image being serviced (operation 26)
    ''' </summary>
    ''' <remarks>
    ''' Three modes are available: recursive (DISM scans a folder), selective (each package is checked with the DISM API and
    ''' added on its own), and update manifest (a single package). Saving changes afterwards is a separate step (8) that the caller queues in the task list. Uses the common options DismProgram, BaseArgs, TargetImage, OnlineMgmt and MountString.
    ''' Cancellation is checked before each package.
    ''' </remarks>
    Public Class AddPackagesIO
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
        ''' The folder the packages come from (String)
        ''' </summary>
        Public Const OptionSource As String = "Source"
        ''' <summary>
        ''' The addition mode (Integer). See the AdditionMode constants
        ''' </summary>
        Public Const OptionAdditionMode As String = "AdditionMode"
        ''' <summary>
        ''' The package files to add in the selective and update manifest modes (List(Of String))
        ''' </summary>
        Public Const OptionPackages As String = "Packages"
        ''' <summary>
        ''' Whether to ignore applicability checks (Boolean)
        ''' </summary>
        Public Const OptionIgnoreApplicabilityChecks As String = "IgnoreApplicabilityChecks"
        ''' <summary>
        ''' Whether to skip packages when online actions are pending (Boolean)
        ''' </summary>
        Public Const OptionPreventIfPendingOnline As String = "PreventIfPendingOnline"
        ''' <summary>
        ''' Whether the caller has queued a step that saves changes to the image afterwards. Only used for logging (Boolean)
        ''' </summary>
        Public Const OptionCommit As String = "Commit"

        ''' <summary>
        ''' Recursive addition mode: DISM adds every package in the source folder
        ''' </summary>
        Public Const AdditionModeRecursive As Integer = 0
        ''' <summary>
        ''' Selective addition mode: each package is checked and added on its own
        ''' </summary>
        Public Const AdditionModeSelective As Integer = 1
        ''' <summary>
        ''' Update manifest addition mode: a single package is added
        ''' </summary>
        Public Const AdditionModeUpdateManifest As Integer = 2

        Public Overrides ReadOnly Property WritesOwnErrorLevel As Boolean
            Get
                ' In the selective and update manifest modes, the error level of each package is written as it is added
                Return GetOption(Of Integer)(OptionAdditionMode, AdditionModeRecursive) <> AdditionModeRecursive
            End Get
        End Property

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim source As String = GetOption(Of String)(OptionSource, "")
            Dim additionMode As Integer = GetOption(Of Integer)(OptionAdditionMode, AdditionModeRecursive)
            Dim packages As List(Of String) = GetOption(Of List(Of String))(OptionPackages, New List(Of String))
            Dim ignoreApplicabilityChecks As Boolean = GetOption(Of Boolean)(OptionIgnoreApplicabilityChecks)
            Dim preventIfPendingOnline As Boolean = GetOption(Of Boolean)(OptionPreventIfPendingOnline)
            Dim commit As Boolean = GetOption(Of Boolean)(OptionCommit)

            DynaLog.LogMessage("Preparing to add packages...")
            DynaLog.LogMessage("- Package addition source: " & Quote & source & Quote)
            DynaLog.LogMessage("- Package addition operation: " & additionMode)
            DynaLog.LogMessage("- Ignore applicability checks? " & If(ignoreApplicabilityChecks, "Yes", "No"))
            DynaLog.LogMessage("- Prevent addition if online operations are pending? " & If(preventIfPendingOnline, "Yes", "No"))
            DynaLog.LogMessage("- Save changes to the Windows image after finishing? " & If(commit, "Yes", "No"))
            ReportLogAllTasks(UiText("Progress.AddPackages", "AddingPackages.Button"))
            ReportLogCurrTask(UiText("Progress.AddPackages", "Preparing.Packages.Button"))
            ReportLogActivity(CrLf & LogText("Adding.Packages.To.Mounted.Image") & CrLf &
                              LogText("Package.Source") & source & CrLf)
            If additionMode = AdditionModeRecursive Then
                ReportLogActivity(LogText("Addition.Operation.Recursive"))
            ElseIf additionMode = AdditionModeSelective Then
                ReportLogActivity(LogText("Addition.Operation.Selective"))
            End If
            If ignoreApplicabilityChecks Then
                ReportLogActivity(CrLf & LogText("Ignore.Applicability.Checks.Yes"))
            Else
                ReportLogActivity(CrLf & LogText("Ignore.Applicability.Checks.No"))
            End If
            If preventIfPendingOnline Then
                ReportLogActivity(CrLf & LogText("Prevent.Package.Addition.If.Online.Actions.Need.To") & CrLf &
                                  LogText("NOTE.If.The.Mounted.Image.Requires.That.Online"))
            Else
                ReportLogActivity(CrLf & LogText("Prevent.Package.Addition.If.Online.Actions.Need.To.2"))
            End If
            If commit Then
                ReportLogActivity(CrLf & LogText("Commit.Image.After.Operations.Are.Done.Yes"))
            Else
                ReportLogActivity(CrLf & LogText("Commit.Image.After.Operations.Are.Done.No"))
            End If

            ' Enumerate packages
            ReportLogActivity(CrLf & LogText("Enumerating.Packages.To.Add.Please.Wait"))
            Dim packageCount As Integer = CountPackages(additionMode, source, packages)

            ThrowIfCancelled()
            ReportLogCurrTask(UiTextFormat("Progress.AddPackages", "AddingPackages.Item", packageCount))
            ReportIndeterminate(False)
            ReportLogActivity(CrLf & CrLf & LogText("Processing") & packageCount & LogText("Packages") & CrLf)

            Dim result As ImageOperationResult
            Select Case additionMode
                Case AdditionModeRecursive
                    DynaLog.LogMessage("Addition operation is recursive addition. DISM will scan the package source for packages to add.")
                    result = AddPackagesRecursively(source, ignoreApplicabilityChecks, preventIfPendingOnline)
                Case AdditionModeSelective
                    DynaLog.LogMessage("Addition operation is selective addition. We are in control of the packages to add.")
                    result = AddPackageList(packages, False, ignoreApplicabilityChecks, preventIfPendingOnline)
                Case Else
                    DynaLog.LogMessage("Addition operation is Update Manifest addition.")
                    Dim manifest As New List(Of String)
                    If packages.Count > 0 Then manifest.Add(packages(0))
                    result = AddPackageList(manifest, True, ignoreApplicabilityChecks, preventIfPendingOnline)
            End Select

            If result.ItemErrorCodes.Contains("BC2") Then
                DynaLog.LogMessage("A system restart is needed to fully apply some packages.")
                ReportLogActivity(CrLf & LogText("Some.Packages.Require.A.System.Restart.To.Be"))
            End If
            Return result
        End Function

        ''' <summary>
        ''' Counts the packages to add and writes the count to the log
        ''' </summary>
        Private Function CountPackages(AdditionMode As Integer, Source As String, Packages As List(Of String)) As Integer
            Dim packageCount As Integer = 0
            If AdditionMode = AdditionModeRecursive Then
                DynaLog.LogMessage("Addition operation is recursive addition. Getting total amount of packages in source folder...")
                ReportIndeterminate(True)
                Try
                    packageCount = Directory.GetFiles(Source, "*.cab", SearchOption.AllDirectories).Length +
                                   Directory.GetFiles(Source, "*.msu", SearchOption.AllDirectories).Length
                Catch ex As Exception
                    DynaLog.LogMessage("Could not get packages in all subdirectories. Error message: " & ex.Message)
                    ReportLogActivity(CrLf & LogText("Exception") & ex.GetType().ToString() & LogText("Has.Occurred.While.Enumerating.Packages.Enumerating.Packages.In"))
                    Try
                        packageCount = Directory.GetFiles(Source, "*.cab", SearchOption.TopDirectoryOnly).Length +
                                       Directory.GetFiles(Source, "*.msu", SearchOption.TopDirectoryOnly).Length
                    Catch ex2 As Exception
                        DynaLog.LogMessage("Could not get packages in the source folder. Error message: " & ex2.Message)
                    End Try
                End Try
                DynaLog.LogMessage("Package count: " & packageCount)
                ReportLogActivity(CrLf & LogText("Total.Number.Of.Packages") & packageCount)
            ElseIf AdditionMode = AdditionModeSelective Then
                packageCount = Packages.Count
                DynaLog.LogMessage("Addition operation is selective addition. A package count has already been obtained from the queue.")
                ReportLogActivity(CrLf & LogText("Total.Number.Of.Packages") & packageCount)
            Else
                packageCount = 1
                DynaLog.LogMessage("Addition operation is Update Manifest addition. Only 1 package will be added.")
                ReportLogActivity(CrLf & LogText("Total.Number.Of.Packages.1"))
            End If
            Return packageCount
        End Function

        ''' <summary>
        ''' Builds the arguments to add a package or a folder of packages
        ''' </summary>
        Private Function BuildAddPackageArgs(PackagePath As String, IgnoreApplicabilityChecks As Boolean, PreventIfPendingOnline As Boolean) As String
            Dim args As String = GetOption(Of String)(CommonOptionKeys.BaseArgs, "") &
                                 If(GetOption(Of Boolean)(CommonOptionKeys.OnlineMgmt), " /online", " /image=" & GetOption(Of String)(CommonOptionKeys.TargetImage, "")) &
                                 RestartSwitch & " /add-package /packagepath=" & Quote & PackagePath & Quote
            If IgnoreApplicabilityChecks Then args &= " /ignorecheck"
            If PreventIfPendingOnline Then args &= " /preventpending"
            Return args
        End Function

        Private Function AddPackagesRecursively(Source As String, IgnoreApplicabilityChecks As Boolean, PreventIfPendingOnline As Boolean) As ImageOperationResult
            ReportIndeterminate(True)
            CommandArgs = BuildAddPackageArgs(Source, IgnoreApplicabilityChecks, PreventIfPendingOnline)
            Dim exitCode As Integer = RunProcess(GetOption(Of String)(CommonOptionKeys.DismProgram, ""), CommandArgs)
            ReportIndeterminate(False)
            ReportLogCurrTask(UiText("Progress.Packages.AddRecursive", "Gathering.Error.Level.Button"))
            ReportLogActivity(CrLf & LogText("Gathering.Error.Level"))
            Return ImageOperationResult.FromExitCode(exitCode, IsCancellationRequested)
        End Function

        ''' <summary>
        ''' Adds packages one by one, checking each of them with the DISM API first
        ''' </summary>
        ''' <param name="Packages">The package files to add</param>
        ''' <param name="IsUpdateManifest">Whether the package is an update manifest, which is not checked with the DISM API</param>
        Private Function AddPackageList(Packages As List(Of String), IsUpdateManifest As Boolean, IgnoreApplicabilityChecks As Boolean, PreventIfPendingOnline As Boolean) As ImageOperationResult
            Dim result As ImageOperationResult = ImageOperationResult.Succeeded()
            Dim lastFailureCode As Integer = 0
            Dim dismProgram As String = GetOption(Of String)(CommonOptionKeys.DismProgram, "")

            For idx As Integer = 0 To Packages.Count - 1
                ThrowIfCancelled()
                Dim packageFile As String = Packages(idx)
                ReportLogCurrTask(UiTextFormat("Progress.AddPackages", "AddingPackage.Item", idx + 1, Packages.Count))
                ReportItemStarted(idx + 1, Packages.Count)

                Dim canBeAdded As Boolean = True
                If IsUpdateManifest Then
                    ReportLogActivity(CrLf & LogText("The.Package.About.To.Be.Added.Is.A.2"))
                Else
                    ReportLogActivity(CrLf & LogText("Package") & (idx + 1) & LogText("Of.Word") & Packages.Count)
                    canBeAdded = CheckPackage(packageFile, IgnoreApplicabilityChecks, result, lastFailureCode)
                End If
                If Not canBeAdded Then Continue For

                DynaLog.LogMessage("The package is applicable and has not been installed yet. Adding it...")
                ReportLogActivity(CrLf & LogText("Processing.Package"))
                CommandArgs = BuildAddPackageArgs(packageFile, IgnoreApplicabilityChecks, PreventIfPendingOnline)
                Dim exitCode As Integer = RunProcess(dismProgram, CommandArgs)
                ReportLogActivity(CrLf & LogText("Getting.Error.Level"))
                ReportLogActivity(LogText("Error.Level.3") & Hex(exitCode))
                result.ItemErrorCodes.Add(FormatItemErrorCode(exitCode))
                RecordItemResult(result, packageFile, exitCode)
                If exitCode = 0 Then
                    DynaLog.LogMessage("Package addition succeeded.")
                    result.SuccessfulItems += 1
                Else
                    DynaLog.LogMessage("Package addition failed.")
                    result.FailedItems += 1
                    lastFailureCode = exitCode
                    If IsCancellationRequested Then
                        result.Status = ImageOperationStatus.Cancelled
                        result.ExitCode = exitCode
                        Return result
                    End If
                End If
            Next

            ReportProgress(1, 1)
            ReportLogActivity(CrLf & LogText("Gathering.Error.Level.For.Selected.Packages") & CrLf)
            For idx As Integer = 0 To result.ItemErrorCodes.Count - 1
                ReportLogActivity(CrLf & LogText("Package.No") & (idx + 1) & ": " & result.ItemErrorCodes(idx))
            Next

            ' Like the legacy code, the operation succeeds when at least one package has been added
            If result.SuccessfulItems > 0 Then
                result.Status = ImageOperationStatus.Succeeded
                result.ExitCode = 0
            Else
                result.Status = ImageOperationStatus.Failed
                result.ExitCode = If(lastFailureCode <> 0, lastFailureCode, -1)
            End If
            Return result
        End Function

        ''' <summary>
        ''' Checks a package with the DISM API and writes its information to the log
        ''' </summary>
        ''' <returns>Whether the package can be added</returns>
        Private Function CheckPackage(PackageFile As String, IgnoreApplicabilityChecks As Boolean, Result As ImageOperationResult, ByRef LastFailureCode As Integer) As Boolean
            DynaLog.LogMessage("Getting information about package file " & Quote & Path.GetFileName(PackageFile) & Quote & "...")
            DynaLog.LogMessage("Extension of package file: " & Path.GetExtension(PackageFile))
            If Path.GetExtension(PackageFile).EndsWith("msu", StringComparison.OrdinalIgnoreCase) Then
                ' MSU files cannot be checked with the DISM API
                ReportLogActivity(CrLf & LogText("The.Package.About.To.Be.Added.Is.A"))
                Return True
            End If
            Try
                Dim pkgInfo As DismPackageInfo = RunDismApi(Function(session As DismSession) DismApi.GetPackageInfoByPath(session, PackageFile))
                Dim isInstalled As Boolean = (pkgInfo.PackageState = DismPackageFeatureState.Installed Or pkgInfo.PackageState = DismPackageFeatureState.InstallPending)
                AddItemDetail("PackageName", pkgInfo.PackageName)
                AddItemDetail("Description", pkgInfo.Description)
                AddItemDetail("ReleaseType", pkgInfo.ReleaseType)
                AddItemDetail("Applicable", pkgInfo.Applicable)
                AddItemDetail("PackageState", pkgInfo.PackageState)
                AddItemDetail("RestartRequired", pkgInfo.RestartRequired)
                ReportLogActivity(CrLf & CrLf &
                                  LogText("Package.Name") & pkgInfo.PackageName & CrLf &
                                  LogText("Package.Description") & pkgInfo.Description & CrLf &
                                  LogText("Package.Release.Type") & Casters.CastDismReleaseType(pkgInfo.ReleaseType) & CrLf &
                                  LogText("Package.Is.Applicable.To.This.Image") & If(pkgInfo.Applicable, LogText("Yes"), LogText("No")) & CrLf &
                                  LogText("Package.Is.Already.Installed") & If(isInstalled, LogText("Yes"), LogText("No")) & CrLf)
                If pkgInfo.Applicable Then
                    DynaLog.LogMessage("The package can be added to the Windows image. Determining installation state of package...")
                    If isInstalled Then
                        DynaLog.LogMessage("The package has already been added at some point.")
                        ReportLogActivity(CrLf & LogText("Package.Is.Already.Added.Skipping.Installation.Of.This"))
                        RecordItemResult(Result, PackageFile, 0, ImageOperationStatus.Skipped)
                        Result.FailedItems += 1
                        Return False
                    End If
                    Return True
                End If
                DynaLog.LogMessage("The package cannot be added to the Windows image as it is not applicable.")
                If IgnoreApplicabilityChecks Then
                    If isInstalled Then RecordItemResult(Result, PackageFile, 0, ImageOperationStatus.Skipped)
                    Return Not isInstalled
                End If
                DynaLog.LogMessage("Applicability checks are not ignored.")
                ReportLogActivity(CrLf & LogText("Package.Is.Not.Applicable.To.This.Image.Skipping"))
                Result.ItemErrorCodes.Add("0x800F8023")
                RecordItemResult(Result, PackageFile, &H800F8023, ImageOperationStatus.Skipped)
                Result.FailedItems += 1
                LastFailureCode = &H800F8023
                Return False
            Catch ex As Exception
                DynaLog.LogMessage("Could not get package information. Error message: " & ex.Message)
                ReportLogActivity(CrLf & ex.Message)
                Result.ItemErrorCodes.Add(FormatItemErrorCode(ex.HResult))
                RecordItemResult(Result, PackageFile, ex.HResult, ImageOperationStatus.Failed)
                Result.FailedItems += 1
                LastFailureCode = ex.HResult
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Updates the project after the image has been serviced
        ''' </summary>
        Public Overrides Function OnCompletedAsync(Result As ImageOperationResult, Host As IImageOperationCompletionHost) As Task
            Host.ReinitializeCurrentImage = False
            UpdateServicedProject(Host, 1, False)
            Return CompletedTask()
        End Function

        ''' <summary>
        ''' Explains that no item could be processed
        ''' </summary>
        Public Overrides Function ExplainFailure(ErrorCode As String, Host As IImageOperationCompletionHost) As String
            Return LogText("No.Packages.Have.Been.Added.Successfully.Try.Looking")
        End Function

    End Class

End Namespace
