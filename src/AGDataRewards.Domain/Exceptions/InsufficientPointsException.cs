namespace AGDataRewards.Domain.Exceptions;

public class InsufficientPointsException : DomainException
{
    public int CurrentBalance { get; }
    public int RequiredPoints { get; }

    public InsufficientPointsException(int currentBalance, int requiredPoints)
        : base($"Insufficient points. Current balance: {currentBalance}, Required: {requiredPoints}")
    {
        CurrentBalance = currentBalance;
        RequiredPoints = requiredPoints;
    }
}
