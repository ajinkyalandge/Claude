using AGDataRewards.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AGDataRewards.Application.Redemptions.Queries.GetRedemptionById;

public class GetRedemptionByIdQueryHandler : IRequestHandler<GetRedemptionByIdQuery, RedemptionDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetRedemptionByIdQueryHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<RedemptionDto?> Handle(GetRedemptionByIdQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Redemptions
            .AsNoTracking()
            .Include(r => r.User)
            .Include(r => r.Product)
            .Where(r => r.Id == request.RedemptionId);

        // If not admin, only allow viewing own redemptions
        if (!_currentUser.IsAdmin)
        {
            query = query.Where(r => r.UserId == _currentUser.UserId);
        }

        return await query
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
            })
            .FirstOrDefaultAsync(cancellationToken);
    }
}
