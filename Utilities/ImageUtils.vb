Imports DISMTools.Elements.Contemporaneus
Imports Microsoft.Dism
Imports System.Threading
Imports System.Threading.Tasks

Public Class ImageUtils

    Private Shared ReadOnly MountedImageDetectionSemaphore As New SemaphoreSlim(1, 1)
    Private Shared _lastDetectionSucceeded As Nullable(Of Boolean)

    ''' <summary>
    ''' Whether the last call to GetMountedImages worked, as it also returns an empty list when it fails. Nothing if no call has ended yet
    ''' </summary>
    Public Shared ReadOnly Property LastDetectionSucceeded As Nullable(Of Boolean)
        Get
            Return _lastDetectionSucceeded
        End Get
    End Property

    ''' <summary>
    ''' Gets the images that are mounted in a system.
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Async Function GetMountedImages() As Task(Of List(Of WindowsImage))
        Await MountedImageDetectionSemaphore.WaitAsync()
        Dim succeeded As Boolean = False
        Try
            Return Await Task.Run(Function()
                                      Dim mountedImages As New List(Of WindowsImage)
                                      Dim apiInitialized As Boolean = False
                                      Try
                                          DismApi.Initialize(DismLogLevel.LogErrors, Application.StartupPath & "\logs\dism.log")
                                          apiInitialized = True
                                          Dim mountedImgs As DismMountedImageInfoCollection = DismApi.GetMountedImages()
                                          For Each imageInfo As DismMountedImageInfo In mountedImgs
                                              mountedImages.Add(New WindowsImage(imageInfo.ImageFilePath, imageInfo.ImageIndex, imageInfo.MountPath, imageInfo.MountStatus, imageInfo.MountMode))
                                          Next
                                          succeeded = True
                                      Catch ex As Exception
                                          DynaLog.LogMessage("Could not detect mounted images. Error message: " & ex.Message)
                                      Finally
                                          If apiInitialized Then
                                              Try
                                                  DismApi.Shutdown()
                                              Catch ex As Exception
                                                  ' ignore
                                              End Try
                                          End If
                                      End Try
                                      Return mountedImages
                                  End Function)
        Finally
            _lastDetectionSucceeded = succeeded
            MountedImageDetectionSemaphore.Release()
        End Try
    End Function

End Class
