using ReliableWebhookSender.Models;

namespace ReliableWebhookSender.Repositories;

public sealed class InMemoryOutboxRepository : IOutboxRepository
{
    private readonly Dictionary<Guid, OutboxEntry> _entries = new();
    private readonly object _lock = new();

    public Task AddAsync(OutboxEntry entry)
    {
        lock (_lock)
        {
            _entries[entry.Id] = entry;
        }

        return Task.CompletedTask;
    }

    public Task<IReadOnlyCollection<OutboxEntry>> GetAllAsync()
    {
        lock (_lock)
        {
            return Task.FromResult((IReadOnlyCollection<OutboxEntry>)_entries.Values.ToList());
        }
    }

    public Task<IReadOnlyCollection<OutboxEntry>> GetPendingAsync(int limit)
    {
        lock (_lock)
        {
            var now = DateTimeOffset.UtcNow;
            var pending = _entries.Values
                .Where(entry => entry.Status == OutboxStatus.Pending && entry.NextAttemptAt <= now)
                .OrderBy(entry => entry.CreatedAt)
                .Take(limit)
                .ToList();

            foreach (var entry in pending)
            {
                entry.Status = OutboxStatus.InProgress;
            }

            return Task.FromResult((IReadOnlyCollection<OutboxEntry>)pending);
        }
    }

    public Task UpdateAsync(OutboxEntry entry)
    {
        lock (_lock)
        {
            _entries[entry.Id] = entry;
        }

        return Task.CompletedTask;
    }
}
