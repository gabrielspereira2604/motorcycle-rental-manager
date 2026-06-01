using MediatR;

namespace MotorcycleRentalManager.Application.Motorcycles.Queries.GetMotorcycles;

public record GetMotorcyclesQuery(string? LicensePlate) : IRequest<IEnumerable<MotorcycleResult>>;
