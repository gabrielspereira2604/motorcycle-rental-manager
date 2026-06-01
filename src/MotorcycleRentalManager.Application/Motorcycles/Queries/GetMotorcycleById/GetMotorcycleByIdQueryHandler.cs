using MediatR;
using MotorcycleRentalManager.Application.Motorcycles.Queries.GetMotorcycles;
using MotorcycleRentalManager.Domain.Exceptions;
using MotorcycleRentalManager.Domain.Interfaces.Repositories;

namespace MotorcycleRentalManager.Application.Motorcycles.Queries.GetMotorcycleById;

public class GetMotorcycleByIdQueryHandler(IMotorcycleRepository motorcycleRepository)
    : IRequestHandler<GetMotorcycleByIdQuery, MotorcycleResult>
{
    public async Task<MotorcycleResult> Handle(GetMotorcycleByIdQuery request, CancellationToken ct)
    {
        var motorcycle = await motorcycleRepository.GetByIdentifierAsync(request.Identifier, ct)
            ?? throw new NotFoundException("Motorcycle not found.");

        return new MotorcycleResult(motorcycle.Identifier, motorcycle.Year, motorcycle.Model, motorcycle.LicensePlate);
    }
}
