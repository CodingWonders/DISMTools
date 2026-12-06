Imports System.IO
Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Sets the product key of the image being serviced (operation 72)
    ''' </summary>
    ''' <remarks>Uses the common options DismProgram, BaseArgs and TargetImage</remarks>
    Public Class SetProductKeyIO
        Inherits ImageOperation

        ''' <summary>
        ''' The product key to set (String)
        ''' </summary>
        Public Const OptionProductKey As String = "ProductKey"

        Public Overrides ReadOnly Property WritesOwnErrorLevel As Boolean
            Get
                Return True
            End Get
        End Property

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim productKey As String = GetOption(Of String)(OptionProductKey, "")
            DynaLog.LogMessage("Preparing to set the product key...")
            ReportLogAllTasks(UiText("Progress.Operation", "Setting.ProductKey.Label"))
            ReportLogCurrTask(UiText("Progress.Operation", "Setting.New.ProductKey.Label"))
            ReportLogActivity(CrLf & LogText("Setting.The.New.Product.Key") & CrLf &
                              LogText("Options") & CrLf &
                              LogText("New.Product.Key") & productKey & CrLf)
            CommandArgs = GetOption(Of String)(CommonOptionKeys.BaseArgs, "") & " /image=" & GetOption(Of String)(CommonOptionKeys.TargetImage, "") & RestartSwitch & " /set-productkey=" & productKey
            Dim exitCode As Integer = RunProcess(GetOption(Of String)(CommonOptionKeys.DismProgram, ""), CommandArgs)
            ReportInlineErrorLevel(exitCode)
            Return ImageOperationResult.FromExitCode(exitCode, IsCancellationRequested)
        End Function

    End Class

End Namespace
