using MediatR;

namespace MotorcycleRentalManager.Application.Rentals.Commands.ReturnMotorcycle;

public record ReturnMotorcycleCommand(string RentalIdentifier, DateOnly ReturnDate) : IRequest<string>;
