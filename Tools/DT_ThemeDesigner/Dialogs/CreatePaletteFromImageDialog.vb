Option Strict On

Imports System.Drawing.Imaging
Imports System.IO
Imports System.Windows.Forms
Imports Microsoft.VisualBasic.ControlChars
Imports DT_ThemeDesigner.Classes.ColorUtilities

Public Class CreatePaletteFromImageDialog

    Private Const MaxPaletteColors As Integer = 16
    ' Number of image pixels shown on each side of the close-up. Must be odd, so that there is a center pixel
    Private Const CloseupPixels As Integer = 19

    Private Shared ReadOnly NoPixel As New Point(-1, -1)

    Private sourceBitmap As Bitmap
    Private sourcePath As String = ""
    Private hoveredPixel As Point = NoPixel
    ' The rectangle, of those at the top, that receives the colors the user picks
    Private selectedItem As Label

#Region "Theme"

    ''' <summary>
    ''' Shows the colors of a theme in the dialog
    ''' </summary>
    ''' <param name="sourceTheme">The theme to get the colors from</param>
    Public Sub LoadThemeColors(ByVal sourceTheme As Theme)
        Label7.BackColor = sourceTheme.BackgroundColor
        Label9.BackColor = sourceTheme.SectionBackgroundColor
        Label8.BackColor = sourceTheme.ForegroundColor
        Label10.BackColor = sourceTheme.AccentColors(0)
        Label11.BackColor = sourceTheme.AccentColors(1)
        Label12.BackColor = sourceTheme.AccentColors(2)
        Label13.BackColor = sourceTheme.AccentColors(3)
    End Sub

    ''' <summary>
    ''' Stores the colors chosen in the dialog in a theme
    ''' </summary>
    ''' <param name="targetTheme">The theme to modify</param>
    Public Sub ApplyThemeColors(ByVal targetTheme As Theme)
        targetTheme.BackgroundColor = Label7.BackColor
        targetTheme.SectionBackgroundColor = Label9.BackColor
        targetTheme.ForegroundColor = Label8.BackColor
        targetTheme.AccentColors = New Color() {Label10.BackColor, Label11.BackColor, Label12.BackColor, Label13.BackColor}
        targetTheme.IsDark = Label8.BackColor = Color.White
    End Sub

    ''' <summary>
    ''' Makes the dialog use the same color mode as the main window
    ''' </summary>
    ''' <param name="isDark">Whether the main window uses dark mode</param>
    ''' <param name="bgColor">The background color of the main window</param>
    ''' <param name="fgColor">The foreground color of the main window</param>
    Public Sub SetColorMode(ByVal isDark As Boolean, ByVal bgColor As Color, ByVal fgColor As Color)
        WindowHelper.ToggleDarkTitleBar(Handle, isDark)
        BackColor = bgColor
        ForeColor = fgColor
        TextBox1.BackColor = bgColor
        TextBox1.ForeColor = fgColor
        gbColorDetails.ForeColor = fgColor
    End Sub

#End Region

    Private Sub CreatePaletteFromImageDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        SelectItem(Label7)
    End Sub

    Private Sub CreatePaletteFromImageDialog_FormClosed(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed
        pbImagePreview.Image = Nothing
        If sourceBitmap IsNot Nothing Then
            sourceBitmap.Dispose()
            sourceBitmap = Nothing
        End If
    End Sub

    Private Sub OK_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK_Button.Click
        Me.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.Close()
    End Sub

    Private Sub Cancel_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel_Button.Click
        Me.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Close()
    End Sub

#Region "Image loading"

    Private Sub btnBrowseImage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBrowseImage.Click
        If ofdSourceImage.ShowDialog(Me) = System.Windows.Forms.DialogResult.OK Then
            LoadSourceImage(ofdSourceImage.FileName, True)
        End If
    End Sub

    ''' <summary>
    ''' Makes ENTER load the image when a path has been typed, instead of accepting the dialog
    ''' </summary>
    Protected Overrides Function ProcessDialogKey(ByVal keyData As Keys) As Boolean
        If keyData = Keys.Enter AndAlso TextBox1.Focused AndAlso GetTypedPath() <> sourcePath Then
            LoadSourceImage(GetTypedPath(), True)
            Return True
        End If
        Return MyBase.ProcessDialogKey(keyData)
    End Function

    Private Sub TextBox1_Leave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox1.Leave
        If GetTypedPath() = sourcePath Then Exit Sub
        ' The text must always match the image on display
        If Not LoadSourceImage(GetTypedPath(), False) Then TextBox1.Text = sourcePath
    End Sub

    Private Function GetTypedPath() As String
        ' Paths copied from File Explorer are quoted
        Return TextBox1.Text.Trim().Trim(Quote)
    End Function

    ''' <summary>
    ''' Loads an image and gets its color palette. If it can't be loaded, the current image is kept
    ''' </summary>
    ''' <param name="imagePath">The path of the image</param>
    ''' <param name="showErrors">Determines whether to tell the user about errors</param>
    ''' <returns>Whether the image was loaded</returns>
    Private Function LoadSourceImage(ByVal imagePath As String, ByVal showErrors As Boolean) As Boolean
        Dim newBitmap As Bitmap = Nothing
        Dim palette As List(Of Color)

        Cursor = Cursors.WaitCursor
        Try
            If Not File.Exists(imagePath) Then Throw New FileNotFoundException("The file does not exist.")

            ' Work with a copy, because GDI+ locks the file for as long as the original image is in use
            Using original As Image = Image.FromFile(imagePath)
                palette = ImagePaletteExtractor.GetPalette(original, MaxPaletteColors)
                newBitmap = New Bitmap(original.Width, original.Height, PixelFormat.Format32bppRgb)
                Using g As Graphics = Graphics.FromImage(newBitmap)
                    ' Theme colors can't be transparent
                    g.Clear(Color.White)
                    g.DrawImage(original, New Rectangle(0, 0, original.Width, original.Height))
                End Using
            End Using
        Catch ex As Exception
            If newBitmap IsNot Nothing Then newBitmap.Dispose()
            If showErrors Then
                Dim reason As String = ex.Message
                ' This is what GDI+ reports for files that are not images
                If TypeOf ex Is OutOfMemoryException Then reason = "The file is not a valid image, or it is too large."
                MessageBox.Show(Me, "Could not load the image." & CrLf & CrLf & reason, Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            Return False
        Finally
            Cursor = Cursors.Default
        End Try

        pbImagePreview.Image = newBitmap
        If sourceBitmap IsNot Nothing Then sourceBitmap.Dispose()
        sourceBitmap = newBitmap
        sourcePath = imagePath
        TextBox1.Text = imagePath
        pbImagePreview.Cursor = Cursors.Cross
        SetHoveredPixel(NoPixel)
        ShowPalette(palette)
        Return True
    End Function

    Private Sub ShowPalette(ByVal palette As List(Of Color))
        flpColorPalette.SuspendLayout()
        ' Disposing a control also removes it from its parent
        While flpColorPalette.Controls.Count > 0
            flpColorPalette.Controls(0).Dispose()
        End While
        For Each paletteColor As Color In palette
            Dim swatch As New Label()
            swatch.AutoSize = False
            swatch.BorderStyle = BorderStyle.FixedSingle
            swatch.Size = Label7.Size
            swatch.BackColor = paletteColor
            swatch.Cursor = Cursors.Hand
            AddHandler swatch.Click, AddressOf PaletteSwatch_Click
            AddHandler swatch.MouseEnter, AddressOf PaletteSwatch_MouseEnter
            AddHandler swatch.MouseLeave, AddressOf PaletteSwatch_MouseLeave
            flpColorPalette.Controls.Add(swatch)
        Next
        flpColorPalette.ResumeLayout()
    End Sub

#End Region

#Region "Theme items"

    Private Sub ThemeItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label9.Click, Label8.Click, Label7.Click, Label13.Click, Label12.Click, Label11.Click, Label10.Click
        SelectItem(CType(sender, Label))
    End Sub

    Private Sub ThemeItem_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Label9.Paint, Label8.Paint, Label7.Paint, Label13.Paint, Label12.Paint, Label11.Paint, Label10.Paint, Label22.Paint, Label21.Paint
        If sender Is selectedItem Then DrawMarker(e.Graphics, selectedItem.ClientRectangle)
    End Sub

    Private Sub SelectItem(ByVal item As Label)
        Dim previousItem As Label = selectedItem
        selectedItem = item
        If previousItem IsNot Nothing Then previousItem.Invalidate()
        selectedItem.Invalidate()
        ShowColorDetails(selectedItem.BackColor, NoPixel)
    End Sub

    ''' <summary>
    ''' Draws a double border that is visible on top of any color
    ''' </summary>
    Private Sub DrawMarker(ByVal g As Graphics, ByVal bounds As Rectangle)
        g.DrawRectangle(Pens.Black, bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1)
        g.DrawRectangle(Pens.White, bounds.X + 1, bounds.Y + 1, bounds.Width - 3, bounds.Height - 3)
        g.DrawRectangle(Pens.Black, bounds.X + 2, bounds.Y + 2, bounds.Width - 5, bounds.Height - 5)
    End Sub

#End Region

#Region "Color palette"

    Private Sub PaletteSwatch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        selectedItem.BackColor = CType(sender, Label).BackColor
    End Sub

    Private Sub PaletteSwatch_MouseEnter(ByVal sender As System.Object, ByVal e As System.EventArgs)
        ShowColorDetails(CType(sender, Label).BackColor, NoPixel)
    End Sub

    Private Sub PaletteSwatch_MouseLeave(ByVal sender As System.Object, ByVal e As System.EventArgs)
        ShowColorDetails(selectedItem.BackColor, NoPixel)
    End Sub

#End Region

#Region "Color picker"

    Private Sub pbImagePreview_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles pbImagePreview.MouseMove
        SetHoveredPixel(GetImagePixel(e.Location))
    End Sub

    Private Sub pbImagePreview_MouseLeave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pbImagePreview.MouseLeave
        SetHoveredPixel(NoPixel)
    End Sub

    Private Sub pbImagePreview_MouseDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles pbImagePreview.MouseDown
        If e.Button <> System.Windows.Forms.MouseButtons.Left Then Exit Sub
        Dim pixel As Point = GetImagePixel(e.Location)
        If pixel <> NoPixel Then selectedItem.BackColor = sourceBitmap.GetPixel(pixel.X, pixel.Y)
    End Sub

    ''' <summary>
    ''' Converts a position in the preview, which is scaled and centered, to a pixel of the image
    ''' </summary>
    ''' <returns>The pixel, or <see>NoPixel</see> if the position is outside the image</returns>
    Private Function GetImagePixel(ByVal location As Point) As Point
        If sourceBitmap Is Nothing Then Return NoPixel

        Dim area As Size = pbImagePreview.ClientSize
        Dim ratio As Double = Math.Min(area.Width / sourceBitmap.Width, area.Height / sourceBitmap.Height)
        Dim x As Integer = CInt(Math.Floor((location.X - (area.Width - sourceBitmap.Width * ratio) / 2) / ratio))
        Dim y As Integer = CInt(Math.Floor((location.Y - (area.Height - sourceBitmap.Height * ratio) / 2) / ratio))
        If x < 0 OrElse y < 0 OrElse x >= sourceBitmap.Width OrElse y >= sourceBitmap.Height Then Return NoPixel
        Return New Point(x, y)
    End Function

    Private Sub SetHoveredPixel(ByVal pixel As Point)
        hoveredPixel = pixel
        pbImageCloseup.Invalidate()
        If pixel = NoPixel Then
            ShowColorDetails(selectedItem.BackColor, NoPixel)
        Else
            ShowColorDetails(sourceBitmap.GetPixel(pixel.X, pixel.Y), pixel)
        End If
    End Sub

    Private Sub pbImageCloseup_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles pbImageCloseup.Paint
        If sourceBitmap Is Nothing OrElse hoveredPixel = NoPixel Then Exit Sub

        Dim center As Integer = CloseupPixels \ 2
        For row As Integer = 0 To CloseupPixels - 1
            For column As Integer = 0 To CloseupPixels - 1
                Dim x As Integer = hoveredPixel.X + column - center
                Dim y As Integer = hoveredPixel.Y + row - center
                If x < 0 OrElse y < 0 OrElse x >= sourceBitmap.Width OrElse y >= sourceBitmap.Height Then Continue For
                Using pixelBrush As New SolidBrush(sourceBitmap.GetPixel(x, y))
                    e.Graphics.FillRectangle(pixelBrush, GetCloseupCell(column, row))
                End Using
            Next
        Next

        Dim marker As Rectangle = GetCloseupCell(center, center)
        marker.Inflate(2, 2)
        DrawMarker(e.Graphics, marker)
    End Sub

    Private Function GetCloseupCell(ByVal column As Integer, ByVal row As Integer) As Rectangle
        Dim area As Size = pbImageCloseup.ClientSize
        Return Rectangle.FromLTRB(column * area.Width \ CloseupPixels, _
                                  row * area.Height \ CloseupPixels, _
                                  (column + 1) * area.Width \ CloseupPixels, _
                                  (row + 1) * area.Height \ CloseupPixels)
    End Function

#End Region

    Private Sub ShowColorDetails(ByVal value As Color, ByVal pixel As Point)
        lblDetailColor.BackColor = value
        lblHexValue.Text = String.Format("#{0:X2}{1:X2}{2:X2}", value.R, value.G, value.B)
        lblRgbValue.Text = String.Format("{0}, {1}, {2}", value.R, value.G, value.B)
        lblHslValue.Text = String.Format("{0:0}" & Chr(176) & ", {1:0}%, {2:0}%", value.GetHue(), value.GetSaturation() * 100, value.GetBrightness() * 100)
        If pixel = NoPixel Then
            lblPositionValue.Text = "-"
        Else
            lblPositionValue.Text = String.Format("{0}, {1}", pixel.X, pixel.Y)
        End If
    End Sub

    Private Sub Label21_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label21.Click
        Label8.BackColor = Color.Black
    End Sub

    Private Sub Label22_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label22.Click
        Label8.BackColor = Color.White
    End Sub
End Class
