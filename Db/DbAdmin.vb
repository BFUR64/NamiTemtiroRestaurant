Imports MySql.Data.MySqlClient

Public Class DbAdmin
    Dim connection As MySqlConnection

    Public Sub New(connection As MySqlConnection)
        Me.connection = connection
    End Sub

    Public Function GetMonthlySalesReport() As DataTable
        Return GetReport(
            "SELECT DATE_FORMAT(o.order_datetime, '%Y-%m') AS SaleMonth, " &
            "SUM(oi.quantity * oi.historical_product_price) AS TotalSales " &
            "FROM orders o INNER JOIN order_items oi ON o.order_id = oi.fk_order_id " &
            "GROUP BY YEAR(o.order_datetime), MONTH(o.order_datetime) " &
            "ORDER BY YEAR(o.order_datetime), MONTH(o.order_datetime)",
            Nothing)
    End Function

    Public Function GetBestSellingReport(month As DateTime) As DataTable
        Dim bestSellingReport = GetReport(
            "SELECT p.product_name AS ProductName, SUM(oi.quantity) AS QuantitySold " &
            "FROM orders o " &
            "INNER JOIN order_items oi ON o.order_id = oi.fk_order_id " &
            "INNER JOIN products p ON oi.fk_product_id = p.product_id " &
            "WHERE o.order_datetime >= @startDate AND o.order_datetime < @endDate " &
            "GROUP BY p.product_id, p.product_name " &
            "ORDER BY QuantitySold DESC, p.product_name",
            month)
        Return bestSellingReport
    End Function

    Public Function GetCategorySalesReport(month As DateTime) As DataTable
        Dim categorySalesReport = GetReport(
            "SELECT c.category_name AS CategoryName, " &
            "COALESCE(SUM(s.quantity * s.historical_product_price), 0) AS TotalRevenue, " &
            "COALESCE(SUM(s.quantity), 0) AS UnitsSold " &
            "FROM categories c " &
            "LEFT JOIN products p ON p.fk_category_id = c.category_id " &
            "LEFT JOIN (" &
            "SELECT oi.fk_product_id, oi.quantity, oi.historical_product_price " &
            "FROM order_items oi " &
            "INNER JOIN orders o ON o.order_id = oi.fk_order_id " &
            "WHERE o.order_datetime >= @startDate AND o.order_datetime < @endDate" &
            ") s ON s.fk_product_id = p.product_id " &
            "GROUP BY c.category_id, c.category_name " &
            "ORDER BY TotalRevenue DESC, CategoryName",
            month)
        AddRevenueContribution(categorySalesReport)
        Return categorySalesReport
    End Function

    Public Function GetSalesTrendsReport(month As DateTime) As DataTable
        Return GetReport(
            "SELECT DATE(o.order_datetime) AS SaleDate, " &
            "COUNT(DISTINCT o.order_id) AS OrderCount, " &
            "SUM(oi.quantity * oi.historical_product_price) AS TotalSales " &
            "FROM orders o INNER JOIN order_items oi ON o.order_id = oi.fk_order_id " &
            "WHERE o.order_datetime >= @startDate AND o.order_datetime < @endDate " &
            "GROUP BY DATE(o.order_datetime) ORDER BY SaleDate",
            month)
    End Function

    Private Function GetReport(queryString As String, filterMonth As DateTime?) As DataTable
        DbUtils.AttemptConnection(connection)

        Using adapter As New MySqlDataAdapter(queryString, connection)
            If filterMonth.HasValue Then
                Dim startDate = New DateTime(filterMonth.Value.Year, filterMonth.Value.Month, 1)
                adapter.SelectCommand.Parameters.AddWithValue("@startDate", startDate)
                adapter.SelectCommand.Parameters.AddWithValue("@endDate", startDate.AddMonths(1))
            End If

            Dim report As New DataTable()
            adapter.Fill(report)
            Return report
        End Using
    End Function

    Private Sub AddRevenueContribution(report As DataTable)
        report.Columns.Add("RevenueContribution", GetType(Decimal))

        Dim totalRevenue As Decimal

        For Each row As DataRow In report.Rows
            totalRevenue += Convert.ToDecimal(row("TotalRevenue"))
        Next

        For Each row As DataRow In report.Rows
            If totalRevenue = 0 Then
                row("RevenueContribution") = 0D
            Else
                row("RevenueContribution") = Convert.ToDecimal(row("TotalRevenue")) / totalRevenue * 100D
            End If
        Next
    End Sub
End Class