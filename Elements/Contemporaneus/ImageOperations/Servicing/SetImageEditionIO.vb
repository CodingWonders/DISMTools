Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Upgrades the image being serviced to another edition (operation 71)
    ''' </summary>
    ''' <remarks>
    ''' The EULA options only apply when the active installation is serviced. This operation cannot be cancelled: an
    ''' interrupted edition upgrade could leave the image in an inconsistent state. Uses the common options DismProgram,
    ''' BaseArgs, TargetImage and OnlineMgmt.
    ''' </remarks>
    Public Class SetImageEditionIO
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
        ''' The edition to upgrade the image to (String)
        ''' </summary>
        Public Const OptionNewEdition As String = "NewEdition"
        ''' <summary>
        ''' Whether to copy the EULA to a folder (Boolean). Windows Server only
        ''' </summary>
        Public Const OptionCopyEula As String = "CopyEula"
        ''' <summary>
        ''' The folder to copy the EULA to (String)
        ''' </summary>
        Public Const OptionEulaDestination As String = "EulaDestination"
        ''' <summary>
        ''' Whether to accept the EULA (Boolean). Windows Server only
        ''' </summary>
        Public Const OptionAcceptEula As String = "AcceptEula"
        ''' <summary>
        ''' The product key with which the EULA is accepted (String)
        ''' </summary>
        Public Const OptionProductKey As String = "ProductKey"

        ''' <summary>
        ''' Hides all but the last group of the product key in the change history
        ''' </summary>
        Public Overrides Function GetChangeOptions() As Dictionary(Of String, Object)
            Dim changeOptions As Dictionary(Of String, Object) = MyBase.GetChangeOptions()
            If changeOptions.ContainsKey(OptionProductKey) Then changeOptions(OptionProductKey) = SetProductKeyIO.MaskProductKey(GetOption(Of String)(OptionProductKey, ""))
            Return changeOptions
        End Function

        Public Overrides ReadOnly Property SupportsCancellation As Boolean
            Get
                Return False
            End Get
        End Property

        Public Overrides ReadOnly Property WritesOwnErrorLevel As Boolean
            Get
                Return True
            End Get
        End Property

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim newEdition As String = GetOption(Of String)(OptionNewEdition, "")
            Dim copyEula As Boolean = GetOption(Of Boolean)(OptionCopyEula)
            Dim eulaDestination As String = GetOption(Of String)(OptionEulaDestination, "")
            Dim acceptEula As Boolean = GetOption(Of Boolean)(OptionAcceptEula)
            Dim productKey As String = GetOption(Of String)(OptionProductKey, "")
            Dim onlineMgmt As Boolean = GetOption(Of Boolean)(CommonOptionKeys.OnlineMgmt)

            DynaLog.LogMessage("Preparing image edition upgrade...")
            DynaLog.LogMessage("- New Edition: " & newEdition)
            DynaLog.LogMessage("- Copy the EULA? " & If(copyEula, "Yes", "No"))
            DynaLog.LogMessage("- EULA destination (if chosen to copy the EULA): " & eulaDestination)
            DynaLog.LogMessage("- Accept the EULA? " & If(acceptEula, "Yes", "No"))
            ReportLogAllTasks(UiText("Progress.Operation", "UpgradingImage.Label"))
            ReportLogCurrTask(UiText("Progress.Operation", "Setting.New.Image.Label"))
            ReportLogActivity(CrLf & LogText("Setting.The.New.Image.Edition") & CrLf &
                              LogText("Options") & CrLf &
                              LogText("New.Edition") & newEdition & CrLf &
                              LogText("Will.The.EULA.Be.Copied") & If(copyEula, LogText("Yes.To.The.Following.Destination") & eulaDestination, LogText("No")) & CrLf &
                              LogText("Will.The.EULA.Be.Accepted") & If(acceptEula, LogText("Yes.With.The.Following.Product.Key") & productKey, LogText("No")) & CrLf)
            CommandArgs = GetOption(Of String)(CommonOptionKeys.BaseArgs, "") &
                          If(onlineMgmt, " /online", " /image=" & GetOption(Of String)(CommonOptionKeys.TargetImage, "")) &
                          RestartSwitch & " /set-edition=" & newEdition
            If onlineMgmt Then
                DynaLog.LogMessage("The active installation is being managed. Taking into account other settings the user may have specified...")
                If copyEula Then
                    CommandArgs &= " /geteula=" & Quote & eulaDestination & Quote
                ElseIf acceptEula Then
                    CommandArgs &= " /accepteula /productkey=" & productKey
                End If
            Else
                DynaLog.LogMessage("The active installation is not being managed. Ignoring other settings...")
            End If
            Dim exitCode As Integer = RunProcess(GetOption(Of String)(CommonOptionKeys.DismProgram, ""), CommandArgs)
            ReportInlineErrorLevel(exitCode)
            Return ImageOperationResult.FromExitCode(exitCode)
        End Function

    End Class

End Namespace
