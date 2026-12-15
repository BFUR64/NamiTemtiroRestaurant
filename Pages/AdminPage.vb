Imports MySql.Data.MySqlClient
Imports System.Windows.Forms.DataVisualization.Charting

Public Class AdminPage
    Private connection As MySqlConnection
    Private bestSellingReport As DataTable
    Private categorySalesReport As DataTable

    Private dbAdmin As DbAdmin

    Public Sub New(connection As MySqlConnection)
        Me.connection = connection
        Me.dbAdmin = New DbAdmin(connection)

        InitializeComponent()
        UpdateDateFilterVisibility()
        LoadReports()
    End Sub

    Private Sub LoadReports()
        Try
            Dim month = DateTimePicker_Month.Value

            Dim monthlySales = dbAdmin.GetMonthlySalesReport()
            DataGridView_MonthlySales.DataSource = monthlySales
            SetChartData(Chart_MonthlySales, monthlySales, "SaleMonth")

            bestSellingReport = dbAdmin.GetBestSellingReport(month)
            DataGridView_BestSelling.DataSource = bestSellingReport
            SetBestSellingChart()

            categorySalesReport = dbAdmin.GetCategorySalesReport(month)
            DataGridView_CategorySales.DataSource = categorySalesReport
            SetCategorySalesChart()

            Dim salesTrends = dbAdmin.GetSalesTrendsReport(month)
            DataGridView_SalesTrends.DataSource = salesTrends
            SetChartData(Chart_SalesTrends, salesTrends, "SaleDate")

            FormatReportColumns()
        Catch ex As Exception
            HandleNormalException("Failed to load reports", ex)
        End Try
    End Sub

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

    Private Sub SetCategorySalesChart()
        Dim series = Chart_CategorySales.Series("Categories")
        series.Points.Clear()

        If categorySalesReport Is Nothing Then
            Return
        End If

        For Each row As DataRow In categorySalesReport.Rows
            Dim pointIndex = series.Points.AddY(Convert.ToDouble(row("TotalRevenue")))
            series.Points(pointIndex).AxisLabel = row("CategoryName").ToString()
        Next
    End Sub

    Private Sub FormatReportColumns()
        For Each dataGridView In New DataGridView() {
            DataGridView_MonthlySales,
            DataGridView_SalesTrends,
            DataGridView_CategorySales
        }
            If dataGridView.Columns.Contains("TotalSales") Then
                dataGridView.Columns("TotalSales").DefaultCellStyle.Format = "₱ #,##0.00"
            End If

            If dataGridView.Columns.Contains("TotalRevenue") Then
                dataGridView.Columns("TotalRevenue").DefaultCellStyle.Format = "₱ #,##0.00"
            End If

            If dataGridView.Columns.Contains("RevenueContribution") Then
                dataGridView.Columns("RevenueContribution").DefaultCellStyle.Format = "0.00'%'"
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
        Dim showDateFilter = TabControl_Reports.SelectedIndex = 1 OrElse
                             TabControl_Reports.SelectedIndex = 2 OrElse
                             TabControl_Reports.SelectedIndex = 3
        Dim showProductLimit = TabControl_Reports.SelectedIndex = 1

        Label_Month.Visible = showDateFilter
        DateTimePicker_Month.Visible = showDateFilter
        Label_TopProducts.Visible = showProductLimit
        NumericUpDown_TopProducts.Visible = showProductLimit
    End Sub

    Private Sub Button_Logout_Click(sender As Object, e As EventArgs) Handles Button_Logout.Click
        Dim result = MessageBox.Show("Are you sure you want to logout?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            NavigateTo(New LoginPage(connection))
            MessageBox.Show("Thank you for using the system. You have been logged out.", "Logout Successful", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub
End Class