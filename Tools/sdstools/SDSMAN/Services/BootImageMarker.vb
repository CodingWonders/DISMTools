Imports System.IO
Imports Microsoft.Dism

Namespace Services

    ''' <summary>
    ''' Prepares boot images for a server: puts the SDS marker in DTPE images, and takes the boot files from any image. With it DTPE knows that the computer started from an SDS server; DTPE images
    ''' from DISMTools discs do not have it, because it would keep them from installing from the disc.
    ''' </summary>
    Public NotInheritable Class BootImageMarker

        ''' <summary>startnet.cmd and the SDS helper of DTPE look for this file.</summary>
        Private Shared ReadOnly MarkerPath As String = Path.Combine("Windows", "System32", "__SDS__")
        ''' <summary>wimboot needs these next to the image.</summary>
        Public Shared ReadOnly BootFiles As String() = {"BCD", "boot.sdi"}
        ''' <summary>Only DTPE has it.</summary>
        Private Shared ReadOnly HelperPath As String = Path.Combine("pxehelpers", "sds", "sdshelper.ps1")

        Private Sub New()
        End Sub

        ''' <summary>Adds the marker to a mounted image when it is DTPE and does not have it. True when it was added.</summary>
        Public Shared Function AddTo(mount As String) As Boolean
            Dim marker As String = Path.Combine(mount, MarkerPath)
            If Not File.Exists(Path.Combine(mount, HelperPath)) OrElse File.Exists(marker) Then Return False
            File.WriteAllText(marker, "DISMTools System Deployment Services boot image" & Environment.NewLine)
            Return True
        End Function

        ''' <summary>
        ''' Mounts the first image of a WIM file, adds the marker when it needs it, and copies the boot files that go with the
        ''' image. Needs administrator rights.
        ''' </summary>
        ''' <param name="bootFilesFolder">Gets BCD and boot.sdi. An image without them leaves it empty.</param>
        ''' <param name="progress">Gets 0 to 100.</param>
        Public Shared Sub Prepare(imageFile As String, bootFilesFolder As String, progress As IProgress(Of Integer))
            ' A file that came from a disc is read-only, and would not be mounted for changes.
            File.SetAttributes(imageFile, File.GetAttributes(imageFile) And Not FileAttributes.ReadOnly)
            Dim mount As String = Path.Combine(Path.GetTempPath(), "SdsMarkerMount_" & Guid.NewGuid().ToString("N").Substring(0, 8))
            Directory.CreateDirectory(mount)
            DismApi.Initialize(DismLogLevel.LogErrorsWarnings)
            Try
                Dim mounted As Boolean = False
                Dim changed As Boolean = False
                Try
                    DismApi.MountImage(imageFile, mount, 1, False, Sub(p As DismProgress) Report(progress, 0, p))
                    mounted = True
                    changed = AddTo(mount)
                    Directory.CreateDirectory(bootFilesFolder)
                    For Each name As String In BootFiles
                        Dim source As String = Path.Combine(mount, "Windows", "Boot", "DVD", "EFI", name)
                        If File.Exists(source) Then File.Copy(source, Path.Combine(bootFilesFolder, name), True)
                    Next
                Finally
                    If mounted Then DismApi.UnmountImage(mount, changed, Sub(p As DismProgress) Report(progress, 50, p))
                End Try
            Finally
                DismApi.Shutdown()
                Try
                    ' Not recursive: a folder that still holds a mounted image must never be emptied.
                    Directory.Delete(mount, False)
                Catch ex As IOException
                    Trace.TraceWarning("Could not delete {0}: {1}", mount, ex.Message)
                End Try
            End Try
        End Sub

        Private Shared Sub Report(progress As IProgress(Of Integer), start As Integer, p As DismProgress)
            If p.Total > 0 Then progress.Report(start + Math.Min(50, CInt(p.Current * 50L \ p.Total)))
        End Sub

    End Class

End Namespace
