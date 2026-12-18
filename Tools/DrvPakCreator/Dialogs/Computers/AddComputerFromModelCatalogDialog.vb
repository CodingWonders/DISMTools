Imports System.Windows.Forms
Imports Microsoft.Win32
Imports DrvPakCreator.Classes
Imports DrvPakCreator.Classes.ModelCatalogs
Imports DrvPakCreator.Classes.ModelCatalogs.HP
Imports DrvPakCreator.Classes.ModelCatalogs.Dell
Imports DrvPakCreator.Classes.ModelCatalogs.Lenovo
Imports DrvPakCreator.Helpers.ModelCatalogs
Imports DrvPakCreator.Helpers.FileIO
Imports DrvPakCreator.Classes.SetupAPI
Imports System.IO

Public Class AddComputerFromModelCatalogDialog

    Private Enum WizardPage As Integer
        Welcome = 0
        ManufacturerSelect = 1
        ModelSelect = 2
        DriverAssociation = 3
        Finish = 4
    End Enum

    Private Enum SourceManufacturer As Integer
        Unknown = -1
        Lenovo = 0
        Dell = 1
        HP = 2
    End Enum

    Private Const WizardPages As Integer = 5

    Private CurrentWizardPage As WizardPage
    Private VerifyInPages As New List(Of WizardPage)

    Public CurrentDriverPack As DriverPack
    Public NewComputer As Computer

    Private SelectedComputerManufacturer As SourceManufacturer = SourceManufacturer.Unknown
    Private LoadedModelCatalog As ModelCatalog

    Private ModelSelected As Boolean

    ' --- MODEL SEARCH ---
    ''' <summary>A model list item, along with the lowercase text the search box matches against.</summary>
    Private Class ModelSearchEntry
        Public Item As ListViewItem
        Public SearchText As String

        Public Sub New(ByVal ModelItem As ListViewItem, ByVal ParamArray SearchFields() As String)
            Item = ModelItem
            SearchText = String.Join(" ", SearchFields).ToLowerInvariant()
        End Sub
    End Class

    ' Every model in the loaded catalog; the list view only holds the ones matching the search
    Private AllModelEntries As New List(Of ModelSearchEntry)
    ' Delays filtering until the user stops typing, so large catalogs stay responsive
    Private WithEvents tmrModelSearch As New System.Windows.Forms.Timer()

    ' --- SHARED DRIVER PACK FIELDS (ALL MANUFACTURERS) ---
    ' Location the downloaded driver pack (HP SoftPAQ, Dell CAB, Lenovo SCCM pack) was extracted to
    Private DestinationExtractedPackLocation As String
    ' Location within the extracted driver pack whose top-level subdirectories are the driver categories
    Private FinalExtractedDriverLocation As String
    Private DriverFileMappings As New Dictionary(Of String, String())
    Private CategorySelectedFiles As New Dictionary(Of String, String())

    ' --- HEWLETT-PACKARD (HP) ---
    ' ---- PRIVATE FIELDS FOR HEWLETT-PACKARD ----
    Private HPSelectedModel As HPProductOSDriverPack

    ' ---- CONSTANT FIELDS FOR HEWLETT-PACKARD ----
    Private Const HPOS_WIN11_26H2 As Integer = 4347, _
                  HPOS_WIN11_25H2 As Integer = 4333, _
                  HPOS_WIN11_IOTENT_24H2 As Integer = 4324, _
                  HPOS_WIN11_24H2 As Integer = 4323, _
                  HPOS_WIN11_23H2 As Integer = 4317, _
                  HPOS_WIN11_22H2 As Integer = 4306, _
                  HPOS_WIN10_22H2 As Integer = 4308, _
                  HPOS_WIN11_21H2 As Integer = 4298, _
                  HPOS_WIN10_21H2 As Integer = 4297, _
                  HPOS_WIN10_IOTENT_21H2 As Integer = 4305, _
                  HPOS_WIN10_21H1 As Integer = 4295, _
                  HPOS_WIN10_20H2 As Integer = 4288, _
                  HPOS_WIN10_2004 As Integer = 4285, _
                  HPOS_WIN10_1909 As Integer = 4283, _
                  HPOS_WIN10_1903 As Integer = 4279, _
                  HPOS_WIN10_1809 As Integer = 4263, _
                  HPOS_WIN10_IOTENT_1809 As Integer = 4261, _
                  HPOS_WIN10_1803 As Integer = 4254, _
                  HPOS_WIN10_1709 As Integer = 4249, _
                  HPOS_WIN10_1703 As Integer = 4244, _
                  HPOS_WIN10_IOTENT_1607 As Integer = 4260
    Private HPOsVersionMapping As New Dictionary(Of Short, Version)

    ' --- DELL ---
    ' ---- PRIVATE FIELDS FOR DELL ----
    Private DellSelectedModel As DellModelCatalogEntry

    ''' <summary>A Dell computer model, along with the driver pack that targets it.</summary>
    Private Class DellModelCatalogEntry
        Public DriverPackage As DellDriverPackage
        Public Brand As DellBrand
        Public Model As DellModel

        Public Sub New(ByVal Package As DellDriverPackage, ByVal ModelBrand As DellBrand, ByVal BrandModel As DellModel)
            DriverPackage = Package
            Brand = ModelBrand
            Model = BrandModel
        End Sub

        Public ReadOnly Property ModelName() As String
            Get
                Dim brandName As String = ""
                If Brand IsNot Nothing Then
                    If Brand.Display IsNot Nothing AndAlso Brand.Display.ToString() <> "" Then
                        brandName = Brand.Display.ToString()
                    Else
                        brandName = Brand.Prefix
                    End If
                End If
                Dim brandModelName As String = Model.Name
                If Model.Display IsNot Nothing AndAlso Model.Display.ToString() <> "" Then brandModelName = Model.Display.ToString()
                Return String.Format("{0} {1}", brandName, brandModelName).Trim()
            End Get
        End Property

        Public ReadOnly Property OperatingSystemName() As String
            Get
                Dim osNames As New List(Of String)
                If DriverPackage.OperatingSystems IsNot Nothing Then
                    For Each os As DellOperatingSystemDefinition In DriverPackage.OperatingSystems.OperatingSystems
                        Dim osName As String = os.Code
                        If os.Display IsNot Nothing AndAlso os.Display.ToString() <> "" Then osName = os.Display.ToString()
                        If Not osNames.Contains(osName) Then osNames.Add(osName)
                    Next
                End If
                Return String.Join(", ", osNames.ToArray())
            End Get
        End Property
    End Class

    ' ---- CONSTANT FIELDS FOR DELL ----
    Private Const DellDownloadBaseLocation As String = "downloads.dell.com", _
                  DellDriverPackTypeWindows As String = "win"

    ' --- LENOVO ---
    ' ---- PRIVATE FIELDS FOR LENOVO ----
    Private LenovoSelectedModel As LenovoModelCatalogEntry

    ''' <summary>A Lenovo computer model, along with one of its SCCM driver packs.</summary>
    Private Class LenovoModelCatalogEntry
        Public Model As LenovoModel
        Public DriverPack As LenovoDriverPack

        Public Sub New(ByVal CatalogModel As LenovoModel, ByVal ModelDriverPack As LenovoDriverPack)
            Model = CatalogModel
            DriverPack = ModelDriverPack
        End Sub

        Public ReadOnly Property OperatingSystemName() As String
            Get
                Dim osName As String = DriverPack.OSName
                If osName Is Nothing Then osName = ""
                ' Lenovo identifies operating systems as "win10", "win11"...
                If osName.StartsWith("win", StringComparison.OrdinalIgnoreCase) Then
                    osName = String.Format("Windows {0}", osName.Substring(3))
                End If
                If DriverPack.OSVersion <> "" Then
                    osName = String.Format("{0} {1}", osName, DriverPack.OSVersion)
                End If
                Return osName
            End Get
        End Property

        Public ReadOnly Property MachineTypes() As String
            Get
                If Model.MachineTypes Is Nothing Then Return ""
                Return String.Join(", ", Model.MachineTypes.MachineTypes.ToArray())
            End Get
        End Property
    End Class

    ' Maps Windows releases ("10 22H2", "11 24H2"...) to their versions, for manufacturers that
    ' identify operating systems by their release names
    Private WindowsReleaseVersionMapping As New Dictionary(Of String, Version)(StringComparer.OrdinalIgnoreCase)

    ' Wizard Fields

    Public DriverMainFile As String
    Public DriverFileName As String
    Public DriverFileManufacturer As String

    Public DriverPackProjectFilesRoot As String

    Private Sub ChangePage(ByVal NewPage As WizardPage)
        If NewPage > CurrentWizardPage AndAlso VerifyInPages.Contains(CurrentWizardPage) Then
            If Not VerifyOptionsInPage(CurrentWizardPage) Then Exit Sub
        End If

        pnlWelcome.Visible = NewPage = WizardPage.Welcome
        pnlManufacturerSelect.Visible = NewPage = WizardPage.ManufacturerSelect
        pnlModelSelect.Visible = NewPage = WizardPage.ModelSelect
        pnlDrvSelect.Visible = NewPage = WizardPage.DriverAssociation
        pnlFinish.Visible = NewPage = WizardPage.Finish

        WizardStep1.WizardStepIsActive = NewPage = WizardPage.Welcome
        WizardStep2.WizardStepIsActive = NewPage = WizardPage.ManufacturerSelect
        WizardStep3.WizardStepIsActive = NewPage = WizardPage.ModelSelect
        WizardStep4.WizardStepIsActive = NewPage = WizardPage.DriverAssociation
        WizardStep5.WizardStepIsActive = NewPage = WizardPage.Finish

        Next_Button.Text = IIf(NewPage = WizardPage.Finish, "Finish", "Next")

        Back_Button.Enabled = NewPage > WizardPage.Welcome
        Cancel_Button.Enabled = NewPage < WizardPage.Finish

        If CurrentWizardPage = WizardPage.ModelSelect AndAlso NewPage = WizardPage.DriverAssociation Then
            PrepareDriverSelection()
        ElseIf CurrentWizardPage = WizardPage.DriverAssociation AndAlso NewPage = WizardPage.Finish Then
            ShowComputerAdditionOverview()
        End If

        CurrentWizardPage = NewPage

        pnlButtonContainer.Visible = NewPage <> WizardPage.ManufacturerSelect
    End Sub

    Private Function VerifyOptionsInPage(ByVal Page As WizardPage) As Boolean
        Select Case Page
            Case WizardPage.ModelSelect
                If Not ModelSelected Then
                    MessageBox.Show(Me, "Please select a model from the list and try again.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return False
                End If
            Case WizardPage.DriverAssociation
                If lbSelectedDrivers.Items.Count < 1 Then
                    Return False
                End If
        End Select
        Return True
    End Function

    Private Sub PrepareDriverSelection()
        If LoadedModelCatalog Is Nothing Then Exit Sub

        If TypeOf LoadedModelCatalog Is HPDriverPackCatalog Then
            Try
                Directory.Delete(DestinationExtractedPackLocation, True)
            Catch ex As Exception

            End Try

            ' The SoftPAQ needs to be downloaded and extracted
            Dim productAssociatedSoftPAQ As HPSoftPaq = Nothing
            Dim HPCatalog As HPDriverPackCatalog = CType(LoadedModelCatalog, HPDriverPackCatalog)

            Dim obtainedHPProduct As HPProductOSDriverPack = HPCatalog.Products.Products(lvHpProducts.FocusedItem.Index), _
                softpaqId As String = obtainedHPProduct.SoftPaqId
            For Each SoftPaq As HPSoftPaq In CType(LoadedModelCatalog, HPDriverPackCatalog).SoftPaqs.SoftPaqs
                If SoftPaq.Id.Equals(softpaqId, StringComparison.OrdinalIgnoreCase) Then
                    productAssociatedSoftPAQ = SoftPaq
                    Exit For
                End If
            Next

            ' Begin populating the computer
            NewComputer.ComputerInformation.Manufacturer = "HP"
            NewComputer.ComputerInformation.Model = HPSelectedModel.SystemName.Replace("HP ", "")
            If HPOsVersionMapping.ContainsKey(HPSelectedModel.OSId) Then
                NewComputer.ComputerInformation.OperatingSystem.Name = HPSelectedModel.OSName
                NewComputer.ComputerInformation.OperatingSystem.VersionString = HPOsVersionMapping(HPSelectedModel.OSId).ToString()
            End If
            ' Sample data is populated for processor, RAM and storage
            NewComputer.ComputerInformation.Processor = "Generic Processor. Populate this information."
            NewComputer.ComputerInformation.MemoryCapacity = 16384
            NewComputer.ComputerInformation.StorageCapacity = 524288

            If productAssociatedSoftPAQ Is Nothing Then Exit Sub

            HPSoftPaqPreparerDialog.SoftPaqUri = productAssociatedSoftPAQ.Uri
            HPSoftPaqPreparerDialog.SoftPaqSHA256 = productAssociatedSoftPAQ.SHA256

            If HPSoftPaqPreparerDialog.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                ' On the treeview display the directories of the extracted softpaq
                DestinationExtractedPackLocation = HPSoftPaqPreparerDialog.DestinationExtractedSoftPaqDir
                tvSoftPaqSubdirs.Nodes.Clear()
                DriverFileMappings.Clear()
                CategorySelectedFiles.Clear()

                AdvanceHPExtractedSoftpaqDirectoryStructure(DestinationExtractedPackLocation, FinalExtractedDriverLocation)

                PopulateDriverCategories()
            End If
        ElseIf TypeOf LoadedModelCatalog Is DellDriverPackCatalog Then
            DeleteExtractedDriverPack()

            If DellSelectedModel Is Nothing Then Exit Sub

            ' Begin populating the computer
            NewComputer.ComputerInformation.Manufacturer = "Dell Inc."
            NewComputer.ComputerInformation.Model = DellSelectedModel.ModelName
            If DellSelectedModel.DriverPackage.OperatingSystems IsNot Nothing AndAlso _
               DellSelectedModel.DriverPackage.OperatingSystems.OperatingSystems.Count > 0 Then
                ' Dell driver packs target an operating system generation, not a specific release
                Dim dellOS As DellOperatingSystemDefinition = DellSelectedModel.DriverPackage.OperatingSystems.OperatingSystems(0)
                NewComputer.ComputerInformation.OperatingSystem.Name = DellSelectedModel.OperatingSystemName
                If dellOS.Code IsNot Nothing AndAlso dellOS.Code.IndexOf("10", StringComparison.OrdinalIgnoreCase) > -1 Then
                    NewComputer.ComputerInformation.OperatingSystem.VersionString = WindowsReleaseVersionMapping("10 22H2").ToString()
                End If
            End If
            ' Sample data is populated for processor, RAM and storage
            NewComputer.ComputerInformation.Processor = "Generic Processor. Populate this information."
            NewComputer.ComputerInformation.MemoryCapacity = 16384
            NewComputer.ComputerInformation.StorageCapacity = 524288

            DellDriverPackPreparerDialog.DriverPackUri = GetDellDriverPackUri(CType(LoadedModelCatalog, DellDriverPackCatalog), DellSelectedModel.DriverPackage)
            DellDriverPackPreparerDialog.DriverPackMD5 = DellSelectedModel.DriverPackage.MD5
            DellDriverPackPreparerDialog.DriverPackSHA256 = ""
            If DellSelectedModel.DriverPackage.Hashes IsNot Nothing Then
                DellDriverPackPreparerDialog.DriverPackSHA256 = DellSelectedModel.DriverPackage.Hashes.SHA256
            End If

            If DellDriverPackPreparerDialog.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                DestinationExtractedPackLocation = DellDriverPackPreparerDialog.DestinationExtractedDriverPackDir
                AdvanceExtractedDriverPackDirectoryStructure(DestinationExtractedPackLocation, FinalExtractedDriverLocation)

                PopulateDriverCategories()
            End If
        ElseIf TypeOf LoadedModelCatalog Is LenovoDriverPackCatalog Then
            DeleteExtractedDriverPack()

            If LenovoSelectedModel Is Nothing Then Exit Sub

            ' Begin populating the computer
            NewComputer.ComputerInformation.Manufacturer = "LENOVO"
            NewComputer.ComputerInformation.Model = LenovoSelectedModel.Model.Name
            NewComputer.ComputerInformation.OperatingSystem.Name = LenovoSelectedModel.OperatingSystemName
            Dim lenovoRelease As String = String.Format("{0} {1}", LenovoSelectedModel.DriverPack.OSName, LenovoSelectedModel.DriverPack.OSVersion)
            If lenovoRelease.StartsWith("win", StringComparison.OrdinalIgnoreCase) Then lenovoRelease = lenovoRelease.Substring(3)
            If WindowsReleaseVersionMapping.ContainsKey(lenovoRelease) Then
                NewComputer.ComputerInformation.OperatingSystem.VersionString = WindowsReleaseVersionMapping(lenovoRelease).ToString()
            End If
            ' Sample data is populated for processor, RAM and storage
            NewComputer.ComputerInformation.Processor = "Generic Processor. Populate this information."
            NewComputer.ComputerInformation.MemoryCapacity = 16384
            NewComputer.ComputerInformation.StorageCapacity = 524288

            LenovoDriverPackPreparerDialog.DriverPackUri = LenovoSelectedModel.DriverPack.Uri.Trim()
            LenovoDriverPackPreparerDialog.DriverPackSHA256 = LenovoSelectedModel.DriverPack.SHA256
            LenovoDriverPackPreparerDialog.DriverPackMD5 = LenovoSelectedModel.DriverPack.MD5

            If LenovoDriverPackPreparerDialog.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                DestinationExtractedPackLocation = LenovoDriverPackPreparerDialog.DestinationExtractedDriverPackDir
                AdvanceExtractedDriverPackDirectoryStructure(DestinationExtractedPackLocation, FinalExtractedDriverLocation)

                PopulateDriverCategories()
            End If
        End If
    End Sub

    ''' <summary>
    ''' Fills the driver category tree with the top-level subdirectories of the extracted driver pack,
    ''' and maps each of them to the INF files they contain.
    ''' </summary>
    Private Sub PopulateDriverCategories()
        tvSoftPaqSubdirs.Nodes.Clear()
        lvHPDriverFiles.Items.Clear()
        lbSelectedDrivers.Items.Clear()
        DriverFileMappings.Clear()
        CategorySelectedFiles.Clear()

        Dim DriverPackTopLevelSubdirs() As String = Directory.GetDirectories(FinalExtractedDriverLocation, "*", SearchOption.TopDirectoryOnly)

        For Each DriverPackTopLevelSubdir As String In DriverPackTopLevelSubdirs
            Dim subdirName As String = PathUtilities.GetDirectoryName(DriverPackTopLevelSubdir)
            tvSoftPaqSubdirs.Nodes.Add(subdirName, subdirName)
            CategorySelectedFiles.Add(subdirName, New String() {})

            Dim SubDirInfFiles() As String = Directory.GetFiles(DriverPackTopLevelSubdir, "*.inf", SearchOption.AllDirectories)

            If DriverFileMappings.ContainsKey(subdirName) Then
                DriverFileMappings(subdirName) = SubDirInfFiles
            Else
                DriverFileMappings.Add(subdirName, SubDirInfFiles)
            End If
        Next
    End Sub

    Private Sub DeleteExtractedDriverPack()
        If String.IsNullOrEmpty(DestinationExtractedPackLocation) Then Exit Sub
        Try
            Directory.Delete(DestinationExtractedPackLocation, True)
        Catch ex As Exception

        End Try
    End Sub

    ''' <summary>
    ''' Dell and Lenovo driver packs are laid out as nested folders (model, operating system, architecture...)
    ''' before reaching the driver categories. This advances through every folder that only contains one
    ''' subfolder, picking the 64-bit drivers when a driver pack contains drivers for multiple architectures.
    ''' </summary>
    Private Sub AdvanceExtractedDriverPackDirectoryStructure(ByVal SourceDirectory As String, ByRef FinalDirectory As String)
        FinalDirectory = SourceDirectory

        Do
            ' Stop if we reached a folder that contains drivers by itself
            If Directory.GetFiles(FinalDirectory, "*.inf", SearchOption.TopDirectoryOnly).Length > 0 Then Exit Do

            Dim subdirs() As String = Directory.GetDirectories(FinalDirectory, "*", SearchOption.TopDirectoryOnly)
            If subdirs.Length = 1 Then
                FinalDirectory = subdirs(0)
                Continue Do
            End If

            ' Prefer 64-bit drivers if the driver pack contains folders for different architectures
            Dim archSubdir As String = ""
            For Each subdir As String In subdirs
                Dim subdirName As String = PathUtilities.GetDirectoryName(subdir)
                If subdirName.Equals("x64", StringComparison.OrdinalIgnoreCase) OrElse _
                   subdirName.Equals("amd64", StringComparison.OrdinalIgnoreCase) Then
                    archSubdir = subdir
                    Exit For
                End If
            Next
            If archSubdir <> "" Then
                FinalDirectory = archSubdir
                Continue Do
            End If

            Exit Do
        Loop
    End Sub

    Private Function GetDellDriverPackUri(ByVal Catalog As DellDriverPackCatalog, ByVal Package As DellDriverPackage) As String
        Dim baseLocation As String = Catalog.BaseLocation
        If String.IsNullOrEmpty(baseLocation) Then baseLocation = DellDownloadBaseLocation
        If Not baseLocation.StartsWith("http", StringComparison.OrdinalIgnoreCase) Then
            baseLocation = "https://" & baseLocation
        End If
        Return String.Format("{0}/{1}", baseLocation.TrimEnd("/"c), Package.Path.TrimStart("/"c))
    End Function

    Private Sub AdvanceHPExtractedSoftpaqDirectoryStructure(SourceDirectory As String, ByRef FinalDirectory As String)
        Dim SoftpaqTopLevelSubdirs() As String = Directory.GetDirectories(SourceDirectory, "*", SearchOption.TopDirectoryOnly)
        FinalDirectory = SourceDirectory

        ' If we have a CVA file in the extracted dir we have to advance one directory, 
        ' as well as any additional directories until we have a README.
        ' TODO some older softpaqs are laid out differently; the file we have to check is readme.txt
        If Directory.GetFiles(DestinationExtractedPackLocation, "*.cva", SearchOption.TopDirectoryOnly).Length = 1 Then
            FinalDirectory = SoftpaqTopLevelSubdirs(0)

            Do Until File.Exists(Path.Combine(FinalDirectory, "readme.txt"))
                AdvanceHPExtractedSoftpaqDirectoryStructure(FinalDirectory, FinalDirectory)
            Loop
        End If
    End Sub

    Private Sub ShowComputerAdditionOverview()
        Dim SelectedDriverFileString As String = ""

        If LoadedModelCatalog IsNot Nothing Then
            Dim SelectedDriverFiles As New Dictionary(Of String, String())
            ' filter by actually selected items; then show them in the report
            For Each driverCategory As String In CategorySelectedFiles.Keys
                If CategorySelectedFiles(driverCategory).Length > 0 Then
                    SelectedDriverFiles.Add(driverCategory, CategorySelectedFiles(driverCategory))
                End If
            Next

            For Each SelectedDriverCategory As String In SelectedDriverFiles.Keys
                SelectedDriverFileString &= String.Format("- {1}{0}" & _
                                                          "  - {2}{0}", Environment.NewLine, SelectedDriverCategory, _
                                                          String.Join(String.Format("{0}  - ", Environment.NewLine), SelectedDriverFiles(SelectedDriverCategory)))
            Next
        Else
            Dim SelectedDriverFiles(lbSelectedDrivers.Items.Count - 1) As String
            For i As Integer = 0 To lbSelectedDrivers.Items.Count - 1
                SelectedDriverFiles(i) = lbSelectedDrivers.Items(i)
            Next

            SelectedDriverFileString &= String.Format("- {0}", String.Join(String.Format("{0}  -", Environment.NewLine), SelectedDriverFiles))
        End If


        tbComputerAdditionOverview.Text = String.Format("The following computer will be added to your driver pack:{0}" & _
                                                        "    {1}{0}" & _
                                                        "Generic information will be provided with this new system. Please update it to what the true specifications for the machine are.{0}{0}" & _
                                                        "The following devices will be added to your driver pack and will be associated to this computer:{0}" & _
                                                        "{2}{0}" & _
                                                        "Review this information and click Finish if everything looks right.", Environment.NewLine, _
                                                        String.Format("{0} {1}", NewComputer.ComputerInformation.Manufacturer, NewComputer.ComputerInformation.Model), SelectedDriverFileString)
    End Sub

    Private Sub tvSoftPaqSubdirs_AfterSelect(sender As Object, e As TreeViewEventArgs) Handles tvSoftPaqSubdirs.AfterSelect
        If tvSoftPaqSubdirs.SelectedNode IsNot Nothing Then
            lvHPDriverFiles.Items.Clear()
            Dim lvItems As New List(Of ListViewItem)

            If DriverFileMappings.ContainsKey(tvSoftPaqSubdirs.SelectedNode.Name) Then
                RemoveHandler lvHPDriverFiles.ItemChecked, AddressOf lvHPDriverFiles_ItemChecked
                For Each DriverFile As String In DriverFileMappings(tvSoftPaqSubdirs.SelectedNode.Name)
                    Dim lvi As New ListViewItem(New String() {DriverFile.Replace(Path.Combine(FinalExtractedDriverLocation, tvSoftPaqSubdirs.SelectedNode.Name), "").TrimStart("\")})
                    lvi.Checked = Array.IndexOf(CategorySelectedFiles(tvSoftPaqSubdirs.SelectedNode.Name), String.Format("{0}\{1}", tvSoftPaqSubdirs.SelectedNode.Name, lvi.Text)) > -1

                    lvItems.Add(lvi)
                Next
                lvHPDriverFiles.Items.AddRange(lvItems.ToArray())
                AddHandler lvHPDriverFiles.ItemChecked, AddressOf lvHPDriverFiles_ItemChecked
            End If
        End If
    End Sub

    Private Sub lvHPDriverFiles_ItemChecked(sender As Object, e As ItemCheckedEventArgs) Handles lvHPDriverFiles.ItemChecked
        If LoadedModelCatalog IsNot Nothing Then
            Dim selectedFiles(lvHPDriverFiles.CheckedItems.Count - 1) As String
            For i As Integer = 0 To lvHPDriverFiles.CheckedItems.Count - 1
                selectedFiles(i) = String.Format("{0}\{1}", tvSoftPaqSubdirs.SelectedNode.Name, lvHPDriverFiles.CheckedItems(i).Text)
            Next

            CategorySelectedFiles(tvSoftPaqSubdirs.SelectedNode.Name) = selectedFiles

            lbSelectedDrivers.Items.Clear()
            For Each Node As TreeNode In tvSoftPaqSubdirs.Nodes
                lbSelectedDrivers.Items.AddRange(CategorySelectedFiles(Node.Name))
            Next
        End If
    End Sub

    Private Sub AddComputerDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        BackColor = CurrentTheme.SectionBackgroundColor
        ForeColor = CurrentTheme.ForegroundColor
        lvHPDriverFiles.BackColor = BackColor
        lvHPDriverFiles.ForeColor = ForeColor
        lvHpProducts.BackColor = BackColor
        lvHpProducts.ForeColor = ForeColor
        lvDellModels.BackColor = BackColor
        lvDellModels.ForeColor = ForeColor
        lvLenovoModels.BackColor = BackColor
        lvLenovoModels.ForeColor = ForeColor
        txtModelSearch.BackColor = BackColor
        txtModelSearch.ForeColor = ForeColor
        tmrModelSearch.Interval = 250
        ClearModelDetails()
        tvSoftPaqSubdirs.BackColor = BackColor
        tvSoftPaqSubdirs.ForeColor = ForeColor
        tbComputerAdditionOverview.BackColor = BackColor
        tbComputerAdditionOverview.ForeColor = ForeColor
        lbSelectedDrivers.BackColor = BackColor
        lbSelectedDrivers.ForeColor = ForeColor
        WindowHelper.ToggleDarkTitleBar(Handle, CurrentTheme.IsDark)


        NewComputer = New Computer()
        ' Fill in mapping dictionary
        HPOsVersionMapping.Clear()
        HPOsVersionMapping.Add(HPOS_WIN11_26H2, New Version(10, 0, 26300, 9457))
        HPOsVersionMapping.Add(HPOS_WIN11_25H2, New Version(10, 0, 26200, 6584))
        HPOsVersionMapping.Add(HPOS_WIN11_IOTENT_24H2, New Version(10, 0, 26100, 1742))
        HPOsVersionMapping.Add(HPOS_WIN11_24H2, New Version(10, 0, 26100, 1742))
        HPOsVersionMapping.Add(HPOS_WIN11_23H2, New Version(10, 0, 22631, 2428))
        HPOsVersionMapping.Add(HPOS_WIN11_22H2, New Version(10, 0, 22621, 382))
        HPOsVersionMapping.Add(HPOS_WIN11_21H2, New Version(10, 0, 22000, 194))
        HPOsVersionMapping.Add(HPOS_WIN10_22H2, New Version(10, 0, 19045, 2006))
        HPOsVersionMapping.Add(HPOS_WIN10_21H2, New Version(10, 0, 19044, 1288))
        HPOsVersionMapping.Add(HPOS_WIN10_IOTENT_21H2, New Version(10, 0, 19044, 1288))
        HPOsVersionMapping.Add(HPOS_WIN10_21H1, New Version(10, 0, 19043, 928))
        HPOsVersionMapping.Add(HPOS_WIN10_20H2, New Version(10, 0, 19042, 508))
        HPOsVersionMapping.Add(HPOS_WIN10_2004, New Version(10, 0, 19041, 208))
        HPOsVersionMapping.Add(HPOS_WIN10_1909, New Version(10, 0, 18363, 418))
        HPOsVersionMapping.Add(HPOS_WIN10_1903, New Version(10, 0, 18362, 30))
        HPOsVersionMapping.Add(HPOS_WIN10_1809, New Version(10, 0, 17763, 55))
        HPOsVersionMapping.Add(HPOS_WIN10_IOTENT_1809, New Version(10, 0, 17763, 55))
        HPOsVersionMapping.Add(HPOS_WIN10_1803, New Version(10, 0, 17134, 1))
        HPOsVersionMapping.Add(HPOS_WIN10_1709, New Version(10, 0, 16299, 15))
        HPOsVersionMapping.Add(HPOS_WIN10_1703, New Version(10, 0, 15063, 0))
        HPOsVersionMapping.Add(HPOS_WIN10_IOTENT_1607, New Version(10, 0, 14393, 0))
        ' Fill in Windows release mapping dictionary (Dell, Lenovo)
        WindowsReleaseVersionMapping.Clear()
        WindowsReleaseVersionMapping.Add("11 26H2", HPOsVersionMapping(HPOS_WIN11_26H2))
        WindowsReleaseVersionMapping.Add("11 25H2", HPOsVersionMapping(HPOS_WIN11_25H2))
        WindowsReleaseVersionMapping.Add("11 24H2", HPOsVersionMapping(HPOS_WIN11_24H2))
        WindowsReleaseVersionMapping.Add("11 23H2", HPOsVersionMapping(HPOS_WIN11_23H2))
        WindowsReleaseVersionMapping.Add("11 22H2", HPOsVersionMapping(HPOS_WIN11_22H2))
        WindowsReleaseVersionMapping.Add("11 21H2", HPOsVersionMapping(HPOS_WIN11_21H2))
        WindowsReleaseVersionMapping.Add("10 22H2", HPOsVersionMapping(HPOS_WIN10_22H2))
        WindowsReleaseVersionMapping.Add("10 21H2", HPOsVersionMapping(HPOS_WIN10_21H2))
        WindowsReleaseVersionMapping.Add("10 21H1", HPOsVersionMapping(HPOS_WIN10_21H1))
        WindowsReleaseVersionMapping.Add("10 20H2", HPOsVersionMapping(HPOS_WIN10_20H2))
        WindowsReleaseVersionMapping.Add("10 2004", HPOsVersionMapping(HPOS_WIN10_2004))
        WindowsReleaseVersionMapping.Add("10 1909", HPOsVersionMapping(HPOS_WIN10_1909))
        WindowsReleaseVersionMapping.Add("10 1903", HPOsVersionMapping(HPOS_WIN10_1903))
        WindowsReleaseVersionMapping.Add("10 1809", HPOsVersionMapping(HPOS_WIN10_1809))
        WindowsReleaseVersionMapping.Add("10 1803", HPOsVersionMapping(HPOS_WIN10_1803))
        WindowsReleaseVersionMapping.Add("10 1709", HPOsVersionMapping(HPOS_WIN10_1709))
        WindowsReleaseVersionMapping.Add("10 1703", HPOsVersionMapping(HPOS_WIN10_1703))
        WindowsReleaseVersionMapping.Add("10 1607", HPOsVersionMapping(HPOS_WIN10_IOTENT_1607))
        ChangePage(WizardPage.Welcome)

        lbSelectedDrivers.Items.Clear()
        tvSoftPaqSubdirs.Nodes.Clear()
        lvHPDriverFiles.Items.Clear()
    End Sub

    Private Sub Back_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Back_Button.Click
        ChangePage(CurrentWizardPage - 1)
    End Sub

    Private Sub Next_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Next_Button.Click
        If CurrentWizardPage = WizardPage.Finish Then
            MessageBox.Show(Me, "This operation will take a while. Please wait until we finish. Click OK to begin the addition.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Cursor = Cursors.WaitCursor
            If LoadedModelCatalog IsNot Nothing Then

                ' For each selected category in a driver pack (HP SoftPAQ, Dell/Lenovo driver pack), the first checked item is the main driver and any
                ' other drivers are considered subdrivers.
                Dim SelectedDriverFiles As New Dictionary(Of String, String())
                ' filter by actually selected items
                For Each driverCategory As String In CategorySelectedFiles.Keys
                    If CategorySelectedFiles(driverCategory).Length > 0 Then
                        SelectedDriverFiles.Add(driverCategory, CategorySelectedFiles(driverCategory))
                    End If
                Next

                DriverAdditionProgressDialog.DriverPackProjectFilesRoot = DriverPackProjectFilesRoot

                For Each SelectedFilesCategory As String In SelectedDriverFiles.Keys
                    Dim SourceDriverPath As String = Path.Combine(FinalExtractedDriverLocation, SelectedFilesCategory)

                    DriverAdditionProgressDialog.DriverSource = SourceDriverPath
                    DriverAdditionProgressDialog.DriverMetadata = CurrentDriverPack

                    Dim drvName As String = "", drvManufacturer As String = "", drvMainFile As String = "", drvSubDrivers As New List(Of String)

                    ' To grab the main driver file, we'll go through each driver file and check if we have a set of targets.
                    ' If we don't, the main driver file will become the next one in the iteration.
                    For i As Integer = 0 To SelectedDriverFiles(SelectedFilesCategory).Length - 1
                        Dim className As String = "", _
                            classGuid As Guid = Guid.Empty

                        Dim infFile As String = Path.Combine(FinalExtractedDriverLocation, SelectedDriverFiles(SelectedFilesCategory)(i))

                        If Not InfParser.GetInfClassInfo(infFile, className, classGuid) Then Continue For

                        Dim hwEntries As List(Of InfDriverEntry) = InfParser.ParseInfFile(infFile)
                        If hwEntries.Count = 0 Then Continue For

                        drvManufacturer = hwEntries(0).Manufacturer
                        drvName = hwEntries(0).Description
                        drvMainFile = SelectedDriverFiles(SelectedFilesCategory)(i).Replace(SelectedFilesCategory & "\", "")

                        ' Mark everything else as a subdriver. Everything to the left, then everything
                        ' to the right
                        If i > 0 Then
                            For j As Integer = 0 To i - 1
                                drvSubDrivers.Add(SelectedDriverFiles(SelectedFilesCategory)(j).Replace(SelectedFilesCategory & "\", ""))
                            Next
                        End If

                        If i < SelectedDriverFiles(SelectedFilesCategory).Length - 1 Then
                            For j As Integer = i + 1 To SelectedDriverFiles(SelectedFilesCategory).Length - 1
                                drvSubDrivers.Add(SelectedDriverFiles(SelectedFilesCategory)(j).Replace(SelectedFilesCategory & "\", ""))
                            Next
                        End If

                        Exit For
                    Next

                    DriverAdditionProgressDialog.DriverMainFile = drvMainFile
                    DriverAdditionProgressDialog.DriverName = drvName
                    DriverAdditionProgressDialog.DriverManufacturer = drvManufacturer

                    DriverAdditionProgressDialog.ShowDialog(Me)

                    CurrentDriverPack = DriverAdditionProgressDialog.DriverMetadata
                    Dim newDriver As Driver = DriverAdditionProgressDialog.NewDriver
                    newDriver.SubFiles = drvSubDrivers
                    CurrentDriverPack.DriverFiles.Drivers.Add(newDriver)

                    NewComputer.AssociatedDriverIds.Add(newDriver.Id)
                Next

            End If

            Cursor = Cursors.Arrow
            DialogResult = Windows.Forms.DialogResult.OK
            Close()
        Else
            ChangePage(CurrentWizardPage + 1)
        End If
    End Sub

    Private Sub Cancel_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel_Button.Click
        DialogResult = Windows.Forms.DialogResult.Cancel
        Close()
    End Sub

    Private Sub DisplayHPModels()
        Dim lvItems As New List(Of ListViewItem)

        lvHpProducts.Items.Clear()

        For Each CatalogProduct As HPProductOSDriverPack In CType(LoadedModelCatalog, HPDriverPackCatalog).Products.Products
            Dim lvi As New ListViewItem(New String() {CatalogProduct.SystemName, CatalogProduct.OSName})
            lvi.Tag = CatalogProduct
            lvItems.Add(lvi)
            AllModelEntries.Add(New ModelSearchEntry(lvi, CatalogProduct.SystemName, CatalogProduct.OSName, CatalogProduct.SystemId))
        Next

        lvHpProducts.Items.AddRange(lvItems.ToArray())
    End Sub

    Private Sub DisplayDellModels()
        Dim lvItems As New List(Of ListViewItem)

        lvDellModels.Items.Clear()

        ' Driver Packs, in Dell land, list the systems they support. Flatten them so each
        ' model/driver pack pair is an item, like HP does in its catalog.
        For Each CatalogPackage As DellDriverPackage In CType(LoadedModelCatalog, DellDriverPackCatalog).DriverPackages
            ' Skip WinPE driver packs; only full OS driver packs are relevant to computers
            If CatalogPackage.PackageType IsNot Nothing AndAlso _
               Not CatalogPackage.PackageType.Equals(DellDriverPackTypeWindows, StringComparison.OrdinalIgnoreCase) Then Continue For
            If CatalogPackage.Brands Is Nothing Then Continue For

            For Each PackageBrand As DellBrand In CatalogPackage.Brands.Brands
                For Each BrandModel As DellModel In PackageBrand.Models
                    Dim entry As New DellModelCatalogEntry(CatalogPackage, PackageBrand, BrandModel)
                    Dim lvi As New ListViewItem(New String() {entry.ModelName, entry.OperatingSystemName})
                    lvi.Tag = entry
                    lvItems.Add(lvi)
                    AllModelEntries.Add(New ModelSearchEntry(lvi, entry.ModelName, entry.OperatingSystemName, BrandModel.SystemId))
                Next
            Next
        Next

        lvDellModels.Items.AddRange(lvItems.ToArray())
    End Sub

    Private Sub DisplayLenovoModels()
        Dim lvItems As New List(Of ListViewItem)

        lvLenovoModels.Items.Clear()

        ' Lenovo models list their SCCM driver packs, one for each operating system release
        For Each CatalogModel As LenovoModel In CType(LoadedModelCatalog, LenovoDriverPackCatalog).Models
            For Each ModelDriverPack As LenovoDriverPack In CatalogModel.SCCMDriverPacks
                If String.IsNullOrEmpty(ModelDriverPack.Uri) Then Continue For

                Dim entry As New LenovoModelCatalogEntry(CatalogModel, ModelDriverPack)
                Dim lvi As New ListViewItem(New String() {CatalogModel.Name, entry.OperatingSystemName})
                lvi.Tag = entry
                lvItems.Add(lvi)
                AllModelEntries.Add(New ModelSearchEntry(lvi, CatalogModel.Name, entry.OperatingSystemName, entry.MachineTypes))
            Next
        Next

        lvLenovoModels.Items.AddRange(lvItems.ToArray())
    End Sub

    Private Sub UpdateModelCatalogViews()
        pnlHPModels.Visible = SelectedComputerManufacturer = SourceManufacturer.HP
        pnlDellModels.Visible = SelectedComputerManufacturer = SourceManufacturer.Dell
        pnlLenovoModels.Visible = SelectedComputerManufacturer = SourceManufacturer.Lenovo

        ' Start the new catalog with a clean search and no selection
        tmrModelSearch.Stop()
        AllModelEntries.Clear()
        txtModelSearch.Text = ""
        ClearModelDetails()

        ' Begin the model load
        Dim modelLoader As ModelCatalogLoader

        Select Case SelectedComputerManufacturer
            Case SourceManufacturer.HP : modelLoader = New HPModelCatalogLoader()
            Case SourceManufacturer.Dell : modelLoader = New DellModelCatalogLoader()
            Case SourceManufacturer.Lenovo : modelLoader = New LenovoModelCatalogLoader()
            Case Else : Exit Sub
        End Select

        Try
            LoadedModelCatalog = modelLoader.LoadManufacturerCatalog()

            If LoadedModelCatalog Is Nothing Then Throw New Exception()

            Select Case SelectedComputerManufacturer
                Case SourceManufacturer.HP : DisplayHPModels()
                Case SourceManufacturer.Dell : DisplayDellModels()
                Case SourceManufacturer.Lenovo : DisplayLenovoModels()
            End Select
            UpdateModelResultsLabel()
        Catch ex As Exception
            MessageBox.Show(Me, "Could not load computer manufacturer models for the selected manufacturer.", Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnSelectHP_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSelectHP.Click
        SelectedComputerManufacturer = SourceManufacturer.HP
        UpdateModelCatalogViews()
        ChangePage(CurrentWizardPage + 1)
    End Sub

    Private Sub btnSelectDell_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSelectDell.Click
        SelectedComputerManufacturer = SourceManufacturer.Dell
        UpdateModelCatalogViews()
        ChangePage(CurrentWizardPage + 1)
    End Sub

    Private Sub btnSelectLenovo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSelectLenovo.Click
        SelectedComputerManufacturer = SourceManufacturer.Lenovo
        UpdateModelCatalogViews()
        ChangePage(CurrentWizardPage + 1)
    End Sub

    Private Sub lvHpProducts_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lvHpProducts.SelectedIndexChanged
        If lvHpProducts.SelectedItems.Count <> 1 Then
            ClearModelDetails()
        Else
            Try
                If LoadedModelCatalog IsNot Nothing AndAlso TypeOf LoadedModelCatalog Is HPDriverPackCatalog Then
                    ' Driver Packs, in HP land, are SoftPAQs. A computer may have multiple SoftPAQs targeting
                    ' multiple operating system versions. The thing about these SoftPAQs is that they contain
                    ' every driver for that computer. It allows us to scan driver files more easily, but
                    ' incurs a larger download and a longer pack extraction time.

                    Dim HPCatalog As HPDriverPackCatalog = CType(LoadedModelCatalog, HPDriverPackCatalog)

                    Dim obtainedHPProduct As HPProductOSDriverPack = CType(lvHpProducts.SelectedItems(0).Tag, HPProductOSDriverPack), _
                        softpaqId As String = obtainedHPProduct.SoftPaqId

                    Dim softpaqCount As Integer = 0
                    lblModelName.Text = obtainedHPProduct.SystemName
                    lblSysId.Text = obtainedHPProduct.SystemId

                    HPSelectedModel = obtainedHPProduct

                    For Each SoftPaq As HPSoftPaq In HPCatalog.SoftPaqs.SoftPaqs
                        If SoftPaq.Id.Equals(softpaqId, StringComparison.OrdinalIgnoreCase) Then softpaqCount += 1
                    Next

                    lblDrvPackCount.Text = softpaqCount
                    ModelSelected = True

                End If
            Catch ex As Exception

            End Try
        End If
    End Sub

    Private Sub lvDellModels_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lvDellModels.SelectedIndexChanged
        If lvDellModels.SelectedItems.Count <> 1 Then
            ClearModelDetails()
        Else
            Try
                If LoadedModelCatalog IsNot Nothing AndAlso TypeOf LoadedModelCatalog Is DellDriverPackCatalog Then
                    ' Each Dell model/operating system pair is backed by a single driver pack (CAB file)
                    ' containing every driver for that computer.
                    Dim obtainedDellModel As DellModelCatalogEntry = CType(lvDellModels.SelectedItems(0).Tag, DellModelCatalogEntry)

                    lblModelName.Text = obtainedDellModel.ModelName
                    lblSysId.Text = obtainedDellModel.Model.SystemId

                    DellSelectedModel = obtainedDellModel

                    Dim driverPackCount As Integer = 0
                    For Each CatalogPackage As DellDriverPackage In CType(LoadedModelCatalog, DellDriverPackCatalog).DriverPackages
                        If CatalogPackage.Brands Is Nothing Then Continue For
                        For Each PackageBrand As DellBrand In CatalogPackage.Brands.Brands
                            For Each BrandModel As DellModel In PackageBrand.Models
                                If BrandModel.SystemId IsNot Nothing AndAlso BrandModel.SystemId.Equals(obtainedDellModel.Model.SystemId, StringComparison.OrdinalIgnoreCase) Then
                                    driverPackCount += 1
                                End If
                            Next
                        Next
                    Next

                    lblDrvPackCount.Text = driverPackCount
                    ModelSelected = True
                End If
            Catch ex As Exception

            End Try
        End If
    End Sub

    Private Sub lvLenovoModels_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lvLenovoModels.SelectedIndexChanged
        If lvLenovoModels.SelectedItems.Count <> 1 Then
            ClearModelDetails()
        Else
            Try
                If LoadedModelCatalog IsNot Nothing AndAlso TypeOf LoadedModelCatalog Is LenovoDriverPackCatalog Then
                    ' Lenovo models are identified by their machine types (the first 4 characters of the MTM)
                    Dim obtainedLenovoModel As LenovoModelCatalogEntry = CType(lvLenovoModels.SelectedItems(0).Tag, LenovoModelCatalogEntry)

                    lblModelName.Text = obtainedLenovoModel.Model.Name
                    lblSysId.Text = obtainedLenovoModel.MachineTypes

                    LenovoSelectedModel = obtainedLenovoModel

                    lblDrvPackCount.Text = obtainedLenovoModel.Model.SCCMDriverPacks.Count
                    ModelSelected = True
                End If
            Catch ex As Exception

            End Try
        End If
    End Sub

    ''' <summary>Resets the model detail panel to its "nothing selected" state.</summary>
    Private Sub ClearModelDetails()
        lblModelName.Text = "No model selected"
        lblSysId.Text = "-"
        lblDrvPackCount.Text = "-"
        ModelSelected = False
    End Sub

    ''' <summary>Gets the list view showing the models of the selected manufacturer.</summary>
    Private Function GetActiveModelListView() As ListView
        Select Case SelectedComputerManufacturer
            Case SourceManufacturer.HP : Return lvHpProducts
            Case SourceManufacturer.Dell : Return lvDellModels
            Case SourceManufacturer.Lenovo : Return lvLenovoModels
        End Select
        Return Nothing
    End Function

    ''' <summary>Determines whether every word of the search query appears in the model's search text.</summary>
    Private Shared Function MatchesSearch(ByVal Entry As ModelSearchEntry, ByVal SearchTerms() As String) As Boolean
        For Each SearchTerm As String In SearchTerms
            If Entry.SearchText.IndexOf(SearchTerm, StringComparison.Ordinal) < 0 Then Return False
        Next
        Return True
    End Function

    ''' <summary>Shows only the models matching the search box. Every space-separated word must match
    ''' the model name, operating system or system ID, in any order and ignoring case.</summary>
    Private Sub ApplyModelSearch()
        tmrModelSearch.Stop()

        Dim modelListView As ListView = GetActiveModelListView()
        If modelListView Is Nothing Then Exit Sub

        Dim SearchTerms() As String = txtModelSearch.Text.Trim().ToLowerInvariant().Split(New Char() {" "c, ControlChars.Tab}, StringSplitOptions.RemoveEmptyEntries)

        ' Keep the selected model selected if it is still part of the results
        Dim previouslySelected As ListViewItem = Nothing
        If modelListView.SelectedItems.Count = 1 Then previouslySelected = modelListView.SelectedItems(0)

        Dim matchingItems As New List(Of ListViewItem)
        For Each Entry As ModelSearchEntry In AllModelEntries
            If SearchTerms.Length = 0 OrElse MatchesSearch(Entry, SearchTerms) Then matchingItems.Add(Entry.Item)
        Next

        modelListView.BeginUpdate()
        Try
            modelListView.Items.Clear()
            modelListView.Items.AddRange(matchingItems.ToArray())

            If previouslySelected IsNot Nothing AndAlso matchingItems.Contains(previouslySelected) Then
                previouslySelected.Selected = True
                previouslySelected.EnsureVisible()
            End If
        Finally
            modelListView.EndUpdate()
        End Try

        ' Removing the selected item does not always raise SelectedIndexChanged
        If modelListView.SelectedItems.Count = 0 Then ClearModelDetails()

        UpdateModelResultsLabel()
    End Sub

    Private Sub UpdateModelResultsLabel()
        Dim modelListView As ListView = GetActiveModelListView()
        If modelListView Is Nothing Then
            lblModelResults.Text = ""
        ElseIf modelListView.Items.Count = AllModelEntries.Count Then
            lblModelResults.Text = String.Format("{0} models", AllModelEntries.Count)
        ElseIf modelListView.Items.Count = 0 Then
            lblModelResults.Text = "No models match your search"
        Else
            lblModelResults.Text = String.Format("Showing {0} of {1} models", modelListView.Items.Count, AllModelEntries.Count)
        End If
    End Sub

    Private Sub txtModelSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtModelSearch.TextChanged
        ' Restart the delay on every keystroke
        tmrModelSearch.Stop()
        tmrModelSearch.Start()
    End Sub

    Private Sub tmrModelSearch_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tmrModelSearch.Tick
        ApplyModelSearch()
    End Sub

    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, ByVal keyData As Keys) As Boolean
        ' While searching, Enter and Escape act on the search box instead of the
        ' dialog's Next (AcceptButton) and Cancel (CancelButton) buttons
        If txtModelSearch.Focused Then
            If keyData = Keys.Enter Then
                ApplyModelSearch()
                Return True
            ElseIf keyData = Keys.Escape AndAlso txtModelSearch.Text <> "" Then
                txtModelSearch.Text = ""
                ApplyModelSearch()
                Return True
            End If
        End If
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    Private Sub txtModelSearch_KeyDown(ByVal sender As System.Object, ByVal e As KeyEventArgs) Handles txtModelSearch.KeyDown
        If e.KeyCode = Keys.Down Then
            ' Jump into the results
            Dim modelListView As ListView = GetActiveModelListView()
            If modelListView IsNot Nothing AndAlso modelListView.Items.Count > 0 Then
                modelListView.Focus()
                If modelListView.SelectedItems.Count = 0 Then
                    modelListView.Items(0).Selected = True
                    modelListView.Items(0).Focused = True
                End If
                e.Handled = True
            End If
        End If
    End Sub

    Private Sub AddComputerFromModelCatalogDialog_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        tmrModelSearch.Stop()
        tmrModelSearch.Dispose()

        ' Delete temporary files
        Try
            If LoadedModelCatalog IsNot Nothing Then
                Directory.Delete(DestinationExtractedPackLocation, True)
            End If
        Catch ex As Exception

        End Try
    End Sub
End Class
