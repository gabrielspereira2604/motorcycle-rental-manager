using Microsoft.EntityFrameworkCore;
using MotorcycleRentalManager.Domain.Entities;
using MotorcycleRentalManager.Domain.Interfaces.Repositories;

namespace MotorcycleRentalManager.Infrastructure.Persistence.Repositories;

public class RentalRepository(AppDbContext context) : IRentalRepository
{
    public async Task<Rental?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await context.Rentals.FirstOrDefaultAsync(r => r.Id == id, ct);

    public async Task<Rental?> GetByIdentifierAsync(string identifier, CancellationToken ct = default) =>
        await context.Rentals.FirstOrDefaultAsync(r => r.Identifier == identifier, ct);

    public async Task<bool> ExistsForMotorcycleAsync(Guid motorcycleId, CancellationToken ct = default) =>
        await context.Rentals.AnyAsync(r => r.MotorcycleId == motorcycleId, ct);

    public async Task AddAsync(Rental rental, CancellationToken ct = default)
    {
        await context.Rentals.AddAsync(rental, ct);
        await context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Rental rental, CancellationToken ct = default)
    {
        context.Rentals.Update(rental);
        await context.SaveChangesAsync(ct);
    }
}
