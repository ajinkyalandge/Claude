using AGDataRewards.Application.Common.Interfaces;
using AGDataRewards.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AGDataRewards.Application.Redemptions.Queries.GetRedemptions;

public class GetRedemptionsQueryHandler : IRequestHandler<GetRedemptionsQuery, PaginatedList<RedemptionDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetRedemptionsQueryHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<PaginatedList<RedemptionDto>> Handle(GetRedemptionsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Redemptions
            .AsNoTracking()
            .Include(r => r.User)
            .Include(r => r.Product)
            .AsQueryable();

        // If not admin, only show own redemptions
        if (!_currentUser.IsAdmin)
        {
            query = query.Where(r => r.UserId == _currentUser.UserId);
        }
        else if (request.UserId.HasValue)
        {
            query = query.Where(r => r.UserId == request.UserId.Value);
        }

        if (request.Status.HasValue)
        {
            query = query.Where(r => r.Status == request.Status.Value);
        }

        if (request.FromDate.HasValue)
        {
            query = query.Where(r => r.CreatedAt >= request.FromDate.Value);
        }

        if (request.ToDate.HasValue)
        {
            query = query.Where(r => r.CreatedAt <= request.ToDate.Value);
        }

        var projectedQuery = query
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new RedemptionDto
            {
                Id = r.Id,
                UserId = r.UserId,
                UserName = r.User.FirstName + " " + r.User.LastName,
                UserEmail = r.User.Email,
                ProductId = r.ProductId,
                ProductName = r.Product.Name,
                PointsSpent = r.PointsSpent,
                Status = r.Status,
                DeliveryAddress = r.DeliveryAddress,
                TrackingNumber = r.TrackingNumber,
                CreatedAt = r.CreatedAt,
                ApprovedAt = r.ApprovedAt,
                ApprovedBy = r.ApprovedBy,
                DeliveredAt = r.DeliveredAt
            });

        return await PaginatedList<RedemptionDto>.CreateAsync(
            projectedQuery,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
