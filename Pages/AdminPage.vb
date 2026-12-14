Imports MySql.Data.MySqlClient

Public Class AdminPage
    Dim connection As MySqlConnection

    Public Sub New(connection As MySqlConnection)
        InitializeComponent()

        Me.connection = connection
    End Sub

    Private Sub Button_Logout_Click(sender As Object, e As EventArgs) Handles Button_Logout.Click
        Dim result = MessageBox.Show("Are you sure you want to logout?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            Navigator.NavigateTo(New LoginPage(connection))

            MessageBox.Show("Thank you for using the system. You have been logged out.", "Logout Successful", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub
End Class
