using MediatR;
using MotorcycleRentalManager.Domain.Exceptions;
using MotorcycleRentalManager.Domain.Interfaces.Repositories;

namespace MotorcycleRentalManager.Application.Rentals.Commands.ReturnMotorcycle;

public class ReturnMotorcycleCommandHandler(IRentalRepository rentalRepository)
    : IRequestHandler<ReturnMotorcycleCommand, string>
{
    public async Task<string> Handle(ReturnMotorcycleCommand request, CancellationToken ct)
    {
        var rental = await rentalRepository.GetByIdentifierAsync(request.RentalIdentifier, ct)
            ?? throw new NotFoundException("Rental not found.");

        var totalCost = rental.CalculateTotalCost(request.ReturnDate);
        rental.SetReturnDate(request.ReturnDate);

        await rentalRepository.UpdateAsync(rental, ct);

        return $"Total rental cost: R$ {totalCost:F2}";
    }
}
