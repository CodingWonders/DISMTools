Imports System.IO
Imports System.Text.RegularExpressions
Imports System.Threading
Imports System.Xml

Namespace Services

    ''' <summary>The computer manufacturers that publish a catalog of driver packs.</summary>
    Public Enum ComputerMaker
        Dell
        HP
        Lenovo
    End Enum

    ''' <summary>A driver pack that a manufacturer offers for one computer model and operating system.</summary>
    Public NotInheritable Class CatalogPack
        Public Property Maker As ComputerMaker
        ''' <summary>The model as the manufacturer calls it, for example Latitude 7440.</summary>
        Public Property Model As String
        Public Property OperatingSystem As String
        ''' <summary>The system ids or machine types of the model.</summary>
        Public Property Ids As String
        Public Property Url As String
        ''' <summary>Size of the download in bytes, 0 when the catalog does not tell it.</summary>
        Public Property Size As Long
        Public Property Sha256 As String
        Public Property Md5 As String
        ''' <summary>True when the pack only has drivers for 32-bit Windows.</summary>
        Public Property Only32Bit As Boolean

        ''' <summary>The computers the pack is for, as a driver group sees them.</summary>
        Public Function CreateTarget() As DriverTarget
            Return New DriverTarget(Maker.ToString(), Model)
        End Function
    End Class

    ''' <summary>
    ''' Downloads the driver pack catalogs of Dell, HP and Lenovo, the ones that the Driver Pack Creator of DISMTools uses.
    ''' A catalog that was read is kept until the program closes.
    ''' </summary>
    Public NotInheritable Class ModelCatalog

        Private Const DellUrl As String = "https://downloads.dell.com/catalog/DriverPackCatalog.cab"
        ' The same file is on hpia.hpcloud.hp.com, which only takes ciphers that Windows 8.1 and Server 2012 R2 do not have.
        Private Const HPUrl As String = "https://ftp.hp.com/pub/caps-softpaq/cmit/HPClientDriverPackCatalog.cab"
        Private Const LenovoUrl As String = "https://download.lenovo.com/cdrt/td/catalogv2.xml"

        Private Shared ReadOnly s_loaded As New Dictionary(Of ComputerMaker, List(Of CatalogPack))()

        Private Sub New()
        End Sub

        ''' <summary>True when the catalog of a manufacturer was read already.</summary>
        Public Shared Function IsLoaded(maker As ComputerMaker) As Boolean
            Return s_loaded.ContainsKey(maker)
        End Function

        ''' <summary>The packs of a manufacturer, sorted by model. Call it from the UI thread.</summary>
        Public Shared Async Function LoadAsync(maker As ComputerMaker, progress As IProgress(Of Integer), cancellationToken As CancellationToken) As Task(Of List(Of CatalogPack))
            Dim packs As List(Of CatalogPack) = Nothing
            If s_loaded.TryGetValue(maker, packs) Then Return packs
            Dim folder As String = DriverPackFiles.CreateTemporaryFolder()
            Try
                Dim url As String = If(maker = ComputerMaker.Dell, DellUrl, If(maker = ComputerMaker.HP, HPUrl, LenovoUrl))
                Dim file As String = Path.Combine(folder, Path.GetFileName(New Uri(url).LocalPath))
                Await DriverPackFiles.DownloadAsync(url, file, Nothing, Nothing, progress, cancellationToken)
                packs = Await Task.Run(Function() Read(maker, file, folder))
            Finally
                DriverPackFiles.DeleteFolder(folder)
            End Try
            If packs.Count = 0 Then Throw New InvalidDataException(LocalizationService.ForSection("DriverPackFiles")("EmptyCatalog.Message"))
            s_loaded(maker) = packs
            Return packs
        End Function

        Private Shared Function Read(maker As ComputerMaker, file As String, folder As String) As List(Of CatalogPack)
            Dim xmlFile As String = file
            If Path.GetExtension(file).Equals(".cab", StringComparison.OrdinalIgnoreCase) Then
                DriverPackFiles.ExpandCabinet(file, folder)
                xmlFile = Path.ChangeExtension(file, ".xml")
            End If
            Dim root As XElement
            Using reader As XmlReader = XmlReader.Create(xmlFile, New XmlReaderSettings With {.DtdProcessing = DtdProcessing.Prohibit, .XmlResolver = Nothing})
                root = XDocument.Load(reader).Root
            End Using
            Dim packs As IEnumerable(Of CatalogPack)
            Select Case maker
                Case ComputerMaker.Dell : packs = ReadDell(root)
                Case ComputerMaker.HP : packs = ReadHP(root)
                Case Else : packs = ReadLenovo(root)
            End Select
            Return packs.Where(Function(p As CatalogPack) p.Model.Length > 0 AndAlso p.Url.Length > 0).
                OrderBy(Function(p As CatalogPack) p.Model, StringComparer.CurrentCultureIgnoreCase).
                ThenByDescending(Function(p As CatalogPack) p.OperatingSystem, StringComparer.CurrentCultureIgnoreCase).ToList()
        End Function

        Private Shared Function TextOf(value As String) As String
            Return If(value, String.Empty).Trim()
        End Function

        ''' <summary>The text of a child element, empty when it is not there.</summary>
        Private Shared Function ChildText(parent As XElement, name As XName) As String
            Return TextOf(CStr(parent.Element(name)))
        End Function

        Private Shared Function AttributeText(element As XElement, name As String) As String
            Return TextOf(CStr(element.Attribute(name)))
        End Function

        ''' <summary>A driver pack per file, with the models it supports. Windows PE packs are left out.</summary>
        Private Shared Function ReadDell(root As XElement) As List(Of CatalogPack)
            Dim ns As XNamespace = root.Name.Namespace
            Dim site As String = AttributeText(root, "baseLocation")
            If site.Length = 0 Then site = "downloads.dell.com"
            If Not site.Contains("://") Then site = "https://" & site
            Dim packs As New List(Of CatalogPack)()
            For Each package As XElement In root.Elements(ns + "DriverPackage")
                If Not AttributeText(package, "type").Equals("win", StringComparison.OrdinalIgnoreCase) Then Continue For
                Dim systems As List(Of XElement) = package.Descendants(ns + "OperatingSystem").ToList()
                Dim sha256 As XElement = package.Elements(ns + "Cryptography").Elements(ns + "Hash").
                    FirstOrDefault(Function(h As XElement) AttributeText(h, "algorithm").Equals("SHA256", StringComparison.OrdinalIgnoreCase))
                Dim size As Long
                Long.TryParse(AttributeText(package, "size"), size)
                ' One model can be there several times, with other system ids.
                For Each model As IGrouping(Of String, XElement) In package.Descendants(ns + "Model").
                    GroupBy(Function(m As XElement) AttributeText(m, "name"), StringComparer.OrdinalIgnoreCase)
                    packs.Add(New CatalogPack With {
                        .Maker = ComputerMaker.Dell,
                        .Model = model.Key,
                        .OperatingSystem = String.Join(", ", systems.Select(Function(s As XElement) ChildText(s, ns + "Display")).Distinct()),
                        .Ids = String.Join(", ", model.Select(Function(m As XElement) AttributeText(m, "systemID")).Distinct()),
                        .Url = SecureUrl(site.TrimEnd("/"c) & "/" & AttributeText(package, "path").TrimStart("/"c)),
                        .Size = size,
                        .Sha256 = TextOf(CStr(sha256)),
                        .Md5 = AttributeText(package, "hashMD5"),
                        .Only32Bit = systems.Count > 0 AndAlso systems.All(Function(s As XElement) AttributeText(s, "osArch").Equals("x86", StringComparison.OrdinalIgnoreCase))})
                Next
            Next
            Return packs
        End Function

        ''' <summary>A list of models and operating systems that points to a list of SoftPaqs.</summary>
        Private Shared Function ReadHP(root As XElement) As List(Of CatalogPack)
            Dim packs As New List(Of CatalogPack)()
            Dim catalog As XElement = root.Element("HPClientDriverPackCatalog")
            If catalog Is Nothing Then Return packs
            Dim softPaqs As New Dictionary(Of String, XElement)(StringComparer.OrdinalIgnoreCase)
            For Each softPaq As XElement In catalog.Elements("SoftPaqList").Elements("SoftPaq")
                softPaqs(ChildText(softPaq, "Id")) = softPaq
            Next
            For Each product As XElement In catalog.Elements("ProductOSDriverPackList").Elements("ProductOSDriverPack")
                Dim softPaq As XElement = Nothing
                If Not softPaqs.TryGetValue(ChildText(product, "SoftPaqId"), softPaq) Then Continue For
                Dim size As Long
                Long.TryParse(ChildText(softPaq, "Size"), size)
                packs.Add(New CatalogPack With {
                    .Maker = ComputerMaker.HP,
                    .Model = ChildText(product, "SystemName"),
                    .OperatingSystem = ChildText(product, "OSName"),
                    .Ids = ChildText(product, "SystemId").Replace(",", ", "),
                    .Url = SecureUrl(ChildText(softPaq, "Url")),
                    .Size = size,
                    .Sha256 = ChildText(softPaq, "SHA256"),
                    .Md5 = ChildText(softPaq, "MD5"),
                    .Only32Bit = ChildText(product, "Architecture").StartsWith("32", StringComparison.Ordinal)})
            Next
            Return packs
        End Function

        ''' <summary>A list of models, each with its packs for System Center. The "crc" of a pack is its SHA-256 hash.</summary>
        Private Shared Function ReadLenovo(root As XElement) As List(Of CatalogPack)
            Dim packs As New List(Of CatalogPack)()
            For Each model As XElement In root.Elements("Model")
                For Each pack As XElement In model.Elements("SCCM")
                    Dim system As String = AttributeText(pack, "os")
                    If system.StartsWith("win", StringComparison.OrdinalIgnoreCase) Then system = "Windows " & system.Substring(3)
                    Dim release As String = AttributeText(pack, "version")
                    If release.Length > 0 AndAlso release <> "*" Then system &= " " & release
                    packs.Add(New CatalogPack With {
                        .Maker = ComputerMaker.Lenovo,
                        .Model = AttributeText(model, "name"),
                        .OperatingSystem = system,
                        .Ids = String.Join(", ", model.Elements("Types").Elements("Type").Select(Function(t As XElement) TextOf(t.Value))),
                        .Url = SecureUrl(TextOf(pack.Value)),
                        .Sha256 = AttributeText(pack, "crc"),
                        .Md5 = AttributeText(pack, "md5")})
                Next
            Next
            Return packs
        End Function

        ''' <summary>The address over HTTPS, which all three manufacturers offer.</summary>
        Private Shared Function SecureUrl(url As String) As String
            Return Regex.Replace(url, "^http://", "https://", RegexOptions.IgnoreCase)
        End Function

    End Class

End Namespace
