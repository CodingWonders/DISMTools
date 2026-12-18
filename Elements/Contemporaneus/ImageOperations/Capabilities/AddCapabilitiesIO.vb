Imports System.Threading.Tasks
Imports System.IO
Imports Microsoft.Dism
Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Adds capabilities to the image being serviced (operation 64)
    ''' </summary>
    ''' <remarks>
    ''' Saving changes afterwards is a separate step (8) that the caller queues in the task list. Uses the common options
    ''' DismProgram, BaseArgs, TargetImage, OnlineMgmt and MountString. Cancellation is checked before each capability.
    ''' </remarks>
    Public Class AddCapabilitiesIO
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
        ''' The identities of the capabilities to add (List(Of String))
        ''' </summary>
        Public Const OptionCapabilityIds As String = "CapabilityIds"
        ''' <summary>
        ''' Whether to use a source (Boolean)
        ''' </summary>
        Public Const OptionUseSource As String = "UseSource"
        ''' <summary>
        ''' The source of the capabilities (String)
        ''' </summary>
        Public Const OptionSource As String = "Source"
        ''' <summary>
        ''' Whether to limit access to Windows Update when servicing the active installation (Boolean)
        ''' </summary>
        Public Const OptionLimitWindowsUpdateAccess As String = "LimitWindowsUpdateAccess"
        ''' <summary>
        ''' Whether the caller has queued a step that saves changes to the image afterwards. Only used for logging (Boolean)
        ''' </summary>
        Public Const OptionCommit As String = "Commit"

        Public Overrides ReadOnly Property WritesOwnErrorLevel As Boolean
            Get
                ' The error level of each capability is written as it is added
                Return True
            End Get
        End Property

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim capabilityIds As List(Of String) = GetOption(Of List(Of String))(OptionCapabilityIds, New List(Of String))
            Dim useSource As Boolean = GetOption(Of Boolean)(OptionUseSource)
            Dim source As String = GetOption(Of String)(OptionSource, "")
            Dim limitWindowsUpdateAccess As Boolean = GetOption(Of Boolean)(OptionLimitWindowsUpdateAccess)
            Dim commit As Boolean = GetOption(Of Boolean)(OptionCommit)
            Dim onlineMgmt As Boolean = GetOption(Of Boolean)(CommonOptionKeys.OnlineMgmt)

            DynaLog.LogMessage("Preparing to add capabilities...")
            DynaLog.LogMessage("- Has a source been specified? " & If(useSource, "Yes", "No"))
            DynaLog.LogMessage("- Capability source: " & Quote & source & Quote)
            DynaLog.LogMessage("- Limit Windows Update access (only for active installations)? " & If(limitWindowsUpdateAccess, "Yes", "No"))
            DynaLog.LogMessage("- Save changes to the Windows image after finishing? " & If(commit, "Yes", "No"))
            ReportLogAllTasks(UiText("Progress.AddCapabilities", "Add.Capabilities.Button"))
            ReportLogCurrTask(UiText("Progress.AddCapabilities", "PrepareAdd.Button"))
            DynaLog.LogMessage("Boot mode of the host system: " & SystemInformation.BootMode)
            ReportLogActivity(CrLf & LogText("Adding.Capabilities.To.Mounted.Image") & CrLf &
                              LogText("Options") & CrLf &
                              LogText("Use.A.Source.For.Capability.Addition") & If(useSource, LogText("Yes"), LogText("No")) & CrLf &
                              LogText("Capability.Source") & If(useSource, Quote & source & Quote, LogText("No.Source.Has.Been.Provided")) & CrLf &
                              LogText("Limit.Access.To.Windows.Update") & If(limitWindowsUpdateAccess And onlineMgmt, LogText("Yes"), If(limitWindowsUpdateAccess And Not onlineMgmt, LogText("No.This.Is.Not.An.Online.Installation"), LogText("No"))) & If(Not limitWindowsUpdateAccess And onlineMgmt And SystemInformation.BootMode = BootMode.FailSafe, LogText("The.System.Is.In.Safe.Mode"), "") & CrLf &
                              LogText("Commit.Image.After.Adding.Capabilities") & If(commit, LogText("Yes"), LogText("No")) & CrLf)
            Dim sourceExists As Boolean = useSource AndAlso Directory.Exists(source)
            If useSource And Not sourceExists Then
                DynaLog.LogMessage("A source is expected to be used but it does not exist in the file system.")
                ReportLogActivity(CrLf & LogText("Warning.The.Specified.Source.Does.Not.Exist.In"))
            End If
            ReportLogCurrTask(UiText("Progress.AddCapabilities", "Add.Capabilities.Item"))
            ReportLogActivity(CrLf & LogText("Enumerating.Capabilities.To.Add.Please.Wait") & CrLf &
                              LogText("Total.Number.Of.Capabilities") & capabilityIds.Count)

            Dim result As ImageOperationResult = ImageOperationResult.Succeeded()
            Dim lastFailureCode As Integer = 0
            Dim dismProgram As String = GetOption(Of String)(CommonOptionKeys.DismProgram, "")
            For idx As Integer = 0 To capabilityIds.Count - 1
                ThrowIfCancelled()
                Dim capabilityId As String = capabilityIds(idx)
                ReportLogCurrTask(UiTextFormat("Progress.AddCapabilities", "AddingCapability.Item", idx + 1, capabilityIds.Count))
                ReportItemStarted(idx + 1, capabilityIds.Count)
                ReportLogActivity(CrLf & LogText("Capability") & (idx + 1) & LogText("Of.Word") & capabilityIds.Count)
                ShowCapabilityInformation(capabilityId)

                CommandArgs = GetOption(Of String)(CommonOptionKeys.BaseArgs, "") &
                              If(onlineMgmt, " /online", " /image=" & GetOption(Of String)(CommonOptionKeys.TargetImage, "")) &
                              RestartSwitch & " /add-capability /capabilityname=" & capabilityId
                If sourceExists Then
                    ' Like image captures, capability additions fail if the source is the root of a volume and is quoted
                    Dim sourceIsRooted As Boolean = Path.GetPathRoot(source) = source
                    CommandArgs &= " /source=" & If(sourceIsRooted, source, Quote & source & Quote)
                End If
                If limitWindowsUpdateAccess And onlineMgmt Then CommandArgs &= " /limitaccess"

                Dim exitCode As Integer = RunProcess(dismProgram, CommandArgs)
                If Not RecordItemExitCode(exitCode, result, lastFailureCode, capabilityId) Then Return result
            Next

            Return FinishItemResult(result, lastFailureCode, "Gathering.Error.Level.For.Selected.Capabilities", "Capability.No", "Some.Capabilities.Require.A.System.Restart.To.Be")
        End Function

        ''' <summary>
        ''' Writes the identity, name and description of a capability to the log
        ''' </summary>
        Private Sub ShowCapabilityInformation(CapabilityId As String)
            DynaLog.LogMessage("Getting information about capability " & Quote & CapabilityId & Quote & "...")
            Try
                Dim capInfo As DismCapabilityInfo = RunDismApi(Function(session As DismSession) DismApi.GetCapabilityInfo(session, CapabilityId))
                AddItemDetail("DisplayName", capInfo.DisplayName)
                AddItemDetail("Description", capInfo.Description)
                AddItemDetail("CapabilityState", capInfo.State)
                AddItemDetail("DownloadSize", capInfo.DownloadSize)
                AddItemDetail("InstallSize", capInfo.InstallSize)
                ReportLogActivity(CrLf & CrLf &
                                  LogText("Capability.Identity") & capInfo.Name & CrLf &
                                  LogText("Capability.Name") & capInfo.DisplayName & CrLf &
                                  LogText("Capability.Description") & capInfo.Description & CrLf)
            Catch ex As Exception
                ' The legacy code stopped the whole operation here. The capability is processed anyway, and DISM reports any problem
                DynaLog.LogMessage("Could not get capability information. Error message: " & ex.Message)
            End Try
        End Sub

        ''' <summary>
        ''' Updates the project after the image has been serviced
        ''' </summary>
        Public Overrides Function OnCompletedAsync(Result As ImageOperationResult, Host As IImageOperationCompletionHost) As Task
            UpdateServicedProject(Host, 4, True)
            Return CompletedTask()
        End Function

    End Class

End Namespace
