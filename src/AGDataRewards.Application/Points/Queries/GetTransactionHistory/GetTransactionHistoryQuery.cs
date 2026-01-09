using AGDataRewards.Application.Common.Models;
using AGDataRewards.Domain.Enums;
using MediatR;

namespace AGDataRewards.Application.Points.Queries.GetTransactionHistory;

public record GetTransactionHistoryQuery : IRequest<PaginatedList<TransactionDto>>
{
    public Guid? UserId { get; init; }
    public TransactionType? Type { get; init; }
    public DateTime? FromDate { get; init; }
    public DateTime? ToDate { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}
