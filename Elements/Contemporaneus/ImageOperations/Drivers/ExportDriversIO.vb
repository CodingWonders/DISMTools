Imports System.IO
Imports Microsoft.Dism
Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Exports the third-party drivers of the image being serviced to a folder (operation 77)
    ''' </summary>
    ''' <remarks>
    ''' All drivers are exported with DISM (/export-driver). Drivers of specific classes are read from the image and copied
    ''' one by one, optionally into folders named after their class. Windows 7 images are read by parsing the output of DISM.
    ''' Uses the common options DismProgram, DismVersionChecker, BaseArgs, TargetImage, MountDir, MountString and OnlineMgmt.
    ''' Cancellation is checked before each driver copied.
    ''' </remarks>
    Public Class ExportDriversIO
        Inherits ImageOperation

        ''' <summary>
        ''' The folder to export the drivers to (String)
        ''' </summary>
        Public Const OptionTarget As String = "Target"
        ''' <summary>
        ''' Whether to export all drivers, instead of those of specific classes (Boolean)
        ''' </summary>
        Public Const OptionExportAll As String = "ExportAll"
        ''' <summary>
        ''' The classes of the drivers to export, when not exporting all of them (List(Of String))
        ''' </summary>
        Public Const OptionClassNames As String = "ClassNames"
        ''' <summary>
        ''' Whether to put exported drivers into folders named after their class (Boolean)
        ''' </summary>
        Public Const OptionOrganizeByClass As String = "OrganizeByClass"
        ''' <summary>
        ''' Whether the image is a Windows 7 image, whose drivers are read by parsing the output of DISM (Boolean)
        ''' </summary>
        Public Const OptionWindows7Mode As String = "Windows7Mode"
        ''' <summary>
        ''' Whether to include the drivers that are part of the Windows distribution when reading the drivers of a Windows 7 image (Boolean)
        ''' </summary>
        Public Const OptionAllDrivers As String = "AllDrivers"

        Public Overrides ReadOnly Property WritesOwnErrorLevel As Boolean
            Get
                Return True
            End Get
        End Property

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim target As String = GetOption(Of String)(OptionTarget, "")
            Dim exportAll As Boolean = GetOption(Of Boolean)(OptionExportAll)
            Dim classNames As List(Of String) = GetOption(Of List(Of String))(OptionClassNames, New List(Of String))
            Dim organizeByClass As Boolean = GetOption(Of Boolean)(OptionOrganizeByClass)
            Dim windows7Mode As Boolean = GetOption(Of Boolean)(OptionWindows7Mode)

            DynaLog.LogMessage("Preparing to export image drivers...")
            DynaLog.LogMessage("Export target: " & Quote & target & Quote)
            DynaLog.LogMessage("Export all drivers? " & If(exportAll, "Yes", "No"))
            If Not exportAll Then DynaLog.LogMessage("Class names to use as filter for driver exports: " & classNames.Count)
            ReportLogAllTasks(UiText("Progress.ExportDrivers", "ExportingDrivers.Button"))
            ReportLogCurrTask(UiText("Progress.ExportDrivers", "ExportThirdParty.Button"))
            ReportLogActivity(CrLf & LogText("Exporting.Drivers.To.Specified.Folder") & CrLf &
                              LogText("Export.Target") & Quote & target & Quote & CrLf &
                              LogText("Export.All.Drivers.Or.Just.Those.With.Matching") & If(exportAll, LogText("All.Drivers"), LogText("Drivers.With.Matching.Class.Name")) & CrLf &
                              LogText("If.Not.All.Drivers.Are.Exported.How.Many.Class.Names") & classNames.Count & CrLf &
                              LogText("On.Selective.Driver.Export.Organize.Results") & If(organizeByClass, LogText("Yes"), LogText("No")) & CrLf)

            Dim exitCode As Integer
            If exportAll AndAlso Not windows7Mode Then
                ' DISM exports every third-party driver by itself
                Dim dismVersion As FileVersionInfo = GetDismVersion()
                If dismVersion Is Nothing OrElse IsWindows7Dism(dismVersion) Then Return NotSupportedResult("export-driver")
                CommandArgs = GetOption(Of String)(CommonOptionKeys.BaseArgs, "") &
                              If(GetOption(Of Boolean)(CommonOptionKeys.OnlineMgmt), " /online", " /image=" & GetOption(Of String)(CommonOptionKeys.TargetImage, "")) &
                              " /export-driver /destination=" & Quote & target & Quote
                ReportIndeterminate(True)
                exitCode = RunProcess(GetOption(Of String)(CommonOptionKeys.DismProgram, ""), CommandArgs)
                ReportIndeterminate(False)
            Else
                ' Drivers are copied one by one, so they can be filtered by class name
                Try
                    exitCode = CopyDrivers(target, exportAll, classNames, organizeByClass, windows7Mode)
                Catch ex As OperationCanceledException
                    Throw
                Catch ex As Exception
                    DynaLog.LogMessage("Could not export specific drivers. Error message: " & ex.Message)
                    exitCode = ex.HResult
                End Try
            End If

            ReportInlineErrorLevel(exitCode)
            Return ImageOperationResult.FromExitCode(exitCode, IsCancellationRequested)
        End Function

        ''' <summary>
        ''' Reads the drivers of the image and copies those that must be exported
        ''' </summary>
        ''' <returns>0, or throws an exception when the drivers cannot be read</returns>
        Private Function CopyDrivers(Target As String, ExportAll As Boolean, ClassNames As List(Of String), OrganizeByClass As Boolean, Windows7Mode As Boolean) As Integer
            Dim lowerClassNames As List(Of String) = ClassNames.Select(Function(cn) cn.ToLowerInvariant()).ToList()
            ' Pairs of original file name and class name of the drivers to export
            Dim driversToExport As New List(Of KeyValuePair(Of String, String))
            If Windows7Mode Then
                Dim imageDrivers As List(Of ImageDriver) = DriverOperationHelpers.GetDriversFromDismOutput(GetOption(Of String)(CommonOptionKeys.DismProgram, ""),
                                                                                                         GetOption(Of String)(CommonOptionKeys.MountDir, ""),
                                                                                                         GetOption(Of Boolean)(OptionAllDrivers))
                For Each imageDriver As ImageDriver In imageDrivers
                    If ExportAll OrElse lowerClassNames.Contains(imageDriver.DriverClassName.ToLowerInvariant()) Then
                        driversToExport.Add(New KeyValuePair(Of String, String)(imageDriver.DriverOriginalFileName, imageDriver.DriverClassName))
                    End If
                Next
            Else
                ReportLogActivity(CrLf & LogText("Getting.Image.Drivers"))
                DynaLog.LogMessage("Getting drivers with DISMAPI...")
                Dim driverPackages As DismDriverPackageCollection = RunDismApi(Function(session As DismSession) DismApi.GetDrivers(session, False))
                If driverPackages IsNot Nothing Then
                    DynaLog.LogMessage("Filtering driver collection based on class name...")
                    For Each driverPackage As DismDriverPackage In driverPackages
                        If lowerClassNames.Contains(driverPackage.ClassName.ToLowerInvariant()) Then
                            driversToExport.Add(New KeyValuePair(Of String, String)(driverPackage.OriginalFileName, driverPackage.ClassName))
                        End If
                    Next
                End If
            End If

            DynaLog.LogMessage("Amount of drivers to export: " & driversToExport.Count)
            ReportLogActivity(CrLf & driversToExport.Count & LogText("Driver.S.Will.Be.Exported.To.The.Destination"))
            For idx As Integer = 0 To driversToExport.Count - 1
                ThrowIfCancelled()
                ReportItemStarted(idx + 1, driversToExport.Count)
                Dim originalFileName As String = driversToExport(idx).Key
                Dim className As String = driversToExport(idx).Value
                Dim driverName As String = Path.GetFileName(originalFileName)
                ReportLogActivity(CrLf & LogText("Exporting.Driver.File") & driverName & "...")
                Dim destinationPath As String = Path.Combine(Target, driverName)
                ' Organizing by class name only applies to selective exports, like the legacy code
                If OrganizeByClass AndAlso Not ExportAll Then
                    Dim organizedPath As String = Path.Combine(Target, className)
                    Try
                        If Not Directory.Exists(organizedPath) Then Directory.CreateDirectory(organizedPath)
                        destinationPath = Path.Combine(organizedPath, driverName)
                    Catch ex As Exception
                        DynaLog.LogMessage("Could not organize exported driver. Error message: " & ex.Message & ". Driver will be exported to destination path without organization.")
                    End Try
                End If
                CopyDirectoryRecursive(Path.GetDirectoryName(originalFileName), destinationPath)
            Next
            Return 0
        End Function

    End Class

End Namespace
