Namespace Elements.DriverPacks

    ''' <summary>
    ''' Where a driver folder that was extracted from a driver pack came from. Extracted folders are temporary, so the change history
    ''' records the pack and the driver instead, which lets presets pack the driver again later
    ''' </summary>
    Public Class DriverPackSource

        ''' <summary>
        ''' The folder the driver was extracted to
        ''' </summary>
        Public Property Folder As String = ""

        ''' <summary>
        ''' The driver pack (.dtdrvpak) the driver came from
        ''' </summary>
        Public Property PackFile As String = ""

        ''' <summary>
        ''' The ID of the driver in the pack
        ''' </summary>
        Public Property DriverId As Integer

        Public Sub New()
        End Sub

        Public Sub New(Folder As String, PackFile As String, DriverId As Integer)
            Me.Folder = Folder
            Me.PackFile = PackFile
            Me.DriverId = DriverId
        End Sub

        ''' <summary>
        ''' Gets the name of the folder a driver of a pack is extracted to, inside the DRIVERS folder of the pack
        ''' </summary>
        Public Shared Function GetDriverFolderName(DriverId As Integer) As String
            Return String.Format("DRV_{0}", DriverId.ToString().PadLeft(10, "0"c))
        End Function

    End Class

End Namespace
