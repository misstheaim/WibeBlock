# P-01 — Backend foundation

> Part: Platform · Phase: 0, 2 · Stages: skeleton, foundation · Depends on: — (comes after the frontend skeleton epics, D-33) · Status: in progress

## Goal
The .NET side gets its skeleton: a solution in `backend/`, an **Aspire** AppHost that starts every service and container with one command (including the platform app's dev server), shared service defaults with **OpenTelemetry** from the first line (D-10), and a **Core API** shaped as a modular monolith with its first module (Accounts, P-19) on EF Core and Postgres, described by OpenAPI and explorable in **Scalar**. After this epic, every later service is "add a project, register it in the AppHost". It is the first epic of the backend skeleton step (D-43).

## Scope
- In: `backend/WibeBlock.slnx` with `src/` and `tests/` (D-32); a C# AppHost project; ServiceDefaults (OpenTelemetry, health checks, service discovery, HTTP resilience); the Core API host with one project per module and the module conventions; the OpenAPI document and the Scalar explorer; .NET code style and checks; Postgres with a persistent volume and the `coreapi` database; EF Core per module with its own schema; a migration worker that applies the Core API's migrations before it starts; the platform app in the AppHost, sending its server's traces to the dashboard; Azurite (foundation); enforced module boundaries (foundation); a backend diagnostics page (foundation).
- Out (and where it lives instead): Identity with its own database and migration worker (P-03); the Gateway (P-02); **Redis**, which arrives with its first user, the platform app's sessions (P-18, D-43); signing in to Scalar through Identity (P-03 US-6); the Accounts module's content (P-19 US-5); the AppHost's frontend mode (P-19 US-6); `Shared.Contracts` built from `contracts/` (with the first proto or schema that needs it: P-12); outbox and Kafka (P-12, D-47); message bus (L-01); production migrations (P-13); Kubernetes (L-08); cloud (P-13).

## Concepts and model
- **AppHost**: the C# program that describes the local system (projects, containers, Node apps, their references and environment) and starts it with a dashboard. Written in C# rather than the newer TypeScript AppHost: mature, most docs and samples, more C# practice (D-43).
- **ServiceDefaults**: one shared project every .NET service calls at startup: telemetry, health endpoints, service discovery, resilience for outgoing HTTP.
- **Modular monolith**: one deployable Core API; each module (Accounts first, Projects next) is **its own project** with its endpoints, its `DbContext` and its Postgres schema, and exposes only a public interface and in-process events (core-api.md). Inside a module, code is grouped by feature (vertical slices), not by technical layer. No module reads another module's tables.
- **Database per service, schema per module** (D-43): the Core API owns the `coreapi` database with one schema per module; Identity owns its own `identity` database (P-03). Locally both live on one Postgres container.
- **Migration worker**: a small project the AppHost runs before the Core API; it applies every module's pending migrations and exits, and the Core API waits for it. Each service with a database has its own worker (D-43).
- **Local data**: Postgres runs as a container with a named volume, so data survives restarts; a reset wipes it deliberately.
- **Mocks and the AppHost**: `pnpm dev:platform` runs the platform app with its MSW mocks (D-33); under the AppHost the mocks are off and every request goes to the real Core API, so a page whose endpoint doesn't exist yet shows its error state until it does. P-19 US-6 adds the frontend mode (mocks with real sign-in) as an AppHost setting.

## User stories
- **US-1** `[skeleton]` As a developer, I can start the whole platform with one command, so that working on it is as easy as the Studio.
  - Acceptance: `aspire run` starts Postgres, the Core API and the platform app's dev server; the Aspire dashboard lists them with their state and health; stopping the AppHost stops them all; under the AppHost the platform app runs without mocks and its requests reach the Core API; `pnpm dev:platform` alone still works as before, with its mocks; `docs/development.md` lists the prerequisites (.NET SDK, Aspire CLI, Docker, the trusted .NET dev certificate) and the command.
  - Notes: the first backend story: it creates the solution, an empty Core API host and ServiceDefaults; US-3 adds the module pattern and the .NET checks. The Core API's migration worker comes with US-4, when there is a schema to migrate. Identity, Mailpit and their worker come with P-03, the Gateway with P-02, Redis with P-18; there is no mock login server (D-39).
- **US-2** `[skeleton]` As a developer, I can follow a request through the backend in the dashboard, so that I understand and debug the system from day one.
  - Acceptance: calling a Core API endpoint from Scalar shows one trace spanning the Core API and its Postgres query; the platform app's server spans appear in the same dashboard; logs are structured and linked to their trace; basic metrics (request rate, duration, errors) are visible per service; health and liveness endpoints exist in development.
  - Notes: the trace from the platform app through the Core API to Postgres is checked in P-19 US-6, when the profile runs on the real API; the diagnostics page that shows it earlier is US-7 (D-43). The platform app (Node) needs the OpenTelemetry Node SDK pointed at the dashboard's OTLP endpoint, which Aspire passes as configuration.
  - Notes (#43): the database query comes from a dev-only Accounts slice, `GET /accounts/status` (applied and pending migrations), taken early from US-7. The platform app has its own setup file (`apps/platform/instrumentation.ts`: `NodeSDK` with the auto-instrumentations, exporters from the `OTEL_*` variables), preloaded through `NODE_OPTIONS` set by the AppHost, so plain `pnpm dev:platform` has no telemetry. Node logs aren't exported: the app logs with `console`.
- **US-3** `[skeleton]` As a developer, I can add a Core API module by following one documented pattern, so that modules stay consistent and separate.
  - Acceptance: the Core API host loads module projects that each register their own endpoints and services; the Accounts module is the first (empty endpoints are enough here; P-19 fills it); the OpenAPI document lists the modules' endpoints and Scalar shows it in development; the module conventions (projects, vertical slices, naming, what is public) and the .NET code style and checks (`.editorconfig`, nullable reference types, warnings as errors (dropped in D-45), central package versions, `dotnet format`) are written down, and the checks run next to the pnpm ones in `docs/development.md`.
  - Notes: builds on the solution and the Core API host from US-1. Each module's `DbContext` arrives with US-4, when there is a schema to migrate.
- **US-4** `[skeleton]` As a developer, each module's database schema is created and updated automatically on my machine, so that I never run migrations by hand during development.
  - Acceptance: each module registers its own `DbContext` and has its own schema and migrations in the `coreapi` database; `aspire run` starts the migration worker first, and the Core API serves traffic only after it has finished; a failed migration stops the start with a clear error in the dashboard; data persists across restarts; a documented command resets local data.
  - Notes (#41): the first migration creates only the `accounts` schema and its history table; the `profiles` table, and with it the Postgres naming and type differences, come with P-19 US-5. The worker (`CoreApi.MigrationWorker`) reaches each module only through a public `Migrate<Module>DatabaseAsync`, so the `DbContext` stays internal. Aspire's container runtime is pinned to Docker: with Docker Desktop stopped it silently fell back to WSL Containers, with its own volumes.
- **US-5** `[foundation]` As a developer, I have local blob storage and the conventions for using it, so that Projects (P-04) can store assets and exports.
  - Acceptance: Azurite runs in the AppHost with a volume; a service can reach it by name through configuration; the Aspire dashboard shows it.
- **US-6** `[foundation]` As a developer, modules cannot reach into each other's internals, so that the monolith can later be split (L-06).
  - Acceptance: a module's internal types are not accessible from other modules (compile-time, through `internal` in the module projects); modules communicate through a public interface or in-process events, shown by one real example once Projects exists (e.g. Projects reads a user's display name through the Accounts interface); the rules are documented.
- **US-7** `[foundation]` As a developer, I can open one page that shows and diagnoses the backend, so that I see at a glance what runs and how a request travels.
  - Acceptance: a dev-only page in the platform app (under `/dev/*`) shows each backend service's state (reachable, version, the Core API's applied migrations) through a small status endpoint; loading it produces one trace from the platform app through the Gateway and the Core API to Postgres in the dashboard; the page and its endpoint exist only in development.
  - Notes: the Accounts module's dev-only `GET /accounts/status` (#43) is the first piece of the status endpoint.

## UX notes
No end-user UI. The developer experience is the product: one command, one dashboard, readable logs. The diagnostics page (US-7) is a developer tool under `/dev/*`, in the style of the existing dev pages.

## Technical design
- .NET 10 (LTS), `WibeBlock.slnx`, `backend/src/AppHost`, `backend/src/ServiceDefaults`, `backend/src/CoreApi` (host), one project per module (`CoreApi.<Module>`, e.g. `CoreApi.Accounts`; conventions in `docs/conventions.md`) and the migration worker.
- Aspire hosting integrations for Postgres; the JavaScript hosting integration for the platform app (a Vite app run with pnpm).
- EF Core with Npgsql; one `DbContext` per module with its own default schema and migrations history table; the migration worker applies them, following Aspire's documented pattern.
- OpenAPI generated by ASP.NET Core; Scalar as the dev-only explorer (D-43).
- Central package management (`Directory.Packages.props`) and shared build settings (`Directory.Build.props`) for the solution.
- HTTPS with the .NET development certificate for the .NET services (D-43); the platform app's dev server stays on `http://localhost`.

## Learning notes
Concepts in a sensible order:
1. **Aspire**: AppHost, resources, references and service discovery, wait dependencies, the dashboard, integrations for containers and Node apps.
2. **OpenTelemetry**: traces, spans, context propagation (W3C `traceparent`), metrics, logs; auto-instrumentation in .NET and Node; OTLP.
3. **ASP.NET Core hosting**: the generic host, configuration sources, dependency injection, health checks.
4. **Modular monolith**: module boundaries, vertical slices, in-process events, why one `DbContext` per module, database per service vs schema per module.
5. **EF Core migrations** and how to run them safely across environments (a migration worker now, a Kubernetes Job later). Schemas and transactional DDL are met here; identifier case and naming and types follow with the first table in P-19 US-5, and together they start the Postgres vs SQL Server comparison of L-13 (D-44).
6. **OpenAPI** in ASP.NET Core and the Scalar explorer.
7. **.NET code quality**: `.editorconfig`, analyzers, nullable reference types, central package management.

References: [Aspire docs](https://aspire.dev), [JavaScript apps in the AppHost](https://aspire.dev/integrations/frameworks/javascript/), [EF Core migrations in Aspire](https://aspire.dev/integrations/databases/efcore/migrations/), [OpenTelemetry concepts](https://opentelemetry.io/docs/concepts/), [OpenTelemetry .NET](https://opentelemetry.io/docs/languages/dotnet/), [OpenTelemetry JavaScript (Node)](https://opentelemetry.io/docs/languages/js/), [EF Core migrations](https://learn.microsoft.com/ef/core/managing-schemas/migrations/), [Npgsql EF Core provider](https://www.npgsql.org/efcore/), [OpenAPI in ASP.NET Core](https://learn.microsoft.com/aspnet/core/fundamentals/openapi/overview), [Scalar for .NET](https://guides.scalar.com/scalar/scalar-api-references/integrations/net-aspnet-core), [Central package management](https://learn.microsoft.com/nuget/consume-packages/central-package-management), [Modular monolith with DDD (reference repo)](https://github.com/kgrzybek/modular-monolith-with-ddd).

## Tests (optional)
An architecture test (e.g. NetArchTest or ArchUnitNET) that fails when a module references another module's internals would back up US-6. xUnit + Testcontainers starts with the Accounts module (P-19), written by hand first (D-16).

## Risks and open questions
- **OpenTelemetry in the platform app's dev server** (resolved, #43): preloaded with `NODE_OPTIONS=--import ./instrumentation.ts`, it traces page requests and `fetch` under Vite with hot reload working, without an ESM loader hook. The production container (P-13) must preload it the same way and call `sdk.shutdown()` on `SIGTERM` to flush the last spans; the dev setup leaves that out.
- **Two ways to run the frontend** (plain `pnpm` with mocks, and under Aspire without them): keep both working; the AppHost sets `API_MOCKS=off`; P-19 US-6 adds the AppHost's frontend mode.
- **The dev certificate and Node**: the platform app's server doesn't trust the .NET dev certificate by itself; under the AppHost, Aspire passes it to Node by default (`NODE_EXTRA_CA_CERTS`), so the platform app calls the Core API over HTTPS. Plain `pnpm dev:platform` has no such trust (P-03, P-18 rely on this).
- Aspire evolves quickly (new CLI, renamed packages); follow the current docs, not older blog posts.

## Done when
- [x] (skeleton) `aspire run` starts Postgres, the migration worker, the Core API and the platform app; the dashboard shows them healthy.
- [x] (skeleton) A call from Scalar is one trace from the Core API to Postgres; the platform app's spans are in the dashboard.
- [x] (skeleton) The Accounts module project has its schema, created automatically; module conventions and .NET checks are documented.
- [ ] (foundation) Azurite runs; module boundaries are enforced; the diagnostics page shows the backend and its trace.
