using MediatR;

namespace AGDataRewards.Application.Points.Queries.GetPointsBalance;

public record GetPointsBalanceQuery(Guid UserId) : IRequest<int?>;
