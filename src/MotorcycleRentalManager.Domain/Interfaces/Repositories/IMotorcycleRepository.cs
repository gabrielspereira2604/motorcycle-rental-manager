using MotorcycleRentalManager.Domain.Entities;

namespace MotorcycleRentalManager.Domain.Interfaces.Repositories;

public interface IMotorcycleRepository
{
    Task<Motorcycle?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Motorcycle?> GetByIdentifierAsync(string identifier, CancellationToken ct = default);
    Task<IEnumerable<Motorcycle>> GetAllAsync(string? licensePlate = null, CancellationToken ct = default);
    Task<bool> ExistsByLicensePlateAsync(string licensePlate, CancellationToken ct = default);
    Task AddAsync(Motorcycle motorcycle, CancellationToken ct = default);
    Task UpdateAsync(Motorcycle motorcycle, CancellationToken ct = default);
    Task DeleteAsync(Motorcycle motorcycle, CancellationToken ct = default);
}
