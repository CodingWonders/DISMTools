Imports System.Threading.Tasks
Imports System.IO
Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Adds a provisioning package (.ppkg) to the image being serviced (operation 33)
    ''' </summary>
    ''' <remarks>
    ''' Saving changes afterwards is a separate step (8) that the caller queues in the task list. Uses the common options
    ''' DismProgram, BaseArgs, TargetImage and OnlineMgmt.
    ''' </remarks>
    Public Class AddProvisioningPackageIO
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
        ''' The provisioning package to add (String)
        ''' </summary>
        Public Const OptionPackagePath As String = "PackagePath"
        ''' <summary>
        ''' The catalog file of the package. Can be empty (String)
        ''' </summary>
        Public Const OptionCatalogPath As String = "CatalogPath"
        ''' <summary>
        ''' Whether the caller has queued a step that saves changes to the image afterwards. Only used for logging (Boolean)
        ''' </summary>
        Public Const OptionCommit As String = "Commit"

        Public Overrides ReadOnly Property WritesOwnErrorLevel As Boolean
            Get
                Return True
            End Get
        End Property

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim packagePath As String = GetOption(Of String)(OptionPackagePath, "")
            Dim catalogPath As String = GetOption(Of String)(OptionCatalogPath, "")
            Dim commit As Boolean = GetOption(Of Boolean)(OptionCommit)

            DynaLog.LogMessage("Preparing to add provisioning package to the Windows image...")
            DynaLog.LogMessage("- Provisioning package: " & Quote & packagePath & Quote)
            DynaLog.LogMessage("- Catalog path: " & Quote & catalogPath & Quote)
            DynaLog.LogMessage("- Commit image after finishing? " & If(commit, "Yes", "No"))
            ReportLogAllTasks(UiText("Progress.ProvPackage.Add", "AddingPackage.Button"))
            ReportLogCurrTask(UiText("Progress.ProvPackage.Add", "Image.Button"))
            ReportLogActivity(LogText("Adding.Provisioning.Package.To.The.Image") & CrLf &
                              LogText("Options") & CrLf & CrLf &
                              LogText("Provisioning.Package") & Quote & packagePath & Quote & CrLf &
                              LogText("Catalog.File") & If(catalogPath = "", LogText("None.Specified.2"), Quote & catalogPath & Quote) & CrLf &
                              LogText("Commit.Image.After.Adding.Provisioning.Package") & If(commit, LogText("Yes"), LogText("No")))
            CommandArgs = GetOption(Of String)(CommonOptionKeys.BaseArgs, "") &
                          If(GetOption(Of Boolean)(CommonOptionKeys.OnlineMgmt), " /online", " /image=" & GetOption(Of String)(CommonOptionKeys.TargetImage, "")) &
                          " /add-provisioningpackage /packagepath=" & Quote & packagePath & Quote &
                          If(catalogPath <> "" And File.Exists(catalogPath), " /catalogpath=" & Quote & catalogPath & Quote, "")
            Dim exitCode As Integer = RunProcess(GetOption(Of String)(CommonOptionKeys.DismProgram, ""), CommandArgs)
            ReportInlineErrorLevel(exitCode)
            Return ImageOperationResult.FromExitCode(exitCode, IsCancellationRequested)
        End Function

        ''' <summary>
        ''' Updates the project after the image has been serviced
        ''' </summary>
        Public Overrides Function OnCompletedAsync(Result As ImageOperationResult, Host As IImageOperationCompletionHost) As Task
            UpdateServicedProject(Host, -1, False)
            Return CompletedTask()
        End Function

    End Class

End Namespace
