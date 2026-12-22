# CampusLib repository unit tests

This test project demonstrates the `BookRepository` using EF Core's InMemory provider. It contains xUnit tests and an NUnit test in the same test assembly.

Run from the solution folder:

```bash
dotnet test CampusLib.Tests/CampusLib.Tests.csproj
```

The tests create isolated in-memory databases; they do not connect to the CampusLib SQL Server database.
