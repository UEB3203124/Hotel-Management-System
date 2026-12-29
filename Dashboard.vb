
Public Class Dashboard
    Private Sub frmDashboard_Load(Sender As Object, e As EventArgs) Handles MyBase.Load
        Label3.Text = "Welcome to Hotel Management System"
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        ' Open Hotel Billing Button
        Dim billing As New Form2()
        billing.Show()
        Me.Hide()

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        ' Open Employee Loan Button
        Dim loan As New Form3()
        loan.Show()
        Me.Hide()

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs)

        ' Logout Button
        Form1.Show()
        Me.Close()

    End Sub
End Class
