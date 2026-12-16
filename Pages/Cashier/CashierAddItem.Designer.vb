<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CashierAddItem
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CashierAddItem))
        DataGridView_AddItem = New DataGridView()
        Button_AddItem = New Button()
        TextBox_Search = New TextBox()
        Label_Search = New Label()
        Label_Category = New Label()
        ComboBox_Category = New ComboBox()
        Label_Quantity = New Label()
        TextBox_Quantity = New TextBox()
        CType(DataGridView_AddItem, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' DataGridView_AddItem
        ' 
        DataGridView_AddItem.AllowUserToAddRows = False
        DataGridView_AddItem.AllowUserToDeleteRows = False
        DataGridView_AddItem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DataGridView_AddItem.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView_AddItem.Location = New Point(50, 79)
        DataGridView_AddItem.MultiSelect = False
        DataGridView_AddItem.Name = "DataGridView_AddItem"
        DataGridView_AddItem.ReadOnly = True
        DataGridView_AddItem.RowHeadersVisible = False
        DataGridView_AddItem.RowHeadersWidth = 51
        DataGridView_AddItem.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DataGridView_AddItem.Size = New Size(700, 300)
        DataGridView_AddItem.TabIndex = 0
        ' 
        ' Button_AddItem
        ' 
        Button_AddItem.Location = New Point(355, 385)
        Button_AddItem.Name = "Button_AddItem"
        Button_AddItem.Size = New Size(94, 29)
        Button_AddItem.TabIndex = 1
        Button_AddItem.Text = "Add Item"
        Button_AddItem.UseVisualStyleBackColor = True
        ' 
        ' TextBox_Search
        ' 
        TextBox_Search.Location = New Point(125, 12)
        TextBox_Search.Name = "TextBox_Search"
        TextBox_Search.Size = New Size(125, 27)
        TextBox_Search.TabIndex = 2
        ' 
        ' Label_Search
        ' 
        Label_Search.AutoSize = True
        Label_Search.Location = New Point(66, 15)
        Label_Search.Name = "Label_Search"
        Label_Search.Size = New Size(53, 20)
        Label_Search.TabIndex = 3
        Label_Search.Text = "Search"
        ' 
        ' Label_Category
        ' 
        Label_Category.AutoSize = True
        Label_Category.Location = New Point(50, 48)
        Label_Category.Name = "Label_Category"
        Label_Category.Size = New Size(69, 20)
        Label_Category.TabIndex = 4
        Label_Category.Text = "Category"
        ' 
        ' ComboBox_Category
        ' 
        ComboBox_Category.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox_Category.FormattingEnabled = True
        ComboBox_Category.Location = New Point(125, 45)
        ComboBox_Category.Name = "ComboBox_Category"
        ComboBox_Category.Size = New Size(151, 28)
        ComboBox_Category.TabIndex = 5
        ' 
        ' Label_Quantity
        ' 
        Label_Quantity.AutoSize = True
        Label_Quantity.Location = New Point(554, 48)
        Label_Quantity.Name = "Label_Quantity"
        Label_Quantity.Size = New Size(65, 20)
        Label_Quantity.TabIndex = 6
        Label_Quantity.Text = "Quantity"
        ' 
        ' TextBox_Quantity
        ' 
        TextBox_Quantity.Location = New Point(625, 45)
        TextBox_Quantity.Name = "TextBox_Quantity"
        TextBox_Quantity.Size = New Size(125, 27)
        TextBox_Quantity.TabIndex = 7
        ' 
        ' CashierAddItem
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(TextBox_Quantity)
        Controls.Add(Label_Quantity)
        Controls.Add(ComboBox_Category)
        Controls.Add(Label_Category)
        Controls.Add(Label_Search)
        Controls.Add(TextBox_Search)
        Controls.Add(Button_AddItem)
        Controls.Add(DataGridView_AddItem)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        MaximizeBox = False
        MinimizeBox = False
        Name = "CashierAddItem"
        StartPosition = FormStartPosition.CenterScreen
        Text = "CashierAddItem"
        CType(DataGridView_AddItem, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents DataGridView_AddItem As DataGridView
    Friend WithEvents Button_AddItem As Button
    Friend WithEvents TextBox_Search As TextBox
    Friend WithEvents Label_Search As Label
    Friend WithEvents Label_Category As Label
    Friend WithEvents ComboBox_Category As ComboBox
    Friend WithEvents Label_Quantity As Label
    Friend WithEvents TextBox_Quantity As TextBox
End Class
