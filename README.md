# CashTrack

A personal finance tracker. Set a monthly budget, log expenses by payment
method and category, and track credit card cashback per card and category.

**Status: work in progress.** Started December 2026, first release targeted
for January 16, 2027. This README lists a technology only after it is in the code.

## Roadmap

- [x] Solution structure, Docker Compose with SQL Server, CI build
- [ ] Domain models, EF Core, migrations
- [ ] Authentication with ASP.NET Core Identity
- [ ] Cards, per-category cashback rules, budgets
- [ ] Expense tracking and dashboard totals
- [ ] Month-end summaries and 2-year data purge (background jobs)
- [ ] React frontend
- [ ] Redis caching and rate limiting
- [ ] Real-time dashboard updates (SignalR)
- [ ] MongoDB audit log and monthly summaries
- [ ] Azure deployment with CI/CD
- [ ] Two-factor authentication (TOTP), security hardening

## Current stack

- C#, ASP.NET Core Web API (.NET 10)
- SQL Server 2022 (Docker)
- Docker Compose
- GitHub Actions (build and test on every push)

## Planned stack

- Entity Framework Core, ASP.NET Core Identity, FluentValidation
- React, TypeScript, Vite
- MongoDB, Redis, SignalR
- xUnit, Testcontainers, WebApplicationFactory
- Azure App Service, Azure SQL, Application Insights
- Stretch goals: Kafka or Redpanda, a separate worker service, YARP gateway,
  Kubernetes, Prometheus and Grafana

## Architecture

A layered solution. `Core` has no dependencies; `Infrastructure` implements
the interfaces `Core` defines, and `Api` and `Worker` sit on top.

```text
CashTrack
├── src
│   ├── CashTrack.Api              HTTP API: controllers, middleware
│   ├── CashTrack.Core             Entities, business rules, interfaces
│   ├── CashTrack.Infrastructure   Database access, external services
│   └── CashTrack.Worker           Background jobs
├── tests
│   └── CashTrack.Tests            Unit and integration tests
├── docker-compose.yml
└── .env.example
```

## Design decisions

- **SQL Server is the primary database.** Money needs transactions, integrity
  between users, cards, and expenses, and aggregate queries by month and category.
- **MongoDB (planned)** stores monthly summary snapshots and the audit log,
  which are append-only and nested documents.
- **Cashback is calculated when an expense is added** and saved on that
  expense, so changing a card's rate later does not rewrite history.
- **Card numbers, CVVs, and expiry dates are never stored.** A card is a
  nickname plus cashback rates.

## Getting started

Prerequisites: .NET 10 SDK, Docker Desktop, Git.

```powershell
git clone https://github.com/mr4201205-debug/cashtrack.git
cd cashtrack

# Create your local settings, then edit .env and set a strong SA_PASSWORD
Copy-Item .env.example .env

# Start SQL Server
docker compose up -d

# Run the API
dotnet run --project src/CashTrack.Api
```

Open the HTTPS URL printed in the terminal and add `/health`. It should
return `Healthy`. The frontend setup will be added when it exists.

## Security

Implemented: secrets stay out of Git (`.env` is ignored), and secret scanning,
Dependabot, and CodeQL are enabled on the repository.

Planned: password hashing and lockout, user-scoped data access with tests,
rate limiting, audit logging, security headers, HTTPS and HSTS.
