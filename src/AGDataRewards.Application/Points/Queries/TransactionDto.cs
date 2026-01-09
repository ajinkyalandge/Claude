using AGDataRewards.Domain.Enums;

namespace AGDataRewards.Application.Points.Queries;

public record TransactionDto
{
    public Guid Id { get; init; }
    public Guid UserId { get; init; }
    public string UserName { get; init; } = string.Empty;
    public string UserEmail { get; init; } = string.Empty;
    public int Points { get; init; }
    public TransactionType Type { get; init; }
    public string TypeDisplay => Type.ToString();
    public string Reason { get; init; } = string.Empty;
    public int BalanceAfter { get; init; }
    public Guid? EventId { get; init; }
    public string? EventName { get; init; }
    public Guid? RedemptionId { get; init; }
    public string? ProductName { get; init; }
    public DateTime CreatedAt { get; init; }
}
