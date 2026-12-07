Imports System.Threading.Tasks
Imports System.IO
Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Removes provisioned AppX packages from the image being serviced (operation 38)
    ''' </summary>
    ''' <remarks>
    ''' When the active installation is serviced, all packages are removed at once with a PowerShell helper script.
    ''' Otherwise, each package is removed with DISM. Uses the common options DismProgram, BaseArgs, TargetImage, MountDir
    ''' and OnlineMgmt. Cancellation is checked before each package.
    ''' </remarks>
    Public Class RemoveProvisionedAppxPackagesIO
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
        ''' The full names of the packages to remove (List(Of String))
        ''' </summary>
        Public Const OptionPackageNames As String = "PackageNames"
        ''' <summary>
        ''' The display names of the packages to remove, in the same order. Only used for logging (List(Of String))
        ''' </summary>
        Public Const OptionDisplayNames As String = "DisplayNames"

        Public Overrides ReadOnly Property WritesOwnErrorLevel As Boolean
            Get
                ' The error level of each package is written as it is removed
                Return True
            End Get
        End Property

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim packageNames As List(Of String) = GetOption(Of List(Of String))(OptionPackageNames, New List(Of String))
            Dim displayNames As List(Of String) = GetOption(Of List(Of String))(OptionDisplayNames, New List(Of String))

            DynaLog.LogMessage("Preparing to remove AppX packages...")
            ReportLogAllTasks(UiText("Progress.ProvAppx.Remove", "RemovingPackages.Button"))
            ReportLogCurrTask(UiText("Progress.ProvAppx.Remove", "Preparing.Button"))
            ReportLogActivity(CrLf & LogText("Removing.Provisioned.APPX.Packages") & CrLf & CrLf &
                              LogText("Enumerating.APPX.Packages.To.Remove"))
            ReportLogActivity(CrLf & LogText("Total.Number.Of.Packages.To.Remove") & packageNames.Count)
            ReportLogCurrTask(UiText("Progress.ProvAppx.Remove", "RemovingPackages.Item"))

            If GetOption(Of Boolean)(CommonOptionKeys.OnlineMgmt) Then
                RemoveOnlinePackages(packageNames)
                ' Like the legacy code, the removal from the active installation is always reported as successful
                ReportProgress(1, 1)
                Return ImageOperationResult.Succeeded()
            End If

            Dim result As ImageOperationResult = ImageOperationResult.Succeeded()
            Dim lastFailureCode As Integer = 0
            Dim dismProgram As String = GetOption(Of String)(CommonOptionKeys.DismProgram, "")
            For idx As Integer = 0 To packageNames.Count - 1
                ThrowIfCancelled()
                Dim packageName As String = packageNames(idx)
                ReportLogCurrTask(UiTextFormat("Progress.ProvAppx.Remove", "RemovingPackage.Item", idx + 1, packageNames.Count))
                ReportLogActivity(CrLf & LogText("Package") & (idx + 1) & LogText("Of.Word") & packageNames.Count)
                ReportItemStarted(idx + 1, packageNames.Count)
                ReportLogActivity(CrLf &
                                  LogText("Package.Name") & packageName & CrLf &
                                  LogText("Display.Name") & If(idx < displayNames.Count, displayNames(idx), ""))
                If idx < displayNames.Count Then AddItemDetail("DisplayName", displayNames(idx))
                ShowRegistrationStatus(packageName)
                ReportLogActivity(CrLf & CrLf & LogText("Processing.Package"))
                CommandArgs = GetOption(Of String)(CommonOptionKeys.BaseArgs, "") &
                              " /image=" & GetOption(Of String)(CommonOptionKeys.TargetImage, "") &
                              " /remove-provisionedappxpackage /packagename=" & packageName
                Dim exitCode As Integer = RunProcess(dismProgram, CommandArgs)
                ReportInlineErrorLevel(exitCode)
                result.ItemErrorCodes.Add(FormatItemErrorCode(exitCode))
                RecordItemResult(result, packageName, exitCode)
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
        ''' Removes packages from the active installation with the PowerShell helper script
        ''' </summary>
        Private Sub RemoveOnlinePackages(PackageNames As List(Of String))
            Dim helperPath As String = Path.Combine(Application.StartupPath, "bin", "extps1", "online_appx_removal.ps1")
            If Not File.Exists(helperPath) Then
                DynaLog.LogMessage("The AppX removal helper does not exist. Nothing will be removed.")
                Exit Sub
            End If
            DynaLog.LogMessage("AppX removal helper exists. Proceeding with the removal...")
            ReportLogActivity(CrLf & LogText("A.PowerShell.Helper.Will.Be.Used.To.Remove"))
            RunProcess(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "system32", "WindowsPowerShell", "v1.0", "powershell.exe"),
                       String.Format("-executionpolicy Bypass -noprofile -nologo -file {0}{1}{0} -appxFullNames {0}{2}{0}", Quote, helperPath,
                                     String.Join(";", PackageNames.Where(Function(packageName) Not String.IsNullOrEmpty(packageName)))))
            ReportLogActivity(CrLf & LogText("Log.Off.For.The.Deprovisioning.Of.Applications.To"))
        End Sub

        ''' <summary>
        ''' Writes whether an application is registered to a user of the image
        ''' </summary>
        Private Sub ShowRegistrationStatus(PackageName As String)
            DynaLog.LogMessage("Checking if package " & Quote & PackageName & Quote & " is registered to a user...")
            Dim repositoryPath As String = Path.Combine(GetOption(Of String)(CommonOptionKeys.MountDir, ""), "ProgramData", "Microsoft", "Windows", "AppRepository", "Packages", PackageName)
            Dim isRegistered As Boolean = False
            Try
                isRegistered = Directory.Exists(repositoryPath) AndAlso Directory.GetFiles(repositoryPath, "*.pckgdep", SearchOption.TopDirectoryOnly).Length > 0
                AddItemDetail("RegisteredToUser", isRegistered)
            Catch ex As Exception
                DynaLog.LogMessage("Could not check the registration status. Error message: " & ex.Message)
            End Try
            If isRegistered Then
                DynaLog.LogMessage(".pckgdep files for AppX package " & Quote & PackageName & Quote & " > 0. This app is registered to users")
                ReportLogActivity(CrLf &
                                  LogText("Application.Is.Registered.To.A.User.Yes") & CrLf &
                                  LogText("The.Removal.Of.This.Application.May.Require.You"))
            Else
                DynaLog.LogMessage(".pckgdep files for AppX package " & Quote & PackageName & Quote & " = 0. This app is not registered to a user")
                ReportLogActivity(CrLf & LogText("Application.Is.Registered.To.A.User.No"))
            End If
        End Sub

        ''' <summary>
        ''' Updates the project after the image has been serviced
        ''' </summary>
        Public Overrides Function OnCompletedAsync(Result As ImageOperationResult, Host As IImageOperationCompletionHost) As Task
            UpdateServicedProject(Host, 3, True)
            Return CompletedTask()
        End Function

    End Class

End Namespace
