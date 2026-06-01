using MotorcycleRentalManager.Domain.Entities;

namespace MotorcycleRentalManager.Domain.Interfaces.Repositories;

public interface IRentalRepository
{
    Task<Rental?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Rental?> GetByIdentifierAsync(string identifier, CancellationToken ct = default);
    Task<bool> ExistsForMotorcycleAsync(Guid motorcycleId, CancellationToken ct = default);
    Task AddAsync(Rental rental, CancellationToken ct = default);
    Task UpdateAsync(Rental rental, CancellationToken ct = default);
}
