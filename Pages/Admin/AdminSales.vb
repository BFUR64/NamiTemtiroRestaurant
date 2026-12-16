Imports MySql.Data.MySqlClient

Public Class AdminSales
    Dim connection As MySqlConnection
    Dim dbAdmin As DbAdmin

    Public Sub New(connection As MySqlConnection, dbAdmin As DbAdmin)
        InitializeComponent()

        Me.connection = connection
        Me.dbAdmin = dbAdmin

        Initialize_DGV_Monthly()
        Initialize_DGV_Yearly()
    End Sub

    Private Sub Initialize_DGV_Monthly()
        Dim monthlySalesDataTable = dbAdmin.GetSalesTable(DateTimePicker_MonthlySales.Value, False)

        DataGridView_MonthlySales.DataSource = monthlySalesDataTable
    End Sub

    Private Sub Initialize_DGV_Yearly()
        Dim yearlySalesTable = dbAdmin.GetSalesTable(DateTimePicker_YearlySales.Value, True)

        DataGridView_YearlySales.DataSource = yearlySalesTable
    End Sub

    Private Sub DateTimePicker_MonthlySales_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker_MonthlySales.ValueChanged
        Initialize_DGV_Monthly()
    End Sub

    Private Sub DateTimePicker_YearlySales_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker_YearlySales.ValueChanged
        Initialize_DGV_Yearly()
    End Sub
End Class