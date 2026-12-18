Imports System.Threading.Tasks
Imports System.IO
Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Imports the third-party drivers of another Windows installation or image into the image being serviced (operation 78)
    ''' </summary>
    ''' <remarks>
    ''' The drivers are exported from the source to a temporary folder, added to the image being serviced (with PnPUtil for
    ''' the active installation, with DISM otherwise), and the temporary folder is deleted. Uses the common options
    ''' DismProgram, BaseArgs, TargetImage and OnlineMgmt.
    ''' </remarks>
    Public Class ImportDriversIO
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
        ''' The kind of source (Integer). See the Source constants
        ''' </summary>
        Public Const OptionSourceType As String = "SourceType"
        ''' <summary>
        ''' The mount directory of the source image, when the source is an image (String)
        ''' </summary>
        Public Const OptionSourceImage As String = "SourceImage"
        ''' <summary>
        ''' The drive of the source installation, when the source is an offline installation (String)
        ''' </summary>
        Public Const OptionSourceDisk As String = "SourceDisk"

        ''' <summary>
        ''' The drivers come from a mounted Windows image
        ''' </summary>
        Public Const SourceWindowsImage As Integer = 0
        ''' <summary>
        ''' The drivers come from the active installation
        ''' </summary>
        Public Const SourceActiveInstallation As Integer = 1
        ''' <summary>
        ''' The drivers come from an offline installation
        ''' </summary>
        Public Const SourceOfflineInstallation As Integer = 2

        Public Overrides ReadOnly Property WritesOwnErrorLevel As Boolean
            Get
                Return True
            End Get
        End Property

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim sourceType As Integer = GetOption(Of Integer)(OptionSourceType, SourceWindowsImage)
            Dim sourceImage As String = GetOption(Of String)(OptionSourceImage, "")
            Dim sourceDisk As String = GetOption(Of String)(OptionSourceDisk, "")
            Dim exportFolder As String = Path.Combine(Application.StartupPath, "export_temp")

            DynaLog.LogMessage("Preparing to import image drivers...")
            DynaLog.LogMessage("Source type: " & sourceType)
            ReportLogAllTasks(UiText("Progress.ImportDrivers", "ImportingDrivers.Button"))
            ReportLogCurrTask(UiText("Progress.ImportDrivers", "PrepareImport.Button"))
            ReportLogActivity(CrLf & LogText("Importing.Third.Party.Drivers") & CrLf)
            Select Case sourceType
                Case SourceWindowsImage
                    ReportLogActivity(LogText("Driver.Import.Source.Windows.Image") & Quote & sourceImage & Quote & ")" & CrLf)
                Case SourceActiveInstallation
                    ReportLogActivity(LogText("Driver.Import.Source.Active.Installation") & CrLf)
                Case SourceOfflineInstallation
                    ReportLogActivity(LogText("Driver.Import.Source.Offline.Installation") & Quote & sourceDisk & Quote & ")" & CrLf)
            End Select
            ReportLogActivity(CrLf & LogText("Creating.Temporary.Folder.For.Driver.Exports") & CrLf)
            ReportLogCurrTask(UiText("Progress.ImportDrivers", "ExportThirdParty.Item"))
            Try
                DynaLog.LogMessage("Creating directory where drivers will be exported to...")
                Directory.CreateDirectory(exportFolder)
            Catch ex As Exception
                DynaLog.LogMessage("Could not create the driver export directory. Error message: " & ex.Message)
                ReportLogActivity(CrLf & LogText("The.Temporary.Folder.Could.Not.Be.Created.See") & CrLf & CrLf & ex.ToString() & "-" & ex.Message)
                ' The legacy code did not report a failure here
                Return ImageOperationResult.Failed(ex)
            End Try

            Dim exitCode As Integer
            Try
                ' Export the drivers of the source
                DynaLog.LogMessage("Exporting drivers...")
                ReportLogActivity(CrLf & LogText("Exporting.Third.Party.Drivers.From.Import.Source") & CrLf)
                Dim importSource As String = ""
                Select Case sourceType
                    Case SourceWindowsImage
                        importSource = If(Path.GetPathRoot(sourceImage) = sourceImage, sourceImage, Quote & sourceImage & Quote)
                    Case SourceOfflineInstallation
                        importSource = If(Path.GetPathRoot(sourceDisk) = sourceDisk, sourceDisk, Quote & sourceDisk & Quote)
                End Select
                Dim dismProgram As String = GetOption(Of String)(CommonOptionKeys.DismProgram, "")
                CommandArgs = GetOption(Of String)(CommonOptionKeys.BaseArgs, "") &
                              If(sourceType = SourceActiveInstallation, " /online", " /image=" & importSource) &
                              " /export-driver /destination=" & Quote & exportFolder & Quote
                ReportIndeterminate(True)
                exitCode = RunProcess(dismProgram, CommandArgs)
                ReportIndeterminate(False)
                ReportInlineErrorLevel(exitCode)
                If exitCode <> 0 Then Return ImageOperationResult.FromExitCode(exitCode, IsCancellationRequested)
                ThrowIfCancelled()

                ' Add the exported drivers to the image being serviced
                DynaLog.LogMessage("The previous operation succeeded. Adding the drivers...")
                ReportProgress(50, 100)
                ReportLogCurrTask(UiText("Progress.ImportDrivers", "ImportThirdParty.Item"))
                ReportLogActivity(CrLf & LogText("Importing.Third.Party.Drivers.From.The.Temporary.Export"))
                If GetOption(Of Boolean)(CommonOptionKeys.OnlineMgmt) Then
                    exitCode = AddDriversWithPnpUtil(exportFolder)
                Else
                    DynaLog.LogMessage("Online installation management mode not detected. Using DISM to add the driver...")
                    CommandArgs = GetOption(Of String)(CommonOptionKeys.BaseArgs, "") &
                                  " /image=" & GetOption(Of String)(CommonOptionKeys.TargetImage, "") &
                                  " /add-driver /driver=" & Quote & exportFolder & Quote & " /recurse"
                    exitCode = RunProcess(dismProgram, CommandArgs)
                End If
                ReportInlineErrorLevel(exitCode, False)
                Return ImageOperationResult.FromExitCode(exitCode, IsCancellationRequested)
            Finally
                ReportLogActivity(CrLf & LogText("Deleting.Temporary.Export.Directory"))
                Try
                    DynaLog.LogMessage("Attempting to delete the driver export directory...")
                    Directory.Delete(exportFolder, True)
                Catch ex As Exception
                    DynaLog.LogMessage("Could not delete driver export directory. Error message: " & ex.Message)
                    ReportLogActivity(CrLf & LogText("We.Couldn.T.Delete.The.Temporary.Export.Directory") & Quote & LogText("Export.Temp") & Quote & LogText("Directory.Manually"))
                End Try
            End Try
        End Function

        ''' <summary>
        ''' Adds the drivers of a folder to the active installation with PnPUtil
        ''' </summary>
        ''' <returns>The exit code of the last PnPUtil run</returns>
        Private Function AddDriversWithPnpUtil(Folder As String) As Integer
            DynaLog.LogMessage("Online installation management mode detected. Using PNPUTIL to add the driver...")
            If DriverOperationHelpers.IsModernPnpUtil() Then
                DynaLog.LogMessage("System PNPUTIL comes from Windows 10 or newer.")
                Return RunProcess(DriverOperationHelpers.PnpUtilPath, String.Format("/add-driver {0} /install", Quote & Folder & "\*.inf" & Quote & " /subdirs"), DriverOperationHelpers.System32Path, True)
            End If
            DynaLog.LogMessage("System PNPUTIL comes from Windows 8.")
            Dim exitCode As Integer = 0
            For Each infFile As String In Directory.EnumerateFiles(Folder, "*.inf", SearchOption.AllDirectories)
                ThrowIfCancelled()
                exitCode = RunProcess(DriverOperationHelpers.PnpUtilPath, String.Format("-i -a {0}", Quote & infFile & Quote), DriverOperationHelpers.System32Path, True)
            Next
            Return exitCode
        End Function

        ''' <summary>
        ''' Updates the project after the image has been serviced
        ''' </summary>
        Public Overrides Function OnCompletedAsync(Result As ImageOperationResult, Host As IImageOperationCompletionHost) As Task
            UpdateServicedProject(Host, 5, True)
            Return CompletedTask()
        End Function

        ''' <summary>
        ''' Explains that the cause of the failure could not be determined
        ''' </summary>
        Public Overrides Function ExplainFailure(ErrorCode As String, Host As IImageOperationCompletionHost) As String
            Return LogText("Either.This.Operation.Has.Failed.Or.Some.Drivers") & CrLf & CrLf &
                   LogText("If.There.Are.Driver.Changes.Consider.Reading.The") & CrLf & CrLf &
                   LogText("You.Can.Also.Manually.Customize.The.Export.Directory")
        End Function

    End Class

End Namespace
