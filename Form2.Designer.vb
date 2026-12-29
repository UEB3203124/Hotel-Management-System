<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        TextBox1 = New TextBox()
        Label5 = New Label()
        ComboBox1 = New ComboBox()
        Label6 = New Label()
        TextBox2 = New TextBox()
        Label7 = New Label()
        CheckBox1 = New CheckBox()
        CheckBox2 = New CheckBox()
        CheckBox3 = New CheckBox()
        Label8 = New Label()
        Label9 = New Label()
        Label10 = New Label()
        Label11 = New Label()
        Label12 = New Label()
        Label13 = New Label()
        Button2 = New Button()
        Button3 = New Button()
        Label14 = New Label()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.MidnightBlue
        Label1.Font = New Font("Segoe UI", 36F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.ControlLightLight
        Label1.Location = New Point(-6, -2)
        Label1.Name = "Label1"
        Label1.Size = New Size(570, 130)
        Label1.TabIndex = 0
        Label1.Text = "HOTEL BILLING SYSTEM" & vbCrLf & vbCrLf
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.MidnightBlue
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = SystemColors.ControlLightLight
        Label2.Location = New Point(88, 79)
        Label2.Name = "Label2"
        Label2.Size = New Size(277, 21)
        Label2.TabIndex = 1
        Label2.Text = "CUSTOMER ACCOMADATION BILLING"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(22, 128)
        Label3.Name = "Label3"
        Label3.Size = New Size(192, 25)
        Label3.TabIndex = 2
        Label3.Text = "CUSTOMER DETAILS"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(23, 162)
        Label4.Name = "Label4"
        Label4.Size = New Size(123, 20)
        Label4.TabIndex = 3
        Label4.Text = "Customer Name"
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(27, 185)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(523, 23)
        TextBox1.TabIndex = 4
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(22, 220)
        Label5.Name = "Label5"
        Label5.Size = New Size(88, 20)
        Label5.TabIndex = 5
        Label5.Text = "Room Type"
        ' 
        ' ComboBox1
        ' 
        ComboBox1.FormattingEnabled = True
        ComboBox1.Location = New Point(27, 243)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(523, 23)
        ComboBox1.TabIndex = 6
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(22, 278)
        Label6.Name = "Label6"
        Label6.Size = New Size(137, 20)
        Label6.TabIndex = 7
        Label6.Text = "Number of Nights"
        ' 
        ' TextBox2
        ' 
        TextBox2.Location = New Point(27, 301)
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(519, 23)
        TextBox2.TabIndex = 8
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(22, 327)
        Label7.Name = "Label7"
        Label7.Size = New Size(218, 25)
        Label7.TabIndex = 9
        Label7.Text = "ADDITIONAL SERVICES"
        ' 
        ' CheckBox1
        ' 
        CheckBox1.AutoSize = True
        CheckBox1.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        CheckBox1.Location = New Point(22, 355)
        CheckBox1.Name = "CheckBox1"
        CheckBox1.Size = New Size(144, 24)
        CheckBox1.TabIndex = 10
        CheckBox1.Text = "Breakfast -GHS80"
        CheckBox1.UseVisualStyleBackColor = True
        ' 
        ' CheckBox2
        ' 
        CheckBox2.AutoSize = True
        CheckBox2.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        CheckBox2.Location = New Point(23, 385)
        CheckBox2.Name = "CheckBox2"
        CheckBox2.Size = New Size(192, 24)
        CheckBox2.TabIndex = 11
        CheckBox2.Text = "Laundry Services -GHS50"
        CheckBox2.UseVisualStyleBackColor = True
        ' 
        ' CheckBox3
        ' 
        CheckBox3.AutoSize = True
        CheckBox3.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        CheckBox3.Location = New Point(22, 415)
        CheckBox3.Name = "CheckBox3"
        CheckBox3.Size = New Size(180, 24)
        CheckBox3.TabIndex = 12
        CheckBox3.Text = "Airpot Pickup -GHS150"
        CheckBox3.UseVisualStyleBackColor = True
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(27, 442)
        Label8.Name = "Label8"
        Label8.Size = New Size(153, 25)
        Label8.TabIndex = 13
        Label8.Text = "BILL SUMMARY"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(21, 467)
        Label9.Name = "Label9"
        Label9.Size = New Size(508, 15)
        Label9.TabIndex = 14
        Label9.Text = "Room Charges                                                                                                                            GHS0.00" & vbCrLf
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(16, 492)
        Label10.Name = "Label10"
        Label10.Size = New Size(513, 15)
        Label10.TabIndex = 15
        Label10.Text = "Additional Service Charges                                                                                                       GHS0.00"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Location = New Point(21, 521)
        Label11.Name = "Label11"
        Label11.Size = New Size(508, 15)
        Label11.TabIndex = 16
        Label11.Text = "Subtotal                                                                                                                                       GHS0.00"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Location = New Point(12, 550)
        Label12.Name = "Label12"
        Label12.Size = New Size(517, 15)
        Label12.TabIndex = 17
        Label12.Text = "VAT(12%)                                                                                                                                        GHS0.00"
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Location = New Point(6, 575)
        Label13.Name = "Label13"
        Label13.Size = New Size(523, 15)
        Label13.TabIndex = 18
        Label13.Text = "Final Bills                                                                                                                                           GHS0.00"
        ' 
        ' Button2
        ' 
        Button2.BackColor = Color.DarkKhaki
        Button2.ForeColor = SystemColors.ControlLightLight
        Button2.Location = New Point(88, 634)
        Button2.Name = "Button2"
        Button2.Size = New Size(119, 44)
        Button2.TabIndex = 20
        Button2.Text = "CALCULATE"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' Button3
        ' 
        Button3.BackColor = Color.Maroon
        Button3.ForeColor = SystemColors.ControlLightLight
        Button3.Location = New Point(307, 634)
        Button3.Name = "Button3"
        Button3.Size = New Size(110, 44)
        Button3.TabIndex = 21
        Button3.Text = "CLEAR"
        Button3.UseVisualStyleBackColor = False
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.BackColor = Color.MidnightBlue
        Label14.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label14.ForeColor = SystemColors.ControlLightLight
        Label14.Location = New Point(88, 590)
        Label14.Name = "Label14"
        Label14.Size = New Size(329, 25)
        Label14.TabIndex = 22
        Label14.Text = "VIP CUSTOMER BILLING CATEGORY"
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Bisque
        ClientSize = New Size(566, 679)
        Controls.Add(Label14)
        Controls.Add(Button3)
        Controls.Add(Button2)
        Controls.Add(Label13)
        Controls.Add(Label12)
        Controls.Add(Label11)
        Controls.Add(Label10)
        Controls.Add(Label9)
        Controls.Add(Label8)
        Controls.Add(CheckBox3)
        Controls.Add(CheckBox2)
        Controls.Add(CheckBox1)
        Controls.Add(Label7)
        Controls.Add(TextBox2)
        Controls.Add(Label6)
        Controls.Add(ComboBox1)
        Controls.Add(Label5)
        Controls.Add(TextBox1)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Name = "Form2"
        Text = "Form2"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents Label6 As Label
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents CheckBox2 As CheckBox
    Friend WithEvents CheckBox3 As CheckBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Label14 As Label
End Class
