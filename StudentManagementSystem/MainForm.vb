Imports Microsoft.Data.Sqlite
Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

Namespace StudentManagementSystem
    Public Class MainForm
        Inherits Form
        Private ReadOnly userName As String
        Private ReadOnly tabs As New TabControl With {.Dock = DockStyle.Fill}
        Private ReadOnly studentGrid As New DataGridView()
        Private ReadOnly attendanceGrid As New DataGridView()
        Private ReadOnly marksGrid As New DataGridView()
        Private ReadOnly feesGrid As New DataGridView()
        Private ReadOnly txtSearch As New TextBox()
        Private ReadOnly txtAdmission As New TextBox()
        Private ReadOnly txtFirst As New TextBox()
        Private ReadOnly txtLast As New TextBox()
        Private ReadOnly txtEmail As New TextBox()
        Private ReadOnly txtPhone As New TextBox()
        Private ReadOnly txtCourse As New TextBox()
        Private ReadOnly txtSemester As New NumericUpDown With {.Minimum = 1, .Maximum = 12, .Value = 1}
        Private ReadOnly cmbGender As New ComboBox()
        Private ReadOnly txtAddress As New TextBox()
        Private selectedStudentId As Integer = 0

        Public Sub New(loginName As String)
            userName = loginName
            Text = "Student Management System"
            WindowState = FormWindowState.Maximized
            MinimumSize = New Size(1050, 680)
            BackColor = Color.FromArgb(245, 247, 251)

            Dim header As New Panel With {.Dock = DockStyle.Top, .Height = 70, .BackColor = Color.FromArgb(25, 45, 74)}
            Dim title As New Label With {.Text = "Student Management System", .ForeColor = Color.White, .Font = New Font("Segoe UI", 18, FontStyle.Bold), .AutoSize = True, .Location = New Point(22, 17)}
            Dim welcome As New Label With {.Text = "Signed in: " & userName, .ForeColor = Color.WhiteSmoke, .AutoSize = True, .Anchor = AnchorStyles.Top Or AnchorStyles.Right, .Location = New Point(850, 27)}
            header.Controls.Add(title)
            header.Controls.Add(welcome)
            Controls.Add(tabs)
            Controls.Add(header)

            BuildStudentsTab()
            BuildAttendanceTab()
            BuildMarksTab()
            BuildFeesTab()
            RefreshAll()
        End Sub

        Private Function MakeTab(name As String) As TabPage
            Dim page As New TabPage(name) With {.BackColor = Color.FromArgb(245, 247, 251), .Padding = New Padding(12)}
            tabs.TabPages.Add(page)
            Return page
        End Function

        Private Sub StyleGrid(grid As DataGridView)
            grid.Dock = DockStyle.Fill
            grid.ReadOnly = True
            grid.AllowUserToAddRows = False
            grid.AllowUserToDeleteRows = False
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            grid.MultiSelect = False
            grid.BackgroundColor = Color.White
            grid.BorderStyle = BorderStyle.None
            grid.RowHeadersVisible = False
            grid.Font = New Font("Segoe UI", 9)
        End Sub

        Private Sub BuildStudentsTab()
            Dim page = MakeTab("Students")
            Dim layout As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 3}
            layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 58))
            layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 180))
            layout.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
            page.Controls.Add(layout)

            Dim searchPanel As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .Padding = New Padding(4), .WrapContents = False}
            txtSearch.Width = 260
            txtSearch.PlaceholderText = "Search name, admission no, course..."
            AddHandler txtSearch.TextChanged, Sub() LoadStudents()
            searchPanel.Controls.Add(txtSearch)
            searchPanel.Controls.Add(MakeButton("New / Clear", Sub() ClearStudentForm()))
            searchPanel.Controls.Add(MakeButton("Save Student", Sub() SaveStudent()))
            searchPanel.Controls.Add(MakeButton("Delete Selected", Sub() DeleteStudent()))
            searchPanel.Controls.Add(MakeButton("Refresh", Sub() LoadStudents()))
            layout.Controls.Add(searchPanel, 0, 0)

            Dim form As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 4, .RowCount = 3, .Padding = New Padding(5)}
            For i = 1 To 3
                form.RowStyles.Add(New RowStyle(SizeType.Percent, 33.33F))
            Next
            For i = 1 To 4
                form.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25))
            Next
            AddEditor(form, "Admission No *", txtAdmission, 0, 0)
            AddEditor(form, "First Name *", txtFirst, 1, 0)
            AddEditor(form, "Last Name *", txtLast, 2, 0)
            cmbGender.Items.AddRange(New Object() {"Male", "Female", "Other"})
            AddEditor(form, "Gender", cmbGender, 3, 0)
            AddEditor(form, "Email", txtEmail, 0, 1)
            AddEditor(form, "Phone", txtPhone, 1, 1)
            AddEditor(form, "Course", txtCourse, 2, 1)
            AddEditor(form, "Semester", txtSemester, 3, 1)
            AddEditor(form, "Address", txtAddress, 0, 2, 3)
            layout.Controls.Add(form, 0, 1)
            StyleGrid(studentGrid)
            AddHandler studentGrid.SelectionChanged, AddressOf StudentSelected
            layout.Controls.Add(studentGrid, 0, 2)
        End Sub

        Private Sub AddEditor(panel As TableLayoutPanel, caption As String, control As Control, col As Integer, row As Integer, Optional span As Integer = 1)
            Dim host As New Panel With {.Dock = DockStyle.Fill, .Padding = New Padding(3)}
            Dim lbl As New Label With {.Text = caption, .Dock = DockStyle.Top, .Height = 20, .Font = New Font("Segoe UI", 8, FontStyle.Bold)}
            control.Dock = DockStyle.Top
            control.Height = 27
            If TypeOf control Is TextBox Then DirectCast(control, TextBox).Font = New Font("Segoe UI", 9)
            host.Controls.Add(control)
            host.Controls.Add(lbl)
            panel.Controls.Add(host, col, row)
            If span > 1 Then panel.SetColumnSpan(host, span)
        End Sub

        Private Function MakeButton(caption As String, action As Action) As Button
            Dim b As New Button With {.Text = caption, .Width = 135, .Height = 34, .BackColor = Color.FromArgb(37, 99, 235), .ForeColor = Color.White, .FlatStyle = FlatStyle.Flat, .Margin = New Padding(5)}
            b.FlatAppearance.BorderSize = 0
            AddHandler b.Click, Sub() action()
            Return b
        End Function

        Private Sub BuildAttendanceTab()
            Dim page = MakeTab("Attendance")
            Dim panel As New FlowLayoutPanel With {.Dock = DockStyle.Top, .Height = 48}
            panel.Controls.Add(MakeButton("Mark Present", Sub() MarkAttendance("Present")))
            panel.Controls.Add(MakeButton("Mark Absent", Sub() MarkAttendance("Absent")))
            panel.Controls.Add(MakeButton("Mark Late", Sub() MarkAttendance("Late")))
            panel.Controls.Add(MakeButton("Refresh", Sub() LoadAttendance()))
            StyleGrid(attendanceGrid)
            page.Controls.Add(attendanceGrid)
            page.Controls.Add(panel)
        End Sub

        Private Sub BuildMarksTab()
            Dim page = MakeTab("Marks")
            Dim panel As New FlowLayoutPanel With {.Dock = DockStyle.Top, .Height = 48}
            panel.Controls.Add(MakeButton("Add Sample Mark", Sub() AddMark()))
            panel.Controls.Add(MakeButton("Refresh", Sub() LoadMarks()))
            StyleGrid(marksGrid)
            page.Controls.Add(marksGrid)
            page.Controls.Add(panel)
        End Sub

        Private Sub BuildFeesTab()
            Dim page = MakeTab("Fees")
            Dim panel As New FlowLayoutPanel With {.Dock = DockStyle.Top, .Height = 48}
            panel.Controls.Add(MakeButton("Add Fee Record", Sub() AddFee()))
            panel.Controls.Add(MakeButton("Record Payment", Sub() RecordPayment()))
            panel.Controls.Add(MakeButton("Refresh", Sub() LoadFees()))
            StyleGrid(feesGrid)
            page.Controls.Add(feesGrid)
            page.Controls.Add(panel)
        End Sub

        Private Sub RefreshAll()
            LoadStudents()
            LoadAttendance()
            LoadMarks()
            LoadFees()
        End Sub

        Private Sub LoadStudents()
            Using con = Database.GetConnection()
                con.Open()
                Using cmd As New SqliteCommand("SELECT Id, AdmissionNo, FirstName, LastName, Gender, DateOfBirth, Email, Phone, Course, Semester, Address FROM Students WHERE AdmissionNo LIKE $q OR FirstName LIKE $q OR LastName LIKE $q OR Course LIKE $q ORDER BY Id DESC", con)
                    cmd.Parameters.AddWithValue("$q", "%" & txtSearch.Text.Trim() & "%")
                    Dim dt As New DataTable()
                    Using reader = cmd.ExecuteReader()
                        dt.Load(reader)
                    End Using
                    studentGrid.DataSource = dt
                    If studentGrid.Columns.Contains("Id") Then studentGrid.Columns("Id").Visible = False
                End Using
            End Using
        End Sub

        Private Sub StudentSelected(sender As Object, e As EventArgs)
            If studentGrid.CurrentRow Is Nothing OrElse studentGrid.CurrentRow.DataBoundItem Is Nothing Then Return
            Try
                Dim r = studentGrid.CurrentRow
                selectedStudentId = Convert.ToInt32(r.Cells("Id").Value)
                txtAdmission.Text = Convert.ToString(r.Cells("AdmissionNo").Value)
                txtFirst.Text = Convert.ToString(r.Cells("FirstName").Value)
                txtLast.Text = Convert.ToString(r.Cells("LastName").Value)
                cmbGender.Text = Convert.ToString(r.Cells("Gender").Value)
                txtEmail.Text = Convert.ToString(r.Cells("Email").Value)
                txtPhone.Text = Convert.ToString(r.Cells("Phone").Value)
                txtCourse.Text = Convert.ToString(r.Cells("Course").Value)
                txtSemester.Value = Math.Max(1, Math.Min(12, Convert.ToInt32(If(IsDBNull(r.Cells("Semester").Value), 1, r.Cells("Semester").Value))))
                txtAddress.Text = Convert.ToString(r.Cells("Address").Value)
            Catch
            End Try
        End Sub

        Private Sub ClearStudentForm()
            selectedStudentId = 0
            txtAdmission.Clear()
            txtFirst.Clear()
            txtLast.Clear()
            cmbGender.SelectedIndex = -1
            txtEmail.Clear()
            txtPhone.Clear()
            txtCourse.Clear()
            txtSemester.Value = 1
            txtAddress.Clear()
            studentGrid.ClearSelection()
            txtAdmission.Focus()
        End Sub

        Private Sub SaveStudent()
            If String.IsNullOrWhiteSpace(txtAdmission.Text) OrElse String.IsNullOrWhiteSpace(txtFirst.Text) OrElse String.IsNullOrWhiteSpace(txtLast.Text) Then
                MessageBox.Show("Admission number, first name and last name are required.")
                Return
            End If
            Try
                Using con = Database.GetConnection()
                    con.Open()
                    Dim sql As String
                    If selectedStudentId = 0 Then
                        sql = "INSERT INTO Students(AdmissionNo,FirstName,LastName,Gender,Email,Phone,Course,Semester,Address) VALUES($a,$f,$l,$g,$e,$p,$c,$s,$ad)"
                    Else
                        sql = "UPDATE Students SET AdmissionNo=$a,FirstName=$f,LastName=$l,Gender=$g,Email=$e,Phone=$p,Course=$c,Semester=$s,Address=$ad WHERE Id=$id"
                    End If
                    Using cmd As New SqliteCommand(sql, con)
                        BindStudent(cmd)
                        If selectedStudentId <> 0 Then cmd.Parameters.AddWithValue("$id", selectedStudentId)
                        cmd.ExecuteNonQuery()
                    End Using
                End Using
                MessageBox.Show("Student record saved successfully.")
                ClearStudentForm()
                LoadStudents()
            Catch ex As SqliteException
                MessageBox.Show("Could not save student. Check that the admission number is unique." & Environment.NewLine & ex.Message)
            End Try
        End Sub

        Private Sub BindStudent(cmd As SqliteCommand)
            cmd.Parameters.AddWithValue("$a", txtAdmission.Text.Trim())
            cmd.Parameters.AddWithValue("$f", txtFirst.Text.Trim())
            cmd.Parameters.AddWithValue("$l", txtLast.Text.Trim())
            cmd.Parameters.AddWithValue("$g", cmbGender.Text)
            cmd.Parameters.AddWithValue("$e", txtEmail.Text.Trim())
            cmd.Parameters.AddWithValue("$p", txtPhone.Text.Trim())
            cmd.Parameters.AddWithValue("$c", txtCourse.Text.Trim())
            cmd.Parameters.AddWithValue("$s", Convert.ToInt32(txtSemester.Value))
            cmd.Parameters.AddWithValue("$ad", txtAddress.Text.Trim())
        End Sub

        Private Sub DeleteStudent()
            If selectedStudentId = 0 Then
                MessageBox.Show("Select a student first.")
                Return
            End If
            If MessageBox.Show("Delete this student and related attendance, marks and fees?", "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return
            Using con = Database.GetConnection()
                con.Open()
                Using cmd As New SqliteCommand("PRAGMA foreign_keys=ON; DELETE FROM Students WHERE Id=$id", con)
                    cmd.Parameters.AddWithValue("$id", selectedStudentId)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            ClearStudentForm()
            RefreshAll()
        End Sub

        Private Function SelectedId() As Integer
            If studentGrid.CurrentRow Is Nothing Then Return 0
            Return Convert.ToInt32(studentGrid.CurrentRow.Cells("Id").Value)
        End Function

        Private Sub MarkAttendance(status As String)
            Dim sid = SelectedId()
            If sid = 0 Then
                MessageBox.Show("Select a student in the Students tab first.")
                Return
            End If
            Using con = Database.GetConnection()
                con.Open()
                Using cmd As New SqliteCommand("INSERT INTO Attendance(StudentId,AttendanceDate,Status) VALUES($s,$d,$st) ON CONFLICT(StudentId,AttendanceDate) DO UPDATE SET Status=excluded.Status", con)
                    cmd.Parameters.AddWithValue("$s", sid)
                    cmd.Parameters.AddWithValue("$d", Date.Today.ToString("yyyy-MM-dd"))
                    cmd.Parameters.AddWithValue("$st", status)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            LoadAttendance()
            MessageBox.Show("Attendance saved.")
        End Sub

        Private Sub AddMark()
            Dim sid = SelectedId()
            If sid = 0 Then
                MessageBox.Show("Select a student in the Students tab first.")
                Return
            End If
            Dim subject = InputBox("Enter subject:", "Add mark", "Computer Science")
            If subject.Trim() = "" Then Return
            Dim scoreText = InputBox("Enter score:", "Add mark", "80")
            Dim score As Double
            If Not Double.TryParse(scoreText, score) OrElse score < 0 Then
                MessageBox.Show("Enter a valid non-negative score.")
                Return
            End If
            Using con = Database.GetConnection()
                con.Open()
                Using cmd As New SqliteCommand("INSERT INTO Marks(StudentId,Subject,ExamName,Score,MaxScore,ExamDate) VALUES($s,$sub,'Internal Assessment',$score,100,$date)", con)
                    cmd.Parameters.AddWithValue("$s", sid)
                    cmd.Parameters.AddWithValue("$sub", subject.Trim())
                    cmd.Parameters.AddWithValue("$score", score)
                    cmd.Parameters.AddWithValue("$date", Date.Today.ToString("yyyy-MM-dd"))
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            LoadMarks()
        End Sub

        Private Sub AddFee()
            Dim sid = SelectedId()
            If sid = 0 Then
                MessageBox.Show("Select a student in the Students tab first.")
                Return
            End If
            Dim amountText = InputBox("Enter fee amount:", "Add fee", "15000")
            Dim amount As Double
            If Not Double.TryParse(amountText, amount) OrElse amount <= 0 Then
                MessageBox.Show("Enter a valid fee amount.")
                Return
            End If
            Dim description = InputBox("Fee description:", "Add fee", "Semester fee")
            Using con = Database.GetConnection()
                con.Open()
                Using cmd As New SqliteCommand("INSERT INTO Fees(StudentId,Amount,PaidAmount,DueDate,Status,Description) VALUES($s,$a,0,$d,'Pending',$desc)", con)
                    cmd.Parameters.AddWithValue("$s", sid)
                    cmd.Parameters.AddWithValue("$a", amount)
                    cmd.Parameters.AddWithValue("$d", Date.Today.AddDays(30).ToString("yyyy-MM-dd"))
                    cmd.Parameters.AddWithValue("$desc", description)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            LoadFees()
        End Sub

        Private Sub RecordPayment()
            If feesGrid.CurrentRow Is Nothing Then
                MessageBox.Show("Select a fee record first.")
                Return
            End If
            Dim feeId = Convert.ToInt32(feesGrid.CurrentRow.Cells("Id").Value)
            Dim due = Convert.ToDouble(feesGrid.CurrentRow.Cells("Balance").Value)
            If due <= 0 Then
                MessageBox.Show("This fee is already paid.")
                Return
            End If
            Dim payText = InputBox("Enter payment amount (balance " & due.ToString("0.00") & "):", "Record payment", due.ToString("0.00"))
            Dim payment As Double
            If Not Double.TryParse(payText, payment) OrElse payment <= 0 OrElse payment > due Then
                MessageBox.Show("Enter a valid payment not greater than the balance.")
                Return
            End If
            Using con = Database.GetConnection()
                con.Open()
                Using cmd As New SqliteCommand("UPDATE Fees SET PaidAmount=PaidAmount+$p, PaymentDate=$d, Status=CASE WHEN PaidAmount+$p>=Amount THEN 'Paid' ELSE 'Partial' END WHERE Id=$id", con)
                    cmd.Parameters.AddWithValue("$p", payment)
                    cmd.Parameters.AddWithValue("$d", Date.Today.ToString("yyyy-MM-dd"))
                    cmd.Parameters.AddWithValue("$id", feeId)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            LoadFees()
        End Sub

        Private Sub LoadAttendance()
            attendanceGrid.DataSource = Query("SELECT a.Id, s.AdmissionNo, s.FirstName || ' ' || s.LastName AS Student, a.AttendanceDate, a.Status, a.Notes FROM Attendance a JOIN Students s ON s.Id=a.StudentId ORDER BY a.AttendanceDate DESC, Student")
            HideId(attendanceGrid)
        End Sub

        Private Sub LoadMarks()
            marksGrid.DataSource = Query("SELECT m.Id, s.AdmissionNo, s.FirstName || ' ' || s.LastName AS Student, m.Subject, m.ExamName, m.Score, m.MaxScore, ROUND(m.Score*100.0/m.MaxScore,2) AS Percentage, m.ExamDate FROM Marks m JOIN Students s ON s.Id=m.StudentId ORDER BY m.ExamDate DESC")
            HideId(marksGrid)
        End Sub

        Private Sub LoadFees()
            feesGrid.DataSource = Query("SELECT f.Id, s.AdmissionNo, s.FirstName || ' ' || s.LastName AS Student, f.Description, f.Amount, f.PaidAmount, ROUND(f.Amount-f.PaidAmount,2) AS Balance, f.DueDate, f.PaymentDate, f.Status FROM Fees f JOIN Students s ON s.Id=f.StudentId ORDER BY f.DueDate")
            HideId(feesGrid)
        End Sub

        Private Function Query(sql As String) As DataTable
            Using con = Database.GetConnection()
                con.Open()
                Using cmd As New SqliteCommand(sql, con)
                    Dim dt As New DataTable()
                    Using reader = cmd.ExecuteReader()
                        dt.Load(reader)
                    End Using
                    Return dt
                End Using
            End Using
        End Function

        Private Sub HideId(grid As DataGridView)
            If grid.Columns.Contains("Id") Then grid.Columns("Id").Visible = False
        End Sub
    End Class
End Namespace
