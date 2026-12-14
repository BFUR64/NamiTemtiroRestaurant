Imports System.ComponentModel
Imports System.Security.Authentication.ExtendedProtection
Imports MySql.Data.MySqlClient

Public Class DbCashier
    Dim connection As MySqlConnection

    Public Sub New(connection As MySqlConnection)
        Me.connection = connection
    End Sub

    Public Function GetOrderTypes() As List(Of String)
        DbUtils.AttemptConnection(connection)

        Dim queryString = "SELECT * FROM order_types"
        Dim command As New MySqlCommand(queryString, connection)

        Dim reader = command.ExecuteReader()

        Dim orderTypes As New List(Of String)

        Try
            While reader.Read()
                orderTypes.Add(reader("order_type_name").ToString())
            End While

            reader.Close()
        Catch ex As Exception
            HandleFatalException("A fatal error occurred", ex)
        End Try

        Return orderTypes
    End Function

    Public Function GetPaymentMethods() As List(Of String)
        DbUtils.AttemptConnection(connection)

        Dim queryString = "SELECT * FROM payment_methods"
        Dim command As New MySqlCommand(queryString, connection)

        Dim reader = command.ExecuteReader()

        Dim paymentMethods As New List(Of String)

        Try
            While reader.Read()
                paymentMethods.Add(reader("payment_method_name").ToString())
            End While

            reader.Close()
        Catch ex As Exception
            HandleFatalException("A fatal error occurred", ex)
        End Try

        Return paymentMethods
    End Function

    Public Function GetProducts() As List(Of Product)
        Dim categories = GetCategories()

        DbUtils.AttemptConnection(connection)

        Dim queryString = "SELECT * FROM products"
        Dim command As New MySqlCommand(queryString, connection)

        Dim reader = command.ExecuteReader()

        Dim products As New List(Of Product)

        Try
            While reader.Read()
                Dim categoryId = reader("fk_category_id").ToString()

                Dim selectedCategory = ""

                For Each category In categories
                    If category.CategoryId.ToString() = categoryId Then
                        selectedCategory = category.CategoryName
                        Exit For
                    End If
                Next

                products.Add(New Product With {
                    .ProductId = Integer.Parse(reader("product_id").ToString()),
                    .ProductName = reader("product_name").ToString(),
                    .CategoryName = selectedCategory,
                    .CurrentPrice = Decimal.Parse(reader("current_price").ToString()),
                    .IsAvailable = Boolean.Parse(reader("is_available").ToString())
                })
            End While

            reader.Close()
        Catch ex As Exception
            HandleFatalException("A fatal error occurred", ex)
        End Try

        Return products
    End Function

    Public Function GetCategories() As List(Of Category)
        DbUtils.AttemptConnection(connection)

        Dim queryString = "SELECT * FROM categories"
        Dim command As New MySqlCommand(queryString, connection)

        Dim reader = command.ExecuteReader()

        Dim categories As New List(Of Category)

        Try
            While reader.Read()
                categories.Add(New Category With {
                    .CategoryId = Integer.Parse(reader("category_id").ToString()),
                    .CategoryName = reader("category_name").ToString()
                })
            End While

            reader.Close()
        Catch ex As Exception
            HandleFatalException("A fatal error occurred", ex)
        End Try

        Return categories
    End Function

    Public Function GetOrderHistory(selectedDate As DateTime) As DataTable
        DbUtils.AttemptConnection(connection)

        Dim queryString As String =
            "SELECT " &
            "o.order_id AS OrderID, " &
            "o.order_datetime AS OrderDateTime, " &
            "ot.order_type_name AS OrderType, " &
            "pm.payment_method_name AS PaymentMethod, " &
            "SUM(oi.quantity) AS Items, " &
            "SUM(oi.quantity * oi.historical_product_price) AS OrderTotal " &
            "FROM orders o " &
            "INNER JOIN order_items oi ON o.order_id = oi.fk_order_id " &
            "INNER JOIN order_types ot ON o.fk_order_type_id = ot.order_type_id " &
            "INNER JOIN payment_methods pm ON o.fk_payment_method_id = pm.payment_method_id " &
            "WHERE o.order_datetime >= @startDate " &
            "AND o.order_datetime < @endDate " &
            "GROUP BY o.order_id, o.order_datetime, " &
            "ot.order_type_name, pm.payment_method_name " &
            "ORDER BY o.order_datetime DESC"

        Dim history As New DataTable()

        Dim adapter As New MySqlDataAdapter(queryString, connection)
        adapter.SelectCommand.Parameters.AddWithValue("@startDate", selectedDate.Date)
        adapter.SelectCommand.Parameters.AddWithValue("@endDate", selectedDate.Date.AddDays(1))

        adapter.Fill(history)

        adapter.Dispose()

        Return history
    End Function

    Public Function PlaceOrder(orderType As String, paymentMethod As String, items As BindingList(Of OrderItem)) As Integer
        DbUtils.AttemptConnection(connection)

        ' Get order type ID
        Dim command As New MySqlCommand(
            "SELECT order_type_id FROM order_types WHERE order_type_name = @orderType",
            connection
        )
        command.Parameters.AddWithValue("@orderType", orderType)

        Dim orderTypeId As Integer = Integer.Parse(command.ExecuteScalar())

        ' Get payment method ID
        command = New MySqlCommand(
            "SELECT payment_method_id FROM payment_methods WHERE payment_method_name = @paymentMethod",
            connection
        )
        command.Parameters.AddWithValue("@paymentMethod", paymentMethod)

        Dim paymentMethodId As Integer = Convert.ToInt32(command.ExecuteScalar())

        ' Insert order
        command = New MySqlCommand(
            "INSERT INTO orders (order_datetime, fk_order_type_id, fk_payment_method_id) " &
            "VALUES (@dateTime, @orderTypeId, @paymentMethodId)",
            connection
        )

        command.Parameters.AddWithValue("@dateTime", DateTime.Now)
        command.Parameters.AddWithValue("@orderTypeId", orderTypeId)
        command.Parameters.AddWithValue("@paymentMethodId", paymentMethodId)

        command.ExecuteNonQuery()

        ' Get generated order ID
        command = New MySqlCommand("SELECT LAST_INSERT_ID()", connection)

        Dim orderId As Integer = Convert.ToInt32(command.ExecuteScalar())

        ' Insert order items
        For Each item As OrderItem In items
            command = New MySqlCommand(
                "INSERT INTO order_items " &
                "(fk_order_id, fk_product_id, quantity, historical_product_price) " &
                "VALUES (@orderId, @productId, @quantity, @price)",
                connection
            )

            command.Parameters.AddWithValue("@orderId", orderId)
            command.Parameters.AddWithValue("@productId", item.ProductID)
            command.Parameters.AddWithValue("@quantity", item.Quantity)
            command.Parameters.AddWithValue("@price", item.ProductPrice)

            command.ExecuteNonQuery()
        Next

        Return orderId
    End Function
End Class
