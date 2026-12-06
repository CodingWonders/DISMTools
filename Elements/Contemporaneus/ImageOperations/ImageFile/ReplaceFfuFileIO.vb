Imports System.IO
Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Replaces an FFU file with another one (operation 998). Used to save the changes of mounted FFU images
    ''' </summary>
    ''' <remarks>This operation does not run DISM, and it cannot be cancelled: the destination file is deleted before the source file is moved</remarks>
    Public Class ReplaceFfuFileIO
        Inherits ImageOperation

        ''' <summary>
        ''' The FFU file that replaces the destination file. It is moved (String)
        ''' </summary>
        Public Const OptionSourceFfu As String = "SourceFfu"
        ''' <summary>
        ''' The FFU file to replace (String)
        ''' </summary>
        Public Const OptionDestinationFfu As String = "DestinationFfu"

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
            Dim sourceFfu As String = GetOption(Of String)(OptionSourceFfu, "")
            Dim destinationFfu As String = GetOption(Of String)(OptionDestinationFfu, "")

            DynaLog.LogMessage("Preparing to replace FFU files...")
            DynaLog.LogMessage("- Source file: " & Quote & sourceFfu & Quote)
            DynaLog.LogMessage("- Destination file: " & Quote & destinationFfu & Quote)
            ReportLogAllTasks(UiText("Progress.Operation", "Replacing.FFU.Files.Label"))
            ReportLogCurrTask(UiText("Progress.Operation", "Replacing.Original.FFU.Label"))
            ReportLogActivity(CrLf & LogText("Replacing.FFU.File") & Quote & destinationFfu & Quote & LogText("With") & Quote & sourceFfu & Quote & "...")
            Try
                If Not File.Exists(sourceFfu) Or Not File.Exists(destinationFfu) Then Throw New FileNotFoundException("One or both FFU files do not exist.")
                File.Delete(destinationFfu)
                File.Move(sourceFfu, destinationFfu)
                ReportLogActivity(CrLf & LogText("The.FFU.File.Has.Been.Successfully.Replaced"))
                Return ImageOperationResult.Succeeded()
            Catch ex As Exception
                DynaLog.LogMessage("FFU files could not be replaced. Error message: " & ex.Message)
                ReportLogActivity(CrLf & LogText("The.FFU.File.Could.Not.Be.Replaced") & ex.Message)
                Return ImageOperationResult.Failed(ex)
            End Try
        End Function

    End Class

End Namespace
