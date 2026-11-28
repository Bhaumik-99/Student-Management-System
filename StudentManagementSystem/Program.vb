Imports System
Imports System.Windows.Forms

Namespace StudentManagementSystem
    Friend Module Program
        <STAThread>
        Sub Main()
            ApplicationConfiguration.Initialize()
            Database.Initialize()
            Application.Run(New LoginForm())
        End Sub
    End Module
End Namespace
