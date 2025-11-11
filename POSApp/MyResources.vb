Imports System.Resources
Imports System.Globalization

Namespace My
    Public NotInheritable Class Resources
        Private Shared ReadOnly rm As New ResourceManager("Resources.Resources", GetType(Resources).Assembly)

        Public Shared ReadOnly Property TitlePOS As String
            Get
                Return rm.GetString("TitlePOS", CultureInfo.CurrentUICulture)
            End Get
        End Property
        Public Shared ReadOnly Property LabelBarcode As String
            Get
                Return rm.GetString("LabelBarcode", CultureInfo.CurrentUICulture)
            End Get
        End Property
        Public Shared ReadOnly Property LabelSearch As String
            Get
                Return rm.GetString("LabelSearch", CultureInfo.CurrentUICulture)
            End Get
        End Property
        Public Shared ReadOnly Property LabelProducts As String
            Get
                Return rm.GetString("LabelProducts", CultureInfo.CurrentUICulture)
            End Get
        End Property
        Public Shared ReadOnly Property LabelCart As String
            Get
                Return rm.GetString("LabelCart", CultureInfo.CurrentUICulture)
            End Get
        End Property
        Public Shared ReadOnly Property LabelSubtotal As String
            Get
                Return rm.GetString("LabelSubtotal", CultureInfo.CurrentUICulture)
            End Get
        End Property
        Public Shared ReadOnly Property LabelTotal As String
            Get
                Return rm.GetString("LabelTotal", CultureInfo.CurrentUICulture)
            End Get
        End Property

        Public Shared ReadOnly Property BtnAdd As String
            Get
                Return rm.GetString("BtnAdd", CultureInfo.CurrentUICulture)
            End Get
        End Property
        Public Shared ReadOnly Property BtnRemove As String
            Get
                Return rm.GetString("BtnRemove", CultureInfo.CurrentUICulture)
            End Get
        End Property
        Public Shared ReadOnly Property BtnClear As String
            Get
                Return rm.GetString("BtnClear", CultureInfo.CurrentUICulture)
            End Get
        End Property
        Public Shared ReadOnly Property BtnCheckout As String
            Get
                Return rm.GetString("BtnCheckout", CultureInfo.CurrentUICulture)
            End Get
        End Property

        Public Shared ReadOnly Property LanguageArabic As String
            Get
                Return rm.GetString("LanguageArabic", CultureInfo.CurrentUICulture)
            End Get
        End Property
        Public Shared ReadOnly Property LanguageFrench As String
            Get
                Return rm.GetString("LanguageFrench", CultureInfo.CurrentUICulture)
            End Get
        End Property

        Public Shared ReadOnly Property MsgCartEmpty As String
            Get
                Return rm.GetString("MsgCartEmpty", CultureInfo.CurrentUICulture)
            End Get
        End Property

        Public Shared ReadOnly Property ReceiptTitle As String
            Get
                Return rm.GetString("ReceiptTitle", CultureInfo.CurrentUICulture)
            End Get
        End Property
        Public Shared ReadOnly Property ReceiptSubtotal As String
            Get
                Return rm.GetString("ReceiptSubtotal", CultureInfo.CurrentUICulture)
            End Get
        End Property
        Public Shared ReadOnly Property ReceiptTotal As String
            Get
                Return rm.GetString("ReceiptTotal", CultureInfo.CurrentUICulture)
            End Get
        End Property
        Public Shared ReadOnly Property ReceiptThanks As String
            Get
                Return rm.GetString("ReceiptThanks", CultureInfo.CurrentUICulture)
            End Get
        End Property
    End Class
End Namespace