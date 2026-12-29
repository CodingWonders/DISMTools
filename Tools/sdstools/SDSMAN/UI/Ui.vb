Imports System.Runtime.InteropServices
Imports SdsManager.Api
Imports SdsManager.Api.Models

Namespace Controls

    ''' <summary>Colors, fonts, formatting and small dialogs shared by the management pages.</summary>
    Public NotInheritable Class Ui
        Private Sub New()
        End Sub

#Region "Colors"

        ' Each color has a light value (the look the designer files are drawn with) and a dark value. The dark
        ' backgrounds and text come from the current DISMTools theme (see ThemeHelper).

        Public Shared ReadOnly LightWindow As Color = Color.White
        Public Shared ReadOnly LightSurface As Color = Color.FromArgb(249, 249, 249)
        Public Shared ReadOnly LightMuted As Color = Color.FromArgb(110, 110, 110)
        Public Shared ReadOnly LightAccent As Color = Color.FromArgb(0, 95, 184)
        Public Shared ReadOnly LightBad As Color = Color.FromArgb(196, 43, 28)

        Private Shared ReadOnly Property IsDark As Boolean
            Get
                Return ThemeHelper.CurrentTheme IsNot Nothing AndAlso ThemeHelper.CurrentTheme.IsDark
            End Get
        End Property

        ''' <summary>Background of pages, dialogs and input fields.</summary>
        Public Shared ReadOnly Property Window As Color
            Get
                Return If(IsDark, ThemeHelper.CurrentTheme.SectionBackgroundColor, LightWindow)
            End Get
        End Property

        ''' <summary>Background of raised areas: tiles, the navigation, the sign-in backdrop.</summary>
        Public Shared ReadOnly Property Surface As Color
            Get
                Return If(IsDark, ThemeHelper.CurrentTheme.BackgroundColor, LightSurface)
            End Get
        End Property

        ''' <summary>Background of a form with no color of its own (SystemColors.Control in the light theme).</summary>
        Public Shared ReadOnly Property FormBack As Color
            Get
                Return If(IsDark, ThemeHelper.CurrentTheme.BackgroundColor, SystemColors.Control)
            End Get
        End Property

        ''' <summary>Main text.</summary>
        Public Shared ReadOnly Property Foreground As Color
            Get
                Return If(IsDark, ThemeHelper.CurrentTheme.ForegroundColor, SystemColors.ControlText)
            End Get
        End Property

        Public Shared ReadOnly Property Muted As Color
            Get
                Return If(IsDark, ThemeHelper.CurrentTheme.DisabledForegroundColor, LightMuted)
            End Get
        End Property

        Public Shared ReadOnly Property Hairline As Color
            Get
                Return If(IsDark, Color.FromArgb(58, 58, 58), Color.FromArgb(225, 225, 225))
            End Get
        End Property

        ''' <summary>Links, primary actions and colored glyphs: the accent of the theme, in a shade that is readable as text.</summary>
        Public Shared ReadOnly Property Accent As Color
            Get
                Return If(ThemeHelper.CurrentTheme Is Nothing, LightAccent, ThemeHelper.CurrentTheme.AccentForegroundColor)
            End Get
        End Property

        Public Shared ReadOnly Property Good As Color
            Get
                Return If(IsDark, Color.FromArgb(108, 203, 95), Color.FromArgb(16, 124, 16))
            End Get
        End Property

        Public Shared ReadOnly Property Warn As Color
            Get
                Return If(IsDark, Color.FromArgb(252, 185, 0), Color.FromArgb(157, 93, 0))
            End Get
        End Property

        Public Shared ReadOnly Property Bad As Color
            Get
                Return If(IsDark, Color.FromArgb(255, 110, 100), LightBad)
            End Get
        End Property

        ''' <summary>Background of a selected row: a tint of the accent.</summary>
        Public Shared ReadOnly Property Selection As Color
            Get
                Return ThemedControlHelper.BlendColors(Window, ThemedControlHelper.AccentColor(), If(IsDark, 0.4, 0.2))
            End Get
        End Property

        ''' <summary>Fill of a flat button under the mouse.</summary>
        Public Shared ReadOnly Property HoverFill As Color
            Get
                Return If(IsDark, Color.FromArgb(45, 45, 45), Color.FromArgb(240, 240, 240))
            End Get
        End Property

        ''' <summary>Fill of a flat button that is pressed or has its menu open.</summary>
        Public Shared ReadOnly Property PressedFill As Color
            Get
                Return If(IsDark, Color.FromArgb(62, 62, 64), Color.FromArgb(225, 225, 225))
            End Get
        End Property

#End Region

        Public Shared ReadOnly BodyFont As New Font("Segoe UI", 9.0!)
        Public Shared ReadOnly TitleFont As New Font("Segoe UI Semibold", 15.75!)
        Public Shared ReadOnly HeadingFont As New Font("Segoe UI Semibold", 11.25!)
        Public Shared ReadOnly MonoFont As New Font("Consolas", 9.0!)

        Public Shared Function FormatBytes(bytes As Long) As String
            Dim units As String() = {"B", "KB", "MB", "GB", "TB"}
            Dim value As Double = bytes
            Dim unit As Integer = 0
            While value >= 1024 AndAlso unit < units.Length - 1
                value /= 1024
                unit += 1
            End While
            Return If(unit = 0, String.Format("{0} {1}", bytes, DescribeValue("Unit", "B")), String.Format("{0:0.0} {1}", value, DescribeValue("Unit", units(unit))))
        End Function

        ''' <summary>"45 s", "3 min" or "1 h 20 min".</summary>
        Public Shared Function FormatDuration(value As TimeSpan) As String
            Dim seconds As Integer = CInt(Math.Max(0, Math.Round(value.TotalSeconds)))
            If seconds < 60 Then Return String.Format("{0} s", seconds)
            Dim minutes As Integer = CInt(Math.Round(seconds / 60.0))
            If minutes < 60 Then Return String.Format("{0} min", minutes)
            Return String.Format("{0} h {1} min", minutes \ 60, minutes Mod 60)
        End Function

        ''' <summary>
        ''' How far a job is: "42%, 3 min elapsed, about 4 min left". The time left comes from the rate since the job
        ''' started, and is only given once there is enough to go by.
        ''' </summary>
        Public Shared Function DescribeJobProgress(job As Job) As String
            Dim texts As SectionLocalizer = LocalizationService.ForSection("JobProgress")
            If job.Status = "Queued" Then Return texts("Waiting.Label")
            If job.IsFinished OrElse Not job.StartedUtc.HasValue Then Return job.Progress & "%"

            Dim started As Date = ToUtc(job.StartedUtc.Value)
            Dim parts As New List(Of String) From {job.Progress & "%", texts.Format("Elapsed.Label", FormatDuration(DateTime.UtcNow - started))}
            Dim saved As Date = If(job.ProgressUtc.HasValue, ToUtc(job.ProgressUtc.Value), DateTime.UtcNow)
            Dim worked As Double = (saved - started).TotalSeconds
            If job.Progress >= 2 AndAlso job.Progress < 100 AndAlso worked >= 10 Then
                Dim left As Double = worked * (100 - job.Progress) / job.Progress - (DateTime.UtcNow - saved).TotalSeconds
                parts.Add(If(left < 5, texts("AlmostDone.Label"), texts.Format("Left.Label", FormatDuration(TimeSpan.FromSeconds(left)))))
            End If
            Return String.Join(", ", parts)
        End Function

        Private Shared Function ToUtc(value As Date) As Date
            Return If(value.Kind = DateTimeKind.Unspecified, DateTime.SpecifyKind(value, DateTimeKind.Utc), value.ToUniversalTime())
        End Function

        ''' <summary>Local time of a UTC instant, empty when there is none.</summary>
        Public Shared Function FormatDate(value As DateTime?) As String
            If Not value.HasValue OrElse value.Value = DateTime.MinValue Then Return String.Empty
            Dim utc As Date = If(value.Value.Kind = DateTimeKind.Unspecified, DateTime.SpecifyKind(value.Value, DateTimeKind.Utc), value.Value)
            Return utc.ToLocalTime().ToString("g")
        End Function

        ''' <summary>
        ''' The text of a value of the API (a status, a type) in the language of the program, or the value itself when the
        ''' language files do not have it. <paramref name="kind"/> says what the value is: "JobStatus", "JoinRights".
        ''' </summary>
        Public Shared Function DescribeValue(kind As String, value As String) As String
            If String.IsNullOrEmpty(value) OrElse Not LocalizationService.HasItem("Values", kind & "." & value) Then Return value
            Return LocalizationService.ForSection("Values")(kind & "." & value)
        End Function

        ''' <summary>Value/text pairs for a drop-down list; <paramref name="emptyLabel"/> adds a first entry that means null.</summary>
        Public Shared Function DescribeValues(kind As String, values As IEnumerable(Of String), Optional emptyLabel As String = Nothing) As List(Of KeyValuePair(Of String, String))
            Dim options As List(Of KeyValuePair(Of String, String)) = values.Select(Function(v As String) New KeyValuePair(Of String, String)(v, DescribeValue(kind, v))).ToList()
            If emptyLabel IsNot Nothing Then options.Insert(0, New KeyValuePair(Of String, String)(String.Empty, emptyLabel))
            Return options
        End Function

        ''' <summary>Widens a column of actions when a text of the current language does not fit; it never gets narrower.</summary>
        Public Shared Sub FitActions(strip As ToolStrip)
            Dim width As Integer = strip.Width
            For Each item As ToolStripItem In strip.Items
                Dim needed As Integer = TextRenderer.MeasureText(item.Text, item.Font).Width + strip.Padding.Horizontal + item.Margin.Horizontal
                If TypeOf item Is ToolStripButton Then needed += strip.ImageScalingSize.Width + WindowHelper.ScaleLogical(8)
                width = Math.Max(width, needed)
            Next
            strip.Width = width
        End Sub

        ''' <summary>Widens a button when its text does not fit; <paramref name="keepRight"/> grows it to the left.</summary>
        Public Shared Sub FitButton(button As Button, keepRight As Boolean)
            Dim extra As Integer = TextRenderer.MeasureText(button.Text, button.Font).Width + WindowHelper.ScaleLogical(14) - button.Width
            If extra <= 0 Then Exit Sub
            button.SetBounds(If(keepRight, button.Left - extra, button.Left), button.Top, button.Width + extra, button.Height)
        End Sub

        ''' <summary>Widens a dialog when it opens, so all its tabs show without scroll arrows in the current language.</summary>
        Public Shared Sub FitTabs(dialog As Form, tabs As TabControl)
            AddHandler dialog.Load,
                Sub(sender As Object, e As EventArgs)
                    If tabs.TabCount = 0 Then Exit Sub
                    Dim extra As Integer = tabs.GetTabRect(tabs.TabCount - 1).Right + WindowHelper.ScaleLogical(4) - tabs.Width
                    If extra <= 0 Then Exit Sub
                    dialog.SetBounds(dialog.Left - extra \ 2, dialog.Top, dialog.Width + extra, dialog.Height)
                End Sub
        End Sub

        Public Shared Function JoinList(values As IEnumerable(Of String)) As String
            Return If(values Is Nothing, String.Empty, String.Join(", ", values))
        End Function

        ''' <summary>Splits "a, b, c" into a list; Nothing when empty.</summary>
        Public Shared Function SplitList(text As String) As List(Of String)
            Dim items As List(Of String) = (If(text, String.Empty)).Split({","c, ";"c}).Select(Function(s) s.Trim()).Where(Function(s) s.Length > 0).ToList()
            Return If(items.Count = 0, Nothing, items)
        End Function

        Public Shared Function Confirm(owner As IWin32Window, title As String, message As String) As Boolean
            Return ThemedMessageBox.Show(owner, message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) = DialogResult.Yes
        End Function

        Public Shared Sub ShowError(owner As IWin32Window, title As String, ex As Exception)
            ThemedMessageBox.Show(owner, DescribeError(ex), title, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Sub

        ''' <summary>Message for an exception; validation errors of a 400 are listed field by field.</summary>
        Public Shared Function DescribeError(ex As Exception) As String
            Dim apiError As SdsApiException = TryCast(ex, SdsApiException)
            If apiError IsNot Nothing AndAlso apiError.Problem IsNot Nothing AndAlso apiError.Problem.Errors IsNot Nothing AndAlso apiError.Problem.Errors.Count > 0 Then
                Dim lines As IEnumerable(Of String) = apiError.Problem.Errors.SelectMany(Function(kv) kv.Value.Select(Function(m) If(String.IsNullOrEmpty(kv.Key), m, kv.Key & ": " & m)))
                Return apiError.Message & Environment.NewLine & String.Join(Environment.NewLine, lines)
            End If
            Return ex.Message
        End Function

        ''' <summary>Shows text (XML, JSON, a report) in a read-only, copyable window.</summary>
        Public Shared Sub ShowText(owner As IWin32Window, title As String, text As String)
            Using dialog As New Dialogs.TextViewerDialog(title, text)
                dialog.ShowDialog(owner)
            End Using
        End Sub

        ''' <summary>Shows an object as indented JSON (the details of a row).</summary>
        Public Shared Sub ShowObject(owner As IWin32Window, title As String, value As Object)
            ShowText(owner, title, SdsRestClient.ToJson(value))
        End Sub

        <DllImport("user32.dll", CharSet:=CharSet.Unicode)>
        Private Shared Function SendMessage(hWnd As IntPtr, msg As Integer, wParam As IntPtr, lParam As String) As IntPtr
        End Function

        ''' <summary>Grey hint text shown in an empty text box (EM_SETCUEBANNER).</summary>
        Public Shared Sub SetPlaceholder(box As TextBox, text As String)
            If String.IsNullOrEmpty(text) Then Exit Sub
            If box.IsHandleCreated Then
                SendMessage(box.Handle, &H1501, New IntPtr(1), text)
            Else
                AddHandler box.HandleCreated, Sub() SendMessage(box.Handle, &H1501, New IntPtr(1), text)
            End If
        End Sub

    End Class

End Namespace
