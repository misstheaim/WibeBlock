# L-13 — Postgres performance & operations

> Part: Learning track · Phase: 5 · Depends on: P-04, L-03, L-04 · Status: draft

## Goal
The owner understands how the Postgres engine works and which queries are good or bad for it, and the platform's databases get the results: their slowest queries measured and fixed, the right indexes, schema changes that don't block traffic, written database conventions, Postgres metrics in Grafana, connection pooling for Kubernetes, and a tested backup and recovery runbook before production (P-13). The owner ends with their own comparison of Postgres and SQL Server, advantages and disadvantages (D-44).

## Scope
- In: engine architecture, MVCC and vacuum, the planner and `EXPLAIN`, index types, safe schema changes under load, query patterns, isolation and locking, pooling (Npgsql and PgBouncer), backups and point-in-time recovery, extensions; replication only as a comparison topic; applied to `coreapi`, `identity` and the outbox event log; the database section of `docs/conventions.md`; the comparison.
- Out (and where it lives instead): schema design of each module (its own epic, through EF Core migrations); production hosting and managed Postgres (P-13); analytics workloads (L-07); the Grafana stack itself (L-03); load scenarios (L-04); security (roles, `pg_hba.conf`, row-level security), high availability and PL/pgSQL; advanced SQL (CTEs, window functions, `LATERAL`, `ON CONFLICT`), which comes with the first plain-SQL feature (D-44).

## Concepts and model
- **Comparison**: one table the owner fills in story by story (topic, Postgres, SQL Server, which is better for what), started with the differences met in Phase 0 (P-01 US-4: schemas, transactional DDL; P-19 US-5: naming, types).
- **Safe schema change**: a migration that runs while the platform serves traffic without taking locks that queue it; the rules are part of the database conventions.
- **Baseline**: `pg_stat_statements` and the L-04 load runs give the platform's top queries by total time, before and after each fix.

## User stories
- **US-1** As the owner, I know how a Postgres server is built, so that settings and limits make sense.
  - Acceptance: process per connection, shared buffers and the OS cache, WAL and checkpoints, the catalog; the platform's settings reviewed (`pg_settings`) and the changes kept in the AppHost's Postgres configuration; comparison rows vs SQL Server (threads, buffer pool, transaction log; optionally asynchronous I/O, `io_method`, from Postgres 18).
- **US-2** As the owner, I understand MVCC and vacuum, so that write-heavy tables stay healthy.
  - Acceptance: row versions (`xmin`/`xmax`), dead rows, autovacuum, bloat, HOT updates, transaction ID wraparound, shown on the outbox and project version tables; autovacuum tuned where they need it; optionally the outbox event log partitioned by month, so retention drops a partition instead of deleting rows; comparison rows vs locking, RCSI and the tempdb version store.
- **US-3** As the owner, I can read a query plan, so that I can tell why a query is slow.
  - Acceptance: statistics and `ANALYZE`, the cost model, scan and join types, `EXPLAIN (ANALYZE, BUFFERS)`, generic vs custom plans for prepared statements; extended statistics for correlated columns; `pg_stat_statements` on, slow plans logged with `auto_explain` and `log_min_duration_statement`; the top queries of an L-04 run listed with their plans; comparison rows vs the plan cache and parameter sniffing.
- **US-4** As the owner, the platform has the indexes its queries need, added without blocking traffic, so that the hot paths stay fast under load.
  - Acceptance: heap tables (no clustered index), B-tree, GIN on `jsonb`, BRIN, partial, expression and covering (`INCLUDE`) indexes; at least one measured fix on a real query, added through the module's EF migration, with before/after numbers from a load run; that index and one new constraint are applied while a load run writes, without blocking it (`CREATE INDEX CONCURRENTLY` outside the migration's transaction, `lock_timeout`, `NOT VALID` then `VALIDATE`), and the safe-migration rules go into the conventions (US-5); comparison rows vs clustered, filtered and columnstore indexes and SQL Server's online index operations.
- **US-5** As a developer, I follow written database conventions, so that new queries avoid known traps.
  - Acceptance: keyset paging instead of `OFFSET` for project lists, no functions on indexed columns, `NOT IN` with NULLs, `count(*)` costs, N+1 queries from EF found in the generated SQL; fixes applied where the platform has them; a database section in `docs/conventions.md`.
- **US-6** As the owner, I understand isolation and locking, so that concurrent work stays correct.
  - Acceptance: Read Committed and SSI Serializable (no Read Uncommitted), row locks, `SKIP LOCKED` in the outbox dispatcher (L-01) checked under load, advisory locks, a reproduced and fixed deadlock; comparison rows vs `READPAST`, lock escalation and `NOLOCK`.
- **US-7** As an operator, the databases are monitored, pooled and recoverable, so that production (P-13) starts on a tested setup.
  - Acceptance: Postgres metrics (connections, cache hit rate, dead rows, locks, checkpoints) on a Grafana dashboard (L-03); Npgsql's own pool, prepared statements and batching understood and tuned in the services; an external pooler (PgBouncer or the cloud's) in the Kubernetes setup (L-08) with its effect measured; a backup and point-in-time recovery runbook, tried locally; extensions and licensing covered; comparison rows vs Always On, SQL Agent and editions.
- **US-8** As the owner, I can list the advantages and disadvantages of Postgres against SQL Server, so that I can choose between them on a real project.
  - Acceptance: the comparison is complete and summarised; it lives where the owner decides (repo docs or the learning notes).

## UX notes
No end-user UI. The outputs are a Grafana dashboard, the conventions section, a runbook and the comparison.

## Technical design
- Postgres runs as the Aspire container locally and in kind (L-08); settings live in the AppHost's Postgres resource or the Helm values.
- `pg_stat_statements` and `auto_explain` in development and load runs; DataGrip for plans and exploration; `postgres_exporter` for Prometheus.
- Schema changes (indexes) go through the owning module's EF Core migration; engine settings and pooling are configuration.

## Learning notes (learning-track and platform epics)
Concepts in order: architecture → MVCC and vacuum → the planner → indexes and safe schema changes → query patterns → isolation and locking → operations. Each one ends with its comparison rows.

Market check (2026-12-02): job descriptions and hiring guides for Postgres and .NET backend roles ask for query tuning with `EXPLAIN` and `pg_stat_statements`, indexing, deadlock and concurrency troubleshooting, and writing migrations; MVCC, vacuum and WAL mark the expert level. Commercial courses (Cybertec, EDB, Percona) follow the same order (internals → `EXPLAIN` and statement tuning → monitoring), and guides for SQL Server developers single out heap tables, MVCC by default and autovacuum. Postgres 19 was current at the time; the epic doesn't depend on a version.

References: [PostgreSQL documentation](https://www.postgresql.org/docs/current/) (Internals, Performance Tips, Concurrency Control, Indexes), [The Internals of PostgreSQL](https://www.interdb.jp/pg/), [Use The Index, Luke](https://use-the-index-luke.com/), [pg_stat_statements](https://www.postgresql.org/docs/current/pgstatstatements.html), [PgBouncer](https://www.pgbouncer.org/), [Npgsql performance](https://www.npgsql.org/doc/performance.html), [Explicit locking](https://www.postgresql.org/docs/current/explicit-locking.html), [Zero-downtime Postgres migrations, the hard parts (GoCardless)](https://gocardless.com/blog/zero-downtime-postgres-migrations-the-hard-parts/).

## Tests (optional)
The load runs (L-04) are the measurement; no unit tests.

## Risks and open questions
- **A feature with hand-written SQL**: the owner wants one real feature built with Npgsql or Dapper instead of EF Core, to use what Postgres does best. Candidates: search across projects, blocks and prompts (full-text search with `tsvector` and GIN, `pg_trgm` for typo-tolerant names); usage reports for the plan and usage page (P-14) with window functions and materialised views; similar blocks and prompts with `pgvector` (overlaps the Design Graph, L-02). Chosen when the feature is planned; it may become a story here or live in its product epic.
- Load runs on a laptop give relative numbers, not production capacity; compare before and after on the same machine.

## Done when
- [ ] The top queries of a load run are listed with plans, and at least one is fixed with measured numbers.
- [ ] An index and a constraint were added under load without blocking writes.
- [ ] `docs/conventions.md` has a database section, safe migrations included.
- [ ] A Grafana dashboard shows Postgres metrics; pooling runs in kind; the recovery runbook was tried.
- [ ] The Postgres vs SQL Server comparison is written.
