Imports System.Windows.Forms

Public Class MainForm

    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Default cashier name
        txtCashierName.Text = "Maria Christina Onlao"
        ' Default date and time
        txtDateTime.Text = "7/14/2026"
    End Sub

    Private Sub cboProductName_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboProductName.SelectedIndexChanged
        ' Auto-fill price based on selected product
        Select Case cboProductName.SelectedIndex
            Case 0 ' Bond Paper
                txtPrice.Text = "20.00"
            Case 1 ' Yellow Pad
                txtPrice.Text = "35.00"
            Case 2 ' Ballpen
                txtPrice.Text = "12.00"
            Case 3 ' Pencil
                txtPrice.Text = "10.00"
            Case 4 ' Scissors
                txtPrice.Text = "45.00"
            Case Else
                txtPrice.Text = ""
        End Select
        ComputeSubTotal()
    End Sub

    Private Sub txtQuantity_TextChanged(sender As Object, e As EventArgs) Handles txtQuantity.TextChanged
        ComputeSubTotal()
    End Sub

    Private Sub txtCash_TextChanged(sender As Object, e As EventArgs) Handles txtCash.TextChanged
        ComputeChange()
    End Sub

    Private Sub ComputeSubTotal()
        Dim price As Decimal
        Dim quantity As Integer

        If Decimal.TryParse(txtPrice.Text, price) AndAlso Integer.TryParse(txtQuantity.Text, quantity) Then
            Dim subTotal As Decimal = price * quantity
            lblSubTotalValue.Text = subTotal.ToString("N2")
            ComputeChange()
        Else
            lblSubTotalValue.Text = ""
            lblChangeValue.Text = ""
        End If
    End Sub

    Private Sub ComputeChange()
        Dim cash As Decimal
        Dim subTotal As Decimal

        If Decimal.TryParse(txtCash.Text, cash) AndAlso Decimal.TryParse(lblSubTotalValue.Text, subTotal) Then
            Dim change As Decimal = cash - subTotal
            lblChangeValue.Text = change.ToString("N2")
        Else
            lblChangeValue.Text = ""
        End If
    End Sub

End Class
