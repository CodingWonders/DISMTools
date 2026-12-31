Imports System.Runtime.InteropServices
Imports System.Text
Imports SdsManager.Services

Namespace Controls

    ''' <summary>
    ''' Lets one file (or one folder) be dropped from File Explorer on a control, its child controls
    ''' included. Create it after the control; it lives as long as the control does.
    ''' Windows blocks OLE drag and drop from Explorer to an elevated program, so when SDS Manager is
    ''' elevated this uses the older WM_DROPFILES message, which can be let through.
    ''' </summary>
    Public NotInheritable Class FileDropTarget
        Implements IMessageFilter

        Private Shared ReadOnly s_elevated As Boolean = ServerHost.GetWindowsAdminState() = WindowsAdminState.Elevated

        Private ReadOnly m_target As Control
        Private ReadOnly m_extensions As String()
        Private ReadOnly m_dropped As Action(Of String, Point)
        Private ReadOnly m_canDrop As Func(Of Boolean)
        Private m_path As String

        ''' <param name="extensions">The accepted files, like ".wim". Nothing accepts a folder instead.</param>
        ''' <param name="dropped">Gets the path, and where it was dropped in screen coordinates.</param>
        ''' <param name="canDrop">Says whether a drop is welcome now. Nothing means always.</param>
        Public Sub New(target As Control, extensions As String(), dropped As Action(Of String, Point), Optional canDrop As Func(Of Boolean) = Nothing)
            m_target = target
            m_extensions = extensions
            m_dropped = dropped
            m_canDrop = canDrop
            If s_elevated Then
                AddHandler target.HandleCreated, AddressOf Target_HandleCreated
                If target.IsHandleCreated Then AcceptMessages()
                Application.AddMessageFilter(Me)
                AddHandler target.Disposed, AddressOf Target_Disposed
            Else
                target.AllowDrop = True
                AddHandler target.DragEnter, AddressOf Target_DragEnter
                AddHandler target.DragOver, AddressOf Target_DragOver
                AddHandler target.DragDrop, AddressOf Target_DragDrop
            End If
        End Sub

        ''' <summary>The only path that is dragged when it is one this target takes, otherwise Nothing.</summary>
        Private Function PathToAccept(paths As String()) As String
            If paths Is Nothing OrElse paths.Length <> 1 Then Return Nothing
            If m_extensions Is Nothing Then Return If(IO.Directory.Exists(paths(0)), paths(0), Nothing)
            If Not m_extensions.Contains(IO.Path.GetExtension(paths(0)), StringComparer.OrdinalIgnoreCase) Then Return Nothing
            Return If(IO.File.Exists(paths(0)), paths(0), Nothing)
        End Function

        ''' <summary>False while another dialog is open over the window, or the window has no use for a file.</summary>
        Private Function IsWelcome() As Boolean
            Dim window As Form = m_target.FindForm()
            Return window IsNot Nothing AndAlso window.CanFocus AndAlso m_target.CanFocus AndAlso (m_canDrop Is Nothing OrElse m_canDrop())
        End Function

        ''' <summary>Hands the path over once the drop has ended, so that Explorer does not wait for what it starts.</summary>
        Private Sub Deliver(path As String, location As Point)
            m_target.BeginInvoke(New Action(
                Sub()
                    If m_target.IsDisposed OrElse Not IsWelcome() Then Exit Sub
                    m_target.FindForm().Activate()
                    m_dropped(path, location)
                End Sub))
        End Sub

#Region "OLE drag and drop"

        Private Sub Target_DragEnter(sender As Object, e As DragEventArgs)
            m_path = Nothing
            If e.Data.GetDataPresent(DataFormats.FileDrop) Then m_path = PathToAccept(TryCast(e.Data.GetData(DataFormats.FileDrop), String()))
            Target_DragOver(sender, e)
        End Sub

        Private Sub Target_DragOver(sender As Object, e As DragEventArgs)
            e.Effect = If(m_path IsNot Nothing AndAlso IsWelcome(), e.AllowedEffect And DragDropEffects.Copy, DragDropEffects.None)
        End Sub

        Private Sub Target_DragDrop(sender As Object, e As DragEventArgs)
            If m_path IsNot Nothing Then Deliver(m_path, New Point(e.X, e.Y))
        End Sub

#End Region

#Region "WM_DROPFILES"

        Private Const WM_DROPFILES As Integer = &H233
        Private Const WM_COPYDATA As Integer = &H4A
        Private Const WM_COPYGLOBALDATA As Integer = &H49
        Private Const MSGFLT_ALLOW As Integer = 1

        <DllImport("user32.dll")>
        Private Shared Function ChangeWindowMessageFilterEx(hWnd As IntPtr, message As Integer, action As Integer, status As IntPtr) As <MarshalAs(UnmanagedType.Bool)> Boolean
        End Function

        <DllImport("shell32.dll")>
        Private Shared Sub DragAcceptFiles(hWnd As IntPtr, <MarshalAs(UnmanagedType.Bool)> accept As Boolean)
        End Sub

        <DllImport("shell32.dll", CharSet:=CharSet.Unicode)>
        Private Shared Function DragQueryFile(hDrop As IntPtr, index As Integer, file As StringBuilder, size As Integer) As Integer
        End Function

        <DllImport("shell32.dll")>
        Private Shared Sub DragFinish(hDrop As IntPtr)
        End Sub

        Private Sub Target_HandleCreated(sender As Object, e As EventArgs)
            AcceptMessages()
        End Sub

        Private Sub Target_Disposed(sender As Object, e As EventArgs)
            Application.RemoveMessageFilter(Me)
        End Sub

        Private Sub AcceptMessages()
            For Each message As Integer In {WM_DROPFILES, WM_COPYDATA, WM_COPYGLOBALDATA}
                ChangeWindowMessageFilterEx(m_target.Handle, message, MSGFLT_ALLOW, IntPtr.Zero)
            Next
            DragAcceptFiles(m_target.Handle, True)
        End Sub

        Private Function PreFilterMessage(ByRef m As Message) As Boolean Implements IMessageFilter.PreFilterMessage
            If m.Msg <> WM_DROPFILES OrElse Not m_target.IsHandleCreated OrElse m.HWnd <> m_target.Handle Then Return False
            Dim paths(DragQueryFile(m.WParam, -1, Nothing, 0) - 1) As String
            For i As Integer = 0 To paths.Length - 1
                Dim text As New StringBuilder(DragQueryFile(m.WParam, i, Nothing, 0) + 1)
                DragQueryFile(m.WParam, i, text, text.Capacity)
                paths(i) = text.ToString()
            Next
            DragFinish(m.WParam)
            ' This message cannot refuse a file while it is dragged, only once it is dropped.
            Dim path As String = PathToAccept(paths)
            If path IsNot Nothing AndAlso IsWelcome() Then
                Deliver(path, Cursor.Position)
            Else
                System.Media.SystemSounds.Beep.Play()
            End If
            Return True
        End Function

#End Region

    End Class

End Namespace
