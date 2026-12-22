# CampusLib

CampusLib is a Smart Campus Library & Book Reservation Portal built with ASP.NET Core MVC, .NET 10, ASP.NET Core Identity, SQL Server, EF Core, Dapper, SignalR, Sessions and IMemoryCache.

## Roles
- Student: public registration, browse/search books, submit requests, track issued books and requests.
- Librarian: manage catalog, approve/reject requests and process returns.
- Admin: manage user roles and active status, review system-wide catalogue and circulation metrics.

## Quick start
1. Install Visual Studio 2026 with the .NET 10 SDK and SQL Server Express LocalDB.
2. Open `CampusLib.csproj`.
3. Restore NuGet packages.
4. Follow `DATABASE_SETUP.md` to add the academic-departments migration and update the database.
5. Run the project.

## Features
- Generic repository: `IRepository<T>` / `Repository<T>`
- Existing specialized book/category/circulation repositories
- Dapper-backed catalog summary queries
- FeaturedBooks, DepartmentCards and NotificationBell View Components
- ASP.NET Core Sessions (recently viewed book IDs)
- SignalR request/approval/rejection notifications
- IMemoryCache for featured books and department cards, with explicit hit/miss logging and cache invalidation
- Role + claim authorization policies (`CatalogManagement`, `SystemManagement`)
- Custom request-audit middleware (request ID response header + timing logs)
- Admin control centre and environment-configured first-admin provisioning
- xUnit and NUnit repository tests in `CampusLib.Tests`
- PUCIT email-domain validation and student roll-number/department fields
- Seeded CS/SE textbooks and BSSE/BSCS/BSIT/BSAI department descriptions

## Documentation
- `DATABASE_SETUP.md`
- `AZURE_DEPLOYMENT.md`
- `REQUIREMENTS_CHECKLIST.md`

## First administrator provisioning

The `Admin` role is created automatically. To provision the first administrator, set these environment variables (or equivalent user-secrets configuration) before the first app startup:

- `CampusLibAdmin__Email`
- `CampusLibAdmin__Password`

Use a strong, unique password. No administrator password is committed to the repository. After the account is created, sign out and sign in again so the role permission claims are refreshed in the authentication cookie.

## Unit tests

Run `dotnet test CampusLib.Tests/CampusLib.Tests.csproj`. The tests use EF Core InMemory and do not touch the real database.

## Demo accounts

Fixed demo accounts are provisioned only when the application runs in the Development environment. They are not created in Production. Do not reuse development demo passwords for any real account.


## Cozy UI additions
- Member top navigation replaces the dashboard sidebar.
- Shared loading overlay and dismissible SignalR toast notifications are included.
- Open Library Covers API is used for ISBN-based book cover images when no local cover path is set. See `OPEN_LIBRARY_AND_EMAIL_SETUP.md`.
