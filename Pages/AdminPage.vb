Imports MySql.Data.MySqlClient
Imports System.Windows.Forms.DataVisualization.Charting

Public Class AdminPage
    Private connection As MySqlConnection
    Private bestSellingReport As DataTable

    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub New(connection As MySqlConnection)
        Me.New()

        Me.connection = connection

        UpdateDateFilterVisibility()
        LoadReports()
    End Sub

    Private Sub LoadReports()
        Try
            Dim monthlySales = GetReport(
                "SELECT DATE_FORMAT(o.order_datetime, '%Y-%m') AS SaleMonth, " &
                "SUM(oi.quantity * oi.historical_product_price) AS TotalSales " &
                "FROM orders o INNER JOIN order_items oi ON o.order_id = oi.fk_order_id " &
                "GROUP BY YEAR(o.order_datetime), MONTH(o.order_datetime) " &
                "ORDER BY YEAR(o.order_datetime), MONTH(o.order_datetime)",
                False
            )
            DataGridView_MonthlySales.DataSource = monthlySales
            SetChartData(Chart_MonthlySales, monthlySales, "SaleMonth")

            bestSellingReport = GetReport(
                "SELECT p.product_name AS ProductName, SUM(oi.quantity) AS QuantitySold " &
                "FROM orders o " &
                "INNER JOIN order_items oi ON o.order_id = oi.fk_order_id " &
                "INNER JOIN products p ON oi.fk_product_id = p.product_id " &
                "WHERE o.order_datetime >= @startDate AND o.order_datetime < @endDate " &
                "GROUP BY p.product_id, p.product_name " &
                "ORDER BY QuantitySold DESC, p.product_name",
                True
            )
            DataGridView_BestSelling.DataSource = bestSellingReport
            SetBestSellingChart()

            DataGridView_Inventory.DataSource = GetReport(
                "SELECT product_name AS ProductName, " &
                "CASE WHEN is_available = 1 THEN 'Available' ELSE 'Not Available' END AS Availability " &
                "FROM products ORDER BY product_name",
                False
            )

            Dim salesTrends = GetReport(
                "SELECT DATE(o.order_datetime) AS SaleDate, " &
                "COUNT(DISTINCT o.order_id) AS OrderCount, " &
                "SUM(oi.quantity * oi.historical_product_price) AS TotalSales " &
                "FROM orders o INNER JOIN order_items oi ON o.order_id = oi.fk_order_id " &
                "WHERE o.order_datetime >= @startDate AND o.order_datetime < @endDate " &
                "GROUP BY DATE(o.order_datetime) ORDER BY SaleDate",
                True
            )
            DataGridView_SalesTrends.DataSource = salesTrends
            SetChartData(Chart_SalesTrends, salesTrends, "SaleDate")

            FormatSalesColumns()
        Catch ex As Exception
            HandleNormalException("Failed to load reports", ex)
        End Try
    End Sub

    Private Function GetReport(queryString As String, filterByMonth As Boolean) As DataTable
        DbUtils.AttemptConnection(connection)

        Dim report As New DataTable()
        Dim adapter As New MySqlDataAdapter(queryString, connection)

        If filterByMonth Then
            Dim startDate = New DateTime(DateTimePicker_Month.Value.Year, DateTimePicker_Month.Value.Month, 1)
            adapter.SelectCommand.Parameters.AddWithValue("@startDate", startDate)
            adapter.SelectCommand.Parameters.AddWithValue("@endDate", startDate.AddMonths(1))
        End If

        adapter.Fill(report)
        adapter.Dispose()

        Return report
    End Function

    Private Sub SetChartData(chart As Chart, report As DataTable, xColumn As String)
        Dim series = chart.Series("Sales")
        series.Points.Clear()

        For Each row As DataRow In report.Rows
            Dim label = row(xColumn).ToString()

            If xColumn = "SaleDate" Then
                label = Convert.ToDateTime(row(xColumn)).ToString("MM/dd")
            End If

            Dim pointIndex = series.Points.AddY(Convert.ToDouble(row("TotalSales")))
            series.Points(pointIndex).AxisLabel = label
        Next
    End Sub

    Private Sub SetBestSellingChart()
        Dim series = Chart_BestSelling.Series("Products")
        series.Points.Clear()

        If bestSellingReport Is Nothing Then
            Return
        End If

        Dim productLimit = Math.Min(CInt(NumericUpDown_TopProducts.Value), bestSellingReport.Rows.Count)

        For index = 0 To productLimit - 1
            Dim row = bestSellingReport.Rows(index)
            Dim pointIndex = series.Points.AddY(Convert.ToDouble(row("QuantitySold")))
            series.Points(pointIndex).AxisLabel = row("ProductName").ToString()
        Next
    End Sub

    Private Sub FormatSalesColumns()
        For Each dataGridView In New DataGridView() {DataGridView_MonthlySales, DataGridView_SalesTrends}
            If dataGridView.Columns.Contains("TotalSales") Then
                dataGridView.Columns("TotalSales").DefaultCellStyle.Format = "₱ #,##0.00"
            End If
        Next
    End Sub

    Private Sub ReportMonth_Changed(sender As Object, e As EventArgs) Handles DateTimePicker_Month.ValueChanged
        LoadReports()
    End Sub

    Private Sub ReportTab_Changed(sender As Object, e As EventArgs) Handles TabControl_Reports.SelectedIndexChanged
        UpdateDateFilterVisibility()
    End Sub

    Private Sub TopProducts_Changed(sender As Object, e As EventArgs) Handles NumericUpDown_TopProducts.ValueChanged
        SetBestSellingChart()
    End Sub

    Private Sub UpdateDateFilterVisibility()
        Dim showDateFilter = TabControl_Reports.SelectedIndex = 1 OrElse TabControl_Reports.SelectedIndex = 3
        Dim showProductLimit = TabControl_Reports.SelectedIndex = 1

        Label_Month.Visible = showDateFilter
        DateTimePicker_Month.Visible = showDateFilter
        Label_TopProducts.Visible = showProductLimit
        NumericUpDown_TopProducts.Visible = showProductLimit
    End Sub

    Private Sub Button_Logout_Click(sender As Object, e As EventArgs) Handles Button_Logout.Click
        Dim result = MessageBox.Show("Are you sure you want to logout?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            Navigator.NavigateTo(New LoginPage(connection))

            MessageBox.Show("Thank you for using the system. You have been logged out.", "Logout Successful", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub
End Class
