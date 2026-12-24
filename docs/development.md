# Development

How work is done day to day: running and checking the code, and the git, ticket and board workflow.

- **Conventions** for writing code: [conventions.md](conventions.md).
- **Technologies and the target repo layout** are in the plan: [00-master.md](plan/00-master.md) §5, the [Studio part](plan/parts/studio/studio.md) §6 and the [Platform part](plan/parts/platform/platform.md). The reasons are in [decisions.md](plan/decisions.md).

## Repository today

A pnpm workspace at the root (D-32); folders appear when their epic starts.

```
apps/platform     @wibeblock/platform-app: React Router v8 framework mode, server rendering + BFF
apps/studio       @wibeblock/studio-app: local host for the Studio
packages/studio   @wibeblock/studio: the editor as a React package (a stub until the Studio alpha)
packages/ui       @wibeblock/ui: the shared UI kit
backend/          WibeBlock.slnx: Aspire AppHost, ServiceDefaults, Core API host + one project per module + its migration worker, Identity + Identity.Data + its migration worker (.NET 10); backend/src/Identity is also the workspace package @wibeblock/identity, which builds its stylesheet
docs/             the plan, this file, conventions.md
```

## Running locally

- **Prerequisites:** Node LTS (`.nvmrc`) and pnpm (`npm install -g pnpm`; the exact version is pinned in the root `package.json`).
- From the root: `pnpm install`, then `pnpm dev` (every app in parallel, each prints its URL) or `pnpm dev:platform` / `pnpm dev:studio`.
- **Platform settings:** copy `apps/platform/.env.example` to `.env` once; the file explains each variable. Shell values win, e.g. `$env:API_MOCK_SCENARIO = "slow"; pnpm dev:platform`. After editing `.env`, stop the dev server and start it again: Vite's own restart keeps the old values. A production build (`pnpm build`, then `pnpm start` in `apps/platform`) reads no `.env`, so set real environment variables. There is no sign-in until P-18; a fixed mock user stands in.
- **Secrets** go in git-ignored `.env` files. Never commit API keys.

### Backend (Aspire)

- **Prerequisites (Windows):** WSL2 (`wsl --install --no-distribution` as admin, then restart), Docker Desktop on the WSL2 backend, the .NET 10 SDK, the Aspire CLI (`irm https://aspire.dev/install.ps1 | iex`) and the trusted dev certificate (`dotnet dev-certs https --trust`).
- Once after cloning, from `backend/`: `dotnet tool restore` installs `dotnet-ef` from `dotnet-tools.json`.
- From `backend/`: `aspire run` starts Postgres, each service's migration worker, the Core API and Identity (each only after its worker finished) and the platform app's dev server, and prints the dashboard URL with its login token. Ctrl+C stops them all; Postgres data stays in the Docker volume `wibeblock-postgres-data`.
- Start only a part: `aspire run -- --group <name>` with `coreapi`, `coreapi-platform`, `identity` or `coreapi-platform-identity` (Postgres always starts); no group starts everything.
- **Identity's pages** get their stylesheet from the Tailwind CLI: `src/Identity/Styles/site.css` (the kit's tokens + the classes used in `Pages/`) is built into the git-ignored `wwwroot/css/site.css`. Under `aspire run` the `identity-css` resource (under `identity`) watches and rebuilds it; it has no installer of its own, so run `pnpm install` from the root first. Without Aspire: `pnpm --filter @wibeblock/identity build` (or `watch`). CSS changes show on a browser refresh; `.cshtml` changes are compiled into the DLL, so stop `identity` in the dashboard, `dotnet build src/Identity`, start it again.
- **Emails** from Identity land in Mailpit (the `mailpit` resource under `identity`): open its `http` endpoint from the dashboard. The inbox is empty after each `aspire run`. Identity takes the SMTP address from the `mailpit` connection string and the sender from `Email:FromName` / `Email:FromAddress`; the address exists only in `appsettings.Development.json`, so any other environment stops at startup until one is configured.
- **Sign in through Scalar:** with `aspire run` (no group, or `coreapi-platform-identity`), open the Core API's `/scalar/`, click Authorize and sign in on Identity's page in the popup; requests then carry `Authorization: Bearer`. Lifetimes: access token 5 minutes, refresh token 14 days sliding (each refresh restarts it) with a 30-second reuse leeway (all set in `OpenIdServerExtensions`), authorization code 5 minutes and ID token 20 minutes (OpenIddict's defaults). The Core API doesn't validate the token yet (P-02, P-19 US-5).
- **Clients and API scopes** are seeded by `identity-migrations` from its `appsettings*.json` (the `scalar` client only in `appsettings.Development.json`) on every run, overwriting the rows: change them there, never in the database. The confidential `platform` client is the exception: the AppHost passes its settings (`OpenId__Platform__*`) only when the platform app is part of the run, with redirect and post-logout URLs built from the platform app's endpoint (`/auth/callback`, `/auth/signed-out`), so they follow its port. Its secret is the AppHost parameter `platform-client-secret`, generated once: `dotnet user-secrets list --project src/AppHost` shows it; delete that entry to get a new one.
- **The platform client by hand:** the flow below with `client_id=platform`, `redirect_uri` = the platform app's URL from the dashboard + `/auth/callback`, `offline_access` added to `scope`, and `-d client_secret=<secret>` on every curl call (the platform app has no callback page yet, so take `code` from the address bar). Then:
  - refresh: `curl.exe -k -X POST https://localhost:7208/connect/token -d grant_type=refresh_token -d client_id=platform -d client_secret=<secret> -d refresh_token=<token>`. Each refresh redeems the token it used; sending it again after 30 seconds revokes the whole chain.
  - revoke: `curl.exe -k -X POST https://localhost:7208/connect/revoke -d client_id=platform -d client_secret=<secret> -d token=<refresh token> -d token_type_hint=refresh_token` (200 with an empty body, also for unknown tokens).
  - sign out: open `https://localhost:7208/connect/endsession?id_token_hint=<id_token>&post_logout_redirect_uri=<URL-encoded post-logout URL>&state=abc`. If the hint's user is the one signed in, Identity signs out and redirects at once; without a hint (or another user's) it asks on `/Account/SignOut` first. An unregistered post-logout URL is refused.
- **The flow by hand:** open `https://localhost:7208/connect/authorize?client_id=scalar&redirect_uri=https%3A%2F%2Flocalhost%3A7247%2Fscalar%2F&response_type=code&scope=openid%20profile%20email%20coreapi&code_challenge=E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM&code_challenge_method=S256`, copy `code` from the address bar (the Core API's page may fail to load), then within 5 minutes `curl.exe -k -X POST https://localhost:7208/connect/token -d grant_type=authorization_code -d client_id=scalar --data-urlencode "redirect_uri=https://localhost:7247/scalar/" -d code=<code> -d code_verifier=dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk` (the PKCE example from RFC 7636).
- Trap: Scalar's addresses are fixed in three Development files, by the launch profiles' ports: the redirect URI (`Identity.MigrationWorker`, `CoreApi`), Identity's URL (`CoreApi`) and Scalar's origin for CORS (`Identity`). Change them together; OpenIddict compares the redirect URI as exact text, final `/` included.
- Trap: the issuer is published with a final `/` (`https://localhost:7208/`), and token validators compare it as exact text. Endpoint addresses are set as absolute URIs: relative ones would follow the request's `Host` header.
- Trap: Scalar must send `client_id` in the body (`CredentialsLocation.Body`); its default, a Basic header with an empty secret, can count as a secret, which a public client may not send. `UseCors` must come before `UseAuthentication`, where OpenIddict writes its errors.
- Trap: signing out at Identity alone (its confirmation page) doesn't end a client's session: the client keeps refreshing, because the token endpoint never sees Identity's cookie. Only revoking the refresh token ends it (P-03 epic, risks).
- OpenIddict's development certificates live in the Windows store (`CurrentUser\My`, "OpenIddict Server Signing/Encryption Certificate"), so keys survive restarts; other environments stop at startup until real certificates are configured (P-13).
- Trap: MailKit 5's `SendAsync(MimeMessage)` is an extension method in the `MailKit` namespace; without `using MailKit;` the compiler offers only the `ISendRequest` overloads.
- Trap: the watch script needs `--watch=always`. Plain `--watch` exits when stdin closes, which it is under Aspire, and the resource just shows Finished.
- Start Docker Desktop first. The AppHost pins `ASPIRE_CONTAINER_RUNTIME=docker` in its launch profile: without it, Aspire silently falls back to WSL Containers (`wslc`) when Docker isn't running, with separate containers and volumes.
- Run .NET commands from `backend/`: `global.json` there pins the SDK and is only found from that folder down.
- **Follow a request:** the dashboard's Traces page shows one tree per request (platform app → Core API → Postgres); a trace's logs open from it. In Scalar, the dev-only `GET /accounts/status` gives a trace with database spans.
- The platform app's OpenTelemetry (`apps/platform/instrumentation.ts`) is preloaded through `NODE_OPTIONS`, which only the AppHost sets, and starts only when `OTEL_EXPORTER_OTLP_ENDPOINT` is set, so `pnpm dev:platform` sends nothing. Exporters come from the `OTEL_*` variables Aspire passes; don't hard-code one.
- Under Aspire the platform app runs **without mocks** (`API_MOCKS=off`) against the Core API over HTTPS; Aspire makes Node trust the dev certificate. `pnpm dev:platform` alone keeps the mocks and has no such trust.
- The Core API alone: `dotnet run --project src/CoreApi` (HTTPS, the first launch profile). In Development it serves Scalar at `/scalar` and the OpenAPI document at `/openapi/v1.json`; under Aspire, take the Core API's URL from the dashboard. `--no-launch-profile` runs it as Production (`http://localhost:5000`), where neither exists.
- Database tools (DataGrip, psql): `localhost:5432`, user `postgres`, databases `coreapi` and `identity`. psql inside the container needs the password too: `docker exec -it -e PGPASSWORD=<password> <postgres-container> psql -U postgres -d identity`. Identity's tables keep ASP.NET Core Identity's mixed-case names, so quote them (`"AspNetUsers"`). Aspire generates the password and keeps it between runs, not in the AppHost's user secrets; the `postgres` resource's details in the dashboard show it. If the login ever fails against an existing volume, reset the data.
- **Reset local data:** stop the AppHost, then `docker volume rm wibeblock-postgres-data`; the next `aspire run` migrates a fresh database.
- **New migration** for a module, from `backend/`: `dotnet ef migrations add <Name> -p src/CoreApi.<Module> -s src/CoreApi.<Module>` (the first one also `-o Data/Migrations`). `dotnet ef migrations script` (same `-p`/`-s`) prints its SQL without a database. The worker applies it on the next `aspire run`. For Identity: `-p src/Identity.Data -s src/Identity.Data` (migrations in `Migrations/`).
- Trap: on a fresh database the worker logs one `Failed executing DbCommand` (`42P01`, the history table doesn't exist yet). That's EF checking for the table; it creates it and carries on.

## Checks

There is no CI on pull requests (D-13). Before merging, run `pnpm build`, `pnpm lint` and `pnpm --filter @wibeblock/platform-app typecheck` (`react-router build` doesn't type-check). `pnpm format` runs Prettier over everything.

For the backend, from `backend/`: `dotnet build` (warnings don't fail it, D-45: read them before merging) and `dotnet format --verify-no-changes` (the style check); `dotnet format` fixes what it can. Trap: files from `dotnet new` templates and C# Dev Kit's "New C# class" come with CRLF, so `--verify-no-changes` fails with `ENDOFLINE`; run `dotnet format` first (git stores LF anyway, `.gitattributes`). Dev Kit's Solution Explorer also adds `<Content Include="….cshtml" />` lines to the `.csproj` for new Razor files, which fails the build with `NETSDK1022` (duplicate items: the Web SDK already includes them); delete those lines, or create files from the normal Explorer view. In PowerShell, call `curl.exe`: `curl` is an alias for `Invoke-WebRequest`.

Tests are optional (D-14, D-16) and never required for a ticket. Epics list where they would pay off. The owner writes the first tests with each toolkit, then usually asks an agent for more.

## Workflow

Git flow (D-31): features are squash-merged into `develop`, releases are merge-committed into `master`.

### Branches

- `develop` is the default and integration branch.
- `master` holds released code only; every commit on it carries a version tag.
- Work branches (`feature/`, `fix/`, `refactor/`, `docs/`, `chore/`) start from `origin/develop`:
  1. `git fetch origin develop`
  2. `git switch -c feature/42-short-name origin/develop`
  3. Open a PR into `develop` and squash merge it.
- Rulesets on both branches: no deletion or force-push, changes only through PRs (0 approvals needed). `develop` allows squash and merge commits, `master` merge commits only. Admins can bypass in an emergency.

### Releases

1. Create `release/<version>` from `develop`; only fixes, version bumps and notes go on it.
2. Open a PR into `master` and merge it with a **merge commit**.
3. Tag that commit `v<version>` and push the tag; the release workflow runs from the tag.
4. Merge `master` back into `develop` with a **merge commit** (a PR).

Hotfixes go the same way, starting from `master` (`hotfix/<desc>`, patch tag). Never squash or rebase `release/*` → `master` or `master` → `develop`: the next merge between them would conflict. Milestone versions are in D-33.

### Tickets

- Tickets are GitHub issues made from the one template ([.github/ISSUE_TEMPLATE/ticket.md](../.github/ISSUE_TEMPLATE/ticket.md)), each referencing its epic and story (`S-02 / US-1`).
- Labels: one type (`enhancement`, `bug`, `documentation`) plus one or two areas (`frontend`, `backend`, `infra`, `tooling`), at most three in all.
- Names use the issue number:
  - branch `feature/42-studio-package`
  - commit `feat(#42): add studio package` (Conventional Commits)
  - PR title `#42 Add studio package`, with `Closes #42` in the body
- `Closes #42` works only on merges into the default branch, which is why that is `develop`.
- Plan changes go in the same branch as the work that caused them.

### Project board

Tickets live on the GitHub Project **WibeBlock** (owner `misstheaim`, number `4`).

| Status | When | Moved by |
|---|---|---|
| `Todo` | issue created | the board's auto-add workflow; the agent also sets it when it creates a ticket |
| `In Progress` | the work's first step | the agent |
| `Blocked` | a started ticket must wait for another feature (owner agrees; the branch is kept, back to `In Progress` when work resumes) | the agent |
| `In Review` | PR opened | whoever opens the PR (the owner runs the command from the session-end git block) |
| `Done` | PR merged | GitHub (`Closes #N` + the "Item closed" workflow) |

The agent moves only its own ticket, and never backwards without asking. Moves use `gh` (needs the `project` scope: `gh auth refresh -s project`):

```bash
# item id of an issue on the board (adds it if missing)
gh project item-add 4 --owner misstheaim --url https://github.com/misstheaim/WibeBlock/issues/<N> --format json --jq .id
# set its status
gh project item-edit --id <item-id> --project-id PVT_kwHOB4W9ys4Bs3Mv --field-id PVTSSF_lAHOB4W9ys4Bs3MvzhrDS9w --single-select-option-id <option>
```

Options: `Todo` `f75ad846` · `In Progress` `47fc9ee4` · `Blocked` `a6c3bcb1` · `In Review` `05f20bba` · `Done` `98236657`. If an ID stops working, look it up again with `gh project list --owner misstheaim --format json` and `gh project field-list 4 --owner misstheaim --format json`.
