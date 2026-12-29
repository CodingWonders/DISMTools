Imports System.ComponentModel
Imports System.Text
Imports Newtonsoft.Json.Linq
Imports SdsManager.Api
Imports SdsManager.Api.Models
Imports SdsManager.Controls
Imports SdsManager.Pages
Imports SdsManager.Services

Namespace Dialogs

    ''' <summary>
    ''' Shows the properties of background jobs, read-only, one at a time: with several, Previous and Next
    ''' go through them. A job that is still running is followed until it ends. "Result" says what the
    ''' job did in words, "All settings" lists every property in a property grid and copies the
    ''' object as JSON.
    ''' </summary>
    Public Class JobPropertiesDialog

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("JobPropertiesDialog")

        Private ReadOnly m_api As SdsApi
        Private ReadOnly m_jobs As New List(Of Job)()
        Private ReadOnly m_timer As New Timer() With {.Interval = 2000}
        Private m_index As Integer
        Private m_refreshing As Boolean

        ''' <summary>The object as the API returns it, for Copy JSON.</summary>
        Private m_json As String

        ''' <summary>For the designer.</summary>
        Public Sub New()
            InitializeComponent()
            LocalizeControls()
            ThemeHelper.ApplyColors(Me)
        End Sub

        Public Sub New(api As SdsApi, jobs As IEnumerable(Of Job))
            Me.New()
            m_api = api
            m_jobs.AddRange(jobs)
            btnPrevious.Visible = m_jobs.Count > 1
            btnNext.Visible = m_jobs.Count > 1
            AddHandler m_timer.Tick, AddressOf Timer_Tick
            AddHandler Disposed, Sub() m_timer.Dispose()
            ShowJob()
        End Sub

        Protected Overrides Sub OnShown(e As EventArgs)
            MyBase.OnShown(e)
            btnClose.Select()
            If m_api IsNot Nothing Then m_timer.Start()
        End Sub

        Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
            m_timer.Stop()
            MyBase.OnFormClosed(e)
        End Sub

        Private Sub ShowJob()
            Dim job As Job = m_jobs(m_index)
            Dim kind As String = If(LocalizationService.HasItem("Values", "JobType." & job.Type), Ui.DescribeValue("JobType", job.Type), Words(job.Type))
            Text = If(m_jobs.Count > 1, Loc.Format("Properties.Label", kind, m_index + 1, m_jobs.Count), Loc.Format("Properties2.Label", kind))
            btnPrevious.Enabled = m_index > 0
            btnNext.Enabled = m_index < m_jobs.Count - 1

            ' General
            SetText(txtType, kind)
            SetText(txtDescription, job.Description)
            SetText(txtStatus, If(job.IsFinished, Ui.DescribeValue("JobStatus", job.Status), String.Format("{0}, {1}", Ui.DescribeValue("JobStatus", job.Status), Ui.DescribeJobProgress(job))))
            txtStatus.ForeColor = If(JobsPage.StatusColor(job), Ui.Foreground)
            SetText(txtStage, job.Stage)
            lblStage.Text = If(job.Status = "Failed", Loc("Stopped.Label"), Loc("lblStage.Text"))
            SetText(txtRequestedBy, job.RequestedBy)
            SetText(txtCreated, Ui.FormatDate(job.CreatedUtc))
            SetText(txtStarted, If(job.StartedUtc.HasValue, Ui.FormatDate(job.StartedUtc), Loc("NotYet.Label")))
            SetText(txtCompleted, If(job.CompletedUtc.HasValue, Ui.FormatDate(job.CompletedUtc), Loc("NotYet.Label")))
            SetText(txtDuration, DescribeDuration(job))
            SetText(txtJobId, job.Id)
            SetText(txtError, job.Error)
            ShowRow(lblStage, txtStage)
            ShowRow(lblError, txtError)

            SetText(txtResult, DescribeResult(job))
            ShowSettings(job)
            m_json = DescribeJob(job).ToString()
        End Sub

        Private Shared Sub ShowRow(label As Control, box As Control)
            label.Visible = box.Text.Length > 0
            box.Visible = box.Text.Length > 0
        End Sub

        Private Async Sub Timer_Tick(sender As Object, e As EventArgs)
            If m_refreshing OrElse m_jobs(m_index).IsFinished Then Exit Sub
            m_refreshing = True
            Dim index As Integer = m_index
            Try
                Dim job As Job = Await m_api.GetJobAsync(m_jobs(index).Id)
                If IsDisposed OrElse job Is Nothing Then Exit Try
                m_jobs(index) = job
                If index = m_index Then ShowJob()
            Catch ex As Exception
                ' What is shown stays, and the next tick tries again.
                Trace.TraceWarning("The job could not be read: {0}", ex.Message)
            Finally
                m_refreshing = False
            End Try
        End Sub

        Private Sub btnPrevious_Click(sender As Object, e As EventArgs) Handles btnPrevious.Click
            ShowIndex(m_index - 1)
        End Sub

        Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
            ShowIndex(m_index + 1)
        End Sub

        Private Sub ShowIndex(index As Integer)
            m_index = index
            ShowJob()
            ' The button that was clicked can be off now, at either end.
            If Not btnNext.Enabled Then btnPrevious.Select()
            If Not btnPrevious.Enabled Then btnNext.Select()
        End Sub

        Private Sub btnCopyJson_Click(sender As Object, e As EventArgs) Handles btnCopyJson.Click
            If Not String.IsNullOrEmpty(m_json) Then Clipboard.SetText(m_json)
        End Sub

#Region "Describing a job"

        Private Shared Function DescribeDuration(job As Job) As String
            If Not job.StartedUtc.HasValue Then Return Loc("NotStarted.Label")
            ' DateTime differences ignore the kind: both ends are UTC here.
            Dim span As TimeSpan = If(job.CompletedUtc, DateTime.UtcNow) - job.StartedUtc.Value
            If span < TimeSpan.FromSeconds(1) Then Return Loc("LessThanSecond.Label")
            If span.TotalMinutes < 1 Then Return String.Format("{0} s", span.Seconds)
            If span.TotalHours < 1 Then Return Loc.Format("MinS.Label", span.Minutes, span.Seconds)
            Return Loc.Format("HMin.Label", CInt(Math.Floor(span.TotalHours)), span.Minutes)
        End Function

        ''' <summary>The job as JSON, with its result as JSON rather than as an escaped string.</summary>
        Private Shared Function DescribeJob(job As Job) As JObject
            Dim details As JObject = JObject.Parse(SdsRestClient.ToJson(job))
            Dim result As JToken = ReadResult(job)
            If result IsNot Nothing Then
                details.Remove("resultJson")
                details("result") = result
            End If
            Return details
        End Function

        Private Shared Function ReadResult(job As Job) As JToken
            If String.IsNullOrWhiteSpace(job.ResultJson) Then Return Nothing
            Try
                Return JToken.Parse(job.ResultJson)
            Catch ex As Newtonsoft.Json.JsonException
                Return Nothing
            End Try
        End Function

        Private Shared Function DescribeResult(job As Job) As String
            Dim result As JToken = ReadResult(job)
            If result Is Nothing OrElse result.Type = JTokenType.Null Then
                If Not String.IsNullOrWhiteSpace(job.ResultJson) AndAlso result Is Nothing Then Return job.ResultJson
                Return If(job.Status = "Failed", Loc("JobFailedHasNoResult.Message"), If(job.IsFinished, Loc("JobReportedNoResult.Message"), Loc("ResultAppearsWhenJobEnds.Message")))
            End If
            Dim text As New StringBuilder()
            AppendToken(text, Nothing, result, 0)
            Return text.ToString().TrimEnd()
        End Function

        ''' <summary>Writes a value of the result as indented "Name: value" lines, lists under their count.</summary>
        Private Shared Sub AppendToken(text As StringBuilder, name As String, token As JToken, level As Integer)
            Dim indent As New String(" "c, level * 4)
            Select Case token.Type
                Case JTokenType.Null
                    Exit Select
                Case JTokenType.Array
                    text.Append(indent).AppendFormat("{0}: {1}", If(name Is Nothing, Loc("Items.Label"), Words(name)), DirectCast(token, JArray).Count).AppendLine()
                    For Each item As JToken In token
                        AppendItem(text, item, level + 1)
                    Next
                Case JTokenType.Object
                    If name IsNot Nothing Then text.Append(indent).Append(Words(name)).AppendLine(":")
                    For Each p As JProperty In DirectCast(token, JObject).Properties()
                        AppendToken(text, p.Name, p.Value, If(name Is Nothing, level, level + 1))
                    Next
                Case Else
                    text.Append(indent).Append(If(name Is Nothing, "", Words(name) & ": ")).AppendLine(DescribeValue(name, token))
            End Select
        End Sub

        ''' <summary>One line per item of a list: the name of an object, with its folder, file or reason. Copy JSON has the rest.</summary>
        Private Shared Sub AppendItem(text As StringBuilder, item As JToken, level As Integer)
            Dim entry As JObject = TryCast(item, JObject)
            If entry Is Nothing Then
                AppendToken(text, Nothing, item, level)
                Exit Sub
            End If
            Dim title As String = FirstText(entry, "displayName", "name", "inf", "file", "fileName", "path")
            If title Is Nothing Then
                AppendToken(text, Nothing, item, level)
                Exit Sub
            End If
            Dim detail As String = FirstText(entry, "reason", "error", "folderName", "fileName")
            text.Append(" "c, level * 4).Append(title).AppendLine(If(detail Is Nothing OrElse detail = title, "", " (" & detail & ")"))
        End Sub

        Private Shared Function FirstText(entry As JObject, ParamArray names As String()) As String
            Return names.Select(Function(n As String) entry(n)).Where(Function(t As JToken) t IsNot Nothing AndAlso t.Type = JTokenType.String AndAlso CStr(t).Length > 0).Select(Function(t As JToken) CStr(t)).FirstOrDefault()
        End Function

        Private Shared Function DescribeValue(name As String, token As JToken) As String
            If token.Type = JTokenType.Boolean Then Return If(CBool(token), Loc("Yes.Label"), Loc("No.Label"))
            If token.Type = JTokenType.Date Then Return Ui.FormatDate(token.ToObject(Of DateTime)())
            If token.Type = JTokenType.Integer AndAlso name IsNot Nothing AndAlso name.IndexOf("bytes", StringComparison.OrdinalIgnoreCase) >= 0 Then Return Ui.FormatBytes(CLng(token))
            Return token.ToString()
        End Function

        ''' <summary>A name from the API in words: "bytesReclaimed" gives "Bytes reclaimed", "CopyWdsBootImage" gives "Copy WDS boot image".</summary>
        Private Shared Function Words(name As String) As String
            If String.IsNullOrEmpty(name) Then Return Loc("Job.Label")
            Dim parts As String() = System.Text.RegularExpressions.Regex.Replace(name, "(?<=[a-z0-9])(?=[A-Z])", " ").Split(" "c)
            For i As Integer = 0 To parts.Length - 1
                Select Case parts(i).ToLowerInvariant()
                    Case "wds", "id", "guid", "utc", "inf" : parts(i) = parts(i).ToUpperInvariant()
                    Case Else : parts(i) = If(i = 0, Char.ToUpperInvariant(parts(i)(0)) & parts(i).Substring(1), parts(i).ToLowerInvariant())
                End Select
            Next
            Return String.Join(" ", parts.Where(Function(p As String) p <> "UTC"))
        End Function

#End Region

#Region "Dialog plumbing"

        ''' <summary>Sets text with Windows line ends, only when it changed: a refresh keeps what the user selected.</summary>
        Private Shared Sub SetText(box As TextBox, value As String)
            Dim text As String = If(value, String.Empty).Replace(vbCrLf, vbLf).Replace(vbLf, vbCrLf)
            If box.Text <> text Then
                box.Text = text
                box.Select(0, 0)
            End If
        End Sub

        ''' <summary>
        ''' Shows every property of <paramref name="value"/> in the property grid, read-only
        ''' (the grid would otherwise let the user change the object), in the theme's colors.
        ''' </summary>
        Private Sub ShowSettings(value As Object)
            TypeDescriptor.AddAttributes(value, New ReadOnlyAttribute(True))
            pgSettings.ViewBackColor = Ui.Window
            pgSettings.ViewForeColor = Ui.Foreground
            pgSettings.ViewBorderColor = Ui.Hairline
            pgSettings.LineColor = Ui.Surface
            pgSettings.CategoryForeColor = Ui.Foreground
            pgSettings.CategorySplitterColor = Ui.Surface
            pgSettings.DisabledItemForeColor = Ui.Foreground
            pgSettings.BackColor = Ui.Window
            pgSettings.SelectedObject = value
        End Sub

#End Region

        ''' <summary>Shows the texts of the designer in the language of the program (see the [JobPropertiesDialog] section of the language files).</summary>
        Private Sub LocalizeControls()
            Text = Loc("Form.Text")
            tpGeneral.Text = Loc("tpGeneral.Text")
            lblType.Text = Loc("lblType.Text")
            lblDescription.Text = Loc("lblDescription.Text")
            lblStatus.Text = Loc("lblStatus.Text")
            lblStage.Text = Loc("lblStage.Text")
            lblRequestedBy.Text = Loc("lblRequestedBy.Text")
            lblCreated.Text = Loc("lblCreated.Text")
            lblStarted.Text = Loc("lblStarted.Text")
            lblCompleted.Text = Loc("lblCompleted.Text")
            lblDuration.Text = Loc("lblDuration.Text")
            lblJobId.Text = Loc("lblJobId.Text")
            lblError.Text = Loc("lblError.Text")
            tpResult.Text = Loc("tpResult.Text")
            tpAllSettings.Text = Loc("tpAllSettings.Text")
            btnClose.Text = Loc("btnClose.Text")
            btnCopyJson.Text = Loc("btnCopyJson.Text")
            btnNext.Text = Loc("btnNext.Text")
            btnPrevious.Text = Loc("btnPrevious.Text")
            Ui.FitTabs(Me, tabProperties)
        End Sub

    End Class

End Namespace
