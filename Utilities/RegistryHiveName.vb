Imports System.IO

''' <summary>
''' The name a registry hive of an image is loaded under, in HKEY_LOCAL_MACHINE: an ID, an underscore, a "z", and the name of the hive
''' (such as 1234567_zSYSTEM)
''' </summary>
''' <remarks>
''' The ID keeps hives loaded by different parts of the program (the registry control panel, service management, environment variable
''' management...) from colliding with each other, or with hives left loaded by something else. Backups exported from a hive loaded under
''' such a name contain it, so their file names carry the same ID
''' </remarks>
Public Class RegistryHiveName

    Private Shared ReadOnly IdGenerator As New Random()
    Private Shared ReadOnly IdLock As New Object()

    Private ReadOnly hiveId As Integer
    Private ReadOnly hiveFileName As String

    ''' <summary>
    ''' The ID of the hive
    ''' </summary>
    Public ReadOnly Property Id As Integer
        Get
            Return hiveId
        End Get
    End Property

    ''' <summary>
    ''' The name of the hive, such as SYSTEM or DEFAULT
    ''' </summary>
    Public ReadOnly Property HiveName As String
        Get
            Return hiveFileName
        End Get
    End Property

    ''' <summary>
    ''' The name of the key the hive is loaded under, inside HKEY_LOCAL_MACHINE (such as 1234567_zSYSTEM). Use it with Registry.LocalMachine
    ''' and RegistryHelper.GetDefaultControlSet
    ''' </summary>
    Public ReadOnly Property KeyName As String
        Get
            Return GetKeyName(hiveId, hiveFileName)
        End Get
    End Property

    ''' <summary>
    ''' The full path of the key the hive is loaded under (such as HKLM\1234567_zSYSTEM). Use it with the REG-based functions of RegistryHelper
    ''' </summary>
    Public ReadOnly Property RegistryPath As String
        Get
            Return "HKLM\" & KeyName
        End Get
    End Property

    ''' <summary>
    ''' Creates the name of a hive with the specified ID
    ''' </summary>
    Public Sub New(Id As Integer, HiveName As String)
        hiveId = Id
        hiveFileName = HiveName
    End Sub

    ''' <summary>
    ''' Creates the name of a hive with a new ID
    ''' </summary>
    ''' <param name="HiveName">The name of the hive, such as SYSTEM or DEFAULT</param>
    Public Shared Function Create(HiveName As String) As RegistryHiveName
        Return New RegistryHiveName(NewId(), HiveName)
    End Function

    ''' <summary>
    ''' Gets a new ID for loading hives
    ''' </summary>
    Public Shared Function NewId() As Integer
        SyncLock IdLock
            Return IdGenerator.Next()
        End SyncLock
    End Function

    ''' <summary>
    ''' Gets the name of the key a hive is loaded under, inside HKEY_LOCAL_MACHINE
    ''' </summary>
    ''' <param name="Id">The ID</param>
    ''' <param name="HiveName">The name of the hive. Spaces and characters that are not valid in file names are trimmed</param>
    Public Shared Function GetKeyName(Id As Integer, HiveName As String) As String
        Dim invalidChars As New List(Of Char) From {" "c}
        invalidChars.AddRange(Path.GetInvalidFileNameChars())
        Return Id & "_z" & If(HiveName, "").Trim(invalidChars.ToArray())
    End Function

    ''' <summary>
    ''' Gets the file name of a backup exported from this hive: the name of the backup, the ID, and the date and time (UTC)
    ''' </summary>
    ''' <param name="BackupName">The name of the backup, such as CurrentServiceInformation</param>
    Public Function GetBackupFileName(BackupName As String) As String
        Return String.Format("{0}_{1}_{2}.reg", BackupName, hiveId, Date.UtcNow.ToString("yyyyMMdd-HHmmss"))
    End Function

    Public Overrides Function ToString() As String
        Return RegistryPath
    End Function

End Class
