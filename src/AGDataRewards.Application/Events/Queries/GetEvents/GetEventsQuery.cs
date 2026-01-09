using AGDataRewards.Application.Common.Models;
using MediatR;

namespace AGDataRewards.Application.Events.Queries.GetEvents;

public record GetEventsQuery : IRequest<PaginatedList<EventDto>>
{
    public string? SearchTerm { get; init; }
    public bool? IsActive { get; init; }
    public DateTime? FromDate { get; init; }
    public DateTime? ToDate { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}
