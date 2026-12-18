Imports System.Threading.Tasks
Imports System.IO
Imports Microsoft.Dism
Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Removes driver packages from the image being serviced (operation 76)
    ''' </summary>
    ''' <remarks>
    ''' Drivers are removed with PnPUtil when the active installation is serviced, and with DISM otherwise. Uses the common
    ''' options DismProgram, BaseArgs, TargetImage, OnlineMgmt and MountString. Cancellation is checked before each driver package.
    ''' </remarks>
    Public Class RemoveDriversIO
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
        ''' The published names (oemX.inf) of the driver packages to remove (List(Of String))
        ''' </summary>
        Public Const OptionDriverPackages As String = "DriverPackages"
        ''' <summary>
        ''' Whether to also read the drivers that are part of the Windows distribution, to show their information (Boolean)
        ''' </summary>
        Public Const OptionAllDrivers As String = "AllDrivers"

        Public Overrides ReadOnly Property WritesOwnErrorLevel As Boolean
            Get
                ' The error level of each driver package is written as it is removed
                Return True
            End Get
        End Property

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim driverPackages As List(Of String) = GetOption(Of List(Of String))(OptionDriverPackages, New List(Of String))
            Dim allDrivers As Boolean = GetOption(Of Boolean)(OptionAllDrivers)
            Dim onlineMgmt As Boolean = GetOption(Of Boolean)(CommonOptionKeys.OnlineMgmt)

            DynaLog.LogMessage("Preparing to remove OS drivers...")
            ReportLogAllTasks(UiText("Progress.RemoveDrivers", "RemovingDrivers.Button"))
            ReportLogCurrTask(UiText("Progress.RemoveDrivers", "Preparing.Drivers.Button"))
            ReportLogActivity(CrLf & LogText("Removing.Driver.Packages.From.Mounted.Image") & CrLf)
            DynaLog.LogMessage("Getting drivers of the Windows image... This can take some time, depending on the amount of drivers installed.")
            ReportLogActivity(CrLf & LogText("Getting.Image.Drivers.This.May.Take.Some.Time") & CrLf)
            ReportIndeterminate(True)
            Dim imageDrivers As DismDriverPackageCollection = Nothing
            Try
                imageDrivers = RunDismApi(Function(session As DismSession) DismApi.GetDrivers(session, allDrivers))
                DynaLog.LogMessage("Information collection count: " & imageDrivers.Count)
            Catch ex As Exception
                DynaLog.LogMessage("Could not get the drivers of the image. Their information will not be shown. Error message: " & ex.Message)
            End Try
            ReportIndeterminate(False)
            ReportLogCurrTask(UiText("Progress.RemoveDrivers", "RemovingDrivers.Item"))
            ReportLogActivity(CrLf & LogText("Enumerating.Drivers.To.Remove.Please.Wait") & CrLf &
                              LogText("Total.Number.Of.Drivers") & driverPackages.Count)

            Dim result As ImageOperationResult = ImageOperationResult.Succeeded()
            Dim lastFailureCode As Integer = 0
            For idx As Integer = 0 To driverPackages.Count - 1
                ThrowIfCancelled()
                Dim driverPackage As String = driverPackages(idx)
                ReportLogCurrTask(UiTextFormat("Progress.RemoveDrivers", "RemovingDriver.Item", idx + 1, driverPackages.Count))
                ReportItemStarted(idx + 1, driverPackages.Count)
                ReportLogActivity(CrLf & LogText("Driver") & (idx + 1) & LogText("Of.Word") & driverPackages.Count)
                If imageDrivers IsNot Nothing Then ShowDriverInformation(imageDrivers, driverPackage)

                Dim exitCode As Integer
                Try
                    If onlineMgmt Then
                        DynaLog.LogMessage("Online installation management mode detected. Using PNPUTIL to delete the driver...")
                        If DriverOperationHelpers.IsModernPnpUtil() Then
                            exitCode = RunProcess(DriverOperationHelpers.PnpUtilPath, "/delete-driver " & driverPackage & " /force", DriverOperationHelpers.System32Path, True)
                        Else
                            exitCode = RunProcess(DriverOperationHelpers.PnpUtilPath, "-f -d " & driverPackage, DriverOperationHelpers.System32Path, True)
                        End If
                    Else
                        DynaLog.LogMessage("Online installation management mode not detected. Using DISM to delete the driver...")
                        CommandArgs = GetOption(Of String)(CommonOptionKeys.BaseArgs, "") &
                                      " /image=" & GetOption(Of String)(CommonOptionKeys.TargetImage, "") &
                                      " /remove-driver /driver=" & Quote & driverPackage & Quote
                        exitCode = RunProcess(GetOption(Of String)(CommonOptionKeys.DismProgram, ""), CommandArgs)
                    End If
                Catch ex As Exception
                    DynaLog.LogMessage("Could not remove the driver. Error message: " & ex.Message & " (exit code " & Hex(ex.HResult) & ")")
                    exitCode = ex.HResult
                End Try
                If Not RecordItemExitCode(exitCode, result, lastFailureCode, driverPackage) Then Return result
            Next

            Return FinishItemResult(result, lastFailureCode, "Gathering.Error.Level.For.Selected.Drivers", "Driver.No", "")
        End Function

        ''' <summary>
        ''' Writes the information of a driver package of the image to the log
        ''' </summary>
        Private Sub ShowDriverInformation(ImageDrivers As DismDriverPackageCollection, PublishedName As String)
            For Each drv As DismDriverPackage In ImageDrivers
                If drv.PublishedName <> PublishedName Then Continue For
                AddItemDetail("OriginalFileName", drv.OriginalFileName)
                AddItemDetail("ProviderName", drv.ProviderName)
                AddItemDetail("ClassName", drv.ClassName)
                AddItemDetail("ClassDescription", drv.ClassDescription)
                AddItemDetail("ClassGuid", drv.ClassGuid)
                AddItemDetail("DriverVersion", drv.Version)
                AddItemDetail("DriverDate", drv.Date)
                AddItemDetail("InBox", drv.InBox)
                AddItemDetail("BootCritical", drv.BootCritical)
                ReportLogActivity(CrLf & CrLf &
                                  LogText("Published.Name") & drv.PublishedName & CrLf &
                                  LogText("Provider.Name") & drv.ProviderName & CrLf &
                                  LogText("Class.Name") & drv.ClassName & CrLf &
                                  LogText("Class.Description") & drv.ClassDescription & CrLf &
                                  LogText("Class.GUID") & drv.ClassGuid.ToString() & CrLf &
                                  LogText("Version.And.Date") & drv.Version.ToString() & " / " & drv.Date.ToString() & CrLf &
                                  LogText("Is.Part.Of.The.Windows.Distribution") & If(drv.InBox, LogText("Yes"), LogText("No")) & CrLf &
                                  LogText("Is.Critical.To.The.Boot.Process") & If(drv.BootCritical, LogText("Yes"), LogText("No")))
                If drv.InBox Then
                    DynaLog.LogMessage("This driver is part of the Windows distribution.")
                    ReportLogActivity(CrLf & CrLf & LogText("Warning.This.Driver.Package.Is.Part.Of.The"))
                End If
                If drv.BootCritical Then
                    DynaLog.LogMessage("This driver is critical to the boot process of the Windows image.")
                    ReportLogActivity(CrLf & CrLf & LogText("Warning.This.Driver.Package.Is.Critical.To.The"))
                End If
                Exit For
            Next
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
