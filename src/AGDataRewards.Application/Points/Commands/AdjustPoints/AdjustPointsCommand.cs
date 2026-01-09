using AGDataRewards.Application.Common.Models;
using MediatR;

namespace AGDataRewards.Application.Points.Commands.AdjustPoints;

public record AdjustPointsCommand : IRequest<Result<Guid>>
{
    public Guid UserId { get; init; }
    public int Points { get; init; }
    public string Reason { get; init; } = string.Empty;
}
