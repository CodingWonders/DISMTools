Imports System.ComponentModel

''' <summary>
''' A numeric up-down that uses the current theme: a rounded frame and themed spin buttons, and the theme's disabled
''' foreground color when disabled
''' </summary>
''' <remarks>In the designer it behaves exactly like a standard numeric up-down</remarks>
<ToolboxItem(True)>
Public Class ThemedNumericUpDown
    Inherits NumericUpDown

    Private ReadOnly _designMode As Boolean
    Private _buttons As Control
    Private _edit As TextBoxBase
    Private _editSubclass As ThemedEditSubclass
    Private _hoverPart As Integer ' 0 = none, 1 = up, 2 = down
    Private _pressedPart As Integer
    Private _hover As Boolean

    Public Sub New()
        MyBase.New()
        _designMode = (LicenseManager.UsageMode = LicenseUsageMode.Designtime)
        If _designMode Then Exit Sub
        For Each child As Control In Controls
            If TypeOf child Is TextBoxBase Then
                _edit = DirectCast(child, TextBoxBase)
                AddHandler _edit.HandleCreated, AddressOf Edit_HandleCreated
                AddHandler _edit.HandleDestroyed, AddressOf Edit_HandleDestroyed
                AddHandler _edit.MouseEnter, AddressOf Part_MouseEnter
                AddHandler _edit.MouseLeave, AddressOf Part_MouseLeave
            Else
                _buttons = child
                AddHandler _buttons.Paint, AddressOf Buttons_Paint
                AddHandler _buttons.MouseMove, AddressOf Buttons_MouseMove
                AddHandler _buttons.MouseLeave, AddressOf Buttons_MouseLeave
                AddHandler _buttons.MouseDown, AddressOf Buttons_MouseDown
                AddHandler _buttons.MouseUp, AddressOf Buttons_MouseUp
                AddHandler _buttons.MouseEnter, AddressOf Part_MouseEnter
            End If
        Next
    End Sub

#Region "Edit box"

    Private Sub Edit_HandleCreated(sender As Object, e As EventArgs)
        If ThemedControlHelper.IsDesignMode(Me) Then Exit Sub
        _editSubclass = New ThemedEditSubclass(Me, AddressOf PaintDisabledEdit)
        _editSubclass.AssignHandle(_edit.Handle)
    End Sub

    Private Sub Edit_HandleDestroyed(sender As Object, e As EventArgs)
        If _editSubclass IsNot Nothing Then
            _editSubclass.ReleaseHandle()
            _editSubclass = Nothing
        End If
    End Sub

    Private Sub PaintDisabledEdit(g As Graphics)
        ThemedNativeHelper.PaintDisabledSingleLineEdit(g, _edit.Handle, _edit.Text, _edit.Font, TextAlign,
                                                        RightToLeft = RightToLeft.Yes, ThemedButtonPainter.EffectiveBackColor(_edit))
    End Sub

#End Region

#Region "Frame"

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        If _designMode OrElse Not ThemedControlHelper.HasTheme(Me) OrElse BorderStyle = BorderStyle.None Then
            MyBase.OnPaint(e)
            Exit Sub
        End If
        Try
            ThemedButtonPainter.PaintInputFrame(Me, e.Graphics, ClientRectangle, ThemedButtonPainter.EffectiveBackColor(Me), ContainsFocus AndAlso Enabled, _hover AndAlso Enabled)
        Catch ex As Exception
            MyBase.OnPaint(e)
            Exit Sub
        End Try
        ThemedControlHelper.RaisePaintEvent(Me, Events, e)
    End Sub

    Private Sub Part_MouseEnter(sender As Object, e As EventArgs)
        SetHover(True)
    End Sub

    Private Sub Part_MouseLeave(sender As Object, e As EventArgs)
        SetHover(ClientRectangle.Contains(PointToClient(Cursor.Position)))
    End Sub

    Private Sub SetHover(value As Boolean)
        If _hover = value Then Exit Sub
        _hover = value
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        MyBase.OnMouseEnter(e)
        SetHover(True)
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e)
        SetHover(ClientRectangle.Contains(PointToClient(Cursor.Position)))
    End Sub

    Protected Overrides Sub OnEnter(e As EventArgs)
        MyBase.OnEnter(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnLeave(e As EventArgs)
        MyBase.OnLeave(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        MyBase.OnEnabledChanged(e)
        Invalidate()
        If _buttons IsNot Nothing Then _buttons.Invalidate()
        If _edit IsNot Nothing Then _edit.Invalidate()
    End Sub

#End Region

#Region "Spin buttons"

    Private Function PartAt(y As Integer) As Integer
        If _buttons Is Nothing Then Return 0
        Return If(y < _buttons.Height \ 2, 1, 2)
    End Function

    Private Sub Buttons_MouseMove(sender As Object, e As MouseEventArgs)
        Dim part As Integer = PartAt(e.Y)
        If part <> _hoverPart Then
            _hoverPart = part
            _buttons.Invalidate()
        End If
    End Sub

    Private Sub Buttons_MouseLeave(sender As Object, e As EventArgs)
        _hoverPart = 0
        _pressedPart = 0
        _buttons.Invalidate()
        SetHover(ClientRectangle.Contains(PointToClient(Cursor.Position)))
    End Sub

    Private Sub Buttons_MouseDown(sender As Object, e As MouseEventArgs)
        If e.Button = MouseButtons.Left Then _pressedPart = PartAt(e.Y)
        _buttons.Invalidate()
    End Sub

    Private Sub Buttons_MouseUp(sender As Object, e As MouseEventArgs)
        _pressedPart = 0
        _buttons.Invalidate()
    End Sub

    ''' <summary>
    ''' Paints themed spin buttons over the native ones
    ''' </summary>
    Private Sub Buttons_Paint(sender As Object, e As PaintEventArgs)
        If Not ThemedControlHelper.HasTheme(Me) Then Exit Sub
        Try
            Dim g As Graphics = e.Graphics
            Dim rect As Rectangle = _buttons.ClientRectangle
            Dim face As Color = ThemedButtonPainter.EffectiveBackColor(Me)
            Using brush As New SolidBrush(face)
                g.FillRectangle(brush, rect)
            End Using
            Dim half As Integer = rect.Height \ 2
            Dim upRect As New Rectangle(rect.X, rect.Y, rect.Width, half)
            Dim downRect As New Rectangle(rect.X, rect.Y + half, rect.Width, rect.Height - half)
            For part As Integer = 1 To 2
                Dim partRect As Rectangle = If(part = 1, upRect, downRect)
                If Enabled AndAlso (_pressedPart = part OrElse _hoverPart = part) Then
                    Dim partFace As Color = If(_pressedPart = part, ThemedControlHelper.ControlFacePressed(), ThemedControlHelper.ControlFaceHover())
                    Using path As Drawing2D.GraphicsPath = ThemedControlHelper.RoundedRect(Rectangle.Inflate(partRect, -1, -1), ThemedControlHelper.ScaleForDpi(2, g))
                        Dim oldMode As Drawing2D.SmoothingMode = g.SmoothingMode
                        g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
                        Using brush As New SolidBrush(partFace)
                            g.FillPath(brush, path)
                        End Using
                        g.SmoothingMode = oldMode
                    End Using
                End If
                Dim arrowColor As Color = If(Enabled, ThemedControlHelper.ThemeForeColor(), ThemedControlHelper.DisabledForeColor())
                ThemedButtonPainter.DrawChevron(g, partRect, arrowColor, part = 2, 7)
            Next
        Catch ex As Exception
            ' Keep the native buttons
        End Try
    End Sub

#End Region

End Class
