Imports MySql.Data.MySqlClient

Public Class DbAdmin
    Dim connection As MySqlConnection

    Public Sub New(connection As MySqlConnection)
        Me.connection = connection
    End Sub

    Public Function GetInventoryTable() As DataTable
        AttemptConnection(connection)

        Dim query = "SELECT product_name, fk_category_id, current_price, is_available FROM products"

        Dim adapter As New MySqlDataAdapter(query, connection)

        Dim dataTable As New DataTable()

        Try
            adapter.Fill(dataTable)
        Catch ex As Exception
            HandleFatalException("Fatal error occurred when getting inventory table", ex)
        End Try

        adapter.Dispose()

        Return dataTable
    End Function

    Public Function GetCategoriesTable() As DataTable
        AttemptConnection(connection)

        Dim query = "SELECT * FROM categories"

        Dim adapter As New MySqlDataAdapter(query, connection)

        Dim dataTable As New DataTable()

        Try
            adapter.Fill(dataTable)
        Catch ex As Exception
            HandleFatalException("Fatal error occurred when getting categories table", ex)
        End Try

        adapter.Dispose()

        Return dataTable
    End Function

    Public Function GetBestSellingProducts(selectedDate As DateTime, limit As Integer) As DataTable
        AttemptConnection(connection)

        Dim query =
            "SELECT p.product_name AS ProductName, SUM(oi.quantity) AS QuantitySold " &
            "FROM orders o " &
                "INNER JOIN order_items oi ON o.order_id = oi.fk_order_id " &
                "INNER JOIN products p ON oi.fk_product_id = p.product_id " &
            "WHERE o.order_datetime >= @startDate AND o.order_datetime < @endDate " &
            "GROUP BY p.product_id, p.product_name " &
            "ORDER BY QuantitySold DESC, p.product_name " &
            "LIMIT @limit"

        Dim adapter As New MySqlDataAdapter(query, connection)

        Dim startDate = New DateTime(selectedDate.Year, selectedDate.Month, 1)
        Dim endDate = startDate.AddMonths(1)

        adapter.SelectCommand.Parameters.AddWithValue("@startDate", startDate)
        adapter.SelectCommand.Parameters.AddWithValue("@endDate", endDate)
        adapter.SelectCommand.Parameters.AddWithValue("@limit", limit)

        Dim dataTable As New DataTable()

        Try
            adapter.Fill(dataTable)
        Catch ex As Exception
            HandleFatalException("Fatal error occurred when getting best selling products", ex)
        End Try

        adapter.Dispose()

        Return dataTable
    End Function
End Class
