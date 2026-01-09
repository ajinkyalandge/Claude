using AGDataRewards.Application.Common.Models;
using MediatR;

namespace AGDataRewards.Application.Points.Commands.AllocatePoints;

public record AllocatePointsCommand : IRequest<Result<Guid>>
{
    public Guid UserId { get; init; }
    public Guid EventId { get; init; }
    public int Points { get; init; }
    public string Reason { get; init; } = string.Empty;
}
