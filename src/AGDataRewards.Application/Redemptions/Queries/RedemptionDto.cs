using AGDataRewards.Domain.Enums;

namespace AGDataRewards.Application.Redemptions.Queries;

public record RedemptionDto
{
    public Guid Id { get; init; }
    public Guid UserId { get; init; }
    public string UserName { get; init; } = string.Empty;
    public string UserEmail { get; init; } = string.Empty;
    public Guid ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public int PointsSpent { get; init; }
    public RedemptionStatus Status { get; init; }
    public string StatusDisplay => Status.ToString();
    public string? DeliveryAddress { get; init; }
    public string? TrackingNumber { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? ApprovedAt { get; init; }
    public string? ApprovedBy { get; init; }
    public DateTime? DeliveredAt { get; init; }
}
