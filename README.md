# LinqApp

LINQ practice against the BikeStores shape: queries over customers, orders, products, brands, stocks and staff, printed in order when the program runs.

- Stack: C# on .NET 11 (`net11.0`), EF Core 11 on SQL Server
- Database: the queries expect a SQL Server database named `BikeStores537`. Point the program at one with `LINQAPP_CONNECTION`:

  ```bash
  LINQAPP_CONNECTION="Server=.;Database=BikeStores537;Trusted_Connection=True;TrustServerCertificate=True" \
    dotnet run --project LinqApp.csproj
  ```

  With no variable set the program says the database could not be read and exits non-zero, instead of printing a stack trace.
- Test: `dotnet test tests/LinqApp.Tests/LinqApp.Tests.csproj` — starts the built program and asserts on what it printed
