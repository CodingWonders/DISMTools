Imports SdsManager.Controls

Namespace Dialogs

    ''' <summary>Lets the user move and zoom a picture to choose the part the account shows.</summary>
    Public Class AccountPictureDialog

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("AccountPictureDialog")

        Private ReadOnly m_picture As Image
        Private ReadOnly m_upright As RotateFlipType

        ' True while the slider is following the picture, not the user.
        Private m_updatingSlider As Boolean

        ''' <summary>For the designer.</summary>
        Public Sub New()
            InitializeComponent()
            LocalizeControls()
            ThemeHelper.ApplyColors(Me)
        End Sub

        ''' <param name="picture">Stays the caller's, but is turned in place as the user chooses, so that CropArea fits it.</param>
        ''' <param name="upright">What turns the picture upright. The user is only asked when it needs turning.</param>
        Public Sub New(picture As Image, upright As RotateFlipType)
            Me.New()
            m_picture = picture
            m_upright = upright
            If upright = RotateFlipType.RotateNoneFlipNone Then
                pnlBody.Controls.Remove(chkUpright)
                chkUpright.Dispose()
            Else
                m_picture.RotateFlip(upright)
            End If
            picCrop.SetPicture(m_picture)
        End Sub

        Private Sub chkUpright_CheckedChanged(sender As Object, e As EventArgs) Handles chkUpright.CheckedChanged
            If m_picture Is Nothing Then Exit Sub
            m_picture.RotateFlip(If(chkUpright.Checked, m_upright, Opposite(m_upright)))
            picCrop.SetPicture(m_picture)
        End Sub

        ''' <summary>What undoes a turn. Only the quarter turns without a flip do not undo themselves.</summary>
        Private Shared Function Opposite(turn As RotateFlipType) As RotateFlipType
            Select Case turn
                Case RotateFlipType.Rotate90FlipNone
                    Return RotateFlipType.Rotate270FlipNone
                Case RotateFlipType.Rotate270FlipNone
                    Return RotateFlipType.Rotate90FlipNone
                Case Else
                    Return turn
            End Select
        End Function

        ''' <summary>The square the user chose, in pixels of the picture.</summary>
        Public ReadOnly Property CropArea As RectangleF
            Get
                Return picCrop.CropArea
            End Get
        End Property

        Private Sub trkZoom_ValueChanged(sender As Object, e As EventArgs) Handles trkZoom.ValueChanged
            If Not m_updatingSlider Then picCrop.Zoom = trkZoom.Value / 100.0F
        End Sub

        Private Sub picCrop_ZoomChanged(sender As Object, e As EventArgs) Handles picCrop.ZoomChanged
            m_updatingSlider = True
            Try
                trkZoom.Value = Math.Max(trkZoom.Minimum, Math.Min(trkZoom.Maximum, CInt(picCrop.Zoom * 100.0F)))
            Finally
                m_updatingSlider = False
            End Try
        End Sub

        Protected Overrides Sub OnLoad(e As EventArgs)
            MyBase.OnLoad(e)
            FitToContent()
            ' It was centred at the size of the designer
            CenterToParent()
        End Sub

        ''' <summary>Sizes the dialog to its content: the hint takes more lines in some languages.</summary>
        Private Sub FitToContent()
            PerformLayout()
            Dim content As Integer = pnlBody.Controls.Cast(Of Control)().Sum(Function(c As Control) c.Height) + pnlBody.Padding.Vertical
            ClientSize = New Size(ClientSize.Width, content + pnlButtons.Height)
        End Sub

        ''' <summary>Shows the texts of the designer in the language of the program (see the [AccountPictureDialog] section of the language files).</summary>
        Private Sub LocalizeControls()
            Text = Loc("Form.Text")
            lblLead.Text = Loc("lblLead.Text")
            picCrop.AccessibleName = Loc("picCrop.AccessibleName")
            lblZoom.Text = Loc("lblZoom.Text")
            trkZoom.AccessibleName = Loc("lblZoom.Text")
            chkUpright.Text = Loc("chkUpright.Text")
            btnCancel.Text = Loc("btnCancel.Text")
            btnOk.Text = Loc("btnOk.Text")
        End Sub

    End Class

End Namespace
