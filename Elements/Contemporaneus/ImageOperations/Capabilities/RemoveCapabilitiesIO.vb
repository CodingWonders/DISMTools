Imports System.Threading.Tasks
Imports Microsoft.Dism
Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Removes capabilities from the image being serviced (operation 68)
    ''' </summary>
    ''' <remarks>Uses the common options DismProgram, BaseArgs, TargetImage, OnlineMgmt and MountString. Cancellation is checked before each capability.</remarks>
    Public Class RemoveCapabilitiesIO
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
        ''' The identities of the capabilities to remove (List(Of String))
        ''' </summary>
        Public Const OptionCapabilityIds As String = "CapabilityIds"

        Public Overrides ReadOnly Property WritesOwnErrorLevel As Boolean
            Get
                ' The error level of each capability is written as it is removed
                Return True
            End Get
        End Property

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim capabilityIds As List(Of String) = GetOption(Of List(Of String))(OptionCapabilityIds, New List(Of String))
            Dim onlineMgmt As Boolean = GetOption(Of Boolean)(CommonOptionKeys.OnlineMgmt)

            DynaLog.LogMessage("Preparing to remove capabilities...")
            ReportLogAllTasks(UiText("Progress.RemoveCapabilities", "Remove.Capabilities.Button"))
            ReportLogCurrTask(UiText("Progress.RemoveCaps", "Preparing.Button"))
            ReportLogActivity(CrLf & LogText("Removing.Capabilities.From.Mounted.Image") & CrLf)
            ReportLogCurrTask(UiText("Progress.RemoveCapabilities", "Remove.Capabilities.Item"))
            ReportLogActivity(CrLf & LogText("Enumerating.Capabilities.To.Remove.Please.Wait") & CrLf &
                              LogText("Total.Number.Of.Capabilities") & capabilityIds.Count)

            Dim result As ImageOperationResult = ImageOperationResult.Succeeded()
            Dim lastFailureCode As Integer = 0
            Dim dismProgram As String = GetOption(Of String)(CommonOptionKeys.DismProgram, "")
            For idx As Integer = 0 To capabilityIds.Count - 1
                ThrowIfCancelled()
                Dim capabilityId As String = capabilityIds(idx)
                ReportLogCurrTask(UiTextFormat("Progress.RemoveCapabilities", "Capability.Item", idx + 1, capabilityIds.Count))
                ReportItemStarted(idx + 1, capabilityIds.Count)
                ReportLogActivity(CrLf & LogText("Capability") & (idx + 1) & LogText("Of.Word") & capabilityIds.Count)
                ShowCapabilityInformation(capabilityId)

                CommandArgs = GetOption(Of String)(CommonOptionKeys.BaseArgs, "") &
                              If(onlineMgmt, " /online", " /image=" & GetOption(Of String)(CommonOptionKeys.TargetImage, "")) &
                              RestartSwitch & " /remove-capability /capabilityname=" & capabilityId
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
