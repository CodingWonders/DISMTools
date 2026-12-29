Imports System.Drawing.Drawing2D
Imports VS = System.Windows.Forms.VisualStyles

''' <summary>
''' Painting routines shared by the themed button-based controls (ThemedButton, ThemedCheckBox, ThemedRadioButton)
''' </summary>
''' <remarks>Code in this class must stay compatible with Visual Studio 2012 (VB 11)</remarks>
Friend NotInheritable Class ThemedButtonPainter

    Private Sub New()
    End Sub

#Region "Backgrounds"

    ''' <summary>
    ''' Gets the first opaque background color of a control or its parents
    ''' </summary>
    Public Shared Function EffectiveBackColor(ctrl As Control) As Color
        Dim current As Control = ctrl
        While current IsNot Nothing
            If current.BackColor.A = 255 Then Return current.BackColor
            current = current.Parent
        End While
        Return SystemColors.Control
    End Function

    ''' <summary>
    ''' Paints what is behind a control (its parent's background)
    ''' </summary>
    Public Shared Sub PaintParentBackground(ctrl As Control, g As Graphics)
        Dim rect As Rectangle = ctrl.ClientRectangle
        If ctrl.Parent IsNot Nothing AndAlso Application.RenderWithVisualStyles Then
            ButtonRenderer.DrawParentBackground(g, rect, ctrl)
        Else
            Using brush As New SolidBrush(EffectiveBackColor(ctrl.Parent))
                g.FillRectangle(brush, rect)
            End Using
        End If
    End Sub

    ''' <summary>
    ''' Paints the background of a control: its parent's background where the control is transparent,
    ''' its back color and its background image
    ''' </summary>
    Public Shared Sub PaintBackground(ctrl As Control, g As Graphics)
        Dim rect As Rectangle = ctrl.ClientRectangle
        If ctrl.BackColor.A < 255 Then PaintParentBackground(ctrl, g)
        If ctrl.BackColor.A > 0 Then
            Using brush As New SolidBrush(ctrl.BackColor)
                g.FillRectangle(brush, rect)
            End Using
        End If
        If ctrl.BackgroundImage IsNot Nothing Then
            DrawBackgroundImage(g, ctrl.BackgroundImage, ctrl.BackgroundImageLayout, rect)
        End If
    End Sub

    ''' <summary>
    ''' Draws a background image following a layout
    ''' </summary>
    Public Shared Sub DrawBackgroundImage(g As Graphics, img As Image, layout As ImageLayout, rect As Rectangle)
        Select Case layout
            Case ImageLayout.Tile
                Using brush As New TextureBrush(img, WrapMode.Tile)
                    brush.TranslateTransform(rect.X, rect.Y)
                    g.FillRectangle(brush, rect)
                End Using
            Case ImageLayout.Center
                g.DrawImage(img, ThemedControlHelper.AlignRectangle(img.Size, rect, ContentAlignment.MiddleCenter))
            Case ImageLayout.Stretch
                g.DrawImage(img, rect)
            Case ImageLayout.Zoom
                If img.Width > 0 AndAlso img.Height > 0 Then
                    Dim ratio As Double = Math.Min(rect.Width / CDbl(img.Width), rect.Height / CDbl(img.Height))
                    Dim size As New Size(CInt(img.Width * ratio), CInt(img.Height * ratio))
                    g.DrawImage(img, ThemedControlHelper.AlignRectangle(size, rect, ContentAlignment.MiddleCenter))
                End If
            Case Else
                g.DrawImage(img, New Rectangle(rect.Location, img.Size))
        End Select
    End Sub

#End Region

#Region "Content (image and text)"

    Private Shared Function IsHorizontallyCentered(alignment As ContentAlignment) As Boolean
        Return alignment = ContentAlignment.TopCenter OrElse alignment = ContentAlignment.MiddleCenter OrElse alignment = ContentAlignment.BottomCenter
    End Function

    Private Shared Function IsVerticallyCentered(alignment As ContentAlignment) As Boolean
        Return alignment = ContentAlignment.MiddleLeft OrElse alignment = ContentAlignment.MiddleCenter OrElse alignment = ContentAlignment.MiddleRight
    End Function

    ''' <summary>
    ''' Lays out an image and a text inside bounds following a text-image relation
    ''' </summary>
    Public Shared Sub LayoutContent(g As Graphics, bounds As Rectangle, imageSize As Size, text As String, font As Font, flags As TextFormatFlags,
                                    relation As TextImageRelation, imageAlign As ContentAlignment, textAlign As ContentAlignment,
                                    rtl As Boolean, ByRef imageRect As Rectangle, ByRef textRect As Rectangle)
        If rtl Then imageAlign = ThemedControlHelper.MirrorAlignment(imageAlign)
        If relation = TextImageRelation.Overlay OrElse String.IsNullOrEmpty(text) Then
            imageRect = ThemedControlHelper.AlignRectangle(imageSize, bounds, imageAlign)
            textRect = bounds
            Exit Sub
        End If

        Dim gap As Integer = ThemedControlHelper.ScaleForDpi(2, g)

        ' When the image is stacked with the text and the wrapped text (for example, a longer translation) does not fit
        ' under or over it, the image is placed beside the text instead, as long as the text fits that way
        If relation = TextImageRelation.ImageAboveText OrElse relation = TextImageRelation.TextAboveImage Then
            Dim stackedTextHeight As Integer = TextRenderer.MeasureText(g, text, font, New Size(bounds.Width, Integer.MaxValue), flags).Height
            If imageSize.Height + gap + stackedTextHeight > bounds.Height Then
                Dim besideWidth As Integer = Math.Max(1, bounds.Width - imageSize.Width - gap)
                Dim besideTextHeight As Integer = TextRenderer.MeasureText(g, text, font, New Size(besideWidth, Integer.MaxValue), flags).Height
                If besideTextHeight <= bounds.Height Then
                    relation = If(relation = TextImageRelation.ImageAboveText, TextImageRelation.ImageBeforeText, TextImageRelation.TextBeforeImage)
                End If
            End If
        End If

        Dim horizontal As Boolean = (relation = TextImageRelation.ImageBeforeText OrElse relation = TextImageRelation.TextBeforeImage)
        Dim imageFirst As Boolean = (relation = TextImageRelation.ImageBeforeText OrElse relation = TextImageRelation.ImageAboveText)
        If horizontal AndAlso rtl Then imageFirst = Not imageFirst

        If horizontal Then
            Dim maxTextWidth As Integer = Math.Max(1, bounds.Width - imageSize.Width - gap)
            Dim textSize As Size = TextRenderer.MeasureText(g, text, font, New Size(maxTextWidth, Integer.MaxValue), flags)
            Dim totalWidth As Integer = Math.Min(bounds.Width, imageSize.Width + gap + textSize.Width)
            Dim region As Rectangle = bounds
            If IsHorizontallyCentered(textAlign) AndAlso IsHorizontallyCentered(imageAlign) Then
                region = New Rectangle(bounds.X + (bounds.Width - totalWidth) \ 2, bounds.Y, totalWidth, bounds.Height)
            End If
            Dim imageArea, textArea As Rectangle
            If imageFirst Then
                imageArea = New Rectangle(region.X, region.Y, imageSize.Width, region.Height)
                textArea = New Rectangle(imageArea.Right + gap, region.Y, Math.Max(0, region.Right - imageArea.Right - gap), region.Height)
            Else
                imageArea = New Rectangle(region.Right - imageSize.Width, region.Y, imageSize.Width, region.Height)
                textArea = New Rectangle(region.X, region.Y, Math.Max(0, imageArea.X - gap - region.X), region.Height)
            End If
            imageRect = ThemedControlHelper.AlignRectangle(imageSize, imageArea, imageAlign)
            textRect = textArea
        Else
            Dim maxTextHeight As Integer = Math.Max(1, bounds.Height - imageSize.Height - gap)
            Dim textSize As Size = TextRenderer.MeasureText(g, text, font, New Size(bounds.Width, maxTextHeight), flags)
            Dim totalHeight As Integer = Math.Min(bounds.Height, imageSize.Height + gap + textSize.Height)
            Dim region As Rectangle = bounds
            If IsVerticallyCentered(textAlign) AndAlso IsVerticallyCentered(imageAlign) Then
                region = New Rectangle(bounds.X, bounds.Y + (bounds.Height - totalHeight) \ 2, bounds.Width, totalHeight)
            End If
            Dim imageArea, textArea As Rectangle
            If imageFirst Then
                imageArea = New Rectangle(region.X, region.Y, region.Width, imageSize.Height)
                textArea = New Rectangle(region.X, imageArea.Bottom + gap, region.Width, Math.Max(0, region.Bottom - imageArea.Bottom - gap))
            Else
                imageArea = New Rectangle(region.X, region.Bottom - imageSize.Height, region.Width, imageSize.Height)
                textArea = New Rectangle(region.X, region.Y, region.Width, Math.Max(0, imageArea.Y - gap - region.Y))
            End If
            imageRect = ThemedControlHelper.AlignRectangle(imageSize, imageArea, imageAlign)
            textRect = textArea
        End If
    End Sub

    ''' <summary>
    ''' Draws the image and text of a button-based control inside bounds
    ''' </summary>
    Public Shared Sub DrawContent(ctrl As ButtonBase, g As Graphics, bounds As Rectangle, enabled As Boolean, textColor As Color,
                                  showCues As Boolean, wordBreak As Boolean, background As Color)
        Dim rtl As Boolean = (ctrl.RightToLeft = RightToLeft.Yes)
        Dim flags As TextFormatFlags = ThemedControlHelper.TextFlags(ctrl.TextAlign, wordBreak, ctrl.UseMnemonic, showCues, rtl, ctrl.AutoEllipsis)
        Dim textRect As Rectangle = bounds
        Dim img As Image = ThemedControlHelper.GetEffectiveImage(ctrl)
        If img IsNot Nothing Then
            Dim imageRect As Rectangle
            LayoutContent(g, bounds, img.Size, ctrl.Text, ctrl.Font, flags, ctrl.TextImageRelation, ctrl.ImageAlign, ctrl.TextAlign, rtl, imageRect, textRect)
            ThemedControlHelper.DrawImage(g, img, imageRect, enabled, background, Not ThemedControlHelper.HasBackgroundImageBehind(ctrl))
        End If
        If String.IsNullOrEmpty(ctrl.Text) OrElse textRect.Width <= 0 OrElse textRect.Height <= 0 Then Exit Sub
        If ctrl.UseCompatibleTextRendering Then
            Using format As StringFormat = ThemedControlHelper.CompatibleStringFormat(ctrl.TextAlign, wordBreak, ctrl.UseMnemonic, showCues, rtl, ctrl.AutoEllipsis)
                Using brush As New SolidBrush(textColor)
                    g.DrawString(ctrl.Text, ctrl.Font, brush, textRect, format)
                End Using
            End Using
        Else
            TextRenderer.DrawText(g, ctrl.Text, ctrl.Font, textRect, textColor, flags)
        End If
    End Sub

#End Region

#Region "Push buttons"

    ''' <summary>
    ''' Paints a push button (or a check box/radio button with button appearance)
    ''' </summary>
    ''' <param name="ctrl">The control to paint</param>
    ''' <param name="e">The paint event arguments</param>
    ''' <param name="dark">Whether to paint the themed look (all themes use it; False gives the native light look)</param>
    ''' <param name="hover">Whether the mouse is over the control</param>
    ''' <param name="pressed">Whether the control is pressed</param>
    ''' <param name="isChecked">Whether the control is checked (toggle buttons)</param>
    ''' <param name="isDefault">Whether the control is the default button of its form</param>
    ''' <param name="focusCue">Whether to show a focus cue</param>
    ''' <param name="showCues">Whether to show keyboard mnemonics</param>
    Public Shared Sub PaintPushButton(ctrl As ButtonBase, e As PaintEventArgs, dark As Boolean, hover As Boolean, pressed As Boolean,
                                      isChecked As Boolean, isDefault As Boolean, focusCue As Boolean, showCues As Boolean)
        Dim g As Graphics = e.Graphics
        Dim rect As Rectangle = ctrl.ClientRectangle
        If rect.Width <= 0 OrElse rect.Height <= 0 Then Exit Sub
        Dim enabled As Boolean = ctrl.Enabled
        Dim isFlat As Boolean = (ctrl.FlatStyle = FlatStyle.Flat)
        Dim parentBack As Color = EffectiveBackColor(ctrl.Parent)
        Dim face As Color
        Dim border As Color = Color.Empty
        Dim borderWidth As Integer = 1
        Dim radius As Integer = 0
        Dim textColor As Color

        PaintParentBackground(ctrl, g)

        If dark Then
            radius = ThemedControlHelper.ScaleForDpi(4, g)
            Dim baseFace, hoverFace, pressedFace, checkedFace As Color
            If isFlat Then
                baseFace = EffectiveBackColor(ctrl)
                hoverFace = If(ctrl.FlatAppearance.MouseOverBackColor.IsEmpty, ThemedControlHelper.BlendColors(baseFace, ThemedControlHelper.ThemeForeColor(), 0.08), ctrl.FlatAppearance.MouseOverBackColor)
                pressedFace = If(ctrl.FlatAppearance.MouseDownBackColor.IsEmpty, ThemedControlHelper.BlendColors(baseFace, ThemedControlHelper.ThemeForeColor(), 0.03), ctrl.FlatAppearance.MouseDownBackColor)
                checkedFace = If(ctrl.FlatAppearance.CheckedBackColor.IsEmpty, ThemedControlHelper.AccentColor(), ctrl.FlatAppearance.CheckedBackColor)
            Else
                baseFace = ThemedControlHelper.ControlFace()
                hoverFace = ThemedControlHelper.ControlFaceHover()
                pressedFace = ThemedControlHelper.ControlFacePressed()
                checkedFace = ThemedControlHelper.AccentColor()
            End If

            If Not enabled Then
                face = If(isFlat, ThemedControlHelper.BlendColors(baseFace, parentBack, 0.5), ThemedControlHelper.ControlFaceDisabled())
            ElseIf pressed Then
                face = pressedFace
            ElseIf isChecked Then
                face = checkedFace
            ElseIf hover Then
                face = hoverFace
            Else
                face = baseFace
            End If

            If isFlat Then
                If ctrl.FlatAppearance.BorderSize > 0 Then
                    border = If(ctrl.FlatAppearance.BorderColor.IsEmpty, ThemedControlHelper.ControlBorder(), ctrl.FlatAppearance.BorderColor)
                End If
            Else
                border = ThemedControlHelper.ControlBorder()
            End If
            If enabled AndAlso (isDefault OrElse focusCue) Then border = ThemedControlHelper.AccentColor()
            If enabled AndAlso focusCue Then borderWidth = Math.Max(2, ThemedControlHelper.ScaleForDpi(2, g))
            If Not enabled AndAlso Not border.IsEmpty Then border = ThemedControlHelper.BlendColors(border, parentBack, 0.5)

            If Not enabled Then
                textColor = ThemedControlHelper.DisabledForeColor()
            ElseIf isChecked AndAlso Not isFlat Then
                textColor = ThemedControlHelper.GlyphForeground()
            ElseIf isFlat Then
                textColor = ctrl.ForeColor
            Else
                textColor = ThemedControlHelper.ThemeForeColor()
            End If

            DrawFace(ctrl, g, rect, face, border, borderWidth, radius, hover AndAlso enabled, pressed AndAlso enabled)
        Else
            ' Light look: only used for disabled controls
            If isFlat Then
                face = EffectiveBackColor(ctrl)
                If ctrl.FlatAppearance.BorderSize > 0 Then
                    border = If(ctrl.FlatAppearance.BorderColor.IsEmpty, SystemColors.ControlDark, ctrl.FlatAppearance.BorderColor)
                End If
                DrawFace(ctrl, g, rect, face, border, 1, 0, False, False)
            Else
                face = SystemColors.Control
                If Application.RenderWithVisualStyles Then
                    ButtonRenderer.DrawButton(g, rect, If(enabled, If(isChecked, VS.PushButtonState.Pressed, VS.PushButtonState.Normal), VS.PushButtonState.Disabled))
                Else
                    ControlPaint.DrawButton(g, rect, If(enabled, If(isChecked, ButtonState.Pushed, ButtonState.Normal), ButtonState.Inactive))
                End If
                If ctrl.BackgroundImage IsNot Nothing Then DrawBackgroundImage(g, ctrl.BackgroundImage, ctrl.BackgroundImageLayout, Rectangle.Inflate(rect, -ThemedControlHelper.ScaleForDpi(2, g), -ThemedControlHelper.ScaleForDpi(2, g)))
            End If
            textColor = If(enabled, ctrl.ForeColor, ThemedControlHelper.DisabledForeColor())
        End If

        Dim inset As Integer = ThemedControlHelper.ScaleForDpi(3, g)
        Dim content As New Rectangle(rect.X + inset + ctrl.Padding.Left,
                                     rect.Y + inset + ctrl.Padding.Top,
                                     Math.Max(0, rect.Width - inset * 2 - ctrl.Padding.Horizontal),
                                     Math.Max(0, rect.Height - inset * 2 - ctrl.Padding.Vertical))
        DrawContent(ctrl, g, content, enabled, textColor, showCues, True, face)
    End Sub

    Private Shared Sub DrawFace(ctrl As ButtonBase, g As Graphics, rect As Rectangle, face As Color, border As Color, borderWidth As Integer,
                                radius As Integer, hover As Boolean, pressed As Boolean)
        Dim oldMode As SmoothingMode = g.SmoothingMode
        g.SmoothingMode = SmoothingMode.AntiAlias
        Try
            Dim half As Integer = borderWidth \ 2
            Dim faceRect As New Rectangle(rect.X + half, rect.Y + half, rect.Width - 1 - half * 2, rect.Height - 1 - half * 2)
            Using path As GraphicsPath = ThemedControlHelper.RoundedRect(faceRect, radius)
                If ctrl.BackgroundImage IsNot Nothing Then
                    Dim oldClip As Region = g.Clip
                    g.SetClip(path, CombineMode.Intersect)
                    DrawBackgroundImage(g, ctrl.BackgroundImage, ctrl.BackgroundImageLayout, rect)
                    If pressed Then
                        Using overlay As New SolidBrush(Color.FromArgb(40, Color.Black))
                            g.FillPath(overlay, path)
                        End Using
                    ElseIf hover Then
                        Using overlay As New SolidBrush(Color.FromArgb(28, Color.White))
                            g.FillPath(overlay, path)
                        End Using
                    End If
                    g.Clip = oldClip
                Else
                    Using brush As New SolidBrush(face)
                        g.FillPath(brush, path)
                    End Using
                End If
                If Not border.IsEmpty Then
                    Using pen As New Pen(border, borderWidth)
                        g.DrawPath(pen, path)
                    End Using
                End If
            End Using
        Finally
            g.SmoothingMode = oldMode
        End Try
    End Sub

#End Region

#Region "Check boxes and radio buttons"

    ''' <summary>
    ''' Paints a check box or radio button with standard (non-button) appearance
    ''' </summary>
    ''' <returns>False if the control uses a layout this routine does not support. Nothing is painted in that case</returns>
    Public Shared Function PaintCheckControl(ctrl As ButtonBase, e As PaintEventArgs, isRadio As Boolean, state As CheckState, checkAlign As ContentAlignment,
                                             hover As Boolean, pressed As Boolean, focusCue As Boolean, showCues As Boolean) As Boolean
        If ctrl.RightToLeft = RightToLeft.Yes Then Return False
        If checkAlign <> ContentAlignment.TopLeft AndAlso checkAlign <> ContentAlignment.MiddleLeft AndAlso checkAlign <> ContentAlignment.BottomLeft Then Return False

        Dim g As Graphics = e.Graphics
        Dim dark As Boolean = True
        Dim enabled As Boolean = ctrl.Enabled
        Dim background As Color = EffectiveBackColor(ctrl)

        PaintBackground(ctrl, g)

        Dim bounds As Rectangle = ThemedControlHelper.ContentRectangle(ctrl)
        Dim glyphSize As Size
        If dark Then
            Dim side As Integer = ThemedControlHelper.ScaleForDpi(13, g)
            glyphSize = New Size(side, side)
        ElseIf isRadio Then
            glyphSize = RadioButtonRenderer.GetGlyphSize(g, VS.RadioButtonState.UncheckedDisabled)
        Else
            glyphSize = CheckBoxRenderer.GetGlyphSize(g, VS.CheckBoxState.UncheckedDisabled)
        End If

        Dim lineOffset As Integer = Math.Max(0, (ctrl.Font.Height - glyphSize.Height) \ 2)
        Dim glyphY As Integer
        Select Case checkAlign
            Case ContentAlignment.TopLeft
                glyphY = bounds.Y + lineOffset
            Case ContentAlignment.BottomLeft
                glyphY = bounds.Bottom - glyphSize.Height - lineOffset
            Case Else
                glyphY = bounds.Y + (bounds.Height - glyphSize.Height) \ 2
        End Select
        Dim glyphRect As New Rectangle(bounds.X, glyphY, glyphSize.Width, glyphSize.Height)

        If dark Then
            DrawDarkGlyph(g, glyphRect, isRadio, state, enabled, hover, pressed, focusCue AndAlso enabled, background)
        ElseIf isRadio Then
            RadioButtonRenderer.DrawRadioButton(g, glyphRect.Location, If(state = CheckState.Unchecked, VS.RadioButtonState.UncheckedDisabled, VS.RadioButtonState.CheckedDisabled))
        Else
            Dim boxState As VS.CheckBoxState = VS.CheckBoxState.UncheckedDisabled
            If state = CheckState.Checked Then boxState = VS.CheckBoxState.CheckedDisabled
            If state = CheckState.Indeterminate Then boxState = VS.CheckBoxState.MixedDisabled
            CheckBoxRenderer.DrawCheckBox(g, glyphRect.Location, boxState)
        End If

        Dim textX As Integer = glyphRect.Right + ThemedControlHelper.ScaleForDpi(4, g)
        Dim textBounds As New Rectangle(textX, bounds.Y, Math.Max(0, bounds.Right - textX), bounds.Height)
        Dim textColor As Color = If(enabled, If(dark, ThemedControlHelper.ThemeForeColor(), ctrl.ForeColor), ThemedControlHelper.DisabledForeColor())
        DrawContent(ctrl, g, textBounds, enabled, textColor, showCues, Not ctrl.AutoSize, background)
        Return True
    End Function

    ''' <summary>
    ''' Draws a chevron (a small arrow made of two lines), as used by combo boxes and spin buttons
    ''' </summary>
    ''' <param name="g">The graphics surface</param>
    ''' <param name="area">The area to center the chevron in</param>
    ''' <param name="color">The color of the chevron</param>
    ''' <param name="pointsDown">True for a downward chevron, false for an upward one</param>
    ''' <param name="size">The width of the chevron at 96 DPI</param>
    Public Shared Sub DrawChevron(g As Graphics, area As Rectangle, color As Color, pointsDown As Boolean, Optional size As Integer = 8)
        Dim width As Single = ThemedControlHelper.ScaleForDpi(size, g)
        Dim height As Single = width / 2.0F
        Dim cx As Single = area.X + area.Width / 2.0F
        Dim cy As Single = area.Y + area.Height / 2.0F
        Dim oldMode As SmoothingMode = g.SmoothingMode
        g.SmoothingMode = SmoothingMode.AntiAlias
        Try
            Using pen As New Pen(color, Math.Max(1.0F, 1.2F * g.DpiX / 96.0F))
                pen.StartCap = LineCap.Round
                pen.EndCap = LineCap.Round
                pen.LineJoin = LineJoin.Round
                If pointsDown Then
                    g.DrawLines(pen, New PointF() {New PointF(cx - width / 2, cy - height / 2), New PointF(cx, cy + height / 2), New PointF(cx + width / 2, cy - height / 2)})
                Else
                    g.DrawLines(pen, New PointF() {New PointF(cx - width / 2, cy + height / 2), New PointF(cx, cy - height / 2), New PointF(cx + width / 2, cy + height / 2)})
                End If
            End Using
        Finally
            g.SmoothingMode = oldMode
        End Try
    End Sub

    ''' <summary>
    ''' Paints the rounded frame of a themed input control (combo box, numeric up-down, date picker): its parent's
    ''' background in the corners, the face, and a border that follows the focus and hover states
    ''' </summary>
    ''' <returns>The rectangle of the face</returns>
    Public Shared Function PaintInputFrame(ctrl As Control, g As Graphics, rect As Rectangle, face As Color, focused As Boolean, hover As Boolean) As Rectangle
        Using brush As New SolidBrush(EffectiveBackColor(ctrl.Parent))
            g.FillRectangle(brush, rect)
        End Using
        Dim border As Color = ThemedControlHelper.ControlBorder()
        If Not ctrl.Enabled Then
            border = ThemedControlHelper.BlendColors(border, EffectiveBackColor(ctrl.Parent), 0.5)
        ElseIf focused Then
            border = ThemedControlHelper.AccentColor()
        ElseIf hover Then
            border = ThemedControlHelper.BlendColors(border, ThemedControlHelper.ThemeForeColor(), 0.25)
        End If
        Dim faceRect As New Rectangle(rect.X, rect.Y, rect.Width - 1, rect.Height - 1)
        Dim oldMode As SmoothingMode = g.SmoothingMode
        g.SmoothingMode = SmoothingMode.AntiAlias
        Try
            Using path As GraphicsPath = ThemedControlHelper.RoundedRect(faceRect, ThemedControlHelper.ScaleForDpi(3, g))
                Using brush As New SolidBrush(face)
                    g.FillPath(brush, path)
                End Using
                Using pen As New Pen(border)
                    g.DrawPath(pen, path)
                End Using
            End Using
        Finally
            g.SmoothingMode = oldMode
        End Try
        Return faceRect
    End Function

    ''' <summary>
    ''' Draws an outline around a themed check glyph that sits on a selected (accent) list row, so the glyph, which uses the
    ''' accent color too, stands out
    ''' </summary>
    Public Shared Sub DrawGlyphSelectionOutline(g As Graphics, glyph As Rectangle, selectionBack As Color, selectionFore As Color)
        Dim oldMode As SmoothingMode = g.SmoothingMode
        g.SmoothingMode = SmoothingMode.AntiAlias
        Try
            Using path As GraphicsPath = ThemedControlHelper.RoundedRect(New Rectangle(glyph.X, glyph.Y, glyph.Width - 1, glyph.Height - 1), ThemedControlHelper.ScaleForDpi(3, g))
                Using pen As New Pen(ThemedControlHelper.BlendColors(selectionBack, selectionFore, 0.6))
                    g.DrawPath(pen, path)
                End Using
            End Using
        Finally
            g.SmoothingMode = oldMode
        End Try
    End Sub

    Public Shared Sub DrawDarkGlyph(g As Graphics, glyph As Rectangle, isRadio As Boolean, state As CheckState, enabled As Boolean,
                                     hover As Boolean, pressed As Boolean, focusCue As Boolean, background As Color)
        Dim accent As Color = ThemedControlHelper.AccentColor()
        Dim isOn As Boolean = (state <> CheckState.Unchecked)
        Dim fill, border, mark As Color

        If Not enabled Then
            fill = If(isOn, ThemedControlHelper.BlendColors(accent, background, 0.55), ThemedControlHelper.ControlFaceDisabled())
            border = If(isOn, fill, ThemedControlHelper.BlendColors(ThemedControlHelper.ControlBorder(), background, 0.5))
            mark = ThemedControlHelper.BlendColors(ThemedControlHelper.GlyphForeground(), fill, 0.4)
        ElseIf isOn Then
            If pressed Then
                fill = ThemedControlHelper.BlendColors(accent, background, 0.2)
            ElseIf hover Then
                fill = ThemedControlHelper.BlendColors(accent, Color.White, 0.12)
            Else
                fill = accent
            End If
            border = fill
            mark = ThemedControlHelper.GlyphForeground()
        Else
            If pressed Then
                fill = ThemedControlHelper.ControlFacePressed()
            ElseIf hover Then
                fill = ThemedControlHelper.ControlFaceHover()
            Else
                fill = ThemedControlHelper.ControlFace()
            End If
            border = If(hover, ThemedControlHelper.BlendColors(ThemedControlHelper.ControlBorder(), ThemedControlHelper.ThemeForeColor(), 0.25), ThemedControlHelper.ControlBorder())
            mark = fill
        End If

        Dim oldMode As SmoothingMode = g.SmoothingMode
        g.SmoothingMode = SmoothingMode.AntiAlias
        Try
            Dim r As New Rectangle(glyph.X, glyph.Y, glyph.Width - 1, glyph.Height - 1)
            Dim radius As Integer = ThemedControlHelper.ScaleForDpi(3, g)
            If isRadio Then
                Using brush As New SolidBrush(fill)
                    g.FillEllipse(brush, r)
                End Using
                Using pen As New Pen(border)
                    g.DrawEllipse(pen, r)
                End Using
                If isOn Then
                    Dim dot As Integer = Math.Max(2, CInt(glyph.Width * 0.42))
                    Dim dotRect As New RectangleF(glyph.X + (glyph.Width - dot) / 2.0F - 0.5F, glyph.Y + (glyph.Height - dot) / 2.0F - 0.5F, dot, dot)
                    Using brush As New SolidBrush(mark)
                        g.FillEllipse(brush, dotRect)
                    End Using
                End If
                If focusCue Then
                    Using pen As New Pen(accent)
                        g.DrawEllipse(pen, Rectangle.Inflate(r, ThemedControlHelper.ScaleForDpi(2, g), ThemedControlHelper.ScaleForDpi(2, g)))
                    End Using
                End If
            Else
                Using path As GraphicsPath = ThemedControlHelper.RoundedRect(r, radius)
                    Using brush As New SolidBrush(fill)
                        g.FillPath(brush, path)
                    End Using
                    Using pen As New Pen(border)
                        g.DrawPath(pen, path)
                    End Using
                End Using
                If state = CheckState.Checked Then
                    Dim penWidth As Single = Math.Max(1.5F, 1.6F * g.DpiX / 96.0F)
                    Using pen As New Pen(mark, penWidth)
                        pen.StartCap = LineCap.Round
                        pen.EndCap = LineCap.Round
                        pen.LineJoin = LineJoin.Round
                        g.DrawLines(pen, New PointF() {
                            New PointF(r.X + r.Width * 0.24F, r.Y + r.Height * 0.52F),
                            New PointF(r.X + r.Width * 0.43F, r.Y + r.Height * 0.71F),
                            New PointF(r.X + r.Width * 0.77F, r.Y + r.Height * 0.31F)})
                    End Using
                ElseIf state = CheckState.Indeterminate Then
                    Dim barHeight As Single = Math.Max(2.0F, r.Height * 0.15F)
                    Using brush As New SolidBrush(mark)
                        g.FillRectangle(brush, New RectangleF(r.X + r.Width * 0.25F, r.Y + (r.Height - barHeight) / 2.0F, r.Width * 0.5F, barHeight))
                    End Using
                End If
                If focusCue Then
                    Using path As GraphicsPath = ThemedControlHelper.RoundedRect(Rectangle.Inflate(r, ThemedControlHelper.ScaleForDpi(2, g), ThemedControlHelper.ScaleForDpi(2, g)), radius + ThemedControlHelper.ScaleForDpi(2, g))
                        Using pen As New Pen(accent)
                            g.DrawPath(pen, path)
                        End Using
                    End Using
                End If
            End If
        Finally
            g.SmoothingMode = oldMode
        End Try
    End Sub

#End Region

End Class
