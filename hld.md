# ReliableWebhookSender High-Level Design

## Purpose
Create a .NET Minimal API for reliable webhook delivery using:
- async operations throughout
- an outbox pattern for durability
- resilient delivery with retry/backoff
- a file-based config for webhook destinations in the first phase

## Architecture overview

### Core components
- `Minimal API` entrypoint in `Program.cs`
- `OutboxEntry` for queued webhook delivery items
- `IOutboxRepository` / `InMemoryOutboxRepository`
- `IWebhookConfigProvider` / `JsonWebhookConfigProvider`
- `IWebhookSender` / `ResilientWebhookSender`
- `OutboxProcessorService` background worker

### Data flow
1. API receives a webhook request
2. Request is validated and written to the outbox as `Pending`
3. Background processor polls the outbox for pending items
4. The webhook sender sends the payload to the configured destination
5. The entry is updated to `Sent`, retried, or moved to `DeadLetter`

## Key design choices

### Minimal API
- Keeps the service lightweight
- Easy to compose with DI and hosted services
- Ideal for a focused webhook sender microservice

### Outbox pattern
- Decouples request acceptance from delivery
- Makes delivery durable and retryable
- Supports restart recovery when backing store is durable

### Async everywhere
- API endpoints are async
- repository operations are async
- webhook delivery is async
- background processing runs asynchronously

### Resiliency
- Use retries and exponential backoff for transient failures
- Use circuit-breaker / timeout policies if needed
- Mark entries as `DeadLetter` after max retries

### Configuration strategy
Phase 1: JSON-based webhook destination config
- `webhooks.json` defines available endpoints
- easy to change locally without database setup

Phase 2: Durable storage
- replace in-memory outbox with a persistent store
- options include SQLite, PostgreSQL, SQL Server, or a durable queue

## Initial implementation plan
1. Scaffold `.NET Minimal API` project
2. Add models and repository interfaces
3. Add JSON webhook destination config provider
4. Add in-memory outbox repository
5. Add a resilient webhook sender
6. Add a background outbox processor
7. Add HTTP endpoints for enqueueing and inspecting the outbox

## Next evolution
- swap `InMemoryOutboxRepository` for durable storage
- add health checks and observability
- add configuration-driven retry policies
- add dead-letter inspection and alerting
