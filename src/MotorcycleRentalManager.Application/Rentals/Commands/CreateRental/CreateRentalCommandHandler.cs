using MediatR;
using MotorcycleRentalManager.Domain.Entities;
using MotorcycleRentalManager.Domain.Enums;
using MotorcycleRentalManager.Domain.Exceptions;
using MotorcycleRentalManager.Domain.Interfaces.Repositories;

namespace MotorcycleRentalManager.Application.Rentals.Commands.CreateRental;

public class CreateRentalCommandHandler(
    IRentalRepository rentalRepository,
    IMotorcycleRepository motorcycleRepository,
    IDeliveryDriverRepository driverRepository) : IRequestHandler<CreateRentalCommand>
{
    public async Task Handle(CreateRentalCommand request, CancellationToken ct)
    {
        var driver = await driverRepository.GetByIdentifierAsync(request.DeliveryDriverIdentifier, ct)
            ?? throw new NotFoundException("Delivery driver not found.");

        if (!driver.IsEligibleToRent())
            throw new DomainException("Only drivers with license type A are eligible to rent.");

        var motorcycle = await motorcycleRepository.GetByIdentifierAsync(request.MotorcycleIdentifier, ct)
            ?? throw new NotFoundException("Motorcycle not found.");

        var rental = Rental.Create(
            request.Identifier,
            driver.Id,
            motorcycle.Id,
            request.Plan,
            DateOnly.FromDateTime(DateTime.UtcNow));

        await rentalRepository.AddAsync(rental, ct);
    }
}
