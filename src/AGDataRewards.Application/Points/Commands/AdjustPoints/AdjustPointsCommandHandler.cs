using AGDataRewards.Application.Common.Interfaces;
using AGDataRewards.Application.Common.Models;
using AGDataRewards.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AGDataRewards.Application.Points.Commands.AdjustPoints;

public class AdjustPointsCommandHandler : IRequestHandler<AdjustPointsCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public AdjustPointsCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<Result<Guid>> Handle(AdjustPointsCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

        if (user == null)
        {
            return Result<Guid>.Failure("User not found");
        }

        if (!user.IsActive)
        {
            return Result<Guid>.Failure("Cannot adjust points for an inactive user");
        }

        var createdBy = _currentUser.Email ?? "system";

        try
        {
            var transaction = user.AdjustPoints(request.Points, request.Reason, createdBy);
            await _context.SaveChangesAsync(cancellationToken);
            return Result<Guid>.Success(transaction.Id);
        }
        catch (InsufficientPointsException ex)
        {
            return Result<Guid>.Failure(ex.Message);
        }
    }
}
