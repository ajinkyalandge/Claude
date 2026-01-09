using AGDataRewards.Application.Common.Interfaces;
using AGDataRewards.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AGDataRewards.Application.Points.Queries.GetTransactionHistory;

public class GetTransactionHistoryQueryHandler : IRequestHandler<GetTransactionHistoryQuery, PaginatedList<TransactionDto>>
{
    private readonly IApplicationDbContext _context;

    public GetTransactionHistoryQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PaginatedList<TransactionDto>> Handle(GetTransactionHistoryQuery request, CancellationToken cancellationToken)
    {
        var query = _context.PointTransactions
            .AsNoTracking()
            .Include(pt => pt.User)
            .Include(pt => pt.Event)
            .Include(pt => pt.Redemption)
                .ThenInclude(r => r!.Product)
            .AsQueryable();

        if (request.UserId.HasValue)
        {
            query = query.Where(pt => pt.UserId == request.UserId.Value);
        }

        if (request.Type.HasValue)
        {
            query = query.Where(pt => pt.Type == request.Type.Value);
        }

        if (request.FromDate.HasValue)
        {
            query = query.Where(pt => pt.CreatedAt >= request.FromDate.Value);
        }

        if (request.ToDate.HasValue)
        {
            query = query.Where(pt => pt.CreatedAt <= request.ToDate.Value);
        }

        var projectedQuery = query
            .OrderByDescending(pt => pt.CreatedAt)
            .Select(pt => new TransactionDto
            {
                Id = pt.Id,
                UserId = pt.UserId,
                UserName = pt.User.FirstName + " " + pt.User.LastName,
                UserEmail = pt.User.Email,
                Points = pt.Points,
                Type = pt.Type,
                Reason = pt.Reason,
                BalanceAfter = pt.BalanceAfter,
                EventId = pt.EventId,
                EventName = pt.Event != null ? pt.Event.Name : null,
                RedemptionId = pt.RedemptionId,
                ProductName = pt.Redemption != null ? pt.Redemption.Product.Name : null,
                CreatedAt = pt.CreatedAt
            });

        return await PaginatedList<TransactionDto>.CreateAsync(
            projectedQuery,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
