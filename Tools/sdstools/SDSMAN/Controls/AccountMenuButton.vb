Imports System.ComponentModel
Imports System.Drawing.Drawing2D

Namespace Controls

    ''' <summary>
    ''' Account button in the style of a website header: a round avatar with the account's
    ''' picture (or its initials when it has none), the short account name and a chevron. Clicking it (or Enter, Space, Down)
    ''' drops down DropDownMenu under its right edge, like a web account menu.
    ''' </summary>
    Public Class AccountMenuButton
        Inherits Control

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("AccountMenuButton")

        Private Shared ReadOnly AvatarColors As Color() = {
            Color.FromArgb(0, 120, 212), Color.FromArgb(135, 100, 184), Color.FromArgb(0, 153, 188),
            Color.FromArgb(16, 124, 16), Color.FromArgb(202, 80, 16), Color.FromArgb(194, 57, 179),
            Color.FromArgb(3, 131, 135), Color.FromArgb(142, 86, 46)}

        Private m_menu As ContextMenuStrip
        Private m_hover As Boolean
        Private m_menuOpen As Boolean
        Private m_menuClosedTick As Integer
        Private m_ignoreNextClick As Boolean
        Private m_displayName As String = String.Empty
        Private m_initials As String = String.Empty
        Private m_avatarColor As Color = AvatarColors(0)
        Private m_initialsFont As Font
        Private m_picture As Image

        Public Sub New()
            SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or
                     ControlStyles.ResizeRedraw Or ControlStyles.UserPaint Or ControlStyles.Selectable Or
                     ControlStyles.SupportsTransparentBackColor, True)
            SetStyle(ControlStyles.StandardDoubleClick, False)
            TabStop = True
            Cursor = Cursors.Hand
            AccessibleRole = AccessibleRole.ButtonDropDown
        End Sub

        ''' <summary>The menu shown when the button is clicked.</summary>
        <DefaultValue(GetType(ContextMenuStrip), Nothing)>
        Public Property DropDownMenu As ContextMenuStrip
            Get
                Return m_menu
            End Get
            Set(value As ContextMenuStrip)
                If m_menu IsNot Nothing Then
                    RemoveHandler m_menu.Opened, AddressOf Menu_Opened
                    RemoveHandler m_menu.Closed, AddressOf Menu_Closed
                End If
                m_menu = value
                If m_menu IsNot Nothing Then
                    AddHandler m_menu.Opened, AddressOf Menu_Opened
                    AddHandler m_menu.Closed, AddressOf Menu_Closed
                End If
            End Set
        End Property

        ''' <summary>
        ''' Picture shown in the round avatar in place of the initials; Nothing shows the
        ''' initials. The button keeps its own copy, so the caller may dispose the image it passed.
        ''' </summary>
        <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property Picture As Image
            Get
                Return m_picture
            End Get
            Set(value As Image)
                If m_picture IsNot Nothing Then m_picture.Dispose()
                m_picture = If(value Is Nothing, Nothing, New Bitmap(value))
                Invalidate()
            End Set
        End Property

        ''' <summary>
        ''' Shows an account (DOMAIN\user, user@domain or a plain name) and resizes the button to
        ''' fit, keeping its right edge in place.
        ''' </summary>
        Public Sub SetAccount(accountName As String)
            m_displayName = ShortName(accountName)
            m_initials = GetInitials(m_displayName)
            m_avatarColor = PickColor(If(accountName, String.Empty))
            AccessibleName = Loc.Format("Account.Label", If(accountName, String.Empty))
            AccessibleDescription = Loc("OpensAccountMenu.Label")

            Dim rightEdge As Integer = Right
            Width = PreferredWidth()
            If Anchor.HasFlag(AnchorStyles.Right) Then Left = rightEdge - Width
            Invalidate()
        End Sub

        ''' <summary>Opens the menu below the button, right-aligned, as a website does.</summary>
        Public Sub ShowMenu(Optional selectFirstItem As Boolean = False)
            If m_menu Is Nothing OrElse m_menuOpen Then Exit Sub
            m_menu.Show(Me, New Point(Width, Height + Px(4)), ToolStripDropDownDirection.BelowLeft)
            If selectFirstItem Then
                For Each item As ToolStripItem In m_menu.Items
                    If item.CanSelect AndAlso item.Enabled AndAlso TypeOf item Is ToolStripMenuItem Then
                        item.Select()
                        Exit For
                    End If
                Next
            End If
        End Sub

        Private Sub Menu_Opened(sender As Object, e As EventArgs)
            m_menuOpen = True
            Invalidate()
        End Sub

        Private Sub Menu_Closed(sender As Object, e As ToolStripDropDownClosedEventArgs)
            m_menuOpen = False
            m_menuClosedTick = Environment.TickCount
            Invalidate()
        End Sub

#Region "Input"

        Protected Overrides Sub OnMouseEnter(e As EventArgs)
            MyBase.OnMouseEnter(e)
            m_hover = True
            Invalidate()
        End Sub

        Protected Overrides Sub OnMouseLeave(e As EventArgs)
            MyBase.OnMouseLeave(e)
            m_hover = False
            Invalidate()
        End Sub

        Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
            MyBase.OnMouseDown(e)
            ' A click on the button while the menu is open first closes the menu; it should
            ' not open it again straight away (web menus toggle).
            m_ignoreNextClick = (Environment.TickCount - m_menuClosedTick) < 250
            If CanFocus Then Focus()
        End Sub

        Protected Overrides Sub OnClick(e As EventArgs)
            MyBase.OnClick(e)
            If m_ignoreNextClick Then
                m_ignoreNextClick = False
                Exit Sub
            End If
            ShowMenu()
        End Sub

        Protected Overrides Function IsInputKey(keyData As Keys) As Boolean
            If keyData = Keys.Down OrElse keyData = Keys.Enter OrElse keyData = Keys.Space Then Return True
            Return MyBase.IsInputKey(keyData)
        End Function

        Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
            MyBase.OnKeyDown(e)
            If e.KeyCode = Keys.Enter OrElse e.KeyCode = Keys.Space OrElse e.KeyCode = Keys.Down Then
                e.Handled = True
                ShowMenu(selectFirstItem:=True)
            End If
        End Sub

        Protected Overrides Sub OnGotFocus(e As EventArgs)
            MyBase.OnGotFocus(e)
            Invalidate()
        End Sub

        Protected Overrides Sub OnLostFocus(e As EventArgs)
            MyBase.OnLostFocus(e)
            Invalidate()
        End Sub

        Protected Overrides Sub OnEnabledChanged(e As EventArgs)
            MyBase.OnEnabledChanged(e)
            Cursor = If(Enabled, Cursors.Hand, Cursors.Default)
            Invalidate()
        End Sub

        Protected Overrides Sub OnFontChanged(e As EventArgs)
            MyBase.OnFontChanged(e)
            If m_initialsFont IsNot Nothing Then m_initialsFont.Dispose()
            m_initialsFont = Nothing
            Invalidate()
        End Sub

#End Region

#Region "Painting"

        Private Function Px(value As Integer) As Integer
            Return CInt(Math.Round(value * DeviceDpi / 96.0R))
        End Function

        Private ReadOnly Property AvatarSize As Integer
            Get
                Return Px(30)
            End Get
        End Property

        Private Function PreferredWidth() As Integer
            Dim textWidth As Integer = TextRenderer.MeasureText(m_displayName, Font, Size.Empty, TextFormatFlags.NoPadding).Width
            Return Px(6) + AvatarSize + Px(8) + textWidth + Px(8) + Px(10) + Px(10)
        End Function

        Private Function InitialsFont() As Font
            If m_initialsFont Is Nothing Then
                m_initialsFont = New Font(Font.FontFamily, Font.SizeInPoints * 0.95F, FontStyle.Bold, GraphicsUnit.Point)
            End If
            Return m_initialsFont
        End Function

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            Dim g As Graphics = e.Graphics
            g.SmoothingMode = SmoothingMode.AntiAlias

            ' Square hover / open background.
            If Enabled AndAlso (m_hover OrElse m_menuOpen) Then
                Dim fill As Color = If(m_menuOpen, Ui.PressedFill, Ui.HoverFill)
                Using brush As New SolidBrush(fill)
                    g.FillRectangle(brush, ClientRectangle)
                End Using
            End If

            ' Avatar.
            Dim avatarTop As Integer = (Height - AvatarSize) \ 2
            Dim avatar As New Rectangle(Px(6), avatarTop, AvatarSize, AvatarSize)
            Dim avatarFill As Color = If(Enabled, m_avatarColor, Color.FromArgb(170, 170, 170))
            If m_picture IsNot Nothing Then
                DrawPicture(g, avatar)
            Else
                Using brush As New SolidBrush(avatarFill)
                    g.FillEllipse(brush, avatar)
                End Using
                TextRenderer.DrawText(g, m_initials, InitialsFont(), avatar, Color.White,
                                      TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
            End If

            ' Name.
            Dim textLeft As Integer = avatar.Right + Px(8)
            Dim chevronWidth As Integer = Px(10)
            Dim textRect As New Rectangle(textLeft, 0, Width - textLeft - Px(8) - chevronWidth - Px(10), Height)
            TextRenderer.DrawText(g, m_displayName, Font, textRect, If(Enabled, ForeColor, ThemedControlHelper.DisabledForeColor()),
                                  TextFormatFlags.VerticalCenter Or TextFormatFlags.Left Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPadding)

            ' Chevron (points up while the menu is open).
            Dim cx As Integer = Width - Px(10) - chevronWidth \ 2
            Dim cy As Integer = Height \ 2
            Dim half As Integer = chevronWidth \ 2
            Dim rise As Integer = Px(3)
            Using pen As New Pen(If(Enabled, Ui.Muted, ThemedControlHelper.DisabledForeColor()), Math.Max(1.5F, Px(2) * 0.75F))
                pen.StartCap = LineCap.Round
                pen.EndCap = LineCap.Round
                pen.LineJoin = LineJoin.Round
                If m_menuOpen Then
                    g.DrawLines(pen, {New Point(cx - half, cy + rise), New Point(cx, cy - rise), New Point(cx + half, cy + rise)})
                Else
                    g.DrawLines(pen, {New Point(cx - half, cy - rise), New Point(cx, cy + rise), New Point(cx + half, cy - rise)})
                End If
            End Using

            ' Keyboard focus ring.
            If Focused AndAlso ShowFocusCues Then
                ControlPaint.DrawFocusRectangle(g, Rectangle.Inflate(ClientRectangle, -Px(2), -Px(2)))
            End If
        End Sub

        ''' <summary>The picture clipped to a circle, grayed out while the button is disabled.</summary>
        Private Sub DrawPicture(g As Graphics, avatar As Rectangle)
            Dim state As GraphicsState = g.Save()
            Try
                Using clip As New GraphicsPath()
                    clip.AddEllipse(avatar)
                    g.SetClip(clip)
                End Using
                g.InterpolationMode = InterpolationMode.HighQualityBicubic
                g.PixelOffsetMode = PixelOffsetMode.HighQuality
                If Enabled Then
                    g.DrawImage(m_picture, avatar)
                Else
                    Using scaled As New Bitmap(m_picture, avatar.Size)
                        ControlPaint.DrawImageDisabled(g, scaled, avatar.X, avatar.Y, BackColor)
                    End Using
                End If
            Finally
                g.Restore(state)
            End Try
            ' SetClip on a path is not anti-aliased: a thin ring smooths the jagged edge.
            Using pen As New Pen(Color.FromArgb(60, 0, 0, 0), 1.0F)
                g.DrawEllipse(pen, avatar)
            End Using
        End Sub

        ''' <summary>
        ''' The avatar as a size x size bitmap with a transparent corner, for use elsewhere
        ''' (the account menu): the picture when there is one, else the initials on the account's
        ''' color. The caller owns the bitmap.
        ''' </summary>
        Public Function RenderAvatar(size As Integer) As Bitmap
            Dim bmp As New Bitmap(size, size, Imaging.PixelFormat.Format32bppArgb)
            Using g As Graphics = Graphics.FromImage(bmp)
                g.SmoothingMode = SmoothingMode.AntiAlias
                g.InterpolationMode = InterpolationMode.HighQualityBicubic
                g.PixelOffsetMode = PixelOffsetMode.HighQuality
                Dim circle As New Rectangle(0, 0, size - 1, size - 1)
                If m_picture IsNot Nothing Then
                    ' A texture brush fills an anti-aliased circle, unlike a clip region.
                    Using scaled As New Bitmap(m_picture, size, size)
                        Using brush As New TextureBrush(scaled, WrapMode.Clamp)
                            g.FillEllipse(brush, circle)
                        End Using
                    End Using
                Else
                    Using brush As New SolidBrush(m_avatarColor)
                        g.FillEllipse(brush, circle)
                    End Using
                    ' Grayscale anti-aliasing: ClearType fringes look wrong on a transparent bitmap.
                    g.TextRenderingHint = Drawing.Text.TextRenderingHint.AntiAliasGridFit
                    Using initialsFont As New Font(Font.FontFamily, size * 0.36F, FontStyle.Bold, GraphicsUnit.Pixel)
                        Using format As New StringFormat()
                            format.Alignment = StringAlignment.Center
                            format.LineAlignment = StringAlignment.Center
                            g.DrawString(m_initials, initialsFont, Brushes.White, New RectangleF(0, 0, size, size), format)
                        End Using
                    End Using
                End If
            End Using
            Return bmp
        End Function

#End Region

#Region "Name helpers"

        ''' <summary>CONTOSO\alice and alice@contoso.com both become alice.</summary>
        Public Shared Function ShortName(accountName As String) As String
            If String.IsNullOrWhiteSpace(accountName) Then Return String.Empty
            Dim name As String = accountName.Trim()
            Dim slash As Integer = name.LastIndexOf("\"c)
            If slash >= 0 Then name = name.Substring(slash + 1)
            Dim at As Integer = name.IndexOf("@"c)
            If at > 0 Then name = name.Substring(0, at)
            Return name
        End Function

        ''' <summary>Up to two initials: "john.smith" gives JS, "administrator" gives A.</summary>
        Public Shared Function GetInitials(name As String) As String
            If String.IsNullOrWhiteSpace(name) Then Return "?"
            Dim parts As String() = name.Split({" "c, "."c, "_"c, "-"c}, StringSplitOptions.RemoveEmptyEntries)
            If parts.Length = 0 Then Return "?"
            Dim initials As String = Char.ToUpperInvariant(parts(0)(0)).ToString()
            If parts.Length > 1 Then initials &= Char.ToUpperInvariant(parts(parts.Length - 1)(0))
            Return initials
        End Function

        ''' <summary>The same account always gets the same avatar color.</summary>
        Private Shared Function PickColor(accountName As String) As Color
            Dim hash As Long = 17
            For Each c As Char In accountName.ToUpperInvariant()
                hash = (hash * 31 + AscW(c)) Mod 2147483647L
            Next
            Return AvatarColors(CInt(hash Mod AvatarColors.Length))
        End Function

#End Region

        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing Then
                DropDownMenu = Nothing
                If m_initialsFont IsNot Nothing Then m_initialsFont.Dispose()
                m_initialsFont = Nothing
                If m_picture IsNot Nothing Then m_picture.Dispose()
                m_picture = Nothing
            End If
            MyBase.Dispose(disposing)
        End Sub

    End Class

End Namespace
