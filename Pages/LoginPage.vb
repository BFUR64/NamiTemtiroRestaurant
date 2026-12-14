Imports MySql.Data.MySqlClient

Public Class LoginPage
    Dim connection As MySqlConnection

    Dim authenticator As Authenticator

    Public Sub New(connection As MySqlConnection)
        InitializeComponent()

        Me.connection = connection
        Me.authenticator = New Authenticator(connection)
    End Sub

    Private Sub Button_Login_Click(sender As Object, e As EventArgs)
        Attempt_Login()
    End Sub

    Private Sub Login_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox_Username.KeyDown, TextBox_Password.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            Attempt_Login()
        End If
    End Sub

    Private Sub Attempt_Login()
        Dim userResult = authenticator.CheckCredentials(TextBox_Username.Text, TextBox_Password.Text)

        If userResult.IsSuccess Then
            If userResult.IsAdmin Then
                MessageBox.Show($"Welcome back, {TextBox_Username.Text}!", "Login Successful: ADMIN", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Navigator.NavigateTo(New AdminPage(connection))
            Else
                MessageBox.Show($"Welcome back, {TextBox_Username.Text}!", "Login Successful: CASHIER", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Navigator.NavigateTo(New CashierDashboard(connection))
            End If

        Else
            MessageBox.Show("Username or password is incorrect, please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub
End Class
