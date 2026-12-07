Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Names of the options that the host passes to every image operation
    ''' </summary>
    ''' <remarks>Use these constants instead of string literals to avoid typos. Operation-specific keys are declared as constants in each operation class.</remarks>
    Public NotInheritable Class CommonOptionKeys

        Private Sub New()
        End Sub

        ''' <summary>
        ''' The path of the DISM executable to use (String)
        ''' </summary>
        Public Const DismProgram As String = "DismProgram"

        ''' <summary>
        ''' Version information of the DISM executable (FileVersionInfo)
        ''' </summary>
        Public Const DismVersionChecker As String = "DismVersionChecker"

        ''' <summary>
        ''' The initial set of DISM switches built from the program settings: log path, log level, scratch directory, English output (String)
        ''' </summary>
        Public Const BaseArgs As String = "BaseArgs"

        ''' <summary>
        ''' The mount directory, quoted when needed, ready to be passed to /image= (String)
        ''' </summary>
        Public Const TargetImage As String = "TargetImage"

        ''' <summary>
        ''' The mount directory of the image to service (String)
        ''' </summary>
        Public Const MountDir As String = "MountDir"

        ''' <summary>
        ''' The mount directory to open DISM API sessions on (String)
        ''' </summary>
        Public Const MountString As String = "MountString"

        ''' <summary>
        ''' Whether the active installation is being serviced (Boolean)
        ''' </summary>
        Public Const OnlineMgmt As String = "OnlineMgmt"

        ''' <summary>
        ''' Whether an offline installation is being serviced (Boolean)
        ''' </summary>
        Public Const OfflineMgmt As String = "OfflineMgmt"

        ''' <summary>
        ''' The version of the Windows image being serviced, if known (Version)
        ''' </summary>
        Public Const ImageVersion As String = "ImageVersion"

        ''' <summary>
        ''' Whether the program is being debugged (Boolean)
        ''' </summary>
        Public Const IsDebugged As String = "IsDebugged"

        ''' <summary>
        ''' The DISM log level configured in the settings: 1 (errors), 2 (errors and warnings), 3 (errors, warnings and information) (Integer)
        ''' </summary>
        Public Const LogLevel As String = "LogLevel"

        ''' <summary>
        ''' Whether DISM log files are created automatically in the logs folder of the program (Boolean)
        ''' </summary>
        Public Const AutoLogs As String = "AutoLogs"

        ''' <summary>
        ''' The DISM log file configured in the settings, used when AutoLogs is False (String)
        ''' </summary>
        Public Const LogPath As String = "LogPath"

        ''' <summary>
        ''' Whether image operations run quietly (Boolean). When True, /quiet is passed to DISM, which hides information and progress output
        ''' </summary>
        Public Const QuietOperations As String = "QuietOperations"

        ''' <summary>
        ''' Whether the computer must never restart automatically, even when image operations run quietly (Boolean)
        ''' </summary>
        Public Const NoRestart As String = "NoRestart"

        ''' <summary>
        ''' Determines whether an option key is one of the common options
        ''' </summary>
        ''' <param name="Key">The option key</param>
        Public Shared Function IsCommonOption(Key As String) As Boolean
            Select Case Key
                Case DismProgram, DismVersionChecker, BaseArgs, TargetImage, MountDir, MountString, OnlineMgmt, OfflineMgmt,
                     ImageVersion, IsDebugged, LogLevel, AutoLogs, LogPath, QuietOperations, NoRestart
                    Return True
            End Select
            Return False
        End Function

    End Class

End Namespace
