<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CashierDashboard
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
        Button_Logout = New Button()
        Button_History = New Button()
        DataGridView_OrderList = New DataGridView()
        Button_AddItem = New Button()
        Button_PlaceOrder = New Button()
        ComboBox_OrderType = New ComboBox()
        ComboBox_PaymentMethod = New ComboBox()
        Label_OrderType = New Label()
        Label_PaymentMethod = New Label()
        Label_Total = New Label()
        TextBox_Total = New TextBox()
        CType(DataGridView_OrderList, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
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
        ' Button_History
        ' 
        Button_History.Location = New Point(3, 3)
        Button_History.Name = "Button_History"
        Button_History.Size = New Size(94, 29)
        Button_History.TabIndex = 2
        Button_History.Text = "History"
        Button_History.UseVisualStyleBackColor = True
        ' 
        ' DataGridView_OrderList
        ' 
        DataGridView_OrderList.AllowUserToAddRows = False
        DataGridView_OrderList.AllowUserToDeleteRows = False
        DataGridView_OrderList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DataGridView_OrderList.ColumnHeadersHeight = 29
        DataGridView_OrderList.Location = New Point(140, 191)
        DataGridView_OrderList.MultiSelect = False
        DataGridView_OrderList.Name = "DataGridView_OrderList"
        DataGridView_OrderList.ReadOnly = True
        DataGridView_OrderList.RowHeadersVisible = False
        DataGridView_OrderList.RowHeadersWidth = 51
        DataGridView_OrderList.Size = New Size(800, 320)
        DataGridView_OrderList.TabIndex = 3
        ' 
        ' Button_AddItem
        ' 
        Button_AddItem.Location = New Point(140, 557)
        Button_AddItem.Name = "Button_AddItem"
        Button_AddItem.Size = New Size(94, 29)
        Button_AddItem.TabIndex = 4
        Button_AddItem.Text = "Add Item"
        Button_AddItem.UseVisualStyleBackColor = True
        ' 
        ' Button_PlaceOrder
        ' 
        Button_PlaceOrder.Location = New Point(846, 557)
        Button_PlaceOrder.Name = "Button_PlaceOrder"
        Button_PlaceOrder.Size = New Size(94, 29)
        Button_PlaceOrder.TabIndex = 5
        Button_PlaceOrder.Text = "Place Order"
        Button_PlaceOrder.UseVisualStyleBackColor = True
        ' 
        ' ComboBox_OrderType
        ' 
        ComboBox_OrderType.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox_OrderType.FormattingEnabled = True
        ComboBox_OrderType.Location = New Point(140, 157)
        ComboBox_OrderType.Name = "ComboBox_OrderType"
        ComboBox_OrderType.Size = New Size(151, 28)
        ComboBox_OrderType.TabIndex = 6
        ' 
        ' ComboBox_PaymentMethod
        ' 
        ComboBox_PaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox_PaymentMethod.FormattingEnabled = True
        ComboBox_PaymentMethod.Location = New Point(789, 157)
        ComboBox_PaymentMethod.Name = "ComboBox_PaymentMethod"
        ComboBox_PaymentMethod.Size = New Size(151, 28)
        ComboBox_PaymentMethod.TabIndex = 7
        ' 
        ' Label_OrderType
        ' 
        Label_OrderType.AutoSize = True
        Label_OrderType.Location = New Point(140, 134)
        Label_OrderType.Name = "Label_OrderType"
        Label_OrderType.Size = New Size(82, 20)
        Label_OrderType.TabIndex = 8
        Label_OrderType.Text = "Order Type"
        ' 
        ' Label_PaymentMethod
        ' 
        Label_PaymentMethod.AutoSize = True
        Label_PaymentMethod.Location = New Point(789, 134)
        Label_PaymentMethod.Name = "Label_PaymentMethod"
        Label_PaymentMethod.Size = New Size(121, 20)
        Label_PaymentMethod.TabIndex = 9
        Label_PaymentMethod.Text = "Payment Method"
        ' 
        ' Label_Total
        ' 
        Label_Total.AutoSize = True
        Label_Total.Location = New Point(157, 523)
        Label_Total.Name = "Label_Total"
        Label_Total.Size = New Size(42, 20)
        Label_Total.TabIndex = 10
        Label_Total.Text = "Total"
        ' 
        ' TextBox_Total
        ' 
        TextBox_Total.Location = New Point(205, 520)
        TextBox_Total.Name = "TextBox_Total"
        TextBox_Total.ReadOnly = True
        TextBox_Total.Size = New Size(125, 27)
        TextBox_Total.TabIndex = 11
        ' 
        ' CashierDashboard
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(TextBox_Total)
        Controls.Add(Label_Total)
        Controls.Add(Label_PaymentMethod)
        Controls.Add(Label_OrderType)
        Controls.Add(ComboBox_PaymentMethod)
        Controls.Add(ComboBox_OrderType)
        Controls.Add(Button_PlaceOrder)
        Controls.Add(Button_AddItem)
        Controls.Add(DataGridView_OrderList)
        Controls.Add(Button_History)
        Controls.Add(Button_Logout)
        Name = "CashierDashboard"
        Size = New Size(1080, 720)
        CType(DataGridView_OrderList, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents Button_Logout As Button
    Friend WithEvents Button_History As Button
    Friend WithEvents DataGridView_OrderList As DataGridView
    Friend WithEvents Button_AddItem As Button
    Friend WithEvents Button_PlaceOrder As Button
    Friend WithEvents ComboBox_OrderType As ComboBox
    Friend WithEvents ComboBox_PaymentMethod As ComboBox
    Friend WithEvents Label_OrderType As Label
    Friend WithEvents Label_PaymentMethod As Label
    Friend WithEvents Label_Total As Label
    Friend WithEvents TextBox_Total As TextBox

End Class
