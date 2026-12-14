Imports MySql.Data.MySqlClient

Public Class MainForm
    Dim connectionString = "Server=localhost; Database=db_restaurant; Uid=root; Pwd=;"
    Dim connection As New MySqlConnection(connectionString)

    Dim authenticator As New Authenticator(connection)

    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ClientSize = New Size(1080, 720)

        DbUtils.AttemptConnection(connection)
        Navigator.NavigateTo(New LoginPage(connection))
    End Sub
End Class
