using MediatR;
using MotorcycleRentalManager.Domain.Exceptions;
using MotorcycleRentalManager.Domain.Interfaces.Repositories;

namespace MotorcycleRentalManager.Application.Rentals.Queries.GetRentalById;

public class GetRentalByIdQueryHandler(
    IRentalRepository rentalRepository,
    IMotorcycleRepository motorcycleRepository,
    IDeliveryDriverRepository driverRepository) : IRequestHandler<GetRentalByIdQuery, RentalResult>
{
    public async Task<RentalResult> Handle(GetRentalByIdQuery request, CancellationToken ct)
    {
        var rental = await rentalRepository.GetByIdentifierAsync(request.Identifier, ct)
            ?? throw new NotFoundException("Rental not found.");

        var motorcycle = await motorcycleRepository.GetByIdAsync(rental.MotorcycleId, ct)
            ?? throw new NotFoundException("Motorcycle associated with rental not found.");

        var driver = await driverRepository.GetByIdAsync(rental.DeliveryDriverId, ct)
            ?? throw new NotFoundException("Delivery driver associated with rental not found.");

        return new RentalResult(
            rental.Identifier,
            rental.DailyRate,
            driver.Identifier,
            motorcycle.Identifier,
            rental.StartDate,
            rental.EndDate,
            rental.ExpectedEndDate,
            rental.ReturnDate);
    }
}
