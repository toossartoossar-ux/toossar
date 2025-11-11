Imports POSApp.Entities

Namespace POSApp.Services
    Public Class InventoryService
        Private ReadOnly _products As List(Of Product)

        Public Sub New()
            _products = New List(Of Product) From {
                New Product With {.Id = 1, .Barcode = "1001", .Name = "تفاح", .NameFr = "Pomme", .Price = 2.5D},
                New Product With {.Id = 2, .Barcode = "1002", .Name = "خبز", .NameFr = "Pain", .Price = 1.2D},
                New Product With {.Id = 3, .Barcode = "1003", .Name = "حليب", .NameFr = "Lait", .Price = 3.0D},
                New Product With {.Id = 4, .Barcode = "1004", .Name = "ماء", .NameFr = "Eau", .Price = 0.8D}
            }
        End Sub

        Public Function GetProducts() As List(Of Product)
            Return _products
        End Function
    End Class
End Namespace