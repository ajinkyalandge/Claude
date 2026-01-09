using AGDataRewards.Application.Common.Interfaces;
using AGDataRewards.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace AGDataRewards.Application.Auth.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<LoginResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IConfiguration _configuration;

    public LoginCommandHandler(
        IApplicationDbContext context,
        IJwtTokenService jwtTokenService,
        IConfiguration configuration)
    {
        _context = context;
        _jwtTokenService = jwtTokenService;
        _configuration = configuration;
    }

    public async Task<Result<LoginResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        // Find user by email
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email.ToLowerInvariant(), cancellationToken);

        if (user == null)
        {
            return Result<LoginResponse>.Failure("Invalid email or password");
        }

        if (!user.IsActive)
        {
            return Result<LoginResponse>.Failure("User account is deactivated");
        }

        // Note: In a real application, you would validate the password hash here
        // For now, we're using a simple check (password == "Password123!")
        // In production, integrate with ASP.NET Core Identity or a password hashing library
        if (request.Password != "Password123!")
        {
            return Result<LoginResponse>.Failure("Invalid email or password");
        }

        var accessToken = _jwtTokenService.GenerateAccessToken(user.Id, user.Email, user.IsAdmin);
        var refreshToken = _jwtTokenService.GenerateRefreshToken();

        var expirationMinutes = int.Parse(_configuration["Jwt:ExpirationInMinutes"] ?? "60");

        var response = new LoginResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            UserId = user.Id,
            Email = user.Email,
            FullName = user.FullName,
            IsAdmin = user.IsAdmin,
            PointsBalance = user.PointsBalance,
            ExpiresAt = DateTime.UtcNow.AddMinutes(expirationMinutes)
        };

        return Result<LoginResponse>.Success(response);
    }
}
