Imports System.ServiceProcess

Namespace Services

    ''' <summary>
    ''' The WDS service of this machine, for the server preparation wizard. The migration does not
    ''' use it: the SDS server reads WDS (see <see cref="SdsApi.GetWdsStatusAsync"/>), so it works
    ''' from any computer.
    ''' </summary>
    Public NotInheritable Class WdsReader

        ''' <summary>Name of the Windows service of WDS.</summary>
        Public Const ServiceName As String = "WDSServer"

        Private Sub New()
        End Sub

        ''' <summary>True when this machine has the WDS server role and its service is running.</summary>
        Public Shared Function IsWdsServerRunning() As Boolean
            Try
                Using service As New ServiceController(ServiceName)
                    Return service.Status = ServiceControllerStatus.Running
                End Using
            Catch ex As InvalidOperationException
                ' No such service: WDS is not installed.
                Return False
            End Try
        End Function

    End Class

End Namespace
