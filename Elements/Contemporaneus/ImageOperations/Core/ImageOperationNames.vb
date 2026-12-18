Imports System.Text

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Maps image operations to names that people can read, in the language of the program
    ''' </summary>
    ''' <remarks>
    ''' Names are stored in the language files, in the [ImageOperations.Names] section, with the class name of the operation as
    ''' the key (for example, MountImageIO=Mount image). When you create an image operation, add its name to every language file.
    ''' Change records store the class name, so names follow the language the program runs in, not the one the change was
    ''' recorded in. Operations that have no name (for example, from a newer version of the program) get a name made from
    ''' their class name.
    ''' </remarks>
    Public Module ImageOperationNames

        ''' <summary>
        ''' The section of the language files that holds the names of image operations
        ''' </summary>
        Public Const SectionName As String = "ImageOperations.Names"

        ''' <summary>
        ''' The key of the name used for operations that have no name of their own. It receives the class name or operation number as {0}
        ''' </summary>
        Public Const UnknownOperationKey As String = "Unknown.Operation"

        ''' <summary>
        ''' Gets the name of an image operation from its class name
        ''' </summary>
        ''' <param name="ClassName">The class name of the operation (for example, MountImageIO)</param>
        ''' <returns>The name of the operation in the language of the program</returns>
        Public Function GetDisplayName(ClassName As String) As String
            Return GetDisplayName(ClassName, -1)
        End Function

        ''' <summary>
        ''' Gets the name of an image operation from its operation number
        ''' </summary>
        ''' <param name="OperationNumber">The operation number (see ImageOperationRegistry)</param>
        ''' <returns>The name of the operation in the language of the program</returns>
        Public Function GetDisplayName(OperationNumber As Integer) As String
            Return GetDisplayName(Nothing, OperationNumber)
        End Function

        ''' <summary>
        ''' Gets the name of an image operation from its class name or, when the class name has no name, from its operation number
        ''' </summary>
        ''' <param name="ClassName">The class name of the operation. Can be empty</param>
        ''' <param name="OperationNumber">The operation number. -1 when it is not known</param>
        ''' <returns>The name of the operation in the language of the program</returns>
        Public Function GetDisplayName(ClassName As String, OperationNumber As Integer) As String
            Dim localizedName As String = Nothing
            If TryGetLocalizedName(ClassName, localizedName) Then Return localizedName

            ' The class may have been renamed since the change was recorded: try the class registered with the operation number
            Dim registeredClassName As String = GetRegisteredClassName(OperationNumber)
            If registeredClassName <> "" AndAlso TryGetLocalizedName(registeredClassName, localizedName) Then Return localizedName

            Dim fallbackName As String = If(Not String.IsNullOrEmpty(ClassName), ClassName, registeredClassName)
            If fallbackName = "" AndAlso OperationNumber >= 0 Then fallbackName = OperationNumber.ToString()
            Try
                If LocalizationService.HasItem(SectionName, UnknownOperationKey) Then
                    Return LocalizationService.ForSection(SectionName).Format(UnknownOperationKey, Humanize(fallbackName))
                End If
            Catch ex As Exception
                DynaLog.LogMessage("Could not get the name of unknown operations. Error message: " & ex.Message)
            End Try
            Return Humanize(fallbackName)
        End Function

        ''' <summary>
        ''' Determines whether an operation class has a name in the language of the program
        ''' </summary>
        ''' <param name="ClassName">The class name of the operation</param>
        Public Function HasDisplayName(ClassName As String) As Boolean
            If String.IsNullOrEmpty(ClassName) Then Return False
            Return LocalizationService.HasItem(SectionName, ClassName)
        End Function

        Private Function TryGetLocalizedName(ClassName As String, ByRef LocalizedName As String) As Boolean
            LocalizedName = Nothing
            If String.IsNullOrEmpty(ClassName) Then Return False
            Try
                If Not LocalizationService.HasItem(SectionName, ClassName) Then Return False
                LocalizedName = LocalizationService.ForSection(SectionName)(ClassName)
                Return Not String.IsNullOrEmpty(LocalizedName)
            Catch ex As Exception
                DynaLog.LogMessage("Could not get the name of operation " & ClassName & ". Error message: " & ex.Message)
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Gets the class name of the operation registered with an operation number
        ''' </summary>
        ''' <returns>The class name, or an empty string when the number is not registered</returns>
        Public Function GetRegisteredClassName(OperationNumber As Integer) As String
            If OperationNumber < 0 OrElse Not ImageOperationRegistry.IsRegistered(OperationNumber) Then Return ""
            Try
                Dim operation As ImageOperation = ImageOperationRegistry.Create(OperationNumber)
                If operation Is Nothing Then Return ""
                Return operation.GetType().Name
            Catch ex As Exception
                Return ""
            End Try
        End Function

        ''' <summary>
        ''' Makes a name from a class name, for operations that have no name: AddPackagesIO becomes "Add packages"
        ''' </summary>
        Public Function Humanize(ClassName As String) As String
            If String.IsNullOrEmpty(ClassName) Then Return ""
            Dim baseName As String = ClassName
            If baseName.Length > 2 AndAlso baseName.EndsWith("IO", StringComparison.Ordinal) Then baseName = baseName.Substring(0, baseName.Length - 2)
            ' Split the name into words: a word starts at an upper-case letter that follows a lower-case letter, or that
            ' ends a run of upper-case letters (the "O" of "OSUninstall" starts "Uninstall" after "OS")
            Dim words As New List(Of String)
            Dim currentWord As New StringBuilder()
            For idx As Integer = 0 To baseName.Length - 1
                Dim character As Char = baseName(idx)
                Dim startsWord As Boolean = idx > 0 AndAlso Char.IsUpper(character) AndAlso
                                            (Char.IsLower(baseName(idx - 1)) OrElse (idx + 1 < baseName.Length AndAlso Char.IsLower(baseName(idx + 1))))
                If startsWord AndAlso currentWord.Length > 0 Then
                    words.Add(currentWord.ToString())
                    currentWord.Clear()
                End If
                currentWord.Append(character)
            Next
            If currentWord.Length > 0 Then words.Add(currentWord.ToString())
            ' Lower-case every word but the first, except acronyms (FFU, OS, SWM)
            For idx As Integer = 1 To words.Count - 1
                If words(idx).ToUpperInvariant() <> words(idx) Then words(idx) = words(idx).ToLowerInvariant()
            Next
            Return String.Join(" ", words.ToArray())
        End Function

    End Module

End Namespace
