Option Strict On

Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging
Imports System.Runtime.InteropServices

Namespace Classes.ColorUtilities

    ''' <summary>
    ''' Obtains the most representative colors of an image
    ''' </summary>
    ''' <remarks>This must remain compatible with .NET Framework 2.0 (Visual Basic 8)</remarks>
    Public NotInheritable Class ImagePaletteExtractor

        ' Images are sampled down to this size (in pixels, for the longest side) before they are analyzed
        Private Const MaxSampleSize As Integer = 256
        ' Squared RGB distance under which 2 colors are considered to be the same
        Private Const MinColorDistance As Integer = 24 * 24
        Private Const RefinementPasses As Integer = 4

        ''' <summary>
        ''' A group of similar pixels
        ''' </summary>
        Private Class ColorBin
            Public Count As Integer
            Public R As Integer
            Public G As Integer
            Public B As Integer
        End Class

        Private Sub New()
        End Sub

        ''' <summary>
        ''' Gets the most representative colors of an image
        ''' </summary>
        ''' <param name="source">The image to analyze</param>
        ''' <param name="maxColors">The maximum number of colors to return</param>
        ''' <returns>The colors, from darkest to lightest. Images with few colors return fewer items</returns>
        ''' <remarks>Transparent pixels are ignored</remarks>
        Public Shared Function GetPalette(ByVal source As Image, ByVal maxColors As Integer) As List(Of Color)
            Dim bins As List(Of ColorBin) = GetColorBins(source)
            Dim palette As List(Of Color) = PickDistinctColors(bins, maxColors)
            For pass As Integer = 1 To RefinementPasses
                palette = RefineColors(bins, palette)
            Next
            palette.Sort(New Comparison(Of Color)(AddressOf CompareLuminance))
            Return palette
        End Function

        ''' <summary>
        ''' Groups the pixels of an image by the 5 most significant bits of each channel, and averages each group
        ''' </summary>
        Private Shared Function GetColorBins(ByVal source As Image) As List(Of ColorBin)
            Dim scale As Double = Math.Min(1.0, MaxSampleSize / Math.Max(source.Width, source.Height))
            Dim sampleWidth As Integer = Math.Max(1, CInt(source.Width * scale))
            Dim sampleHeight As Integer = Math.Max(1, CInt(source.Height * scale))
            Dim pixels(sampleWidth * sampleHeight - 1) As Integer

            Using sample As New Bitmap(sampleWidth, sampleHeight, PixelFormat.Format32bppArgb)
                Using g As Graphics = Graphics.FromImage(sample)
                    ' Nearest neighbor keeps the actual colors of the image, instead of blending them
                    g.CompositingMode = CompositingMode.SourceCopy
                    g.InterpolationMode = InterpolationMode.NearestNeighbor
                    g.PixelOffsetMode = PixelOffsetMode.Half
                    g.DrawImage(source, New Rectangle(0, 0, sampleWidth, sampleHeight))
                End Using
                Dim data As BitmapData = sample.LockBits(New Rectangle(0, 0, sampleWidth, sampleHeight), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb)
                Try
                    ' 32bpp rows never have padding
                    Marshal.Copy(data.Scan0, pixels, 0, pixels.Length)
                Finally
                    sample.UnlockBits(data)
                End Try
            End Using

            Dim groups(32767) As ColorBin
            Dim bins As New List(Of ColorBin)
            For Each pixel As Integer In pixels
                Dim pixelColor As Color = Color.FromArgb(pixel)
                If pixelColor.A < 128 Then Continue For

                Dim index As Integer = ((pixelColor.R \ 8) * 1024) + ((pixelColor.G \ 8) * 32) + (pixelColor.B \ 8)
                If groups(index) Is Nothing Then
                    groups(index) = New ColorBin()
                    bins.Add(groups(index))
                End If
                groups(index).Count += 1
                groups(index).R += pixelColor.R
                groups(index).G += pixelColor.G
                groups(index).B += pixelColor.B
            Next
            For Each bin As ColorBin In bins
                bin.R = bin.R \ bin.Count
                bin.G = bin.G \ bin.Count
                bin.B = bin.B \ bin.Count
            Next
            Return bins
        End Function

        ''' <summary>
        ''' Starts with the most common color, and continues with those that are both common and different from the ones already picked
        ''' </summary>
        Private Shared Function PickDistinctColors(ByVal bins As List(Of ColorBin), ByVal maxColors As Integer) As List(Of Color)
            Dim picked As New List(Of Color)
            While picked.Count < maxColors
                Dim bestBin As ColorBin = Nothing
                Dim bestScore As Double = 0
                For Each bin As ColorBin In bins
                    Dim score As Double = Math.Sqrt(bin.Count)
                    If picked.Count > 0 Then
                        Dim distance As Integer = GetDistance(bin, picked(GetNearestIndex(bin, picked)))
                        If distance < MinColorDistance Then Continue For
                        score *= Math.Sqrt(distance)
                    End If
                    If score > bestScore Then
                        bestScore = score
                        bestBin = bin
                    End If
                Next
                If bestBin Is Nothing Then Exit While
                picked.Add(Color.FromArgb(bestBin.R, bestBin.G, bestBin.B))
            End While
            Return picked
        End Function

        ''' <summary>
        ''' Moves each color to the average of the pixels that are closest to it (k-means)
        ''' </summary>
        Private Shared Function RefineColors(ByVal bins As List(Of ColorBin), ByVal palette As List(Of Color)) As List(Of Color)
            Dim refined As New List(Of Color)
            If palette.Count = 0 Then Return refined

            Dim counts(palette.Count - 1) As Integer
            Dim sumR(palette.Count - 1) As Integer
            Dim sumG(palette.Count - 1) As Integer
            Dim sumB(palette.Count - 1) As Integer
            For Each bin As ColorBin In bins
                Dim index As Integer = GetNearestIndex(bin, palette)
                counts(index) += bin.Count
                sumR(index) += bin.R * bin.Count
                sumG(index) += bin.G * bin.Count
                sumB(index) += bin.B * bin.Count
            Next
            For i As Integer = 0 To palette.Count - 1
                If counts(i) > 0 Then
                    refined.Add(Color.FromArgb(sumR(i) \ counts(i), sumG(i) \ counts(i), sumB(i) \ counts(i)))
                End If
            Next
            Return refined
        End Function

        Private Shared Function GetNearestIndex(ByVal bin As ColorBin, ByVal palette As List(Of Color)) As Integer
            Dim nearest As Integer = 0
            Dim nearestDistance As Integer = Integer.MaxValue
            For i As Integer = 0 To palette.Count - 1
                Dim distance As Integer = GetDistance(bin, palette(i))
                If distance < nearestDistance Then
                    nearestDistance = distance
                    nearest = i
                End If
            Next
            Return nearest
        End Function

        Private Shared Function GetDistance(ByVal bin As ColorBin, ByVal other As Color) As Integer
            Dim dR As Integer = bin.R - other.R
            Dim dG As Integer = bin.G - other.G
            Dim dB As Integer = bin.B - other.B
            Return (dR * dR) + (dG * dG) + (dB * dB)
        End Function

        Private Shared Function CompareLuminance(ByVal x As Color, ByVal y As Color) As Integer
            Return GetLuminance(x).CompareTo(GetLuminance(y))
        End Function

        Private Shared Function GetLuminance(ByVal value As Color) As Double
            Return (0.299 * value.R) + (0.587 * value.G) + (0.114 * value.B)
        End Function

    End Class

End Namespace
