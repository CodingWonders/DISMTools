Imports System.IO
Imports System.Text
Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Helpers shared by the driver operations
    ''' </summary>
    Friend NotInheritable Class DriverOperationHelpers

        Private Sub New()
        End Sub

        ''' <summary>
        ''' The path of PnPUtil, used to add and remove drivers of the active installation
        ''' </summary>
        Public Shared ReadOnly Property PnpUtilPath As String
            Get
                Return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "System32", "pnputil.exe")
            End Get
        End Property

        ''' <summary>
        ''' The System32 folder, used as the working directory of PnPUtil
        ''' </summary>
        Public Shared ReadOnly Property System32Path As String
            Get
                Return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "System32")
            End Get
        End Property

        ''' <summary>
        ''' Determines whether PnPUtil comes from Windows 10 or newer, which has a different syntax
        ''' </summary>
        Public Shared Function IsModernPnpUtil() As Boolean
            Dim pnputilVersionInfo As FileVersionInfo = FileVersionInfo.GetVersionInfo(PnpUtilPath)
            DynaLog.LogMessage("PNPUTIL version info: " & pnputilVersionInfo.FileVersion)
            Return pnputilVersionInfo.FileMajorPart >= 10
        End Function

        ''' <summary>
        ''' Gets the drivers of an image by running DISM and reading its output. Used for Windows 7 images, which the DISM API cannot read drivers from
        ''' </summary>
        ''' <param name="DismProgram">The DISM executable</param>
        ''' <param name="MountDir">The mount directory of the image</param>
        ''' <param name="AllDrivers">Whether to include the drivers that are part of the Windows distribution</param>
        ''' <returns>The drivers of the image</returns>
        ''' <remarks>Throws an exception when DISM fails</remarks>
        Public Shared Function GetDriversFromDismOutput(DismProgram As String, MountDir As String, AllDrivers As Boolean) As List(Of ImageDriver)
            Dim imageDrivers As New List(Of ImageDriver)
            Using enumerationProc As New Process()
                enumerationProc.StartInfo = New ProcessStartInfo() With {
                    .FileName = DismProgram,
                    .Arguments = String.Format("/English /image={0} /get-drivers{1}", Quote & MountDir & Quote, If(AllDrivers, " /all", "")),
                    .CreateNoWindow = True,
                    .WindowStyle = ProcessWindowStyle.Hidden,
                    .UseShellExecute = False,
                    .RedirectStandardOutput = True
                }
                enumerationProc.Start()
                Dim output As String = enumerationProc.StandardOutput.ReadToEnd()
                enumerationProc.WaitForExit()
                If enumerationProc.ExitCode <> 0 Then
                    ' The legacy code reported the exit code of another process here
                    Throw New Exception("DISM could not get the drivers of the image. Exit code: " & Hex(enumerationProc.ExitCode))
                End If
                Dim outputLines As String() = output.Split({vbCrLf, vbLf}, StringSplitOptions.RemoveEmptyEntries).SkipWhile(Function(line) Not line.StartsWith("Published Name : ", StringComparison.InvariantCultureIgnoreCase)).ToArray()
                Dim publishedName As String = "", originalFileName As String = "", inbox As String = "", className As String = "",
                    providerName As String = "", driverDate As String = "", driverVersion As String = ""
                For Each outputLine As String In outputLines
                    If outputLine.StartsWith("Published Name : ") Then
                        publishedName = outputLine.Replace("Published Name : ", "")
                    ElseIf outputLine.StartsWith("Original File Name : ") Then
                        originalFileName = outputLine.Replace("Original File Name : ", "")
                    ElseIf outputLine.StartsWith("Inbox : ") Then
                        inbox = outputLine.Replace("Inbox : ", "")
                    ElseIf outputLine.StartsWith("Class Name : ") Then
                        className = outputLine.Replace("Class Name : ", "")
                    ElseIf outputLine.StartsWith("Provider Name : ") Then
                        providerName = outputLine.Replace("Provider Name : ", "")
                    ElseIf outputLine.StartsWith("Date : ") Then
                        driverDate = outputLine.Replace("Date : ", "")
                    ElseIf outputLine.StartsWith("Version : ") Then
                        driverVersion = outputLine.Replace("Version : ", "")
                    End If
                    ' Once every field of a driver has been read, add it and move on
                    If publishedName <> "" AndAlso originalFileName <> "" AndAlso inbox <> "" AndAlso className <> "" AndAlso
                       providerName <> "" AndAlso driverDate <> "" AndAlso driverVersion <> "" Then
                        imageDrivers.Add(New ImageDriver(publishedName, originalFileName, inbox.Equals("Yes", StringComparison.InvariantCultureIgnoreCase),
                                                         className, providerName, driverDate, New Version(driverVersion)))
                        publishedName = "" : originalFileName = "" : inbox = "" : className = "" : providerName = "" : driverDate = "" : driverVersion = ""
                    End If
                Next
            End Using
            Return imageDrivers
        End Function

    End Class

End Namespace
