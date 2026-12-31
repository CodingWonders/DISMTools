Imports SdsManager.Api.Models
Imports SdsManager.Controls
Imports SdsManager.Dialogs

Namespace Pages

    ' Load-then-edit flows several pages share: NTFS permissions, adding images, drivers,
    ' computers and transmissions, and dragging items. The dialogs
    ' themselves are in the Dialogs folder.
    Partial Public Class SdsPage

        ''' <summary>
        ''' Loads the permissions of a group folder or image file, shows them in the permission
        ''' editor (the WDS user filter) and saves them on OK.
        ''' </summary>
        Protected Async Function EditAclAsync(title As String, load As Func(Of Task(Of AclDto)), save As Func(Of AclDto, Task)) As Task
            Dim acl As AclDto = Await load()
            Using dialog As New AclEditorDialog(title, acl, save)
                If RunDialog(dialog) Then Notify(Loc("PermissionsSaved.Message"))
            End Using
        End Function

        ''' <summary>Runs the wizard that adds install images, with a group selected, then reloads the page.</summary>
        ''' <param name="localFile">The image file to start with, or Nothing.</param>
        Protected Async Function AddImagesAsync(groupName As String, Optional localFile As String = Nothing) As Task
            Dim job As Job = Nothing
            Using wizard As New ImageAddWizard(Api, groupName, localFile)
                If Not RunDialog(wizard) Then Return
                job = wizard.Job
            End Using
            If job IsNot Nothing Then
                If Not job.IsFinished Then
                    Notify(Loc("ImagesAreBeingAddedBackground.Message"))
                ElseIf job.Status = "Succeeded" Then
                    Notify(Loc("ImagesAdded.Message"))
                End If
            End If
            Await LoadAsync()
        End Function

        ''' <summary>Runs the wizard that adds a known computer, then reloads the page.</summary>
        Protected Async Function AddComputerAsync() As Task
            Using wizard As New ComputerAddWizard(Api)
                If Not RunDialog(wizard) Then Return
            End Using
            Notify(Loc("ComputerAdded.Message"))
            Await LoadAsync()
        End Function

        ''' <summary>Runs the wizard that adds driver packages, then reloads the page.</summary>
        ''' <param name="localFile">The ZIP file to start with, or Nothing.</param>
        Protected Async Function AddDriversAsync(localFile As String) As Task
            Dim job As Job = Nothing
            Dim groupCreated As Boolean = False
            Using wizard As New DriverAddWizard(Api, localFile)
                If Not RunDialog(wizard) Then Return
                job = wizard.Job
                groupCreated = wizard.CreatedGroup IsNot Nothing
            End Using
            If job IsNot Nothing Then
                If Not job.IsFinished Then
                    Notify(Loc("DriversAreBeingAddedBackground.Message"))
                ElseIf job.Status = "Succeeded" Then
                    Notify(Loc("FinishedAddingDrivers.Message"))
                End If
            End If
            ' The pages that open the wizard do not show the groups in the tree themselves.
            If groupCreated AndAlso Context.DriverGroupsChanged IsNot Nothing Then Context.DriverGroupsChanged.Invoke(Await Api.GetDriverGroupsAsync())
            Await LoadAsync()
        End Function

        ''' <summary>Runs the wizard that adds the drivers of a driver pack, then reloads the page.</summary>
        ''' <param name="localFile">The driver pack to start with, or Nothing.</param>
        Protected Async Function AddDriverPackAsync(localFile As String) As Task
            Dim jobs As List(Of Job) = Nothing
            Dim groupsCreated As Boolean = False
            Using wizard As New DriverPackWizard(Api, localFile)
                If Not RunDialog(wizard) Then Return
                jobs = wizard.Jobs
                groupsCreated = wizard.GroupsCreated
            End Using
            If jobs.Any(Function(j As Job) Not j.IsFinished) Then
                Notify(Loc("DriversAreBeingAddedBackground.Message"))
            ElseIf jobs.Count > 0 AndAlso jobs.All(Function(j As Job) j.Status = "Succeeded") Then
                Notify(Loc("FinishedAddingDrivers.Message"))
            End If
            If groupsCreated AndAlso Context.DriverGroupsChanged IsNot Nothing Then Context.DriverGroupsChanged.Invoke(Await Api.GetDriverGroupsAsync())
            Await LoadAsync()
        End Function

        ''' <summary>Creates a multicast transmission, then reloads the page.</summary>
        Protected Async Function NewTransmissionAsync() As Task
            Dim images As List(Of ImageDto) = Await Api.GetImagesAsync()
            If images.Count = 0 Then Throw New InvalidOperationException(Loc("TransmissionNeedsInstallImageAdd.Message"))
            Using dialog As New MulticastCreateDialog(Api, images)
                If Not RunDialog(dialog) Then Return
            End Using
            Notify(Loc("TransmissionCreated.Message"))
            Await LoadAsync()
        End Function

#Region "Dragging items to the tree"

        ''' <summary>Drags the selected items of a list; the tree asks <paramref name="drag"/> where they can be dropped.</summary>
        Protected Sub DragItems(grid As ItemGrid, drag As ItemDrag)
            Context.Dragged = drag
            Try
                grid.DoDragDrop(New DataObject("SdsManager.Items", "items"), DragDropEffects.Copy Or DragDropEffects.Move)
            Finally
                Context.Dragged = Nothing
            End Try
        End Sub

        ''' <summary>Drags driver packages to a driver group, which adds them to it.</summary>
        ''' <param name="exceptGroup">The group they are dragged from, or Nothing.</param>
        Protected Sub DragPackages(grid As ItemGrid, exceptGroup As String)
            Dim packages As List(Of DriverPackageDto) = grid.SelectedItems(Of DriverPackageDto)()
            DragItems(grid, New ItemDrag(
                Function(key As String, ctrl As Boolean)
                    Dim group As String = GroupOfKey(key, PageContext.DriverGroupKeyPrefix, exceptGroup)
                    ' Not one that has all of them already.
                    If group Is Nothing OrElse packages.All(Function(p As DriverPackageDto) p.Groups IsNot Nothing AndAlso p.Groups.Contains(group)) Then Return DragDropEffects.None
                    Return DragDropEffects.Copy
                End Function,
                Sub(key As String, effect As DragDropEffects) RunAction(Function() AddPackagesToGroupAsync(packages, key.Substring(PageContext.DriverGroupKeyPrefix.Length)))))
        End Sub

        Private Async Function AddPackagesToGroupAsync(packages As List(Of DriverPackageDto), group As String) As Task
            Await Api.AddDriverGroupPackagesAsync(group, packages.Select(Function(p As DriverPackageDto) p.Id))
            Notify(CountText(packages.Count, "Package.AddedTo", group))
            Await LoadAsync()
        End Function

        ''' <summary>The group of a page key, or Nothing when it is another kind of page or the excluded group.</summary>
        Protected Shared Function GroupOfKey(key As String, prefix As String, exceptGroup As String) As String
            If Not key.StartsWith(prefix, StringComparison.Ordinal) Then Return Nothing
            Dim group As String = key.Substring(prefix.Length)
            Return If(String.Equals(group, exceptGroup, StringComparison.OrdinalIgnoreCase), Nothing, group)
        End Function

#End Region

    End Class

End Namespace
