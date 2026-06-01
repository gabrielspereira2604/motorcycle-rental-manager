namespace MotorcycleRentalManager.Domain.Interfaces.Repositories;

public interface IMotorcycleNotificationRepository
{
    Task AddAsync(string identifier, int year, string model, string licensePlate, CancellationToken ct = default);
}
