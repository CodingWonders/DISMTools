Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' What an image operation changes, for the change history of a project (see ImageOperation.ChangeTarget)
    ''' </summary>
    Public Enum ImageChangeTarget As Integer
        ''' <summary>
        ''' The operation does not change the image of the project. It is not recorded
        ''' </summary>
        None = 0
        ''' <summary>
        ''' The operation changes the image mounted at its mount directory (ImageOperation.GetChangeMountDirectory). It is recorded when that is the mount directory of the project
        ''' </summary>
        ServicedImage = 1
        ''' <summary>
        ''' The operation mounts an image (ImageOperation.GetChangeImage), which becomes the image of the project
        ''' </summary>
        MountedImage = 2
    End Enum

End Namespace
