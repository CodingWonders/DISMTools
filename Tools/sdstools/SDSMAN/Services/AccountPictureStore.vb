Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging
Imports System.IO
Imports System.Security.Cryptography
Imports System.Text

Namespace Services

    ''' <summary>
    ''' Profile pictures the user picked for accounts, kept on this computer in
    ''' %AppData%\SdsManager\Pictures as one square PNG per account. The file name is a hash of
    ''' the account name, so DOMAIN\user and user@domain spellings are each their own entry.
    ''' </summary>
    Public NotInheritable Class AccountPictureStore

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("AccountPictureStore")

        ''' <summary>Side of the stored square picture, in pixels: sharp up to high DPI.</summary>
        Private Const StoredSize As Integer = 256

        ''' <summary>The EXIF tag that says how a camera was held.</summary>
        Private Const OrientationTag As Integer = &H112

        ''' <summary>File types offered by the picture picker.</summary>
        Public Shared ReadOnly Property FileFilter As String
            Get
                Return Loc("PicturesPngJpgJpegBmp.Message")
            End Get
        End Property

        Private Sub New()
        End Sub

        Private Shared ReadOnly Property FolderPath As String
            Get
                Return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SdsManager", "Pictures")
            End Get
        End Property

        Private Shared Function FilePath(accountName As String) As String
            Dim key As String = If(accountName, String.Empty).Trim().ToUpperInvariant()
            Dim hash As Byte()
            Using sha As SHA256 = SHA256.Create()
                hash = sha.ComputeHash(Encoding.UTF8.GetBytes(key))
            End Using
            Dim name As New StringBuilder()
            For Each b As Byte In hash
                name.Append(b.ToString("x2"))
            Next
            Return Path.Combine(FolderPath, name.ToString() & ".png")
        End Function

        ''' <summary>True when the account has a picture of its own.</summary>
        Public Shared Function HasPicture(accountName As String) As Boolean
            If String.IsNullOrWhiteSpace(accountName) Then Return False
            Return File.Exists(FilePath(accountName))
        End Function

        ''' <summary>
        ''' The account's picture, or Nothing when it has none or the file is unreadable.
        ''' The caller owns the returned bitmap; the file is not kept open.
        ''' </summary>
        Public Shared Function Load(accountName As String) As Bitmap
            If Not HasPicture(accountName) Then Return Nothing
            Dim target As String = FilePath(accountName)
            Try
                Using stream As New MemoryStream(File.ReadAllBytes(target))
                    Using img As Image = Image.FromStream(stream)
                        Return New Bitmap(img)
                    End Using
                End Using
            Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException OrElse TypeOf ex Is ArgumentException
                Trace.TraceWarning("Could not read account picture {0}: {1}", target, ex.Message)
                Return Nothing
            End Try
        End Function

        ''' <summary>
        ''' Opens a picture the user picked, as it is stored in the file. The caller owns the returned bitmap; the file is not kept
        ''' open. Throws when the file cannot be read or is not a picture, with a message fit for the user.
        ''' </summary>
        ''' <param name="upright">Gets what turns the picture upright, when it is a photo that says how.</param>
        Public Shared Function OpenPicture(sourceFile As String, ByRef upright As RotateFlipType) As Bitmap
            Try
                Using stream As New MemoryStream(File.ReadAllBytes(sourceFile))
                    Using img As Image = Image.FromStream(stream)
                        upright = TurnUpright(img)
                        Return New Bitmap(img)
                    End Using
                End Using
            Catch ex As ArgumentException
                Throw New InvalidDataException(Loc("FileNotPictureProgramCan.Message"), ex)
            End Try
        End Function

        ''' <summary>
        ''' What turns a photo upright. Phones store the picture as the sensor saw it and note in the
        ''' EXIF orientation how the phone was held; GDI+ ignores that note.
        ''' </summary>
        Private Shared Function TurnUpright(photo As Image) As RotateFlipType
            If Not photo.PropertyIdList.Contains(OrientationTag) Then Return RotateFlipType.RotateNoneFlipNone
            Dim value As Byte() = photo.GetPropertyItem(OrientationTag).Value
            If value Is Nothing OrElse value.Length < 2 Then Return RotateFlipType.RotateNoneFlipNone
            Select Case BitConverter.ToUInt16(value, 0)
                Case 2
                    Return RotateFlipType.RotateNoneFlipX
                Case 3
                    Return RotateFlipType.Rotate180FlipNone
                Case 4
                    Return RotateFlipType.RotateNoneFlipY
                Case 5
                    Return RotateFlipType.Rotate90FlipX
                Case 6
                    Return RotateFlipType.Rotate90FlipNone
                Case 7
                    Return RotateFlipType.Rotate270FlipX
                Case 8
                    Return RotateFlipType.Rotate270FlipNone
                Case Else
                    Return RotateFlipType.RotateNoneFlipNone
            End Select
        End Function

        ''' <summary>
        ''' Makes a square part of a picture the account's picture, scaled down to
        ''' <see cref="StoredSize"/> when it is larger. Throws when it cannot be written, with a
        ''' message fit for the user.
        ''' </summary>
        ''' <param name="crop">The square to keep, in pixels of the picture.</param>
        Public Shared Sub Save(accountName As String, source As Image, crop As RectangleF)
            If String.IsNullOrWhiteSpace(accountName) Then Throw New ArgumentException(Loc("NoAccountSigned.Message"))

            Dim outSize As Integer = Math.Max(1, Math.Min(StoredSize, CInt(crop.Width)))
            Using square As New Bitmap(outSize, outSize, PixelFormat.Format32bppArgb)
                Using g As Graphics = Graphics.FromImage(square)
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality
                    g.SmoothingMode = SmoothingMode.HighQuality
                    g.DrawImage(source, New RectangleF(0, 0, outSize, outSize), crop, GraphicsUnit.Pixel)
                End Using
                Directory.CreateDirectory(FolderPath)
                square.Save(FilePath(accountName), ImageFormat.Png)
            End Using
        End Sub

        ''' <summary>Goes back to the initials avatar for the account.</summary>
        Public Shared Sub Remove(accountName As String)
            If String.IsNullOrWhiteSpace(accountName) Then Exit Sub
            Dim target As String = FilePath(accountName)
            Try
                If File.Exists(target) Then File.Delete(target)
            Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
                Trace.TraceWarning("Could not delete account picture {0}: {1}", target, ex.Message)
            End Try
        End Sub

    End Class

End Namespace
