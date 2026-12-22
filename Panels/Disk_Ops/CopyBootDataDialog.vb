Imports System.Windows.Forms
Imports System.ComponentModel
Imports System.Globalization
Imports System.Text
Imports DISMTools.Utilities.NativeInterop.Kernel

Public Class CopyBootDataDialog

    ''' <summary>
    ''' The boot loaders this tool can configure
    ''' </summary>
    Private Enum BootLoaderType
        Bootmgr = 0
        Ntldr = 1
    End Enum

    ''' <summary>
    ''' The settings of a boot configuration task, passed to the background worker
    ''' </summary>
    Private Class BootTaskSettings
        Public Property Loader As BootLoaderType
        Public Property UseGpt As Boolean
        Public Property UseCa2023 As Boolean
        Public Property Disk As BootDiskInfo
        Public Property SourcePartition As BootPartitionInfo
        Public Property TargetPartition As BootPartitionInfo
        Public Property NtldrFilesFolder As String = ""
    End Class

    ''' <summary>
    ''' An error that stops the task, with a message that is already localized
    ''' </summary>
    Private Class BootTaskException
        Inherits Exception

        Public Sub New(Message As String)
            MyBase.New(Message)
        End Sub
    End Class

    ''' <summary>
    ''' An error that a program run by the task (bcdboot, bootsect, diskpart) reported
    ''' </summary>
    Private Class BootStepException
        Inherits Exception

        Public Property StepName As String
        Public Property CommandLine As String
        Public Property ExitCode As Integer
        Public Property Output As String
        Public Property StartFailed As Boolean

        Public Sub New(StepName As String, CommandLine As String, ExitCode As Integer, Output As String, StartFailed As Boolean)
            MyBase.New(StepName)
            Me.StepName = StepName
            Me.CommandLine = CommandLine
            Me.ExitCode = ExitCode
            Me.Output = Output
            Me.StartFailed = StartFailed
        End Sub
    End Class

    Private Disks As New List(Of BootDiskInfo)
    Private IsRefreshing As Boolean

    ' The log of the current task. Written from the background worker, so writes are locked
    Private LogFilePath As String = ""
    Private LogWriter As StreamWriter
    Private ReadOnly LogLock As New Object()

    Private Function UiText(ItemKey As String) As String
        Return LocalizationService.ForSection("Designer.CopyBootDataDialog")(ItemKey)
    End Function

    Private Function ItemText(ItemKey As String) As String
        Return LocalizationService.ForSection("CopyBootDataDialog.Items")(ItemKey)
    End Function

    Private Function MessageText(ItemKey As String, ParamArray Args As Object()) As String
        Return LocalizationService.ForSection("CopyBootDataDialog.Messages").Format(ItemKey, Args)
    End Function

    Private Function StatusText(ItemKey As String, ParamArray Args As Object()) As String
        Return LocalizationService.ForSection("CopyBootDataDialog.Status").Format(ItemKey, Args)
    End Function

    Private Sub CopyBootDataDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Text = UiText("Title.Label")
        ImageTaskHeader1.ItemText = UiText("Title.Label")
        OK_Button.Text = UiText("Create.Button")
        Cancel_Button.Text = UiText("Close.Button")
        ThemedLabel2.Text = UiText("SourceDisk.Label")
        SourcePartitionLabel.Text = UiText("SourcePartition.Label")
        TargetPartitionLabel.Text = UiText("TargetPartition.Label")
        ThemedLabel1.Text = UiText("Bootmgr.Description.Label")
        PartitionStyleGroup.Text = UiText("PartitionStyle.Group")
        MbrRadioButton.Text = UiText("Mbr.Radio")
        GptRadioButton.Text = UiText("Gpt.Radio")
        UseCa2023CheckBox.Text = UiText("UseCa2023.CheckBox")
        Ca2023NoteLabel.Text = UiText("Ca2023.Note.Label")
        NtldrDescLabel.Text = UiText("Ntldr.Description.Label")
        NtldrFilesLabel.Text = UiText("NtldrFiles.Label")
        NtldrFilesBrowseButton.Text = UiText("Browse.Button")
        NtldrFilesNoteLabel.Text = UiText("NtldrFiles.Note.Label")
        RefreshButton.Text = UiText("Refresh.Button")
        StatusLabel.Text = UiText("Ready.Label")
        FolderBrowserDialog1.Description = UiText("NtldrFiles.Browse.Description")

        ImageTaskHeader1.SetColors()
        BackColor = CurrentTheme.SectionBackgroundColor
        ForeColor = CurrentTheme.ForegroundColor
        ThemedComboBox1.BackColor = CurrentTheme.SectionBackgroundColor
        ThemedComboBox1.ForeColor = ForeColor
        SourcePartitionComboBox.BackColor = CurrentTheme.SectionBackgroundColor
        SourcePartitionComboBox.ForeColor = ForeColor
        TargetPartitionComboBox.BackColor = CurrentTheme.SectionBackgroundColor
        TargetPartitionComboBox.ForeColor = ForeColor
        NtldrFilesTextBox.BackColor = CurrentTheme.SectionBackgroundColor
        NtldrFilesTextBox.ForeColor = ForeColor
        PartitionStyleGroup.ForeColor = ForeColor
        TabPage1.BackColor = CurrentTheme.SectionBackgroundColor
        TabPage1.ForeColor = ForeColor
        TabPage2.BackColor = CurrentTheme.SectionBackgroundColor
        TabPage2.ForeColor = ForeColor
        Dim handle As IntPtr = WindowHelper.GetWindowHandle(Me)
        WindowHelper.ToggleDarkTitleBar(handle, CurrentTheme.IsDark)
        ImageTaskHeader1.HideWindowTitle(handle)

        RefreshDisks()
    End Sub

    ''' <summary>
    ''' Gets the disks of the system again and shows them, keeping the current selection when possible
    ''' </summary>
    Private Sub RefreshDisks()
        Dim previousDisk As Integer = -1
        Dim previousSource As ULong = ULong.MaxValue
        Dim previousTarget As ULong = ULong.MaxValue
        If ThemedComboBox1.SelectedItem IsNot Nothing Then previousDisk = DirectCast(ThemedComboBox1.SelectedItem, BootDiskInfo).Number
        If SourcePartitionComboBox.SelectedItem IsNot Nothing Then previousSource = DirectCast(SourcePartitionComboBox.SelectedItem, BootPartitionInfo).Offset
        If TargetPartitionComboBox.SelectedItem IsNot Nothing Then previousTarget = DirectCast(TargetPartitionComboBox.SelectedItem, BootPartitionInfo).Offset

        Cursor = Cursors.WaitCursor
        IsRefreshing = True
        Try
            Disks = BootDiskHelper.GetDisks()
            ThemedComboBox1.Items.Clear()
            For Each disk As BootDiskInfo In Disks
                If disk.Partitions.Count = 0 Then Continue For
                Dim styleText As String = ItemText("PartitionStyle.Raw")
                If disk.PartitionStyle = BootDiskInfo.PartitionStyleMbr Then
                    styleText = ItemText("PartitionStyle.Mbr")
                ElseIf disk.PartitionStyle = BootDiskInfo.PartitionStyleGpt Then
                    styleText = ItemText("PartitionStyle.Gpt")
                End If
                disk.DisplayText = LocalizationService.ForSection("CopyBootDataDialog.Items").Format("Disk.Item", disk.Number, disk.FriendlyName, styleText, Converters.BytesToReadableSize(CLng(disk.Size)))
                If disk.IsBoot OrElse disk.IsSystem Then disk.DisplayText &= ", " & ItemText("RunningSystem.Item")
                For Each part As BootPartitionInfo In disk.Partitions
                    part.DisplayText = GetPartitionDisplayText(part)
                Next
                ThemedComboBox1.Items.Add(disk)
            Next
        Finally
            IsRefreshing = False
            Cursor = Cursors.Default
        End Try

        Dim diskToSelect As BootDiskInfo = ThemedComboBox1.Items.Cast(Of BootDiskInfo)().FirstOrDefault(Function(d) d.Number = previousDisk)
        If diskToSelect IsNot Nothing Then
            ThemedComboBox1.SelectedItem = diskToSelect
            Dim sourceToSelect As BootPartitionInfo = SourcePartitionComboBox.Items.Cast(Of BootPartitionInfo)().FirstOrDefault(Function(p) p.Offset = previousSource)
            If sourceToSelect IsNot Nothing Then SourcePartitionComboBox.SelectedItem = sourceToSelect
            Dim targetToSelect As BootPartitionInfo = TargetPartitionComboBox.Items.Cast(Of BootPartitionInfo)().FirstOrDefault(Function(p) p.Offset = previousTarget)
            If targetToSelect IsNot Nothing Then TargetPartitionComboBox.SelectedItem = targetToSelect
        ElseIf ThemedComboBox1.Items.Count > 0 Then
            ThemedComboBox1.SelectedIndex = 0
        Else
            ShowPartitions(Nothing)
        End If
        UpdateControlStates()
    End Sub

    Private Function GetPartitionDisplayText(Part As BootPartitionInfo) As String
        Dim letterText As String = If(Part.DriveLetter <> "", Part.DriveLetter & ":", ItemText("NoLetter.Item"))
        Dim fsText As String = If(Part.FileSystem <> "", Part.FileSystem, ItemText("NoFileSystem.Item"))
        Dim result As String = LocalizationService.ForSection("CopyBootDataDialog.Items").Format("Partition.Item", Part.PartitionNumber, letterText, fsText, Converters.BytesToReadableSize(CLng(Part.Size)))
        If Part.Label <> "" Then result &= ", " & Quote & Part.Label & Quote
        If Part.IsEsp Then result &= ", " & ItemText("Esp.Item")
        If Part.IsMsr Then result &= ", " & ItemText("Msr.Item")
        If Part.IsActive Then result &= ", " & ItemText("Active.Item")
        If Not Part.IsPrimary Then result &= ", " & ItemText("Logical.Item")
        Return result
    End Function

    ''' <summary>
    ''' Shows the partitions of a disk in the partition lists and selects sensible defaults
    ''' </summary>
    Private Sub ShowPartitions(Disk As BootDiskInfo)
        SourcePartitionComboBox.Items.Clear()
        TargetPartitionComboBox.Items.Clear()
        If Disk Is Nothing Then Exit Sub

        For Each part As BootPartitionInfo In Disk.Partitions
            ' Installations need a volume, and they are never on the ESP or the MSR
            If part.VolumePath <> "" AndAlso Not part.IsEsp AndAlso Not part.IsMsr Then SourcePartitionComboBox.Items.Add(part)
            TargetPartitionComboBox.Items.Add(part)
        Next

        ' The installation is most likely on the largest NTFS partition
        Dim defaultSource As BootPartitionInfo = SourcePartitionComboBox.Items.Cast(Of BootPartitionInfo)().Where(Function(p) p.FileSystem.Equals("NTFS", StringComparison.OrdinalIgnoreCase)).OrderByDescending(Function(p) p.Size).FirstOrDefault()
        If defaultSource IsNot Nothing Then
            SourcePartitionComboBox.SelectedItem = defaultSource
        ElseIf SourcePartitionComboBox.Items.Count > 0 Then
            SourcePartitionComboBox.SelectedIndex = 0
        End If

        Dim defaultTarget As BootPartitionInfo = Nothing
        If Disk.PartitionStyle = BootDiskInfo.PartitionStyleGpt Then
            defaultTarget = Disk.Partitions.FirstOrDefault(Function(p) p.IsEsp)
        Else
            defaultTarget = Disk.Partitions.FirstOrDefault(Function(p) p.IsActive)
            If defaultTarget Is Nothing Then defaultTarget = Disk.Partitions.FirstOrDefault(Function(p) p.IsPrimary AndAlso p.VolumePath <> "")
        End If
        If defaultTarget IsNot Nothing Then
            TargetPartitionComboBox.SelectedItem = defaultTarget
        ElseIf TargetPartitionComboBox.Items.Count > 0 Then
            TargetPartitionComboBox.SelectedIndex = 0
        End If

        ' Default to the partition style of the disk. GPT disks cannot use BIOS boot code
        If Disk.PartitionStyle = BootDiskInfo.PartitionStyleGpt Then
            GptRadioButton.Checked = True
        Else
            MbrRadioButton.Checked = True
        End If
    End Sub

    Private Function GetSelectedDisk() As BootDiskInfo
        Return TryCast(ThemedComboBox1.SelectedItem, BootDiskInfo)
    End Function

    ''' <summary>
    ''' Enables or disables controls depending on the selection and on whether a task is running
    ''' </summary>
    Private Sub UpdateControlStates()
        Dim busy As Boolean = BootConfigBW.IsBusy
        Dim disk As BootDiskInfo = GetSelectedDisk()
        Dim isGptDisk As Boolean = disk IsNot Nothing AndAlso disk.PartitionStyle = BootDiskInfo.PartitionStyleGpt
        Dim ntldrSelected As Boolean = ThemedTabControl1.SelectedIndex = BootLoaderType.Ntldr

        ThemedComboBox1.Enabled = Not busy
        SourcePartitionComboBox.Enabled = Not busy
        TargetPartitionComboBox.Enabled = Not busy
        ThemedTabControl1.Enabled = Not busy
        RefreshButton.Enabled = Not busy
        Cancel_Button.Enabled = Not busy
        MbrRadioButton.Enabled = Not isGptDisk
        UseCa2023CheckBox.Enabled = GptRadioButton.Checked
        TaskProgressBar.Visible = busy

        If ntldrSelected AndAlso isGptDisk Then
            NtldrMbrNoteLabel.Text = MessageText("NtldrGptDisk.Message")
            NtldrMbrNoteLabel.ForeColor = Color.Crimson
        Else
            NtldrMbrNoteLabel.Text = UiText("NtldrMbr.Note.Label")
            NtldrMbrNoteLabel.ForeColor = ForeColor
        End If

        OK_Button.Enabled = Not busy AndAlso disk IsNot Nothing AndAlso Not (ntldrSelected AndAlso isGptDisk)
    End Sub

    Private Sub ThemedComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ThemedComboBox1.SelectedIndexChanged
        If IsRefreshing Then Exit Sub
        ShowPartitions(GetSelectedDisk())
        UpdateControlStates()
    End Sub

    Private Sub SelectionChanged(sender As Object, e As EventArgs) Handles ThemedTabControl1.SelectedIndexChanged, MbrRadioButton.CheckedChanged, GptRadioButton.CheckedChanged
        UpdateControlStates()
    End Sub

    Private Sub RefreshButton_Click(sender As Object, e As EventArgs) Handles RefreshButton.Click
        RefreshDisks()
    End Sub

    Private Sub NtldrFilesBrowseButton_Click(sender As Object, e As EventArgs) Handles NtldrFilesBrowseButton.Click
        If FolderBrowserDialog1.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
            NtldrFilesTextBox.Text = FolderBrowserDialog1.SelectedPath
        End If
    End Sub

    Private Sub OK_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK_Button.Click
        Dim title As String = ImageTaskHeader1.ItemText
        Dim disk As BootDiskInfo = GetSelectedDisk()
        Dim sourcePart As BootPartitionInfo = TryCast(SourcePartitionComboBox.SelectedItem, BootPartitionInfo)
        Dim targetPart As BootPartitionInfo = TryCast(TargetPartitionComboBox.SelectedItem, BootPartitionInfo)
        Dim loader As BootLoaderType = If(ThemedTabControl1.SelectedIndex = BootLoaderType.Ntldr, BootLoaderType.Ntldr, BootLoaderType.Bootmgr)
        Dim useGpt As Boolean = (loader = BootLoaderType.Bootmgr) AndAlso GptRadioButton.Checked

        DynaLog.LogMessage("Checking boot configuration settings...")
        If disk Is Nothing Then
            ThemedMessageBox.MsgBox(MessageText("NoDisk.Message"), vbOKOnly + vbExclamation, title)
            Exit Sub
        End If
        If sourcePart Is Nothing Then
            ThemedMessageBox.MsgBox(MessageText("NoSourcePartition.Message"), vbOKOnly + vbExclamation, title)
            Exit Sub
        End If
        If targetPart Is Nothing Then
            ThemedMessageBox.MsgBox(MessageText("NoTargetPartition.Message"), vbOKOnly + vbExclamation, title)
            Exit Sub
        End If
        If disk.IsOffline OrElse disk.IsReadOnly Then
            ThemedMessageBox.MsgBox(MessageText("ReadOnlyDisk.Message"), vbOKOnly + vbCritical, title)
            Exit Sub
        End If
        If targetPart.VolumePath = "" OrElse targetPart.FileSystem = "" Then
            ThemedMessageBox.MsgBox(MessageText("NoVolume.Message", targetPart.PartitionNumber), vbOKOnly + vbCritical, title)
            Exit Sub
        End If

        Dim targetFs As String = targetPart.FileSystem.ToUpperInvariant()
        Dim isMbrDisk As Boolean = disk.PartitionStyle = BootDiskInfo.PartitionStyleMbr
        If loader = BootLoaderType.Ntldr AndAlso Not isMbrDisk Then
            ThemedMessageBox.MsgBox(MessageText("NtldrGptDisk.Message"), vbOKOnly + vbCritical, title)
            Exit Sub
        End If
        If loader = BootLoaderType.Bootmgr AndAlso Not useGpt AndAlso Not isMbrDisk Then
            ThemedMessageBox.MsgBox(MessageText("MbrOnGptDisk.Message"), vbOKOnly + vbCritical, title)
            Exit Sub
        End If
        If useGpt Then
            If targetFs <> "FAT32" AndAlso targetFs <> "FAT" Then
                ThemedMessageBox.MsgBox(MessageText("GptTargetFileSystem.Message", targetPart.FileSystem), vbOKOnly + vbCritical, title)
                Exit Sub
            End If
        Else
            If targetFs <> "FAT32" AndAlso targetFs <> "FAT" AndAlso targetFs <> "NTFS" Then
                ThemedMessageBox.MsgBox(MessageText("MbrTargetFileSystem.Message", targetPart.FileSystem), vbOKOnly + vbCritical, title)
                Exit Sub
            End If
            If Not targetPart.IsPrimary Then
                ThemedMessageBox.MsgBox(MessageText("MbrTargetLogical.Message"), vbOKOnly + vbCritical, title)
                Exit Sub
            End If
        End If

        If disk.IsBoot OrElse disk.IsSystem Then
            If ThemedMessageBox.MsgBox(MessageText("RunningSystemDisk.Message"), vbYesNo + vbExclamation, title) = MsgBoxResult.No Then Exit Sub
        End If

        ' Marking a partition as active only matters on computers that start with BIOS firmware
        If Not useGpt Then
            Dim firmware As Kernel32.FirmwareType = BootDiskHelper.GetHostFirmwareType()
            DynaLog.LogMessage("Firmware type of this computer: " & firmware.ToString())
            If firmware <> Kernel32.FirmwareType.Uefi Then
                If ThemedMessageBox.MsgBox(MessageText("BiosActive.Message"), vbYesNo + vbExclamation, title) = MsgBoxResult.No Then Exit Sub
            End If
        End If

        Dim settings As New BootTaskSettings()
        settings.Loader = loader
        settings.UseGpt = useGpt
        settings.UseCa2023 = useGpt AndAlso UseCa2023CheckBox.Checked
        settings.Disk = disk
        settings.SourcePartition = sourcePart
        settings.TargetPartition = targetPart
        settings.NtldrFilesFolder = NtldrFilesTextBox.Text.Trim()

        StartLog(settings)
        StatusLabel.Text = StatusText("Preparing.Status")
        BootConfigBW.RunWorkerAsync(settings)
        UpdateControlStates()
    End Sub

    Private Sub Cancel_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel_Button.Click
        Me.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub CopyBootDataDialog_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If BootConfigBW.IsBusy Then
            e.Cancel = True
            ThemedMessageBox.MsgBox(MessageText("Busy.Message"), vbOKOnly + vbInformation, ImageTaskHeader1.ItemText)
        End If
    End Sub

    ''' <summary>
    ''' Creates the log file of a task in the logs folder of the program. If it cannot be created, the task runs without one
    ''' </summary>
    Private Sub StartLog(Settings As BootTaskSettings)
        CloseLog()
        LogFilePath = ""
        Try
            Dim logFolder As String = Path.Combine(Application.StartupPath, "logs")
            If Not Directory.Exists(logFolder) Then Directory.CreateDirectory(logFolder)
            LogFilePath = Path.Combine(logFolder, "BootConfig_" & Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture) & ".log")
            LogWriter = New StreamWriter(LogFilePath, False, Encoding.UTF8)
            LogWriter.AutoFlush = True
            DynaLog.LogMessage("Boot configuration log file: " & LogFilePath)
        Catch ex As Exception
            DynaLog.LogMessage("Could not create the boot configuration log file: " & ex.Message)
            LogFilePath = ""
            LogWriter = Nothing
            Exit Sub
        End Try

        AppendLog(ImageTaskHeader1.ItemText & " (" & Now.ToString(CultureInfo.CurrentCulture) & ")")
        AppendLog(StatusText("LogSettings.Status",
                             If(Settings.Loader = BootLoaderType.Ntldr, "NTLDR", "BOOTMGR"),
                             Settings.Disk.DisplayText,
                             Settings.SourcePartition.DisplayText,
                             Settings.TargetPartition.DisplayText,
                             If(Settings.UseGpt, UiText("Gpt.Radio"), UiText("Mbr.Radio"))))
        AppendLog("")
    End Sub

    Private Sub CloseLog()
        SyncLock LogLock
            If LogWriter IsNot Nothing Then
                Try
                    LogWriter.Dispose()
                Catch ex As Exception
                End Try
                LogWriter = Nothing
            End If
        End SyncLock
    End Sub

    ''' <summary>
    ''' Adds a line to the log file and to DynaLog. Can be called from the background worker
    ''' </summary>
    Private Sub AppendLog(Message As String)
        DynaLog.LogMessage(Message)
        SyncLock LogLock
            If LogWriter Is Nothing Then Exit Sub
            Try
                LogWriter.WriteLine(Message)
            Catch ex As Exception
                DynaLog.LogMessage("Could not write to the boot configuration log file: " & ex.Message)
            End Try
        End SyncLock
    End Sub

    ''' <summary>
    ''' Shows a message and, if there is a log file, asks whether to open it
    ''' </summary>
    Private Sub ShowResult(Message As String, Icon As MsgBoxStyle)
        Dim title As String = ImageTaskHeader1.ItemText
        If LogFilePath = "" OrElse Not File.Exists(LogFilePath) Then
            ThemedMessageBox.MsgBox(Message, vbOKOnly + Icon, title)
            Exit Sub
        End If
        If ThemedMessageBox.MsgBox(Message & CrLf & CrLf & MessageText("OpenLog.Message"), vbYesNo + Icon, title) = MsgBoxResult.Yes Then
            Try
                Process.Start(LogFilePath)
            Catch ex As Exception
                ' No program is associated with .log files: use Notepad
                Process.Start(Path.Combine(GetSystemDirectory(), "notepad.exe"), Quote & LogFilePath & Quote)
            End Try
        End If
    End Sub

    ''' <summary>
    ''' Shows the current step in the status label and in the log. Can be called from the background worker
    ''' </summary>
    Private Sub SetStatus(Message As String)
        AppendLog(Message)
        If InvokeRequired Then
            Invoke(New Action(Of String)(AddressOf SetStatusLabel), Message)
        Else
            SetStatusLabel(Message)
        End If
    End Sub

    Private Sub SetStatusLabel(Message As String)
        StatusLabel.Text = Message
    End Sub

    ''' <summary>
    ''' Shows an informational message from the background worker
    ''' </summary>
    Private Sub ShowWarning(Message As String)
        If InvokeRequired Then
            Invoke(New Action(Of String)(AddressOf ShowWarning), Message)
            Exit Sub
        End If
        ThemedMessageBox.MsgBox(Message, vbOKOnly + vbExclamation, ImageTaskHeader1.ItemText)
    End Sub

    Private Sub BootConfigBW_DoWork(sender As Object, e As DoWorkEventArgs) Handles BootConfigBW.DoWork
        Dim settings As BootTaskSettings = DirectCast(e.Argument, BootTaskSettings)
        Dim temporaryLetters As New List(Of String)

        Try
            DynaLog.LogMessage("Creating boot configuration...")
            DynaLog.LogMessage("- Boot loader: " & settings.Loader.ToString())
            DynaLog.LogMessage("- Disk: " & settings.Disk.Number)
            DynaLog.LogMessage("- Installation partition: " & settings.SourcePartition.PartitionNumber)
            DynaLog.LogMessage("- Boot partition: " & settings.TargetPartition.PartitionNumber)
            DynaLog.LogMessage("- GPT (UEFI): " & settings.UseGpt)
            DynaLog.LogMessage("- UEFI CA 2023 binaries: " & settings.UseCa2023)

            Dim sourceLetter As String = GetPartitionLetter(settings.SourcePartition, temporaryLetters)
            Dim targetLetter As String = sourceLetter
            If settings.TargetPartition.Offset <> settings.SourcePartition.Offset Then
                targetLetter = GetPartitionLetter(settings.TargetPartition, temporaryLetters)
            End If
            Dim sourceRoot As String = sourceLetter & ":\"
            Dim targetRoot As String = targetLetter & ":\"

            SetStatus(StatusText("Detecting.Status"))
            Dim windowsDir As String = BootDiskHelper.FindWindowsDirectory(sourceRoot)
            If windowsDir = "" Then Throw New BootTaskException(MessageText("NoSystem.Message"))
            Dim version As Version = BootDiskHelper.GetInstallationVersion(windowsDir)
            If version Is Nothing Then Throw New BootTaskException(MessageText("NoSystem.Message"))
            Dim versionText As String = version.ToString()
            AppendLog(StatusText("Detected.Status", versionText, windowsDir))

            If settings.Loader = BootLoaderType.Bootmgr AndAlso version.Major < 6 Then
                Throw New BootTaskException(MessageText("WrongLoaderNt5.Message", versionText))
            ElseIf settings.Loader = BootLoaderType.Ntldr AndAlso version.Major >= 6 Then
                Throw New BootTaskException(MessageText("WrongLoaderNt6.Message", versionText))
            End If

            If settings.Loader = BootLoaderType.Bootmgr Then
                CreateBootmgrConfiguration(settings, windowsDir, targetLetter)
            Else
                CreateNtldrConfiguration(settings, sourceRoot, windowsDir, targetRoot, targetLetter, version)
            End If
        Finally
            For Each letter As String In temporaryLetters
                SetStatus(StatusText("RemovingLetter.Status", letter))
                BootDiskHelper.RemoveDriveLetter(letter)
            Next
        End Try
    End Sub

    ''' <summary>
    ''' Gets the drive letter of a partition, assigning a temporary one if it has none
    ''' </summary>
    ''' <param name="Partition">The partition</param>
    ''' <param name="TemporaryLetters">The list of temporary letters, to remove them when the task ends</param>
    Private Function GetPartitionLetter(Partition As BootPartitionInfo, TemporaryLetters As List(Of String)) As String
        If Partition.DriveLetter <> "" Then Return Partition.DriveLetter
        SetStatus(StatusText("Assigning.Status", Partition.PartitionNumber))
        Try
            Dim letter As String = BootDiskHelper.AssignTemporaryDriveLetter(Partition.VolumePath)
            TemporaryLetters.Add(letter)
            AppendLog(StatusText("Assigned.Status", Partition.PartitionNumber, letter))
            Return letter
        Catch ex As Win32Exception
            Throw New BootTaskException(MessageText("LetterFailed.Message", Partition.PartitionNumber, ex.Message & " (" & ex.NativeErrorCode & ")"))
        End Try
    End Function

    Private Sub CreateBootmgrConfiguration(Settings As BootTaskSettings, WindowsDir As String, TargetLetter As String)
        Dim bcdbootArgs As String = Quote & WindowsDir & Quote & " /s " & TargetLetter & ":"

        If Settings.UseGpt Then
            bcdbootArgs &= " /f UEFI"
            If Settings.UseCa2023 Then
                If BootDiskHelper.SupportsUefiCa2023(WindowsDir) Then
                    AppendLog(StatusText("Ca2023Using.Status"))
                    bcdbootArgs &= " /bootex"
                Else
                    DynaLog.LogMessage("The installation does not have UEFI CA 2023 boot binaries.")
                    ShowWarning(MessageText("Ca2023NotSupported.Message"))
                End If
            End If
        Else
            Dim bootsect As String = GetBootsectPath()
            MarkPartitionActive(Settings.Disk, Settings.TargetPartition)
            RunStep(StatusText("WritingPbr.Status"), bootsect, "/nt60 " & TargetLetter & ":")
            RunStep(StatusText("WritingMbr.Status"), bootsect, "/nt60 " & TargetLetter & ": /mbr")
            bcdbootArgs &= " /f BIOS"
        End If

        RunStep(StatusText("CopyingBootmgr.Status"), GetBcdbootPath(), bcdbootArgs)
    End Sub

    Private Sub CreateNtldrConfiguration(Settings As BootTaskSettings, SourceRoot As String, WindowsDir As String, TargetRoot As String, TargetLetter As String, Version As Version)
        ' Find the boot files before changing the disk, so that nothing is left half done when they are missing
        Dim searchFolders As New List(Of String)
        searchFolders.Add(SourceRoot)
        searchFolders.Add(Path.Combine(WindowsDir, "ServicePackFiles\i386"))
        If Settings.NtldrFilesFolder <> "" Then searchFolders.Add(Settings.NtldrFilesFolder)

        Dim ntldrPath As String = FindBootFile(searchFolders, "ntldr")
        Dim ntdetectPath As String = FindBootFile(searchFolders, "NTDETECT.COM")
        Dim bootfontPath As String = FindBootFile(searchFolders, "bootfont.bin")
        If ntldrPath = "" OrElse ntdetectPath = "" Then Throw New BootTaskException(MessageText("NtldrFilesMissing.Message"))

        Dim bootsect As String = GetBootsectPath()
        MarkPartitionActive(Settings.Disk, Settings.TargetPartition)
        RunStep(StatusText("WritingPbr.Status"), bootsect, "/nt52 " & TargetLetter & ":")
        RunStep(StatusText("WritingMbr.Status"), bootsect, "/nt52 " & TargetLetter & ": /mbr")

        SetStatus(StatusText("CopyingNtldr.Status"))
        CopyBootFile(ntldrPath, Path.Combine(TargetRoot, "ntldr"), True)
        CopyBootFile(ntdetectPath, Path.Combine(TargetRoot, "NTDETECT.COM"), True)
        If bootfontPath <> "" Then CopyBootFile(bootfontPath, Path.Combine(TargetRoot, "bootfont.bin"), False)

        SetStatus(StatusText("WritingBootIni.Status"))
        Dim arcPartition As Integer = BootDiskHelper.GetArcPartitionNumber(Settings.Disk, Settings.SourcePartition)
        Dim arcPath As String = String.Format("multi(0)disk(0)rdisk(0)partition({0})\{1}", arcPartition, Path.GetFileName(WindowsDir))
        Dim osName As String = "Microsoft Windows"
        Select Case Version.Minor
            Case 0
                osName = "Microsoft Windows 2000"
            Case 1
                osName = "Microsoft Windows XP"
            Case 2
                osName = "Microsoft Windows Server 2003"
        End Select
        Dim switches As String = "/fastdetect"
        If Version.Major = 5 AndAlso Version.Minor >= 1 Then switches = "/noexecute=optin " & switches

        Dim bootIni As New StringBuilder()
        bootIni.AppendLine("[boot loader]")
        bootIni.AppendLine("timeout=30")
        bootIni.AppendLine("default=" & arcPath)
        bootIni.AppendLine("[operating systems]")
        bootIni.AppendLine(arcPath & "=" & Quote & osName & Quote & " " & switches)

        Dim bootIniPath As String = Path.Combine(TargetRoot, "boot.ini")
        If File.Exists(bootIniPath) Then File.SetAttributes(bootIniPath, FileAttributes.Normal)
        File.WriteAllText(bootIniPath, bootIni.ToString(), Encoding.ASCII)
        File.SetAttributes(bootIniPath, FileAttributes.Hidden Or FileAttributes.System)
        AppendLog(StatusText("ArcPath.Status", arcPath))
        AppendLog(StatusText("RdiskNote.Status"))
    End Sub

    Private Function FindBootFile(Folders As List(Of String), FileName As String) As String
        For Each folder As String In Folders
            Try
                Dim candidate As String = Path.Combine(folder, FileName)
                If File.Exists(candidate) Then
                    DynaLog.LogMessage("Found " & FileName & " in " & folder)
                    Return candidate
                End If
            Catch ex As Exception
                ' Folders that cannot be read are skipped
            End Try
        Next
        DynaLog.LogMessage(FileName & " was not found")
        Return ""
    End Function

    Private Sub CopyBootFile(SourceFile As String, DestinationFile As String, ProtectFile As Boolean)
        If String.Equals(Path.GetFullPath(SourceFile), Path.GetFullPath(DestinationFile), StringComparison.OrdinalIgnoreCase) Then
            AppendLog(StatusText("CopiedFile.Status", DestinationFile))
        Else
            If File.Exists(DestinationFile) Then File.SetAttributes(DestinationFile, FileAttributes.Normal)
            File.Copy(SourceFile, DestinationFile, True)
            AppendLog(StatusText("CopiedFile.Status", DestinationFile))
        End If
        If ProtectFile Then File.SetAttributes(DestinationFile, FileAttributes.Hidden Or FileAttributes.System Or FileAttributes.ReadOnly)
    End Sub

    ''' <summary>
    ''' Marks a partition of an MBR disk as active, clearing the active flag of the other partitions. The partition table is
    ''' written through the disk driver, which is much faster than DiskPart (it does not scan every disk). DiskPart is
    ''' used only when that fails
    ''' </summary>
    Private Sub MarkPartitionActive(Disk As BootDiskInfo, Partition As BootPartitionInfo)
        SetStatus(StatusText("MarkingActive.Status"))
        Try
            BootDiskHelper.SetActivePartition(Disk.Number, Partition.Offset)
            AppendLog(StatusText("ActiveNative.Status", Partition.PartitionNumber))
            Exit Sub
        Catch ex As Exception
            AppendLog(StatusText("ActiveNativeFailed.Status", ex.Message))
        End Try

        Dim scriptPath As String = Path.Combine(Path.GetTempPath(), "dt_bootactive_" & Guid.NewGuid().ToString("N") & ".txt")
        Try
            File.WriteAllText(scriptPath, String.Format("select disk {0}{2}select partition {1}{2}active{2}exit{2}", Disk.Number, Partition.PartitionNumber, CrLf), Encoding.ASCII)
            RunStep(StatusText("MarkingActive.Status"), Path.Combine(GetSystemDirectory(), "diskpart.exe"), "/s " & Quote & scriptPath & Quote)
        Finally
            Try
                File.Delete(scriptPath)
            Catch ex As Exception
            End Try
        End Try
    End Sub

    ''' <summary>
    ''' Gets the System32 directory of this computer, even from a 32-bit process
    ''' </summary>
    Private Function GetSystemDirectory() As String
        If Environment.Is64BitOperatingSystem AndAlso Not Environment.Is64BitProcess Then
            Return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Sysnative")
        End If
        Return Environment.SystemDirectory
    End Function

    ''' <summary>
    ''' Gets the bootsect program from System32 or, if it is not there, from the Windows ADK
    ''' </summary>
    Private Function GetBootsectPath() As String
        Dim candidates As New List(Of String)
        candidates.Add(Path.Combine(GetSystemDirectory(), "bootsect.exe"))
        Dim programFilesX86 As String = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86)
        If programFilesX86 = "" Then programFilesX86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles)
        candidates.Add(Path.Combine(programFilesX86, "Windows Kits\10\Assessment and Deployment Kit\Deployment Tools\" & BootDiskHelper.GetHostAdkArchitecture() & "\BCDBoot\bootsect.exe"))
        For Each candidate As String In candidates
            If File.Exists(candidate) Then
                DynaLog.LogMessage("Using bootsect from " & candidate)
                Return candidate
            End If
        Next
        Throw New BootTaskException(MessageText("BootsectMissing.Message"))
    End Function

    ''' <summary>
    ''' Gets the BCDBoot program of this computer. The copy inside the installation is not used: Windows can refuse to
    ''' run programs from an offline installation (for example, code integrity blocks them with 0xC0E90002), and Vista
    ''' has no BCDBoot at all. BCDBoot still copies the boot files of the installation given in its first argument
    ''' </summary>
    Private Function GetBcdbootPath() As String
        Dim bcdboot As String = Path.Combine(GetSystemDirectory(), "bcdboot.exe")
        AppendLog(StatusText("UsingBcdboot.Status", bcdboot))
        Return bcdboot
    End Function

    ''' <summary>
    ''' Runs a program, captures what it prints, and stops the task if it fails
    ''' </summary>
    ''' <param name="StepName">The name of the step, shown in the status and in error messages</param>
    ''' <param name="FileName">The program to run</param>
    ''' <param name="Arguments">The arguments of the program</param>
    Private Sub RunStep(StepName As String, FileName As String, Arguments As String)
        Dim commandLine As String = Quote & FileName & Quote & " " & Arguments
        SetStatus(StepName)
        AppendLog(StatusText("Running.Status", commandLine))

        Dim output As New StringBuilder()
        Dim outputLock As New Object()
        Dim exitCode As Integer = -1

        ' Console programs print in the OEM code page of the system language
        Dim oemEncoding As Encoding = Encoding.Default
        Try
            oemEncoding = Encoding.GetEncoding(CultureInfo.CurrentCulture.TextInfo.OEMCodePage)
        Catch ex As Exception
            DynaLog.LogMessage("Could not get the OEM code page. Using the default encoding instead.")
        End Try

        Using stepProcess As New Process()
            stepProcess.StartInfo.FileName = FileName
            stepProcess.StartInfo.Arguments = Arguments
            stepProcess.StartInfo.UseShellExecute = False
            stepProcess.StartInfo.CreateNoWindow = True
            stepProcess.StartInfo.RedirectStandardOutput = True
            stepProcess.StartInfo.RedirectStandardError = True
            stepProcess.StartInfo.StandardOutputEncoding = oemEncoding
            stepProcess.StartInfo.StandardErrorEncoding = oemEncoding
            AddHandler stepProcess.OutputDataReceived, Sub(s As Object, args As DataReceivedEventArgs)
                                                           If args.Data IsNot Nothing Then
                                                               SyncLock outputLock
                                                                   output.AppendLine(args.Data)
                                                               End SyncLock
                                                           End If
                                                       End Sub
            AddHandler stepProcess.ErrorDataReceived, Sub(s As Object, args As DataReceivedEventArgs)
                                                          If args.Data IsNot Nothing Then
                                                              SyncLock outputLock
                                                                  output.AppendLine(args.Data)
                                                              End SyncLock
                                                          End If
                                                      End Sub

            Try
                stepProcess.Start()
            Catch ex As Exception
                AppendLog(ex.Message)
                Throw New BootStepException(StepName, commandLine, -1, ex.Message, True)
            End Try
            stepProcess.BeginOutputReadLine()
            stepProcess.BeginErrorReadLine()
            stepProcess.WaitForExit()
            ' The second call waits for the asynchronous readers to receive the last lines
            stepProcess.WaitForExit()
            exitCode = stepProcess.ExitCode
        End Using

        Dim outputText As String
        SyncLock outputLock
            outputText = output.ToString().Trim()
        End SyncLock
        If outputText <> "" Then AppendLog(outputText)
        AppendLog(StatusText("ExitCode.Status", exitCode))

        If exitCode <> 0 Then
            Throw New BootStepException(StepName, commandLine, exitCode, outputText, False)
        End If
    End Sub

    Private Sub BootConfigBW_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles BootConfigBW.RunWorkerCompleted
        If e.Error Is Nothing Then
            StatusLabel.Text = StatusText("Done.Status")
            AppendLog(StatusLabel.Text)
            CloseLog()
            RefreshDisks()
            ShowResult(MessageText("Success.Message"), vbInformation)
            Exit Sub
        End If

        StatusLabel.Text = StatusText("Failed.Status")
        Dim errorMessage As String
        If TypeOf e.Error Is BootStepException Then
            Dim stepError As BootStepException = DirectCast(e.Error, BootStepException)
            Dim outputText As String = If(stepError.Output <> "", stepError.Output, MessageText("NoOutput.Message"))
            If stepError.StartFailed Then
                errorMessage = MessageText("StepStartFailed.Message", stepError.StepName, stepError.CommandLine, outputText)
            Else
                errorMessage = MessageText("StepFailed.Message", stepError.StepName, stepError.CommandLine, stepError.ExitCode, outputText)
            End If
        ElseIf TypeOf e.Error Is BootTaskException Then
            errorMessage = e.Error.Message
        Else
            errorMessage = MessageText("Unexpected.Message", e.Error.Message)
        End If
        AppendLog(StatusLabel.Text)
        AppendLog(errorMessage)
        CloseLog()
        RefreshDisks()
        ShowResult(errorMessage, vbCritical)
    End Sub

End Class
