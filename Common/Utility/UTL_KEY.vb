Public Class UTL_KEY
    Private D_KEY As Collection

    Public Sub New()

        Me.D_KEY = New Collection

    End Sub

    Public Sub ADD(item As System.Windows.Forms.Control)
        If Me.D_KEY.Contains(item.Name) Then
            Me.D_KEY.Remove(item.Name)
        End If
        Me.D_KEY.Add(item.Text, item.Name)

    End Sub
    Public Function isChange(item As System.Windows.Forms.Control) As Boolean

        If Not Me.D_KEY.Contains(item.Name) Then
            Me.ADD(item)
            Return True
        End If

        Return Not Me.D_KEY(item.Name).Equals(item.Text)

    End Function
    Public Function REF(item As System.Windows.Forms.Control) As Object
        If Me.D_KEY.Contains(item.Name) Then
            Return D_KEY(item.Name)
        Else
            Return Nothing
        End If
    End Function

    Public Sub CLR()

        D_KEY.Clear()
    End Sub

End Class
