using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MotorcycleRentalManager.Domain.Interfaces.Repositories;
using MotorcycleRentalManager.Infrastructure.MongoDB.Documents;
using MotorcycleRentalManager.Infrastructure.Settings;

namespace MotorcycleRentalManager.Infrastructure.MongoDB;

public class MotorcycleNotificationRepository : IMotorcycleNotificationRepository
{
    private readonly IMongoCollection<MotorcycleNotification> _collection;

    public MotorcycleNotificationRepository(IMongoClient mongoClient, IOptions<MongoDbSettings> settings)
    {
        var db = mongoClient.GetDatabase(settings.Value.DatabaseName);
        _collection = db.GetCollection<MotorcycleNotification>(settings.Value.NotificationsCollection);
    }

    public async Task AddAsync(string identifier, int year, string model, string licensePlate, CancellationToken ct = default)
    {
        var document = new MotorcycleNotification
        {
            Identifier = identifier,
            Year = year,
            Model = model,
            LicensePlate = licensePlate,
            ReceivedAt = DateTime.UtcNow
        };

        await _collection.InsertOneAsync(document, cancellationToken: ct);
    }
}
