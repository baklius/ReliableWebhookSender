using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Polly;
using ReliableWebhookSender.Background;
using ReliableWebhookSender.Models;
using ReliableWebhookSender.Repositories;
using ReliableWebhookSender.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient("WebhookSender")
    .SetHandlerLifetime(TimeSpan.FromMinutes(5))
    .ConfigureHttpClient(client => client.Timeout = TimeSpan.FromSeconds(15))
    .AddPolicyHandler(GetRetryPolicy());

builder.Services.Configure<WebhookProcessingOptions>(builder.Configuration.GetSection("WebhookProcessing"));

builder.Services.AddSingleton<IOutboxRepository, InMemoryOutboxRepository>();
builder.Services.AddSingleton<IWebhookConfigProvider, JsonWebhookConfigProvider>();
builder.Services.AddSingleton<IWebhookSender, ResilientWebhookSender>();
builder.Services.AddHostedService<OutboxProcessorService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapPost("/webhooks", async (
    CreateWebhookRequest request,
    IWebhookConfigProvider configProvider,
    IOutboxRepository outboxRepository,
    ILogger<Program> logger) =>
{
    if (string.IsNullOrWhiteSpace(request.Destination))
    {
        return Results.BadRequest(new { error = "Destination is required." });
    }

    var destination = await configProvider.GetDestinationAsync(request.Destination);
    if (destination is null)
    {
        return Results.BadRequest(new { error = $"Destination '{request.Destination}' is not configured." });
    }

    var entry = new OutboxEntry(
        Guid.NewGuid(),
        request.Destination,
        request.Payload,
        OutboxStatus.Pending,
        attempts: 0,
        createdAt: DateTimeOffset.UtcNow,
        nextAttemptAt: DateTimeOffset.UtcNow,
        lastError: null);

    await outboxRepository.AddAsync(entry);
    logger.LogInformation("Webhook request queued {EntryId} for destination {Destination}", entry.Id, entry.Destination);
    return Results.Accepted($"/outbox/{entry.Id}", entry);
});

app.MapGet("/webhooks/config", async (IWebhookConfigProvider configProvider) =>
{
    var destinations = await configProvider.GetDestinationsAsync();
    return Results.Ok(destinations);
});

app.MapGet("/outbox", async (IOutboxRepository outboxRepository) =>
{
    var items = await outboxRepository.GetAllAsync();
    return Results.Ok(items);
});

app.MapGet("/outbox/{id}", async (Guid id, IOutboxRepository outboxRepository) =>
{
    var items = await outboxRepository.GetAllAsync();
    var item = items.FirstOrDefault(e => e.Id == id);
    return item is not null ? Results.Ok(item) : Results.NotFound();
});

app.Run();

static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
{
    return Policy<HttpResponseMessage>
        .Handle<HttpRequestException>()
        .OrResult(response => !response.IsSuccessStatusCode)
        .WaitAndRetryAsync(
            retryCount: 3,
            sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
            onRetry: (outcome, timespan, retryAttempt, context) =>
            {
                var status = outcome.Result?.StatusCode.ToString() ?? outcome.Exception?.Message;
                Console.WriteLine($"Webhook send retry {retryAttempt} after {timespan}: {status}");
            });
}
