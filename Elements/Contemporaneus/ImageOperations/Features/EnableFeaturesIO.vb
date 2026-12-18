Imports System.Threading.Tasks
Imports System.IO
Imports Microsoft.Dism
Imports Microsoft.VisualBasic.ControlChars

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Enables features in the image being serviced (operation 30)
    ''' </summary>
    ''' <remarks>
    ''' Saving changes afterwards is a separate step (8) that the caller queues in the task list. Uses the common options
    ''' DismProgram, BaseArgs, TargetImage, OnlineMgmt and MountString. Cancellation is checked before each feature.
    ''' </remarks>
    Public Class EnableFeaturesIO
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
        ''' The features to enable (List(Of String))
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
        ''' Whether to use a feature source (Boolean)
        ''' </summary>
        Public Const OptionUseSource As String = "UseSource"
        ''' <summary>
        ''' The feature source (String)
        ''' </summary>
        Public Const OptionSource As String = "Source"
        ''' <summary>
        ''' Whether to pass the source only to the features that need it (Boolean)
        ''' </summary>
        Public Const OptionOnlyUseSourceWhenNeeded As String = "OnlyUseSourceWhenNeeded"
        ''' <summary>
        ''' The features that need a source to be enabled (List(Of String))
        ''' </summary>
        Public Const OptionFeaturesRequiringSource As String = "FeaturesRequiringSource"
        ''' <summary>
        ''' Whether to enable all parent features (Boolean)
        ''' </summary>
        Public Const OptionEnableAllParents As String = "EnableAllParents"
        ''' <summary>
        ''' Whether to contact Windows Update when servicing the active installation (Boolean)
        ''' </summary>
        Public Const OptionContactWindowsUpdate As String = "ContactWindowsUpdate"
        ''' <summary>
        ''' Whether the caller has queued a step that saves changes to the image afterwards. Only used for logging (Boolean)
        ''' </summary>
        Public Const OptionCommit As String = "Commit"

        Public Overrides ReadOnly Property WritesOwnErrorLevel As Boolean
            Get
                ' The error level of each feature is written as it is enabled
                Return True
            End Get
        End Property

        Public Overrides Function RunOperation() As ImageOperationResult
            Dim featureNames As List(Of String) = GetOption(Of List(Of String))(OptionFeatureNames, New List(Of String))
            Dim useParentPackage As Boolean = GetOption(Of Boolean)(OptionUseParentPackage)
            Dim parentPackageName As String = GetOption(Of String)(OptionParentPackageName, "")
            Dim useSource As Boolean = GetOption(Of Boolean)(OptionUseSource)
            Dim source As String = GetOption(Of String)(OptionSource, "")
            Dim onlyUseSourceWhenNeeded As Boolean = GetOption(Of Boolean)(OptionOnlyUseSourceWhenNeeded)
            Dim featuresRequiringSource As List(Of String) = GetOption(Of List(Of String))(OptionFeaturesRequiringSource, New List(Of String))
            Dim enableAllParents As Boolean = GetOption(Of Boolean)(OptionEnableAllParents)
            Dim contactWindowsUpdate As Boolean = GetOption(Of Boolean)(OptionContactWindowsUpdate)
            Dim commit As Boolean = GetOption(Of Boolean)(OptionCommit)
            Dim onlineMgmt As Boolean = GetOption(Of Boolean)(CommonOptionKeys.OnlineMgmt)

            DynaLog.LogMessage("Preparing to enable features...")
            DynaLog.LogMessage("- Will a parent package name be used? " & If(useParentPackage, "Yes", "No"))
            DynaLog.LogMessage("- Parent package name: " & Quote & parentPackageName & Quote)
            DynaLog.LogMessage("- Has a source been specified? " & If(useSource, "Yes", "No"))
            DynaLog.LogMessage("- Feature source: " & Quote & source & Quote)
            DynaLog.LogMessage("- Will all parent features be enabled? " & If(enableAllParents, "Yes", "No"))
            DynaLog.LogMessage("- Contact Windows Update for feature enablement (only for active installations)? " & If(contactWindowsUpdate, "Yes", "No"))
            DynaLog.LogMessage("- Save changes to the Windows image after finishing? " & If(commit, "Yes", "No"))
            ReportLogAllTasks(UiText("Progress.EnableFeatures", "EnablingFeatures.Button"))
            ReportLogCurrTask(UiText("Progress.EnableFeatures", "PrepareEnable.Button"))
            ReportLogActivity(CrLf & LogText("Enabling.Features") & CrLf &
                              LogText("Options") & CrLf)
            ReportLogActivity(If(useParentPackage, LogText("Use.Parent.Package.To.Enable.Features.Yes"), LogText("Use.Parent.Package.To.Enable.Features.No")))
            If parentPackageName = "" Then
                ReportLogActivity(CrLf & LogText("Parent.Package.Name.Not.Specified"))
            Else
                ReportLogActivity(CrLf & LogText("Parent.Package.Name") & Quote & parentPackageName & Quote)
            End If
            ReportLogActivity(CrLf & If(useSource, LogText("Use.Feature.Source.Yes"), LogText("Use.Feature.Source.No")))
            If source = "" Then
                ReportLogActivity(CrLf & LogText("Feature.Source.Not.Specified"))
            Else
                ReportLogActivity(CrLf & LogText("Feature.Source") & Quote & source & Quote)
            End If
            ReportLogActivity(CrLf & If(enableAllParents, LogText("Enable.All.Parent.Features.Yes"), LogText("Enable.All.Parent.Features.No")))
            DynaLog.LogMessage("Boot mode of the host system: " & SystemInformation.BootMode)
            If contactWindowsUpdate And onlineMgmt And SystemInformation.BootMode <> BootMode.FailSafe Then
                DynaLog.LogMessage("Host system is booted to normal mode or Safe Mode with networking.")
                ReportLogActivity(CrLf & LogText("Contact.Windows.Update.Yes"))
            ElseIf contactWindowsUpdate And onlineMgmt And SystemInformation.BootMode = BootMode.FailSafe Then
                DynaLog.LogMessage("Host system is booted to Safe Mode.")
                ReportLogActivity(CrLf & LogText("Contact.Windows.Update.No.The.System.Is.In"))
            ElseIf contactWindowsUpdate And Not onlineMgmt Then
                DynaLog.LogMessage("The active installation is not being managed.")
                ReportLogActivity(CrLf & LogText("Contact.Windows.Update.No.This.Is.Not.An"))
            Else
                ReportLogActivity(CrLf & LogText("Contact.Windows.Update.No"))
            End If
            ReportLogActivity(CrLf & If(commit, LogText("Commit.Image.After.Enabling.Features.Yes"), LogText("Commit.Image.After.Enabling.Features.No")))
            ReportLogActivity(CrLf & CrLf & LogText("Enumerating.Features.To.Enable"))
            ReportLogActivity(CrLf & LogText("Total.Number.Of.Features.To.Enable") & featureNames.Count)
            ReportLogCurrTask(UiText("Progress.EnableFeatures", "EnablingFeatures.Item"))

            Dim result As ImageOperationResult = ImageOperationResult.Succeeded()
            Dim lastFailureCode As Integer = 0
            Dim dismProgram As String = GetOption(Of String)(CommonOptionKeys.DismProgram, "")
            For idx As Integer = 0 To featureNames.Count - 1
                ThrowIfCancelled()
                Dim featureName As String = CleanFeatureName(featureNames(idx))
                ReportLogCurrTask(UiTextFormat("Progress.EnableFeatures", "EnablingFeature.Item", idx + 1, featureNames.Count))
                ReportLogActivity(CrLf & LogText("Feature") & (idx + 1) & LogText("Of.Word") & featureNames.Count)
                ReportItemStarted(idx + 1, featureNames.Count)
                ShowFeatureInformation(featureName)

                CommandArgs = GetOption(Of String)(CommonOptionKeys.BaseArgs, "") &
                              If(onlineMgmt, " /online", " /image=" & GetOption(Of String)(CommonOptionKeys.TargetImage, "")) &
                              RestartSwitch & " /enable-feature /featurename=" & featureName
                If useParentPackage And parentPackageName <> "" Then CommandArgs &= " /packagename=" & parentPackageName
                If useSource And source <> "" Then
                    ' The source may only be needed by features whose payload has been removed
                    If onlyUseSourceWhenNeeded AndAlso Not featuresRequiringSource.Any(Function(feature) feature.Equals(featureName, StringComparison.OrdinalIgnoreCase)) Then
                        ReportLogActivity(CrLf & LogText("Feature.Source.Not.Needed") & CrLf)
                    Else
                        ' Like image captures, feature enablements fail if the source is the root of a volume and is quoted
                        Dim sourceIsRooted As Boolean = Path.GetPathRoot(source) = source
                        CommandArgs &= " /source=" & If(sourceIsRooted, source, Quote & source & Quote)
                    End If
                End If
                If enableAllParents Then CommandArgs &= " /all"
                If Not contactWindowsUpdate And onlineMgmt Then CommandArgs &= " /limitaccess"

                Dim exitCode As Integer = RunProcess(dismProgram, CommandArgs)
                If Not RecordItemExitCode(exitCode, result, lastFailureCode, featureName) Then Return result
            Next

            Return FinishItemResult(result, lastFailureCode, "Gathering.Error.Level.For.Selected.Features", "Feature.No", "Some.Features.Require.A.System.Restart.To.Be")
        End Function

        ''' <summary>
        ''' Removes the decoration that list view items add to feature names
        ''' </summary>
        Private Shared Function CleanFeatureName(FeatureName As String) As String
            Return FeatureName.Replace("ListViewItem: ", "").Replace("{", "").Replace("}", "").Trim()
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
            Return LogText("No.Features.Have.Been.Enabled.Successfully.Try.Looking")
        End Function

    End Class

End Namespace
