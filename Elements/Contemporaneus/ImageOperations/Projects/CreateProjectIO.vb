Imports System.Threading.Tasks
Imports System.IO
Imports System.Text
Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Creates the folders and files of a DISMTools project (operation 0)
    ''' </summary>
    ''' <remarks>This operation does not run DISM, and it cannot be cancelled. Uses the common option IsDebugged</remarks>
    Public Class CreateProjectIO
        Inherits ImageOperation

        ''' <summary>
        ''' The name of the project (String)
        ''' </summary>
        Public Const OptionProjectName As String = "ProjectName"
        ''' <summary>
        ''' The folder in which the project folder is created (String)
        ''' </summary>
        Public Const OptionProjectPath As String = "ProjectPath"

        Public Overrides ReadOnly Property SupportsCancellation As Boolean
            Get
                Return False
            End Get
        End Property

        Public Overrides ReadOnly Property WritesOwnErrorLevel As Boolean
            Get
                ' DISM is not run, so there is no error level to write
                Return True
            End Get
        End Property

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim projectName As String = GetOption(Of String)(OptionProjectName, "")
            Dim projectPath As String = GetOption(Of String)(OptionProjectPath, "")
            Dim projectFolder As String = projectPath & "\" & projectName

            DynaLog.LogMessage("Creating a project...")
            DynaLog.LogMessage("- Project name: " & Quote & projectName & Quote)
            DynaLog.LogMessage("- Project path: " & Quote & projectPath & Quote)
            ReportLogAllTasks(UiTextFormat("Progress.CreateProject", "CreatingProject.Label", projectName))
            ReportLogCurrTask(UiText("Progress.CreateProject", "CreateProject.Button"))
            ReportLogActivity(CrLf & LogText("Creating.Project.Structure"))
            Try
                DynaLog.LogMessage("Creating main project directory...")
                Directory.CreateDirectory(projectFolder)
                ReportProgress(1, 6)
                DynaLog.LogMessage("Creating project settings directory...")
                Directory.CreateDirectory(projectFolder & "\settings")
                ReportProgress(2, 6)
                DynaLog.LogMessage("Creating mount directory...")
                Directory.CreateDirectory(projectFolder & "\mount")
                ReportProgress(3, 6)
                DynaLog.LogMessage("Creating scratch directory...")
                Directory.CreateDirectory(projectFolder & "\scr_temp")
                DynaLog.LogMessage("Creating unattended answer file directory...")
                Directory.CreateDirectory(projectFolder & "\unattend_xml")
                DynaLog.LogMessage("Creating reports directory...")
                Directory.CreateDirectory(projectFolder & "\reports")
                DynaLog.LogMessage("Creating ADK deployment tools directory...")
                For Each architecture As String In New String() {"x86", "amd64", "arm", "arm64"}
                    Directory.CreateDirectory(projectFolder & "\DandI\" & architecture)
                Next
                ReportProgress(4, 6)
                DynaLog.LogMessage("Writing project configuration...")
                File.WriteAllText(projectFolder & "\settings\project.ini",
                                  "[ProjOptions]" & CrLf &
                                  "Name=" & Quote & projectName & Quote & CrLf &
                                  "Location=" & projectPath & CrLf &
                                  "EpochCreationTime=" & DateTimeOffset.Now.ToUnixTimeSeconds().ToString() & CrLf & CrLf &
                                  "[ImageOptions]" & CrLf &
                                  "ImageFile=N/A" & CrLf &
                                  "ImageIndex=N/A" & CrLf &
                                  "ImageMountPoint=N/A" & CrLf &
                                  "ImageVersion=N/A" & CrLf &
                                  "ImageName=N/A" & CrLf &
                                  "ImageDescription=N/A" & CrLf &
                                  "ImageWIMBoot=N/A" & CrLf &
                                  "ImageArch=N/A" & CrLf &
                                  "ImageHal=N/A" & CrLf &
                                  "ImageSPBuild=N/A" & CrLf &
                                  "ImageSPLevel=N/A" & CrLf &
                                  "ImageEdition=N/A" & CrLf &
                                  "ImagePType=N/A" & CrLf &
                                  "ImagePSuite=N/A" & CrLf &
                                  "ImageSysRoot=N/A" & CrLf &
                                  "ImageDirCount=N/A" & CrLf &
                                  "ImageFileCount=N/A" & CrLf &
                                  "ImageEpochCreate=N/A" & CrLf &
                                  "ImageEpochModify=N/A" & CrLf &
                                  "ImageLang=N/A" & CrLf & CrLf &
                                  "[Params]" & CrLf &
                                  "ImageReadWrite=N/A", Encoding.ASCII)
                ReportProgress(5, 6)
                DynaLog.LogMessage("Writing DTProj file contents...")
                File.WriteAllText(projectFolder & "\" & projectName & ".dtproj",
                                  "# DISMTools project file. File version: 0.1" & CrLf &
                                  "[Settings]" & CrLf &
                                  "SettingsInclude=\settings\project.ini" & CrLf & CrLf &
                                  "[Project]" & CrLf &
                                  "ProjName=" & projectName & CrLf &
                                  "ProjGuid=" & Guid.NewGuid().ToString(), Encoding.ASCII)
                ReportProgress(6, 6)
                ReportLogActivity(CrLf & LogText("Project.Created.Successfully"))
                Return ImageOperationResult.Succeeded()
            Catch ex As Exception
                DynaLog.LogMessage("Could not create the project. Error message: " & ex.Message)
                ReportLogActivity(CrLf & LogText("An.Error.Has.Occurred.Please.Read.The.Details") & CrLf & ex.GetType().ToString() & ": " & ex.Message)
                If GetOption(Of Boolean)(CommonOptionKeys.IsDebugged) Then
                    ReportLogActivity(CrLf & LogText("Debugging.Information") & ex.StackTrace)
                End If
                Return ImageOperationResult.Failed(ex)
            End Try
        End Function

        ''' <summary>
        ''' Loads the project that has been created
        ''' </summary>
        Public Overrides Function OnCompletedAsync(Result As ImageOperationResult, Host As IImageOperationCompletionHost) As Task
            Dim projectName As String = GetOption(Of String)(OptionProjectName, "")
            DynaLog.LogMessage("Loading project...")
            Host.LoadProject(GetOption(Of String)(OptionProjectPath, "") & "\" & projectName & "\" & projectName & ".dtproj", projectName)
            Return CompletedTask()
        End Function

    End Class

End Namespace
