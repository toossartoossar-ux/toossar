Imports System.Drawing
Imports System.Drawing.Printing
Imports POSApp.Entities

Namespace POSApp.Printing
    Public Class ReceiptPrinter
        Private _cart As Cart

        Public Sub Print(cart As Cart)
            _cart = cart
            Dim pd As New PrintDocument()
            AddHandler pd.PrintPage, AddressOf OnPrintPage
            pd.Print()
        End Sub

        Private Sub OnPrintPage(sender As Object, e As PrintPageEventArgs)
            Dim g = e.Graphics
            Dim y As Integer = 10
            Dim fontTitle As New Font("Segoe UI", 12, FontStyle.Bold)
            Dim font As New Font("Segoe UI", 10, FontStyle.Regular)

            g.DrawString(My.Resources.ReceiptTitle, fontTitle, Brushes.Black, 10, y)
            y += 30

            For Each item In _cart.Items
                Dim line = $"{item.Quantity} x {item.Product.Name} @ {item.Product.Price:C2} = {item.Total:C2}"
                g.DrawString(line, font, Brushes.Black, 10, y)
                y += 22
            Next

            y += 10
            g.DrawString($"{My.Resources.ReceiptSubtotal}: {_cart.Subtotal:C2}", font, Brushes.Black, 10, y)
            y += 22
            g.DrawString($"{My.Resources.ReceiptTotal}: {_cart.Total:C2}", fontTitle, Brushes.Black, 10, y)
            y += 30
            g.DrawString(My.Resources.ReceiptThanks, font, Brushes.Black, 10, y)
        End Sub
    End Class
End Namespace