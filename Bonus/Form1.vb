Imports System.Globalization
Imports System.IO
Imports System.Linq

Public Class Form1
    Private prices As New List(Of Decimal) From {
   50D, 300D, 120D, 90D, 200D, 500D, 1000D, 80D
}

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lstPrices.Items.Clear()
        For Each price In prices
            lstPrices.Items.Add(price.ToString("C", New CultureInfo("en-PH")))
        Next
    End Sub


    Private Sub btnFilterSort_Click(sender As Object, e As EventArgs) Handles btnFilterSort.Click
        lstFiltered.Items.Clear()

        Dim result = prices.
            Where(Function(p) p > 100D).
            OrderBy(Function(p) p)

        For Each price In result
            lstFiltered.Items.Add(price.ToString("C", New CultureInfo("en-PH")))
        Next
    End Sub
End Class
