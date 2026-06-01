using FluentValidation;

namespace MotorcycleRentalManager.Application.Motorcycles.Commands.UpdateMotorcyclePlate;

public class UpdateMotorcyclePlateCommandValidator : AbstractValidator<UpdateMotorcyclePlateCommand>
{
    public UpdateMotorcyclePlateCommandValidator()
    {
        RuleFor(x => x.LicensePlate).NotEmpty().WithMessage("License plate is required.");
    }
}
