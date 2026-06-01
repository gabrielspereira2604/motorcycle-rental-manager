using MediatR;
using MotorcycleRentalManager.Domain.Exceptions;
using MotorcycleRentalManager.Domain.Interfaces.Repositories;

namespace MotorcycleRentalManager.Application.Motorcycles.Commands.UpdateMotorcyclePlate;

public class UpdateMotorcyclePlateCommandHandler(
    IMotorcycleRepository motorcycleRepository) : IRequestHandler<UpdateMotorcyclePlateCommand, string>
{
    public async Task<string> Handle(UpdateMotorcyclePlateCommand request, CancellationToken ct)
    {
        var motorcycle = await motorcycleRepository.GetByIdentifierAsync(request.MotorcycleIdentifier, ct)
            ?? throw new NotFoundException("Motorcycle not found.");

        var plateExists = await motorcycleRepository.ExistsByLicensePlateAsync(request.LicensePlate, ct);
        if (plateExists)
            throw new DomainException("License plate already in use.");

        motorcycle.UpdateLicensePlate(request.LicensePlate);
        await motorcycleRepository.UpdateAsync(motorcycle, ct);

        return "License plate updated successfully.";
    }
}
