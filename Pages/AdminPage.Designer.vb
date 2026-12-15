<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AdminPage
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim Legend_CategorySales As New System.Windows.Forms.DataVisualization.Charting.Legend("Legend1")
        Dim ChartArea_MonthlySales As New System.Windows.Forms.DataVisualization.Charting.ChartArea("ChartArea1")
        Dim Series_MonthlySales As New System.Windows.Forms.DataVisualization.Charting.Series("Sales")
        Dim ChartArea_BestSelling As New System.Windows.Forms.DataVisualization.Charting.ChartArea("ChartArea1")
        Dim Series_BestSelling As New System.Windows.Forms.DataVisualization.Charting.Series("Products")
        Dim ChartArea_CategorySales As New System.Windows.Forms.DataVisualization.Charting.ChartArea("ChartArea1")
        Dim Series_CategorySales As New System.Windows.Forms.DataVisualization.Charting.Series("Categories")
        Dim ChartArea_SalesTrends As New System.Windows.Forms.DataVisualization.Charting.ChartArea("ChartArea1")
        Dim Series_SalesTrends As New System.Windows.Forms.DataVisualization.Charting.Series("Sales")
        DataGridView_MonthlySales = New DataGridView()
        DataGridView_BestSelling = New DataGridView()
        DataGridView_CategorySales = New DataGridView()
        DataGridView_SalesTrends = New DataGridView()
        Chart_MonthlySales = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Chart_BestSelling = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Chart_CategorySales = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Chart_SalesTrends = New System.Windows.Forms.DataVisualization.Charting.Chart()
        SplitContainer_MonthlySales = New SplitContainer()
        SplitContainer_BestSelling = New SplitContainer()
        SplitContainer_CategorySales = New SplitContainer()
        SplitContainer_SalesTrends = New SplitContainer()
        TabPage_MonthlySales = New TabPage()
        TabPage_BestSelling = New TabPage()
        TabPage_CategorySales = New TabPage()
        TabPage_SalesTrends = New TabPage()
        TabControl_Reports = New TabControl()
        Label_Month = New Label()
        DateTimePicker_Month = New DateTimePicker()
        Label_TopProducts = New Label()
        NumericUpDown_TopProducts = New NumericUpDown()
        Label1 = New Label()
        Button_Logout = New Button()
        CType(DataGridView_MonthlySales, ComponentModel.ISupportInitialize).BeginInit()
        CType(DataGridView_BestSelling, ComponentModel.ISupportInitialize).BeginInit()
        CType(DataGridView_CategorySales, ComponentModel.ISupportInitialize).BeginInit()
        CType(DataGridView_SalesTrends, ComponentModel.ISupportInitialize).BeginInit()
        CType(Chart_MonthlySales, ComponentModel.ISupportInitialize).BeginInit()
        CType(Chart_BestSelling, ComponentModel.ISupportInitialize).BeginInit()
        CType(Chart_CategorySales, ComponentModel.ISupportInitialize).BeginInit()
        CType(Chart_SalesTrends, ComponentModel.ISupportInitialize).BeginInit()
        CType(NumericUpDown_TopProducts, ComponentModel.ISupportInitialize).BeginInit()
        TabPage_MonthlySales.SuspendLayout()
        TabPage_BestSelling.SuspendLayout()
        TabPage_CategorySales.SuspendLayout()
        TabPage_SalesTrends.SuspendLayout()
        TabControl_Reports.SuspendLayout()
        SuspendLayout()
        ' 
        ' DataGridView_MonthlySales
        ' 
        DataGridView_MonthlySales.AllowUserToAddRows = False
        DataGridView_MonthlySales.AllowUserToDeleteRows = False
        DataGridView_MonthlySales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DataGridView_MonthlySales.ColumnHeadersHeight = 29
        DataGridView_MonthlySales.Dock = DockStyle.Fill
        DataGridView_MonthlySales.Location = New Point(3, 3)
        DataGridView_MonthlySales.Name = "DataGridView_MonthlySales"
        DataGridView_MonthlySales.ReadOnly = True
        DataGridView_MonthlySales.RowHeadersWidth = 51
        DataGridView_MonthlySales.Size = New Size(1060, 601)
        DataGridView_MonthlySales.TabIndex = 0
        ' 
        ' DataGridView_BestSelling
        ' 
        DataGridView_BestSelling.AllowUserToAddRows = False
        DataGridView_BestSelling.AllowUserToDeleteRows = False
        DataGridView_BestSelling.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DataGridView_BestSelling.ColumnHeadersHeight = 29
        DataGridView_BestSelling.Dock = DockStyle.Fill
        DataGridView_BestSelling.Location = New Point(3, 3)
        DataGridView_BestSelling.Name = "DataGridView_BestSelling"
        DataGridView_BestSelling.ReadOnly = True
        DataGridView_BestSelling.RowHeadersWidth = 51
        DataGridView_BestSelling.Size = New Size(1060, 601)
        DataGridView_BestSelling.TabIndex = 0
        ' 
        ' DataGridView_CategorySales
        ' 
        DataGridView_CategorySales.AllowUserToAddRows = False
        DataGridView_CategorySales.AllowUserToDeleteRows = False
        DataGridView_CategorySales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DataGridView_CategorySales.ColumnHeadersHeight = 29
        DataGridView_CategorySales.Dock = DockStyle.Fill
        DataGridView_CategorySales.Location = New Point(3, 3)
        DataGridView_CategorySales.Name = "DataGridView_CategorySales"
        DataGridView_CategorySales.ReadOnly = True
        DataGridView_CategorySales.RowHeadersWidth = 51
        DataGridView_CategorySales.Size = New Size(1060, 601)
        DataGridView_CategorySales.TabIndex = 0
        ' 
        ' DataGridView_SalesTrends
        ' 
        DataGridView_SalesTrends.AllowUserToAddRows = False
        DataGridView_SalesTrends.AllowUserToDeleteRows = False
        DataGridView_SalesTrends.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DataGridView_SalesTrends.ColumnHeadersHeight = 29
        DataGridView_SalesTrends.Dock = DockStyle.Fill
        DataGridView_SalesTrends.Location = New Point(3, 3)
        DataGridView_SalesTrends.Name = "DataGridView_SalesTrends"
        DataGridView_SalesTrends.ReadOnly = True
        DataGridView_SalesTrends.RowHeadersWidth = 51
        DataGridView_SalesTrends.Size = New Size(1060, 601)
        DataGridView_SalesTrends.TabIndex = 0
        ' 
        ' Chart_MonthlySales
        ' 
        Chart_MonthlySales.ChartAreas.Add(ChartArea_MonthlySales)
        Chart_MonthlySales.BackColor = System.Drawing.Color.White
        Chart_MonthlySales.Dock = DockStyle.Fill
        Chart_MonthlySales.Location = New Point(0, 0)
        Chart_MonthlySales.Name = "Chart_MonthlySales"
        Chart_MonthlySales.Series.Add(Series_MonthlySales)
        Series_MonthlySales.ChartArea = "ChartArea1"
        Series_MonthlySales.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column
        Series_MonthlySales.IsXValueIndexed = True
        ChartArea_MonthlySales.BackColor = System.Drawing.Color.White
        ChartArea_MonthlySales.AxisX.Interval = 1
        ChartArea_MonthlySales.AxisX.LabelStyle.ForeColor = System.Drawing.Color.Black
        ChartArea_MonthlySales.AxisX.MajorGrid.LineColor = System.Drawing.Color.LightGray
        ChartArea_MonthlySales.AxisY.LabelStyle.ForeColor = System.Drawing.Color.Black
        ChartArea_MonthlySales.AxisY.MajorGrid.LineColor = System.Drawing.Color.LightGray
        Chart_MonthlySales.Size = New Size(1060, 294)
        Chart_MonthlySales.TabIndex = 0
        Chart_MonthlySales.Text = "Monthly Sales"
        ' 
        ' Chart_BestSelling
        ' 
        Chart_BestSelling.ChartAreas.Add(ChartArea_BestSelling)
        Chart_BestSelling.BackColor = System.Drawing.Color.White
        Chart_BestSelling.Dock = DockStyle.Fill
        Chart_BestSelling.Location = New Point(0, 0)
        Chart_BestSelling.Name = "Chart_BestSelling"
        Chart_BestSelling.Series.Add(Series_BestSelling)
        Series_BestSelling.ChartArea = "ChartArea1"
        Series_BestSelling.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Bar
        Series_BestSelling.IsXValueIndexed = True
        ChartArea_BestSelling.BackColor = System.Drawing.Color.White
        ChartArea_BestSelling.AxisY.Interval = 1
        ChartArea_BestSelling.AxisY.IsReversed = True
        ChartArea_BestSelling.AxisX.LabelStyle.ForeColor = System.Drawing.Color.Black
        ChartArea_BestSelling.AxisX.MajorGrid.LineColor = System.Drawing.Color.LightGray
        ChartArea_BestSelling.AxisY.LabelStyle.ForeColor = System.Drawing.Color.Black
        ChartArea_BestSelling.AxisY.MajorGrid.LineColor = System.Drawing.Color.LightGray
        Chart_BestSelling.Size = New Size(1060, 294)
        Chart_BestSelling.TabIndex = 0
        Chart_BestSelling.Text = "Best-Selling Products"
        ' 
        ' Chart_CategorySales
        ' 
        Chart_CategorySales.ChartAreas.Add(ChartArea_CategorySales)
        Chart_CategorySales.BackColor = System.Drawing.Color.White
        Chart_CategorySales.Dock = DockStyle.Fill
        Chart_CategorySales.Location = New Point(0, 0)
        Chart_CategorySales.Name = "Chart_CategorySales"
        Chart_CategorySales.Series.Add(Series_CategorySales)
        Chart_CategorySales.Legends.Add(Legend_CategorySales)
        Series_CategorySales.ChartArea = "ChartArea1"
        Series_CategorySales.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie
        Series_CategorySales.IsXValueIndexed = True
        Series_CategorySales.Label = "#PERCENT{P1}"
        Legend_CategorySales.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Bottom
        ChartArea_CategorySales.BackColor = System.Drawing.Color.White
        Chart_CategorySales.Size = New Size(1060, 294)
        Chart_CategorySales.TabIndex = 0
        Chart_CategorySales.Text = "Sales by Category"
        ' 
        ' Chart_SalesTrends
        ' 
        Chart_SalesTrends.ChartAreas.Add(ChartArea_SalesTrends)
        Chart_SalesTrends.BackColor = System.Drawing.Color.White
        Chart_SalesTrends.Dock = DockStyle.Fill
        Chart_SalesTrends.Location = New Point(0, 0)
        Chart_SalesTrends.Name = "Chart_SalesTrends"
        Chart_SalesTrends.Series.Add(Series_SalesTrends)
        Series_SalesTrends.ChartArea = "ChartArea1"
        Series_SalesTrends.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line
        Series_SalesTrends.IsXValueIndexed = True
        ChartArea_SalesTrends.BackColor = System.Drawing.Color.White
        ChartArea_SalesTrends.AxisX.Interval = 1
        ChartArea_SalesTrends.AxisX.LabelStyle.ForeColor = System.Drawing.Color.Black
        ChartArea_SalesTrends.AxisX.MajorGrid.LineColor = System.Drawing.Color.LightGray
        ChartArea_SalesTrends.AxisY.LabelStyle.ForeColor = System.Drawing.Color.Black
        ChartArea_SalesTrends.AxisY.MajorGrid.LineColor = System.Drawing.Color.LightGray
        Chart_SalesTrends.Size = New Size(1060, 294)
        Chart_SalesTrends.TabIndex = 0
        Chart_SalesTrends.Text = "Sales Trends"
        ' 
        ' SplitContainer_MonthlySales
        ' 
        SplitContainer_MonthlySales.Dock = DockStyle.Fill
        SplitContainer_MonthlySales.Location = New Point(3, 3)
        SplitContainer_MonthlySales.Name = "SplitContainer_MonthlySales"
        SplitContainer_MonthlySales.Orientation = Orientation.Horizontal
        SplitContainer_MonthlySales.Panel1.Controls.Add(Chart_MonthlySales)
        SplitContainer_MonthlySales.Panel2.Controls.Add(DataGridView_MonthlySales)
        SplitContainer_MonthlySales.Size = New Size(1060, 601)
        SplitContainer_MonthlySales.SplitterDistance = 294
        SplitContainer_MonthlySales.TabIndex = 1
        ' 
        ' SplitContainer_BestSelling
        ' 
        SplitContainer_BestSelling.Dock = DockStyle.Fill
        SplitContainer_BestSelling.Location = New Point(3, 3)
        SplitContainer_BestSelling.Name = "SplitContainer_BestSelling"
        SplitContainer_BestSelling.Orientation = Orientation.Horizontal
        SplitContainer_BestSelling.Panel1.Controls.Add(Chart_BestSelling)
        SplitContainer_BestSelling.Panel2.Controls.Add(DataGridView_BestSelling)
        SplitContainer_BestSelling.Size = New Size(1060, 601)
        SplitContainer_BestSelling.SplitterDistance = 294
        SplitContainer_BestSelling.TabIndex = 1
        ' 
        ' SplitContainer_CategorySales
        ' 
        SplitContainer_CategorySales.Dock = DockStyle.Fill
        SplitContainer_CategorySales.Location = New Point(3, 3)
        SplitContainer_CategorySales.Name = "SplitContainer_CategorySales"
        SplitContainer_CategorySales.Orientation = Orientation.Horizontal
        SplitContainer_CategorySales.Panel1.Controls.Add(Chart_CategorySales)
        SplitContainer_CategorySales.Panel2.Controls.Add(DataGridView_CategorySales)
        SplitContainer_CategorySales.Size = New Size(1060, 601)
        SplitContainer_CategorySales.SplitterDistance = 294
        SplitContainer_CategorySales.TabIndex = 1
        ' 
        ' SplitContainer_SalesTrends
        ' 
        SplitContainer_SalesTrends.Dock = DockStyle.Fill
        SplitContainer_SalesTrends.Location = New Point(3, 3)
        SplitContainer_SalesTrends.Name = "SplitContainer_SalesTrends"
        SplitContainer_SalesTrends.Orientation = Orientation.Horizontal
        SplitContainer_SalesTrends.Panel1.Controls.Add(Chart_SalesTrends)
        SplitContainer_SalesTrends.Panel2.Controls.Add(DataGridView_SalesTrends)
        SplitContainer_SalesTrends.Size = New Size(1060, 601)
        SplitContainer_SalesTrends.SplitterDistance = 294
        SplitContainer_SalesTrends.TabIndex = 1
        ' 
        ' TabPage_MonthlySales
        ' 
        TabPage_MonthlySales.Controls.Add(SplitContainer_MonthlySales)
        TabPage_MonthlySales.Location = New Point(4, 29)
        TabPage_MonthlySales.Name = "TabPage_MonthlySales"
        TabPage_MonthlySales.Padding = New Padding(3)
        TabPage_MonthlySales.Size = New Size(1066, 607)
        TabPage_MonthlySales.TabIndex = 0
        TabPage_MonthlySales.Text = "Monthly Sales"
        TabPage_MonthlySales.UseVisualStyleBackColor = True
        ' 
        ' TabPage_BestSelling
        ' 
        TabPage_BestSelling.Controls.Add(SplitContainer_BestSelling)
        TabPage_BestSelling.Location = New Point(4, 29)
        TabPage_BestSelling.Name = "TabPage_BestSelling"
        TabPage_BestSelling.Padding = New Padding(3)
        TabPage_BestSelling.Size = New Size(1066, 607)
        TabPage_BestSelling.TabIndex = 1
        TabPage_BestSelling.Text = "Best-Selling Products"
        TabPage_BestSelling.UseVisualStyleBackColor = True
        ' 
        ' TabPage_CategorySales
        ' 
        TabPage_CategorySales.Controls.Add(SplitContainer_CategorySales)
        TabPage_CategorySales.Location = New Point(4, 29)
        TabPage_CategorySales.Name = "TabPage_CategorySales"
        TabPage_CategorySales.Padding = New Padding(3)
        TabPage_CategorySales.Size = New Size(1066, 607)
        TabPage_CategorySales.TabIndex = 2
        TabPage_CategorySales.Text = "Sales by Category"
        TabPage_CategorySales.UseVisualStyleBackColor = True
        ' 
        ' TabPage_SalesTrends
        ' 
        TabPage_SalesTrends.Controls.Add(SplitContainer_SalesTrends)
        TabPage_SalesTrends.Location = New Point(4, 29)
        TabPage_SalesTrends.Name = "TabPage_SalesTrends"
        TabPage_SalesTrends.Padding = New Padding(3)
        TabPage_SalesTrends.Size = New Size(1066, 607)
        TabPage_SalesTrends.TabIndex = 3
        TabPage_SalesTrends.Text = "Sales Trends"
        TabPage_SalesTrends.UseVisualStyleBackColor = True
        ' 
        ' TabControl_Reports
        ' 
        TabControl_Reports.Controls.Add(TabPage_MonthlySales)
        TabControl_Reports.Controls.Add(TabPage_BestSelling)
        TabControl_Reports.Controls.Add(TabPage_CategorySales)
        TabControl_Reports.Controls.Add(TabPage_SalesTrends)
        TabControl_Reports.Location = New Point(3, 75)
        TabControl_Reports.Name = "TabControl_Reports"
        TabControl_Reports.SelectedIndex = 0
        TabControl_Reports.Size = New Size(1074, 640)
        TabControl_Reports.TabIndex = 4
        ' 
        ' Label_Month
        ' 
        Label_Month.AutoSize = True
        Label_Month.Location = New Point(3, 45)
        Label_Month.Name = "Label_Month"
        Label_Month.Size = New Size(101, 20)
        Label_Month.TabIndex = 5
        Label_Month.Text = "Report month"
        ' 
        ' DateTimePicker_Month
        ' 
        DateTimePicker_Month.Location = New Point(110, 42)
        DateTimePicker_Month.Name = "DateTimePicker_Month"
        DateTimePicker_Month.Size = New Size(262, 27)
        DateTimePicker_Month.TabIndex = 6
        ' 
        ' Label_TopProducts
        ' 
        Label_TopProducts.AutoSize = True
        Label_TopProducts.Location = New Point(390, 45)
        Label_TopProducts.Name = "Label_TopProducts"
        Label_TopProducts.Size = New Size(95, 20)
        Label_TopProducts.TabIndex = 7
        Label_TopProducts.Text = "Top products"
        ' 
        ' NumericUpDown_TopProducts
        ' 
        NumericUpDown_TopProducts.Location = New Point(491, 42)
        NumericUpDown_TopProducts.Maximum = New Decimal(New Integer() {100, 0, 0, 0})
        NumericUpDown_TopProducts.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        NumericUpDown_TopProducts.Name = "NumericUpDown_TopProducts"
        NumericUpDown_TopProducts.Size = New Size(70, 27)
        NumericUpDown_TopProducts.TabIndex = 8
        NumericUpDown_TopProducts.Value = New Decimal(New Integer() {10, 0, 0, 0})
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(3, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(108, 20)
        Label1.TabIndex = 0
        Label1.Text = "Admin Reports"
        ' 
        ' Button_Logout
        ' 
        Button_Logout.Location = New Point(983, 3)
        Button_Logout.Name = "Button_Logout"
        Button_Logout.Size = New Size(94, 29)
        Button_Logout.TabIndex = 1
        Button_Logout.Text = "Logout"
        Button_Logout.UseVisualStyleBackColor = True
        ' 
        ' AdminPage
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(TabControl_Reports)
        Controls.Add(NumericUpDown_TopProducts)
        Controls.Add(Label_TopProducts)
        Controls.Add(DateTimePicker_Month)
        Controls.Add(Label_Month)
        Controls.Add(Button_Logout)
        Controls.Add(Label1)
        Name = "AdminPage"
        Size = New Size(1080, 720)
        CType(DataGridView_MonthlySales, ComponentModel.ISupportInitialize).EndInit()
        CType(DataGridView_BestSelling, ComponentModel.ISupportInitialize).EndInit()
        CType(DataGridView_CategorySales, ComponentModel.ISupportInitialize).EndInit()
        CType(DataGridView_SalesTrends, ComponentModel.ISupportInitialize).EndInit()
        CType(Chart_MonthlySales, ComponentModel.ISupportInitialize).EndInit()
        CType(Chart_BestSelling, ComponentModel.ISupportInitialize).EndInit()
        CType(Chart_CategorySales, ComponentModel.ISupportInitialize).EndInit()
        CType(Chart_SalesTrends, ComponentModel.ISupportInitialize).EndInit()
        CType(NumericUpDown_TopProducts, ComponentModel.ISupportInitialize).EndInit()
        TabPage_MonthlySales.ResumeLayout(False)
        TabPage_BestSelling.ResumeLayout(False)
        TabPage_CategorySales.ResumeLayout(False)
        TabPage_SalesTrends.ResumeLayout(False)
        TabControl_Reports.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Button_Logout As Button
    Friend WithEvents Label_Month As Label
    Friend WithEvents DateTimePicker_Month As DateTimePicker
    Friend WithEvents TabControl_Reports As TabControl
    Friend WithEvents TabPage_MonthlySales As TabPage
    Friend WithEvents TabPage_BestSelling As TabPage
    Friend WithEvents TabPage_CategorySales As TabPage
    Friend WithEvents TabPage_SalesTrends As TabPage
    Friend WithEvents DataGridView_MonthlySales As DataGridView
    Friend WithEvents DataGridView_BestSelling As DataGridView
    Friend WithEvents DataGridView_CategorySales As DataGridView
    Friend WithEvents DataGridView_SalesTrends As DataGridView
    Friend WithEvents Chart_MonthlySales As System.Windows.Forms.DataVisualization.Charting.Chart
    Friend WithEvents Chart_BestSelling As System.Windows.Forms.DataVisualization.Charting.Chart
    Friend WithEvents Chart_CategorySales As System.Windows.Forms.DataVisualization.Charting.Chart
    Friend WithEvents Chart_SalesTrends As System.Windows.Forms.DataVisualization.Charting.Chart
    Friend WithEvents SplitContainer_MonthlySales As SplitContainer
    Friend WithEvents SplitContainer_BestSelling As SplitContainer
    Friend WithEvents SplitContainer_CategorySales As SplitContainer
    Friend WithEvents SplitContainer_SalesTrends As SplitContainer
    Friend WithEvents Label_TopProducts As Label
    Friend WithEvents NumericUpDown_TopProducts As NumericUpDown

End Class
