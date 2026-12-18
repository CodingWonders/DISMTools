Imports System.IO
Imports Microsoft.Win32
Imports Microsoft.VisualBasic.ControlChars

Module EnvironmentVariableHelper

    Private Function GetMachineEnvironmentVariables(MountPath As String) As List(Of EnvironmentVariable)
        ' Hives are loaded under names with an ID of their own (see RegistryHiveName)
        Dim systemHive As RegistryHiveName = RegistryHiveName.Create("SYSTEM")
        Dim machineEnvironmentVariables As New List(Of EnvironmentVariable)
        Try
            If Not RegistryHelper.LoadRegistryHive(Path.Combine(MountPath, "Windows", "system32", "config", "SYSTEM"), systemHive.RegistryPath) = 0 Then Throw New Exception("Registry hive could not be loaded. Machine variables cannot be obtained")
            Dim defaultControlSet As Integer = RegistryHelper.GetDefaultControlSet(systemHive.KeyName)
            If defaultControlSet > 0 Then
                Dim registryPath As String = String.Format(systemHive.KeyName & "\ControlSet{0}\Control\Session Manager\Environment", defaultControlSet.ToString().PadLeft(3, "0"c))

                Dim envVarRk As RegistryKey = Registry.LocalMachine.OpenSubKey(registryPath, False)
                For Each VariableName In envVarRk.GetValueNames()
                    machineEnvironmentVariables.Add(New EnvironmentVariable(VariableName, envVarRk.GetValue(VariableName, "", RegistryValueOptions.DoNotExpandEnvironmentNames), EnvironmentVariable.EnvironmentVariableScope.Machine, envVarRk.GetValueKind(VariableName)))
                Next
                envVarRk.Close()
            End If
            RegistryHelper.UnloadRegistryHive(systemHive.RegistryPath)
        Catch ex As Exception
            ' Do not leave the hive loaded
            RegistryHelper.UnloadRegistryHive(systemHive.RegistryPath)
        End Try
        Return machineEnvironmentVariables
    End Function

    Private Function GetDefaultUserEnvironmentVariables(MountPath As String) As List(Of EnvironmentVariable)
        ' Hives are loaded under names with an ID of their own (see RegistryHiveName)
        Dim defaultHive As RegistryHiveName = RegistryHiveName.Create("DEFAULT")
        Dim softwareHive As RegistryHiveName = RegistryHiveName.Create("SOFTWARE")
        Dim userEnvironmentVariables As New List(Of EnvironmentVariable)
        Try
            If Not RegistryHelper.LoadRegistryHive(Path.Combine(MountPath, "Users", "Default", "NTUSER.DAT"), defaultHive.RegistryPath) = 0 Then Throw New Exception("Registry hive could not be loaded. User variables cannot be obtained")

            Dim envVarRk As RegistryKey = Registry.LocalMachine.OpenSubKey(defaultHive.KeyName & "\Environment", False)
            Try
                For Each VariableName In envVarRk.GetValueNames()
                    userEnvironmentVariables.Add(New EnvironmentVariable(VariableName, envVarRk.GetValue(VariableName, "", RegistryValueOptions.DoNotExpandEnvironmentNames), EnvironmentVariable.EnvironmentVariableScope.User, envVarRk.GetValueKind(VariableName)))
                Next
            Catch ex As Exception
                DynaLog.LogMessage("Could not get variables from DEFAULT.")
            Finally
                If envVarRk IsNot Nothing Then envVarRk.Close()
            End Try

            RegistryHelper.UnloadRegistryHive(defaultHive.RegistryPath)

            ' If there are no env vars in DEFAULT\Environment, try SOFTWARE\DefaultUserEnvironment
            If Not userEnvironmentVariables.Any() Then
                If Not RegistryHelper.LoadRegistryHive(Path.Combine(MountPath, "Windows", "system32", "config", "SOFTWARE"), softwareHive.RegistryPath) = 0 Then Throw New Exception("Registry hive could not be loaded. User variables cannot be obtained")
                envVarRk = Registry.LocalMachine.OpenSubKey(softwareHive.KeyName & "\DefaultUserEnvironment", False)
                For Each VariableName In envVarRk.GetValueNames()
                    userEnvironmentVariables.Add(New EnvironmentVariable(VariableName, envVarRk.GetValue(VariableName, "", RegistryValueOptions.DoNotExpandEnvironmentNames), EnvironmentVariable.EnvironmentVariableScope.User, envVarRk.GetValueKind(VariableName)))
                Next
                envVarRk.Close()

                RegistryHelper.UnloadRegistryHive(softwareHive.RegistryPath)
            End If
        Catch ex As Exception
            ' Do not leave the hives loaded
            RegistryHelper.UnloadRegistryHive(defaultHive.RegistryPath)
            RegistryHelper.UnloadRegistryHive(softwareHive.RegistryPath)
        End Try
        Return userEnvironmentVariables
    End Function

    Public Function GetEnvironmentVariableList(MountPath As String) As List(Of EnvironmentVariable)
        Dim envVarList As New List(Of EnvironmentVariable)
        Dim machineVariables As List(Of EnvironmentVariable) = GetMachineEnvironmentVariables(MountPath),
            userVariables As List(Of EnvironmentVariable) = GetDefaultUserEnvironmentVariables(MountPath)

        envVarList.AddRange(machineVariables)
        envVarList.AddRange(userVariables)

        Return envVarList
    End Function

    ''' <summary>
    ''' Backs up the environment variables of the image to the desktop, from the hive loaded under the specified name: SYSTEM for system variables, DEFAULT for user variables
    ''' </summary>
    ''' <remarks>The file names carry the ID of the hive, as the backups refer to its key</remarks>
    Private Function ExportCurrentEnvVarInformation(IsSystemScope As Boolean, LoadedHive As RegistryHiveName) As Boolean
        If IsSystemScope Then
            Dim defaultControlSet As Integer = GetDefaultControlSet(LoadedHive.KeyName)

            If defaultControlSet = -1 Then
                Return False
            End If

            Return RegistryHelper.ExportRegistryToFile(String.Format(LoadedHive.RegistryPath & "\ControlSet{0}\Control\Session Manager\Environment", defaultControlSet.ToString().PadLeft(3, "0"c)),
                                                       Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                                                                    LoadedHive.GetBackupFileName("SysEnvVarInformation"))) = 0
        Else
            Return RegistryHelper.ExportRegistryToFile(LoadedHive.RegistryPath & "\Environment",
                                                       Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                                                                    LoadedHive.GetBackupFileName("UserEnvVarInformation"))) = 0
        End If
    End Function

    Public Function SaveEnvironmentVariables(MountPath As String, VariableList As List(Of EnvironmentVariable)) As Boolean
        ' Hives are loaded under names with an ID of their own (see RegistryHiveName)
        Dim systemHive As RegistryHiveName = RegistryHiveName.Create("SYSTEM")
        Dim defaultHive As RegistryHiveName = RegistryHiveName.Create("DEFAULT")
        If VariableList Is Nothing Then Return False

        Dim machineVariables As List(Of EnvironmentVariable) = VariableList.Where(Function(variable) variable.Scope = EnvironmentVariable.EnvironmentVariableScope.Machine).ToList(),
            userVariables As List(Of EnvironmentVariable) = VariableList.Where(Function(variable) variable.Scope = EnvironmentVariable.EnvironmentVariableScope.User).ToList()

        Try
            ' An interesting discovery is that environment variables can only really be string or expand string values. Even
            ' if it only contains numeric values, it will be saved as a string.

            If RegistryHelper.LoadRegistryHive(Path.Combine(MountPath, "Windows", "system32", "config", "SYSTEM"), systemHive.RegistryPath) = 0 Then
                ' Back up current system env vars
                If Not ExportCurrentEnvVarInformation(True, systemHive) Then
                    If ThemedMessageBox.MsgBox(LocalizationService.ForSection("EnvVars.Helper")("CurrentInfo.Message"), vbYesNo + vbExclamation, LocalizationService.ForSection("EnvVars.Helper")("BackupSaved.Title")) = MsgBoxResult.No Then
                        RegistryHelper.UnloadRegistryHive(systemHive.RegistryPath)
                        Return False
                    End If
                End If


                Dim defaultControlSet As Integer = RegistryHelper.GetDefaultControlSet(systemHive.KeyName)
                If defaultControlSet > 0 Then
                    ' If we could load the hive, we determine the control set then configure machine vars.
                    For Each machineVariable In machineVariables
                        ' We'll check if we can expand the environment variables contained within the envvar value. If we could expand them,
                        ' then we go with an expand string. Otherwise we'll go with a string
                        Dim expandedValue As String = Environment.ExpandEnvironmentVariables(machineVariable.Value)

                        ' If a variable no longer exists, we remove it
                        If machineVariable.NoLongerExists Then
                            RegistryHelper.RemoveRegistryItem(String.Format(systemHive.RegistryPath & "\ControlSet{0}\Control\Session Manager\Environment", defaultControlSet.ToString().PadLeft(3, "0"c)),
                                                              String.Format("/v {0} /f", Quote & machineVariable.Name & Quote))
                        Else
                            RegistryHelper.AddRegistryItem(New RegistryItem(String.Format(systemHive.RegistryPath & "\ControlSet{0}\Control\Session Manager\Environment",
                                                                                          defaultControlSet.ToString().PadLeft(3, "0"c)),
                                                                                      machineVariable.Name,
                                                                                      If(machineVariable.Value.Equals(expandedValue), RegistryValueKind.String, RegistryValueKind.ExpandString),
                                                                                      machineVariable.Value))

                        End If
                    Next
                End If
                RegistryHelper.UnloadRegistryHive(systemHive.RegistryPath)
            End If

            If RegistryHelper.LoadRegistryHive(Path.Combine(MountPath, "Users", "Default", "NTUSER.DAT"), defaultHive.RegistryPath) = 0 Then
                ' Back up current user env vars
                If Not ExportCurrentEnvVarInformation(False, defaultHive) Then
                    If ThemedMessageBox.MsgBox(LocalizationService.ForSection("EnvVars.Helper")("UserBackup.Message"), vbYesNo + vbExclamation, LocalizationService.ForSection("EnvVars.Helper")("BackupSaved.Title")) = MsgBoxResult.No Then
                        RegistryHelper.UnloadRegistryHive(defaultHive.RegistryPath)
                        Return False
                    End If
                End If

                ' We don't have to determine control sets here
                For Each userVariable In userVariables
                    Dim expandedValue As String = Environment.ExpandEnvironmentVariables(userVariable.Value)

                    ' If a variable no longer exists, we remove it
                    If userVariable.NoLongerExists Then
                        RegistryHelper.RemoveRegistryItem(defaultHive.RegistryPath & "\Environment",
                                                          String.Format("/v {0} /f", Quote & userVariable.Name & Quote))
                    Else
                        RegistryHelper.AddRegistryItem(New RegistryItem(defaultHive.RegistryPath & "\Environment",
                                                                        userVariable.Name,
                                                                        If(userVariable.Value.Equals(expandedValue), RegistryValueKind.String, RegistryValueKind.ExpandString),
                                                                        userVariable.Value))
                    End If
                Next
                RegistryHelper.UnloadRegistryHive(defaultHive.RegistryPath)
            End If

        Catch ex As Exception
            ' Do not leave the hives loaded
            RegistryHelper.UnloadRegistryHive(systemHive.RegistryPath)
            RegistryHelper.UnloadRegistryHive(defaultHive.RegistryPath)
            Return False
        End Try
        Return True
    End Function

End Module
