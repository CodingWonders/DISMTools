Imports SdsManager.Api
Imports SdsManager.Api.Models
Imports SdsManager.Controls
Imports SdsManager.Dialogs
Imports SdsManager.Services

Namespace Pages

    ''' <summary>
    ''' Base of the management pages (one per entry of the web console's menu). Each page lays
    ''' out its controls in its own designer file: a panel named pnlContent, with the margins of the page,
    ''' and an <see cref="ActionSidebar"/> docked to the right edge. This class adds the status line at the bottom
    ''' and the plumbing: API calls whose errors go to the status line, write actions hidden for
    ''' the Reader role, actions enabled with the selection, and the shared dialogs.
    ''' </summary>
    Partial Public Class SdsPage
        Inherits UserControl

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("SdsPage")

        Private ReadOnly m_context As PageContext
        Private ReadOnly m_status As New ThemedLabel With {.Dock = DockStyle.Bottom, .AutoSize = True, .Visible = False, .Padding = New Padding(0, 8, 0, 0), .Name = "lblPageStatus"}
        Private ReadOnly m_selectionActions As New List(Of ToolStripItem)
        Private ReadOnly m_singleActions As New List(Of ToolStripItem)
        Private m_selectionLabel As ToolStripItem
        Private m_selectionNoun As String
        Private ReadOnly m_waitDelay As New System.Windows.Forms.Timer With {.Interval = WaitDelayMs}
        Private m_waiting As Integer
        Private m_waitOwner As Form
        Private m_waitDialog As PleaseWaitDialog

        ''' <summary>Calls shorter than this show no Please Wait window, so quick loads do not flash it.</summary>
        Private Const WaitDelayMs As Integer = 400

        Private ReadOnly m_statusDelay As New System.Windows.Forms.Timer With {.Interval = StatusShownMs}
        Private m_statusExpires As Boolean

        ''' <summary>How long the status line says that a task completed.</summary>
        Private Const StatusShownMs As Integer = 5000

        ''' <summary>For the designer.</summary>
        Public Sub New()
            Me.New(New PageContext())
        End Sub

        Public Sub New(context As PageContext)
            m_context = context
            Font = Ui.BodyFont
            BackColor = Color.White
            ' Not docked here: docking the root of a design surface pins it to the window.
            ' The shell docks each page when it shows it.
            Controls.Add(m_status)
            AddHandler m_waitDelay.Tick, AddressOf WaitDelay_Tick
            AddHandler m_statusDelay.Tick, AddressOf StatusDelay_Tick
            AddHandler Disposed, AddressOf Page_Disposed
        End Sub

        Protected Overrides Sub OnLoad(e As EventArgs)
            ' The margins are those of the content panel, so the actions sidebar reaches the edge of the
            ' page. The status line goes under the content, docked before its other controls.
            Dim content As Control = Controls("pnlContent")
            If content IsNot Nothing Then
                content.Controls.Add(m_status)
                AddHandler content.Resize, AddressOf Content_Resize
                Content_Resize(content, EventArgs.Empty)
            End If
            m_status.SendToBack()
            ScaleToolStripHosts(Me)
            MyBase.OnLoad(e)
        End Sub

        ''' <summary>
        ''' Scales the widths of the text and combo boxes on the page's tool strips: WinForms scales the page for the
        ''' DPI, but leaves those at the width the designer stored at 96 DPI.
        ''' </summary>
        Private Shared Sub ScaleToolStripHosts(parent As Control)
            For Each child As Control In parent.Controls
                Dim strip As ToolStrip = TryCast(child, ToolStrip)
                If strip IsNot Nothing Then
                    For Each item As ToolStripItem In strip.Items
                        If TypeOf item Is ToolStripControlHost Then item.Width = WindowHelper.ScaleLogical(item.Width)
                    Next
                Else
                    ScaleToolStripHosts(child)
                End If
            Next
        End Sub

        ''' <summary>Wraps the status line at the width of the content.</summary>
        Private Sub Content_Resize(sender As Object, e As EventArgs)
            Dim content As Control = DirectCast(sender, Control)
            m_status.MaximumSize = New Size(Math.Max(WindowHelper.ScaleLogical(200), content.ClientSize.Width - content.Padding.Horizontal), 0)
        End Sub

        ''' <summary>
        ''' False while InitializeComponent runs. Layout handlers (Resize) check it: the designer
        ''' may set a size before it has created every control, so they cannot assume the others exist.
        ''' </summary>
        Protected Property IsInitialized As Boolean

        Protected ReadOnly Property Api As SdsApi
            Get
                Return m_context.Api
            End Get
        End Property

        Protected ReadOnly Property IsAdmin As Boolean
            Get
                Return m_context.IsAdmin
            End Get
        End Property

        ''' <summary>What the shell offers this page.</summary>
        Protected ReadOnly Property Context As PageContext
            Get
                Return m_context
            End Get
        End Property

        Protected Sub Navigate(key As String)
            If m_context.Navigate IsNot Nothing Then m_context.Navigate.Invoke(key)
        End Sub

#Region "Actions"

        ''' <summary>
        ''' Declares the page's actions: write actions are hidden for Readers, selection actions are
        ''' enabled while one or more items are selected, and single actions only while exactly one is
        ''' (see <see cref="UpdateActions"/>).
        ''' </summary>
        Protected Sub SetupActions(adminOnly As IEnumerable(Of ToolStripItem), Optional needSelection As IEnumerable(Of ToolStripItem) = Nothing, Optional needSingle As IEnumerable(Of ToolStripItem) = Nothing)
            If Not IsAdmin AndAlso adminOnly IsNot Nothing Then
                For Each item As ToolStripItem In adminOnly
                    item.Visible = False
                Next
            End If
            If needSelection IsNot Nothing Then m_selectionActions.AddRange(needSelection)
            If needSingle IsNot Nothing Then m_singleActions.AddRange(needSingle)
            UpdateActions()
        End Sub

        ''' <summary>The heading of the selection actions, which says how many items they act on. Call it before SetupActions.</summary>
        ''' <param name="noun">What is selected, as the language files name it: "Image".</param>
        Protected Sub SetSelectionLabel(label As ToolStripItem, noun As String)
            m_selectionLabel = label
            m_selectionNoun = noun
        End Sub

        ''' <summary>How many items of the page's list are selected.</summary>
        Protected Overridable ReadOnly Property SelectionCount As Integer
            Get
                Return 0
            End Get
        End Property

        ''' <summary>Enables the actions that fit the selection; call when the selection changes.</summary>
        Protected Sub UpdateActions()
            Dim count As Integer = SelectionCount
            For Each item As ToolStripItem In m_selectionActions
                item.Enabled = count > 0
            Next
            For Each item As ToolStripItem In m_singleActions
                item.Enabled = count = 1
            Next
            If m_selectionLabel IsNot Nothing Then m_selectionLabel.Text = LocalizationService.ForSection("Items").Format(m_selectionNoun & If(count > 1, ".Selected.Many", ".Selected.One"), count)
            OnSelectionChanged()
        End Sub

        ''' <summary>Lets a page adapt its buttons to the selected items (Enable/Disable, Start/Stop).</summary>
        Protected Overridable Sub OnSelectionChanged()
        End Sub

        ''' <summary>Runs a toolbar action; a failure is shown in the status line.</summary>
        Protected Async Sub RunAction(action As Func(Of Task))
            Await Attempt(action)
        End Sub

        ''' <summary>The box that Ctrl+F goes to, Nothing when the page has none.</summary>
        Protected Overridable ReadOnly Property SearchBox As ToolStripTextBox
            Get
                Return Nothing
            End Get
        End Property

        ''' <summary>Moves the focus to the list of the page, when it has one.</summary>
        Public Sub FocusList()
            Dim pending As New Queue(Of Control)(Controls.Cast(Of Control)())
            While pending.Count > 0
                Dim child As Control = pending.Dequeue()
                If TypeOf child Is ItemGrid Then
                    child.Focus()
                    Exit Sub
                End If
                For Each inner As Control In child.Controls
                    pending.Enqueue(inner)
                Next
            End While
        End Sub

        ''' <summary>Runs the action of a keyboard shortcut. Returns False when the keys are not one of this page.</summary>
        Public Function RunShortcut(keys As Keys) As Boolean
            If keys = (Keys.Control Or Keys.F) AndAlso SearchBox IsNot Nothing Then
                ' A narrow window moves the box to the menu at the end of the filters.
                If SearchBox.IsOnOverflow Then SearchBox.Owner.OverflowButton.ShowDropDown()
                SearchBox.Focus()
                Return True
            End If
            Dim item As ToolStripItem = Controls.OfType(Of ActionSidebar)().Select(Function(s As ActionSidebar) s.FindShortcut(keys)).FirstOrDefault(Function(i As ToolStripItem) i IsNot Nothing)
            If item Is Nothing Then Return False
            ' Not while an action is still running: a key that is held down would start it again.
            If m_waiting = 0 Then item.PerformClick()
            Return True
        End Function

#End Region

#Region "Several items"

        ''' <summary>
        ''' Does the same to every item, then reloads the page. An item that fails does not stop the
        ''' others: the failures are reported together at the end.
        ''' </summary>
        ''' <param name="done">Shown when every item succeeded.</param>
        Protected Async Function RunBatchAsync(Of T)(items As IList(Of T), describe As Func(Of T, String), work As Func(Of T, Task), done As String) As Task
            Dim failures As New List(Of String)()
            For Each item As T In items
                Try
                    Await work(item)
                Catch ex As Exception
                    failures.Add(If(items.Count = 1, "", describe(item) & ": ") & Ui.DescribeError(ex))
                End Try
            Next
            Await LoadAsync()
            If failures.Count > 0 Then
                If items.Count > 1 Then failures.Insert(0, Loc.Format("Failed.Message", failures.Count, items.Count))
                Throw New InvalidOperationException(String.Join(Environment.NewLine, failures))
            End If
            Notify(done)
        End Function

        ''' <summary>
        ''' Follows jobs one after another in a progress window. Sending one to the background stops
        ''' following the rest, which keep running too. Returns the jobs seen to the end.
        ''' </summary>
        Protected Function TrackJobs(jobs As IList(Of Job), title As String) As List(Of Job)
            Dim finished As New List(Of Job)()
            For i As Integer = 0 To jobs.Count - 1
                Dim result As Job = TrackJob(jobs(i), If(jobs.Count = 1, title, Loc.Format("Of.Label", title, i + 1, jobs.Count)))
                If result Is Nothing Then Exit For
                finished.Add(result)
            Next
            Return finished
        End Function

        ''' <summary>
        ''' A question about the selected items: "Delete the image X?", or "Delete these 3 images?" with
        ''' their names (the first ones when there are many), then <paramref name="note"/>.
        ''' </summary>
        ''' <param name="question">The question in the [Items] section of the language files, without its ending: "Image.Delete".</param>
        Protected Shared Function AskAbout(question As String, names As IList(Of String), Optional note As String = Nothing) As String
            Dim items As SectionLocalizer = LocalizationService.ForSection("Items")
            Dim text As String
            If names.Count = 1 Then
                text = items.Format(question & ".One", names(0))
            Else
                Const Shown As Integer = 10
                Dim lines As List(Of String) = names.Take(If(names.Count > Shown + 1, Shown, names.Count)).ToList()
                If lines.Count < names.Count Then lines.Add(items.Format("More", names.Count - lines.Count))
                text = items.Format(question & ".Many", names.Count) & Environment.NewLine & Environment.NewLine & String.Join(Environment.NewLine, lines)
            End If
            Return If(note Is Nothing, text, text & Environment.NewLine & Environment.NewLine & note)
        End Function

        ''' <summary>"Image deleted." or "3 images deleted."</summary>
        ''' <param name="what">The text in the [Items] section of the language files, without its ending: "Image.Deleted".</param>
        ''' <param name="detail">Fills {1} in the text: the name of a group, for example.</param>
        Protected Shared Function CountText(count As Integer, what As String, Optional detail As String = Nothing) As String
            Return LocalizationService.ForSection("Items").Format(what & If(count = 1, ".One", ".Many"), count, detail)
        End Function

#End Region

#Region "Loading and errors"

        ''' <summary>Loads the page's data. Called each time the page is shown and on Refresh.</summary>
        Protected Overridable Function LoadAsync() As Task
            Return Task.CompletedTask
        End Function

        ''' <summary>
        ''' Reloads the page, showing a failure in the status line. <paramref name="quiet"/>
        ''' (auto-refresh) shows no Please Wait window.
        ''' </summary>
        Public Function ReloadAsync(Optional quiet As Boolean = False) As Task(Of Boolean)
            Return Attempt(AddressOf LoadAsync, quiet)
        End Function

#Region "Live updates"

        ''' <summary>What the page shows, as the topics of GET /api/changes: it is read again when one of them changes. None: never.</summary>
        Public Overridable ReadOnly Property Topics As String()
            Get
                Return New String() {}
            End Get
        End Property

        ''' <summary>How often the page is read again when the server cannot tell what changed (an older one).</summary>
        Public Overridable ReadOnly Property PollSeconds As Integer
            Get
                Return 15
            End Get
        End Property

        ''' <summary>The page shows something that the server does not report as a change, so it is always read again from time to time.</summary>
        Public Overridable ReadOnly Property AlwaysPoll As Boolean
            Get
                Return False
            End Get
        End Property

        ''' <summary>False while reading the page again would disturb the user: an action is running, or a list is open.</summary>
        Public Overridable ReadOnly Property CanRefresh As Boolean
            Get
                Return m_waiting = 0
            End Get
        End Property

        ''' <summary>Reads again what the page shows, without touching what the user is typing or choosing.</summary>
        Protected Overridable Function LoadLiveAsync() As Task
            Return LoadAsync()
        End Function

        ''' <summary>Updates the page in the background. The messages of the user's own actions stay in the status line.</summary>
        Public Async Function RefreshAsync() As Task
            Try
                Await LoadLiveAsync()
                If m_passingError Then ShowStatus(Nothing)
            Catch ex As Exception
                If IsDisposed Then Return
                If IsConnectionFailure(ex) Then
                    ' The shell tells the user.
                    ReportConnectionFailure()
                Else
                    ShowStatus(Ui.DescribeError(ex), Ui.Bad)
                    m_passingError = True
                End If
            End Try
        End Function

        ''' <summary>The status line shows an error that is over once the page loads again.</summary>
        Private m_passingError As Boolean

        Private Shared Function IsConnectionFailure(ex As Exception) As Boolean
            Dim failure As SdsApiException = TryCast(ex, SdsApiException)
            Return failure IsNot Nothing AndAlso failure.IsConnectionFailure
        End Function

        Private Sub ReportConnectionFailure()
            If m_context.ConnectionFailed IsNot Nothing Then m_context.ConnectionFailed.Invoke()
        End Sub

#End Region

        ''' <summary>Called each time the page is shown.</summary>
        Public Overridable Sub OnActivated()
        End Sub

        ''' <summary>Called when another page replaces this one (stop timers).</summary>
        Public Overridable Sub OnDeactivated()
        End Sub

        ''' <summary>
        ''' Runs an API call; on failure shows the reason in the status line and returns False.
        ''' Unless <paramref name="quiet"/> (background refreshes), a Please Wait window shows
        ''' while it runs longer than a moment.
        ''' </summary>
        Protected Async Function Attempt(action As Func(Of Task), Optional quiet As Boolean = False) As Task(Of Boolean)
            If Not quiet Then BeginWait()
            Dim before As String = m_status.Text
            Try
                Await action()
                ' Clears the error of an earlier call, not one this action has just shown.
                If m_status.ForeColor = Ui.Bad AndAlso m_status.Text = before Then ShowStatus(Nothing)
                Return True
            Catch ex As OperationCanceledException
                ShowStatus(Loc("Cancelled.Message"), Ui.Muted)
                Return False
            Catch ex As Exception
                ShowStatus(Ui.DescribeError(ex), Ui.Bad)
                If IsConnectionFailure(ex) Then
                    m_passingError = True
                    ReportConnectionFailure()
                End If
                Return False
            Finally
                If Not quiet Then EndWait()
            End Try
        End Function

#Region "Please Wait window"

        ' The window is driven by m_waiting alone, which Attempt raises and lowers in a
        ' Try/Finally on the UI thread, so it always closes once the last call returns.
        ' It hides while the main window is not the active one (a dialog, a message box or a
        ' file picker opened by the action, or another program) and comes back after the delay
        ' if the call is still running.

        Private Sub BeginWait()
            m_waiting += 1
            If m_waiting > 1 Then Exit Sub
            m_waitOwner = FindForm()
            If m_waitOwner IsNot Nothing Then
                AddHandler m_waitOwner.Activated, AddressOf WaitOwner_Activated
                AddHandler m_waitOwner.Deactivate, AddressOf WaitOwner_Deactivate
            End If
            RestartWaitDelay()
        End Sub

        Private Sub EndWait()
            m_waiting = Math.Max(0, m_waiting - 1)
            If m_waiting > 0 Then Exit Sub
            StopWait()
            StartStatusDelay()
        End Sub

        Private Sub StopWait()
            m_waitDelay.Stop()
            HideWaitDialog()
            If m_waitOwner IsNot Nothing Then
                RemoveHandler m_waitOwner.Activated, AddressOf WaitOwner_Activated
                RemoveHandler m_waitOwner.Deactivate, AddressOf WaitOwner_Deactivate
                m_waitOwner = Nothing
            End If
        End Sub

        Private Sub RestartWaitDelay()
            m_waitDelay.Stop()
            m_waitDelay.Start()
        End Sub

        Private Sub WaitDelay_Tick(sender As Object, e As EventArgs)
            m_waitDelay.Stop()
            If m_waiting = 0 OrElse m_waitOwner Is Nothing OrElse IsDisposed Then Exit Sub
            ' Not over a dialog the action opened, nor over another page.
            If Form.ActiveForm IsNot m_waitOwner OrElse Parent Is Nothing OrElse Not Visible Then Exit Sub
            If m_waitDialog Is Nothing OrElse m_waitDialog.IsDisposed Then
                m_waitDialog = New PleaseWaitDialog()
                m_waitDialog.ShowOver(m_waitOwner)
            End If
        End Sub

        Private Sub WaitOwner_Activated(sender As Object, e As EventArgs)
            If m_waiting > 0 Then RestartWaitDelay()
        End Sub

        Private Sub WaitOwner_Deactivate(sender As Object, e As EventArgs)
            m_waitDelay.Stop()
            HideWaitDialog()
        End Sub

        Private Sub HideWaitDialog()
            If m_waitDialog Is Nothing Then Exit Sub
            m_waitDialog.Dispose()
            m_waitDialog = Nothing
        End Sub

        Protected Overrides Sub OnParentChanged(e As EventArgs)
            MyBase.OnParentChanged(e)
            ' Another page replaced this one while it was loading.
            If Parent Is Nothing Then
                m_waitDelay.Stop()
                HideWaitDialog()
            ElseIf m_waiting > 0 Then
                RestartWaitDelay()
            End If
            StartStatusDelay()
        End Sub

        Private Sub Page_Disposed(sender As Object, e As EventArgs)
            StopWait()
            m_waitDelay.Dispose()
            m_statusExpires = False
            m_statusDelay.Dispose()
        End Sub

#End Region

        ''' <summary>
        ''' Shows a message in the status line. That a task completed or was cancelled shows for a moment only;
        ''' errors and warnings stay until something replaces them, so there is time to read them.
        ''' </summary>
        Protected Sub ShowStatus(message As String, Optional color As Color? = Nothing)
            Dim shown As Color = If(color, Ui.Good)
            m_passingError = False
            m_status.Text = message
            m_status.ForeColor = shown
            m_status.Visible = Not String.IsNullOrEmpty(message)
            m_statusDelay.Stop()
            m_statusExpires = Not String.IsNullOrEmpty(message) AndAlso shown <> Ui.Bad AndAlso shown <> Ui.Warn
            StartStatusDelay()
        End Sub

        ''' <summary>
        ''' Starts counting down to hide the message, once it can be seen: not while the page is still busy
        ''' (the Please Wait window covers it) nor while another page is shown.
        ''' </summary>
        Private Sub StartStatusDelay()
            If Not m_statusExpires OrElse m_statusDelay.Enabled OrElse m_waiting > 0 OrElse Parent Is Nothing OrElse IsDisposed Then Exit Sub
            m_statusDelay.Start()
        End Sub

        Private Sub StatusDelay_Tick(sender As Object, e As EventArgs)
            ShowStatus(Nothing)
        End Sub

        ''' <summary>Confirms a success in the status line ("Group created").</summary>
        Protected Sub Notify(message As String)
            ShowStatus(message, Ui.Good)
        End Sub

#End Region

#Region "Dialogs"

        Protected ReadOnly Property OwnerWindow As IWin32Window
            Get
                Return If(CType(FindForm(), IWin32Window), Me)
            End Get
        End Property

        ''' <summary>
        ''' Shows a dialog of the Dialogs folder over this page. Returns True when it was
        ''' confirmed, that is when its OK work succeeded (failures stay in the dialog).
        ''' The caller creates and disposes the dialog.
        ''' </summary>
        Protected Function RunDialog(dialog As Form) As Boolean
            Return dialog.ShowDialog(OwnerWindow) = DialogResult.OK
        End Function

        Protected Function Confirm(title As String, message As String) As Boolean
            Return Ui.Confirm(OwnerWindow, title, message)
        End Function

        ''' <summary>Follows a job in a progress window; returns the finished job, or Nothing when sent to the background.</summary>
        Protected Function TrackJob(job As Job, title As String) As Job
            Dim finished As Job = JobProgressDialog.Track(OwnerWindow, Api, job, title)
            If finished Is Nothing AndAlso job IsNot Nothing Then
                Notify(Loc.Format("RunningBackgroundSeeJobs.Message", title))
            ElseIf finished IsNot Nothing AndAlso finished.Status = "Failed" Then
                ShowStatus(Loc.Format("Failed.Label", title, finished.Error), Ui.Bad)
            End If
            Return finished
        End Function

        ''' <summary>Saves the staged file of an export job to a file the user picks.</summary>
        Protected Async Function DownloadJobFileAsync(job As Job, suggestedName As String) As Task
            Dim fileName As String = If(suggestedName, "export")
            If Not fileName.EndsWith(".wim", StringComparison.OrdinalIgnoreCase) Then fileName &= ".wim"
            Using dialog As New SaveFileDialog With {.Title = Loc("SaveExportedImage.Label"), .FileName = String.Concat(fileName.Split(IO.Path.GetInvalidFileNameChars())), .Filter = Loc("WindowsImagesWimWimAll.Message")}
                If dialog.ShowDialog(OwnerWindow) <> DialogResult.OK Then Return
                Dim target As String = dialog.FileName
                Await TransferProgressDialog.RunAsync(Of Boolean)(OwnerWindow, Loc("Downloading.Label"), Loc.Format("Saving.Message", IO.Path.GetFileName(target)),
                    Async Function(progress, token)
                        Await Api.DownloadJobFileAsync(job.Id, target, progress, token)
                        Return True
                    End Function)
                Notify(Loc.Format("Saved.Message", target))
            End Using
        End Function

#End Region

    End Class

End Namespace
