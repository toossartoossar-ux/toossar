Imports System.Windows.Forms
Imports System.Drawing
Imports System.Globalization
Imports System.Threading
Imports System.Linq
Imports POSApp.Services
Imports POSApp.Entities
Imports POSApp.Printing

Namespace POSApp
    Public Class MainForm
        Inherits Form

        Private languageCombo As ComboBox
        Private barcodeText As TextBox
        Private searchText As TextBox
        Private productsGrid As DataGridView
        Private cartGrid As DataGridView
        Private totalLabel As Label
        Private subtotalLabel As Label
        Private addButton As Button
        Private removeButton As Button
        Private clearButton As Button
        Private checkoutButton As Button
        Private inventory As InventoryService
        Private cart As Cart
        Private receiptPrinter As ReceiptPrinter

        Public Sub New()
            Me.inventory = New InventoryService()
            Me.cart = New Cart()
            Me.receiptPrinter = New ReceiptPrinter()
            Me.InitializeComponent()
            Me.BindProducts()
            Me.ApplyLocalization()
        End Sub

        Private Sub InitializeComponent()
            Me.Text = "POS"
            Me.Size = New Size(1024, 700)
            Me.StartPosition = FormStartPosition.CenterScreen

            languageCombo = New ComboBox() With {
                .DropDownStyle = ComboBoxStyle.DropDownList,
                .Location = New Point(10, 10),
                .Width = 150
            }
            languageCombo.Items.AddRange(New Object() {"العربية", "Français"})
            AddHandler languageCombo.SelectedIndexChanged, AddressOf OnLanguageChanged
            languageCombo.SelectedIndex = 0

            Dim lblBarcode As New Label() With {
                .Location = New Point(10, 50),
                .AutoSize = True,
                .Name = "lblBarcode"
            }
            barcodeText = New TextBox() With {
                .Location = New Point(10, 75),
                .Width = 250
            }
            AddHandler barcodeText.KeyDown, AddressOf OnBarcodeEnter

            Dim lblSearch As New Label() With {
                .Location = New Point(280, 50),
                .AutoSize = True,
                .Name = "lblSearch"
            }
            searchText = New TextBox() With {
                .Location = New Point(280, 75),
                .Width = 250
            }
            AddHandler searchText.TextChanged, AddressOf OnSearchChanged

            Dim lblProducts As New Label() With {
                .Location = New Point(10, 115),
                .AutoSize = True,
                .Name = "lblProducts"
            }
            productsGrid = New DataGridView() With {
                .Location = New Point(10, 140),
                .Size = New Size(520, 480),
                .ReadOnly = True,
                .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                .MultiSelect = False,
                .AutoGenerateColumns = False
            }
            productsGrid.Columns.Add(New DataGridViewTextBoxColumn() With {
                .Name = "colBarcode",
                .HeaderText = "Barcode",
                .DataPropertyName = "Barcode",
                .Width = 120
            })
            productsGrid.Columns.Add(New DataGridViewTextBoxColumn() With {
                .Name = "colName",
                .HeaderText = "Name",
                .DataPropertyName = "DisplayName",
                .Width = 240
            })
            productsGrid.Columns.Add(New DataGridViewTextBoxColumn() With {
                .Name = "colPrice",
                .HeaderText = "Price",
                .DataPropertyName = "Price",
                .Width = 120,
                .DefaultCellStyle = New DataGridViewCellStyle() With {.Format = "C2"}
            })

            addButton = New Button() With {
                .Location = New Point(10, 630),
                .Size = New Size(120, 40)
            }
            AddHandler addButton.Click, AddressOf OnAddToCart

            Dim lblCart As New Label() With {
                .Location = New Point(560, 115),
                .AutoSize = True,
                .Name = "lblCart"
            }
            cartGrid = New DataGridView() With {
                .Location = New Point(560, 140),
                .Size = New Size(440, 400),
                .ReadOnly = True,
                .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                .MultiSelect = False,
                .AutoGenerateColumns = False
            }
            cartGrid.Columns.Add(New DataGridViewTextBoxColumn() With {
                .Name = "colName",
                .HeaderText = "Name",
                .DataPropertyName = "DisplayName",
                .Width = 200
            })
            cartGrid.Columns.Add(New DataGridViewTextBoxColumn() With {
                .Name = "colQty",
                .HeaderText = "Qty",
                .DataPropertyName = "Quantity",
                .Width = 60
            })
            cartGrid.Columns.Add(New DataGridViewTextBoxColumn() With {
                .Name = "colPrice",
                .HeaderText = "Price",
                .DataPropertyName = "Price",
                .Width = 90,
                .DefaultCellStyle = New DataGridViewCellStyle() With {.Format = "C2"}
            })
            cartGrid.Columns.Add(New DataGridViewTextBoxColumn() With {
                .Name = "colTotal",
                .HeaderText = "Total",
                .DataPropertyName = "LineTotal",
                .Width = 90,
                .DefaultCellStyle = New DataGridViewCellStyle() With {.Format = "C2"}
            })

            removeButton = New Button() With {
                .Location = New Point(560, 550),
                .Size = New Size(100, 40)
            }
            AddHandler removeButton.Click, AddressOf OnRemoveItem

            clearButton = New Button() With {
                .Location = New Point(670, 550),
                .Size = New Size(100, 40)
            }
            AddHandler clearButton.Click, AddressOf OnClearCart

            checkoutButton = New Button() With {
                .Location = New Point(780, 550),
                .Size = New Size(220, 40)
            }
            AddHandler checkoutButton.Click, AddressOf OnCheckout

            subtotalLabel = New Label() With {
                .Location = New Point(560, 600),
                .AutoSize = True
            }
            totalLabel = New Label() With {
                .Location = New Point(560, 630),
                .AutoSize = True,
                .Font = New Font(Me.Font, FontStyle.Bold)
            }

            Me.Controls.AddRange(New Control() {
                languageCombo, lblBarcode, barcodeText, lblSearch, searchText,
                lblProducts, productsGrid, addButton, lblCart, cartGrid,
                removeButton, clearButton, checkoutButton, subtotalLabel, totalLabel
            })
        End Sub

        Private Sub BindProducts()
            Dim culture As String = Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName
            Dim list = inventory.GetProducts().Select(Function(p) New With {
                .Id = p.Id,
                .Barcode = p.Barcode,
                .DisplayName = If(culture = "fr", p.NameFr, p.Name),
                .Price = p.Price
            }).ToList()
            productsGrid.DataSource = list
        End Sub

        Private Sub RefreshCartGrid()
            Dim culture As String = Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName
            Dim list = cart.Items.Select(Function(ci) New With {
                .DisplayName = If(culture = "fr", ci.Product.NameFr, ci.Product.Name),
                .Quantity = ci.Quantity,
                .Price = ci.Product.Price,
                .LineTotal = ci.Total
            }).ToList()
            cartGrid.DataSource = Nothing
            cartGrid.DataSource = list
            subtotalLabel.Text = $"{My.Resources.LabelSubtotal}: {cart.Subtotal:C2}"
            totalLabel.Text = $"{My.Resources.LabelTotal}: {cart.Total:C2}"
        End Sub

        Private Sub OnLanguageChanged(sender As Object, e As EventArgs)
            Dim selected As String = languageCombo.SelectedItem.ToString()
            Dim culture As CultureInfo = If(selected.Contains("Fr"), New CultureInfo("fr"), New CultureInfo("ar"))
            Thread.CurrentThread.CurrentUICulture = culture
            Dim isArabic As Boolean = (culture.TwoLetterISOLanguageName = "ar")
            Me.RightToLeft = If(isArabic, RightToLeft.Yes, RightToLeft.No)
            Me.RightToLeftLayout = isArabic
            Me.ApplyLocalization()
            Me.BindProducts()
            Me.RefreshCartGrid()
        End Sub

        Private Sub ApplyLocalization()
            Me.Text = My.Resources.TitlePOS
            Dim lblBarcode = Me.Controls.Find("lblBarcode", True).FirstOrDefault()
            Dim lblSearch = Me.Controls.Find("lblSearch", True).FirstOrDefault()
            Dim lblProducts = Me.Controls.Find("lblProducts", True).FirstOrDefault()
            Dim lblCart = Me.Controls.Find("lblCart", True).FirstOrDefault()

            If lblBarcode IsNot Nothing Then lblBarcode.Text = My.Resources.LabelBarcode
            If lblSearch IsNot Nothing Then lblSearch.Text = My.Resources.LabelSearch
            If lblProducts IsNot Nothing Then lblProducts.Text = My.Resources.LabelProducts
            If lblCart IsNot Nothing Then lblCart.Text = My.Resources.LabelCart

            addButton.Text = My.Resources.BtnAdd
            removeButton.Text = My.Resources.BtnRemove
            clearButton.Text = My.Resources.BtnClear
            checkoutButton.Text = My.Resources.BtnCheckout

            languageCombo.Items(0) = My.Resources.LanguageArabic
            languageCombo.Items(1) = My.Resources.LanguageFrench

            subtotalLabel.Text = $"{My.Resources.LabelSubtotal}: {cart.Subtotal:C2}"
            totalLabel.Text = $"{My.Resources.LabelTotal}: {cart.Total:C2}"
        End Sub

        Private Sub OnSearchChanged(sender As Object, e As EventArgs)
            Dim term As String = searchText.Text.Trim()
            Dim culture As String = Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName
            Dim list = inventory.GetProducts().
                Where(Function(p) If(culture = "fr", p.NameFr, p.Name).
                                  IndexOf(term, StringComparison.CurrentCultureIgnoreCase) >= 0).
                Select(Function(p) New With {
                    .Id = p.Id,
                    .Barcode = p.Barcode,
                    .DisplayName = If(culture = "fr", p.NameFr, p.Name),
                    .Price = p.Price
                }).ToList()
            productsGrid.DataSource = list
        End Sub

        Private Sub OnBarcodeEnter(sender As Object, e As KeyEventArgs)
            If e.KeyCode = Keys.Enter Then
                e.Handled = True
                e.SuppressKeyPress = True
                Dim code = barcodeText.Text.Trim()
                If code.Length = 0 Then Return
                Dim product = inventory.GetProducts().FirstOrDefault(Function(p) p.Barcode = code)
                If product IsNot Nothing Then
                    cart.AddProduct(product, 1)
                    RefreshCartGrid()
                    barcodeText.Clear()
                End If
            End If
        End Sub

        Private Sub OnAddToCart(sender As Object, e As EventArgs)
            If productsGrid.CurrentRow Is Nothing Then Return
            Dim barcode As String = productsGrid.CurrentRow.Cells("colBarcode").Value.ToString()
            Dim product = inventory.GetProducts().FirstOrDefault(Function(p) p.Barcode = barcode)
            If product IsNot Nothing Then
                cart.AddProduct(product, 1)
                RefreshCartGrid()
            End If
        End Sub

        Private Sub OnRemoveItem(sender As Object, e As EventArgs)
            If cart.Items.Count = 0 Then Return
            If cartGrid.CurrentRow Is Nothing Then Return
            Dim displayName As String = cartGrid.CurrentRow.Cells("colName").Value.ToString()
            Dim product = inventory.GetProducts().FirstOrDefault(Function(p) p.Name = displayName OrElse p.NameFr = displayName)
            If product IsNot Nothing Then
                cart.RemoveProduct(product, 1)
                RefreshCartGrid()
            End If
        End Sub

        Private Sub OnClearCart(sender As Object, e As EventArgs)
            cart.Clear()
            RefreshCartGrid()
        End Sub

        Private Sub OnCheckout(sender As Object, e As EventArgs)
            If cart.Items.Count = 0 Then
                MessageBox.Show(My.Resources.MsgCartEmpty, My.Resources.TitlePOS, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            receiptPrinter.Print(cart)
            cart.Clear()
            RefreshCartGrid()
        End Sub
    End Class
End Namespace