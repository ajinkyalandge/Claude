using AGDataRewards.Application.Common.Interfaces;
using AGDataRewards.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AGDataRewards.Application.Products.Queries.GetProducts;

public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, PaginatedList<ProductDto>>
{
    private readonly IApplicationDbContext _context;

    public GetProductsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PaginatedList<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Products.AsNoTracking();

        if (request.OnlyActive)
        {
            query = query.Where(p => p.IsActive);
        }

        if (request.OnlyInStock)
        {
            query = query.Where(p => p.StockQuantity > 0);
        }

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var searchTerm = request.SearchTerm.ToLower();
            query = query.Where(p =>
                p.Name.ToLower().Contains(searchTerm) ||
                p.Description.ToLower().Contains(searchTerm));
        }

        if (!string.IsNullOrWhiteSpace(request.Category))
        {
            query = query.Where(p => p.Category == request.Category);
        }

        if (request.MaxPoints.HasValue)
        {
            query = query.Where(p => p.PointsRequired <= request.MaxPoints.Value);
        }

        var projectedQuery = query
            .OrderBy(p => p.PointsRequired)
            .ThenBy(p => p.Name)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                PointsRequired = p.PointsRequired,
                StockQuantity = p.StockQuantity,
                ImageUrl = p.ImageUrl,
                Category = p.Category,
                IsActive = p.IsActive,
                IsInStock = p.StockQuantity > 0,
                CreatedAt = p.CreatedAt
            });

        return await PaginatedList<ProductDto>.CreateAsync(
            projectedQuery,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
