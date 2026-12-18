Imports System.Threading.Tasks
Imports System.IO
Imports Microsoft.Dism
Imports DISMTools.Elements.DriverPacks
Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Adds driver packages to the image being serviced (operation 75)
    ''' </summary>
    ''' <remarks>
    ''' Drivers are added with PnPUtil when the active installation is serviced, and with DISM otherwise. Saving changes afterwards is a separate step (8) that the caller queues in the task list. Uses the common options DismProgram, BaseArgs,
    ''' TargetImage, OnlineMgmt and MountString. Cancellation is checked before each driver package.
    ''' </remarks>
    Public Class AddDriversIO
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
        ''' The driver packages (INF files or folders) to add (List(Of String))
        ''' </summary>
        Public Const OptionDriverPackages As String = "DriverPackages"
        ''' <summary>
        ''' The folders that must be scanned recursively (List(Of String))
        ''' </summary>
        Public Const OptionRecursiveFolders As String = "RecursiveFolders"
        ''' <summary>
        ''' The driver folders that were extracted from driver packs, and the pack and driver each came from (List(Of DriverPackSource)).
        ''' Extracted folders are deleted afterwards, so this is recorded for presets to pack the drivers again
        ''' </summary>
        Public Const OptionDriverPackSources As String = "DriverPackSources"
        ''' <summary>
        ''' Whether to force the installation of unsigned drivers (Boolean)
        ''' </summary>
        Public Const OptionForceUnsigned As String = "ForceUnsigned"
        ''' <summary>
        ''' Whether the caller has queued a step that saves changes to the image afterwards. Only used for logging (Boolean)
        ''' </summary>
        Public Const OptionCommit As String = "Commit"

        Public Overrides ReadOnly Property WritesOwnErrorLevel As Boolean
            Get
                ' The error level of each driver package is written as it is added
                Return True
            End Get
        End Property

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim driverPackages As List(Of String) = GetOption(Of List(Of String))(OptionDriverPackages, New List(Of String))
            Dim recursiveFolders As List(Of String) = GetOption(Of List(Of String))(OptionRecursiveFolders, New List(Of String))
            Dim packSources As List(Of DriverPackSource) = GetOption(Of List(Of DriverPackSource))(OptionDriverPackSources, New List(Of DriverPackSource))
            Dim forceUnsigned As Boolean = GetOption(Of Boolean)(OptionForceUnsigned)
            Dim commit As Boolean = GetOption(Of Boolean)(OptionCommit)
            Dim onlineMgmt As Boolean = GetOption(Of Boolean)(CommonOptionKeys.OnlineMgmt)

            DynaLog.LogMessage("Preparing to add OS drivers...")
            DynaLog.LogMessage("- Force installation of unsigned drivers? " & If(forceUnsigned, "Yes", "No"))
            DynaLog.LogMessage("- Save changes to the Windows image after finishing? " & If(commit, "Yes", "No"))
            ReportLogAllTasks(UiText("Progress.AddDrivers", "AddingDrivers.Button"))
            ReportLogCurrTask(UiText("Progress.AddDrivers", "Preparing.Drivers.Button"))
            ReportLogActivity(CrLf & LogText("Adding.Driver.Packages.To.Mounted.Image") & CrLf &
                              LogText("Options") & CrLf &
                              LogText("Force.Installation.Of.Unsigned.Drivers") & If(forceUnsigned, LogText("Yes"), LogText("No")) & CrLf &
                              LogText("Commit.Image.After.Adding.Driver.Packages") & If(commit, LogText("Yes"), LogText("No")) & CrLf)
            If forceUnsigned Then ReportLogActivity(CrLf & LogText("Warning.The.Option.To.Force.Installation.Of.Unsigned"))
            ReportLogCurrTask(UiText("Progress.AddDrivers", "AddingDrivers.Item"))
            ReportLogActivity(CrLf & LogText("Enumerating.Drivers.To.Add.Please.Wait") & CrLf &
                              LogText("Total.Number.Of.Drivers") & driverPackages.Count)

            Dim result As ImageOperationResult = ImageOperationResult.Succeeded()
            Dim lastFailureCode As Integer = 0
            For idx As Integer = 0 To driverPackages.Count - 1
                ThrowIfCancelled()
                Dim driverPackage As String = driverPackages(idx)
                ReportLogCurrTask(UiTextFormat("Progress.AddDrivers", "AddingDriver.Item", idx + 1, driverPackages.Count))
                ReportItemStarted(idx + 1, driverPackages.Count)
                ReportLogActivity(CrLf & LogText("Driver") & (idx + 1) & LogText("Of.Word") & driverPackages.Count)

                Dim exitCode As Integer
                Try
                    Dim isFolder As Boolean = (File.GetAttributes(driverPackage) And FileAttributes.Directory) = FileAttributes.Directory
                    If isFolder Then
                        DynaLog.LogMessage("The driver is a folder. It will be processed recursively.")
                        ReportLogActivity(CrLf & CrLf & LogText("The.Driver.Package.Currently.About.To.Be.Processed"))
                    Else
                        ShowDriverInformation(driverPackage)
                    End If
                    Dim isRecursive As Boolean = isFolder AndAlso recursiveFolders.Contains(driverPackage)
                    AddItemDetail("IsFolder", isFolder)
                    If isFolder Then AddItemDetail("ScannedRecursively", isRecursive)
                    Dim packSource As DriverPackSource = packSources.FirstOrDefault(Function(source) String.Equals(source.Folder, driverPackage, StringComparison.OrdinalIgnoreCase))
                    If packSource IsNot Nothing Then
                        AddItemDetail("DriverPackFile", packSource.PackFile)
                        AddItemDetail("DriverPackDriverId", packSource.DriverId)
                    End If
                    If onlineMgmt Then
                        exitCode = AddDriverWithPnpUtil(driverPackage, isRecursive)
                    Else
                        DynaLog.LogMessage("Online installation management mode not detected. Using DISM to add the driver...")
                        CommandArgs = GetOption(Of String)(CommonOptionKeys.BaseArgs, "") &
                                      " /image=" & GetOption(Of String)(CommonOptionKeys.TargetImage, "") &
                                      " /add-driver /driver=" & Quote & driverPackage & Quote
                        If forceUnsigned Then CommandArgs &= " /forceunsigned"
                        If isRecursive Then
                            ReportLogActivity(CrLf & LogText("This.Folder.Will.Be.Scanned.Recursively.Driver.Addition"))
                            CommandArgs &= " /recurse"
                        End If
                        exitCode = RunProcess(GetOption(Of String)(CommonOptionKeys.DismProgram, ""), CommandArgs)
                    End If
                Catch ex As Exception
                    DynaLog.LogMessage("Could not add the driver. Error message: " & ex.Message & " (exit code " & Hex(ex.HResult) & ")")
                    exitCode = ex.HResult
                End Try
                If Not RecordItemExitCode(exitCode, result, lastFailureCode, driverPackage) Then Return result
            Next

            Return FinishItemResult(result, lastFailureCode, "Gathering.Error.Level.For.Selected.Drivers", "Driver.No", "")
        End Function

        ''' <summary>
        ''' Adds a driver package to the active installation with PnPUtil
        ''' </summary>
        ''' <returns>The exit code of the last PnPUtil run</returns>
        Private Function AddDriverWithPnpUtil(DriverPackage As String, IsRecursive As Boolean) As Integer
            DynaLog.LogMessage("Online installation management mode detected. Using PNPUTIL to add the driver...")
            If DriverOperationHelpers.IsModernPnpUtil() Then
                DynaLog.LogMessage("System PNPUTIL comes from Windows 10 or newer.")
                Dim pnpUtilArgs As String = String.Format("/add-driver {0} /install", If(IsRecursive, Quote & DriverPackage & "\*.inf" & Quote & " /subdirs", Quote & DriverPackage & Quote))
                Return RunProcess(DriverOperationHelpers.PnpUtilPath, pnpUtilArgs, DriverOperationHelpers.System32Path, True)
            End If
            DynaLog.LogMessage("System PNPUTIL comes from Windows 8.")
            ' NT6 PnPUtil does not support /subdirs, so INF files are enumerated here
            If Not IsRecursive Then
                Return RunProcess(DriverOperationHelpers.PnpUtilPath, String.Format("-i -a {0}", Quote & DriverPackage & Quote), DriverOperationHelpers.System32Path, True)
            End If
            Dim exitCode As Integer = 0
            For Each infFile As String In Directory.EnumerateFiles(DriverPackage, "*.inf", SearchOption.AllDirectories)
                ThrowIfCancelled()
                exitCode = RunProcess(DriverOperationHelpers.PnpUtilPath, String.Format("-i -a {0}", Quote & infFile & Quote), DriverOperationHelpers.System32Path, True)
            Next
            Return exitCode
        End Function

        ''' <summary>
        ''' Writes the hardware targets of a driver package to the log
        ''' </summary>
        Private Sub ShowDriverInformation(DriverPackage As String)
            DynaLog.LogMessage("Getting information about driver file " & Quote & Path.GetFileName(DriverPackage) & Quote & "...")
            Try
                Dim drvInfoCollection As DismDriverCollection = RunDismApi(Function(session As DismSession) DismApi.GetDriverInfo(session, DriverPackage))
                DynaLog.LogMessage("Information collection count: " & drvInfoCollection.Count)
                AddItemDetail("HardwareTargetCount", drvInfoCollection.Count)
                If drvInfoCollection.Count > 0 Then
                    AddItemDetail("Manufacturer", drvInfoCollection(0).ManufacturerName)
                    AddItemDetail("Architecture", drvInfoCollection(0).Architecture)
                End If
                If drvInfoCollection.Count > 0 And drvInfoCollection.Count <= 10 Then
                    Dim hardwareTargets As New List(Of String)
                    For Each target As DismDriver In drvInfoCollection
                        hardwareTargets.Add(target.HardwareDescription & " (" & target.HardwareId & ")")
                    Next
                    AddItemDetail("HardwareTargets", hardwareTargets)
                End If
                If drvInfoCollection.Count > 0 And drvInfoCollection.Count <= 10 Then
                    For Each drvInfo As DismDriver In drvInfoCollection
                        ReportLogActivity(CrLf & CrLf &
                                          LogText("Hardware.Description") & drvInfo.HardwareDescription & CrLf &
                                          LogText("Hardware.ID") & drvInfo.HardwareId & CrLf &
                                          LogText("Additional.IDs") & CrLf &
                                          LogText("Compatible.IDs") & drvInfo.CompatibleIds & CrLf &
                                          LogText("Excluded.IDs") & drvInfo.ExcludeIds & CrLf &
                                          LogText("Hardware.Manufacturer") & drvInfo.ManufacturerName & CrLf &
                                          LogText("Hardware.Architecture") & Casters.CastDismArchitecture(drvInfo.Architecture))
                    Next
                ElseIf drvInfoCollection.Count > 10 Then
                    DynaLog.LogMessage("The driver information contains more than 10 hardware targets.")
                    ReportLogActivity(CrLf & CrLf &
                                      LogText("This.Driver.File.Targets.More.Than.10.Devices") & CrLf &
                                      LogText("If.You.Want.To.Get.Information.Of.This") & CrLf & CrLf &
                                      "    " & Path.GetFileName(DriverPackage))
                Else
                    ReportLogActivity(CrLf & CrLf & LogText("We.Couldn.T.Get.Information.Of.This.Driver"))
                End If
            Catch ex As Exception
                ' The legacy code stopped the whole operation here. The driver is processed anyway, and DISM reports any problem
                DynaLog.LogMessage("Could not get driver information. Error message: " & ex.Message)
                ReportLogActivity(CrLf & CrLf & LogText("We.Couldn.T.Get.Information.Of.This.Driver"))
            End Try
        End Sub

        ''' <summary>
        ''' Updates the project after the image has been serviced
        ''' </summary>
        Public Overrides Function OnCompletedAsync(Result As ImageOperationResult, Host As IImageOperationCompletionHost) As Task
            UpdateServicedProject(Host, 5, True)
            Return CompletedTask()
        End Function

    End Class

End Namespace
