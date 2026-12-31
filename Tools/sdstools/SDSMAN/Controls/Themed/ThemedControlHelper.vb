Imports System.ComponentModel
Imports System.Drawing.Drawing2D
Imports System.Reflection
Imports System.Runtime.InteropServices

''' <summary>
''' Shared helpers used by the themed WinForms controls (ThemedLabel, ThemedButton, ...)
''' </summary>
''' <remarks>
''' Code in this module must stay compatible with Visual Studio 2012 (VB 11), and must never touch
''' <see cref="ThemeHelper.CurrentTheme"/> while running in the Windows Forms designer
''' </remarks>
Public NotInheritable Class ThemedControlHelper

    Private Shared _paintEventKey As Object
    Private Shared _paintEventKeyResolved As Boolean

    Private Sub New()
    End Sub

#Region "Design mode and theme access"

    ''' <summary>
    ''' Determines whether a control is being hosted by the Windows Forms designer
    ''' </summary>
    ''' <param name="ctrl">The control to check</param>
    ''' <returns>True if the control (or any of its parents) is sited in a designer</returns>
    Public Shared Function IsDesignMode(ctrl As Control) As Boolean
        If LicenseManager.UsageMode = LicenseUsageMode.Designtime Then Return True
        Dim current As Control = ctrl
        While current IsNot Nothing
            If current.Site IsNot Nothing AndAlso current.Site.DesignMode Then Return True
            current = current.Parent
        End While
        Return False
    End Function

    ''' <summary>
    ''' Gets the current theme, or Nothing if no theme is available
    ''' </summary>
    Friend Shared Function GetTheme() As Theme
        Try
            Return ThemeHelper.CurrentTheme
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    ''' <summary>
    ''' Determines whether a theme can be used to paint a control
    ''' </summary>
    ''' <param name="ctrl">The control to paint</param>
    Public Shared Function HasTheme(ctrl As Control) As Boolean
        If IsDesignMode(ctrl) Then Return False
        Return GetTheme() IsNot Nothing
    End Function

    ''' <summary>
    ''' Determines whether a control should be painted with the dark look
    ''' </summary>
    ''' <param name="ctrl">The control to paint</param>
    Public Shared Function IsDarkMode(ctrl As Control) As Boolean
        If Not HasTheme(ctrl) Then Return False
        Return GetTheme().IsDark
    End Function

#End Region

#Region "Colors"

    ''' <summary>
    ''' Gets the foreground color for disabled controls
    ''' </summary>
    Public Shared Function DisabledForeColor() As Color
        Dim t As Theme = GetTheme()
        If t Is Nothing OrElse t.DisabledForegroundColor = Color.Empty Then Return SystemColors.GrayText
        Return t.DisabledForegroundColor
    End Function

    ''' <summary>
    ''' Gets the main foreground color of the theme
    ''' </summary>
    Public Shared Function ThemeForeColor() As Color
        Dim t As Theme = GetTheme()
        If t Is Nothing Then Return SystemColors.ControlText
        Return t.ForegroundColor
    End Function

    ''' <summary>
    ''' Blends two colors
    ''' </summary>
    ''' <param name="a">The first color</param>
    ''' <param name="b">The second color</param>
    ''' <param name="amount">How much of the second color to use, from 0 to 1</param>
    Public Shared Function BlendColors(a As Color, b As Color, amount As Double) As Color
        If amount < 0 Then amount = 0
        If amount > 1 Then amount = 1
        Return Color.FromArgb(255,
                              CInt(a.R + (CInt(b.R) - a.R) * amount),
                              CInt(a.G + (CInt(b.G) - a.G) * amount),
                              CInt(a.B + (CInt(b.B) - a.B) * amount))
    End Function

    ''' <summary>
    ''' Blends the section background towards the foreground color. Dark and light themes use different amounts, because
    ''' the same amount of foreground looks much stronger on a light background
    ''' </summary>
    Private Shared Function FaceBlend(darkAmount As Double, lightAmount As Double) As Color
        Dim t As Theme = GetTheme()
        If t Is Nothing Then Return SystemColors.Control
        Return BlendColors(t.SectionBackgroundColor, t.ForegroundColor, If(t.IsDark, darkAmount, lightAmount))
    End Function

    ''' <summary>The face color of themed controls (buttons, check boxes, spin buttons...)</summary>
    Public Shared Function ControlFace() As Color
        Return FaceBlend(0.1, 0.05)
    End Function

    ''' <summary>The face color of themed controls when the mouse is over them</summary>
    Public Shared Function ControlFaceHover() As Color
        Return FaceBlend(0.16, 0.1)
    End Function

    ''' <summary>The face color of themed controls when they are pressed</summary>
    Public Shared Function ControlFacePressed() As Color
        Return FaceBlend(0.05, 0.15)
    End Function

    ''' <summary>The face color of themed controls when they are disabled</summary>
    Public Shared Function ControlFaceDisabled() As Color
        Return FaceBlend(0.05, 0.03)
    End Function

    ''' <summary>The border color of themed controls</summary>
    Public Shared Function ControlBorder() As Color
        Return FaceBlend(0.28, 0.3)
    End Function

    ''' <summary>The accent color used for default/focus borders and checked glyphs</summary>
    Public Shared Function AccentColor() As Color
        Dim t As Theme = GetTheme()
        If t Is Nothing OrElse t.AccentColors Is Nothing OrElse t.AccentColors.Length = 0 Then Return SystemColors.Highlight
        If t.AccentColors.Length > 1 Then Return t.AccentColors(1)
        Return t.AccentColors(0)
    End Function

    ''' <summary>The color of glyphs drawn on top of the accent color (check marks, for example)</summary>
    Public Shared Function GlyphForeground() As Color
        Return ContrastingForeColor(AccentColor())
    End Function

    ''' <summary>
    ''' Gets black or white, whichever is more readable on a background color
    ''' </summary>
    Public Shared Function ContrastingForeColor(background As Color) As Color
        Dim brightness As Double = (0.299 * background.R) + (0.587 * background.G) + (0.114 * background.B)
        Return If(brightness >= 150, Color.Black, Color.White)
    End Function

    ''' <summary>
    ''' Gets the colors of selected items in lists (list boxes, list views, tree views): the accent color,
    ''' the same one checked controls use, with a readable text color
    ''' </summary>
    ''' <param name="background">The background color of the list</param>
    ''' <param name="focused">Whether the list has the focus. Unfocused lists use a softer accent</param>
    ''' <param name="enabled">Whether the list is enabled</param>
    ''' <param name="selectionBack">The background color of selected items</param>
    ''' <param name="selectionFore">The text color of selected items</param>
    Public Shared Sub GetSelectionColors(background As Color, focused As Boolean, enabled As Boolean, ByRef selectionBack As Color, ByRef selectionFore As Color)
        Dim accent As Color = AccentColor()
        If Not enabled Then
            selectionBack = BlendColors(accent, background, 0.65)
            selectionFore = DisabledForeColor()
        ElseIf focused Then
            selectionBack = accent
            selectionFore = ContrastingForeColor(selectionBack)
        Else
            selectionBack = BlendColors(accent, background, 0.4)
            selectionFore = ContrastingForeColor(selectionBack)
        End If
    End Sub

#End Region

#Region "Geometry"

    ''' <summary>
    ''' Scales a value designed for 96 DPI to the DPI of a graphics surface
    ''' </summary>
    Public Shared Function ScaleForDpi(pixels As Integer, g As Graphics) As Integer
        Return CInt(Math.Round(pixels * g.DpiX / 96.0F))
    End Function

    <StructLayout(LayoutKind.Sequential, CharSet:=CharSet.Unicode)>
    Private Structure OSVERSIONINFOEX
        Public dwOSVersionInfoSize As Integer
        Public dwMajorVersion As Integer
        Public dwMinorVersion As Integer
        Public dwBuildNumber As Integer
        Public dwPlatformId As Integer
        <MarshalAs(UnmanagedType.ByValTStr, SizeConst:=128)>
        Public szCSDVersion As String
        Public wServicePackMajor As UShort
        Public wServicePackMinor As UShort
        Public wSuiteMask As UShort
        Public wProductType As Byte
        Public wReserved As Byte
    End Structure

    <DllImport("ntdll.dll")>
    Private Shared Function RtlGetVersion(ByRef versionInfo As OSVERSIONINFOEX) As Integer
    End Function

    ''' <summary>The first Windows build that rounds window corners (Windows 11)</summary>
    Private Const RoundedCornersMinBuild As Integer = 22000

    ''' <summary>-1 = not determined yet, 0 = square corners, 1 = rounded corners</summary>
    Private Shared _roundedCorners As Integer = -1

    ''' <summary>
    ''' Determines whether the operating system is a build of Windows 10, or a later one
    ''' </summary>
    ''' <remarks>
    ''' RtlGetVersion is used because Environment.OSVersion can report an older version to applications that do not
    ''' declare support for newer versions of Windows in their manifest
    ''' </remarks>
    Public Shared Function IsWindowsBuildOrLater(build As Integer) As Boolean
        Try
            Dim info As New OSVERSIONINFOEX()
            info.dwOSVersionInfoSize = Marshal.SizeOf(GetType(OSVERSIONINFOEX))
            If RtlGetVersion(info) <> 0 Then Return False
            Return info.dwMajorVersion > 10 OrElse (info.dwMajorVersion = 10 AndAlso info.dwBuildNumber >= build)
        Catch ex As Exception
            Return Environment.OSVersion.Version.Major >= 10 AndAlso Environment.OSVersion.Version.Build >= build
        End Try
    End Function

    ''' <summary>
    ''' Determines whether the operating system uses rounded corners (Windows 11 and later). Controls are only drawn
    ''' with rounded corners there, so they match the rest of the system
    ''' </summary>
    Public Shared Function UseRoundedCorners() As Boolean
        If _roundedCorners < 0 Then _roundedCorners = If(IsWindowsBuildOrLater(RoundedCornersMinBuild), 1, 0)
        Return _roundedCorners = 1
    End Function

    ''' <summary>
    ''' Creates a path for a rounded rectangle. On systems without rounded corners (before Windows 11), the rectangle is square
    ''' </summary>
    ''' <param name="rect">The bounds of the rectangle</param>
    ''' <param name="radius">The corner radius</param>
    Public Shared Function RoundedRect(rect As Rectangle, radius As Integer) As GraphicsPath
        Dim path As New GraphicsPath()
        If Not UseRoundedCorners() Then radius = 0
        Dim diameter As Integer = Math.Min(radius * 2, Math.Min(rect.Width, rect.Height))
        If diameter <= 0 Then
            path.AddRectangle(rect)
            Return path
        End If
        Dim arc As New Rectangle(rect.X, rect.Y, diameter, diameter)
        path.AddArc(arc, 180, 90)
        arc.X = rect.Right - diameter
        path.AddArc(arc, 270, 90)
        arc.Y = rect.Bottom - diameter
        path.AddArc(arc, 0, 90)
        arc.X = rect.X
        path.AddArc(arc, 90, 90)
        path.CloseFigure()
        Return path
    End Function

    ''' <summary>
    ''' Gets the rectangle inside a control's client area, excluding its padding
    ''' </summary>
    Public Shared Function ContentRectangle(ctrl As Control) As Rectangle
        Dim client As Rectangle = ctrl.ClientRectangle
        Return New Rectangle(client.X + ctrl.Padding.Left,
                             client.Y + ctrl.Padding.Top,
                             Math.Max(0, client.Width - ctrl.Padding.Horizontal),
                             Math.Max(0, client.Height - ctrl.Padding.Vertical))
    End Function

    ''' <summary>
    ''' Aligns an item of a given size inside bounds
    ''' </summary>
    Public Shared Function AlignRectangle(itemSize As Size, bounds As Rectangle, alignment As ContentAlignment) As Rectangle
        Dim x As Integer = bounds.X
        Dim y As Integer = bounds.Y
        Select Case alignment
            Case ContentAlignment.TopCenter, ContentAlignment.MiddleCenter, ContentAlignment.BottomCenter
                x = bounds.X + (bounds.Width - itemSize.Width) \ 2
            Case ContentAlignment.TopRight, ContentAlignment.MiddleRight, ContentAlignment.BottomRight
                x = bounds.Right - itemSize.Width
        End Select
        Select Case alignment
            Case ContentAlignment.MiddleLeft, ContentAlignment.MiddleCenter, ContentAlignment.MiddleRight
                y = bounds.Y + (bounds.Height - itemSize.Height) \ 2
            Case ContentAlignment.BottomLeft, ContentAlignment.BottomCenter, ContentAlignment.BottomRight
                y = bounds.Bottom - itemSize.Height
        End Select
        Return New Rectangle(x, y, itemSize.Width, itemSize.Height)
    End Function

    ''' <summary>
    ''' Mirrors a content alignment horizontally (for right-to-left layouts)
    ''' </summary>
    Public Shared Function MirrorAlignment(alignment As ContentAlignment) As ContentAlignment
        Select Case alignment
            Case ContentAlignment.TopLeft : Return ContentAlignment.TopRight
            Case ContentAlignment.TopRight : Return ContentAlignment.TopLeft
            Case ContentAlignment.MiddleLeft : Return ContentAlignment.MiddleRight
            Case ContentAlignment.MiddleRight : Return ContentAlignment.MiddleLeft
            Case ContentAlignment.BottomLeft : Return ContentAlignment.BottomRight
            Case ContentAlignment.BottomRight : Return ContentAlignment.BottomLeft
        End Select
        Return alignment
    End Function

#End Region

#Region "Text"

    ''' <summary>
    ''' Gets text format flags for a content alignment
    ''' </summary>
    ''' <param name="alignment">The text alignment</param>
    ''' <param name="wordBreak">Whether text should wrap</param>
    ''' <param name="useMnemonic">Whether ampersands should be interpreted as mnemonic prefixes</param>
    ''' <param name="showKeyboardCues">Whether mnemonic underlines should be shown</param>
    ''' <param name="rightToLeft">Whether the control uses a right-to-left layout</param>
    ''' <param name="ellipsis">Whether to trim text with an ellipsis</param>
    Public Shared Function TextFlags(alignment As ContentAlignment, wordBreak As Boolean, useMnemonic As Boolean, showKeyboardCues As Boolean, rightToLeft As Boolean, ellipsis As Boolean) As TextFormatFlags
        Dim flags As TextFormatFlags = TextFormatFlags.TextBoxControl
        If rightToLeft Then
            flags = flags Or TextFormatFlags.RightToLeft
            alignment = MirrorAlignment(alignment)
        End If
        Select Case alignment
            Case ContentAlignment.TopLeft
                flags = flags Or TextFormatFlags.Top Or TextFormatFlags.Left
            Case ContentAlignment.TopCenter
                flags = flags Or TextFormatFlags.Top Or TextFormatFlags.HorizontalCenter
            Case ContentAlignment.TopRight
                flags = flags Or TextFormatFlags.Top Or TextFormatFlags.Right
            Case ContentAlignment.MiddleLeft
                flags = flags Or TextFormatFlags.VerticalCenter Or TextFormatFlags.Left
            Case ContentAlignment.MiddleCenter
                flags = flags Or TextFormatFlags.VerticalCenter Or TextFormatFlags.HorizontalCenter
            Case ContentAlignment.MiddleRight
                flags = flags Or TextFormatFlags.VerticalCenter Or TextFormatFlags.Right
            Case ContentAlignment.BottomLeft
                flags = flags Or TextFormatFlags.Bottom Or TextFormatFlags.Left
            Case ContentAlignment.BottomCenter
                flags = flags Or TextFormatFlags.Bottom Or TextFormatFlags.HorizontalCenter
            Case ContentAlignment.BottomRight
                flags = flags Or TextFormatFlags.Bottom Or TextFormatFlags.Right
        End Select
        If wordBreak Then
            flags = flags Or TextFormatFlags.WordBreak
        Else
            flags = flags Or TextFormatFlags.SingleLine
        End If
        If Not useMnemonic Then
            flags = flags Or TextFormatFlags.NoPrefix
        ElseIf Not showKeyboardCues Then
            flags = flags Or TextFormatFlags.HidePrefix
        End If
        If ellipsis Then flags = flags Or TextFormatFlags.EndEllipsis
        Return flags
    End Function

    ''' <summary>
    ''' Gets a string format equivalent to a content alignment, for controls that use compatible (GDI+) text rendering
    ''' </summary>
    Public Shared Function CompatibleStringFormat(alignment As ContentAlignment, wordBreak As Boolean, useMnemonic As Boolean, showKeyboardCues As Boolean, rightToLeft As Boolean, ellipsis As Boolean) As StringFormat
        Dim format As New StringFormat()
        If rightToLeft Then
            format.FormatFlags = format.FormatFlags Or StringFormatFlags.DirectionRightToLeft
        End If
        Select Case alignment
            Case ContentAlignment.TopLeft, ContentAlignment.MiddleLeft, ContentAlignment.BottomLeft
                format.Alignment = StringAlignment.Near
            Case ContentAlignment.TopCenter, ContentAlignment.MiddleCenter, ContentAlignment.BottomCenter
                format.Alignment = StringAlignment.Center
            Case Else
                format.Alignment = StringAlignment.Far
        End Select
        Select Case alignment
            Case ContentAlignment.TopLeft, ContentAlignment.TopCenter, ContentAlignment.TopRight
                format.LineAlignment = StringAlignment.Near
            Case ContentAlignment.MiddleLeft, ContentAlignment.MiddleCenter, ContentAlignment.MiddleRight
                format.LineAlignment = StringAlignment.Center
            Case Else
                format.LineAlignment = StringAlignment.Far
        End Select
        If Not wordBreak Then format.FormatFlags = format.FormatFlags Or StringFormatFlags.NoWrap
        If Not useMnemonic Then
            format.HotkeyPrefix = Drawing.Text.HotkeyPrefix.None
        ElseIf showKeyboardCues Then
            format.HotkeyPrefix = Drawing.Text.HotkeyPrefix.Show
        Else
            format.HotkeyPrefix = Drawing.Text.HotkeyPrefix.Hide
        End If
        If ellipsis Then format.Trimming = StringTrimming.EllipsisCharacter
        Return format
    End Function

#End Region

#Region "Images"

    ''' <summary>
    ''' Gets the image a label displays, either from its Image property or from its image list
    ''' </summary>
    Public Shared Function GetEffectiveImage(lbl As Label) As Image
        If lbl.Image IsNot Nothing Then Return lbl.Image
        Return GetImageListImage(lbl.ImageList, lbl.ImageIndex, lbl.ImageKey)
    End Function

    ''' <summary>
    ''' Gets the image a button-based control displays, either from its Image property or from its image list
    ''' </summary>
    Public Shared Function GetEffectiveImage(btn As ButtonBase) As Image
        If btn.Image IsNot Nothing Then Return btn.Image
        Return GetImageListImage(btn.ImageList, btn.ImageIndex, btn.ImageKey)
    End Function

    Private Shared Function GetImageListImage(list As ImageList, index As Integer, key As String) As Image
        If list Is Nothing Then Return Nothing
        Try
            If index >= 0 AndAlso index < list.Images.Count Then Return list.Images(index)
            If Not String.IsNullOrEmpty(key) AndAlso list.Images.ContainsKey(key) Then Return list.Images(key)
        Catch ex As Exception
        End Try
        Return Nothing
    End Function

    ''' <summary>
    ''' Draws an image in its enabled or disabled appearance
    ''' </summary>
    ''' <param name="g">The graphics surface</param>
    ''' <param name="img">The image to draw</param>
    ''' <param name="rect">The location and size of the image</param>
    ''' <param name="enabled">Whether to draw the enabled or disabled appearance</param>
    ''' <param name="background">The background color behind the image</param>
    ''' <remarks>Single-color glyphs that would blend into the background are recolored first (see AdaptGlyph)</remarks>
    ''' <param name="adapt">Whether to recolor single-color glyphs that would blend into the background</param>
    Public Shared Sub DrawImage(g As Graphics, img As Image, rect As Rectangle, enabled As Boolean, background As Color, Optional adapt As Boolean = True)
        If img Is Nothing Then Exit Sub
        If adapt Then img = AdaptGlyph(img, background)
        If enabled Then
            g.DrawImage(img, rect)
        Else
            ControlPaint.DrawImageDisabled(g, img, rect.X, rect.Y, background)
        End If
    End Sub

    ''' <summary>
    ''' The tone of a single-color glyph
    ''' </summary>
    Private Enum GlyphTone
        NotAGlyph
        DarkGlyph
        LightGlyph
    End Enum

    ''' <summary>
    ''' What is known about an image: its tone, and its last recolored copy
    ''' </summary>
    Private NotInheritable Class GlyphInfo
        Public Tone As GlyphTone
        Public Recolored As Bitmap
        Public RecoloredWith As Color
    End Class

    Private Const MaxGlyphSize As Integer = 64
    Private Shared ReadOnly _glyphs As New System.Runtime.CompilerServices.ConditionalWeakTable(Of Image, GlyphInfo)()
    Private Shared ReadOnly _glyphLock As New Object()

    ''' <summary>
    ''' Gets a version of an image that stays visible on a background
    ''' </summary>
    ''' <param name="img">The image</param>
    ''' <param name="background">The color behind the image</param>
    ''' <returns>
    ''' The image itself, or, for a single-color black or white glyph without enough contrast with the background
    ''' (for example a black glyph in a dark theme, when no dark variant was picked), a copy in the theme's foreground color
    ''' </returns>
    ''' <remarks>
    ''' Colored icons, photos, logos and large images are never changed. Results are cached per image. Without a theme
    ''' (and in the designer) the image is returned unchanged
    ''' </remarks>
    Public Shared Function AdaptGlyph(img As Image, background As Color) As Image
        If img Is Nothing Then Return Nothing
        If LicenseManager.UsageMode = LicenseUsageMode.Designtime OrElse GetTheme() Is Nothing Then Return img
        Try
            Dim info As GlyphInfo = Nothing
            SyncLock _glyphLock
                If Not _glyphs.TryGetValue(img, info) Then
                    info = New GlyphInfo()
                    info.Tone = ClassifyGlyph(img)
                    _glyphs.Add(img, info)
                End If
            End SyncLock
            If info.Tone = GlyphTone.NotAGlyph Then Return img

            Dim glyphBrightness As Single = If(info.Tone = GlyphTone.DarkGlyph, 0.0F, 1.0F)
            If Math.Abs(glyphBrightness - background.GetBrightness()) >= 0.4F Then Return img

            ' The theme's text color, unless that does not stand out from this background either
            Dim target As Color = ThemeForeColor()
            If Math.Abs(target.GetBrightness() - background.GetBrightness()) < 0.4F Then target = ContrastingForeColor(background)
            SyncLock _glyphLock
                If info.Recolored Is Nothing OrElse info.RecoloredWith.ToArgb() <> target.ToArgb() Then
                    Dim old As Bitmap = info.Recolored
                    info.Recolored = RecolorGlyph(img, target)
                    info.RecoloredWith = target
                    If old IsNot Nothing Then old.Dispose()
                End If
                Return info.Recolored
            End SyncLock
        Catch ex As Exception
            Return img
        End Try
    End Function

    ''' <summary>
    ''' Gets a version of an image that stays visible on the background behind a control
    ''' </summary>
    ''' <param name="img">The image</param>
    ''' <param name="ctrl">The control that shows the image</param>
    ''' <remarks>
    ''' The image is left unchanged when a background image is behind the control, as its glyphs are usually made for it
    ''' </remarks>
    Public Shared Function AdaptGlyph(img As Image, ctrl As Control) As Image
        If HasBackgroundImageBehind(ctrl) Then Return img
        Return AdaptGlyph(img, ThemedButtonPainter.EffectiveBackColor(ctrl))
    End Function

    ''' <summary>
    ''' Determines whether a background image shows behind a control (its own, or one of a parent it is transparent to)
    ''' </summary>
    ''' <param name="ctrl">The control</param>
    Public Shared Function HasBackgroundImageBehind(ctrl As Control) As Boolean
        Dim current As Control = ctrl
        While current IsNot Nothing
            If current.BackgroundImage IsNot Nothing Then Return True
            If current.BackColor.A = 255 Then Return False
            current = current.Parent
        End While
        Return False
    End Function

    ''' <summary>
    ''' Determines whether an image is a small single-color (black or white) glyph
    ''' </summary>
    Private Shared Function ClassifyGlyph(img As Image) As GlyphTone
        If Not TypeOf img Is Bitmap Then Return GlyphTone.NotAGlyph
        If img.Width > MaxGlyphSize OrElse img.Height > MaxGlyphSize Then Return GlyphTone.NotAGlyph
        If ImageAnimator.CanAnimate(img) Then Return GlyphTone.NotAGlyph
        Dim pixels() As Integer = ReadPixels(img)
        Dim opaque, colored, darkPixels, lightPixels As Integer
        For Each argb As Integer In pixels
            Dim a As Integer = (argb >> 24) And &HFF
            If a <= 32 Then Continue For
            Dim r As Integer = (argb >> 16) And &HFF
            Dim gr As Integer = (argb >> 8) And &HFF
            Dim b As Integer = argb And &HFF
            opaque += 1
            If Math.Max(r, Math.Max(gr, b)) - Math.Min(r, Math.Min(gr, b)) >= 40 Then colored += 1
            Dim brightness As Double = (0.29899999999999999 * r + 0.58699999999999997 * gr + 0.114 * b) / 255.0
            If brightness <= 0.14999999999999999 Then darkPixels += 1
            If brightness >= 0.84999999999999998 Then lightPixels += 1
        Next
        ' A glyph has some shape, no color, and a single tone: nearly all of it is black, or nearly all of it is white.
        ' Pictures that merely look gray-ish (a white page with a gray outline and gear, for example) are not glyphs
        If opaque < 4 OrElse opaque = pixels.Length Then Return GlyphTone.NotAGlyph
        If colored > opaque * 0.02 Then Return GlyphTone.NotAGlyph
        If darkPixels >= opaque * 0.90000000000000002 Then Return GlyphTone.DarkGlyph
        If lightPixels >= opaque * 0.90000000000000002 Then Return GlyphTone.LightGlyph
        Return GlyphTone.NotAGlyph
    End Function

    ''' <summary>
    ''' Creates a copy of a glyph in another color, keeping its shape (alpha channel)
    ''' </summary>
    Private Shared Function RecolorGlyph(img As Image, target As Color) As Bitmap
        Dim pixels() As Integer = ReadPixels(img)
        Dim rgb As Integer = target.ToArgb() And &HFFFFFF
        For i As Integer = 0 To pixels.Length - 1
            pixels(i) = (pixels(i) And &HFF000000) Or rgb
        Next
        Dim result As New Bitmap(img.Width, img.Height, Imaging.PixelFormat.Format32bppArgb)
        Dim data As Imaging.BitmapData = result.LockBits(New Rectangle(0, 0, result.Width, result.Height), Imaging.ImageLockMode.WriteOnly, Imaging.PixelFormat.Format32bppArgb)
        Try
            For y As Integer = 0 To result.Height - 1
                Marshal.Copy(pixels, y * result.Width, IntPtr.Add(data.Scan0, y * data.Stride), result.Width)
            Next
        Finally
            result.UnlockBits(data)
        End Try
        result.SetResolution(img.HorizontalResolution, img.VerticalResolution)
        Return result
    End Function

    ''' <summary>
    ''' Reads the pixels of an image as 32-bit ARGB values, row by row
    ''' </summary>
    Private Shared Function ReadPixels(img As Image) As Integer()
        Dim w As Integer = img.Width
        Dim h As Integer = img.Height
        Dim pixels(w * h - 1) As Integer
        Using copy As New Bitmap(w, h, Imaging.PixelFormat.Format32bppArgb)
            Using g As Graphics = Graphics.FromImage(copy)
                g.Clear(Color.Transparent)
                g.DrawImage(img, New Rectangle(0, 0, w, h))
            End Using
            Dim data As Imaging.BitmapData = copy.LockBits(New Rectangle(0, 0, w, h), Imaging.ImageLockMode.ReadOnly, Imaging.PixelFormat.Format32bppArgb)
            Try
                For y As Integer = 0 To h - 1
                    Marshal.Copy(IntPtr.Add(data.Scan0, y * data.Stride), pixels, y * w, w)
                Next
            Finally
                copy.UnlockBits(data)
            End Try
        End Using
        Return pixels
    End Function

#End Region

#Region "Paint event"

    ''' <summary>
    ''' Raises the Paint event of a control without running its base class painting
    ''' </summary>
    ''' <param name="sender">The control</param>
    ''' <param name="events">The control's event handler list</param>
    ''' <param name="e">The paint event arguments</param>
    ''' <remarks>Used by owner-drawn paths that skip the base OnPaint, so Paint handlers still run</remarks>
    Public Shared Sub RaisePaintEvent(sender As Control, events As EventHandlerList, e As PaintEventArgs)
        If Not _paintEventKeyResolved Then
            _paintEventKeyResolved = True
            Try
                Dim field As FieldInfo = GetType(Control).GetField("EventPaint", BindingFlags.NonPublic Or BindingFlags.Static)
                If field IsNot Nothing Then _paintEventKey = field.GetValue(Nothing)
            Catch ex As Exception
                _paintEventKey = Nothing
            End Try
        End If
        If _paintEventKey Is Nothing OrElse events Is Nothing Then Exit Sub
        Dim handler As PaintEventHandler = TryCast(events(_paintEventKey), PaintEventHandler)
        If handler IsNot Nothing Then handler.Invoke(sender, e)
    End Sub

#End Region

End Class
