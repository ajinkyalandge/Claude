using AGDataRewards.Application.Common.Exceptions;
using AGDataRewards.Application.Common.Interfaces;
using AGDataRewards.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AGDataRewards.Application.Users.Commands.UpdateUserProfile;

public class UpdateUserProfileCommandHandler : IRequestHandler<UpdateUserProfileCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public UpdateUserProfileCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<Result> Handle(UpdateUserProfileCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

        if (user == null)
        {
            throw new NotFoundException("User", request.UserId);
        }

        var updatedBy = _currentUser.Email ?? "system";

        user.UpdateProfile(request.FirstName, request.LastName, updatedBy);

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
