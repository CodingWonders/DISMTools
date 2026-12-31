Imports System.Runtime.InteropServices

''' <summary>
''' Window helpers taken from DISMTools (Utilities\WindowHelper.vb): the dark title bar, which the theme needs, and the
''' logical-to-physical pixel scaling used for DPI awareness
''' </summary>
Public Class WindowHelper

    Friend NotInheritable Class NativeMethods

        Private Sub New()
        End Sub

        <DllImport("dwmapi.dll")>
        Public Shared Function DwmSetWindowAttribute(hwnd As IntPtr, attr As Integer, ByRef attrValue As Integer, attrSize As Integer) As Integer
        End Function

    End Class

    ' DWMAPI Constants
    Const DWMWA_USE_IMMERSIVE_DARK_MODE As Integer = 20

    Const DARKMODE_MINMAJOR As Integer = 10
    Const DARKMODE_MINMINOR As Integer = 0
    Const DARKMODE_MINBUILD As Integer = 18362

    Public Shared Function GetWindowHandle(ctrl As Control) As IntPtr
        Return ctrl.Handle
    End Function

    Public Shared Sub ToggleDarkTitleBar(hwnd As IntPtr, darkMode As Boolean)
        Dim attribute As Integer = If(darkMode, 1, 0)
        If Not IsWindowsVersionOrGreater(DARKMODE_MINMAJOR, DARKMODE_MINMINOR, DARKMODE_MINBUILD) Then Exit Sub
        NativeMethods.DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE, attribute, 4)
    End Sub

    ''' <summary>Determines whether this is Windows 10, Windows Server 2016 or a later version</summary>
    Public Shared Function IsWindows10OrLater() As Boolean
        Return IsWindowsVersionOrGreater(10, 0, 0)
    End Function

    Private Shared Function IsWindowsVersionOrGreater(majorVersion As Integer, minorVersion As Integer, buildNumber As Integer) As Boolean
        Dim version As Version = Environment.OSVersion.Version
        Return version.Major > majorVersion OrElse (version.Major = majorVersion AndAlso version.Minor > minorVersion) OrElse (version.Major = majorVersion AndAlso version.Minor = minorVersion AndAlso version.Build >= buildNumber)
    End Function

#Region "DPI scaling"

    ' The application is system DPI aware (see app.manifest), so the DPI cannot change while it runs: it is read once.
    ' DISMTools reads it from a new control's graphics on every call; the screen's device context gives the same value
    ' without creating a window each time.
    Private Shared _systemDpiX As Single = 0

    Private Shared ReadOnly Property SystemDpiX As Single
        Get
            If _systemDpiX <= 0 Then
                Using g As Graphics = Graphics.FromHwnd(IntPtr.Zero)
                    _systemDpiX = g.DpiX
                End Using
            End If
            Return _systemDpiX
        End Get
    End Property

    ''' <summary>
    ''' Converts a size in logical pixels (as laid out at 96 DPI, 100%) to physical pixels at the system DPI
    ''' </summary>
    ''' <param name="px">The size at 96 DPI</param>
    ''' <returns>The size at the system DPI</returns>
    Public Shared Function ScaleLogical(px As Integer) As Integer
        Return CInt(px * (SystemDpiX / 96.0))
    End Function

    Public Shared Function ScalePositionLogical(posX As Integer, posY As Integer) As Point
        Return New Point(ScaleLogical(posX), ScaleLogical(posY))
    End Function

    Public Shared Function ScaleSizeLogical(width As Integer, height As Integer) As Size
        Return New Size(ScaleLogical(width), ScaleLogical(height))
    End Function

    ''' <summary>
    ''' Converts padding in logical pixels to physical pixels at the system DPI
    ''' </summary>
    ''' <remarks>Not in DISMTools: WinForms does not scale padding and margins set after a form has been scaled</remarks>
    Public Shared Function ScalePaddingLogical(left As Integer, top As Integer, right As Integer, bottom As Integer) As Padding
        Return New Padding(ScaleLogical(left), ScaleLogical(top), ScaleLogical(right), ScaleLogical(bottom))
    End Function

    ''' <summary>
    ''' Gets the system scale as a percentage (100 at 96 DPI, 150 at 144 DPI)
    ''' </summary>
    Public Shared Function GetSystemDpi() As Single
        Return CSng(ScaleLogical(100))
    End Function

#End Region

End Class
