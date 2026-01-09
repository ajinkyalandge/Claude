using AGDataRewards.Application.Common.Models;
using MediatR;

namespace AGDataRewards.Application.Products.Queries.GetProducts;

public record GetProductsQuery : IRequest<PaginatedList<ProductDto>>
{
    public string? SearchTerm { get; init; }
    public string? Category { get; init; }
    public int? MaxPoints { get; init; }
    public bool OnlyInStock { get; init; } = true;
    public bool OnlyActive { get; init; } = true;
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}
