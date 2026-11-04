# 🧹 Clean Architecture Template

A fully customizable Clean Architecture template for .NET 10.

This is not a fixed app — it's a starting point you can shape to your own
domain. Rename the projects, keep the parts you need, and add your own
modules.

## ✨ What's Already There

- **CQRS** — Commands for writes, Queries for reads via MediatR
- **Async communication** — Domain events, Integration events, and a
  MassTransit event bus with transactional Outbox (publish) / Inbox (consume)
  patterns
- **Result & Error handling** — Business failures return typed `Result<T>`
  values instead of exceptions, mapped automatically to HTTP ProblemDetails
- **Validation** — FluentValidation runs as a MediatR pipeline behavior
- **Data access** — EF Core for writes / transactions, Dapper for fast reads
- **Caching** — Redis via StackExchange.Redis, with an in-memory fallback
- **Minimal APIs** — Endpoints are auto-discovered and registered
- **Logging** — Structured logging with Seq
- **Swagger / OpenAPI** — Available in Development
- **Docker Compose** — PostgreSQL, Redis, and Seq ready to run

## 🧪 Example Module — `Modules/Users`

`src/Modules/Users` is a complete working example of how to build a module
with this template. It shows a full vertical slice:

```text
Modules/Users
├─ Domain                 # User entity, repository interface, domain events
├─ Application            # CreateUser / GetUser (Command, Query, Handler, Validator)
├─ Infrastructure         # EF Core DbContext, repository, Outbox / Inbox jobs
├─ Presentation           # HTTP endpoints assembly
└─ IntegrationEvents      # UserCreatedIntegrationEvent contract
```

Follow this structure to add your own modules (`Modules/Products`,
`Modules/Orders`, etc.), or delete `Users` entirely — it's there to show
you the pattern, not because you need the Users feature.

## 📁 Project Structure

```text
src/
├─ API/
│  ├─ Extensions/          # Swagger, migrations, configuration helpers
│  ├─ Middleware/          # Global exception handling
│  ├─ Dockerfile
│  └─ Program.cs           # Composition root
│
├─ Common/                # Shared kernel used by every module
│  ├─ Test.Common.Domain/          # Entity, Result, Error, DomainEvent
│  ├─ Test.Common.Application/     # CQRS contracts, pipeline behaviors, event bus & cache abstractions
│  ├─ Test.Common.Infrastructure/  # EF/Dapper, Redis, MassTransit, Outbox/Inbox
│  └─ Test.Common.Presentation/    # Endpoint auto-discovery, ProblemDetails results
│
└─ Modules/
   └─ Users/              # ★ Example module — copy this to create your own
      ├─ Test.Modules.Users.Domain/
      ├─ Test.Modules.Users.Application/
      ├─ Test.Modules.Users.Infrastructure/
      ├─ Test.Modules.Users.Presentation/
      └─ Test.Modules.Users.IntegrationEvents/
```

## 🚀 Getting Started

### 1. Start infrastructure

```bash
docker compose up -d
```

This starts PostgreSQL, Redis, and Seq.

| Service    | Port                           |
| ---------- | ------------------------------ |
| PostgreSQL | `5432`                         |
| Redis      | `6379`                         |
| Seq        | `8081` — http://localhost:8081 |

### 2. Run the API

```bash
dotnet run --project src/API/API.csproj
```

Then open:

- http://localhost:5134
- https://localhost:7117 (if using the `https` launch profile)
- Swagger UI in Development

## ⚙️ Configuration

Connection strings and module options live in `src/API/appsettings.json`
and `src/API/appsettings.Development.json`.

PostgreSQL (from `docker-compose.yml`):

```text
Host=localhost;Port=5432;Database=Test;Username=postgres;Password=postgres
```

## 🛠️ Customizing

- **Rename** `Test.Common.*` / `Test.Modules.Users.*` to your own prefix.
- **Keep or remove** `Users` — copy the folders to create your own modules.
- **Swap infrastructure** — the abstractions in `Common` (event bus, cache,
  clock, data access) are interfaces, so you can replace the implementations
  without touching your business logic.
- **Run everything in Docker:**

```bash
docker compose up --build
```

Stop:

```bash
docker compose down
```
