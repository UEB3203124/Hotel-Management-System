Imports System.Security.Cryptography.X509Certificates

Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs)
        ' Hide password characters
        TextBox2.UseSystemPasswordChar = True

    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles Button1.Click

        ' Check username and password
        If TextBox1.Text = "admin" AndAlso TextBox2.Text = "hotel300" Then

            MessageBox.Show("Login Successful!", "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information)


            ' Open Dashboard
            Dim dashboard As New Dashboard()
            dashboard.Show()

            Me.Hide()

        Else

            MessageBox.Show("Invalid Login Credentials",
                            "Login Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

            TextBox2.Clear()
            TextBox1.Focus()

        End If

        End Sub

        Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles Button2.Click

            ' Close application
            Application.Exit()
        End Sub

        Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

        End Sub

        Private Sub Form1_Load_1(sender As Object, e As EventArgs) Handles MyBase.Load

        End Sub

        Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        End Sub
    End Class
