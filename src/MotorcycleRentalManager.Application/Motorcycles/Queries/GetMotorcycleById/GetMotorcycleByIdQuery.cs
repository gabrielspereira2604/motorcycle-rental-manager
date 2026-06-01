using MediatR;
using MotorcycleRentalManager.Application.Motorcycles.Queries.GetMotorcycles;

namespace MotorcycleRentalManager.Application.Motorcycles.Queries.GetMotorcycleById;

public record GetMotorcycleByIdQuery(string Identifier) : IRequest<MotorcycleResult>;
