namespace ReliableWebhookSender.Models;

public sealed class CreateWebhookRequest
{
    public string Destination { get; init; } = string.Empty;
    public object Payload { get; init; } = new { };
}
