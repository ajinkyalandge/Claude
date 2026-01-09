using AGDataRewards.Domain.Common;
using AGDataRewards.Domain.Enums;
using AGDataRewards.Domain.Exceptions;

namespace AGDataRewards.Domain.Entities;

public class Redemption : BaseEntity, IAggregateRoot
{
    public Guid UserId { get; private set; }
    public User User { get; private set; } = null!;

    public Guid ProductId { get; private set; }
    public Product Product { get; private set; } = null!;

    public int PointsSpent { get; private set; }
    public RedemptionStatus Status { get; private set; }
    public string? DeliveryAddress { get; private set; }
    public string? TrackingNumber { get; private set; }
    public DateTime? ApprovedAt { get; private set; }
    public DateTime? DeliveredAt { get; private set; }
    public string? ApprovedBy { get; private set; }

    public PointTransaction? PointTransaction { get; private set; }

    private Redemption() { } // EF Core

    public static Redemption Create(
        User user,
        Product product,
        string? deliveryAddress,
        string createdBy)
    {
        if (user == null)
            throw new DomainException("User is required");
        if (product == null)
            throw new DomainException("Product is required");
        if (!user.IsActive)
            throw new DomainException("Cannot create redemption for inactive user");
        if (!product.IsActive)
            throw new DomainException("Cannot redeem inactive product");
        if (!product.IsInStock())
            throw new DomainException("Product is out of stock");
        if (!user.CanRedeem(product.PointsRequired))
            throw new InsufficientPointsException(user.PointsBalance, product.PointsRequired);

        var redemption = new Redemption
        {
            UserId = user.Id,
            User = user,
            ProductId = product.Id,
            Product = product,
            PointsSpent = product.PointsRequired,
            Status = RedemptionStatus.Pending,
            DeliveryAddress = deliveryAddress?.Trim(),
            CreatedBy = createdBy
        };

        // Deduct points and decrement stock
        product.DecrementStock();
        var transaction = user.DeductPointsForRedemption(redemption, createdBy);
        redemption.PointTransaction = transaction;

        return redemption;
    }

    public bool CanTransitionTo(RedemptionStatus newStatus)
    {
        return (Status, newStatus) switch
        {
            (RedemptionStatus.Pending, RedemptionStatus.Approved) => true,
            (RedemptionStatus.Pending, RedemptionStatus.Cancelled) => true,
            (RedemptionStatus.Approved, RedemptionStatus.Delivered) => true,
            (RedemptionStatus.Approved, RedemptionStatus.Cancelled) => true,
            _ => false
        };
    }

    public void Approve(string approvedBy)
    {
        if (!CanTransitionTo(RedemptionStatus.Approved))
            throw new DomainException($"Cannot approve redemption in {Status} status");

        Status = RedemptionStatus.Approved;
        ApprovedAt = DateTime.UtcNow;
        ApprovedBy = approvedBy;
        SetUpdated(approvedBy);
    }

    public void MarkAsDelivered(string? trackingNumber, string updatedBy)
    {
        if (!CanTransitionTo(RedemptionStatus.Delivered))
            throw new DomainException($"Cannot mark redemption as delivered in {Status} status");

        Status = RedemptionStatus.Delivered;
        DeliveredAt = DateTime.UtcNow;
        TrackingNumber = trackingNumber?.Trim();
        SetUpdated(updatedBy);
    }

    public void Cancel(string updatedBy)
    {
        if (!CanTransitionTo(RedemptionStatus.Cancelled))
            throw new DomainException($"Cannot cancel redemption in {Status} status");

        // Refund points to user
        User.AdjustPoints(PointsSpent, $"Refund for cancelled redemption of {Product.Name}", updatedBy);

        // Restore stock
        Product.AddStock(1, updatedBy);

        Status = RedemptionStatus.Cancelled;
        SetUpdated(updatedBy);
    }

    public void UpdateDeliveryAddress(string deliveryAddress, string updatedBy)
    {
        if (Status != RedemptionStatus.Pending)
            throw new DomainException("Can only update delivery address for pending redemptions");

        DeliveryAddress = deliveryAddress?.Trim();
        SetUpdated(updatedBy);
    }
}
