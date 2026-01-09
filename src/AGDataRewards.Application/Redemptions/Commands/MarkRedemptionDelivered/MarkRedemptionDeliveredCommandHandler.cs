using AGDataRewards.Application.Common.Exceptions;
using AGDataRewards.Application.Common.Interfaces;
using AGDataRewards.Application.Common.Models;
using AGDataRewards.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AGDataRewards.Application.Redemptions.Commands.MarkRedemptionDelivered;

public class MarkRedemptionDeliveredCommandHandler : IRequestHandler<MarkRedemptionDeliveredCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IEmailService _emailService;

    public MarkRedemptionDeliveredCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        IEmailService emailService)
    {
        _context = context;
        _currentUser = currentUser;
        _emailService = emailService;
    }

    public async Task<Result> Handle(MarkRedemptionDeliveredCommand request, CancellationToken cancellationToken)
    {
        var redemption = await _context.Redemptions
            .Include(r => r.User)
            .Include(r => r.Product)
            .FirstOrDefaultAsync(r => r.Id == request.RedemptionId, cancellationToken);

        if (redemption == null)
        {
            throw new NotFoundException("Redemption", request.RedemptionId);
        }

        try
        {
            var updatedBy = _currentUser.Email ?? "system";
            redemption.MarkAsDelivered(request.TrackingNumber, updatedBy);

            await _context.SaveChangesAsync(cancellationToken);

            // Send email notification
            await _emailService.SendRedemptionDeliveredAsync(
                redemption.User.Email,
                redemption.Product.Name,
                request.TrackingNumber,
                cancellationToken);

            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(ex.Message);
        }
    }
}
