# Feature — Events

> Part: [Learning track](../learning-track.md) · Epics: L-01, L-06, L-12

## Purpose

Messaging beyond its first use. Events start on **Kafka** with [Notifications](../../platform/notifications/notifications.md) (P-12, Phase 0, D-47), which also brings the outbox and the idempotent consumer. This feature adds a message bus for work queues when one is needed, the deliberate extraction of Billing + Metering into their own service to learn distributed data and sagas, and Kafka in depth.

## Design notes

- Message bus, for **work queues** (batch regeneration, webhook intake): RabbitMQ in Docker (Aspire) for daily work and the RabbitMQ Cluster Operator in kind; Azure Service Bus (Standard, for topics) in Cloud. One transport abstraction, so the broker is configuration; choose it when planning L-01 (Wolverine, MassTransit, or a thin interface over the official clients; note MassTransit v9+ is commercially licensed).
- Events, on Kafka: `account.created` (P-12), `generation.completed`, `tokens.used`, `project.changed`, `export.completed`, `billing.subscription-changed`, …; JSON contracts in `contracts/json-schema/` (C# types in `Shared.Contracts`, D-32). The queue side shows what a Kafka consumer group lacks: per-message acknowledgement, redelivery and built-in dead-letter queues.
- Consumers: idempotency store keyed by event ID, retries with backoff, dead letters; the pattern comes from P-12 and is reused.
- Replay: a consumer rebuilds its read model (e.g. the Design Graph) from a topic; whether Postgres also keeps published outbox rows as a longer event log is decided in P-12.
- Kafka in depth (L-12): Strimzi in kind; Strimzi in AKS or Event Hubs' Kafka API in Cloud. Schema registry (Avro or JSON Schema), partitions and consumer groups under load, compaction and retention, replay.
- Extraction: strangler approach, separate database, gRPC for synchronous quota checks, saga "upgrade plan → raise quota → notify" with compensation.

## Epics

| ID | Epic | Summary | Depends on | Phase |
|---|---|---|---|---|
| [L-01](epics/L-01-message-bus.md) | **Message bus (RabbitMQ / Azure Service Bus)** | Work queues: RabbitMQ locally, Service Bus in Cloud behind one abstraction, competing consumers, redelivery, DLQs, Aspire/kind integration. Built when a feature needs a queue (D-47). | P-01, P-04 | 5 |
| [L-06](epics/L-06-service-extraction-billing-metering.md) | **Service extraction: Billing & Metering** | Extract to a Billing service: own DB, message contracts, gRPC quota checks, saga with compensation, data migration, strangler rollout. | P-09, P-10, L-01 | 5 |
| [L-12](epics/L-12-kafka-upgrade.md) | **Kafka in depth** | Beyond P-12: schema registry, partitions and consumer groups under load, retention and compaction, replay of projections, Strimzi in kind, queues vs logs comparison. | P-12, L-01, L-02 | 7 |
