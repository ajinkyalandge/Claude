using FluentValidation;

namespace AGDataRewards.Application.Points.Commands.AllocatePoints;

public class AllocatePointsCommandValidator : AbstractValidator<AllocatePointsCommand>
{
    public AllocatePointsCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required");

        RuleFor(x => x.EventId)
            .NotEmpty().WithMessage("Event ID is required");

        RuleFor(x => x.Points)
            .GreaterThan(0).WithMessage("Points must be a positive integer");

        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("Reason is required")
            .MaximumLength(500).WithMessage("Reason must not exceed 500 characters");
    }
}
