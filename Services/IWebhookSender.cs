using ReliableWebhookSender.Models;

namespace ReliableWebhookSender.Services;

public interface IWebhookSender
{
    Task SendAsync(OutboxEntry entry, WebhookDestination destination);
}
