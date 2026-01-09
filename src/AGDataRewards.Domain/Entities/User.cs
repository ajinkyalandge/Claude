using AGDataRewards.Domain.Common;
using AGDataRewards.Domain.Enums;
using AGDataRewards.Domain.Exceptions;

namespace AGDataRewards.Domain.Entities;

public class User : BaseEntity, IAggregateRoot
{
    public string EmployeeId { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public int PointsBalance { get; private set; }
    public bool IsAdmin { get; private set; }
    public bool IsActive { get; private set; } = true;

    private readonly List<PointTransaction> _pointTransactions = new();
    public IReadOnlyCollection<PointTransaction> PointTransactions => _pointTransactions.AsReadOnly();

    private readonly List<Redemption> _redemptions = new();
    public IReadOnlyCollection<Redemption> Redemptions => _redemptions.AsReadOnly();

    public string FullName => $"{FirstName} {LastName}";

    private User() { } // EF Core

    public static User Create(
        string employeeId,
        string email,
        string firstName,
        string lastName,
        bool isAdmin,
        string createdBy)
    {
        if (string.IsNullOrWhiteSpace(employeeId))
            throw new DomainException("Employee ID is required");
        if (string.IsNullOrWhiteSpace(email))
            throw new DomainException("Email is required");
        if (string.IsNullOrWhiteSpace(firstName))
            throw new DomainException("First name is required");
        if (string.IsNullOrWhiteSpace(lastName))
            throw new DomainException("Last name is required");

        return new User
        {
            EmployeeId = employeeId.Trim(),
            Email = email.Trim().ToLowerInvariant(),
            FirstName = firstName.Trim(),
            LastName = lastName.Trim(),
            IsAdmin = isAdmin,
            PointsBalance = 0,
            CreatedBy = createdBy
        };
    }

    public PointTransaction AddPoints(int points, Event @event, string reason, string createdBy)
    {
        if (points <= 0)
            throw new DomainException("Points must be a positive integer");
        if (@event == null)
            throw new DomainException("Event is required for earning points");
        if (!IsActive)
            throw new DomainException("Cannot add points to an inactive user");

        PointsBalance += points;

        var transaction = PointTransaction.CreateEarned(
            this,
            @event,
            points,
            reason,
            PointsBalance,
            createdBy);

        _pointTransactions.Add(transaction);
        return transaction;
    }

    public PointTransaction AdjustPoints(int points, string reason, string createdBy)
    {
        if (points == 0)
            throw new DomainException("Adjustment points cannot be zero");
        if (!IsActive)
            throw new DomainException("Cannot adjust points for an inactive user");

        var newBalance = PointsBalance + points;
        if (newBalance < 0)
            throw new InsufficientPointsException(PointsBalance, Math.Abs(points));

        PointsBalance = newBalance;

        var transaction = PointTransaction.CreateAdjustment(
            this,
            points,
            reason,
            PointsBalance,
            createdBy);

        _pointTransactions.Add(transaction);
        return transaction;
    }

    internal PointTransaction DeductPointsForRedemption(Redemption redemption, string createdBy)
    {
        if (redemption.PointsSpent > PointsBalance)
            throw new InsufficientPointsException(PointsBalance, redemption.PointsSpent);

        PointsBalance -= redemption.PointsSpent;

        var transaction = PointTransaction.CreateRedeemed(
            this,
            redemption,
            redemption.PointsSpent,
            $"Redeemed for {redemption.Product.Name}",
            PointsBalance,
            createdBy);

        _pointTransactions.Add(transaction);
        return transaction;
    }

    public bool CanRedeem(int requiredPoints)
    {
        return IsActive && PointsBalance >= requiredPoints;
    }

    public void UpdateProfile(string firstName, string lastName, string updatedBy)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new DomainException("First name is required");
        if (string.IsNullOrWhiteSpace(lastName))
            throw new DomainException("Last name is required");

        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        SetUpdated(updatedBy);
    }

    public void SetAdminStatus(bool isAdmin, string updatedBy)
    {
        IsAdmin = isAdmin;
        SetUpdated(updatedBy);
    }

    public void Deactivate(string updatedBy)
    {
        if (!IsActive)
            throw new DomainException("User is already inactive");

        IsActive = false;
        SetUpdated(updatedBy);
    }

    public void Activate(string updatedBy)
    {
        if (IsActive)
            throw new DomainException("User is already active");

        IsActive = true;
        SetUpdated(updatedBy);
    }
}
