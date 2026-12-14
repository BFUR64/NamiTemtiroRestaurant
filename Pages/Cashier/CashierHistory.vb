Imports System.Runtime.ExceptionServices
Imports MySql.Data.MySqlClient

Public Class CashierHistory
    Private dbCashier As DbCashier

    Public Sub New(connection As MySqlConnection)
        InitializeComponent()

        Me.dbCashier = New DbCashier(connection)

        DateTimePicker_History.Value = DateTime.Today

        LoadHistory()
    End Sub

    Private Sub LoadHistory()
        Try
            DataGridView_History.DataSource = dbCashier.GetOrderHistory(DateTimePicker_History.Value)
        Catch ex As Exception
            MessageExceptions.HandleNormalException("Database Error", ex)
        End Try
    End Sub

    Private Sub DateTimePicker_History_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker_History.ValueChanged
        LoadHistory()
    End Sub
End Class