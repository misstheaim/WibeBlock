# Part — Platform

> Backend services behind the Connected and Cloud modes, and the platform app that hosts the Studio. Phases 0 and 2–6 in the [master plan](../../00-master.md): the project starts with a **platform skeleton** (Phase 0, D-33); the rest of the platform track runs alongside the Studio after its alpha (D-25). Epic IDs `P-nn`.
> **Local first.** Everything here runs on the developer's machine under .NET Aspire + Docker (and a local Kubernetes cluster) with zero cloud cost. Cloud deployment is one late epic (P-13) and is optional.

## 1. Scope

The platform app and its UI kit, accounts and profiles, server-side storage of projects, server-side AI generation with our key, server-side export, plans/billing/metering, notifications, the website, and the infrastructure to run all of it locally and later in Azure.

## 2. Features

| Feature | What it covers | Epics |
|---|---|---|
| [Foundation](foundation/foundation.md) | .NET solution, Aspire, conventions, OpenTelemetry; Terraform cloud deployment with release workflows | P-01, P-13 |
| [Gateway](gateway/gateway.md) | YARP entry point for APIs: routing, JWT validation, rate limiting, later SignalR pass-through; not the BFF (D-34), not in front of Identity (D-43) | P-02 |
| [Identity](identity/identity.md) | OpenIddict OIDC server for authentication only: Razor login pages, GitHub login, account security, tokens | P-03 |
| [Core API](core-api/core-api.md) | Modular monolith: Accounts (P-19), Projects, Realtime (SignalR), Billing, Metering, Prompt Library | P-04, P-06, P-09, P-10, P-11 |
| [Notifications](notifications/notifications.md) | Its own service fed by Kafka events (D-47): in-app notifications first, then email and preferences, later live updates and push | P-12 |
| [AI service](ai-service/ai-service.md) | AI Generation service: gRPC streaming, Anthropic SDK, fake provider | P-05 |
| [Export service](export-service/export-service.md) | Node gRPC service running codegen: zip, GitHub push | P-07 |
| [Platform app](platform-app/platform-app.md) | React Router v8 host for the Studio with server rendering and a BFF (D-26, D-34): UI kit, shell, sign-in, profile and account, editor route; the Studio's platform adapters; account extras; Astro landing page | P-17, P-08, P-18, P-19, P-20, P-16, P-14 |
| [Serverless jobs](serverless-jobs/serverless-jobs.md) | Azure Functions: Stripe webhook intake, export cleanup, asset thumbnails | P-15 |

## 3. Platform skeleton (Phase 0)

The first milestone of the whole project (D-33): the platform app with a Studio stub, simple authentication, profile management and a basic UI, then the backend skeleton it talks to. **Frontend first**: API data is mocked with MSW until the backend exists, adjusting the frontend where the real API differs; the mocks then stay as a frontend mode with real sign-in (D-43). Sign-in is not mocked: a fixed mock user stands in until P-18, which is built after Identity (D-39).

| Step | Epic (skeleton stories) | Result |
|---|---|---|
| 1 | [P-17](platform-app/epics/P-17-ui-foundation.md) UI foundation (US-1…US-4) | `packages/ui` with light/dark tokens and base components |
| 2 | [P-08](platform-app/epics/P-08-platform-app-shell.md) Platform app shell (US-1…US-4, US-6) | Server-rendered app: layouts, dashboard placeholder, editor stub, loading and error states, mocked backend |
| 3 | [P-19](platform-app/epics/P-19-profile-and-account.md) Profile & account (US-1, US-2, US-4) | Profile, display name, account page, against mocks with a fixed mock user |
| 4 | [P-01](foundation/epics/P-01-backend-foundation.md) Backend foundation | C# Aspire AppHost, OTel, Core API with one project per module and the Accounts schema, OpenAPI + Scalar, Postgres, migration worker |
| 5 | [P-03](identity/epics/P-03-identity-service.md) Identity service (US-1, US-2, US-6) | Own database and migration worker; Razor sign-up and sign-in; signed JWTs with profile claims; Scalar signs in through it |
| 6 | [P-18](platform-app/epics/P-18-bff-authentication.md) BFF authentication (US-1…US-5) | Sign in/out through Identity (reached directly); Redis in the AppHost for sessions; refresh; `/api/*` forwarding, against the mocked API |
| 7 | [P-02](gateway/epics/P-02-gateway.md) Gateway | APIs only: routing to the Core API, JWT at the edge, rate limits |
| 8 | P-19 US-5 | Accounts module live, tried in Scalar through the Gateway |
| 9 | P-19 US-6 | The real API by default, the mocks kept as a frontend mode with real sign-in: the skeleton runs end to end |
| 10 | [P-12](notifications/notifications.md) Notifications, first slice (D-47) | Kafka in the AppHost; the Accounts module publishes `account.created` through an outbox; the Notifications service stores a welcome notification; a bell in the platform app |
| 11 | P-03 US-3, US-4, US-5, the rest of US-2, and P-18 US-6 | The paused Identity stories (D-46, D-48): password reset, GitHub login, account security, lockout and rate limits |
| 12 | P-08 US-5, P-19 US-3, P-17 US-5 | Light/dark switch without a flash, the mode saved to the profile, Storybook for the kit (moved after the backend, D-40) |

Steps 4 to 11 are the **backend skeleton** (D-43, order in D-46). It is done when `aspire run` starts everything and a user signs up, signs in through the platform app (email or GitHub) and uses the profile and account pages on the real backend, visible as one trace in the Aspire dashboard, and a new user finds a welcome notification that arrived through Kafka.

The landing page (P-20) is unscheduled (D-39, D-43).

Platform user stories carry stage tags like Studio ones (D-33): `[skeleton]` (Phase 0), `[foundation]` (Phase 2), `[connected]` (Phase 3), `[later]` (Phase 4 and beyond). After the skeleton the Studio alpha follows, and the platform track continues with P-04 in Phase 2.

## 4. Services and data stores

| Service | Runtime | Why separate |
|---|---|---|
| Platform app | Node, React Router v8 | Server rendering and the BFF: sessions and tokens stay on its server (D-26, D-34) |
| Gateway | .NET, YARP | One place for cross-cutting concerns; learn YARP |
| Identity | .NET, ASP.NET Identity + OpenIddict | Different lifecycle and security posture; others only validate JWTs |
| Core API | .NET modular monolith | Product logic together until a split is justified (L-06) |
| Notifications | .NET | Consumes events at its own pace, own database; a real process boundary for Kafka (D-47) |
| AI Generation | .NET, official `Anthropic` NuGet | Long-running, streams, scales differently, isolates the API key |
| Export | Node, `packages/core` | Codegen is TypeScript; polyglot gRPC boundary |
| Functions | Azure Functions, .NET isolated worker | Small event jobs that must run while the cluster is stopped (D-18) |

| Store | Used for | Local | Cloud |
|---|---|---|---|
| PostgreSQL | Store of record: identity, projects as JSONB, versions, billing, metering, outbox; EF Core per module, plain SQL (Npgsql or Dapper) considered for each new database feature (D-44) | Docker | Flexible Server, burstable |
| Redis | Platform app sessions, cache, rate limits, SignalR backplane, locks | Docker | Azure Cache (basic) or in AKS |
| Blob | Assets, export zips | Azurite | Azure Blob |
| Message bus | Work queues (later, L-01) | RabbitMQ (Docker; operator in kind) | Azure Service Bus (Standard) |
| Kafka | Events between services, from P-12 (D-47); later projections and analytics | Docker, one container (image chosen in P-12); Strimzi in kind | Strimzi in AKS or Event Hubs |
| Neo4j | Design Graph read model (Learning track) | Docker | Aura Free |
| Secrets | | Aspire user secrets | Key Vault |

## 5. Request flows

**Sign-in (D-34):** `browser → platform app (BFF) → redirect to Identity (Razor login, or GitHub) → callback to the platform app → code exchanged for tokens → tokens kept in the server session (Redis) → browser gets an httpOnly session cookie`. The browser and the platform app's server reach Identity directly at its issuer URL, never through the Gateway (D-43, D-46). The platform app's server refreshes the access token on demand, with a lock per session (P-18 US-4). Page data: `platform app loader → Gateway (JWT check) → Core API (JWT check) → module`. Browser calls: `browser → platform app /api/* (token attached) → Gateway → service`. In Phase 0 before the backend exists: MSW instead of the Gateway and a fixed mock user instead of sign-in (D-33, D-39).

**Interactive generation:** `Studio (in the platform app, through its BFF) → Gateway → Core API (quota, create Generation) → gRPC stream → AI Generation → Claude → tokens stream back → SignalR → Studio; Core API stores body, writes outbox event generation.completed`

**Export:** `Studio → Core API (ExportJob) → gRPC → Export service (codegen, zip → Blob or GitHub push) → status via SignalR → download URL`; a timer Function deletes expired zips (P-15).

**Stripe webhooks:** `Stripe → webhook Function (verify signature) → Service Bus queue → Billing module (idempotent)`. Before P-15: `Stripe → Gateway → Core API`.

**Async (D-47):** `outbox → Kafka (account.created first; later generation.completed, tokens.used, project.changed, billing.*, export.completed) → Notifications, Metering, Design Graph, Analytics`. Work queues (batch regeneration, webhook intake) go to the message bus when one is needed (L-01).

**Notification by email (P-12, second slice):** `Kafka event → Notifications → gRPC → Core API (email, display name) → email`. Internal, so not through the Gateway. The in-app list is `platform app → Gateway → Notifications`.

## 6. Running locally and in the cloud

- **Frontend only (Phase 0, steps 1–3):** `pnpm` scripts from the repo root with MSW; no Docker or .NET needed.
- **Frontend mode (from P-19 US-6, D-43):** the AppHost starts only Identity, Postgres, Redis and Mailpit plus the platform app with API mocks: real sign-in, mocked API, no Core API or Gateway.
- **Aspire AppHost** orchestrates every service (including Node and the platform app's dev server) and the containers; OTel dashboard included. **kind/k3d** with Helm charts for deployment exercises (L-08).
- **Cloud (P-13), cheapest first:** Terraform state + Key Vault + Blob (~€1/mo) → Static Web Apps for the landing page (free; the platform app runs as a Node container, D-26) → PostgreSQL burstable (~€15/mo, stoppable) → AKS free control plane + 1 small node (~€35/mo running, stop when idle) → Service Bus Standard (~€10/mo, once L-01 exists) / Aura Free → Functions on a consumption plan (free grant covers this load) → Kafka (Strimzi on the cluster or Event Hubs; costed in P-13, since Notifications needs it, D-47). Container Apps is skipped on purpose (D-09).
