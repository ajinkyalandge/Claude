using AGDataRewards.Application.Common.Models;
using MediatR;

namespace AGDataRewards.Application.Events.Commands.CreateEvent;

public record CreateEventCommand : IRequest<Result<Guid>>
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public DateTime EventDate { get; init; }
    public int DefaultPoints { get; init; }
}
