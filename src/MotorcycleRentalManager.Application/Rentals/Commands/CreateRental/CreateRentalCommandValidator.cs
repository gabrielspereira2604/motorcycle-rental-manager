using FluentValidation;

namespace MotorcycleRentalManager.Application.Rentals.Commands.CreateRental;

public class CreateRentalCommandValidator : AbstractValidator<CreateRentalCommand>
{
    private static readonly int[] ValidPlans = [7, 15, 30, 45, 50];

    public CreateRentalCommandValidator()
    {
        RuleFor(x => x.Identifier).NotEmpty().WithMessage("Identifier is required.");
        RuleFor(x => x.DeliveryDriverIdentifier).NotEmpty().WithMessage("Delivery driver identifier is required.");
        RuleFor(x => x.MotorcycleIdentifier).NotEmpty().WithMessage("Motorcycle identifier is required.");
        RuleFor(x => x.Plan).Must(p => ValidPlans.Contains(p))
            .WithMessage("Plan must be one of: 7, 15, 30, 45 or 50 days.");
    }
}
