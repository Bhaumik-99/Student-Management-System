# Student Management System (VB.NET)

A Windows desktop student administration application built with VB.NET, Windows Forms, .NET 8 and SQLite.

## Features
- Admin sign-in with SHA-256 password hashing
- Student CRUD: create, view, search, update and delete
- Daily attendance: Present, Absent and Late
- Marks management with percentage calculation
- Fee records, partial payments, balance calculation and payment status
- Local SQLite database created automatically on first launch
- Parameterized SQL queries

## Requirements
- Windows 10/11
- Visual Studio 2022 with the .NET desktop development workload
- .NET 8 SDK

## Run
1. Open `StudentManagementSystem.sln` in Visual Studio 2022.
2. Restore NuGet packages.
3. Set `StudentManagementSystem` as the startup project.
4. Press F5.

## Default login
- Username: `admin`
- Password: `Admin@123`

Change the default password before using the application with real student data.

## Project structure
```text
StudentManagementSystem.sln
StudentManagementSystem/
  StudentManagementSystem.vbproj
  Program.vb
  Database.vb
  LoginForm.vb
  MainForm.vb
README.md
.gitignore
```

SQLite database file `student_management.db` is generated in the application's output directory. This is an academic starter project, not a production-ready school ERP. Production use requires stronger password hashing, password management, audit logging, backups, robust validation, and per-connection foreign-key enforcement.
