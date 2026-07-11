using System.Net.Http.Json;
using ReliableWebhookSender.Models;

namespace ReliableWebhookSender.Services;

public sealed class ResilientWebhookSender : IWebhookSender
{
    private readonly IHttpClientFactory _httpClientFactory;

    public ResilientWebhookSender(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task SendAsync(OutboxEntry entry, WebhookDestination destination)
    {
        var client = _httpClientFactory.CreateClient("WebhookSender");
        var request = JsonContent.Create(entry.Payload);
        request.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

        var response = await client.PostAsync(destination.Url, request);
        response.EnsureSuccessStatusCode();
    }
}
