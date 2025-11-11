Imports System

Namespace POSApp.Entities
    Public Class CartItem
        Public Property Product As Product
        Public Property Quantity As Integer

        Public ReadOnly Property Total As Decimal
            Get
                Return Product.Price * Quantity
            End Get
        End Property
    End Class
End Namespace