using AGDataRewards.Application.Common.Models;
using MediatR;

namespace AGDataRewards.Application.Users.Commands.UpdateUserProfile;

public record UpdateUserProfileCommand : IRequest<Result>
{
    public Guid UserId { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
}
