using AGDataRewards.Application.Common.Models;
using MediatR;

namespace AGDataRewards.Application.Products.Commands.CreateProduct;

public record CreateProductCommand : IRequest<Result<Guid>>
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public int PointsRequired { get; init; }
    public int StockQuantity { get; init; }
    public string Category { get; init; } = string.Empty;
    public string? ImageUrl { get; init; }
}
