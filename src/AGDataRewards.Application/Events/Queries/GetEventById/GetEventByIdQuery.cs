using MediatR;

namespace AGDataRewards.Application.Events.Queries.GetEventById;

public record GetEventByIdQuery(Guid EventId) : IRequest<EventDto?>;
