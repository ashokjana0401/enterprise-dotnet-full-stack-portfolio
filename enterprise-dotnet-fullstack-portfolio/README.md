# Enterprise .NET full-stack portfolio

Five independent, AI-assisted demonstration applications inspired by common business domains. All data is synthetic. These are newly created samples, not historical client applications, proprietary source code, or evidence of actual client implementation. Review, test and understand the samples before sharing.

| Application | Functionality | Port | Database |
|---|---|---|---|
| [Payment operations](01-payment-operations-platform/) | Settlement and exception tracking | 5081 | SQLite |
| [Public transit](02-public-transit-ticketing/) | Fare calculation and ticket validation | 5082 | SQLite |
| [Subscriber management](03-digital-subscriber-management/) | Plans and simulated billing | 5083 | SQLite |
| [Healthcare payer](04-healthcare-payer-management/) | Claims, eligibility, reimbursement | 5080 | SQL Server |
| [Digital payments](05-digital-payment-processing/) | Authorization, capture, void, refund | 5085 | SQLite |

## Getting started
Install .NET 8 SDK; follow each project README. Healthcare additionally requires a local SQL Server instance and a connection string. Each app includes C# REST API source, browser UI, EF Core persistence, a SQL report and xUnit business-rule tests. The four new apps use SQLite for easy local setup. UI uses plain HTML/CSS/JS, not Angular or React. No actual cloud, AI, EDI or FACETS vendor integration is implemented. No real payments, patient data or credentials. Not production-ready; keep local only.

## Build validation
GitHub Actions matrix builds and runs unit tests when pushed. .NET SDK is unavailable in the generation environment; no claim of successful compilation or test execution is made. Dependency versions are pinned examples; review for updates and security before use.
