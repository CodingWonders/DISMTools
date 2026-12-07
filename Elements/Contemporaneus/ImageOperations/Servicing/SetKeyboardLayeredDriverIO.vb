Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Sets the keyboard layered driver of the image being serviced (operation 60)
    ''' </summary>
    ''' <remarks>Uses the common options DismProgram, BaseArgs, TargetImage and OnlineMgmt</remarks>
    Public Class SetKeyboardLayeredDriverIO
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
        ''' The current keyboard layered driver type, as used by KeyboardDrivers. Only used for logging (Integer)
        ''' </summary>
        Public Const OptionCurrentDriverType As String = "CurrentDriverType"
        ''' <summary>
        ''' The keyboard layered driver type to set, as used by KeyboardDrivers and /set-layereddriver (Integer)
        ''' </summary>
        Public Const OptionNewDriverType As String = "NewDriverType"

        Public Overrides ReadOnly Property WritesOwnErrorLevel As Boolean
            Get
                Return True
            End Get
        End Property

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim currentDriverType As Integer = GetOption(Of Integer)(OptionCurrentDriverType, 0)
            Dim newDriverType As Integer = GetOption(Of Integer)(OptionNewDriverType, 0)

            DynaLog.LogMessage("Preparing to set keyboard layered driver...")
            DynaLog.LogMessage("Type of new keyboard layered driver: " & newDriverType)
            ReportLogAllTasks(UiText("Progress.LayeredDriver", "SettingDriver.Button"))
            ReportLogCurrTask(UiText("Progress.LayeredDriver", "Setting.Keyboard.Button"))
            ReportLogActivity(CrLf & LogText("Setting.The.Keyboard.Layered.Driver") & CrLf &
                              LogText("Current.Keyboard.Layered.Driver") & GetLayoutName(New KeyboardDrivers(currentDriverType).LayeredDriver) & CrLf &
                              LogText("New.Keyboard.Layered.Driver") & GetLayoutName(New KeyboardDrivers(newDriverType).LayeredDriver) & CrLf)
            CommandArgs = GetOption(Of String)(CommonOptionKeys.BaseArgs, "") &
                          If(GetOption(Of Boolean)(CommonOptionKeys.OnlineMgmt), " /online", " /image=" & GetOption(Of String)(CommonOptionKeys.TargetImage, "")) &
                          " /set-layereddriver:" & newDriverType
            Dim exitCode As Integer = RunProcess(GetOption(Of String)(CommonOptionKeys.DismProgram, ""), CommandArgs)
            ReportInlineErrorLevel(exitCode)
            Return ImageOperationResult.FromExitCode(exitCode, IsCancellationRequested)
        End Function

        ''' <summary>
        ''' Gets the name of a keyboard layered driver, as shown in the log
        ''' </summary>
        Private Shared Function GetLayoutName(LayeredDriver As KeyboardDrivers.LayeredKeyboardDriver) As String
            Select Case LayeredDriver
                Case KeyboardDrivers.LayeredKeyboardDriver.PCATKey
                    Return "PC/AT Enhanced Keyboard (101/102-Key)"
                Case KeyboardDrivers.LayeredKeyboardDriver.K_PCATKeyT1
                    Return "Korean PC/AT 101-Key Compatible Keyboard/MS Natural Keyboard (Type 1)"
                Case KeyboardDrivers.LayeredKeyboardDriver.K_PCATKeyT2
                    Return "Korean PC/AT 101-Key Compatible Keyboard/MS Natural Keyboard (Type 2)"
                Case KeyboardDrivers.LayeredKeyboardDriver.K_PCATKeyT3
                    Return "Korean PC/AT 101-Key Compatible Keyboard/MS Natural Keyboard (Type 3)"
                Case KeyboardDrivers.LayeredKeyboardDriver.K_103106Key
                    Return "Korean Keyboard (103/106 Key)"
                Case KeyboardDrivers.LayeredKeyboardDriver.J_106109Key
                    Return "Japanese Keyboard (106/109 Key)"
                Case Else
                    Return "Unknown/Not installed"
            End Select
        End Function

    End Class

End Namespace
