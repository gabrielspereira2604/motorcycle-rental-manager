using MediatR;
using MotorcycleRentalManager.Domain.Entities;
using MotorcycleRentalManager.Domain.Events;
using MotorcycleRentalManager.Domain.Exceptions;
using MotorcycleRentalManager.Domain.Interfaces.Repositories;
using MotorcycleRentalManager.Domain.Interfaces.Services;

namespace MotorcycleRentalManager.Application.Motorcycles.Commands.CreateMotorcycle;

public class CreateMotorcycleCommandHandler(
    IMotorcycleRepository motorcycleRepository,
    IMessagePublisher messagePublisher) : IRequestHandler<CreateMotorcycleCommand>
{
    public async Task Handle(CreateMotorcycleCommand request, CancellationToken ct)
    {
        var plateExists = await motorcycleRepository.ExistsByLicensePlateAsync(request.LicensePlate, ct);
        if (plateExists)
            throw new DomainException("License plate already registered.");

        var motorcycle = Motorcycle.Create(request.Identifier, request.Year, request.Model, request.LicensePlate);

        await motorcycleRepository.AddAsync(motorcycle, ct);

        await messagePublisher.PublishAsync(
            new MotorcycleRegisteredEvent(motorcycle.Identifier, motorcycle.Year, motorcycle.Model, motorcycle.LicensePlate),
            ct);
    }
}
