Imports MySql.Data.MySqlClient

Module DbUtils
    Public Sub AttemptConnection(connection As MySqlConnection)
        Try
            If connection.State = ConnectionState.Open Then
                connection.Close()
            End If

            connection.Open()
        Catch ex As Exception
            HandleFatalException("Connection attempt failed", ex)
        End Try
    End Sub
End Module
