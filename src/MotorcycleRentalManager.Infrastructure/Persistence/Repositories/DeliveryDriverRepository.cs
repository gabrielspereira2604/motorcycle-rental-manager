using Microsoft.EntityFrameworkCore;
using MotorcycleRentalManager.Domain.Entities;
using MotorcycleRentalManager.Domain.Interfaces.Repositories;

namespace MotorcycleRentalManager.Infrastructure.Persistence.Repositories;

public class DeliveryDriverRepository(AppDbContext context) : IDeliveryDriverRepository
{
    public async Task<DeliveryDriver?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await context.DeliveryDrivers.FirstOrDefaultAsync(d => d.Id == id, ct);

    public async Task<DeliveryDriver?> GetByIdentifierAsync(string identifier, CancellationToken ct = default) =>
        await context.DeliveryDrivers.FirstOrDefaultAsync(d => d.Identifier == identifier, ct);

    public async Task<bool> ExistsByCnpjAsync(string cnpj, CancellationToken ct = default) =>
        await context.DeliveryDrivers.AnyAsync(d => d.Cnpj == cnpj, ct);

    public async Task<bool> ExistsByDriverLicenseNumberAsync(string driverLicenseNumber, CancellationToken ct = default) =>
        await context.DeliveryDrivers.AnyAsync(d => d.DriverLicenseNumber == driverLicenseNumber, ct);

    public async Task AddAsync(DeliveryDriver driver, CancellationToken ct = default)
    {
        await context.DeliveryDrivers.AddAsync(driver, ct);
        await context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(DeliveryDriver driver, CancellationToken ct = default)
    {
        context.DeliveryDrivers.Update(driver);
        await context.SaveChangesAsync(ct);
    }
}
