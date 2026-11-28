Imports Microsoft.Data.Sqlite
Imports System.IO
Imports System.Security.Cryptography
Imports System.Text

Namespace StudentManagementSystem
    Public Module Database
        Private ReadOnly DbFile As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "student_management.db")
        Private ReadOnly ConnectionString As String = $"Data Source={DbFile}"

        Public Function GetConnection() As SqliteConnection
            Return New SqliteConnection(ConnectionString)
        End Function

        Public Sub Initialize()
            Using con = GetConnection()
                con.Open()
                Dim sql = "
PRAGMA foreign_keys = ON;
CREATE TABLE IF NOT EXISTS Users(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Username TEXT NOT NULL UNIQUE,
    PasswordHash TEXT NOT NULL,
    DisplayName TEXT NOT NULL
);
CREATE TABLE IF NOT EXISTS Students(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    AdmissionNo TEXT NOT NULL UNIQUE,
    FirstName TEXT NOT NULL,
    LastName TEXT NOT NULL,
    Gender TEXT,
    DateOfBirth TEXT,
    Email TEXT,
    Phone TEXT,
    Course TEXT,
    Semester INTEGER DEFAULT 1,
    Address TEXT,
    CreatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);
CREATE TABLE IF NOT EXISTS Attendance(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    StudentId INTEGER NOT NULL,
    AttendanceDate TEXT NOT NULL,
    Status TEXT NOT NULL CHECK(Status IN ('Present','Absent','Late')),
    Notes TEXT,
    FOREIGN KEY(StudentId) REFERENCES Students(Id) ON DELETE CASCADE,
    UNIQUE(StudentId, AttendanceDate)
);
CREATE TABLE IF NOT EXISTS Marks(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    StudentId INTEGER NOT NULL,
    Subject TEXT NOT NULL,
    ExamName TEXT NOT NULL,
    Score REAL NOT NULL CHECK(Score >= 0),
    MaxScore REAL NOT NULL CHECK(MaxScore > 0),
    ExamDate TEXT,
    FOREIGN KEY(StudentId) REFERENCES Students(Id) ON DELETE CASCADE
);
CREATE TABLE IF NOT EXISTS Fees(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    StudentId INTEGER NOT NULL,
    Amount REAL NOT NULL CHECK(Amount >= 0),
    PaidAmount REAL NOT NULL DEFAULT 0 CHECK(PaidAmount >= 0),
    DueDate TEXT,
    PaymentDate TEXT,
    Status TEXT NOT NULL DEFAULT 'Pending',
    Description TEXT,
    FOREIGN KEY(StudentId) REFERENCES Students(Id) ON DELETE CASCADE
);"
                Using cmd As New SqliteCommand(sql, con)
                    cmd.ExecuteNonQuery()
                End Using
                Using cmd As New SqliteCommand("INSERT OR IGNORE INTO Users(Username,PasswordHash,DisplayName) VALUES('admin', $hash, 'Administrator')", con)
                    cmd.Parameters.AddWithValue("$hash", HashPassword("Admin@123"))
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        End Sub

        Public Function HashPassword(password As String) As String
            Using sha = SHA256.Create()
                Return Convert.ToHexString(sha.ComputeHash(Encoding.UTF8.GetBytes(password)))
            End Using
        End Function

        Public Function Authenticate(username As String, password As String) As Boolean
            Using con = GetConnection()
                con.Open()
                Using cmd As New SqliteCommand("SELECT COUNT(*) FROM Users WHERE Username=$u AND PasswordHash=$p", con)
                    cmd.Parameters.AddWithValue("$u", username.Trim())
                    cmd.Parameters.AddWithValue("$p", HashPassword(password))
                    Return Convert.ToInt32(cmd.ExecuteScalar()) = 1
                End Using
            End Using
        End Function
    End Module
End Namespace
