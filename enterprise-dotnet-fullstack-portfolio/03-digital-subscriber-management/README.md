# Digital Subscriber Management

Subscriber account creation, plan changes, monthly pricing and simulated billing counters. Billing is not a real invoice ledger.

Independent AI-assisted sample, not client source code. Uses ASP.NET Core 8, EF Core SQLite and a plain JavaScript browser UI. SQLite is a portable demo substitute for the enterprise database; no cloud deployment is implemented.

## Run
Install .NET 8 SDK. From this directory:
```sh
dotnet run --project Api --urls http://localhost:5083
```
Open http://localhost:5083. A local `demo.db` is created; submit fictional sample records via the UI. Run `dotnet test Tests/Tests.csproj` for business-rule tests.

## API
- GET `/health`, `/api/items`, `/api/items/{id}`
- POST `/api/items` with JSON fields shown in the create form
- POST `/api/items/{id}/change-plan` with JSON fields from the update form
- POST `/api/items/{id}/bill` simulates another billing cycle; GET `/api/plans` lists rates.

SQL reporting query in `sql/report.sql`. Tests cover selected business rules, not end-to-end integration. No production authentication, authorization, concurrency handling, cloud integration or actual external service connections. Do not deploy publicly or use real data. Compilation and runtime tests were not executed in the generation environment (no .NET SDK).
