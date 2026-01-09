using MediatR;

namespace AGDataRewards.Application.Redemptions.Queries.GetRedemptionById;

public record GetRedemptionByIdQuery(Guid RedemptionId) : IRequest<RedemptionDto?>;
