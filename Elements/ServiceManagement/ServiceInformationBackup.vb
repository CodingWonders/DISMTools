Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Text
Imports System.Xml
Imports System.Xml.Linq
Imports Microsoft.Win32
Imports Microsoft.Win32.SafeHandles

''' <summary>
''' Backs up the services of an image, and their Safe Mode settings, to an XML file, and restores them from it
''' </summary>
''' <remarks>
''' <para>
''' The backup stores every service key with all its values and subkeys, and the keys of the services in SafeBoot\Minimal and
''' SafeBoot\Network. Keys are stored by their names alone, relative to the control set, so a backup does not depend on the name the
''' hive was loaded under (see RegistryHiveName) and can be restored to a hive loaded under any name.
''' </para>
''' <para>
''' Values keep their exact type and data. Strings and numbers are written as text when they can be read back to the same bytes;
''' otherwise (data without a terminating null, characters that are not valid in XML, numbers of a wrong size...) the raw data is
''' written in hexadecimal, with Encoding="Hex". Backups are restored by importing a registry file, and REG adds a terminating null
''' to string data that has none (like when importing a registry file exported from the key), so such data comes back with it.
''' </para>
''' <para>
''' Format:
''' <code>
''' &lt;ServiceInformation Version="1" Created="..." ControlSet="1" Image="..."&gt;
'''   &lt;Services&gt;
'''     &lt;Key Name="AJRouter"&gt;
'''       &lt;Value Name="Start" Type="REG_DWORD"&gt;3&lt;/Value&gt;
'''       &lt;Value Name="DependOnService" Type="REG_MULTI_SZ"&gt;&lt;String&gt;RpcSs&lt;/String&gt;&lt;/Value&gt;
'''       &lt;Value Name="FailureActions" Type="REG_BINARY"&gt;80510100...&lt;/Value&gt;
'''       &lt;Key Name="Parameters"&gt;...&lt;/Key&gt;
'''     &lt;/Key&gt;
'''   &lt;/Services&gt;
'''   &lt;SafeBoot&gt;
'''     &lt;Minimal&gt;&lt;Key Name="AFD"&gt;&lt;Value Name="" Type="REG_SZ"&gt;Driver&lt;/Value&gt;&lt;/Key&gt;&lt;/Minimal&gt;
'''     &lt;Network&gt;...&lt;/Network&gt;
'''   &lt;/SafeBoot&gt;
''' &lt;/ServiceInformation&gt;
''' </code>
''' Keys that could not be read are written with Unreadable="true" and no content. Restoring replaces a key with its backup (removing
''' values and subkeys added after it), unless something in it could not be read; then the backup is written over the key instead.
''' </para>
''' </remarks>
Public NotInheritable Class ServiceInformationBackup

    Private Const FormatVersion As Integer = 1

    Private Const REG_NONE As Integer = 0
    Private Const REG_SZ As Integer = 1
    Private Const REG_EXPAND_SZ As Integer = 2
    Private Const REG_BINARY As Integer = 3
    Private Const REG_DWORD As Integer = 4
    Private Const REG_MULTI_SZ As Integer = 7
    Private Const REG_QWORD As Integer = 11

    Private Const ERROR_SUCCESS As Integer = 0
    Private Const ERROR_MORE_DATA As Integer = 234

    Private Shared ReadOnly TypeNames As New Dictionary(Of Integer, String) From {
        {REG_NONE, "REG_NONE"},
        {REG_SZ, "REG_SZ"},
        {REG_EXPAND_SZ, "REG_EXPAND_SZ"},
        {REG_BINARY, "REG_BINARY"},
        {REG_DWORD, "REG_DWORD"},
        {5, "REG_DWORD_BIG_ENDIAN"},
        {6, "REG_LINK"},
        {REG_MULTI_SZ, "REG_MULTI_SZ"},
        {8, "REG_RESOURCE_LIST"},
        {9, "REG_FULL_RESOURCE_DESCRIPTOR"},
        {10, "REG_RESOURCE_REQUIREMENTS_LIST"},
        {REG_QWORD, "REG_QWORD"}
    }

    Private NotInheritable Class NativeMethods

        Private Sub New()
        End Sub

        <DllImport("advapi32.dll", CharSet:=CharSet.Unicode, ExactSpelling:=True, EntryPoint:="RegQueryValueExW")>
        Shared Function RegQueryValueEx(hKey As SafeRegistryHandle, lpValueName As String, lpReserved As IntPtr, ByRef lpType As Integer,
                                        <[Out]> lpData As Byte(), ByRef lpcbData As Integer) As Integer
        End Function

    End Class

    ''' <summary>
    ''' A registry value with its exact type and data
    ''' </summary>
    Private Structure RawRegistryValue
        Public Name As String
        Public Type As Integer
        Public Data As Byte()
    End Structure

    Private Sub New()
    End Sub

    ''' <summary>
    ''' Gets the file name of a backup: the name of the backup and the date and time (UTC)
    ''' </summary>
    Public Shared Function GetBackupFileName(BackupName As String) As String
        Return String.Format("{0}_{1}.xml", BackupName, Date.UtcNow.ToString("yyyyMMdd-HHmmss"))
    End Function

#Region "Export"

    ''' <summary>
    ''' Backs up the services, and the Safe Mode settings of services, of a loaded SYSTEM hive to an XML file
    ''' </summary>
    ''' <param name="SystemHiveKeyName">The name of the key the hive is loaded under, inside HKEY_LOCAL_MACHINE (RegistryHiveName.KeyName)</param>
    ''' <param name="ControlSet">The control set to back up</param>
    ''' <param name="TargetFile">The XML file to write</param>
    ''' <param name="ImagePath">The mount directory of the image, recorded for reference</param>
    ''' <returns>Whether the backup was written</returns>
    Public Shared Function Export(SystemHiveKeyName As String, ControlSet As Integer, TargetFile As String, Optional ImagePath As String = "") As Boolean
        Dim controlSetPath As String = String.Format("{0}\ControlSet{1}", SystemHiveKeyName, ControlSet.ToString().PadLeft(3, "0"c))
        DynaLog.LogMessage("Backing up service information to " & TargetFile & "...")
        Try
            Dim root As New XElement("ServiceInformation",
                                     New XAttribute("Version", FormatVersion),
                                     New XAttribute("Created", Date.UtcNow.ToString("o")),
                                     New XAttribute("ControlSet", ControlSet),
                                     New XAttribute("Image", If(ImagePath, "")))

            ' The services are essential. If they cannot be read, there is no backup
            Using servicesRk As RegistryKey = Registry.LocalMachine.OpenSubKey(controlSetPath & "\Services", False)
                If servicesRk Is Nothing Then
                    DynaLog.LogMessage("The services key could not be opened.")
                    Return False
                End If
                root.Add(ExportChildKeys(servicesRk, "Services"))
            End Using

            Dim safeBoot As New XElement("SafeBoot")
            For Each safeBootMode As String In {"Minimal", "Network"}
                Using safeBootRk As RegistryKey = Registry.LocalMachine.OpenSubKey(controlSetPath & "\Control\SafeBoot\" & safeBootMode, False)
                    If safeBootRk Is Nothing Then
                        DynaLog.LogMessage("The " & safeBootMode & " Safe Mode key does not exist. Skipping...")
                        safeBoot.Add(New XElement(safeBootMode, New XAttribute("Missing", True)))
                    Else
                        safeBoot.Add(ExportChildKeys(safeBootRk, safeBootMode))
                    End If
                End Using
            Next
            root.Add(safeBoot)

            Dim targetDirectory As String = Path.GetDirectoryName(TargetFile)
            If Not String.IsNullOrEmpty(targetDirectory) AndAlso Not Directory.Exists(targetDirectory) Then Directory.CreateDirectory(targetDirectory)

            Dim settings As New XmlWriterSettings() With {
                .Indent = True,
                .Encoding = New UTF8Encoding(False)
            }
            Using writer As XmlWriter = XmlWriter.Create(TargetFile, settings)
                Dim document As New XDocument(New XDeclaration("1.0", "utf-8", Nothing), root)
                document.Save(writer)
            End Using
            DynaLog.LogMessage("Service information has been backed up.")
            Return True
        Catch ex As Exception
            DynaLog.LogMessage("Could not back up service information. Error message: " & ex.Message)
            Try
                If File.Exists(TargetFile) Then File.Delete(TargetFile)
            Catch
            End Try
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Creates an element with the subkeys of a key
    ''' </summary>
    Private Shared Function ExportChildKeys(ParentKey As RegistryKey, ElementName As String) As XElement
        Dim element As New XElement(ElementName)
        For Each subKeyName As String In ParentKey.GetSubKeyNames()
            element.Add(ExportKey(ParentKey, subKeyName))
        Next
        Return element
    End Function

    ''' <summary>
    ''' Creates a Key element with the values and the subkeys of a key
    ''' </summary>
    Private Shared Function ExportKey(ParentKey As RegistryKey, KeyName As String) As XElement
        Dim element As New XElement("Key")
        SetTextAttribute(element, "Name", KeyName)
        Try
            Using key As RegistryKey = ParentKey.OpenSubKey(KeyName, False)
                If key Is Nothing Then
                    element.Add(New XAttribute("Unreadable", True))
                    Return element
                End If
                For Each valueName As String In key.GetValueNames()
                    Dim value As RawRegistryValue = Nothing
                    If TryReadValue(key, valueName, value) Then
                        element.Add(ExportValue(value))
                    Else
                        Dim unreadableValue As New XElement("Value", New XAttribute("Unreadable", True))
                        SetTextAttribute(unreadableValue, "Name", valueName)
                        element.Add(unreadableValue)
                    End If
                Next
                For Each subKeyName As String In key.GetSubKeyNames()
                    element.Add(ExportKey(key, subKeyName))
                Next
            End Using
        Catch ex As Exception
            DynaLog.LogMessage("Could not read key " & KeyName & ". Error message: " & ex.Message)
            element.RemoveNodes()
            element.Add(New XAttribute("Unreadable", True))
        End Try
        Return element
    End Function

    ''' <summary>
    ''' Reads a value with its exact type and data, which RegistryKey.GetValue does not give for every type
    ''' </summary>
    Private Shared Function TryReadValue(Key As RegistryKey, ValueName As String, ByRef Value As RawRegistryValue) As Boolean
        Dim valueType As Integer = 0, dataSize As Integer = 0
        Dim result As Integer = NativeMethods.RegQueryValueEx(Key.Handle, ValueName, IntPtr.Zero, valueType, Nothing, dataSize)
        If result <> ERROR_SUCCESS AndAlso result <> ERROR_MORE_DATA Then Return False

        ' The value can change between both calls, so try again if it grew
        For attempt As Integer = 1 To 3
            Dim data(Math.Max(dataSize, 0) - 1) As Byte
            Dim readSize As Integer = dataSize
            result = NativeMethods.RegQueryValueEx(Key.Handle, ValueName, IntPtr.Zero, valueType, data, readSize)
            If result = ERROR_SUCCESS Then
                If readSize < data.Length Then Array.Resize(data, readSize)
                Value = New RawRegistryValue() With {.Name = ValueName, .Type = valueType, .Data = data}
                Return True
            ElseIf result = ERROR_MORE_DATA Then
                dataSize = readSize
            Else
                Return False
            End If
        Next
        Return False
    End Function

    ''' <summary>
    ''' Creates a Value element from a value
    ''' </summary>
    Private Shared Function ExportValue(Value As RawRegistryValue) As XElement
        Dim element As New XElement("Value")
        SetTextAttribute(element, "Name", Value.Name)
        element.Add(New XAttribute("Type", GetTypeName(Value.Type)))

        Dim data As Byte() = Value.Data
        Select Case Value.Type
            Case REG_SZ, REG_EXPAND_SZ
                Dim text As String = Nothing
                If TryDecodeString(data, text) AndAlso IsValidXmlText(text) Then
                    element.Value = text
                    Return element
                End If
            Case REG_MULTI_SZ
                Dim strings As String() = Nothing
                If TryDecodeMultiString(data, strings) AndAlso strings.All(Function(s) IsValidXmlText(s)) Then
                    For Each s As String In strings
                        element.Add(New XElement("String", s))
                    Next
                    Return element
                End If
            Case REG_DWORD
                If data.Length = 4 Then
                    element.Value = BitConverter.ToUInt32(data, 0).ToString()
                    Return element
                End If
            Case REG_QWORD
                If data.Length = 8 Then
                    element.Value = BitConverter.ToUInt64(data, 0).ToString()
                    Return element
                End If
            Case Else
                ' Binary and other types are always hexadecimal
                element.Value = ToHex(data)
                Return element
        End Select

        ' The data cannot be written as text and read back to the same bytes
        element.Add(New XAttribute("Encoding", "Hex"))
        element.Value = ToHex(data)
        Return element
    End Function

    ''' <summary>
    ''' Sets an attribute to a text, or to its UTF-16 bytes in hexadecimal (with a [Attribute]Encoding="Hex" attribute) when it has
    ''' characters that are not valid in XML
    ''' </summary>
    Private Shared Sub SetTextAttribute(Element As XElement, AttributeName As String, Text As String)
        If IsValidXmlText(Text) Then
            Element.SetAttributeValue(AttributeName, Text)
        Else
            Element.SetAttributeValue(AttributeName, ToHex(Encoding.Unicode.GetBytes(Text)))
            Element.SetAttributeValue(AttributeName & "Encoding", "Hex")
        End If
    End Sub

    Private Shared Function IsValidXmlText(Text As String) As Boolean
        If Text Is Nothing Then Return True
        Try
            XmlConvert.VerifyXmlChars(Text)
        Catch ex As XmlException
            Return False
        End Try
        ' Carriage returns are normalized when XML is read, so they would not come back
        Return Not Text.Contains(ControlChars.Cr)
    End Function

    ''' <summary>
    ''' Decodes a null-terminated string, only when encoding it again gives the same bytes
    ''' </summary>
    Private Shared Function TryDecodeString(Data As Byte(), ByRef Text As String) As Boolean
        If Data.Length < 2 OrElse Data.Length Mod 2 <> 0 Then Return False
        Dim decoded As String = Encoding.Unicode.GetString(Data, 0, Data.Length - 2)
        If decoded.Contains(ControlChars.NullChar) Then Return False
        If Not EncodeString(decoded).SequenceEqual(Data) Then Return False
        Text = decoded
        Return True
    End Function

    ''' <summary>
    ''' Decodes a list of null-terminated strings ending with an empty string, only when encoding it again gives the same bytes
    ''' </summary>
    Private Shared Function TryDecodeMultiString(Data As Byte(), ByRef Strings As String()) As Boolean
        If Data.Length Mod 2 <> 0 Then Return False
        Dim decoded As String() = New String() {}
        If Data.Length > 2 Then
            If Data.Length < 4 Then Return False
            ' Strip the null of the last string and the empty string ending the list
            decoded = Encoding.Unicode.GetString(Data, 0, Data.Length - 4).Split(ControlChars.NullChar)
        End If
        ' An empty string in the middle would end the list early
        If decoded.Any(Function(s) s = "") Then Return False
        If Not EncodeMultiString(decoded).SequenceEqual(Data) Then Return False
        Strings = decoded
        Return True
    End Function

#End Region

#Region "Restore"

    ''' <summary>
    ''' Restores services, and their Safe Mode settings, from a backup to a loaded SYSTEM hive
    ''' </summary>
    ''' <param name="BackupFile">The XML file of the backup</param>
    ''' <param name="SystemHiveRegistryPath">The full path of the key the hive is loaded under (RegistryHiveName.RegistryPath, such as HKLM\1234567_zSYSTEM)</param>
    ''' <param name="ControlSet">The control set to restore to</param>
    ''' <param name="ServiceNames">The services to restore. All services of the backup are restored when not specified</param>
    ''' <returns>The exit code of importing the backup (0 when it was imported)</returns>
    ''' <remarks>
    ''' The backup is converted to a registry file pointing to the key the hive is loaded under now, which is then imported. Restoring a
    ''' service replaces its key, and its keys in SafeBoot\Minimal and SafeBoot\Network: a service that is not in one of them in the
    ''' backup is removed from it
    ''' </remarks>
    Public Shared Function Restore(BackupFile As String, SystemHiveRegistryPath As String, ControlSet As Integer,
                                   Optional ServiceNames As IEnumerable(Of String) = Nothing) As Integer
        Dim regFile As String = Path.Combine(Path.GetTempPath(), "DT_ServiceRestore_" & Guid.NewGuid().ToString("N") & ".reg")
        Try
            File.WriteAllText(regFile, ConvertToRegFile(BackupFile, SystemHiveRegistryPath, ControlSet, ServiceNames), Encoding.Unicode)
            Return RegistryHelper.ImportRegistryFromFile(regFile)
        Finally
            Try
                If File.Exists(regFile) Then File.Delete(regFile)
            Catch
            End Try
        End Try
    End Function

    ''' <summary>
    ''' Gets the names of the services in a backup
    ''' </summary>
    Public Shared Function GetServiceNames(BackupFile As String) As List(Of String)
        Dim root As XElement = LoadBackup(BackupFile)
        Return root.Element("Services").Elements("Key").Select(Function(key) GetTextAttribute(key, "Name")).ToList()
    End Function

    Private Shared Function LoadBackup(BackupFile As String) As XElement
        Dim root As XElement = XDocument.Load(BackupFile).Root
        If root Is Nothing OrElse root.Name <> "ServiceInformation" OrElse root.Element("Services") Is Nothing Then
            Throw New InvalidDataException("The file is not a service information backup")
        End If
        Dim version As Integer = 0
        If Not Integer.TryParse(CStr(root.Attribute("Version")), version) OrElse version > FormatVersion Then
            Throw New InvalidDataException("The version of the service information backup is not supported")
        End If
        Return root
    End Function

    ''' <summary>
    ''' Converts a backup to the contents of a registry file that restores it to a loaded SYSTEM hive
    ''' </summary>
    ''' <param name="BackupFile">The XML file of the backup</param>
    ''' <param name="SystemHiveRegistryPath">The full path of the key the hive is loaded under (such as HKLM\1234567_zSYSTEM)</param>
    ''' <param name="ControlSet">The control set to restore to</param>
    ''' <param name="ServiceNames">The services to restore. All services of the backup are restored when not specified</param>
    Public Shared Function ConvertToRegFile(BackupFile As String, SystemHiveRegistryPath As String, ControlSet As Integer,
                                            Optional ServiceNames As IEnumerable(Of String) = Nothing) As String
        Dim root As XElement = LoadBackup(BackupFile)
        Dim selectedNames As HashSet(Of String) = If(ServiceNames Is Nothing, Nothing, New HashSet(Of String)(ServiceNames, StringComparer.OrdinalIgnoreCase))

        Dim controlSetPath As String = String.Format("{0}\ControlSet{1}", ExpandRootKey(SystemHiveRegistryPath), ControlSet.ToString().PadLeft(3, "0"c))
        Dim output As New StringBuilder()
        output.AppendLine("Windows Registry Editor Version 5.00")
        output.AppendLine()

        Dim services As List(Of XElement) = root.Element("Services").Elements("Key").
            Where(Function(key) selectedNames Is Nothing OrElse selectedNames.Contains(GetTextAttribute(key, "Name"))).ToList()

        For Each service As XElement In services
            WriteKey(output, controlSetPath & "\Services", service)
        Next

        ' Safe Mode settings of the services restored
        Dim safeBoot As XElement = root.Element("SafeBoot")
        If safeBoot IsNot Nothing Then
            For Each safeBootMode As XElement In safeBoot.Elements()
                Dim missingAttribute As XAttribute = safeBootMode.Attribute("Missing")
                If missingAttribute IsNot Nothing AndAlso CBool(missingAttribute) Then Continue For
                Dim safeBootPath As String = controlSetPath & "\Control\SafeBoot\" & safeBootMode.Name.LocalName
                Dim safeBootKeys As Dictionary(Of String, XElement) = safeBootMode.Elements("Key").
                    GroupBy(Function(key) GetTextAttribute(key, "Name"), StringComparer.OrdinalIgnoreCase).
                    ToDictionary(Function(group) group.Key, Function(group) group.First(), StringComparer.OrdinalIgnoreCase)

                For Each service As XElement In services
                    Dim serviceName As String = GetTextAttribute(service, "Name")
                    If safeBootKeys.ContainsKey(serviceName) Then
                        WriteKey(output, safeBootPath, safeBootKeys(serviceName))
                    Else
                        ' The service was not available in this Safe Mode
                        output.AppendFormat("[-{0}\{1}]", safeBootPath, serviceName).AppendLine().AppendLine()
                    End If
                Next
            Next
        End If

        Return output.ToString()
    End Function

    ''' <summary>
    ''' Writes a key of the backup, with its values and subkeys, to a registry file
    ''' </summary>
    Private Shared Sub WriteKey(Output As StringBuilder, ParentPath As String, Key As XElement)
        Dim keyPath As String = ParentPath & "\" & GetTextAttribute(Key, "Name")

        ' An unreadable key has nothing to restore, and must not be removed
        If IsUnreadable(Key) Then Return

        ' Replace the key with the backup, as long as everything in it could be read. Otherwise, we would lose what we could not back up
        If Not Key.DescendantsAndSelf().Any(AddressOf IsUnreadable) Then
            Output.AppendFormat("[-{0}]", keyPath).AppendLine()
        End If
        Output.AppendFormat("[{0}]", keyPath).AppendLine()

        For Each value As XElement In Key.Elements("Value")
            If IsUnreadable(value) Then Continue For
            Dim valueName As String = GetTextAttribute(value, "Name")
            Dim valueType As Integer = GetTypeFromName(CStr(value.Attribute("Type")))
            Dim data As Byte() = GetValueData(value, valueType)

            Dim nameText As String = If(valueName = "", "@", ControlChars.Quote & EscapeRegString(valueName) & ControlChars.Quote)
            Dim line As String
            If valueType = REG_DWORD AndAlso data.Length = 4 Then
                line = nameText & "=dword:" & BitConverter.ToUInt32(data, 0).ToString("x8")
            ElseIf valueType = REG_BINARY Then
                line = nameText & "=hex:" & ToRegHex(data)
            Else
                ' Everything else is written as raw data of its type, so it comes back exactly as it was
                line = nameText & "=hex(" & valueType.ToString("x") & "):" & ToRegHex(data)
            End If
            Output.AppendLine(WrapRegLine(line))
        Next
        Output.AppendLine()

        For Each subKey As XElement In Key.Elements("Key")
            WriteKey(Output, keyPath, subKey)
        Next
    End Sub

    Private Shared Function IsUnreadable(Element As XElement) As Boolean
        Dim attribute As XAttribute = Element.Attribute("Unreadable")
        Return attribute IsNot Nothing AndAlso CBool(attribute)
    End Function

    ''' <summary>
    ''' Gets the raw data of a Value element
    ''' </summary>
    Private Shared Function GetValueData(Value As XElement, ValueType As Integer) As Byte()
        If CStr(Value.Attribute("Encoding")) = "Hex" Then Return FromHex(Value.Value)
        Select Case ValueType
            Case REG_SZ, REG_EXPAND_SZ
                Return EncodeString(Value.Value)
            Case REG_MULTI_SZ
                Return EncodeMultiString(Value.Elements("String").Select(Function(s) s.Value))
            Case REG_DWORD
                Return BitConverter.GetBytes(UInteger.Parse(Value.Value.Trim()))
            Case REG_QWORD
                Return BitConverter.GetBytes(ULong.Parse(Value.Value.Trim()))
            Case Else
                Return FromHex(Value.Value)
        End Select
    End Function

    Private Shared Function GetTextAttribute(Element As XElement, AttributeName As String) As String
        Dim text As String = If(CStr(Element.Attribute(AttributeName)), "")
        If CStr(Element.Attribute(AttributeName & "Encoding")) = "Hex" Then Return Encoding.Unicode.GetString(FromHex(text))
        Return text
    End Function

    ''' <summary>
    ''' Registry files need the full name of the root key
    ''' </summary>
    Private Shared Function ExpandRootKey(RegistryPath As String) As String
        For Each rootKey In {Tuple.Create("HKLM\", "HKEY_LOCAL_MACHINE\"),
                             Tuple.Create("HKCU\", "HKEY_CURRENT_USER\"),
                             Tuple.Create("HKU\", "HKEY_USERS\"),
                             Tuple.Create("HKCR\", "HKEY_CLASSES_ROOT\"),
                             Tuple.Create("HKCC\", "HKEY_CURRENT_CONFIG\")}
            If RegistryPath.StartsWith(rootKey.Item1, StringComparison.OrdinalIgnoreCase) Then
                Return rootKey.Item2 & RegistryPath.Substring(rootKey.Item1.Length)
            End If
        Next
        Return RegistryPath
    End Function

    Private Shared Function EscapeRegString(Text As String) As String
        Return Text.Replace("\", "\\").Replace(ControlChars.Quote, "\" & ControlChars.Quote)
    End Function

    Private Shared Function ToRegHex(Data As Byte()) As String
        Return String.Join(",", Data.Select(Function(b) b.ToString("x2")))
    End Function

    ''' <summary>
    ''' Splits a long line of a registry file into lines continued with a backslash, like Registry Editor does
    ''' </summary>
    Private Shared Function WrapRegLine(Line As String) As String
        Const MaxLength As Integer = 76
        If Line.Length <= MaxLength Then Return Line
        Dim output As New StringBuilder()
        Dim current As New StringBuilder()
        ' Split only after the commas of the hexadecimal data
        Dim dataStart As Integer = Line.IndexOf(":"c, Line.LastIndexOf("="c)) + 1
        current.Append(Line.Substring(0, dataStart))
        For Each part As String In Line.Substring(dataStart).Split(","c)
            If current.Length + part.Length + 2 > MaxLength AndAlso current.Length > 2 Then
                output.Append(current.ToString()).Append("\").AppendLine()
                current.Clear().Append("  ")
            End If
            current.Append(part).Append(",")
        Next
        If current.Length > 0 Then current.Length -= 1
        output.Append(current.ToString())
        Return output.ToString()
    End Function

#End Region

#Region "Encoding"

    Private Shared Function GetTypeName(ValueType As Integer) As String
        If TypeNames.ContainsKey(ValueType) Then Return TypeNames(ValueType)
        Return ValueType.ToString()
    End Function

    Private Shared Function GetTypeFromName(TypeName As String) As Integer
        Dim known = TypeNames.FirstOrDefault(Function(pair) pair.Value.Equals(TypeName, StringComparison.OrdinalIgnoreCase))
        If known.Value IsNot Nothing Then Return known.Key
        Dim valueType As Integer
        If Integer.TryParse(TypeName, valueType) Then Return valueType
        Throw New InvalidDataException("Unknown registry value type: " & TypeName)
    End Function

    Private Shared Function EncodeString(Text As String) As Byte()
        Return Encoding.Unicode.GetBytes(Text & ControlChars.NullChar)
    End Function

    Private Shared Function EncodeMultiString(Strings As IEnumerable(Of String)) As Byte()
        Dim builder As New StringBuilder()
        For Each s As String In Strings
            builder.Append(s).Append(ControlChars.NullChar)
        Next
        builder.Append(ControlChars.NullChar)
        Return Encoding.Unicode.GetBytes(builder.ToString())
    End Function

    Private Shared Function ToHex(Data As Byte()) As String
        Dim builder As New StringBuilder(Data.Length * 2)
        For Each b As Byte In Data
            builder.Append(b.ToString("x2"))
        Next
        Return builder.ToString()
    End Function

    Private Shared Function FromHex(Hex As String) As Byte()
        Dim digits As String = New String(Hex.Where(Function(c) Not Char.IsWhiteSpace(c)).ToArray())
        If digits.Length Mod 2 <> 0 Then Throw New InvalidDataException("Hexadecimal data has an odd number of digits")
        Dim data(digits.Length \ 2 - 1) As Byte
        For i As Integer = 0 To data.Length - 1
            data(i) = Convert.ToByte(digits.Substring(i * 2, 2), 16)
        Next
        Return data
    End Function

#End Region

End Class
