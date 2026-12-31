Option Strict On

Imports System.IO

Namespace Utilities.Mcp

    ''' <summary>
    ''' Turns the MCP server of this window on and off
    ''' </summary>
    Public Module McpService

        Private ReadOnly SyncRoot As New Object()
        Private Server As McpPipeServer

        ''' <summary>
        ''' An MCP client has read data from this window. Raised on a background thread
        ''' </summary>
        Public Event ClientActivity As EventHandler

        ''' <summary>
        ''' Whether MCP clients can connect to this window
        ''' </summary>
        Public ReadOnly Property IsRunning As Boolean
            Get
                SyncLock SyncRoot
                    Return Server IsNot Nothing
                End SyncLock
            End Get
        End Property

        ''' <summary>
        ''' Lets MCP clients connect to this window. Does nothing if they already can
        ''' </summary>
        Public Sub Start()
            SyncLock SyncRoot
                If Server IsNot Nothing Then Exit Sub
                Try
                    Server = New McpPipeServer(New McpSnapshotProvider(), Sub() RaiseEvent ClientActivity(Nothing, EventArgs.Empty))
                    Server.Start()
                Catch ex As Exception
                    DynaLog.LogMessage("Could not start the MCP server. Error message: " & ex.Message)
                    Server = Nothing
                End Try
            End SyncLock
        End Sub

        ''' <summary>
        ''' Disconnects MCP clients and stops accepting them
        ''' </summary>
        Public Sub [Stop]()
            SyncLock SyncRoot
                If Server Is Nothing Then Exit Sub
                Server.Stop()
                Server = Nothing
                McpPlanStore.CancelWaiting("The MCP server was turned off.")
            End SyncLock
        End Sub

        ''' <summary>
        ''' The helper that MCP clients start to connect to this copy of the program
        ''' </summary>
        Public ReadOnly Property HelperPath As String
            Get
                Return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tools", "mcp", "DISMTools.Mcp.exe")
            End Get
        End Property

        ''' <summary>
        ''' Gets the configuration that MCP clients need to connect to this copy of the program, to be copied to the clipboard
        ''' </summary>
        Public Function GetClientConfiguration(Optional Format As McpConfigurationFormat = McpConfigurationFormat.McpServersJson) As String
            Return McpClient.GetConfiguration(Format, HelperPath)
        End Function

    End Module

End Namespace
