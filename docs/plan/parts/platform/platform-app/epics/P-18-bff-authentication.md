# P-18 — BFF authentication

> Part: Platform · Phase: 0 · Stages: skeleton · Depends on: P-08, P-01, P-03 US-2 and US-6 (P-03 US-4 for US-6) · Status: ready

## Goal
Users sign in and out of the platform app with OpenID Connect, and the browser never sees a token. The platform app's Node server is the **backend-for-frontend** (D-26, D-34): it runs the Authorization Code flow with PKCE as a confidential client, keeps tokens in a server-side session, gives the browser only an httpOnly cookie, refreshes tokens quietly and attaches them to API calls. It is built right after Identity's token server and before the Gateway (D-46), with the API still mocked, directly against the Identity service (P-03), which it reaches at Identity's issuer URL without going through the Gateway (D-43); there is no mock login server (D-39). It also brings **Redis** into the AppHost, as the session store (D-43).

## Scope
- In: OIDC client in the platform app server with `openid-client` (discovery, authorization request with state, nonce and PKCE, code exchange, ID token validation); Redis in the AppHost and a Redis session store from the first story; the session cookie; trust of the .NET dev certificate in the platform app's server; sign-in, sign-out (including at the login server), protected routes with return to the requested page; token refresh; session-expired flow; `/api/*` forwarding route for browser calls; CSRF protection.
- Out (and where it lives instead): the login, sign-up and reset pages themselves (Identity's Razor Pages, P-03); JWT validation of API calls (P-02, and each service); profile data (P-19); WebSocket and SignalR forwarding (P-06, P-16).

## Concepts and model
- **Roles in the flow:** the browser (user agent), the platform app server (OIDC **confidential client**, the BFF), the login server (Identity; the **authorization server**, reached directly by the browser and the server at its issuer URL) and the API (Gateway → Core API; the **resource server**).
- **Session:** a random session id in a cookie (HttpOnly, Secure, SameSite=Lax, path `/`); on the server the session holds the access token, refresh token, ID token, expiry times and the user's basic claims (`sub`, name, email, picture). Store: Redis from the first story (D-43), so restarts and hot reloads keep the session.
- **Login transaction:** short-lived data kept between the redirect to the login server and the callback: `state`, `nonce`, PKCE code verifier and the return URL. Stored server-side or in a short-lived encrypted cookie.
- **Return URL:** only same-site paths are accepted, so the login cannot be abused as an open redirect.
- **Forwarding route:** `/api/*` on the platform app forwards browser requests to the API base URL with the session's access token attached. Server-side loaders and actions use the same token through the API client (P-08).

## User stories
- **US-1** `[skeleton]` As a user, I can sign in and land on the page I originally asked for, so that signing in never loses my place.
  - Acceptance: the app is configured through Identity's discovery URL (issuer, client id and secret, scopes, redirect URLs in environment settings; no secret committed); "Sign in" (or opening a protected page) redirects to Identity's login page; after signing in I'm back on the original page; the user menu shows my name and avatar from the ID token; the AppHost starts Redis and passes its connection to the platform app, the session lives there, and restarting the platform app keeps me signed in; browser devtools show no tokens in storage, JavaScript-readable cookies or responses, only the session cookie; a callback with a wrong `state` or a return URL to another site is rejected with a friendly error; so is a code that Identity refuses (expired or already used), with a button that starts the sign-in again.
  - Notes (P-03 #53): Identity already has the client: id `platform`, confidential, scopes `openid profile email offline_access coreapi`, redirect URL `<platform app>/auth/callback`, post-logout URL `<platform app>/auth/signed-out` (a public page), both built in the AppHost from the platform app's endpoint. The secret is the AppHost parameter `platform-client-secret` (the worker already gets it); pass it and Identity's issuer to the platform app with `WithEnvironment`, never in a committed file. Changing these paths means changing the AppHost too.
  - Notes (D-46): the AppHost runs the platform app with the mocks off since P-01; turn them on for this epic, so the API is mocked while sign-in is real. P-19 US-6 turns this into the frontend mode.
- **US-2** `[skeleton]` As a user, I can sign out, so that nobody else can use my session on this device.
  - Acceptance: "Sign out" removes the server session and the cookie and ends the session at the login server (RP-initiated logout), then lands on the public page; opening a protected page afterwards asks me to sign in again; the browser's back button does not show protected content from the cache.
  - Notes (P-03 #53): revoke the refresh token at Identity's revocation endpoint (server to server, with the client secret), then redirect the browser to the end-session endpoint with `id_token_hint`, `post_logout_redirect_uri` and `state`. With the hint, Identity signs out without a confirmation page; check `state` on `/auth/signed-out`.
- **US-3** `[skeleton]` As a user, I only see signed-in pages when I am signed in, and the right page when I'm not, so that access works as expected.
  - Acceptance: every signed-in route checks the session on the server before rendering; signed-out visitors are redirected to sign in with the return URL; `/` sends signed-in users to the dashboard and others to sign in; public pages (the landing link target, error pages) work signed out.
- **US-4** `[skeleton]` As a user, my session stays alive while I work, and when it really ends I'm asked to sign in again without losing my place, so that long sessions feel smooth.
  - Acceptance: the server refreshes the access token shortly before it expires, invisibly to the user (with short token lifetimes configured in Identity, a long session shows several refreshes in the logs); when refresh fails (token revoked or expired), the session is cleared and I see "Your session has ended, sign in again", returning to the same page afterwards; two requests that hit an expired token at the same moment refresh only once.
  - Notes (P-03 #53): Identity rotates refresh tokens: every refresh returns a new one, which must replace the stored one at once. The old one still works for 30 seconds (concurrent requests); after that, using it revokes the whole chain and signs the user out. Refresh tokens last 14 days from their last use; access tokens 5 minutes.
- **US-5** `[skeleton]` As a developer, browser code can call the platform API through `/api/*`, and the token is attached on the server, so that client-side features (later the Studio's adapters) never handle tokens.
  - Acceptance: a request from the browser to `/api/...` reaches the API base URL (answered by MSW in mocked mode) with an Authorization header added server-side; without a session it returns 401 and the app reacts by asking to sign in; state-changing requests (POST, PUT, PATCH, DELETE) from another origin are rejected (CSRF); response status and body pass through unchanged.
  - Notes: the skeleton has few browser-side calls; the theme switch (P-19 US-3) can be the first. WebSocket forwarding for SignalR comes with P-06.
- **US-6** `[skeleton]` As a user, I can sign in to the platform app with GitHub, so that I don't need a WibeBlock password.
  - Acceptance: "Continue with GitHub" on Identity's page (P-03 US-4) returns me signed in to the platform app on the page I asked for; the user menu shows my GitHub avatar; linking to an existing email account follows Identity's rules and comes back to the app.
  - Notes: Redis sessions moved to US-1 (D-43). Waits for P-03 US-4, so it is done after the first slice of Notifications (D-46).

## UX notes
- Signed-out visitors see the public layout (P-08) with a single clear "Sign in" action; the actual form is Identity's Razor page, styled like the app.
- The "session ended" message is calm and offers one button; never a raw 401.

## Technical design
- OIDC client library on the Node server: **`openid-client`** (D-43): OpenID-certified and close to the protocol, so the redirect, callback, refresh and logout are written by hand and every step is visible. Considered and not chosen: a React Router auth library with an OIDC strategy (less to write, hides the protocol), Auth.js (not first-class for React Router).
- Session cookie and session storage use React Router's session API with a custom Redis-backed store; the Node Redis client is chosen in the ticket.
- Identity's URL is its issuer, passed by the AppHost; its HTTPS uses the .NET dev certificate, which the AppHost makes the Node server trust.
- CSRF: SameSite=Lax cookies plus a check of the `Origin` header on state-changing requests; a synchronizer token only if a case appears that this does not cover. Explain the choice in the ticket.
- Token refresh happens where tokens are used (the API client and the forwarding route), with a per-session lock so parallel requests share one refresh.
- Logout uses the login server's end-session endpoint with the ID token hint and a registered post-logout redirect URL.
- Local development across ports: cookies are scoped by host, not port, so the app and Identity on different localhost ports need distinct cookie names; document this.

## Learning notes
Concepts in a sensible order:
1. **OAuth 2.0 vs OpenID Connect**: authorization vs authentication; the four roles; ID token vs access token vs refresh token.
2. **Authorization Code flow with PKCE**: the redirect, `state`, `nonce`, code verifier and challenge, the code exchange; why confidential clients still use PKCE.
3. **Discovery and JWKS**: how a client learns endpoints and verifies token signatures.
4. **The BFF pattern**: why tokens stay on the server for browser apps; session cookies and their attributes; **Redis** as the session store (keys, expiry, what the dashboard and `redis-cli` show).
5. **CSRF** and SameSite cookies; open redirects.
6. **Token refresh and rotation**, refresh-token reuse detection; RP-initiated logout.

References: [OpenID Connect Core 1.0](https://openid.net/specs/openid-connect-core-1_0.html), [RFC 6749 OAuth 2.0](https://www.rfc-editor.org/rfc/rfc6749), [RFC 7636 PKCE](https://www.rfc-editor.org/rfc/rfc7636), [OAuth 2.0 for Browser-Based Applications (IETF draft, BFF section)](https://datatracker.ietf.org/doc/draft-ietf-oauth-browser-based-apps/), [openid-client](https://github.com/panva/openid-client), [OWASP CSRF Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Cross-Site_Request_Forgery_Prevention_Cheat_Sheet.html), [React Router — sessions and cookies](https://reactrouter.com/explanation/sessions-and-cookies), [Redis documentation](https://redis.io/docs/latest/).

## Tests (optional)
Unit tests for the return-URL check and the refresh lock; an end-to-end sign-in/sign-out run against Identity (Playwright) is the most valuable single test of this epic.

## Risks and open questions
- **Two new sides at once** (D-39): the first sign-in tests the OpenIddict setup and this client together. Check P-03 alone with a generic OIDC client first, then add the BFF; compare its requests with that client's when something fails.
- **Certificate trust**: if the Node server doesn't trust the dev certificate, discovery fails with a TLS error before any OIDC logic runs; check this first.
- **SignalR through the BFF** (P-06): WebSockets must be forwarded by the Node server with the token attached; may require a custom server. Recorded in D-34.
- Token size: OpenIddict tokens can be large; keep them in the session store, never in the cookie.

## Done when
- [ ] Sign in, sign out and return-to-page work against Identity.
- [ ] No token is visible to browser JavaScript; `/api/*` attaches it server-side; cross-origin writes are rejected.
- [ ] Quiet refresh and the session-ended flow work.
- [ ] GitHub login works through the app, and sessions in Redis survive restarts.
