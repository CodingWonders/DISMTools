Imports Microsoft.Win32
Imports System.Reflection

''' <summary>
''' The accent color the user picked in Windows, with the darker and lighter shades Windows makes from it. Windows 10,
''' Windows 11 and the Server versions based on them have one; on older versions Read returns Nothing
''' </summary>
Public NotInheritable Class SystemAccent

    Private Const ShadeCount As Integer = 7
    Private Const BaseShade As Integer = 3

    ' Windows.UI.ViewManagement.UIColorType: AccentDark3 = 2 ... Accent = 5 ... AccentLight3 = 8
    Private Const FirstUIColorType As Integer = 2

    ''' <summary>From the darkest shade to the lightest one, with the accent color itself in the middle</summary>
    Private ReadOnly m_shades As Color()

    Private Sub New(shades As Color())
        m_shades = shades
    End Sub

    ''' <summary>
    ''' Gets the accent color (0) or one of its shades
    ''' </summary>
    ''' <param name="offset">From -3 (darkest) to 3 (lightest)</param>
    Public Function Shade(offset As Integer) As Color
        Return m_shades(BaseShade + offset)
    End Function

    ''' <summary>Determines whether two accents, either of which can be Nothing, have the same colors</summary>
    Public Shared Function AreSame(a As SystemAccent, b As SystemAccent) As Boolean
        If a Is Nothing OrElse b Is Nothing Then Return a Is b
        Return a.m_shades.SequenceEqual(b.m_shades)
    End Function

    ''' <summary>
    ''' Reads the current accent color of Windows
    ''' </summary>
    ''' <returns>The accent, or Nothing when this version of Windows has none or it cannot be read</returns>
    Public Shared Function Read() As SystemAccent
        If Not WindowHelper.IsWindows10OrLater() Then Return Nothing
        Dim shades As Color() = ReadFromUISettings()
        If shades Is Nothing Then shades = ReadFromRegistry()
        Return If(shades Is Nothing, Nothing, New SystemAccent(shades))
    End Function

    ''' <summary>
    ''' Asks the Windows Runtime (UISettings), which also knows the default when the user never picked a color. It is
    ''' called by reflection, so the project does not need a reference to the Windows metadata
    ''' </summary>
    Private Shared Function ReadFromUISettings() As Color()
        Try
            Dim settingsType As Type = Type.GetType("Windows.UI.ViewManagement.UISettings, Windows, ContentType=WindowsRuntime", False)
            Dim colorTypeEnum As Type = Type.GetType("Windows.UI.ViewManagement.UIColorType, Windows, ContentType=WindowsRuntime", False)
            If settingsType Is Nothing OrElse colorTypeEnum Is Nothing Then Return Nothing
            Dim settings As Object = Activator.CreateInstance(settingsType)
            Dim getColorValue As MethodInfo = settingsType.GetMethod("GetColorValue")
            Dim shades(ShadeCount - 1) As Color
            For i As Integer = 0 To ShadeCount - 1
                Dim value As Object = getColorValue.Invoke(settings, New Object() {[Enum].ToObject(colorTypeEnum, FirstUIColorType + i)})
                shades(i) = Color.FromArgb(ReadChannel(value, "R"), ReadChannel(value, "G"), ReadChannel(value, "B"))
            Next
            Return shades
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    Private Shared Function ReadChannel(value As Object, name As String) As Integer
        Return Convert.ToInt32(value.GetType().GetProperty(name).GetValue(value, Nothing))
    End Function

    ''' <summary>Reads the palette Explorer saves: red, green, blue and an unused byte per shade, lightest first</summary>
    Private Shared Function ReadFromRegistry() As Color()
        Try
            Using accentRk As RegistryKey = Registry.CurrentUser.OpenSubKey("Software\Microsoft\Windows\CurrentVersion\Explorer\Accent", False)
                If accentRk Is Nothing Then Return Nothing
                Dim palette As Byte() = TryCast(accentRk.GetValue("AccentPalette"), Byte())
                If palette Is Nothing OrElse palette.Length < ShadeCount * 4 Then Return Nothing
                Dim shades(ShadeCount - 1) As Color
                For i As Integer = 0 To ShadeCount - 1
                    Dim start As Integer = (ShadeCount - 1 - i) * 4
                    shades(i) = Color.FromArgb(palette(start), palette(start + 1), palette(start + 2))
                Next
                Return shades
            End Using
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

End Class
