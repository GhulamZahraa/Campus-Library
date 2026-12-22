# CampusLib requirements and verification checklist

Status key:
- Implemented in source: code/configuration is present.
- Requires local verification: cannot be certified until run with .NET 10 + SQL Server.
- Requires migration step: run the documented EF migration commands.

| Requirement | Source implementation | Status |
|---|---|---|
| ASP.NET Core MVC / .NET 10 | Existing project retained | Requires local build |
| Identity login | Existing Razor Page; role redirect | Requires local verification |
| Student signup | PUCIT domain, roll number, department, role assignment | Requires local verification |
| Librarian-only account creation | Seeded librarian; no public librarian registration | Requires local verification |
| Student + Librarian + Admin roles | SeedData | Requires local verification |
| Repository Pattern | Existing specialized repositories | Implemented in source |
| Generic `IRepository<T>` | Models/Interfaces/IRepository.cs | Implemented in source |
| Generic `Repository<T>` | Models/Repositories/Repository.cs | Implemented in source |
| Dependency Injection | Program.cs, including circulation + generic repo | Implemented in source |
| Dapper | CatalogReadService and IDbConnection | Requires local build |
| AJAX partial search | Existing BooksController SearchPartial and catalog.js | Requires local verification |
| View Components | FeaturedBooks, DepartmentCards, NotificationBell | Implemented in source |
| Sessions | Recently viewed book IDs in BooksController | Implemented in source |
| SignalR | NotificationHub + student/librarian events + JS client | Requires local verification |
| In-Memory Cache | Featured books and department cards; explicit hit/miss logs and featured cache invalidation | Implemented in source |
| Cache invalidation | Librarian add/delete book actions | Implemented in source |
| Academic departments | Department model, DbSet, seeded BSSE/BSCS/BSIT/BSAI | Requires migration |
| CS/SE textbook data | Nine textbook records seeded by ISBN | Requires local verification |
| Admin module | Admin dashboard, user role changes, account activation/deactivation, system metrics | Implemented in source; requires admin provisioning and verification |
| Role-based authorization | Student, Librarian and Admin role gates | Implemented in source |
| Claim-based authorization | CatalogManagement and SystemManagement permission claims/policies | Implemented in source; verify after fresh sign-in |
| Custom middleware | Request audit, elapsed time log and X-CampusLib-RequestId header | Implemented in source |
| Unit testing | xUnit + NUnit tests for BookRepository using EF Core InMemory | Implemented in source; requires `dotnet test` |
| Azure App Service | Deployment guide only; no live deployment | Not deployed |
| Azure SQL | Deployment guide only; connection string must be configured in App Service | Not configured |

## Known limits to verify
1. This ZIP was generated without a .NET SDK in the execution environment. A successful `dotnet build` or `dotnet test` has not been certified.
2. Add and apply the `AddAcademicDepartments` migration using `DATABASE_SETUP.md`.
3. Confirm that the target .NET 10 SDK and NuGet package versions restore in Visual Studio 2026.
4. Test the exact university roll-number prefixes against the current official PUCIT format before real student onboarding. The current validator checks the general four-letter/two-digit/section/serial structure and the 001–070 range.
5. SignalR messages are real-time but not persisted as a notification history table.
6. Dapper is used for read-only catalogue statistics; EF Core remains the main data access and migration technology.
7. Provision the first Admin using `CampusLibAdmin__Email` and `CampusLibAdmin__Password` environment variables; do not commit credentials.
8. After adding role claims, sign out and sign back in so the authentication cookie receives the new claims.
7. The seeded ISBNs identify known textbook editions, but physical inventory and edition metadata should be checked against the books actually held by the library.
