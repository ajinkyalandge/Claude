namespace AGDataRewards.Application.Common.Interfaces;

public interface IEmailService
{
    Task SendRedemptionConfirmationAsync(
        string toEmail,
        string productName,
        int pointsSpent,
        CancellationToken cancellationToken = default);

    Task SendRedemptionApprovedAsync(
        string toEmail,
        string productName,
        CancellationToken cancellationToken = default);

    Task SendRedemptionDeliveredAsync(
        string toEmail,
        string productName,
        string? trackingNumber,
        CancellationToken cancellationToken = default);

    Task SendPointsEarnedAsync(
        string toEmail,
        int points,
        string eventName,
        int newBalance,
        CancellationToken cancellationToken = default);
}
