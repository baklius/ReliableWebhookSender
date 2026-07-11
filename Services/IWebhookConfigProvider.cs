using ReliableWebhookSender.Models;

namespace ReliableWebhookSender.Services;

public interface IWebhookConfigProvider
{
    Task<IReadOnlyCollection<WebhookDestination>> GetDestinationsAsync();
    Task<WebhookDestination?> GetDestinationAsync(string name);
}
