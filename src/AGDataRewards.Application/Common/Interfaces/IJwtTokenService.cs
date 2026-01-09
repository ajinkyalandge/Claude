namespace AGDataRewards.Application.Common.Interfaces;

public interface IJwtTokenService
{
    string GenerateAccessToken(Guid userId, string email, bool isAdmin);
    string GenerateRefreshToken();
    (Guid UserId, string Email)? ValidateAccessToken(string token);
}
