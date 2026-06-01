using MediatR;
using MotorcycleRentalManager.Domain.Interfaces.Repositories;

namespace MotorcycleRentalManager.Application.Motorcycles.Queries.GetMotorcycles;

public class GetMotorcyclesQueryHandler(IMotorcycleRepository motorcycleRepository)
    : IRequestHandler<GetMotorcyclesQuery, IEnumerable<MotorcycleResult>>
{
    public async Task<IEnumerable<MotorcycleResult>> Handle(GetMotorcyclesQuery request, CancellationToken ct)
    {
        var motorcycles = await motorcycleRepository.GetAllAsync(request.LicensePlate, ct);

        return motorcycles.Select(m => new MotorcycleResult(m.Identifier, m.Year, m.Model, m.LicensePlate));
    }
}
