namespace ReliableWebhookSender.Models;

public sealed class WebhookDestination
{
    public string Name { get; init; } = string.Empty;
    public string Url { get; init; } = string.Empty;
}
