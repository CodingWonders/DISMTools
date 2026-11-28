''' <summary>
''' Shows message boxes that follow the current theme. Use it instead of MsgBox and MessageBox.Show
''' </summary>
''' <remarks>
''' When no theme is loaded (for example, in the designer or very early during startup), or if the themed dialog cannot be
''' created, the native message box is shown instead. Code in this class must stay compatible with Visual Studio 2012 (VB 11)
''' </remarks>
Public NotInheritable Class ThemedMessageBox

    Private Sub New()
    End Sub

#Region "MsgBox equivalent"

    ''' <summary>
    ''' Shows a themed message box. Equivalent to <see cref="Microsoft.VisualBasic.Interaction.MsgBox"/>
    ''' </summary>
    ''' <param name="Prompt">The message to show</param>
    ''' <param name="Buttons">The buttons, icon, default button and options of the message box</param>
    ''' <param name="Title">The title of the message box. If it is not specified, the application title is used</param>
    ''' <returns>The button the user clicked</returns>
    Public Shared Function MsgBox(Prompt As Object, Optional Buttons As MsgBoxStyle = MsgBoxStyle.OkOnly, Optional Title As Object = Nothing) As MsgBoxResult
        Dim text As String = If(Prompt Is Nothing, "", Prompt.ToString())
        Dim caption As String = If(Title Is Nothing, Nothing, Title.ToString())
        If String.IsNullOrEmpty(caption) Then caption = GetApplicationTitle()

        Dim style As Integer = CInt(Buttons)
        Dim boxButtons As MessageBoxButtons = CType(style And &H7, MessageBoxButtons)
        Dim icon As MessageBoxIcon = CType(style And &H70, MessageBoxIcon)
        Dim defaultButton As MessageBoxDefaultButton = CType(style And &H300, MessageBoxDefaultButton)
        Dim rtlReading As Boolean = (style And MsgBoxStyle.MsgBoxRtlReading) <> 0
        Dim rightAlign As Boolean = (style And MsgBoxStyle.MsgBoxRight) <> 0
        Dim topMost As Boolean = (style And (MsgBoxStyle.SystemModal Or MsgBoxStyle.MsgBoxSetForeground)) <> 0

        If Not CanUseThemedDialog() Then
            Return Microsoft.VisualBasic.Interaction.MsgBox(Prompt, Buttons, Title)
        End If
        Dim result As DialogResult = ShowCore(Nothing, text, caption, boxButtons, icon, defaultButton, rtlReading, rightAlign, topMost)
        Return CType(CInt(result), MsgBoxResult)
    End Function

    Private Shared Function GetApplicationTitle() As String
        Try
            If Not String.IsNullOrEmpty(My.Application.Info.Title) Then Return My.Application.Info.Title
        Catch ex As Exception
        End Try
        Return Application.ProductName
    End Function

#End Region

#Region "MessageBox.Show equivalents"

    ''' <summary>
    ''' Shows a themed message box. Equivalent to <see cref="System.Windows.Forms.MessageBox.Show(String)"/>
    ''' </summary>
    Public Shared Function Show(text As String, Optional caption As String = "", Optional buttons As MessageBoxButtons = MessageBoxButtons.OK,
                                Optional icon As MessageBoxIcon = MessageBoxIcon.None,
                                Optional defaultButton As MessageBoxDefaultButton = MessageBoxDefaultButton.Button1,
                                Optional options As MessageBoxOptions = 0) As DialogResult
        Return ShowWithOptions(Nothing, text, caption, buttons, icon, defaultButton, options)
    End Function

    ''' <summary>
    ''' Shows a themed message box in front of a window. Equivalent to <see cref="System.Windows.Forms.MessageBox.Show(IWin32Window, String)"/>
    ''' </summary>
    Public Shared Function Show(owner As IWin32Window, text As String, Optional caption As String = "", Optional buttons As MessageBoxButtons = MessageBoxButtons.OK,
                                Optional icon As MessageBoxIcon = MessageBoxIcon.None,
                                Optional defaultButton As MessageBoxDefaultButton = MessageBoxDefaultButton.Button1,
                                Optional options As MessageBoxOptions = 0) As DialogResult
        Return ShowWithOptions(owner, text, caption, buttons, icon, defaultButton, options)
    End Function

    Private Shared Function ShowWithOptions(owner As IWin32Window, text As String, caption As String, buttons As MessageBoxButtons,
                                            icon As MessageBoxIcon, defaultButton As MessageBoxDefaultButton, options As MessageBoxOptions) As DialogResult
        If Not CanUseThemedDialog() Then
            If owner Is Nothing Then
                Return System.Windows.Forms.MessageBox.Show(text, caption, buttons, icon, defaultButton, options)
            End If
            Return System.Windows.Forms.MessageBox.Show(owner, text, caption, buttons, icon, defaultButton, options)
        End If
        Dim rtlReading As Boolean = (options And MessageBoxOptions.RtlReading) <> 0
        Dim rightAlign As Boolean = (options And MessageBoxOptions.RightAlign) <> 0
        Dim topMost As Boolean = (options And (MessageBoxOptions.DefaultDesktopOnly Or MessageBoxOptions.ServiceNotification)) <> 0
        Return ShowCore(owner, text, caption, buttons, icon, defaultButton, rtlReading, rightAlign, topMost)
    End Function

#End Region

#Region "Implementation"

    Private Shared Function CanUseThemedDialog() As Boolean
        If System.ComponentModel.LicenseManager.UsageMode = System.ComponentModel.LicenseUsageMode.Designtime Then Return False
        Return ThemedControlHelper.GetTheme() IsNot Nothing
    End Function

    Private Shared Function ResolveOwner(owner As IWin32Window) As Control
        Dim ownerControl As Control = TryCast(owner, Control)
        If ownerControl Is Nothing AndAlso owner IsNot Nothing Then
            Try
                ownerControl = Control.FromHandle(owner.Handle)
            Catch ex As Exception
                ownerControl = Nothing
            End Try
        End If
        If ownerControl Is Nothing Then ownerControl = Form.ActiveForm
        If ownerControl IsNot Nothing Then
            If ownerControl.IsDisposed Then Return Nothing
            Dim top As Control = ownerControl.TopLevelControl
            If top IsNot Nothing Then ownerControl = top
        End If
        Return ownerControl
    End Function

    Private Shared Function ShowCore(owner As IWin32Window, text As String, caption As String, buttons As MessageBoxButtons, icon As MessageBoxIcon,
                                     defaultButton As MessageBoxDefaultButton, rtlReading As Boolean, rightAlign As Boolean, topMost As Boolean) As DialogResult
        Dim ownerControl As Control = ResolveOwner(owner)

        ' Message boxes can be requested from background threads. The dialog is shown on the owner's (UI) thread
        If ownerControl IsNot Nothing AndAlso ownerControl.IsHandleCreated AndAlso ownerControl.InvokeRequired Then
            Dim marshalledOwner As Control = ownerControl
            Return CType(ownerControl.Invoke(New Func(Of DialogResult)(Function() ShowCore(marshalledOwner, text, caption, buttons, icon, defaultButton, rtlReading, rightAlign, topMost))), DialogResult)
        End If
        If ownerControl IsNot Nothing AndAlso (Not ownerControl.IsHandleCreated OrElse Not ownerControl.Visible) Then ownerControl = Nothing

        Dim dialog As ThemedMessageBoxForm
        Try
            dialog = New ThemedMessageBoxForm(text, caption, buttons, icon, defaultButton, rtlReading, rightAlign)
        Catch ex As Exception
            ' The themed dialog could not be built; show the native message box instead
            If ownerControl Is Nothing Then
                Return System.Windows.Forms.MessageBox.Show(text, caption, buttons, icon, defaultButton)
            End If
            Return System.Windows.Forms.MessageBox.Show(ownerControl, text, caption, buttons, icon, defaultButton)
        End Try

        Using dialog
            dialog.TopMost = topMost
            If ownerControl IsNot Nothing Then
                dialog.StartPosition = FormStartPosition.CenterParent
                dialog.ShowInTaskbar = False
                Return dialog.ShowDialog(ownerControl)
            End If
            dialog.StartPosition = FormStartPosition.CenterScreen
            dialog.ShowInTaskbar = True
            Return dialog.ShowDialog()
        End Using
    End Function

#End Region

End Class
