Public Class CashierEditItem
    Dim selectedItem As OrderItem
    Dim orderBinding As BindingSource

    Public Sub New(item As OrderItem, orderBinding As BindingSource)
        InitializeComponent()

        Me.selectedItem = item
        Me.orderBinding = orderBinding

        TextBox_Quantity.Text = selectedItem.Quantity.ToString()
    End Sub

    Private Sub Button_Save_Click(sender As Object, e As EventArgs) Handles Button_Save.Click
        SaveChanges()
    End Sub

    Private Sub TextBox_Quantity_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox_Quantity.KeyDown
        If e.KeyValue = Keys.Enter Then
            SaveChanges()
        End If
    End Sub

    Private Sub SaveChanges()
        Dim quantity = TextBox_Quantity.Text

        If quantity <= 0 Then
            MessageBox.Show("Please enter a quantity greater than 0.", "Invalid Quantity", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        selectedItem.Quantity = Integer.Parse(quantity)
        orderBinding.ResetBindings(False)
        Me.Close()
    End Sub
End Class