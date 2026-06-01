using FluentValidation;

namespace MotorcycleRentalManager.Application.Motorcycles.Commands.CreateMotorcycle;

public class CreateMotorcycleCommandValidator : AbstractValidator<CreateMotorcycleCommand>
{
    public CreateMotorcycleCommandValidator()
    {
        RuleFor(x => x.Identifier).NotEmpty().WithMessage("Identifier is required.");
        RuleFor(x => x.Year).GreaterThan(0).WithMessage("Year must be a positive number.");
        RuleFor(x => x.Model).NotEmpty().WithMessage("Model is required.");
        RuleFor(x => x.LicensePlate).NotEmpty().WithMessage("License plate is required.");
    }
}
