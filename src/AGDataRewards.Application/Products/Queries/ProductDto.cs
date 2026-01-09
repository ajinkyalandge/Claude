namespace AGDataRewards.Application.Products.Queries;

public record ProductDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public int PointsRequired { get; init; }
    public int StockQuantity { get; init; }
    public string ImageUrl { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public bool IsActive { get; init; }
    public bool IsInStock { get; init; }
    public DateTime CreatedAt { get; init; }
}
