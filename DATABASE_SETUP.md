# CampusLib database setup (Visual Studio 2026)

## Before you start
This project targets .NET 10 and SQL Server LocalDB. Keep a backup of any existing CampusLib database before changing migrations.

## 1. Confirm LocalDB
In Visual Studio Installer, choose Modify > Individual components and ensure **SQL Server Express LocalDB** is installed.

Open a terminal and run:

```powershell
sqllocaldb info
sqllocaldb start MSSQLLocalDB
```

## 2. Open the project
Open `CampusLib.csproj` in Visual Studio 2026. Restore NuGet packages.

## 3. Add the Department migration
The supplied project adds a `Department` entity/table. The existing migrations were retained. Since this environment cannot run the .NET SDK, generate the migration on your machine:

Tools > NuGet Package Manager > Package Manager Console:

```powershell
Add-Migration AddAcademicDepartments
Update-Database
```

If the Package Manager Console says `Add-Migration` is unknown, first run:

```powershell
Install-Package Microsoft.EntityFrameworkCore.Tools -Version 10.0.12
```

Alternatively, in a terminal opened in the folder containing `CampusLib.csproj`:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.12
dotnet ef migrations add AddAcademicDepartments
dotnet ef database update
```

Do not run both migration-generation commands for the same migration.

## 4. Important note about an old EnsureCreated database
The earlier CampusLib source used `EnsureCreatedAsync`, which may have created tables without recording EF migration history. If `Update-Database` fails because tables already exist:

1. Do not immediately delete your database.
2. If it contains data you need, make a backup first in SQL Server Management Studio / Azure Data Studio.
3. For a disposable local evaluation database only, close the app, delete the local `CampusLibDb` database through SQL Server Object Explorer, then run `Update-Database` again.
4. The current app uses EF Core migrations and repeatable seed data; it no longer calls `EnsureCreated`.

The default connection string points to `(localdb)\\MSSQLLocalDB`, database `CampusLibDb`.

## 5. Run and verify
Run the app using HTTPS. On startup it applies migrations and seeds:

- Roles: Student, Librarian, Admin
- Departments: BSSE, BSCS, BSIT, BSAI
- Computing book categories
- Real textbook catalogue entries
- Development-only demo accounts

Check SQL Server Object Explorer > (localdb)\\MSSQLLocalDB > Databases > CampusLibDb > Tables.

## 6. Demo accounts
Demo librarian and student accounts are created only when `ASPNETCORE_ENVIRONMENT=Development`. Their passwords are intentionally not published here. For local development, use the configured development account details you control. Never use development demo credentials in Production.

## 7. Seed data behaviour
Seeding is idempotent: it checks for existing role, account, department, category and ISBN before inserting. It does not delete books or circulation records. The nine textbook ISBN values are used as catalogue identifiers; confirm local edition metadata with the physical copy before treating the catalogue as an official inventory.
