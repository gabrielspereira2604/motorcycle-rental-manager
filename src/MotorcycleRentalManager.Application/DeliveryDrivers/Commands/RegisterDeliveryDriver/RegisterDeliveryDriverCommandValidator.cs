using FluentValidation;

namespace MotorcycleRentalManager.Application.DeliveryDrivers.Commands.RegisterDeliveryDriver;

public class RegisterDeliveryDriverCommandValidator : AbstractValidator<RegisterDeliveryDriverCommand>
{
    public RegisterDeliveryDriverCommandValidator()
    {
        RuleFor(x => x.Identifier).NotEmpty().WithMessage("Identifier is required.");
        RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required.");
        RuleFor(x => x.Cnpj).NotEmpty().WithMessage("CNPJ is required.");
        RuleFor(x => x.BirthDate).NotEmpty().WithMessage("Birth date is required.");
        RuleFor(x => x.DriverLicenseNumber).NotEmpty().WithMessage("Driver license number is required.");
        RuleFor(x => x.DriverLicenseType).IsInEnum().WithMessage("Driver license type must be A, B or A+B.");
    }
}
