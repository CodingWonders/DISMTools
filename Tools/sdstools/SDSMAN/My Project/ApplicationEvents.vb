Imports System.Collections.ObjectModel
Imports System.ComponentModel
Imports System.Net
Imports System.Text
Imports Microsoft.VisualBasic.ApplicationServices
Imports SdsManager.Dialogs
Imports SdsManager.Services

Namespace My

    ' Application events of SDS Manager.
    Partial Friend Class MyApplication

        ''' <summary>Command line switch that shows the server preparation wizard instead of the main window.</summary>
        Private Const PrepareServerSwitch As String = "preparesrv"

        ''' <summary>
        ''' Command line switch that works with the SDS server of this computer: starts what is not running and signs in to it over HTTPS,
        ''' or offers the server preparation wizard when SDS is not set up here. DISMTools uses it.
        ''' </summary>
        Private Const LocalServerSwitch As String = "localserver"

        ''' <summary>
        ''' Command line switch that offers to update the SDS components of this computer, and ends without a window when there
        ''' is nothing to update. DISMTools uses it the first time a new build runs.
        ''' </summary>
        Private Const UpdateServerSwitch As String = "updateserver"

        ''' <summary>
        ''' Command line switch with the folder of the SDS packages (SdsServer-*.zip), for the wizard:
        ''' /sdssource:"C:\path" or /sdssource "C:\path". DISMTools passes the folder it ships.
        ''' </summary>
        Private Const SourceSwitch As String = "sdssource"

        ''' <summary>
        ''' The splash screen is shown here, before Startup. With the switches that ask something first it would cover the UAC prompt,
        ''' the questions and the wizard, so it is turned off with the /nosplash switch of the application framework.
        ''' </summary>
        Protected Overrides Function OnInitialize(commandLineArgs As ReadOnlyCollection(Of String)) As Boolean
            ' For every connection of the program: the SDS servers and the downloads
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12
            ' Before the splash screen, which already shows text
            LocalizationService.Initialize()
            If Not {PrepareServerSwitch, LocalServerSwitch, UpdateServerSwitch}.Any(Function(name As String) HasSwitch(commandLineArgs, name)) Then Return MyBase.OnInitialize(commandLineArgs)

            Dim arguments As New List(Of String)(commandLineArgs)
            arguments.Add("/nosplash")
            Return MyBase.OnInitialize(arguments.AsReadOnly())
        End Function

        ''' <summary>
        ''' With /preparesrv, SDS Manager shows only <see cref="ServerPrepWizard"/>. The main window
        ''' opens afterwards only when the user asks for it on the last page. /localserver gets here too when SDS
        ''' is not set up on this computer and the user wants to set it up.
        ''' </summary>
        Private Sub MyApplication_Startup(sender As Object, e As StartupEventArgs) Handles Me.Startup
            Dim source As String = ResolveFolder(GetSwitchValue(e.CommandLine, SourceSwitch))
            If HasSwitch(e.CommandLine, UpdateServerSwitch) Then
                e.Cancel = True
                ThemeHelper.ApplyColorMode(LogonPreferences.Load().ColorMode)
                Dim installed As LocalServer = LocalServer.Find()
                If installed IsNot Nothing Then OfferUpdates(installed, source, UpdateServerSwitch)
                Exit Sub
            End If
            If Not HasSwitch(e.CommandLine, PrepareServerSwitch) Then
                If Not HasSwitch(e.CommandLine, LocalServerSwitch) OrElse Not OpenLocalServer(e, source) Then Exit Sub
            End If

            ' Services, shares and firewall rules all need an elevated token: ask for it once, here.
            ' The elevated copy starts in System32, so the source folder is passed on as a full path.
            If ServerHost.GetWindowsAdminState() <> WindowsAdminState.Elevated Then
                ' When the UAC prompt is declined there is nothing to do.
                StartElevated(ArgumentsWithSource(PrepareServerSwitch, source))
                e.Cancel = True
                Exit Sub
            End If

            ThemeHelper.ApplyColorMode(LogonPreferences.Load().ColorMode)
            Dim openManager As Boolean
            Dim migrateWds As Boolean
            Using wizard As New ServerPrepWizard()
                wizard.PackageFolder = source
                wizard.ShowDialog()
                openManager = wizard.OpenManagerRequested
                migrateWds = wizard.MigrateWdsRequested
            End Using
            If Not openManager Then
                e.Cancel = True
                Exit Sub
            End If

            ' The server was just set up here: sign in to it right away (and migrate from WDS when asked).
            ' This is the default instance OnCreateMainForm shows next.
            Global.SdsManager.MainForm.StartupSignInToLocalServer = True
            Global.SdsManager.MainForm.StartupMigrateFromWds = migrateWds
        End Sub

        ''' <summary>
        ''' /localserver: finds the SDS server of this computer. When there is one, the main window starts it if needed and
        ''' signs in to it. When there is none, asks whether to set it up.
        ''' </summary>
        ''' <returns>True to continue with the server preparation wizard.</returns>
        Private Function OpenLocalServer(e As StartupEventArgs, source As String) As Boolean
            Const Title As String = "System Deployment Services"
            ThemeHelper.ApplyColorMode(LogonPreferences.Load().ColorMode)

            Global.SdsManager.MainForm.StartupRequireHttps = True
            Dim server As LocalServer = LocalServer.Find()
            If server Is Nothing Then
                ' The wizard asks whether to use HTTPS: the sign-in after it goes by the answer.
                Global.SdsManager.MainForm.StartupRequireHttps = False
                Select Case ThemedMessageBox.Show(LocalizationService.ForSection("MyApplication")("SDSNotSetUpComputer.Question"), Title, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question)
                    Case DialogResult.Yes
                        Return True
                    Case DialogResult.No
                        ' The main window opens, to sign in to another server.
                    Case Else
                        e.Cancel = True
                End Select
                Return False
            End If

            If OfferUpdates(server, source, LocalServerSwitch) Then
                e.Cancel = True
                Return False
            End If

            If server.HasStoppedPrograms AndAlso (server.IsSelfContained OrElse DotNetRuntimeDialog.EnsureInstalled(Nothing)) Then
                If ServerHost.GetWindowsAdminState() = WindowsAdminState.Elevated Then
                    Global.SdsManager.MainForm.StartupLocalServer = server
                    Global.SdsManager.MainForm.StartupSignInToLocalServer = True
                    Return False
                End If
                ' Services need an elevated token to start. The elevated copy finds the server again.
                If StartElevated(ArgumentsWithSource(LocalServerSwitch, source)) Then
                    e.Cancel = True
                    Return False
                End If
            End If
            ' Nothing to start, or the user did not want to: sign in when the server runs, or leave the sign-in screen.
            Global.SdsManager.MainForm.StartupSignInToLocalServer = server.IsServerRunning
            Return False
        End Function

        ''' <summary>
        ''' Shows <see cref="ServerUpdateDialog"/> when the packages have newer versions of what server has.
        ''' </summary>
        ''' <returns>True when an elevated copy, started with switchName, takes over.</returns>
        Private Shared Function OfferUpdates(server As LocalServer, source As String, switchName As String) As Boolean
            Dim packageFolder As String = If(String.IsNullOrEmpty(source), ServerPreparer.FindPackageFolder(), source)
            Dim updates As List(Of ComponentUpdate) = ServerUpdater.FindUpdates(server, packageFolder)
            If updates.Count = 0 Then Return False
            ' Services and their files need an elevated token. When the UAC prompt is declined, SDS stays as it is.
            If ServerHost.GetWindowsAdminState() <> WindowsAdminState.Elevated Then Return StartElevated(ArgumentsWithSource(switchName, source))
            Using dialog As New ServerUpdateDialog(server, packageFolder, updates)
                dialog.ShowDialog()
            End Using
            Return False
        End Function

        ''' <summary>A switch, with the package folder when there is one: an elevated copy starts in System32.</summary>
        Private Shared Function ArgumentsWithSource(switchName As String, source As String) As String
            Return "/" & switchName & If(String.IsNullOrEmpty(source), "", " " & QuoteArgument("/" & SourceSwitch & ":" & source))
        End Function

        ''' <summary>Starts SDS Manager again as administrator, in the same language. False when the UAC prompt was declined.</summary>
        Private Shared Function StartElevated(arguments As String) As Boolean
            Try
                Process.Start(New ProcessStartInfo(System.Windows.Forms.Application.ExecutablePath, arguments & " " & LocalizationService.GetLanguageCommandLineArgument()) With {.UseShellExecute = True, .Verb = "runas"}).Dispose()
                Return True
            Catch ex As Win32Exception
                Return False
            End Try
        End Function

        Private Shared Function HasSwitch(arguments As IEnumerable(Of String), name As String) As Boolean
            Return arguments.Any(Function(a As String) IsSwitch(a, name))
        End Function

        ''' <summary>True for /name or -name, any case.</summary>
        Private Shared Function IsSwitch(argument As String, name As String) As Boolean
            Dim trimmed As String = argument.Trim()
            Return trimmed.Length > 1 AndAlso (trimmed(0) = "/"c OrElse trimmed(0) = "-"c) AndAlso
                   String.Equals(trimmed.Substring(1), name, StringComparison.OrdinalIgnoreCase)
        End Function

        ''' <summary>
        ''' The value of /name:value (or /name=value), or of /name followed by a separate argument.
        ''' Nothing when the switch is absent. Surrounding quotes are removed.
        ''' </summary>
        Private Shared Function GetSwitchValue(arguments As IEnumerable(Of String), name As String) As String
            Dim list As List(Of String) = arguments.ToList()
            For i As Integer = 0 To list.Count - 1
                Dim argument As String = list(i).Trim()
                If argument.Length < 2 OrElse (argument(0) <> "/"c AndAlso argument(0) <> "-"c) Then Continue For
                Dim body As String = argument.Substring(1)
                If body.Length > name.Length AndAlso body.StartsWith(name, StringComparison.OrdinalIgnoreCase) AndAlso
                   (body(name.Length) = ":"c OrElse body(name.Length) = "="c) Then
                    Return body.Substring(name.Length + 1).Trim().Trim(""""c)
                End If
                If String.Equals(body, name, StringComparison.OrdinalIgnoreCase) AndAlso i + 1 < list.Count Then
                    Return list(i + 1).Trim().Trim(""""c)
                End If
            Next
            Return Nothing
        End Function

        ''' <summary>A full path for folder (environment variables expanded, relative to the current folder). Nothing stays Nothing.</summary>
        Private Shared Function ResolveFolder(folder As String) As String
            If String.IsNullOrWhiteSpace(folder) Then Return Nothing
            Dim expanded As String = Environment.ExpandEnvironmentVariables(folder.Trim())
            Try
                Return IO.Path.GetFullPath(expanded)
            Catch ex As Exception When TypeOf ex Is ArgumentException OrElse TypeOf ex Is NotSupportedException OrElse TypeOf ex Is IO.PathTooLongException
                ' Passed on as typed; the wizard reports that no package is there.
                Return expanded
            End Try
        End Function

        ''' <summary>Quotes an argument for a command line the way the C runtime splits it again.</summary>
        Private Shared Function QuoteArgument(argument As String) As String
            If argument.Length > 0 AndAlso argument.IndexOfAny({" "c, ControlChars.Tab, """"c}) < 0 Then Return argument
            Dim text As New StringBuilder("""")
            Dim backslashes As Integer = 0
            For Each ch As Char In argument
                If ch = "\"c Then
                    backslashes += 1
                    Continue For
                End If
                ' Backslashes before a quote are doubled, and the quote itself is escaped.
                If ch = """"c Then
                    text.Append("\"c, backslashes * 2 + 1).Append(""""c)
                Else
                    text.Append("\"c, backslashes).Append(ch)
                End If
                backslashes = 0
            Next
            ' Trailing backslashes are doubled so they do not escape the closing quote.
            Return text.Append("\"c, backslashes * 2).Append(""""c).ToString()
        End Function

    End Class

End Namespace
