using AGDataRewards.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace AGDataRewards.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;

    public EmailService(ILogger<EmailService> logger)
    {
        _logger = logger;
    }

    public Task SendRedemptionConfirmationAsync(
        string toEmail,
        string productName,
        int pointsSpent,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Sending redemption confirmation email to {Email} for product {Product} ({Points} points)",
            toEmail, productName, pointsSpent);

        // TODO: Implement actual email sending via SMTP or SendGrid
        // For now, just log the email

        return Task.CompletedTask;
    }

    public Task SendRedemptionApprovedAsync(
        string toEmail,
        string productName,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Sending redemption approved email to {Email} for product {Product}",
            toEmail, productName);

        // TODO: Implement actual email sending

        return Task.CompletedTask;
    }

    public Task SendRedemptionDeliveredAsync(
        string toEmail,
        string productName,
        string? trackingNumber,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Sending redemption delivered email to {Email} for product {Product} (Tracking: {Tracking})",
            toEmail, productName, trackingNumber ?? "N/A");

        // TODO: Implement actual email sending

        return Task.CompletedTask;
    }

    public Task SendPointsEarnedAsync(
        string toEmail,
        int points,
        string eventName,
        int newBalance,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Sending points earned email to {Email}: {Points} points from {Event}, new balance: {Balance}",
            toEmail, points, eventName, newBalance);

        // TODO: Implement actual email sending

        return Task.CompletedTask;
    }
}
