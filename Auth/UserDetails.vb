Public Class UserDetails
    Public Property IsSuccess As Boolean
    Public Property IsAdmin As Boolean

    Public Sub New(success As Boolean, Optional isAdmin As Boolean = False)
        Me.IsSuccess = success
        Me.IsAdmin = isAdmin
    End Sub
End Class
