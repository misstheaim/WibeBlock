# Feature — Foundation

> Part: [Platform](../platform.md) · Epics: P-01, P-13

## Purpose

The skeleton every service stands on (solution layout, Aspire, conventions, observability) and, much later, the Terraform-driven Azure deployment.

## Design notes

- `backend/` is .NET only (D-32): `WibeBlock.slnx`, `src/` with `AppHost` (Aspire, a C# project), `ServiceDefaults` (OTel, health, resilience), one project per .NET service (the Core API with one project per module) a migration worker per service with a database, and `Shared.Contracts` (C# types built from the root `contracts/`: protos in `contracts/proto/`, event and project schemas in `contracts/json-schema/`; created with the first contract that needs it), `tests/` with Testcontainers. The Node apps (platform app, Export service) live in `apps/` and are registered in the AppHost from there.
- The AppHost also runs the platform app's dev server, whose Node OpenTelemetry SDK reports to the same dashboard. Resources arrive with their first user: Postgres in P-01, Identity and Mailpit in P-03, Redis in P-18, the Gateway in P-02, Kafka and the Notifications service in P-12 (D-43, D-46, D-47). One AppHost setting starts the frontend mode (real Identity, mocked API; P-19 US-6).
- **Database per service, schema per module** (D-43): `coreapi` with a schema per module, `identity` for Identity, on one local Postgres. Migrations run in a worker before each service starts; production migrations come with P-13.
- .NET services serve HTTPS with the .NET development certificate; the AppHost makes the platform app's Node server trust it. OpenAPI with Scalar as the dev explorer.
- .NET code style and checks (`.editorconfig`, nullable, central package versions, `dotnet format`; warnings stay warnings, D-45) are documented next to the pnpm checks.
- Core API module template: own EF `DbContext` and schema, public interface + in-process events only, no cross-module table access (enforced by project boundaries; an architecture test optionally).
- OTel from day one (D-10): traces, metrics, logs through Aspire locally; exporter swap for Grafana/Azure Monitor later (L-03).
- No CI on pull requests (D-13). GitHub Actions is used only for release workflows (build and publish images, deploy), introduced in P-13.
- Cloud: Terraform modules mirroring the cheapest-first steps; stop/start scripts and budgets; one `dev` environment first.

## Epics

| ID | Epic | Summary | Depends on | Phase |
|---|---|---|---|---|
| [P-01](epics/P-01-backend-foundation.md) | **Backend foundation** | Solution layout, C# Aspire AppHost (services, containers, platform app), ServiceDefaults with OTel, Core API with one project per module and the Accounts schema, OpenAPI + Scalar, EF Core + Postgres, migration worker, .NET checks; later Azurite, enforced module boundaries and a backend diagnostics page. | — | 0, 2 |
| [P-13](epics/P-13-cloud-deployment.md) | **Cloud deployment (Azure, Terraform)** | Terraform modules per cost step (including the Functions app from P-15), GitHub Actions release workflows (tag → build → registry → deploy), dev/prod environments, Key Vault secrets, cost controls, runbook. | P-01…P-08, L-08 | 6 |
