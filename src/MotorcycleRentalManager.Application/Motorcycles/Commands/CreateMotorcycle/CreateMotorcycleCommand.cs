using MediatR;

namespace MotorcycleRentalManager.Application.Motorcycles.Commands.CreateMotorcycle;

public record CreateMotorcycleCommand(
    string Identifier,
    int Year,
    string Model,
    string LicensePlate) : IRequest;
