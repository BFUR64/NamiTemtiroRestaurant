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

    Public Function GetSalesTable(selectedDate As DateTime, isYearly As Boolean) As DataTable
        AttemptConnection(connection)

        Dim query As String =
            "SELECT c.category_name AS CategoryName, " &
                "SUM(oi.quantity * oi.historical_product_price) AS TotalRevenue, " &
                "SUM(oi.quantity) AS UnitsSold " &
            "FROM categories c " &
                "INNER JOIN products p ON p.fk_category_id = c.category_id " &
                "INNER JOIN order_items oi ON oi.fk_product_id = p.product_id " &
                "INNER JOIN orders o ON o.order_id = oi.fk_order_id " &
            "WHERE o.order_datetime >= @startDate AND o.order_datetime < @endDate " &
            "GROUP BY c.category_id, c.category_name " &
            "ORDER BY TotalRevenue DESC, UnitsSold DESC"

        Dim adapter As New MySqlDataAdapter(query, connection)

        Dim startDate As DateTime
        Dim endDate As DateTime

        If isYearly Then
            startDate = New DateTime(selectedDate.Year, 1, 1)
            endDate = startDate.AddYears(1)
        Else
            startDate = New DateTime(selectedDate.Year, selectedDate.Month, 1)
            endDate = startDate.AddMonths(1)
        End If

        adapter.SelectCommand.Parameters.AddWithValue("@startDate", startDate)
        adapter.SelectCommand.Parameters.AddWithValue("@endDate", endDate)

        Dim dataTable As New DataTable()

        Try
            adapter.Fill(dataTable)
        Catch ex As Exception
            HandleFatalException("Fatal error occurred when getting monthly sales report", ex)
        End Try

        adapter.Dispose()

        Return dataTable
    End Function
End Class
