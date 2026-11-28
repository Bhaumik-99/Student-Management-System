Imports System.Drawing
Imports System.Windows.Forms

Namespace StudentManagementSystem
    Public Class LoginForm
        Inherits Form
        Private ReadOnly txtUser As New TextBox()
        Private ReadOnly txtPassword As New TextBox()

        Public Sub New()
            Text = "Student Management System | Sign in"
            StartPosition = FormStartPosition.CenterScreen
            Size = New Size(440, 360)
            FormBorderStyle = FormBorderStyle.FixedDialog
            MaximizeBox = False
            BackColor = Color.FromArgb(245, 247, 251)

            Dim heading As New Label With {.Text = "STUDENT MANAGEMENT", .Font = New Font("Segoe UI", 17, FontStyle.Bold), .ForeColor = Color.FromArgb(31, 55, 88), .AutoSize = True, .Location = New Point(72, 35)}
            Controls.Add(heading)
            AddField("Username", txtUser, 105)
            AddField("Password", txtPassword, 165)
            txtPassword.UseSystemPasswordChar = True

            Dim btn As New Button With {.Text = "Sign in", .Location = New Point(115, 235), .Size = New Size(200, 42), .BackColor = Color.FromArgb(37, 99, 235), .ForeColor = Color.White, .FlatStyle = FlatStyle.Flat}
            btn.FlatAppearance.BorderSize = 0
            AddHandler btn.Click, AddressOf SignIn
            Controls.Add(btn)
            Dim hint As New Label With {.Text = "Default login: admin  |  Admin@123", .ForeColor = Color.DimGray, .AutoSize = True, .Location = New Point(105, 290)}
            Controls.Add(hint)
            AcceptButton = btn
        End Sub

        Private Sub AddField(caption As String, field As TextBox, y As Integer)
            Dim lbl As New Label With {.Text = caption, .Location = New Point(65, y), .AutoSize = True, .Font = New Font("Segoe UI", 9, FontStyle.Bold)}
            field.Location = New Point(65, y + 22)
            field.Size = New Size(295, 28)
            field.Font = New Font("Segoe UI", 10)
            Controls.Add(lbl)
            Controls.Add(field)
        End Sub

        Private Sub SignIn(sender As Object, e As EventArgs)
            If Database.Authenticate(txtUser.Text, txtPassword.Text) Then
                Hide()
                Using main As New MainForm(txtUser.Text)
                    main.ShowDialog()
                End Using
                Close()
            Else
                MessageBox.Show("Invalid username or password.", "Sign in failed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End Sub
    End Class
End Namespace
