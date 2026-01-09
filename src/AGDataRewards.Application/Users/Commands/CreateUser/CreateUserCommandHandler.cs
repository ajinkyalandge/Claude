using AGDataRewards.Application.Common.Interfaces;
using AGDataRewards.Application.Common.Models;
using AGDataRewards.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AGDataRewards.Application.Users.Commands.CreateUser;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public CreateUserCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<Result<Guid>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        // Check for duplicate employee ID
        var existingByEmployeeId = await _context.Users
            .AnyAsync(u => u.EmployeeId == request.EmployeeId, cancellationToken);

        if (existingByEmployeeId)
        {
            return Result<Guid>.Failure($"A user with employee ID '{request.EmployeeId}' already exists");
        }

        // Check for duplicate email
        var existingByEmail = await _context.Users
            .AnyAsync(u => u.Email == request.Email.ToLowerInvariant(), cancellationToken);

        if (existingByEmail)
        {
            return Result<Guid>.Failure($"A user with email '{request.Email}' already exists");
        }

        var createdBy = _currentUser.Email ?? "system";

        var user = User.Create(
            request.EmployeeId,
            request.Email,
            request.FirstName,
            request.LastName,
            request.IsAdmin,
            createdBy);

        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(user.Id);
    }
}
