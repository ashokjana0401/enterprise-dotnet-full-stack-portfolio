# Healthcare payer claims demo
Independent, AI-assisted portfolio example inspired by generic payer workflows associated with systems such as TriZetto FACETS. No client source code, actual FACETS schema, licensed software, or real patient data is included. Not affiliated with Cognizant or any healthcare organization.

## Run locally
Install .NET 8 SDK and SQL Server (a local development instance). Create a dedicated empty database or allow the development login to create one. Set the connection string using your own credentials. Example PowerShell for Windows integrated authentication:

```powershell
$env:ConnectionStrings__Payer='Server=localhost;Database=PayerDemo;Integrated Security=true;TrustServerCertificate=true'
dotnet run --project Api --urls http://localhost:5080
```

Open http://localhost:5080. The application seeds one synthetic member and provider. EF Core EnsureCreated is used for demo setup; do not point it at an existing production database. Run `dotnet test Tests/Tests.csproj` for the rule tests.

## Flow
Browser → ASP.NET Core minimal API → adjudication rules → EF Core → SQL Server.
Submit a claim with service date and billed amount. Active coverage yields a fictional allowed amount (75% of billed) and payment (80% of allowed). Inactive coverage yields denial. The remittance endpoint returns a simplified JSON summary, not a compliant EDI 835. The sample does not implement X12 837/835 parsing, actual FACETS integrations, enrollment transactions, Prompt Pay rules, authentication, audit trails, concurrency/idempotency or HIPAA compliance. Do not deploy publicly or use real data. UI uses plain JavaScript, not React. Production use would require substantially more safeguards and validation.

## API
- GET /api/members and /api/providers
- GET /api/eligibility/1?date=2026-06-01
- POST /api/claims (JSON: memberId, providerId, serviceDate, billed)
- GET /api/claims and /api/claims/{id}
- GET /api/claims/{id}/remittance

## Validation status
Source provided for review; .NET SDK and SQL Server were unavailable in the generation environment, so compilation, test execution and database integration remain unverified. GitHub Actions configuration is included but has not been run.
