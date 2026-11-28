''' <summary>
''' Subclasses a native edit window inside a composite control (the edit box of a combo box or a numeric up-down)
''' so its disabled state is painted with the theme's disabled foreground color
''' </summary>
''' <remarks>Code in this class must stay compatible with Visual Studio 2012 (VB 11)</remarks>
Friend Class ThemedEditSubclass
    Inherits NativeWindow

    Private ReadOnly _owner As Control
    Private ReadOnly _painter As Action(Of Graphics)
    Private _failed As Boolean

    ''' <summary>
    ''' Creates the subclass. Call AssignHandle to attach it to the edit window
    ''' </summary>
    ''' <param name="owner">The control that contains the edit window. Its enabled state and theme are used</param>
    ''' <param name="painter">The routine that paints the disabled edit window</param>
    Public Sub New(owner As Control, painter As Action(Of Graphics))
        _owner = owner
        _painter = painter
    End Sub

    Protected Overrides Sub WndProc(ByRef m As Message)
        If m.Msg = ThemedNativeHelper.WM_PAINT AndAlso Not _failed AndAlso Not _owner.Enabled AndAlso ThemedControlHelper.HasTheme(_owner) Then
            If Not ThemedNativeHelper.OwnerPaintWindow(m, _painter) Then
                ' Fall back to native painting for good
                _failed = True
                ThemedNativeHelper.InvalidateRect(m.HWnd, IntPtr.Zero, True)
            End If
            Exit Sub
        End If
        MyBase.WndProc(m)
    End Sub

End Class
