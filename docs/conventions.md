# Conventions

Rules for writing code here, in short. The code is the reference for details; this file keeps only what the code can't tell you: the rule to follow, a non-obvious reason, how to try something, a trap. The platform app's and the kit's conventions are also the reference for generated projects (D-41): when you change one, check whether a generated `react-vite` project would follow it too.

## Workspace

- Internal packages are source-only: `exports` points at `src/index.ts` and the host's Vite compiles them. A package gets a build step only when something outside the workspace consumes it.
- Names use the `@wibeblock/` scope; apps depend on packages with `workspace:*`.
- Shared versions go in the `catalog:` of `pnpm-workspace.yaml` (alphabetical) as soon as a second package will use them. Libraries take React as a peer dependency, so only one React loads.
- TypeScript projects extend `tsconfig.base.json`. TypeScript stays on 6.x until typescript-eslint supports 7.
- Split folders and packages when the code needs it, not up front.

## Formatting and linting

- Prettier decides how code looks (`prettier-plugin-tailwindcss` sorts classes); ESLint only reports likely bugs, its style rules are off. One flat config at the root ([eslint.config.js](../eslint.config.js)) covers every package; no package has its own.
- Hot-reload hints (`react-refresh/only-export-components`) are warnings and don't fail `pnpm lint`.
- VS Code: install the recommended extensions (`.vscode/extensions.json`), format on save with Prettier, and associate `*.css` with the `tailwindcss` language mode, or the CSS checker flags `@theme`, `@apply` and `@source`.

## Styling

- Tailwind classes live only in variants or styles files (`*Variants.ts` in the kit, `*Styles.ts` in apps), never in a component `.tsx`. Each class appears once; a look shared by several components is one constant (in the kit, `src/lib/`).
- Colours come from tokens (`bg-background`, `text-foreground`…), never `dark:` (D-38).
- An app's stylesheet imports `tailwindcss` first, then `@wibeblock/ui/styles.css`.

## `packages/ui`

- One folder per component in `src/components/<kebab-name>/`: `Component.tsx`, `componentVariants.ts`, stories, and an `index.ts` that names the public parts. Variants get their own file because a file that exports a component must export only components, or fast refresh reloads the whole page. `src/index.ts` re-exports each folder; apps never import deep paths.
- A component accepts its element's native props plus its variants, sets safe defaults (`type="button"`) before spreading the rest, merges `className` last with `cn`, and exports its CVA function too. A native attribute that clashes with a variant name is removed with `Omit`. A component built on another kit component wraps it.
- Form controls read `FormField`'s context (`id`, `aria-describedby`, `aria-invalid`) and spread it before `...rest`, so they work inside and outside a `FormField`. The error look comes from `aria-invalid:` classes, never from a prop.

## `apps/platform`

- Routes are declared in `app/routes.ts`, not by file names. Route modules in `app/routes/` (kebab-case) stay thin: `meta`, `loader`, `action` and a page that composes features. Layouts in `app/layouts/` own the frame and the single `<main>`; pages render only their content.
- Features go in `app/features/<name>/` once a route grows or two routes share UI; app-wide helpers in `app/lib/`.
- Server-only code ends in `.server.ts`; the build fails if browser code imports it.
- Dev-only pages live under `/dev/*`.

### API

- Only `app/lib/api.server.ts` calls the API. Each backend module gets one `app/lib/<module>.server.ts` with its types and endpoint functions; form schemas stay with their feature. Loaders and actions call the endpoint functions, components read `loaderData`, and pages inside the signed-in layout reuse its profile (`useRouteLoaderData("layouts/signed-in")`) instead of fetching again.
- The API answers errors with RFC 9457 problem details, as ASP.NET Core does; validation failures are `400` with an `errors` map keyed by camelCase field. The client throws `ApiError` for any non-2xx.
- When the API can't be reached, the client throws a `503` `Response`, not an `Error`: in production React Router replaces a server `Error` with "Unexpected Server Error", while a thrown response keeps its status and body (`isRouteErrorResponse` in the boundary).

### Mocks (until P-19 US-6)

- MSW runs inside the dev server, started by the Vite plugin in `app/mocks/index.server.ts`. App code never imports `app/mocks/`, so the mocks never reach the build. Mock files import each other with the `.server.ts` extension (Vite's native config loader needs it).
- A new endpoint is a handler in `handlers.server.ts`, wrapped in `mock(...)` so the scenario applies.
- Mock state lives in memory until the dev server restarts. `PATCH /accounts/me` rejects the name `admin`, to test API-side validation past the form's own checks.

### Loading and errors

- New pages go inside the `page-boundary` layout in `routes.ts`: its `ErrorBoundary` keeps the top bar. The root boundary covers the layouts and the editor route.
- Every boundary renders `ErrorView` with `describeError(error)` and sets the tab title in `meta({ error })`: with an error, only the `meta` functions up to the boundary route run.
- Try each state: `/dev/errors?kind=500|503|404|render|flaky`, any unknown URL, `API_MOCK_SCENARIO=error` (root boundary) or `slow` (progress bar), `API_MOCKS=off` (unreachable).
- Never point the dev server's `API_BASE_URL` at the dev server itself: its layout loader would call itself forever.

## Backend (.NET)

### Build settings and style

- Shared settings live in `backend/Directory.Build.props` (target, nullable, code style in the build; warnings stay warnings, D-45); a `.csproj` keeps only what is its own. Package versions live only in `backend/Directory.Packages.props` (central package management); a `PackageReference` never has a `Version`.
- `backend/.editorconfig` raises the chosen `IDE` rules to `warning`: the build and the editor show them as warnings, and `dotnet format --verify-no-changes` fails on them; `dotnet format` fixes most of them. It is not a root file: charset, line endings and indentation come from the repo root `.editorconfig`, and its `[*.cs]`-only section leaves Prettier untouched.
- IDE0005 (unnecessary using) runs in the build only with `GenerateDocumentationFile`, which is why that is on and `CS1591` (missing XML comment) is off.
- `**/Migrations/*.cs` is marked `generated_code` in `backend/.editorconfig`: EF writes its own layout, so style rules and `dotnet format` skip it.
- A library with a `DbContext` references `Microsoft.EntityFrameworkCore.Relational` directly unless another normal dependency already brings the current EF Core patch (the Identity package does). Otherwise its hosts get only the Npgsql provider's lower bound while the library is compiled against `Design`'s patch, and they fail with `FileNotFoundException` for `Microsoft.EntityFrameworkCore` (MSB3277 warns, without failing the build). Move `Design`, `Relational` and `dotnet-ef` together.

### Identity

- `Identity` (the web service) and `Identity.MigrationWorker` both reference `Identity.Data`, which owns the storage: an `internal` `DbContext` on ASP.NET Core Identity's `IdentityUserContext<User>` (roles come with P-03 US-8), its migrations and design-time factory, and public extension methods to register the context, its Identity stores and apply its migrations. Hosts never name the context. Tables stay in `public` with Identity's default names; the `identity` database belongs to this service alone.
- Razor Pages markup uses short class names (`input`, `button`, `card`…) defined in `Styles/site.css` under `@layer components`; their utility lists are copies of the kit's `*Variants.ts`, so update them when the kit's component styles change. Tokens and light/dark come from the kit's stylesheet import and follow by themselves.
- Password rules live only in `IdentityOptions.Password` in `Program.cs`: length only, no composition rules (NIST SP 800-63B rev 4). Pages show them from the same options, never as hard-coded text.
- Sign-up and other account pages answer the same way whether or not the email exists (no account enumeration). The login page says "confirm your email first" only after `CheckPasswordAsync`: `PasswordSignInAsync` returns `IsNotAllowed` before it checks the password.
- Email: pages send through `IEmailSender<User>` (emails with a token or code) or `IAccountNotices` (security notices), and the confirmation flow through `ConfirmationLinkSender`; only `SmtpMailer` talks SMTP (MailKit). Emails are plain text and sent during the request until the outbox (learning track) exists.
- Links in emails are absolute and built from the page name (`LinkGenerator.GetUriByPage`, `Url.Page`), never from hard-coded paths.
- OpenID Connect endpoints live in `Identity/OpenId/`, one `internal static class <Name>Endpoint` each, mapped from `Program.cs` and running in OpenIddict's pass-through mode; OpenIddict validates the protocol, the endpoint decides about the user. Every endpoint address is absolute under the configured issuer.
- A claim goes into tokens only when its scope was granted, and every claim gets an explicit destination: one without a destination is left out of both tokens. User claims are set only in `UserClaims.Apply`, called by the authorization endpoint and again by the token endpoint on the copied principal, so refreshed tokens carry the user's current values; copy the principal there (`new ClaimsIdentity(principal.Claims, …)`) rather than building a new one, which would drop OpenIddict's authorization id.
- Clients and scopes exist only through the migration worker's seeding from configuration, created or overwritten on each run; development-only clients live only in `appsettings.Development.json`. A client whose secret or URLs depend on another resource gets them from the AppHost (a secret parameter, the resource's endpoint) and is skipped when its section is missing. Secrets never go in `appsettings*.json`.
- A page opened from an email link shows a button on GET and changes state only on POST, so link scanners can't use the link up; after use, the link is made single-use with `UpdateSecurityStampAsync`.

### Core API modules

- One class library per module, `CoreApi.<Module>` with the module name in the plural (`CoreApi.Accounts`), on `Microsoft.NET.Sdk` with a `FrameworkReference` to `Microsoft.AspNetCore.App`. Namespaces follow the project and folder.
- A module's only public type is `<Module>Module`, with `Add<Module>Module(IHostApplicationBuilder)`, `Map<Module>Endpoints(IEndpointRouteBuilder)` and `Migrate<Module>DatabaseAsync(IServiceProvider, CancellationToken)`. `Program.cs` calls the first two by name and the migration worker the third, with no assembly scanning; everything else in the module is `internal`, except the generated migration classes, which EF writes as `public`.
- Data: an `internal sealed <Module>DbContext` in `Data/` with the default schema `<module>` (lowercase) and the migrations history table in that schema, both set from one place in the context and shared with an `internal` design-time factory (`IDesignTimeDbContextFactory`) used by `dotnet ef`. `Add<Module>Module` registers it with `AddDbContext` on the `coreapi-db` connection string, then `EnrichNpgsqlDbContext`. Migrations live in `Data/Migrations/`.
- `CoreApi.MigrationWorker` (not a module) applies every module's migrations through `Migrate<Module>DatabaseAsync`, exits with code 1 on failure, and the AppHost starts the Core API only after it completed. A model change without a migration makes it fail with "pending model changes".
- The mapping method creates the module's route group (`/<module>` in lowercase, OpenAPI tag `<Module>`) and lists its slices.
- Code is grouped by feature: `Features/<Slice>/` holds an `internal static class <Slice>Endpoint` (not named like its namespace) that maps its route on the module's group. The handler is a static method returning `TypedResults`. A response whose status isn't fixed by the return type (`ProblemHttpResult`) is declared with `.ProducesProblem(...)` / `.Produces<T>(...)`.
- The host owns OpenAPI and Scalar, mapped in Development only; modules add only metadata (tags, responses).
- Dev-only slices (diagnostics) are mapped inside `Map<Module>Endpoints` under `IsDevelopment()`, with `IHostEnvironment` taken from `builder.ServiceProvider`; the public surface stays the three methods.
- Trap: an extension method is visible only where its namespace is imported. A route group is an `IEndpointRouteBuilder` too, so calling the module's own `Map<Module>Endpoints` on its group compiles and recurses until the stack overflows.
