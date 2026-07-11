using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ReliableWebhookSender.Models;
using ReliableWebhookSender.Repositories;
using ReliableWebhookSender.Services;

namespace ReliableWebhookSender.Background;

public sealed class OutboxProcessorService : BackgroundService
{
    private readonly IOutboxRepository _outboxRepository;
    private readonly IWebhookSender _webhookSender;
    private readonly IWebhookConfigProvider _configProvider;
    private readonly WebhookProcessingOptions _options;
    private readonly ILogger<OutboxProcessorService> _logger;

    public OutboxProcessorService(
        IOutboxRepository outboxRepository,
        IWebhookSender webhookSender,
        IWebhookConfigProvider configProvider,
        IOptions<WebhookProcessingOptions> options,
        ILogger<OutboxProcessorService> logger)
    {
        _outboxRepository = outboxRepository;
        _webhookSender = webhookSender;
        _configProvider = configProvider;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var pending = await _outboxRepository.GetPendingAsync(_options.BatchSize);
                if (!pending.Any())
                {
                    await Task.Delay(TimeSpan.FromSeconds(_options.PollIntervalSeconds), stoppingToken);
                    continue;
                }

                var destinations = (await _configProvider.GetDestinationsAsync())
                    .ToDictionary(d => d.Name, StringComparer.OrdinalIgnoreCase);

                foreach (var entry in pending)
                {
                    if (!destinations.TryGetValue(entry.Destination, out var destination))
                    {
                        entry.Status = OutboxStatus.Failed;
                        entry.LastError = $"Destination '{entry.Destination}' no longer configured.";
                        await _outboxRepository.UpdateAsync(entry);
                        continue;
                    }

                    try
                    {
                        await _webhookSender.SendAsync(entry, destination);
                        entry.Status = OutboxStatus.Sent;
                        entry.LastError = null;
                    }
                    catch (Exception ex)
                    {
                        entry.Attempts++;
                        entry.Status = entry.Attempts >= _options.MaxAttempts ? OutboxStatus.DeadLetter : OutboxStatus.Pending;
                        entry.NextAttemptAt = DateTimeOffset.UtcNow.AddSeconds(
                            Math.Min(_options.InitialRetryDelaySeconds * Math.Pow(2, entry.Attempts - 1), _options.MaxRetryDelaySeconds));
                        entry.LastError = ex.Message;
                        _logger.LogWarning(ex, "Webhook delivery failed for {EntryId}, attempt {Attempt}", entry.Id, entry.Attempts);
                    }

                    await _outboxRepository.UpdateAsync(entry);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while processing outbox");
            }
        }
    }
}
