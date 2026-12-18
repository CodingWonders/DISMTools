Imports System.IO
Imports DISMTools.Elements.Contemporaneus.ImageOperations

Namespace Utilities.ReportingUtilities

    ''' <summary>
    ''' Why a change cannot be reverted. Each value has a text in the ChangeRevert section of the language files (Reason.Name)
    ''' </summary>
    Public Enum ChangeRevertBlocker As Integer
        ''' <summary>
        ''' The change can be reverted
        ''' </summary>
        None = 0
        ''' <summary>
        ''' The task has no opposite task, or the opposite task cannot be built from what was recorded
        ''' </summary>
        Unsupported
        ''' <summary>
        ''' No item of the task finished successfully, so there is nothing to undo
        ''' </summary>
        NothingToRevert
        ''' <summary>
        ''' The features were disabled and their payload was removed, so enabling them again needs a source
        ''' </summary>
        PayloadRemoved
        ''' <summary>
        ''' The packages were removed by name, so the files needed to add them again are not known
        ''' </summary>
        RemovedByName
        ''' <summary>
        ''' The package files that were removed no longer exist, so they cannot be added again
        ''' </summary>
        FilesMissing
        ''' <summary>
        ''' The names of the packages that were added were not recorded (as happens with MSU files)
        ''' </summary>
        NoPackageNames
        ''' <summary>
        ''' The AppX packages that were added are no longer provisioned in the image
        ''' </summary>
        AppxNotFound
        ''' <summary>
        ''' The image had no keyboard layered driver before, and DISM cannot remove one
        ''' </summary>
        NoPreviousDriver
        ''' <summary>
        ''' The edition of the image was changed after the change, which replaces packages, features and capabilities
        ''' </summary>
        EditionChanged
        ''' <summary>
        ''' The component store was cleaned up after the change in a way that makes packages permanent
        ''' </summary>
        ComponentsCleaned
        ''' <summary>
        ''' The image was unmounted without saving changes (or saving them to another index) after the change
        ''' </summary>
        Discarded
        ''' <summary>
        ''' A later change already reverted this change
        ''' </summary>
        AlreadyReverted
        ''' <summary>
        ''' The services were deleted and their backup is gone, they were restored from a backup (they cannot be deleted again), or their previous settings were not recorded
        ''' </summary>
        ServicesNotRevertible
    End Enum

    ''' <summary>
    ''' What reverting a change involves: the steps that undo it, the items it undoes and keeps, the reason it cannot be
    ''' reverted, and the later changes that would have to be reverted first
    ''' </summary>
    Public Class ChangeRevertPlan

        ''' <summary>
        ''' The change to revert
        ''' </summary>
        Public Property Change As ChangeHistoryEntry

        ''' <summary>
        ''' Why the change cannot be reverted. None when it can
        ''' </summary>
        Public Property Blocker As ChangeRevertBlocker = ChangeRevertBlocker.None

        ''' <summary>
        ''' The later changes that touched the same items, and must be reverted before this one. Reverting the change is not safe while this has entries
        ''' </summary>
        Public Property Dependents As New List(Of ChangeHistoryEntry)

        ''' <summary>
        ''' The steps that undo the change, in order
        ''' </summary>
        Public Property Steps As New List(Of ImageOperationStep)

        ''' <summary>
        ''' The items the steps undo
        ''' </summary>
        Public Property RevertedItems As New List(Of String)

        ''' <summary>
        ''' The items that succeeded but cannot be undone, and will stay as they are
        ''' </summary>
        Public Property KeptItems As New List(Of String)

        ''' <summary>
        ''' Whether the change can be reverted on its own
        ''' </summary>
        Public ReadOnly Property CanRevert As Boolean
            Get
                Return Blocker = ChangeRevertBlocker.None AndAlso Dependents.Count = 0 AndAlso Steps.Count > 0
            End Get
        End Property

    End Class

    ''' <summary>
    ''' Works out whether changes in the change history can be reverted, and creates the steps that revert them
    ''' </summary>
    ''' <remarks>
    ''' A change is reverted by running the opposite task on the items that succeeded: enabled features are disabled, added
    ''' packages, capabilities and AppX packages are removed, and so on. A change can only be reverted when:
    ''' <list type="bullet">
    ''' <item>its task has an opposite task that can be built from what was recorded,</item>
    ''' <item>nothing done afterwards made it permanent (an edition change, a component store cleanup that resets the base, or discarding the changes), and</item>
    ''' <item>no later change touched the same items. Such changes depend on it, and must be reverted first (or together with it)</item>
    ''' </list>
    ''' </remarks>
    Public NotInheritable Class ChangeReverter

        Private Sub New()
        End Sub

        ''' <summary>
        ''' The groups of tasks whose items can depend on each other
        ''' </summary>
        Private Enum ItemDomain
            None
            Features
            Packages
            Capabilities
            Appx
            KeyboardDriver
            Services
        End Enum

        ''' <summary>
        ''' Determines whether a change is of a kind that can be reverted and has items to revert, without looking at the rest of the history or the image.
        ''' Used to enable the revert button quickly; Plan has the final say
        ''' </summary>
        Public Shared Function IsRevertibleKind(Change As ChangeHistoryEntry) As Boolean
            If Change Is Nothing OrElse Change.Record Is Nothing Then Return False
            If IsServiceChange(Change) Then Return GetPreviousServiceSettings(Change.Items.Where(Function(item) item.Succeeded), New List(Of String), False).Count > 0
            Select Case Change.OperationNumber
                Case 26, 30, 31, 37, 64
                    Return Change.Items.Any(Function(item) item.Succeeded)
                Case 27
                    Return CInt(Val(Change.GetOptionValue(RemovePackagesIO.OptionRemovalMode, "0"))) = RemovePackagesIO.RemovalModeFiles AndAlso
                           Change.Items.Any(Function(item) item.Succeeded)
                Case 60
                    Return Change.Status = ImageOperationStatus.Succeeded
            End Select
            Return False
        End Function

        ''' <summary>
        ''' Plans the revert of the selected changes
        ''' </summary>
        ''' <param name="SelectedChanges">The changes to revert</param>
        ''' <param name="History">Every change of the image of the selected changes</param>
        ''' <param name="ResolveAppxFullName">
        ''' Gets the full name of the provisioned AppX package that an item of an AppX package addition became (see AppxRevertMatcher),
        ''' or Nothing to keep it. Needed to revert the addition of AppX packages. Can be Nothing
        ''' </param>
        ''' <returns>A plan per selected change, newest change first (the order they must be reverted in)</returns>
        ''' <remarks>Later changes that are also selected do not count as dependents, as they are reverted first</remarks>
        Public Shared Function Plan(SelectedChanges As IEnumerable(Of ChangeHistoryEntry), History As IEnumerable(Of ChangeHistoryEntry),
                                    Optional ResolveAppxFullName As Func(Of ChangeHistoryEntry, ChangeItem, String) = Nothing) As List(Of ChangeRevertPlan)
            Dim selected As List(Of ChangeHistoryEntry) = SelectedChanges.Where(Function(change) change IsNot Nothing).OrderByDescending(Function(change) change.Ended).ToList()
            Dim selectedFiles As New HashSet(Of String)(selected.Select(Function(change) change.FilePath), StringComparer.OrdinalIgnoreCase)
            Dim allChanges As List(Of ChangeHistoryEntry) = History.Where(Function(change) change IsNot Nothing).OrderBy(Function(change) change.Ended).ToList()

            Dim plans As New List(Of ChangeRevertPlan)
            For Each change As ChangeHistoryEntry In selected
                Dim thisChange As ChangeHistoryEntry = change
                Dim laterChanges As List(Of ChangeHistoryEntry) = allChanges.Where(Function(other) other.Ended > thisChange.Ended AndAlso
                                                                                                  Not String.Equals(other.FilePath, thisChange.FilePath, StringComparison.OrdinalIgnoreCase)).ToList()
                plans.Add(PlanChange(thisChange, laterChanges, selectedFiles, ResolveAppxFullName))
            Next
            Return plans
        End Function

        Private Shared Function PlanChange(Change As ChangeHistoryEntry, LaterChanges As List(Of ChangeHistoryEntry), SelectedFiles As HashSet(Of String),
                                           ResolveAppxFullName As Func(Of ChangeHistoryEntry, ChangeItem, String)) As ChangeRevertPlan
            Dim revertPlan As New ChangeRevertPlan() With {.Change = Change}

            ' Something done afterwards may have made the change permanent, or thrown it away
            Dim blocker As ChangeRevertBlocker = GetLaterBlocker(Change, LaterChanges)
            If blocker <> ChangeRevertBlocker.None Then
                revertPlan.Blocker = blocker
                Return revertPlan
            End If

            revertPlan.Blocker = BuildSteps(Change, revertPlan, ResolveAppxFullName)
            If revertPlan.Blocker <> ChangeRevertBlocker.None Then Return revertPlan

            ' Later changes that touched the same items depend on this change
            Dim domain As ItemDomain = GetDomain(Change)
            Dim keys As HashSet(Of String) = GetSucceededKeys(Change)
            For Each laterChange As ChangeHistoryEntry In LaterChanges
                If GetDomain(laterChange) <> domain Then Continue For
                If Not GetSucceededKeys(laterChange).Overlaps(keys) Then Continue For
                If String.Equals(laterChange.Record.Operation.Reverts, Path.GetFileName(Change.FilePath), StringComparison.OrdinalIgnoreCase) AndAlso
                   Not SelectedFiles.Contains(laterChange.FilePath) Then
                    ' Reverting it again would redo what the later change undid
                    revertPlan.Blocker = ChangeRevertBlocker.AlreadyReverted
                    revertPlan.Steps.Clear()
                    Return revertPlan
                End If
                If Not SelectedFiles.Contains(laterChange.FilePath) Then revertPlan.Dependents.Add(laterChange)
            Next
            Return revertPlan
        End Function

        ''' <summary>
        ''' Looks for later changes that make a change impossible to revert
        ''' </summary>
        Private Shared Function GetLaterBlocker(Change As ChangeHistoryEntry, LaterChanges As List(Of ChangeHistoryEntry)) As ChangeRevertBlocker
            Dim domain As ItemDomain = GetDomain(Change)
            ' Whether the change was saved to the image file. Once saved, unmounting without saving no longer throws it away
            Dim saved As Boolean = False
            For Each laterChange As ChangeHistoryEntry In LaterChanges
                Select Case laterChange.OperationNumber
                    Case 8
                        If laterChange.Status = ImageOperationStatus.Succeeded Then saved = True
                    Case 21
                        If saved OrElse laterChange.Status <> ImageOperationStatus.Succeeded Then Continue For
                        Dim discards As Boolean = CInt(Val(laterChange.GetOptionValue(UnmountImageIO.OptionUnmountOperation, "0"))) = UnmountImageIO.UnmountOperationDiscard
                        ' Saving to a new index leaves this index as it was
                        If discards OrElse IsTrue(laterChange.GetOptionValue(UnmountImageIO.OptionAppend, "False")) Then Return ChangeRevertBlocker.Discarded
                        saved = True
                    Case 71
                        If laterChange.Status = ImageOperationStatus.Succeeded AndAlso domain <> ItemDomain.KeyboardDriver Then Return ChangeRevertBlocker.EditionChanged
                    Case 32
                        If domain <> ItemDomain.Packages OrElse laterChange.Status <> ImageOperationStatus.Succeeded Then Continue For
                        Dim cleanupTask As Integer = CInt(Val(laterChange.GetOptionValue(CleanupImageIO.OptionCleanupTask, "-1")))
                        Dim resetsBase As Boolean = IsTrue(laterChange.GetOptionValue(CleanupImageIO.OptionResetBase, "False"))
                        If cleanupTask = CleanupImageIO.TaskServicePackCleanup OrElse (cleanupTask = CleanupImageIO.TaskComponentCleanup AndAlso resetsBase) Then
                            Return ChangeRevertBlocker.ComponentsCleaned
                        End If
                End Select
            Next
            Return ChangeRevertBlocker.None
        End Function

        ''' <summary>
        ''' Creates the steps that revert a change
        ''' </summary>
        ''' <returns>Why the change cannot be reverted, or None when the steps were created</returns>
        Private Shared Function BuildSteps(Change As ChangeHistoryEntry, RevertPlan As ChangeRevertPlan, ResolveAppxFullName As Func(Of ChangeHistoryEntry, ChangeItem, String)) As ChangeRevertBlocker
            If IsServiceChange(Change) Then Return BuildServiceSteps(Change, RevertPlan)
            Dim succeededItems As List(Of ChangeItem) = Change.Items.Where(Function(item) item.Succeeded).ToList()
            Dim revertStep As ImageOperationStep = Nothing

            Select Case Change.OperationNumber
                Case 30
                    ' Enabled features are disabled, keeping their payload
                    If succeededItems.Count = 0 Then Return ChangeRevertBlocker.NothingToRevert
                    Dim featureNames As List(Of String) = succeededItems.Select(Function(item) item.Name).ToList()
                    revertStep = New ImageOperationStep(31, New Dictionary(Of String, Object) From {
                                                            {DisableFeaturesIO.OptionFeatureNames, featureNames},
                                                            {DisableFeaturesIO.OptionUseParentPackage, False},
                                                            {DisableFeaturesIO.OptionParentPackageName, ""},
                                                            {DisableFeaturesIO.OptionRemovePayload, False}
                                                        }, False)
                    RevertPlan.RevertedItems.AddRange(featureNames)

                Case 31
                    ' Disabled features are enabled again, unless their payload is gone
                    If succeededItems.Count = 0 Then Return ChangeRevertBlocker.NothingToRevert
                    If IsTrue(Change.GetOptionValue(DisableFeaturesIO.OptionRemovePayload, "False")) Then Return ChangeRevertBlocker.PayloadRemoved
                    Dim featureNames As List(Of String) = succeededItems.Select(Function(item) item.Name).ToList()
                    revertStep = New ImageOperationStep(30, New Dictionary(Of String, Object) From {
                                                            {EnableFeaturesIO.OptionFeatureNames, featureNames},
                                                            {EnableFeaturesIO.OptionUseParentPackage, False},
                                                            {EnableFeaturesIO.OptionParentPackageName, ""},
                                                            {EnableFeaturesIO.OptionUseSource, False},
                                                            {EnableFeaturesIO.OptionSource, ""},
                                                            {EnableFeaturesIO.OptionOnlyUseSourceWhenNeeded, False},
                                                            {EnableFeaturesIO.OptionFeaturesRequiringSource, New List(Of String)},
                                                            {EnableFeaturesIO.OptionEnableAllParents, False},
                                                            {EnableFeaturesIO.OptionContactWindowsUpdate, False},
                                                            {EnableFeaturesIO.OptionCommit, False}
                                                        }, False)
                    RevertPlan.RevertedItems.AddRange(featureNames)

                Case 26
                    ' Added packages are removed by the name recorded when they were checked. MSU files have no recorded name
                    If succeededItems.Count = 0 Then Return ChangeRevertBlocker.NothingToRevert
                    Dim packageNames As New List(Of String)
                    For Each item As ChangeItem In succeededItems
                        Dim packageName As String = GetDetail(item, "PackageName")
                        If String.IsNullOrEmpty(packageName) Then
                            RevertPlan.KeptItems.Add(item.Name)
                        Else
                            packageNames.Add(packageName)
                            RevertPlan.RevertedItems.Add(packageName)
                        End If
                    Next
                    If packageNames.Count = 0 Then Return ChangeRevertBlocker.NoPackageNames
                    revertStep = New ImageOperationStep(27, New Dictionary(Of String, Object) From {
                                                            {RemovePackagesIO.OptionRemovalMode, RemovePackagesIO.RemovalModeNames},
                                                            {RemovePackagesIO.OptionPackageNames, packageNames},
                                                            {RemovePackagesIO.OptionPackageFiles, New List(Of String)}
                                                        }, False)

                Case 27
                    ' Packages removed by file are added again from the same files, if they still exist
                    If succeededItems.Count = 0 Then Return ChangeRevertBlocker.NothingToRevert
                    If CInt(Val(Change.GetOptionValue(RemovePackagesIO.OptionRemovalMode, "0"))) <> RemovePackagesIO.RemovalModeFiles Then Return ChangeRevertBlocker.RemovedByName
                    Dim packageFiles As New List(Of String)
                    For Each item As ChangeItem In succeededItems
                        If File.Exists(item.Name) Then
                            packageFiles.Add(item.Name)
                            RevertPlan.RevertedItems.Add(item.Name)
                        Else
                            RevertPlan.KeptItems.Add(item.Name)
                        End If
                    Next
                    If packageFiles.Count = 0 Then Return ChangeRevertBlocker.FilesMissing
                    revertStep = New ImageOperationStep(26, New Dictionary(Of String, Object) From {
                                                            {AddPackagesIO.OptionSource, Path.GetDirectoryName(packageFiles(0))},
                                                            {AddPackagesIO.OptionAdditionMode, AddPackagesIO.AdditionModeSelective},
                                                            {AddPackagesIO.OptionPackages, packageFiles},
                                                            {AddPackagesIO.OptionIgnoreApplicabilityChecks, False},
                                                            {AddPackagesIO.OptionPreventIfPendingOnline, False},
                                                            {AddPackagesIO.OptionCommit, False}
                                                        }, False)

                Case 37
                    ' Added AppX packages are removed by the full name of the provisioned package they became (AppX package removals cannot be reverted)
                    If succeededItems.Count = 0 Then Return ChangeRevertBlocker.NothingToRevert
                    Dim fullNames As New List(Of String)
                    Dim displayNames As New List(Of String)
                    For Each item As ChangeItem In succeededItems
                        Dim packageName As String = GetDetail(item, "PackageName")
                        Dim fullName As String = Nothing
                        If ResolveAppxFullName IsNot Nothing Then fullName = ResolveAppxFullName.Invoke(Change, item)
                        If String.IsNullOrEmpty(fullName) Then
                            RevertPlan.KeptItems.Add(If(String.IsNullOrEmpty(packageName), item.Name, packageName))
                        Else
                            fullNames.Add(fullName)
                            Dim displayName As String = If(String.IsNullOrEmpty(packageName), AppxRevertMatcher.GetNamePart(fullName, 0), packageName)
                            displayNames.Add(displayName)
                            RevertPlan.RevertedItems.Add(displayName)
                        End If
                    Next
                    If fullNames.Count = 0 Then Return ChangeRevertBlocker.AppxNotFound
                    revertStep = New ImageOperationStep(38, New Dictionary(Of String, Object) From {
                                                            {RemoveProvisionedAppxPackagesIO.OptionPackageNames, fullNames},
                                                            {RemoveProvisionedAppxPackagesIO.OptionDisplayNames, displayNames}
                                                        }, False)

                Case 64
                    ' Added capabilities are removed
                    If succeededItems.Count = 0 Then Return ChangeRevertBlocker.NothingToRevert
                    Dim capabilityIds As List(Of String) = succeededItems.Select(Function(item) item.Name).ToList()
                    revertStep = New ImageOperationStep(68, New Dictionary(Of String, Object) From {
                                                            {RemoveCapabilitiesIO.OptionCapabilityIds, capabilityIds}
                                                        }, False)
                    RevertPlan.RevertedItems.AddRange(capabilityIds)

                Case 60
                    ' The previous keyboard layered driver is set again. DISM cannot go back to having none
                    If Change.Status <> ImageOperationStatus.Succeeded Then Return ChangeRevertBlocker.NothingToRevert
                    Dim previousDriver As Integer = CInt(Val(Change.GetOptionValue(SetKeyboardLayeredDriverIO.OptionCurrentDriverType, "0")))
                    Dim newDriver As Integer = CInt(Val(Change.GetOptionValue(SetKeyboardLayeredDriverIO.OptionNewDriverType, "0")))
                    If previousDriver <= 0 Then Return ChangeRevertBlocker.NoPreviousDriver
                    revertStep = New ImageOperationStep(60, New Dictionary(Of String, Object) From {
                                                            {SetKeyboardLayeredDriverIO.OptionCurrentDriverType, newDriver},
                                                            {SetKeyboardLayeredDriverIO.OptionNewDriverType, previousDriver}
                                                        }, False)

                Case Else
                    Return ChangeRevertBlocker.Unsupported
            End Select

            ' Mark the step, so the change it records says what it reverted
            revertStep.RevertsChange = Path.GetFileName(Change.FilePath)
            RevertPlan.Steps.Add(revertStep)
            Return ChangeRevertBlocker.None
        End Function

        ''' <summary>
        ''' Determines whether a change changed services: saved from the service management window, or made by SetServiceSettingsIO (as when reverting service changes)
        ''' </summary>
        Public Shared Function IsServiceChange(Change As ChangeHistoryEntry) As Boolean
            If Change Is Nothing OrElse Change.Record Is Nothing Then Return False
            Return String.Equals(Change.OperationName, ServiceChangeRecorder.OperationName, StringComparison.OrdinalIgnoreCase) OrElse Change.OperationNumber = 980
        End Function

        ''' <summary>
        ''' Creates the step that reverts a service change: every service that changed gets the settings it had before
        ''' </summary>
        ''' <returns>Why the change cannot be reverted, or None when the step was created</returns>
        Private Shared Function BuildServiceSteps(Change As ChangeHistoryEntry, RevertPlan As ChangeRevertPlan) As ChangeRevertBlocker
            Dim succeededItems As List(Of ChangeItem) = Change.Items.Where(Function(item) item.Succeeded).ToList()
            If succeededItems.Count = 0 Then Return ChangeRevertBlocker.NothingToRevert
            Dim settings As List(Of ServiceSettingChange) = GetPreviousServiceSettings(succeededItems, RevertPlan.KeptItems)
            If settings.Count = 0 Then Return ChangeRevertBlocker.ServicesNotRevertible
            Dim revertStep As New ImageOperationStep(980, New Dictionary(Of String, Object) From {{SetServiceSettingsIO.OptionServices, settings}}, False)
            revertStep.RevertsChange = Path.GetFileName(Change.FilePath)
            RevertPlan.Steps.Add(revertStep)
            RevertPlan.RevertedItems.AddRange(settings.Select(Function(setting) setting.Name))
            Return ChangeRevertBlocker.None
        End Function

        ''' <summary>
        ''' Gets the settings the services of a service change had before it, from the Previous details of its items (see ServiceChangeRecorder.GetChangeDetails)
        ''' </summary>
        ''' <param name="Items">The items that succeeded</param>
        ''' <param name="KeptItems">
        ''' Gets the services that cannot be reverted: deleted services whose backup is gone (or was not recorded), restored services (they cannot
        ''' be deleted again), and services without previous settings
        ''' </param>
        ''' <param name="ReadBackups">Whether to read the backups of deleted services to check they have them. Otherwise, only their existence is checked</param>
        ''' <remarks>Deleted services are restored from the backup made before they were deleted, which has everything needed to create them again</remarks>
        Private Shared Function GetPreviousServiceSettings(Items As IEnumerable(Of ChangeItem), KeptItems As List(Of String), Optional ReadBackups As Boolean = True) As List(Of ServiceSettingChange)
            Dim settings As New List(Of ServiceSettingChange)
            Dim backupContents As New Dictionary(Of String, HashSet(Of String))(StringComparer.OrdinalIgnoreCase)
            For Each item As ChangeItem In Items
                Dim setting As ServiceSettingChange = Nothing
                If ServiceChangeRecorder.IsDeleted(item) Then
                    Dim backupFile As String = ServiceChangeRecorder.GetBackupFile(item)
                    If If(ReadBackups, BackupHasService(backupFile, item.Name, backupContents), Not String.IsNullOrEmpty(backupFile) AndAlso File.Exists(backupFile)) Then
                        setting = New ServiceSettingChange() With {.Name = item.Name, .RestoreFromBackup = backupFile}
                    End If
                ElseIf Not ServiceChangeRecorder.IsRestored(item) Then
                    setting = ServiceChangeRecorder.ReadSettings(item, True)
                End If
                If setting IsNot Nothing Then
                    settings.Add(setting)
                Else
                    KeptItems.Add(item.Name)
                End If
            Next
            Return settings
        End Function

        ''' <summary>
        ''' Determines whether a service backup still exists and has a service. Backups that were read are kept in Cache
        ''' </summary>
        Private Shared Function BackupHasService(BackupFile As String, ServiceName As String, Cache As Dictionary(Of String, HashSet(Of String))) As Boolean
            If String.IsNullOrEmpty(BackupFile) Then Return False
            Dim names As HashSet(Of String) = Nothing
            If Not Cache.TryGetValue(BackupFile, names) Then
                names = New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
                Try
                    If File.Exists(BackupFile) Then names.UnionWith(ServiceInformationBackup.GetServiceNames(BackupFile))
                Catch ex As Exception
                    DynaLog.LogMessage("Could not read service backup " & BackupFile & ". Error message: " & ex.Message)
                End Try
                Cache(BackupFile) = names
            End If
            Return names.Contains(ServiceName)
        End Function

        Private Shared Function GetDomain(Change As ChangeHistoryEntry) As ItemDomain
            If IsServiceChange(Change) Then Return ItemDomain.Services
            Select Case Change.OperationNumber
                Case 30, 31 : Return ItemDomain.Features
                Case 26, 27 : Return ItemDomain.Packages
                Case 64, 68 : Return ItemDomain.Capabilities
                Case 37, 38 : Return ItemDomain.Appx
                Case 60 : Return ItemDomain.KeyboardDriver
            End Select
            Return ItemDomain.None
        End Function

        ''' <summary>
        ''' Gets the keys of the items a change processed successfully, so changes to the same items can be found
        ''' </summary>
        ''' <remarks>Packages are compared by package name and AppX packages by their name without version, so additions and removals match</remarks>
        Private Shared Function GetSucceededKeys(Change As ChangeHistoryEntry) As HashSet(Of String)
            Dim keys As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            If GetDomain(Change) = ItemDomain.KeyboardDriver Then
                If Change.Status = ImageOperationStatus.Succeeded Then keys.Add("LayeredDriver")
                Return keys
            End If
            For Each item As ChangeItem In Change.Items.Where(Function(changeItem) changeItem.Succeeded)
                Select Case Change.OperationNumber
                    Case 26, 27
                        Dim packageName As String = GetDetail(item, "PackageName")
                        keys.Add(If(String.IsNullOrEmpty(packageName), item.Name, packageName))
                    Case 37
                        Dim packageName As String = GetDetail(item, "PackageName")
                        keys.Add(If(String.IsNullOrEmpty(packageName), item.Name, packageName))
                    Case 38
                        ' Full names start with the name of the package, followed by an underscore
                        Dim separator As Integer = item.Name.IndexOf("_"c)
                        keys.Add(If(separator > 0, item.Name.Substring(0, separator), item.Name))
                    Case Else
                        keys.Add(item.Name)
                End Select
            Next
            Return keys
        End Function

        Private Shared Function GetDetail(Item As ChangeItem, Key As String) As String
            If Item.Details Is Nothing Then Return ""
            Dim detail As ChangeValue = Item.Details.FirstOrDefault(Function(itemDetail) String.Equals(itemDetail.Key, Key, StringComparison.OrdinalIgnoreCase))
            If detail Is Nothing OrElse detail.Value Is Nothing Then Return ""
            Return detail.Value
        End Function

        Private Shared Function IsTrue(Value As String) As Boolean
            Return String.Equals(Value, "True", StringComparison.OrdinalIgnoreCase)
        End Function

    End Class

End Namespace
