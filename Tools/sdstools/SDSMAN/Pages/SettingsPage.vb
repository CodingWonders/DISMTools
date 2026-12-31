Imports Newtonsoft.Json.Linq
Imports SdsManager.Api.Models
Imports SdsManager.Controls
Imports System.ComponentModel

Namespace Pages

    ''' <summary>
    ''' Server policy settings on tabs like the WDS server properties, the server wide client
    ''' unattend per architecture, and the server options (SettingsPage.ServerOptions.vb).
    ''' Readers see the values read only.
    ''' </summary>
    Public Class SettingsPage

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("SettingsPage")

        ' The settings as loaded: saving starts from them so fields this page does not show are kept.
        Private m_current As JObject

        Public Sub New(context As PageContext)
            MyBase.New(context)
            InitializeComponent()
            LocalizeControls()
            cboArchitecture.Items.AddRange(SdsEnums.Architectures)
            cboArchitecture.SelectedItem = "amd64"
            tsActions.SetGlyph(btnSave, "save_glyph")
            tsActions.SetGlyph(btnReload, "cancel_glyph")
            tsActions.SetShortcut(btnSave, Keys.Control Or Keys.S)

            SetupActions({btnSave, btnReload})
            btnEditUnattend.Visible = IsAdmin
            btnRemoveUnattend.Visible = IsAdmin
            btnRemoveUnattend.Left = btnEditUnattend.Right + WindowHelper.ScaleLogical(6)
            IsInitialized = True
            AddDropTargets()
        End Sub

        ''' <summary>A client unattend and a boot image can be dropped on their tabs. Unlike a chosen file, a dropped one is confirmed.</summary>
        Private Sub AddDropTargets()
            If Not IsAdmin Then Exit Sub
            Dim unattendTarget As New FileDropTarget(tpUnattend, {".xml"},
                Sub(file As String, location As Point)
                    Dim architecture As String = CStr(cboArchitecture.SelectedItem)
                    If Confirm(Loc("tpUnattend.Text"), Loc.Format("UseAsClientUnattend.Message", IO.Path.GetFileName(file), architecture)) Then RunAction(Function() SetClientUnattendAsync(architecture, file))
                End Sub)
            Dim bootTarget As New FileDropTarget(tpServerOptions, {".wim"}, Sub(file As String, location As Point) RunAction(Function() ReplaceBootImageAsync(file)),
                                                 Function() btnReplaceBootImage.CanFocus)
        End Sub

        Protected Overrides Async Function LoadAsync() As Task
            m_current = Await Api.GetSettingsAsync()
            ShowSettings(m_current)
            Await ShowUnattendStateAsync()
            Await LoadServerOptionsAsync()
            Await ShowWebConsoleStateAsync(False)
        End Function

        Private Function Value(name As String) As Object
            Dim token As JToken = m_current(name)
            If token Is Nothing OrElse token.Type = JTokenType.Null Then Return Nothing
            Return DirectCast(token, JValue).Value
        End Function

        Private Sub ShowSettings(s As JObject)
            Dim locked As Boolean = Not IsAdmin
            fieldsClientResponse.SetFields(Lock(locked,
                FieldSpec.Choice("responsePolicy", Loc("ResponsePolicy.Label"), Ui.DescribeValues("ResponsePolicy", SdsEnums.ResponsePolicies), Value("responsePolicy")),
                FieldSpec.Check("requireApprovalForUnknown", Loc("RequireApprovalUnknownClients.Label"), CBool(If(Value("requireApprovalForUnknown"), False))),
                FieldSpec.Number("pendingPollIntervalSeconds", Loc("PendingPollIntervalS.Label"), Value("pendingPollIntervalSeconds")),
                FieldSpec.Number("pendingMaxRetries", Loc("PendingMaxRetries.Label"), Value("pendingMaxRetries")),
                FieldSpec.Number("pendingRecordRetentionDays", Loc("KeepDecidedRecordsDays.Label"), Value("pendingRecordRetentionDays")),
                FieldSpec.Text("pendingMessage", Loc("PendingMessage.Label"), Value("pendingMessage"), wide:=True)))

            fieldsNaming.SetFields(Lock(locked,
                FieldSpec.Text("namingPolicy", Loc("NamingPolicyFirstLastUsername.Message"), Value("namingPolicy")),
                FieldSpec.Choice("accountLocation", Loc("ComputerAccountLocation.Label"), Ui.DescribeValues("AccountLocation", SdsEnums.AccountLocations), Value("accountLocation")),
                FieldSpec.Text("domain", Loc("Domain.Label"), Value("domain")),
                FieldSpec.Text("organizationalUnit", Loc("OUSpecific.Label"), Value("organizationalUnit")),
                FieldSpec.Check("joinDomain", Loc("JoinClientsDomain.Label"), CBool(If(Value("joinDomain"), False))),
                FieldSpec.Choice("defaultJoinRights", Loc("DefaultJoinRights.Label"), Ui.DescribeValues("JoinRights", SdsEnums.JoinRights), Value("defaultJoinRights")),
                FieldSpec.Text("defaultJoinUser", Loc("DefaultJoinUser.Label"), Value("defaultJoinUser")),
                FieldSpec.Text("defaultBootProgram", Loc("DefaultBootProgram.Label"), Value("defaultBootProgram"))))

            fieldsLogging.SetFields(Lock(locked,
                FieldSpec.Check("clientLoggingEnabled", Loc("ClientLoggingEnabled.Label"), CBool(If(Value("clientLoggingEnabled"), False))),
                FieldSpec.Choice("clientLoggingLevel", Loc("Level.Label"), Ui.DescribeValues("LogLevel", SdsEnums.ClientLogLevels), Value("clientLoggingLevel")),
                FieldSpec.Number("clientLogRetentionDays", Loc("RetentionDays.Label"), Value("clientLogRetentionDays"))))

            fieldsMulticast.SetFields(Lock(locked,
                FieldSpec.Text("multicastAddressStart", Loc("FirstAddress.Label"), Value("multicastAddressStart")),
                FieldSpec.Text("multicastAddressEnd", Loc("LastAddress.Label"), Value("multicastAddressEnd")),
                FieldSpec.Number("multicastPortStart", Loc("FirstUDPPort.Label"), Value("multicastPortStart")),
                FieldSpec.Number("multicastPortEnd", Loc("LastUDPPort.Label"), Value("multicastPortEnd")),
                FieldSpec.Choice("multicastTransferMode", Loc("TransferMode.Label"), Ui.DescribeValues("TransferMode", SdsEnums.MulticastTransferModes), Value("multicastTransferMode")),
                FieldSpec.Number("multicastSlowClientThresholdKbps", Loc("SlowClientThresholdKBps0.Message"), Value("multicastSlowClientThresholdKbps")),
                FieldSpec.Number("multicastMaxRateKbps", Loc("FastestStreamRateKBps0.Message"), Value("multicastMaxRateKbps")),
                FieldSpec.Number("multicastTimeToLive", Loc("TimeLive1LocalSubnet.Message"), Value("multicastTimeToLive")),
                FieldSpec.Check("multicastFallbackToUnicast", Loc("FallBackUnicast.Label"), CBool(If(Value("multicastFallbackToUnicast"), False)))))

            If Value("webConsoleEnabled") IsNot Nothing Then
                fieldsWebConsole.SetFields(Lock(locked,
                    FieldSpec.Check("webConsoleEnabled", Loc("WebConsoleEnabled.Label"), CBool(Value("webConsoleEnabled")))))
            ElseIf tabSettings.TabPages.Contains(tpWebConsole) Then
                ' An older server, which cannot turn it off
                tabSettings.TabPages.Remove(tpWebConsole)
            End If

            FitWidth()
        End Sub

        Private Shared Function Lock(locked As Boolean, ParamArray specs As FieldSpec()) As FieldSpec()
            For Each spec As FieldSpec In specs
                spec.ReadOnly = locked
            Next
            Return specs
        End Function

        ''' <summary>Each tab's fields take the tab width and the height they need; the tab scrolls when they do not fit.</summary>
        Private Sub FitWidth()
            If Not IsInitialized Then Exit Sub
            For Each pair As Tuple(Of ThemedTabPage, FieldsPanel) In {Tuple.Create(tpClientResponse, fieldsClientResponse), Tuple.Create(tpNaming, fieldsNaming),
                              Tuple.Create(tpLogging, fieldsLogging), Tuple.Create(tpMulticast, fieldsMulticast)}
                Dim page As TabPage = pair.Item1
                Dim width As Integer = Math.Max(WindowHelper.ScaleLogical(400), page.ClientSize.Width - page.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth)
                page.AutoScrollPosition = Point.Empty
                pair.Item2.Location = New Point(page.Padding.Left, page.Padding.Top)
                pair.Item2.FitTo(width)
            Next
            FitWebConsole()
            FitServerOptions()
        End Sub

        Private Sub tabPage_Resize(sender As Object, e As EventArgs) Handles tpClientResponse.Resize, tpNaming.Resize, tpLogging.Resize, tpMulticast.Resize, tpWebConsole.Resize, tpServerOptions.Resize
            FitWidth()
        End Sub

        Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
            RunAction(AddressOf SaveAsync)
        End Sub

        Private Sub btnReload_Click(sender As Object, e As EventArgs) Handles btnReload.Click
            RunAction(AddressOf LoadAsync)
        End Sub

        Private Sub btnEditUnattend_Click(sender As Object, e As EventArgs) Handles btnEditUnattend.Click
            Dim architecture As String = CStr(cboArchitecture.SelectedItem)
            RunAction(Function() SelectClientUnattendAsync(architecture))
        End Sub

        Private Sub btnRemoveUnattend_Click(sender As Object, e As EventArgs) Handles btnRemoveUnattend.Click
            Dim architecture As String = CStr(cboArchitecture.SelectedItem)
            If Confirm(Loc("tpUnattend.Text"), Loc.Format("RemoveClientUnattend.Question", architecture)) Then RunAction(Function() RemoveClientUnattendAsync(architecture))
        End Sub

        Private Async Function RemoveClientUnattendAsync(architecture As String) As Task
            Await Api.SetServerClientUnattendAsync(architecture, Nothing)
            Await ShowUnattendStateAsync()
            Notify(Loc.Format("ClientUnattendRemoved.Message", architecture))
        End Function

        Private Async Sub cboArchitecture_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboArchitecture.SelectedIndexChanged
            ' The first load comes with the rest of the page.
            If Not IsInitialized OrElse m_current Is Nothing Then Exit Sub
            lblUnattendState.Text = String.Empty
            btnRemoveUnattend.Enabled = False
            Await Attempt(AddressOf ShowUnattendStateAsync, True)
        End Sub

        ''' <summary>Says whether the server has a client unattend for the chosen architecture, without showing its content.</summary>
        Private Async Function ShowUnattendStateAsync() As Task
            Dim architecture As String = CStr(cboArchitecture.SelectedItem)
            Dim xml As String = Await Api.GetServerClientUnattendAsync(architecture)
            ' Another architecture was chosen meanwhile
            If architecture <> CStr(cboArchitecture.SelectedItem) Then Return
            btnRemoveUnattend.Enabled = Not String.IsNullOrEmpty(xml)
            lblUnattendState.Text = If(String.IsNullOrEmpty(xml), Loc("NoClientUnattendArchitecture.Message"), Loc("ServerHasClientUnattend.Message"))
        End Function

        ''' <summary>Uploads an XML file chosen on this computer as the client unattend of <paramref name="architecture"/>.</summary>
        Private Async Function SelectClientUnattendAsync(architecture As String) As Task
            Dim fileName As String
            Using picker As New OpenFileDialog With {
                .Title = Loc.Format("SelectClientUnattendFile.Message", architecture),
                .Filter = Loc("UnattendFilesXmlXmlAll.Message")}
                If picker.ShowDialog(OwnerWindow) <> DialogResult.OK Then Return
                fileName = picker.FileName
            End Using
            Await SetClientUnattendAsync(architecture, fileName)
        End Function

        Private Async Function SetClientUnattendAsync(architecture As String, fileName As String) As Task
            Dim xml As String = IO.File.ReadAllText(fileName)
            Try
                System.Xml.Linq.XDocument.Parse(xml)
            Catch ex As System.Xml.XmlException
                ShowStatus(Loc.Format("NotValidXMLFile.Message", IO.Path.GetFileName(fileName), ex.Message), Ui.Bad)
                Return
            End Try
            Await Api.SetServerClientUnattendAsync(architecture, xml)
            Await ShowUnattendStateAsync()
            Notify(Loc.Format("ClientUnattendSet.Message", architecture, IO.Path.GetFileName(fileName)))
        End Function

        Private Async Function SaveAsync() As Task
            If m_current Is Nothing Then Return
            Dim merged As JObject = DirectCast(m_current.DeepClone(), JObject)
            For Each panel As FieldsPanel In {fieldsClientResponse, fieldsNaming, fieldsLogging, fieldsMulticast, fieldsWebConsole}
                For Each p As JProperty In panel.ToJObject().Properties()
                    merged(p.Name) = p.Value
                Next
            Next
            Dim wasEnabled As Object = Value("webConsoleEnabled")
            m_current = Await Api.SaveSettingsAsync(merged)
            ShowSettings(m_current)
            Dim isEnabled As Object = Value("webConsoleEnabled")
            If isEnabled IsNot Nothing AndAlso Not isEnabled.Equals(wasEnabled) Then
                Dim problem As String = Await ApplyWebConsoleAsync(CBool(isEnabled))
                If problem IsNot Nothing Then
                    ShowStatus(Loc.Format(If(CBool(isEnabled), "WebConsoleNotStarted.Message", "WebConsoleNotEnded.Message"), problem), Ui.Warn)
                    Await ShowWebConsoleStateAsync(False)
                    Return
                End If
            End If
            Notify(Loc("SettingsSaved.Message"))
            Await ShowWebConsoleStateAsync(isEnabled IsNot Nothing AndAlso Not isEnabled.Equals(wasEnabled))
        End Function

#Region "Web console"

        ''' <summary>Port of the web console (Urls in its appsettings.json).</summary>
        Private Const WebConsolePort As Integer = 8351

        ''' <summary>The address of the web console. It goes to HTTPS by itself when it has a certificate.</summary>
        Private Function WebConsoleAddress() As String
            Return New UriBuilder("http", Context.ServerHost, WebConsolePort).Uri.GetLeftPart(UriPartial.Authority)
        End Function

        ''' <summary>Wraps the texts to the width of the tab.</summary>
        Private Sub FitWebConsole()
            Dim width As Integer = Math.Max(WindowHelper.ScaleLogical(400), tpWebConsole.ClientSize.Width - tpWebConsole.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth)
            For Each lbl As Label In {lblWebConsoleHeading, lblWebConsoleInfo, lblWebConsoleState, lblWebConsoleNote}
                lbl.MaximumSize = New Size(Math.Min(width, WindowHelper.ScaleLogical(760)), 0)
            Next
            fieldsWebConsole.FitTo(width)
        End Sub

        ''' <summary>Says whether the web console is turned on, and whether it answers at its address.</summary>
        ''' <param name="starting">It was just turned on: give it some seconds to start.</param>
        Private Async Function ShowWebConsoleStateAsync(starting As Boolean) As Task
            Dim enabled As Object = Value("webConsoleEnabled")
            If enabled Is Nothing Then Return
            lnkWebConsole.Text = WebConsoleAddress()
            lnkWebConsole.Visible = CBool(enabled)
            If Not CBool(enabled) Then
                SetWebConsoleState("WebConsoleOff.Label", Ui.Muted)
                Return
            End If
            SetWebConsoleState("WebConsoleChecking.Label", Ui.Muted)
            Dim answers As Boolean = Await WebConsoleAnswersAsync(Context.ServerHost, If(starting, 10, 1))
            If IsDisposed Then Return
            If answers Then
                SetWebConsoleState("WebConsoleOn.Label", Ui.Good)
            Else
                SetWebConsoleState("WebConsoleNoAnswer.Message", Ui.Warn)
            End If
        End Function

        Private Sub SetWebConsoleState(key As String, color As Color)
            lblWebConsoleState.Text = "●  " & Loc(key)
            lblWebConsoleState.ForeColor = color
        End Sub

        Private Shared Async Function WebConsoleAnswersAsync(host As String, tries As Integer) As Task(Of Boolean)
            For attempt As Integer = 1 To tries
                Using client As New Net.Sockets.TcpClient()
                    Dim connecting As Task = client.ConnectAsync(host, WebConsolePort)
                    ' Reads the error of a connection that fails after the wait, too.
                    Dim outcome As Task(Of Boolean) = connecting.ContinueWith(Function(t As Task) t.Exception Is Nothing AndAlso Not t.IsCanceled)
                    If Await Task.WhenAny(outcome, Task.Delay(2000)) Is outcome AndAlso outcome.Result Then Return True
                End Using
                If attempt < tries Then Await Task.Delay(500)
            Next
            Return False
        End Function

        Private Sub lnkWebConsole_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkWebConsole.LinkClicked
            Try
                Using Process.Start(New ProcessStartInfo(WebConsoleAddress()) With {.UseShellExecute = True})
                End Using
            Catch ex As Win32Exception
                ShowStatus(ex.Message, Ui.Bad)
            End Try
        End Sub

#End Region

        ''' <summary>
        ''' Starts or ends the web console program when the server is this computer. Elsewhere, a running web console
        ''' follows the setting by itself.
        ''' </summary>
        Private Async Function ApplyWebConsoleAsync(enabled As Boolean) As Task(Of String)
            If Not Await Services.ServerHost.IsThisMachineAsync(Context.ServerHost) Then Return Nothing
            Return Await Task.Run(Function() As String
                                      Dim server As Services.LocalServer = Services.LocalServer.Find()
                                      Return If(server Is Nothing, Nothing, server.ApplyWebConsoleSetting(enabled))
                                  End Function)
        End Function

        ''' <summary>Shows the texts of the designer in the language of the program (see the [SettingsPage] section of the language files).</summary>
        Private Sub LocalizeControls()
            lblSettingsActions.Text = Loc("lblSettingsActions.Text")
            btnSave.Text = Loc("btnSave.Text")
            btnReload.Text = Loc("btnReload.Text")
            tpClientResponse.Text = Loc("tpClientResponse.Text")
            tpNaming.Text = Loc("tpNaming.Text")
            tpLogging.Text = Loc("tpLogging.Text")
            tpMulticast.Text = Loc("tpMulticast.Text")
            tpWebConsole.Text = Loc("tpWebConsole.Text")
            lblWebConsoleHeading.Text = Loc("lblWebConsoleHeading.Text")
            lblWebConsoleInfo.Text = Loc("lblWebConsoleInfo.Text")
            lblWebConsoleNote.Text = Loc("lblWebConsoleNote.Text")
            tpUnattend.Text = Loc("tpUnattend.Text")
            btnEditUnattend.Text = Loc("btnEditUnattend.Text")
            btnRemoveUnattend.Text = Loc("btnRemoveUnattend.Text")
            lblArchitecture.Text = Loc("lblArchitecture.Text")
            lblUnattendHint.Text = Loc("lblUnattendHint.Text")
            tpServerOptions.Text = Loc("tpServerOptions.Text")
            lblStagingHeading.Text = Loc("lblStagingHeading.Text")
            lblStagingInfo.Text = Loc("lblStagingInfo.Text")
            btnCleanStaging.Text = Loc("btnCleanStaging.Text")
            lblBootHeading.Text = Loc("lblBootHeading.Text")
            lblBootInfo.Text = Loc("lblBootInfo.Text")
            btnReplaceBootImage.Text = Loc("btnReplaceBootImage.Text")
            btnCreateBootImage.Text = Loc("btnCreateBootImage.Text")
            lblRootHeading.Text = Loc("lblRootHeading.Text")
            lblRootInfo.Text = Loc("lblRootInfo.Text")
            btnMoveRoot.Text = Loc("btnMoveRoot.Text")
            lblGroupsHeading.Text = Loc("lblGroupsHeading.Text")
            lblGroupsInfo.Text = Loc("lblGroupsInfo.Text")
            lblAdministrators.Text = Loc("lblAdministrators.Text")
            lblOperators.Text = Loc("lblOperators.Text")
            colAdministratorName.Text = Loc("colAdministratorName.Text")
            colAdministratorKind.Text = Loc("colAdministratorKind.Text")
            colOperatorName.Text = Loc("colOperatorName.Text")
            colOperatorKind.Text = Loc("colOperatorKind.Text")
            btnAddAdministrator.Text = Loc("btnAddAdministrator.Text")
            btnRemoveAdministrator.Text = Loc("btnRemoveAdministrator.Text")
            btnAddOperator.Text = Loc("btnAddOperator.Text")
            btnRemoveOperator.Text = Loc("btnRemoveOperator.Text")
            lblServerOptionsState.Text = Loc("lblServerOptionsState.Text")
            Ui.FitActions(tsActions)
        End Sub

    End Class

End Namespace
