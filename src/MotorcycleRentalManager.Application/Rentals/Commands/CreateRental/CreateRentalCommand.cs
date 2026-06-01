using MediatR;

namespace MotorcycleRentalManager.Application.Rentals.Commands.CreateRental;

public record CreateRentalCommand(
    string Identifier,
    string DeliveryDriverIdentifier,
    string MotorcycleIdentifier,
    int Plan) : IRequest;
