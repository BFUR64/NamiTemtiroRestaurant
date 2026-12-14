Imports System.ComponentModel
Imports Raffinert.FuzzySharp

Public Class CashierAddItem
    Dim orderItems As BindingList(Of OrderItem)

    Dim products As New List(Of Product)
    Dim sortedProducts As New List(Of Product)
    Dim productBinding As New BindingSource()

    Public Sub New(orderItems As BindingList(Of OrderItem), dbCashier As DbCashier)
        InitializeComponent()

        Me.orderItems = orderItems

        Initialize_Products(dbCashier)
        Initialize_DataGridView()
        Initialize_Combobox_Category(dbCashier)

        TextBox_Quantity.Text = "1"
    End Sub

    Private Sub Initialize_Products(dbCashier As DbCashier)
        Dim currentProducts = dbCashier.GetProducts()

        For Each product In currentProducts
            If Not product.IsAvailable Then
                Continue For
            End If

            products.Add(product)
        Next

        sortedProducts.AddRange(products)
        productBinding.DataSource = sortedProducts
    End Sub

    Private Sub Initialize_DataGridView()
        DataGridView_AddItem.AutoGenerateColumns = False

        DataGridView_AddItem.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "ProductName",
            .HeaderText = "Product Name",
            .DataPropertyName = "ProductName",
            .Width = 200
        })

        DataGridView_AddItem.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "CategoryName",
            .HeaderText = "Category",
            .DataPropertyName = "CategoryName"
        })

        DataGridView_AddItem.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "CurrentPrice",
            .HeaderText = "Current Price",
            .DataPropertyName = "CurrentPrice"
        })

        DataGridView_AddItem.DataSource = productBinding

        DataGridView_AddItem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DataGridView_AddItem.SelectionMode = DataGridViewSelectionMode.FullRowSelect
    End Sub

    Private Sub DataGridView_AddItem_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DataGridView_AddItem.CellFormatting
        If DataGridView_AddItem.Columns(e.ColumnIndex).Name = "CurrentPrice" Then
            If e.Value IsNot Nothing Then
                e.Value = "₱ " & Convert.ToDecimal(e.Value).ToString("F2")
                e.FormattingApplied = True
            End If
        End If
    End Sub

    Private Sub Initialize_Combobox_Category(dbCashier As DbCashier)
        Dim categoryNames As New List(Of String) From {
            "All Categories"
        }

        For Each category In dbCashier.GetCategories()
            categoryNames.Add(category.CategoryName)
        Next

        ComboBox_Category.DataSource = categoryNames
    End Sub

    Private Sub TextBox_Search_TextChanged(sender As Object, e As EventArgs) Handles TextBox_Search.TextChanged
        RefreshProducts()
    End Sub

    Private Sub ComboBox_Category_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox_Category.SelectedIndexChanged
        RefreshProducts()
    End Sub

    Private Sub RefreshProducts()
        sortedProducts.Clear()

        Dim query = TextBox_Search.Text.Trim()
        Dim selectedCategory = ComboBox_Category.SelectedItem.ToString()

        Dim productSortedByCategory As New List(Of Product)

        ' Category filtering
        For Each product In products
            If selectedCategory <> "All Categories" AndAlso product.CategoryName <> selectedCategory Then
                Continue For
            End If

            productSortedByCategory.Add(product)
        Next

        ' Search Filtering
        If Not String.IsNullOrWhiteSpace(query) Then
            Dim result = Process.ExtractSortedBy(
                query,
                productSortedByCategory,
                Function(p) p.ProductName,
                cutoff:=50
            )

            sortedProducts.AddRange(result.Select(Function(r) r.Value))
        Else
            sortedProducts.AddRange(productSortedByCategory)
        End If

        productBinding.ResetBindings(False)
    End Sub

    Private Sub TextBox_Search_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox_Search.KeyDown
        If e.KeyCode = Keys.Enter Then
            Checkout()
        End If
    End Sub

    Private Sub ComboBox_Category_KeyDown(sender As Object, e As KeyEventArgs) Handles ComboBox_Category.KeyDown
        If e.KeyCode = Keys.Enter Then
            Checkout()
        End If
    End Sub

    Private Sub TextBox_Quantity_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox_Quantity.KeyDown
        If e.KeyCode = Keys.Enter Then
            Checkout()
        End If
    End Sub

    Private Sub DataGridView_AddItem_KeyDown(sender As Object, e As KeyEventArgs) Handles DataGridView_AddItem.KeyDown
        If e.KeyCode = Keys.Enter Then
            Checkout()
        End If
    End Sub

    Private Sub Button_AddItem_Click(sender As Object, e As EventArgs) Handles Button_AddItem.Click
        Checkout()
    End Sub

    Private Sub Checkout()
        Dim selectedRow = DataGridView_AddItem.CurrentRow

        If selectedRow Is Nothing Then
            MessageBox.Show("Please select a product.")
            Return
        End If

        Dim selectedProduct = TryCast(selectedRow.DataBoundItem, Product)

        If selectedProduct Is Nothing Then
            Return
        End If

        Dim quantity As Integer

        If Not Integer.TryParse(TextBox_Quantity.Text, quantity) Then
            MessageBox.Show("Please enter a valid quantity.", "Invalid Quantity", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If quantity <= 0 Then
            MessageBox.Show("Please enter a quantity greater than 0.", "Invalid Quantity", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        orderItems.Add(New OrderItem With {
            .ProductID = selectedProduct.ProductId,
            .ProductName = selectedProduct.ProductName,
            .ProductPrice = selectedProduct.CurrentPrice,
            .Quantity = quantity
        })

        Me.Close()
    End Sub
End Class