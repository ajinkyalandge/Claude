using AGDataRewards.Application.Common.Models;
using MediatR;

namespace AGDataRewards.Application.Events.Commands.UpdateEvent;

public record UpdateEventCommand : IRequest<Result>
{
    public Guid EventId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public DateTime EventDate { get; init; }
    public int DefaultPoints { get; init; }
}
