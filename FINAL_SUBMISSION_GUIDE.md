# CampusLib final submission checklist

## Before opening in Visual Studio

1. Extract the ZIP to a new folder; keep your original project as a backup.
2. Open `CampusLib.slnx` (or `CampusLib.csproj`) in Visual Studio 2026.
3. Restore NuGet packages.
4. Confirm .NET 10 SDK is installed.

## Configure the first Admin locally

The app creates the `Admin` role automatically. To create an administrator account, open a terminal in the web project folder and run:

```powershell
dotnet user-secrets set "CampusLibAdmin:Email" "your-admin-email@pucit.edu.pk"
dotnet user-secrets set "CampusLibAdmin:Password" "Use-A-Strong-Unique-Password-123!"
```

Use your own strong password; the sample above is only a format example. Start the application once, then sign in with that configured account. The first Admin account is not created if these settings are absent. Never commit the password.

The seeded Librarian and Student demo accounts remain local-development-only. Do not deploy their shared demo password to a public environment.

## Features to demonstrate in viva

- **Role-based authorization:** `StudentController` and the Admin policy.
- **Claim-based authorization:** `CatalogManagement` and `SystemManagement` policies. Librarian/Admin permissions are stored as role claims in Identity. Sign out/in after role or claim changes (the role update also refreshes the user security stamp).
- **Caching:** `FeaturedBooksViewComponent` (5-minute absolute expiration) and `DepartmentCardsViewComponent` (12-hour expiration). The application logs explicit `Cache HIT` and `Cache MISS`; librarian book changes remove the featured-books cache key.
- **Middleware:** `RequestAuditMiddleware` logs method, path, status and elapsed time, and adds `X-CampusLib-RequestId` to responses.
- **Admin:** change member roles, activate/deactivate accounts, review counts, and use the catalogue/circulation links.
- **Unit tests:** run `dotnet test CampusLib.Tests/CampusLib.Tests.csproj`. Tests use an isolated EF Core InMemory database.

## Build and test locally

From the solution folder:

```powershell
dotnet restore
dotnet build CampusLib.csproj
dotnet test CampusLib.Tests/CampusLib.Tests.csproj
```

Then run the app and test registration, all three roles, catalogue search, hold request, librarian approval/return, admin role changes and SignalR notifications.

## Database and Azure

- The existing EF Core migration history has been preserved; this update adds Identity roles/claims and middleware, not new database entity columns.
- Back up your local database before deploying.
- Follow `AZURE_DEPLOYMENT.md` for Azure SQL creation, App Service settings, SSMS access, first-admin environment variables and deployment verification.
- Azure deployment is not performed by editing source files. It requires your Azure subscription, SQL server, credentials, firewall rules and a publish operation.

## Important verification note

The source package was prepared in an environment without the .NET SDK, so the project could not be compiled or the tests executed here. Run the build and test commands above in Visual Studio/.NET 10 before treating this ZIP as submission-ready. Resolve any environment/package restore issue before deploying.
