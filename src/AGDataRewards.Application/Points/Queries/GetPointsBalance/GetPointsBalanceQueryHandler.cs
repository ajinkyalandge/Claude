using AGDataRewards.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AGDataRewards.Application.Points.Queries.GetPointsBalance;

public class GetPointsBalanceQueryHandler : IRequestHandler<GetPointsBalanceQuery, int?>
{
    private readonly IApplicationDbContext _context;

    public GetPointsBalanceQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int?> Handle(GetPointsBalanceQuery request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .AsNoTracking()
            .Where(u => u.Id == request.UserId)
            .Select(u => new { u.PointsBalance })
            .FirstOrDefaultAsync(cancellationToken);

        return user?.PointsBalance;
    }
}
