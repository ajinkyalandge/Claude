using AGDataRewards.Application.Common.Models;
using MediatR;

namespace AGDataRewards.Application.Redemptions.Commands.CancelRedemption;

public record CancelRedemptionCommand(Guid RedemptionId) : IRequest<Result>;
