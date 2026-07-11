# ReliableWebhookSender
A .NET Core minimal API for reliable webhook sending using async, resiliency and outbox pattern

## Run locally

From the project folder:

```bash
dotnet run
```

The service starts on the default ASP.NET Core port. In development mode, Swagger is available at:

- `http://localhost:5000/swagger`
- `https://localhost:5001/swagger`

## Endpoints

- `POST /webhooks` - enqueue a webhook send request
- `GET /webhooks/config` - list configured destinations
- `GET /outbox` - inspect all outbox entries
- `GET /outbox/{id}` - inspect a specific outbox entry

## Example request

Send a webhook request to a configured destination:

```bash
curl -X POST http://localhost:5000/webhooks \
  -H "Content-Type: application/json" \
  -d '{
    "destination": "ExampleReceiver",
    "payload": { "message": "hello world" }
  }'
```

## Config

Webhook destinations are defined in `webhooks.json`.

Example entry:

```json
[
  {
    "name": "ExampleReceiver",
    "url": "https://example.com/webhook-receiver"
  }
]
```

## Notes

- The current implementation uses an in-memory outbox repository.
- A background worker polls pending entries and sends them asynchronously.
- Failed deliveries are retried with exponential backoff and moved to `DeadLetter` after the configured max attempts.
