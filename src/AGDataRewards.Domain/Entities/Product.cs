using AGDataRewards.Domain.Common;
using AGDataRewards.Domain.Exceptions;

namespace AGDataRewards.Domain.Entities;

public class Product : BaseEntity, IAggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public int PointsRequired { get; private set; }
    public int StockQuantity { get; private set; }
    public string ImageUrl { get; private set; } = string.Empty;
    public string Category { get; private set; } = string.Empty;
    public bool IsActive { get; private set; } = true;

    private readonly List<Redemption> _redemptions = new();
    public IReadOnlyCollection<Redemption> Redemptions => _redemptions.AsReadOnly();

    private Product() { } // EF Core

    public static Product Create(
        string name,
        string description,
        int pointsRequired,
        int stockQuantity,
        string category,
        string? imageUrl,
        string createdBy)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Product name is required");
        if (pointsRequired <= 0)
            throw new DomainException("Points required must be a positive integer");
        if (stockQuantity < 0)
            throw new DomainException("Stock quantity cannot be negative");
        if (string.IsNullOrWhiteSpace(category))
            throw new DomainException("Category is required");

        return new Product
        {
            Name = name.Trim(),
            Description = description?.Trim() ?? string.Empty,
            PointsRequired = pointsRequired,
            StockQuantity = stockQuantity,
            Category = category.Trim(),
            ImageUrl = imageUrl?.Trim() ?? string.Empty,
            CreatedBy = createdBy
        };
    }

    public void Update(
        string name,
        string description,
        int pointsRequired,
        string category,
        string? imageUrl,
        string updatedBy)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Product name is required");
        if (pointsRequired <= 0)
            throw new DomainException("Points required must be a positive integer");
        if (string.IsNullOrWhiteSpace(category))
            throw new DomainException("Category is required");

        Name = name.Trim();
        Description = description?.Trim() ?? string.Empty;
        PointsRequired = pointsRequired;
        Category = category.Trim();
        ImageUrl = imageUrl?.Trim() ?? string.Empty;
        SetUpdated(updatedBy);
    }

    public bool IsInStock() => StockQuantity > 0;

    public bool IsAvailable() => IsActive && IsInStock();

    public void AddStock(int quantity, string updatedBy)
    {
        if (quantity <= 0)
            throw new DomainException("Quantity must be a positive integer");

        StockQuantity += quantity;
        SetUpdated(updatedBy);
    }

    public void SetStock(int quantity, string updatedBy)
    {
        if (quantity < 0)
            throw new DomainException("Stock quantity cannot be negative");

        StockQuantity = quantity;
        SetUpdated(updatedBy);
    }

    internal void DecrementStock()
    {
        if (StockQuantity <= 0)
            throw new DomainException("Product is out of stock");

        StockQuantity--;
    }

    public bool HasPendingRedemptions()
    {
        return _redemptions.Any(r =>
            r.Status == Enums.RedemptionStatus.Pending ||
            r.Status == Enums.RedemptionStatus.Approved);
    }

    public void Deactivate(string updatedBy)
    {
        if (!IsActive)
            throw new DomainException("Product is already inactive");
        if (HasPendingRedemptions())
            throw new DomainException("Cannot deactivate product with pending redemptions");

        IsActive = false;
        SetUpdated(updatedBy);
    }

    public void Activate(string updatedBy)
    {
        if (IsActive)
            throw new DomainException("Product is already active");

        IsActive = true;
        SetUpdated(updatedBy);
    }
}
