using AGDataRewards.Application.Common.Exceptions;
using AGDataRewards.Application.Common.Interfaces;
using AGDataRewards.Application.Common.Models;
using AGDataRewards.Domain.Entities;
using AGDataRewards.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AGDataRewards.Application.Redemptions.Commands.CreateRedemption;

public class CreateRedemptionCommandHandler : IRequestHandler<CreateRedemptionCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IEmailService _emailService;

    public CreateRedemptionCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        IEmailService emailService)
    {
        _context = context;
        _currentUser = currentUser;
        _emailService = emailService;
    }

    public async Task<Result<Guid>> Handle(CreateRedemptionCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUser.UserId.HasValue)
        {
            return Result<Guid>.Failure("User not authenticated");
        }

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == _currentUser.UserId.Value, cancellationToken);

        if (user == null)
        {
            throw new NotFoundException("User", _currentUser.UserId.Value);
        }

        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == request.ProductId, cancellationToken);

        if (product == null)
        {
            return Result<Guid>.Failure("Product not found");
        }

        try
        {
            var createdBy = _currentUser.Email ?? "system";
            var redemption = Redemption.Create(user, product, request.DeliveryAddress, createdBy);

            _context.Redemptions.Add(redemption);
            await _context.SaveChangesAsync(cancellationToken);

            // Send email notification
            await _emailService.SendRedemptionConfirmationAsync(
                user.Email,
                product.Name,
                redemption.PointsSpent,
                cancellationToken);

            return Result<Guid>.Success(redemption.Id);
        }
        catch (InsufficientPointsException ex)
        {
            return Result<Guid>.Failure(ex.Message);
        }
        catch (DomainException ex)
        {
            return Result<Guid>.Failure(ex.Message);
        }
    }
}
