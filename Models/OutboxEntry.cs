namespace ReliableWebhookSender.Models;

public sealed class OutboxEntry
{
    public Guid Id { get; init; }
    public string Destination { get; init; } = string.Empty;
    public object Payload { get; init; } = new { };
    public OutboxStatus Status { get; set; }
    public int Attempts { get; set; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset NextAttemptAt { get; set; }
    public string? LastError { get; set; }

    public OutboxEntry(
        Guid id,
        string destination,
        object payload,
        OutboxStatus status,
        int attempts,
        DateTimeOffset createdAt,
        DateTimeOffset nextAttemptAt,
        string? lastError)
    {
        Id = id;
        Destination = destination;
        Payload = payload;
        Status = status;
        Attempts = attempts;
        CreatedAt = createdAt;
        NextAttemptAt = nextAttemptAt;
        LastError = lastError;
    }
}
