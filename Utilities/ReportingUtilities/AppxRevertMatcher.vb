Imports System.IO
Imports DISMTools.Elements

Namespace Utilities.ReportingUtilities

    ''' <summary>
    ''' An AppX package that a change added, and the provisioned package that reverting the change removes
    ''' </summary>
    Public Class AppxRevertCandidate

        ''' <summary>
        ''' The change that added the package
        ''' </summary>
        Public Property Change As ChangeHistoryEntry

        ''' <summary>
        ''' The item of the change: its name is the package file that was added
        ''' </summary>
        Public Property Item As ChangeItem

        ''' <summary>
        ''' Whether the package file still exists, so its identity was read from its manifest. Otherwise, the identity comes from what the change recorded
        ''' </summary>
        Public Property SourceFound As Boolean

        ''' <summary>
        ''' The identity of the package
        ''' </summary>
        Public Property Identity As AppxManifestInfo

        ''' <summary>
        ''' The provisioned packages (full names) whose name is the name of the package
        ''' </summary>
        Public Property Candidates As New List(Of String)

        ''' <summary>
        ''' The provisioned package that best matches the package, when there is a reasonable guess. Nothing otherwise
        ''' </summary>
        Public Property Suggestion As String

        ''' <summary>
        ''' Whether exactly one provisioned package matches the package
        ''' </summary>
        Public Property IsConclusive As Boolean

        ''' <summary>
        ''' The full name of the provisioned package to remove: the guess when it is conclusive, or what the user chose. Nothing to keep the application
        ''' </summary>
        Public Property FullName As String

        ''' <summary>
        ''' The package file that was added
        ''' </summary>
        Public ReadOnly Property PackageFile As String
            Get
                Return Item.Name
            End Get
        End Property

        ''' <summary>
        ''' Describes the identity of the package: its name, version and architecture
        ''' </summary>
        Public Function DescribeIdentity() As String
            If Identity Is Nothing OrElse String.IsNullOrEmpty(Identity.Name) Then Return Path.GetFileName(PackageFile)
            Dim architecture As String = If(String.IsNullOrEmpty(Identity.MainPackageArchitecture), Identity.Architecture, Identity.MainPackageArchitecture)
            Return String.Format("{0} {1}{2}", Identity.Name, Identity.Version, If(String.IsNullOrEmpty(architecture), "", " (" & architecture & ")"))
        End Function

    End Class

    ''' <summary>
    ''' Works out which provisioned AppX package each AppX package addition put in the image, so the addition can be reverted
    ''' </summary>
    ''' <remarks>
    ''' The removal needs the full name of the provisioned package (Name_Version_Architecture_ResourceId_PublisherId), which the
    ''' change does not record. For every package that was added successfully:
    ''' <list type="number">
    ''' <item>When the package file still exists, its identity is read from its manifest (AppxManifestScanner). Otherwise, the identity the change recorded is used</item>
    ''' <item>The provisioned packages with the same name are looked up. When there is exactly one, or the version and architecture narrow them down to one, that is the guess</item>
    ''' <item>Otherwise the guess is inconclusive, and the user maps the package to an application (see AppxRevertMappingDialog)</item>
    ''' </list>
    ''' </remarks>
    Public NotInheritable Class AppxRevertMatcher

        Private Sub New()
        End Sub

        ''' <summary>
        ''' Gets the AppX packages the changes added successfully, and guesses the provisioned package each one became
        ''' </summary>
        ''' <param name="Changes">The changes. Only AppX package additions (37) are looked at</param>
        ''' <param name="ProvisionedFullNames">The full names of the AppX packages provisioned in the image</param>
        ''' <param name="WorkDirectory">A directory manifests are extracted to. It is deleted afterwards</param>
        ''' <remarks>Runs 7-Zip for every package file that exists, so call it in the background</remarks>
        Public Shared Function Prepare(Changes As IEnumerable(Of ChangeHistoryEntry), ProvisionedFullNames As IEnumerable(Of String), WorkDirectory As String) As List(Of AppxRevertCandidate)
            Dim fullNames As List(Of String) = ProvisionedFullNames.Where(Function(fullName) Not String.IsNullOrEmpty(fullName)).Distinct(StringComparer.OrdinalIgnoreCase).ToList()
            Dim candidates As New List(Of AppxRevertCandidate)
            Try
                For Each change As ChangeHistoryEntry In Changes.Where(Function(entry) entry.OperationNumber = 37)
                    For Each item As ChangeItem In change.Items.Where(Function(changeItem) changeItem.Succeeded)
                        Dim candidate As New AppxRevertCandidate() With {.Change = change, .Item = item}
                        candidate.Identity = ReadIdentity(item, WorkDirectory, candidate.SourceFound)
                        Guess(candidate, fullNames)
                        candidates.Add(candidate)
                    Next
                Next
            Finally
                Try
                    If Directory.Exists(WorkDirectory) Then Directory.Delete(WorkDirectory, True)
                Catch ex As Exception
                    ' Let something else delete it
                End Try
            End Try
            Return candidates
        End Function

        ''' <summary>
        ''' Reads the identity of an added package from its file when it still exists, or from the details the change recorded
        ''' </summary>
        Private Shared Function ReadIdentity(Item As ChangeItem, WorkDirectory As String, ByRef SourceFound As Boolean) As AppxManifestInfo
            SourceFound = False
            If File.Exists(Item.Name) OrElse Directory.Exists(Item.Name) Then
                ' Encrypted packages were added to the active installation, which is never recorded, so they are not unpacked here
                Dim scanned As AppxManifestInfo = AppxManifestScanner.Scan(Item.Name, WorkDirectory, False)
                If scanned IsNot Nothing AndAlso scanned.HasIdentity Then
                    SourceFound = True
                    Return scanned
                End If
            End If
            DynaLog.LogMessage("Using the identity recorded for AppX package " & Item.Name)
            Return New AppxManifestInfo() With {
                .PackageFile = Item.Name,
                .HasIdentity = Not String.IsNullOrEmpty(GetDetail(Item, "PackageName")),
                .Name = GetDetail(Item, "PackageName"),
                .Publisher = GetDetail(Item, "Publisher"),
                .Version = GetDetail(Item, "Version"),
                .Architecture = GetDetail(Item, "Architecture")
            }
        End Function

        ''' <summary>
        ''' Guesses the provisioned package an added package became
        ''' </summary>
        Public Shared Sub Guess(Candidate As AppxRevertCandidate, ProvisionedFullNames As List(Of String))
            Candidate.Candidates.Clear()
            Candidate.Suggestion = Nothing
            Candidate.IsConclusive = False
            Candidate.FullName = Nothing
            Dim identity As AppxManifestInfo = Candidate.Identity
            If identity Is Nothing OrElse String.IsNullOrEmpty(identity.Name) Then Exit Sub

            Dim named As List(Of String) = ProvisionedFullNames.Where(Function(fullName) String.Equals(GetNamePart(fullName, 0), identity.Name, StringComparison.OrdinalIgnoreCase)).ToList()
            Candidate.Candidates.AddRange(named)
            If named.Count = 0 Then Exit Sub

            ' Bundles are provisioned with the version and architecture of their main package, which can differ from those of the bundle
            Dim versions As New List(Of String) From {identity.Version, identity.MainPackageVersion}
            Dim architectures As New List(Of String) From {identity.Architecture, identity.MainPackageArchitecture}
            Dim narrowed As List(Of String) = named
            If narrowed.Count > 1 Then narrowed = NarrowDown(narrowed, 1, versions)
            If narrowed.Count > 1 Then narrowed = NarrowDown(narrowed, 2, architectures)

            Candidate.Suggestion = narrowed(0)
            If narrowed.Count = 1 Then
                Candidate.IsConclusive = True
                Candidate.FullName = narrowed(0)
            End If
        End Sub

        ''' <summary>
        ''' Keeps the full names whose part at the specified position is one of the values. Keeps them all when none is
        ''' </summary>
        Private Shared Function NarrowDown(FullNames As List(Of String), PartIndex As Integer, Values As List(Of String)) As List(Of String)
            Dim wanted As List(Of String) = Values.Where(Function(value) Not String.IsNullOrEmpty(value)).ToList()
            Dim matching As List(Of String) = FullNames.Where(Function(fullName) wanted.Any(Function(value) String.Equals(GetNamePart(fullName, PartIndex), value, StringComparison.OrdinalIgnoreCase))).ToList()
            Return If(matching.Count > 0, matching, FullNames)
        End Function

        ''' <summary>
        ''' Gets a part of a full package name (Name_Version_Architecture_ResourceId_PublisherId). Names cannot contain underscores
        ''' </summary>
        Public Shared Function GetNamePart(FullName As String, PartIndex As Integer) As String
            Dim parts As String() = FullName.Split("_"c)
            If PartIndex < parts.Length Then Return parts(PartIndex)
            Return ""
        End Function

        Private Shared Function GetDetail(Item As ChangeItem, Key As String) As String
            If Item.Details Is Nothing Then Return ""
            Dim detail As ChangeValue = Item.Details.FirstOrDefault(Function(itemDetail) String.Equals(itemDetail.Key, Key, StringComparison.OrdinalIgnoreCase))
            If detail Is Nothing OrElse detail.Value Is Nothing Then Return ""
            Return detail.Value
        End Function

    End Class

End Namespace
