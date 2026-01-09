using AGDataRewards.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AGDataRewards.Application.Events.Queries.GetEventById;

public class GetEventByIdQueryHandler : IRequestHandler<GetEventByIdQuery, EventDto?>
{
    private readonly IApplicationDbContext _context;

    public GetEventByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<EventDto?> Handle(GetEventByIdQuery request, CancellationToken cancellationToken)
    {
        return await _context.Events
            .AsNoTracking()
            .Where(e => e.Id == request.EventId)
            .Select(e => new EventDto
            {
                Id = e.Id,
                Name = e.Name,
                Description = e.Description,
                EventDate = e.EventDate,
                DefaultPoints = e.DefaultPoints,
                IsActive = e.IsActive,
                CreatedAt = e.CreatedAt
            })
            .FirstOrDefaultAsync(cancellationToken);
    }
}
