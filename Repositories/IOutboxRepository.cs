using ReliableWebhookSender.Models;

namespace ReliableWebhookSender.Repositories;

public interface IOutboxRepository
{
    Task AddAsync(OutboxEntry entry);
    Task<IReadOnlyCollection<OutboxEntry>> GetAllAsync();
    Task<IReadOnlyCollection<OutboxEntry>> GetPendingAsync(int limit);
    Task UpdateAsync(OutboxEntry entry);
}
