# P-03 — Identity service

> Part: Platform · Phase: 0, 2, 3 · Stages: skeleton, foundation, connected · Depends on: P-01, P-17 (its stylesheet) · Status: in progress

> **Order (D-46):** US-2 with the rest of US-6 first; then this epic pauses for P-18, P-02, P-19 and the first slice of P-12; then US-3, US-4, US-5.

## Goal
WibeBlock gets its own OpenID Connect provider (D-07): people sign up with email or GitHub, confirm their email, sign in, reset a forgotten password and manage how they sign in, on pages that look like the rest of the product. The platform app (P-18) signs users in through it as a confidential client; other services only validate the tokens it issues. Identity handles **authentication and account security only**; profile data lives in the Core API (D-34). The browser and the platform app's server reach it **directly**, not through the Gateway (D-43).

## Scope
- In: the Identity service project in the AppHost with its **own `identity` database** and **its own migration worker** (D-43); ASP.NET Core Identity as the user store; OpenIddict as the authorization server (discovery, JWKS, authorization, token, end-session and revocation endpoints); Authorization Code + PKCE and refresh tokens; the platform app registered as a confidential client; a development-only client for the Scalar explorer; Razor Pages UI for sign-up, sign-in, sign-out, email confirmation, forgot and reset password, GitHub login and account linking, account security (change password, linked logins, sign out everywhere); email through Mailpit (added to the AppHost here); token format, lifetimes and signing keys; lockout and rate limits on the login and token endpoints; HTTPS with the .NET dev certificate; styling with the `@wibeblock/ui` stylesheet. Later: Google login, roles and service-to-service clients.
- Out (and where it lives instead): the client side of the flow (P-18); profile data (P-19); JWT validation of API calls (P-02 at the edge, and each service); plan claims (P-09); the mobile app client (Mobile part, Phase 7); a public edge in front of Identity in the cloud (the ingress, P-13, L-08).

## Concepts and model
- **User** (ASP.NET Core Identity): id (becomes `sub`), email, email confirmed, password hash, lockout data, security stamp, external logins (provider + provider user id).
- **Client applications** (OpenIddict): the platform app (confidential, Authorization Code + PKCE, refresh tokens, redirect and post-logout URLs) and, in development only, the **Scalar explorer** (public client, Authorization Code + PKCE, its own redirect URL), so "Authorize" in Scalar signs in through Identity. Seeded from configuration by the migration worker, not created by hand.
- **Scopes and claims:** `openid`, `profile`, `email`, `offline_access`, and an API scope for the Core API (the access token's audience). Claims: `sub`, `email`, `email_verified`, `name`, `picture` (e.g. the GitHub avatar).
- **Tokens (D-43):** short-lived access tokens (minutes), rotating refresh tokens with reuse detection, ID tokens for the client. Access tokens are **signed JWTs without encryption** (OpenIddict's default encryption is turned off for the API audience), so the Gateway and every service validate them with standard JWT validation through the JWKS endpoint, in any language. Access tokens carry the **profile claims** (`email`, `name`, `picture`) as well as `sub`, so the Core API can create and refresh profiles without calling Identity (P-19 US-5).
- **Issuer:** one URL, set explicitly in configuration (Aspire passes Identity's URL locally; a fixed public address such as `auth.<domain>` in the cloud), never taken from the incoming request. Every token carries it and the discovery document lists every endpoint under it, so the browser and the platform app's server use the same address.
- **Signing keys:** persistent development keys (not ephemeral), so restarts don't invalidate every session; certificates from Key Vault in the cloud (P-13).
- **Account linking:** an external login is linked to an existing account only after the user proves ownership of that account (signs in with its password); never merged silently by matching email.
- **Brute-force protection:** account lockout after repeated failures plus rate limits on the login page and the token endpoint, inside Identity, which knows which account is attacked (D-43).

## User stories
- **US-1** `[skeleton]` As a new user, I can sign up with my email and a password and confirm my email, so that I have a WibeBlock account.
  - Acceptance: from the login page, "Create account" opens a sign-up page with password rules shown up front; a confirmation email arrives in Mailpit (running in the AppHost); the link confirms the email and signs me in; unconfirmed accounts cannot sign in and can resend the email; the pages use the app's tokens and follow the OS light/dark setting.
  - Notes (#47): split. Done first: Razor Pages styled with the kit (the Tailwind CLI in the workspace package `@wibeblock/identity`, watched under Aspire) and a sign-up page that shows the password rules from `IdentityOptions` (15 characters, no composition rules, per NIST SP 800-63B rev 4), creates an unconfirmed user and answers an existing email exactly like a new one. Part 2: Mailpit, the confirmation email and link (confirms and signs in), a minimal login page that refuses unconfirmed accounts, resend, and a notice email to the owner when someone signs up with an existing address.
  - Notes (#49): part 2 done. Mailpit through the Community Toolkit integration; plain-text emails over MailKit, sent during the request, through `IEmailSender<User>` (confirmation, reset) and an own `IAccountNotices` (the existing-address notice). The link opens a page with a button and the POST confirms (link scanners can't use it up), renews the security stamp (single-use link) and signs in; an already-confirmed account gets its own message without being signed in. A repeated sign-up of an unconfirmed account replaces its password and stamp, against account pre-hijacking (see Risks). The login page shows "confirm your email first" only after checking the password; a resend page answers the same for every email. Confirmation tokens keep the default 1-day lifetime. Lockout, rate limits and sign-out stay in US-2.
- **US-2** `[skeleton]` As a user, I can sign in and out of the platform app through Identity, so that one account opens the product.
  - Acceptance: the platform app's sign-in (P-18 US-1; until it exists, "Authorize" in Scalar runs the same flow) shows Identity's login page and returns me signed in; discovery and JWKS documents are served under the configured issuer; the ID token carries `sub`, `email`, `email_verified`, `name`, `picture`; signing out from the platform app also ends the Identity session; a wrong password shows a generic message; repeated failures lock the account for a while; too many attempts from one client on the login page or the token endpoint get a "try again later" answer (429 on the token endpoint).
  - Notes (#51): split, with the rest of US-6. Part 1 done: OpenIddict 7.10 with its EF Core stores in the `identity` database; Authorization Code with PKCE required for every client; minimal API authorization and token endpoints in pass-through mode, no consent page (every client is our own), so a signed-in user gets a code at once. Claims are added only for granted scopes, each with explicit destinations. Email sign-ups have no name, so `name` holds the part of the email before `@` until a real name exists (GitHub in US-4, or a sign-up field); `picture` waits for US-4. Part 2: refresh tokens with rotation and reuse detection, sign-out (end session), the platform app's client, lockout and rate limits.
- **US-3** `[skeleton]` As a user who forgot my password, I can reset it by email, so that I can get back in.
  - Acceptance: "Forgot password" sends a reset link to Mailpit; the page says the same thing whether or not the email exists; the link expires and works once; after the reset, existing refresh tokens are revoked.
- **US-4** `[skeleton]` As a user, I can sign in with GitHub, so that I don't need another password.
  - Acceptance: "Continue with GitHub" works for new users (account created with GitHub's verified email and avatar as `picture`) and for returning users; if an account with that email already exists, I'm asked to sign in with its password once to link GitHub; the GitHub OAuth app's client secret is in user secrets, not in the repo.
- **US-5** `[skeleton]` As a user, I can manage how I sign in, so that my account stays secure.
  - Acceptance: account security pages (reached from the platform app's `/account`, P-19 US-4) let me change my password, link or unlink GitHub (I can't remove my last way to sign in), and "sign out everywhere", which revokes all my refresh tokens so other devices must sign in again when their access token expires; each page has a way back to the platform app; an endpoint for the signed-in user (the userinfo endpoint or a small account API, decided in the ticket) returns my email, whether it is verified and my linked sign-in methods, for the platform app's `/account` page (shape: P-19 US-4 notes).
- **US-6** `[skeleton]` As a developer, tokens, keys and clients are configured deliberately, so that the system is secure and pleasant in development.
  - Acceptance: access tokens are signed JWTs readable with the JWKS (encryption off for the API audience) and carry `sub`, `email`, `name` and `picture`; access token lifetime of a few minutes, refresh tokens rotating with reuse detection, documented lifetimes; the issuer comes from configuration; signing keys persist across restarts in development; Identity serves HTTPS with the .NET dev certificate; Identity's migration worker creates its database and seeds the platform app client and the Scalar dev client from configuration; "Authorize" in the Core API's Scalar signs in through Identity and the calls carry the token.
  - Notes (#45): split. Done first: the `Identity` service over HTTPS, its `identity` database and migration worker, and ASP.NET Core Identity's user store (`IdentityUserContext<User>`: no role tables until US-8) in `Identity.Data`. The rest (tokens, keys, issuer, client seeding, Scalar) comes with US-2 and OpenIddict.
  - Notes (#51): the issuer comes from the AppHost and every endpoint address is absolute under it; access tokens are signed JWTs without encryption, 5 minutes; persistent development certificates, any other environment stops at startup until real ones exist (P-13). The worker creates or updates the `coreapi` scope (resource `coreapi`, the audience) and, in Development only, the public `scalar` client from its configuration on every run. Scalar's "Authorize" uses an OAuth 2 scheme in the Core API's OpenAPI document; Identity allows Scalar's origin by CORS in Development. The platform app's client comes with US-2 part 2.
- **US-7** `[foundation]` As a user, I can sign in with Google too, so that I can use the account I prefer.
  - Acceptance: same behaviour as GitHub (US-4) with Google; linking rules identical.
- **US-8** `[connected]` As a developer, services can call each other with their own tokens and admins have a role, so that service-to-service calls and admin features are authorised.
  - Acceptance: Client Credentials clients exist for services that need them (first: when P-05 or P-07 call back into the Core API); an `admin` role appears as a claim and protects admin-only endpoints.
  - Notes: the "admin gRPC lookup" from the old plan is dropped unless a service actually needs it. The first service client is probably Notifications, for its gRPC lookup in the Core API (P-12, second slice, D-47); then the Client Credentials part is done with it, earlier than this stage.

## UX notes
- The login pages are the first thing new users see: same tokens, type and spacing as the app (P-17), WibeBlock logo, one clear primary action per page, plain-language errors.
- "Continue with GitHub" sits above the email form; the password rules are visible before typing.

## Technical design
- ASP.NET Core with Razor Pages for the UI; ASP.NET Core Identity with EF Core on Postgres in the `identity` database; OpenIddict server with its EF Core stores in the same database; the authorization and logout endpoints in pass-through mode so Razor Pages render the UI.
- A migration worker of its own (the P-01 pattern) applies Identity's migrations and seeds the clients before Identity starts.
- Styling: the Tailwind CLI builds a stylesheet from `@wibeblock/ui`'s tokens plus classes used in the Razor views (no React here).
- Email through an abstraction with an SMTP implementation pointed at Mailpit.
- ASP.NET Core rate limiting on the login and token endpoints, next to Identity's lockout.
- Security headers (CSP, frame-ancestors, HSTS outside development); antiforgery on all forms; Data Protection keys persisted.

## Learning notes
Concepts in a sensible order:
1. **ASP.NET Core Identity**: user store, password hashing, lockout, email confirmation and reset tokens, external logins.
2. **OpenIddict**: server setup, endpoints, pass-through mode, application and scope registration, claims destinations (which claim goes into which token).
3. **Token design**: JWT structure, signing vs encryption, lifetimes, refresh rotation and reuse detection, revocation, JWKS, the issuer.
4. **External OAuth providers**: a GitHub OAuth app, callback URLs, safe account linking.
5. **Razor Pages** and server-rendered forms with antiforgery.
6. **Security**: rate limiting and lockout against password guessing, security headers, OWASP authentication guidance, local HTTPS and certificate trust.

References: [OpenIddict documentation](https://documentation.openiddict.com), [OpenIddict samples](https://github.com/openiddict/openiddict-samples), [ASP.NET Core Identity](https://learn.microsoft.com/aspnet/core/security/authentication/identity), [external login providers](https://learn.microsoft.com/aspnet/core/security/authentication/social/), [GitHub OAuth apps](https://docs.github.com/apps/oauth-apps/building-oauth-apps/authorizing-oauth-apps), [Razor Pages](https://learn.microsoft.com/aspnet/core/razor-pages/), [rate limiting middleware](https://learn.microsoft.com/aspnet/core/performance/rate-limit), [OWASP Authentication Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Authentication_Cheat_Sheet.html), [Tailwind CLI](https://tailwindcss.com/docs/installation/tailwind-cli), [dotnet/eShop (Identity reached directly by the web app)](https://github.com/dotnet/eShop).

## Tests (optional)
Integration tests with Testcontainers for the risky rules pay off: account linking never merges by email alone, reset tokens are single-use, refresh-token reuse revokes the family, unlinking the last login is refused.

## Risks and open questions
- **The issuer must stay stable**: tokens and clients depend on it; set it from configuration from the first story.
- **Behind the ingress (cloud, P-13):** TLS ends at the ingress, so Identity must read forwarded headers and trust only the ingress, or it believes requests came over HTTP. Only the pages, the OIDC endpoints and discovery are public; health and admin endpoints stay internal (D-46).
- **Certificate trust**: the platform app's Node server and Scalar must trust the dev certificate, or discovery fails with confusing errors (P-01, P-18).
- **Styling Razor Pages with the kit** depends on P-17 keeping styles expressible as classes.
- OpenIddict is a toolkit, not a turnkey server: more to write than Duende IdentityServer or Keycloak, which is the point for learning; keep the UI scope small.
- Email deliverability does not matter locally (Mailpit); a real provider is chosen in P-13 / P-12.
- **Stale unconfirmed accounts (open, #49):** nothing deletes accounts that never confirm. Besides clutter, they are the window for **account pre-hijacking** (an attacker signs up with the victim's email and their own password and waits for the victim to confirm; Sudhodanan & Paverd, "Pre-hijacked accounts", USENIX Security 2022). US-1 closes the simple case: a repeated sign-up of an unconfirmed account replaces its password and security stamp, so only the latest sign-up's link works. Still open: a background job that deletes accounts unconfirmed after a few days (shrinks the race where the attacker signs up again after the victim); a story of its own.
- **Host header in email links (open, #49):** `Url.Page(..., protocol)` builds absolute links from the request's `Host` header, so a forged header would put an attacker's host into confirmation and reset emails. Before Identity is public, restrict `AllowedHosts` or build links from the configured issuer URL (US-6).
- **Breached-password check (open):** NIST SP 800-63B rev 4 ("SHALL") and OWASP require comparing new passwords against known breached and common passwords; no story covers it yet. In ASP.NET Core Identity it is a custom `IPasswordValidator<User>` querying the Pwned Passwords range API (k-anonymity); it would apply to sign-up, reset and change password.

## Done when
- [ ] (skeleton) Sign up with email confirmation, sign in, sign out, password reset and GitHub login work (through Scalar first, through the platform app once P-18 is done).
- [ ] (skeleton) Account security pages work, including sign out everywhere.
- [ ] (skeleton) Identity runs in the AppHost with its own database and worker; "Authorize" in Scalar signs in through it; its signed JWTs carry the profile claims and validate with the JWKS (used by P-02 and P-19 US-5).
- [ ] (foundation) Google login works.
- [ ] (connected) Service clients and the admin role exist.
