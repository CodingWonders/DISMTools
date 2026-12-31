Imports System.ComponentModel

''' <summary>
''' A button that uses the current theme: a rounded face with hover, pressed, default and focus states, and the theme's
''' disabled foreground color when disabled
''' </summary>
''' <remarks>In the designer it behaves exactly like a standard button</remarks>
<ToolboxItem(True)>
Public Class ThemedButton
    Inherits Button

    Private ReadOnly _designMode As Boolean
    Private _hover As Boolean
    Private _mousePressed As Boolean
    Private _keyPressed As Boolean

    Public Sub New()
        MyBase.New()
        _designMode = (LicenseManager.UsageMode = LicenseUsageMode.Designtime)
        If Not _designMode Then
            SetStyle(ControlStyles.OptimizedDoubleBuffer Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.ResizeRedraw, True)
        End If
    End Sub

    Protected Overrides Sub CreateHandle()
        ' System-drawn buttons never call OnPaint, so they are switched to the standard style at run time.
        ' This is done here, right before the handle is created, because designer code adds controls to their
        ' containers before setting their properties (InitLayout would run before FlatStyle is set)
        If Not _designMode AndAlso Not ThemedControlHelper.IsDesignMode(Me) AndAlso FlatStyle = FlatStyle.System Then
            FlatStyle = FlatStyle.Standard
        End If
        MyBase.CreateHandle()
    End Sub

    Private Function ShouldOwnerDraw() As Boolean
        If _designMode OrElse FlatStyle = FlatStyle.System Then Return False
        If Not ThemedControlHelper.HasTheme(Me) Then Return False
        Return True
    End Function

    Protected Overrides Sub OnPaint(pevent As PaintEventArgs)
        If Not ShouldOwnerDraw() Then
            MyBase.OnPaint(pevent)
            Exit Sub
        End If
        Try
            Dim pressed As Boolean = _keyPressed OrElse (_mousePressed AndAlso _hover)
            ThemedButtonPainter.PaintPushButton(Me, pevent, True, _hover, pressed,
                                                False, IsDefault, Focused AndAlso ShowFocusCues, ShowKeyboardCues)
        Catch ex As Exception
            MyBase.OnPaint(pevent)
            Exit Sub
        End Try
        ThemedControlHelper.RaisePaintEvent(Me, Events, pevent)
    End Sub

    Public Overrides Sub NotifyDefault(value As Boolean)
        MyBase.NotifyDefault(value)
        Invalidate()
    End Sub

    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        If Not Enabled Then
            _hover = False
            _mousePressed = False
            _keyPressed = False
        End If
        MyBase.OnEnabledChanged(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        _hover = True
        MyBase.OnMouseEnter(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        _hover = False
        MyBase.OnMouseLeave(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseMove(mevent As MouseEventArgs)
        Dim inside As Boolean = ClientRectangle.Contains(mevent.Location)
        If inside <> _hover Then
            _hover = inside
            Invalidate()
        End If
        MyBase.OnMouseMove(mevent)
    End Sub

    Protected Overrides Sub OnMouseDown(mevent As MouseEventArgs)
        If mevent.Button = MouseButtons.Left Then _mousePressed = True
        MyBase.OnMouseDown(mevent)
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseUp(mevent As MouseEventArgs)
        _mousePressed = False
        MyBase.OnMouseUp(mevent)
        Invalidate()
    End Sub

    Protected Overrides Sub OnKeyDown(kevent As KeyEventArgs)
        If kevent.KeyCode = Keys.Space Then
            _keyPressed = True
            Invalidate()
        End If
        MyBase.OnKeyDown(kevent)
    End Sub

    Protected Overrides Sub OnKeyUp(kevent As KeyEventArgs)
        If kevent.KeyCode = Keys.Space Then
            _keyPressed = False
            Invalidate()
        End If
        MyBase.OnKeyUp(kevent)
    End Sub

    Protected Overrides Sub OnGotFocus(e As EventArgs)
        MyBase.OnGotFocus(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnLostFocus(e As EventArgs)
        _keyPressed = False
        MyBase.OnLostFocus(e)
        Invalidate()
    End Sub

End Class
