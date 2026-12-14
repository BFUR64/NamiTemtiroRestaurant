Public Class OrderItem
    Public Property ProductID As Integer
    Public Property ProductName As String
    Public Property Quantity As Integer
    Public Property ProductPrice As Decimal

    Public ReadOnly Property Subtotal As Decimal
        Get
            Return Quantity * ProductPrice
        End Get
    End Property
End Class