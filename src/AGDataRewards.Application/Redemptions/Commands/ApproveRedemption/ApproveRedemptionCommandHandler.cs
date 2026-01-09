using AGDataRewards.Application.Common.Exceptions;
using AGDataRewards.Application.Common.Interfaces;
using AGDataRewards.Application.Common.Models;
using AGDataRewards.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AGDataRewards.Application.Redemptions.Commands.ApproveRedemption;

public class ApproveRedemptionCommandHandler : IRequestHandler<ApproveRedemptionCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IEmailService _emailService;

    public ApproveRedemptionCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        IEmailService emailService)
    {
        _context = context;
        _currentUser = currentUser;
        _emailService = emailService;
    }

    public async Task<Result> Handle(ApproveRedemptionCommand request, CancellationToken cancellationToken)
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
            var approvedBy = _currentUser.Email ?? "system";
            redemption.Approve(approvedBy);

            await _context.SaveChangesAsync(cancellationToken);

            // Send email notification
            await _emailService.SendRedemptionApprovedAsync(
                redemption.User.Email,
                redemption.Product.Name,
                cancellationToken);

            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(ex.Message);
        }
    }
}
