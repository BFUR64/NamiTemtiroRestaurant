Imports System.Runtime.CompilerServices
Imports MySql.Data.MySqlClient

Public Class AdminPage
    Dim connection As MySqlConnection
    Dim dbAdmin As DbAdmin

    Public Sub New(connection As MySqlConnection)
        Me.connection = connection
        Me.dbAdmin = New DbAdmin(connection)

        InitializeComponent()

        NumericUpDown_BestSellingProducts_TopProducts.Value = 10

        Initialize_DVG_Inventory()
        Initialize_DVG_BestSellingProducts()
    End Sub

    Private Sub Initialize_DVG_Inventory()
        Dim categoriesTable = dbAdmin.GetCategoriesTable()
        Dim inventoryTable = dbAdmin.GetInventoryTable()

        DataGridView_Inventory.AutoGenerateColumns = False

        DataGridView_Inventory.Columns.Add(New DataGridViewTextBoxColumn With {
            .HeaderText = "Product Name",
            .DataPropertyName = "product_name"
        })

        DataGridView_Inventory.Columns.Add(New DataGridViewComboBoxColumn With {
            .HeaderText = "Category",
            .DataSource = categoriesTable,
            .DisplayMember = "category_name",
            .ValueMember = "category_id",
            .DataPropertyName = "fk_category_id",
            .DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
        })

        DataGridView_Inventory.Columns.Add(New DataGridViewTextBoxColumn With {
            .HeaderText = "Current Price",
            .DataPropertyName = "current_price"
        })

        DataGridView_Inventory.Columns.Add(New DataGridViewCheckBoxColumn With {
            .HeaderText = "Available",
            .DataPropertyName = "is_available"
        })

        DataGridView_Inventory.DataSource = inventoryTable
    End Sub

    Private Sub Initialize_DVG_BestSellingProducts()
        Dim bestSellingProductsTable = dbAdmin.GetBestSellingProducts(DateTimePicker_BestSellingProducts_Range.Value, Integer.Parse(NumericUpDown_BestSellingProducts_TopProducts.Value))

        DataGridView_BestSellingProducts.DataSource = bestSellingProductsTable
    End Sub

    Private Sub Button_Logout_Click(sender As Object, e As EventArgs) Handles Button_Logout.Click
        Dim result = MessageBox.Show("Are you sure you want to logout?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            NavigateTo(New LoginPage(connection))
            MessageBox.Show("Thank you for using the system. You have been logged out.", "Logout Successful", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub NumericUpDown_BestSellingProducts_TopProducts_ValueChanged(sender As Object, e As EventArgs) Handles NumericUpDown_BestSellingProducts_TopProducts.ValueChanged
        Initialize_DVG_BestSellingProducts()
    End Sub

    Private Sub DateTimePicker_BestSellingProducts_Range_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker_BestSellingProducts_Range.ValueChanged
        Initialize_DVG_BestSellingProducts()
    End Sub

    Private Sub Button_MonthlySales_Click(sender As Object, e As EventArgs) Handles Button_MonthlySales.Click
        Dim adminMonthlySales As New AdminSales(connection, dbAdmin)
        adminMonthlySales.Show()
    End Sub
End Class
