using AGDataRewards.Application.Common.Exceptions;
using AGDataRewards.Application.Common.Interfaces;
using AGDataRewards.Application.Common.Models;
using AGDataRewards.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AGDataRewards.Application.Redemptions.Commands.CancelRedemption;

public class CancelRedemptionCommandHandler : IRequestHandler<CancelRedemptionCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public CancelRedemptionCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<Result> Handle(CancelRedemptionCommand request, CancellationToken cancellationToken)
    {
        var redemption = await _context.Redemptions
            .Include(r => r.User)
            .Include(r => r.Product)
            .FirstOrDefaultAsync(r => r.Id == request.RedemptionId, cancellationToken);

        if (redemption == null)
        {
            throw new NotFoundException("Redemption", request.RedemptionId);
        }

        // Check if current user is owner or admin
        if (!_currentUser.IsAdmin && redemption.UserId != _currentUser.UserId)
        {
            throw new ForbiddenAccessException("You can only cancel your own redemptions");
        }

        try
        {
            var updatedBy = _currentUser.Email ?? "system";
            redemption.Cancel(updatedBy);

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(ex.Message);
        }
    }
}
