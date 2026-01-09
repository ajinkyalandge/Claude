using AGDataRewards.Application.Common.Models;

namespace AGDataRewards.Application.Common.Interfaces;

public interface IIdentityService
{
    Task<(Result Result, Guid UserId)> CreateUserAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default);

    Task<Result> DeleteUserAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<bool> ValidateCredentialsAsync(string email, string password, CancellationToken cancellationToken = default);

    Task<string?> GetUserEmailAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<bool> IsInRoleAsync(Guid userId, string role, CancellationToken cancellationToken = default);

    Task<Result> AddToRoleAsync(Guid userId, string role, CancellationToken cancellationToken = default);
}
