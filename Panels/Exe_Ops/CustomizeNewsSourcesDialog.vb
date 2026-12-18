Imports System.IO
Imports System.Net
Imports System.ServiceModel.Syndication
Imports System.Windows.Forms
Imports System.Xml
Imports DISMTools.Elements.InfinityHome

Public Class CustomizeNewsSourcesDialog

    ''' <summary>
    ''' The news sources. Set them before showing the dialog; when it closes with OK, they hold the sources to save
    ''' </summary>
    Public NewsSources As New List(Of NewsFeedSource)

    ' Set while the details are being filled in, so that doing so does not count as an edit
    Private fillingDetails As Boolean

    Private Shared Function GetString(Key As String) As String
        Return LocalizationService.ForSection("NewsSources")(Key)
    End Function

    Private Sub ApplyLocalization()
        Text = GetString("Title.Label")
        ThemedLabel1.Text = GetString("Description.Label")
        chSourceName.Text = GetString("Source.Column")
        chSourceUri.Text = GetString("Url.Column")
        btnAddSource.Text = GetString("Add.Button")
        btnRemoveSource.Text = GetString("Remove.Button")
        ThemedLabel5.Text = GetString("Uncheck.Label")
        ThemedGroupBox1.Text = GetString("Details.Group")
        ThemedLabel2.Text = GetString("NoSelection.Label")
        ThemedLabel3.Text = GetString("Name.Label")
        ThemedLabel4.Text = GetString("Url.Label")
        ThemedButton3.Text = GetString("Validate.Button")
        OK_Button.Text = GetString("Ok.Button")
        Cancel_Button.Text = GetString("Cancel.Button")
    End Sub

    Private Sub CustomizeNewsSourcesDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyLocalization()

        BackColor = CurrentTheme.SectionBackgroundColor
        ForeColor = CurrentTheme.ForegroundColor
        lvSources.BackColor = CurrentTheme.SectionBackgroundColor
        lvSources.ForeColor = ForeColor
        ThemedTextBox1.BackColor = CurrentTheme.SectionBackgroundColor
        ThemedTextBox1.ForeColor = ForeColor
        ThemedTextBox1.BackColor = CurrentTheme.SectionBackgroundColor
        ThemedTextBox1.ForeColor = ForeColor
        ThemedTextBox2.BackColor = CurrentTheme.SectionBackgroundColor
        ThemedTextBox2.ForeColor = ForeColor
        ThemedGroupBox1.ForeColor = ForeColor

        chSourceName.Width = WindowHelper.ScaleLogical(256)
        chSourceUri.Width = WindowHelper.ScaleLogical(384)
        Dim handle As IntPtr = WindowHelper.GetWindowHandle(Me)
        WindowHelper.ToggleDarkTitleBar(handle, CurrentTheme.IsDark)

        lvSources.Items.Clear()
        ' Edit copies, so that cancelling the dialog leaves the sources we were given as they were
        For Each source As NewsFeedSource In If(NewsSources, New List(Of NewsFeedSource))
            If source Is Nothing Then Continue For
            AddSourceItem(New NewsFeedSource() With {.Name = source.Name, .Url = source.Url, .Enabled = source.Enabled})
        Next
        UpdateSourceDetails()
    End Sub

    Private Function AddSourceItem(Source As NewsFeedSource) As ListViewItem
        Dim item As New ListViewItem(If(Source.Name, "")) With {.Tag = Source}
        item.SubItems.Add(If(Source.Url, ""))
        item.Checked = Source.Enabled
        lvSources.Items.Add(item)
        Return item
    End Function

    Private Function GetSelectedSourceItem() As ListViewItem
        If lvSources.SelectedItems.Count = 0 Then Return Nothing
        Return lvSources.SelectedItems(0)
    End Function

    Private Sub UpdateSourceDetails()
        Dim selectedItem As ListViewItem = GetSelectedSourceItem()
        SourceDetailsPanel.Visible = selectedItem IsNot Nothing
        NoSourceSelectedPanel.Visible = selectedItem Is Nothing
        btnRemoveSource.Enabled = selectedItem IsNot Nothing
        If selectedItem Is Nothing Then Exit Sub

        Dim source As NewsFeedSource = CType(selectedItem.Tag, NewsFeedSource)
        fillingDetails = True
        Try
            ThemedTextBox1.Text = If(source.Name, "")
            ThemedTextBox2.Text = If(source.Url, "")
        Finally
            fillingDetails = False
        End Try
    End Sub

    Private Sub lvSources_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvSources.SelectedIndexChanged
        UpdateSourceDetails()
    End Sub

    Private Sub lvSources_ItemChecked(sender As Object, e As ItemCheckedEventArgs) Handles lvSources.ItemChecked
        Dim source As NewsFeedSource = TryCast(e.Item.Tag, NewsFeedSource)
        If source IsNot Nothing Then source.Enabled = e.Item.Checked
    End Sub

    Private Sub ThemedTextBox1_TextChanged(sender As Object, e As EventArgs) Handles ThemedTextBox1.TextChanged
        If fillingDetails Then Exit Sub
        Dim selectedItem As ListViewItem = GetSelectedSourceItem()
        If selectedItem Is Nothing Then Exit Sub
        CType(selectedItem.Tag, NewsFeedSource).Name = ThemedTextBox1.Text
        selectedItem.Text = ThemedTextBox1.Text
    End Sub

    Private Sub ThemedTextBox2_TextChanged(sender As Object, e As EventArgs) Handles ThemedTextBox2.TextChanged
        If fillingDetails Then Exit Sub
        Dim selectedItem As ListViewItem = GetSelectedSourceItem()
        If selectedItem Is Nothing Then Exit Sub
        CType(selectedItem.Tag, NewsFeedSource).Url = ThemedTextBox2.Text
        selectedItem.SubItems(1).Text = ThemedTextBox2.Text
    End Sub

    Private Sub btnAddSource_Click(sender As Object, e As EventArgs) Handles btnAddSource.Click
        Dim newItem As ListViewItem = AddSourceItem(New NewsFeedSource() With {.Name = GetString("NewSource.Name"), .Url = "https://", .Enabled = True})
        lvSources.SelectedItems.Clear()
        newItem.Selected = True
        newItem.EnsureVisible()
        ThemedTextBox1.Focus()
        ThemedTextBox1.SelectAll()
    End Sub

    Private Sub btnRemoveSource_Click(sender As Object, e As EventArgs) Handles btnRemoveSource.Click
        Dim selectedItem As ListViewItem = GetSelectedSourceItem()
        If selectedItem Is Nothing Then Exit Sub
        Dim index As Integer = selectedItem.Index
        lvSources.Items.Remove(selectedItem)
        ' Select the source that took its place, or the last one
        If lvSources.Items.Count > 0 Then
            lvSources.Items(Math.Min(index, lvSources.Items.Count - 1)).Selected = True
        End If
        UpdateSourceDetails()
    End Sub

    ''' <summary>
    ''' Gets the address of a news source if it is a valid HTTP(S) address
    ''' </summary>
    Private Shared Function TryGetSourceUri(Url As String, ByRef SourceUri As Uri) As Boolean
        Return Uri.TryCreate(If(Url, "").Trim(), UriKind.Absolute, SourceUri) AndAlso
            (SourceUri.Scheme = Uri.UriSchemeHttp OrElse SourceUri.Scheme = Uri.UriSchemeHttps) AndAlso
            Not String.IsNullOrEmpty(SourceUri.Host)
    End Function

    Private Sub ThemedButton3_Click(sender As Object, e As EventArgs) Handles ThemedButton3.Click
        ' Validate the source: download it and see whether it is a feed we can read
        Dim sourceUri As Uri = Nothing
        If Not TryGetSourceUri(ThemedTextBox2.Text, sourceUri) Then
            ThemedMessageBox.Show(GetString("InvalidUrl.Message"), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Cursor = Cursors.WaitCursor
        Try
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12
            Dim feedContent As Byte()
            Using client As New WebClient()
                client.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/154.0.0.0 Safari/537.36 Edg/154.0.0.0")
                feedContent = client.DownloadData(sourceUri)
            End Using
            Dim feed As SyndicationFeed
            Using reader As XmlReader = XmlReader.Create(New MemoryStream(feedContent))
                feed = SyndicationFeed.Load(reader)
            End Using
            Cursor = Cursors.Default
            Dim itemCount As Integer = feed.Items.Count()
            Dim validMessage As String
            If feed.Title IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(feed.Title.Text) Then
                validMessage = String.Format(GetString("ValidFeedTitled.Message"), feed.Title.Text.Trim(), itemCount)
            Else
                validMessage = String.Format(GetString("ValidFeed.Message"), itemCount)
            End If
            ThemedMessageBox.Show(validMessage, Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            Cursor = Cursors.Default
            DynaLog.LogMessage("Could not validate news source " & sourceUri.AbsoluteUri & ". Error message: " & ex.Message)
            ThemedMessageBox.Show(String.Format(GetString("InvalidFeed.Message"), ex.Message), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub OK_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK_Button.Click
        ' Check every source before handing them back. The sources file skips invalid addresses, so saving one would lose it
        Dim validatedSources As New List(Of NewsFeedSource)
        For Each item As ListViewItem In lvSources.Items
            Dim source As NewsFeedSource = CType(item.Tag, NewsFeedSource)
            Dim sourceUri As Uri = Nothing
            If Not TryGetSourceUri(source.Url, sourceUri) Then
                SelectSourceItem(item)
                ThemedMessageBox.Show(String.Format(GetString("SourceInvalidUrl.Message"), source.Name), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                ThemedTextBox2.Focus()
                Exit Sub
            End If
            If validatedSources.Any(Function(s) s.Url.Equals(sourceUri.AbsoluteUri, StringComparison.OrdinalIgnoreCase)) Then
                SelectSourceItem(item)
                ThemedMessageBox.Show(String.Format(GetString("DuplicateUrl.Message"), source.Name), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                ThemedTextBox2.Focus()
                Exit Sub
            End If
            validatedSources.Add(New NewsFeedSource() With {
                .Name = If(String.IsNullOrWhiteSpace(source.Name), sourceUri.Host, source.Name.Trim()),
                .Url = sourceUri.AbsoluteUri,
                .Enabled = item.Checked
            })
        Next
        NewsSources = validatedSources
        Me.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.Close()
    End Sub

    Private Sub SelectSourceItem(Item As ListViewItem)
        lvSources.SelectedItems.Clear()
        Item.Selected = True
        Item.EnsureVisible()
    End Sub

    Private Sub Cancel_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel_Button.Click
        Me.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Close()
    End Sub

End Class
