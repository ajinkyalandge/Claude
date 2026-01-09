using AGDataRewards.Application.Common.Interfaces;
using AGDataRewards.Application.Common.Models;
using AGDataRewards.Domain.Entities;
using MediatR;

namespace AGDataRewards.Application.Events.Commands.CreateEvent;

public class CreateEventCommandHandler : IRequestHandler<CreateEventCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public CreateEventCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<Result<Guid>> Handle(CreateEventCommand request, CancellationToken cancellationToken)
    {
        var createdBy = _currentUser.Email ?? "system";

        var @event = Event.Create(
            request.Name,
            request.Description,
            request.EventDate,
            request.DefaultPoints,
            createdBy);

        _context.Events.Add(@event);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(@event.Id);
    }
}
