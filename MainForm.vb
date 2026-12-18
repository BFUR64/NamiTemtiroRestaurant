Imports IniParser
Imports MySql.Data.MySqlClient

Public Class MainForm
    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ClientSize = New Size(1080, 720)

        Dim ip = GetServerIP()

        Dim connectionString = "Server=" & ip & "; Database=db_restaurant; Uid=root; Pwd=;"

        Dim connection As New MySqlConnection(connectionString)

        AttemptConnection(connection)
        NavigateTo(New LoginPage(connection))
    End Sub

    Private Function GetServerIP() As String
        Try
            Dim parser = New FileIniDataParser()

            Dim data = parser.ReadFile("config.ini")

            Dim keyCol = data("Database")

            Dim ip = keyCol("IP")

            If ip = "" Then
                Return "localhost"
            End If

            Return ip
        Catch ex As Exception
            HandleNormalException("Error occurred getting IP. Defaulting...", ex)
            Return "localhost"
        End Try
    End Function
End Class
