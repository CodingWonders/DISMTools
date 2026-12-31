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

        Private Function IsReadOnly(FilePath As String) As Boolean
            If String.IsNullOrWhiteSpace(FilePath) Then Return False
            If Not File.Exists(FilePath) Then Return False
            Try
                Return (File.GetAttributes(FilePath) And FileAttributes.ReadOnly) = FileAttributes.ReadOnly
            Catch ex As Exception
                Return False
            End Try
        End Function

        Private Sub UnsetReadOnly(FilePath As String)
            If String.IsNullOrWhiteSpace(FilePath) Then Exit Sub
            If Not File.Exists(FilePath) Then Exit Sub
            Try
                File.SetAttributes(FilePath, (File.GetAttributes(FilePath) And Not FileAttributes.ReadOnly))
                DynaLog.LogMessage("Read-only marker removed from answer file.")
            Catch ex As Exception
                DynaLog.LogMessage("Could not remove read-only marker from file: " & ex.Message)
                ReportLogActivity(CrLf & "A read-only attribute has been detected on the answer file but could not be removed. By continuing with this marker, Setup will fail to deploy the system. Remove the read-only marker manually before installing the final system.")
            End Try
        End Sub

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim unattendFile As String = GetOption(Of String)(OptionUnattendFile, "")
            Dim copyToSysprep As Boolean = GetOption(Of Boolean)(OptionCopyToSysprep)
            Dim mountDir As String = GetOption(Of String)(CommonOptionKeys.MountDir, "")

            Dim FinalPantherPath As String = Path.Combine(mountDir, "Windows", "Panther", "unattend.xml"),
                FinalSysprepPath As String = Path.Combine(mountDir, "Windows", "System32", "Sysprep", "unattend.xml")

            DynaLog.LogMessage("Preparing to apply unattended answer file...")
            DynaLog.LogMessage("Answer file: " & Quote & Path.GetFileName(unattendFile) & Quote)
            ReportLogAllTasks(UiText("Progress.ApplyUnattend", "ApplyAnswerFile.Button"))
            ReportLogCurrTask(UiText("Progress.ApplyUnattend", "Applying.Answer.Button"))
            ReportLogActivity(CrLf & LogText("Applying.Unattended.Answer.File.Options") & CrLf &
                              LogText("Unattended.Answer.File") & unattendFile)
            Try
                ReportLogActivity(CrLf & CrLf & LogText("Creating.Directories.And.Copying.Files"))
                DynaLog.LogMessage("Copying unattended answer file to the Panther directory of the Windows image...")
                Directory.CreateDirectory(Path.GetDirectoryName(FinalPantherPath))
                File.Copy(unattendFile, FinalPantherPath, True)
                ' If the answer file is marked as read-only, Setup will fail to perform oobeSystem; remove the marker
                If IsReadOnly(FinalPantherPath) Then
                    DynaLog.LogMessage("The answer file in Panther is readonly; removing readonly marker to allow Setup to work with it...")
                    UnsetReadOnly(FinalPantherPath)
                End If
                If copyToSysprep Then
                    DynaLog.LogMessage("Copying unattended answer file to the Sysprep directory of the Windows image...")
                    Directory.CreateDirectory(Path.GetDirectoryName(FinalSysprepPath))
                    File.Copy(unattendFile, FinalSysprepPath, True)
                    If IsReadOnly(FinalSysprepPath) Then
                        DynaLog.LogMessage("The answer file in sysprep is readonly; removing readonly marker to allow Setup to work with it...")
                        UnsetReadOnly(FinalSysprepPath)
                    End If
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
