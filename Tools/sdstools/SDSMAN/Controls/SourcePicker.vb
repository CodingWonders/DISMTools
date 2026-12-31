Imports System.ComponentModel
Imports SdsManager.Api.Models
Imports SdsManager.Dialogs
Imports SdsManager.Services

Namespace Controls

    ''' <summary>
    ''' The source of an import, placed in a dialog's designer: a path on the server, or a file of
    ''' this computer sent with POST /api/uploads. Set <see cref="Api"/> before
    ''' ResolveAsync, which gives what to send.
    ''' </summary>
    <Description("Source of an import: a path on the server or a local file that is uploaded.")>
    Public Class SourcePicker

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("SourcePicker")

        Private m_serverPlaceholder As String
        Private m_uploadedFile As String
        Private m_uploadId As String
        Private m_allowServerPath As Boolean = True

        Public Sub New()
            InitializeComponent()
            LocalizeControls()
        End Sub

        ''' <summary>The connection the local file is uploaded with.</summary>
        <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property Api As SdsApi

        <Category("Appearance"), Description("Caption above the server path.")>
        Public Property ServerCaption As String
            Get
                Return lblServer.Text
            End Get
            Set(value As String)
                lblServer.Text = value
            End Set
        End Property

        <Category("Appearance"), Description("Grey hint shown in the empty server path.")>
        Public Property ServerPlaceholder As String
            Get
                Return m_serverPlaceholder
            End Get
            Set(value As String)
                m_serverPlaceholder = value
            End Set
        End Property

        <Category("Appearance"), Description("Caption above the local file.")>
        Public Property LocalCaption As String
            Get
                Return lblLocal.Text
            End Get
            Set(value As String)
                lblLocal.Text = value
            End Set
        End Property

        <Category("Behavior"), DefaultValue(True), Description("False leaves only the local file, which is uploaded.")>
        Public Property AllowServerPath As Boolean
            Get
                Return m_allowServerPath
            End Get
            Set(value As Boolean)
                m_allowServerPath = value
                lblServer.Visible = value
                txtServerPath.Visible = value
            End Set
        End Property

        ''' <summary>The local file as typed, empty when a server path is used.</summary>
        <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property LocalFile As String
            Get
                Return txtLocalFile.Text.Trim()
            End Get
            Set(value As String)
                txtLocalFile.Text = value
            End Set
        End Property

        <Category("Behavior"), Description("Filter of the Browse dialog.")>
        Public Property FileFilter As String = "All files|*.*"

        Protected Overrides Sub OnLoad(e As EventArgs)
            MyBase.OnLoad(e)
            Ui.SetPlaceholder(txtServerPath, m_serverPlaceholder)
            If DesignMode OrElse Parent Is Nothing Then Exit Sub
            Ui.SetPlaceholder(txtLocalFile, Loc("BrowseDropFileHere.Message"))
            ' The file can be dropped anywhere on the page or dialog that holds the picker.
            Dim target As New FileDropTarget(Parent, FilterExtensions(), Sub(file As String, location As Point) txtLocalFile.Text = file, Function() Visible AndAlso Enabled)
        End Sub

        ''' <summary>The extensions of the first entry of the Browse filter: "Images|*.wim;*.esd|..." gives .wim and .esd.</summary>
        Private Function FilterExtensions() As String()
            Return FileFilter.Split("|"c)(1).Split(";"c).Select(Function(p As String) IO.Path.GetExtension(p.Trim())).ToArray()
        End Function

        Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
            Using dialog As New OpenFileDialog With {.Filter = FileFilter}
                If dialog.ShowDialog(FindForm()) = DialogResult.OK Then txtLocalFile.Text = dialog.FileName
            End Using
        End Sub

        ''' <summary>
        ''' Returns what to send: uploads the local file once if one is chosen, otherwise
        ''' checks that a server path was entered.
        ''' </summary>
        Public Async Function ResolveAsync() As Task(Of SourceChoice)
            Dim local As String = txtLocalFile.Text.Trim()
            If local.Length > 0 Then
                If Not IO.File.Exists(local) Then Throw New IO.FileNotFoundException(Loc.Format("LocalFileDoesNotExist.Message", local))
                If Not String.Equals(local, m_uploadedFile, StringComparison.OrdinalIgnoreCase) Then
                    m_uploadId = Await UploadAsync(local)
                    m_uploadedFile = local
                    lblStatus.Text = Loc.Format("Uploaded.Label", IO.Path.GetFileName(local))
                End If
                Return New SourceChoice With {.UploadId = m_uploadId}
            End If
            If Not m_allowServerPath Then Throw New InvalidOperationException(Loc("ChooseFileComputer.Message"))
            Dim path As String = txtServerPath.Text.Trim()
            If path.Length = 0 Then Throw New InvalidOperationException(Loc("EnterPathServerChooseFile.Message"))
            Return New SourceChoice With {.SourcePath = path}
        End Function

        ''' <summary>Uploads a local file with a progress window and returns the upload id.</summary>
        Private Async Function UploadAsync(localFile As String) As Task(Of String)
            If Api Is Nothing Then Throw New InvalidOperationException(Loc("SourcePickerHasNoConnection.Message"))
            Dim info As New IO.FileInfo(localFile)
            Dim connection As SdsApi = Api
            Dim result As UploadResult = Await TransferProgressDialog.RunAsync(FindForm(), Loc("Uploading.Label"),
                Loc.Format("SendingServer.Message", info.Name, Ui.FormatBytes(info.Length)),
                Function(progress, token) connection.UploadAsync(localFile, progress, token))
            Return result.UploadId
        End Function

        ''' <summary>Shows the texts of the designer in the language of the program (see the [SourcePicker] section of the language files).</summary>
        Private Sub LocalizeControls()
            lblServer.Text = Loc("lblServer.Text")
            lblLocal.Text = Loc("lblLocal.Text")
            btnBrowse.Text = Loc("btnBrowse.Text")
        End Sub

    End Class

    ''' <summary>The source of an import: a path on the server, or the id of an upload.</summary>
    Public NotInheritable Class SourceChoice
        Public Property SourcePath As String
        Public Property UploadId As String
    End Class

End Namespace
