using MediatR;

namespace MotorcycleRentalManager.Application.Motorcycles.Commands.UpdateMotorcyclePlate;

public record UpdateMotorcyclePlateCommand(string MotorcycleIdentifier, string LicensePlate) : IRequest<string>;
