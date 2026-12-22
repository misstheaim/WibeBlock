# Feature — Notifications

> Part: [Platform](../platform.md) · Epics: P-12

## Purpose

Tells users about things that happened while they were doing something else: a welcome first, later export ready, quota nearly used, billing changes. A **service of its own** (D-47), fed by events from **Kafka**. It is the first event-driven part of the platform and the place to learn Kafka, the outbox pattern and service-to-service gRPC.

## Design notes

- **Own service, own data:** `Notifications` in `backend/` with its own `notifications` database and migration worker (D-43's rule). Behind the Gateway like the Core API; validates tokens itself; a user only sees their own notifications.
- **Events in, through Kafka:** producers write the event to an outbox table in the same transaction as the change, and a publisher sends it to a topic. The consumer stores processed event IDs, so a repeated event creates one notification. Retries and a dead-letter topic are written by hand: a consumer group does not redeliver single messages like a queue.
- **Recipient data over gRPC (second slice):** when an email is about to be sent, Notifications asks the Core API for the email and display name. Reads only, one direction, one call per notification, with a deadline and retries; on failure the event is not marked as processed. Not through the Gateway; authorised with a service token (P-03 US-8). The alternatives and when to switch are in D-47.
- **Preferences** (which notifications, by which channel) live here, not in the Core API profile.
- **Not here:** Identity's confirmation and reset emails. Their links are secrets and Kafka keeps messages, so Identity sends them itself.
- **Contracts:** event schemas in `contracts/json-schema/`, the gRPC contract in `contracts/proto/` (D-32).
- **UI:** a bell in the platform app's top bar, loaded with the page; live updates come with SignalR (P-06).

## Slices

1. **First (Phase 0):** Kafka in the AppHost; `account.created` from the Accounts module through its outbox; a welcome notification; list, unread count and mark as read through the Gateway; the bell.
2. **Second:** email (Mailpit locally), preferences, the gRPC lookup with a service token. Timing decided when P-12 is planned.
3. **Later (Phase 4):** product events (export ready, quota nearly used, billing), live updates over SignalR, push to the companion app.

## Open questions (for `/plan-part`)

- Client library (the official Confluent client or a framework on top), topic names, keys and partitions, retention.
- The local image (Aspire's Kafka integration or Redpanda) and a UI to look into topics.
- Whether published outbox rows are kept as an event log, as D-15 planned, or Kafka's retention is enough for replay.

## Epics

| ID | Epic | Summary | Depends on | Phase |
|---|---|---|---|---|
| [P-12](epics/P-12-notifications.md) | **Notifications** (to be planned) | The service, Kafka with an outbox and an idempotent consumer, in-app notifications with a bell; then email, preferences and the gRPC lookup; later product events, live updates and push. | P-02, P-18, P-19 US-5 and US-6 (P-03 US-8 for the gRPC lookup, P-06 for live updates) | 0, 4 |
