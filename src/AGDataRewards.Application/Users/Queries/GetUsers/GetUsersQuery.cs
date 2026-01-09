using AGDataRewards.Application.Common.Models;
using MediatR;

namespace AGDataRewards.Application.Users.Queries.GetUsers;

public record GetUsersQuery : IRequest<PaginatedList<UserDto>>
{
    public string? SearchTerm { get; init; }
    public bool? IsActive { get; init; }
    public bool? IsAdmin { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}
