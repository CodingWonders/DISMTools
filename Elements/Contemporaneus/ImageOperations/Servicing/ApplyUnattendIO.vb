Imports System.Threading.Tasks
Imports System.IO
Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Applies an unattended answer file to the image being serviced (operation 79)
    ''' </summary>
    ''' <remarks>
    ''' The file is copied to the Panther folder of the image (and to the Sysprep folder, if requested). When it cannot be
    ''' copied, DISM applies it with /apply-unattend instead. Uses the common options DismProgram, BaseArgs, TargetImage,
    ''' MountDir and OnlineMgmt.
    ''' </remarks>
    Public Class ApplyUnattendIO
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
        ''' The unattended answer file (String)
        ''' </summary>
        Public Const OptionUnattendFile As String = "UnattendFile"
        ''' <summary>
        ''' Whether to also copy the file to the Sysprep folder of the image (Boolean)
        ''' </summary>
        Public Const OptionCopyToSysprep As String = "CopyToSysprep"

        Public Overrides ReadOnly Property WritesOwnErrorLevel As Boolean
            Get
                ' The error level is only written when DISM applies the file
                Return True
            End Get
        End Property

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim unattendFile As String = GetOption(Of String)(OptionUnattendFile, "")
            Dim copyToSysprep As Boolean = GetOption(Of Boolean)(OptionCopyToSysprep)
            Dim mountDir As String = GetOption(Of String)(CommonOptionKeys.MountDir, "")

            DynaLog.LogMessage("Preparing to apply unattended answer file...")
            DynaLog.LogMessage("Answer file: " & Quote & Path.GetFileName(unattendFile) & Quote)
            ReportLogAllTasks(UiText("Progress.ApplyUnattend", "ApplyAnswerFile.Button"))
            ReportLogCurrTask(UiText("Progress.ApplyUnattend", "Applying.Answer.Button"))
            ReportLogActivity(CrLf & LogText("Applying.Unattended.Answer.File.Options") & CrLf &
                              LogText("Unattended.Answer.File") & unattendFile)
            Try
                ReportLogActivity(CrLf & CrLf & LogText("Creating.Directories.And.Copying.Files"))
                DynaLog.LogMessage("Copying unattended answer file to the Panther directory of the Windows image...")
                Directory.CreateDirectory(Path.Combine(mountDir, "Windows", "Panther"))
                File.Copy(unattendFile, Path.Combine(mountDir, "Windows", "Panther", "unattend.xml"), True)
                If copyToSysprep Then
                    DynaLog.LogMessage("Copying unattended answer file to the Sysprep directory of the Windows image...")
                    Directory.CreateDirectory(Path.Combine(mountDir, "Windows", "system32", "Sysprep"))
                    File.Copy(unattendFile, Path.Combine(mountDir, "Windows", "system32", "sysprep", "unattend.xml"), True)
                End If
                ReportLogActivity(CrLf & LogText("The.Unattended.Answer.File.Has.Been.Successfully.Copied"))
                Return ImageOperationResult.Succeeded()
            Catch ex As Exception
                DynaLog.LogMessage("Could not copy unattended answer file to targets. Error message: " & ex.Message)
            End Try

            ' The file could not be copied. Let DISM apply it
            CommandArgs = GetOption(Of String)(CommonOptionKeys.BaseArgs, "") &
                          If(GetOption(Of Boolean)(CommonOptionKeys.OnlineMgmt), " /online", " /image=" & GetOption(Of String)(CommonOptionKeys.TargetImage, "")) &
                          " /apply-unattend=" & Quote & unattendFile & Quote
            Dim exitCode As Integer = RunProcess(GetOption(Of String)(CommonOptionKeys.DismProgram, ""), CommandArgs)
            ReportLogCurrTask(UiText("Progress.ApplyUnattend", "Gathering.Error.Level.Item"))
            ReportLogActivity(CrLf & LogText("Gathering.Error.Level"))
            ReportErrorLevel(exitCode)
            Return ImageOperationResult.FromExitCode(exitCode, IsCancellationRequested)
        End Function

        ''' <summary>
        ''' Saves the project
        ''' </summary>
        Public Overrides Function OnCompletedAsync(Result As ImageOperationResult, Host As IImageOperationCompletionHost) As Task
            DynaLog.LogMessage("Saving project...")
            Host.SaveProject()
            Return CompletedTask()
        End Function

    End Class

End Namespace
