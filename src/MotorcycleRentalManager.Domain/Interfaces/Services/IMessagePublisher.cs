namespace MotorcycleRentalManager.Domain.Interfaces.Services;

public interface IMessagePublisher
{
    Task PublishAsync<T>(T message, CancellationToken ct = default) where T : class;
}
