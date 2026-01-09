using AGDataRewards.Domain.Common;
using AGDataRewards.Domain.Enums;

namespace AGDataRewards.Domain.Entities;

public class PointTransaction : BaseEntity
{
    public Guid UserId { get; private set; }
    public User User { get; private set; } = null!;

    public Guid? EventId { get; private set; }
    public Event? Event { get; private set; }

    public Guid? RedemptionId { get; private set; }
    public Redemption? Redemption { get; private set; }

    public int Points { get; private set; }
    public TransactionType Type { get; private set; }
    public string Reason { get; private set; } = string.Empty;
    public int BalanceAfter { get; private set; }

    private PointTransaction() { } // EF Core

    internal static PointTransaction CreateEarned(
        User user,
        Event @event,
        int points,
        string reason,
        int balanceAfter,
        string createdBy)
    {
        return new PointTransaction
        {
            UserId = user.Id,
            User = user,
            EventId = @event.Id,
            Event = @event,
            Points = points,
            Type = TransactionType.Earned,
            Reason = reason,
            BalanceAfter = balanceAfter,
            CreatedBy = createdBy
        };
    }

    internal static PointTransaction CreateRedeemed(
        User user,
        Redemption redemption,
        int points,
        string reason,
        int balanceAfter,
        string createdBy)
    {
        return new PointTransaction
        {
            UserId = user.Id,
            User = user,
            RedemptionId = redemption.Id,
            Redemption = redemption,
            Points = -points, // Negative for redemptions
            Type = TransactionType.Redeemed,
            Reason = reason,
            BalanceAfter = balanceAfter,
            CreatedBy = createdBy
        };
    }

    internal static PointTransaction CreateAdjustment(
        User user,
        int points,
        string reason,
        int balanceAfter,
        string createdBy)
    {
        return new PointTransaction
        {
            UserId = user.Id,
            User = user,
            Points = points,
            Type = TransactionType.Adjustment,
            Reason = reason,
            BalanceAfter = balanceAfter,
            CreatedBy = createdBy
        };
    }
}
