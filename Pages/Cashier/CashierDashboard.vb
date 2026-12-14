Imports System.ComponentModel
Imports MySql.Data.MySqlClient

Public Class CashierDashboard
    Dim connection As MySqlConnection
    Dim dbCasher As DbCashier

    Dim orderItems As New BindingList(Of OrderItem)

    Dim orderBinding As New BindingSource()

    Public Sub New(connection As MySqlConnection)
        InitializeComponent()

        Me.connection = connection
        Me.dbCasher = New DbCashier(connection)

        LoadLookups()
        Initialize_DataGridView()

        AddHandler orderBinding.ListChanged, AddressOf OrderItems_ListChanged
    End Sub

    Private Sub Button_Logout_Click(sender As Object, e As EventArgs) Handles Button_Logout.Click
        Dim result = MessageBox.Show("Are you sure you want to logout?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            Navigator.NavigateTo(New LoginPage(connection))

            MessageBox.Show("Thank you for using the system. You have been logged out.", "Logout Successful", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub OrderItems_ListChanged(sender As Object, e As ListChangedEventArgs)
        Dim total As Decimal

        For Each item As OrderItem In orderItems
            total += item.Subtotal
        Next

        TextBox_Total.Text = "₱ " & total.ToString("F2")
    End Sub

    Private Sub LoadLookups()
        ComboBox_OrderType.Items.AddRange(dbCasher.GetOrderTypes().ToArray())
        ComboBox_PaymentMethod.Items.AddRange(dbCasher.GetPaymentMethods().ToArray())
        TextBox_Total.Text = "₱ 0.00"
    End Sub

    Private Sub Initialize_DataGridView()
        orderBinding.DataSource = orderItems
        DataGridView_OrderList.DataSource = orderBinding

        Dim editButtonColumn As New DataGridViewButtonColumn With {
            .Name = "EditColumn",
            .HeaderText = "",
            .Text = "Edit",
            .UseColumnTextForButtonValue = True
        }

        DataGridView_OrderList.Columns.Insert(0, editButtonColumn)

        Dim removeButtonColumn As New DataGridViewButtonColumn With {
            .Name = "ActionColumn",
            .HeaderText = "",
            .Text = "Remove",
            .UseColumnTextForButtonValue = True
        }

        DataGridView_OrderList.Columns.Add(removeButtonColumn)

        DataGridView_OrderList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    End Sub

    Private Sub DataGridView_OrderList_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DataGridView_OrderList.CellFormatting
        Dim columnName = DataGridView_OrderList.Columns(e.ColumnIndex).Name

        If columnName = "ProductPrice" Or columnName = "Subtotal" Then
            If e.Value IsNot Nothing Then
                e.Value = "₱ " & Convert.ToDecimal(e.Value).ToString("F2")
                e.FormattingApplied = True
            End If
        End If
    End Sub

    Private Sub DataGridView_OrderList_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView_OrderList.CellContentClick
        Dim columnName = DataGridView_OrderList.Columns(e.ColumnIndex).Name

        If columnName = "ActionColumn" Then
            orderItems.RemoveAt(e.RowIndex)
            orderBinding.ResetBindings(False)
            Return
        End If

        If columnName = "EditColumn" Then
            Dim selectedItem = orderItems(e.RowIndex)
            Dim editForm = New CashierEditItem(selectedItem, orderBinding)
            editForm.ShowDialog()
            orderBinding.ResetBindings(False)
        End If
    End Sub

    Private Sub Button_AddItem_Click(sender As Object, e As EventArgs) Handles Button_AddItem.Click
        Dim addItemForm = New CashierAddItem(orderItems, dbCasher)
        addItemForm.Show()
    End Sub

    Private Sub Button_History_Click(sender As Object, e As EventArgs) Handles Button_History.Click
        Dim cashierHistory As New CashierHistory(connection)
        cashierHistory.Show()
    End Sub

    Private Sub Button_PlaceOrder_Click(sender As Object, e As EventArgs) Handles Button_PlaceOrder.Click
        If ComboBox_OrderType.SelectedItem Is Nothing Then
            MessageBox.Show("Please select an order type.")
            Return
        End If

        If ComboBox_PaymentMethod.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a payment method.")
            Return
        End If

        If orderItems.Count = 0 Then
            MessageBox.Show("Please add at least one item to the order.")
            Return
        End If

        Dim orderType As String =
        ComboBox_OrderType.SelectedItem.ToString()

        Dim paymentMethod As String =
        ComboBox_PaymentMethod.SelectedItem.ToString()

        Dim result = MessageBox.Show(
            "Place this order?" & Environment.NewLine &
            "Total: " & TextBox_Total.Text,
            "Confirm Order",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

        Try
            If result = DialogResult.Yes Then
                Dim orderId = dbCasher.PlaceOrder(
                    orderType,
                    paymentMethod,
                    orderItems
                )

                orderItems.Clear()
                orderBinding.ResetBindings(False)

                TextBox_Total.Text = "₱ 0.00"

                ComboBox_OrderType.SelectedIndex = -1
                ComboBox_PaymentMethod.SelectedIndex = -1

                MessageBox.Show(
                    "Order successfully placed!" & Environment.NewLine &
                    "Order ID: " & orderId.ToString(),
                    "Order Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                )
            End If
        Catch ex As Exception
            HandleNormalException("Failed to place an order", ex)
        End Try
    End Sub
End Class