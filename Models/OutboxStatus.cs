namespace ReliableWebhookSender.Models;

public enum OutboxStatus
{
    Pending,
    InProgress,
    Sent,
    Failed,
    DeadLetter
}
