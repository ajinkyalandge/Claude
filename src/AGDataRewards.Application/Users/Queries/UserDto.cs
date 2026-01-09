namespace AGDataRewards.Application.Users.Queries;

public record UserDto
{
    public Guid Id { get; init; }
    public string EmployeeId { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public int PointsBalance { get; init; }
    public bool IsAdmin { get; init; }
    public bool IsActive { get; init; }
    public DateTime CreatedAt { get; init; }
}
