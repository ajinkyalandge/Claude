using AGDataRewards.Application.Common.Exceptions;
using AGDataRewards.Application.Common.Interfaces;
using AGDataRewards.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AGDataRewards.Application.Points.Commands.AllocatePoints;

public class AllocatePointsCommandHandler : IRequestHandler<AllocatePointsCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IEmailService _emailService;

    public AllocatePointsCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        IEmailService emailService)
    {
        _context = context;
        _currentUser = currentUser;
        _emailService = emailService;
    }

    public async Task<Result<Guid>> Handle(AllocatePointsCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

        if (user == null)
        {
            return Result<Guid>.Failure("User not found");
        }

        if (!user.IsActive)
        {
            return Result<Guid>.Failure("Cannot allocate points to an inactive user");
        }

        var @event = await _context.Events
            .FirstOrDefaultAsync(e => e.Id == request.EventId, cancellationToken);

        if (@event == null)
        {
            return Result<Guid>.Failure("Event not found");
        }

        if (!@event.IsActive)
        {
            return Result<Guid>.Failure("Cannot allocate points for an inactive event");
        }

        var createdBy = _currentUser.Email ?? "system";

        var transaction = user.AddPoints(request.Points, @event, request.Reason, createdBy);

        await _context.SaveChangesAsync(cancellationToken);

        // Send email notification
        await _emailService.SendPointsEarnedAsync(
            user.Email,
            request.Points,
            @event.Name,
            user.PointsBalance,
            cancellationToken);

        return Result<Guid>.Success(transaction.Id);
    }
}
