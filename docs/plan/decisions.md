# Decisions

Lightweight decision log. Each entry: context → decision → consequences. Add new entries at the end; mark superseded ones instead of deleting.

| ID | Decision | Date |
|---|---|---|
| D-01 | Flex/grid block tree instead of free coordinates | 2026-10-27 |
| D-02 | Frame (user) / Body (AI) split; bodies are HTML + Tailwind fragments | 2026-10-27 |
| D-03 | Tailwind v4 + CSS-variable tokens; theme live, global prompt → stale | 2026-10-27 |
| D-04 | Framework-neutral JSON source; codegen targets; React (Vite) first | 2026-10-27 |
| D-05 | No Claude-subscription API use; Claude Code connects via WibeBlock MCP server; BYO key via Vercel AI SDK | 2026-10-27 |
| D-06 | Local-first; platform optional and runnable locally; cloud last, cheapest first | 2026-10-27 |
| D-07 | Service boundaries: Identity, AI Generation, Export separate; modular monolith for the rest; gRPC sync, Kafka async (async part superseded by D-15) | 2026-10-27 |
| D-08 | Postgres JSONB is the store of record; Neo4j is a Kafka-fed read model (feed superseded by D-15) | 2026-10-27 |
| D-09 | Kubernetes locally (kind/k3d) first; AKS later; no Container Apps | 2026-10-27 |
| D-10 | Terraform for IaC; OpenTelemetry from the first service | 2026-10-27 |
| D-11 | Developer mode toggle instead of separate UIs for developers and non-developers | 2026-10-27 |
| D-12 | Two breakpoints (desktop base + mobile overrides) in the MVP | 2026-10-27 |
| D-13 | No CI on pull requests; GitHub Actions only for releases and deployment | 2026-10-27 |
| D-14 | Automated tests are optional and usually written by an AI agent (refined by D-16) | 2026-10-27 |
| D-15 | Message bus first (RabbitMQ locally, Azure Service Bus in Cloud); Kafka later as an upgrade for event streams | 2026-10-27 |
| D-16 | Tests stay optional; the owner writes the first tests with each toolkit by hand, then delegates to agents | 2026-10-27 |
| D-17 | Go as a small, optional language; its job is chosen later | 2026-10-27 |
| D-18 | Azure Functions for small event-driven jobs that must run while the cluster is stopped | 2026-10-27 |
| D-19 | The Studio is a package rendered by host apps; accounts live only in a separate React platform app; Astro landing page | 2026-10-27 |
| D-20 | Two surfaces: a design canvas that renders the project data, and a run preview of the generated app | 2026-10-28 |
| D-21 | Universal layer + one framework layer per target, linked through ports; logic lives in per-framework graphs; bodies are pure markup | 2026-10-28 |
| D-22 | AI changes arrive as proposals the user accepts or discards; the AI may propose layout changes | 2026-10-28 |
| D-23 | A knowledge base replaces the single global prompt | 2026-10-28 |
| D-24 | Studio frontend stack: Redux Toolkit for the document, Zustand for transient UI, TanStack Query and Router, own components on Tailwind | 2026-10-28 |
| D-25 | Stages alpha → MVP → v1 → garden, run as parallel Studio and platform tracks; Mobile moves to Phase 7 | 2026-10-28 |
| D-26 | Platform app on React Router v7 framework mode with server rendering and a backend-for-frontend | 2026-10-28 |
| D-27 | Canvas viewports with zoom-to-fit, separate from breakpoints | 2026-10-28 |
| D-28 | Starter canvas: new pages open with a random, seeded, valid block layout in pastel scaffold colours | 2026-10-28 |
| D-29 | Block frames with border buttons are editor chrome: they stay after generation and are never exported | 2026-10-28 |
| D-30 | Left panel shows Structure and Files; Photoshop-style layers come later; minimal light Studio with a pastel lime accent | 2026-10-28 |
| D-31 | Git flow: `develop` is the default integration branch, `master` holds tagged releases; squash for features, merge commits for releases | 2026-10-30 |
| D-32 | The repo root is the pnpm workspace; Export service in `apps/export`; language-neutral `contracts/`; `backend/` is .NET only | 2026-10-30 |
| D-33 | Platform skeleton first (Phase 0), frontend first against mocks | 2026-10-30 |
| D-34 | Identity does authentication only; the platform app's server is the BFF; profiles live in a Core API Accounts module | 2026-10-30 |
| D-35 | The app UI uses semantic tokens with light and dark modes chosen by the user, customisable later with the theme editor | 2026-10-30 |
| D-36 | Platform app on React Router v8, scaffolded in the monorepo setup; `pnpm dev` starts every app | 2026-10-30 |
| D-37 | Themes are datasets applied by one mechanism; a theme may support one mode only; modes via `light-dark()` and a `data-mode` attribute | 2026-11-03 |
| D-38 | Colour tokens follow the shadcn role names: `background` / `foreground` and `X` / `X-foreground` pairs | 2026-11-04 |
| D-39 | Authentication waits for Identity; no mock login server; landing page after Phase 0 | 2026-11-16 |
| D-40 | Phase 0: the light/dark switch, the mode in the profile and Storybook move after the backend skeleton | 2026-11-23 |
| D-41 | The platform frontend's structure is the reference for the structure of generated projects | 2026-11-23 |
| D-42 | Platform data stays on plain loaders; a client cache, if ever needed, is the TanStack Query hybrid with loaders | 2026-11-23 |
| D-43 | Backend skeleton: Gateway for APIs only, Identity reached directly, signed JWTs, a database and migration worker per service, Redis with sessions, Scalar, mocks kept as a frontend mode, landing page unscheduled | 2026-11-30 |
| D-44 | Postgres is learned as an engine in a learning-track epic (L-13) with real outcomes for the platform's databases; new database features consider plain SQL instead of EF Core | 2026-12-02 |

## D-01 Flex/grid block tree instead of free coordinates
**Context.** IDEA.md described blocks as divs positioned "however the user likes". Absolute x/y coordinates export to non-responsive code that developers won't own.
**Decision.** Every block lives in a flex (default) or grid container; the user controls direction, gap, alignment, wrap, sizing (fixed/fill/hug) and breakpoint overrides. Drag-and-drop reorders/reparents only. Absolute positioning is an explicit per-container opt-in for overlays.
**Consequences.** Clean, responsive codegen; editor is a tree + inspector (like Webflow/Framer), not a canvas with coordinates. Requires good visual feedback for flex concepts for non-developers (S-03, S-14).

## D-02 Frame / Body split; bodies as HTML + Tailwind fragments
**Context.** "AI only styles" would force users to build all content from nested divs; letting AI touch layout breaks user ownership.
**Decision.** Frame (layout, size, position, responsive) is user-owned and never edited by AI. Body (prompt + generated content and styling inside the frame) is AI-owned, editable as text, and can be ejected into child blocks. Bodies are stored as sanitised HTML fragments with Tailwind classes and CSS-variable token references so that any target framework can emit them.
**Consequences.** Output validation and a repair round are needed (S-04). Interactivity inside bodies is declarative and limited; richer behaviour is a later decision (open question in master §8).
**Partly superseded by D-21 and D-22:** interactivity never lives in bodies; it lives in the framework logic graph, bound to ports the AI marks in the body. The AI may *propose* frame changes, which the user accepts or discards.

## D-03 Tailwind v4 + CSS-variable tokens
**Decision.** Theme tokens are emitted as CSS variables consumed by Tailwind v4 `@theme`. Changing tokens requires no regeneration. Global-prompt and skill-version changes mark bodies stale; the user regenerates selectively.
**Consequences.** Idiomatic, small exported code; LLMs are reliable with Tailwind. Theme token set must be fixed early (S-05).
**Partly superseded by D-23:** the global prompt is now the *style guide* entry of the knowledge base; editing it marks bodies stale, editing other knowledge entries does not.

## D-04 Framework-neutral source with codegen targets
**Context.** React first, Vue/Angular/React Native later; the user wants the project data to be framework-independent JSON.
**Decision.** `wibeblock/*.json` is the single source of truth. `packages/core` codegen has a target plugin API; `react-vite` is the first target. The Runner keeps `out/<target>/` regenerated for preview; Compact writes a clean project to a chosen folder.
**Consequences.** One schema for Local files and platform JSONB documents. Preview = real generated code, no second renderer locally. Each new target is an epic (S-17).
**Partly superseded by D-20 and D-21:** the editing canvas renders the project data itself (real generated code only in the run preview), and the source is a universal layer plus one layer per framework instead of one fully neutral document.

## D-05 Claude Code connection, no subscription API use
**Context.** Anthropic's consumer terms forbid using Claude subscription OAuth tokens in third-party tools (incl. Agent SDK); subscriptions stopped covering third-party usage in April 2026.
**Decision.** WibeBlock never uses the user's Claude credentials. For developers, the Runner exposes an MCP server and each project ships `.mcp.json` + skills, so the user runs Claude Code themselves and it edits the project through WibeBlock tools. For everyone else: BYO API key (any provider via Vercel AI SDK) locally, or the platform's key in Connected/Cloud mode.
**Consequences.** Prompt library must be data usable from TS, .NET and Claude Code skills (P8). Studio must handle external edits live (S-09, S-10).

## D-06 Local-first; platform optional; cloud last and cheapest first
**Context.** Minimal spending; everything should be buildable and learnable on one machine.
**Decision.** Phase 1–2 need no backend. Platform services run locally under Aspire + Docker and in kind/k3d; the Studio has a Connected mode pointing at them. Azure deployment is a single late epic (P-13) ordered by cost: Blob + static hosting → Postgres → AKS → Kafka/Neo4j; the cluster is stopped when idle.
**Consequences.** All adapters must be swappable at runtime (Local ↔ Connected). Mail, blob, queues all need local equivalents (Mailpit, Azurite, Redpanda).
**Partly superseded by D-19:** adapters are chosen by the host app the Studio runs in, not switched at runtime.
**Partly superseded by D-15:** the cloud order ends with Service Bus/Neo4j instead of Kafka, and the local queue is RabbitMQ instead of Redpanda.

## D-07 Service boundaries and protocols
**Decision.** Separate services: Identity (OpenIddict), AI Generation (.NET, Anthropic SDK), Export (Node, codegen); the rest is a modular monolith (Core API) with hard module boundaries. gRPC (incl. server-streaming) for synchronous calls where a user waits; Kafka + outbox for asynchronous events and batch work. Billing + Metering are extracted later as the deliberate "split a module" exercise (L-06).
**Consequences.** Each technology has a distinct job; streaming tokens never goes through Kafka. Polyglot gRPC (Node ↔ .NET) is exercised by Export.
**Partly superseded by D-15:** asynchronous events go through a message bus (RabbitMQ / Azure Service Bus) + outbox first; Kafka comes later for event streams. The service boundaries and gRPC stand.
**Note (D-47):** events go through Kafka from the start after all, and Notifications joins the separate services.
**Note (D-32):** the Export service lives in `apps/export` inside the pnpm workspace, not under `backend/`; its protos come from `contracts/proto/`.

## D-08 Postgres store of record, Neo4j read model
**Context.** The user wanted to learn a graph database; the block tree itself is a document loaded whole, and Local mode stores the same JSON.
**Decision.** Projects are JSONB documents in Postgres. Neo4j holds the Design Graph, a CQRS read model projected from Kafka events, used for insights and prompt-library quality analysis. It can be rebuilt by replay.
**Consequences.** Core stays simple and identical across modes; Neo4j is isolated in L-02 and never on the critical path.
**Partly superseded by D-15:** the Design Graph is fed from the message bus, and a rebuild replays the event log kept in Postgres; it moves to Kafka topics with the Kafka upgrade (L-12).

## D-09 Kubernetes: local first, AKS later, no Container Apps
**Decision.** Learn Kubernetes on kind/k3d with Helm charts for all services (L-08); deploy to AKS only in P-13. Skip Azure Container Apps to avoid writing deployment twice.
**Consequences.** Aspire for daily development, kind for deployment exercises; both must stay in sync (same images).
**Note (D-18):** Azure Functions are added for a few small jobs only; services still run in Kubernetes.

## D-10 Terraform; OpenTelemetry from the start
**Decision.** Terraform for all cloud infrastructure (transferable, works with AKS/Helm/Aura). OTel instrumentation is wired in P-01 because Aspire provides it nearly for free and retrofitting tracing is costly.

## D-11 Developer mode toggle
**Decision.** One UI for both audiences; a toggle reveals developer panels (code, classes, files, provider settings, Compact options).

## D-12 Two breakpoints in MVP
**Decision.** Desktop base + mobile overrides in the Frame model from day one; more breakpoints later. Avoids a data-model retrofit.
**Note (D-25, D-27):** the schema keeps the two-breakpoint slot from the Studio alpha; editing mobile overrides moves to the Mobile part (Phase 7). Canvas viewports are preview sizes, not breakpoints.

## D-13 No CI on pull requests
**Context.** Solo pet project; work happens in local learning sessions.
**Decision.** No CI runs on pull requests or pushes. GitHub Actions is used only for release workflows (tag → build → publish → deploy).
**Consequences.** Builds and lint are checked locally before merging. Load-test regressions (L-04) run from a local script.

## D-14 Automated tests are optional
**Context.** Tests are worth learning and useful where logic is tricky, but the owner doesn't want writing them to be part of every task.
**Decision.** Tests are never required for a ticket to be done. Epics may list where tests would pay off (codegen golden files, validators, schema migrations, local/platform parity, module-boundary architecture tests, Testcontainers integration tests); the owner decides per ticket whether to add them, usually by having an AI agent write them after the implementation. Learning a testing tool (e.g. Testcontainers, k6) can be the goal of a ticket in its own right.
**Consequences.** Acceptance criteria are checked by running the app, a command or a manual step, not by tests. Test projects and scripts exist only where someone chose to add them.
**Refined by D-16:** the first tests with each toolkit are written by the owner, to learn it.

## D-15 Message bus first, Kafka later
**Context.** D-07 put Kafka in as the async backbone. What the platform needs first is simpler: reliable delivery of integration events to a few consumers (Metering, Notifications, Design Graph) and work queues for background jobs. Kafka is heavy to run in kind and costly in Azure, and its main strength, a replayable log, is only needed for projections and analytics.
**Decision.** L-01 introduces a **message bus**: **RabbitMQ** locally (Docker under Aspire; the RabbitMQ Cluster Operator in kind) and **Azure Service Bus** (Standard tier, needed for topics) in Cloud. Services talk to one transport abstraction, so the broker is configuration, not code; which abstraction (Wolverine, MassTransit, or a thin interface over the official clients) is chosen when L-01 is planned. The outbox stays, and published outbox rows are kept as an **append-only event log** in Postgres, so read models can be rebuilt by replaying it. **Kafka** comes later as an upgrade (L-12, Phase 7): event streams for projections and analytics move to Kafka topics, while work queues stay on the bus, which teaches queues vs logs side by side.
**Consequences.** Supersedes the async part of D-07 and the Kafka feed in D-08. Local equivalent of the queue is RabbitMQ (D-06). KEDA scales on queue length. The Analytics store (L-07) waits for L-12. Learning order: RabbitMQ and Service Bus in Phase 5, Kafka in Phase 7.
**Order superseded by D-47:** Kafka comes first, in Phase 0, for events; RabbitMQ / Service Bus stays planned for work queues.

## D-16 Testing toolkits: learn by hand, then delegate
**Context.** Testing is expected in backend and frontend roles alike, and tests written only by an agent don't teach the toolkit. D-14 keeps tests optional, and that stays.
**Decision.** Tests remain optional for every ticket. For each toolkit the owner writes the first tests by hand in the epic where it fits best, then delegates further tests to AI agents. Toolkits and their first epics: **Vitest** (S-01, codegen golden files and the validator), **React Testing Library** (S-03, layout editor components), **xUnit + Testcontainers** (P-01/P-04, Postgres-backed integration tests), **Playwright** (S-14, one end-to-end flow: create a block, generate, preview), **k6 / NBomber** (L-04, already planned). Releases and deployment keep their GitHub Actions pipelines (D-13); tests that exist can run there.
**Consequences.** Those epics list a "first tests by hand" item in their optional tests section. Nothing blocks a ticket on tests.
**Note (D-33):** with the platform skeleton first, xUnit + Testcontainers can start with the Accounts module (P-19), and a first Playwright run can come with the platform app (P-08, P-18) instead of S-29.
**Note (D-25):** after the Studio re-plan, React Testing Library starts in S-19 (inspector) and Playwright in S-29 (onboarding & polish).

## D-17 Go as a small, optional language
**Context.** Go is widely used in cloud tooling and carries a pay premium, but a third backend language should not dilute the .NET and TypeScript focus.
**Decision.** Go is allowed for one small, optional piece of the platform. The first candidate is the preview-hosting builder or Kubernetes operator (L-10), where Go is the native choice (client-go, kubebuilder). The final job is chosen when that epic is planned, or earlier if a better fit appears.
**Consequences.** No core path depends on Go; the piece can be skipped or rewritten in .NET without changing the rest.

## D-18 Azure Functions for small event-driven jobs
**Context.** Azure Functions are common in .NET + Azure roles and worth learning. The AKS cluster is stopped when idle (D-06), so anything that must react while it is off, such as Stripe webhooks, needs to live outside it.
**Decision.** One Azure Functions app (P-15) runs three jobs: Stripe webhook intake (HTTP trigger → Service Bus queue, consumed by Billing), export cleanup (timer trigger) and asset processing (Blob trigger → thumbnails). Functions only receive, clean up or transform, then hand off; product logic stays in the services. Runs locally with Core Tools + Azurite under Aspire; deployed on a consumption plan by Terraform in P-13.
**Consequences.** A second hosting model next to Kubernetes, kept deliberately small (D-09 still holds for services). Billing gets webhooks from a queue once P-15 exists; before that they go straight to the Core API.

## D-19 The Studio as a package with host apps
**Context.** A developer who clones the repo and runs `npm start` should get only a working Studio: no login, profiles or account management. Those belong to the platform. Hosting the Studio in an iframe inside a platform app was considered and rejected: the token still has to reach the Studio, the preview is already an iframe (nested iframes), routes must be synced across the boundary, and cross-origin storage is restricted.
**Decision.** The editor lives in `packages/studio` as a React component that takes **adapters** (storage, ai, export, realtime) and **slots** (e.g. a user menu) from its host and has no login or account code. Hosts: `apps/studio` (Local, Runner adapters, what `npm start` runs), `apps/vscode-ext` (VS Code), and `apps/platform`, a **React** app with login (PKCE), project dashboard, account, plan and usage pages, which renders the Studio on its editor route with platform adapters. The mode is chosen by the host, not by a runtime switch. The public landing page is an optional static **Astro** site (`apps/website`). Learning option: an Angular version of the platform app hosting the Studio as a Web Component (`<wibe-studio>`); React stays the product choice because it shares `packages/ui`, data and auth code with the Studio and keeps one framework on the page.
**Consequences.** S-02 sets up `packages/studio` with a thin `apps/studio` host from the start. P-08 becomes the platform app; P-14 the account pages plus the optional landing page. Local ↔ platform transfer is an import (folder or zip) and a zip download in the platform app, not a mode switch. Supersedes D-06's "adapters swappable at runtime".
**Refined by D-26:** the platform app is a React Router v7 framework-mode app with server rendering and a backend-for-frontend; tokens stay on its server instead of a PKCE flow in the browser.
**Note (D-32):** the one local command is `pnpm dev` from the repo root, not `npm start`.
**Note (D-33):** the Astro landing page is no longer only optional: a one-page version is part of the platform skeleton (P-20).
**Partly superseded by D-36:** `pnpm dev` starts every app, including the platform app; `pnpm dev:studio` starts only the local Studio.

## D-20 Design canvas and run preview
**Context.** The canvas must resize live to any viewport (phone to 4K) and give instant feedback while the user drags, nests and edits. Rendering every edit through codegen → disk → Vite hot reload (D-04, "no second renderer") is too slow for that, and it ties the editor to the Runner.
**Decision.** Two surfaces. The **design canvas** renders the project's universal layer directly in an iframe (frames → CSS, bodies as HTML, Tailwind compiled in the browser, theme as CSS variables); this is where the user edits. The **run preview** shows the real generated app from the Runner's Vite server; this is where logic runs and the app is tried out. The goal is parity: one shared frame → CSS mapping in `packages/core` used by both the canvas and codegen, the same Tailwind version and the same theme CSS.
**Consequences.** Editor work can start before the Runner has a preview server. The canvas never runs user logic; it only marks bound blocks. Drift between canvas and preview is a class of bug to watch (S-03, S-06).

## D-21 Universal layer, framework layers and ports
**Context.** Fully framework-neutral source (D-04) can describe layout and markup but not real application behaviour: React, Angular and Vue express state and effects differently, and the owner wants framework features (hooks, context, signals, services) to be visible and editable. Projects should later be able to target several frameworks at once.
**Decision.** A project has one **universal layer** (pages, block tree with frames, bodies, themes, knowledge base, routes) and one **framework layer per chosen target** (React first). Blocks expose **ports**: inputs the logic can drive (text, list, visibility, value) and outputs it can listen to (click, submit, change). Block-level ports are built in; ports inside a body are elements the AI marks when it generates the body. A framework layer holds a **logic graph** per page (blueprint-style nodes and edges, with framework-native nodes) and **bindings** from graph pins to ports. Codegen for a target reads the universal layer plus that target's layer. The user chooses targets when creating a project (React only until S-17). Further targets are added later by AI porting or a manual porting tool (S-27); a target layer is complete when every port it needs is bound. Storage stays JSON validated by Zod, with entities kept in **flat maps by ID** (blocks, nodes, edges, bindings) instead of nested trees.
**Consequences.** Answers the "body interactivity" open question: bodies stay pure markup. The schema (S-01) carries the React layer from the start. Porting and multi-target projects have a concrete shape (S-17, S-27). Flat maps keep history patches small and references stable.

## D-22 AI changes are proposals
**Context.** The owner wants users to try what the AI made and throw it away easily, both for a block and for a whole page. Principle P1 forbade the AI from touching frames, which rules out requests like "arrange this page".
**Decision.** Every AI task that changes the project returns a **proposal**: a set of document changes with a summary, shown on the canvas before anything is applied. The user **accepts** it (it becomes one history entry and can be reverted later) or **discards** it. The AI may propose frame changes (add, move, resize, re-layout blocks) when the scope allows it (global prompt bar, S-22); it never changes frames without review. P1 becomes "the user owns the frame, the AI owns the body, and the AI may *propose* frame changes".
**Consequences.** One proposal model and one review UI serve body generation (S-04), the prompt bar (S-22), AI themes (S-24), logic generation (S-26) and porting (S-27). History (S-15) groups each accepted proposal into one entry.

## D-23 Knowledge base instead of a global prompt
**Context.** A single global prompt field cannot hold what users know about their app: the idea, audience, brand, features, style rules.
**Decision.** Each project has a **knowledge base** of notes written by the user. Every AI task receives the relevant notes as context. One entry is the **style guide**, which takes over the role of the global prompt: editing it marks bodies stale (D-03); editing other notes does not. The **prompt bar** at the top of the Studio is a command (D-22), not a stored setting. A second, hidden knowledge base where the AI keeps its own notes is planned for later (S-23) and will be designed together with the AI work.
**Consequences.** Context assembly in the AI core (S-07) must fit notes into a token budget; retrieval with embeddings is a later option for large knowledge bases.

## D-24 Studio frontend stack
**Context.** The Studio should teach as much of the React ecosystem as possible, but every library needs a real job (P7). The project document needs a serialisable change log for history, proposals and, later, collaboration.
**Decision.** **Redux Toolkit** (react-redux, entity adapter, listener middleware) for the project document, history and proposals; **Zustand** for fast-changing UI state that must not enter history (drag in progress, hover, zoom, panel sizes); **TanStack Query** for server state (Runner now, platform later; no RTK Query); **TanStack Router** for the Studio's own routes; **React Hook Form + Zod** for the schema-driven inspector and forms; **React Flow** for the logic canvas; **dnd-kit**, **TanStack Virtual**, **Motion**, **cmdk**, **Monaco**, web workers via **Comlink**; **XState** optional for the AI turn lifecycle. Styling: **Tailwind v4** for the Studio and for generated bodies, with **our own components** in `packages/ui` built the shadcn way (Radix primitives for hard behaviour, CVA variants, source owned in the repo) and developed in **Storybook**. Each React 19 feature gets a named job (see the Studio part doc). No i18n, and no second router or query library for coverage alone.
**Consequences.** Replaces "Zustand stores per domain" in the Studio part. The platform app uses React Router (D-26), so the Studio's router must accept a base path from its host (risk recorded in S-02).

## D-25 Stages and parallel tracks
**Context.** The Studio plan grew (logic canvas, knowledge base, themes, history). Finishing a full Studio MVP before any backend work would delay platform learning by months. Mobile work does not belong in the Studio roadmap.
**Decision.** The Studio is delivered in stages: **alpha** (the smallest Studio the backend can be built against: schema with JSON Schema export, adapter contract, Runner storage and AI proxy, canvas, layers, inspector, one AI task with proposals, undo), **MVP** (the full local loop up to Compact; the minimal logic canvas is optional), **v1** (AI themes, global prompt bar, logic v1, prompt library, Developer panels, snapshots, Claude Code) and **garden** (everything else, picked freely). User stories carry a stage tag. The roadmap runs two tracks: Phase 1 Studio alpha; Phase 2 Studio MVP alongside Platform foundation (P-01…P-04); Phase 3 Studio v1 alongside Platform connected (P-05…P-08, P-16); Phases 4–6 unchanged; Phase 7 the garden, the Mobile part and other later items. Sessions alternate between tracks.
**Consequences.** M-01 leaves Phase 1. Platform foundation starts right after the alpha. Epics can span stages; an epic is "alpha-done" when its alpha stories are done.
**Partly superseded by D-33:** a platform skeleton (Phase 0) comes before the Studio alpha; the rest of the platform track keeps its place after the alpha.

## D-26 Platform app: React Router v7 with server rendering and a BFF
**Context.** The Studio is a pure single-page app, so server-side React had no home in the project. Keeping OAuth tokens in the browser is no longer the recommended practice for browser apps (IETF *OAuth 2.0 for Browser-Based Apps*).
**Decision.** `apps/platform` uses **React Router v7 in framework mode** with server rendering (loaders, actions, streaming). Its Node server acts as a **backend-for-frontend (BFF)**: it runs the OIDC login with Identity as a confidential client, keeps the tokens server-side and gives the browser only an httpOnly session cookie; browser calls to the platform API and SignalR go through the same origin. Data access uses a typed client generated from the services' OpenAPI documents. Where exactly the token is attached (the platform app server, or YARP acting as the BFF) is decided when P-02, P-03 and P-08 are planned.
**Resolved by D-34:** the platform app's server attaches the token; YARP is a plain gateway.
**Changed by D-36:** React Router **v8** instead of v7; framework mode, server rendering and the BFF stay as decided here.
**Consequences.** The platform app runs as a Node service (Aspire locally, a container in Kubernetes) instead of on Static Web Apps; Static Web Apps keeps only the landing page. P-03's login flow becomes a server-side Authorization Code + PKCE flow. New epic P-16 for the Studio's platform adapters.

## D-27 Canvas viewports and zoom
**Context.** The owner wants to check layouts at device sizes from phone to 4K, as in browser devtools.
**Decision.** The canvas renders at the real viewport width (presets: phone, tablet, laptop, Full HD, 2K, 4K, plus a custom drag width) and scales with zoom; sizes larger than the user's screen are reached by zooming out. Studio panels dock on large screens and collapse to overlays on small ones. Viewports are preview sizes, not breakpoints: which breakpoint's overrides apply is derived from the viewport width.
**Consequences.** The schema keeps two breakpoints (D-12); more breakpoints and override editing arrive with the Mobile part. Viewport and zoom live in the URL so a view can be shared and restored (S-03).

## D-28 Starter canvas
**Context.** The owner wants an empty canvas to open with randomly generated blocks of random sizes in random places, different every time, in a random, mostly pastel palette, each empty except for a prompt input in its centre. Free positions would break D-01 (no coordinates; responsive, clean export).
**Decision.** New (and empty) pages open with a **random starter layout** produced by a seeded generator in `packages/core`: a valid flex/grid block tree with random section counts, splits and size ratios, so blocks look randomly sized and placed while staying real layout. Empty blocks get an editor-only **scaffold colour** from a palette picked at random per shuffle (mostly pastel), and show a centred prompt input. Shuffle regenerates layout or colours; blocks with a prompt or body are kept. Users can also start empty or copy a page.
**Consequences.** New epic S-31 (alpha, MVP). Blocks carry Studio-only `editor` metadata (S-01). The generator must always pass validation; free positioning stays an explicit opt-in (D-01).

## D-29 Block frames and border buttons
**Context.** The owner wants blocks drawn with borders and rounded corners, management buttons on the border, and the border to remain after content is generated.
**Decision.** Each block on the design canvas is shown inside a **block frame**: Studio chrome drawn above the iframe (rounded border in the scaffold colour, a few buttons sitting on the border: generate, add, duplicate, delete, more). The frame replaces the floating block toolbar. After a body is generated, its own styling shows inside and the border stays; a "Show frames" toggle hides all frames to judge the clean result. Frames are never part of the body, the run preview or Compact output.
**Consequences.** S-03 owns frames and border buttons; S-04's prompt input lives in the centre of empty blocks and its proposal controls on the border. Frames must stay readable but light so the user's design still reads (D-30).

## D-30 Left panel, layers and Studio look
**Context.** "Layers" was meant as Photoshop-style layers, a later feature; the tree panel had been named Layers after Figma. The owner wants the left panel to show the component hierarchy under a different name, plus the project's folder structure, and a more minimal, light Studio with pastel lime.
**Decision.** The left panel has two views: **Structure** (the page's component hierarchy, S-18) and **Files** (pages as route folders, components, assets, themes, knowledge; generated files in Developer mode; S-32). **Photoshop-style layers** (stacking, visibility, opacity, blending of overlapping elements) are a separate tool in S-30 (garden). The Studio's visual direction is **minimal and light**: warm paper-like neutrals, one pastel lime accent, chrome that appears on hover, the inspector only with a selection; a dark Studio theme comes later.
**Consequences.** S-18 is renamed "Structure panel & layout editing"; new epic S-32 (MVP); S-14 starts light-only and adds dark in v1. Supersedes the earlier "dense pro-tool, light and dark" direction in the Studio part.
**Partly superseded by D-35:** the minimal light look becomes the light mode of the default app theme; a dark mode exists from the start (P-17), and the look is customisable later.

## D-31 Branching: develop, master and release branches
**Context.** With only `master`, there is no place for finished-but-unreleased work, and tagged releases can't be told apart from work in progress. The owner also wants to learn a release flow that is common in teams. Tickets are GitHub issues, and `Closes #n` only closes an issue when the PR merges into the default branch.
**Decision.** `develop` is the integration branch and the **GitHub default branch**; `master` holds released code only, every commit on it tagged. Work branches (`feature/`, `fix/`, `refactor/`, `docs/`, `chore/`) start from `origin/develop` and are **squash-merged** into `develop`. A release is `release/<version>` from `develop` → PR into `master` with a **merge commit** → tag `v<version>` on `master` → `master` merged back into `develop` with a merge commit. Hotfixes are `hotfix/<desc>` from `master` on the same path, with a patch tag. Release and back-merges are never squashed or rebased. Milestones map to versions: Studio alpha `0.1.0`, MVP `0.2.0`, v1 `1.0.0` (changed by D-33: platform skeleton `0.1.0`, Studio alpha `0.2.0`, MVP `0.3.0`, v1 `1.0.0`). Tickets are GitHub issues that reference their epic and story (e.g. `S-02 / US-1`); branches, commits and PR titles use the issue number (`feature/42-…`, `feat(#42): …`, `#42 …`, `Closes #42`).
**Consequences.** Repository settings must allow both squash merges and merge commits. Release workflows (D-13) trigger on tags on `master`. Bootstrap: work targets `master` until the monorepo setup is merged; then `develop` is created from `master` and made the default branch. Details in `docs/development.md`, "Workflow". Replaces the earlier single-branch workflow there (branches from `origin/master`, epic codes in branch names).

## D-32 Repository layout: workspace root, apps/export, contracts/
**Context.** Setting up the monorepo for S-02 raised where non-TypeScript and cross-language pieces go. The target layout had the Export service (Node) inside the .NET `backend/` folder, and gRPC protos and event schemas in a .NET project (`Shared.Contracts`), although TypeScript reads them too. The old `wibeblock/` scaffold was started with npm.
**Decision.** The **repo root is the pnpm workspace** (`package.json` with pnpm pinned through `packageManager`, `pnpm-workspace.yaml` with `apps/*`, `packages/*` and a **version catalog**, `tsconfig.base.json`, `.nvmrc`). Internal packages are **source-only** (`exports` → `./src/index.ts`), named `@wibeblock/*`, linked with `workspace:*`, and take React as a peer dependency from the catalog. The **Export service moves to `apps/export`** as a Node app in the workspace, so it uses `packages/core` like any other app. A root **`contracts/`** folder holds language-neutral contracts read by TypeScript and .NET: `json-schema/` (project schema export, body rules, event payloads), `proto/` (gRPC) and `fixtures/` (shared samples). **`backend/` is .NET only**: `WibeBlock.slnx`, `src/`, `tests/`; `Shared.Contracts` builds C# types from `contracts/`. Folders are created only when their epic starts. Locally: Node LTS + pnpm, `pnpm install`, then `pnpm dev` from the root. TypeScript is pinned to 6.x in the catalog until typescript-eslint supports TypeScript 7.
**Consequences.** One install and one dev command for all TypeScript; no Node project inside the .NET tree. The JSON Schema export (S-01) and protos have a neutral home both sides read. `npm start` in earlier docs becomes `pnpm dev` (notes on D-19). Export's location changes, not its role (note on D-07). The code structure inside `packages/studio` is still open and decided in the first step of S-02.
**Note (D-36):** `apps/platform` is the one exception to "folders are created only when their epic starts": it is scaffolded in the monorepo setup, before P-08. Vite and `@types/node` joined the catalog once two apps used them.

## D-33 Platform skeleton first, frontend first against mocks
**Context.** The owner wants to start with the platform rather than the Studio: a skeleton with simple authentication, profile management and a basic UI, with the Studio as a stub, so that the backend has a frontend to work with. D-25 placed all platform work after the Studio alpha because P-04, P-05 and P-07 need the alpha's schema export, AI task definitions and adapter contract; the skeleton needs none of them. The owner also wants the frontend built before the backend.
**Decision.** A new **Phase 0, Platform skeleton**, comes before the Studio alpha: P-17 UI foundation, P-08 platform app shell, P-18 BFF authentication, P-19 profile and account, P-20 Astro landing page, then the skeleton stories of P-01 backend foundation, P-03 Identity and P-02 Gateway. **Frontend first:** until the backend exists, login runs against a **mock OIDC server** (Docker) and API data comes from **MSW** in the platform app's server process; when the backend is ready the mocks are switched off by configuration and the frontend's API client is adjusted where the real API differs (no contract-first OpenAPI). Platform pages load data with React Router **loaders and actions**; TanStack Query stays in the Studio and its adapters. Platform user stories carry stage tags: `skeleton` (Phase 0), `foundation` (Phase 2), `connected` (Phase 3), `later`. Versions: platform skeleton `0.1.0`, Studio alpha `0.2.0`, MVP `0.3.0`, v1 `1.0.0`.
**Consequences.** Partly supersedes D-25 (order) and D-31 (version mapping). P-08 is narrowed to the shell; new epics P-17, P-18, P-19, P-20; P-14 keeps only account extras. `packages/ui` and Storybook start in P-17, before S-14, which now extends the kit. The rest of the platform track (P-04 onwards) keeps its place after the alpha. Mocks are deliberately small and may be thrown away.
**Note (D-39):** the mock OIDC server is dropped, authentication (P-18) moves after Identity, and P-20 moves to Phase 4.
**Note (D-43):** the MSW mocks are kept as a frontend mode with real sign-in instead of being thrown away; P-20 is unscheduled.

## D-34 Authentication architecture: Identity for auth only, the platform app as BFF, profiles in the Core API
**Context.** D-26 left open whether the platform app's server or YARP attaches tokens; the Identity UI could be Razor Pages or React; where profile data lives was not decided.
**Decision.** **Identity** (ASP.NET Core Identity + OpenIddict) handles authentication and account security only: sign-up, sign-in, sign-out, email confirmation, password reset, external logins (GitHub first, Google later) and "sign out everywhere". Its UI is **Razor Pages** styled with the `@wibeblock/ui` stylesheet; login never happens in a React form. The **platform app's Node server is the BFF**: a confidential client using Authorization Code + PKCE, tokens in a server-side session (memory, then Redis) referenced by an httpOnly cookie; loaders and actions call the Gateway with the access token, and browser calls go through the app's `/api/*` forwarding route with CSRF protection. **YARP is a plain gateway** (routing, JWT validation, rate limits), with no sessions and no CORS. **Profiles** (display name, avatar URL, preferences) live in a **Core API Accounts module** keyed by `sub` and created on first use. The Astro landing page links to the platform app, never to Identity directly, because a login must start at the client.
**Consequences.** Resolves the open point in D-26. SignalR (P-06) must be forwarded through the platform app's server as WebSockets, which may need a custom Node server. The Gateway must be able to read access tokens: OpenIddict's default access-token encryption is turned off for the API audience or replaced by OpenIddict validation in the services (P-03 US-6). The admin gRPC lookup is dropped until needed.
**Note (D-43):** sessions are stored in Redis from P-18's first story (no memory store first); access tokens are signed JWTs without encryption; the browser and the platform app's server reach Identity directly, never through the Gateway.

## D-35 App UI theming: semantic tokens, light and dark, customisable later
**Context.** D-30 fixed one light look with dark "later". The owner wants the app's own UI to have a customisable theme with presets, and to customise it later with the same theme editor the Studio offers for users' projects (S-05).
**Decision.** `packages/ui` (started in P-17, shared by the platform app and later the Studio) styles everything through **semantic tokens** as CSS variables. The app has one default theme with a **light** mode (the D-30 look) and a **dark** mode; users switch with simple buttons, the choice is kept in a cookie for the first server-rendered paint and in the profile preferences so it follows them. The app theme has the **same shape as project themes** (S-05): P-17 fixes the colour token names and S-05 adopts them, so the S-05 theme editor can later edit the app theme (P-17 US-6).
**Consequences.** Partly supersedes D-30 and makes S-14's dark-mode story part of the shared kit. The master plan's open question on token naming is answered for colours by P-17. Studio tokens and the canvas's project theme still never collide, because the canvas renders in an iframe.

## D-36 Platform app on React Router v8, scaffolded in the monorepo setup; `pnpm dev` starts every app
**Context.** D-26 chose React Router v7, but the current major version is v8 (8.5.1 at the time). The owner wanted `apps/platform` to exist from the first commit, before P-08 starts, so that the Phase 0 platform work (D-33) begins on a working app. P-08 US-1 left open whether the platform app gets its own dev script or joins `pnpm dev`. D-19 wanted a clone of the repo plus one command to give only the local Studio.
**Decision.** The platform app uses **React Router v8** in framework mode; everything else in D-26 stands. `apps/platform` (`@wibeblock/platform-app`) is created in the **monorepo setup** from the official `create-react-router` default template (server rendering, Tailwind v4, a sample home route), and wired into the workspace: React, React DOM, their types, TypeScript, Vite and `@types/node` come from the catalog; `tsconfig.json` extends `tsconfig.base.json` and keeps only React Router's own settings. The template's `Dockerfile` is removed (it assumes npm and a standalone folder); its `.agents/` skills for AI agents are kept. Root scripts: **`pnpm dev`** runs `pnpm -r --parallel dev` and starts every app that has a dev script; **`pnpm dev:studio`** and **`pnpm dev:platform`** start one app; `pnpm build` and `pnpm lint` run recursively.
**Consequences.** Partly supersedes D-19: a Studio-only start is `pnpm dev:studio`. The owner may later move the local Studio into a repository of its own, where `pnpm dev` would again start only the Studio. Exception to D-32's "folders only when their epic starts". P-08 US-1 starts from the scaffold; still open there: React Compiler, the route configuration, the code structure inside `apps/platform`, and the production start check. `react-router build` does not type-check, so the template's `typecheck` script (`react-router typegen && tsc`) is the platform app's type check.
**Note (#7):** `pnpm lint` runs ESLint once, from the root config; it no longer runs recursively.

## D-37 Themes as datasets, single-mode themes, modes with `light-dark()`
**Context.** P-17 started the kit's stylesheet. The app will offer several colour palettes (presets) and custom themes made by users (P-17 US-6, S-05 editor), next to the light/dark switch (D-35). Not every theme makes sense in both modes.
**Decision.** Every theme (the default, each preset, each custom theme) is a **dataset of the same shape**, applied by one mechanism: the active theme's values become the CSS variables on `:root`. A theme declares which **modes** it supports (light, dark or both); a colour token has a value per supported mode. Mode and theme are independent: the **effective mode** is the user's preferred mode (or the OS preference) if the active theme supports it, otherwise the theme's only mode. The server computes it and renders it as `data-mode` on `<html>`; tokens are written as `light-dark(light, dark)` with `color-scheme`, and a single-mode theme pins `color-scheme`. Until the theme object exists, the default dataset is written by hand in the kit's stylesheet. Custom themes are validated on the server with the same Zod schema the editor uses.
**Consequences.** Refines D-35. The S-05 rule "every colour token has light and dark values" becomes "a value for every mode the theme supports". The mode switch is disabled (with a short note) while a single-mode theme is active. P-08 US-5 renders `data-mode` from the effective mode, not only from the cookie.

## D-38 Colour token names follow shadcn roles
**Context.** P-17 US-1 named the first six colour tokens (D-35 says P-17 fixes the names and S-05 adopts them). Utilities such as `bg-background` read redundantly; alternatives were `surface`/`ink` for the page pair or a Material-style `X`/`on-X` system.
**Decision.** Colour tokens are named by **role**, as in shadcn/ui: `background` / `foreground` for the page, and a pair `X` / `X-foreground` for every other surface (`primary`, later `card`, `muted`, `destructive`…), where `X-foreground` is the colour of text and icons on `X`. Plus single tokens `border` and `ring`. They are declared as plain variables on `:root` and mapped to Tailwind with `@theme inline` (`--color-<name>`), so the utilities are `bg-primary`, `text-primary-foreground` and so on.
**Consequences.** Refines D-35 and D-37 (the theme dataset's colour keys are these names). shadcn components, docs and theme generators can be read or copied without renaming. Components use tokens only and never Tailwind's `dark:` variant, which follows only the OS and would ignore `data-mode`.

## D-39 Authentication waits for Identity; no mock login server; landing page after Phase 0
**Context.** D-33 had the platform app's sign-in (P-18) built first against a mock OIDC server in Docker, so the BFF could be learned before Identity existed. The owner wants mocks only where they let the platform app and the Studio be built independently of the backend; the login page belongs to Identity, not to the platform app, so mocking the login server buys little. The landing page (P-20) is not needed for the skeleton.
**Decision.** **No mock login server.** MSW keeps mocking the API, and until sign-in exists the platform app uses a fixed mock user. **Authentication is built after the backend skeleton:** P-18 starts once Identity (P-03) runs and is built directly against it. Phase 0 order: the frontend against MSW (P-17 US-3, US-4; P-08 US-5, US-6; P-19 US-1…US-4; P-17 US-5 when convenient), then P-01, P-03, P-02, then P-18, then P-19 US-5 and US-6. Before P-18 exists, P-03 is checked with a generic OIDC client (for example Postman's OAuth 2.0 helper). **P-20 moves to Phase 4**, next to its docs and pricing pages.
**Consequences.** Partly supersedes D-33 (the mock OIDC server, the Phase 0 order and P-20 in Phase 0). The first sign-in through the platform app tests a new OpenIddict setup and a new BFF client together, so a failure can be on either side; accepted by the owner. P-01's AppHost has no mock login server; P-02 needs P-03 as its token issuer; P-18 US-6 shrinks to Redis sessions and GitHub login end to end; the signed-in parts of P-19 (the mode following the user to another browser) are verified after P-18.
**Note (D-40):** the Phase 0 order changed again: P-08 US-5, P-19 US-3 and P-17 US-5 move after P-19 US-6.
**Note (D-43):** P-20 is unscheduled, not Phase 4.

## D-40 Phase 0: the light/dark switch, the mode in the profile and Storybook come after the backend skeleton
**Context.** The kit (P-17 US-1…US-4) and the app shell (P-08 US-1…US-4) are done. The owner wants the frontend to prepare only what the backend skeleton needs, and to reach the backend sooner. The light/dark switch (P-08 US-5) and Storybook (P-17 US-5) are not needed by any backend story. P-19 US-3 (the mode follows the user) saves the mode that P-08 US-5 sets, so it cannot come before it.
**Decision.** Phase 0 order: the frontend against MSW (**P-08 US-6; P-19 US-1, US-2, US-4**), then P-01, P-03, P-02, then P-18, then P-19 US-5 and US-6, then **P-08 US-5, P-19 US-3 and P-17 US-5**. All three stay `[skeleton]` stories in Phase 0. Until P-08 US-5, the `/dev/tokens` page keeps its temporary mode toggle and the app follows the default mode.
**Consequences.** Partly supersedes the Phase 0 order in D-39. P-19 US-3 is built directly against the real Accounts module and verified on a second browser at once, since P-18 exists by then. Components added before Storybook (P-08 US-6, P-19) are reviewed in the app and on `/dev/tokens`; their stories are written in P-17 US-5.
**Note (D-43):** the backend part runs P-01 → P-03 → P-02 → P-19 US-5 → P-18 → P-19 US-6; P-19 US-5 is tried in Scalar before the platform app signs in.
**Note (D-46):** P-18 moves before P-02, and the remaining Identity stories wait until after the first slice of Notifications.

## D-41 The platform frontend's structure is the reference for generated projects
**Context.** The owner wants the structure of the platform frontend (or parts of it) to become the template for the projects WibeBlock generates (S-01's `react-vite` target, Compact in S-13). Example: `packages/ui` keeps one folder per component in `src/components/<name>/`, which maps naturally to the components a user creates in the Studio (named blocks). The platform app itself is a server-rendered BFF app (D-26, D-34), while a generated project is a Vite + React + React Router app with no server, so the platform app cannot be copied as a whole.
**Decision.** The **conventions** of the platform frontend are the reference for the structure of generated projects: one folder per component with the component, its variants and an `index.ts` (as in `packages/ui`); thin route modules; layouts apart from pages; `features/` and `lib/`; tokens as CSS variables. Server-only parts (`.server.ts`, the API client, sessions, MSW) have no counterpart there. **Modular where it pays off**: folders and packages are split when the code needs it, not up front. When a structure decision is made in the platform app or the kit, ask whether a generated project would use it the same way, and note it in `docs/development.md`. S-01 fixes the generated layout (including whether user components sit in a package of their own or in `src/components/`).
**Consequences.** S-01 US-7 (the `react-vite` target) starts from these conventions. A structure change in the platform frontend is weighed against generated projects too.
**Note (#30):** the conventions moved from `docs/development.md` to `docs/conventions.md`; structure notes go there.

## D-42 Platform data: plain loaders now, the TanStack Query hybrid if a client cache is ever needed
**Context.** Building `/profile` (P-19 US-1) showed how loaders behave with server rendering: React Router's single fetch re-runs **every matched loader on each navigation** by default, so the signed-in layout re-fetches the profile on every click, and the layout's and the page's `loaderData` are separate snapshots (a newer profile loaded by the page does not update the top bar). `shouldRevalidate` can stop a layout from re-running, but there is no cache: data is fetched on every visit and nothing is shared between routes. The owner wants a known path for when the platform has more data reused across pages.
**Decision.** For now the platform pages keep **plain loaders and actions** (D-33 stands): fresh data on each visit, no cache. If a client cache becomes worth it, the path is the **TanStack Query hybrid**, not replacing loaders:
- a `QueryClient` per browser tab (a `.client` module or created in the root), never shared on the server;
- each route's `clientLoader` reads through the cache with `queryClient.fetchQuery({ queryKey, queryFn, staleTime })`, so a fresh entry costs no request;
- `clientLoader.hydrate = true` seeds the cache from the server-rendered data during hydration (`serverLoader()` returns the embedded data then, without a request), so a full load costs one call per kind of data;
- data shared by several routes gets its own resource route (e.g. `GET /api/<data>`) and one shared query definition, so any route can fill or reuse the same key; `serverLoader()` only fits data owned by one route;
- components that must stay in sync (the top bar's profile) read with `useQuery` on the shared key, a subscription: when any route refetches or a mutation writes the entry, every reader re-renders;
- `clientAction` calls `serverAction()` and then invalidates or sets the affected keys.
Server loaders keep rendering the first page, `<Form>` keeps working without JavaScript and router error handling stays, which a "React Query instead of loaders" design would lose.
**Consequences.** No change to current tickets. Adopting the hybrid is its own planned change (likely a P-08 story) and updates D-33 and the platform-app design notes. Until then, a layout whose data only changes through forms may use `shouldRevalidate` to skip re-running on plain navigations.

## D-43 Backend skeleton: scope and design
**Context.** Planning the backend half of Phase 0 (`/plan-part platform/foundation`). The owner wanted an MVP of the backend: Identity and the Core API in, cloud deployment later, with the frontend switched to the real API at the end. Open points were the Gateway's role, how the platform app reaches Identity, the access-token format, data and migrations per service, when Redis arrives, how to try the API before the platform app signs in, and what happens to the MSW mocks.
**Decision.** The **backend skeleton step** is P-01 → P-03 → P-02 → P-19 US-5 → P-18 → P-19 US-6. It is done when `aspire run` starts everything and a user signs up, signs in through the platform app (email or GitHub) and uses the profile and account pages on the real backend, visible as one trace in the dashboard.
- **Aspire** with a C# AppHost project; .NET services serve HTTPS with the .NET development certificate, which the AppHost makes the platform app's Node server trust.
- **Core API**: one project per module with vertical slices; OpenAPI with **Scalar** as the dev explorer (instead of Postman or Swagger UI), signing in through Identity with a development-only client; .NET code style and checks documented next to the pnpm ones.
- **Database per service, schema per module**: `coreapi` (one schema per module) and `identity` on one local Postgres; **a migration worker per service** runs before it starts (Identity's also seeds the OpenIddict clients).
- **Identity** is reached **directly** by the browser and by the platform app's server at one issuer URL set in configuration; it is not behind the Gateway. Brute-force protection (lockout and rate limits on login and token) lives in Identity. In the cloud, the cluster's ingress is the single public entry point. GitHub login and the account security pages are part of the step.
- **Access tokens are signed JWTs without encryption**, validated with standard JWT validation through the JWKS, and carry the profile claims (`email`, `name`, `picture`), so the Core API creates and refreshes profiles from the token.
- **The Gateway (YARP) stays in the step for APIs only**: routes to the Core API, JWT checks at the edge and again in the Core API, in-memory rate limits, telemetry.
- **Redis arrives with P-18** and stores the platform app's sessions from its first story.
- **`openid-client`** is the platform app's OIDC library.
- **The MSW mocks stay as a frontend mode**: one AppHost setting starts only Identity and its dependencies plus the platform app with mocks; sign-in is real, the mocks answer the API, read the user from the token and are built on the generated types. Every new Core API endpoint gets a mock handler until the owner retires the mode.
- The first cross-service trace is checked in P-19 US-6; a backend diagnostics page that shows it earlier is a later story (P-01 US-7, foundation).
- **The landing page (P-20) is unscheduled.**
**Consequences.** Partly supersedes D-33 (the mocks are no longer thrown away), D-34 (sessions go straight to Redis, not memory first), D-39 (P-20 leaves Phase 4) and D-40 (P-19 US-5 comes before P-18, tried in Scalar). Resolves the token-encryption question in D-34 and P-03 US-6, the OIDC library and session-store questions in P-18, the explorer in P-19 US-5, and the mocks' fate in P-19 US-6. P-01 loses Redis and gains OpenAPI, Scalar, .NET checks and US-7; P-03 gains its own database and worker, the Scalar client and rate limits; P-18 US-6 becomes GitHub through the app. Kept for later: Google login, service clients, Azurite, enforced module boundaries, the diagnostics page, P-13.
**Note (D-46):** the order changed: sign-in (P-18 US-1…US-5) before the Gateway, then the first slice of Notifications (P-12, D-47), then password reset, GitHub login and account security. The rest of this decision stands.

## D-44 Learning the Postgres engine: L-13, with outcomes for the platform's databases
**Context.** The owner knows SQL Server and wants to understand the Postgres engine itself (how it works, which queries are good or bad) well enough to list its advantages and disadvantages against SQL Server. The plan used Postgres only through EF Core. A study-only epic would break P7 (every technology has a real job).
**Decision.** A learning-track feature **Databases** with one epic, **L-13 Postgres performance & operations**, in Phase 5 after P-04, L-03 and L-04: each engine topic is applied to the platform's own databases (measured slow queries and fixes, indexes, database conventions, Postgres metrics, pooling, a backup and recovery runbook) and adds rows to a Postgres vs SQL Server comparison the owner writes. Differences met earlier (naming, schemas and types in P-01 US-4) start that comparison. **When a feature needs new database work, planning considers writing it in plain SQL on Postgres (Npgsql or Dapper) instead of EF Core**, for learning; EF Core stays the default for the modules' schemas and migrations. Candidates for a first such feature are listed in L-13.
**Consequences.** The learning track's order gains L-13 after L-04; P-13 starts from L-13's runbook and pooling. Phase 0 is unchanged.
**Note (#41):** P-01 US-4 created only the `accounts` schema, with no tables; naming and types are met first with the `profiles` table in P-19 US-5.
**Note (#45):** the first tables are ASP.NET Core Identity's in the `identity` database; they keep the framework's quoted mixed-case names. The naming convention for our own tables still starts with P-19 US-5.

## D-45 Backend warnings stay warnings
**Context.** P-01 US-3 turned on `TreatWarningsAsErrors` for the backend, so style warnings (`IDE` rules raised in `backend/.editorconfig`) showed as errors in the editor and stopped `dotnet build` and `aspire run`. Building P-03 #49, the owner tried keeping only the style rules as warnings (`WarningsNotAsErrors`) and preferred plain severities.
**Decision.** `TreatWarningsAsErrors` is off in `backend/Directory.Build.props`: warnings are warnings and errors are errors, in the editor and in the build. Style is still checked by `dotnet format --verify-no-changes` before merging; compiler warnings (nullable, unused code) are read and fixed before merging, without failing the build.
**Consequences.** Supersedes the "warnings as errors" part of P-01 US-3 and of the foundation feature's notes. A nullable warning no longer stops the build, so it has to be noticed in the build output or the editor.

## D-46 Phase 0: sign-in before the Gateway, then a pause for Identity; Identity stays outside the Gateway
**Context.** With the OpenID Connect server under way (#51), the owner wants to connect the platform app to it, then leave Identity for a while and work on the Gateway and on Notifications with Kafka. Whether Identity should sit behind the Gateway was discussed again. Sources differ: Microsoft's eShop gives its web app Identity's address directly but also has an `/identity` route in its mobile gateway; the Duende and Keycloak docs expect a reverse proxy in front, which is the ingress here; some developers do put it behind the API gateway.
**Decision.** The backend part of Phase 0 runs: P-03 US-2 with the rest of US-6 → **P-18 US-1…US-5** → **P-02** → P-19 US-5 → P-19 US-6 → **P-12, first slice** (D-47) → the paused stories **P-03 US-3, US-4, US-5 and P-18 US-6** → P-08 US-5, P-19 US-3, P-17 US-5. P-18 is built against the mocked API, so it does not need the Gateway.
**Identity stays outside the Gateway**, for the web and for the mobile app later: every call from the platform app's server to Identity (code exchange, refresh, revocation, the account endpoint) is direct. The Gateway has no access token to check on the token calls, anonymous per-IP limits would put all users in one bucket, and secrets would pass through one more service. Identity is the issuer, the platform app's server is the client, the Gateway and the services only validate tokens.
**Reachability in the cloud:** the ingress exposes the platform app and Identity; the Gateway and the services have no ingress rule. The Gateway gets one when a client outside the cluster needs it (the mobile app, Stripe webhooks before P-15).
**Consequences.** Partly supersedes the order in D-40 and D-43. Until the paused stories are done there is no password reset, GitHub login or account security page, and `/account` shows the email from the session's ID token. For the deployment (P-13): Identity needs forwarded headers that trust only the ingress, and only its needed paths are public. The Gateway and the Core API lower the default 5-minute clock skew, which would double the life of a 5-minute token. The order is partly superseded by D-48: lockout and rate limits wait with the paused stories.

## D-47 Kafka first for events; Notifications as its own service; gRPC for lookups
**Context.** D-15 put RabbitMQ first (Phase 5) and Kafka last (Phase 7), because Kafka is heavy in kind, costly in Azure and its replayable log was only needed for projections. The owner wants to learn Kafka now, with notifications as its first job. Locally it is one container, so the cost argument does not apply yet. Notifications was planned as a Core API module in Phase 4 (P-12).
**Decision.**
- **Kafka carries the platform's events** (facts such as `account.created`, later `generation.completed`, `tokens.used`, `export.completed`), from P-12 in Phase 0. Publishing goes through an **outbox** table written in the same transaction as the change; consumers are idempotent.
- **RabbitMQ / Azure Service Bus (L-01) stays in the plan for work queues** (batch generation, webhook intake). Whether and when it is built is decided when a feature needs a queue.
- **Notifications is its own service** with its own database and migration worker, not a Core API module: the events cross a real process boundary, and the Gateway gets a second service to route to.
- **First slice:** the Accounts module publishes `account.created`, Notifications stores a welcome notification, and the platform app shows it under a bell, loaded with the page through the Gateway. No SignalR and no gRPC.
- **Second slice:** email notifications and notification preferences. At sending time Notifications asks the Core API for the recipient's email and display name over **gRPC**. Reads only, one direction (Notifications → Core API), one call per notification with a deadline and retries; if it fails, the event is not marked as processed. The bell never depends on it. It does not go through the Gateway and needs a service token (the Client Credentials part of P-03 US-8).
- **Notification preferences belong to Notifications**, not to the Core API profile.
- **Identity's confirmation and reset emails never go through Kafka**: their links are secrets, and Kafka keeps messages. Identity keeps sending them itself.

**Alternatives.** All recipient data in the event: stale by sending time, and personal data stays in the log. A local copy kept up to date from `account.updated`: no runtime dependency on the Core API, but a second copy of personal data to keep in sync; switch to it if the lookup becomes a bottleneck or users ever wait on it.
**Consequences.** Supersedes the order in D-15 (its split between event streams and work queues stands) and adds a service to D-07's list. Retries and dead-letter topics are written by hand, since a consumer group does not redeliver single messages like a queue. L-12 changes from introducing Kafka to going deeper (schema registry, replay, Strimzi in kind). P-12 leaves the Core API feature for its own feature and is planned with `/plan-part` before it starts; the library, the topics, the local image and the timing of the second slice are decided there.

## D-48 Brute-force protection waits with the paused Identity stories; an explicit lockout message for now
**Context.** P-03 US-2 part 2 (#53) held the platform app's client, refresh tokens, sign-out and revocation, which P-18 needs, plus lockout and rate limits, which it doesn't. Identity's lockout counts per account, so a message shown only to locked accounts reveals that an email has an account; sign-up and resend reveal nothing.
**Decision.** Lockout and rate limits move to their own ticket (#61) and wait with the paused Identity stories (P-03 US-3…US-5, D-46). A locked-out user is told so explicitly (`Too many failed attempts. Try again in 15 minutes.`, after 5 failures), accepting that leak for now. A follow-up (#62) removes it by counting failures per typed email, whether or not an account exists, in `IDistributedCache` (in memory, then Redis), replacing Identity's per-account lockout.
**Alternatives.** One message for every failure (no leak, but a locked-out user isn't told); per-email counters in a database table (survives restarts, but needs a migration and pruning).
**Consequences.** Partly supersedes the order in D-46. Until #61, Identity has no brute-force protection; it must be done before Identity is public (P-13). US-2 stays open until then.

## Superseded ideas from IDEA.md
- Claude Code subscription as an AI provider → D-05.
- Free positioning of divs → D-01.
- Cloud edition in Phase 3 with Container Apps → D-06, D-09.
- "Cloud edition" / "Local edition" as two products → replaced by **modes** (Local, Connected, Cloud) of one Studio.
