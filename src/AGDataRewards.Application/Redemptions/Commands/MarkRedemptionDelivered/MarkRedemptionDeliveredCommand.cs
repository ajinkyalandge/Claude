using AGDataRewards.Application.Common.Models;
using MediatR;

namespace AGDataRewards.Application.Redemptions.Commands.MarkRedemptionDelivered;

public record MarkRedemptionDeliveredCommand : IRequest<Result>
{
    public Guid RedemptionId { get; init; }
    public string? TrackingNumber { get; init; }
}
