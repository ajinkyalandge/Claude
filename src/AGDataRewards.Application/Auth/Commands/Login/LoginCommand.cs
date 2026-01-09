using AGDataRewards.Application.Common.Models;
using MediatR;

namespace AGDataRewards.Application.Auth.Commands.Login;

public record LoginCommand : IRequest<Result<LoginResponse>>
{
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
}

public record LoginResponse
{
    public string AccessToken { get; init; } = string.Empty;
    public string RefreshToken { get; init; } = string.Empty;
    public Guid UserId { get; init; }
    public string Email { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public bool IsAdmin { get; init; }
    public int PointsBalance { get; init; }
    public DateTime ExpiresAt { get; init; }
}
