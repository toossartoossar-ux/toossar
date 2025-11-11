Imports System.Linq

Namespace POSApp.Entities
    Public Class Cart
        Public Property Items As List(Of CartItem)

        Public Property TaxRate As Decimal = 0D

        Public Sub New()
            Items = New List(Of CartItem)()
        End Sub

        Public Sub AddProduct(product As Product, qty As Integer)
            Dim existing = Items.FirstOrDefault(Function(ci) ci.Product.Id = product.Id)
            If existing Is Nothing Then
                Items.Add(New CartItem With {.Product = product, .Quantity = qty})
            Else
                existing.Quantity += qty
            End If
        End Sub

        Public Sub RemoveProduct(product As Product, qty As Integer)
            Dim existing = Items.FirstOrDefault(Function(ci) ci.Product.Id = product.Id)
            If existing Is Nothing Then Return
            existing.Quantity -= qty
            If existing.Quantity <= 0 Then
                Items.Remove(existing)
            End If
        End Sub

        Public Sub Clear()
            Items.Clear()
        End Sub

        Public ReadOnly Property Subtotal As Decimal
            Get
                Return Items.Sum(Function(ci) ci.Total)
            End Get
        End Property

        Public ReadOnly Property Total As Decimal
            Get
                Dim tax = Subtotal * TaxRate
                Return Subtotal + tax
            End Get
        End Property
    End Class
End Namespace