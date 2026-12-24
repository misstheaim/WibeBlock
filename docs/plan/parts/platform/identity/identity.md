# Feature — Identity

> Part: [Platform](../platform.md) · Epics: P-03

## Purpose

A self-hosted OpenID Connect provider (D-07): sign-up, login, external logins, account security, tokens for the platform app, later the companion app and service-to-service clients. **Authentication only** (D-34): profile data lives in the Core API's Accounts module (P-19).

## Design notes

- ASP.NET Core Identity for the user store + **OpenIddict** as the authorization server; flows: Authorization Code + PKCE for the platform app's server as a confidential client (BFF, D-26, D-34) and later for the mobile app, Client Credentials (service-to-service, when needed), rotating refresh tokens.
- External logins: **GitHub first** (skeleton), Google later; account linking only after the user proves ownership of the existing account.
- **Razor Pages** for login, sign-up, consent, reset and account security, styled with the `@wibeblock/ui` stylesheet (P-17) so they look like the app. Login UI never lives in the React app: the OIDC flow redirects to Identity's pages (D-34).
- Claims: `sub`, `email`, `email_verified`, `name`, `picture`; roles later; plan from Billing later (P-09). Access tokens are **signed JWTs without encryption** and carry the profile claims, so other services validate them with standard JWT validation through the JWKS endpoint and the Core API builds profiles from them (D-43).
- **Reached directly** by the browser and the platform app's server at one issuer URL set in configuration; not behind the Gateway (D-43, D-46), also for the mobile app later. Brute-force protection (lockout, rate limits on login and token) lives here. In the cloud, the cluster's ingress is the public entry point: Identity reads forwarded headers from the ingress only, and health or admin endpoints are not exposed.
- Its own `identity` database and its own migration worker, which also seeds the OpenIddict clients (the platform app, and a development-only client for the Scalar explorer) (D-43).
- Email through Mailpit locally. Confirmation and reset emails are sent by Identity itself, never through Kafka: their links are secrets (D-47).
- **Paused after the token server** (D-46): password reset, GitHub login and account security (P-03 US-3…US-5) come after the first slice of Notifications, and so do lockout and rate limits (#61, then per-email lockout #62; D-48), which must be done before Identity is public.
- The admin gRPC lookup from the first plan is dropped until a service needs it.
- There is no mock login server: the platform app's sign-in (P-18) is built after Identity, directly against it (D-39).
- Learning focus: OIDC flows, token lifetimes, refresh rotation, key handling, PKCE, account linking, security headers.

## Epics

| ID | Epic | Summary | Depends on | Phase |
|---|---|---|---|---|
| [P-03](epics/P-03-identity-service.md) | **Identity service** | OpenIddict server, Identity store, Razor sign-up/login/reset/account-security pages, GitHub login and linking, token lifetimes and keys, platform app client; later Google, roles, service clients. | P-01, P-17 | 0, 2, 3 |
