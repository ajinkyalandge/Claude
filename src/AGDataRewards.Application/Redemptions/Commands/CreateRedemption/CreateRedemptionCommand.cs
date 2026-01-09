using AGDataRewards.Application.Common.Models;
using MediatR;

namespace AGDataRewards.Application.Redemptions.Commands.CreateRedemption;

public record CreateRedemptionCommand : IRequest<Result<Guid>>
{
    public Guid ProductId { get; init; }
    public string? DeliveryAddress { get; init; }
}
