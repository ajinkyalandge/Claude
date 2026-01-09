using FluentValidation;

namespace AGDataRewards.Application.Events.Commands.CreateEvent;

public class CreateEventCommandValidator : AbstractValidator<CreateEventCommand>
{
    public CreateEventCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Event name is required")
            .MaximumLength(200).WithMessage("Event name must not exceed 200 characters");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description must not exceed 1000 characters");

        RuleFor(x => x.EventDate)
            .NotEmpty().WithMessage("Event date is required");

        RuleFor(x => x.DefaultPoints)
            .GreaterThan(0).WithMessage("Default points must be a positive integer");
    }
}
