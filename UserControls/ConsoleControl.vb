Imports System.Runtime.InteropServices
Imports System.Threading
Imports Microsoft.VisualBasic.ControlChars
Imports System.Text.RegularExpressions

Public Class ConsoleControl
    Inherits UserControl

    Friend NotInheritable Class NativeMethods

        Public Sub New()
        End Sub

        <DllImport("user32.dll")>
        Public Shared Function SendMessage(hwnd As IntPtr, wMsg As UInteger, wParam As UInteger, lParam As IntPtr) As IntPtr
        End Function

    End Class

    Public proc As Process

    ''' <summary>
    ''' Receives the percentage of the progress bar that the running process shows, if any
    ''' </summary>
    Private ProgressReporter As Action(Of Double)

    ''' <summary>
    ''' The last whole percentage reported, so the same percentage is not reported more than once
    ''' </summary>
    Private LastReportedPercentage As Integer = -1

    ''' <summary>
    ''' Matches the progress bar of DISM, such as "[=====       45.0%        ]". The decimal separator depends on the language of DISM
    ''' </summary>
    Private Shared ReadOnly ProgressLineRegex As New Regex("^\s*\[[=\s]*(\d{1,3}(?:[.,]\d+)?)\s*%")

    Public Sub New()
        ' Llamada necesaria para el diseñador.
        InitializeComponent()
    End Sub

    Public Function StartProcess(executablePath As String, arguments As String) As Integer
        Return StartProcess(executablePath, arguments, CancellationToken.None)
    End Function

    ''' <summary>
    ''' Starts a process, redirects its output to this control, and waits for it to exit
    ''' </summary>
    ''' <param name="executablePath">The path of the file to run</param>
    ''' <param name="arguments">The command-line arguments to pass to the file</param>
    ''' <param name="cancellation">A token that, when cancelled, makes this method ask the process to stop with Ctrl+C. The process is never killed</param>
    ''' <param name="progressReporter">Receives the percentage (0-100) of the progress bar the process shows, every time it changes by at least one whole percent. Optional</param>
    ''' <returns>The exit code of the process</returns>
    Public Function StartProcess(executablePath As String, arguments As String, cancellation As CancellationToken, Optional progressReporter As Action(Of Double) = Nothing) As Integer
        DynaLog.LogMessage("Preparing to start process and redirect output...")
        DynaLog.LogMessage("- Executable path: " & Quote & executablePath & Quote)
        DynaLog.LogMessage("- Arguments: " & arguments & Quote)
        proc = New Process()
        Try
            DynaLog.LogMessage("Setting STDOUT/STDERR encodings...")
            proc.StartInfo.StandardOutputEncoding = System.Text.Encoding.GetEncoding(Globalization.CultureInfo.CurrentCulture.TextInfo.OEMCodePage)
            proc.StartInfo.StandardErrorEncoding = System.Text.Encoding.GetEncoding(Globalization.CultureInfo.CurrentCulture.TextInfo.OEMCodePage)
        Catch ex As Exception
            DynaLog.LogMessage("Could not set STDOUT/STDERR encodings. Error message: " & ex.Message)
            DynaLog.LogMessage("Falling back to system default encodings...")
            proc.StartInfo.StandardOutputEncoding = Nothing
            proc.StartInfo.StandardErrorEncoding = Nothing
        End Try
        proc.StartInfo.FileName = executablePath
        proc.StartInfo.Arguments = arguments
        DynaLog.LogMessage("Enabling redirection...")
        proc.StartInfo.CreateNoWindow = True
        proc.StartInfo.UseShellExecute = False
        proc.StartInfo.RedirectStandardOutput = True
        proc.StartInfo.RedirectStandardError = True
        AddHandler proc.OutputDataReceived, AddressOf ProcessOutputHandler
        Me.ProgressReporter = progressReporter
        LastReportedPercentage = -1
        DynaLog.LogMessage("Starting process...")
        Try
            proc.Start()
            proc.BeginOutputReadLine()
            ConsoleCtrlHelper.WaitForExit(proc, cancellation)
        Finally
            Me.ProgressReporter = Nothing
        End Try
        DynaLog.LogMessage("Returning exit code " & Hex(proc.ExitCode) & "...")
        Return proc.ExitCode
    End Function

    ''' <summary>
    ''' Gets the percentage of a progress bar line written by DISM
    ''' </summary>
    ''' <param name="line">A line of output, such as "[=====       45.0%        ]"</param>
    ''' <param name="percentage">The percentage (0-100), when the line is a progress bar</param>
    ''' <returns>Whether the line is a progress bar</returns>
    Public Shared Function TryParseProgressLine(line As String, ByRef percentage As Double) As Boolean
        percentage = 0
        If String.IsNullOrEmpty(line) Then Return False
        Dim progressMatch As Match = ProgressLineRegex.Match(line)
        If Not progressMatch.Success Then Return False
        If Not Double.TryParse(progressMatch.Groups(1).Value.Replace(",", "."), Globalization.NumberStyles.Float, Globalization.CultureInfo.InvariantCulture, percentage) Then Return False
        percentage = Math.Max(0, Math.Min(100, percentage))
        Return True
    End Function

    ''' <summary>
    ''' Reports the percentage of a progress bar line, if the line is one and the percentage has changed
    ''' </summary>
    Private Sub ReportProgressLine(line As String)
        Dim reporter As Action(Of Double) = ProgressReporter
        If reporter Is Nothing Then Exit Sub
        Dim percentage As Double
        If Not TryParseProgressLine(line, percentage) Then Exit Sub
        Dim wholePercentage As Integer = CInt(Math.Floor(percentage))
        If wholePercentage = LastReportedPercentage Then Exit Sub
        LastReportedPercentage = wholePercentage
        Try
            reporter.Invoke(percentage)
        Catch ex As Exception
            DynaLog.LogMessage("Could not report the progress of the process. Error message: " & ex.Message)
        End Try
    End Sub

    Function GetLineEnding(data As String) As String
        If data Is Nothing Then
            Return CrLf
        End If
        If data.StartsWith("[") Then
            Return ""
        End If
        Return CrLf
    End Function

    Private Sub ProcessOutputHandler(sender As Object, e As DataReceivedEventArgs)
        ' Thanks GPT.
        If e.Data Is Nothing Then Exit Sub
        ReportProgressLine(e.Data)
        ' Get the last line of the RichTextBox
        Dim lines As String() = RichTextBox1.Lines
        If lines.Length > 0 Then
            Dim lastLine As String = lines.Last()

            ' Check if the last line starts with "[" and replace it
            If lastLine.StartsWith("[") Then
                lines(lines.Length - 1) = e.Data
                RichTextBox1.Lines = lines
            Else
                ' Otherwise, just append the new line
                RichTextBox1.Invoke(CType(Sub()
                                              RichTextBox1.AppendText(e.Data & GetLineEnding(e.Data))
                                          End Sub, MethodInvoker))
            End If
        Else
            ' If there are no lines, just append the new line
            RichTextBox1.Invoke(CType(Sub()
                                          RichTextBox1.AppendText(e.Data & GetLineEnding(e.Data))
                                      End Sub, MethodInvoker))
        End If

        Const WM_VSCROLL As Integer = &H115
        Const SB_BOTTOM As Integer = 7

        RichTextBox1.Invoke(CType(Sub()
                                      NativeMethods.SendMessage(RichTextBox1.Handle, WM_VSCROLL, SB_BOTTOM, IntPtr.Zero)
                                  End Sub, MethodInvoker))
    End Sub

End Class
