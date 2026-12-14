Public Class CashierEditItem
    Dim selectedItem As OrderItem
    Dim orderBinding As BindingSource

    Public Sub New(item As OrderItem, orderBinding As BindingSource)
        InitializeComponent()

        Me.selectedItem = item
        Me.orderBinding = orderBinding

        TextBox_Quantity.Text = selectedItem.Quantity.ToString
    End Sub

    Private Sub Button_Save_Click(sender As Object, e As EventArgs) Handles Button_Save.Click
        selectedItem.Quantity = Integer.Parse(TextBox_Quantity.Text)
        orderBinding.ResetBindings(False)
        Me.Close()
    End Sub

    Private Sub TextBox_Quantity_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox_Quantity.KeyDown
        If e.KeyValue = Keys.Enter Then
            Button_Save.PerformClick()
        End If
    End Sub
End Class