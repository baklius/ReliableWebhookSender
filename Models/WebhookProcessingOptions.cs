namespace ReliableWebhookSender.Models;

public sealed class WebhookProcessingOptions
{
    public int MaxAttempts { get; init; } = 5;
    public int InitialRetryDelaySeconds { get; init; } = 5;
    public int MaxRetryDelaySeconds { get; init; } = 60;
    public int PollIntervalSeconds { get; init; } = 10;
    public int BatchSize { get; init; } = 20;
}
