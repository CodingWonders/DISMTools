Imports System.Threading.Tasks
Imports Microsoft.Dism
Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Disables features in the image being serviced (operation 31)
    ''' </summary>
    ''' <remarks>Uses the common options DismProgram, BaseArgs, TargetImage, OnlineMgmt and MountString. Cancellation is checked before each feature.</remarks>
    Public Class DisableFeaturesIO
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
        ''' The features to disable (List(Of String))
        ''' </summary>
        Public Const OptionFeatureNames As String = "FeatureNames"
        ''' <summary>
        ''' Whether to specify the parent package of the features (Boolean)
        ''' </summary>
        Public Const OptionUseParentPackage As String = "UseParentPackage"
        ''' <summary>
        ''' The parent package of the features (String)
        ''' </summary>
        Public Const OptionParentPackageName As String = "ParentPackageName"
        ''' <summary>
        ''' Whether to remove the feature payload as well (/remove) (Boolean)
        ''' </summary>
        Public Const OptionRemovePayload As String = "RemovePayload"

        Public Overrides ReadOnly Property WritesOwnErrorLevel As Boolean
            Get
                ' The error level of each feature is written as it is disabled
                Return True
            End Get
        End Property

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim featureNames As List(Of String) = GetOption(Of List(Of String))(OptionFeatureNames, New List(Of String))
            Dim useParentPackage As Boolean = GetOption(Of Boolean)(OptionUseParentPackage)
            Dim parentPackageName As String = GetOption(Of String)(OptionParentPackageName, "")
            Dim removePayload As Boolean = GetOption(Of Boolean)(OptionRemovePayload)
            Dim onlineMgmt As Boolean = GetOption(Of Boolean)(CommonOptionKeys.OnlineMgmt)

            DynaLog.LogMessage("Preparing to disable features...")
            DynaLog.LogMessage("- Will a parent package name be used? " & If(useParentPackage, "Yes", "No"))
            DynaLog.LogMessage("- Parent package name: " & Quote & parentPackageName & Quote)
            DynaLog.LogMessage("- Remove feature payload? " & If(removePayload, "Yes", "No"))
            ReportLogAllTasks(UiText("Progress.DisableFeatures", "Disabling.Button"))
            ReportLogCurrTask(UiText("Progress.DisableFeatures", "PrepareDisable.Button"))
            ReportLogActivity(CrLf & LogText("Disabling.Features") & CrLf &
                              LogText("Options") & CrLf)
            ReportLogActivity(If(useParentPackage, LogText("Use.Parent.Package.To.Disable.Features.Yes"), LogText("Use.Parent.Package.To.Disable.Features.No")))
            If parentPackageName = "" Then
                ReportLogActivity(CrLf & LogText("Parent.Package.Name.Not.Specified"))
            Else
                ReportLogActivity(CrLf & LogText("Parent.Package.Name") & Quote & parentPackageName & Quote)
            End If
            ReportLogActivity(CrLf & If(removePayload, LogText("Remove.Feature.Manifest.Yes"), LogText("Remove.Feature.Manifest.No")))
            ReportLogActivity(CrLf & CrLf & LogText("Enumerating.Features.To.Disable"))
            ReportLogActivity(CrLf & LogText("Total.Number.Of.Features.To.Disable") & featureNames.Count)
            ReportLogCurrTask(UiText("Progress.DisableFeatures", "Disabling.Item"))

            Dim result As ImageOperationResult = ImageOperationResult.Succeeded()
            Dim lastFailureCode As Integer = 0
            Dim dismProgram As String = GetOption(Of String)(CommonOptionKeys.DismProgram, "")
            For idx As Integer = 0 To featureNames.Count - 1
                ThrowIfCancelled()
                Dim featureName As String = featureNames(idx).Replace("ListViewItem: ", "").Trim().Replace("{", "").Trim().Replace("}", "").Trim()
                ReportLogCurrTask(UiTextFormat("Progress.DisableFeatures", "DisablingFeature.Item", idx + 1, featureNames.Count))
                ReportLogActivity(CrLf & LogText("Feature") & (idx + 1) & LogText("Of.Word") & featureNames.Count)
                ReportItemStarted(idx + 1, featureNames.Count)
                ShowFeatureInformation(featureName)

                CommandArgs = GetOption(Of String)(CommonOptionKeys.BaseArgs, "") &
                              If(onlineMgmt, " /online", " /image=" & GetOption(Of String)(CommonOptionKeys.TargetImage, "")) &
                              RestartSwitch & " /disable-feature /featurename=" & featureName
                If useParentPackage And parentPackageName <> "" Then CommandArgs &= " /packagename=" & parentPackageName
                If removePayload Then CommandArgs &= " /remove"

                Dim exitCode As Integer = RunProcess(dismProgram, CommandArgs)
                If Not RecordItemExitCode(exitCode, result, lastFailureCode, featureName) Then Return result
            Next

            Return FinishItemResult(result, lastFailureCode, "Gathering.Error.Level.For.Selected.Features", "Feature.No", "Some.Features.Require.A.System.Restart.To.Be")
        End Function

        ''' <summary>
        ''' Writes the name and description of a feature to the log
        ''' </summary>
        Private Sub ShowFeatureInformation(FeatureName As String)
            DynaLog.LogMessage("Getting information about feature " & Quote & FeatureName & Quote & "...")
            Try
                Dim featInfo As DismFeatureInfo = RunDismApi(Function(session As DismSession) DismApi.GetFeatureInfo(session, FeatureName))
                AddItemDetail("DisplayName", featInfo.DisplayName)
                AddItemDetail("Description", featInfo.Description)
                AddItemDetail("FeatureState", featInfo.FeatureState)
                AddItemDetail("RestartRequired", featInfo.RestartRequired)
                ReportLogActivity(CrLf & CrLf &
                                  LogText("Feature.Name") & featInfo.FeatureName & CrLf &
                                  LogText("Feature.Description") & featInfo.Description & CrLf)
            Catch ex As Exception
                ' The legacy code stopped the whole operation here. The feature is processed anyway, and DISM reports any problem
                DynaLog.LogMessage("Could not get feature information. Error message: " & ex.Message)
            End Try
        End Sub

        ''' <summary>
        ''' Updates the project after the image has been serviced
        ''' </summary>
        Public Overrides Function OnCompletedAsync(Result As ImageOperationResult, Host As IImageOperationCompletionHost) As Task
            UpdateServicedProject(Host, 2, True)
            Return CompletedTask()
        End Function

        ''' <summary>
        ''' Explains that no item could be processed
        ''' </summary>
        Public Overrides Function ExplainFailure(ErrorCode As String, Host As IImageOperationCompletionHost) As String
            Return LogText("No.Features.Have.Been.Disabled.Successfully.Try.Looking")
        End Function

    End Class

End Namespace
