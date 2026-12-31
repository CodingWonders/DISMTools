Imports System.IO
Imports System.Text.RegularExpressions
Imports System.Xml
Imports SdsManager.Api.Models

Namespace Services

    ''' <summary>The computers that drivers are for: one manufacturer and model, which gets a driver group.</summary>
    Public NotInheritable Class DriverTarget

        ''' <summary>The server refuses longer names of groups.</summary>
        Private Const MaximumNameLength As Integer = 128

        Private ReadOnly m_manufacturers As New List(Of String)()
        Private ReadOnly m_models As New List(Of String)()
        Private ReadOnly m_groupName As String

        ''' <param name="manufacturer">As a catalog, a driver pack or Windows gives it.</param>
        Public Sub New(manufacturer As String, model As String)
            Dim maker As String = If(manufacturer, String.Empty).Trim()
            Dim name As String = Regex.Replace(If(model, String.Empty).Trim(), "\s+", " ")
            Dim shortMaker As String = maker
            If StartsWith(maker, "dell") Then
                shortMaker = "Dell"
                m_manufacturers.Add("Dell Inc.")
                AddDellModels(name)
            ElseIf maker.Equals("HP", StringComparison.OrdinalIgnoreCase) OrElse StartsWith(maker, "hp ") OrElse StartsWith(maker, "hewlett") Then
                ' Computers from before 2016 still have the old name.
                shortMaker = "HP"
                m_manufacturers.AddRange({"HP", "Hewlett-Packard"})
                ' The Driver Pack Creator removes the "HP " that the model starts with.
                If name.Length > 0 Then m_models.AddRange({name, If(StartsWith(name, "hp "), name.Substring(3), "HP " & name)})
            ElseIf StartsWith(maker, "lenovo") Then
                shortMaker = "Lenovo"
                m_manufacturers.Add("LENOVO")
                ' Windows gives the machine type (20XW004AUS) as the model of a Lenovo computer. The name that catalogs use
                ' would never match, so the hardware ids alone tell which computers get the drivers.
                If Regex.IsMatch(name, "^\d[0-9A-Z]{3}([0-9A-Z]{6})?$", RegexOptions.IgnoreCase) Then m_models.Add(name)
            Else
                If maker.Length > 0 Then m_manufacturers.Add(maker)
                If name.Length > 0 Then m_models.Add(name)
            End If
            If shortMaker.Length > 0 AndAlso Not StartsWith(name, shortMaker) Then name = (shortMaker & " " & name).Trim()
            m_groupName = If(name.Length > MaximumNameLength, name.Substring(0, MaximumNameLength).Trim(), name)
        End Sub

        Private Shared Function StartsWith(text As String, start As String) As Boolean
            Return text.StartsWith(start, StringComparison.OrdinalIgnoreCase)
        End Function

        ''' <summary>The model as the catalog writes it, and as the firmware of some computers does.</summary>
        Private Sub AddDellModels(name As String)
            If name.Length = 0 Then Exit Sub
            m_models.Add(name)
            If name.Contains("-") Then m_models.Add(name.Replace("-", " "))
            ' OptiPlex 7010 SFF calls itself OptiPlex SFF 7010.
            Dim parts As Match = Regex.Match(name, "^(OptiPlex) (\d{4}) (.+)$", RegexOptions.IgnoreCase)
            If parts.Success Then m_models.Add(parts.Groups(1).Value & " " & parts.Groups(3).Value & " " & parts.Groups(2).Value)
        End Sub

        ''' <summary>The name of the driver group of these computers.</summary>
        Public ReadOnly Property GroupName As String
            Get
                Return m_groupName
            End Get
        End Property

        ''' <summary>False when the drivers go to every computer of the manufacturer that has the hardware.</summary>
        Public ReadOnly Property HasModel As Boolean
            Get
                Return m_models.Count > 0
            End Get
        End Property

        ''' <summary>The driver group: its filters let in these computers, which get the drivers that match their hardware.</summary>
        Public Function CreateGroup(description As String) As DriverGroupRequest
            Dim filters As New List(Of DriverFilterDto)()
            If m_manufacturers.Count > 0 Then filters.Add(New DriverFilterDto With {.Type = "Manufacturer", .Policy = "Include", .Values = m_manufacturers.ToList()})
            If m_models.Count > 0 Then filters.Add(New DriverFilterDto With {.Type = "Model", .Policy = "Include", .Values = m_models.ToList()})
            Return New DriverGroupRequest With {.Name = m_groupName, .Description = description, .Enabled = True, .Applicability = "Matching", .Filters = filters}
        End Function

    End Class

    ''' <summary>A part of a driver pack that can be chosen: the drivers of a computer, or a category of a manufacturer's pack.</summary>
    Public NotInheritable Class DriverPackItem
        Public Property Name As String
        ''' <summary>The computers that get the drivers, Nothing when the pack does not tell.</summary>
        Public Property Target As DriverTarget
        Public Property InfFiles As List(Of String)
    End Class

    ''' <summary>Drivers that go to the same driver groups, and so are imported together.</summary>
    Public NotInheritable Class DriverBatch
        Public Property Targets As List(Of DriverTarget)
        Public Property InfFiles As List(Of String)
    End Class

    ''' <summary>What an unpacked driver pack has.</summary>
    Public NotInheritable Class DriverPackContent

        Private Const MarkFile As String = "PAKDAT"
        Private Const MetadataFile As String = "DRV_METADATA.XML"

        Private ReadOnly m_root As String
        Private ReadOnly m_name As String
        Private ReadOnly m_items As New List(Of DriverPackItem)()

        Private Sub New(root As String, name As String)
            m_root = root
            m_name = name
        End Sub

        Public ReadOnly Property Root As String
            Get
                Return m_root
            End Get
        End Property

        Public ReadOnly Property Name As String
            Get
                Return m_name
            End Get
        End Property

        Public ReadOnly Property Items As List(Of DriverPackItem)
            Get
                Return m_items
            End Get
        End Property

        Private Shared ReadOnly Property Loc As SectionLocalizer
            Get
                Return LocalizationService.ForSection("DriverPackFiles")
            End Get
        End Property

#Region "Packs of the Driver Pack Creator"

        ''' <summary>Reads a pack of the Driver Pack Creator: the computers in its metadata, each with its drivers.</summary>
        Public Shared Function ReadPack(folder As String, fileName As String) As DriverPackContent
            Dim metadata As String = Path.Combine(folder, MetadataFile)
            Dim mark As String = Path.Combine(folder, MarkFile)
            If Not File.Exists(metadata) OrElse Not File.Exists(mark) OrElse Not File.ReadAllText(mark).Contains("Driver Pack File") Then
                Throw New InvalidDataException(Loc.Format("NotADriverPack.Message", fileName))
            End If
            Dim root As XElement
            Using reader As XmlReader = XmlReader.Create(metadata, New XmlReaderSettings With {.DtdProcessing = DtdProcessing.Prohibit, .XmlResolver = Nothing})
                root = XDocument.Load(reader).Root
            End Using
            Dim title As String = If(CStr(root.Element("name")), String.Empty).Trim()
            Dim content As New DriverPackContent(folder, If(title.Length = 0, fileName, title))

            Dim drivers As New Dictionary(Of String, List(Of String))()
            For Each driver As XElement In root.Elements("drivers").Elements("driver")
                Dim id As String = CStr(driver.Attribute("ID"))
                If Not String.IsNullOrEmpty(id) Then drivers(id) = FindInfFiles(folder, id, driver)
            Next

            Dim used As New HashSet(Of String)()
            For Each computer As XElement In root.Elements("computers").Elements("computer")
                Dim info As XElement = computer.Element("compinfo")
                Dim ids As List(Of String) = computer.Elements("drivers").Elements("driver").Select(Function(d As XElement) d.Value.Trim()).Where(Function(id As String) drivers.ContainsKey(id)).ToList()
                If info Is Nothing OrElse ids.Count = 0 Then Continue For
                Dim target As New DriverTarget(CStr(info.Element("manufacturer")), CStr(info.Element("model")))
                ' A computer without a name cannot have a group: its drivers are listed as not being for any computer.
                If target.GroupName.Length = 0 Then Continue For
                used.UnionWith(ids)
                Dim files As IEnumerable(Of String) = ids.SelectMany(Function(id As String) drivers(id))
                ' The same model can be there twice, for example with other processors.
                Dim same As DriverPackItem = content.Items.FirstOrDefault(Function(i As DriverPackItem) i.Name.Equals(target.GroupName, StringComparison.OrdinalIgnoreCase))
                If same Is Nothing Then
                    content.Items.Add(New DriverPackItem With {.Name = target.GroupName, .Target = target, .InfFiles = files.Distinct(StringComparer.OrdinalIgnoreCase).ToList()})
                Else
                    same.InfFiles = same.InfFiles.Union(files, StringComparer.OrdinalIgnoreCase).ToList()
                End If
            Next
            Dim others As List(Of String) = drivers.Where(Function(d As KeyValuePair(Of String, List(Of String))) Not used.Contains(d.Key)).SelectMany(Function(d As KeyValuePair(Of String, List(Of String))) d.Value).ToList()
            If others.Count > 0 Then content.Items.Add(New DriverPackItem With {.Name = Loc("NoComputer.Label"), .InfFiles = others})
            content.CheckNotEmpty()
            Return content
        End Function

        ''' <summary>The INF files of a driver: its main file and subdrivers, or all in its folder when none of them is there.</summary>
        Private Shared Function FindInfFiles(folder As String, id As String, driver As XElement) As List(Of String)
            Dim home As String = Path.GetFullPath(Path.Combine(folder, "DRIVERS", "DRV_" & Regex.Replace(id, "\D", "").PadLeft(10, "0"c)))
            Dim names As New List(Of String)()
            names.Add(CStr(driver.Element("mainFile")))
            names.AddRange(driver.Elements("subDrivers").Elements("subDriver").Select(Function(s As XElement) s.Value))
            Dim found As New List(Of String)()
            For Each name As String In names
                If String.IsNullOrWhiteSpace(name) OrElse name.IndexOfAny(Path.GetInvalidPathChars()) >= 0 Then Continue For
                Dim file As String = Path.GetFullPath(Path.Combine(home, name.Trim()))
                ' Never a file outside the folder of the driver.
                If file.StartsWith(home & "\", StringComparison.OrdinalIgnoreCase) AndAlso IO.File.Exists(DriverPackFiles.LongPath(file)) Then found.Add(file)
            Next
            Return If(found.Count > 0, found, ListInfFiles(home))
        End Function

#End Region

#Region "Packs of a manufacturer"

        ''' <summary>Reads a pack of a manufacturer, which has a folder for each category of drivers.</summary>
        Public Shared Function ReadFolder(folder As String, pack As CatalogPack) As DriverPackContent
            Dim content As New DriverPackContent(folder, pack.Model)
            Dim target As DriverTarget = pack.CreateTarget()
            Dim top As String = FindCategories(folder)
            For Each category As String In Directory.GetDirectories(DriverPackFiles.LongPath(top)).OrderBy(Function(d As String) d, StringComparer.CurrentCultureIgnoreCase)
                Dim files As List(Of String) = ListInfFiles(category)
                If files.Count > 0 Then content.Items.Add(New DriverPackItem With {.Name = Path.GetFileName(category), .Target = target, .InfFiles = files})
            Next
            Dim loose As List(Of String) = Directory.GetFiles(DriverPackFiles.LongPath(top), "*.inf").ToList()
            If loose.Count > 0 Then content.Items.Insert(0, New DriverPackItem With {.Name = pack.Model, .Target = target, .InfFiles = loose})
            content.CheckNotEmpty()
            Return content
        End Function

        ''' <summary>
        ''' The folder with the categories. The ones above it have a single folder with drivers (the model, the operating
        ''' system), or one for each architecture, where the 64-bit one is taken as the Driver Pack Creator does.
        ''' </summary>
        Private Shared Function FindCategories(folder As String) As String
            Dim current As String = folder
            Do While Directory.GetFiles(DriverPackFiles.LongPath(current), "*.inf").Length = 0
                Dim inner As List(Of String) = Directory.GetDirectories(DriverPackFiles.LongPath(current)).Where(Function(d As String) ListInfFiles(d).Count > 0).ToList()
                Dim wide As String = inner.FirstOrDefault(Function(d As String) {"x64", "amd64"}.Contains(Path.GetFileName(d), StringComparer.OrdinalIgnoreCase))
                If wide Is Nothing AndAlso inner.Count <> 1 Then Exit Do
                Dim nextFolder As String = If(wide, inner(0))
                ' A pack with one category keeps its name.
                If wide Is Nothing AndAlso Directory.GetFiles(nextFolder, "*.inf").Length > 0 Then Exit Do
                current = nextFolder
            Loop
            Return current
        End Function

#End Region

        Private Shared Function ListInfFiles(folder As String) As List(Of String)
            Dim path As String = DriverPackFiles.LongPath(folder)
            If Not Directory.Exists(path) Then Return New List(Of String)()
            Return Directory.EnumerateFiles(path, "*.inf", SearchOption.AllDirectories).
                Where(Function(f As String) Not IO.Path.GetFileName(f).Equals("autorun.inf", StringComparison.OrdinalIgnoreCase)).ToList()
        End Function

        Private Sub CheckNotEmpty()
            If m_items.All(Function(i As DriverPackItem) i.InfFiles.Count = 0) Then Throw New InvalidDataException(Loc("NoDrivers.Message"))
        End Sub

        ''' <summary>
        ''' Divides the drivers of the chosen items by the computers they are for. A driver of several computers is only once
        ''' in the result, with all of them, so that it is sent to the server once.
        ''' </summary>
        Public Shared Function CreateBatches(items As IEnumerable(Of DriverPackItem)) As List(Of DriverBatch)
            Dim owners As New Dictionary(Of String, List(Of DriverTarget))(StringComparer.OrdinalIgnoreCase)
            For Each item As DriverPackItem In items
                For Each file As String In item.InfFiles
                    Dim targets As List(Of DriverTarget) = Nothing
                    If Not owners.TryGetValue(DriverPackFiles.LongPath(file), targets) Then
                        targets = New List(Of DriverTarget)()
                        owners.Add(DriverPackFiles.LongPath(file), targets)
                    End If
                    If item.Target IsNot Nothing AndAlso Not targets.Contains(item.Target) Then targets.Add(item.Target)
                Next
            Next
            Return owners.GroupBy(Function(o As KeyValuePair(Of String, List(Of DriverTarget))) String.Join("|", o.Value.Select(Function(t As DriverTarget) t.GroupName))).
                Select(Function(g As IGrouping(Of String, KeyValuePair(Of String, List(Of DriverTarget)))) New DriverBatch With {
                    .Targets = g.First().Value,
                    .InfFiles = g.Select(Function(o As KeyValuePair(Of String, List(Of DriverTarget))) o.Key).ToList()}).ToList()
        End Function

    End Class

End Namespace
