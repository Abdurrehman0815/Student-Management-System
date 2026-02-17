# Student Management System (Console + SQL Server)

## Stack
- C# console app
- .NET SDK (project targets `net7.0`)
- SQL Server Express 2022
- Microsoft.Data.SqlClient 5.1.2

## Install tools (PowerShell as Administrator)
```powershell
winget install Microsoft.DotNet.SDK.7
winget install Microsoft.SQLServer.2022.Express
winget install Microsoft.Sqlcmd
```

If `winget` cannot find the SQL Server package on your machine, install SQL Express manually from Microsoft:
https://www.microsoft.com/en-us/sql-server/sql-server-downloads

## Build and run
```powershell
cd "c:\Users\mrbal\OneDrive\Desktop\C#\StudentManagementSystem"
dotnet restore
dotnet build
dotnet run
```

At startup, enter your SQL Server connection string or press Enter to use default:
```text
Server=.\SQLEXPRESS;Database=StudentManagementSystemDb;Trusted_Connection=True;TrustServerCertificate=True;
```

## Optional: initialize database via script
If you installed `sqlcmd`, run:
```powershell
sqlcmd -S .\SQLEXPRESS -E -i .\database\init.sql
```

## Main features
- Create / Read / Update / Delete student records
- Assign course to student
- Insert marks and compute GPA
- Search student with enrolled courses and grades
- View and insert departments/courses

## Notes
- `.NET 7` and `Microsoft.Data.SqlClient 5.1.2` are both older and have security/support warnings.
- For production or long-term use, prefer `net8.0` and latest `Microsoft.Data.SqlClient`.
