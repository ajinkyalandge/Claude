using AGDataRewards.Application.Common.Models;
using MediatR;

namespace AGDataRewards.Application.Redemptions.Commands.ApproveRedemption;

public record ApproveRedemptionCommand(Guid RedemptionId) : IRequest<Result>;
