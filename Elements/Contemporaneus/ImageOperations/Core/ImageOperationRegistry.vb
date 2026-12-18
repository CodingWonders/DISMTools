Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' The list of modular image operations, by operation number
    ''' </summary>
    ''' <remarks>
    ''' To register an operation, add an entry with its operation number (the same one ProgressPanel uses) and a function
    ''' that creates a new instance. A new instance is created every time an operation runs, so operations never share state.
    ''' Steps whose operation number is not registered fail with a NotSupportedException.
    ''' </remarks>
    Public Module ImageOperationRegistry

        Private ReadOnly OperationFactories As New Dictionary(Of Integer, Func(Of ImageOperation)) From {
            {0, Function() New CreateProjectIO()},
            {1, Function() New AppendImageIO()},
            {2, Function() New ApplyFfuImageIO()},
            {3, Function() New ApplyImageIO()},
            {5, Function() New CaptureFfuImageIO()},
            {6, Function() New CaptureImageIO()},
            {7, Function() New CleanupMountpointsIO()},
            {8, Function() New CommitImageIO()},
            {9, Function() New RemoveVolumeImagesIO()},
            {10, Function() New ExportImageIO()},
            {15, Function() New MountImageIO()},
            {16, Function() New OptimizeFfuImageIO()},
            {17, Function() New OptimizeImageIO()},
            {18, Function() New RemountImageIO()},
            {19, Function() New SplitFfuImageIO()},
            {20, Function() New SplitImageIO()},
            {21, Function() New UnmountImageIO()},
            {26, Function() New AddPackagesIO()},
            {27, Function() New RemovePackagesIO()},
            {30, Function() New EnableFeaturesIO()},
            {31, Function() New DisableFeaturesIO()},
            {32, Function() New CleanupImageIO()},
            {33, Function() New AddProvisioningPackageIO()},
            {37, Function() New AddProvisionedAppxPackagesIO()},
            {38, Function() New RemoveProvisionedAppxPackagesIO()},
            {60, Function() New SetKeyboardLayeredDriverIO()},
            {64, Function() New AddCapabilitiesIO()},
            {68, Function() New RemoveCapabilitiesIO()},
            {71, Function() New SetImageEditionIO()},
            {72, Function() New SetProductKeyIO()},
            {75, Function() New AddDriversIO()},
            {76, Function() New RemoveDriversIO()},
            {77, Function() New ExportDriversIO()},
            {78, Function() New ImportDriversIO()},
            {79, Function() New ApplyUnattendIO()},
            {83, Function() New SetScratchSpaceIO()},
            {84, Function() New SetTargetPathIO()},
            {86, Function() New InitiateOSUninstallIO()},
            {87, Function() New RemoveOSUninstallIO()},
            {88, Function() New SetOSUninstallWindowIO()},
            {980, Function() New SetServiceSettingsIO()},
            {991, Function() New ConvertImageIO()},
            {992, Function() New MergeSwmIO()},
            {996, Function() New SwitchIndexesIO()},
            {998, Function() New ReplaceFfuFileIO()}
        }

        ''' <summary>
        ''' Determines whether an operation number has a modular implementation
        ''' </summary>
        ''' <param name="OperationNumber">The operation number</param>
        Public Function IsRegistered(OperationNumber As Integer) As Boolean
            Return OperationFactories.ContainsKey(OperationNumber)
        End Function

        ''' <summary>
        ''' Creates a new instance of the operation registered with the specified number
        ''' </summary>
        ''' <param name="OperationNumber">The operation number</param>
        ''' <returns>A new operation, or Nothing if the operation number is not registered</returns>
        Public Function Create(OperationNumber As Integer) As ImageOperation
            If Not IsRegistered(OperationNumber) Then Return Nothing
            Return OperationFactories(OperationNumber).Invoke()
        End Function

        ''' <summary>
        ''' Gets the operation numbers that have a modular implementation
        ''' </summary>
        Public Function GetRegisteredOperationNumbers() As List(Of Integer)
            Dim operationNumbers As New List(Of Integer)(OperationFactories.Keys)
            operationNumbers.Sort()
            Return operationNumbers
        End Function

    End Module

End Namespace
