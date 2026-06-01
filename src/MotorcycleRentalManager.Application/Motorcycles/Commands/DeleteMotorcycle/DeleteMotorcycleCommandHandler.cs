using MediatR;
using MotorcycleRentalManager.Domain.Exceptions;
using MotorcycleRentalManager.Domain.Interfaces.Repositories;

namespace MotorcycleRentalManager.Application.Motorcycles.Commands.DeleteMotorcycle;

public class DeleteMotorcycleCommandHandler(
    IMotorcycleRepository motorcycleRepository,
    IRentalRepository rentalRepository) : IRequestHandler<DeleteMotorcycleCommand>
{
    public async Task Handle(DeleteMotorcycleCommand request, CancellationToken ct)
    {
        var motorcycle = await motorcycleRepository.GetByIdentifierAsync(request.MotorcycleIdentifier, ct)
            ?? throw new NotFoundException("Motorcycle not found.");

        var hasRentals = await rentalRepository.ExistsForMotorcycleAsync(motorcycle.Id, ct);
        if (hasRentals)
            throw new DomainException("Motorcycle cannot be removed because it has rental records.");

        await motorcycleRepository.DeleteAsync(motorcycle, ct);
    }
}
