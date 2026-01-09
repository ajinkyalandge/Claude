using AGDataRewards.Application.Common.Exceptions;
using AGDataRewards.Application.Common.Interfaces;
using AGDataRewards.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AGDataRewards.Application.Events.Commands.UpdateEvent;

public class UpdateEventCommandHandler : IRequestHandler<UpdateEventCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public UpdateEventCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<Result> Handle(UpdateEventCommand request, CancellationToken cancellationToken)
    {
        var @event = await _context.Events
            .FirstOrDefaultAsync(e => e.Id == request.EventId, cancellationToken);

        if (@event == null)
        {
            throw new NotFoundException("Event", request.EventId);
        }

        var updatedBy = _currentUser.Email ?? "system";

        @event.Update(
            request.Name,
            request.Description,
            request.EventDate,
            request.DefaultPoints,
            updatedBy);

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
