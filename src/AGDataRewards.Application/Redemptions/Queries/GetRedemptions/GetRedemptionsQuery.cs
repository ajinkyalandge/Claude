using AGDataRewards.Application.Common.Models;
using AGDataRewards.Domain.Enums;
using MediatR;

namespace AGDataRewards.Application.Redemptions.Queries.GetRedemptions;

public record GetRedemptionsQuery : IRequest<PaginatedList<RedemptionDto>>
{
    public Guid? UserId { get; init; }
    public RedemptionStatus? Status { get; init; }
    public DateTime? FromDate { get; init; }
    public DateTime? ToDate { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}
