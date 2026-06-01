using MotorcycleRentalManager.Domain.Entities;

namespace MotorcycleRentalManager.Domain.Interfaces.Repositories;

public interface IDeliveryDriverRepository
{
    Task<DeliveryDriver?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<DeliveryDriver?> GetByIdentifierAsync(string identifier, CancellationToken ct = default);
    Task<bool> ExistsByCnpjAsync(string cnpj, CancellationToken ct = default);
    Task<bool> ExistsByDriverLicenseNumberAsync(string driverLicenseNumber, CancellationToken ct = default);
    Task AddAsync(DeliveryDriver driver, CancellationToken ct = default);
    Task UpdateAsync(DeliveryDriver driver, CancellationToken ct = default);
}
