using Microsoft.Extensions.Configuration;
using System.Text.Json;
using ReliableWebhookSender.Models;

namespace ReliableWebhookSender.Services;

public sealed class JsonWebhookConfigProvider : IWebhookConfigProvider
{
    private readonly Lazy<Task<IReadOnlyCollection<WebhookDestination>>> _destinations;
    private readonly string _path;

    public JsonWebhookConfigProvider(IConfiguration configuration)
    {
        _path = Path.Combine(AppContext.BaseDirectory, "webhooks.json");
        _destinations = new Lazy<Task<IReadOnlyCollection<WebhookDestination>>>(LoadDestinationsAsync);
    }

    public Task<IReadOnlyCollection<WebhookDestination>> GetDestinationsAsync() => _destinations.Value;

    public async Task<WebhookDestination?> GetDestinationAsync(string name)
    {
        var destinations = await GetDestinationsAsync();
        return destinations.FirstOrDefault(d => string.Equals(d.Name, name, StringComparison.OrdinalIgnoreCase));
    }

    private async Task<IReadOnlyCollection<WebhookDestination>> LoadDestinationsAsync()
    {
        if (!File.Exists(_path))
        {
            return Array.Empty<WebhookDestination>();
        }

        using var stream = File.OpenRead(_path);
        return await JsonSerializer.DeserializeAsync<List<WebhookDestination>>(stream) ?? new List<WebhookDestination>();
    }
}
