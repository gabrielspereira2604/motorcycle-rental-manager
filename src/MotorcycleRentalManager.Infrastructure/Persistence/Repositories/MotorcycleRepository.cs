using Microsoft.EntityFrameworkCore;
using MotorcycleRentalManager.Domain.Entities;
using MotorcycleRentalManager.Domain.Interfaces.Repositories;

namespace MotorcycleRentalManager.Infrastructure.Persistence.Repositories;

public class MotorcycleRepository(AppDbContext context) : IMotorcycleRepository
{
    public async Task<Motorcycle?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await context.Motorcycles.FirstOrDefaultAsync(m => m.Id == id, ct);

    public async Task<Motorcycle?> GetByIdentifierAsync(string identifier, CancellationToken ct = default) =>
        await context.Motorcycles.FirstOrDefaultAsync(m => m.Identifier == identifier, ct);

    public async Task<IEnumerable<Motorcycle>> GetAllAsync(string? licensePlate = null, CancellationToken ct = default)
    {
        var query = context.Motorcycles.AsQueryable();

        if (!string.IsNullOrWhiteSpace(licensePlate))
            query = query.Where(m => m.LicensePlate == licensePlate.ToUpperInvariant());

        return await query.ToListAsync(ct);
    }

    public async Task<bool> ExistsByLicensePlateAsync(string licensePlate, CancellationToken ct = default) =>
        await context.Motorcycles.AnyAsync(m => m.LicensePlate == licensePlate.ToUpperInvariant(), ct);

    public async Task AddAsync(Motorcycle motorcycle, CancellationToken ct = default)
    {
        await context.Motorcycles.AddAsync(motorcycle, ct);
        await context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Motorcycle motorcycle, CancellationToken ct = default)
    {
        context.Motorcycles.Update(motorcycle);
        await context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Motorcycle motorcycle, CancellationToken ct = default)
    {
        context.Motorcycles.Remove(motorcycle);
        await context.SaveChangesAsync(ct);
    }
}
