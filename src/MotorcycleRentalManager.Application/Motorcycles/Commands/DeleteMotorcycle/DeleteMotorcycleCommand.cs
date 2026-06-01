using MediatR;

namespace MotorcycleRentalManager.Application.Motorcycles.Commands.DeleteMotorcycle;

public record DeleteMotorcycleCommand(string MotorcycleIdentifier) : IRequest;
