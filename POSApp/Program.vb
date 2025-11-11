Imports System
Imports System.Windows.Forms
Imports System.Globalization
Imports System.Threading

Namespace POSApp
    Module Program
        <STAThread()>
        Sub Main()
            Application.EnableVisualStyles()
            Application.SetCompatibleTextRenderingDefault(False)
            Thread.CurrentThread.CurrentUICulture = New CultureInfo("ar")
            Application.Run(New MainForm())
        End Sub
    End Module
End Namespace