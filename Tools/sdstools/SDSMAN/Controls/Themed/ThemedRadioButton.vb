Imports System.ComponentModel

''' <summary>
''' A radio button that uses the current theme: a themed glyph with the accent color when checked, and the theme's
''' disabled foreground color when disabled
''' </summary>
''' <remarks>In the designer it behaves exactly like a standard radio button</remarks>
<ToolboxItem(True)>
Public Class ThemedRadioButton
    Inherits RadioButton

    Private ReadOnly _designMode As Boolean
    Private _hover As Boolean
    Private _pressed As Boolean

    Public Sub New()
        MyBase.New()
        _designMode = (LicenseManager.UsageMode = LicenseUsageMode.Designtime)
        If Not _designMode Then
            SetStyle(ControlStyles.OptimizedDoubleBuffer Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.ResizeRedraw, True)
        End If
    End Sub

    Protected Overrides Sub CreateHandle()
        ' System-drawn radio buttons never call OnPaint, so they are switched to the standard style at run time.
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

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        If Not ShouldOwnerDraw() Then
            MyBase.OnPaint(e)
            Exit Sub
        End If
        Try
            If Appearance = Appearance.Button Then
                ThemedButtonPainter.PaintPushButton(Me, e, True, _hover, _pressed,
                                                    Checked, False, Focused AndAlso ShowFocusCues, ShowKeyboardCues)
            ElseIf Not ThemedButtonPainter.PaintCheckControl(Me, e, True, If(Checked, CheckState.Checked, CheckState.Unchecked), CheckAlign, _hover, _pressed,
                                                             Focused AndAlso ShowFocusCues, ShowKeyboardCues) Then
                MyBase.OnPaint(e)
                Exit Sub
            End If
        Catch ex As Exception
            MyBase.OnPaint(e)
            Exit Sub
        End Try
        ThemedControlHelper.RaisePaintEvent(Me, Events, e)
    End Sub

    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        MyBase.OnEnabledChanged(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseEnter(eventargs As EventArgs)
        _hover = True
        MyBase.OnMouseEnter(eventargs)
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseLeave(eventargs As EventArgs)
        _hover = False
        _pressed = False
        MyBase.OnMouseLeave(eventargs)
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseDown(mevent As MouseEventArgs)
        If mevent.Button = MouseButtons.Left Then _pressed = True
        MyBase.OnMouseDown(mevent)
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseUp(mevent As MouseEventArgs)
        _pressed = False
        MyBase.OnMouseUp(mevent)
        Invalidate()
    End Sub

    Protected Overrides Sub OnGotFocus(e As EventArgs)
        MyBase.OnGotFocus(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnLostFocus(e As EventArgs)
        MyBase.OnLostFocus(e)
        Invalidate()
    End Sub

End Class
