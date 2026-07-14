<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainForm
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private Sub InitializeComponent()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblProductName = New System.Windows.Forms.Label()
        Me.lblPrice = New System.Windows.Forms.Label()
        Me.lblQuantity = New System.Windows.Forms.Label()
        Me.lblSubTotal = New System.Windows.Forms.Label()
        Me.lblCash = New System.Windows.Forms.Label()
        Me.lblChange = New System.Windows.Forms.Label()
        Me.lblCashierName = New System.Windows.Forms.Label()
        Me.lblDateAndTime = New System.Windows.Forms.Label()
        Me.cboProductName = New System.Windows.Forms.ComboBox()
        Me.txtPrice = New System.Windows.Forms.TextBox()
        Me.txtQuantity = New System.Windows.Forms.TextBox()
        Me.lblSubTotalValue = New System.Windows.Forms.Label()
        Me.txtCash = New System.Windows.Forms.TextBox()
        Me.lblChangeValue = New System.Windows.Forms.Label()
        Me.txtCashierName = New System.Windows.Forms.TextBox()
        Me.txtDateTime = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()

        ' lblTitle
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.Location = New System.Drawing.Point(80, 15)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(280, 24)
        Me.lblTitle.Text = "Onlao School Supply"

        ' lblProductName
        Me.lblProductName.AutoSize = True
        Me.lblProductName.Location = New System.Drawing.Point(30, 60)
        Me.lblProductName.Name = "lblProductName"
        Me.lblProductName.Size = New System.Drawing.Size(90, 13)
        Me.lblProductName.Text = "Product Name :"

        ' cboProductName (DropDown ComboBox)
        Me.cboProductName.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cboProductName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboProductName.FormattingEnabled = True
        Me.cboProductName.Items.AddRange(New Object() {"Bond Paper", "Yellow Pad", "Ballpen", "Pencil", "Scissors"})
        Me.cboProductName.Location = New System.Drawing.Point(160, 57)
        Me.cboProductName.Name = "cboProductName"
        Me.cboProductName.Size = New System.Drawing.Size(200, 21)

        ' lblPrice
        Me.lblPrice.AutoSize = True
        Me.lblPrice.Location = New System.Drawing.Point(30, 95)
        Me.lblPrice.Name = "lblPrice"
        Me.lblPrice.Size = New System.Drawing.Size(40, 13)
        Me.lblPrice.Text = "Price :"

        ' txtPrice
        Me.txtPrice.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtPrice.Location = New System.Drawing.Point(160, 92)
        Me.txtPrice.Name = "txtPrice"
        Me.txtPrice.Size = New System.Drawing.Size(200, 20)

        ' lblQuantity
        Me.lblQuantity.AutoSize = True
        Me.lblQuantity.Location = New System.Drawing.Point(30, 130)
        Me.lblQuantity.Name = "lblQuantity"
        Me.lblQuantity.Size = New System.Drawing.Size(55, 13)
        Me.lblQuantity.Text = "Quantity :"

        ' txtQuantity
        Me.txtQuantity.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtQuantity.Location = New System.Drawing.Point(160, 127)
        Me.txtQuantity.Name = "txtQuantity"
        Me.txtQuantity.Size = New System.Drawing.Size(200, 20)

        ' lblSubTotal
        Me.lblSubTotal.AutoSize = True
        Me.lblSubTotal.Location = New System.Drawing.Point(30, 165)
        Me.lblSubTotal.Name = "lblSubTotal"
        Me.lblSubTotal.Size = New System.Drawing.Size(60, 13)
        Me.lblSubTotal.Text = "Sub-Total :"

        ' lblSubTotalValue
        Me.lblSubTotalValue.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblSubTotalValue.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblSubTotalValue.Location = New System.Drawing.Point(160, 162)
        Me.lblSubTotalValue.Name = "lblSubTotalValue"
        Me.lblSubTotalValue.Size = New System.Drawing.Size(200, 20)
        Me.lblSubTotalValue.Text = ""

        ' lblCash
        Me.lblCash.AutoSize = True
        Me.lblCash.Location = New System.Drawing.Point(30, 200)
        Me.lblCash.Name = "lblCash"
        Me.lblCash.Size = New System.Drawing.Size(38, 13)
        Me.lblCash.Text = "Cash :"

        ' txtCash
        Me.txtCash.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtCash.Location = New System.Drawing.Point(160, 197)
        Me.txtCash.Name = "txtCash"
        Me.txtCash.Size = New System.Drawing.Size(200, 20)

        ' lblChange
        Me.lblChange.AutoSize = True
        Me.lblChange.Location = New System.Drawing.Point(30, 235)
        Me.lblChange.Name = "lblChange"
        Me.lblChange.Size = New System.Drawing.Size(50, 13)
        Me.lblChange.Text = "Change :"

        ' lblChangeValue
        Me.lblChangeValue.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblChangeValue.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblChangeValue.Location = New System.Drawing.Point(160, 232)
        Me.lblChangeValue.Name = "lblChangeValue"
        Me.lblChangeValue.Size = New System.Drawing.Size(200, 20)
        Me.lblChangeValue.Text = ""

        ' lblCashierName
        Me.lblCashierName.AutoSize = True
        Me.lblCashierName.Location = New System.Drawing.Point(30, 270)
        Me.lblCashierName.Name = "lblCashierName"
        Me.lblCashierName.Size = New System.Drawing.Size(90, 13)
        Me.lblCashierName.Text = "Cashier's Name :"

        ' txtCashierName
        Me.txtCashierName.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtCashierName.Location = New System.Drawing.Point(160, 267)
        Me.txtCashierName.Name = "txtCashierName"
        Me.txtCashierName.Size = New System.Drawing.Size(200, 20)

        ' lblDateAndTime
        Me.lblDateAndTime.AutoSize = True
        Me.lblDateAndTime.Location = New System.Drawing.Point(30, 305)
        Me.lblDateAndTime.Name = "lblDateAndTime"
        Me.lblDateAndTime.Size = New System.Drawing.Size(85, 13)
        Me.lblDateAndTime.Text = "Date and Time :"

        ' txtDateTime
        Me.txtDateTime.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtDateTime.Location = New System.Drawing.Point(160, 302)
        Me.txtDateTime.Name = "txtDateTime"
        Me.txtDateTime.Size = New System.Drawing.Size(200, 20)

        ' MainForm
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(420, 345)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.lblProductName)
        Me.Controls.Add(Me.cboProductName)
        Me.Controls.Add(Me.lblPrice)
        Me.Controls.Add(Me.txtPrice)
        Me.Controls.Add(Me.lblQuantity)
        Me.Controls.Add(Me.txtQuantity)
        Me.Controls.Add(Me.lblSubTotal)
        Me.Controls.Add(Me.lblSubTotalValue)
        Me.Controls.Add(Me.lblCash)
        Me.Controls.Add(Me.txtCash)
        Me.Controls.Add(Me.lblChange)
        Me.Controls.Add(Me.lblChangeValue)
        Me.Controls.Add(Me.lblCashierName)
        Me.Controls.Add(Me.txtCashierName)
        Me.Controls.Add(Me.lblDateAndTime)
        Me.Controls.Add(Me.txtDateTime)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable
        Me.MaximizeBox = True
        Me.MinimumSize = New System.Drawing.Size(436, 384)
        Me.Name = "MainForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Onlao School Supply"
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents lblProductName As System.Windows.Forms.Label
    Friend WithEvents lblPrice As System.Windows.Forms.Label
    Friend WithEvents lblQuantity As System.Windows.Forms.Label
    Friend WithEvents lblSubTotal As System.Windows.Forms.Label
    Friend WithEvents lblCash As System.Windows.Forms.Label
    Friend WithEvents lblChange As System.Windows.Forms.Label
    Friend WithEvents lblCashierName As System.Windows.Forms.Label
    Friend WithEvents lblDateAndTime As System.Windows.Forms.Label
    Friend WithEvents cboProductName As System.Windows.Forms.ComboBox
    Friend WithEvents txtPrice As System.Windows.Forms.TextBox
    Friend WithEvents txtQuantity As System.Windows.Forms.TextBox
    Friend WithEvents lblSubTotalValue As System.Windows.Forms.Label
    Friend WithEvents txtCash As System.Windows.Forms.TextBox
    Friend WithEvents lblChangeValue As System.Windows.Forms.Label
    Friend WithEvents txtCashierName As System.Windows.Forms.TextBox
    Friend WithEvents txtDateTime As System.Windows.Forms.TextBox

End Class
