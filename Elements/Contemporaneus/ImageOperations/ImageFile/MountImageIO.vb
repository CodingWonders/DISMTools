Imports System.Threading.Tasks
Imports System.IO
Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Mounts a Windows image (operation 15)
    ''' </summary>
    ''' <remarks>
    ''' Options: SourceImg (String), ImgIndex (Integer), IsReadOnly (Boolean), IsOptimized (Boolean), IsIntegrityTested (Boolean),
    ''' plus the common options DismProgram, DismVersionChecker and MountDir.
    ''' This operation supports cancellation: DISM cleans up a mount that has been cancelled with Ctrl+C.
    ''' </remarks>
    Public Class MountImageIO
        Inherits ImageOperation

        ''' <summary>
        ''' The image file to mount (String)
        ''' </summary>
        Public Const OptionSourceImg As String = "SourceImg"
        ''' <summary>
        ''' The index of the image to mount (Integer)
        ''' </summary>
        Public Const OptionImgIndex As String = "ImgIndex"
        ''' <summary>
        ''' Whether to mount the image with read-only permissions (Boolean)
        ''' </summary>
        Public Const OptionIsReadOnly As String = "IsReadOnly"
        ''' <summary>
        ''' Whether to optimize mount times (Boolean)
        ''' </summary>
        Public Const OptionIsOptimized As String = "IsOptimized"
        ''' <summary>
        ''' Whether to check the integrity of the image before mounting it (Boolean)
        ''' </summary>
        Public Const OptionIsIntegrityTested As String = "IsIntegrityTested"

        Public Sub New()
            MyBase.New()
        End Sub

        ''' <summary>
        ''' The mounted image becomes the image of the project, so this operation is recorded in its change history
        ''' </summary>
        Public Overrides ReadOnly Property ChangeTarget As ImageChangeTarget
            Get
                Return ImageChangeTarget.MountedImage
            End Get
        End Property

        Public Overrides Function GetChangeImage() As KeyValuePair(Of String, Integer)
            Return New KeyValuePair(Of String, Integer)(GetOption(Of String)(OptionSourceImg, ""), GetOption(Of Integer)(OptionImgIndex, 1))
        End Function

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim sourceImg As String = GetOption(Of String)(OptionSourceImg, "")
            Dim imgIndex As Integer = GetOption(Of Integer)(OptionImgIndex, 1)
            Dim mountDir As String = GetOption(Of String)(CommonOptionKeys.MountDir, "")
            Dim isReadOnly As Boolean = GetOption(Of Boolean)(OptionIsReadOnly)
            Dim isOptimized As Boolean = GetOption(Of Boolean)(OptionIsOptimized)
            Dim isIntegrityTested As Boolean = GetOption(Of Boolean)(OptionIsIntegrityTested)
            Dim dismVersion As FileVersionInfo = GetOption(Of FileVersionInfo)(CommonOptionKeys.DismVersionChecker)

            DynaLog.LogMessage("Preparing to mount the Windows image...")
            DynaLog.LogMessage("- Image file to mount: " & Quote & sourceImg & Quote)
            DynaLog.LogMessage("- Image index to mount: " & imgIndex)
            DynaLog.LogMessage("- Location to mount image to: " & Quote & mountDir & Quote)
            DynaLog.LogMessage("- Mount with read-only permissions? " & If(isReadOnly, "Yes", "No"))
            DynaLog.LogMessage("- Optimize mount times? " & If(isOptimized, "Yes", "No"))
            DynaLog.LogMessage("- Check image integrity? " & If(isIntegrityTested, "Yes", "No"))
            ReportLogAllTasks(UiText("Progress.MountImage", "MountingImage.Button"))
            ReportLogCurrTask(UiText("Progress.MountImage", "Mounting.Image.Button"))
            ReportLogActivity(CrLf & LogText("Mounting.Image") & CrLf & LogText("Options") & CrLf &
                              LogText("Image.File") & sourceImg & CrLf &
                              LogText("Image.Index") & imgIndex & CrLf &
                              LogText("Mount.Point") & mountDir)

            If dismVersion Is Nothing Then
                DynaLog.LogMessage("No version information was given for the DISM executable. Cannot continue.")
                Return ImageOperationResult.Failed(New InvalidOperationException("No version information was given for the DISM executable."))
            End If

            ThrowIfCancelled()

            Try
                If Not isReadOnly AndAlso (File.GetAttributes(sourceImg) And FileAttributes.ReadOnly) = FileAttributes.ReadOnly Then
                    DynaLog.LogMessage("Source image contains read-only flag. Attempting to remove it...")
                    ' Remove readonly flag
                    File.SetAttributes(sourceImg, (File.GetAttributes(sourceImg) And Not FileAttributes.ReadOnly))
                    DynaLog.LogMessage("Flags were removed successfully.")
                End If
            Catch ex As Exception
                DynaLog.LogMessage("Could not remove or get flags. Error message: " & ex.Message)
            End Try

            ' Windows 7 (DISM 6.1) uses /mount-wim. Newer versions use /mount-image
            Dim mountCommand As String = " /english /mount-image /imagefile="
            If dismVersion.ProductMajorPart = 6 AndAlso dismVersion.ProductMinorPart = 1 Then
                mountCommand = " /english /mount-wim /wimfile="
            End If
            CommandArgs = "/logpath=" & Quote & Application.StartupPath & "\logs\" & GetCurrentDateAndTime(Now) & Quote & mountCommand & Quote & sourceImg & Quote & " /index=" & imgIndex & " /mountdir=" & Quote & mountDir & Quote

            If isReadOnly Then
                ReportLogActivity(CrLf & LogText("Mount.Image.With.Read.Only.Permissions.Yes"))
                CommandArgs &= " /readonly"
            Else
                ReportLogActivity(CrLf & LogText("Mount.Image.With.Read.Only.Permissions.No"))
            End If
            If isOptimized Then
                ReportLogActivity(CrLf & LogText("Optimize.Mount.Time.Yes"))
                CommandArgs &= " /optimize"
            Else
                ReportLogActivity(CrLf & LogText("Optimize.Mount.Time.No"))
            End If
            If isIntegrityTested Then
                ReportLogActivity(CrLf & LogText("Check.Image.Integrity.Yes"))
                CommandArgs &= " /checkintegrity"
            Else
                ReportLogActivity(CrLf & LogText("Check.Image.Integrity.No"))
            End If

            Dim exitCode As Integer = RunProcess(GetOption(Of String)(CommonOptionKeys.DismProgram, ""), CommandArgs)
            ReportLogCurrTask(UiText("Progress.MountImage", "Gathering.Error.Level.Item"))
            ReportLogActivity(CrLf & LogText("Gathering.Error.Level"))

            Return ImageOperationResult.FromExitCode(exitCode, IsCancellationRequested)
        End Function

        ''' <summary>
        ''' Makes the mounted image the image of the project and reads its information
        ''' </summary>
        Public Overrides Async Function OnCompletedAsync(Result As ImageOperationResult, Host As IImageOperationCompletionHost) As Task
            DynaLog.LogMessage("Updating project configuration and running background processes...")
            Host.ProjectSourceImage = GetOption(Of String)(OptionSourceImg, "")
            Host.ProjectImageIndex = GetOption(Of Integer)(OptionImgIndex, 1)
            Host.ProjectMountDir = GetOption(Of String)(CommonOptionKeys.MountDir, "")
            Host.SetBackgroundProcesses(0, True, True)
            Await Host.RefreshMountedImagesAsync()
            Host.UpdateProjectProperties(True, GetOption(Of Boolean)(OptionIsReadOnly))
            ' This is a crucial change, so save things immediately
            Host.SaveProject()
        End Function

    End Class

End Namespace
