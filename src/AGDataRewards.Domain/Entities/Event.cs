using AGDataRewards.Domain.Common;
using AGDataRewards.Domain.Exceptions;

namespace AGDataRewards.Domain.Entities;

public class Event : BaseEntity, IAggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public DateTime EventDate { get; private set; }
    public int DefaultPoints { get; private set; }
    public bool IsActive { get; private set; } = true;

    private readonly List<PointTransaction> _pointTransactions = new();
    public IReadOnlyCollection<PointTransaction> PointTransactions => _pointTransactions.AsReadOnly();

    private Event() { } // EF Core

    public static Event Create(
        string name,
        string description,
        DateTime eventDate,
        int defaultPoints,
        string createdBy)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Event name is required");
        if (defaultPoints <= 0)
            throw new DomainException("Default points must be a positive integer");

        return new Event
        {
            Name = name.Trim(),
            Description = description?.Trim() ?? string.Empty,
            EventDate = eventDate,
            DefaultPoints = defaultPoints,
            CreatedBy = createdBy
        };
    }

    public void Update(string name, string description, DateTime eventDate, int defaultPoints, string updatedBy)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Event name is required");
        if (defaultPoints <= 0)
            throw new DomainException("Default points must be a positive integer");

        Name = name.Trim();
        Description = description?.Trim() ?? string.Empty;
        EventDate = eventDate;
        DefaultPoints = defaultPoints;
        SetUpdated(updatedBy);
    }

    public void Deactivate(string updatedBy)
    {
        if (!IsActive)
            throw new DomainException("Event is already inactive");

        IsActive = false;
        SetUpdated(updatedBy);
    }

    public void Activate(string updatedBy)
    {
        if (IsActive)
            throw new DomainException("Event is already active");

        IsActive = true;
        SetUpdated(updatedBy);
    }
}
