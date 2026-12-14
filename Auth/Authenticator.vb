Imports MySql.Data.MySqlClient
Imports BCrypt.Net.BCrypt

Class Authenticator
    Dim connection As MySqlConnection

    Public Sub New(connection As MySqlConnection)
        Me.connection = connection
    End Sub

    Public Function CheckCredentials(username As String, password As String) As UserDetails
        DbUtils.AttemptConnection(connection)

        Dim queryString = "SELECT * FROM users WHERE username = @username"
        Dim command As New MySqlCommand(queryString, connection)
        command.Parameters.AddWithValue("@username", username.ToLower())

        Dim reader = command.ExecuteReader()

        Try
            If reader.Read() Then
                Dim passwordHash = reader("password_hash").ToString()
                Dim isAdmin = reader("is_admin").ToString()

                Dim success = Verify(password, passwordHash)

                Return New UserDetails(success, isAdmin)

                reader.Close()
            End If
        Catch ex As Exception
            HandleFatalException("A fatal error occurred", ex)
        End Try

        Return New UserDetails(False)
    End Function
End Class
