Imports System.Threading.Tasks
Imports System.IO
Imports Microsoft.Dism
Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Removes packages from the image being serviced, by name or by package file (operation 27)
    ''' </summary>
    ''' <remarks>
    ''' Each package is checked with the DISM API first, and only removed if it is installed or about to be installed.
    ''' Uses the common options DismProgram, BaseArgs, TargetImage, OnlineMgmt and MountString. Cancellation is checked before each package.
    ''' </remarks>
    Public Class RemovePackagesIO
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
        ''' The removal mode (Integer): 0 to remove packages by name, 1 to remove packages by file
        ''' </summary>
        Public Const OptionRemovalMode As String = "RemovalMode"
        ''' <summary>
        ''' The names of the packages to remove, in mode 0 (List(Of String))
        ''' </summary>
        Public Const OptionPackageNames As String = "PackageNames"
        ''' <summary>
        ''' The package files to remove, in mode 1 (List(Of String))
        ''' </summary>
        Public Const OptionPackageFiles As String = "PackageFiles"

        ''' <summary>
        ''' Removal mode: packages are removed by name
        ''' </summary>
        Public Const RemovalModeNames As Integer = 0
        ''' <summary>
        ''' Removal mode: packages are removed by package file
        ''' </summary>
        Public Const RemovalModeFiles As Integer = 1

        Public Overrides ReadOnly Property WritesOwnErrorLevel As Boolean
            Get
                ' The error level of each package is written as it is removed
                Return True
            End Get
        End Property

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim removalMode As Integer = GetOption(Of Integer)(OptionRemovalMode, RemovalModeNames)
            Dim packages As List(Of String)
            If removalMode = RemovalModeNames Then
                packages = GetOption(Of List(Of String))(OptionPackageNames, New List(Of String))
            Else
                packages = GetOption(Of List(Of String))(OptionPackageFiles, New List(Of String))
            End If
            Dim dismProgram As String = GetOption(Of String)(CommonOptionKeys.DismProgram, "")

            DynaLog.LogMessage("Preparing to remove packages...")
            DynaLog.LogMessage("- Package removal operation: " & removalMode)
            DynaLog.LogMessage("- Amount of packages to remove: " & packages.Count)
            ReportLogAllTasks(UiText("Progress.RemovePackages", "RemovingPackages.Button"))
            ReportLogCurrTask(UiText("Progress.RemovePackages", "PrepareRemove.Button"))
            ReportLogActivity(CrLf & LogText("Removing.Packages.From.Mounted.Image") & CrLf &
                              LogText("Enumerating.Packages.To.Remove.Please.Wait"))
            ReportLogActivity(CrLf & LogText("Amount.Of.Packages.To.Remove") & packages.Count)
            ReportLogCurrTask(UiText("Progress.RemovePackages", "RemovingPackages.Item"))
            If removalMode = RemovalModeNames Then
                DynaLog.LogMessage("Packages that are installed will be removed from the Windows image.")
            Else
                DynaLog.LogMessage("Package files will be removed from the Windows image.")
            End If

            Dim result As ImageOperationResult = ImageOperationResult.Succeeded()
            Dim lastFailureCode As Integer = 0
            For idx As Integer = 0 To packages.Count - 1
                ThrowIfCancelled()
                Dim package As String = packages(idx)
                ReportLogCurrTask(UiTextFormat("Progress.RemovePackages", "RemovingPackage.Item", idx + 1, packages.Count))
                ReportLogActivity(CrLf & LogText("Package") & (idx + 1) & LogText("Of.Word") & packages.Count)
                ReportItemStarted(idx + 1, packages.Count)

                Dim isReadyForRemoval As Boolean
                Try
                    isReadyForRemoval = CheckPackage(package, removalMode)
                Catch ex As Exception
                    DynaLog.LogMessage("Could not get package information. Error message: " & ex.Message)
                    ReportLogActivity(CrLf & ex.Message)
                    result.ItemErrorCodes.Add(FormatItemErrorCode(ex.HResult))
                    RecordItemResult(result, package, ex.HResult, ImageOperationStatus.Failed)
                    result.FailedItems += 1
                    lastFailureCode = ex.HResult
                    Continue For
                End Try
                If Not isReadyForRemoval Then
                    DynaLog.LogMessage("The package cannot be removed.")
                    ReportLogActivity(CrLf & LogText("This.Package.Can.T.Be.Removed.Skipping.Removal"))
                    RecordItemResult(result, package, 0, ImageOperationStatus.Skipped)
                    result.FailedItems += 1
                    Continue For
                End If

                DynaLog.LogMessage("The package can be removed.")
                ReportLogActivity(CrLf & LogText("Processing.Package.Removal"))
                CommandArgs = GetOption(Of String)(CommonOptionKeys.BaseArgs, "") &
                              If(GetOption(Of Boolean)(CommonOptionKeys.OnlineMgmt), " /online", " /image=" & GetOption(Of String)(CommonOptionKeys.TargetImage, "")) &
                              RestartSwitch & " /remove-package" & If(removalMode = RemovalModeNames, " /packagename=", " /packagepath=") & package
                Dim exitCode As Integer = RunProcess(dismProgram, CommandArgs)
                ReportLogActivity(CrLf & LogText("Getting.Error.Level"))
                Dim errorText As String = Hex(exitCode)
                If errorText.Length >= 8 Then
                    ReportLogActivity(CrLf & CrLf & LogText("Error.Level.0x.2") & errorText)
                Else
                    ReportLogActivity(CrLf & CrLf & LogText("Error.Level.2") & errorText)
                End If
                result.ItemErrorCodes.Add(FormatItemErrorCode(exitCode))
                RecordItemResult(result, package, exitCode)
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

            ReportProgress(1, 1)
            ReportLogActivity(CrLf & LogText("Gathering.Error.Level.For.Selected.Packages") & CrLf)
            For idx As Integer = 0 To result.ItemErrorCodes.Count - 1
                ReportLogActivity(CrLf & LogText("Package.No") & (idx + 1) & ": " & result.ItemErrorCodes(idx))
            Next
            If result.ItemErrorCodes.Contains("BC2") Then
                DynaLog.LogMessage("A system restart is needed to fully remove some packages.")
                ReportLogActivity(CrLf & LogText("Some.Packages.Require.A.System.Restart.To.Be"))
            End If

            ' Like the legacy code, the operation succeeds when at least one package has been removed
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
        ''' <returns>Whether the package is installed or about to be installed, and can therefore be removed</returns>
        Private Function CheckPackage(Package As String, RemovalMode As Integer) As Boolean
            DynaLog.LogMessage("Getting information about package " & Quote & If(RemovalMode = RemovalModeNames, Package, Path.GetFileName(Package)) & Quote & "...")
            Dim pkgInfo As DismPackageInfo = RunDismApi(Function(session As DismSession)
                                                            If RemovalMode = RemovalModeNames Then Return DismApi.GetPackageInfoByName(session, Package)
                                                            Return DismApi.GetPackageInfoByPath(session, Package)
                                                        End Function)
            AddItemDetail("PackageName", pkgInfo.PackageName)
            AddItemDetail("Description", pkgInfo.Description)
            AddItemDetail("ReleaseType", pkgInfo.ReleaseType)
            AddItemDetail("PackageState", pkgInfo.PackageState)
            AddItemDetail("RestartRequired", pkgInfo.RestartRequired)
            If RemovalMode = RemovalModeNames Then
                ReportLogActivity(CrLf & CrLf &
                                  LogText("Package.Name") & pkgInfo.PackageName & CrLf &
                                  LogText("Package.State") & Casters.CastDismPackageState(pkgInfo.PackageState))
            Else
                ReportLogActivity(CrLf & CrLf & LogText("Package.Name") & pkgInfo.PackageName & CrLf)
                If pkgInfo.PackageState = DismPackageFeatureState.Installed Then
                    ReportLogActivity(LogText("Package.State.Installed") & CrLf)
                ElseIf pkgInfo.PackageState = DismPackageFeatureState.UninstallPending Then
                    ReportLogActivity(LogText("Package.State.An.Uninstall.Is.Pending") & CrLf)
                ElseIf pkgInfo.PackageState = DismPackageFeatureState.InstallPending Then
                    ReportLogActivity(LogText("Package.State.An.Install.Is.Pending") & CrLf)
                End If
            End If
            If pkgInfo.PackageState = DismPackageFeatureState.Installed Or pkgInfo.PackageState = DismPackageFeatureState.InstallPending Then
                DynaLog.LogMessage("This package is either installed or about to be installed, and can be removed.")
                Return True
            End If
            DynaLog.LogMessage("This package is neither installed nor about to be installed, and cannot be removed.")
            Return False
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
            Return LogText("No.Packages.Have.Been.Removed.Successfully.Try.Looking")
        End Function

    End Class

End Namespace
