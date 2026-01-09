using FluentValidation;

namespace AGDataRewards.Application.Redemptions.Commands.CreateRedemption;

public class CreateRedemptionCommandValidator : AbstractValidator<CreateRedemptionCommand>
{
    public CreateRedemptionCommandValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty().WithMessage("Product ID is required");

        RuleFor(x => x.DeliveryAddress)
            .MaximumLength(500).WithMessage("Delivery address must not exceed 500 characters");
    }
}
