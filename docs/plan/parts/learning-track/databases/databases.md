# Feature — Databases

> Part: [Learning track](../learning-track.md) · Epics: L-13

## Purpose

Understand the Postgres engine the platform runs on, and use that to make the platform's databases measured, tuned, monitored and recoverable before production (P-13). The owner knows SQL Server; the learning outcome is a comparison of Postgres and SQL Server, advantages and disadvantages, that the owner writes.

## Design notes

- Works on the platform's own databases (`coreapi`, `identity`, the outbox event log), not on toy tables: slow queries come from the load runs (L-04), metrics go to the Grafana stack (L-03).
- Mostly engine and server work (settings, statistics, indexes, pooling, backups); changes to the schema still go through each module's EF Core migrations (D-43).
- Each story pairs an engine topic with the matching SQL Server concept, and adds its rows to the comparison.

## Epics

| ID | Epic | Summary | Depends on | Phase |
|---|---|---|---|---|
| [L-13](epics/L-13-postgres-performance-and-operations.md) | **Postgres performance & operations** | Engine internals (MVCC, planner, indexes, locking) applied to the platform: measured slow queries and fixes, indexes and safe schema changes, database conventions, Postgres metrics, pooling, backup and recovery; the Postgres vs SQL Server comparison. | P-04, L-03, L-04 | 5 |
