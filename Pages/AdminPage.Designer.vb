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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Label_Title = New Label()
        Button1 = New Button()
        Button2 = New Button()
        DataGridView_Inventory = New DataGridView()
        DataGridView_BestSellingProducts = New DataGridView()
        Label_Inventory = New Label()
        Label_BestSellingProducts = New Label()
        NumericUpDown_BestSellingProducts_TopProducts = New NumericUpDown()
        Label_BestSellingProducts_TopProducts = New Label()
        DateTimePicker_BestSellingProducts_Range = New DateTimePicker()
        Label_BestSellingProducts_Range = New Label()
        Button_Logout = New Button()
        CType(DataGridView_Inventory, ComponentModel.ISupportInitialize).BeginInit()
        CType(DataGridView_BestSellingProducts, ComponentModel.ISupportInitialize).BeginInit()
        CType(NumericUpDown_BestSellingProducts_TopProducts, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label_Title
        ' 
        Label_Title.AutoSize = True
        Label_Title.Location = New Point(3, 0)
        Label_Title.Name = "Label_Title"
        Label_Title.Size = New Size(108, 20)
        Label_Title.TabIndex = 0
        Label_Title.Text = "Admin Reports"
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(17, 40)
        Button1.Name = "Button1"
        Button1.Size = New Size(126, 29)
        Button1.TabIndex = 1
        Button1.Text = "Monthly Sales"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(175, 40)
        Button2.Name = "Button2"
        Button2.Size = New Size(126, 29)
        Button2.TabIndex = 2
        Button2.Text = "Sales Trends"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' DataGridView_Inventory
        ' 
        DataGridView_Inventory.AllowUserToAddRows = False
        DataGridView_Inventory.AllowUserToDeleteRows = False
        DataGridView_Inventory.AllowUserToResizeColumns = False
        DataGridView_Inventory.AllowUserToResizeRows = False
        DataGridView_Inventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DataGridView_Inventory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView_Inventory.Location = New Point(3, 112)
        DataGridView_Inventory.MultiSelect = False
        DataGridView_Inventory.Name = "DataGridView_Inventory"
        DataGridView_Inventory.ReadOnly = True
        DataGridView_Inventory.RowHeadersVisible = False
        DataGridView_Inventory.RowHeadersWidth = 51
        DataGridView_Inventory.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DataGridView_Inventory.Size = New Size(534, 605)
        DataGridView_Inventory.TabIndex = 3
        ' 
        ' DataGridView_BestSellingProducts
        ' 
        DataGridView_BestSellingProducts.AllowUserToAddRows = False
        DataGridView_BestSellingProducts.AllowUserToDeleteRows = False
        DataGridView_BestSellingProducts.AllowUserToResizeColumns = False
        DataGridView_BestSellingProducts.AllowUserToResizeRows = False
        DataGridView_BestSellingProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DataGridView_BestSellingProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView_BestSellingProducts.Location = New Point(543, 112)
        DataGridView_BestSellingProducts.MultiSelect = False
        DataGridView_BestSellingProducts.Name = "DataGridView_BestSellingProducts"
        DataGridView_BestSellingProducts.ReadOnly = True
        DataGridView_BestSellingProducts.RowHeadersVisible = False
        DataGridView_BestSellingProducts.RowHeadersWidth = 51
        DataGridView_BestSellingProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DataGridView_BestSellingProducts.Size = New Size(534, 605)
        DataGridView_BestSellingProducts.TabIndex = 4
        ' 
        ' Label_Inventory
        ' 
        Label_Inventory.AutoSize = True
        Label_Inventory.Location = New Point(3, 84)
        Label_Inventory.Name = "Label_Inventory"
        Label_Inventory.Size = New Size(70, 20)
        Label_Inventory.TabIndex = 5
        Label_Inventory.Text = "Inventory"
        ' 
        ' Label_BestSellingProducts
        ' 
        Label_BestSellingProducts.AutoSize = True
        Label_BestSellingProducts.Location = New Point(543, 84)
        Label_BestSellingProducts.Name = "Label_BestSellingProducts"
        Label_BestSellingProducts.Size = New Size(147, 20)
        Label_BestSellingProducts.TabIndex = 6
        Label_BestSellingProducts.Text = "Best Selling Products"
        ' 
        ' NumericUpDown_BestSellingProducts_TopProducts
        ' 
        NumericUpDown_BestSellingProducts_TopProducts.Location = New Point(927, 82)
        NumericUpDown_BestSellingProducts_TopProducts.Name = "NumericUpDown_BestSellingProducts_TopProducts"
        NumericUpDown_BestSellingProducts_TopProducts.Size = New Size(150, 27)
        NumericUpDown_BestSellingProducts_TopProducts.TabIndex = 7
        ' 
        ' Label_BestSellingProducts_TopProducts
        ' 
        Label_BestSellingProducts_TopProducts.AutoSize = True
        Label_BestSellingProducts_TopProducts.Location = New Point(826, 84)
        Label_BestSellingProducts_TopProducts.Name = "Label_BestSellingProducts_TopProducts"
        Label_BestSellingProducts_TopProducts.Size = New Size(95, 20)
        Label_BestSellingProducts_TopProducts.TabIndex = 8
        Label_BestSellingProducts_TopProducts.Text = "Top Products"
        ' 
        ' DateTimePicker_BestSellingProducts_Range
        ' 
        DateTimePicker_BestSellingProducts_Range.CustomFormat = "MMM-yyyy"
        DateTimePicker_BestSellingProducts_Range.Format = DateTimePickerFormat.Custom
        DateTimePicker_BestSellingProducts_Range.Location = New Point(927, 49)
        DateTimePicker_BestSellingProducts_Range.Name = "DateTimePicker_BestSellingProducts_Range"
        DateTimePicker_BestSellingProducts_Range.Size = New Size(150, 27)
        DateTimePicker_BestSellingProducts_Range.TabIndex = 9
        ' 
        ' Label_BestSellingProducts_Range
        ' 
        Label_BestSellingProducts_Range.AutoSize = True
        Label_BestSellingProducts_Range.Location = New Point(868, 54)
        Label_BestSellingProducts_Range.Name = "Label_BestSellingProducts_Range"
        Label_BestSellingProducts_Range.Size = New Size(51, 20)
        Label_BestSellingProducts_Range.TabIndex = 10
        Label_BestSellingProducts_Range.Text = "Range"
        ' 
        ' Button_Logout
        ' 
        Button_Logout.Location = New Point(983, 3)
        Button_Logout.Name = "Button_Logout"
        Button_Logout.Size = New Size(94, 29)
        Button_Logout.TabIndex = 11
        Button_Logout.Text = "Logout"
        Button_Logout.UseVisualStyleBackColor = True
        ' 
        ' AdminPage
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(Button_Logout)
        Controls.Add(Label_BestSellingProducts_Range)
        Controls.Add(DateTimePicker_BestSellingProducts_Range)
        Controls.Add(Label_BestSellingProducts_TopProducts)
        Controls.Add(NumericUpDown_BestSellingProducts_TopProducts)
        Controls.Add(Label_BestSellingProducts)
        Controls.Add(Label_Inventory)
        Controls.Add(DataGridView_BestSellingProducts)
        Controls.Add(DataGridView_Inventory)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Controls.Add(Label_Title)
        Name = "AdminPage"
        Size = New Size(1080, 720)
        CType(DataGridView_Inventory, ComponentModel.ISupportInitialize).EndInit()
        CType(DataGridView_BestSellingProducts, ComponentModel.ISupportInitialize).EndInit()
        CType(NumericUpDown_BestSellingProducts_TopProducts, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label_Title As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents DataGridView_Inventory As DataGridView
    Friend WithEvents DataGridView_BestSellingProducts As DataGridView
    Friend WithEvents Label_Inventory As Label
    Friend WithEvents Label_BestSellingProducts As Label
    Friend WithEvents NumericUpDown_BestSellingProducts_TopProducts As NumericUpDown
    Friend WithEvents Label_BestSellingProducts_TopProducts As Label
    Friend WithEvents DateTimePicker_BestSellingProducts_Range As DateTimePicker
    Friend WithEvents Label_BestSellingProducts_Range As Label
    Friend WithEvents Button_Logout As Button

End Class
