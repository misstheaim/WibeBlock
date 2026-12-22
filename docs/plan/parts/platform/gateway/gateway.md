# Feature — Gateway

> Part: [Platform](../platform.md) · Epics: P-02

## Purpose

Single entry point for API traffic from the platform app's server (and its `/api/*` forwarding route): routes to services, validates JWTs issued by Identity, applies rate limits, and later proxies SignalR/WebSockets. **APIs only**: Identity is reached directly (D-43). Kept in the backend skeleton for learning and as the entry point that later makes splitting services out of the Core API (L-06) invisible to the frontend.

## Design notes

- YARP in ASP.NET Core; routes configured from Aspire service discovery locally and from Helm values in Kubernetes.
- JWT validation at the edge plus per-service validation (defence in depth); the token is passed through unchanged, so services read claims from it rather than from forwarded headers.
- Routes in configuration; paths pass through unchanged, so each Core API module owns its prefix (`/accounts`, later `/projects`…).
- Rate limiting with the ASP.NET rate limiter: per user and per IP in memory first, Redis-backed and stricter on generation endpoints later.
- **Not the BFF** (D-34): sessions and cookies live in the platform app; the Gateway only sees bearer tokens. No CORS, because browsers never call it directly.
- **Private in the cloud at first** (D-46): no ingress rule, only the platform app's server calls it. It gets a public address when a client outside the cluster needs it (the mobile app, Stripe webhooks before P-15). Identity stays outside it in every case.
- Services behind it: the Core API first, then Notifications (P-12, D-47).
- Local TLS via dev certs.

## Epics

| ID | Epic | Summary | Depends on | Phase |
|---|---|---|---|---|
| [P-02](epics/P-02-gateway.md) | **Gateway (YARP)** | Routing through service discovery, JWT validation at the edge, per-user rate limits with 429, request telemetry, local TLS; later SignalR proxying and shared limits. | P-01, P-03 | 0, 3 |
