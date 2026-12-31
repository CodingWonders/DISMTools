Imports System.ComponentModel

''' <summary>
''' A picture box that keeps single-color glyphs visible in the current theme: a black or white glyph that would blend
''' into the background (for example a black glyph in a dark theme) is shown in the theme's foreground color
''' </summary>
''' <remarks>
''' Colored pictures are shown unchanged. In the designer it behaves exactly like a standard picture box
''' </remarks>
<ToolboxItem(True)>
Public Class ThemedPictureBox
    Inherits PictureBox

    Private ReadOnly _designMode As Boolean

    Public Sub New()
        MyBase.New()
        _designMode = (LicenseManager.UsageMode = LicenseUsageMode.Designtime)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim img As Image = Image
        If _designMode OrElse img Is Nothing OrElse Not ThemedControlHelper.HasTheme(Me) Then
            MyBase.OnPaint(e)
            Exit Sub
        End If
        Dim adapted As Image = ThemedControlHelper.AdaptGlyph(img, Me)
        If adapted Is img Then
            MyBase.OnPaint(e)
            Exit Sub
        End If
        Try
            e.Graphics.DrawImage(adapted, GetImageRectangle(img.Size))
        Catch ex As Exception
            MyBase.OnPaint(e)
            Exit Sub
        End Try
        ThemedControlHelper.RaisePaintEvent(Me, Events, e)
    End Sub

    ''' <summary>
    ''' Gets where the picture box shows its image, following its size mode
    ''' </summary>
    Private Function GetImageRectangle(imageSize As Size) As Rectangle
        Dim area As Rectangle = ClientRectangle
        area = New Rectangle(area.X + Padding.Left, area.Y + Padding.Top, Math.Max(0, area.Width - Padding.Horizontal), Math.Max(0, area.Height - Padding.Vertical))
        Select Case SizeMode
            Case PictureBoxSizeMode.StretchImage
                Return area
            Case PictureBoxSizeMode.CenterImage
                Return New Rectangle(area.X + (area.Width - imageSize.Width) \ 2, area.Y + (area.Height - imageSize.Height) \ 2, imageSize.Width, imageSize.Height)
            Case PictureBoxSizeMode.Zoom
                If imageSize.Width <= 0 OrElse imageSize.Height <= 0 Then Return area
                Dim ratio As Double = Math.Min(area.Width / CDbl(imageSize.Width), area.Height / CDbl(imageSize.Height))
                Dim w As Integer = CInt(imageSize.Width * ratio)
                Dim h As Integer = CInt(imageSize.Height * ratio)
                Return New Rectangle(area.X + (area.Width - w) \ 2, area.Y + (area.Height - h) \ 2, w, h)
            Case Else
                Return New Rectangle(area.Location, imageSize)
        End Select
    End Function

End Class
