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
        ''' This operation changes the image mounted at its mount directory, so it is recorded in the change history of the project
        ''' </summary>
        Public Overrides ReadOnly Property ChangeTarget As ImageChangeTarget
            Get
                Return ImageChangeTarget.ServicedImage
            End Get
        End Property

        ''' <summary>
        ''' The product key to set (String)
        ''' </summary>
        Public Const OptionProductKey As String = "ProductKey"

        ''' <summary>
        ''' Hides all but the last group of the product key in the change history
        ''' </summary>
        Public Overrides Function GetChangeOptions() As Dictionary(Of String, Object)
            Dim changeOptions As Dictionary(Of String, Object) = MyBase.GetChangeOptions()
            If changeOptions.ContainsKey(OptionProductKey) Then changeOptions(OptionProductKey) = MaskProductKey(GetOption(Of String)(OptionProductKey, ""))
            Return changeOptions
        End Function

        ''' <summary>
        ''' Masks a product key, keeping its last group only (XXXXX-XXXXX-XXXXX-XXXXX-ABCDE)
        ''' </summary>
        ''' <param name="ProductKey">The product key</param>
        Public Shared Function MaskProductKey(ProductKey As String) As String
            If String.IsNullOrEmpty(ProductKey) Then Return ""
            Dim groups As String() = ProductKey.Trim().Split("-"c)
            For idx As Integer = 0 To groups.Length - 2
                groups(idx) = New String("X"c, groups(idx).Length)
            Next
            Return String.Join("-", groups)
        End Function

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
