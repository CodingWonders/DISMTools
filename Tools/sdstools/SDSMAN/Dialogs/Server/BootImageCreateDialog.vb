Imports System.IO
Imports System.Threading
Imports SdsManager.Controls
Imports SdsManager.Services

Namespace Dialogs

    ''' <summary>
    ''' Creates a DTPE boot image for this server with the PE Helper of DISMTools. Says what is missing when the Windows ADK
    ''' does not have the parts for it.
    ''' </summary>
    Public Class BootImageCreateDialog

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("BootImageCreateDialog")

        Private ReadOnly m_helper As String
        Private ReadOnly m_target As String
        Private m_cancel As CancellationTokenSource

        ''' <summary>For the designer.</summary>
        Public Sub New()
            Me.New(Nothing, Nothing)
        End Sub

        ''' <param name="target">The boot image of the server, which the new one takes the place of.</param>
        ''' <param name="packageFolder">Folder of the SDS packages, another place to find the PE Helper. Can be Nothing.</param>
        Public Sub New(target As String, packageFolder As String)
            InitializeComponent()
            LocalizeControls()
            ThemeHelper.ApplyColors(Me)
            m_target = target
            m_helper = DtpeImageBuilder.FindHelper(packageFolder)
            CheckRequirements()
        End Sub

        Private Sub CheckRequirements()
            Dim missing As List(Of DtpeRequirement) = DtpeImageBuilder.FindMissing(m_helper)
            btnOk.Enabled = missing.Count = 0
            If missing.Count = 0 Then
                lblRequirements.Text = Loc("Ready.Message")
                lblRequirements.ForeColor = Ui.Good
                Exit Sub
            End If
            lblRequirements.Text = Loc("Missing.Label") & String.Concat(missing.Select(Function(m As DtpeRequirement) Environment.NewLine & "•  " & Loc(m.ToString() & ".Label")))
            lblRequirements.ForeColor = Ui.Warn
            chkDrivers.Enabled = False
        End Sub

        Private Async Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
            ShowError(Nothing)
            Dim drivers As Boolean = chkDrivers.Checked
            Dim log As String = Path.Combine(Path.GetTempPath(), "SDSMAN_DTPE.log")
            Dim progress As New Progress(Of DtpeProgress)(AddressOf ShowProgress)
            SetRunning(True)
            Dim token As CancellationToken = m_cancel.Token
            Try
                Await Task.Run(Sub() DtpeImageBuilder.CreateInPlace(m_helper, m_target, drivers, log, progress, token))
                SetRunning(False)
                DialogResult = DialogResult.OK
            Catch ex As OperationCanceledException
                SetRunning(False)
                ShowError(Loc("Cancelled.Message"))
            Catch ex As Exception
                SetRunning(False)
                ShowError(ex.Message)
            End Try
        End Sub

        Private Sub ShowProgress(value As DtpeProgress)
            If m_cancel Is Nothing Then Exit Sub
            barProgress.Value = Math.Max(0, Math.Min(100, value.Percent))
            If Not m_cancel.IsCancellationRequested Then lblStage.Text = Loc("Step" & value.Step & ".Label")
        End Sub

        Private Sub SetRunning(running As Boolean)
            m_cancel = If(running, New CancellationTokenSource(), Nothing)
            btnOk.Enabled = Not running
            btnCancel.Enabled = True
            chkDrivers.Enabled = Not running
            barProgress.Value = 0
            lblStage.Text = If(running, Loc("StepFILES.Label"), String.Empty)
            barProgress.Visible = running
            lblStage.Visible = running
            FitToContent()
        End Sub

        Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
            ' While it runs, Cancel and the close button only ask it to stop: the image has to be unmounted first.
            If m_cancel IsNot Nothing Then
                e.Cancel = True
                DialogResult = DialogResult.None
                btnCancel.Enabled = False
                lblStage.Text = Loc("Stopping.Message")
                m_cancel.Cancel()
            End If
            MyBase.OnFormClosing(e)
        End Sub

        Protected Overrides Sub OnLoad(e As EventArgs)
            MyBase.OnLoad(e)
            FitToContent()
            ' It was centred at the size of the designer
            CenterToParent()
        End Sub

        ''' <summary>Sizes the dialog to its content.</summary>
        Private Sub FitToContent()
            PerformLayout()
            Dim content As Integer = pnlBody.Controls.Cast(Of Control)().Where(Function(c As Control) c.Visible).Sum(Function(c As Control) c.Height) + pnlBody.Padding.Vertical + If(lblError.Visible, lblError.Height, 0)
            ClientSize = New Size(ClientSize.Width, content + pnlButtons.Height)
        End Sub

        ''' <summary>Shows a message in the error line; Nothing hides it.</summary>
        Private Sub ShowError(message As String)
            lblError.Text = message
            lblError.Visible = Not String.IsNullOrEmpty(message)
            If IsHandleCreated Then FitToContent()
        End Sub

        ''' <summary>Shows the texts of the designer in the language of the program (see the [BootImageCreateDialog] section of the language files).</summary>
        Private Sub LocalizeControls()
            Text = Loc("Form.Text")
            lblLead.Text = Loc("lblLead.Text")
            chkDrivers.Text = Loc("chkDrivers.Text")
            btnCancel.Text = Loc("btnCancel.Text")
            btnOk.Text = Loc("btnOk.Text")
        End Sub

    End Class

End Namespace
