Imports System.Windows.Forms
Imports System.IO
Imports System.Net
Imports System.Threading.Tasks

Public Class SampleScriptBrowser

    Public FinalScriptCode As String
    Public FinalScriptLanguage As String
    Public FinalScriptStage As Integer

    Private OptionsCustomizable As Boolean

    Private SysConfigScripts As New List(Of StarterScript)
    Private FirstUserLogonScripts As New List(Of StarterScript)
    Private UserFirstLogonScripts As New List(Of StarterScript)
    Private ScriptLibraryItems As New List(Of StarterScriptLibraryItem)
    Private UserScripts As New List(Of StarterScript)

    Private Sub OK_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK_Button.Click
        If OptionsCustomizable Then
            ThemedMessageBox.Show(LocalizationService.ForSection("Unattend.Scripts")("ImportDone.Message"), Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
        Me.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.Close()
    End Sub

    Private Sub Cancel_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel_Button.Click
        Me.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Close()
    End Sub

    Private Function ParseStarterScript(ScriptPath As String) As StarterScript
        DynaLog.LogMessage("Preparing to read starter script...")
        DynaLog.LogMessage("- Script Path: " & ScriptPath)

        Dim starterScript As StarterScript = Nothing
        If Not File.Exists(ScriptPath) Then Return Nothing

        DynaLog.LogMessage("This file exists. Beginning to read...")

        Try
            Dim scriptFileContents As String() = File.ReadAllLines(ScriptPath)

            Dim CodeBlockStartingIndex As Integer = 3
            If scriptFileContents(3).StartsWith("Customizable:", StringComparison.OrdinalIgnoreCase) Then CodeBlockStartingIndex = 4

            ' Script Format:
            ' <Language>
            ' <Name>
            ' <Description>
            ' <Customizable> (0.8+)
            ' <code>
            Dim scriptLang As String = scriptFileContents(0).Replace("Language: ", "")
            Dim scriptName As String = scriptFileContents(1).Replace("Name: ", "")
            Dim scriptDescription As String = scriptFileContents(2).Replace("Description: ", "")
            Dim scriptOptionsCustomizable As Boolean = scriptFileContents(3).Equals("Customizable: Yes", StringComparison.OrdinalIgnoreCase)

            starterScript = New StarterScript(scriptName, scriptDescription, scriptLang, String.Join(ControlChars.CrLf, scriptFileContents.Skip(CodeBlockStartingIndex).ToArray()), scriptOptionsCustomizable)
            If starterScript IsNot Nothing Then DynaLog.LogMessage(starterScript.ToString())
        Catch ex As Exception
            DynaLog.LogMessage("Could not read this file. Error message: " & ex.Message)
        End Try

        Return starterScript
    End Function

    Private Function LoadAllStarterScripts() As Task(Of Boolean)
        DynaLog.LogMessage("Preparing to load all scripts...")
        If Not Debugger.IsAttached Then DynaLog.DisableLogging()

        ' First we check if we have a script collection
        If Not Directory.Exists(Path.Combine(Application.StartupPath, "AutoUnattend", "StarterScripts")) Then
            DynaLog.LogMessage("The starter script directory does not exist.")
            ' we can't continue
            Return Task.FromResult(False)
        End If

        ' Now, we load the ones that are applied during system configuration
        For Each SysConfigScript In Directory.GetFiles(Path.Combine(Application.StartupPath, "AutoUnattend", "StarterScripts", "DuringSystemConfiguration"), "*.dtss")
            SysConfigScripts.Add(ParseStarterScript(SysConfigScript))
        Next

        ' We do the same for the other 2 collections
        For Each FirstUserLogonScript In Directory.GetFiles(Path.Combine(Application.StartupPath, "AutoUnattend", "StarterScripts", "WhenFirstUserLogsOn"), "*.dtss")
            FirstUserLogonScripts.Add(ParseStarterScript(FirstUserLogonScript))
        Next

        For Each UserFirstLogonScript In Directory.GetFiles(Path.Combine(Application.StartupPath, "AutoUnattend", "StarterScripts", "WhenUsersLogOnForFirstTime"), "*.dtss")
            UserFirstLogonScripts.Add(ParseStarterScript(UserFirstLogonScript))
        Next

        ' Now we consider all user scripts
        If Directory.Exists(Path.Combine(Application.StartupPath, "AutoUnattend", "StarterScripts", "UserScripts")) Then
            For Each UserScript In Directory.GetFiles(Path.Combine(Application.StartupPath, "AutoUnattend", "StarterScripts", "UserScripts"), "*.dtss")
                UserScripts.Add(ParseStarterScript(UserScript))
            Next
        Else
            ' The userdata part does not exist. Remove user-defined scripts option from the list
            Try
                ComboBox1.Items.RemoveAt(4)
            Catch ex As Exception

            End Try
        End If

        ' We start grabbing scripts from the Library
        Dim libraryError As String = ""
        Try
            ScriptLibraryItems = GetScriptLibraryItems()
        Catch ex As Exception
            libraryError = ex.Message
        End Try

        If Not Debugger.IsAttached Then DynaLog.EnableLogging()
        ' Logging is disabled while scripts are loaded, so this has to wait until now
        If libraryError <> "" Then DynaLog.LogMessage("Could not get items from the Starter Script Library. Error message: " & libraryError)
        Return Task.FromResult(True)
    End Function

    ''' <summary>
    ''' Gets the items in the Starter Script Library. The library client queries the index and returns it as XML
    ''' </summary>
    Private Function GetScriptLibraryItems() As List(Of StarterScriptLibraryItem)
        Using clientProc As New Process() With {
            .StartInfo = New ProcessStartInfo() With {
                .FileName = Path.Combine(Application.StartupPath, "tools", "StarterScriptLibraryClient", "StarterScriptLibraryClient.exe"),
                .CreateNoWindow = True,
                .WindowStyle = ProcessWindowStyle.Hidden,
                .UseShellExecute = False,
                .RedirectStandardOutput = True,
                .RedirectStandardError = True,
                .StandardOutputEncoding = System.Text.Encoding.UTF8
            }
        }
            clientProc.Start()
            Dim output As String = clientProc.StandardOutput.ReadToEnd()
            Dim errorOutput As String = clientProc.StandardError.ReadToEnd()
            clientProc.WaitForExit()
            If clientProc.ExitCode <> 0 Then
                Throw New Exception(String.Format("The library client finished with exit code {0}. {1}", clientProc.ExitCode, errorOutput.Trim()))
            End If

            Return XDocument.Parse(output).Root.Elements("Script").Select(Function(script) New StarterScriptLibraryItem() With {
                .Language = CStr(script.Attribute("language")),
                .Name = CStr(script.Element("Name")),
                .Description = CStr(script.Element("Description")),
                .Customizable = CBool(script.Attribute("customizable")),
                .FileName = CStr(script.Attribute("fileName"))
            }).ToList()
        End Using
    End Function

    Private Sub ShowScriptsInStage(StageContext As Integer)
        ListView1.Items.Clear()
        Select Case StageContext
            Case 0 : ListView1.Items.AddRange(SysConfigScripts.Where(Function(script) script IsNot Nothing).Select(Function(script) New ListViewItem(New String() {script.Name})).ToArray())
            Case 1 : ListView1.Items.AddRange(FirstUserLogonScripts.Where(Function(script) script IsNot Nothing).Select(Function(script) New ListViewItem(New String() {script.Name})).ToArray())
            Case 2 : ListView1.Items.AddRange(UserFirstLogonScripts.Where(Function(script) script IsNot Nothing).Select(Function(script) New ListViewItem(New String() {script.Name})).ToArray())
            Case 3 : ListView1.Items.AddRange(ScriptLibraryItems.Where(Function(script) script IsNot Nothing).Select(Function(script) New ListViewItem(New String() {script.Name})).ToArray())
            Case 4 : ListView1.Items.AddRange(UserScripts.Where(Function(script) script IsNot Nothing).Select(Function(script) New ListViewItem(New String() {script.Name})).ToArray())
        End Select
        FinalScriptStage = StageContext
    End Sub

    Private Function GetScriptFromIndex(index As Integer) As StarterScript
        Try
            Select Case FinalScriptStage
                Case 0 : Return SysConfigScripts.ElementAtOrDefault(index)
                Case 1 : Return FirstUserLogonScripts.ElementAtOrDefault(index)
                Case 2 : Return UserFirstLogonScripts.ElementAtOrDefault(index)
                Case 3 : Return GetAndParseScriptFromLibrary(ScriptLibraryItems.ElementAtOrDefault(index))
                Case 4 : Return UserScripts.ElementAtOrDefault(index)
            End Select
        Catch ex As Exception

        End Try
        Return Nothing
    End Function

    Private Function GetAndParseScriptFromLibrary(ScriptLibraryItem As StarterScriptLibraryItem) As StarterScript
        Dim obtainedStarterScript As StarterScript = Nothing

        Dim dtssUri As New Uri(String.Format("https://raw.githubusercontent.com/CodingWonders/StarterScriptLibrary/refs/heads/main/{0}", ScriptLibraryItem.FileName))
        Dim dtssTargetPathRoot As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DTSSLib"),
            dtssTargetPath As String = Path.Combine(dtssTargetPathRoot, ScriptLibraryItem.FileName)
        Try
            Using client As New WebClient()
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12
                Dim dtssText As String = client.DownloadString(dtssUri)
                If Not Directory.Exists(dtssTargetPathRoot) Then Directory.CreateDirectory(dtssTargetPathRoot)
                File.WriteAllText(dtssTargetPath, dtssText, System.Text.Encoding.UTF8)
            End Using
            If File.Exists(dtssTargetPath) Then Return ParseStarterScript(dtssTargetPath)
        Catch ex As Exception
            DynaLog.LogMessage("Could not parse DTSS Library Item: " & ex.Message)
            ThemedMessageBox.Show(LocalizationService.ForSection("Panels.Unattend.Scripts")("DownloadFailed.Message"), Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Return obtainedStarterScript
    End Function

    Private Async Sub SampleScriptBrowser_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        OK_Button.Text = LocalizationService.ForSection("Designer.ScriptBrowser")("Ok.Button")
        Cancel_Button.Text = LocalizationService.ForSection("Designer.ScriptBrowser")("Cancel.Button")
        CreateStarterScriptBtn.Text = LocalizationService.ForSection("Designer.ScriptBrowser")("Create.Starter.Button")
        ColumnHeader1.Text = LocalizationService.ForSection("Designer.ScriptBrowser")("Name.Column")
        RemoveHandler ComboBox1.SelectedIndexChanged, AddressOf ComboBox1_SelectedIndexChanged
        ComboBox1.Items.Clear()
        ComboBox1.Items.AddRange({
            LocalizationService.ForSection("Designer.ScriptBrowser")("System.Config.Item"),
            LocalizationService.ForSection("Designer.ScriptBrowser")("First.User.Logs.Item"),
            LocalizationService.ForSection("Designer.ScriptBrowser")("Whenever.User.Logs.Item"),
            LocalizationService.ForSection("Designer.ScriptBrowser")("Scripts.Uploaded.Library.Item"),
            LocalizationService.ForSection("Designer.ScriptBrowser")("Scripts.Defined.User.Item")
        })
        AddHandler ComboBox1.SelectedIndexChanged, AddressOf ComboBox1_SelectedIndexChanged
        Label1.Text = LocalizationService.ForSection("Designer.ScriptBrowser")("Stage.Type.Choose.Label")
        EnterFSModeBtn.Text = LocalizationService.ForSection("Designer.ScriptBrowser")("EnlargePreview.Label")
        ExportScriptCodeBtn.Text = LocalizationService.ForSection("Designer.ScriptBrowser")("Export.Code.File.Button")
        Label7.Text = LocalizationService.ForSection("Designer.ScriptBrowser")("Okinsert.Label")
        Label6.Text = LocalizationService.ForSection("Designer.ScriptBrowser")("ScriptCode.Label")
        Label5.Text = LocalizationService.ForSection("Designer.ScriptBrowser")("Language.Label")
        Label4.Text = LocalizationService.ForSection("Designer.ScriptBrowser")("Description.Label")
        Label3.Text = LocalizationService.ForSection("Designer.ScriptBrowser")("ScriptName.Label")
        Label2.Text = LocalizationService.ForSection("Designer.ScriptBrowser")("View.Label")
        Label8.Text = LocalizationService.ForSection("Designer.ScriptBrowser")("StarterScripts.Help.Message")
        ScriptCodeExporterSFD.Title = LocalizationService.ForSection("Designer.ScriptBrowser")("Export.Code.Title")
        Label9.Text = LocalizationService.ForSection("Designer.ScriptBrowser")("Leave.Full.Screen.Label")
        ExitFSModeBtn.Text = LocalizationService.ForSection("Designer.ScriptBrowser")("GoBack.Label")
        Text = LocalizationService.ForSection("Designer.ScriptBrowser")("LoadStarterScript.Label")

        ' Clear existing items
        SysConfigScripts.Clear()
        FirstUserLogonScripts.Clear()
        UserFirstLogonScripts.Clear()
        ScriptLibraryItems.Clear()
        UserScripts.Clear()

        ToggleScriptPreviewFSMode(False)

        ' Reset screens and get rid of listview items
        ScriptDetailsPanel.Visible = False
        ListView1.Items.Clear()
        ' this keeps on being enabled; disable it
        OK_Button.Enabled = False

        If Not Await LoadAllStarterScripts() Then
            ' starter scripts could not be loaded. stop
            ThemedMessageBox.Show(LocalizationService.ForSection("Unattend.Scripts")("Loaded.Message"), Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            DialogResult = DialogResult.Cancel
            Close()
            Exit Sub
        End If

        BackColor = CurrentTheme.SectionBackgroundColor
        ForeColor = CurrentTheme.ForegroundColor
        ComboBox1.BackColor = CurrentTheme.SectionBackgroundColor
        ListView1.BackColor = BackColor
        ListView1.ForeColor = ForeColor
        RichTextBox1.BackColor = BackColor
        RichTextBox1.ForeColor = ForeColor
        RichTextBox2.BackColor = BackColor
        RichTextBox2.ForeColor = ForeColor
        ComboBox1.ForeColor = ForeColor
        Dim handle As IntPtr = WindowHelper.GetWindowHandle(Me)
        WindowHelper.ToggleDarkTitleBar(handle, CurrentTheme.IsDark)
        ThemeHelper.UpdateLinkLabelColors(Me, Color.DodgerBlue, CurrentTheme.AccentColors(0))

        If ComboBox1.SelectedIndex = FinalScriptStage Then
            ' force showing again
            ShowScriptsInStage(FinalScriptStage)
        Else
            ComboBox1.SelectedIndex = FinalScriptStage
        End If

        ColumnHeader1.Width = WindowHelper.ScaleLogical(286)
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        ShowScriptsInStage(ComboBox1.SelectedIndex)
    End Sub

    Private Sub ListView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListView1.SelectedIndexChanged
        Try
            If ListView1.SelectedItems.Count = 1 Then
                Dim script As StarterScript = GetScriptFromIndex(ListView1.FocusedItem.Index)

                If script Is Nothing Then Exit Sub

                Label3.Text = script.Name
                Label4.Text = script.Description
                Label5.Text = LocalizationService.ForSection("Designer.ScriptBrowser").Format("Language.Value.Label", script.Language)
                RichTextBox1.Text = script.ScriptCode
                RichTextBox2.Text = script.ScriptCode

                FinalScriptCode = script.ScriptCode
                FinalScriptLanguage = script.Language
                OptionsCustomizable = script.OptionsCustomizable
            End If

            ScriptDetailsPanel.Visible = (ListView1.SelectedItems.Count = 1)
            OK_Button.Enabled = (ListView1.SelectedItems.Count = 1)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub ListView1_MouseDoubleClick(sender As Object, e As MouseEventArgs) Handles ListView1.MouseDoubleClick
        Try
            If ListView1.SelectedItems.Count = 1 Then
                OK_Button.PerformClick()
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub CreateStarterScriptBtn_Click(sender As Object, e As EventArgs) Handles CreateStarterScriptBtn.Click
        If File.Exists(Path.Combine(Application.StartupPath, "tools", "StarterScriptEditor", "StarterScriptEditor.exe")) Then
            Process.Start(Path.Combine(Application.StartupPath, "tools", "StarterScriptEditor", "StarterScriptEditor.exe"),
                          String.Format("/userdata={0} {1}", ControlChars.Quote & Path.Combine(Application.StartupPath, "userdata", "starter_scripts") & ControlChars.Quote, LocalizationService.GetLanguageCommandLineArgument()))
            TableLayoutPanel1.Enabled = False
            WindowHelper.DisableCloseCapability(Handle)
            SSETimer.Enabled = True
        End If
    End Sub

    Private Sub ExportScriptCodeBtn_Click(sender As Object, e As EventArgs) Handles ExportScriptCodeBtn.Click
        ' Modify the filter of the file picker according to the language
        Dim targetSS As StarterScript = GetScriptFromIndex(ListView1.FocusedItem.Index)
        If targetSS IsNot Nothing Then
            Select Case targetSS.Language.ToLower()
                Case "batch" : ScriptCodeExporterSFD.Filter = LocalizationService.ForSection("Panels.Unattend.Scripts")("BatchScripts.Filter")
                Case "powershell" : ScriptCodeExporterSFD.Filter = LocalizationService.ForSection("Panels.Unattend.Scripts")("Power.Shell.Filter")
                Case Else : ScriptCodeExporterSFD.Filter = LocalizationService.ForSection("Panels.Unattend.Scripts")("AllFiles.Filter")
            End Select
        Else
            ScriptCodeExporterSFD.Filter = LocalizationService.ForSection("Panels.Unattend.Scripts")("AllFiles.SecondFilter")
        End If
        ScriptCodeExporterSFD.ShowDialog(Me)
    End Sub

    Private Sub ScriptCodeExporterSFD_FileOk(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles ScriptCodeExporterSFD.FileOk
        Try
            DynaLog.LogMessage("Saving script code to destination...")
            File.WriteAllText(ScriptCodeExporterSFD.FileName, RichTextBox1.Text)
            DynaLog.LogMessage("Script code was successfully saved to the destination")
        Catch ex As Exception
            DynaLog.LogMessage("Script code could not be saved to the destination")
        End Try
    End Sub

    Private Sub SSETimer_Tick(sender As Object, e As EventArgs) Handles SSETimer.Tick
        If Not Process.GetProcessesByName("StarterScriptEditor").Any() Then
            UserDataManagerModule.CopyUserDataToProgramFiles()
            TableLayoutPanel1.Enabled = True
            WindowHelper.EnableCloseCapability(Handle)
            SSETimer.Enabled = False
            TriggerStarterScriptEnumRefresh()
        End If
    End Sub

    Private Async Sub TriggerStarterScriptEnumRefresh()
        ' Clear existing items
        SysConfigScripts.Clear()
        FirstUserLogonScripts.Clear()
        UserFirstLogonScripts.Clear()
        UserScripts.Clear()
        ' Show all items in the combobox
        RemoveHandler ComboBox1.SelectedIndexChanged, AddressOf ComboBox1_SelectedIndexChanged
        ComboBox1.Items.Clear()
        Dim ScriptBrowserLocalizer = LocalizationService.ForSection("Designer.ScriptBrowser")
        ComboBox1.Items.AddRange({
            ScriptBrowserLocalizer("System.Config.Item"),
            ScriptBrowserLocalizer("First.User.Logs.Item"),
            ScriptBrowserLocalizer("Whenever.User.Logs.Item"),
            ScriptBrowserLocalizer("Scripts.Uploaded.Library.Item"),
            ScriptBrowserLocalizer("Scripts.Defined.User.Item")
        })

        If Not Await LoadAllStarterScripts() Then
            ' starter scripts could not be loaded. stop
            AddHandler ComboBox1.SelectedIndexChanged, AddressOf ComboBox1_SelectedIndexChanged
            ThemedMessageBox.Show(LocalizationService.ForSection("Unattend.Scripts")("Refreshed.Message"), Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        AddHandler ComboBox1.SelectedIndexChanged, AddressOf ComboBox1_SelectedIndexChanged
        ' Force script enumeration for first stage
        ComboBox1.SelectedIndex = 0
    End Sub

    Private Sub ToggleScriptPreviewFSMode(FullScreen As Boolean)
        ScriptListPanel.Visible = Not FullScreen
        ScriptCodeFSPanel.Visible = FullScreen
        ScriptDetailsContainerPanel.Visible = Not FullScreen
        ActionPanel.Visible = Not FullScreen
        ' When the cancel button is set it intercepts ESC, which we don't want in fullscreen mode.
        CancelButton = If(FullScreen, Nothing, Cancel_Button)
    End Sub

    Private Sub EnterFSModeBtn_Click(sender As Object, e As EventArgs) Handles EnterFSModeBtn.Click
        ToggleScriptPreviewFSMode(True)
    End Sub

    Private Sub ExitFSModeBtn_Click(sender As Object, e As EventArgs) Handles ExitFSModeBtn.Click
        ToggleScriptPreviewFSMode(False)
    End Sub

    Private Sub SampleScriptBrowser_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape AndAlso ScriptCodeFSPanel.Visible Then
            ToggleScriptPreviewFSMode(False)
        End If
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        RichTextBox2.WordWrap = CheckBox1.Checked
    End Sub
End Class
