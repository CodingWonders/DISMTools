Namespace Pages

    ''' <summary>Items of a page that are being dragged to the tree, where they can go and what dropping them does.</summary>
    Public NotInheritable Class ItemDrag

        Private ReadOnly m_effect As Func(Of String, Boolean, DragDropEffects)
        Private ReadOnly m_drop As Action(Of String, DragDropEffects)

        ''' <param name="effect">What happens on a page key (tree node name), with Ctrl held or not; None refuses it.</param>
        ''' <param name="drop">Does it.</param>
        Public Sub New(effect As Func(Of String, Boolean, DragDropEffects), drop As Action(Of String, DragDropEffects))
            m_effect = effect
            m_drop = drop
        End Sub

        Public Function EffectOn(key As String, ctrl As Boolean) As DragDropEffects
            Return m_effect(key, ctrl)
        End Function

        Public Sub Drop(key As String, effect As DragDropEffects)
            m_drop(key, effect)
        End Sub

    End Class

End Namespace
