using MassTransit;
using Microsoft.Extensions.Logging;
using MotorcycleRentalManager.Domain.Events;
using MotorcycleRentalManager.Domain.Interfaces.Repositories;

namespace MotorcycleRentalManager.Infrastructure.Messaging.Consumers;

public class Motorcycle2024NotificationConsumer(
    IMotorcycleNotificationRepository notificationRepository,
    ILogger<Motorcycle2024NotificationConsumer> logger) : IConsumer<MotorcycleRegisteredEvent>
{
    public async Task Consume(ConsumeContext<MotorcycleRegisteredEvent> context)
    {
        var evt = context.Message;

        if (evt.Year != 2024)
            return;

        logger.LogInformation("2024 motorcycle registered notification received: {Identifier}", evt.Identifier);

        await notificationRepository.AddAsync(
            evt.Identifier,
            evt.Year,
            evt.Model,
            evt.LicensePlate,
            context.CancellationToken);
    }
}
