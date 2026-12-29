Public Class Form3
    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    End Sub
    Private Sub Label12_Click(sender As Object, e As EventArgs) Handles Label12.Click
        Dim salary As Decimal
        Dim loanAmount As Decimal
        Dim yearsEmployed As Integer

        Dim interestRate As Decimal = 0.1D
        Dim repaymentYears As Integer = 3

        Dim totalInterest As Decimal
        Dim totalRepayment As Decimal
        Dim monthlyRepayment As Decimal

        ' Validate employee name
        If TextBox1.Text.Trim() = "" Then
            MessageBox.Show("Enter Employee Name")
            TextBox1.Focus()
            Exit Sub
        End If

        ' Validate salary
        If Not Decimal.TryParse(TextBox2.Text, salary) OrElse salary <= 0 Then
            MessageBox.Show("Enter a valid monthly salary")
            Exit Sub
        End If

        ' Validate employment years
        If Not Integer.TryParse(TextBox3.Text, yearsEmployed) OrElse yearsEmployed < 0 Then
            MessageBox.Show("Enter valid years of employment")
            Exit Sub
        End If

        ' Validate loan amount
        If Not Decimal.TryParse(TextBox4.Text, loanAmount) OrElse loanAmount <= 0 Then
            MessageBox.Show("Enter a valid loan amount")
            Exit Sub
        End If

        ' Check eligibility
        If yearsEmployed < 2 OrElse loanAmount > salary * 12 Then

            Button3.Text = "NOT ELIGIBLE"
            Label11.Text = "GH₵ 0.00"
            Label12.Text = "GH₵ 0.00"

            MessageBox.Show("Employee does not qualify for the loan.")
            Exit Sub

        End If

        ' Calculate simple interest
        totalInterest = loanAmount * interestRate * repaymentYears

        ' Calculate total repayment
        totalRepayment = loanAmount + totalInterest

        ' Calculate monthly repayment
        monthlyRepayment = totalRepayment / (repaymentYears * 12)

        ' Display results
        Label11.Text = "GH₵ " & monthlyRepayment.ToString("N2")

        Label12.Text = "GH₵ " & totalRepayment.ToString("N2")

        Button3.Text = "ELIGIBLE"

        MessageBox.Show("Loan Calculation Successful!")

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        TextBox1.Clear()
        TextBox2.Clear()
        TextBox3.Clear()
        TextBox4.Clear()

        Label11.Text = "GH₵ 0.00"
        Label12.Text = "GH₵ 0.00"
        Button3.Text = ""

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dashboard.Show()
        Me.Close()
    End Sub

    Private Sub Label13_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim salary As Decimal
        Dim loanAmount As Decimal
        Dim years As Integer

        If Not Decimal.TryParse(TextBox2.Text, salary) OrElse salary <= 0 Then
            MessageBox.Show("Enter a valid salary")
            Exit Sub
        End If

        If Not Integer.TryParse(TextBox3.Text, years) OrElse years < 0 Then
            MessageBox.Show("Enter valid years of employment")
            Exit Sub
        End If

        If Not Decimal.TryParse(TextBox4.Text, loanAmount) OrElse loanAmount <= 0 Then
            MessageBox.Show("Enter a valid loan amount")
            Exit Sub
        End If

        If years < 2 OrElse loanAmount > salary * 12 Then
            MessageBox.Show("Employee is not eligible.")
            Exit Sub
        End If

        Dim totalInterest As Decimal = loanAmount * 0.1D * 3
        Dim totalRepayment As Decimal = loanAmount + totalInterest
        Dim monthlyRepayment As Decimal = totalRepayment / 36

        MessageBox.Show("ELIGIBLE FOR LOAN" & vbCrLf &
                        "Total Repayment: GHS " & totalRepayment.ToString("N2") & vbCrLf &
                        "Monthly Repayment: GHS" & monthlyRepayment.ToString("N2"))

    End Sub
End Class