using MassTransit;
using MotorcycleRentalManager.Domain.Interfaces.Services;

namespace MotorcycleRentalManager.Infrastructure.Messaging;

public class RabbitMqMessagePublisher(IPublishEndpoint publishEndpoint) : IMessagePublisher
{
    public async Task PublishAsync<T>(T message, CancellationToken ct = default) where T : class =>
        await publishEndpoint.Publish(message, ct);
}
