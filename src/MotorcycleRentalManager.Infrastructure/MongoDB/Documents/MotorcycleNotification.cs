using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MotorcycleRentalManager.Infrastructure.MongoDB.Documents;

public class MotorcycleNotification
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = ObjectId.GenerateNewId().ToString();

    public string Identifier { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Model { get; set; } = string.Empty;
    public string LicensePlate { get; set; } = string.Empty;
    public DateTime ReceivedAt { get; set; }
}
