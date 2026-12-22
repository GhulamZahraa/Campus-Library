# CampusLib: Azure App Service + Azure SQL deployment

> Azure deployment is a separate cloud setup task. The source code and this guide do not mean the app is already live. First complete a local build, migration check, and end-to-end test.

## 1. Create the Azure SQL database

1. In Azure Portal, create an **Azure SQL Database** and a logical SQL server.
2. Choose a database/server tier that fits the available subscription budget. Review estimated costs before creation.
3. Configure a SQL administrator login or, preferably, a managed identity approach supported by your hosting configuration.
4. In the SQL server networking/firewall settings, allow Azure services if appropriate and add your current client IP for SSMS access. Avoid opening the server to all IP addresses.
5. Copy the server fully-qualified name and database name.

## 2. Connect to Azure SQL from SSMS

1. Open SQL Server Management Studio.
2. Server type: **Database Engine**.
3. Server name: `<your-server-name>.database.windows.net`.
4. Authentication: **SQL Server Authentication** (if using the SQL admin login).
5. Enter the SQL login/password created for the Azure SQL server and connect.
6. Expand Databases and verify the CampusLib database appears. You can inspect tables under `CampusLibDb > Tables` after the app's EF migrations have been applied.

Your current local SQL Server Express database and Azure SQL database are separate databases. If you need existing records in the cloud, use a supported backup/export/import or data migration process; creating an empty Azure SQL database does not copy local records.

## 3. Create the App Service

1. Create an **Azure App Service** using the supported .NET 10 runtime/hosting option available in your subscription and region.
2. Publish from Visual Studio: right-click `CampusLib.csproj` > Publish > Azure > Azure App Service.
3. Confirm the deployment target and publish profile before publishing.
4. Enable HTTPS-only in App Service settings.

## 4. Configure connection strings and Admin provisioning

In App Service > Settings > Environment variables (or Configuration), add a connection string named `DefaultConnection`, or an application setting named `ConnectionStrings__DefaultConnection`, with the Azure SQL connection string. For example, use this shape and replace every placeholder:

```text
Server=tcp:<server>.database.windows.net,1433;Initial Catalog=<database>;Persist Security Info=False;User ID=<sql-user>;Password=<secret>;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;
```

Also set these application settings to create the first administrator at startup:

- `CampusLibAdmin__Email` = an administrator email ending in `@pucit.edu.pk`
- `CampusLibAdmin__Password` = a strong, unique password meeting the Identity password policy

Store secrets in App Service configuration / Key Vault, not in source code or committed `appsettings` files. Restart the App Service after changing settings. Sign in once, then sign out and sign in again after role/claim changes so the authentication cookie has current permissions.

## 5. Apply database migrations

The application currently runs `Database.MigrateAsync()` during startup. For a student project/demo this applies pending EF Core migrations when the app starts. For a production system, prefer a controlled migration step before switching traffic to the new deployment.

Do not point Azure App Service to LocalDB or a machine-local `SQLEXPRESS` instance. Use the Azure SQL connection string in the App Service environment.

## 6. Verify the cloud deployment

- Home page, catalog, book detail and AJAX search.
- Student registration and login.
- Librarian login and catalogue/circulation operations.
- Admin login, role changes and account activation/deactivation.
- Claim-protected librarian and admin pages.
- Cache hit/miss logs and cache invalidation after book changes.
- SignalR notifications.
- App Service Log stream and the `X-CampusLib-RequestId` response header.

SignalR with one App Service instance uses the app's connection handling. If scaling out to multiple instances, configure Azure SignalR Service or an appropriate backplane.

## 7. Cost and security reminders

- Check the Azure cost estimate and subscription limits before creating resources.
- Keep SQL firewall rules narrow.
- Never commit database passwords, admin passwords, publish profiles, or secrets.
- Disable/remove demo accounts before any public or production deployment.
