using MediatR;

namespace MotorcycleRentalManager.Application.Rentals.Queries.GetRentalById;

public record GetRentalByIdQuery(string Identifier) : IRequest<RentalResult>;
