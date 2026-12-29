Imports SdsManager.Controls
Imports SdsManager.Services

Namespace Dialogs

    ''' <summary>
    ''' Offers the newer versions of the SDS components of this computer that come with DISMTools, and installs them.
    ''' Needs administrator rights.
    ''' </summary>
    Public Class ServerUpdateDialog

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("ServerUpdateDialog")

        Private ReadOnly m_server As LocalServer
        Private ReadOnly m_packageFolder As String
        Private ReadOnly m_updates As List(Of ComponentUpdate)
        Private m_busy As Boolean

        ''' <summary>For the designer.</summary>
        Public Sub New()
            InitializeComponent()
            LocalizeControls()
            ThemeHelper.ApplyColors(Me)
        End Sub

        Public Sub New(server As LocalServer, packageFolder As String, updates As List(Of ComponentUpdate))
            Me.New()
            m_server = server
            m_packageFolder = packageFolder
            m_updates = updates
            For Each update As ComponentUpdate In updates
                lvComponents.Items.Add(New ListViewItem({DescribeComponent(update.Component), update.InstalledVersion, update.NewVersion}))
            Next
        End Sub

        Private Shared Function DescribeComponent(component As SdsComponent) As String
            Select Case component
                Case SdsComponent.Server
                    Return Loc("Server.Label")
                Case SdsComponent.SharpPxe
                    Return Loc("SharpPXE.Label")
                Case SdsComponent.WebConsole
                    Return Loc("WebConsole.Label")
                Case Else
                    Return Loc("BootFiles.Label")
            End Select
        End Function

        Private Async Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
            If m_busy Then Exit Sub
            ' A newer server can need a .NET runtime that the installed one did not.
            If Not ServerPreparer.IsSelfContained(ServerPreparer.FindPackage(m_packageFolder, ServerPreparer.ServerPackagePattern)) AndAlso
               Not DotNetRuntimeDialog.EnsureInstalled(Me) Then Exit Sub

            m_busy = True
            btnUpdate.Enabled = False
            btnClose.Enabled = False
            barProgress.Visible = True
            Dim problem As Exception = Nothing
            Try
                Dim progress As New Progress(Of ServerPrepProgress)(AddressOf ShowProgress)
                Dim updater As New ServerUpdater(m_server, m_packageFolder, m_updates, progress)
                Await Task.Run(Sub() updater.Run())
            Catch ex As Exception
                problem = ex
            End Try
            m_busy = False

            btnClose.Text = Loc("Close.Label")
            btnClose.Enabled = True
            btnClose.Focus()
            If problem Is Nothing Then
                lblStatus.Text = Loc("Done.Message")
            Else
                barProgress.Visible = False
                lblStatus.Text = Loc("Failed.Label")
                ThemedMessageBox.Show(Me, problem.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Sub

        Private Sub ShowProgress(progress As ServerPrepProgress)
            ' Progress arrives through the message queue, so the last one can come after the end.
            barProgress.Value = progress.Percent
            If m_busy Then lblStatus.Text = progress.Detail
        End Sub

        ''' <summary>An update cannot be left halfway: the window stays until it ends.</summary>
        Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
            If m_busy Then e.Cancel = True
            MyBase.OnFormClosing(e)
        End Sub

        ''' <summary>Shows the texts of the designer in the language of the program (see the [ServerUpdateDialog] section of the language files).</summary>
        Private Sub LocalizeControls()
            Text = Loc("Form.Text")
            lblIntro.Text = Loc("lblIntro.Text")
            colComponent.Text = Loc("colComponent.Text")
            colInstalled.Text = Loc("colInstalled.Text")
            colNew.Text = Loc("colNew.Text")
            lblNote.Text = Loc("lblNote.Text")
            btnUpdate.Text = Loc("btnUpdate.Text")
            btnClose.Text = Loc("btnClose.Text")
            lblStatus.Text = ""
        End Sub

    End Class

End Namespace
