namespace AGDataRewards.Application.Events.Queries;

public record EventDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public DateTime EventDate { get; init; }
    public int DefaultPoints { get; init; }
    public bool IsActive { get; init; }
    public DateTime CreatedAt { get; init; }
}
