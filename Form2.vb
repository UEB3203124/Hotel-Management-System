Public Class Form2

    Private Sub ComboBox1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' Add room types
        ComboBox1.Items.Clear()

        ComboBox1.Items.Add("Standard Room")
        ComboBox1.Items.Add("Deluxe Room")
        ComboBox1.Items.Add("Executive Suite")

        ComboBox1.SelectedIndex = -1

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        Dim roomRate As Decimal
        Dim nights As Integer
        Dim roomCharges As Decimal
        Dim serviceCharges As Decimal
        Dim subtotal As Decimal
        Dim vat As Decimal
        Dim finalBill As Decimal

        ' Validate customer name
        If TextBox1.Text.Trim() = "" Then
            MessageBox.Show("Enter Customer Name")
            TextBox1.Focus()
            Exit Sub
        End If

        ' Validate room selection
        If ComboBox1.SelectedIndex = -1 Then
            MessageBox.Show("Select Room Type")
            Exit Sub
        End If

        ' Validate number of nights
        If Not Integer.TryParse(TextBox2.Text, nights) OrElse nights <= 0 Then
            MessageBox.Show("Enter a valid number of nights")
            TextBox2.Focus()
            Exit Sub
        End If

        ' Get room rate
        Select Case Label5.Text

            Case "Standard Room"
                roomRate = 250

            Case "Deluxe Room"
                roomRate = 400

            Case "Executive Suite"
                roomRate = 650

        End Select

        ' Calculate room charges
        roomCharges = roomRate * nights

        ' Calculate additional services
        serviceCharges = 0

        If CheckBox1.Checked Then
            serviceCharges += 80
        End If

        If CheckBox2.Checked Then
            serviceCharges += 50
        End If

        If CheckBox3.Checked Then
            serviceCharges += 150
        End If

        ' Calculate subtotal
        subtotal = roomCharges + serviceCharges

        ' Calculate VAT
        vat = subtotal * 0.12D

        ' Calculate final bill
        finalBill = subtotal + vat

        ' Display results
        Label9.Text = "GH₵ " & roomCharges.ToString("N2")

        Label10.Text = "GH₵ " & serviceCharges.ToString("N2")

        Label11.Text = "GH₵ " & subtotal.ToString("N2")

        Label12.Text = "GH₵ " & vat.ToString("N2")

        Label13.Text = "GH₵ " & finalBill.ToString("N2")

        ' Check VIP category
        If finalBill > 4000 Then

            Label14.Text = "VIP Customer Billing Category"

        Else

            Label14.Text = "Regular Customer"

        End If

        MessageBox.Show("Bill Calculated Successfully")
        Dim loanForm As New Form3()
        loanForm.Show()
        Me.Hide()

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles Button3.Click

        ' Clear customer details
        TextBox2.Clear()
        TextBox2.Clear()

        ComboBox1.SelectedIndex = -1

        CheckBox1.Checked = False
        CheckBox2.Checked = False
        CheckBox3.Checked = False

        ' Reset bill results
        Label9.Text = "GH₵ 0.00"
        Label10.Text = "GH₵ 0.00"
        Label11.Text = "GH₵ 0.00"
        Label12.Text = "GH₵ 0.00"
        Label13.Text = "GH₵ 0.00"
        Label14.Text = ""

    End Sub

End Class