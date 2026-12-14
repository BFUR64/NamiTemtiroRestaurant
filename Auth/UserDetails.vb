Public Class UserDetails
    Public Property Username As String
    Public Property IsSuccess As Boolean
    Public Property IsAdmin As Boolean

    Public Sub New(username As String, success As Boolean, Optional isAdmin As Boolean = False)
        Me.Username = username
        Me.IsSuccess = success
        Me.IsAdmin = isAdmin
    End Sub
End Class
