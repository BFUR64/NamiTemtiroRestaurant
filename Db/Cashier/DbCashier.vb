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
End Class
